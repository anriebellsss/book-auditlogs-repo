namespace Books.Domain.Entities;

public sealed class BookAuditLog : BaseEntity
{
    public Guid? BookId { get; private set; }  

    public Book? Book { get; private set; }

    public string Description { get; private set; }

    public DateTime ChangedDate { get; private set; }

    // EF Core requires a parameterless constructor
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private BookAuditLog() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    // Public factory method for creating logs
    public BookAuditLog(Guid bookId, string description)
    {
        BookId = bookId;
        Description = description;
        ChangedDate = DateTime.UtcNow;
    }
}
