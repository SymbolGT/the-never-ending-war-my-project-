using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x200000E")]
public abstract class Handle : IEquatable<Handle>, IFormattable
{
	[Token(Token = "0x17000008")]
	[field: Token(Token = "0x400001C")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr InnerHandle
	{
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x1B2FDD4", Offset = "0x1B2BDD4", Length = "0x8")]
		get;
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1B2FDDC", Offset = "0x1B2BDDC", Length = "0x8")]
		internal set;
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1B2FDE4", Offset = "0x1B2BDE4", Length = "0x8")]
	public Handle()
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1B2FDEC", Offset = "0x1B2BDEC", Length = "0x28")]
	public Handle(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1B2FE14", Offset = "0x1B2BE14", Length = "0x14")]
	public static bool operator ==(Handle left, Handle right)
	{
		return false;
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1B2CF48", Offset = "0x1B28F48", Length = "0x28")]
	public static bool operator !=(Handle left, Handle right)
	{
		return false;
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1B2FEC8", Offset = "0x1B2BEC8", Length = "0x80")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1B2FF48", Offset = "0x1B2BF48", Length = "0x20")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1B2FE28", Offset = "0x1B2BE28", Length = "0xA0")]
	public bool Equals(Handle other)
	{
		return false;
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1B2FF68", Offset = "0x1B2BF68", Length = "0x1C")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1B2FF84", Offset = "0x1B2BF84", Length = "0x28")]
	public virtual string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}
}
