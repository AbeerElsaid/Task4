namespace Task4;

internal class Library
{
    private List <Book> books = new List<Book>();
    private List<Member> members = new List<Member>();
    private List<Librarian> librarians = new List<Librarian>();

    public List<Book> Books
    {
        get { return books; }
        set { books = value; }
    }

    public List<Member> Members
    {
        get { return members; }
        set { members = value; }
    }

    public List<Librarian> Librarians
    {
        get { return librarians; }
        set { librarians = value; }
    }


    public bool AddBook(Book book)
    {
        foreach(var b in Books)
        {
            if (b.BookId == book.BookId)
            {
                return false; 
            }
        }
        Books.Add(book);
        return true;
    }

    public bool AddMember(Member member)
    {
        foreach (var m in Members)
        {
            if (m.MemberId == member.MemberId)
            {
                return false;
            }
        }
        Members.Add(member);
        return true;
    }

    public bool AddLibrarian(Librarian librarian)
    {
        foreach (var l in Librarians)
        {
            if (l.LibrarianId == librarian.LibrarianId)
            {
                return false;
            }
        }
        Librarians.Add(librarian);
        return true;
    }

    public Book? FindBook(int bookId)
    {
        foreach (var book in Books)
        {
            if (book.BookId == bookId)
            {
                return book;
            }
        }
        return null;
    }

    public List<Book> FindBook(string title)
    {
        List<Book> foundBooks = new List<Book>();
        foreach (var book in Books)
        {
            if(book.Title.ToLower() == title.ToLower())
            {
                foundBooks.Add(book);
            }
        }
        return foundBooks;
    }

    public Member? FindMember(int memberId)
    {
        foreach (var member in Members)
        {
            if (member.MemberId == memberId)
            {
                return member;
            }
        }
        return null;
    }

    public List<Member> FindMember(string name)
    {
        List<Member> foundMembers = new List<Member>();
        foreach (var member in Members)
        {
            if (member.Name.ToLower() == name.ToLower())
            {
                foundMembers.Add(member);
            }
        }
        return foundMembers;
    }

    public Librarian? FindLibrarian(int librarianId)
    {
        foreach (var librarian in Librarians)
        {
            if (librarian.LibrarianId == librarianId)
            {
                return librarian;
            }
        }
        return null;
    }

    public List<Librarian> FindLibrarian(string name)
    {
        List<Librarian> foundLibrarians = new List<Librarian>();
        foreach (var librarian in Librarians)
        {
            if (librarian.Name.ToLower() == name.ToLower())
            {
                foundLibrarians.Add(librarian);
            }
        }
        return foundLibrarians;
    }

    public bool BorrowBookForMember(int memberId, int bookId)
    {
        Member? member = FindMember(memberId);
        Book? book = FindBook(bookId);
        if (member != null && book != null)
        {
            return member.BorrowBook(book);
        }
        return false;
    }

    public bool ReturnBookForMember(int memberId, int bookId)
    {
        Member? member = FindMember(memberId);
        Book? book = FindBook(bookId);

        if (member != null && book != null)
        {
            return member.ReturnBook(book);
        }

        return false;
    }

    public bool IsBookBorrowedByMember(int memberId, int bookId)
    {
        Member? member = FindMember(memberId);
        Book? book = FindBook(bookId);
        if (member != null && book != null)
        {
            foreach (var borrowedBook in member.BorrowedBooks)
            {
                if (borrowedBook.BookId == book.BookId)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public List<Book> BooksAvailable()
    {
        List<Book> availableBooks = new List<Book>();
        foreach (var book in Books)
        {
            if (book.IsAvailable)
            {
                availableBooks.Add(book);
            }
        }
        return availableBooks;
    }
}
