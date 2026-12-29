using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000A")]
public class EnumArrayDescriptionConverter<T> : JsonConverter where T : struct
{
	[Preserve]
	[Token(Token = "0x600001B")]
	[Address(RVA = "0x27153CC", Offset = "0x27113CC", Length = "0x8")]
	public EnumArrayDescriptionConverter()
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x27153D4", Offset = "0x27113D4", Length = "0x50")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x2715424", Offset = "0x2711424", Length = "0x1E0")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x2715604", Offset = "0x2711604", Length = "0x208")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x271580C", Offset = "0x271180C", Length = "0x230")]
	private string GetDescription(T value)
	{
		return null;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x2715A3C", Offset = "0x2711A3C", Length = "0x22C")]
	private T FromDescription(string description)
	{
		return default;
	}
}
