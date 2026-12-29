using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A2")]
internal struct EnumerateModsCallbackInfoInternal : ICallbackInfoInternal, IGettable<EnumerateModsCallbackInfo>
{
	[Token(Token = "0x4000A67")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A68")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A69")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A6A")]
	[FieldOffset(Offset = "0x18")]
	private ModEnumerationType m_Type;

	[Token(Token = "0x170003A5")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001091")]
		[Address(RVA = "0x1B8056C", Offset = "0x1B7C56C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001092")]
	[Address(RVA = "0x1B80574", Offset = "0x1B7C574", Length = "0xDC")]
	public void Get(out EnumerateModsCallbackInfo other)
	{
		other = default;
	}
}
