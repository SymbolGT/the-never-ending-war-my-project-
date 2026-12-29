using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003EF")]
internal struct AttributeDataValueInternal : IGettable<AttributeDataValue, AttributeType>, ISettable<AttributeDataValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private double m_AsDouble;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001180")]
	[Address(RVA = "0x1B84264", Offset = "0x1B80264", Length = "0x184")]
	public void Get(out AttributeDataValue other, AttributeType enumValue, int? arrayLength)
	{
		other = default;
	}

	[Token(Token = "0x6001181")]
	[Address(RVA = "0x1B84778", Offset = "0x1B80778", Length = "0x170")]
	public void Set(ref AttributeDataValue other)
	{
	}

	[Token(Token = "0x6001182")]
	[Address(RVA = "0x1B848E8", Offset = "0x1B808E8", Length = "0x58")]
	public void Dispose()
	{
	}
}
