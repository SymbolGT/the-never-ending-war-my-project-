using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000793")]
internal struct SetPersistentSettingOptionsValueInternal : ISettable<SetPersistentSettingOptionsValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001F60")]
	[Address(RVA = "0x1BBF784", Offset = "0x1BBB784", Length = "0x120")]
	public void Set(ref SetPersistentSettingOptionsValue other)
	{
	}

	[Token(Token = "0x6001F61")]
	[Address(RVA = "0x1BBF8A4", Offset = "0x1BBB8A4", Length = "0x58")]
	public void Dispose()
	{
	}
}
