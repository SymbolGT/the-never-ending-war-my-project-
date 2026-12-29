using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000090")]
internal static class EnumUtility<TEnum> where TEnum : struct
{
	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x2717634", Offset = "0x2713634", Length = "0x24C")]
	public unsafe static bool TryParse(string enumValueString, IDictionary<string, TEnum> customMappings, out TEnum result, TEnum defaultValue = default(TEnum))
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		_ = 0;
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v67 @ X8_v4 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj5 = default;
		string text = (string)((ref *(byte*)(&obj5)) - (ref *(byte*)obj4));
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3E70
		nint num2 = 0;
		// not recovered: Method not found @1833884
		bool flag = string.IsNullOrEmpty(enumValueString);
		bool flag2 = !flag;
		object obj6 = !flag2;
		string text2 = text;
		ref TEnum reference = ref *(TEnum*)null;
		NullReferenceException ex2 = default;
		if (obj6 == null)
		{
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v159 @ X8_v14 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::TryParse>)+8]
			text2 = (string)0;
			// not recovered: Indirect call: [v240 @ X2_v5 (System.String)] (should have been resolved before IL gen)
			object obj7 = ex2 & 1;
			bool flag3 = obj7 == null;
			object obj8 = !flag3;
			reference = ref result;
			if (obj8 == null)
			{
				if (customMappings != null)
				{
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v251 @ X8_v17 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::TryParse>)+10]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v251 @ X8_v17 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::TryParse>)+10]
					object obj10 = (nint)0 + (nint)301;
					object obj11 = obj10 & 1;
					bool flag4 = obj11 == null;
					object obj12 = !flag4;
					if (obj12 == null)
					{
						// not recovered: Method not found @186D308
						object obj13 = default;
						obj9 = obj13;
					}
					nint num5 = (nint)customMappings;
					// not recovered: Unmanaged memory load: [v293 @ X8_v20 (Il2CppClass<System.Collections.Generic.IDictionary`2<System.String, TEnum>>)+126]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v293 @ X8_v20 (Il2CppClass<System.Collections.Generic.IDictionary`2<System.String, TEnum>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0225;
					}
					// not recovered: Unmanaged memory load: [v293 @ X8_v20 (Il2CppClass<System.Collections.Generic.IDictionary`2<System.String, TEnum>>)+90]
					object obj15 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v335 @ X10_v8-8]
						if (0 == (nint)obj9)
						{
							break;
						}
						obj14--;
						obj15 += 16;
						if ((nint)obj14 != 1)
						{
							continue;
						}
						goto IL_0225;
					}
					object obj16 = obj15 + 7;
					object obj17 = num5 + obj16;
					object obj18 = obj17 + 304;
					goto IL_03a0;
				}
				// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v20 @ X29_v1-8]
				bool flag5 = num6 != 0;
				reference = ref result;
				if (!flag5)
				{
					ex2 = new NullReferenceException();
					reference = ref result;
				}
				goto IL_0325;
			}
		}
		goto IL_0262;
		IL_0325:
		// not recovered: Method not found @3AE3E30
		bool result2 = default;
		return result2;
		IL_0262:
		bool flag6 = true;
		goto IL_040d;
		IL_03a0:
		TEnum val = (TEnum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 32));
		nint num7 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 12));
		// not recovered: Unmanaged memory load: [v352 @ X0_v23+8]
		reference = ref *(TEnum*)null;
		// not recovered: Indirect call: [v241 @ X1_v6 (TEnum&)+10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v20 @ X29_v1-C]
		bool flag7 = (nint)0 == 0;
		text2 = (string)(object)customMappings;
		if (flag7)
		{
			// not recovered: Unmanaged memory load: [3CE0E18]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [3CE7F70]
			object obj20 = 0;
			text2 = (string)obj20;
			string message = (string)obj19 + enumValueString + (string)obj20;
			Debug.LogWarning(message);
			val = (TEnum)null;
			reference = ref *(TEnum*)null;
			flag6 = false;
			goto IL_040d;
		}
		goto IL_0262;
		IL_040d:
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v20 @ X29_v1-8]
		bool flag8 = num8 != 0;
		ex2 = (NullReferenceException)flag6;
		if (!flag8)
		{
			return flag6;
		}
		goto IL_0325;
		IL_0225:
		// not recovered: Method not found @186D9C8
		goto IL_03a0;
	}

	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x2717880", Offset = "0x2713880", Length = "0x514")]
	public unsafe static bool TryParse(IList<string> enumValuesAsStrings, IDictionary<string, TEnum> customMappings, out TEnum result, TEnum defaultValue = default(TEnum))
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v26 @ SYSREG+28]
		_ = 0;
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v70 @ X8_v5 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj5 = default;
		nint num2 = (ref *(byte*)(&obj5)) - (ref *(byte*)obj4);
		object obj6 = (ref *(byte*)(&obj5)) - (ref *(byte*)obj4);
		nint num3 = (ref *(byte*)(&obj5)) - (ref *(byte*)obj4);
		_ = 0;
		object obj7 = (ref *(byte*)(&obj5)) - (ref *(byte*)obj4);
		// not recovered: Method not found @3AE3E90
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3E70
		nint num4 = 0;
		// not recovered: Method not found @1833884
		bool flag = enumValuesAsStrings == null;
		nint num5 = num2;
		ref TEnum reference = ref result;
		if (flag)
		{
			goto IL_0608;
		}
		nint num6 = (nint)enumValuesAsStrings;
		// not recovered: Unmanaged memory load: [3CD82A0]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v35 (Il2CppClass<System.Collections.Generic.IList`1<System.String>>)+126]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v35 (Il2CppClass<System.Collections.Generic.IList`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_01d4;
		}
		// not recovered: Unmanaged memory load: [v114 @ X8_v35 (Il2CppClass<System.Collections.Generic.IList`1<System.String>>)+90]
		object obj10 = (nint)0 + (nint)8;
		bool flag3 = default;
		bool flag2 = flag3;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v335 @ X10_v39-8]
			object obj11 = 0 - obj8;
			// not recovered: Unmanaged memory load: [v335 @ X10_v39-8]
			if (0 == (nint)obj8)
			{
				break;
			}
			obj9--;
			obj11 = obj9 - 1;
			bool flag4 = obj11 == null;
			obj10 += 16;
			flag3 = (nint)obj9 != 1;
			flag2 = flag3;
			if (flag3)
			{
				continue;
			}
			goto IL_01d4;
		}
		object obj12 = num6 + obj10;
		object obj13 = obj12 + 304;
		flag3 = flag2;
		num5 = num2;
		goto IL_097b;
		IL_0b4a:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-50]
		object obj14 = 0;
		object obj15 = obj14;
		if (obj14 != null)
		{
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v643 @ X8_v25+126]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v643 @ X8_v25+126]
			if ((nint)0 == 0)
			{
				goto IL_07aa;
			}
			// not recovered: Unmanaged memory load: [v643 @ X8_v25+90]
			object obj19 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v728 @ X10_v10-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj17--;
				obj19 += 16;
				if ((nint)obj17 != 1)
				{
					continue;
				}
				goto IL_07aa;
			}
			object obj20 = obj16 + obj19;
			object obj21 = obj20 + 304;
			goto IL_0bfa;
		}
		goto IL_0c19;
		IL_0911:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_08a7:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v753 @ X8_v18+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num7 != 0)
		{
			goto IL_0911;
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex3 = default;
		NullReferenceException ex2 = ex3;
		goto IL_0b7f;
		IL_07aa:
		// not recovered: Method not found @186D9C8
		num5 = unchecked((nint)null);
		goto IL_0bfa;
		IL_0bfa:
		// not recovered: Unmanaged memory load: [v788 @ X0_v24+8]
		reference = ref *(TEnum*)null;
		// not recovered: Indirect call: [v788 @ X0_v24] (should have been resolved before IL gen)
		goto IL_0c19;
		IL_01d4:
		// not recovered: Method not found @186D9C8
		num5 = unchecked((nint)null);
		goto IL_097b;
		IL_097b:
		// not recovered: Unmanaged memory load: [v364 @ X0_v42+8]
		reference = ref *(TEnum*)null;
		// not recovered: Indirect call: [v364 @ X0_v42] (should have been resolved before IL gen)
		object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 56));
		_ = 0;
		_ = 0;
		TEnum val2 = default;
		TEnum val = val2;
		TEnum val3;
		NullReferenceException ex4 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			if ((nint)0 == 0)
			{
				break;
			}
			object obj25 = obj24;
			// not recovered: Unmanaged memory load: [v472 @ X8_v45+126]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v472 @ X8_v45+126]
			if ((nint)0 == 0)
			{
				goto IL_02f0;
			}
			// not recovered: Unmanaged memory load: [v472 @ X8_v45+90]
			object obj28 = (nint)0 + (nint)8;
			bool flag5 = flag3;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v543 @ X10_v34-8]
				object obj11 = 0 - obj27;
				// not recovered: Unmanaged memory load: [v543 @ X10_v34-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				obj26--;
				obj11 = obj26 - 1;
				bool flag4 = obj11 == null;
				obj28 += 16;
				flag3 = (nint)obj26 != 1;
				flag5 = flag3;
				if (flag3)
				{
					continue;
				}
				goto IL_02f0;
			}
			object obj29 = obj25 + obj28;
			object obj30 = obj29 + 304;
			flag3 = flag5;
			goto IL_0a07;
			IL_02f0:
			// not recovered: Method not found @186D9C8
			num5 = unchecked((nint)null);
			goto IL_0a07;
			IL_0a07:
			// not recovered: Unmanaged memory load: [v639 @ X0_v49+8]
			reference = ref *(TEnum*)null;
			// not recovered: Indirect call: [v639 @ X0_v49] (should have been resolved before IL gen)
			object obj31 = ex4 & 1;
			if (obj31 == null)
			{
				goto IL_06f0;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			if ((nint)0 == 0)
			{
				goto IL_05ab;
			}
			object obj33 = obj32;
			// not recovered: Unmanaged memory load: [v712 @ X8_v48+126]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [3CD82A8]
			object obj35 = 0;
			// not recovered: Unmanaged memory load: [v712 @ X8_v48+126]
			if ((nint)0 == 0)
			{
				goto IL_0439;
			}
			// not recovered: Unmanaged memory load: [v712 @ X8_v48+90]
			object obj36 = (nint)0 + (nint)8;
			bool flag6 = flag3;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v812 @ X10_v29-8]
				object obj11 = 0 - obj35;
				// not recovered: Unmanaged memory load: [v812 @ X10_v29-8]
				if (0 == (nint)obj35)
				{
					break;
				}
				obj34--;
				obj11 = obj34 - 1;
				bool flag4 = obj11 == null;
				obj36 += 16;
				flag3 = (nint)obj34 != 1;
				flag6 = flag3;
				if (flag3)
				{
					continue;
				}
				goto IL_0439;
			}
			object obj37 = obj33 + obj36;
			object obj38 = obj37 + 304;
			flag3 = flag6;
			goto IL_0a8c;
			IL_0a8c:
			// not recovered: Indirect call: [v828 @ X0_v52] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v838 @ X8_v51 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::TryParse>)+20]
			object obj39 = 0;
			val3 = (TEnum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 48));
			nint num9 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 12));
			// not recovered: Indirect call: [v839 @ X1_v22+10] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-C]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @3AE3D60
				// not recovered: Method not found @3AE3D60
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v861 @ X8_v55 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::TryParse>)+28]
				object obj40 = 0;
				val = (TEnum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 48));
				// not recovered: Indirect call: [v862 @ X1_v28+10] (should have been resolved before IL gen)
				// not recovered: Method not found @3AE3D60
				nint num11 = 0;
				// not recovered: Method not found @1833884
				num9 = num3;
				num5 = num3;
				reference = ref result;
				continue;
			}
			goto IL_0507;
			IL_0439:
			// not recovered: Method not found @186D9C8
			num5 = unchecked((nint)null);
			goto IL_0a8c;
		}
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj41 = 0;
		// not recovered: Unmanaged memory load: [v478 @ X8_v43+28]
		nint num12 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag7 = num12 != 0;
		val2 = val;
		if (!flag7)
		{
			ex4 = new NullReferenceException();
			goto IL_05ab;
		}
		goto IL_0911;
		IL_0507:
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3E70
		nint num13 = 0;
		// not recovered: Method not found @1833884
		val2 = val3;
		num5 = num2;
		reference = ref result;
		bool result3 = false;
		goto IL_0b4a;
		IL_05ab:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj42 = 0;
		// not recovered: Unmanaged memory load: [v583 @ X8_v41+28]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag8 = num14 != 0;
		val2 = val;
		if (!flag8)
		{
			ex4 = new NullReferenceException();
			val2 = val;
			goto IL_0608;
		}
		goto IL_0911;
		IL_0608:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj43 = 0;
		// not recovered: Unmanaged memory load: [v170 @ X8_v32+28]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num15 != 0)
		{
			goto IL_0911;
		}
		NullReferenceException ex5 = new NullReferenceException();
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			_ = 1;
			// not recovered: Method not found @3AE3D80
			result3 = true;
			goto IL_0b4a;
		}
		bool flag9 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
		ex2 = ex5;
		if (!flag9)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			val = val2;
			goto IL_06f0;
		}
		goto IL_0b7f;
		IL_0c19:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-48]
		ex4 = (NullReferenceException)0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-48]
		bool flag10 = (nint)0 == 0;
		object obj44 = !flag10;
		if (obj44 == null)
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-40]
			bool flag11 = (nint)0 == 0;
			object obj45 = !flag11;
			if (obj45 != null)
			{
				goto IL_08a7;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
			object obj46 = 0;
			// not recovered: Unmanaged memory load: [v739 @ X8_v23+28]
			nint num16 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			if (num16 == 0)
			{
				return result3;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
			object obj47 = 0;
			// not recovered: Unmanaged memory load: [v710 @ X8_v20+28]
			nint num17 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			if (num17 == 0)
			{
				OutOfMemoryException ex6 = new OutOfMemoryException();
				ex4 = (NullReferenceException)(object)ex6;
				goto IL_08a7;
			}
		}
		goto IL_0911;
		IL_06f0:
		val2 = val;
		result3 = true;
		goto IL_0b4a;
		IL_0b7f:
		object obj48 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
		// not recovered: Method not found @15D4AE8
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v531 @ X8_v12+28]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num18 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_0911;
	}

	[Token(Token = "0x60002A7")]
	[Address(RVA = "0x2717D94", Offset = "0x2713D94", Length = "0x520")]
	private unsafe static TEnum Combine(TEnum current, TEnum toAdd)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
		bool flag = (nint)0 == 0;
		object obj3 = !flag;
		// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
		ArgumentNullException ex2 = (ArgumentNullException)0;
		if (obj3 == null)
		{
			ex2 = new ArgumentNullException();
			// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
			ex = (ArgumentNullException)0;
		}
		nint num = (nint)ex2;
		// not recovered: Unmanaged memory load: [v69 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		object obj8 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)((Exception)ex)._helpURL);
		Type underlyingType = Enum.GetUnderlyingType(typeFromHandle);
		// not recovered: Unmanaged memory load: [3CE6968]
		object obj9 = 0;
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj9);
		object obj13;
		object obj14;
		string text;
		uint num14 = default;
		Type type;
		uint num13;
		ArgumentNullException ex4;
		if (underlyingType == typeFromHandle2)
		{
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
			object obj10 = 0;
			// not recovered: Method not found @1833988
			object value = default;
			int num2 = Convert.ToInt32(value);
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
			object obj11 = 0;
			// not recovered: Method not found @1833988
			object value2 = default;
			int num3 = Convert.ToInt32(value2);
			// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v244 @ X8_v49+30]
			Type typeFromHandle3 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			int num4 = num3 | num2;
			obj13 = Enum.ToObject(typeFromHandle3, num4);
			bool flag2 = obj13 == null;
			text = null;
			string text2 = null;
			uint num5 = (uint)num4;
			obj14 = obj13;
			TEnum val = (TEnum)num2;
			TEnum val2 = (TEnum)num3;
			if (!flag2)
			{
				goto IL_01b1;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE7F78]
			object obj15 = 0;
			Type typeFromHandle4 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj15);
			bool flag3 = underlyingType == typeFromHandle4;
			bool flag4 = !flag3;
			TEnum val = current;
			TEnum val2 = toAdd;
			if (!flag4)
			{
				// not recovered: Method not found @3AE3D60
				// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
				object obj16 = 0;
				// not recovered: Method not found @1833988
				object value3 = default;
				uint num6 = Convert.ToUInt32(value3);
				// not recovered: Method not found @3AE3D60
				// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
				object obj17 = 0;
				// not recovered: Method not found @1833988
				object value4 = default;
				uint num7 = Convert.ToUInt32(value4);
				// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v387 @ X8_v38+30]
				Type typeFromHandle5 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				uint num5 = num7 | num6;
				obj13 = Enum.ToObject(typeFromHandle5, num5);
				bool flag5 = obj13 == null;
				object obj19 = !flag5;
				text = null;
				string text2 = null;
				obj14 = obj13;
				val = (TEnum)num6;
				val2 = (TEnum)num7;
				if (obj19 != null)
				{
					goto IL_01b1;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE6998]
				object obj20 = 0;
				Type typeFromHandle6 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj20);
				if (underlyingType == typeFromHandle6)
				{
					// not recovered: Method not found @3AE3D60
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj21 = 0;
					// not recovered: Method not found @1833988
					object value5 = default;
					long num8 = Convert.ToInt64(value5);
					// not recovered: Method not found @3AE3D60
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj22 = 0;
					// not recovered: Method not found @1833988
					object value6 = default;
					long num9 = Convert.ToInt64(value6);
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj23 = 0;
					// not recovered: Unmanaged memory load: [v531 @ X8_v29+30]
					Type typeFromHandle7 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
					long num10 = num9 | num8;
					obj13 = Enum.ToObject(typeFromHandle7, num10);
					bool flag6 = obj13 == null;
					object obj24 = !flag6;
					text = null;
					if (obj24 != null)
					{
						goto IL_01b1;
					}
					string text2 = null;
					uint num5 = (uint)num10;
					obj14 = obj13;
					val = (TEnum)num8;
					val2 = (TEnum)num9;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE7F80]
					object obj25 = 0;
					Type typeFromHandle8 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj25);
					bool flag7 = underlyingType == typeFromHandle8;
					bool flag8 = !flag7;
					text = null;
					type = typeFromHandle8;
					string text2;
					uint num5;
					if (flag8)
					{
						// not recovered: Method not found @16023F8
						nint num11 = (nint)underlyingType;
						// not recovered: Indirect call: [v399 @ X8_v14 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @18338E0
						string text3 = default;
						string text4 = default;
						string text5 = default;
						string message = text3 + text4 + text5;
						// not recovered: Method not found @18338E0
						ArgumentException ex3 = new ArgumentException(message);
						// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
						nint num12 = 0;
						// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
						bool flag9 = num12 != 0;
						num13 = 0u;
						text2 = text5;
						num5 = (uint)(int)text4;
						ex4 = (ArgumentNullException)ex3;
						if (!flag9)
						{
							ex4 = new ArgumentNullException();
							num13 = 0u;
							text2 = null;
							num5 = num14;
						}
						goto IL_082f;
					}
					// not recovered: Method not found @3AE3D60
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj26 = 0;
					// not recovered: Method not found @1833988
					object value7 = default;
					ulong num15 = Convert.ToUInt64(value7);
					// not recovered: Method not found @3AE3D60
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj27 = 0;
					// not recovered: Method not found @1833988
					object value8 = default;
					ulong num16 = Convert.ToUInt64(value8);
					// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
					object obj28 = 0;
					// not recovered: Unmanaged memory load: [v550 @ X8_v24+30]
					Type typeFromHandle9 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
					ulong num17 = num16 | num15;
					obj13 = Enum.ToObject(typeFromHandle9, num17);
					bool flag10 = obj13 == null;
					object obj29 = !flag10;
					text = null;
					if (obj29 != null)
					{
						goto IL_01b1;
					}
					text2 = null;
					num5 = (uint)num17;
					obj14 = obj13;
					val = (TEnum)num15;
					val2 = (TEnum)num16;
				}
			}
		}
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag11 = num18 != 0;
		num13 = num14;
		ex4 = (ArgumentNullException)obj14;
		if (!flag11)
		{
			throw new NullReferenceException();
		}
		goto IL_082f;
		IL_082f:
		// not recovered: Method not found @3AE3E30
		TEnum result = default;
		return result;
		IL_01b1:
		// not recovered: Unmanaged memory load: [v30 @ X3 (System.UInt32)+38]
		object obj30 = 0;
		type = (Type)obj30;
		nint num19 = (nint)obj13;
		// not recovered: Unmanaged memory load: [v361 @ X8_v42 (Il2CppClass<System.Object>)+40]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [v312 @ X1_v6 (System.Type)+40]
		if (num20 == 0)
		{
			uint num5 = (uint)(obj13 + 16);
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
			nint num21 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			bool flag12 = num21 != 0;
			num13 = num14;
			// not recovered: Unmanaged memory load: [v69 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
			string text2 = (string)0;
			TEnum val3 = default;
			ex4 = (ArgumentNullException)val3;
			if (!flag12)
			{
				return val3;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
			nint num22 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			bool flag13 = num22 != 0;
			num13 = num14;
			string text2 = text;
			uint num5 = (uint)(int)type;
			ex4 = (ArgumentNullException)obj13;
			if (!flag13)
			{
				throw new InvalidCastException();
			}
		}
		goto IL_082f;
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x27182B4", Offset = "0x27142B4", Length = "0x628")]
	public unsafe static IEnumerable<TEnum> GetEnumerator(TEnum bitFlag)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v26 @ SYSREG+28]
		_ = 0;
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = 0;
		IntPtr intPtr = num;
		nint num2 = (nint)ex;
		// not recovered: Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>>)+F4]
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj8 = (nint)0 + (nint)15;
		object obj9 = obj8 & 0x1FFFFFFF0L;
		object obj10 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		_ = 0;
		nint num3 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj9);
		// not recovered: Method not found @3AE3E90
		_ = 0;
		IEnumerable<TEnum> enumerable = null;
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v100 @ X8_v12 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>)+40]
		object obj11 = 0;
		// not recovered: Indirect call: [v102 @ X1_v2] (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3E90
		nint num5 = 0;
		// not recovered: Method not found @1833988
		object value = default;
		ulong num6 = Convert.ToUInt64(value);
		// not recovered: Unmanaged memory load: [3CDBAF8]
		object obj12 = 0;
		nint num7 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v128 @ X8_v18+DC]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v127 @ X9_v6 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>)+30]
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		bool flag = values == null;
		// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		IEnumerable<TEnum> enumerable2 = (IEnumerable<TEnum>)0;
		nint num8 = unchecked((nint)null);
		NullReferenceException ex2 = (NullReferenceException)(object)values;
		if (flag)
		{
			goto IL_07f1;
		}
		IEnumerator enumerator = values.GetEnumerator();
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		_ = 0;
		_ = 0;
		bool flag2 = enumerator == null;
		// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		enumerable2 = (IEnumerable<TEnum>)0;
		num8 = unchecked((nint)null);
		if (flag2)
		{
			goto IL_0650;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj17 = 0;
		object obj19 = default;
		object obj18 = obj19;
		object obj21 = default;
		object obj20 = obj21;
		IEnumerator enumerator2 = enumerator;
		// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		IEnumerable<TEnum> enumerable3 = (IEnumerable<TEnum>)0;
		object value2 = default;
		IntPtr intPtr2 = default;
		object obj42 = default;
		while (true)
		{
			nint num9 = (nint)enumerator2;
			// not recovered: Unmanaged memory load: [v470 @ X8_v64 (Il2CppClass<System.Collections.IEnumerator>)+126]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v470 @ X8_v64 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0200;
			}
			// not recovered: Unmanaged memory load: [v470 @ X8_v64 (Il2CppClass<System.Collections.IEnumerator>)+90]
			object obj23 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v613 @ X10_v36-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj22--;
				obj14 = obj23 + 16;
				bool flag3 = (nint)obj22 != 1;
				obj23 = obj14;
				if (flag3)
				{
					continue;
				}
				goto IL_0200;
			}
			object obj24 = num9 + obj23;
			object obj25 = obj24 + 304;
			obj14 = obj23;
			enumerable2 = enumerable3;
			goto IL_0be6;
			IL_0d50:
			// not recovered: Unmanaged memory load: [v1085 @ X0_v91+8]
			num8 = 0;
			obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 72));
			// not recovered: Indirect call: [v202 @ X1_v17 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>>)+10] (should have been resolved before IL gen)
			obj18 = obj10;
			enumerable2 = enumerable;
			goto IL_0c97;
			IL_060b:
			// not recovered: Method not found @186D9C8
			goto IL_0d50;
			IL_0c97:
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
			enumerator2 = (IEnumerator)0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
			bool flag4 = (nint)0 == 0;
			object obj26 = !flag4;
			obj19 = obj18;
			obj21 = obj20;
			enumerable3 = enumerable2;
			if (obj26 != null)
			{
				continue;
			}
			goto IL_0650;
			IL_0200:
			// not recovered: Method not found @186D9C8
			enumerable2 = null;
			goto IL_0be6;
			IL_0be6:
			// not recovered: Unmanaged memory load: [v662 @ X0_v66+8]
			num8 = 0;
			// not recovered: Indirect call: [v662 @ X0_v66] (should have been resolved before IL gen)
			object obj27 = enumerator & 1;
			if (obj27 == null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
			object obj28 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
			bool flag5 = (nint)0 == 0;
			obj19 = obj18;
			obj21 = obj20;
			if (flag5)
			{
				goto IL_06fa;
			}
			object obj29 = obj28;
			// not recovered: Unmanaged memory load: [v715 @ X8_v67+126]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v715 @ X8_v67+126]
			if ((nint)0 == 0)
			{
				goto IL_0325;
			}
			// not recovered: Unmanaged memory load: [v715 @ X8_v67+90]
			object obj31 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v821 @ X10_v31-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj30--;
				obj14 = obj31 + 16;
				bool flag6 = (nint)obj30 != 1;
				obj31 = obj14;
				if (flag6)
				{
					continue;
				}
				goto IL_0325;
			}
			object obj32 = obj31 + 1;
			object obj33 = obj29 + obj32;
			object obj34 = obj33 + 304;
			obj14 = obj31;
			goto IL_0c50;
			IL_0325:
			// not recovered: Method not found @186D9C8
			enumerable2 = (IEnumerable<TEnum>)1;
			goto IL_0c50;
			IL_0c50:
			// not recovered: Unmanaged memory load: [v899 @ X0_v69+8]
			num8 = 0;
			// not recovered: Indirect call: [v899 @ X0_v69] (should have been resolved before IL gen)
			bool flag7 = enumerator == null;
			obj19 = obj18;
			obj21 = obj20;
			if (flag7)
			{
				goto IL_074f;
			}
			nint num10 = 0;
			nint num11 = (nint)enumerator;
			num8 = num10;
			// not recovered: Unmanaged memory load: [v939 @ X8_v70 (Il2CppClass<System.Collections.IEnumerator>)+40]
			nint num12 = 0;
			// not recovered: Unmanaged memory load: [v202 @ X1_v17 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>>)+40]
			bool flag8 = num12 != 0;
			obj19 = obj18;
			obj21 = obj20;
			if (flag8)
			{
				goto IL_06a5;
			}
			object obj35 = enumerator + 16;
			// not recovered: Method not found @3AE3D60
			object obj36 = enumerator + 16;
			// not recovered: Method not found @3AE3E70
			// not recovered: Method not found @1833988
			ulong num13 = Convert.ToUInt64(value2);
			bool flag9 = num6 == num13;
			// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
			enumerable2 = (IEnumerable<TEnum>)0;
			num8 = unchecked((nint)null);
			enumerator = (IEnumerator)num13;
			if (!flag9)
			{
				// not recovered: Method not found @3AE3D60
				nint num14 = 0;
				// not recovered: Method not found @1833988
				nint num15 = 0;
				obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 72));
				// not recovered: Method not found @1834654
				// not recovered: Unmanaged memory load: [v24 @ X29_v1-48]
				enumerable2 = (IEnumerable<TEnum>)0;
				// not recovered: Indirect call: v1011 @ X0_v85 (should have been resolved before IL gen)
				object obj37 = enumerator & 1;
				bool flag10 = obj37 == null;
				obj18 = obj6;
				num8 = intPtr2;
				if (!flag10)
				{
					// not recovered: Method not found @3AE3D60
					bool flag11 = enumerable == null;
					obj19 = obj6;
					obj21 = obj20;
					// not recovered: Unmanaged memory load: [v72 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
					enumerable2 = (IEnumerable<TEnum>)0;
					num8 = num3;
					if (flag11)
					{
						goto IL_07a4;
					}
					nint num16 = 0;
					// not recovered: Unmanaged memory load: [v1015 @ X8_v76 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>)+50]
					object obj38 = 0;
					// not recovered: Unmanaged memory load: [v1015 @ X8_v76 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Utility.EnumUtility`1::GetEnumerator>)+50]
					object obj39 = (nint)0 + (nint)301;
					object obj40 = obj39 & 1;
					bool flag12 = obj40 == null;
					object obj41 = !flag12;
					if (obj41 == null)
					{
						// not recovered: Method not found @186D308
						obj38 = obj42;
					}
					nint num17 = (nint)enumerable;
					// not recovered: Unmanaged memory load: [v1027 @ X8_v79 (Il2CppClass<System.Collections.Generic.IEnumerable`1<TEnum>>)+126]
					object obj43 = 0;
					// not recovered: Unmanaged memory load: [v1027 @ X8_v79 (Il2CppClass<System.Collections.Generic.IEnumerable`1<TEnum>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_060b;
					}
					// not recovered: Unmanaged memory load: [v1027 @ X8_v79 (Il2CppClass<System.Collections.Generic.IEnumerable`1<TEnum>>)+90]
					object obj44 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1068 @ X10_v26-8]
						if (0 == (nint)obj38)
						{
							break;
						}
						obj43--;
						obj14 = obj44 + 16;
						bool flag13 = (nint)obj43 != 1;
						obj44 = obj14;
						if (flag13)
						{
							continue;
						}
						goto IL_060b;
					}
					object obj45 = obj44 + 2;
					object obj46 = num17 + obj45;
					object obj47 = obj46 + 304;
					obj14 = obj44;
					goto IL_0d50;
				}
			}
			goto IL_0c97;
		}
		goto IL_08f0;
		IL_0b92:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		IEnumerable<TEnum> result = default;
		return result;
		IL_0650:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v446 @ X8_v61+28]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num18 == 0)
		{
			NullReferenceException ex3 = new NullReferenceException();
			enumerator = (IEnumerator)ex3;
			goto IL_06a5;
		}
		goto IL_0b92;
		IL_08f0:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
		object obj50 = 0;
		num8 = (nint)obj49;
		// not recovered: Method not found @1833984
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-30]
		object obj51 = 0;
		object obj52 = default;
		obj51 = obj52;
		if (obj52 == null)
		{
			goto IL_0de9;
		}
		object obj53 = obj52;
		// not recovered: Unmanaged memory load: [v775 @ X8_v38+126]
		object obj54 = 0;
		// not recovered: Unmanaged memory load: [v775 @ X8_v38+126]
		if ((nint)0 == 0)
		{
			goto IL_09eb;
		}
		// not recovered: Unmanaged memory load: [v775 @ X8_v38+90]
		object obj55 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v912 @ X10_v10-8]
			if (0 == (nint)obj49)
			{
				break;
			}
			obj54--;
			obj55 += 16;
			if ((nint)obj54 != 1)
			{
				continue;
			}
			goto IL_09eb;
		}
		object obj56 = obj53 + obj55;
		object obj57 = obj56 + 304;
		goto IL_0e4d;
		IL_0d92:
		object obj58 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 56));
		// not recovered: Method not found @15D4910
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj59 = 0;
		// not recovered: Unmanaged memory load: [v687 @ X8_v23+28]
		nint num19 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num19 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_0b92;
		IL_07a4:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj60 = 0;
		// not recovered: Unmanaged memory load: [v892 @ X8_v49+28]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num20 == 0)
		{
			ex2 = new NullReferenceException();
			goto IL_07f1;
		}
		goto IL_0b92;
		IL_0b08:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj61 = 0;
		// not recovered: Unmanaged memory load: [v937 @ X8_v31+28]
		nint num21 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag14 = num21 != 0;
		obj19 = obj18;
		obj21 = obj20;
		if (flag14)
		{
			goto IL_0b92;
		}
		// not recovered: Method not found @186C100
		obj19 = obj18;
		obj21 = obj20;
		NullReferenceException ex5 = default;
		NullReferenceException ex4 = ex5;
		goto IL_0d92;
		IL_06fa:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj62 = 0;
		// not recovered: Unmanaged memory load: [v683 @ X8_v55+28]
		nint num22 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num22 == 0)
		{
			NullReferenceException ex6 = new NullReferenceException();
			enumerator = (IEnumerator)ex6;
			goto IL_074f;
		}
		goto IL_0b92;
		IL_074f:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj63 = 0;
		// not recovered: Unmanaged memory load: [v744 @ X8_v52+28]
		nint num23 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num23 == 0)
		{
			NullReferenceException ex7 = new NullReferenceException();
			enumerator = (IEnumerator)ex7;
			goto IL_07a4;
		}
		goto IL_0b92;
		IL_06a5:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj64 = 0;
		// not recovered: Unmanaged memory load: [v544 @ X8_v58+28]
		nint num24 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num24 == 0)
		{
			InvalidCastException ex8 = new InvalidCastException();
			enumerator = (IEnumerator)ex8;
			goto IL_06fa;
		}
		goto IL_0b92;
		IL_07f1:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
		object obj65 = 0;
		// not recovered: Unmanaged memory load: [v209 @ X8_v43+28]
		nint num25 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag15 = num25 != 0;
		enumerator = (IEnumerator)ex2;
		if (!flag15)
		{
			NullReferenceException ex9 = new NullReferenceException();
			if (num8 == 2)
			{
				// not recovered: Method not found @3AE3D70
				_ = 1;
				// not recovered: Method not found @3AE3D80
				obj18 = obj19;
				obj20 = obj21;
			}
			else
			{
				bool flag16 = num8 != 1;
				ex4 = ex9;
				if (flag16)
				{
					goto IL_0d92;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj18 = obj19;
				obj20 = obj21;
			}
			goto IL_08f0;
		}
		goto IL_0b92;
		IL_0de9:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-28]
		enumerator = (IEnumerator)0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-28]
		bool flag17 = (nint)0 == 0;
		object obj66 = !flag17;
		if (obj66 == null)
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-20]
			bool flag18 = (nint)0 == 0;
			object obj67 = !flag18;
			if (obj67 != null)
			{
				goto IL_0b08;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
			object obj68 = 0;
			// not recovered: Unmanaged memory load: [v923 @ X8_v36+28]
			nint num26 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			bool flag19 = num26 != 0;
			obj19 = obj18;
			obj21 = obj20;
			if (!flag19)
			{
				return enumerable;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-58]
			object obj69 = 0;
			// not recovered: Unmanaged memory load: [v863 @ X8_v33+28]
			nint num27 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			bool flag20 = num27 != 0;
			obj19 = obj18;
			obj21 = obj20;
			if (!flag20)
			{
				OutOfMemoryException ex10 = new OutOfMemoryException();
				enumerator = (IEnumerator)ex10;
				goto IL_0b08;
			}
		}
		goto IL_0b92;
		IL_0e4d:
		// not recovered: Unmanaged memory load: [v945 @ X0_v39+8]
		num8 = 0;
		// not recovered: Indirect call: [v945 @ X0_v39] (should have been resolved before IL gen)
		goto IL_0de9;
		IL_09eb:
		// not recovered: Method not found @186D9C8
		enumerable2 = null;
		goto IL_0e4d;
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x27188DC", Offset = "0x27148DC", Length = "0x160")]
	public unsafe static TEnum GetLowest()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		bool flag = (nint)0 == 0;
		object obj3 = !flag;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		ArgumentNullException ex2 = (ArgumentNullException)0;
		if (obj3 == null)
		{
			ex2 = new ArgumentNullException();
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			ex = (ArgumentNullException)0;
		}
		nint num = (nint)ex2;
		// not recovered: Unmanaged memory load: [v61 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		int hResult = ((Exception)ex)._HResult;
		// not recovered: Unmanaged memory load: [v74 @ X0_v5 (System.Int32)+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X9_v4+8]
		Func<System.__Canon, System.__Canon, bool> func = (Func<System.__Canon, System.__Canon, bool>)0;
		// not recovered: Unmanaged memory load: [v78 @ X9_v4+8]
		bool flag2 = (nint)0 == 0;
		object obj9 = !flag2;
		if (obj9 == null)
		{
			// not recovered: Unmanaged memory load: [3CE7F90]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v111 @ X8_v12+68]
			Func<System.__Canon, System.__Canon, bool> func2 = new Func<System.__Canon, System.__Canon, bool>(obj8, (IntPtr)0);
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v125 @ X8_v13+60]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v126 @ X8_v14+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v128 @ X8_v16+60]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v129 @ X8_v17+98]
			object obj17 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			ex = (ArgumentNullException)0;
			func = func2;
		}
		System.Runtime.Serialization.SafeSerializationManager safeSerializationManager = ((Exception)ex)._safeSerializationManager;
		object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Indirect call: v100.m_serializedStates (System.Collections.Generic.IList`1<System.Object>) (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
		TEnum result = default;
		if (num2 == 0)
		{
			return result;
		}
		// not recovered: Method not found @3AE3E30
		TEnum result2 = default;
		return result2;
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x2718A3C", Offset = "0x2714A3C", Length = "0x160")]
	public unsafe static TEnum GetHighest()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		bool flag = (nint)0 == 0;
		object obj3 = !flag;
		// not recovered: Unmanaged memory load: [v24 @ X1+38]
		ArgumentNullException ex2 = (ArgumentNullException)0;
		if (obj3 == null)
		{
			ex2 = new ArgumentNullException();
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			ex = (ArgumentNullException)0;
		}
		nint num = (nint)ex2;
		// not recovered: Unmanaged memory load: [v61 @ X9_v1 (Il2CppClass<System.ArgumentNullException>)+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		int hResult = ((Exception)ex)._HResult;
		// not recovered: Unmanaged memory load: [v74 @ X0_v5 (System.Int32)+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X9_v4+10]
		Func<System.__Canon, System.__Canon, bool> func = (Func<System.__Canon, System.__Canon, bool>)0;
		// not recovered: Unmanaged memory load: [v78 @ X9_v4+10]
		bool flag2 = (nint)0 == 0;
		object obj9 = !flag2;
		if (obj9 == null)
		{
			// not recovered: Unmanaged memory load: [3CE7F90]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v111 @ X8_v12+78]
			Func<System.__Canon, System.__Canon, bool> func2 = new Func<System.__Canon, System.__Canon, bool>(obj8, (IntPtr)0);
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v125 @ X8_v13+60]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v126 @ X8_v14+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v128 @ X8_v16+60]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v129 @ X8_v17+98]
			object obj17 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v24 @ X1+38]
			ex = (ArgumentNullException)0;
			func = func2;
		}
		System.Runtime.Serialization.SafeSerializationManager safeSerializationManager = ((Exception)ex)._safeSerializationManager;
		object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Indirect call: v100.m_serializedStates (System.Collections.Generic.IList`1<System.Object>) (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
		TEnum result = default;
		if (num2 == 0)
		{
			return result;
		}
		// not recovered: Method not found @3AE3E30
		TEnum result2 = default;
		return result2;
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x2718B9C", Offset = "0x2714B9C", Length = "0x3AC")]
	private unsafe static TEnum GetExtreme(Func<object, object, bool> comparison)
	{
		// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
		bool flag = (nint)0 == 0;
		object obj = !flag;
		// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
		ArgumentNullException ex2 = (ArgumentNullException)0;
		if (obj == null)
		{
			ex2 = new ArgumentNullException();
			// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
			ex = (ArgumentNullException)0;
		}
		nint num = (nint)ex2;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)((Exception)ex)._helpURL);
		// not recovered: Unmanaged memory load: [3CE1750]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v80 @ X8_v8+DC]
		object obj4 = 0;
		Array values = Enum.GetValues(typeFromHandle);
		bool flag2 = values == null;
		Type type2 = default;
		Type type = type2;
		IEnumerator enumerator = null;
		Type type3 = typeFromHandle;
		object obj5 = null;
		if (flag2)
		{
			goto IL_06e0;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj7 = 0;
		IEnumerator enumerator2 = values.GetEnumerator();
		type = type2;
		Type type4 = null;
		obj5 = null;
		object obj8 = default;
		obj4 = (object)(&obj8);
		bool flag4 = default;
		Type type5 = default;
		object obj13 = default;
		object obj14 = default;
		OutOfMemoryException ex6 = default;
		object obj18 = default;
		object obj16;
		object obj15;
		while (true)
		{
			if (enumerator2 != null)
			{
				nint num2 = (nint)enumerator2;
				// not recovered: Unmanaged memory load: [v373 @ X8_v35 (Il2CppClass<System.Collections.IEnumerator>)+126]
				obj4 = 0;
				// not recovered: Unmanaged memory load: [v373 @ X8_v35 (Il2CppClass<System.Collections.IEnumerator>)+126]
				if ((nint)0 == 0)
				{
					goto IL_01ca;
				}
				// not recovered: Unmanaged memory load: [v373 @ X8_v35 (Il2CppClass<System.Collections.IEnumerator>)+90]
				nint num3 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v465 @ X10_v28 (Il2CppClass<System.ArgumentNullException>)-8]
					object obj9 = 0 - obj6;
					// not recovered: Unmanaged memory load: [v465 @ X10_v28 (Il2CppClass<System.ArgumentNullException>)-8]
					if (0 == (nint)obj6)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v373 @ X8_v35 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj4 = -1;
					obj9 = obj4 - 1;
					bool flag5 = obj9 == null;
					num = num3 + 16;
					flag4 = (nint)obj4 != 1;
					flag3 = flag4;
					num3 = num;
					if (flag4)
					{
						continue;
					}
					goto IL_01ca;
				}
				obj4 = num3;
				object obj10 = num2 + num3;
				object obj11 = obj10 + 304;
				flag4 = flag3;
				num = num3;
				goto IL_0845;
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_069e;
			IL_030b:
			// not recovered: Method not found @186D9C8
			type = (Type)1;
			goto IL_08cb;
			IL_08cb:
			// not recovered: Unmanaged memory load: [v690 @ X0_v60+8]
			obj5 = 0;
			// not recovered: Indirect call: [v690 @ X0_v60] (should have been resolved before IL gen)
			bool flag6 = (object)type4 == null;
			type4 = type5;
			if (flag6)
			{
				continue;
			}
			if (comparison != null)
			{
				// not recovered: Indirect call: [comparison @ X0 (System.Func`3<System.Object, System.Object, System.Boolean>)+18] (should have been resolved before IL gen)
				object obj12 = obj13 & 1;
				bool flag7 = obj12 == null;
				type = type5;
				obj5 = type5;
				if (!flag7)
				{
					type = type5;
					type4 = type5;
					obj5 = type5;
				}
				continue;
			}
			goto IL_06ac;
			IL_069e:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_06ac;
			IL_06ac:
			NullReferenceException ex5 = new NullReferenceException();
			obj14 = 0;
			ex6 = null;
			obj15 = (object)(&obj8);
			obj16 = (object)(&enumerator);
			type3 = type4;
			goto IL_06e0;
			IL_01ca:
			// not recovered: Method not found @186D9C8
			type = null;
			goto IL_0845;
			IL_0845:
			// not recovered: Unmanaged memory load: [v494 @ X0_v57+8]
			obj5 = 0;
			// not recovered: Indirect call: [v494 @ X0_v57] (should have been resolved before IL gen)
			object obj17 = obj18 & 1;
			if (obj17 == null)
			{
				break;
			}
			if (enumerator2 == null)
			{
				goto IL_069e;
			}
			nint num4 = (nint)enumerator2;
			// not recovered: Unmanaged memory load: [v512 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [v512 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((nint)0 == 0)
			{
				goto IL_030b;
			}
			// not recovered: Unmanaged memory load: [v512 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+90]
			nint num5 = (nint)0 + (nint)8;
			bool flag8 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v594 @ X10_v23 (Il2CppClass<System.ArgumentNullException>)-8]
				object obj9 = 0 - obj6;
				// not recovered: Unmanaged memory load: [v594 @ X10_v23 (Il2CppClass<System.ArgumentNullException>)-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v512 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
				obj4 = -1;
				obj9 = obj4 - 1;
				bool flag5 = obj9 == null;
				num = num5 + 16;
				flag4 = (nint)obj4 != 1;
				flag8 = flag4;
				num5 = num;
				if (flag4)
				{
					continue;
				}
				goto IL_030b;
			}
			obj4 = num5 + 1;
			object obj19 = num4 + obj4;
			object obj20 = obj19 + 304;
			flag4 = flag8;
			num = num5;
			goto IL_08cb;
		}
		obj14 = 0;
		ex6 = null;
		obj15 = (object)(&obj8);
		obj16 = (object)(&enumerator);
		object obj21 = 5;
		type3 = type4;
		goto IL_09b5;
		IL_06ee:
		OutOfMemoryException ex7 = new OutOfMemoryException();
		goto IL_06fc;
		IL_068b:
		TEnum result = default;
		return result;
		IL_06fc:
		// not recovered: Method not found @186C100
		goto IL_070b;
		IL_06e0:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_06ee;
		IL_09b5:
		obj5 = obj7;
		// not recovered: Method not found @1833984
		object obj22 = default;
		obj15 = obj22;
		if (obj22 == null)
		{
			goto IL_0927;
		}
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v605 @ X8_v19+126]
		obj4 = 0;
		// not recovered: Unmanaged memory load: [v605 @ X8_v19+126]
		if ((nint)0 == 0)
		{
			goto IL_04b8;
		}
		// not recovered: Unmanaged memory load: [v605 @ X8_v19+90]
		nint num6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v733 @ X10_v8 (Il2CppClass<System.ArgumentNullException>)-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v605 @ X8_v19+126]
			obj4 = -1;
			num = num6 + 16;
			bool flag9 = (nint)obj4 != 1;
			num6 = num;
			if (flag9)
			{
				continue;
			}
			goto IL_04b8;
		}
		obj4 = num6;
		object obj24 = obj23 + num6;
		object obj25 = obj24 + 304;
		num = num6;
		goto IL_0973;
		IL_0973:
		// not recovered: Unmanaged memory load: [v751 @ X0_v23+8]
		obj5 = 0;
		// not recovered: Indirect call: [v751 @ X0_v23] (should have been resolved before IL gen)
		goto IL_0927;
		IL_04b8:
		// not recovered: Method not found @186D9C8
		type = null;
		goto IL_0973;
		IL_070b:
		InvalidCastException ex9 = new InvalidCastException();
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			if ((nint)obj5 != 1)
			{
				// not recovered: Method not found @15D4910
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				TEnum result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj26 = default;
			ex6 = (OutOfMemoryException)obj26;
		}
		obj21 = 0;
		goto IL_09b5;
		IL_0927:
		bool flag10 = ex6 == null;
		object obj27 = !flag10;
		if (obj27 != null)
		{
			goto IL_06ee;
		}
		bool flag11 = obj14 == null;
		object obj28 = !flag11;
		ex7 = ex6;
		if (obj28 == null)
		{
			if ((nint)obj21 != 5)
			{
				bool flag12 = obj21 == null;
				object obj29 = !flag12;
				result = (TEnum)ex6;
				if (obj29 != null)
				{
					goto IL_068b;
				}
			}
			if ((object)type3 != null)
			{
				// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
				object obj30 = 0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v15+30]
				Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				object obj31 = Enum.ToObject(typeFromHandle2, type3);
				bool flag13 = obj31 == null;
				type = null;
				obj5 = type3;
				if (flag13)
				{
					goto IL_06e0;
				}
				// not recovered: Unmanaged memory load: [v20 @ X2 (System.Type)+38]
				object obj32 = 0;
				obj5 = obj32;
				nint num7 = (nint)obj31;
				// not recovered: Unmanaged memory load: [v363 @ X1_v14 (System.Object)+40]
				obj4 = 0;
				// not recovered: Unmanaged memory load: [v769 @ X8_v17 (Il2CppClass<System.Object>)+40]
				nint num8 = 0;
				// not recovered: Unmanaged memory load: [v363 @ X1_v14 (System.Object)+40]
				bool flag14 = num8 != 0;
				type = null;
				if (flag14)
				{
					goto IL_070b;
				}
				object obj33 = obj31 + 16;
				// not recovered: Method not found @3AE3D60
			}
			else
			{
				// not recovered: Method not found @3AE3E90
			}
			goto IL_068b;
		}
		goto IL_06fc;
	}
}
