using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000427")]
internal struct LeaveRTCRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveRTCRoomCallbackInfo>
{
	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000447")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001281")]
		[Address(RVA = "0x1B86998", Offset = "0x1B82998", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0x1B869A0", Offset = "0x1B829A0", Length = "0xC0")]
	public unsafe void Get(out LeaveRTCRoomCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LobbyId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_LobbyId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
