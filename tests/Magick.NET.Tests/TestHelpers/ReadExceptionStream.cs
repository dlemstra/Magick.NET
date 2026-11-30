// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.IO;

namespace Magick.NET.Tests;

internal sealed class ReadExceptionStream : TestStream
{
    private readonly long _failurePosition;

    public ReadExceptionStream(Stream innerStream, long failurePosition = 0)
      : base(innerStream, true)
    {
        _failurePosition = failurePosition;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        if (Position < _failurePosition)
            return base.Read(buffer, offset, count);

        throw new InvalidOperationException();
    }
}
