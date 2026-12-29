using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000791")]
internal struct SetPersistentSettingOptionsInternal : ISettable<SetPersistentSettingOptions>, IDisposable
{
	[Token(Token = "0x40014BE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014BF")]
	[FieldOffset(Offset = "0x4")]
	private AntiCheatClientPersistentSetting m_Setting;

	[Token(Token = "0x40014C0")]
	[FieldOffset(Offset = "0x8")]
	private AttributeType m_ValueType;

	[Token(Token = "0x40014C1")]
	[FieldOffset(Offset = "0x10")]
	private SetPersistentSettingOptionsValueInternal m_Value;

	[Token(Token = "0x6001F53")]
	[Address(RVA = "0x1BBD4B8", Offset = "0x1BB94B8", Length = "0xD4")]
	public unsafe void Set(ref SetPersistentSettingOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_Setting = other.Setting__BackingField;
		object obj = default;
		SetPersistentSettingOptionsValue? setPersistentSettingOptionsValue = (SetPersistentSettingOptionsValue)(&obj);
		object obj2 = default;
		Helper.Set((SetPersistentSettingOptionsValue?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<SetPersistentSettingOptionsInternal, SetPersistentSettingOptionsValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptions&)+28]
		m_ValueType = AttributeType.Boolean;
	}

	[Token(Token = "0x6001F54")]
	[Address(RVA = "0x1BBF564", Offset = "0x1BBB564", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetPersistentSettingOptionsInternal, SetPersistentSettingOptionsValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
