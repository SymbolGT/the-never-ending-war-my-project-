using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002C0")]
public struct UserToken
{
	[Token(Token = "0x170002AB")]
	[field: Token(Token = "0x4000822")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId ProductUserId
	{
		[Token(Token = "0x6000D13")]
		[Address(RVA = "0x1B7135C", Offset = "0x1B6D35C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D14")]
		[Address(RVA = "0x1B71364", Offset = "0x1B6D364", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002AC")]
	[field: Token(Token = "0x4000823")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Token
	{
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0x1B7136C", Offset = "0x1B6D36C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D16")]
		[Address(RVA = "0x1B71374", Offset = "0x1B6D374", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
