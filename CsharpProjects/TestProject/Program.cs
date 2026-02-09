// // See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, C#!");

// // Random dice = new Random();
// // int roll = dice.Next(1, 7);
// // Console.WriteLine($"You rolled a {roll}");

// Random dice = new Random();
// int roll1 = dice.Next();
// int roll2 = dice.Next(101);
// int roll3 = dice.Next(50, 101);

// Console.WriteLine($"First roll: {roll1}");
// Console.WriteLine($"Second roll: {roll2}");
// Console.WriteLine($"Third roll: {roll3}");

// int firstValue = 500;
// int secondValue = 600;
// int largerValue = System.Math.Max(firstValue, secondValue);

// Console.WriteLine(largerValue);

// Random dice = new Random();

// int roll1 = dice.Next(1, 7);
// int roll2 = dice.Next(1, 7);
// int roll3 = dice.Next(1, 7);

// roll1 = 6;
// roll2 = 6;
// roll3 = 6;

// int total = roll1 + roll2 + roll3;

// Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

// // rolling doubles bonus
// if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
// {
//     // rolling tripples bonus
//     if ((roll1 == roll2) && (roll2 == roll3))
//     {
//         Console.WriteLine("You rolled triples! +6 bonus to total!");
//         total += 6;
//     }
//     else
//     {
//         Console.WriteLine("You rolled doubles! +2 bonus to total!");
//         total += 2;
//     }
// }

// if (total >= 16)
// {
//     Console.WriteLine("You win a new car!");
// }
// else if (total >= 10)
// {
//     Console.WriteLine("You win a new laptop!");
// }
// else if (total == 7)
// {
//     Console.WriteLine("You win a trip for two!");
// }
// else
// {
//     Console.WriteLine("You win a kitten!");
// }

// Random random = new Random();
// int daysUntilExpiration = random.Next(12);
// int discountPercentage = 0;

// // Your code goes here

// if (daysUntilExpiration <= 10)
// {
//     if (daysUntilExpiration <= 5)
//     {
//         discountPercentage = 10;

//         if (daysUntilExpiration <= 1)
//         {
//             discountPercentage = 20;
//             if (daysUntilExpiration == 0)
//             {
//                 Console.WriteLine("Your subscription has expired.");

//             }
//             else
//             {
//                 Console.WriteLine("Your subscription expires within a day!");
//                 Console.WriteLine($"Renew now and save {discountPercentage}%!");
//             }
//         }
//         else
//         {
//             Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days.");
//             Console.WriteLine($"Renew now and save {discountPercentage}%!");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Your subscription will expire soon. Renew now!");
//     }
// }

// Console.WriteLine("a" == "a");
// Console.WriteLine("a" == "A");
// Console.WriteLine(1 == 2);

// string myValue = "a";
// Console.WriteLine(myValue == "a");

// string value1 = " a";
// string value2 = "A";
// Console.WriteLine(value1.Trim().ToLower() == value2.Trim().ToLower());

// Console.WriteLine("a" != "a");
// Console.WriteLine("a" != "A");
// Console.WriteLine(1 != 2);

// string myValue = "a";
// Console.WriteLine(myValue != "a");

// string pangram = "The quick brown fox jumps over the lazy dog.";
// Console.WriteLine(pangram.Contains("fox"));
// Console.WriteLine(pangram.Contains("cow"));

// int saleAmount = 1001;
// int discount = saleAmount > 1000 ? 100 : 50;
// Console.WriteLine($"Discount: {discount}");

// int saleAmount = 1001;
// Console.WriteLine($"Discount: {(saleAmount > 1000 ? 100 : 50)}");

// Random coin = new Random();
// int coinFace = coin.Next(2);
// Console.WriteLine($"{(coinFace == 0 ? "Heads" : "Tails")}");

// string permission = "Admin|Manager";
// int level = 30;

// if (permission.Contains("Admin"))
// {
//     Console.WriteLine($"{(level > 55 ? "Welcome, Super Admin user." : "Welcome, Admin user.")}");
// }
// else if (permission.Contains("Manager"))
// {
//     Console.WriteLine($"{(level >= 20 ? "Contact an Admin for access." : "You do not have sufficient privileges.")}");
// }
// else
// {
//     Console.WriteLine("You do not have sufficient privileges.");
// }

// bool flag = true;
// if (flag)
// {
//     int value = 10;
//     Console.WriteLine($"Inside the code block: {value}");
// }
// Console.WriteLine($"Outside the code block: {value}");

// bool flag = true;
// if (flag)
//     Console.WriteLine(flag);

int[] numbers = [4, 8, 15, 16, 23, 42];
int total = 0;
bool found = false;

foreach (int number in numbers)
{
    total += number;
    if (number == 42)
        found = true;
}

if (found)
    Console.WriteLine("Set contains 42");

Console.WriteLine($"Total: {total}");