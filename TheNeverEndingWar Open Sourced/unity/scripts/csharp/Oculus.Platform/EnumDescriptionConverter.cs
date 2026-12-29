using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000B")]
public class EnumDescriptionConverter<T> : JsonConverter<T> where T : struct
{
	[Preserve]
	[Token(Token = "0x6000021")]
	[Address(RVA = "0x27162DC", Offset = "0x27122DC", Length = "0x14")]
	public EnumDescriptionConverter()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x27162F0", Offset = "0x27122F0", Length = "0xD8")]
	public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x27163C8", Offset = "0x27123C8", Length = "0x270")]
	public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return default;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x2716638", Offset = "0x2712638", Length = "0x230")]
	private string GetDescription(T value)
	{
		return null;
	}
}
