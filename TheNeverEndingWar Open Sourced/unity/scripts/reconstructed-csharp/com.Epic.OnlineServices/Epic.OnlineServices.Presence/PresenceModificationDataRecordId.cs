using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000334")]
public struct PresenceModificationDataRecordId
{
	[Token(Token = "0x1700032C")]
	[field: Token(Token = "0x400095A")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0x1B79D00", Offset = "0x1B75D00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0x1B79D08", Offset = "0x1B75D08", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
