using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000012")]
public class AndroidPlatformSpecifics : PlatformSpecifics<AndroidConfig>
{
	[PreserveSig]
	[Token(Token = "0x6000031")]
	[Address(RVA = "0x1BD3D78", Offset = "0x1BCFD78", Length = "0x60")]
	private static extern IntPtr UnityHelpers_GetJavaVM();

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x1BD3DD8", Offset = "0x1BCFDD8", Length = "0xC")]
	public AndroidPlatformSpecifics()
		: base(PlatformManager.Platform.Unknown)
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[Token(Token = "0x6000033")]
	[Address(RVA = "0x1BD3DE4", Offset = "0x1BCFDE4", Length = "0x58")]
	public static void Register()
	{
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x1BD3F60", Offset = "0x1BCFF60", Length = "0x530")]
	private static void ConfigureAndroidActivity()
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x1BD4490", Offset = "0x1BD0490", Length = "0xB4")]
	public override void ConfigureSystemInitOptions(ref EOSInitializeOptions initializeOptionsRef)
	{
	}

	[Conditional("ENABLE_DEBUG_EOSMANAGERANDROID")]
	[Token(Token = "0x6000036")]
	[Address(RVA = "0x1BD4544", Offset = "0x1BD0544", Length = "0x58")]
	private static void Log(string toPrint)
	{
	}
}
