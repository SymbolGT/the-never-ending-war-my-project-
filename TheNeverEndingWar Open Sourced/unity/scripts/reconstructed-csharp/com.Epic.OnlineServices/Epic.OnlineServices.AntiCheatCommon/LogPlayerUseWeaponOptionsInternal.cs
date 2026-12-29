using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073C")]
internal struct LogPlayerUseWeaponOptionsInternal : ISettable<LogPlayerUseWeaponOptions>, IDisposable
{
	[Token(Token = "0x40013E5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013E6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UseWeaponData;

	[Token(Token = "0x6001E32")]
	[Address(RVA = "0x1BB84E4", Offset = "0x1BB44E4", Length = "0xB8")]
	public unsafe void Set(ref LogPlayerUseWeaponOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		object obj = default;
		Helper.Set<LogPlayerUseWeaponData, LogPlayerUseWeaponDataInternal>((LogPlayerUseWeaponData?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001E33")]
	[Address(RVA = "0x1BBB154", Offset = "0x1BB7154", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerUseWeaponOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
