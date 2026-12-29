using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000035")]
internal abstract class ListOfStringsToEnumConverter<TEnum> : JsonConverter where TEnum : struct
{
	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _targetType;

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x2A0D5AC", Offset = "0x2A095AC", Length = "0x18")]
	public override bool CanConvert(Type objectType)
	{
		nint num = 0;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.ListOfStringsToEnumConverter`1::CanConvert>)+8]
		object obj = (nint)0 + (nint)301;
		object obj2 = obj >> 2;
		return (byte)(obj2 & 1) != 0;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x2A0D5C4", Offset = "0x2A095C4", Length = "0x2FC")]
	public unsafe override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.ListOfStringsToEnumConverter`1::ReadJson>)+8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj6 = default;
		string text = (string)((ref *(byte*)(&obj6)) - (ref *(byte*)obj5));
		JToken jToken = JToken.Load(reader);
		JsonReader jsonReader;
		ArgumentNullException ex;
		Type type;
		string text3;
		if (jToken != null)
		{
			nint num2 = (nint)jToken;
			// not recovered: Unmanaged memory load: [v80 @ X8_v13 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+228]
			string text2 = (string)0;
			// not recovered: Indirect call: [v80 @ X8_v13 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
			object obj7 = default;
			if ((nint)obj7 <= 7)
			{
				if ((nint)obj7 != 2)
				{
					bool flag = (nint)obj7 != 6;
					jsonReader = (JsonReader)(object)jToken;
					if (flag)
					{
						goto IL_02f7;
					}
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v267 @ X8_v32 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.ListOfStringsToEnumConverter`1::ReadJson>)+10]
					object obj8 = 0;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v378 @ X1_v17+10]
					object obj10 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE7D50]
					object obj11 = 0;
					nint num4 = (nint)jToken;
					object obj12 = obj11;
					// not recovered: Unmanaged memory load: [v225 @ X9_v14 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+128]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v226 @ X8_v26+128]
					bool flag2 = num5 < 0;
					object obj13 = !flag2;
					if (obj13 == null)
					{
						JToken jToken2 = null;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v225 @ X9_v14 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+A8]
						nint num6 = 0;
						// not recovered: Unmanaged memory load: [v226 @ X8_v26+128]
						object obj14 = num6 + 0;
						// not recovered: Unmanaged memory load: [v273 @ X9_v18-8]
						if (0 == (nint)obj12)
						{
							JToken jToken2 = jToken;
						}
						else
						{
							JToken jToken2 = null;
						}
					}
					nint num7 = (nint)this;
					// not recovered: Unmanaged memory load: [v377 @ X9_v16 (Il2CppClass<PlayEveryWare.EpicOnlineServices.ListOfStringsToEnumConverter`1<TEnum>>)+1C8]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v378 @ X1_v17+8]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v378 @ X1_v17+10]
					object obj10 = 0;
				}
				object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
				// not recovered: Indirect call: v382 @ X8_v23 (should have been resolved before IL gen)
				type = (Type)(object)this;
			}
			else
			{
				if ((nint)obj7 == 8)
				{
					// not recovered: Unmanaged memory load: [3CE7378]
					object obj16 = 0;
					text3 = (string)obj16;
					System.__Canon _Canon = jToken.Value<System.__Canon>();
					ex = (ArgumentNullException)(object)_Canon;
					// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
					nint num8 = 0;
					// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
					if (num8 == 0)
					{
						return Enum.Parse(_targetType, (string)(object)_Canon);
					}
					goto IL_0413;
				}
				bool flag3 = (nint)obj7 != 10;
				jsonReader = (JsonReader)(object)jToken;
				if (flag3)
				{
					goto IL_02f7;
				}
				// not recovered: Method not found @3AE3E90
				// not recovered: Unmanaged memory load: [v57 @ X8_v5+F4]
				type = (Type)0;
			}
			nint num9 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
			nint num10 = 0;
			// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
			bool flag4 = num10 != 0;
			text3 = text;
			object obj17 = default;
			ex = (ArgumentNullException)obj17;
			if (!flag4)
			{
				return obj17;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
			nint num11 = 0;
			// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
			bool flag5 = num11 != 0;
			text3 = null;
			ex = (ArgumentNullException)(object)jToken;
			if (!flag5)
			{
				string text2 = null;
				jsonReader = reader;
				throw new NullReferenceException();
			}
		}
		goto IL_0413;
		IL_02f7:
		// not recovered: Method not found @16023F8
		nint num12 = (nint)jsonReader;
		// not recovered: Indirect call: [v294 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonReader>)+220] (should have been resolved before IL gen)
		// not recovered: Method not found @18338E0
		object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1833988
		// not recovered: Method not found @18338E0
		string format = default;
		object arg = default;
		string text4 = string.Format(format, arg);
		// not recovered: Method not found @18338E0
		string format2 = default;
		string text5 = string.Format(format2, _targetType);
		string text6 = text4 + text5;
		// not recovered: Method not found @18338E0
		JsonSerializationException ex2 = new JsonSerializationException(text6);
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
		bool flag6 = num13 != 0;
		type = null;
		text3 = text6;
		ex = (ArgumentNullException)(object)ex2;
		if (!flag6)
		{
			ex = new ArgumentNullException();
			type = null;
			IntPtr intPtr = default;
			text3 = (string)(nint)intPtr;
		}
		goto IL_0413;
		IL_0413:
		// not recovered: Method not found @3AE3E30
		object result = default;
		return result;
	}

	[Token(Token = "0x60000B9")]
	protected abstract TEnum FromStringArray(JArray array);

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x2A0D8C0", Offset = "0x2A098C0", Length = "0x394")]
	protected unsafe TEnum FromNumberValue(JToken token)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v27 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v59 @ X19_v2+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v5+F4]
		object obj5 = (nint)0 + (nint)15;
		object obj6 = obj5 & 0x1FFFFFFF0L;
		object obj8 = default;
		object obj7 = (ref *(byte*)(&obj8)) - (ref *(byte*)obj6);
		object obj9 = (ref *(byte*)(&obj8)) - (ref *(byte*)obj6);
		object obj10 = (ref *(byte*)(&obj8)) - (ref *(byte*)obj6);
		object obj11 = (ref *(byte*)(&obj8)) - (ref *(byte*)obj6);
		Type type = (Type)((ref *(byte*)(&obj8)) - (ref *(byte*)obj6));
		// not recovered: Method not found @3AE3E90
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj3);
		Type underlyingType = Enum.GetUnderlyingType(typeFromHandle);
		object obj12 = Convert.ChangeType(token, underlyingType);
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj13 = 0;
		object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		// not recovered: Unmanaged memory load: [v138 @ X8_v18+18]
		object obj15 = 0;
		// not recovered: Indirect call: [v143 @ X1_v5+10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj16 = 0;
		object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		// not recovered: Unmanaged memory load: [v147 @ X8_v20+20]
		object obj18 = 0;
		// not recovered: Indirect call: [v151 @ X1_v6+10] (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj19 = 0;
		// not recovered: Method not found @1833988
		object value = default;
		object obj20 = Convert.ChangeType(value, underlyingType);
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj21 = 0;
		// not recovered: Method not found @1833988
		object value2 = default;
		object obj22 = Convert.ChangeType(value2, underlyingType);
		Comparer<System.__Canon> comparer = Comparer<System.__Canon>.Default;
		bool flag = comparer == null;
		object obj23 = null;
		Type type2 = underlyingType;
		object obj27;
		object obj28;
		object obj29;
		InvalidCastException ex;
		if (!flag)
		{
			nint num = (nint)comparer;
			// not recovered: Unmanaged memory load: [v185 @ X8_v32 (Il2CppClass<System.Collections.Generic.Comparer`1<System.__Canon>>)+198]
			obj17 = 0;
			// not recovered: Indirect call: [v185 @ X8_v32 (Il2CppClass<System.Collections.Generic.Comparer`1<System.__Canon>>)+190] (should have been resolved before IL gen)
			object obj25 = default;
			object obj24 = obj25 & 0x80000000L;
			bool flag2 = obj24 == null;
			object obj26 = !flag2;
			if (obj26 != null)
			{
				goto IL_0256;
			}
			comparer = Comparer<System.__Canon>.Default;
			bool flag3 = comparer == null;
			obj23 = obj20;
			type2 = (Type)obj12;
			if (!flag3)
			{
				nint num2 = (nint)comparer;
				// not recovered: Unmanaged memory load: [v256 @ X8_v43 (Il2CppClass<System.Collections.Generic.Comparer`1<System.__Canon>>)+198]
				obj27 = 0;
				// not recovered: Indirect call: [v256 @ X8_v43 (Il2CppClass<System.Collections.Generic.Comparer`1<System.__Canon>>)+190] (should have been resolved before IL gen)
				if ((nint)comparer >= 1)
				{
					goto IL_0256;
				}
				bool flag4 = obj12 == null;
				obj28 = obj22;
				ex = (InvalidCastException)(object)comparer;
				obj29 = obj12;
				// not recovered: Unmanaged memory load: [v256 @ X8_v43 (Il2CppClass<System.Collections.Generic.Comparer`1<System.__Canon>>)+198]
				obj17 = 0;
				obj23 = obj22;
				type2 = (Type)obj12;
				if (!flag4)
				{
					goto IL_037d;
				}
			}
		}
		goto IL_0477;
		IL_0477:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-18]
		object obj30 = 0;
		// not recovered: Unmanaged memory load: [v257 @ X8_v30+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag5 = num3 != 0;
		ex = (InvalidCastException)(object)comparer;
		if (!flag5)
		{
			NullReferenceException ex2 = new NullReferenceException();
			ex = (InvalidCastException)(object)ex2;
			goto IL_04d4;
		}
		goto IL_0521;
		IL_0521:
		// not recovered: Method not found @3AE3E30
		TEnum result = default;
		return result;
		IL_04d4:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-18]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [v375 @ X8_v27+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num4 == 0)
		{
			ex = new InvalidCastException();
		}
		goto IL_0521;
		IL_037d:
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj32 = 0;
		// not recovered: Unmanaged memory load: [v442 @ X8_v34+8]
		type2 = (Type)0;
		nint num5 = (nint)obj29;
		// not recovered: Unmanaged memory load: [v443 @ X8_v35 (Il2CppClass<System.Object>)+40]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v325 @ X1_v14 (System.Type)+40]
		bool flag6 = num6 != 0;
		obj17 = obj27;
		obj23 = obj28;
		if (flag6)
		{
			goto IL_04d4;
		}
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-18]
		object obj33 = 0;
		object obj34 = obj29 + 16;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v341 @ X19_v11+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag7 = num7 != 0;
		obj17 = obj27;
		// not recovered: Unmanaged memory load: [v60 @ X8_v5+F4]
		obj23 = 0;
		type2 = type;
		TEnum val = default;
		ex = (InvalidCastException)val;
		if (!flag7)
		{
			return val;
		}
		goto IL_0521;
		IL_0256:
		// not recovered: Unmanaged memory load: [3CE83E8]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE83E0]
		object arg = 0;
		string message = string.Format((string)format, obj12, arg);
		Debug.LogWarning(message);
		// not recovered: Unmanaged memory load: [v30 @ X3+38]
		object obj35 = 0;
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj35);
		object obj36 = Enum.ToObject(typeFromHandle2, 0);
		bool flag8 = obj36 == null;
		obj17 = 0;
		obj23 = null;
		type2 = null;
		comparer = (Comparer<System.__Canon>)obj36;
		if (!flag8)
		{
			obj27 = 0;
			obj28 = null;
			ex = (InvalidCastException)obj36;
			obj29 = obj36;
			goto IL_037d;
		}
		goto IL_0477;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x2A0DC54", Offset = "0x2A09C54", Length = "0x48C")]
	protected unsafe TEnum FromStringArrayWithCustomMapping(JArray array, IDictionary<string, TEnum> customMappings)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4DB8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v170 @ X4_v1+38]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v4+8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+F4]
		object obj7 = (nint)0 + (nint)15;
		object obj8 = obj7 & 0x1FFFFFFF0L;
		object obj10 = default;
		object obj9 = (ref *(byte*)(&obj10)) - (ref *(byte*)obj8);
		System.__Canon _Canon = (System.__Canon)((ref *(byte*)(&obj10)) - (ref *(byte*)obj8));
		// not recovered: Method not found @3AE3E90
		List<System.__Canon> list = new List<System.__Canon>();
		System.__Canon _Canon2 = (System.__Canon)obj4;
		bool flag = array == null;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+F4]
		object obj11 = 0;
		IndexOutOfRangeException ex = (IndexOutOfRangeException)(object)list;
		if (flag)
		{
			goto IL_062a;
		}
		IEnumerator<JToken> enumerator = array.GetEnumerator();
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 56));
		_ = 0;
		_ = 0;
		bool flag2 = enumerator == null;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+F4]
		obj11 = 0;
		_Canon2 = null;
		if (flag2)
		{
			goto IL_04d9;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CE6BD8]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [3CD4DA8]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+F4]
		object obj16 = 0;
		IEnumerator<JToken> enumerator2 = enumerator;
		bool flag4 = default;
		IEnumerator<JToken> enumerator3 = default;
		while (true)
		{
			nint num = (nint)enumerator2;
			// not recovered: Unmanaged memory load: [v408 @ X8_v41 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Newtonsoft.Json.Linq.JToken>>)+126]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v408 @ X8_v41 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Newtonsoft.Json.Linq.JToken>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0190;
			}
			// not recovered: Unmanaged memory load: [v408 @ X8_v41 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Newtonsoft.Json.Linq.JToken>>)+90]
			object obj18 = (nint)0 + (nint)8;
			bool flag3 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v552 @ X10_v33-8]
				if (0 == (nint)obj13)
				{
					break;
				}
				obj17--;
				obj18 += 16;
				flag4 = (nint)obj17 != 1;
				flag3 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_0190;
			}
			object obj19 = num + obj18;
			object obj20 = obj19 + 304;
			obj11 = obj16;
			flag4 = flag3;
			goto IL_0a6d;
			IL_0a6d:
			// not recovered: Unmanaged memory load: [v599 @ X0_v53+8]
			_Canon2 = (System.__Canon)0;
			// not recovered: Indirect call: [v599 @ X0_v53] (should have been resolved before IL gen)
			object obj21 = enumerator & 1;
			if (obj21 == null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
			if ((nint)0 == 0)
			{
				goto IL_0563;
			}
			object obj23 = obj22;
			// not recovered: Unmanaged memory load: [v645 @ X8_v44+126]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v645 @ X8_v44+126]
			if ((nint)0 == 0)
			{
				goto IL_02b1;
			}
			// not recovered: Unmanaged memory load: [v645 @ X8_v44+90]
			object obj25 = (nint)0 + (nint)8;
			bool flag5 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v775 @ X10_v28-8]
				if (0 == (nint)obj14)
				{
					break;
				}
				obj24--;
				obj25 += 16;
				flag4 = (nint)obj24 != 1;
				flag5 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_02b1;
			}
			object obj26 = obj23 + obj25;
			object obj27 = obj26 + 304;
			flag4 = flag5;
			goto IL_0ad6;
			IL_0ad6:
			// not recovered: Unmanaged memory load: [v848 @ X0_v56+8]
			_Canon2 = (System.__Canon)0;
			// not recovered: Indirect call: [v848 @ X0_v56] (should have been resolved before IL gen)
			if (enumerator != null)
			{
				nint num2 = (nint)enumerator;
				// not recovered: Indirect call: [v482 @ X8_v47 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Newtonsoft.Json.Linq.JToken>>)+160] (should have been resolved before IL gen)
				bool flag6 = list == null;
				_Canon2 = (System.__Canon)enumerator;
				if (!flag6)
				{
					System.__Canon[] items = list._items;
					object obj28 = obj15;
					int version = list._version + 1;
					list._version = version;
					bool flag7 = list._items == null;
					_Canon2 = (System.__Canon)enumerator;
					if (!flag7)
					{
						bool flag8 = list._size < items.Length;
						object obj29 = !flag8;
						if (obj29 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag9 = list._size < items.Length;
							object obj30 = !flag9;
							_Canon2 = (System.__Canon)enumerator;
							if (obj30 != null)
							{
								goto IL_05ed;
							}
							object obj31 = list._items + list._size;
							object obj32 = obj31 + 32;
							obj32 = enumerator;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v474 @ X9_v37+38]
							object obj33 = 0;
							// not recovered: Unmanaged memory load: [v889 @ X8_v50+58]
							obj11 = 0;
							list.AddWithResize((System.__Canon)enumerator);
							enumerator3 = (IEnumerator<JToken>)list;
						}
						// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
						enumerator2 = (IEnumerator<JToken>)0;
						// not recovered: Unmanaged memory load: [v24 @ X29_v1-38]
						bool flag10 = (nint)0 == 0;
						object obj34 = !flag10;
						_Canon2 = (System.__Canon)enumerator;
						enumerator = enumerator3;
						obj16 = obj11;
						if (obj34 != null)
						{
							continue;
						}
						goto IL_04d9;
					}
				}
				goto IL_051e;
			}
			goto IL_05a8;
			IL_02b1:
			// not recovered: Method not found @186D9C8
			obj11 = 0;
			goto IL_0ad6;
			IL_0190:
			// not recovered: Method not found @186D9C8
			obj11 = 0;
			goto IL_0a6d;
		}
		goto IL_06f9;
		IL_07d2:
		// not recovered: Method not found @186D9C8
		obj11 = 0;
		goto IL_0bf5;
		IL_09a8:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		TEnum result = default;
		return result;
		IL_05ed:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num3 == 0)
		{
			ex = new IndexOutOfRangeException();
			goto IL_062a;
		}
		goto IL_09a8;
		IL_06f9:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-30]
		object obj35 = 0;
		object obj36 = obj35;
		if (obj35 == null)
		{
			goto IL_0b91;
		}
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [v650 @ X8_v21+126]
		object obj39 = 0;
		// not recovered: Unmanaged memory load: [v650 @ X8_v21+126]
		if ((nint)0 == 0)
		{
			goto IL_07d2;
		}
		// not recovered: Unmanaged memory load: [v650 @ X8_v21+90]
		object obj40 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v796 @ X10_v11-8]
			if (0 == (nint)obj38)
			{
				break;
			}
			obj39--;
			obj40 += 16;
			if ((nint)obj39 != 1)
			{
				continue;
			}
			goto IL_07d2;
		}
		object obj41 = obj37 + obj40;
		object obj42 = obj41 + 304;
		goto IL_0bf5;
		IL_0b4a:
		object obj43 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 48));
		// not recovered: Method not found @15D4AE8
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num4 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_09a8;
		IL_062a:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		bool flag11 = num5 != 0;
		enumerator = (IEnumerator<JToken>)(object)ex;
		NullReferenceException ex3;
		if (!flag11)
		{
			NullReferenceException ex2 = new NullReferenceException();
			if ((nint)_Canon2 == 2)
			{
				// not recovered: Method not found @3AE3D70
				_ = 1;
				// not recovered: Method not found @3AE3D80
			}
			else
			{
				bool flag12 = (nint)_Canon2 != 1;
				ex3 = ex2;
				if (flag12)
				{
					goto IL_0b4a;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
			}
			goto IL_06f9;
		}
		goto IL_09a8;
		IL_0563:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num6 == 0)
		{
			NullReferenceException ex4 = new NullReferenceException();
			enumerator = (IEnumerator<JToken>)ex4;
			goto IL_05a8;
		}
		goto IL_09a8;
		IL_094e:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num7 != 0)
		{
			goto IL_09a8;
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex3 = ex5;
		goto IL_0b4a;
		IL_051e:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num8 == 0)
		{
			NullReferenceException ex6 = new NullReferenceException();
			enumerator = (IEnumerator<JToken>)ex6;
			goto IL_0563;
		}
		goto IL_09a8;
		IL_04d9:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num9 == 0)
		{
			NullReferenceException ex7 = new NullReferenceException();
			enumerator = (IEnumerator<JToken>)ex7;
			goto IL_051e;
		}
		goto IL_09a8;
		IL_05a8:
		// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
		nint num10 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
		if (num10 == 0)
		{
			NullReferenceException ex8 = new NullReferenceException();
			enumerator = (IEnumerator<JToken>)ex8;
			goto IL_05ed;
		}
		goto IL_09a8;
		IL_0b91:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-28]
		enumerator = (IEnumerator<JToken>)0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-28]
		bool flag13 = (nint)0 == 0;
		object obj44 = !flag13;
		if (obj44 == null)
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-20]
			bool flag14 = (nint)0 == 0;
			object obj45 = !flag14;
			if (obj45 != null)
			{
				goto IL_094e;
			}
			// not recovered: Method not found @3AE3E90
			// not recovered: Unmanaged memory load: [v170 @ X4_v1+38]
			object obj46 = 0;
			nint num11 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 48));
			object obj47 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
			// not recovered: Unmanaged memory load: [v858 @ X8_v18+28]
			object obj48 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-48]
			_ = 0;
			// not recovered: Indirect call: [v861 @ X1_v8+10] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
			nint num12 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			bool flag15 = num12 != 0;
			// not recovered: Unmanaged memory load: [v64 @ X8_v5+F4]
			obj11 = 0;
			_Canon2 = _Canon;
			TEnum val = default;
			enumerator = (IEnumerator<JToken>)val;
			if (!flag15)
			{
				return val;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v29 @ SYSREG+28]
			nint num13 = 0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-8]
			if (num13 == 0)
			{
				OutOfMemoryException ex9 = new OutOfMemoryException();
				enumerator = (IEnumerator<JToken>)ex9;
				goto IL_094e;
			}
		}
		goto IL_09a8;
		IL_0bf5:
		// not recovered: Unmanaged memory load: [v855 @ X0_v26+8]
		_Canon2 = (System.__Canon)0;
		// not recovered: Indirect call: [v855 @ X0_v26] (should have been resolved before IL gen)
		goto IL_0b91;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x2A0E0E0", Offset = "0x2A0A0E0", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, value);
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x2A0E0F8", Offset = "0x2A0A0F8", Length = "0x60")]
	protected ListOfStringsToEnumConverter()
	{
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		object obj = this + 16;
		obj = typeFromHandle;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
