namespace Books.Domain.Entities;

public sealed class Book : BaseEntity
{
    public string Title { get; private set; }

    public string Description { get; private set; }

    public DateTime PublishedDate { get; private set; }

    private readonly List<BookAuthor> _bookAuthors = new();
    public IReadOnlyCollection<BookAuthor> BookAuthors => _bookAuthors;
    
    public IEnumerable<Author> Authors => _bookAuthors.Select(x => x.Author);

    //// Book-AuditLog relationship
    //private readonly List<BookAuditLog> _auditLogs = new();
    //public IReadOnlyCollection<BookAuditLog> AuditLogs => _auditLogs;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Book() { } // Required by EF
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public Book(
        string title,
        string description,
        DateTime publishedDate,
        IReadOnlyCollection<Author> authors)
    {
        Title = title;
        Description = description;
        PublishedDate = publishedDate;

        foreach (var author in authors)
        {
            AddAuthor(author);
        }
    }

    public void Update(
        string title,
        string description,
        DateTime? publishedDate)
    {
        Title = string.IsNullOrWhiteSpace(title) 
            ? Title 
            : title;

        Description = string.IsNullOrWhiteSpace(description) 
            ? Description 
            : description;

        PublishedDate = publishedDate ?? PublishedDate;
    }

    public void AddAuthor(Author author)
    {
        if (_bookAuthors.Any(x => x.AuthorId == author.Id))
            return;

        _bookAuthors.Add(new BookAuthor(Id, author.Id));
    }

    public void RemoveAuthor(Guid authorId)
    {
        var link = _bookAuthors.FirstOrDefault(x => x.AuthorId == authorId);
        if (link is not null)
            _bookAuthors.Remove(link);
    }
}
