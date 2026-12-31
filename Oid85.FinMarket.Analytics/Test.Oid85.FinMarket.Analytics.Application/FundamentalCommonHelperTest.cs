using static Oid85.FinMarket.Analytics.Application.Helpers.FundamentalCommonHelper;

namespace Test.Oid85.FinMarket.Analytics.Application
{
    public class FundamentalCommonHelperTest
    {
        [Fact]
        public void IsNegativeTest()
        {
            Assert.True(IsNegative(new() { { "2027", -1 } }, "2027"));

            Assert.False(IsNegative(new() { { "2027", 1 } }, "2027"));
            Assert.False(IsNegative(new() { { "2027", 0 } }, "2027"));
            Assert.False(IsNegative(new() { { "2027", null } }, "2027"));
            Assert.False(IsNegative([], "2027"));
            Assert.False(IsNegative(new() { { "2027", 1 } }, "2026"));
        }

        [Fact]
        public void IsPositiveTest()
        {
            Assert.True(IsPositive(new() { { "2027", 1 } }, "2027"));

            Assert.False(IsPositive(new() { { "2027", -1 } }, "2027"));
            Assert.False(IsPositive(new() { { "2027", 0 } }, "2027"));
            Assert.False(IsPositive(new() { { "2027", null } }, "2027"));
            Assert.False(IsPositive([], "2027"));
            Assert.False(IsPositive(new() { { "2027", 1 } }, "2026"));
        }

        [Fact]
        public void IsMoreTest()
        {
            Assert.True(IsMore(new() { { "2027", 5 } }, "2027", 3));

            Assert.False(IsMore(new() { { "2027", 5 } }, "2027", 7));
            Assert.False(IsMore(new() { { "2027", 5 } }, "2027", 5));
            Assert.False(IsMore(new() { { "2027", null } }, "2027", 5));
            Assert.False(IsMore([], "2027", 5));
            Assert.False(IsMore(new() { { "2027", 1 } }, "2026", 5));
        }

        [Fact]
        public void IsLessTest()
        {
            Assert.True(IsLess(new() { { "2027", 5 } }, "2027", 7));

            Assert.False(IsLess(new() { { "2027", 5 } }, "2027", 3));
            Assert.False(IsLess(new() { { "2027", 5 } }, "2027", 5));
            Assert.False(IsLess(new() { { "2027", null } }, "2027", 5));
            Assert.False(IsLess([], "2027", 5));
            Assert.False(IsLess(new() { { "2027", 1 } }, "2026", 5));
        }

        [Fact]
        public void IsOneYearUpTest()
        {
            Assert.True(IsOneYearUp(new() { { "2026", 3 }, { "2027", 5 } }, "2027"));

            Assert.False(IsOneYearUp(new() { { "2026", 7 }, { "2027", 5 } }, "2027"));
            Assert.False(IsOneYearUp([], "2027"));
            Assert.False(IsOneYearUp(new() { { "2027", 5 } }, "2027"));
            Assert.False(IsOneYearUp(new() { { "2026", null }, { "2027", 5 } }, "2027"));
        }

        [Fact]
        public void IsOneYearDownTest()
        {
            Assert.True(IsOneYearDown(new() { { "2026", 7 }, { "2027", 5 } }, "2027"));

            Assert.False(IsOneYearDown(new() { { "2026", 3 }, { "2027", 5 } }, "2027"));
            Assert.False(IsOneYearDown([], "2027"));
            Assert.False(IsOneYearDown(new() { { "2027", 5 } }, "2027"));
            Assert.False(IsOneYearDown(new() { { "2026", null }, { "2027", 5 } }, "2027"));
        }

        [Fact]
        public void IsTwoYearUpTest()
        {
            Assert.True(IsTwoYearUp(new() { { "2025", 3 }, { "2026", 5 }, { "2027", 7 } }, "2027"));

            Assert.False(IsTwoYearUp(new() { { "2025", 7 }, { "2026", 5 }, { "2027", 7 } }, "2027"));
            Assert.False(IsTwoYearUp([], "2027"));
            Assert.False(IsTwoYearUp(new() { { "2027", 5 } }, "2027"));
            Assert.False(IsTwoYearUp(new() { { "2026", 5 }, { "2027", 5 } }, "2027"));
            Assert.False(IsTwoYearUp(new() { { "2025", 3 }, { "2026", null }, { "2027", 7 } }, "2027"));
        }

        [Fact]
        public void IsTwoYearDownTest()
        {
            Assert.True(IsTwoYearDown(new() { { "2025", 7 }, { "2026", 5 }, { "2027", 3 } }, "2027"));

            Assert.False(IsTwoYearDown(new() { { "2025", 3 }, { "2026", 5 }, { "2027", 3 } }, "2027"));
            Assert.False(IsTwoYearDown([], "2027"));
            Assert.False(IsTwoYearDown(new() { { "2027", 5 } }, "2027"));
            Assert.False(IsTwoYearDown(new() { { "2026", 5 }, { "2027", 5 } }, "2027"));
            Assert.False(IsTwoYearDown(new() { { "2025", 7 }, { "2026", null }, { "2027", 3 } }, "2027"));
        }
    }
}