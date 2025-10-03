namespace hw1.Models;

public class Book : IBook
{
    public string Title { get; }
    public string Author { get; }
    public string ISBN { get; }
    public int Copies { get; set; }

    public Book(string title, string author, string isbn, int copies)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        Copies = copies;
    }

    public override string ToString() => $"{Title} ({Author}) [{ISBN}]";
}