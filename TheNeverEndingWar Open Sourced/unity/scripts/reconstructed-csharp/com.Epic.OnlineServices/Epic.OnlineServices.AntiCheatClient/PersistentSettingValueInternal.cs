using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000781")]
internal struct PersistentSettingValueInternal : IGettable<PersistentSettingValue>
{
	[Token(Token = "0x4001487")]
	[FieldOffset(Offset = "0x0")]
	private AttributeType m_ValueType;

	[Token(Token = "0x4001488")]
	[FieldOffset(Offset = "0x4")]
	private int m_IsDefaultValue;

	[Token(Token = "0x4001489")]
	[FieldOffset(Offset = "0x8")]
	private PersistentSettingValueValueInternal m_Value;

	[Token(Token = "0x6001F14")]
	[Address(RVA = "0x1BBEE54", Offset = "0x1BBAE54", Length = "0xC8")]
	public unsafe void Get(out PersistentSettingValue other)
	{
		other.IsDefaultValue__BackingField = false;
		_ = 0;
		_ = 0;
		Helper.Get(m_IsDefaultValue, out bool to);
		other.IsDefaultValue__BackingField = to;
		PersistentSettingValueValueInternal persistentSettingValueValueInternal = (PersistentSettingValueValueInternal)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		int? arrayLength = default;
		((PersistentSettingValueValueInternal*)persistentSettingValueValueInternal)->Get(out var other2, m_ValueType, arrayLength);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		other.Value__BackingField = other2;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
	}
}
