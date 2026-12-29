using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081D")]
public struct CopyUnlockedAchievementByAchievementIdOptions
{
	[Token(Token = "0x17000860")]
	[field: Token(Token = "0x400169D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x60021BD")]
		[Address(RVA = "0x1BCA2D0", Offset = "0x1BC62D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021BE")]
		[Address(RVA = "0x1BCA2D8", Offset = "0x1BC62D8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000861")]
	[field: Token(Token = "0x400169E")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String AchievementId
	{
		[Token(Token = "0x60021BF")]
		[Address(RVA = "0x1BCA2E0", Offset = "0x1BC62E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021C0")]
		[Address(RVA = "0x1BCA2E8", Offset = "0x1BC62E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
