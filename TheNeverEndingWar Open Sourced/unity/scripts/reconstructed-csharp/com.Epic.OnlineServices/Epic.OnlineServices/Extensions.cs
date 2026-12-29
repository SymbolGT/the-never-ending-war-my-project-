using System;

namespace Epic.OnlineServices;

[Token(Token = "0x200000D")]
public static class Extensions
{
	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1B2FCEC", Offset = "0x1B2BCEC", Length = "0x4")]
	public static bool IsOperationComplete(this Result result)
	{
		return Common.IsOperationComplete(result);
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x1B2FD6C", Offset = "0x1B2BD6C", Length = "0x38")]
	public unsafe static Utf8String ToHexString(this byte[] byteArray)
	{
		// not recovered: Method not found @2724808
		Result result = Common.ToString((ArraySegment<byte>)0, out *(Utf8String*)null);
		return null;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x1B2FDBC", Offset = "0x1B2BDBC", Length = "0x18")]
	public unsafe static Utf8String ToHexString(this ArraySegment<byte> arraySegment)
	{
		IntPtr intPtr = default;
		Result result = Common.ToString(arraySegment, out *(Utf8String*)intPtr);
		Utf8String result2 = default;
		return result2;
	}
}
