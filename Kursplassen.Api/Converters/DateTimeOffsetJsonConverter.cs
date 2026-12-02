using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Kursplassen.Api.Converters;

public class DateTimeOffsetJsonConverter
    : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException(
                "Date must be a valid ISO 8601 string.");
        }

        var value = reader.GetString();

        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, @"(?:Z|[+-]\d{2}:\d{2})\z"))
        {
            throw new JsonException(
                "Date must include an explicit timezone offset or Z.");
        }

        if (!reader.TryGetDateTimeOffset(out var date))
        {
            throw new JsonException(
                "Invalid date format. Use ISO 8601.");
        }

        return date.ToUniversalTime();
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateTimeOffset value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.UtcDateTime);
    }
}