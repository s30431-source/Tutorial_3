using ConsoleApp1.Models;
using ConsoleApp1.Services;


var rentalService = new RentalService();
var laptop1 = new Laptop("L01", "Dell XPS", "Intel i7", 16);
var camera1 = new Camera("C01", "Canon EOS", "4K", "24MP");
var laptop2 = new Laptop("L02", "MacBook Pro", "M2", 32);
var student = new Student("S1", "John", "Doe");
var employee = new Employee("E1", "Dr.", "Smith");
rentalService.RentItem(student, laptop1);
rentalService.RentItem(student, camera1);
rentalService.RentItem(student, laptop2);
rentalService.RentItem(employee, camera1);
rentalService.ReturnItem(laptop1);
rentalService.ReturnItem(camera1);
rentalService.ShowReport();