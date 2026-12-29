using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000338")]
public struct PresenceModificationSetDataOptions
{
	[Token(Token = "0x1700032E")]
	[field: Token(Token = "0x4000961")]
	[field: FieldOffset(Offset = "0x0")]
	public DataRecord[] Records
	{
		[Token(Token = "0x6000EF4")]
		[Address(RVA = "0x1B79E4C", Offset = "0x1B75E4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000EF5")]
		[Address(RVA = "0x1B79E54", Offset = "0x1B75E54", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
