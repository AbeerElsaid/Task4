namespace Task4;

internal class Member
{
    private int memberId;
    private string name = string.Empty;
    private List<Book> borrowedBooks = new List<Book>();

    public int MemberId
    {
        get { return memberId; }
        init { memberId = value; }
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public List<Book> BorrowedBooks
    {
        get { return borrowedBooks; }
        set { borrowedBooks = value; }
    }

    public Member(int memberId, string name)
    {
        this.MemberId = memberId;
        this.Name = name;
    }

    public bool BorrowBook(Book book)
    {
        if (book.IsAvailable)
        {
            BorrowedBooks.Add(book);
            book.IsAvailable = false;
            return true;
        }
        return false;
    }

    public bool ReturnBook(Book book)
    {
        for (int i = 0; i < BorrowedBooks.Count; i++)
        {
            if (BorrowedBooks[i].BookId == book.BookId)
            {
                BorrowedBooks.RemoveAt(i);
                book.IsAvailable = true;
                return true;
            }
        }

        return false;
    }

    public string PrintDetails()
    {
        string borrowedBooksDetails = "";
        if(BorrowedBooks.Count > 0)
        {
            borrowedBooksDetails = ": ";
            for (int i = 0; i < BorrowedBooks.Count; i++)
            {
                if (i == BorrowedBooks.Count - 1)
                {
                    borrowedBooksDetails += BorrowedBooks[i].Title;

                }
                else
                {
                    borrowedBooksDetails += BorrowedBooks[i].Title + ", ";
                }
            }
        }
        return $"Member ID: {MemberId}, Name: {Name}, Borrowed Books ({BorrowedBooks.Count}){borrowedBooksDetails}";
    }

}
