using System;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000030")]
public class GuidConverter : JsonConverter
{
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1BD8714", Offset = "0x1BD4714", Length = "0xD0")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x1BD87E4", Offset = "0x1BD47E4", Length = "0x1B8")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x1BD899C", Offset = "0x1BD499C", Length = "0x8C")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x1BD8A28", Offset = "0x1BD4A28", Length = "0x8")]
	public GuidConverter()
	{
	}
}
