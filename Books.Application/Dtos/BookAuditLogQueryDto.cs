using Books.Application.Enums;

namespace Books.Application.Dtos;

public record BookAuditLogQueryDto(
    List<BookAuditLogColumnDto> Filters,
    AuditLogColumnEnum SortBy = AuditLogColumnEnum.ChangedDate,
    bool Ascending = true,
    int Page = 1,
    int PageSize = 20
);