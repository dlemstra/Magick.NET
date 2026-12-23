// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ExifProfileTests
{
    public class TheSetThumbnailMethod
    {
        [Fact]
        public void ShouldThrowExceptionWhenImageIsNull()
        {
            var profile = new ExifProfile();

            Assert.Throws<ArgumentNullException>("image", () => profile.SetThumbnail(null!));
        }

        [Fact]
        public void ShouldReplaceTheThumbnail()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            using var thumbnail = new MagickImage(MagickColors.Red, 20, 10);
            var profile = image.GetExifProfile();

            Assert.NotNull(profile);

            var valueCount = profile.Values.Count;
            profile.SetThumbnail(thumbnail);
            profile.SetValue(ExifTag.GPSAltitude, new Rational(42));
            image.SetProfile(profile);

            using var output = new MagickImage(image.ToByteArray());
            var result = output.GetExifProfile();

            Assert.NotNull(result);

            var data = result.ToByteArray();
            AssertThumbnail(result.ThumbnailOffset, result.ThumbnailLength, data);
            Assert.Equal(valueCount + 1, result.Values.Count);
            Assert.Empty(result.InvalidTags);
        }

        [Fact]
        public void ShouldUpdateTheOffsetWhenTheValuesAreChanged()
        {
            using var thumbnail = new MagickImage(MagickColors.Red, 20, 10);
            var profile = new ExifProfile();

            profile.SetThumbnail(thumbnail);
            AssertThumbnail(profile.ThumbnailOffset, profile.ThumbnailLength, profile.ToByteArray());

            profile.SetValue(ExifTag.Copyright, "Magick.NET");
            AssertThumbnail(profile.ThumbnailOffset, profile.ThumbnailLength, profile.ToByteArray());
        }

        private static void AssertThumbnail(uint offset, uint length, byte[] data)
        {
            using var thumbnail = new MagickImage(data, offset, length);

            Assert.Equal(MagickFormat.Jpeg, thumbnail.Format);
            Assert.Equal(20U, thumbnail.Width);
            Assert.Equal(10U, thumbnail.Height);
        }
    }
}
