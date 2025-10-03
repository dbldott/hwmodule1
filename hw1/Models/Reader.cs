using System.Collections.Generic;

namespace hw1.Models;

public class Reader : IReader
{
    public int Id { get; }
    public string Name { get; }
    public List<IBook> BorrowedBooks { get; }

    public Reader(int id, string name)
    {
        Id = id;
        Name = name;
        BorrowedBooks = new List<IBook>();
    }
}