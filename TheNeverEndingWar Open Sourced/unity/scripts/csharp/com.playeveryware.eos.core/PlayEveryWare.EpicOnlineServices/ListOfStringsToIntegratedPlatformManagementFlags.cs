using Cpp2ILInjected;
using Epic.OnlineServices.IntegratedPlatform;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000031")]
internal class ListOfStringsToIntegratedPlatformManagementFlags : ListOfStringsToEnumConverter<IntegratedPlatformManagementFlags>
{
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x1BD8A30", Offset = "0x1BD4A30", Length = "0xC0")]
	protected override IntegratedPlatformManagementFlags FromStringArray(JArray array)
	{
		return (IntegratedPlatformManagementFlags)0;
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1BD8AF0", Offset = "0x1BD4AF0", Length = "0x48")]
	public ListOfStringsToIntegratedPlatformManagementFlags()
	{
	}
}
