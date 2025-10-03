namespace hw1.Models;

public interface ILibrary
{
    void AddBook(IBook book);
    void AddReader(IReader reader);
    void BorrowBook(int readerId, string isbn);
    void ReturnBook(int readerId, string isbn);
}