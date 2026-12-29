using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x200000F")]
public static class ObfuscationTypeMapper
{
	[Token(Token = "0x4000003")]
	private static readonly Dictionary<Type, string> _type2OriginalFullName;

	[Token(Token = "0x4000004")]
	private static readonly Dictionary<Assembly, Dictionary<string, Type>> _originalFullName2Types;

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1F3A604", Offset = "0x1F36604", Length = "0x98")]
	public static void RegisterType<T>(string originalFullName)
	{
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x2F5E514", Offset = "0x2F5A514", Length = "0x40C")]
	public static void RegisterType(Type type, string originalFullName)
	{
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x2F5E920", Offset = "0x2F5A920", Length = "0x128")]
	public static string GetOriginalTypeFullName(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x2F5EA48", Offset = "0x2F5AA48", Length = "0xB8")]
	public static string GetOriginalTypeFullNameOrCurrent(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x2F5EB00", Offset = "0x2F5AB00", Length = "0xE8")]
	public static Type GetTypeByOriginalFullName(Assembly assembly, string originalFullName)
	{
		return null;
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x2F5EBE8", Offset = "0x2F5ABE8", Length = "0x7C")]
	public static void Clear()
	{
	}
}
