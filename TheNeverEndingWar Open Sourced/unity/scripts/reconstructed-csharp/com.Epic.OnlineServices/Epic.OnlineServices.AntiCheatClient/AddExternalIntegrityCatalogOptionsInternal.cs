using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000750")]
internal struct AddExternalIntegrityCatalogOptionsInternal : ISettable<AddExternalIntegrityCatalogOptions>, IDisposable
{
	[Token(Token = "0x4001425")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001426")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PathToBinFile;

	[Token(Token = "0x6001E86")]
	[Address(RVA = "0x1BBB7E0", Offset = "0x1BB77E0", Length = "0x7C")]
	public void Set(ref AddExternalIntegrityCatalogOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.PathToBinFile__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddExternalIntegrityCatalogOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001E87")]
	[Address(RVA = "0x1BBB85C", Offset = "0x1BB785C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddExternalIntegrityCatalogOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
