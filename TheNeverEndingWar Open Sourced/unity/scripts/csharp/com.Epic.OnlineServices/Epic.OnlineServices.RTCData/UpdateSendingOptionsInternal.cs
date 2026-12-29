using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000206")]
internal struct UpdateSendingOptionsInternal : ISettable<UpdateSendingOptions>, IDisposable
{
	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000670")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000671")]
	[FieldOffset(Offset = "0x18")]
	private int m_DataEnabled;

	[Token(Token = "0x6000A47")]
	[Address(RVA = "0x1B64B6C", Offset = "0x1B60B6C", Length = "0x9C")]
	public void Set(ref UpdateSendingOptions other)
	{
	}

	[Token(Token = "0x6000A48")]
	[Address(RVA = "0x1B650EC", Offset = "0x1B610EC", Length = "0x64")]
	public void Dispose()
	{
	}
}
