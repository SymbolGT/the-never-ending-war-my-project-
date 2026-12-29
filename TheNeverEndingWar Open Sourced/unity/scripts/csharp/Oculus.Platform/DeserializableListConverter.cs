using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x2000009")]
public class DeserializableListConverter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000017")]
	[Address(RVA = "0x2F5F224", Offset = "0x2F5B224", Length = "0x8")]
	public DeserializableListConverter()
	{
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x2F5F22C", Offset = "0x2F5B22C", Length = "0xEC")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x2F5F318", Offset = "0x2F5B318", Length = "0x434")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x2F5F75C", Offset = "0x2F5B75C", Length = "0x204")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}
}
