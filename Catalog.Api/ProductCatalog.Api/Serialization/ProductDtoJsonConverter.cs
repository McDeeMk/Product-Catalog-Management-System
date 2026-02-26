using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProductCatalog.Core.Models;

namespace ProductCatalog.Api.Serialization
{
    public class ProductDtoJsonConverter : JsonConverter<ProductDto>
    {
        public override ProductDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            return new ProductDto
            {
                Id = GetInt(root, "id"),
                Name = GetString(root, "name") ?? string.Empty,
                Sku = GetString(root, "sku") ?? string.Empty,
                Description = GetString(root, "description") ?? string.Empty,
                Price = GetDecimal(root, "price"),
                Quantity = GetInt(root, "quantity"),
                CategoryId = GetInt(root, "categoryId"),
                CreatedAt = GetDateTime(root, "createdAt"),
                UpdatedAt = GetDateTime(root, "updatedAt")
            };
        }

        public override void Write(Utf8JsonWriter writer, ProductDto value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            writer.WriteNumber("id", value.Id);
            writer.WriteString("name", value.Name);
            writer.WriteString("description", value.Description);
            writer.WriteString("sku", value.Sku);
            writer.WriteNumber("price", Math.Round(value.Price, 2));
            writer.WriteNumber("quantity", value.Quantity);
            writer.WriteNumber("categoryId", value.CategoryId);
            writer.WriteString("createdAt", value.CreatedAt.ToString("yyyy-MM-dd"));
            writer.WriteString("updatedAt", value.UpdatedAt.ToString("yyyy-MM-dd"));

            writer.WriteEndObject();
        }

        // Helper methods to tolerate string/number/null inputs

        private static int GetInt(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
                return default;

            try
            {
                return prop.ValueKind switch
                {
                    JsonValueKind.Number => prop.GetInt32(),
                    JsonValueKind.String when int.TryParse(prop.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var i) => i,
                    JsonValueKind.True => 1,
                    JsonValueKind.False => 0,
                    _ => default
                };
            }
            catch
            {
                // fallback: try parsing as long then cast
                if (prop.TryGetInt64(out var l) && l >= int.MinValue && l <= int.MaxValue)
                    return (int)l;

                return default;
            }
        }

        private static decimal GetDecimal(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
                return default;

            try
            {
                return prop.ValueKind switch
                {
                    JsonValueKind.Number => prop.GetDecimal(),
                    JsonValueKind.String when decimal.TryParse(prop.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) => d,
                    _ => default
                };
            }
            catch
            {
                return default;
            }
        }

        private static string? GetString(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
                return null;

            return prop.ValueKind switch
            {
                JsonValueKind.String => prop.GetString(),
                JsonValueKind.Number => prop.GetRawText(), // preserve numeric text
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => prop.GetRawText()
            };
        }

        private static DateTime GetDateTime(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind == JsonValueKind.Null)
                return DateTime.MinValue;

            // If it's a string, try parse ISO or common formats
            if (prop.ValueKind == JsonValueKind.String)
            {
                var s = prop.GetString();
                if (!string.IsNullOrWhiteSpace(s) && DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dt))
                    return dt.ToLocalTime();

                // try parse as ISO with ParseExact fallback
                if (!string.IsNullOrWhiteSpace(s) && DateTime.TryParseExact(s,
                        new[] { "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ssZ", "o", "s" },
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                        out dt))
                    return dt.ToLocalTime();

                return DateTime.MinValue;
            }

            // If it's a number, interpret as Unix timestamp (seconds or milliseconds)
            if (prop.ValueKind == JsonValueKind.Number)
            {
                try
                {
                    if (prop.TryGetInt64(out var unix))
                    {
                        // heuristics: if value looks like milliseconds (>= 1e12) treat as ms
                        if (Math.Abs(unix) > 9999999999L)
                        {
                            return DateTimeOffset.FromUnixTimeMilliseconds(unix).LocalDateTime;
                        }
                        else
                        {
                            return DateTimeOffset.FromUnixTimeSeconds(unix).LocalDateTime;
                        }
                    }
                }
                catch
                {
                    // fall through to default
                }
            }

            return DateTime.MinValue;
        }
    }
}
