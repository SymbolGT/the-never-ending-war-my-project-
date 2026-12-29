using System.Diagnostics;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[DebuggerDisplay("{ToString()}")]
[Token(Token = "0x200001A")]
public sealed class Utf8String
{
	[Token(Token = "0x400001D")]
	public static Utf8String EmptyString;

	[Token(Token = "0x1700000A")]
	[field: Token(Token = "0x400001E")]
	[field: FieldOffset(Offset = "0x10")]
	public int Length
	{
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x1B302A8", Offset = "0x1B2C2A8", Length = "0x8")]
		get;
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x1B302B0", Offset = "0x1B2C2B0", Length = "0x8")]
		private set;
	}

	[Token(Token = "0x1700000B")]
	[field: Token(Token = "0x400001F")]
	[field: FieldOffset(Offset = "0x18")]
	public byte[] Bytes
	{
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x1B302B8", Offset = "0x1B2C2B8", Length = "0x8")]
		get;
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x1B302C0", Offset = "0x1B2C2C0", Length = "0x8")]
		private set;
	}

	[Token(Token = "0x1700000C")]
	private string Utf16
	{
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x1B302C8", Offset = "0x1B2C2C8", Length = "0x114")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x1B303DC", Offset = "0x1B2C3DC", Length = "0xCC")]
		set
		{
		}
	}

	[Token(Token = "0x1700000D")]
	public byte this[int index]
	{
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x1B304F0", Offset = "0x1B2C4F0", Length = "0x30")]
		get
		{
			return 0;
		}
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x1B30520", Offset = "0x1B2C520", Length = "0x30")]
		set
		{
		}
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1B304A8", Offset = "0x1B2C4A8", Length = "0x1C")]
	public Utf8String()
	{
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1B2E918", Offset = "0x1B2A918", Length = "0x104")]
	public Utf8String(byte[] bytes)
	{
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1B304C4", Offset = "0x1B2C4C4", Length = "0x2C")]
	public Utf8String(string value)
	{
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x1B30550", Offset = "0x1B2C550", Length = "0x64")]
	public static explicit operator Utf8String(byte[] other)
	{
		return null;
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x1B305B4", Offset = "0x1B2C5B4", Length = "0x84")]
	public static explicit operator byte[](Utf8String other)
	{
		return null;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x1B2D0C8", Offset = "0x1B290C8", Length = "0x70")]
	public static implicit operator Utf8String(string other)
	{
		return null;
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1B2F758", Offset = "0x1B2B758", Length = "0x90")]
	public static implicit operator string(Utf8String other)
	{
		return null;
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1B30638", Offset = "0x1B2C638", Length = "0xE0")]
	public static Utf8String operator +(Utf8String left, Utf8String right)
	{
		return null;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1B2F1B4", Offset = "0x1B2B1B4", Length = "0x1C")]
	public static bool operator ==(Utf8String left, Utf8String right)
	{
		return false;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x1B2D5B8", Offset = "0x1B295B8", Length = "0x8C")]
	public static bool operator !=(Utf8String left, Utf8String right)
	{
		return false;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1B30718", Offset = "0x1B2C718", Length = "0xCC")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x1B307E4", Offset = "0x1B2C7E4", Length = "0x4")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x1B307E8", Offset = "0x1B2C7E8", Length = "0x2C")]
	public override int GetHashCode()
	{
		return 0;
	}
}
