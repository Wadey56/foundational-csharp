// Random random = new Random();
// int current = random.Next(1, 11);

// do
// {
//     current = random.Next(0, 10);
//     Console.WriteLine(current);
// } while (current != 7);

// while (current >= 3)
// {
//     Console.WriteLine(current);
//     current = random.Next(1, 11);
// }

// Console.WriteLine($"Last number: {current}");

// do
// {
//     current = random.Next(1, 11);

//     if (current >= 8) continue;

//     Console.WriteLine(current);
// } while (current != 7);

// int heroHP = 10;
// int monsterHP = 10;
// Random random = new Random();

// bool heroAttack = true;

// do
// {
//     int attack = random.Next(1, 11);

//     if (heroAttack)
//     {
//         monsterHP = monsterHP - attack;
//         Console.WriteLine($"Monster was damaged and lost {attack} health and has {monsterHP} health.");
//     }
//     else
//     {
//         heroHP = heroHP - attack;
//         Console.WriteLine($"Hero was damaged and lost {attack} health and has {heroHP} health.");
//     }

//     if (heroHP <= 0)
//     {
//         Console.WriteLine("Monster wins!");
//     }
//     else if (monsterHP <= 0)
//     {
//         Console.WriteLine("Hero wins!");
//     }

//     heroAttack = !heroAttack;

// } while (heroHP > 0 && monsterHP > 0);

/// 
///  Code Project 1
/// 

// bool validNumber = false;
// string? input;

// Console.WriteLine("Please enter a number between 5 and 10: ");

// do
// {
//     input = Console.ReadLine();

//     if (int.TryParse(input, out int result))
//     {
//         if (result >= 5 && result <= 10)
//         {
//             validNumber = true;
//             continue;

//         }
//     }

//     Console.WriteLine("Invalid input! Try again:");

// } while (!validNumber);

// Console.WriteLine("Input accepted!");

/// 
///  Code Project 2
/// 

// bool validRole = false;
// string? input;
// string[] roles = ["administrator", "manager", "user"];

// Console.WriteLine("Please enter your role (Administrator, Manager or User): ");

// do
// {
//     input = Console.ReadLine();

//     foreach (string role in roles)
//     {
//         if (input.Trim().ToLower() == role)
//         {
//             validRole = true;
//             break;
//         }
//     }

//     if (!validRole)
//     {
//         Console.WriteLine("Invalid input! Try again:");

//     }

// } while (!validRole);

// Console.WriteLine("Input accepted!");

/// 
///  Code Project 3
/// 

string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
int stringsCount = myStrings.Length;

string myString = "";
int periodLocation = 0;

for (int i = 0; i < stringsCount; i++)
{
    myString = myStrings[i];
    periodLocation = myString.IndexOf(".");

    string mySentence;

    while (periodLocation != -1)
    {
        mySentence = myString.Remove(periodLocation);

        myString = myString.Substring(periodLocation + 1);
        myString = myString.TrimStart();

        periodLocation = myString.IndexOf(".");

        Console.WriteLine(mySentence);
    }

    mySentence = myString.Trim();
    Console.WriteLine(mySentence);
}