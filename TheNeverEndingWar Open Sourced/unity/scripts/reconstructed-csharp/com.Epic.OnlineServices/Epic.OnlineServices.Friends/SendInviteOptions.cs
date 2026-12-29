using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200059C")]
public struct SendInviteOptions
{
	[Token(Token = "0x17000592")]
	[field: Token(Token = "0x4000F24")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017D0")]
		[Address(RVA = "0x1BA0848", Offset = "0x1B9C848", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017D1")]
		[Address(RVA = "0x1BA0850", Offset = "0x1B9C850", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000593")]
	[field: Token(Token = "0x4000F25")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60017D2")]
		[Address(RVA = "0x1BA0858", Offset = "0x1B9C858", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017D3")]
		[Address(RVA = "0x1BA0860", Offset = "0x1B9C860", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
