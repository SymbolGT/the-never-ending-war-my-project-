using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000111")]
internal struct AttributeDataValueInternal : IGettable<AttributeDataValue, AttributeType>, ISettable<AttributeDataValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000424")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000425")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private double m_AsDouble;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000426")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000427")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x60006BC")]
	[Address(RVA = "0x1B54C08", Offset = "0x1B50C08", Length = "0x17C")]
	public void Get(out AttributeDataValue other, AttributeType enumValue, int? arrayLength)
	{
		other = default;
	}

	[Token(Token = "0x60006BD")]
	[Address(RVA = "0x1B55108", Offset = "0x1B51108", Length = "0x168")]
	public void Set(ref AttributeDataValue other)
	{
	}

	[Token(Token = "0x60006BE")]
	[Address(RVA = "0x1B55270", Offset = "0x1B51270", Length = "0x54")]
	public void Dispose()
	{
	}
}
