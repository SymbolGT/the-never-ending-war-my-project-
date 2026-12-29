using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E0")]
public struct QueryProductUserIdMappingsOptions
{
	[Token(Token = "0x170006EF")]
	[field: Token(Token = "0x4001258")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CC0")]
		[Address(RVA = "0x1BB650C", Offset = "0x1BB250C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CC1")]
		[Address(RVA = "0x1BB6514", Offset = "0x1BB2514", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006F0")]
	[field: Token(Token = "0x4001259")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalAccountType AccountIdType_DEPRECATED
	{
		[Token(Token = "0x6001CC2")]
		[Address(RVA = "0x1BB651C", Offset = "0x1BB251C", Length = "0x8")]
		get;
		[Token(Token = "0x6001CC3")]
		[Address(RVA = "0x1BB6524", Offset = "0x1BB2524", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006F1")]
	[field: Token(Token = "0x400125A")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId[] ProductUserIds
	{
		[Token(Token = "0x6001CC4")]
		[Address(RVA = "0x1BB652C", Offset = "0x1BB252C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CC5")]
		[Address(RVA = "0x1BB6534", Offset = "0x1BB2534", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
