Console.Write("Client Name: ");
string clientName = Console.ReadLine()?.Trim() ?? string.Empty;

decimal laborHours = ReadNonNegativeDecimal("Labor Hours: ");
decimal materialCost = ReadNonNegativeDecimal("Material Cost: ");
ProjectType projectType = ReadProjectType();

const decimal LABOR_RATE = 75.00m;
const decimal TAX_RATE = 0.07m;

decimal? discountPercent = ReadDiscountPercent();
decimal multiplier = projectType switch
{
	ProjectType.Small => 1.00m,
	ProjectType.Medium => 1.15m,
	ProjectType.Large => 1.30m,
	_ => throw new InvalidOperationException("Unknown project type.")
};

decimal laborCost = laborHours * LABOR_RATE;
decimal subtotal = (laborCost + materialCost) * multiplier;
decimal discountAmount = subtotal * (discountPercent ?? 0m) / 100m;
decimal taxableSubtotal = subtotal - discountAmount;
decimal tax = taxableSubtotal * TAX_RATE;
decimal totalCost = taxableSubtotal + tax;
decimal roundedTotal = Math.Round(totalCost, 2);
decimal estimatedDays = Math.Ceiling(laborHours / 8m);
int projectNumber = Random.Shared.Next(1000, 10000);

Console.WriteLine();
Console.WriteLine("---------------------------------");
Console.WriteLine("PROJECT ESTIMATE");
Console.WriteLine("---------------------------------");
Console.WriteLine();
Console.WriteLine($"Project Number: {projectNumber}");
Console.WriteLine($"Client: {clientName}");
Console.WriteLine($"Project Type: {projectType}");
Console.WriteLine();
Console.WriteLine($"Labor Cost:      ${laborCost:N2}");
Console.WriteLine($"Material Cost:   ${materialCost:N2}");
Console.WriteLine($"Subtotal:        ${subtotal:N2}");
if (discountPercent.HasValue)
{
	Console.WriteLine($"Discount ({discountPercent.Value:N2}%): -${discountAmount:N2}");
}
Console.WriteLine($"Tax:             ${tax:N2}");
Console.WriteLine();
Console.WriteLine($"TOTAL:           ${roundedTotal:N2}");
Console.WriteLine();
Console.WriteLine($"Estimated Days:  {estimatedDays:N0}");

static decimal ReadNonNegativeDecimal(string prompt)
{
	while (true)
	{
		Console.Write(prompt);
		if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0m)
		{
			return value;
		}

		Console.WriteLine("Enter a valid non-negative number.");
	}
}

static decimal? ReadDiscountPercent()
{
	while (true)
	{
		Console.Write("Do you have a discount percentage? (Press Enter if none): ");
		string? input = Console.ReadLine();
		if (string.IsNullOrWhiteSpace(input))
		{
			Console.WriteLine("Continuing without a discount.");
			return null;
		}

		if (decimal.TryParse(input, out decimal value) && value is >= 0m and <= 100m)
		{
			return value;
		}

		Console.WriteLine("Enter a discount from 0 to 100, or press Enter for none.");
	}
}

static ProjectType ReadProjectType()
{
	while (true)
	{
		Console.Write("Project Type (Small, Medium, Large): ");
		string input = Console.ReadLine() ?? string.Empty;
		if (Enum.TryParse(input, ignoreCase: true, out ProjectType projectType)
			&& Enum.IsDefined(projectType))
		{
			return projectType;
		}

		Console.WriteLine("Choose Small, Medium, or Large.");
	}
}

enum ProjectType
{
	Small,
	Medium,
	Large
}

