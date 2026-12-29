using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200056A")]
public struct AcceptInviteOptions
{
	[Token(Token = "0x17000566")]
	[field: Token(Token = "0x4000EC2")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600171B")]
		[Address(RVA = "0x1B9D074", Offset = "0x1B99074", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600171C")]
		[Address(RVA = "0x1B9D07C", Offset = "0x1B9907C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000567")]
	[field: Token(Token = "0x4000EC3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x600171D")]
		[Address(RVA = "0x1B9D084", Offset = "0x1B99084", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600171E")]
		[Address(RVA = "0x1B9D08C", Offset = "0x1B9908C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
