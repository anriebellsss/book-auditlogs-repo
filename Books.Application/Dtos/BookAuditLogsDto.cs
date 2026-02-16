namespace Books.Application.Dtos;

public record BookAuditLogsDto(
    Guid Id,
    Guid BookId,
    string BookTitle,
    string Description,
    DateTime ChangedDate);