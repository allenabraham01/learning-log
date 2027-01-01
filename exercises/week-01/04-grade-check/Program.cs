
Random random = new Random();

int score = random.Next(101);
Console.WriteLine($"Score: {score}");

if (score >= 70)
{
    Console.WriteLine("Distinction");
}
else if (score >= 60)
{
    Console.WriteLine("Merit");
}
else if (score >= 50)
{
    Console.WriteLine("Pass");
}
else
{
    Console.WriteLine("Fail");
}