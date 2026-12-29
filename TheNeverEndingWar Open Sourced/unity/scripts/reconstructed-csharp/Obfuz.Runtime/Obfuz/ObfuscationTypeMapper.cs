using System;
using System.Collections.Generic;
using System.Reflection;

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
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		RegisterType(typeFromHandle, originalFullName);
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x2F5E514", Offset = "0x2F5A514", Length = "0x40C")]
	public unsafe static void RegisterType(Type type, string originalFullName)
	{
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
		object obj3 = 0;
		bool flag = obj3 == null;
		string text = originalFullName;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CFD2F8]
			object obj4 = 0;
			nint num = (nint)obj4;
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)obj3).ContainsKey((System.__Canon)(object)type);
			bool flag3 = !flag2;
			object obj5 = !flag3;
			text = (string)(object)type;
			if (obj5 != null)
			{
				// not recovered: Method not found @18338E0
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Method not found @16023F8
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @16023F8
				nint num2 = (nint)type;
				// not recovered: Indirect call: [v174 @ X8_v7 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				// not recovered: Unmanaged memory load: [v217 @ X0_v41+98]
				object obj6 = 0;
				// not recovered: Method not found @16023F8
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @17E4150
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				object obj8 = default;
				object obj7 = obj8;
				goto IL_0551;
			}
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v136 @ X8_v12+98]
			object obj10 = 0;
			bool flag4 = obj10 == null;
			text = (string)(object)type;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CFD2F0]
				object obj11 = 0;
				object obj12 = obj11;
				((Dictionary<System.__Canon, System.__Canon>)obj10).Add((System.__Canon)(object)type, (System.__Canon)(object)originalFullName);
				bool flag5 = (object)type == null;
				num = (nint)originalFullName;
				text = (string)(object)type;
				if (!flag5)
				{
					nint num3 = (nint)type;
					// not recovered: Unmanaged memory load: [v154 @ X8_v16 (Il2CppClass<System.Type>)+2F8]
					text = (string)0;
					// not recovered: Indirect call: [v154 @ X8_v16 (Il2CppClass<System.Type>)+2F0] (should have been resolved before IL gen)
					object obj13 = obj;
					// not recovered: Unmanaged memory load: [v156 @ X8_v17+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v157 @ X8_v18+8]
					bool flag6 = (nint)0 == 0;
					num = (nint)originalFullName;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CFBBD8]
						object obj15 = 0;
						obj12 = obj15;
						// not recovered: Unmanaged memory load: [v157 @ X8_v18+8]
						System.__Canon _Canon = default;
						bool flag7 = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue(_Canon, out var value);
						bool flag8 = !flag7;
						object obj16 = !flag8;
						num = (nint)(&value);
						text = (string)(object)_Canon;
						Dictionary<System.__Canon, System.__Canon> dictionary = default;
						if (obj16 == null)
						{
							// not recovered: Unmanaged memory load: [3CEB6F8]
							object obj17 = 0;
							dictionary = new Dictionary<System.__Canon, System.__Canon>();
							// not recovered: Unmanaged memory load: [3CFCDF8]
							object obj18 = 0;
							text = (string)obj18;
							object obj19 = obj;
							// not recovered: Unmanaged memory load: [v204 @ X8_v30+98]
							object obj20 = 0;
							// not recovered: Unmanaged memory load: [v108 @ X8_v31+8]
							bool flag9 = (nint)0 == 0;
							num = (nint)(&value);
							if (flag9)
							{
								goto IL_033d;
							}
							// not recovered: Unmanaged memory load: [3CFBBE0]
							object obj21 = 0;
							obj12 = obj21;
							// not recovered: Unmanaged memory load: [v108 @ X8_v31+8]
							((Dictionary<System.__Canon, System.__Canon>)0)[_Canon] = (System.__Canon)(object)dictionary;
							num = (nint)dictionary;
							text = (string)(object)_Canon;
						}
						if (dictionary != null)
						{
							// not recovered: Unmanaged memory load: [3CFCE08]
							object obj22 = 0;
							num = (nint)obj22;
							bool flag10 = dictionary.ContainsKey((System.__Canon)(object)originalFullName);
							bool flag11 = !flag10;
							object obj23 = !flag11;
							if (obj23 != null)
							{
								// not recovered: Method not found @18338E0
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Method not found @16023F8
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @15D4AC4
								// not recovered: Method not found @15D4AC4
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @15D4AC4
								// not recovered: Method not found @16023F8
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @17E4150
								// not recovered: Method not found @16023F8
								object obj25 = default;
								object obj24 = obj25;
								// not recovered: Indirect call: [v311 @ X8_v23+2E0] (should have been resolved before IL gen)
								// not recovered: Method not found @15D4AC4
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @15D4AC4
								object obj26 = default;
								object obj7 = obj26;
								goto IL_0551;
							}
							bool flag12 = dictionary == null;
							text = originalFullName;
							if (!flag12)
							{
								dictionary.Add((System.__Canon)(object)originalFullName, (System.__Canon)(object)type);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_033d;
		IL_033d:
		throw new NullReferenceException();
		IL_0551:
		string[] array = default;
		string message = string.Concat(array);
		// not recovered: Method not found @18338E0
		ArgumentException ex = new ArgumentException(message);
		ex._002Ector(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x2F5E920", Offset = "0x2F5A920", Length = "0x128")]
	public static string GetOriginalTypeFullName(Type type)
	{
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)type, out System.__Canon value))
		{
			return (string)(object)value;
		}
		// not recovered: Method not found @16023F8
		nint num = (nint)type;
		// not recovered: Indirect call: [v76 @ X8_v6 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		string text = default;
		string text2 = default;
		string text3 = default;
		string message = text + text2 + text3;
		// not recovered: Method not found @18338E0
		KeyNotFoundException ex = new KeyNotFoundException(message);
		// not recovered: Method not found @18338E0
		return (string)(object)new ArgumentNullException();
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x2F5EA48", Offset = "0x2F5AA48", Length = "0xB8")]
	public static string GetOriginalTypeFullNameOrCurrent(Type type)
	{
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CFD300]
			object obj4 = 0;
			if (((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)type, out System.__Canon value))
			{
				return (string)(object)value;
			}
			if ((object)type != null)
			{
				nint num = (nint)type;
				// not recovered: Indirect call: [v96 @ X8_v9 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
				string result = default;
				return result;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x2F5EB00", Offset = "0x2F5AB00", Length = "0xE8")]
	public static Type GetTypeByOriginalFullName(Assembly assembly, string originalFullName)
	{
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
			if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)assembly, out var value))
			{
				return null;
			}
			if (value != null)
			{
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)value).TryGetValue((System.__Canon)(object)originalFullName, out System.__Canon value2);
				bool flag2 = !flag;
				object obj4 = !flag2;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
					return (Type)(object)value2;
				}
				return null;
			}
		}
		return (Type)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x2F5EBE8", Offset = "0x2F5ABE8", Length = "0x7C")]
	public static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x2F5EC64", Offset = "0x2F5AC64", Length = "0xF8")]
	static ObfuscationTypeMapper()
	{
		// not recovered: Unmanaged memory load: [3CEB848]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE63E8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CEB250]
		object obj3 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
