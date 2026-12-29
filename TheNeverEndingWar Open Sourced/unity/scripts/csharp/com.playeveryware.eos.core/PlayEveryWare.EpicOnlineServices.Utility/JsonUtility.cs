using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009B")]
public static class JsonUtility
{
	[Token(Token = "0x400017E")]
	private static readonly JsonSerializerSettings s_serializerSettings;

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1F17A18", Offset = "0x1F13A18", Length = "0x260")]
	private static bool TryFromJson<T>(string json, out T obj)
	{
		obj = default;
		return false;
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x1BEC814", Offset = "0x1BE8814", Length = "0xA0")]
	public static string ToJson(object obj, bool pretty = false)
	{
		return null;
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x1F16EB4", Offset = "0x1F12EB4", Length = "0x74")]
	public static T FromJson<T>(string json)
	{
		return default;
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x1F172F8", Offset = "0x1F132F8", Length = "0x100")]
	public static T FromJsonFile<T>(string filepath)
	{
		return default;
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x1F173F8", Offset = "0x1F133F8", Length = "0x288")]
	public static void FromJsonOverwrite<T>(string json, T obj)
	{
	}
}
