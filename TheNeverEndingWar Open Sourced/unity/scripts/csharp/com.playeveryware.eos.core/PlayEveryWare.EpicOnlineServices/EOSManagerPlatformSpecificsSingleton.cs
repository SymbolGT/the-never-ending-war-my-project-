using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000061")]
public class EOSManagerPlatformSpecificsSingleton
{
	[Token(Token = "0x400011D")]
	private static IPlatformSpecifics s_platformSpecifics;

	[Token(Token = "0x17000024")]
	public static IPlatformSpecifics Instance
	{
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x1BE6FE8", Offset = "0x1BE2FE8", Length = "0x48")]
		get
		{
			return null;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x1BE6F94", Offset = "0x1BE2F94", Length = "0x54")]
	private static void InitOnPlayMode()
	{
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1BD3E3C", Offset = "0x1BCFE3C", Length = "0x124")]
	public static void SetEOSManagerPlatformSpecificsInterface(IPlatformSpecifics platformSpecifics)
	{
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1BE7030", Offset = "0x1BE3030", Length = "0x8")]
	public EOSManagerPlatformSpecificsSingleton()
	{
	}
}
