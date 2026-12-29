using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060A")]
public struct QueryOwnershipBySandboxIdsOptions
{
	[Token(Token = "0x17000623")]
	[field: Token(Token = "0x40010A3")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019A0")]
		[Address(RVA = "0x1BA7E48", Offset = "0x1BA3E48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019A1")]
		[Address(RVA = "0x1BA7E50", Offset = "0x1BA3E50", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000624")]
	[field: Token(Token = "0x40010A4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] SandboxIds
	{
		[Token(Token = "0x60019A2")]
		[Address(RVA = "0x1BA7E58", Offset = "0x1BA3E58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019A3")]
		[Address(RVA = "0x1BA7E60", Offset = "0x1BA3E60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
