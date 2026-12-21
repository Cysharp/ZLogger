using System.IO;
using System.Text.Json;
using System;

namespace ZLogger.Tests
{
    public class EnumTest
    {
        [Fact]
        public void EnumFormatAsString()
        {
            var options = new ZLoggerOptions();
            options.UsePlainTextFormatter(plainText =>
            {
                plainText.SetExceptionFormatter((writer, ex) => { });
            });

            var processor = new TestProcessor(options);

            var loggerFactory = LoggerFactory.Create(x =>
            {
                x.SetMinimumLevel(LogLevel.Debug);
                x.AddZLoggerLogProcessor(processor);
            });
            var logger = loggerFactory.CreateLogger("test");

            MyEnum e = MyEnum.Orange;
            MyEnum? ne = MyEnum.Fruit;
            DateTime dt = new DateTime(1999, 12, 31);
            DateTimeOffset dto = new DateTimeOffset(new DateTime(2001, 1, 3), TimeSpan.FromHours(4.0));
            DateTime? dtn = new DateTime(2014, 3, 4);
            Guid gd = Guid.NewGuid();
            Guid gd2 = Guid.NewGuid();
            int? inn = 100;

            logger.ZLogDebug($"{e} {ne} {dt:yyyy-MM-dd} {dto:yyyy-MM-ddzzz} {dtn:yyyy-MM-dd} {gd} {gd2} {inn}");

            processor.DequeueAsString().Should().Be($"Orange Fruit 1999-12-31 2001-01-03+04:00 2014-03-04 {gd} {gd2} 100");
        }

        [Fact]
        public void UIntEnumInterpolationDoesNotDropFollowingLogs()
        {
            var processor = new TestProcessor(new ZLoggerOptions());
            using var loggerFactory = LoggerFactory.Create(x =>
            {
                x.SetMinimumLevel(LogLevel.Debug);
                x.AddZLoggerLogProcessor(processor);
            });
            var logger = loggerFactory.CreateLogger("Repro");

            logger.ZLogInformation($"Usage {Usage.Upload}");
            logger.ZLogInformation($"Size {4096UL}");

            processor.DequeueAsString().Should().Be("Usage Upload");
            processor.DequeueAsString().Should().Be("Size 4096");
        }

        [Fact]
        public void EnumInterpolationCoversUnderlyingTypesAndFallbacks()
        {
            var processor = new TestProcessor(new ZLoggerOptions());
            using var loggerFactory = LoggerFactory.Create(x =>
            {
                x.SetMinimumLevel(LogLevel.Debug);
                x.AddZLoggerLogProcessor(processor);
            });
            var logger = loggerFactory.CreateLogger("test");

            SByteEnum sb = SByteEnum.Neg;
            ByteEnum b = ByteEnum.Upload;
            Int16Enum i16 = Int16Enum.Value;
            UInt16Enum u16 = UInt16Enum.Maxish;
            Int32Enum i32 = Int32Enum.Neg;
            UInt32Enum u32 = UInt32Enum.Download;
            Int64Enum i64 = Int64Enum.Value;
            UInt64Enum u64 = UInt64Enum.Huge;
            UInt32Enum? nullable = UInt32Enum.Upload;
            UInt32Enum? missing = null;
            FlagsEnum flags = FlagsEnum.A | FlagsEnum.D;
            UInt32Enum undefined = (UInt32Enum)99;

            logger.ZLogInformation($"{sb} {b} {i16} {u16} {i32} {u32} {i64} {u64} {nullable} {missing} {flags} {undefined}");

            processor.DequeueAsString().Should().Be($"Neg Upload Value Maxish Neg Download Value Huge Upload  {flags} 99");
        }

        [Fact]
        public void JsonFormatterWritesEnumNames()
        {
            var options = new ZLoggerOptions().UseJsonFormatter(formatter =>
            {
                formatter.IncludeProperties = IncludeProperties.Message | IncludeProperties.ParameterKeyValues;
            });
            var processor = new TestProcessor(options);
            using var loggerFactory = LoggerFactory.Create(x =>
            {
                x.SetMinimumLevel(LogLevel.Debug);
                x.AddZLoggerLogProcessor(processor);
            });
            var logger = loggerFactory.CreateLogger("test");

            var usage = Usage.Upload;
            UInt32Enum? download = UInt32Enum.Download;
            var undefined = (UInt32Enum)99;
            logger.ZLogInformation($"Usage {usage} {download} {undefined}");

            var json = processor.DequeueAsString();
            var doc = JsonDocument.Parse(json).RootElement;
            doc.GetProperty("Message").GetString().Should().Be("Usage Upload Download 99");
            doc.GetProperty("usage").GetString().Should().Be("Upload");
            doc.GetProperty("download").GetString().Should().Be("Download");
            doc.GetProperty("undefined").GetString().Should().Be("99");
        }

        public enum MyEnum
        {
            Fruit, Apple, Orange
        }

        public enum Usage : uint
        {
            Upload = 1,
        }

        public enum SByteEnum : sbyte
        {
            Neg = -1,
        }

        public enum ByteEnum : byte
        {
            Upload = 1,
        }

        public enum Int16Enum : short
        {
            Value = 12,
        }

        public enum UInt16Enum : ushort
        {
            Maxish = 40000,
        }

        public enum Int32Enum : int
        {
            Neg = -8,
        }

        public enum UInt32Enum : uint
        {
            Upload = 1,
            Download = 2,
        }

        public enum Int64Enum : long
        {
            Value = 64,
        }

        public enum UInt64Enum : ulong
        {
            Huge = 1UL << 40,
        }

        [Flags]
        public enum FlagsEnum
        {
            A = 1,
            D = 8,
        }
    }
}
