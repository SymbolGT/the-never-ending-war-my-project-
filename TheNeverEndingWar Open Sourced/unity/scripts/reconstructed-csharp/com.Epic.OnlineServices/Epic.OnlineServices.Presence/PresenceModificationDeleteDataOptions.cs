using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000336")]
public struct PresenceModificationDeleteDataOptions
{
	[Token(Token = "0x1700032D")]
	[field: Token(Token = "0x400095D")]
	[field: FieldOffset(Offset = "0x0")]
	public PresenceModificationDataRecordId[] Records
	{
		[Token(Token = "0x6000EF0")]
		[Address(RVA = "0x1B79DE4", Offset = "0x1B75DE4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000EF1")]
		[Address(RVA = "0x1B79DEC", Offset = "0x1B75DEC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
