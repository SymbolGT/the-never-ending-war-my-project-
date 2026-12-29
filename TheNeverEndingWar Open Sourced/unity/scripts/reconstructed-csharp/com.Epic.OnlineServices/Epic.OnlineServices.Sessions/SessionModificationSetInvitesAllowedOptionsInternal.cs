using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019C")]
internal struct SessionModificationSetInvitesAllowedOptionsInternal : ISettable<SessionModificationSetInvitesAllowedOptions>, IDisposable
{
	[Token(Token = "0x4000532")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000533")]
	[FieldOffset(Offset = "0x4")]
	private int m_InvitesAllowed;

	[Token(Token = "0x60008A5")]
	[Address(RVA = "0x1B5CA24", Offset = "0x1B58A24", Length = "0x78")]
	public void Set(ref SessionModificationSetInvitesAllowedOptions other)
	{
		m_ApiVersion = 1;
		bool flag = !other.InvitesAllowed__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetInvitesAllowedOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
	}

	[Token(Token = "0x60008A6")]
	[Address(RVA = "0x1B5CF58", Offset = "0x1B58F58", Length = "0x4")]
	public void Dispose()
	{
	}
}
