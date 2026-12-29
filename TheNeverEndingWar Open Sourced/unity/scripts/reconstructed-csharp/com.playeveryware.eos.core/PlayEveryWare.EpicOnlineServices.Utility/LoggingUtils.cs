using System;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009D")]
public static class LoggingUtils
{
	[Token(Token = "0x400017F")]
	public const int DefaultPreserveChars = 3;

	[Token(Token = "0x1700003F")]
	public static bool ShouldRedactValues
	{
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x1BECF04", Offset = "0x1BE8F04", Length = "0x5C")]
		get
		{
			bool isDebugBuild = Debug.isDebugBuild;
			object obj = !isDebugBuild;
			return (byte)(1 & obj) != 0;
		}
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1F2BC64", Offset = "0x1F27C64", Length = "0x28")]
	public static string Redact<T>(T value, int preserveChars = 3)
	{
		bool flag = value == (T)(object)0;
		string value2 = (string)value;
		if (!flag)
		{
			nint num = (nint)value;
			// not recovered: Indirect call: [v8 @ X8_v2 (Il2CppClass<T>)+160] (should have been resolved before IL gen)
		}
		return Redact(value2, preserveChars);
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1BECF60", Offset = "0x1BE8F60", Length = "0xE8")]
	public static string Redact(string value, int preserveChars = 3)
	{
		bool shouldRedactValues = ShouldRedactValues;
		bool flag = !shouldRedactValues;
		string text = default;
		string result = text;
		if (!flag)
		{
			bool flag2 = string.IsNullOrEmpty(text);
			bool flag3 = !flag2;
			object obj = !flag3;
			result = text;
			if (obj == null)
			{
				if (text == null)
				{
					return (string)(object)new NullReferenceException();
				}
				object obj2 = preserveChars + 2;
				if (text._stringLength >= (nint)obj2)
				{
					object obj3 = preserveChars + preserveChars;
					int num = ((text._stringLength < (nint)obj3) ? 1 : preserveChars);
					string text2 = text.Substring(0, num);
					int startIndex = text._stringLength - num;
					string text3 = text.Substring(startIndex, num);
					// not recovered: Unmanaged memory load: [3CDAEB0]
					object obj4 = 0;
					return text2 + (string)obj4 + text3;
				}
				// not recovered: Unmanaged memory load: [3CE1EE8]
				object obj5 = 0;
				result = (string)obj5;
			}
		}
		return result;
	}
}
