namespace Books.Application.Dtos;

public record BookDto(
    Guid Id,
    string Title,
    string Description,
    DateTime PublishedDate,
    IReadOnlyCollection<string> AuthorNames);