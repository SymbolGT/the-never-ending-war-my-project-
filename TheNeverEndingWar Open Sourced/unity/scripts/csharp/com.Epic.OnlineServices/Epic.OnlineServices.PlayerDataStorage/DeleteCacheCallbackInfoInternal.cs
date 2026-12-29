using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000358")]
internal struct DeleteCacheCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteCacheCallbackInfo>
{
	[Token(Token = "0x40009AD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40009AE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40009AF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700034E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F5A")]
		[Address(RVA = "0x1B7AD30", Offset = "0x1B76D30", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F5B")]
	[Address(RVA = "0x1B7AD38", Offset = "0x1B76D38", Length = "0xD4")]
	public void Get(out DeleteCacheCallbackInfo other)
	{
		other = default;
	}
}
