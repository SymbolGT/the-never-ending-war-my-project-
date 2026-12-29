using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Oculus.Platform;

[Token(Token = "0x2000079")]
internal class EventManager
{
	[Token(Token = "0x40000D3")]
	private static string projectName;

	[Token(Token = "0x40000D4")]
	private static string projectGUID;

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x2F68C00", Offset = "0x2F64C00", Length = "0x194")]
	internal static string ToPascalCase(string snakeCase)
	{
		bool flag = string.IsNullOrEmpty(snakeCase);
		bool flag2 = !flag;
		object obj = !flag2;
		string result = snakeCase;
		string[] array;
		if (obj == null)
		{
			if (snakeCase != null)
			{
				array = snakeCase.Split('_');
				if (array != null)
				{
					object obj2 = array.Length;
					if (array.Length < 1)
					{
						goto IL_0230;
					}
					object obj3 = array + 32;
					char c = '\0';
					object obj4 = 0;
					object obj5 = 0;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
						object obj6 = !flag3;
						if (obj6 == null)
						{
							object obj7 = (object)array + obj4;
							object obj8 = obj7 + 32;
							string text = (string)obj8;
							if (obj8 == null)
							{
								break;
							}
							if (text._stringLength < 1)
							{
								goto IL_01fa;
							}
							char c2 = ((string)obj8)[0];
							bool flag4 = obj5 == null;
							object obj9 = !flag4;
							if (obj9 == null)
							{
								obj5 = 1;
							}
							char c3 = char.ToUpper(c2);
							string text2 = c.ToString();
							bool flag5 = (nint)obj4 < array.Length;
							object obj10 = !flag5;
							if (obj10 == null)
							{
								if (obj8 == null)
								{
									break;
								}
								string text3 = ((string)obj8).Substring(1);
								string text4 = text2 + text3;
								bool flag6 = (nint)obj4 < array.Length;
								object obj11 = !flag6;
								if (obj11 == null)
								{
									object obj12 = obj3 + obj4;
									obj8 = text4;
									// not recovered: Method not found @1833880
									c = c3;
									goto IL_01fa;
								}
							}
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						break;
						IL_01fa:
						obj2 = array.Length;
						obj4++;
						if ((nint)obj4 < array.Length)
						{
							continue;
						}
						goto IL_0230;
					}
				}
			}
			return (string)(object)new NullReferenceException();
		}
		goto IL_02b7;
		IL_02b7:
		return result;
		IL_0230:
		// not recovered: Unmanaged memory load: [3CD4A78]
		object separator = 0;
		string text5 = string.Join((string)separator, array);
		result = text5;
		goto IL_02b7;
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x2F63A40", Offset = "0x2F5FA40", Length = "0x4")]
	internal static void SendUnifiedEvent(bool isEssential, string productType, string eventName, Dictionary<string, object> metadata = null, string event_entrypoint = "", string event_type = "", string event_target = "", string error_msg = "")
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x2F68D94", Offset = "0x2F64D94", Length = "0x8")]
	public EventManager()
	{
	}
}
