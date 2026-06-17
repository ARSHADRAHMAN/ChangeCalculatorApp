namespace ChangeCalculator.Services;

public class ChangeCalculatorService
{
    private readonly Dictionary<int, string> _denominations = new()
    {
        { 5000, "£50" },
        { 2000, "£20" },
        { 1000, "£10" },
        { 500, "£5" },
        { 200, "£2" },
        { 100, "£1" },
        { 50, "50p" },
        { 20, "20p" },
        { 10, "10p" },
        { 5, "5p" },
        { 2, "2p" },
        { 1, "1p" }
    };

    public List<string> CalculateChange(decimal amountPaid, decimal productPrice)
    {
        if (amountPaid < productPrice)
        {
            throw new ArgumentException(
                "Amount paid must be greater than or equal to product price.");
        }

        int changeInPence =
            (int)Math.Round((amountPaid - productPrice) * 100);

        List<string> result = new();

        foreach (var denomination in _denominations)
        {
            int count = changeInPence / denomination.Key;

            if (count > 0)
            {
                result.Add($"{count} x {denomination.Value}");
                changeInPence %= denomination.Key;
            }
        }

        return result;
    }
}