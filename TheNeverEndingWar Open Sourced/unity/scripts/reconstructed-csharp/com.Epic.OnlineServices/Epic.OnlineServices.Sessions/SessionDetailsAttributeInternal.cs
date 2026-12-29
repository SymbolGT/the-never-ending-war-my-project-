using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017D")]
internal struct SessionDetailsAttributeInternal : IGettable<SessionDetailsAttribute>
{
	[Token(Token = "0x40004DB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x40004DD")]
	[FieldOffset(Offset = "0x10")]
	private SessionAttributeAdvertisementType m_AdvertisementType;

	[Token(Token = "0x6000830")]
	[Address(RVA = "0x1B5B9F0", Offset = "0x1B579F0", Length = "0xCC")]
	public unsafe void Get(out SessionDetailsAttribute other)
	{
		other.Data__BackingField = (AttributeData?)(object)0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Helper.Get<AttributeDataInternal, AttributeData>(m_Data, out AttributeData? _);
		// not recovered: Method not found @3AE3D60
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		// not recovered: Method not found @1833880
		other.AdvertisementType__BackingField = m_AdvertisementType;
	}
}
