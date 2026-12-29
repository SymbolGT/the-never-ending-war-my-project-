using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CE")]
public struct IdToken
{
	[Token(Token = "0x17000805")]
	[field: Token(Token = "0x40015C3")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId AccountId
	{
		[Token(Token = "0x600207B")]
		[Address(RVA = "0x1BC462C", Offset = "0x1BC062C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600207C")]
		[Address(RVA = "0x1BC4634", Offset = "0x1BC0634", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000806")]
	[field: Token(Token = "0x40015C4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String JsonWebToken
	{
		[Token(Token = "0x600207D")]
		[Address(RVA = "0x1BC463C", Offset = "0x1BC063C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600207E")]
		[Address(RVA = "0x1BC4644", Offset = "0x1BC0644", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
