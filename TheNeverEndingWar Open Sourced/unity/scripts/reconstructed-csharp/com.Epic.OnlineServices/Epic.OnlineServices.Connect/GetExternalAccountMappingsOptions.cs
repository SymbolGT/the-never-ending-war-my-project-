using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069D")]
public struct GetExternalAccountMappingsOptions
{
	[Token(Token = "0x170006B7")]
	[field: Token(Token = "0x40011F8")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BCB")]
		[Address(RVA = "0x1BB18D0", Offset = "0x1BAD8D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BCC")]
		[Address(RVA = "0x1BB18D8", Offset = "0x1BAD8D8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006B8")]
	[field: Token(Token = "0x40011F9")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001BCD")]
		[Address(RVA = "0x1BB18E0", Offset = "0x1BAD8E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001BCE")]
		[Address(RVA = "0x1BB18E8", Offset = "0x1BAD8E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006B9")]
	[field: Token(Token = "0x40011FA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String TargetExternalUserId
	{
		[Token(Token = "0x6001BCF")]
		[Address(RVA = "0x1BB18F0", Offset = "0x1BAD8F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BD0")]
		[Address(RVA = "0x1BB18F8", Offset = "0x1BAD8F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
