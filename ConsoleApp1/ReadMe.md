# University Equipment Rental Service

## Project Description
This is a console application developed in C# that simulates a university equipment rental service. The system allows for the registration of equipment, managing user rentals and returns, controlling item availability, and generating basic summary reports.

## Run Instructions
1. Ensure you have the .NET SDK installed.
2. Clone this repository to your local machine.
3. Navigate to the root directory of the project in your terminal.
4. Run the following command to build and start the application:
   `dotnet run`
5. Follow the on-screen console prompts to interact with the system.

## Design Decisions & Architecture
This project was designed with a focus on separating responsibilities, ensuring readability, and applying object-oriented design principles. The application avoids placing all business logic in `Program.cs` by separating the domain model from the execution logic and the console interface.

### Project Organization and Layers
The project is divided into the following logical areas:
* **Domain Layer:** Contains the core business entities.
    * `Equipment` (Base class) and its derived types (e.g., `Laptop`, `Projector`, `Camera`).
    * `User` (Base class) and derived types like `Student` and `Employee`.
    * `Rental` object tracking dates and penalties.
* **Service Layer:** Contains the business logic. For example, `RentalService.cs` handles the rules for checking user limits and calculating late penalties.
* **UI/Console Layer:** Responsible solely for interacting with the user, keeping input/output logic completely separate from the business rules.
