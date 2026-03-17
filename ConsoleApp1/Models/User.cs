namespace ConsoleApp1.Models;

public abstract class User
{
    public string Id { get; set; } 
    public string FirstName { get; set; } 
    public string LastName { get; set; } 
    public abstract int MaxRentalLimit { get; } // Defined by specific type [cite: 51]

    protected User(string id, string firstName, string lastName)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
    }
}

public class Student : User
{
    public override int MaxRentalLimit => 2; 
    public Student(string id, string fName, string lName) : base(id, fName, lName) { }
}

public class Employee : User
{
    public override int MaxRentalLimit => 5; 
    public Employee(string id, string fName, string lName) : base(id, fName, lName) { }
}
