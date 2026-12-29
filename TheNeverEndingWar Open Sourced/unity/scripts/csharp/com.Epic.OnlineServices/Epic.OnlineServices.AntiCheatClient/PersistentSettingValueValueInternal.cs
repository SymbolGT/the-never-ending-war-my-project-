using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000783")]
internal struct PersistentSettingValueValueInternal : IGettable<PersistentSettingValueValue, AttributeType>
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400148E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400148F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001490")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001F20")]
	[Address(RVA = "0x1BBEF1C", Offset = "0x1BBAF1C", Length = "0x12C")]
	public void Get(out PersistentSettingValueValue other, AttributeType enumValue, int? arrayLength)
	{
		other = default;
	}
}
