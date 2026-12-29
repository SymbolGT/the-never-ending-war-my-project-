using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000537")]
internal struct PermissionStatusInternal : IGettable<PermissionStatus>
{
	[Token(Token = "0x4000E30")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E31")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Name;

	[Token(Token = "0x4000E32")]
	[FieldOffset(Offset = "0x10")]
	private KWSPermissionStatus m_Status;

	[Token(Token = "0x6001655")]
	[Address(RVA = "0x1B9ABA4", Offset = "0x1B96BA4", Length = "0x90")]
	public void Get(out PermissionStatus other)
	{
		other = default;
	}
}
