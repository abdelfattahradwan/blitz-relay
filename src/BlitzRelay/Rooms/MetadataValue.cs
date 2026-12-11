using BlitzRelay.Serialization;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BlitzRelay.Rooms;

[Union]
[JsonConverter(typeof(MetadataValueJsonConverter))]
internal readonly struct MetadataValue
{
	private static readonly object NumberCase = new();

	private static readonly object TrueCase = true;

	private static readonly object FalseCase = false;

	private readonly object? _value;

	private readonly double _number;

	public MetadataValue(string value)
	{
		_value = value;
	}

	public MetadataValue(double value)
	{
		_value = NumberCase;

		_number = value;
	}

	public MetadataValue(bool value)
	{
		_value = value ? TrueCase : FalseCase;
	}

	public object? Value
	{
		get => ReferenceEquals(_value, NumberCase) ? _number : _value;
	}

	public bool HasValue
	{
		get => _value is not null;
	}

	public bool TryGetValue([NotNullWhen(true)] out string? value)
	{
		value = _value as string;

		return value is not null;
	}

	public bool TryGetValue(out double value)
	{
		value = _number;

		return ReferenceEquals(_value, NumberCase);
	}

	public bool TryGetValue(out bool value)
	{
		value = ReferenceEquals(_value, TrueCase);

		return value || ReferenceEquals(_value, FalseCase);
	}
}
