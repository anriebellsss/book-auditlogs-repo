namespace Books.Application.Dtos;

public record BookUpdateDto(
    string Title,
    string Description,
    DateTime PublishedDate,
    IReadOnlyCollection<string> AuthorNames);