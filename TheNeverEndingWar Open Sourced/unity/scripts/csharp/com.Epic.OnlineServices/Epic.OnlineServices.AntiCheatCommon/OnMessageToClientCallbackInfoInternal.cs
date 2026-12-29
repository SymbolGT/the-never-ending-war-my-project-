using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000742")]
internal struct OnMessageToClientCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToClientCallbackInfo>
{
	[Token(Token = "0x40013FA")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40013FB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40013FC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_MessageData;

	[Token(Token = "0x40013FD")]
	[FieldOffset(Offset = "0x18")]
	private uint m_MessageDataSizeBytes;

	[Token(Token = "0x17000775")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001E54")]
		[Address(RVA = "0x1BBB410", Offset = "0x1BB7410", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001E55")]
	[Address(RVA = "0x1BBB418", Offset = "0x1BB7418", Length = "0xC8")]
	public void Get(out OnMessageToClientCallbackInfo other)
	{
		other = default;
	}
}
