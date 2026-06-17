using ChangeCalculator.Services;

Console.WriteLine("UK Change Calculator");
Console.WriteLine("--------------------");

var calculator = new ChangeCalculatorService();

while (true)
{
    Console.Write("Enter product price (£) or 'q' to quit: ");
    var productInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(productInput))
    {
        Console.WriteLine("Invalid product price. Please try again.");
        continue;
    }

    if (productInput.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) ||
        productInput.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        return;
    }

    if (!decimal.TryParse(productInput, out decimal productPrice))
    {
        Console.WriteLine("Invalid product price. Please try again or enter 'q' to quit.");
        continue;
    }

    Console.Write("Enter amount paid (£) to seller or 'q' to quit: ");
    var paidInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(paidInput))
    {
        Console.WriteLine("Invalid amount paid. Please try again.");
        continue;
    }

    if (paidInput.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) ||
        paidInput.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        return;
    }

    if (!decimal.TryParse(paidInput, out decimal amountPaid))
    {
        Console.WriteLine("Invalid amount paid. Please try again or enter 'q' to quit.");
        continue;
    }

    try
    {
        var change = calculator.CalculateChange(amountPaid, productPrice);

        Console.WriteLine();
        Console.WriteLine("Your change is:");
        Console.WriteLine();

        if (change.Count == 0)
        {
            Console.WriteLine("No change.");
        }
        else
        {
            foreach (var item in change)
            {
                Console.WriteLine(item);
            }
        }

        break; // finished successfully
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
        Console.Write("Would you like to try again? (y/n): ");
        var retry = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(retry) ||
            retry.Trim().StartsWith("n", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        // otherwise loop continues
    }
}
