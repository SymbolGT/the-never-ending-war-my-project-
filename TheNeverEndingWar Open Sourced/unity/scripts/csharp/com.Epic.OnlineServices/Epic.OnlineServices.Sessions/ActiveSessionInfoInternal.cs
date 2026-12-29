using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000101")]
internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>
{
	[Token(Token = "0x400040E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400040F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x4000410")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000411")]
	[FieldOffset(Offset = "0x18")]
	private OnlineSessionState m_State;

	[Token(Token = "0x4000412")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SessionDetails;

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x1B54948", Offset = "0x1B50948", Length = "0x128")]
	public void Get(out ActiveSessionInfo other)
	{
		other = default;
	}
}
