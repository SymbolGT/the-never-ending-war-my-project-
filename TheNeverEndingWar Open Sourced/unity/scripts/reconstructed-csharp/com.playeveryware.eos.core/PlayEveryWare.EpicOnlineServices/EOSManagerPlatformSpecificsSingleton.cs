using System;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000061")]
public class EOSManagerPlatformSpecificsSingleton
{
	[Token(Token = "0x400011D")]
	private static IPlatformSpecifics s_platformSpecifics;

	[Token(Token = "0x17000024")]
	public static IPlatformSpecifics Instance
	{
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x1BE6FE8", Offset = "0x1BE2FE8", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0EF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (IPlatformSpecifics)0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x1BE6F94", Offset = "0x1BE2F94", Length = "0x54")]
	private static void InitOnPlayMode()
	{
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x1BD3E3C", Offset = "0x1BCFE3C", Length = "0x124")]
	public static void SetEOSManagerPlatformSpecificsInterface(IPlatformSpecifics platformSpecifics)
	{
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 == null)
		{
			obj3 = platformSpecifics;
			object obj5 = obj;
			// not recovered: Method not found @1833880
			return;
		}
		// not recovered: Method not found @18338E0
		// not recovered: Unmanaged memory load: [v53 @ X0_v4+98]
		object obj6 = 0;
		NullReferenceException ex = default;
		if (obj6 != null)
		{
			// not recovered: Method not found @1833738
			bool flag2 = ex == null;
			object obj7 = !flag2;
			if (obj7 != null)
			{
				goto IL_00a7;
			}
		}
		goto IL_0099;
		IL_00a7:
		nint num = (nint)ex;
		// not recovered: Indirect call: [v89 @ X8_v7 (Il2CppClass<System.NullReferenceException>)+1B0] (should have been resolved before IL gen)
		// not recovered: Method not found @18338E0
		bool flag3 = platformSpecifics == null;
		object obj8 = !flag3;
		if (obj8 == null)
		{
			// not recovered: Method not found @18338E0
		}
		else
		{
			// not recovered: Method not found @1833738
			object obj9 = default;
			if (obj9 == null)
			{
				goto IL_0099;
			}
			object obj10 = obj9;
			// not recovered: Indirect call: [v118 @ X8_v12+1B0] (should have been resolved before IL gen)
		}
		string format = default;
		object arg = default;
		object arg2 = default;
		string message = string.Format(format, arg, arg2);
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj11 = 0;
		Exception ex2 = new Exception(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
		IL_0099:
		ex = new NullReferenceException();
		goto IL_00a7;
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x1BE7030", Offset = "0x1BE3030", Length = "0x8")]
	public EOSManagerPlatformSpecificsSingleton()
	{
	}
}
