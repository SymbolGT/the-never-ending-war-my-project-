using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B8")]
internal struct QueryJoinRoomTokenCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryJoinRoomTokenCompleteCallbackInfo>
{
	[Token(Token = "0x4000800")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000801")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000802")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000803")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ClientBaseUrl;

	[Token(Token = "0x4000804")]
	[FieldOffset(Offset = "0x20")]
	private uint m_QueryId;

	[Token(Token = "0x4000805")]
	[FieldOffset(Offset = "0x24")]
	private uint m_TokenCount;

	[Token(Token = "0x170002A0")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000CF0")]
		[Address(RVA = "0x1B7085C", Offset = "0x1B6C85C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000CF1")]
	[Address(RVA = "0x1B70864", Offset = "0x1B6C864", Length = "0xF4")]
	public void Get(out QueryJoinRoomTokenCompleteCallbackInfo other)
	{
		other = default;
	}
}
