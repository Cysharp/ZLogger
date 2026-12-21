using FluentAssertions;
using System;
using System.Net;
using System.Text;
using System.Text.Json;
using ZLogger.Internal;


namespace ZLogger.Tests
{

    public unsafe class EnumDictionaryTest
    {
        [Fact]
        public void Lookup()
        {
            EnumDictionary<Foo>.GetStringName(Foo.AAA).Should().Be("AAA");
            EnumDictionary<Foo>.GetStringName(Foo.BBB).Should().Be("BBB");
            EnumDictionary<Foo>.GetStringName(Foo.CCC).Should().Be("CCC");
            EnumDictionary<Foo>.GetStringName((Foo)33).Should().BeNull();

            EnumDictionary<More>.GetStringName(More.AAA).Should().Be("AAA");
            EnumDictionary<More>.GetStringName(More.BBB).Should().Be("BBB");
            EnumDictionary<More>.GetStringName(More.CCC).Should().Be("CCC");
            EnumDictionary<More>.GetStringName((More)33).Should().BeNull();

            EnumDictionary<FlagsEnum>.GetStringName(FlagsEnum.A).Should().Be("A");
            EnumDictionary<FlagsEnum>.GetStringName(FlagsEnum.D).Should().Be("D");
            EnumDictionary<FlagsEnum>.GetStringName(FlagsEnum.All).Should().Be("All");
            EnumDictionary<FlagsEnum>.GetStringName(FlagsEnum.None).Should().Be("None");
            EnumDictionary<FlagsEnum>.GetStringName(FlagsEnum.A | FlagsEnum.D).Should().BeNull();

            EnumDictionary<Duplicate>.GetStringName(Duplicate.Foo).Should().Be("Foo");
            (EnumDictionary<Duplicate>.GetStringName(Duplicate.Bar) is "MoreBar" or "Bar").Should().BeTrue();
            EnumDictionary<Duplicate>.GetStringName(Duplicate.Baz).Should().Be("Baz");
            (EnumDictionary<Duplicate>.GetStringName(Duplicate.MoreBar) is "MoreBar" or "Bar").Should().BeTrue();
            EnumDictionary<Duplicate>.GetStringName(Duplicate.End).Should().Be("End");
        }

        [Fact]
        public void HttpStatusCodeTest()
        {
            EnumDictionary<HttpStatusCode>.GetStringName(HttpStatusCode.InternalServerError).Should().Be("InternalServerError");
            EnumDictionary<HttpStatusCode>.GetStringName(HttpStatusCode.RequestEntityTooLarge).Should().Be("RequestEntityTooLarge");
            EnumDictionary<HttpStatusCode>.GetUtf8Name(HttpStatusCode.NetworkAuthenticationRequired).ToArray().Should().Equal(Encoding.UTF8.GetBytes("NetworkAuthenticationRequired"));
            EnumDictionary<HttpStatusCode>.GetJsonEncodedName(HttpStatusCode.UnprocessableEntity).Should().Be(JsonEncodedText.Encode("UnprocessableEntity"));
        }

        [Fact]
        public void UnderlyingTypes()
        {
            AssertLookup(SByteEnum.Min, "Min");
            AssertLookup(SByteEnum.Neg, "Neg");
            AssertLookup(SByteEnum.Zero, "Zero");
            AssertLookup((SByteEnum)3, null);

            AssertLookup(ByteEnum.Zero, "Zero");
            AssertLookup(ByteEnum.Upload, "Upload");
            AssertLookup((ByteEnum)9, null);

            AssertLookup(Int16Enum.Min, "Min");
            AssertLookup(Int16Enum.Value, "Value");
            AssertLookup((Int16Enum)7, null);

            AssertLookup(UInt16Enum.Zero, "Zero");
            AssertLookup(UInt16Enum.Maxish, "Maxish");
            AssertLookup((UInt16Enum)3, null);

            AssertLookup(Int32Enum.Neg, "Neg");
            AssertLookup(Int32Enum.Value, "Value");
            AssertLookup((Int32Enum)42, null);

            AssertLookup(UInt32Enum.Upload, "Upload");
            AssertLookup(UInt32Enum.Download, "Download");
            AssertLookup((UInt32Enum)99, null);

            AssertLookup(Int64Enum.Min, "Min");
            AssertLookup(Int64Enum.Value, "Value");
            AssertLookup((Int64Enum)5, null);

            AssertLookup(UInt64Enum.Zero, "Zero");
            AssertLookup(UInt64Enum.Huge, "Huge");
            AssertLookup((UInt64Enum)3, null);
        }

        static void AssertLookup<T>(T value, string expected)
            where T : struct
        {
            EnumDictionary<T>.GetStringName(value).Should().Be(expected);
            if (expected == null)
            {
                EnumDictionary<T>.GetUtf8Name(value).ToArray().Should().BeEmpty();
                EnumDictionary<T>.GetJsonEncodedName(value).Should().BeNull();
            }
            else
            {
                EnumDictionary<T>.GetUtf8Name(value).ToArray().Should().Equal(Encoding.UTF8.GetBytes(expected));
                EnumDictionary<T>.GetJsonEncodedName(value).Should().Be(JsonEncodedText.Encode(expected));
            }
        }
    }

    public enum Foo
    {
        AAA,
        BBB,
        CCC
    }

    public enum More
    {
        AAA = 10,
        BBB = 20,
        CCC = 30
    }

    [Flags]
    public enum FlagsEnum
    {
        None = 0,
        A = 1,
        B = 2,
        C = 4,
        D = 8,
        E = 16,
        All = A | B | C | D | E
    }

    public enum Duplicate
    {
        Foo = 1,
        Bar = 2,
        Baz = 3,
        MoreBar = 2,
        End = 4
    }

    public enum SByteEnum : sbyte
    {
        Min = sbyte.MinValue,
        Neg = -1,
        Zero = 0
    }

    public enum ByteEnum : byte
    {
        Zero = 0,
        Upload = 1
    }

    public enum Int16Enum : short
    {
        Min = short.MinValue,
        Value = 12
    }

    public enum UInt16Enum : ushort
    {
        Zero = 0,
        Maxish = 40000
    }

    public enum Int32Enum : int
    {
        Neg = -8,
        Value = 16
    }

    public enum UInt32Enum : uint
    {
        Upload = 1,
        Download = 2
    }

    public enum Int64Enum : long
    {
        Min = long.MinValue,
        Value = 64
    }

    public enum UInt64Enum : ulong
    {
        Zero = 0,
        Huge = 1UL << 40
    }
}
