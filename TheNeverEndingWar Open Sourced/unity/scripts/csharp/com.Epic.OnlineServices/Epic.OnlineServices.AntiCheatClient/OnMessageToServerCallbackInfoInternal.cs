using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000779")]
internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>
{
	[Token(Token = "0x4001480")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001481")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_MessageData;

	[Token(Token = "0x4001482")]
	[FieldOffset(Offset = "0x10")]
	private uint m_MessageDataSizeBytes;

	[Token(Token = "0x17000798")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001EFA")]
		[Address(RVA = "0x1BBE598", Offset = "0x1BBA598", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001EFB")]
	[Address(RVA = "0x1BBE5A0", Offset = "0x1BBA5A0", Length = "0xC0")]
	public void Get(out OnMessageToServerCallbackInfo other)
	{
		other = default;
	}
}
