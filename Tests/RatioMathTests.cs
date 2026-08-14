using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CurrencyRatioExchangeCustom.Tests
{
    [TestClass]
    public class RatioMathTests
    {
        [TestMethod]
        public void MaxFromHave_DoesNotAcceptNearWholeTrade()
        {
            Assert.IsTrue(RatioMath.TryCreate(1, 2001, out TradeRatio ratio));

            Assert.AreEqual((0, 0), RatioMath.MaxFromHave(2000, ratio));
            Assert.AreEqual((1, 2001), RatioMath.MaxFromHave(2001, ratio));
        }

        [TestMethod]
        public void ExactFromWant_RejectsAmountOutsideRatioLots()
        {
            Assert.IsTrue(RatioMath.TryCreate(5, 9, out TradeRatio ratio));

            Assert.AreEqual((0, 0), RatioMath.ExactFromWant(7, ratio));
            Assert.AreEqual((10, 18), RatioMath.ExactFromWant(10, ratio));
        }

        [TestMethod]
        public void ExactFromWant_RejectsTradeBeyondAvailableCurrency()
        {
            Assert.IsTrue(RatioMath.TryCreate(5, 9, out TradeRatio ratio));

            Assert.AreEqual((0, 0), RatioMath.ExactFromWant(10, ratio, 17));
            Assert.AreEqual((10, 18), RatioMath.ExactFromWant(10, ratio, 18));
        }

        [TestMethod]
        public void CompetingOrder_MapsGiveToWantAndGetToHave()
        {
            // Captured from a live row that represents 451 wanted for 20,340 offered.
            const int stockGet = 20340;
            const int stockGive = 451;

            Assert.IsTrue(
                RatioMath.TryCreateCompetingOrder(stockGet, stockGive, out TradeRatio ratio)
            );
            Assert.AreEqual(new TradeRatio(451, 20340), ratio);
            Assert.AreEqual((451, 20340), RatioMath.MaxFromHave(20340, ratio));
        }

        [TestMethod]
        public void Undercut_RemainsAnExactReducedRatio()
        {
            Assert.IsTrue(RatioMath.TryCreate(27, 20, out TradeRatio ratio));
            Assert.IsTrue(RatioMath.TryUndercutWant(ratio, 10, out TradeRatio undercut));

            Assert.AreEqual(new TradeRatio(243, 200), undercut);
            Assert.AreEqual((243, 200), RatioMath.MaxFromHave(200, undercut));
            Assert.AreEqual((0, 0), RatioMath.MaxFromHave(199, undercut));
        }

        [TestMethod]
        public void UndercutFlat_ReducesTheDisplayedPriceByExactlyOne()
        {
            // 23:1 is displayed as "23:1" (Want side is the price). Undercut by 1
            // should read as "22:1", not a percentage-scaled ratio.
            Assert.IsTrue(RatioMath.TryCreate(23, 1, out TradeRatio ratio));
            Assert.IsTrue(RatioMath.TryUndercutWantFlat(ratio, 1, out TradeRatio undercut));

            Assert.AreEqual(new TradeRatio(22, 1), undercut);
        }

        [TestMethod]
        public void UndercutFlat_HandlesInvertedRatios()
        {
            // 1:180 is displayed as "1:180" (Have side is the price).
            Assert.IsTrue(RatioMath.TryCreate(1, 180, out TradeRatio ratio));
            Assert.IsTrue(RatioMath.TryUndercutWantFlat(ratio, 1, out TradeRatio undercut));

            Assert.AreEqual(new TradeRatio(1, 179), undercut);
        }

        [TestMethod]
        public void UndercutFlat_HonorsNonUnitHaveSide()
        {
            // 115:3 ~= 38.33:1. Undercutting by 1 should reduce that per-unit price by
            // exactly 1 (112/3 ~= 37.33:1), not just subtract 1 from Want.
            Assert.IsTrue(RatioMath.TryCreate(115, 3, out TradeRatio ratio));
            Assert.IsTrue(RatioMath.TryUndercutWantFlat(ratio, 1, out TradeRatio undercut));

            Assert.AreEqual(new TradeRatio(112, 3), undercut);
        }

        [TestMethod]
        public void UndercutFlat_RejectsAmountsThatWouldGoNonPositive()
        {
            Assert.IsTrue(RatioMath.TryCreate(1, 1, out TradeRatio ratio));
            Assert.IsFalse(RatioMath.TryUndercutWantFlat(ratio, 1, out _));
        }

        [DataTestMethod]
        [DataRow("1:2001", 1, 2001)]
        [DataRow("1.5:3", 1, 2)]
        [DataRow("2:5", 2, 5)]
        public void TryParse_PreservesExactRatio(string input, int want, int have)
        {
            Assert.IsTrue(RatioMath.TryParse(input, out TradeRatio ratio));
            Assert.AreEqual(new TradeRatio(want, have), ratio);
        }
    }
}
