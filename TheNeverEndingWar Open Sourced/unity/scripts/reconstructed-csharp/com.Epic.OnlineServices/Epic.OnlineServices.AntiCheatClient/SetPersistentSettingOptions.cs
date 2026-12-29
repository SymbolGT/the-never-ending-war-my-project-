using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000790")]
public struct SetPersistentSettingOptions
{
	[Token(Token = "0x170007B2")]
	[field: Token(Token = "0x40014BC")]
	[field: FieldOffset(Offset = "0x0")]
	public AntiCheatClientPersistentSetting Setting
	{
		[Token(Token = "0x6001F4F")]
		[Address(RVA = "0x1BBF514", Offset = "0x1BBB514", Length = "0x8")]
		get;
		[Token(Token = "0x6001F50")]
		[Address(RVA = "0x1BBF51C", Offset = "0x1BBB51C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007B3")]
	[field: Token(Token = "0x40014BD")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SetPersistentSettingOptionsValue Value
	{
		[CompilerGenerated]
		[Token(Token = "0x6001F51")]
		[Address(RVA = "0x1BBF524", Offset = "0x1BBB524", Length = "0x18")]
		readonly get
		{
			SetPersistentSettingOptionsValue setPersistentSettingOptionsValue = default;
			((SetPersistentSettingOptionsValue*)(nint)setPersistentSettingOptionsValue)->m_AsBool = (bool?)field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptions)+28]
			((SetPersistentSettingOptionsValue*)(nint)setPersistentSettingOptionsValue)->m_ValueType = AttributeType.Boolean;
			return (SetPersistentSettingOptionsValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001F52")]
		[Address(RVA = "0x1BBF53C", Offset = "0x1BBB53C", Length = "0x28")]
		set
		{
			_ = value.m_ValueType;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptionsValue)+10]
			_ = 0;
			field = value.m_AsBool;
			// not recovered: Method not found @1833880
		}
	}
}
