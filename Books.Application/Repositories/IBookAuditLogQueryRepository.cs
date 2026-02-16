using Books.Application.Dtos;
using Books.Application.Enums;
using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface IBookAuditLogQueryRepository
{
    Task<IReadOnlyCollection<BookAuditLog>> GetFilteredAuditLogsAsync(
        List<BookAuditLogColumnDto> filters,
        AuditLogColumnEnum sortBy = AuditLogColumnEnum.ChangedDate,
        bool ascending = true,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
