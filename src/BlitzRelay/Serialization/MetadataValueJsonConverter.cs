using BlitzRelay.Rooms;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlitzRelay.Serialization;

internal sealed class MetadataValueJsonConverter : JsonConverter<MetadataValue>
{
	public override MetadataValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		switch (reader.TokenType)
		{
			case JsonTokenType.String:
			{
				return new MetadataValue(reader.GetString()!);
			}

			case JsonTokenType.Number:
			{
				double number = reader.GetDouble();

				return double.IsFinite(number) ? new MetadataValue(number) : throw new JsonException("Metadata numbers must be finite.");
			}

			case JsonTokenType.True:
			{
				return new MetadataValue(true);
			}

			case JsonTokenType.False:
			{
				return new MetadataValue(false);
			}

			case JsonTokenType.Null:
			{
				return default(MetadataValue);
			}

			default:
			{
				throw new JsonException("Metadata values must be strings, numbers, or booleans.");
			}
		}
	}

	public override void Write(Utf8JsonWriter writer, MetadataValue value, JsonSerializerOptions options)
	{
		switch (value)
		{
			case string text:
			{
				writer.WriteStringValue(text);

				break;
			}

			case double number:
			{
				writer.WriteNumberValue(number);

				break;
			}

			case bool boolean:
			{
				writer.WriteBooleanValue(boolean);

				break;
			}

			default:
			{
				writer.WriteNullValue();

				break;
			}
		}
	}
}
