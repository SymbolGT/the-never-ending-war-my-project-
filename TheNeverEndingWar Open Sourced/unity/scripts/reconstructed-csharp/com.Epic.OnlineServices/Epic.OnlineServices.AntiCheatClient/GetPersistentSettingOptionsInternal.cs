using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000766")]
internal struct GetPersistentSettingOptionsInternal : ISettable<GetPersistentSettingOptions>, IDisposable
{
	[Token(Token = "0x4001469")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400146A")]
	[FieldOffset(Offset = "0x4")]
	private AntiCheatClientPersistentSetting m_Setting;

	[Token(Token = "0x400146B")]
	[FieldOffset(Offset = "0x8")]
	private uint m_OutValueStringBufferLength;

	[Token(Token = "0x6001EBE")]
	[Address(RVA = "0x1BBC838", Offset = "0x1BB8838", Length = "0x1C")]
	public void Set(ref GetPersistentSettingOptions other)
	{
		m_ApiVersion = 1;
		m_Setting = other.Setting__BackingField;
		m_OutValueStringBufferLength = other.OutValueStringBufferLength__BackingField;
	}

	[Token(Token = "0x6001EBF")]
	[Address(RVA = "0x1BBD8A0", Offset = "0x1BB98A0", Length = "0x4")]
	public void Dispose()
	{
	}
}
