namespace hw1.Models;

public interface IBook
{
    string Title { get; }
    string Author { get; }
    string ISBN { get; }
    int Copies { get; set; }
}