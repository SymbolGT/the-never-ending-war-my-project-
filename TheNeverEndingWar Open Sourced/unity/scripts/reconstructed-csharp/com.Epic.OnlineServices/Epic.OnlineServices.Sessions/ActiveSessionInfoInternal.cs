using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000101")]
internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>
{
	[Token(Token = "0x400040E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400040F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x4000410")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000411")]
	[FieldOffset(Offset = "0x18")]
	private OnlineSessionState m_State;

	[Token(Token = "0x4000412")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SessionDetails;

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x1B54948", Offset = "0x1B50948", Length = "0x128")]
	public unsafe void Get(out ActiveSessionInfo other)
	{
		other.SessionName__BackingField = null;
		other.State__BackingField = OnlineSessionState.NoSession;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		_ = 0;
		Helper.Get(m_SessionName, out Utf8String to);
		other.SessionName__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		_ = m_State;
		Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(m_SessionDetails, out SessionDetailsInfo? _);
		object obj4 = obj2 + 16;
		// not recovered: Method not found @3AE3D60
		object obj5 = obj2 + 24;
		// not recovered: Method not found @1833880
	}
}
