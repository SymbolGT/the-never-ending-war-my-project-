using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000598")]
public struct RejectInviteOptions
{
	[Token(Token = "0x1700058B")]
	[field: Token(Token = "0x4000F17")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017BE")]
		[Address(RVA = "0x1BA0660", Offset = "0x1B9C660", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017BF")]
		[Address(RVA = "0x1BA0668", Offset = "0x1B9C668", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700058C")]
	[field: Token(Token = "0x4000F18")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60017C0")]
		[Address(RVA = "0x1BA0670", Offset = "0x1B9C670", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017C1")]
		[Address(RVA = "0x1BA0678", Offset = "0x1B9C678", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
