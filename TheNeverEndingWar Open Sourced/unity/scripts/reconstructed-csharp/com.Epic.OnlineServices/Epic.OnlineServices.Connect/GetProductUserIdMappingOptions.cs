using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A1")]
public struct GetProductUserIdMappingOptions
{
	[Token(Token = "0x170006BB")]
	[field: Token(Token = "0x4001202")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BD7")]
		[Address(RVA = "0x1BB1ADC", Offset = "0x1BADADC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BD8")]
		[Address(RVA = "0x1BB1AE4", Offset = "0x1BADAE4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006BC")]
	[field: Token(Token = "0x4001203")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001BD9")]
		[Address(RVA = "0x1BB1AEC", Offset = "0x1BADAEC", Length = "0x8")]
		get;
		[Token(Token = "0x6001BDA")]
		[Address(RVA = "0x1BB1AF4", Offset = "0x1BADAF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006BD")]
	[field: Token(Token = "0x4001204")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetProductUserId
	{
		[Token(Token = "0x6001BDB")]
		[Address(RVA = "0x1BB1AFC", Offset = "0x1BADAFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BDC")]
		[Address(RVA = "0x1BB1B04", Offset = "0x1BADB04", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
