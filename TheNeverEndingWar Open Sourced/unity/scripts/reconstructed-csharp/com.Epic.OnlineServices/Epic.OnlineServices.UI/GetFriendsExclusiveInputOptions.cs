using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200005F")]
public struct GetFriendsExclusiveInputOptions
{
	[Token(Token = "0x1700004F")]
	[field: Token(Token = "0x4000205")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x1B4A8C4", Offset = "0x1B468C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x1B4A8CC", Offset = "0x1B468CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
