using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FE")]
internal struct SendDataOptionsInternal : ISettable<SendDataOptions>, IDisposable
{
	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000648")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000649")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400064A")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Data;

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0x1B6471C", Offset = "0x1B6071C", Length = "0xA0")]
	public void Set(ref SendDataOptions other)
	{
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0x1B64C40", Offset = "0x1B60C40", Length = "0x70")]
	public void Dispose()
	{
	}
}
