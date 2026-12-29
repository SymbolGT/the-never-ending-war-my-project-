using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000331")]
internal struct PresenceChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PresenceChangedCallbackInfo>
{
	[Token(Token = "0x400093A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400093B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400093C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PresenceUserId;

	[Token(Token = "0x1700032B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x1B78698", Offset = "0x1B74698", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0x1B786A0", Offset = "0x1B746A0", Length = "0xEC")]
	public void Get(out PresenceChangedCallbackInfo other)
	{
		other = default;
	}
}
