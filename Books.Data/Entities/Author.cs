using Books.Domain.Entities;

public sealed class Author : BaseEntity
{
    public string Name { get; private set; }

    private readonly List<BookAuthor> _bookAuthors = new();
    public IReadOnlyCollection<BookAuthor> BookAuthors => _bookAuthors;

    public IEnumerable<Book> Books => _bookAuthors.Select(x => x.Book);

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Author() { } // EF
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public Author(string name)
    {
        Name = name;
    }
}