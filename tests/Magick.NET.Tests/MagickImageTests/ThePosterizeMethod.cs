// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class ThePosterizeMethod
    {
        [Fact]
        public void ShouldPosterizeTheImage()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            image.Posterize(5);

            ColorAssert.Equal(new MagickColor("#40008000bfff"), image, 300, 150);
            ColorAssert.Equal(new MagickColor("#400040008000"), image, 495, 270);
            ColorAssert.Equal(new MagickColor("#400040004000"), image, 445, 255);
        }

        [Fact]
        public void ShouldPosterizeTheSpecifiedChannel()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            image.Posterize(5, Channels.Red);

            ColorAssert.Equal(new MagickColor("#40007171a2a2"), image, 300, 150);
            ColorAssert.Equal(new MagickColor("#400057576464"), image, 495, 270);
            ColorAssert.Equal(new MagickColor("#400048485757"), image, 445, 255);
        }
    }
}
