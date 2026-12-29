using System;
using System.Runtime.CompilerServices;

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
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000CF1")]
	[Address(RVA = "0x1B70864", Offset = "0x1B6C864", Length = "0xF4")]
	public unsafe void Get(out QueryJoinRoomTokenCompleteCallbackInfo other)
	{
		other.QueryId__BackingField = 0u;
		other.ResultCode__BackingField = Result.Success;
		other.RoomName__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientBaseUrl, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to3;
		// not recovered: Method not found @1833880
		_ = m_QueryId;
		_ = m_TokenCount;
	}
}
