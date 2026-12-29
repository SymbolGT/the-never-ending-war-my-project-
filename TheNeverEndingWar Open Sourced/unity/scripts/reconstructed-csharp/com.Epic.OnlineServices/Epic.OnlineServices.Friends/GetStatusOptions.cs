using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200057A")]
public struct GetStatusOptions
{
	[Token(Token = "0x1700056E")]
	[field: Token(Token = "0x4000EE9")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001748")]
		[Address(RVA = "0x1B9E934", Offset = "0x1B9A934", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001749")]
		[Address(RVA = "0x1B9E93C", Offset = "0x1B9A93C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700056F")]
	[field: Token(Token = "0x4000EEA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x600174A")]
		[Address(RVA = "0x1B9E944", Offset = "0x1B9A944", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600174B")]
		[Address(RVA = "0x1B9E94C", Offset = "0x1B9A94C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
