using System;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000134")]
public static class Startup
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600088A")]
	[Address(RVA = "0x1B074D0", Offset = "0x1B034D0", Length = "0x3D8")]
	private static void First()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[Token(Token = "0x600088B")]
	[Address(RVA = "0x1B07968", Offset = "0x1B03968", Length = "0xB0")]
	private static void Last()
	{
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x1B078A8", Offset = "0x1B038A8", Length = "0xC0")]
	private static void _0024JUHIrO(Action _1)
	{
	}
}
