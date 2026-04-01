// ============================================================
// C# BASICS - COMPLETE LEARNING GUIDE
// ============================================================
// This file covers fundamental C# concepts in a structured way.
// Each section builds upon previous knowledge.
// Follow the order to understand C# programming step by step.

using System;

// ============================================================
// NAMESPACES
// ============================================================
// A namespace is a container that organizes your code.
// It helps avoid naming conflicts when working with multiple libraries.
// Think of it as a folder that groups related classes together.

namespace HelloWorld
{
    // ============================================================
    // CLASSES
    // ============================================================
    // A class is a blueprint for creating objects.
    // It contains data (variables) and methods (functions) that define behavior.
    // Every executable C# program must have at least one class with a Main method.
    
    class Program
    {
        // ============================================================
        // THE MAIN METHOD
        // ============================================================
        // The Main method is the entry point of every C# application.
        // When you run your program, execution starts here.
        // The code inside the curly braces {} will be executed.
        
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}

// ============================================================
// CONSOLE OUTPUT
// ============================================================
// Console.WriteLine() and Console.Write() are used to display output.
// WriteLine adds a new line after the output.
// Write does not add a new line, so the next output appears on the same line.

// Example: WriteLine() adds a new line after each statement
Console.WriteLine("Hello World!");
Console.WriteLine("I am Learning C#");
Console.WriteLine("It is awesome!");

// You can also perform calculations directly in WriteLine
Console.WriteLine(3 + 3); // Outputs: 6

// Example: Write() keeps output on the same line
Console.Write("Hello World! ");
Console.Write("I will print on the same line.");

// ============================================================
// COMMENTS
// ============================================================
// Comments are used to explain code and make it more readable.
// They are ignored by the compiler and do not affect program execution.
// Use comments to document your code for yourself and other developers.

// Single-line comment: Use two forward slashes //
// This is a comment
Console.WriteLine("Hello World!");

Console.WriteLine("Hello World!");  // You can also add comments at the end of a line

// Multi-line comment: Use /* to start and */ to end
/* 
   This is a multi-line comment.
   You can write multiple lines of explanation here.
   Useful for longer descriptions or temporarily disabling code blocks.
*/
Console.WriteLine("Hello World!");

// ============================================================
// VARIABLES
// ============================================================
// Variables are containers that store data values.
// Each variable has a type that determines what kind of data it can hold.
// You must declare a variable before you can use it.

// Common variable types:
// int    - Stores whole numbers (e.g., 123, -456)
// double - Stores decimal numbers (e.g., 19.99, -3.14)
// char   - Stores single characters (e.g., 'A', 'b')
// string - Stores text (e.g., "Hello World")
// bool   - Stores true or false values

// Syntax: type variableName = value;

// Example: String variable
string myString = "This is a string variable!";
Console.WriteLine(myString);

// Example: Integer variable
int myNum = 15;
Console.WriteLine(myNum);

// You can also declare a variable first, then assign a value later
int myNumber;
myNumber = 15;
Console.WriteLine(myNumber);

// Variables can be reassigned new values
myNumber = 20; // myNumber is now 20
Console.WriteLine(myNumber);

// Example: Declaring multiple variable types
int myInt = 5;
double myDoubleNum = 5.99D;
char myLetter = 'D';
bool myBool = true;
string myText = "Hello";

// ============================================================
// CONSTANTS
// ============================================================
// Constants are variables whose values cannot be changed after assignment.
// Use the 'const' keyword to declare a constant.
// This prevents accidental modification of important values.
// Useful for values like PI, tax rates, or configuration settings.

const int myConstant = 15;
// myConstant = 20; // ERROR: Cannot modify a constant

// Example: Using constants for values that should never change
const double PI = 3.14159;

// ============================================================
// COMBINING TEXT AND VARIABLES
// ============================================================
// You can combine text and variables using the + operator (concatenation).

// Example: Combining string with a variable
string name = "Mohammad";
Console.WriteLine("Hello " + name);

// Example: Combining multiple string variables
string firstName = "Mohammad ";
string lastName = "Ismail";
string fullName = firstName + lastName;
Console.WriteLine(fullName);

// Example: Adding numeric variables (performs mathematical addition)
int x = 5;
int y = 6;
Console.WriteLine(x + y); // Outputs: 11

// ============================================================
// DECLARING MULTIPLE VARIABLES
// ============================================================
// You can declare multiple variables of the same type in one line.

// Example: Declare and initialize multiple variables
int a = 5, b = 6, c = 50;
Console.WriteLine(a + b + c); // Outputs: 61

// Example: Assign the same value to multiple variables
int p, q, r;
p = q = r = 50;
Console.WriteLine(p + q + r); // Outputs: 150

// ============================================================
// VARIABLE NAMING RULES
// ============================================================
// Good variable names make your code easier to understand and maintain.

// GOOD: Descriptive name
int minutesPerHour = 60;

// OK: But not descriptive
int m = 60;

// Rules for naming variables:
// 1. Names can contain letters, digits, and underscores (_)
// 2. Names must begin with a letter or underscore
// 3. Names should start with a lowercase letter (camelCase convention)
// 4. Names cannot contain whitespace
// 5. Names are case-sensitive ("myVar" and "myvar" are different)
// 6. Reserved keywords (like int, double, class) cannot be used as names

// ============================================================
// DATA TYPES
// ============================================================
// A data type specifies the size and type of data a variable can hold.
// Using the correct data type helps avoid errors, saves memory,
// and makes your code more maintainable and readable.

// Example: Different data types
int myInteger = 5;               // Integer (whole number)
double myDouble = 5.99D;         // Floating point number
char myChar = 'D';               // Single character
bool myBoolean = true;           // Boolean (true/false)
string myString = "Hello";       // Text string

// Common Data Types:
// Type     | Size            | Description
// ---------|-----------------|------------------------------------------
// int      | 4 bytes         | Whole numbers from -2,147,483,648 to 2,147,483,647
// long     | 8 bytes         | Larger whole numbers
// float    | 4 bytes         | Decimal numbers (6-7 digits precision)
// double   | 8 bytes         | Decimal numbers (15 digits precision)
// bool     | 1 byte          | True or false values
// char     | 2 bytes         | Single character
// string   | 2 bytes/char    | Sequence of characters

//-------------------------------------------------------------
// INTEGER TYPES
//-------------------------------------------------------------
// Integers store whole numbers without decimals.
// Use 'int' for most whole number needs.
// Use 'long' when the value exceeds the int range.

// Example: int (standard integer type)
int intNum = 100000;
Console.WriteLine(intNum);

// Example: long (for very large numbers)
// Note: End the value with 'L' to indicate it's a long
long longNum = 15000000000L;
Console.WriteLine(longNum);

//-------------------------------------------------------------
// FLOATING POINT TYPES
//-------------------------------------------------------------
// Floating point types store numbers with decimals.
// Use 'float' for smaller precision needs (suffix with 'F')
// Use 'double' for higher precision needs (suffix with 'D')
// Double is generally preferred for most calculations.

// Example: float (lower precision)
float floatNum = 5.75F;
Console.WriteLine(floatNum);

// Example: double (higher precision, recommended)
double doubleNum = 19.99D;
Console.WriteLine(doubleNum);

// Scientific notation: Use 'e' to indicate power of 10
float f1 = 35e3F;    // 35 * 10^3 = 35000
double d1 = 12E4D;   // 12 * 10^4 = 120000
Console.WriteLine(f1);
Console.WriteLine(d1);

//-------------------------------------------------------------
// BOOLEAN TYPE
//-------------------------------------------------------------
// Booleans store one of two values: true or false.
// Used extensively in conditional logic and decision-making.

bool isCSharpFun = true;
bool isFishTasty = false;
Console.WriteLine(isCSharpFun);   // Outputs: True
Console.WriteLine(isFishTasty);   // Outputs: False

//-------------------------------------------------------------
// CHARACTER TYPE
//-------------------------------------------------------------
// The char type stores a single character.
// Characters must be surrounded by single quotes.

char myGrade = 'B';
Console.WriteLine(myGrade);

//-------------------------------------------------------------
// STRING TYPE
//-------------------------------------------------------------
// Strings store sequences of characters (text).
// String values must be surrounded by double quotes.

string greeting = "Hello World";
Console.WriteLine(greeting);

// ============================================================
// TYPE CASTING
// ============================================================
// Type casting converts a value from one data type to another.
// There are two types of casting in C#:

// IMPLICIT CASTING (automatic):
// Converting a smaller type to a larger type
// Order: char -> int -> long -> float -> double

// EXPLICIT CASTING (manual):
// Converting a larger type to a smaller type
// Order: double -> float -> long -> int -> char

//-------------------------------------------------------------
// IMPLICIT CASTING
//-------------------------------------------------------------
// Implicit casting happens automatically when there's no risk of data loss.

int myInt = 9;
double myDouble = myInt;  // Automatic casting: int to double

Console.WriteLine(myInt);      // Outputs: 9
Console.WriteLine(myDouble);   // Outputs: 9

//-------------------------------------------------------------
// EXPLICIT CASTING
//-------------------------------------------------------------
// Explicit casting must be done manually by placing the type in parentheses.
// Use when converting from a larger type to a smaller type.
// Warning: May result in data loss (e.g., decimal part is truncated).

myDouble = 9.78;
myInt = (int)myDouble;  // Manual casting: double to int

Console.WriteLine(myDouble);   // Outputs: 9.78
Console.WriteLine(myInt);      // Outputs: 9 (decimal part lost)

//-------------------------------------------------------------
// TYPE CONVERSION METHODS
//-------------------------------------------------------------
// Built-in methods provide explicit type conversion.
// These methods are safer and more explicit than casting.

myInt = 10;
myDouble = 5.25;
bool myBool = true;

Console.WriteLine(Convert.ToString(myInt));    // Convert int to string
Console.WriteLine(Convert.ToDouble(myInt));    // Convert int to double
Console.WriteLine(Convert.ToInt32(myDouble));  // Convert double to int (5)
Console.WriteLine(Convert.ToString(myBool));   // Convert bool to string

// ============================================================
// USER INPUT
// ============================================================
// Console.ReadLine() reads user input from the keyboard.
// The input is always returned as a string.

Console.Write("Enter username: ");
string userName = Console.ReadLine();
Console.WriteLine("Username is: " + userName);

//-------------------------------------------------------------
// USER INPUT WITH NUMBERS
//-------------------------------------------------------------
// Console.ReadLine() returns a string, so you need to convert it
// to the appropriate numeric type using Convert methods.

Console.Write("Please enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Your age is: " + age);

// Note: Invalid input (e.g., text instead of number) will cause an exception.
// Example error: System.FormatException: 'Input string was not in a correct format.'

// ============================================================
// OPERATORS
// ============================================================
// Operators perform operations on variables and values.

//-------------------------------------------------------------
// ARITHMETIC OPERATORS
//-------------------------------------------------------------
// Arithmetic operators perform mathematical calculations.

// Operator | Name           | Description                        | Example
// ---------|----------------|------------------------------------|---------
// +        | Addition       | Adds two values                    | x + y
// -        | Subtraction    | Subtracts one value from another   | x - y
// *        | Multiplication | Multiplies two values              | x * y
// /        | Division       | Divides one value by another       | x / y
// %        | Modulus        | Returns the division remainder     | x % y
// ++       | Increment      | Increases value by 1               | x++
// --       | Decrement      | Decreases value by 1               | x--

// Example: Using arithmetic operators
int sum1 = 100 + 50;        // 150
int sum2 = sum1 + 250;      // 400
int sum3 = sum2 + sum2;     // 800

//-------------------------------------------------------------
// ASSIGNMENT OPERATORS
//-------------------------------------------------------------
// Assignment operators assign values to variables.
// Many combine arithmetic operations with assignment for convenience.

// Operator | Example  | Same As      | Description
// ---------|----------|--------------|--------------------
// =        | x = 5    | x = 5        | Simple assignment
// +=       | x += 3   | x = x + 3    | Add and assign
// -=       | x -= 3   | x = x - 3    | Subtract and assign
// *=       | x *= 3   | x = x * 3    | Multiply and assign
// /=       | x /= 3   | x = x / 3    | Divide and assign
// %=       | x %= 3   | x = x % 3    | Modulus and assign

// Example: Simple assignment
int num = 10;

// Example: Addition assignment
int value = 5;
value += 3; // value is now 8 (same as value = value + 3)

//-------------------------------------------------------------
// COMPARISON OPERATORS
//-------------------------------------------------------------
// Comparison operators compare two values and return a boolean (true/false).
// These are essential for decision-making in programs.

// Operator | Name                     | Example
// ---------|--------------------------|----------
// ==       | Equal to                 | x == y
// !=       | Not equal                | x != y
// >        | Greater than             | x > y
// <        | Less than                | x < y
// >=       | Greater than or equal to | x >= y
// <=       | Less than or equal to    | x <= y

// Example: Using comparison operators
int compareX = 5;
int compareY = 3;
Console.WriteLine(compareX > compareY); // Outputs: True (5 is greater than 3)

//-------------------------------------------------------------
// LOGICAL OPERATORS
//-------------------------------------------------------------
// Logical operators combine or modify boolean expressions.
// Used to create complex conditions in if statements and loops.

// Operator | Name        | Description                           | Example
// ---------|-------------|---------------------------------------|-------------------
// &&       | Logical AND | True if both statements are true      | x < 5 && x < 10
// ||       | Logical OR  | True if at least one statement is true| x < 5 || x < 4
// !        | Logical NOT | Reverses the boolean value            | !(x < 5 && x < 10)

Console.WriteLine("Logical Operators in C#\n");

// ============================================================
// MATH CLASS
// ============================================================
// The Math class provides methods for mathematical operations.
// All methods are static, so you call them directly on the Math class.

// Math.Max(x, y) - Returns the larger of two values
Console.WriteLine("Max: " + Math.Max(5, 10)); // Outputs: 10

// Math.Min(x, y) - Returns the smaller of two values
Console.WriteLine("Min: " + Math.Min(5, 10)); // Outputs: 5

// Math.Sqrt(x) - Returns the square root of a number
Console.WriteLine("Sqrt: " + Math.Sqrt(64)); // Outputs: 8

// Math.Abs(x) - Returns the absolute (positive) value
Console.WriteLine("Abs: " + Math.Abs(-4.7)); // Outputs: 4.7

// Math.Round(x) - Rounds to the nearest whole number
Console.WriteLine("Round: " + Math.Round(9.99)); // Outputs: 10

// ============================================================
// STRINGS
// ============================================================
// Strings are used to store text (sequences of characters).
// Strings are objects with many useful properties and methods.

// Example: Creating a string
string greetingText = "Hello";
Console.WriteLine(greetingText); // Outputs: Hello

// Strings can contain multiple words
string greetingPhrase = "Nice to meet you!";
Console.WriteLine(greetingPhrase);

//-------------------------------------------------------------
// STRING LENGTH
//-------------------------------------------------------------
// The Length property returns the number of characters in a string.

string textSample = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
Console.WriteLine("The length of the text string is: " + textSample.Length); // Outputs: 26

//-------------------------------------------------------------
// STRING METHODS
//-------------------------------------------------------------
// Strings have many built-in methods for manipulation.

string sampleText = "Hello World";

// ToUpper() - Converts string to uppercase
Console.WriteLine(sampleText.ToUpper());   // Outputs: HELLO WORLD

// ToLower() - Converts string to lowercase
Console.WriteLine(sampleText.ToLower());   // Outputs: hello world

//-------------------------------------------------------------
// STRING CONCATENATION
//-------------------------------------------------------------
// Concatenation combines multiple strings into one.
// Use the + operator or string.Concat() method.

// Example: Concatenation with + operator
string first = "Mohammad ";
string last = "Ismail";
string fullName = first + last;
Console.WriteLine(fullName); // Outputs: Mohammad Ismail

// Example: Concatenation with string.Concat()
fullName = string.Concat(first, last);
Console.WriteLine(fullName);

//-------------------------------------------------------------
// ADDING NUMBERS AND STRINGS
//-------------------------------------------------------------
// WARNING: The + operator behaves differently with numbers and strings.
// Numbers are added mathematically.
// Strings are concatenated (joined together).

// Example: Adding numbers
int numX = 10;
int numY = 20;
int numZ = numX + numY;  // 30 (mathematical addition)

// Example: Adding strings
string strX = "10";
string strY = "20";
string strZ = strX + strY;  // "1020" (string concatenation)

//-------------------------------------------------------------
// STRING INTERPOLATION
//-------------------------------------------------------------
// String interpolation provides a cleaner way to insert variables into strings.
// Use the $ symbol before the string and place variables in curly braces {}.
// Introduced in C# 6.

// Example: String interpolation
string personFirst = "John";
string personLast = "Doe";
string personName = $"My full name is: {personFirst} {personLast}";
Console.WriteLine(personName);

//-------------------------------------------------------------
// ACCESSING STRING CHARACTERS
//-------------------------------------------------------------
// Strings are arrays of characters.
// You can access individual characters using square brackets [].
// String indexes start at 0.

string testString = "Hello";
Console.WriteLine(testString[0]);  // Outputs: H (first character)
Console.WriteLine(testString[1]);  // Outputs: e (second character)

// IndexOf() - Finds the position of a character or substring
Console.WriteLine(testString.IndexOf("e"));  // Outputs: 1

// Substring() - Extracts part of a string starting from an index
string completeName = "Mohammad Ismail";
int charPosition = completeName.IndexOf("I");
string extractedLastName = completeName.Substring(charPosition);
Console.WriteLine(extractedLastName); // Outputs: Ismail

//-------------------------------------------------------------
// ESCAPE CHARACTERS
//-------------------------------------------------------------
// Escape characters allow you to include special characters in strings.
// Use backslash (\) before the special character.

// Common escape characters:
// \'  - Single quote
// \"  - Double quote
// \\  - Backslash
// \n  - New line
// \t  - Tab
// \b  - Backspace

// Example: Using double quotes inside a string
string quotedText = "We are the so-called \"Vikings\" from the north.";
Console.WriteLine(quotedText);

// Example: Single quote
string apostropheText = "It\'s alright.";

// Example: Backslash
string backslashText = "The character \\ is called backslash.";

// ============================================================
// BOOLEANS
// ============================================================
// Booleans represent true or false values.
// Essential for decision-making and controlling program flow.

// Example: Declaring boolean variables
bool isCSharpFun = true;
bool isFishTasty = false;
Console.WriteLine(isCSharpFun);   // Outputs: True
Console.WriteLine(isFishTasty);   // Outputs: False

//-------------------------------------------------------------
// BOOLEAN EXPRESSIONS
//-------------------------------------------------------------
// Boolean expressions evaluate to true or false.
// Commonly used with comparison operators.

// Example: Comparison returning a boolean
int boolX = 10;
int boolY = 9;
Console.WriteLine(boolX > boolY); // Outputs: True (10 is greater than 9)
Console.WriteLine(10 > 9);        // Outputs: True
Console.WriteLine(boolX == 10);   // Outputs: True
Console.WriteLine(10 == 15);      // Outputs: False

//-------------------------------------------------------------
// REAL-WORLD EXAMPLE
//-------------------------------------------------------------
// Booleans are often used to check conditions, like age verification.

int myAge = 25;
int votingAge = 18;
bool canVote = (myAge >= votingAge);
Console.WriteLine(canVote); // Outputs: True

// Using the boolean in an if statement
if (myAge >= votingAge)
{
    Console.WriteLine("Old enough to vote!");
}
else
{
    Console.WriteLine("Not old enough to vote.");
}

// ============================================================
// CONDITIONS AND IF STATEMENTS
// ============================================================
// Conditional statements execute different code based on conditions.
// They allow your program to make decisions.

// Available conditional statements:
// if      - Execute code if condition is true
// else    - Execute code if condition is false
// else if - Test a new condition if the first is false
// switch  - Select one of many code blocks to execute

//-------------------------------------------------------------
// THE IF STATEMENT
//-------------------------------------------------------------
// Executes a block of code if a condition is true.

// Syntax:
// if (condition)
// {
//     // code to execute if condition is true
// }

// Example: Simple if statement
if (20 > 18)
{
    Console.WriteLine("20 is greater than 18");
}

// Example: Using variables in conditions
int condX = 20;
int condY = 18;
if (condX > condY)
{
    Console.WriteLine("x is greater than y");
}

//-------------------------------------------------------------
// THE ELSE STATEMENT
//-------------------------------------------------------------
// Executes a block of code if the condition is false.

// Syntax:
// if (condition)
// {
//     // code if condition is true
// }
// else
// {
//     // code if condition is false
// }

// Example: if-else statement
int time = 20;
if (time < 18)
{
    Console.WriteLine("Good day.");
}
else
{
    Console.WriteLine("Good evening.");
}
// Outputs: Good evening.

//-------------------------------------------------------------
// THE ELSE IF STATEMENT
//-------------------------------------------------------------
// Tests additional conditions if the first condition is false.

// Syntax:
// if (condition1)
// {
//     // code if condition1 is true
// }
// else if (condition2)
// {
//     // code if condition1 is false and condition2 is true
// }
// else
// {
//     // code if both conditions are false
// }

// Example: if-else if-else chain
time = 22;
if (time < 10)
{
    Console.WriteLine("Good morning.");
}
else if (time < 20)
{
    Console.WriteLine("Good day.");
}
else
{
    Console.WriteLine("Good evening.");
}
// Outputs: Good evening.

//-------------------------------------------------------------
// TERNARY OPERATOR (SHORT HAND IF-ELSE)
//-------------------------------------------------------------
// A concise way to write simple if-else statements.
// Consists of three parts: condition, true expression, false expression.

// Syntax: variable = (condition) ? expressionTrue : expressionFalse;

// Example: Traditional if-else
time = 20;
if (time < 18)
{
    Console.WriteLine("Good day.");
}
else
{
    Console.WriteLine("Good evening.");
}

// Example: Same logic using ternary operator
time = 20;
string result = (time < 18) ? "Good day." : "Good evening.";
Console.WriteLine(result);

//-------------------------------------------------------------
// SWITCH STATEMENT
//-------------------------------------------------------------
// Switch statements select one code block from many to execute.
// More readable than long if-else chains when comparing one variable to many values.

// Syntax:
// switch(expression)
// {
//     case value1:
//         // code block
//         break;
//     case value2:
//         // code block
//         break;
//     default:
//         // code block if no case matches
//         break;
// }

// How it works:
// 1. The switch expression is evaluated once
// 2. The value is compared with each case
// 3. If there's a match, the associated code block executes
// 4. The break statement exits the switch block
// 5. The default block executes if no case matches

// Example: Switch statement for weekdays
int day = 4;
switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;
    case 2:
        Console.WriteLine("Tuesday");
        break;
    case 3:
        Console.WriteLine("Wednesday");
        break;
    case 4:
        Console.WriteLine("Thursday");
        break;
    case 5:
        Console.WriteLine("Friday");
        break;
    case 6:
        Console.WriteLine("Saturday");
        break;
    case 7:
        Console.WriteLine("Sunday");
        break;
}
// Outputs: Thursday

// The break keyword:
// - Stops execution of more code inside the switch block
// - Saves execution time by not testing remaining cases
// - Always use break unless you intentionally want fall-through behavior

// The default keyword:
// - Optional, but recommended for handling unexpected values
// - Executes when no case matches

// Example: Using default
day = 4;
switch (day)
{
    case 6:
        Console.WriteLine("Today is Saturday.");
        break;
    case 7:
        Console.WriteLine("Today is Sunday.");
        break;
    default:
        Console.WriteLine("Looking forward to the Weekend.");
        break;
}
// Outputs: Looking forward to the Weekend.

// ============================================================
// LOOPS
// ============================================================
// Loops execute a block of code repeatedly.
// They save time, reduce errors, and make code more readable.
// Use loops when you need to repeat an action multiple times.

//-------------------------------------------------------------
// WHILE LOOP
//-------------------------------------------------------------
// Executes code repeatedly as long as a condition is true.
// The condition is checked before each iteration.

// Syntax:
// while (condition)
// {
//     // code to execute
// }

// Example: While loop
int i = 0;
while (i < 5)
{
    Console.WriteLine(i);
    i++; // Important: Increment to avoid infinite loop
}
// Outputs: 0, 1, 2, 3, 4

//-------------------------------------------------------------
// DO-WHILE LOOP
//-------------------------------------------------------------
// Similar to while loop, but guarantees at least one execution.
// The condition is checked after the code block executes.

// Syntax:
// do
// {
//     // code to execute
// }
// while (condition);

// Example: Do-while loop
i = 0;
do
{
    Console.WriteLine(i);
    i++;
}
while (i < 5);
// Outputs: 0, 1, 2, 3, 4

// Even if the condition is initially false, the code runs once
i = 10;
do
{
    Console.WriteLine("This runs once even though i >= 5");
}
while (i < 5);

//-------------------------------------------------------------
// FOR LOOP
//-------------------------------------------------------------
// Best when you know exactly how many iterations you need.
// More compact than while loops for counter-based iterations.

// Syntax:
// for (initialization; condition; increment)
// {
//     // code to execute
// }

// Parts:
// initialization - Runs once before the loop starts
// condition - Checked before each iteration
// increment - Runs after each iteration

// Example: Basic for loop
for (i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}
// Outputs: 0, 1, 2, 3, 4

// Example: Loop with custom increment
for (i = 0; i <= 10; i = i + 2)
{
    Console.WriteLine(i);
}
// Outputs: 0, 2, 4, 6, 8, 10

//-------------------------------------------------------------
// NESTED LOOPS
//-------------------------------------------------------------
// A loop inside another loop.
// The inner loop completes all iterations for each iteration of the outer loop.

// Example: Basic nested loop
for (i = 1; i <= 2; i++)
{
    Console.WriteLine("Outer: " + i);  // Executes 2 times
    for (int j = 1; j <= 3; j++)
    {
        Console.WriteLine(" Inner: " + j); // Executes 6 times (2 * 3)
    }
}

// Example: Star pattern - Right triangle
Console.WriteLine("==========================");
for (i = 1; i <= 5; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// Example: Star pattern - Inverted triangle
Console.WriteLine("==========================");
for (i = 5; i >= 1; i--)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// Example: Star pattern - Right-aligned triangle
Console.WriteLine("==========================");
int spaces = 4;
for (i = 1; i <= 5; i++)
{
    for (int e = 1; e <= spaces; e++)
    {
        Console.Write(" ");
    }
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
    spaces--;
}

// Example: Star pattern - Inverted right-aligned triangle
Console.WriteLine("==========================");
spaces = 0;
for (i = 5; i >= 1; i--)
{
    for (int e = 1; e <= spaces; e++)
    {
        Console.Write(" ");
    }
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
    spaces++;
}

//-------------------------------------------------------------
// FOREACH LOOP
//-------------------------------------------------------------
// Used to iterate through elements in arrays or collections.
// Simpler and more readable than for loops for this purpose.
// You cannot modify the collection while iterating.

// Syntax:
// foreach (type variable in collection)
// {
//     // code to execute
// }

// Example: Foreach with array
string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
foreach (string car in cars)
{
    Console.WriteLine(car);
}

// ============================================================
// BREAK AND CONTINUE
// ============================================================
// Break and continue alter the flow of loops.

//-------------------------------------------------------------
// BREAK STATEMENT
//-------------------------------------------------------------
// The break statement exits the loop immediately.
// Useful when you've found what you're looking for.

// Example: Break in for loop
for (int i1 = 0; i1 < 10; i1++)
{
    if (i1 == 4)
    {
        break; // Exit loop when i1 equals 4
    }
    Console.WriteLine(i1);
}
// Outputs: 0, 1, 2, 3
//-------------------------------------------------------------
// CONTINUE STATEMENT
//-------------------------------------------------------------
// The continue statement skips the current iteration and moves to the next.
// Useful when you want to skip specific values but continue looping.

// Example: Continue in for loop
for (int i2 = 0; i2 < 10; i2++)
{
    if (i2 == 4)
    {
        continue; // Skip when i2 equals 4
    }
    Console.WriteLine(i2);
}
// Outputs: 0, 1, 2, 3, 5, 6, 7, 8, 9 (4 is skipped)

//-------------------------------------------------------------
// BREAK AND CONTINUE IN WHILE LOOPS
//-------------------------------------------------------------

// Example: Break in while loop
i = 0;
while (i < 10)
{
    Console.WriteLine(i);
    i++;
    if (i == 4)
    {
        break; // Exit when i equals 4
    }
}
// Outputs: 0, 1, 2, 3

// Example: Continue in while loop
i = 0;
while (i < 10)
{
    if (i == 4)
    {
        i++; // Important: Increment before continue to avoid infinite loop
        continue; // Skip printing 4
    }
    Console.WriteLine(i);
    i++;
}
// Outputs: 0, 1, 2, 3, 5, 6, 7, 8, 9

// ============================================================
// ARRAYS
// ============================================================
// Arrays store multiple values of the same type in a single variable.
// Instead of declaring separate variables (car1, car2, car3...),
// you can declare one array to hold all values.

//-------------------------------------------------------------
// CREATING ARRAYS
//-------------------------------------------------------------
// Arrays are declared with square brackets after the type.

// Method 1: Declare and initialize with values
string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };

// Method 2: Declare with specific size, add values later
string[] cars1 = new string[4];

// Method 3: Declare with size and initial values
string[] cars2 = new string[4] { "Volvo", "BMW", "Ford", "Mazda" };

// Method 4: Declare without specifying size (size inferred from values)
string[] cars3 = new string[] { "Volvo", "BMW", "Ford", "Mazda" };

// Method 5: Shorthand (recommended for most cases)
string[] cars4 = { "Volvo", "BMW", "Ford", "Mazda" };

// Example: Integer array
int[] myNumbers = { 10, 20, 30, 40 };

//-------------------------------------------------------------
// ACCESSING ARRAY ELEMENTS
//-------------------------------------------------------------
// Access elements using their index (position) in square brackets.
// Array indexes start at 0 (first element is at index 0).

// Example: Access first element
Console.WriteLine(cars[0]); // Outputs: Volvo

// Index reference:
// cars[0] = "Volvo"  (first element)
// cars[1] = "BMW"    (second element)
// cars[2] = "Ford"   (third element)
// cars[3] = "Mazda"  (fourth element)

//-------------------------------------------------------------
// MODIFYING ARRAY ELEMENTS
//-------------------------------------------------------------
// Change an element's value by assigning a new value to that index.

cars[0] = "Opel";
Console.WriteLine(cars[0]); // Outputs: Opel (changed from Volvo)

//-------------------------------------------------------------
// ARRAY LENGTH
//-------------------------------------------------------------
// The Length property returns the number of elements in the array.

Console.WriteLine(cars.Length); // Outputs: 4

//-------------------------------------------------------------
// LOOPING THROUGH ARRAYS
//-------------------------------------------------------------

// Method 1: Using for loop with Length property
for (int idx = 0; idx < cars.Length; idx++)
{
    Console.WriteLine(cars[idx]);
}

// Method 2: Using foreach loop (simpler, more readable)
foreach (string car in cars)
{
    Console.WriteLine(car);
}

// Comparison:
// - for loop: More control, can access index, can modify array
// - foreach loop: Simpler syntax, more readable, cannot modify array

//-------------------------------------------------------------
// ARRAY METHODS
//-------------------------------------------------------------
// Arrays have built-in methods for common operations.

// Sort() - Sorts array in ascending order (alphabetically or numerically)
string[] sortCars = { "Volvo", "BMW", "Ford", "Mazda" };
Array.Sort(sortCars);
foreach (string car in sortCars)
{
    Console.WriteLine(car);
}
// Outputs: BMW, Ford, Mazda, Volvo

// Example: Sorting integers
int[] numbers = { 5, 1, 8, 9 };
Array.Sort(numbers);
foreach (int num in numbers)
{
    Console.WriteLine(num);
}
// Outputs: 1, 5, 8, 9

//-------------------------------------------------------------
// SYSTEM.LINQ NAMESPACE METHODS
//-------------------------------------------------------------
// Additional useful methods available when using System.Linq.
// These methods work on arrays and collections.

using System.Linq;

int[] analyzeNumbers = { 5, 1, 8, 9 };
Console.WriteLine(analyzeNumbers.Max());  // Returns: 9 (largest value)
Console.WriteLine(analyzeNumbers.Min());  // Returns: 1 (smallest value)
Console.WriteLine(analyzeNumbers.Sum());  // Returns: 23 (sum of all elements)

//-------------------------------------------------------------
// MULTIDIMENSIONAL ARRAYS
//-------------------------------------------------------------
// Multidimensional arrays store data in a table-like format (rows and columns).
// Also called 2D arrays.
// Useful for representing matrices, game boards, or tabular data.

// Syntax: Use a comma inside square brackets [,]
int[,] matrix = { { 1, 4, 2 }, { 3, 6, 8 } };

// Visual representation:
//     Column 0  Column 1  Column 2
// Row 0    1        4        2
// Row 1    3        6        8

//-------------------------------------------------------------
// ACCESSING 2D ARRAY ELEMENTS
//-------------------------------------------------------------
// Access elements using two indexes: [row, column]

Console.WriteLine(matrix[0, 0]); // Outputs: 1 (row 0, column 0)
Console.WriteLine(matrix[0, 1]); // Outputs: 4 (row 0, column 1)
Console.WriteLine(matrix[1, 2]); // Outputs: 8 (row 1, column 2)

//-------------------------------------------------------------
// MODIFYING 2D ARRAY ELEMENTS
//-------------------------------------------------------------

matrix[0, 0] = 5;  // Change first element from 1 to 5
Console.WriteLine(matrix[0, 0]); // Outputs: 5

//-------------------------------------------------------------
// LOOPING THROUGH 2D ARRAYS
//-------------------------------------------------------------

// Method 1: Using foreach (simplest)
Console.WriteLine("===============");
foreach (int element in matrix)
{
    Console.WriteLine(element);
}
// Outputs all elements: 5, 4, 2, 3, 6, 8

// Method 2: Using nested for loops (more control)
// GetLength(0) returns number of rows
// GetLength(1) returns number of columns
for (int row = 0; row < matrix.GetLength(0); row++)
{
    for (int col = 0; col < matrix.GetLength(1); col++)
    {
        Console.WriteLine(matrix[row, col]);
    }
}

// Note: For 3D arrays, use [,,] with three commas
// Example: int[,,] threeDArray;

// ============================================================
// METHODS (FUNCTIONS)
// ============================================================
// Methods are reusable blocks of code that perform specific tasks.
// They help organize code and avoid repetition.
// When you need to perform the same action multiple times,
// define it once as a method and call it whenever needed.

//-------------------------------------------------------------
// CREATING AND CALLING METHODS
//-------------------------------------------------------------
// Methods are defined inside a class.
// Use the 'static' keyword for methods that belong to the class itself.
// Use 'void' when the method doesn't return a value.

// Syntax:
// static returnType MethodName(parameters)
// {
//     // code to execute
// }

// Example: Simple method
class ProgramExample
{
    static void MyMethod()
    {
        Console.WriteLine("I just got executed!");
    }

    static void Main(string[] args)
    {
        MyMethod(); // Call the method
        MyMethod(); // Can call multiple times
        MyMethod();
    }
}
// Outputs "I just got executed!" three times

// Naming convention: Method names should start with an uppercase letter
// This makes code more readable and follows C# standards.

//-------------------------------------------------------------
// METHOD PARAMETERS
//-------------------------------------------------------------
// Parameters allow you to pass data into methods.
// They act as variables inside the method.
// Define parameters in parentheses after the method name.

// Example: Method with one parameter
static void GreetPerson(string firstName)
{
    Console.WriteLine(firstName + " Refsnes");
}

static void MainExample1(string[] args)
{
    GreetPerson("Liam");   // Outputs: Liam Refsnes
    GreetPerson("Jenny");  // Outputs: Jenny Refsnes
    GreetPerson("Anja");   // Outputs: Anja Refsnes
}

//-------------------------------------------------------------
// MULTIPLE PARAMETERS
//-------------------------------------------------------------
// Methods can accept multiple parameters, separated by commas.
// When calling the method, provide arguments in the same order.

// Example: Method with multiple parameters
static void PrintPersonInfo(string name, int age)
{
    Console.WriteLine(name + " is " + age);
}

static void MainExample2(string[] args)
{
    PrintPersonInfo("Liam", 5);    // Outputs: Liam is 5
    PrintPersonInfo("Jenny", 8);   // Outputs: Jenny is 8
    PrintPersonInfo("Anja", 31);   // Outputs: Anja is 31
}

// Important notes:
// - Parameters are the variables in the method definition
// - Arguments are the actual values passed when calling the method
// - The number and order of arguments must match the parameters

//-------------------------------------------------------------
// DEFAULT PARAMETER VALUES
//-------------------------------------------------------------
// You can provide default values for parameters.
// If no argument is provided, the default value is used.
// Parameters with defaults are called "optional parameters".

// Example: Method with default parameter
static void PrintCountry(string country = "Norway")
{
    Console.WriteLine(country);
}

static void MainExample3(string[] args)
{
    PrintCountry("Sweden"); // Outputs: Sweden (uses provided argument)
    PrintCountry("India");  // Outputs: India
    PrintCountry();         // Outputs: Norway (uses default value)
    PrintCountry("USA");    // Outputs: USA
}

//-------------------------------------------------------------
// RETURN VALUES
//-------------------------------------------------------------
// Methods can return values using the 'return' keyword.
// Change 'void' to the type of value you want to return.
// The method stops executing when it reaches a return statement.

// Example: Method that returns an int
static int AddFive(int number)
{
    return 5 + number;
}

static void MainExample4(string[] args)
{
    Console.WriteLine(AddFive(3)); // Outputs: 8
}

// Example: Method with multiple parameters returning a value
static int AddNumbers(int num1, int num2)
{
    return num1 + num2;
}

static void MainExample5(string[] args)
{
    Console.WriteLine(AddNumbers(5, 3)); // Outputs: 8
    
    // Best practice: Store the result in a variable
    int sum = AddNumbers(5, 3);
    Console.WriteLine(sum); // Outputs: 8
}

//-------------------------------------------------------------
// NAMED ARGUMENTS
//-------------------------------------------------------------
// Named arguments allow you to specify parameter names when calling methods.
// This makes code more readable and allows arguments in any order.

// Example: Method with multiple parameters
static void DescribeChildren(string child1, string child2, string child3)
{
    Console.WriteLine("The youngest child is: " + child3);
}

static void MainExample6(string[] args)
{
    // Using named arguments (order doesn't matter)
    DescribeChildren(child3: "John", child1: "Liam", child2: "Jenny");
    // Outputs: The youngest child is: John
}

//-------------------------------------------------------------
// METHOD OVERLOADING
//-------------------------------------------------------------
// Method overloading allows multiple methods with the same name
// but different parameters (different types or number of parameters).
// The compiler chooses the correct method based on the arguments provided.

// Without overloading (not recommended):
static int AddIntegers(int x, int y)
{
    return x + y;
}

static double AddDoubles(double x, double y)
{
    return x + y;
}

// With overloading (recommended):
// Multiple methods with the same name but different parameter types
static int Add(int x, int y)
{
    return x + y;
}

static double Add(double x, double y)
{
    return x + y;
}

static void MainExample7(string[] args)
{
    int intSum = Add(8, 5);           // Calls the int version
    double doubleSum = Add(4.3, 6.26); // Calls the double version
    
    Console.WriteLine("Int: " + intSum);       // Outputs: Int: 13
    Console.WriteLine("Double: " + doubleSum); // Outputs: Double: 10.56
}

// Benefits of method overloading:
// - Cleaner code (one method name for similar operations)
// - Easier to remember and use
// - More flexible and maintainable

// ============================================================
// END OF C# BASICS GUIDE
// ============================================================
// This file covered fundamental C# concepts:
// - Basic syntax and structure
// - Data types and variables
// - Operators and expressions
// - Control flow (if, switch, loops)
// - Arrays and collections
// - Methods and functions
//
// Practice these concepts to build a strong foundation in C# programming.
// As you progress, you'll learn about classes, objects, inheritance,
// and other advanced topics that build upon these basics.
// ============================================================