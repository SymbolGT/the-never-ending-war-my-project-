using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000519")]
internal struct CopyPermissionByIndexOptionsInternal : ISettable<CopyPermissionByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000DFC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DFD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000DFE")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x60015E7")]
	[Address(RVA = "0x1B97EDC", Offset = "0x1B93EDC", Length = "0x88")]
	public void Set(ref CopyPermissionByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyPermissionByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Index = other.Index__BackingField;
	}

	[Token(Token = "0x60015E8")]
	[Address(RVA = "0x1B97F64", Offset = "0x1B93F64", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyPermissionByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
