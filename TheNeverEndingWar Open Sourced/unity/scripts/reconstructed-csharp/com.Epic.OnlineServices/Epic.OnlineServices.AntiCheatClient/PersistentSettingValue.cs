using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000780")]
public struct PersistentSettingValue
{
	[Token(Token = "0x1700079B")]
	[field: Token(Token = "0x4001485")]
	[field: FieldOffset(Offset = "0x0")]
	public bool IsDefaultValue
	{
		[Token(Token = "0x6001F10")]
		[Address(RVA = "0x1BBEE04", Offset = "0x1BBAE04", Length = "0x8")]
		get;
		[Token(Token = "0x6001F11")]
		[Address(RVA = "0x1BBEE0C", Offset = "0x1BBAE0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700079C")]
	[field: Token(Token = "0x4001486")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe PersistentSettingValueValue Value
	{
		[CompilerGenerated]
		[Token(Token = "0x6001F12")]
		[Address(RVA = "0x1BBEE14", Offset = "0x1BBAE14", Length = "0x18")]
		readonly get
		{
			PersistentSettingValueValue persistentSettingValueValue = default;
			((PersistentSettingValueValue*)(nint)persistentSettingValueValue)->m_AsBool = (bool?)field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatClient.PersistentSettingValue)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatClient.PersistentSettingValue)+28]
			((PersistentSettingValueValue*)(nint)persistentSettingValueValue)->m_ValueType = AttributeType.Boolean;
			return (PersistentSettingValueValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001F13")]
		[Address(RVA = "0x1BBEE2C", Offset = "0x1BBAE2C", Length = "0x28")]
		set
		{
			_ = value.m_ValueType;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (Epic.OnlineServices.AntiCheatClient.PersistentSettingValueValue)+10]
			_ = 0;
			field = value.m_AsBool;
			// not recovered: Method not found @1833880
		}
	}
}
