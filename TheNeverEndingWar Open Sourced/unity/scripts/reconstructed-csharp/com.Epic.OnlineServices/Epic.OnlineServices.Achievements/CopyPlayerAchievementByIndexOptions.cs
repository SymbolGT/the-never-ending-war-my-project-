using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081B")]
public struct CopyPlayerAchievementByIndexOptions
{
	[Token(Token = "0x1700085D")]
	[field: Token(Token = "0x4001696")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60021B5")]
		[Address(RVA = "0x1BCA23C", Offset = "0x1BC623C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021B6")]
		[Address(RVA = "0x1BCA244", Offset = "0x1BC6244", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700085E")]
	[field: Token(Token = "0x4001697")]
	[field: FieldOffset(Offset = "0x8")]
	public uint AchievementIndex
	{
		[Token(Token = "0x60021B7")]
		[Address(RVA = "0x1BCA24C", Offset = "0x1BC624C", Length = "0x8")]
		get;
		[Token(Token = "0x60021B8")]
		[Address(RVA = "0x1BCA254", Offset = "0x1BC6254", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700085F")]
	[field: Token(Token = "0x4001698")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60021B9")]
		[Address(RVA = "0x1BCA25C", Offset = "0x1BC625C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021BA")]
		[Address(RVA = "0x1BCA264", Offset = "0x1BC6264", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
