using Cpp2ILInjected;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000034")]
internal class ListOfStringsToPlatformFlags : ListOfStringsToEnumConverter<WrappedPlatformFlags>
{
	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x1BD8CE4", Offset = "0x1BD4CE4", Length = "0x218")]
	protected override WrappedPlatformFlags FromStringArray(JArray array)
	{
		return WrappedPlatformFlags.None;
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x1BD8F00", Offset = "0x1BD4F00", Length = "0x48")]
	public ListOfStringsToPlatformFlags()
	{
	}
}
