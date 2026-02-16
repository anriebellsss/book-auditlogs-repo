using Books.Application.Common;
using Books.Application.Dtos;
using Books.Application.Enums;
using Books.Application.Repositories;
using MediatR;

namespace Books.Application.Queries;

public record GetBookAuditLogsQuery(
    List<BookAuditLogColumnDto> Filters,
    AuditLogColumnEnum SortBy = AuditLogColumnEnum.ChangedDate,
    bool Ascending = true,
    int Page = 1,
    int PageSize = 20
) : IQuery<IReadOnlyCollection<BookAuditLogsDto>>;

public sealed class GetBookAuditLogsQueryHandler(
    IBookAuditLogQueryRepository auditLogQueryRepository)
    : IRequestHandler<GetBookAuditLogsQuery, IReadOnlyCollection<BookAuditLogsDto>>
{
    public async Task<IReadOnlyCollection<BookAuditLogsDto>> Handle(
        GetBookAuditLogsQuery request,
        CancellationToken cancellationToken)
    {
        var auditLogs = await auditLogQueryRepository
            .GetFilteredAuditLogsAsync(
                request.Filters,
                request.SortBy,
                request.Ascending,
                request.Page,
                request.PageSize,
                cancellationToken);

        if (!auditLogs.Any())
        {
            return [];
        }

        var auditLogsDto =
            auditLogs.Select(x => new BookAuditLogsDto(
                x.Id,
                x.BookId.GetValueOrDefault(),
                x.Book!.Title,
                x.Description,
                x.ChangedDate
            )).ToList();

        return auditLogsDto;
    }
}
