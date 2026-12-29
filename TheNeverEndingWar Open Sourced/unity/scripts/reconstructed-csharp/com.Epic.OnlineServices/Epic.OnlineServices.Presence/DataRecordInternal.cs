using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200031C")]
internal struct DataRecordInternal : IGettable<DataRecord>, ISettable<DataRecord>, IDisposable
{
	[Token(Token = "0x4000906")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000907")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000908")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Value;

	[Token(Token = "0x6000E78")]
	[Address(RVA = "0x1B77048", Offset = "0x1B73048", Length = "0xB4")]
	public unsafe void Get(out DataRecord other)
	{
		other.Key__BackingField = null;
		other.Value__BackingField = null;
		Helper.Get(m_Key, out Utf8String to);
		other.Key__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Value, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x1B770FC", Offset = "0x1B730FC", Length = "0x8C")]
	public void Set(ref DataRecord other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DataRecordInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Value__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DataRecordInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0x1B77188", Offset = "0x1B73188", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DataRecordInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DataRecordInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
