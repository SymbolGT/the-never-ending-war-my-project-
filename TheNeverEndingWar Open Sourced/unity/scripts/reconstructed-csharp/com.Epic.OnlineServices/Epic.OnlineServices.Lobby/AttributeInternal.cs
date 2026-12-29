using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EB")]
internal struct AttributeInternal : IGettable<Attribute>
{
	[Token(Token = "0x4000B1E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B1F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x4000B20")]
	[FieldOffset(Offset = "0x10")]
	private LobbyAttributeVisibility m_Visibility;

	[Token(Token = "0x600116A")]
	[Address(RVA = "0x1B8405C", Offset = "0x1B8005C", Length = "0xCC")]
	public unsafe void Get(out Attribute other)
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
		other.Visibility__BackingField = m_Visibility;
	}
}
