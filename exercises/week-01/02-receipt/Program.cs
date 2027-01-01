string item = "Book";
int quantity = 3;
decimal price = 12.50m;

decimal total = quantity * price; 

Console.WriteLine($"Item: {item}");
Console.WriteLine($"{quantity} * {price} = {total:C}");
