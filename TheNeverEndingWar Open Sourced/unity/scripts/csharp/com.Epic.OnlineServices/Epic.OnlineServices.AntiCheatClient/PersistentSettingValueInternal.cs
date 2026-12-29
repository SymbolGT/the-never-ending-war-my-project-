using Cpp2ILInjected;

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
	public void Get(out PersistentSettingValue other)
	{
		other = default;
	}
}
