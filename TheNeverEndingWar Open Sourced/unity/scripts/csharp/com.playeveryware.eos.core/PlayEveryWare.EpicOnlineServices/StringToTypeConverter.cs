using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000036")]
public class StringToTypeConverter<T> : JsonConverter
{
	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _targetType;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _underlyingType;

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x2358FF0", Offset = "0x2354FF0", Length = "0x20")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x23585C0", Offset = "0x23545C0", Length = "0x1BC")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x235877C", Offset = "0x235477C", Length = "0x2BC")]
	private static object ConvertToken(JToken token, Type targetType)
	{
		return null;
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x2359568", Offset = "0x2355568", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x2358A38", Offset = "0x2354A38", Length = "0xA0")]
	public StringToTypeConverter()
	{
	}
}
