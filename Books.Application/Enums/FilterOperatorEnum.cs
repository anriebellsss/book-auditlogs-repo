using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Books.Application.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FilterOperator
{
    [EnumMember(Value = "Equals")]
    Equals,

    [EnumMember(Value = "Contains")]
    Contains,      // LIKE '%value%'

    [EnumMember(Value = "StartsWith")]
    StartsWith,    // LIKE 'value%'

    [EnumMember(Value = "EndsWith")]
    EndsWith,      // LIKE '%value'

    // Numeric/Date operators
    [EnumMember(Value = "GreaterThan")]
    GreaterThan,   // > value

    [EnumMember(Value = "GreaterThanOrEqual")]
    GreaterThanOrEqual, // >= value

    [EnumMember(Value = "LessThan")]
    LessThan,      // < value

    [EnumMember(Value = "LessThanOrEqual")]
    LessThanOrEqual // <= value
}