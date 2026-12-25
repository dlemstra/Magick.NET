// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class EndianReaderTests
{
    public class TheSkipMethod
    {
        [Fact]
        public void ShouldReturnFalseIsIndexIsTooHigh()
        {
            var reader = new EndianReader([0]);

            var result = reader.Skip(2);
            Assert.False(result);
        }

        [Fact]
        public void ShouldChangeTheIndex()
        {
            var reader = new EndianReader([0, 0, 0]);

            reader.Skip(3);
            Assert.Equal(3U, reader.Index);
        }
    }
}
