using Books.Application.Enums;

namespace Books.Application.Dtos;

public record BookAuditLogColumnDto(
    AuditLogColumnEnum Column,
    FilterOperator Operator,
    string Value
);