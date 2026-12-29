using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000187")]
internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>
{
	[Token(Token = "0x40004EC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004ED")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionId;

	[Token(Token = "0x40004EE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_HostAddress;

	[Token(Token = "0x40004EF")]
	[FieldOffset(Offset = "0x18")]
	private uint m_NumOpenPublicConnections;

	[Token(Token = "0x40004F0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Settings;

	[Token(Token = "0x40004F1")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_OwnerUserId;

	[Token(Token = "0x40004F2")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_OwnerServerClientId;

	[Token(Token = "0x6000849")]
	[Address(RVA = "0x1B5BBD0", Offset = "0x1B57BD0", Length = "0x168")]
	public unsafe void Get(out SessionDetailsInfo other)
	{
		other.SessionId__BackingField = null;
		other.NumOpenPublicConnections__BackingField = 0u;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDC8F0]
		object obj = 0;
		other.OwnerUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj2 = 0;
		Helper.Get(m_SessionId, out Utf8String to);
		other.SessionId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_HostAddress, out Utf8String to2);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to2;
		// not recovered: Method not found @1833880
		other.NumOpenPublicConnections__BackingField = m_NumOpenPublicConnections;
		Helper.Get<SessionDetailsSettingsInternal, SessionDetailsSettings>(m_Settings, out SessionDetailsSettings? to3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		other.Settings__BackingField = to3;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		Helper.Get(m_OwnerServerClientId, out Utf8String to4);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj7 = to4;
		// not recovered: Method not found @1833880
	}
}
