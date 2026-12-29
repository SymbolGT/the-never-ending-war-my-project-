using System.Collections.Generic;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000079")]
internal class EventManager
{
	[Token(Token = "0x40000D3")]
	private static string projectName;

	[Token(Token = "0x40000D4")]
	private static string projectGUID;

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x2F68C00", Offset = "0x2F64C00", Length = "0x194")]
	internal static string ToPascalCase(string snakeCase)
	{
		return null;
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x2F63A40", Offset = "0x2F5FA40", Length = "0x4")]
	internal static void SendUnifiedEvent(bool isEssential, string productType, string eventName, Dictionary<string, object> metadata = null, string event_entrypoint = "", string event_type = "", string event_target = "", string error_msg = "")
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x2F68D94", Offset = "0x2F64D94", Length = "0x8")]
	public EventManager()
	{
	}
}
