using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000033")]
internal class ListOfStringsToAuthScopeFlags : ListOfStringsToEnumConverter<AuthScopeFlags>
{
	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1BD8BDC", Offset = "0x1BD4BDC", Length = "0xC0")]
	protected override AuthScopeFlags FromStringArray(JArray array)
	{
		return AuthScopeFlags.NoFlags;
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x1BD8C9C", Offset = "0x1BD4C9C", Length = "0x48")]
	public ListOfStringsToAuthScopeFlags()
	{
	}
}
