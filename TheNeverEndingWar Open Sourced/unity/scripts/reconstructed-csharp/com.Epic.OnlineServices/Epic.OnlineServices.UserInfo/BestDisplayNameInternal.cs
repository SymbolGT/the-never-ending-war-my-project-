using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002A")]
internal struct BestDisplayNameInternal : IGettable<BestDisplayName>
{
	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DisplayNameSanitized;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Nickname;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x28")]
	private uint m_PlatformType;

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x1B47C18", Offset = "0x1B43C18", Length = "0x110")]
	public unsafe void Get(out BestDisplayName other)
	{
		other.PlatformType__BackingField = 0u;
		other.UserId__BackingField = null;
		other.DisplayNameSanitized__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		EpicAccountId epicAccountId = default;
		other.UserId__BackingField = epicAccountId;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayNameSanitized, out Utf8String to2);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj3 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_Nickname, out Utf8String to3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj4 = to3;
		// not recovered: Method not found @1833880
		_ = m_PlatformType;
	}
}
