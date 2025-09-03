//2.Design a tip calculator : enter the bill total, tip % and display grand total after adding tip.

//Use the format specifiers to display currency, % symbol.


//take userinput for bill total
// use bill total to get tip amount
//display grand total after adding tip



using System.Globalization;

Console.WriteLine("Enter the bill total: ");
string? billTotalInput = Console.ReadLine();
decimal billTotal = Convert.ToDecimal(billTotalInput);

Console.WriteLine("Enter the tip percentage (e.g., 15 for 15%): ");
string? tipPercentageInput = Console.ReadLine();
decimal tipPercentage = Convert.ToDecimal(tipPercentageInput) / 100;

decimal tipAmount = billTotal * tipPercentage;
decimal grandTotal = billTotal + tipAmount;

Console.WriteLine($"Grand Total: {grandTotal:C}");
/*CultureInfo.CurrentCulture = new CultureInfo("ja-JP");
int grandTotalInYen = (int)Math.Round(grandTotal * 150); // Assuming 1 USD = 150 JPY

Console.WriteLine($"Grand Total: {grandTotalInYen:C}");*/



