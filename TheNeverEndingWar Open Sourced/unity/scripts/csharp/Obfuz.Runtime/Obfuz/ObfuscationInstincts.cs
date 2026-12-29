using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x200000E")]
public static class ObfuscationInstincts
{
	[Token(Token = "0x600008C")]
	[Address(RVA = "0x1F3A4A0", Offset = "0x1F364A0", Length = "0x5C")]
	public static string FullNameOf<T>()
	{
		return null;
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1F3A4FC", Offset = "0x1F364FC", Length = "0x58")]
	public static string NameOf<T>()
	{
		return null;
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x1F3A554", Offset = "0x1F36554", Length = "0xB0")]
	public static void RegisterReflectionType<T>()
	{
	}
}
