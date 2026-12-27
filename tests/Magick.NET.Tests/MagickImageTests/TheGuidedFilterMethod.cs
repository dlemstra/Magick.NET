// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class TheGuidedFilterMethod
    {
        [Fact]
        public void ShouldRejectANullGuide()
        {
            using var image = new MagickImage();

            Assert.Throws<ArgumentNullException>("guideImage", () => image.GuidedFilter(null!, 4));
        }

        [Fact]
        public void ShouldRejectAGuideWithDifferentDimensions()
        {
            using var image = new MagickImage(MagickColors.White, 10, 10);
            using var guide = new MagickImage(MagickColors.Black, 5, 5);

            var message = Assert.Throws<MagickImageErrorException>(() => image.GuidedFilter(guide, 4));
            Assert.StartsWith("image size differs `#FFFFFF' @ error/effect.c/GuidedFilterImage", message.Message);
        }

        [Fact]
        public void ShouldUseTheCorrectDefaultsWithoutGuide()
        {
            using var image = new MagickImage(Files.NoisePNG);
            image.Resize(64, 64);

            using var defaultValues = image.Clone();
            using var defaultSubsampling = image.Clone();
            using var explicitValues = image.Clone();

            defaultValues.GuidedFilter(4);
            defaultSubsampling.GuidedFilter(4, 0.01);
            explicitValues.GuidedFilter(4, 0.01, 1);

            var distortion = image.Compare(explicitValues, ErrorMetric.RootMeanSquared);

            Assert.Equal(explicitValues, defaultValues);
            Assert.Equal(explicitValues, defaultSubsampling);
            Assert.InRange(distortion, 0.0156, 0.0157);
        }

        [Fact]
        public void ShouldUseTheCorrectDefaultsWithGuide()
        {
            using var image = new MagickImage(Files.NoisePNG);
            image.Resize(64, 64);

            using var guide = new MagickImage(MagickColors.Black, image.Width, image.Height);
            using var defaultValues = image.Clone();
            using var defaultSubsampling = image.Clone();
            using var explicitValues = image.Clone();

            defaultValues.GuidedFilter(guide, 4);
            defaultSubsampling.GuidedFilter(guide, 4, 0.01);
            explicitValues.GuidedFilter(guide, 4, 0.01, 1);

            var distortion = image.Compare(explicitValues, ErrorMetric.RootMeanSquared);

            Assert.Equal(explicitValues, defaultValues);
            Assert.Equal(explicitValues, defaultSubsampling);
            Assert.InRange(distortion, 0.1320, 0.1321);
        }

        [Fact]
        public void ShouldSupportCloneAndMutate()
        {
            using var image = new MagickImage(Files.NoisePNG);
            image.Resize(64, 64);

            using var guide = new MagickImage(MagickColors.Black, image.Width, image.Height);
            using var expected = image.Clone();
            expected.GuidedFilter(guide, 4, 0.1, 2);

            using var result = image.CloneAndMutate(mutator => mutator.GuidedFilter(guide, 4, 0.1, 2));

            var distortion = image.Compare(result, ErrorMetric.RootMeanSquared);

            Assert.InRange(distortion, 0.1421, 0.1422);
        }
    }
}
