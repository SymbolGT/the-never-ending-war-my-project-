using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DC")]
public struct QueryExternalAccountMappingsOptions
{
	[Token(Token = "0x170006E8")]
	[field: Token(Token = "0x400124A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CAE")]
		[Address(RVA = "0x1BB62A8", Offset = "0x1BB22A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CAF")]
		[Address(RVA = "0x1BB62B0", Offset = "0x1BB22B0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006E9")]
	[field: Token(Token = "0x400124B")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001CB0")]
		[Address(RVA = "0x1BB62B8", Offset = "0x1BB22B8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CB1")]
		[Address(RVA = "0x1BB62C0", Offset = "0x1BB22C0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006EA")]
	[field: Token(Token = "0x400124C")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String[] ExternalAccountIds
	{
		[Token(Token = "0x6001CB2")]
		[Address(RVA = "0x1BB62C8", Offset = "0x1BB22C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CB3")]
		[Address(RVA = "0x1BB62D0", Offset = "0x1BB22D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
