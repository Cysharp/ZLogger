using ZLogger.Generator.Tests;

namespace ZLogger.Tests.GeneratorTests
{
    using static LogLevel;

    public partial class EnumLoggingTest
    {
        [ZLoggerMessage(Information, "Usage {usage}")]
        partial void UsageLog(ILogger logger, Usage usage);

        [ZLoggerMessage(Information, "Usage {usage} Size {size}")]
        partial void UsageAndSize(ILogger logger, Usage usage, ulong size);

        [Fact]
        public void SourceGeneratedUIntEnum()
        {
            using (TestHelper.CreateMessageLogger<EnumLoggingTest>(out var logger, out var list))
            {
                UsageLog(logger, Usage.Upload);
                UsageAndSize(logger, Usage.Download, 4096UL);

                list[0].Should().Be("Usage Upload");
                list[1].Should().Be("Usage Download Size 4096");
            }

            using (TestHelper.CreateJsonLogger<EnumLoggingTest>(out var logger, out var list))
            {
                UsageLog(logger, Usage.Upload);
                UsageAndSize(logger, Usage.Download, 4096UL);

                list[0].Should().Be("""
{"usage":"Upload"}
""");
                list[1].Should().Be("""
{"usage":"Download","size":4096}
""");
            }
        }

        public enum Usage : uint
        {
            Upload = 1,
            Download = 2,
        }
    }
}
