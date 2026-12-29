using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200067A")]
public struct SetCustomInviteOptions
{
	[Token(Token = "0x17000697")]
	[field: Token(Token = "0x4001194")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B4E")]
		[Address(RVA = "0x1BAEE4C", Offset = "0x1BAAE4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B4F")]
		[Address(RVA = "0x1BAEE54", Offset = "0x1BAAE54", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000698")]
	[field: Token(Token = "0x4001195")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Payload
	{
		[Token(Token = "0x6001B50")]
		[Address(RVA = "0x1BAEE5C", Offset = "0x1BAAE5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B51")]
		[Address(RVA = "0x1BAEE64", Offset = "0x1BAAE64", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
