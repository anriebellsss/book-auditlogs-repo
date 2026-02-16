using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Books.Application.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AuditLogColumnEnum
{
    [EnumMember(Value = "BookId")]
    BookId,

    [EnumMember(Value = "BookTitle")]
    BookTitle,

    [EnumMember(Value = "PublishedDate")]
    PublishedDate,

    [EnumMember(Value = "AuthorName")]
    AuthorName,

    [EnumMember(Value = "ChangedDate")]
    ChangedDate
}