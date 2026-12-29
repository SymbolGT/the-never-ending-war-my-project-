using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012F")]
internal struct JoinSessionAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinSessionAcceptedCallbackInfo>
{
	[Token(Token = "0x400046A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400046B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400046C")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_UiEventId;

	[Token(Token = "0x17000118")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000719")]
		[Address(RVA = "0x1B55EE4", Offset = "0x1B51EE4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600071A")]
	[Address(RVA = "0x1B55EEC", Offset = "0x1B51EEC", Length = "0xD0")]
	public void Get(out JoinSessionAcceptedCallbackInfo other)
	{
		other = default;
	}
}
