using System.Threading.Channels;
using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Services;

namespace LibraryManager.App;

public static class Menu
{
    private static LibraryService _library = new LibraryService();

    public static void ShowMainMenu()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== Library Manager ===");
            Console.WriteLine("\t1. Borrow/Return Book");
            Console.WriteLine("\t2. Add New Book");
            Console.WriteLine("\t3. Remove Book");
            Console.WriteLine("\t4. Add New User");
            Console.WriteLine("\t5. Remove User");
            Console.WriteLine("\t6. Search Books");
            Console.WriteLine("\t7. View All Users");
            Console.WriteLine("\t8. Save Library");
            Console.WriteLine("\t9. Load Library");
            Console.WriteLine("\t10. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    BorrowReturnMenu();
                    break;
                case "2":
                    AddBookMenu();
                    break;
                case "3":
                    RemoveBookMenu();
                    break;
                case "4":
                    AddUserMenu();
                    break;
                case "5":
                    RemoveUserMenu();
                    break;
                case "6":
                    SearchBooksMenu();
                    break;
                case "7":
                    ViewAllUsersMenu();
                    break;
                case "8":
                    SaveLibraryMenu();
                    break;
                case "9":
                    LoadLibraryMenu();
                    break;
                case "10":
                    exit = true;
                    Console.WriteLine("Exiting... Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
            Console.ReadLine();
            Console.Clear();
        }
    }

    private static void BorrowReturnMenu()
    {
        throw new NotImplementedException();
    }

    private static void AddBookMenu()
    {
        throw new NotImplementedException();
    }

    private static void RemoveBookMenu()
    {
        throw new NotImplementedException();
    }

    private static void AddUserMenu()
    {
        try
        {
            
            Console.WriteLine("=== Add New User ===");

            Console.Write("Enter first name: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            DateTime birthDate;
            while (true)
            {
                Console.Write("Enter birth date (yyyy-MM-dd): ");
                string input = Console.ReadLine() ?? string.Empty;

                if (DateTime.TryParse(input, out birthDate))
                    break;

                Console.WriteLine("Invalid date format. Please try again.");
            }

            Console.Write("Enter personal ID: ");
            string personalId = Console.ReadLine() ?? string.Empty;
            
            var user = _library.AddUser(firstName, lastName, birthDate, personalId);
            Console.WriteLine($"User added successfully! ID: {user.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void RemoveUserMenu()
    {
        Console.WriteLine("=== Remove User ===");

        Console.Write("Enter user Personal ID: ");
        string personalId = Console.ReadLine() ?? string.Empty;

        //if (string.IsNullOrWhiteSpace(personalId))
        //{
        //    Console.WriteLine("Personal ID cannot be empty.");
        //    Console.ReadLine();
        //    return;
        //}

        try
        {
            _library.RemoveUser(personalId);
            Console.WriteLine("User removed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadLine();

    }

    private static void SearchBooksMenu()
    {
        throw new NotImplementedException();
    }

    private static void ViewAllUsersMenu()
    {
        Console.WriteLine("=== All Users ===");
        var users = _library.GetAllUsers();
        if (users.Count == 0)
        {
            Console.WriteLine("No users found.");
        }
        else
        {
            int userCount = 1;
            foreach (var user in users)
            {
                Console.WriteLine($"{userCount++}ID: {user.Id}, Name: {user.FirstName} {user.LastName}, Birth Date: {user.Birthdate.ToShortDateString()}, Personal ID: {user.PersonalId}");
            }
        }

        Console.ReadLine();
    }

    private static void SaveLibraryMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Save Library ===");
        Console.Write("Enter directory path to save: ");
        string path = Console.ReadLine() ?? string.Empty;

        try
        {
            _library.Save(path);
            Console.WriteLine("Library saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving library: {ex.Message}");
        }

        Console.ReadLine();
    }

    private static void LoadLibraryMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Load Library ===");
        Console.Write("Enter directory path to load from: ");
        string path = Console.ReadLine() ?? string.Empty;

        try
        {
            _library.Load(path);
            Console.WriteLine("Library loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading library: {ex.Message}");
        }

        Console.ReadLine();
    }

}
