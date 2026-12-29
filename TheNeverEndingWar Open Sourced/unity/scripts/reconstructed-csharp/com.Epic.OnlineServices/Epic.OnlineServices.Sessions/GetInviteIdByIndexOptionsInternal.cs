using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012B")]
internal struct GetInviteIdByIndexOptionsInternal : ISettable<GetInviteIdByIndexOptions>, IDisposable
{
	[Token(Token = "0x400045F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000460")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000461")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x6000709")]
	[Address(RVA = "0x1B55CCC", Offset = "0x1B51CCC", Length = "0x84")]
	public void Set(ref GetInviteIdByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetInviteIdByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Index = other.Index__BackingField;
	}

	[Token(Token = "0x600070A")]
	[Address(RVA = "0x1B55D50", Offset = "0x1B51D50", Length = "0x54")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetInviteIdByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
