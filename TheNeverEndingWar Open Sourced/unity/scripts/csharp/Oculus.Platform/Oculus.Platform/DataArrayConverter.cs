using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Token(Token = "0x200007B")]
public class DataArrayConverter<T> : JsonConverter
{
	[Token(Token = "0x1700001D")]
	public override bool CanWrite
	{
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x257C054", Offset = "0x2578054", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Preserve]
	[Token(Token = "0x600017F")]
	[Address(RVA = "0x257BBC4", Offset = "0x2577BC4", Length = "0x8")]
	public DataArrayConverter()
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x257BBCC", Offset = "0x2577BCC", Length = "0x50")]
	public override bool CanConvert(Type objectType)
	{
		return false;
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x257BC1C", Offset = "0x2577C1C", Length = "0x438")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x257C05C", Offset = "0x257805C", Length = "0x34")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}
}
