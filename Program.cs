Console.WriteLine("It is urgent that you complete this form!\n");
Console.WriteLine("Payable to: Cash");
Console.Write("Enter donation amount (Dollars, and—SINCE we are a hurting lot—do round up). Please be VERY generous. Proceeds got to a randomly chosen starving software developer, who is also in torment from bullying by AI.\t");

double nice = 0.00;
bool isAllGood = false;

while (!isAllGood)
{
    Console.WriteLine("$ ");
    string moMoney = Console.ReadLine();
    
    isAllGood = double.TryParse(moMoney, out nice);

    if (!isAllGood)
    {
        Console.WriteLine("USD. Try again.");
    }
}

Console.WriteLine("One hundred and 95/100 Dollars (in case you need help)");