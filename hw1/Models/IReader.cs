using System.Collections.Generic;

namespace hw1.Models;

public interface IReader
{
    int Id { get; }
    string Name { get; }
    List<IBook> BorrowedBooks { get; }
}