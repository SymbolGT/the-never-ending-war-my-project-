using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002C3")]
internal struct AddNotifyDisconnectedOptionsInternal : ISettable<AddNotifyDisconnectedOptions>, IDisposable
{
	[Token(Token = "0x4000829")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400082A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400082B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x6000D1C")]
	[Address(RVA = "0x1B71464", Offset = "0x1B6D464", Length = "0x8C")]
	public void Set(ref AddNotifyDisconnectedOptions other)
	{
	}

	[Token(Token = "0x6000D1D")]
	[Address(RVA = "0x1B714F0", Offset = "0x1B6D4F0", Length = "0x64")]
	public void Dispose()
	{
	}
}
