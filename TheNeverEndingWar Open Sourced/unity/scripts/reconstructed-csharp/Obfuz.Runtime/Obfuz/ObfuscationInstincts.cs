using System;

namespace Obfuz;

[Token(Token = "0x200000E")]
public static class ObfuscationInstincts
{
	[Token(Token = "0x600008C")]
	[Address(RVA = "0x1F3A4A0", Offset = "0x1F364A0", Length = "0x5C")]
	public static string FullNameOf<T>()
	{
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		if ((object)typeFromHandle != null)
		{
			nint num = (nint)typeFromHandle;
			// not recovered: Unmanaged memory load: [v42 @ X8_v3 (Il2CppClass<System.Type>)+2E8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v3 (Il2CppClass<System.Type>)+2E0]
			object obj2 = 0;
			// not recovered: Indirect jump: v44 @ X2_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1F3A4FC", Offset = "0x1F364FC", Length = "0x58")]
	public static string NameOf<T>()
	{
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		if ((object)typeFromHandle != null)
		{
			nint num = (nint)typeFromHandle;
			// not recovered: Unmanaged memory load: [v42 @ X8_v3 (Il2CppClass<System.Type>)+1B0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v3 (Il2CppClass<System.Type>)+1B8]
			object obj2 = 0;
			// not recovered: Indirect jump: v43 @ X2_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x1F3A554", Offset = "0x1F36554", Length = "0xB0")]
	public static void RegisterReflectionType<T>()
	{
		while (true)
		{
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			nint num = (nint)typeFromHandle;
			// not recovered: Indirect call: [v51 @ X8_v3 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
			nint num2 = 0;
			object obj = num2;
			// not recovered: Indirect jump: v71 @ X2_v1 (should have been resolved before IL gen)
		}
	}
}
