using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000192")]
internal struct SessionModificationAddAttributeOptionsInternal : ISettable<SessionModificationAddAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000521")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000522")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionAttribute;

	[Token(Token = "0x4000523")]
	[FieldOffset(Offset = "0x10")]
	private SessionAttributeAdvertisementType m_AdvertisementType;

	[Token(Token = "0x6000891")]
	[Address(RVA = "0x1B5C430", Offset = "0x1B58430", Length = "0xC0")]
	public unsafe void Set(ref SessionModificationAddAttributeOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3D60
		object obj = default;
		Helper.Set<AttributeData, AttributeDataInternal>((AttributeData?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationAddAttributeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_AdvertisementType = other.AdvertisementType__BackingField;
	}

	[Token(Token = "0x6000892")]
	[Address(RVA = "0x1B5CD50", Offset = "0x1B58D50", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationAddAttributeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
