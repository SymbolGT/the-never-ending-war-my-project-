using Cpp2ILInjected;
using Newtonsoft.Json;

namespace Oculus.Platform.Models;

[Token(Token = "0x20000FA")]
public class Error
{
	[Token(Token = "0x40002E4")]
	private static readonly JsonSerializerSettings ErrorDeserializationSettings;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x10")]
	public readonly int Code;

	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0x14")]
	public readonly int HttpCode;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0x18")]
	public readonly string Message;

	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x2F93FE4", Offset = "0x2F8FFE4", Length = "0x48")]
	public Error(int code, string message, int httpCode = -1)
	{
	}

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x2F9402C", Offset = "0x2F9002C", Length = "0x188")]
	public static Error FromStatus(HorizonStatus status)
	{
		return null;
	}
}
