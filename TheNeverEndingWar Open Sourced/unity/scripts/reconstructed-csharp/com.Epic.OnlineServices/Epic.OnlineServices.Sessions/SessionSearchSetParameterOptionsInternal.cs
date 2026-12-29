using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B4")]
internal struct SessionSearchSetParameterOptionsInternal : ISettable<SessionSearchSetParameterOptions>, IDisposable
{
	[Token(Token = "0x4000553")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000554")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Parameter;

	[Token(Token = "0x4000555")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x1B5D660", Offset = "0x1B59660", Length = "0xC0")]
	public unsafe void Set(ref SessionSearchSetParameterOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3D60
		object obj = default;
		Helper.Set<AttributeData, AttributeDataInternal>((AttributeData?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<SessionSearchSetParameterOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_ComparisonOp = other.ComparisonOp__BackingField;
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x1B5DF48", Offset = "0x1B59F48", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SessionSearchSetParameterOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
