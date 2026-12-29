using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084A")]
public struct QueryPlayerAchievementsOptions
{
	[Token(Token = "0x170008A4")]
	[field: Token(Token = "0x4001725")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6002287")]
		[Address(RVA = "0x1BCC6E0", Offset = "0x1BC86E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002288")]
		[Address(RVA = "0x1BCC6E8", Offset = "0x1BC86E8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008A5")]
	[field: Token(Token = "0x4001726")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6002289")]
		[Address(RVA = "0x1BCC6F0", Offset = "0x1BC86F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600228A")]
		[Address(RVA = "0x1BCC6F8", Offset = "0x1BC86F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
