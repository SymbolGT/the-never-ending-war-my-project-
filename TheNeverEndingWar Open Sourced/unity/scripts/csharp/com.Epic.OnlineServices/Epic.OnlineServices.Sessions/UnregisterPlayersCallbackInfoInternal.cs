using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BF")]
internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>
{
	[Token(Token = "0x40005AB")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UnregisteredPlayers;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x18")]
	private uint m_UnregisteredPlayersCount;

	[Token(Token = "0x17000192")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x1B60998", Offset = "0x1B5C998", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x1B609A0", Offset = "0x1B5C9A0", Length = "0xD8")]
	public void Get(out UnregisterPlayersCallbackInfo other)
	{
		other = default;
	}
}
