using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000577")]
internal struct GetFriendAtIndexOptionsInternal : ISettable<GetFriendAtIndexOptions>, IDisposable
{
	[Token(Token = "0x4000EE3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000EE4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EE5")]
	[FieldOffset(Offset = "0x10")]
	private int m_Index;

	[Token(Token = "0x6001742")]
	[Address(RVA = "0x1B9DB8C", Offset = "0x1B99B8C", Length = "0x88")]
	public void Set(ref GetFriendAtIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetFriendAtIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Index = other.Index__BackingField;
	}

	[Token(Token = "0x6001743")]
	[Address(RVA = "0x1B9E874", Offset = "0x1B9A874", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetFriendAtIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
