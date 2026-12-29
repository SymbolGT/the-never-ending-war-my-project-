using System;
using Epic.OnlineServices;

namespace ApexSystems.Utility;

[Token(Token = "0x2000002")]
public class PluginVersionInterface
{
	[Token(Token = "0x4000001")]
	public const int MAJOR = 1;

	[Token(Token = "0x4000002")]
	public const int MINOR = 18;

	[Token(Token = "0x4000003")]
	public const int PATCH = 1;

	[Token(Token = "0x4000004")]
	public const int HOTFIX = 2;

	[Token(Token = "0x4000005")]
	public static readonly Utf8String PRODUCT_IDENTIFIER;

	[Token(Token = "0x4000006")]
	public static readonly Utf8String PRODUCT_NAME;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1BD2430", Offset = "0x1BCE430", Length = "0x1E0")]
	public static Utf8String GetVersion()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int num = default;
		string text = num.ToString();
		string[] array = default;
		if (array != null)
		{
			if (array.Length != 0)
			{
				object obj2 = array + 32;
				obj2 = text;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v100 @ X20_v6-8]
				object obj3 = 0 & 0xFFFFFFFEL;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [3CD8B18]
					object obj4 = 0;
					object obj5 = array + 40;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					string text2 = num.ToString();
					// not recovered: Unmanaged memory load: [v170 @ X20_v8-10]
					bool flag = (nint)0 < (nint)2;
					object obj6 = !flag;
					// not recovered: Unmanaged memory load: [v170 @ X20_v8-10]
					object obj7 = -2;
					bool flag2 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag2;
					if (obj9 == null)
					{
						object obj10 = array + 48;
						obj10 = text2;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v171 @ X20_v10-18]
						object obj11 = 0 & 0xFFFFFFFCL;
						if (obj11 != null)
						{
							object obj12 = array + 56;
							obj12 = obj4;
							// not recovered: Method not found @1833880
							string text3 = num.ToString();
							// not recovered: Unmanaged memory load: [v172 @ X20_v12-20]
							bool flag3 = (nint)0 < (nint)4;
							object obj13 = !flag3;
							// not recovered: Unmanaged memory load: [v172 @ X20_v12-20]
							object obj14 = -4;
							bool flag4 = obj14 == null;
							object obj15 = ~obj13;
							object obj16 = obj15 | flag4;
							if (obj16 == null)
							{
								object obj17 = array + 64;
								obj17 = text3;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v173 @ X20_v14-28]
								bool flag5 = (nint)0 < (nint)5;
								object obj18 = !flag5;
								// not recovered: Unmanaged memory load: [v173 @ X20_v14-28]
								object obj19 = -5;
								bool flag6 = obj19 == null;
								object obj20 = ~obj18;
								object obj21 = obj20 | flag6;
								if (obj21 == null)
								{
									object obj22 = array + 72;
									obj22 = obj4;
									// not recovered: Method not found @1833880
									string text4 = num.ToString();
									// not recovered: Unmanaged memory load: [v174 @ X20_v16-30]
									bool flag7 = (nint)0 < (nint)6;
									object obj23 = !flag7;
									// not recovered: Unmanaged memory load: [v174 @ X20_v16-30]
									object obj24 = -6;
									bool flag8 = obj24 == null;
									object obj25 = ~obj23;
									object obj26 = obj25 | flag8;
									if (obj26 == null)
									{
										object obj27 = array + 80;
										obj27 = text4;
										// not recovered: Method not found @1833880
										string text5 = string.Concat(array);
										return text5;
									}
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		return (Utf8String)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1BD2610", Offset = "0x1BCE610", Length = "0x8")]
	public PluginVersionInterface()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1BD2618", Offset = "0x1BCE618", Length = "0xC0")]
	static PluginVersionInterface()
	{
		// not recovered: Unmanaged memory load: [3CE0DF0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0DE8]
		object obj2 = 0;
		Utf8String utf8String = (string)obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+98]
		object obj4 = 0;
		obj4 = utf8String;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
		Utf8String utf8String2 = (string)obj;
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj8 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
