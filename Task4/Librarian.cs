namespace Task4;

internal class Librarian
{
    private int librarianId;
    private string name = string.Empty;
    private string department = string.Empty;

    public int LibrarianId
    {
        get { return librarianId; }
        init { librarianId = value; }
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public string Department
    {
        get { return department; }
        set { department = value; }
    }

    public Librarian(int librarianId, string name, string department)
    {
        this.LibrarianId = librarianId;
        this.Name = name;
        this.Department = department;
    }

    public string PrintDetails()
    {
        return $"Librarian ID: {LibrarianId}, Name: {Name}, Department: {Department}";
    }
}
