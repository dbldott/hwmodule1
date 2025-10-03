using System;
using hw1.Models;
using hw1;

class Program
{
    static void Main()
    {
        ILibrary library = new Library();

        library.AddBook(new Book("Book1", "Author1", "111", 2));
        library.AddBook(new Book("Book2", "Author2", "222", 1));

        library.AddReader(new Reader(1, "Reader1"));
        library.AddReader(new Reader(2, "Reader2"));

        library.BorrowBook(1, "111");
        library.BorrowBook(2, "222");
        library.ReturnBook(1, "111");
    }
}