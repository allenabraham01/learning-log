
decimal openingBalance = 500m;
decimal depositAmount = 150m;
decimal withdrawAmount = 400m;
decimal newBalance = openingBalance + depositAmount - withdrawAmount;

Console.WriteLine($"Opening Balance: {openingBalance:C}");
Console.WriteLine($"Desposit: {depositAmount:C}");
Console.WriteLine($"Withdrawal: {withdrawAmount:C}");
Console.WriteLine($"New Balance: {newBalance:C}");

if (newBalance < 0)
{
    Console.WriteLine("Account is overdrawn");
}
else
{
    Console.WriteLine("Account is in credit");
}