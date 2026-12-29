using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000824")]
internal struct DefinitionV2Internal : IGettable<DefinitionV2>
{
	[Token(Token = "0x40016C9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016CA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016CB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UnlockedDisplayName;

	[Token(Token = "0x40016CC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_UnlockedDescription;

	[Token(Token = "0x40016CD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LockedDisplayName;

	[Token(Token = "0x40016CE")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LockedDescription;

	[Token(Token = "0x40016CF")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_FlavorText;

	[Token(Token = "0x40016D0")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_UnlockedIconURL;

	[Token(Token = "0x40016D1")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_LockedIconURL;

	[Token(Token = "0x40016D2")]
	[FieldOffset(Offset = "0x48")]
	private int m_IsHidden;

	[Token(Token = "0x40016D3")]
	[FieldOffset(Offset = "0x4C")]
	private uint m_StatThresholdsCount;

	[Token(Token = "0x40016D4")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_StatThresholds;

	[Token(Token = "0x60021F4")]
	[Address(RVA = "0x1BCA728", Offset = "0x1BC6728", Length = "0x1E8")]
	public unsafe void Get(out DefinitionV2 other)
	{
		other.AchievementId__BackingField = null;
		other.UnlockedDescription__BackingField = null;
		other.LockedDescription__BackingField = null;
		other.UnlockedIconURL__BackingField = null;
		other.IsHidden__BackingField = false;
		// not recovered: Unmanaged memory load: [3CE0A00]
		object obj = 0;
		Helper.Get(m_AchievementId, out Utf8String to);
		other.AchievementId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockedDisplayName, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockedDescription, out Utf8String to3);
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
		Helper.Get(m_FlavorText, out Utf8String to6);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockedIconURL, out Utf8String to7);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj7 = to7;
		// not recovered: Method not found @1833880
		Helper.Get(m_LockedIconURL, out Utf8String to8);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj8 = to8;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsHidden, out bool to9);
		other.IsHidden__BackingField = to9;
		Helper.Get<StatThresholdsInternal, StatThresholds>(m_StatThresholds, out var to10, m_StatThresholdsCount, isArrayItemAllocated: false);
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj9 = to10;
		// not recovered: Method not found @1833880
	}
}
