using PRM.ConsoleUI.Services;
using PRM.ConsoleUI.UI.Helpers;
using PRM.Models.DTOs.Resources;

namespace PRM.ConsoleUI.UI.Screens.Employees;

public class AddEmployeeScreen
{
    private readonly EmployeeApiClient _employeeApiClient;

    public AddEmployeeScreen(EmployeeApiClient employeeApiClient)
    {
        _employeeApiClient = employeeApiClient;
    }

    public async Task ShowAsync()
    {
        ConsoleHelper.WriteHeader("Add Resource");
        Console.WriteLine("Note: Employee and Manager users already get a resource profile when created.");
        Console.WriteLine("Use the User ID shown in All Users or All Employees (not the row number).");
        Console.WriteLine("Department and Designation are taken from the user's account.");
        Console.WriteLine();
        var userIdInput = ConsoleHelper.ReadInput("User ID");
        if (!int.TryParse(userIdInput, out var userId) || userId <= 0)
        {
            ConsoleHelper.WriteError("Invalid User ID.");
            ConsoleHelper.Pause();
            return;
        }
        ConsoleHelper.WriteSeparator();
        Console.WriteLine("[S] Save     [B] Back");
        Console.Write("Enter choice: ");
        var action = Console.ReadLine()?.Trim().ToUpperInvariant();
        if (action == "B")
        {
            return;
        }
        if (action != "S")
        {
            ConsoleHelper.WriteError("Invalid choice.");
            ConsoleHelper.Pause();
            return;
        }
        await ConsoleHelper.RunSafelyAsync(async () =>
        {
            var message = await _employeeApiClient.CreateEmployeeAsync(new CreateResourceRequest
            {
                UserId = userId
            });
            ConsoleHelper.WriteSuccess(message);
            ConsoleHelper.Pause();
        });
    }
}
