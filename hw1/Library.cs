using System;
using System.Collections.Generic;
using hw1.Models;

namespace hw1;

public class Library : ILibrary
{
    private readonly List<IBook> books = new();
    private readonly List<IReader> readers = new();

    public void AddBook(IBook book) => books.Add(book);
    public void AddReader(IReader reader) => readers.Add(reader);

    public void BorrowBook(int readerId, string isbn)
    {
        var reader = readers.Find(r => r.Id == readerId);
        var book = books.Find(b => b.ISBN == isbn);
        if (book != null && book.Copies > 0 && reader != null)
        {
            book.Copies--;
            reader.BorrowedBooks.Add(book);
            Console.WriteLine($"{reader.Name} взял книгу \"{book.Title}\"");
        }
    }

    public void ReturnBook(int readerId, string isbn)
    {
        var reader = readers.Find(r => r.Id == readerId);
        var book = reader?.BorrowedBooks.Find(b => b.ISBN == isbn);
        if (book != null && reader != null)
        {
            book.Copies++;
            reader.BorrowedBooks.Remove(book);
            Console.WriteLine($"{reader.Name} вернул книгу \"{book.Title}\"");
        }
    }
}