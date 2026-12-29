using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E4")]
public struct TransferDeviceIdAccountOptions
{
	[Token(Token = "0x170006F6")]
	[field: Token(Token = "0x4001266")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId PrimaryLocalUserId
	{
		[Token(Token = "0x6001CD2")]
		[Address(RVA = "0x1BB6784", Offset = "0x1BB2784", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CD3")]
		[Address(RVA = "0x1BB678C", Offset = "0x1BB278C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006F7")]
	[field: Token(Token = "0x4001267")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalDeviceUserId
	{
		[Token(Token = "0x6001CD4")]
		[Address(RVA = "0x1BB6794", Offset = "0x1BB2794", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CD5")]
		[Address(RVA = "0x1BB679C", Offset = "0x1BB279C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006F8")]
	[field: Token(Token = "0x4001268")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ProductUserIdToPreserve
	{
		[Token(Token = "0x6001CD6")]
		[Address(RVA = "0x1BB67A4", Offset = "0x1BB27A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CD7")]
		[Address(RVA = "0x1BB67AC", Offset = "0x1BB27AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
