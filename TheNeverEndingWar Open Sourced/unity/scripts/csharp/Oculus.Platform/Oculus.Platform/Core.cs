using System.Collections.Generic;
using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200001A")]
public sealed class Core
{
	[Token(Token = "0x400001C")]
	private static bool IsPlatformInitialized;

	[Token(Token = "0x400001D")]
	public static bool LogMessages;

	[Token(Token = "0x400001E")]
	public static string PlatformUninitializedError;

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x2F63568", Offset = "0x2F5F568", Length = "0x1B0")]
	public static HorizonStatus Initialize(string appId = null, string runtimeMode = null)
	{
		return null;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x2F63B6C", Offset = "0x2F5FB6C", Length = "0x2C0")]
	public static Request<PlatformInitialize> AsyncInitialize(string appId = null, string runtimeMode = null)
	{
		return null;
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x2F63E34", Offset = "0x2F5FE34", Length = "0x2B8")]
	public static Request<PlatformInitialize> AsyncInitialize(string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions, string appId = null)
	{
		return null;
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x2F640F4", Offset = "0x2F600F4", Length = "0x58")]
	public static bool IsInitialized()
	{
		return false;
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x2F63718", Offset = "0x2F5F718", Length = "0x64")]
	private static string GetRuntimeMode()
	{
		return null;
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x2F6377C", Offset = "0x2F5F77C", Length = "0x214")]
	private static string GetAppId(string appId, string runtimeMode)
	{
		return null;
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x2F63990", Offset = "0x2F5F990", Length = "0x70")]
	private static string GetAccessToken(string runtimeMode)
	{
		return null;
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x2F63A00", Offset = "0x2F5FA00", Length = "0x40")]
	private static string GetPlatformName(string runtimeMode)
	{
		return null;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x2F63A44", Offset = "0x2F5FA44", Length = "0x8C")]
	private static void CreateCallbackRunner()
	{
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x2F63AD0", Offset = "0x2F5FAD0", Length = "0x9C")]
	private static void OnInitializationSuccess()
	{
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x2F6414C", Offset = "0x2F6014C", Length = "0x8")]
	public Core()
	{
	}
}
