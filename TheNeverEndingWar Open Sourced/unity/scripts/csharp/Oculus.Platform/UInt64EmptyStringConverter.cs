using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000E")]
public class UInt64EmptyStringConverter : JsonConverter<ulong>
{
	[Preserve]
	[Token(Token = "0x600002A")]
	[Address(RVA = "0x2F5FDB4", Offset = "0x2F5BDB4", Length = "0x8")]
	public UInt64EmptyStringConverter()
	{
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x2F5FDBC", Offset = "0x2F5BDBC", Length = "0x28")]
	public override void WriteJson(JsonWriter writer, ulong value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x2F5FDE4", Offset = "0x2F5BDE4", Length = "0x218")]
	public override ulong ReadJson(JsonReader reader, Type objectType, ulong existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return 0uL;
	}
}
