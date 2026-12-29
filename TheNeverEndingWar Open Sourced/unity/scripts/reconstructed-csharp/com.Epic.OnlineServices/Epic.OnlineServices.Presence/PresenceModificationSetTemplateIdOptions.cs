using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000344")]
public struct PresenceModificationSetTemplateIdOptions
{
	[Token(Token = "0x17000337")]
	[field: Token(Token = "0x4000979")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String TemplateId
	{
		[Token(Token = "0x6000F14")]
		[Address(RVA = "0x1B7A2D8", Offset = "0x1B762D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F15")]
		[Address(RVA = "0x1B7A2E0", Offset = "0x1B762E0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
