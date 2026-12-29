using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200071E")]
public sealed class AntiCheatCommonInterface
{
	[Token(Token = "0x4001333")]
	public const int LOGEVENT_API_LATEST = 1;

	[Token(Token = "0x4001334")]
	public const int LOGEVENT_STRING_MAX_LENGTH = 39;

	[Token(Token = "0x4001335")]
	public const int LOGGAMEROUNDEND_API_LATEST = 1;

	[Token(Token = "0x4001336")]
	public const int LOGGAMEROUNDSTART_API_LATEST = 2;

	[Token(Token = "0x4001337")]
	public const int LOGPLAYERDESPAWN_API_LATEST = 1;

	[Token(Token = "0x4001338")]
	public const int LOGPLAYERREVIVE_API_LATEST = 1;

	[Token(Token = "0x4001339")]
	public const int LOGPLAYERSPAWN_API_LATEST = 1;

	[Token(Token = "0x400133A")]
	public const int LOGPLAYERTAKEDAMAGE_API_LATEST = 4;

	[Token(Token = "0x400133B")]
	public const int LOGPLAYERTICK_API_LATEST = 3;

	[Token(Token = "0x400133C")]
	public const int LOGPLAYERUSEABILITY_API_LATEST = 1;

	[Token(Token = "0x400133D")]
	public const int LOGPLAYERUSEWEAPON_API_LATEST = 2;

	[Token(Token = "0x400133E")]
	public const int LOGPLAYERUSEWEAPON_WEAPONNAME_MAX_LENGTH = 32;

	[Token(Token = "0x400133F")]
	public const int REGISTEREVENT_API_LATEST = 1;

	[Token(Token = "0x4001340")]
	public const int REGISTEREVENT_CUSTOMEVENTBASE = 268435456;

	[Token(Token = "0x4001341")]
	public const int REGISTEREVENT_MAX_PARAMDEFSCOUNT = 12;

	[Token(Token = "0x4001342")]
	public const int SETCLIENTDETAILS_API_LATEST = 1;

	[Token(Token = "0x4001343")]
	public const int SETGAMESESSIONID_API_LATEST = 1;

	[Token(Token = "0x6001D92")]
	[Address(RVA = "0x1BBA08C", Offset = "0x1BB608C", Length = "0x8")]
	public AntiCheatCommonInterface()
	{
	}
}
