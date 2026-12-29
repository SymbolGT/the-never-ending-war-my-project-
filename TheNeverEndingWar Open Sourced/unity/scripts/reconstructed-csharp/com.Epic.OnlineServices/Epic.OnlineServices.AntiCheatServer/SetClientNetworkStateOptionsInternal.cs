using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070D")]
internal struct SetClientNetworkStateOptionsInternal : ISettable<SetClientNetworkStateOptions>, IDisposable
{
	[Token(Token = "0x40012D9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012DA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40012DB")]
	[FieldOffset(Offset = "0x10")]
	private int m_IsNetworkActive;

	[Token(Token = "0x6001D84")]
	[Address(RVA = "0x1BB8DD0", Offset = "0x1BB4DD0", Length = "0x80")]
	public void Set(ref SetClientNetworkStateOptions other)
	{
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle__BackingField;
		bool flag = !other.IsNetworkActive__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<SetClientNetworkStateOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
	}

	[Token(Token = "0x6001D85")]
	[Address(RVA = "0x1BB9FE4", Offset = "0x1BB5FE4", Length = "0x4")]
	public void Dispose()
	{
	}
}
