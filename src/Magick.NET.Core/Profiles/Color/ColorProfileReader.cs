// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;

namespace ImageMagick;

internal sealed class ColorProfileReader
{
    private readonly ColorProfileData _data = new ColorProfileData();
    private readonly EndianReader _reader;

    private ColorProfileReader(byte[] data)
    {
        _reader = new EndianReader(data);
    }

    public static ColorProfileData Read(byte[]? data)
    {
        if (data is null)
            return new ColorProfileData();

        var reader = new ColorProfileReader(data);
        reader.ReadColorSpace();
        reader.ReadTagTable();

        return reader._data;
    }

    private static ColorSpace DetermineColorSpace(string colorSpace)
        => colorSpace switch
        {
            "CMY" => ColorSpace.CMY,
            "CMYK" => ColorSpace.CMYK,
            "GRAY" => ColorSpace.Gray,
            "HSL" => ColorSpace.HSL,
            "HSV" => ColorSpace.HSV,
            "Lab" => ColorSpace.Lab,
            "Luv" => ColorSpace.YUV,
            "RGB" => ColorSpace.sRGB,
            "XYZ" => ColorSpace.XYZ,
            "YCbr" => ColorSpace.YCbCr,
            _ => throw new NotSupportedException(colorSpace),
        };

    private void ReadColorSpace()
    {
        _reader.Seek(16);

        var colorSpace = _reader.ReadString(4);
        if (colorSpace is null)
            return;

        _data.ColorSpace = DetermineColorSpace(colorSpace.TrimEnd());
    }

    private void ReadTagTable()
    {
        if (!_reader.Seek(128))
            return;

        var count = _reader.ReadLong();
        for (var i = 0; i < count; i++)
        {
            var tag = _reader.ReadLong();
            switch (tag)
            {
                case 0x63707274:
                    _data.Copyright = ReadTag();
                    break;
                case 0x64657363:
                    _data.Description = ReadTag();
                    break;
                case 0x646D6E64:
                    _data.Manufacturer = ReadTag();
                    break;
                case 0x646D6464:
                    _data.Model = ReadTag();
                    break;
                default:
                    _reader.Skip(8);
                    break;
            }
        }
    }

    private string? ReadTag()
    {
        var offset = _reader.ReadLong();
        var length = _reader.ReadLong();

        if (offset is null || length is null)
            return null;

        if (length.Value < 4)
            return null;

        var originalIndex = _reader.Index;

        string? value = null;
        if (_reader.Seek(offset.Value))
            value = ReadTagValue(length.Value);

        _reader.Seek(originalIndex);

        return value;
    }

    private string? ReadTagValue(uint length)
        => _reader.ReadString(4) switch
        {
            "desc" => ReadTextDescriptionTypeValue(),
            "text" => ReadTextTypeValue(length - 4),
            _ => null,
        };

    private string? ReadTextDescriptionTypeValue()
    {
        if (!_reader.Skip(4))
            return null;

        var length = _reader.ReadLong();
        if (length is null)
            return null;

        return _reader.ReadString(length.Value);
    }

    private string? ReadTextTypeValue(uint length)
    {
        if (length < 4 || !_reader.Skip(4))
            return null;

        return _reader.ReadString(length - 4);
    }
}
