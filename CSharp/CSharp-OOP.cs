// ============================================================
// C# OOP - COMPLETE LEARNING GUIDE
// ============================================================
// This file covers Object-Oriented Programming concepts in C#. 
// It builds upon the C# Basics guide and follows the same structure. 
// Each section assumes you understand variables, loops, methods, and arrays. 
// Follow the order to understand OOP step by step. 

using System;

// ============================================================
// INTRODUCTION TO OOP
// ============================================================
// Object-Oriented Programming (OOP) is a programming paradigm
// that organizes code around "objects" rather than functions and logic.
// Objects represent real-world things with properties and behaviors. 
//
// Why use OOP? 
// - Code reusability:  Write once, use many times
// - Modularity: Break complex problems into smaller pieces
// - Maintainability:  Easier to update and fix code
// - Scalability:  Easier to grow and extend programs
//
// The four main pillars of OOP: 
// 1. Encapsulation - Bundling data and methods together
// 2. Inheritance - Creating new classes from existing ones
// 3. Polymorphism - One interface, multiple implementations
// 4. Abstraction - Hiding complex details, showing only essentials

// ============================================================
// CLASSES AND OBJECTS
// ============================================================
// A class is a blueprint or template for creating objects. 
// An object is an instance of a class - a concrete thing created from the blueprint. 
//
// Think of it this way:
// - Class = Blueprint for a car (design specifications)
// - Object = Actual car you can drive (built from the blueprint)
//
// In the Basics guide, you learned about methods inside the Program class.
// Now you'll create your own custom classes. 

//-------------------------------------------------------------
// CREATING A CLASS
//-------------------------------------------------------------
// Use the 'class' keyword followed by the class name. 
// Class names should start with an uppercase letter (PascalCase).

// Example:  A simple Car class
class Car
{
    // Class members go here (fields, properties, methods)
}

//-------------------------------------------------------------
// CREATING OBJECTS
//-------------------------------------------------------------
// Use the 'new' keyword to create an object from a class.
//! This process is called "instantiation". 

//> Syntax: ClassName objectName = new ClassName();

class CarExample
{
    static void Main(string[] args)
    {
        // Creating an object (instance) of the Car class
        Car myCar = new Car();
        
        // You can create multiple objects from the same class
        Car neighborCar = new Car();
        Car friendCar = new Car();
        
        // Each object is independent and has its own data
    }
}

// ============================================================
// FIELDS
// ============================================================
// Fields are variables that belong to a class. 
// They store data about the object (its characteristics or state).
// In the Basics guide, you declared variables inside methods.
// Fields are declared inside the class but outside any method. 

//-------------------------------------------------------------
// DECLARING FIELDS
//-------------------------------------------------------------
// Fields can have different data types (int, string, bool, etc.)
// just like the variables you learned in the Basics guide. 

class CarWithFields
{
    // Fields - store data about the car
    string color = "red";     // The car's color
    int maxSpeed = 200;       // Maximum speed in km/h
    string brand;             // Brand (no initial value)
    int year;                 // Manufacturing year
}

//-------------------------------------------------------------
// ACCESSING FIELDS
//-------------------------------------------------------------
// Access an object's fields using the dot (.) operator.
// Syntax: objectName.fieldName

class CarFieldAccess
{
    string color = "red";
    int maxSpeed = 200;
    
    static void Main(string[] args)
    {
        // Create an object
        CarFieldAccess myCar = new CarFieldAccess();
        
        // Access and print field values
        Console.WriteLine(myCar.color);    // Outputs: red
        Console.WriteLine(myCar. maxSpeed); // Outputs: 200
    }
}

//-------------------------------------------------------------
// MODIFYING FIELDS
//-------------------------------------------------------------
// You can change field values using the assignment operator (=).
// This works just like modifying variables in the Basics guide.

class CarFieldModify
{
    string color = "red";
    
    static void Main(string[] args)
    {
        CarFieldModify myCar = new CarFieldModify();
        
        Console.WriteLine(myCar.color);  // Outputs: red
        
        myCar.color = "blue";            // Modify the field
        Console.WriteLine(myCar. color);  // Outputs: blue
    }
}

//-------------------------------------------------------------
// MULTIPLE OBJECTS WITH DIFFERENT VALUES
//-------------------------------------------------------------
// Each object has its own copy of the fields. 
// Changing one object's field doesn't affect other objects.

class CarMultipleObjects
{
    string color = "red";
    int maxSpeed = 200;
    
    static void Main(string[] args)
    {
        // Create two car objects
        CarMultipleObjects car1 = new CarMultipleObjects();
        CarMultipleObjects car2 = new CarMultipleObjects();
        
        // Modify car1's color
        car1.color = "white";
        
        // Each object maintains its own values
        Console.WriteLine(car1.color);  // Outputs: white
        Console.WriteLine(car2.color);  // Outputs: red (unchanged)
    }
}

// ============================================================
// METHODS IN CLASSES
// ============================================================
// In the Basics guide, you learned about methods (functions).
// Methods in classes define the behaviors or actions of an object.
// They can access and modify the object's fields. 

//-------------------------------------------------------------
// DEFINING CLASS METHODS
//-------------------------------------------------------------
// Methods are defined inside the class. 
// Non-static methods can access the object's fields directly. 

class CarWithMethods
{
    string color = "red";
    int speed = 0;
    
    // Method to display car information
    public void DisplayInfo()
    {
        Console.WriteLine("Color: " + color);
        Console.WriteLine("Current Speed: " + speed);
    }
    
    // Method to accelerate the car
    public void Accelerate(int amount)
    {
        speed = speed + amount;
        Console.WriteLine("Speed increased to: " + speed);
    }
    
    // Method to brake
    public void Brake()
    {
        speed = 0;
        Console.WriteLine("Car stopped.");
    }
}

//-------------------------------------------------------------
// CALLING CLASS METHODS
//-------------------------------------------------------------
// Call methods on objects using the dot (.) operator.
// Just like calling Console.WriteLine() in the Basics guide. 

class CarMethodCall
{
    string color = "red";
    int speed = 0;
    
    public void DisplayInfo()
    {
        Console.WriteLine("Color: " + color + ", Speed: " + speed);
    }
    
    public void Accelerate(int amount)
    {
        speed = speed + amount;
    }
    
    static void Main(string[] args)
    {
        CarMethodCall myCar = new CarMethodCall();
        
        myCar.DisplayInfo();    // Outputs: Color: red, Speed:  0
        myCar.Accelerate(50);   // Increase speed by 50
        myCar. DisplayInfo();    // Outputs: Color:  red, Speed: 50
        myCar. Accelerate(30);   // Increase speed by 30
        myCar.DisplayInfo();    // Outputs: Color: red, Speed: 80
    }
}

// ============================================================
// CONSTRUCTORS
// ============================================================
// A constructor is a special method that runs when you create an object.
// It initializes the object's fields with starting values. 
// Constructors have the same name as the class and no return type. 
//
// Why use constructors? 
// - Ensure objects start with valid data
// - Set up required values when creating an object
// - Avoid forgetting to initialize important fields

//-------------------------------------------------------------
// DEFAULT CONSTRUCTOR
//-------------------------------------------------------------
// If you don't define a constructor, C# provides a default one. 
// The default constructor takes no parameters and does nothing special.

class CarDefaultConstructor
{
    string color;
    int year;
    
    // C# automatically provides:  public CarDefaultConstructor() { }
    
    static void Main(string[] args)
    {
        CarDefaultConstructor myCar = new CarDefaultConstructor();
        // Fields have default values:  color = null, year = 0
    }
}

//-------------------------------------------------------------
// CUSTOM CONSTRUCTOR
//-------------------------------------------------------------
// Define your own constructor to set initial values.
// Constructor parameters work like method parameters from the Basics guide. 

class CarCustomConstructor
{
    string color;
    int year;
    string brand;
    
    // Custom constructor with parameters
    public CarCustomConstructor(string carColor, int carYear, string carBrand)
    {
        color = carColor;
        year = carYear;
        brand = carBrand;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine(year + " " + brand + " - " + color);
    }
    
    static void Main(string[] args)
    {
        // Create object using the constructor
        CarCustomConstructor myCar = new CarCustomConstructor("red", 2024, "Toyota");
        myCar.DisplayInfo();  // Outputs: 2024 Toyota - red
        
        CarCustomConstructor friendCar = new CarCustomConstructor("blue", 2023, "Honda");
        friendCar.DisplayInfo();  // Outputs: 2023 Honda - blue
    }
}

//-------------------------------------------------------------
// CONSTRUCTOR OVERLOADING
//-------------------------------------------------------------
// Like method overloading from the Basics guide, you can have
// multiple constructors with different parameters.

class CarConstructorOverload
{
    string color;
    int year;
    string brand;
    
    // Constructor with all parameters
    public CarConstructorOverload(string carColor, int carYear, string carBrand)
    {
        color = carColor;
        year = carYear;
        brand = carBrand;
    }
    
    // Constructor with only brand (other fields get defaults)
    public CarConstructorOverload(string carBrand)
    {
        color = "white";  // Default color
        year = 2024;      // Default year
        brand = carBrand;
    }
    
    // Constructor with no parameters
    public CarConstructorOverload()
    {
        color = "black";
        year = 2024;
        brand = "Unknown";
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine(year + " " + brand + " - " + color);
    }
    
    static void Main(string[] args)
    {
        CarConstructorOverload car1 = new CarConstructorOverload("red", 2023, "BMW");
        CarConstructorOverload car2 = new CarConstructorOverload("Ford");
        CarConstructorOverload car3 = new CarConstructorOverload();
        
        car1.DisplayInfo();  // Outputs: 2023 BMW - red
        car2.DisplayInfo();  // Outputs: 2024 Ford - white
        car3.DisplayInfo();  // Outputs: 2024 Unknown - black
    }
}

// ============================================================
// THE THIS KEYWORD
// ============================================================
// The 'this' keyword refers to the current object.
// It's useful when parameter names match field names. 
// 'this. fieldName' clearly refers to the field, not the parameter.

class CarThisKeyword
{
    string color;
    int year;
    
    // Without 'this', there's ambiguity
    // The parameter 'color' shadows the field 'color'
    public CarThisKeyword(string color, int year)
    {
        // 'this.color' = the field, 'color' = the parameter
        this.color = color;
        this.year = year;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine("Color: " + this.color);  // 'this' is optional here
        Console.WriteLine("Year: " + year);         // Works without 'this' too
    }
    
    static void Main(string[] args)
    {
        CarThisKeyword myCar = new CarThisKeyword("green", 2025);
        myCar.DisplayInfo();
    }
}

// ============================================================
// ACCESS MODIFIERS
// ============================================================
// Access modifiers control who can access classes, fields, and methods. 
// They are fundamental to encapsulation (hiding internal details).
//
// Modifier    | Description
// ------------|--------------------------------------------------
// public      | Accessible from anywhere
// private     | Accessible only within the same class
// protected   | Accessible within the class and its subclasses
// internal    | Accessible within the same assembly (project)

//-------------------------------------------------------------
// PUBLIC VS PRIVATE
//-------------------------------------------------------------
// Use 'private' to hide implementation details.
// Use 'public' for things other code needs to access.

class BankAccount
{
    // Private field - can only be accessed inside this class
    private double balance = 0;
    
    // Private field for account number
    private string accountNumber;
    
    // Public constructor - can be called from anywhere
    public BankAccount(string accNum)
    {
        accountNumber = accNum;
    }
    
    // Public method - provides controlled access to balance
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance = balance + amount;
            Console.WriteLine("Deposited: $" + amount);
        }
    }
    
    // Public method to withdraw with validation
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance = balance - amount;
            Console.WriteLine("Withdrew: $" + amount);
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
    }
    
    // Public method to check balance (read-only access)
    public double GetBalance()
    {
        return balance;
    }
    
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("12345");
        
        account.Deposit(100);
        account.Withdraw(30);
        Console.WriteLine("Balance: $" + account.GetBalance());  // Outputs: 70
        
        // account.balance = 1000000;  // ERROR:  'balance' is private
        // This protects the balance from being set to invalid values
    }
}

// ============================================================
// PROPERTIES
// ============================================================
// Properties provide controlled access to private fields.
// They combine the safety of private fields with the convenience of public access.
// Properties use 'get' and 'set' accessors. 
//
// Why use properties instead of public fields?
// - Validation: Check values before setting
// - Read-only: Allow reading but not writing
// - Calculated values: Compute values on the fly
// - Future flexibility: Change implementation without breaking code

//-------------------------------------------------------------
// FULL PROPERTY SYNTAX
//-------------------------------------------------------------
// A property has a private field (backing field) and accessors. 

class Person
{
    // Private backing field
    private string name;
    
    // Public property with get and set accessors
    public string Name
    {
        get { return name; }              // Called when reading the property
        set { name = value; }             // Called when setting the property
                                          // 'value' is the assigned value
    }
    
    static void Main(string[] args)
    {
        Person person = new Person();
        
        person.Name = "Mohammad";        // Calls the 'set' accessor
        Console.WriteLine(person.Name);  // Calls the 'get' accessor
        // Outputs: Mohammad
    }
}

//-------------------------------------------------------------
// PROPERTY WITH VALIDATION
//-------------------------------------------------------------
// Add logic in the 'set' accessor to validate data. 

class PersonWithValidation
{
    private int age;
    
    public int Age
    {
        get { return age; }
        set
        {
            // Validate:  age must be between 0 and 150
            if (value >= 0 && value <= 150)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Invalid age. Must be 0-150.");
            }
        }
    }
    
    static void Main(string[] args)
    {
        PersonWithValidation person = new PersonWithValidation();
        
        person.Age = 25;
        Console.WriteLine("Age: " + person.Age);  // Outputs: Age:  25
        
        person.Age = -5;  // Outputs: Invalid age. Must be 0-150. 
        Console.WriteLine("Age: " + person.Age);  // Outputs: Age: 25 (unchanged)
    }
}

//-------------------------------------------------------------
// READ-ONLY AND WRITE-ONLY PROPERTIES
//-------------------------------------------------------------
// Omit 'set' for read-only, omit 'get' for write-only. 

class ReadOnlyExample
{
    private string secretCode = "ABC123";
    
    // Read-only property (no 'set' accessor)
    public string Code
    {
        get { return secretCode; }
    }
    
    // Write-only property (no 'get' accessor) - rare, but possible
    public string Password
    {
        set { Console.WriteLine("Password set. "); }
    }
}

//-------------------------------------------------------------
// AUTO-IMPLEMENTED PROPERTIES
//-------------------------------------------------------------
// C# provides a shorthand when you don't need custom logic.
// The compiler automatically creates the backing field. 
// This is the most common way to write properties.

class PersonAutoProperty
{
    // Auto-implemented properties
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    
    // Auto-property with default value
    public string Country { get; set; } = "Unknown";
    
    // Read-only auto-property (can only be set in constructor)
    public string Id { get; }
    
    public PersonAutoProperty(string id)
    {
        Id = id;  // Can set read-only property in constructor
    }
    
    static void Main(string[] args)
    {
        PersonAutoProperty person = new PersonAutoProperty("P001");
        
        person.Name = "John";
        person.Age = 30;
        
        Console.WriteLine("ID: " + person. Id);          // Outputs: P001
        Console. WriteLine("Name: " + person.Name);      // Outputs:  John
        Console. WriteLine("Country: " + person. Country); // Outputs: Unknown
        
        // person.Id = "P002";  // ERROR: Id is read-only
    }
}

// ============================================================
// ENCAPSULATION
// ============================================================
// Encapsulation is bundling data (fields) and methods that work on
// that data into a single unit (class), and restricting direct access. 
//
// Key principles:
// 1. Make fields private
// 2. Provide public properties or methods to access them
// 3. Validate data before storing
// 4. Hide internal implementation details
//
// Benefits:
// - Data protection: Prevent invalid states
// - Flexibility: Change internal implementation without affecting users
// - Maintainability: Easier to debug and modify

class EncapsulatedPerson
{
    // Private fields - hidden from outside
    private string firstName;
    private string lastName;
    private int age;
    
    // Public properties - controlled access
    public string FirstName
    {
        get { return firstName; }
        set
        {
            if (! string.IsNullOrEmpty(value))
            {
                firstName = value;
            }
        }
    }
    
    public string LastName
    {
        get { return lastName; }
        set
        {
            if (!string. IsNullOrEmpty(value))
            {
                lastName = value;
            }
        }
    }
    
    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0 && value <= 150)
            {
                age = value;
            }
        }
    }
    
    // Computed property - no backing field needed
    public string FullName
    {
        get { return firstName + " " + lastName; }
    }
    
    // Public method - uses private data
    public void DisplayInfo()
    {
        Console.WriteLine("Name: " + FullName);
        Console.WriteLine("Age: " + age);
    }
    
    static void Main(string[] args)
    {
        EncapsulatedPerson person = new EncapsulatedPerson();
        
        person. FirstName = "Mohammad";
        person. LastName = "Ismail";
        person.Age = 25;
        
        person.DisplayInfo();
        // Outputs: 
        // Name:  Mohammad Ismail
        // Age: 25
        
        Console.WriteLine(person.FullName);  // Outputs: Mohammad Ismail
    }
}

// ============================================================
// INHERITANCE
// ============================================================
// Inheritance allows a class to inherit fields, properties, and methods
// from another class.  This promotes code reuse. 
//
// Terminology:
// - Base class (parent class): The class being inherited from
// - Derived class (child class): The class that inherits
//
// Use the colon (:) to indicate inheritance.
// Syntax: class DerivedClass : BaseClass

//-------------------------------------------------------------
// BASIC INHERITANCE
//-------------------------------------------------------------

// Base class (parent)
class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    public void Eat()
    {
        Console.WriteLine(Name + " is eating.");
    }
    
    public void Sleep()
    {
        Console.WriteLine(Name + " is sleeping.");
    }
}

// Derived class (child) - inherits from Animal
class Dog : Animal
{
    // Dog has all Animal properties and methods PLUS its own
    public string Breed { get; set; }
    
    public void Bark()
    {
        Console. WriteLine(Name + " says:  Woof!");
    }
}

// Another derived class
class Cat : Animal
{
    public bool IsIndoor { get; set; }
    
    public void Meow()
    {
        Console.WriteLine(Name + " says: Meow!");
    }
}

class InheritanceExample
{
    static void Main(string[] args)
    {
        Dog myDog = new Dog();
        myDog.Name = "Buddy";      // Inherited from Animal
        myDog.Age = 3;             // Inherited from Animal
        myDog.Breed = "Labrador";  // Defined in Dog
        
        myDog. Eat();   // Inherited method - Outputs: Buddy is eating.
        myDog.Sleep(); // Inherited method - Outputs: Buddy is sleeping.
        myDog.Bark();  // Dog's own method - Outputs: Buddy says:  Woof! 
        
        Cat myCat = new Cat();
        myCat.Name = "Whiskers";
        myCat. IsIndoor = true;
        
        myCat. Eat();   // Inherited from Animal
        myCat. Meow();  // Cat's own method
    }
}

//-------------------------------------------------------------
// THE BASE KEYWORD
//-------------------------------------------------------------
// The 'base' keyword accesses members of the parent class.
// Commonly used in constructors to call the parent's constructor. 

class Vehicle
{
    public string Brand { get; set; }
    public int Year { get; set; }
    
    // Base class constructor
    public Vehicle(string brand, int year)
    {
        Brand = brand;
        Year = year;
        Console.WriteLine("Vehicle constructor called.");
    }
    
    public void DisplayVehicleInfo()
    {
        Console.WriteLine("Brand: " + Brand + ", Year: " + Year);
    }
}

class Motorcycle :  Vehicle
{
    public bool HasSidecar { get; set; }
    
    // Derived class constructor - calls base constructor
    public Motorcycle(string brand, int year, bool sidecar) :  base(brand, year)
    {
        HasSidecar = sidecar;
        Console.WriteLine("Motorcycle constructor called.");
    }
    
    public void DisplayMotorcycleInfo()
    {
        // Using 'base' to call parent's method
        base.DisplayVehicleInfo();
        Console.WriteLine("Has Sidecar: " + HasSidecar);
    }
}

class BaseKeywordExample
{
    static void Main(string[] args)
    {
        Motorcycle bike = new Motorcycle("Harley", 2023, true);
        // Outputs: 
        // Vehicle constructor called.
        // Motorcycle constructor called. 
        
        bike.DisplayMotorcycleInfo();
        // Outputs: 
        // Brand: Harley, Year: 2023
        // Has Sidecar: True
    }
}

//-------------------------------------------------------------
// INHERITANCE HIERARCHY
//-------------------------------------------------------------
// Classes can form a hierarchy with multiple levels.
// A derived class can be a base class for another class.

class LivingThing
{
    public bool IsAlive { get; set; } = true;
    
    public void Breathe()
    {
        Console.WriteLine("Breathing...");
    }
}

class Mammal :  LivingThing
{
    public bool IsWarmBlooded { get; set; } = true;
    
    public void ProduceMilk()
    {
        Console. WriteLine("Producing milk...");
    }
}

class Human : Mammal
{
    public string Name { get; set; }
    
    public void Speak()
    {
        Console.WriteLine(Name + " is speaking.");
    }
}

class HierarchyExample
{
    static void Main(string[] args)
    {
        Human person = new Human();
        person.Name = "Ali";
        
        // Human inherits from Mammal, which inherits from LivingThing
        // So Human has access to all members up the hierarchy
        
        person.Breathe();       // From LivingThing
        person.ProduceMilk();   // From Mammal
        person. Speak();         // From Human
        
        Console.WriteLine("Is alive: " + person.IsAlive);           // From LivingThing
        Console.WriteLine("Is warm-blooded: " + person.IsWarmBlooded); // From Mammal
    }
}

// ============================================================
// POLYMORPHISM
// ============================================================
// Polymorphism means "many forms".  It allows objects of different classes
// to be treated as objects of a common base class.
//
// There are two types: 
// 1. Compile-time polymorphism (method overloading) - covered in Basics
// 2. Runtime polymorphism (method overriding) - covered here
//
// Runtime polymorphism lets derived classes provide their own
// implementation of methods defined in the base class. 

//-------------------------------------------------------------
// METHOD OVERRIDING
//-------------------------------------------------------------
// To override a method: 
// 1. Mark the base class method as 'virtual'
// 2. Mark the derived class method as 'override'

class AnimalSound
{
    public string Name { get; set; }
    
    // 'virtual' allows derived classes to override this method
    public virtual void MakeSound()
    {
        Console. WriteLine("The animal makes a sound.");
    }
}

class DogSound : AnimalSound
{
    // 'override' provides a new implementation
    public override void MakeSound()
    {
        Console.WriteLine(Name + " barks:  Woof!  Woof!");
    }
}

class CatSound : AnimalSound
{
    public override void MakeSound()
    {
        Console.WriteLine(Name + " meows: Meow!");
    }
}

class CowSound : AnimalSound
{
    public override void MakeSound()
    {
        Console.WriteLine(Name + " moos: Moo!");
    }
}

class PolymorphismExample
{
    static void Main(string[] args)
    {
        // Create different animal objects
        AnimalSound myDog = new DogSound();
        myDog.Name = "Rex";
        
        AnimalSound myCat = new CatSound();
        myCat.Name = "Luna";
        
        AnimalSound myCow = new CowSound();
        myCow.Name = "Bessie";
        
        // All are AnimalSound type, but each makes a different sound
        myDog.MakeSound();  // Outputs: Rex barks: Woof! Woof! 
        myCat.MakeSound();  // Outputs:  Luna meows: Meow!
        myCow.MakeSound();  // Outputs: Bessie moos:  Moo!
        
        // Polymorphism in action:  treating different types uniformly
        AnimalSound[] animals = { myDog, myCat, myCow };
        
        Console.WriteLine("\n--- All animals making sounds ---");
        foreach (AnimalSound animal in animals)
        {
            animal. MakeSound();  // Correct method called based on actual type
        }
    }
}

//-------------------------------------------------------------
// CALLING BASE METHOD FROM OVERRIDE
//-------------------------------------------------------------
// Use 'base. MethodName()' to call the parent's version. 

class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Salary: $" + Salary);
    }
}

class Manager : Employee
{
    public int TeamSize { get; set; }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();  // Call the parent's implementation first
        Console.WriteLine("Team Size: " + TeamSize);  // Add extra info
    }
}

class BaseCallExample
{
    static void Main(string[] args)
    {
        Manager boss = new Manager();
        boss.Name = "Sarah";
        boss. Salary = 80000;
        boss.TeamSize = 5;
        
        boss.DisplayInfo();
        // Outputs:
        // Name: Sarah
        // Salary:  $80000
        // Team Size: 5
    }
}

// ============================================================
// ABSTRACTION
// ============================================================
// Abstraction hides complex implementation details and shows only
// the necessary features of an object.
//
// Abstract classes and methods provide a template that derived classes
// must complete.  You cannot create instances of abstract classes. 
//
// Use 'abstract' keyword to declare abstract classes and methods. 

//-------------------------------------------------------------
// ABSTRACT CLASSES
//-------------------------------------------------------------
// An abstract class: 
// - Cannot be instantiated directly
// - Can contain abstract methods (no implementation)
// - Can contain regular methods (with implementation)
// - Forces derived classes to implement abstract methods

abstract class Shape
{
    public string Color { get; set; }
    
    // Abstract method - no implementation, must be overridden
    public abstract double CalculateArea();
    
    // Regular method - has implementation
    public void DisplayColor()
    {
        Console.WriteLine("Color: " + Color);
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    // Must implement abstract method
    public override double CalculateArea()
    {
        return Width * Height;
    }
}

class Circle : Shape
{
    public double Radius { get; set; }
    
    // Must implement abstract method
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class AbstractExample
{
    static void Main(string[] args)
    {
        // Shape shape = new Shape();  // ERROR: Cannot create instance of abstract class
        
        Rectangle rect = new Rectangle();
        rect.Width = 5;
        rect.Height = 3;
        rect.Color = "Blue";
        
        Circle circle = new Circle();
        circle. Radius = 4;
        circle. Color = "Red";
        
        Console.WriteLine("Rectangle area: " + rect. CalculateArea());  // Outputs:  15
        Console.WriteLine("Circle area: " + circle.CalculateArea());   // Outputs: ~50.27
        
        rect.DisplayColor();    // Inherited regular method
        circle. DisplayColor();  // Inherited regular method
    }
}

// ============================================================
// INTERFACES
// ============================================================
// An interface defines a contract that classes must follow. 
// It specifies WHAT a class must do, not HOW it does it. 
//
// Interface characteristics:
// - Contains only method signatures (no implementation)
// - Cannot contain fields (but can contain properties)
// - All members are implicitly public
// - A class can implement multiple interfaces (unlike inheritance)
// - Interface names typically start with 'I' (e.g., IMovable)

//-------------------------------------------------------------
// CREATING AND IMPLEMENTING INTERFACES
//-------------------------------------------------------------

// Define an interface
interface IMovable
{
    void Move();
    void Stop();
    int Speed { get; set; }
}

// Another interface
interface ISoundMaker
{
    void MakeSound();
}

// Class implementing one interface
class Bicycle : IMovable
{
    public int Speed { get; set; }
    
    public void Move()
    {
        Console.WriteLine("Bicycle is pedaling at " + Speed + " km/h.");
    }
    
    public void Stop()
    {
        Speed = 0;
        Console.WriteLine("Bicycle stopped.");
    }
}

// Class implementing multiple interfaces
class CarInterface : IMovable, ISoundMaker
{
    public int Speed { get; set; }
    
    public void Move()
    {
        Console.WriteLine("Car is driving at " + Speed + " km/h.");
    }
    
    public void Stop()
    {
        Speed = 0;
        Console. WriteLine("Car stopped.");
    }
    
    public void MakeSound()
    {
        Console. WriteLine("Car honks:  Beep!  Beep!");
    }
}

class InterfaceExample
{
    static void Main(string[] args)
    {
        Bicycle bike = new Bicycle();
        bike.Speed = 20;
        bike.Move();   // Outputs:  Bicycle is pedaling at 20 km/h.
        bike.Stop();   // Outputs: Bicycle stopped.
        
        CarInterface car = new CarInterface();
        car.Speed = 60;
        car.Move();       // Outputs: Car is driving at 60 km/h. 
        car.MakeSound();  // Outputs:  Car honks:  Beep! Beep!
        
        // Using interface type for polymorphism
        IMovable[] movables = { bike, car };
        
        Console.WriteLine("\n--- All movables ---");
        foreach (IMovable item in movables)
        {
            item.Speed = 30;
            item. Move();
        }
    }
}

//-------------------------------------------------------------
// INTERFACES VS ABSTRACT CLASSES
//-------------------------------------------------------------
// When to use each:
//
// Interface:
// - Define a contract for unrelated classes
// - Need multiple "inheritance" (a class can implement many interfaces)
// - Focus on capabilities (what something can do)
//
// Abstract Class:
// - Share code among related classes
// - Need to provide some default implementation
// - Define fields and constructors

// Example: Combining interfaces and inheritance
interface IFlyable
{
    void Fly();
}

interface ISwimmable
{
    void Swim();
}

class Bird
{
    public string Name { get; set; }
    
    public virtual void Move()
    {
        Console.WriteLine(Name + " is moving.");
    }
}

// Duck inherits from Bird AND implements multiple interfaces
class Duck :  Bird, IFlyable, ISwimmable
{
    public void Fly()
    {
        Console. WriteLine(Name + " is flying.");
    }
    
    public void Swim()
    {
        Console.WriteLine(Name + " is swimming.");
    }
    
    public override void Move()
    {
        Console. WriteLine(Name + " is waddling.");
    }
}

class CombinedExample
{
    static void Main(string[] args)
    {
        Duck donald = new Duck();
        donald.Name = "Donald";
        
        donald.Move();  // From Bird (overridden)
        donald.Fly();   // From IFlyable
        donald.Swim();  // From ISwimmable
    }
}

// ============================================================
// STATIC MEMBERS
// ============================================================
// Static members belong to the class itself, not to any specific object.
// They are shared by all instances of the class.
//
// In the Basics guide, you used 'static void Main' and 'Console.WriteLine'. 
// Now you'll understand why 'static' is used. 

//-------------------------------------------------------------
// STATIC FIELDS AND PROPERTIES
//-------------------------------------------------------------
// Static fields store data shared across all instances. 
// Access them using the class name, not an object.

class Counter
{
    // Instance field - each object has its own copy
    public int InstanceCount = 0;
    
    // Static field - shared by all objects
    public static int TotalCount = 0;
    
    public Counter()
    {
        InstanceCount++;
        TotalCount++;  // Increment shared counter
    }
}

class StaticFieldExample
{
    static void Main(string[] args)
    {
        Counter c1 = new Counter();
        Counter c2 = new Counter();
        Counter c3 = new Counter();
        
        // Each instance has its own InstanceCount
        Console.WriteLine(c1.InstanceCount);  // Outputs: 1
        Console.WriteLine(c2.InstanceCount);  // Outputs: 1
        Console.WriteLine(c3.InstanceCount);  // Outputs: 1
        
        // TotalCount is shared - access via class name
        Console.WriteLine(Counter.TotalCount);  // Outputs:  3
    }
}

//-------------------------------------------------------------
// STATIC METHODS
//-------------------------------------------------------------
// Static methods can be called without creating an object.
// They cannot access instance members directly.
// Math. Max() and Console.WriteLine() are examples of static methods. 

class MathHelper
{
    // Static method - call directly on the class
    public static int Add(int a, int b)
    {
        return a + b;
    }
    
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    
    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }
}

class StaticMethodExample
{
    static void Main(string[] args)
    {
        // Call static methods using class name
        int sum = MathHelper. Add(5, 3);
        int product = MathHelper.Multiply(4, 6);
        bool even = MathHelper. IsEven(10);
        
        Console.WriteLine("Sum: " + sum);       // Outputs:  8
        Console.WriteLine("Product: " + product); // Outputs: 24
        Console.WriteLine("Is Even: " + even);    // Outputs: True
        
        // No need to create a MathHelper object
    }
}

//-------------------------------------------------------------
// STATIC CLASSES
//-------------------------------------------------------------
// A static class can only contain static members. 
// You cannot create instances of a static class. 
// Useful for utility/helper classes.

static class StringHelper
{
    public static string ToUpperCase(string input)
    {
        return input.ToUpper();
    }
    
    public static int CountWords(string input)
    {
        if (string.IsNullOrEmpty(input))
            return 0;
        return input.Split(' ').Length;
    }
    
    public static string Reverse(string input)
    {
        char[] chars = input. ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}

class StaticClassExample
{
    static void Main(string[] args)
    {
        string text = "hello world";
        
        Console.WriteLine(StringHelper.ToUpperCase(text));  // Outputs: HELLO WORLD
        Console. WriteLine(StringHelper. CountWords(text));   // Outputs: 2
        Console. WriteLine(StringHelper. Reverse(text));      // Outputs:  dlrow olleh
        
        // StringHelper helper = new StringHelper();  // ERROR: Cannot create instance
    }
}

// ============================================================
// C# OOP & LANGUAGE-SPECIFIC FEATURES
// ============================================================
// This section covers C#-specific features that are important
// for understanding OOP in C# but may seem "weird" at first. 

//-------------------------------------------------------------
// VIRTUAL VS ABSTRACT
//-------------------------------------------------------------
// Both allow method overriding, but with key differences:
//
// virtual:
// - Has an implementation in the base class
// - Derived classes CAN override (optional)
//
// abstract: 
// - Has NO implementation in the base class
// - Derived classes MUST override (required)
// - Can only exist in abstract classes

abstract class Appliance
{
    // Abstract - MUST be overridden, no default behavior
    public abstract void TurnOn();
    
    // Virtual - CAN be overridden, has default behavior
    public virtual void TurnOff()
    {
        Console. WriteLine("Appliance turning off.");
    }
}

class WashingMachine :  Appliance
{
    // Must implement abstract method
    public override void TurnOn()
    {
        Console.WriteLine("Washing machine starting wash cycle.");
    }
    
    // Optional:  Can override virtual method
    public override void TurnOff()
    {
        Console.WriteLine("Washing machine finishing cycle and turning off.");
    }
}

class Lamp :  Appliance
{
    // Must implement abstract method
    public override void TurnOn()
    {
        Console.WriteLine("Lamp light is on.");
    }
    
    // Virtual method is NOT overridden - uses base implementation
}

class VirtualAbstractExample
{
    static void Main(string[] args)
    {
        WashingMachine washer = new WashingMachine();
        washer.TurnOn();   // Uses overridden method
        washer. TurnOff();  // Uses overridden method
        
        Lamp lamp = new Lamp();
        lamp.TurnOn();     // Uses overridden method
        lamp.TurnOff();    // Uses base class implementation
    }
}

//-------------------------------------------------------------
// THE SEALED KEYWORD
//-------------------------------------------------------------
// 'sealed' prevents a class from being inherited. 
// Use when you want to finalize a class's behavior.
//
// 'sealed' on a method prevents further overriding. 

sealed class FinalClass
{
    public void DoSomething()
    {
        Console.WriteLine("This class cannot be inherited.");
    }
}

// class ChildOfFinal : FinalClass { }  // ERROR:  Cannot inherit from sealed class

class BaseForSealed
{
    public virtual void MyMethod()
    {
        Console.WriteLine("Base implementation.");
    }
}

class MiddleClass : BaseForSealed
{
    // Sealed method - cannot be overridden further
    public sealed override void MyMethod()
    {
        Console.WriteLine("Middle class implementation - final.");
    }
}

class FinalChild : MiddleClass
{
    // public override void MyMethod() { }  // ERROR: Cannot override sealed method
}

//-------------------------------------------------------------
// PARTIAL CLASSES
//-------------------------------------------------------------
// Partial classes allow splitting a class definition across multiple files. 
// All parts are combined at compile time. 
// Useful for separating generated code from custom code.

// File:  Person_Part1.cs
partial class PartialPerson
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

// File: Person_Part2.cs (in real projects, this would be a separate file)
partial class PartialPerson
{
    public void PrintFullName()
    {
        Console.WriteLine(FirstName + " " + LastName);
    }
}

class PartialClassExample
{
    static void Main(string[] args)
    {
        PartialPerson person = new PartialPerson();
        person.FirstName = "John";
        person.LastName = "Doe";
        person.PrintFullName();  // Outputs:  John Doe
        
        // The compiler combines both partial definitions
    }
}

//-------------------------------------------------------------
// OBJECT, VAR, AND DYNAMIC
//-------------------------------------------------------------
// Three ways to handle types that may confuse beginners: 

// object - The base type of all types in C#
// All types inherit from object. 
// Requires casting to use type-specific features.

object myObject = "Hello";      // Can hold any type
myObject = 42;                  // Can change to different type
myObject = true;

// To use the actual type's features, cast it:
object stringObj = "Hello World";
string actualString = (string)stringObj;
Console.WriteLine(actualString. Length);  // Now can use string methods

// var - Compiler infers the type at compile time
// Type is determined once and cannot change. 
// Provides IntelliSense support.

var myVar = "Hello";            // Compiler knows this is a string
// myVar = 42;                  // ERROR: Cannot change type
Console.WriteLine(myVar.Length); // IntelliSense works

var number = 100;               // Compiler infers int
var price = 19.99;              // Compiler infers double

// dynamic - Type is determined at runtime
// No compile-time type checking. 
// Use cautiously - errors appear at runtime, not compile time. 

dynamic myDynamic = "Hello";
Console.WriteLine(myDynamic.Length);  // Works at runtime

myDynamic = 42;                       // Can change type
// Console.WriteLine(myDynamic.Length); // Runtime ERROR: int has no Length

// Summary: 
// | Type    | Type Known At  | Type Can Change | IntelliSense | Safety   |
// |---------|----------------|-----------------|--------------|----------|
// | object  | Compile time   | Yes (with cast) | No           | Medium   |
// | var     | Compile time   | No              | Yes          | High     |
// | dynamic | Runtime        | Yes             | No           | Low      |

//-------------------------------------------------------------
// GENERIC TYPES
//-------------------------------------------------------------
// Generics allow you to create classes and methods that work with any type.
// Use angle brackets <T> where T is a placeholder for the actual type. 
// Similar to how arrays work with different types (int[], string[]).

// Generic class - works with any type
class Box<T>
{
    private T content;
    public void Store(T item)
    {
        content = item;
        Console.WriteLine("Stored: " + item);
    }
    
    public T Retrieve()
    {
        return content;
    }
}

class GenericExample
{
    static void Main(string[] args)
    {
        // Box for integers
        Box<int> intBox = new Box<int>();
        intBox. Store(42);
        int number = intBox. Retrieve();
        
        // Box for strings
        Box<string> stringBox = new Box<string>();
        stringBox.Store("Hello");
        string text = stringBox.Retrieve();
        
        // Box for custom objects
        Box<Person> personBox = new Box<Person>();
        // Works with any type! 
    }
}

// Generic method
class GenericMethodExample
{
    // Generic method - T is determined when you call the method
    public static void PrintItem<T>(T item)
    {
        Console.WriteLine("Item: " + item + " (Type: " + item.GetType().Name + ")");
    }
    
    public static T GetFirst<T>(T[] array)
    {
        return array[0];
    }
    
    static void Main(string[] args)
    {
        PrintItem<int>(42);          // Item: 42 (Type: Int32)
        PrintItem<string>("Hello");  // Item: Hello (Type: String)
        PrintItem<double>(3.14);     // Item: 3.14 (Type: Double)
        
        // Type can often be inferred
        PrintItem(100);              // Compiler infers <int>
        
        int[] numbers = { 10, 20, 30 };
        int first = GetFirst(numbers);  // Returns 10
    }
}

//-------------------------------------------------------------
// GENERIC CONSTRAINTS
//-------------------------------------------------------------
// Constraints limit what types can be used with generics.
// This allows you to call specific methods on the generic type.

// Syntax: where T : constraint

// Common constraints:
// where T : class      - T must be a reference type (class)
// where T : struct     - T must be a value type (int, bool, struct)
// where T : new()      - T must have a parameterless constructor
// where T :  BaseClass  - T must inherit from BaseClass
// where T : IInterface - T must implement IInterface

interface IPrintable
{
    void Print();
}

class Document : IPrintable
{
    public string Title { get; set; }
    
    public void Print()
    {
        Console.WriteLine("Printing:  " + Title);
    }
}

class Photo : IPrintable
{
    public string FileName { get; set; }
    
    public void Print()
    {
        Console.WriteLine("Printing photo: " + FileName);
    }
}

// Generic class with constraint
class Printer<T> where T : IPrintable
{
    public void PrintItem(T item)
    {
        // Because of the constraint, we know T has a Print() method
        item.Print();
    }
}

class ConstraintExample
{
    static void Main(string[] args)
    {
        Printer<Document> docPrinter = new Printer<Document>();
        Document doc = new Document { Title = "My Report" };
        docPrinter.PrintItem(doc);  // Outputs: Printing: My Report
        
        Printer<Photo> photoPrinter = new Printer<Photo>();
        Photo photo = new Photo { FileName = "vacation.jpg" };
        photoPrinter.PrintItem(photo);  // Outputs: Printing photo:  vacation.jpg
        
        // Printer<int> intPrinter;  // ERROR: int doesn't implement IPrintable
    }
}

// Multiple constraints example
class DataProcessor<T> where T : class, IPrintable, new()
{
    public T CreateAndPrint()
    {
        T item = new T();  // Can use new() because of constraint
        item.Print();      // Can use Print() because of IPrintable constraint
        return item;
    }
}

// ============================================================
// COMMON BEGINNER MISTAKES
// ============================================================
// This section highlights mistakes beginners often make in OOP.

//-------------------------------------------------------------
// MISTAKE 1: FORGETTING TO USE 'NEW' KEYWORD
//-------------------------------------------------------------

class MistakeExample1
{
    static void Main(string[] args)
    {
        // WRONG - Object is null, will cause NullReferenceException
        // Car myCar;
        // myCar. Color = "Red";  // ERROR! 
        
        // CORRECT - Create instance with 'new'
        Car myCar = new Car();
    }
}

//-------------------------------------------------------------
// MISTAKE 2: CONFUSING OVERRIDE AND OVERLOAD
//-------------------------------------------------------------

// Overload - Same name, DIFFERENT parameters (covered in Basics)
// Override - Same name, SAME parameters, different implementation

class MistakeExample2Base
{
    public virtual void Display(string message)
    {
        Console. WriteLine("Base:  " + message);
    }
}

class MistakeExample2Derived : MistakeExample2Base
{
    // This is OVERRIDING - replaces base method
    public override void Display(string message)
    {
        Console. WriteLine("Derived:  " + message);
    }
    
    // This is OVERLOADING - different parameter types
    public void Display(int number)
    {
        Console.WriteLine("Number: " + number);
    }
}

//-------------------------------------------------------------
// MISTAKE 3: ACCESSING INSTANCE MEMBERS FROM STATIC CONTEXT
//-------------------------------------------------------------

class MistakeExample3
{
    public string Name = "Test";  // Instance field
    
    static void Main(string[] args)
    {
        // WRONG - Cannot access instance member from static method
        // Console.WriteLine(Name);  // ERROR! 
        
        // CORRECT - Create an instance first
        MistakeExample3 obj = new MistakeExample3();
        Console.WriteLine(obj. Name);  // Works!
        
        // OR make the field static
    }
}

//-------------------------------------------------------------
// MISTAKE 4: NOT CALLING BASE CONSTRUCTOR
//-------------------------------------------------------------

class MistakeBase
{
    public string Name;
    
    public MistakeBase(string name)
    {
        Name = name;
    }
}

class MistakeDerived : MistakeBase
{
    public int Age;
    
    // WRONG - Base class has no parameterless constructor
    // public MistakeDerived(int age) { Age = age; }  // ERROR!
    
    // CORRECT - Call base constructor
    public MistakeDerived(string name, int age) : base(name)
    {
        Age = age;
    }
}

// ============================================================
// PRACTICAL EXAMPLE: PUTTING IT ALL TOGETHER
// ============================================================
// This example combines multiple OOP concepts into a realistic scenario.

// Interface defining common behavior
interface IPayable
{
    decimal CalculatePay();
    void DisplayPayInfo();
}

// Abstract base class
abstract class StaffMember :  IPayable
{
    // Properties
    public string Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    
    // Static field - tracks all staff
    private static int totalStaff = 0;
    
    // Constructor
    protected StaffMember(string id, string name, string department)
    {
        Id = id;
        Name = name;
        Department = department;
        totalStaff++;
    }
    
    // Static property
    public static int TotalStaff
    {
        get { return totalStaff; }
    }
    
    // Abstract method - must be implemented
    public abstract decimal CalculatePay();
    
    // Virtual method - can be overridden
    public virtual void DisplayPayInfo()
    {
        Console.WriteLine("Staff:  " + Name);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("Pay: $" + CalculatePay());
    }
    
    // Regular method
    public void DisplayBasicInfo()
    {
        Console. WriteLine("ID: " + Id + ", Name: " + Name);
    }
}

// Concrete class:  Salaried Employee
class SalariedEmployee : StaffMember
{
    public decimal AnnualSalary { get; set; }
    
    public SalariedEmployee(string id, string name, string department, decimal salary)
        : base(id, name, department)
    {
        AnnualSalary = salary;
    }
    
    // Implement abstract method
    public override decimal CalculatePay()
    {
        return AnnualSalary / 12;  // Monthly pay
    }
    
    public override void DisplayPayInfo()
    {
        base.DisplayPayInfo();
        Console.WriteLine("Type: Salaried (Monthly)");
    }
}

// Concrete class:  Hourly Employee
class HourlyEmployee :  StaffMember
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }
    
    public HourlyEmployee(string id, string name, string department, 
                          decimal rate, int hours)
        : base(id, name, department)
    {
        HourlyRate = rate;
        HoursWorked = hours;
    }
    
    public override decimal CalculatePay()
    {
        return HourlyRate * HoursWorked;
    }
    
    public override void DisplayPayInfo()
    {
        base.DisplayPayInfo();
        Console.WriteLine("Type: Hourly (" + HoursWorked + " hours)");
    }
}

// Concrete class:  Contractor
class Contractor :  StaffMember
{
    public decimal ContractAmount { get; set; }
    
    public Contractor(string id, string name, string department, decimal amount)
        : base(id, name, department)
    {
        ContractAmount = amount;
    }
    
    public override decimal CalculatePay()
    {
        return ContractAmount;
    }
}

// Payroll processor using polymorphism
class PayrollProcessor
{
    public static void ProcessPayroll(StaffMember[] staff)
    {
        Console.WriteLine("========== PAYROLL REPORT ==========");
        Console.WriteLine("Total Staff Members: " + StaffMember.TotalStaff);
        Console.WriteLine();
        
        decimal totalPayroll = 0;
        
        foreach (StaffMember member in staff)
        {
            member.DisplayPayInfo();
            totalPayroll += member. CalculatePay();
            Console.WriteLine("--------------------");
        }
        
        Console. WriteLine("TOTAL PAYROLL:  $" + totalPayroll);
        Console.WriteLine("====================================");
    }
}

class PracticalExample
{
    static void Main(string[] args)
    {
        // Create different types of staff
        StaffMember[] staff = new StaffMember[]
        {
            new SalariedEmployee("E001", "Alice Johnson", "Engineering", 96000m),
            new SalariedEmployee("E002", "Bob Smith", "Marketing", 72000m),
            new HourlyEmployee("E003", "Carol White", "Support", 25m, 160),
            new HourlyEmployee("E004", "David Brown", "Support", 22m, 140),
            new Contractor("C001", "Eve Wilson", "Consulting", 5000m)
        };
        
        // Process payroll using polymorphism
        PayrollProcessor.ProcessPayroll(staff);
        
        // Output: 
        // ========== PAYROLL REPORT ==========
        // Total Staff Members:  5
        //
        // Staff:  Alice Johnson
        // Department: Engineering
        // Pay: $8000
        // Type: Salaried (Monthly)
        // --------------------
        // Staff: Bob Smith
        // Department: Marketing
        // Pay: $6000
        // Type: Salaried (Monthly)
        // --------------------
        // Staff: Carol White
        // Department:  Support
        // Pay: $4000
        // Type: Hourly (160 hours)
        // --------------------
        // Staff: David Brown
        // Department: Support
        // Pay: $3080
        // Type:  Hourly (140 hours)
        // --------------------
        // Staff: Eve Wilson
        // Department:  Consulting
        // Pay: $5000
        // --------------------
        // TOTAL PAYROLL:  $26080
        // ====================================
    }
}
// ============================================================
// ENUMS
// ============================================================
// An enum (enumeration) is a special value type that defines
// a set of named constants. Use enums when a variable should
// only have one value from a fixed set of possible values.
//
// Why use enums? 
// - Makes code more readable (DayOfWeek.Monday vs 1)
// - Prevents invalid values at compile time
// - Groups related constants together
// - Easier to maintain than magic numbers

//-------------------------------------------------------------
// CREATING AN ENUM
//-------------------------------------------------------------
// Use the 'enum' keyword followed by the enum name. 
// Enum names should be singular and use PascalCase. 

// Define an enum outside of a class (or inside)
enum DayOfWeek
{
    Sunday,     // 0 (default starting value)
    Monday,     // 1
    Tuesday,    // 2
    Wednesday,  // 3
    Thursday,   // 4
    Friday,     // 5
    Saturday    // 6
}

// Enum with custom values
enum ErrorCode
{
    None = 0,
    NotFound = 404,
    ServerError = 500,
    Unauthorized = 401
}

// Enum representing levels
enum LogLevel
{
    Debug = 1,
    Info = 2,
    Warning = 3,
    Error = 4,
    Critical = 5
}

//-------------------------------------------------------------
// USING ENUMS
//-------------------------------------------------------------

class EnumExample
{
    static void Main(string[] args)
    {
        // Declare and assign an enum variable
        DayOfWeek today = DayOfWeek. Wednesday;
        Console.WriteLine("Today is: " + today);  // Outputs: Wednesday
        
        // Get the numeric value of an enum
        int dayNumber = (int)today;
        Console. WriteLine("Day number:  " + dayNumber);  // Outputs:  3
        
        // Convert number to enum
        DayOfWeek someDay = (DayOfWeek)5;
        Console. WriteLine("Day 5 is: " + someDay);  // Outputs: Friday
        
        // Using enum in conditions
        if (today == DayOfWeek.Wednesday)
        {
            Console.WriteLine("It's the middle of the week!");
        }
        
        // Check if it's a weekend
        if (today == DayOfWeek.Saturday || today == DayOfWeek.Sunday)
        {
            Console.WriteLine("It's the weekend!");
        }
        else
        {
            Console.WriteLine("It's a weekday.");
        }
    }
}

//-------------------------------------------------------------
// ENUMS IN SWITCH STATEMENTS
//-------------------------------------------------------------
// Enums work great with switch statements for cleaner code. 

enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

class EnumSwitchExample
{
    static void DescribeSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                Console.WriteLine("Flowers are blooming!");
                break;
            case Season.Summer:
                Console.WriteLine("Time for the beach!");
                break;
            case Season.Autumn:
                Console.WriteLine("Leaves are falling.");
                break;
            case Season.Winter:
                Console. WriteLine("Bundle up, it's cold!");
                break;
            default:
                Console.WriteLine("Unknown season.");
                break;
        }
    }
    
    static void Main(string[] args)
    {
        DescribeSeason(Season.Summer);  // Outputs: Time for the beach! 
        DescribeSeason(Season.Winter);  // Outputs: Bundle up, it's cold!
    }
}

//-------------------------------------------------------------
// ENUMS IN CLASSES
//-------------------------------------------------------------
// Enums are commonly used as properties in classes.

enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public OrderStatus Status { get; set; }
    
    public Order(int id, string customer)
    {
        OrderId = id;
        CustomerName = customer;
        Status = OrderStatus. Pending;  // Default status
    }
    
    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        Console.WriteLine("Order " + OrderId + " status:  " + Status);
    }
}

class EnumClassExample
{
    static void Main(string[] args)
    {
        Order order = new Order(1001, "Mohammad");
        order.UpdateStatus(OrderStatus.Processing);  // Order 1001 status: Processing
        order.UpdateStatus(OrderStatus.Shipped);     // Order 1001 status:  Shipped
        order.UpdateStatus(OrderStatus.Delivered);   // Order 1001 status:  Delivered
    }
}

//-------------------------------------------------------------
// PARSING STRINGS TO ENUMS
//-------------------------------------------------------------
// Convert string input to enum values using Enum.Parse or Enum.TryParse. 

class EnumParseExample
{
    static void Main(string[] args)
    {
        // Parse string to enum (throws exception if invalid)
        string input = "Monday";
        DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), input);
        Console.WriteLine("Parsed day: " + day);  // Outputs: Monday
        
        // TryParse - safer, returns bool indicating success
        string userInput = "Friday";
        if (Enum.TryParse(userInput, out DayOfWeek parsedDay))
        {
            Console.WriteLine("Successfully parsed: " + parsedDay);
        }
        else
        {
            Console.WriteLine("Invalid day entered.");
        }
        
        // Get all values of an enum
        Console.WriteLine("\nAll days of the week:");
        foreach (DayOfWeek d in Enum.GetValues(typeof(DayOfWeek)))
        {
            Console.WriteLine(d + " = " + (int)d);
        }
    }
}

// ============================================================
// FILES
// ============================================================
// C# provides classes in the System. IO namespace for file operations.
// You can read, write, create, and delete files. 
// Always handle file operations carefully to avoid data loss.

using System.IO;

//-------------------------------------------------------------
// WRITING TO FILES
//-------------------------------------------------------------
// Use File.WriteAllText() to create/overwrite a file with text.
// Use File.AppendAllText() to add text to an existing file. 

class FileWriteExample
{
    static void Main(string[] args)
    {
        // Define file path
        string filePath = "example.txt";
        
        // Write text to file (creates new or overwrites existing)
        File.WriteAllText(filePath, "Hello, World!\nThis is my first file.");
        Console.WriteLine("File created and written successfully.");
        
        // Append text to existing file
        File. AppendAllText(filePath, "\nThis line was appended.");
        Console.WriteLine("Text appended to file.");
        
        // Write multiple lines at once
        string[] lines = { "Line 1", "Line 2", "Line 3" };
        File.WriteAllLines("multiline.txt", lines);
        Console.WriteLine("Multiple lines written to file.");
    }
}

//-------------------------------------------------------------
// READING FROM FILES
//-------------------------------------------------------------
// Use File.ReadAllText() to read entire file as a string.
// Use File.ReadAllLines() to read file as an array of lines.

class FileReadExample
{
    static void Main(string[] args)
    {
        string filePath = "example.txt";
        
        // Check if file exists before reading
        if (File.Exists(filePath))
        {
            // Read entire file as one string
            string content = File.ReadAllText(filePath);
            Console.WriteLine("File content:");
            Console.WriteLine(content);
            
            Console.WriteLine("\n--- Reading line by line ---");
            
            // Read file as array of lines
            string[] lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine("Line " + (i + 1) + ": " + lines[i]);
            }
        }
        else
        {
            Console.WriteLine("File not found:  " + filePath);
        }
    }
}

//-------------------------------------------------------------
// FILE AND DIRECTORY OPERATIONS
//-------------------------------------------------------------
// Common operations:  copy, move, delete files and directories.

class FileOperationsExample
{
    static void Main(string[] args)
    {
        // Create a file
        string originalFile = "original.txt";
        File.WriteAllText(originalFile, "This is the original file.");
        
        // Copy a file
        string copyFile = "copy. txt";
        File.Copy(originalFile, copyFile, true);  // true = overwrite if exists
        Console. WriteLine("File copied.");
        
        // Move/Rename a file
        string movedFile = "moved.txt";
        if (File.Exists(movedFile))
            File.Delete(movedFile);  // Delete if exists to avoid error
        File.Move(copyFile, movedFile);
        Console.WriteLine("File moved/renamed.");
        
        // Delete a file
        if (File.Exists(movedFile))
        {
            File. Delete(movedFile);
            Console. WriteLine("File deleted.");
        }
        
        // Directory operations
        string dirPath = "MyFolder";
        
        // Create directory
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
            Console.WriteLine("Directory created.");
        }
        
        // List files in a directory
        string[] files = Directory.GetFiles(".");  // Current directory
        Console. WriteLine("\nFiles in current directory:");
        foreach (string file in files)
        {
            Console.WriteLine(file);
        }
        
        // Delete directory (must be empty, or use recursive overload)
        if (Directory.Exists(dirPath))
        {
            Directory. Delete(dirPath);
            Console.WriteLine("Directory deleted.");
        }
    }
}

//-------------------------------------------------------------
// USING STREAMWRITER AND STREAMREADER
//-------------------------------------------------------------
// For more control over file operations, use StreamWriter/StreamReader. 
// Always close streams or use 'using' statement for automatic cleanup.

class StreamExample
{
    static void Main(string[] args)
    {
        string filePath = "stream_example.txt";
        
        // Writing with StreamWriter
        // 'using' ensures the stream is properly closed and disposed
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("First line from StreamWriter");
            writer.WriteLine("Second line from StreamWriter");
            writer.Write("Text without newline");
            writer.Write(" - continues on same line");
        }
        Console.WriteLine("Written with StreamWriter.");
        
        // Reading with StreamReader
        using (StreamReader reader = new StreamReader(filePath))
        {
            Console.WriteLine("\nReading with StreamReader:");
            
            // Read line by line
            string line;
            while ((line = reader. ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
        
        // Alternative: Read entire content at once
        using (StreamReader reader = new StreamReader(filePath))
        {
            string allContent = reader.ReadToEnd();
            Console.WriteLine("\nAll content:\n" + allContent);
        }
    }
}

//-------------------------------------------------------------
// FILE INFORMATION
//-------------------------------------------------------------
// Use FileInfo class to get details about a file. 

class FileInfoExample
{
    static void Main(string[] args)
    {
        // Create a sample file
        string filePath = "info_test.txt";
        File.WriteAllText(filePath, "Sample content for testing FileInfo.");
        
        // Get file information
        FileInfo fileInfo = new FileInfo(filePath);
        
        Console.WriteLine("File Name: " + fileInfo.Name);
        Console.WriteLine("Full Path: " + fileInfo.FullName);
        Console.WriteLine("Extension: " + fileInfo.Extension);
        Console.WriteLine("Size: " + fileInfo.Length + " bytes");
        Console.WriteLine("Created: " + fileInfo.CreationTime);
        Console.WriteLine("Last Modified: " + fileInfo.LastWriteTime);
        Console.WriteLine("Is Read-Only: " + fileInfo.IsReadOnly);
        
        // Clean up
        File. Delete(filePath);
    }
}

// ============================================================
// EXCEPTIONS
// ============================================================
// Exceptions are errors that occur during program execution. 
// Exception handling allows your program to respond to errors
// gracefully instead of crashing. 
//
// Key concepts:
// - try:  Contains code that might throw an exception
// - catch:  Handles the exception if one occurs
// - finally: Code that runs whether or not an exception occurs
// - throw:  Manually trigger an exception

//-------------------------------------------------------------
// TRY-CATCH BASICS
//-------------------------------------------------------------
// Wrap risky code in try block, handle errors in catch block.

class TryCatchExample
{
    static void Main(string[] args)
    {
        try
        {
            // Code that might cause an error
            int[] numbers = { 1, 2, 3 };
            Console.WriteLine(numbers[10]);  // Index out of bounds! 
        }
        catch
        {
            // This runs if any exception occurs
            Console.WriteLine("An error occurred!");
        }
        
        Console.WriteLine("Program continues after the error.");
    }
}

//-------------------------------------------------------------
// CATCHING SPECIFIC EXCEPTIONS
//-------------------------------------------------------------
// Catch specific exception types to handle different errors differently.

class SpecificExceptionExample
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter a number:  ");
            string input = Console.ReadLine();
            int number = Convert.ToInt32(input);
            
            int result = 100 / number;
            Console.WriteLine("100 / " + number + " = " + result);
        }
        catch (FormatException)
        {
            // Handles invalid number format
            Console. WriteLine("Error: Please enter a valid number.");
        }
        catch (DivideByZeroException)
        {
            // Handles division by zero
            Console. WriteLine("Error: Cannot divide by zero.");
        }
        catch (Exception ex)
        {
            // Catches any other exception
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
        
        Console.WriteLine("Program continues.. .");
    }
}

//-------------------------------------------------------------
// THE EXCEPTION OBJECT
//-------------------------------------------------------------
// The exception object contains useful information about the error. 

class ExceptionObjectExample
{
    static void Main(string[] args)
    {
        try
        {
            int[] arr = { 1, 2, 3 };
            Console.WriteLine(arr[5]);
        }
        catch (IndexOutOfRangeException ex)
        {
            // Access exception properties
            Console.WriteLine("Exception Type: " + ex. GetType().Name);
            Console. WriteLine("Message: " + ex.Message);
            Console.WriteLine("Stack Trace:  " + ex. StackTrace);
        }
    }
}

//-------------------------------------------------------------
// THE FINALLY BLOCK
//-------------------------------------------------------------
// Finally block always executes, whether exception occurs or not. 
// Useful for cleanup code (closing files, connections, etc.).

class FinallyExample
{
    static void Main(string[] args)
    {
        StreamWriter writer = null;
        
        try
        {
            writer = new StreamWriter("test. txt");
            writer.WriteLine("Writing some text.. .");
            
            // Simulate an error
            int x = 10 / int. Parse("0");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero!");
        }
        finally
        {
            // This ALWAYS runs - perfect for cleanup
            if (writer != null)
            {
                writer.Close();
                Console.WriteLine("File closed in finally block.");
            }
            Console.WriteLine("Finally block executed.");
        }
    }
}

//-------------------------------------------------------------
// THROWING EXCEPTIONS
//-------------------------------------------------------------
// Use 'throw' to manually trigger an exception.
// Useful for validating input or enforcing business rules. 

class ThrowExample
{
    static void SetAge(int age)
    {
        if (age < 0)
        {
            throw new ArgumentException("Age cannot be negative.");
        }
        if (age > 150)
        {
            throw new ArgumentException("Age cannot be greater than 150.");
        }
        Console.WriteLine("Age set to: " + age);
    }
    
    static void Main(string[] args)
    {
        try
        {
            SetAge(25);   // Works fine
            SetAge(-5);   // Throws exception
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

//-------------------------------------------------------------
// CREATING CUSTOM EXCEPTIONS
//-------------------------------------------------------------
// Create your own exception types for specific error scenarios.

// Custom exception class - inherits from Exception
class InsufficientFundsException :  Exception
{
    public decimal AttemptedAmount { get; }
    public decimal CurrentBalance { get; }
    
    public InsufficientFundsException(decimal attempted, decimal balance)
        : base("Insufficient funds for this transaction.")
    {
        AttemptedAmount = attempted;
        CurrentBalance = balance;
    }
}

class BankAccountWithException
{
    public decimal Balance { get; private set; }
    
    public BankAccountWithException(decimal initialBalance)
    {
        Balance = initialBalance;
    }
    
    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException(amount, Balance);
        }
        Balance -= amount;
        Console.WriteLine("Withdrew:  $" + amount + ", New Balance: $" + Balance);
    }
}

class CustomExceptionExample
{
    static void Main(string[] args)
    {
        BankAccountWithException account = new BankAccountWithException(100);
        
        try
        {
            account.Withdraw(50);   // Works fine
            account.Withdraw(75);   // Throws InsufficientFundsException
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine("Transaction Failed: " + ex. Message);
            Console.WriteLine("Attempted:  $" + ex.AttemptedAmount);
            Console.WriteLine("Available: $" + ex.CurrentBalance);
        }
    }
}

//-------------------------------------------------------------
// COMMON EXCEPTION TYPES
//-------------------------------------------------------------
// Here are frequently encountered exception types in C#: 
//
// Exception Type              | When It Occurs
// ----------------------------|------------------------------------------
// NullReferenceException      | Accessing a member on a null object
// IndexOutOfRangeException    | Array index is outside valid range
// DivideByZeroException       | Dividing an integer by zero
// FormatException             | Invalid format for conversion
// ArgumentException           | Invalid argument passed to method
// ArgumentNullException       | Null passed where not allowed
// InvalidOperationException   | Method call invalid for current state
// FileNotFoundException       | File does not exist
// IOException                 | General I/O error
// OutOfMemoryException        | Not enough memory available

class CommonExceptionsExample
{
    static void Main(string[] args)
    {
        // NullReferenceException
        try
        {
            string text = null;
            Console.WriteLine(text.Length);  // null has no Length! 
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("Caught NullReferenceException");
        }
        
        // FileNotFoundException
        try
        {
            string content = File.ReadAllText("nonexistent_file.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Caught FileNotFoundException");
        }
    }
}

//-------------------------------------------------------------
// EXCEPTION HANDLING BEST PRACTICES
//-------------------------------------------------------------
// 1. Only catch exceptions you can handle meaningfully
// 2. Catch specific exceptions before general ones
// 3. Don't use exceptions for normal control flow
// 4. Always clean up resources in finally block (or use 'using')
// 5. Include helpful information in exception messages
// 6. Log exceptions for debugging purposes
// 7. Don't swallow exceptions silently (empty catch blocks)

// BAD - Empty catch block hides errors
// try { /* code */ }
// catch { }  // Silent failure - BAD! 

// GOOD - Handle or log the error
// try { /* code */ }
// catch (Exception ex)
// {
//     Console.WriteLine("Error: " + ex.Message);
//     // Or log to file, rethrow, etc.
// }

// ============================================================
// END OF C# OOP GUIDE
// ============================================================
// This file covered Object-Oriented Programming concepts in C#: 
// - Classes and Objects
// - Fields and Properties
// - Constructors and the 'this' keyword
// - Access Modifiers and Encapsulation
// - Inheritance and the 'base' keyword
// - Polymorphism (virtual, override, abstract)
// - Interfaces
// - Static Members
// - Generics and Constraints
// - Sealed, Partial Classes
// - object vs var vs dynamic
//
// Practice these concepts to master OOP in C#. 
// Build small projects that combine multiple concepts.
// As you progress, explore advanced topics like:
// - Events and Delegates
// - LINQ
// - Async/Await
// - Design Patterns
// ============================================================