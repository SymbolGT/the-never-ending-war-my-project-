using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000822")]
internal struct DefinitionInternal : IGettable<Definition>
{
	[Token(Token = "0x40016B2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016B3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016B4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40016B5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Description;

	[Token(Token = "0x40016B6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LockedDisplayName;

	[Token(Token = "0x40016B7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LockedDescription;

	[Token(Token = "0x40016B8")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_HiddenDescription;

	[Token(Token = "0x40016B9")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_CompletionDescription;

	[Token(Token = "0x40016BA")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_UnlockedIconId;

	[Token(Token = "0x40016BB")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_LockedIconId;

	[Token(Token = "0x40016BC")]
	[FieldOffset(Offset = "0x50")]
	private int m_IsHidden;

	[Token(Token = "0x40016BD")]
	[FieldOffset(Offset = "0x54")]
	private int m_StatThresholdsCount;

	[Token(Token = "0x40016BE")]
	[FieldOffset(Offset = "0x58")]
	private IntPtr m_StatThresholds;

	[Token(Token = "0x60021DF")]
	[Address(RVA = "0x1BCA47C", Offset = "0x1BC647C", Length = "0x20C")]
	public unsafe void Get(out Definition other)
	{
		other.StatThresholds__BackingField = null;
		other.AchievementId__BackingField = null;
		other.Description__BackingField = null;
		other.LockedDescription__BackingField = null;
		other.CompletionDescription__BackingField = null;
		other.LockedIconId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CE09E8]
		object obj = 0;
		Helper.Get(m_AchievementId, out Utf8String to);
		other.AchievementId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_Description, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj3 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_LockedDisplayName, out Utf8String to4);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj4 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_LockedDescription, out Utf8String to5);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_HiddenDescription, out Utf8String to6);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_CompletionDescription, out Utf8String to7);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj7 = to7;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockedIconId, out Utf8String to8);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj8 = to8;
		// not recovered: Method not found @1833880
		Helper.Get(m_LockedIconId, out Utf8String to9);
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		obj9 = to9;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsHidden, out bool to10);
		other.IsHidden__BackingField = to10;
		Helper.Get<StatThresholdsInternal, StatThresholds>(m_StatThresholds, out var to11, m_StatThresholdsCount, isArrayItemAllocated: false);
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 80));
		obj10 = to11;
		// not recovered: Method not found @1833880
	}
}
