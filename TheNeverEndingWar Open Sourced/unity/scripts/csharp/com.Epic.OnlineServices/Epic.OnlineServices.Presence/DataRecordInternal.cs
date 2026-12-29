using System;
using Cpp2ILInjected;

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
	public void Get(out DataRecord other)
	{
		other = default;
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x1B770FC", Offset = "0x1B730FC", Length = "0x8C")]
	public void Set(ref DataRecord other)
	{
	}

	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0x1B77188", Offset = "0x1B73188", Length = "0x64")]
	public void Dispose()
	{
	}
}
