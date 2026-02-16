namespace Books.Application.Dtos;

public record BookCreateDto(
    string Title,
    string Description,
    DateTime PublishedDate,
    IReadOnlyCollection<string> AuthorNames);