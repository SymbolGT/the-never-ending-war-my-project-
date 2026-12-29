using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000035")]
internal abstract class ListOfStringsToEnumConverter<TEnum> : JsonConverter where TEnum : struct
{
	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _targetType;

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x2A0D5AC", Offset = "0x2A095AC", Length = "0x18")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x2A0D5C4", Offset = "0x2A095C4", Length = "0x2FC")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x60000B9")]
	protected abstract TEnum FromStringArray(JArray array);

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x2A0D8C0", Offset = "0x2A098C0", Length = "0x394")]
	protected TEnum FromNumberValue(JToken token)
	{
		return default;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x2A0DC54", Offset = "0x2A09C54", Length = "0x48C")]
	protected TEnum FromStringArrayWithCustomMapping(JArray array, IDictionary<string, TEnum> customMappings)
	{
		return default;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x2A0E0E0", Offset = "0x2A0A0E0", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x2A0E0F8", Offset = "0x2A0A0F8", Length = "0x60")]
	protected ListOfStringsToEnumConverter()
	{
	}
}
