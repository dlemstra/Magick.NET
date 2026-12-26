// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ExifProfileTests
{
    public class TheRemoveThumbnailMethod
    {
        [Fact]
        public void ShouldRemoveTheThumbnail()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            var profile = image.GetExifProfile();

            Assert.NotNull(profile);

            profile.RemoveThumbnail();

            Assert.Equal(0U, profile.ThumbnailLength);
            Assert.Equal(0U, profile.ThumbnailOffset);
        }

        [Fact]
        public void ShouldRemoveTheThumbnailThatWasSet()
        {
            using var thumbnail = new MagickImage(MagickColors.Red, 20, 10);
            var profile = new ExifProfile();

            profile.SetThumbnail(thumbnail);
            profile.RemoveThumbnail();

            Assert.Equal(0U, profile.ThumbnailLength);
            Assert.Equal(0U, profile.ThumbnailOffset);
            Assert.Empty(profile.ToByteArray());
        }
    }
}
