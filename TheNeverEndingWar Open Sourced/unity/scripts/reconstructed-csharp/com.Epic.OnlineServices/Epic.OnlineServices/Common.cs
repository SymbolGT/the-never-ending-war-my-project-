using System;
using System.Runtime.CompilerServices;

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
	public unsafe static Result ToString(ArraySegment<byte> byteArray, out Utf8String outBuffer)
	{
		Helper.Set(byteArray, ref System.Runtime.CompilerServices.Unsafe.As<Utf8String, IntPtr>(ref outBuffer), out var arrayLength);
		IntPtr intPtr = Helper.AddAllocation(1024u);
		uint length = default;
		uint inOutBufferLength = default;
		Result result = Bindings.EOS_ByteArray_ToString((IntPtr)(int)arrayLength, length, intPtr, ref inOutBufferLength);
		Helper.Dispose(ref *(IntPtr*)(&arrayLength));
		IntPtr intPtr2 = default;
		Helper.Get(intPtr, out *(Utf8String*)intPtr2);
		IntPtr value = default;
		Helper.Dispose(ref value);
		return result;
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1B2FDA4", Offset = "0x1B2BDA4", Length = "0x18")]
	public unsafe static Utf8String ToString(ArraySegment<byte> byteArray)
	{
		IntPtr intPtr = default;
		Result result = ToString(byteArray, out *(Utf8String*)intPtr);
		Utf8String result2 = default;
		return result2;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1B2FCF0", Offset = "0x1B2BCF0", Length = "0x7C")]
	public static bool IsOperationComplete(Result result)
	{
		int num = Bindings.EOS_EResult_IsOperationComplete(result);
		Helper.Get(num, out bool to);
		return to;
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1B47230", Offset = "0x1B43230", Length = "0x7C")]
	public static Utf8String ToString(Result result)
	{
		IntPtr intPtr = Bindings.EOS_EResult_ToString(result);
		Helper.Get(intPtr, out Utf8String to);
		return to;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1B472AC", Offset = "0x1B432AC", Length = "0x8")]
	public Common()
	{
	}
}
