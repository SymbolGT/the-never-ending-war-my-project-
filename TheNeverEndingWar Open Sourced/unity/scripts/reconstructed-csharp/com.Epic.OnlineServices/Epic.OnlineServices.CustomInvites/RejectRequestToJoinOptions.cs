using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000669")]
public struct RejectRequestToJoinOptions
{
	[Token(Token = "0x17000677")]
	[field: Token(Token = "0x4001156")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AFE")]
		[Address(RVA = "0x1BAE5AC", Offset = "0x1BAA5AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AFF")]
		[Address(RVA = "0x1BAE5B4", Offset = "0x1BAA5B4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000678")]
	[field: Token(Token = "0x4001157")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B00")]
		[Address(RVA = "0x1BAE5BC", Offset = "0x1BAA5BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B01")]
		[Address(RVA = "0x1BAE5C4", Offset = "0x1BAA5C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
