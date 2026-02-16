namespace Books.Domain.Entities;

public sealed class BookAuthor : BaseEntity
{
    public Guid BookId { get; private set; }
    public Book Book { get; private set; } = null!;

    public Guid AuthorId { get; private set; }
    public Author Author { get; private set; } = null!;

    private BookAuthor() { } // Required by EF

    public BookAuthor(Guid bookId, Guid authorId)
    {
        BookId = bookId;
        AuthorId = authorId;
    }
}
