using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047A")]
internal struct LobbySearchSetParameterOptionsInternal : ISettable<LobbySearchSetParameterOptions>, IDisposable
{
	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Parameter;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60013BC")]
	[Address(RVA = "0x1B8E0FC", Offset = "0x1B8A0FC", Length = "0xC0")]
	public unsafe void Set(ref LobbySearchSetParameterOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3D60
		object obj = default;
		Helper.Set<AttributeData, AttributeDataInternal>((AttributeData?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LobbySearchSetParameterOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_ComparisonOp = other.ComparisonOp__BackingField;
	}

	[Token(Token = "0x60013BD")]
	[Address(RVA = "0x1B8E934", Offset = "0x1B8A934", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbySearchSetParameterOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
