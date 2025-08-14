using System;
using StudioUtils;
using Xunit;

namespace StudioUtils.Tests
{
    public class StridedByteArrayTests
    {
        [Fact]
        public void CopyDataThrowsOnStrideMismatch()
        {
            var src = new StridedByteArray(1, 4);
            var dst = new StridedByteArray(1, 8);
            src.AddZeroedElement();
            dst.AddZeroedElement();

            Assert.Throws<ArgumentException>(() => src.CopyData(dst, 0, 0));
        }
    }
}
