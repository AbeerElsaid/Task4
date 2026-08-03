namespace Task4;

internal class Book
{
    private int bookId;
    private string title = string.Empty;
    private string author = string.Empty;
    private bool isAvailable = true;

    public int BookId {
        get { return bookId; } 
        init { bookId = value; } 
    }
    public string Title
    {
        get { return title; }
        set { title = value; }
    }
    public string Author
    {
        get { return author; }
        set { author = value; }
    }
    public bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }

    public Book(int bookId, string title, string author)
    {
        this.BookId = bookId;
        this.Title = title;
        this.Author = author;
    }

    public string PrintDetails()
    {
        return $"Book ID: {BookId}, Title: {Title}, Author: {Author}, Available: {IsAvailable}";
    }
}
