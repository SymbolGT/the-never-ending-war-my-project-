using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E1")]
public struct KeyImageInfo
{
	[Token(Token = "0x170005FD")]
	[field: Token(Token = "0x400105D")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Type
	{
		[Token(Token = "0x6001905")]
		[Address(RVA = "0x1BA57B0", Offset = "0x1BA17B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001906")]
		[Address(RVA = "0x1BA57B8", Offset = "0x1BA17B8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005FE")]
	[field: Token(Token = "0x400105E")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Url
	{
		[Token(Token = "0x6001907")]
		[Address(RVA = "0x1BA57C0", Offset = "0x1BA17C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001908")]
		[Address(RVA = "0x1BA57C8", Offset = "0x1BA17C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005FF")]
	[field: Token(Token = "0x400105F")]
	[field: FieldOffset(Offset = "0x10")]
	public uint Width
	{
		[Token(Token = "0x6001909")]
		[Address(RVA = "0x1BA57D0", Offset = "0x1BA17D0", Length = "0x8")]
		get;
		[Token(Token = "0x600190A")]
		[Address(RVA = "0x1BA57D8", Offset = "0x1BA17D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000600")]
	[field: Token(Token = "0x4001060")]
	[field: FieldOffset(Offset = "0x14")]
	public uint Height
	{
		[Token(Token = "0x600190B")]
		[Address(RVA = "0x1BA57E0", Offset = "0x1BA17E0", Length = "0x8")]
		get;
		[Token(Token = "0x600190C")]
		[Address(RVA = "0x1BA57E8", Offset = "0x1BA17E8", Length = "0x8")]
		set;
	}
}
