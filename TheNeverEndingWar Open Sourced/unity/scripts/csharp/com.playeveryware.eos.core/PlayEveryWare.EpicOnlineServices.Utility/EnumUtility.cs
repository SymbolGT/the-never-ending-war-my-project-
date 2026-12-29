using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000090")]
internal static class EnumUtility<TEnum> where TEnum : struct
{
	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x2717634", Offset = "0x2713634", Length = "0x24C")]
	public static bool TryParse(string enumValueString, IDictionary<string, TEnum> customMappings, out TEnum result, TEnum defaultValue = default(TEnum))
	{
		result = default;
		return false;
	}

	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x2717880", Offset = "0x2713880", Length = "0x514")]
	public static bool TryParse(IList<string> enumValuesAsStrings, IDictionary<string, TEnum> customMappings, out TEnum result, TEnum defaultValue = default(TEnum))
	{
		result = default;
		return false;
	}

	[Token(Token = "0x60002A7")]
	[Address(RVA = "0x2717D94", Offset = "0x2713D94", Length = "0x520")]
	private static TEnum Combine(TEnum current, TEnum toAdd)
	{
		return default;
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x27182B4", Offset = "0x27142B4", Length = "0x628")]
	public static IEnumerable<TEnum> GetEnumerator(TEnum bitFlag)
	{
		return null;
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x27188DC", Offset = "0x27148DC", Length = "0x160")]
	public static TEnum GetLowest()
	{
		return default;
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x2718A3C", Offset = "0x2714A3C", Length = "0x160")]
	public static TEnum GetHighest()
	{
		return default;
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x2718B9C", Offset = "0x2714B9C", Length = "0x3AC")]
	private static TEnum GetExtreme(Func<object, object, bool> comparison)
	{
		return default;
	}
}
