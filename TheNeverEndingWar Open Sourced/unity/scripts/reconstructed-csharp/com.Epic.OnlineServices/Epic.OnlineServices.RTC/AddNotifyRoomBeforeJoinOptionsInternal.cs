using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C7")]
internal struct AddNotifyRoomBeforeJoinOptionsInternal : ISettable<AddNotifyRoomBeforeJoinOptions>, IDisposable
{
	[Token(Token = "0x4000832")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000833")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000D26")]
	[Address(RVA = "0x1B71674", Offset = "0x1B6D674", Length = "0x7C")]
	public void Set(ref AddNotifyRoomBeforeJoinOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRoomBeforeJoinOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000D27")]
	[Address(RVA = "0x1B716F0", Offset = "0x1B6D6F0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRoomBeforeJoinOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
