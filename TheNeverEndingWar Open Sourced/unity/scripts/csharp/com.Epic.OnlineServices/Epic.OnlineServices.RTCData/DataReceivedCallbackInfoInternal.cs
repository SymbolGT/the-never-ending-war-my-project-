using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EC")]
internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>
{
	[Token(Token = "0x4000626")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000627")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000628")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000629")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x400062A")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Data;

	[Token(Token = "0x400062B")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x170001C5")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x1B62D64", Offset = "0x1B5ED64", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60009D1")]
	[Address(RVA = "0x1B62D6C", Offset = "0x1B5ED6C", Length = "0x140")]
	public void Get(out DataReceivedCallbackInfo other)
	{
		other = default;
	}
}
