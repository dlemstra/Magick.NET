// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using ImageMagick.Formats;
using Xunit;

namespace Magick.NET.Tests;

public partial class PdfWriteDefinesTests
{
    public class TheKeywordsProperty
    {
        [Fact]
        public void ShouldSetTheDefineWhenValueIsSet()
        {
            using var image = new MagickImage(MagickColors.Magenta, 1, 1);
            image.Settings.SetDefines(new PdfWriteDefines(MagickFormat.Pdfa)
            {
                Keywords = "magick",
            });

            Assert.Equal("magick", image.Settings.GetDefine(MagickFormat.Pdf, "keywords"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ShouldNotSetTheDefineWhenValueIsNullOrEmpty(string? value)
        {
            using var image = new MagickImage();
            image.Settings.SetDefines(new PdfWriteDefines(MagickFormat.Pdfa)
            {
                Keywords = value,
            });

            Assert.Null(image.Settings.GetDefine(MagickFormat.Pdf, "keywords"));
        }
    }
}
