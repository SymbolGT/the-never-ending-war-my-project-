using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000D")]
public class UInt64ArrayAsStringConverter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000026")]
	[Address(RVA = "0x2F5FA90", Offset = "0x2F5BA90", Length = "0x8")]
	public UInt64ArrayAsStringConverter()
	{
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x2F5FA98", Offset = "0x2F5BA98", Length = "0x54")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x2F5FAEC", Offset = "0x2F5BAEC", Length = "0x19C")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x2F5FC88", Offset = "0x2F5BC88", Length = "0x12C")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}
}
