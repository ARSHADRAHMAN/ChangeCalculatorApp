using ChangeCalculator.Services;
using Xunit;

namespace ChangeCalculatorApp.Tests
{
    public class ChangeCalculatorServiceTests
    {
        private readonly ChangeCalculatorService _service = new();

        [Fact]
        public void CalculateChange_WhenAmountPaidIsLessThanPrice_ThrowsArgumentException()
        {
            Assert.Throws<System.ArgumentException>(() => _service.CalculateChange(1.00m, 2.00m));
        }

        [Fact]
        public void CalculateChange_WhenNoChange_ReturnsEmptyList()
        {
            var result = _service.CalculateChange(10.00m, 10.00m);

            Assert.Empty(result);
        }

        [Fact]
        public void CalculateChange_ReturnsCorrectCoinsAndNotes_ForSmallChange()
        {
            // amountPaid 2.00, price 1.23 => change 0.77 => 50p,20p,5p,2p
            var result = _service.CalculateChange(2.00m, 1.23m);

            var expected = new List<string>
            {
                "1 x 50p",
                "1 x 20p",
                "1 x 5p",
                "1 x 2p"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void CalculateChange_ReturnsCorrectNotesAndCoins_ForPoundsAndPence()
        {
            // amountPaid 20.00, price 13.50 => change 6.50 => £5, £1, 50p
            var result = _service.CalculateChange(20.00m, 13.50m);

            var expected = new List<string>
            {
                "1 x £5",
                "1 x £1",
                "1 x 50p"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void CalculateChange_HandlesMultipleSameDenomination()
        {
            // amountPaid 100.00, price 0.00 => change 100.00 => 2 x £50
            var result = _service.CalculateChange(100.00m, 0.00m);

            var expected = new List<string>
            {
                "2 x £50"
            };

            Assert.Equal(expected, result);
        }
    }
}
