using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000392")]
internal struct ReadFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileCallbackInfo>
{
	[Token(Token = "0x4000A1E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A1F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A20")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A21")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Filename;

	[Token(Token = "0x17000383")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600103F")]
		[Address(RVA = "0x1B7FD2C", Offset = "0x1B7BD2C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001040")]
	[Address(RVA = "0x1B7FD34", Offset = "0x1B7BD34", Length = "0xF4")]
	public void Get(out ReadFileCallbackInfo other)
	{
		other = default;
	}
}
