// lesson 1 - Write your first C# Code

// Console.WriteLine("Hello, World!");

Console.WriteLine("This is another"); // adds a return after the line
Console.Write("Way of writing"); // doesn't add a return

Console.WriteLine();

Console.WriteLine("This is the first line");
Console.Write("This is the second line");

Console.WriteLine();

Console.WriteLine('t'); // char literal with sinlge 'quotes'
Console.WriteLine(56); // int literal

Console.WriteLine();

Console.WriteLine(5.6f); // float literal
Console.WriteLine(5.6); // double literal
Console.WriteLine(5.6m); // decimal literal

Console.WriteLine();

Console.WriteLine(true); // bool literal
Console.WriteLine(false);

// lesson 2 - Store and Retrieve Data

string firstName; // variable declaration (data type required)
firstName = "John"; // variable assignment
Console.WriteLine(firstName);
firstName = "Jane";
Console.WriteLine(firstName);

string lastName = "Doe"; // variable declaration and assignment (initialisation)
Console.WriteLine(lastName);

// var works slightly different in C# to other languages
// var provides opportunity for implicit type inference (we do not need to provide a data type)
// we have to use this as an initialisation so the complier can infer the data type ahead of time
var age = 20;  // var used rather than int and given a value

string name = "Bob";
int messages = 3;
decimal temperature = 34.4m;

Console.Write("Hello, ");
Console.Write(name);
Console.Write("! You have ");
Console.Write(messages);
Console.Write(" messages in your inbox. ");
Console.Write("The temperature is ");
Console.Write(temperature);
Console.WriteLine(" degrees celsius.");

// lesson 3 - Perform Basic String Formatting

Console.Write("Hello\nWorld\n"); // newline escape sequence
Console.Write("Hello\tWorld\n"); // tab escape sequence
Console.Write("Hello\\World\n"); // backslash escape sequence
Console.Write("Hello\"World\n"); // double quote escape sequence

Console.WriteLine(@"This is a verbatim string.

All white space and backslashes \ are preserved.");

Console.WriteLine("Hello" + name); // string concatenation

Console.WriteLine($"Hello {name}"); // string interpolation

Console.WriteLine($@"Hello
{name}"); // verbatim string interpolation

string projectName = "ACME";
string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

Console.WriteLine($@"View English Output:
    c:\Excercise\{projectName}\data.txt");

Console.WriteLine($@"{russianMessage}:
    c:\Excercise\{projectName}\ru-RU\data.txt");

// lesson 4 - Perform Basic Operations

int firstNumber = 3;
int secondNumber = 4;
Console.WriteLine(firstNumber + secondNumber); // basic addition

Console.WriteLine(name + secondNumber); // concat takes over for strings
Console.WriteLine(name + firstNumber + secondNumber); // concat takes over for strings

Console.WriteLine(name + (firstNumber + secondNumber)); // operand works in brackets and then concat

int sum = 7 + 5;
int difference = 7 - 5;
int product = 7 * 5;
decimal quotient = 7m / 5; // decimal delclaration required where result is a decimal
// at least one of the operands is required to be a decimal to operation properly

Console.WriteLine("Sum: " + sum);
Console.WriteLine("Difference: " + difference);
Console.WriteLine("Product: " + product);
Console.WriteLine("Quotient: " + quotient);

Console.WriteLine(firstNumber / (decimal)secondNumber); // cast an int to decimal

Console.WriteLine($"Modulus of 200 / 5 : {200 % 5}"); // modulus for remainder
Console.WriteLine($"Modulus of 7 / 5 : {7 % 5}");

// incremential operators
firstNumber++;
firstNumber += 1;
firstNumber -= 1;
firstNumber *= 2;
firstNumber /= 2;
firstNumber %= 2;

// position of the ++ and -- operator is important

firstNumber++;
// postfix operator is after the variable
// the increment is executed after the variable is retreieved

++firstNumber;
// prefix operator is before the variable
// the increment is executed before the variable is retreieved

int fahrenheit = 94;

decimal celsius = (fahrenheit - 32) * (5m / 9m);
Console.WriteLine($"The temperature in Celsius is: {celsius}");
