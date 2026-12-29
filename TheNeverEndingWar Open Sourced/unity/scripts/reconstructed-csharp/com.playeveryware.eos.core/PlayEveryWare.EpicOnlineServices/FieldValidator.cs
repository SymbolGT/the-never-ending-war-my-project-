using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200001F")]
public class FieldValidator
{
	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1BD5A0C", Offset = "0x1BD1A0C", Length = "0x4F0")]
	public unsafe static List<FieldValidatorFailure> GetFailingValidatorAttributeOnObject(FieldInfo fieldInfo, object singularValue)
	{
		// not recovered: Unmanaged memory load: [3CE1008]
		object obj = 0;
		List<FieldValidatorFailure> list = new List<FieldValidatorFailure>();
		// not recovered: Unmanaged memory load: [3CE1040]
		object obj2 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
		Attribute customAttribute = fieldInfo.GetCustomAttribute(typeFromHandle);
		FieldValidatorAttribute fieldValidatorAttribute2;
		Type type;
		FieldValidatorAttribute fieldValidatorAttribute;
		if (customAttribute != null)
		{
			List<FieldValidatorFailure> failingValidatorAttributeOnClass = GetFailingValidatorAttributeOnClass(singularValue);
			bool flag = list == null;
			fieldValidatorAttribute = null;
			type = typeFromHandle;
			if (!flag)
			{
				list.AddRange(failingValidatorAttributeOnClass);
				goto IL_09c4;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE1048]
			object obj3 = 0;
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj3);
			IEnumerable<Attribute> customAttributes = fieldInfo.GetCustomAttributes(typeFromHandle2);
			bool flag2 = customAttributes == null;
			fieldValidatorAttribute = null;
			type = typeFromHandle2;
			if (!flag2)
			{
				nint num = (nint)customAttributes;
				// not recovered: Unmanaged memory load: [3CE1020]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v211 @ X8_v23 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.Attribute>>)+126]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v211 @ X8_v23 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.Attribute>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_01a1;
				}
				// not recovered: Unmanaged memory load: [v211 @ X8_v23 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.Attribute>>)+90]
				object obj6 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v437 @ X10_v45-8]
					if (0 == (nint)obj4)
					{
						break;
					}
					obj5--;
					obj6 += 16;
					if ((nint)obj5 != 1)
					{
						continue;
					}
					goto IL_01a1;
				}
				object obj7 = num + obj6;
				object obj8 = obj7 + 304;
				fieldValidatorAttribute2 = null;
				goto IL_0a3c;
			}
		}
		goto IL_07f9;
		IL_0897:
		object obj10 = default;
		object obj9 = obj10;
		if (obj10 == null)
		{
			goto IL_0bcf;
		}
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v687 @ X8_v14+126]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v687 @ X8_v14+126]
		if ((nint)0 == 0)
		{
			goto IL_0960;
		}
		// not recovered: Unmanaged memory load: [v687 @ X8_v14+90]
		object obj14 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v883 @ X10_v11-8]
			if (0 == (nint)obj12)
			{
				break;
			}
			obj13--;
			obj14 += 16;
			if ((nint)obj13 != 1)
			{
				continue;
			}
			goto IL_0960;
		}
		object obj15 = obj11 + obj14;
		object obj16 = obj15 + 304;
		goto IL_0c1b;
		IL_0bac:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		List<FieldValidatorFailure> result = default;
		return result;
		IL_0bcf:
		OutOfMemoryException ex = default;
		bool flag3 = ex == null;
		object obj17 = !flag3;
		object obj18 = default;
		if (obj17 == null)
		{
			bool flag4 = obj18 == null;
			object obj19 = !flag4;
			OutOfMemoryException ex2 = ex;
			if (obj19 == null)
			{
				goto IL_09c4;
			}
		}
		else
		{
			OutOfMemoryException ex2 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		goto IL_0bac;
		IL_0c1b:
		// not recovered: Unmanaged memory load: [v952 @ X0_v24+8]
		type = (Type)0;
		// not recovered: Indirect call: [v952 @ X0_v24] (should have been resolved before IL gen)
		goto IL_0bcf;
		IL_0960:
		// not recovered: Method not found @186D9C8
		fieldValidatorAttribute = null;
		goto IL_0c1b;
		IL_077a:
		FieldValidatorFailure fieldValidatorFailure;
		FieldInfo fieldInfo2 = (FieldInfo)fieldValidatorFailure;
		throw new NullReferenceException();
		IL_01a1:
		// not recovered: Method not found @186D9C8
		fieldValidatorAttribute2 = null;
		goto IL_0a3c;
		IL_0a3c:
		// not recovered: Unmanaged memory load: [v477 @ X0_v42+8]
		fieldValidatorFailure = (FieldValidatorFailure)0;
		// not recovered: Indirect call: [v477 @ X0_v42] (should have been resolved before IL gen)
		object obj20 = default;
		if (obj20 == null)
		{
			goto IL_077a;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [3CE1028]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [3CE1018]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [3CE1038]
		object obj24 = 0;
		FieldValidatorFailure fieldValidatorFailure3 = default;
		FieldValidatorFailure fieldValidatorFailure2 = fieldValidatorFailure3;
		string text2 = default;
		string text = text2;
		fieldValidatorAttribute = fieldValidatorAttribute2;
		object obj25 = obj20;
		FieldValidatorAttribute fieldValidatorAttribute3 = default;
		object obj35 = default;
		string text3 = default;
		FieldValidatorFailure fieldValidatorFailure5 = default;
		object obj48 = default;
		object obj49 = default;
		while (true)
		{
			object obj26 = obj25;
			// not recovered: Unmanaged memory load: [v621 @ X8_v34+126]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v621 @ X8_v34+126]
			if ((nint)0 == 0)
			{
				goto IL_0296;
			}
			// not recovered: Unmanaged memory load: [v621 @ X8_v34+90]
			object obj28 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v828 @ X10_v40-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj27--;
				obj28 += 16;
				if ((nint)obj27 != 1)
				{
					continue;
				}
				goto IL_0296;
			}
			object obj29 = obj26 + obj28;
			object obj30 = obj29 + 304;
			goto IL_0a98;
			IL_07a9:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_07b7;
			IL_03a3:
			// not recovered: Method not found @186D9C8
			fieldValidatorAttribute2 = null;
			goto IL_0b28;
			IL_0b28:
			// not recovered: Unmanaged memory load: [v1025 @ X0_v62+8]
			fieldInfo2 = (FieldInfo)0;
			// not recovered: Indirect call: [v1025 @ X0_v62] (should have been resolved before IL gen)
			bool flag5 = fieldValidatorAttribute3 == null;
			fieldValidatorFailure3 = fieldValidatorFailure2;
			text2 = text;
			if (!flag5)
			{
				fieldInfo2 = (FieldInfo)obj23;
				nint num2 = (nint)fieldValidatorAttribute3;
				// not recovered: Unmanaged memory load: [v680 @ X8_v40 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FieldValidatorAttribute>)+128]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v939 @ X1_v16 (System.Reflection.FieldInfo)+128]
				bool flag6 = num3 < 0;
				object obj31 = !flag6;
				object obj32 = ~obj31;
				fieldValidatorFailure3 = fieldValidatorFailure2;
				text2 = text;
				if (obj32 == null)
				{
					// not recovered: Unmanaged memory load: [v680 @ X8_v40 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FieldValidatorAttribute>)+A8]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v939 @ X1_v16 (System.Reflection.FieldInfo)+128]
					object obj33 = num4 + 0;
					// not recovered: Unmanaged memory load: [v1029 @ X9_v27-8]
					bool flag7 = 0 != (nint)fieldInfo2;
					fieldValidatorFailure3 = fieldValidatorFailure2;
					text2 = text;
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [v680 @ X8_v40 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FieldValidatorAttribute>)+1A8]
						text2 = (string)0;
						// not recovered: Indirect call: [v680 @ X8_v40 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FieldValidatorAttribute>)+1A0] (should have been resolved before IL gen)
						object obj34 = obj35 & 1;
						bool flag8 = obj34 == null;
						object obj36 = !flag8;
						fieldValidatorAttribute2 = (FieldValidatorAttribute)(&text3);
						fieldValidatorFailure = (FieldValidatorFailure)singularValue;
						if (obj36 != null)
						{
							goto IL_0732;
						}
						FieldValidatorFailure fieldValidatorFailure4 = new FieldValidatorFailure(fieldInfo, fieldValidatorAttribute3, text3);
						bool flag9 = list == null;
						fieldValidatorFailure3 = fieldValidatorFailure2;
						text2 = text3;
						fieldValidatorAttribute2 = fieldValidatorAttribute3;
						fieldInfo2 = fieldInfo;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+10]
							object obj37 = 0;
							object obj38 = obj24;
							// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+1C]
							object obj39 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+10]
							bool flag10 = (nint)0 == 0;
							fieldValidatorFailure3 = fieldValidatorFailure2;
							text2 = text3;
							fieldValidatorAttribute2 = fieldValidatorAttribute3;
							fieldInfo2 = fieldInfo;
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v783 @ X8_v42+18]
								bool flag11 = num5 < 0;
								object obj40 = !flag11;
								if (obj40 == null)
								{
									// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
									object obj41 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v783 @ X8_v42+18]
									bool flag12 = num6 < 0;
									object obj42 = !flag12;
									fieldValidatorFailure3 = fieldValidatorFailure2;
									text2 = text3;
									fieldValidatorAttribute2 = fieldValidatorAttribute3;
									type = (Type)(object)fieldInfo;
									if (obj42 != null)
									{
										goto IL_07cd;
									}
									// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
									object obj43 = (nint)0 * (nint)24;
									// not recovered: Unmanaged memory load: [v57 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+10]
									object obj44 = 0 + obj43;
									_ = 0;
									object obj45 = obj44 + 32;
									// not recovered: Method not found @1833880
									fieldValidatorFailure2 = fieldValidatorFailure4;
									text2 = text3;
									fieldValidatorAttribute2 = fieldValidatorAttribute3;
									fieldValidatorFailure = (FieldValidatorFailure)0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v774 @ X9_v31+38]
									object obj46 = 0;
									// not recovered: Unmanaged memory load: [v1053 @ X9_v32+58]
									fieldValidatorAttribute2 = (FieldValidatorAttribute)0;
									list.AddWithResize((FieldValidatorFailure)(&fieldValidatorFailure5));
									fieldValidatorFailure5 = fieldValidatorFailure4;
									fieldValidatorFailure2 = fieldValidatorFailure4;
									text2 = text3;
									fieldValidatorFailure = (FieldValidatorFailure)(&fieldValidatorFailure5);
								}
								goto IL_0732;
							}
						}
						goto IL_079b;
					}
				}
				InvalidCastException ex6 = new InvalidCastException();
				goto IL_079b;
			}
			goto IL_07b7;
			IL_0296:
			// not recovered: Method not found @186D9C8
			fieldValidatorAttribute = null;
			goto IL_0a98;
			IL_0a98:
			// not recovered: Unmanaged memory load: [v899 @ X0_v59+8]
			type = (Type)0;
			// not recovered: Indirect call: [v899 @ X0_v59] (should have been resolved before IL gen)
			object obj47 = obj48 & 1;
			bool flag13 = obj47 == null;
			obj10 = (object)(&obj49);
			ex = null;
			obj18 = 0;
			fieldValidatorFailure3 = fieldValidatorFailure2;
			text2 = text;
			if (flag13)
			{
				break;
			}
			bool flag14 = obj20 == null;
			fieldValidatorFailure3 = fieldValidatorFailure2;
			text2 = text;
			fieldValidatorAttribute2 = fieldValidatorAttribute;
			// not recovered: Unmanaged memory load: [v899 @ X0_v59+8]
			fieldInfo2 = (FieldInfo)0;
			if (flag14)
			{
				goto IL_07a9;
			}
			object obj50 = obj20;
			// not recovered: Unmanaged memory load: [v967 @ X8_v37+126]
			object obj51 = 0;
			// not recovered: Unmanaged memory load: [v967 @ X8_v37+126]
			if ((nint)0 == 0)
			{
				goto IL_03a3;
			}
			// not recovered: Unmanaged memory load: [v967 @ X8_v37+90]
			object obj52 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1010 @ X10_v35-8]
				if (0 == (nint)obj22)
				{
					break;
				}
				obj51--;
				obj52 += 16;
				if ((nint)obj51 != 1)
				{
					continue;
				}
				goto IL_03a3;
			}
			object obj53 = obj50 + obj52;
			object obj54 = obj53 + 304;
			fieldValidatorAttribute2 = fieldValidatorAttribute;
			goto IL_0b28;
			IL_079b:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_07a9;
			IL_07cd:
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
			obj10 = (object)(&obj49);
			ex = null;
			obj18 = 0;
			fieldValidatorAttribute = fieldValidatorAttribute2;
			goto IL_07f9;
			IL_07b7:
			NullReferenceException ex9 = new NullReferenceException();
			type = (Type)(object)fieldInfo2;
			goto IL_07cd;
			IL_0732:
			bool flag15 = obj20 == null;
			object obj55 = !flag15;
			fieldValidatorFailure3 = fieldValidatorFailure2;
			text = text2;
			fieldValidatorAttribute = fieldValidatorAttribute2;
			obj25 = obj20;
			if (obj55 != null)
			{
				continue;
			}
			goto IL_077a;
		}
		goto IL_0897;
		IL_09c4:
		return list;
		IL_07f9:
		NullReferenceException ex10 = new NullReferenceException();
		if ((nint)type == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj18 = 1;
		}
		else
		{
			bool flag16 = (nint)type != 1;
			ex3 = ex10;
			if (flag16)
			{
				goto IL_0bac;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj56 = default;
			ex = (OutOfMemoryException)obj56;
		}
		goto IL_0897;
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1BD6020", Offset = "0x1BD2020", Length = "0x2E4")]
	public unsafe static List<FieldValidatorFailure> GetFailingValidatorAttributeOnField(FieldInfo fieldInfo, object fieldValue)
	{
		// not recovered: Unmanaged memory load: [3CE1008]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1010]
		object obj2 = 0;
		List<FieldValidatorFailure> list = new List<FieldValidatorFailure>();
		IEnumerable<System.__Canon> enumerable = (IEnumerable<System.__Canon>)obj2;
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj15;
		object obj16;
		if ((object)fieldInfo != null)
		{
			nint num = (nint)fieldInfo;
			// not recovered: Unmanaged memory load: [v65 @ X8_v6 (Il2CppClass<System.Reflection.FieldInfo>)+258]
			enumerable = (IEnumerable<System.__Canon>)0;
			// not recovered: Indirect call: [v65 @ X8_v6 (Il2CppClass<System.Reflection.FieldInfo>)+250] (should have been resolved before IL gen)
			object obj3 = default;
			if (obj3 != null)
			{
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [3CE1030]
				object obj5 = 0;
				// not recovered: Indirect call: [v147 @ X8_v7+3C0] (should have been resolved before IL gen)
				object obj7 = default;
				object obj6 = obj7 & 1;
				if (obj6 == null)
				{
					goto IL_03d5;
				}
				nint num2 = (nint)fieldInfo;
				// not recovered: Unmanaged memory load: [v134 @ X8_v10 (Il2CppClass<System.Reflection.FieldInfo>)+258]
				enumerable = (IEnumerable<System.__Canon>)0;
				// not recovered: Indirect call: [v134 @ X8_v10 (Il2CppClass<System.Reflection.FieldInfo>)+250] (should have been resolved before IL gen)
				object obj8 = default;
				if (obj8 != null)
				{
					object obj9 = obj8;
					// not recovered: Indirect call: [v212 @ X8_v11+440] (should have been resolved before IL gen)
					// not recovered: Unmanaged memory load: [3CE1068]
					object obj10 = 0;
					Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj10);
					Type type = default;
					bool flag = type == typeFromHandle;
					bool flag2 = !flag;
					nint num3 = unchecked((nint)null);
					if (flag2)
					{
						goto IL_03d5;
					}
					// not recovered: Unmanaged memory load: [3CE1060]
					object obj11 = 0;
					List<System.__Canon> list2 = new List<System.__Canon>(enumerable);
					if (fieldValue != null)
					{
						// not recovered: Unmanaged memory load: [3CE1050]
						object obj12 = 0;
						// not recovered: Method not found @1833984
						IEnumerable<System.__Canon> enumerable2 = default;
						bool flag3 = enumerable2 == null;
						object obj13 = !flag3;
						enumerable = enumerable2;
						if (obj13 == null)
						{
							throw new InvalidCastException();
						}
					}
					else
					{
						enumerable = null;
					}
					// not recovered: Unmanaged memory load: [3CE1058]
					object obj14 = 0;
					num3 = (nint)obj14;
					if (list2 != null)
					{
						List<System.__Canon>.Enumerator enumerator = list2.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							List<FieldValidatorFailure> failingValidatorAttributeOnObject = GetFailingValidatorAttributeOnObject(fieldInfo, null);
							bool flag4 = list == null;
							obj15 = 0;
							obj16 = 0;
							enumerable = (IEnumerable<System.__Canon>)failingValidatorAttributeOnObject;
							if (!flag4)
							{
								num3 = (nint)obj5;
								list.AddRange(failingValidatorAttributeOnObject);
								continue;
							}
							goto IL_02a3;
						}
						// not recovered: Method not found @277284C
						obj15 = 0;
						obj16 = 0;
						enumerable = null;
						object obj17 = (object)(&enumerator2);
						goto IL_041d;
					}
				}
			}
		}
		goto IL_0422;
		IL_03d5:
		List<FieldValidatorFailure> failingValidatorAttributeOnObject2 = GetFailingValidatorAttributeOnObject(fieldInfo, fieldValue);
		bool flag5 = list == null;
		enumerable = (IEnumerable<System.__Canon>)fieldValue;
		if (!flag5)
		{
			list.AddRange(failingValidatorAttributeOnObject2);
			goto IL_041d;
		}
		goto IL_0422;
		IL_0422:
		throw new NullReferenceException();
		IL_02a3:
		object obj20 = default;
		List<FieldValidatorFailure> result = default;
		while (true)
		{
			NullReferenceException ex = new NullReferenceException();
			object obj18;
			object obj19;
			OutOfMemoryException ex2;
			if ((nint)enumerable == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj15 = 1;
				obj18 = obj16;
			}
			else
			{
				bool flag6 = (nint)enumerable != 1;
				obj19 = (object)(&enumerator2);
				ex2 = (OutOfMemoryException)(object)ex;
				if (flag6)
				{
					goto IL_04dc;
				}
				// not recovered: Method not found @3AE3D70
				obj18 = obj20;
				// not recovered: Method not found @3AE3D80
				obj16 = obj20;
			}
			// not recovered: Method not found @277284C
			bool flag7 = obj18 == null;
			object obj21 = !flag7;
			obj19 = (object)(&enumerator2);
			enumerable = null;
			if (obj21 == null)
			{
				bool flag8 = obj15 == null;
				object obj22 = !flag8;
				enumerable = null;
				object obj17 = (object)(&enumerator2);
				obj19 = (object)(&enumerator2);
				if (obj22 != null)
				{
					// not recovered: Method not found @186C100
					continue;
				}
				break;
			}
			OutOfMemoryException ex3 = new OutOfMemoryException();
			ex2 = ex3;
			goto IL_04dc;
			IL_04dc:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return result;
		}
		goto IL_03d5;
		IL_041d:
		return list;
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1BD5EFC", Offset = "0x1BD1EFC", Length = "0x124")]
	public static List<FieldValidatorFailure> GetFailingValidatorAttributeOnClass(object target)
	{
		// not recovered: Unmanaged memory load: [3CE1008]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1010]
		object obj2 = 0;
		List<FieldValidatorFailure> list = new List<FieldValidatorFailure>();
		if (target != null)
		{
			// not recovered: Method not found @1833738
			Type type = default;
			if ((object)type != null)
			{
				FieldInfo[] fields = type.GetFields();
				if (fields != null)
				{
					object obj3 = fields.Length;
					if (fields.Length < 1)
					{
						goto IL_017c;
					}
					object obj4 = fields + 32;
					object obj5 = 0;
					object fieldValue = default;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
						object obj6 = !flag;
						if (obj6 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v69 @ X25_v5+v71 @ X23_v6*8]
						FieldInfo fieldInfo = (FieldInfo)0;
						// not recovered: Unmanaged memory load: [v69 @ X25_v5+v71 @ X23_v6*8]
						if ((nint)0 != 0)
						{
							nint num = (nint)fieldInfo;
							// not recovered: Indirect call: [v116 @ X8_v8 (Il2CppClass<System.Reflection.FieldInfo>)+2D0] (should have been resolved before IL gen)
							// not recovered: Unmanaged memory load: [v69 @ X25_v5+v71 @ X23_v6*8]
							List<FieldValidatorFailure> failingValidatorAttributeOnField = GetFailingValidatorAttributeOnField((FieldInfo)0, fieldValue);
							if (list != null)
							{
								list.AddRange(failingValidatorAttributeOnField);
								obj3 = fields.Length;
								obj5++;
								if ((nint)obj5 < fields.Length)
								{
									continue;
								}
								goto IL_017c;
							}
						}
						goto IL_0181;
					}
					goto IL_018f;
				}
			}
		}
		goto IL_0181;
		IL_018f:
		return (List<FieldValidatorFailure>)(object)new IndexOutOfRangeException();
		IL_0181:
		NullReferenceException ex = new NullReferenceException();
		goto IL_018f;
		IL_017c:
		return list;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1BD6304", Offset = "0x1BD2304", Length = "0xD0")]
	public unsafe static bool TryGetFailingValidatorAttributes(object target, out List<FieldValidatorFailure> failingValidatorAttributes)
	{
		// not recovered: Unmanaged memory load: [3CE1008]
		object obj = 0;
		List<FieldValidatorFailure> list = new List<FieldValidatorFailure>();
		ref List<FieldValidatorFailure> reference = ref *(List<FieldValidatorFailure>*)list;
		// not recovered: Method not found @1833880
		List<FieldValidatorFailure> failingValidatorAttributeOnClass = GetFailingValidatorAttributeOnClass(target);
		if (failingValidatorAttributes != null)
		{
			failingValidatorAttributes.AddRange(failingValidatorAttributeOnClass);
			List<FieldValidatorFailure> list2 = failingValidatorAttributes;
			if (failingValidatorAttributes != null)
			{
				// not recovered: Unmanaged memory load: [v73 @ X8_v6 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v73 @ X8_v6 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v73 @ X8_v6 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v73 @ X8_v6 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
				object obj2 = num ^ 0;
				// not recovered: Unmanaged memory load: [v73 @ X8_v6 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.FieldValidatorFailure>)+18]
				object obj3 = 0 & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				return (byte)((flag4 & obj4) ? 1 : 0) != 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1BD63D4", Offset = "0x1BD23D4", Length = "0x8")]
	public FieldValidator()
	{
	}
}
