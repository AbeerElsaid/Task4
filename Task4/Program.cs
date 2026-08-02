namespace Task4;

internal class Program
{
    static void Main(string[] args)
    {
        Library manager = new Library();
        bool exit = false;

        do
        {
            Console.WriteLine("\n======================================================================");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Add Member");
            Console.WriteLine("3. Add Librarian");
            Console.WriteLine("4. Borrow Book");
            Console.WriteLine("5. Return Book");
            Console.WriteLine("6. Show All Books");
            Console.WriteLine("7. Show All Members");
            Console.WriteLine("8. Show All Librarians");
            Console.WriteLine("9. Find Book by ID or Title");
            Console.WriteLine("10. Find Member by ID or Name");
            Console.WriteLine("11. Find Librarian by ID or Name");
            Console.WriteLine("12. Check if a Book is Borrowed by a Member");
            Console.WriteLine("13. Show Available Books");
            Console.WriteLine("14. Exit\n");

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();


            switch (choice)
            {
                case 1:
                    // Add Book
                    Console.Write("Enter Book ID: ");
                    int bookId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Book Title: ");
                    string bookTitle = Console.ReadLine()!;
                    Console.Write("Enter Book Author: ");
                    string bookAuthor = Console.ReadLine()!;
                    Console.WriteLine();
                    Book newBook = new Book(bookId, bookTitle, bookAuthor);
                    if(manager.AddBook(newBook))
                    {
                        Console.WriteLine("Book added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to add book. Book ID might already exist.");
                    }
                    break;
                case 2:
                    // Add Member
                    Console.Write("Enter Member ID: ");
                    int memberId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Member Name: ");
                    string memberName = Console.ReadLine()!;
                    Console.WriteLine();
                    Member newMember = new Member(memberId, memberName);
                    if (manager.AddMember(newMember))
                    {
                        Console.WriteLine("Member added successfully.");

                    }
                    else
                    {
                        Console.WriteLine("Failed to add member. Member ID might already exist.");
                    }
                    break;
                case 3:
                    // Add Librarian
                    Console.Write("Enter Librarian ID: ");
                    int librarianId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Librarian Name: ");
                    string librarianName = Console.ReadLine()!;
                    Console.Write("Enter Librarian Department: ");
                    string librarianDepartment = Console.ReadLine()!;
                    Console.WriteLine();
                    Librarian newLibrarian = new Librarian(librarianId, librarianName, librarianDepartment);
                    if(manager.AddLibrarian(newLibrarian))
                    {
                        Console.WriteLine("Librarian added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to add librarian. Librarian ID might already exist.");
                    }
                    break;
                case 4:
                    // Borrow Book
                    Console.Write("Enter Member ID: ");
                    int borrowMemberId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Book ID: ");
                    int borrowBookId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (manager.BorrowBookForMember(borrowMemberId, borrowBookId))
                    {
                        Console.WriteLine("Book borrowed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to borrow book. Check if the book is available and the member exists.");
                    }
                    break;
                case 5:
                    // Return Book
                    Console.Write("Enter Member ID: ");
                    int returnMemberId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Book ID: ");
                    int returnBookId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (manager.ReturnBookForMember(returnMemberId, returnBookId))
                    {
                        Console.WriteLine("Book returned successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to return book. Check if the book was borrowed by the member.");
                    }
                    break;
                case 6:
                    // Show All Books
                    if (manager.Books.Count == 0)
                    {
                        Console.WriteLine("No books available in the library.");

                    }
                    else
                    {
                        Console.WriteLine("Books in the library:");
                        foreach (var book in manager.Books)
                        {
                            Console.WriteLine(book.PrintDetails());
                        }
                    }
                        break;
                case 7:
                    // Show All Members
                    if (manager.Members.Count == 0)
                    {
                        Console.WriteLine("No members available in the library.");
                    }
                    else
                    {
                        Console.WriteLine("Members in the library:");
                        foreach (var member in manager.Members)
                        {
                            Console.WriteLine(member.PrintDetails());
                        }
                    }
                    break;
                case 8:
                    // Show All Librarians
                    if (manager.Librarians.Count == 0)
                    {
                        Console.WriteLine("No librarians available in the library.");
                    }
                    else
                    {
                        Console.WriteLine("Librarians in the library:");
                        foreach (var librarian in manager.Librarians)
                        {
                            Console.WriteLine(librarian.PrintDetails());
                        }
                    }
                    break;
                case 9:
                    // Find Book by ID or Title
                    Console.Write("Please choose 1 to search by ID or 2 to search by Title(All books with the same title will be displayed): ");
                    int searchChoice = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (searchChoice == 1)
                    {
                        Console.Write("Enter Book ID: ");
                        int searchBookId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine();
                        var foundBook = manager.FindBook(searchBookId);
                        if (foundBook == null)
                        {
                            Console.WriteLine("Book not found.");
                        }
                        else
                        {
                            Console.WriteLine(foundBook.PrintDetails());
                        }
                    }
                    else if (searchChoice == 2)
                    {
                        Console.Write("Enter Book Title: ");
                        string searchBookTitle = Console.ReadLine()!;
                        Console.WriteLine();
                        var foundBooks = manager.FindBook(searchBookTitle);
                        if (foundBooks.Count == 0)
                        {
                            Console.WriteLine("No books found with the given title.");
                        }
                        else
                        {
                            Console.WriteLine("Books found with the given title:\n");
                            foreach (var book in foundBooks)
                            {
                                Console.WriteLine(book.PrintDetails());
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please try again.\n");
                    }
                    break;
                case 10:
                    // Find Member by ID or Name
                    Console.Write("Please choose 1 to search by ID or 2 to search by Name(All members with the same name will be displayed): ");
                    int memberSearchChoice = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (memberSearchChoice == 1)
                    {
                        Console.Write("Enter Member ID: ");
                        int searchMemberId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine();
                        var foundMember = manager.FindMember(searchMemberId);
                        if (foundMember == null)
                        {
                            Console.WriteLine("Member not found.");
                        }
                        else
                        {
                            Console.WriteLine(foundMember.PrintDetails());
                        }
                    }else if (memberSearchChoice == 2)
                    {
                        Console.Write("Enter Member Name: ");
                        string searchMemberName = Console.ReadLine()!;
                        Console.WriteLine();
                        var foundMembers = manager.FindMember(searchMemberName);
                        if (foundMembers.Count == 0)
                        {
                            Console.WriteLine("No members found with the given name.");
                        }
                        else
                        {
                            Console.WriteLine("Members found with the given name:\n");
                            foreach (var member in foundMembers)
                            {
                                Console.WriteLine(member.PrintDetails());
                            }
                        }
                    }else
                    {
                        Console.WriteLine("Invalid choice. Please try again.\n");
                    }
                    break;
                case 11:
                    // Find Librarian by ID or Name
                    Console.Write("Please choose 1 to search by ID or 2 to search by Name(All librarians with the same name will be displayed): ");
                    int librarianSearchChoice = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (librarianSearchChoice == 1)
                    {
                        Console.Write("Enter Librarian ID: ");
                        int searchLibrarianId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine();
                        var foundLibrarian = manager.FindLibrarian(searchLibrarianId);
                        if (foundLibrarian == null)
                        {
                            Console.WriteLine("Librarian not found.");
                        }
                        else
                        {
                            Console.WriteLine(foundLibrarian.PrintDetails());
                        }
                    }else if (librarianSearchChoice == 2)
                    {
                        Console.Write("Enter Librarian Name: ");
                        string searchLibrarianName = Console.ReadLine()!;
                        Console.WriteLine();
                        var foundLibrarians = manager.FindLibrarian(searchLibrarianName);
                        if (foundLibrarians.Count == 0)
                        {
                            Console.WriteLine("No librarians found with the given name.");
                        }
                        else
                        {
                            Console.WriteLine("Librarians found with the given name:\n");
                            foreach (var librarian in foundLibrarians)
                            {
                                Console.WriteLine(librarian.PrintDetails());
                            }
                        }
                    }else
                    {
                        Console.WriteLine("Invalid choice. Please try again.");
                    }
                        break;
                case 12:
                    // Check if a Book is Borrowed by a Member
                    Console.Write("Enter Member ID: ");
                    int memberIdToCheck = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Book ID: ");
                    int bookIdToCheck = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    if (manager.IsBookBorrowedByMember(memberIdToCheck, bookIdToCheck))
                    {
                        Console.WriteLine("The book is currently borrowed by the member.");
                    }
                    else
                    {
                        Console.WriteLine("The book is not borrowed by the member.");
                    }
                    break;
                case 13:
                    // Show Available Books
                    var availableBooks = manager.BooksAvailable();
                    if (availableBooks.Count == 0)
                    {
                        Console.WriteLine("No available books in the library.");
                    }
                    else
                    {
                        Console.WriteLine($"Available books in the library ({availableBooks.Count}):");
                        foreach (var book in availableBooks)
                        {
                            Console.WriteLine(book.PrintDetails());
                        }
                    }
                    break;
                case 14:
                    exit = true;
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

        } while (!exit);
    }
}
