//small personal library management system to for 5 books
//string variables for 5 books titles
string book1 = "The Great Gatsby";
string book2 = "To Kill a Mockingbird";
string book3 = "1984";
string book4 = "Pride and Prejudice";
string book5 = "The Catcher in the Rye";

//max book capacity of library
int maxCapacity = 30;

//collection to store books and borrowed flag
Dictionary<string, bool> books = new Dictionary<string, bool>
{
    { book1, false },
    { book2, false },
    { book3, false },
    { book4, false },
    { book5, false }
};

//Collection to track user name and book title for borrowed books
Dictionary<string, List<string>> borrowedBooks = new Dictionary<string, List<string>>();

//method to prompt user to enter a book title, if slot empty add else inform user no more books can be added
void AddBook()
{
    Console.WriteLine("Enter the title of the book you want to add:");
    string newBook = Console.ReadLine();
    //if number of books is less than maxCapacity, add the book to the collection
    if (books.Count < maxCapacity)
    {
        if (!books.ContainsKey(newBook))
        {
            books.Add(newBook, false);
            Console.WriteLine($"Book '{newBook}' added to the library.");
        }
        else
        {
            Console.WriteLine($"Book '{newBook}' already exists in the library.");
        }
    }
    else
    {
        Console.WriteLine("Library is full. Cannot add more books.");
    }
}

//Method to remove a book from the library by title ignoring case sensitivity and matching the title
void RemoveBook()
{
    Console.WriteLine("Enter the title of the book you want to remove:");
    string bookToRemove = Console.ReadLine();
    //remove ther bookToRemove from the books dictionary if the title matches ignoring case sensitivity and book is not borrwed
    bool removed = books.Remove(bookToRemove, out bool isBorrowed) && !isBorrowed;

    if (removed)
    {
        Console.WriteLine($"Book '{bookToRemove}' removed from the library.");
    }
    else
    {
        Console.WriteLine($"Book '{bookToRemove}' not found in the library.");
    }
}

//Display all the books in the library
void DisplayBooks()
{
    Console.WriteLine("Books in the library:");
    //display the keys of the books dictionary and indicate if the book is borrowed or available
    foreach (var book in books)
    {
        string status = book.Value ? "Borrowed" : "Available";
        Console.WriteLine($"- {book.Key} ({status})");
    }
}

//Search method to search a book by title ignoring case sensitivity and matching the title
void SearchBook()
{
    Console.WriteLine("Enter the title of the book you want to search:");
    string bookToSearch = Console.ReadLine();
    //loop through the books dictionary and check if the title matches ignoring case sensitivity
    foreach (var book in books)
    {
        if (string.Equals(book.Key, bookToSearch, StringComparison.OrdinalIgnoreCase))
        {
            //check if found book is borrowed or available
            string status = book.Value ? "Borrowed" : "Available";
            Console.WriteLine($"Book '{book.Key}' is {status} in the library.");
            //exit method if book is found
            return;
        }
    }
    //if book is not found, inform user
    Console.WriteLine($"Book '{bookToSearch}' not found in the library.");
    
}

//Method to borrow book, prompt user to enter name and book title, check if book is available and boorwed book for the user is below 3
void BorrowBook()
{
    Console.WriteLine("Enter your name:");
    string userName = Console.ReadLine();
    Console.WriteLine("Enter the title of the book you want to borrow:");
    string bookToBorrow = Console.ReadLine();

    foreach (var book in books)
    {
        if (string.Equals(book.Key, bookToBorrow, StringComparison.OrdinalIgnoreCase))
        {
            //check if found book is borrowed or available
            string status = book.Value ? "Borrowed" : "Available";
            //if book is available, check if user has borrowed less than 3 books
            if (!book.Value)
            {
                if (!borrowedBooks.ContainsKey(userName))
                {
                    borrowedBooks[userName] = new List<string>();
                }

                if (borrowedBooks[userName].Count < 3)
                {
                    books[book.Key] = true; // Mark the book as borrowed
                    borrowedBooks[userName].Add(book.Key); // Add the book to the user's borrowed list
                    Console.WriteLine($"Book '{book.Key}' has been borrowed by {userName}.");
                }
                else
                {
                    Console.WriteLine($"{userName} has already borrowed 3 books. Cannot borrow more.");
                }
            }
            else
            {
                Console.WriteLine($"Book '{book.Key}' is already borrowed.");
            }
        }
    }
    //if book is not found, inform user
    Console.WriteLine($"Book '{bookToBorrow}' not found in the library.");
}

//method to check in a book, prompt user to enter name and book title, check if book is borrowed by the user and return it
void CheckInBook()
{
    Console.WriteLine("Enter your name:");
    string userName = Console.ReadLine();
    Console.WriteLine("Enter the title of the book you want to check in:");
    string bookToCheckIn = Console.ReadLine();

    if (borrowedBooks.ContainsKey(userName) && borrowedBooks[userName].Contains(bookToCheckIn))
    {
        books[bookToCheckIn] = false; // Mark the book as available
        borrowedBooks[userName].Remove(bookToCheckIn); // Remove the book from the user's borrowed list
        Console.WriteLine($"Book '{bookToCheckIn}' has been checked in by {userName}.");
    }
    else
    {
        Console.WriteLine($"{userName} has not borrowed the book '{bookToCheckIn}'.");
    }
}


//starter method to show menu and prompt user to choose an option or to exit application
void ShowMenu()
{
    while (true)
    {
        Console.WriteLine("\nLibrary Management System");
        Console.WriteLine("1. Display all books");
        Console.WriteLine("2. Add a book");
        Console.WriteLine("3. Remove a book");
        Console.WriteLine("4. Search for a book");
        Console.WriteLine("5. Borrow a book");
        Console.WriteLine("6. Check in a book");
        Console.WriteLine("7. Exit");
        Console.Write("Choose an option: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                DisplayBooks();
                break;
            case "2":
                AddBook();
                break;
            case "3":
                RemoveBook();
                break;
            case "4":
                SearchBook();
                break;
            case "5":
                BorrowBook();
                break;
            case "6":
                CheckInBook();
                break;
            case "7":
                Console.WriteLine("Exiting the application.");
                return;
            default:
                Console.WriteLine("Invalid option. Please try again.");
                break;
        }
    }
}

//start the application
ShowMenu();





