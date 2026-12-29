using Cpp2ILInjected;
using Epic.OnlineServices.UI;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000032")]
internal class ListOfStringsToInputStateButtonFlags : ListOfStringsToEnumConverter<InputStateButtonFlags>
{
	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1BD8B38", Offset = "0x1BD4B38", Length = "0x5C")]
	protected override InputStateButtonFlags FromStringArray(JArray array)
	{
		return InputStateButtonFlags.None;
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1BD8B94", Offset = "0x1BD4B94", Length = "0x48")]
	public ListOfStringsToInputStateButtonFlags()
	{
	}
}
