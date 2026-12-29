using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x20002FF")]
internal struct AddProgressionOptionsInternal : ISettable<AddProgressionOptions>, IDisposable
{
	[Token(Token = "0x40008D6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008D7")]
	[FieldOffset(Offset = "0x4")]
	private uint m_SnapshotId;

	[Token(Token = "0x40008D8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x40008D9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Value;

	[Token(Token = "0x6000E25")]
	[Address(RVA = "0x1B75AE4", Offset = "0x1B71AE4", Length = "0x94")]
	public void Set(ref AddProgressionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_SnapshotId = other.SnapshotId__BackingField;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddProgressionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Value__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddProgressionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000E26")]
	[Address(RVA = "0x1B75B78", Offset = "0x1B71B78", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddProgressionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddProgressionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
