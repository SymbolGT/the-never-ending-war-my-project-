using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x2000008")]
internal class LenientNullableInt64Converter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000013")]
	[Address(RVA = "0x2F5EF34", Offset = "0x2F5AF34", Length = "0x8")]
	public LenientNullableInt64Converter()
	{
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x2F5EF3C", Offset = "0x2F5AF3C", Length = "0x54")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x2F5EF90", Offset = "0x2F5AF90", Length = "0x27C")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x2F5F20C", Offset = "0x2F5B20C", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}
}
