// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.IO;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ByteArrayWrapperTests
{
    public class TheGetBytesMethod
    {
        [Fact]
        public unsafe void ShouldReturnCopyOfWrittenBytes()
        {
            using var wrapper = new ByteArrayWrapper();

            var buffer = new byte[] { 1, 2, 3 };
            fixed (byte* p = buffer)
            {
                wrapper.Write((IntPtr)p, (UIntPtr)buffer.Length, IntPtr.Zero);
                var bytes = wrapper.GetBytes();

                buffer[0] = 42;
                wrapper.Seek(0, (IntPtr)SeekOrigin.Begin, IntPtr.Zero);
                wrapper.Write((IntPtr)p, (UIntPtr)1, IntPtr.Zero);

                Assert.Equal(new byte[] { 1, 2, 3 }, bytes);
                Assert.Equal(new byte[] { 42, 2, 3 }, wrapper.GetBytes());
            }
        }

        [Fact]
        public unsafe void ShouldOnlyReturnTheWrittenBytes()
        {
            using var wrapper = new ByteArrayWrapper();
            wrapper.Seek(42, (IntPtr)SeekOrigin.Current, IntPtr.Zero);
            wrapper.Seek(0, (IntPtr)SeekOrigin.Begin, IntPtr.Zero);

            var buffer = new byte[5];
            fixed (byte* p = buffer)
            {
                wrapper.Write((IntPtr)p, (UIntPtr)3, IntPtr.Zero);
            }

            var bytes = wrapper.GetBytes();
            Assert.Equal(3, bytes.Length);
        }
    }
}
