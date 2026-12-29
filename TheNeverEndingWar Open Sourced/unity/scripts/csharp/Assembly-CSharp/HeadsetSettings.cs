using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000019")]
public static class HeadsetSettings
{
	[Token(Token = "0x4000184")]
	private static bool _0024TDyUZl;

	[Token(Token = "0x4000185")]
	private static bool _0024KKtiVw;

	[Token(Token = "0x17000015")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x193CE8C", Offset = "0x1938E8C", Length = "0x5C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000016")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x193AF70", Offset = "0x1936F70", Length = "0x118")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000017")]
	public static float _0024RNniif
	{
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x193AF40", Offset = "0x1936F40", Length = "0x30")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000018")]
	public static ShadowQuality _0024rBVOZE
	{
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x193CEE8", Offset = "0x1938EE8", Length = "0x1C")]
		get
		{
			return ShadowQuality.Disable;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x193CF04", Offset = "0x1938F04", Length = "0x130")]
	private static void Apply()
	{
	}
}
