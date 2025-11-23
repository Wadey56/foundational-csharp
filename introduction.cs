// lesson 1

// Console.WriteLine("Hello, World!");

Console.WriteLine("This is another"); // adds a return after the line
Console.Write("Way of writing"); // doesn't add a return

Console.WriteLine();

Console.WriteLine("This is the first line");
Console.Write("This is the second line");

Console.WriteLine();

// lesson 2

Console.WriteLine('t'); // char literal with sinlge 'quotes'
Console.WriteLine(56); // int literal

Console.WriteLine();

Console.WriteLine(5.6f); // float literal
Console.WriteLine(5.6); // double literal
Console.WriteLine(5.6m); // decimal literal

Console.WriteLine();

Console.WriteLine(true); // bool literal
Console.WriteLine(false);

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