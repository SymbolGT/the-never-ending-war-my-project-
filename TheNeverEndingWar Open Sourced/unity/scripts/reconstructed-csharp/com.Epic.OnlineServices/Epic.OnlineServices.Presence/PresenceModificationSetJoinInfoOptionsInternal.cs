using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033B")]
internal struct PresenceModificationSetJoinInfoOptionsInternal : ISettable<PresenceModificationSetJoinInfoOptions>, IDisposable
{
	[Token(Token = "0x4000966")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000967")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_JoinInfo;

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0x1B79834", Offset = "0x1B75834", Length = "0x7C")]
	public void Set(ref PresenceModificationSetJoinInfoOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.JoinInfo__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetJoinInfoOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000EFB")]
	[Address(RVA = "0x1B79EC4", Offset = "0x1B75EC4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetJoinInfoOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
