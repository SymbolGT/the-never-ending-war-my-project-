using System;
using System.Collections.Generic;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000018")]
public class ClientCredentialsFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x400001F")]
	public const string NoValidClientCredentialsMessage = "At least one complete Client Credential must be configured.";

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1BD5650", Offset = "0x1BD1650", Length = "0x1F8")]
	public unsafe override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		bool flag4;
		object obj17;
		ref string reference;
		if (toValidate != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FD8]
			object obj = 0;
			nint num = (nint)toValidate;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X9_v4 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v10+128]
			bool flag = num2 < 0;
			object obj3 = !flag;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v44 @ X9_v4 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X8_v10+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v97 @ X9_v6-8]
				if (0 == (nint)obj2)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)toValidate).GetEnumerator();
					List<System.__Canon>.Enumerator enumerator2 = default;
					object obj6 = default;
					object obj12;
					bool result = default;
					OutOfMemoryException ex3 = default;
					object obj14 = default;
					while (true)
					{
						bool flag2 = enumerator2.MoveNext();
						object obj7;
						bool flag3;
						NullReferenceException ex;
						object obj8;
						if (flag2)
						{
							if (obj6 == null)
							{
								ex = new NullReferenceException();
								obj7 = 0;
								flag3 = false;
								obj8 = 0;
								goto IL_0242;
							}
							// not recovered: Unmanaged memory load: [v100 @ stack_-48+20]
							if ((nint)0 == 0)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v100 @ stack_-48+20]
							if (!((EOSClientCredentials)0).IsComplete)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [3CE0FF0]
							object obj9 = 0;
							object obj10 = obj9;
							// not recovered: Unmanaged memory load: [v316 @ X8_v26+98]
							object obj11 = 0;
							reference = ref *(string*)obj11;
							// not recovered: Method not found @1833880
							obj12 = 5;
						}
						else
						{
							obj12 = 6;
						}
						// not recovered: Method not found @277284C
						obj7 = 0;
						flag3 = false;
						obj8 = 0;
						ex = (NullReferenceException)(&enumerator2);
						flag4 = flag2;
						goto IL_0197;
						IL_0197:
						bool flag5 = obj7 == null;
						object obj13 = !flag5;
						if (obj13 == null)
						{
							break;
						}
						goto IL_0242;
						IL_040d:
						// not recovered: Method not found @15D4A5C
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						return result;
						IL_0242:
						// not recovered: Method not found @186C100
						OutOfMemoryException ex2;
						if ((nint)obj8 == 2)
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							obj7 = 1;
							flag4 = flag3;
						}
						else
						{
							bool flag6 = (nint)obj8 != 1;
							ex2 = ex3;
							if (flag6)
							{
								goto IL_040d;
							}
							// not recovered: Method not found @3AE3D70
							flag4 = (byte)(int)obj14 != 0;
							// not recovered: Method not found @3AE3D80
							flag3 = (byte)(int)obj14 != 0;
						}
						// not recovered: Method not found @277284C
						bool flag7 = !flag4;
						object obj15 = !flag7;
						if (obj15 == null)
						{
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator2);
							obj12 = 0;
							goto IL_0197;
						}
						OutOfMemoryException ex4 = new OutOfMemoryException();
						obj8 = 0;
						ex2 = ex4;
						goto IL_040d;
					}
					if ((nint)obj12 != 6)
					{
						bool flag8 = obj12 == null;
						object obj16 = !flag8;
						if (obj16 != null)
						{
							goto IL_03e8;
						}
					}
					// not recovered: Unmanaged memory load: [3CE0FE0]
					obj17 = 0;
					goto IL_03ed;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CE0FE8]
		obj17 = 0;
		goto IL_03ed;
		IL_03e8:
		return flag4;
		IL_03ed:
		reference = ref *(string*)obj17;
		// not recovered: Method not found @1833880
		flag4 = false;
		goto IL_03e8;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1BD5884", Offset = "0x1BD1884", Length = "0x8")]
	public ClientCredentialsFieldValidatorAttribute()
	{
	}
}
