using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000046")]
public class DLLHandle : SafeHandle
{
	[Token(Token = "0x1700001D")]
	public override bool IsInvalid
	{
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x1BDC030", Offset = "0x1BD8030", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Conditional("ENABLE_DLLHANDLE_PRINT")]
	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1BDC040", Offset = "0x1BD8040", Length = "0x58")]
	private static void Log(string toPrint)
	{
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x1BDC098", Offset = "0x1BD8098", Length = "0x404")]
	public static List<string> GetPathsToPlugins()
	{
		return null;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x1BDC4FC", Offset = "0x1BD84FC", Length = "0xC8")]
	public static string GetVersionForLibrary(string libraryName)
	{
		return null;
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x1BDC5E4", Offset = "0x1BD85E4", Length = "0x18")]
	public static string GetProductVersionForLibrary(string libraryName)
	{
		return null;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x1BDC5C4", Offset = "0x1BD85C4", Length = "0x20")]
	private static FileVersionInfo GetLibraryVersionInfo(string libraryName)
	{
		return null;
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x1BDC5FC", Offset = "0x1BD85FC", Length = "0x50C")]
	public static string GetPathForLibrary(string libraryName)
	{
		return null;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x1BDCB14", Offset = "0x1BD8B14", Length = "0xF4")]
	public static DLLHandle LoadDynamicLibrary(string libraryName)
	{
		return null;
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1BDCCA0", Offset = "0x1BD8CA0", Length = "0x34")]
	public DLLHandle(IntPtr intPtr)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1BDCCD4", Offset = "0x1BD8CD4", Length = "0x40")]
	protected override bool ReleaseHandle()
	{
		return false;
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1BDCD1C", Offset = "0x1BD8D1C", Length = "0x8")]
	public Delegate LoadFunctionAsDelegate(Type functionType, string functionName)
	{
		return null;
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x1BDCE7C", Offset = "0x1BD8E7C", Length = "0x34")]
	public IntPtr LoadFunctionAsIntPtr(string functionName)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x1BDCEB8", Offset = "0x1BD8EB8", Length = "0x8")]
	public void ConfigureFromLibraryDelegateFieldOnClassWithFunctionName(Type clazz, Type delegateType, string functionName)
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x1BDCEC0", Offset = "0x1BD8EC0", Length = "0x54")]
	private static void ConfigureFromLibraryDelegateFieldOnClassWithFunctionName(IntPtr libraryHandle, Type clazz, Type delegateType, string functionName)
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x1BDCD24", Offset = "0x1BD8D24", Length = "0x158")]
	public static Delegate LoadFunctionAsDelegate(IntPtr libraryHandle, Type functionType, string functionName)
	{
		return null;
	}
}
