using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x200001F")]
public sealed class Common
{
	[Token(Token = "0x4000027")]
	public const int EPICACCOUNTID_MAX_LENGTH = 32;

	[Token(Token = "0x4000028")]
	public const ulong INVALID_NOTIFICATIONID = 0uL;

	[Token(Token = "0x4000029")]
	public static readonly Utf8String IPT_UNKNOWN;

	[Token(Token = "0x400002A")]
	public const int OPT_EPIC = 100;

	[Token(Token = "0x400002B")]
	public const int OPT_UNKNOWN = 0;

	[Token(Token = "0x400002C")]
	public const int PRODUCTUSERID_MAX_LENGTH = 32;

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x1B4715C", Offset = "0x1B4315C", Length = "0xD4")]
	public static Result ToString(ArraySegment<byte> byteArray, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1B2FDA4", Offset = "0x1B2BDA4", Length = "0x18")]
	public static Utf8String ToString(ArraySegment<byte> byteArray)
	{
		return null;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1B2FCF0", Offset = "0x1B2BCF0", Length = "0x7C")]
	public static bool IsOperationComplete(Result result)
	{
		return false;
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1B47230", Offset = "0x1B43230", Length = "0x7C")]
	public static Utf8String ToString(Result result)
	{
		return null;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1B472AC", Offset = "0x1B432AC", Length = "0x8")]
	public Common()
	{
	}
}
