using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000A")]
public class EnumArrayDescriptionConverter<T> : JsonConverter where T : struct
{
	[Preserve]
	[Token(Token = "0x600001B")]
	[Address(RVA = "0x27153CC", Offset = "0x27113CC", Length = "0x8")]
	public EnumArrayDescriptionConverter()
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x27153D4", Offset = "0x27113D4", Length = "0x50")]
	public override bool CanConvert(Type objectType)
	{
		nint num = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)num);
		return objectType == typeFromHandle;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x2715424", Offset = "0x2711424", Length = "0x1E0")]
	public unsafe override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v29 @ X8_v2 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::WriteJson>)+10]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v31 @ X8_v3+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		JsonWriter jsonWriter = default;
		IndexOutOfRangeException ex;
		object obj10;
		nint num4 = default;
		JsonSerializer jsonSerializer = default;
		object obj13 = default;
		NullReferenceException ex3 = default;
		nint num5 = default;
		JsonSerializer jsonSerializer2 = default;
		object obj8 = default;
		InvalidCastException ex2;
		JsonWriter jsonWriter2 = default;
		if (obj8 != null)
		{
			bool flag = jsonWriter == null;
			ex = (IndexOutOfRangeException)(object)this;
			if (!flag)
			{
				nint num2 = (nint)jsonWriter;
				// not recovered: Indirect call: [v43 @ X8_v12 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+590] (should have been resolved before IL gen)
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v64 @ X8_v13 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::WriteJson>)+8]
				jsonWriter2 = (JsonWriter)0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v64 @ X8_v13 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::WriteJson>)+8]
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [v205 @ X2_v1 (System.Object)+18]
					bool flag2 = (nint)0 < (nint)1;
					obj10 = obj8;
					if (flag2)
					{
						goto IL_027a;
					}
					// not recovered: Unmanaged memory load: [v205 @ X2_v1 (System.Object)+18]
					object obj11 = 0 & 0xFFFFFFFFL;
					object obj12 = obj8 + 32;
					num4 = num5;
					jsonSerializer = jsonSerializer2;
					obj13 = obj8;
					object obj14 = 0;
					ex2 = (InvalidCastException)(object)ex3;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
						object obj15 = !flag3;
						if (obj15 != null)
						{
							break;
						}
						nint num6 = (nint)obj8;
						object obj16 = obj14;
						// not recovered: Unmanaged memory load: [v359 @ X8_v22 (Il2CppClass<System.Object>)+FC]
						object obj17 = obj16 * 0;
						object obj18 = obj12 + obj17;
						// not recovered: Method not found @3AE3D60
						nint num7 = 0;
						jsonSerializer2 = (JsonSerializer)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
						num5 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
						// not recovered: Unmanaged memory load: [v366 @ X8_v24 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::WriteJson>)+18]
						object obj19 = 0;
						// not recovered: Indirect call: [v368 @ X1_v11+10] (should have been resolved before IL gen)
						nint num8 = (nint)jsonWriter;
						// not recovered: Unmanaged memory load: [v22 @ X29_v1-10]
						jsonWriter2 = (JsonWriter)0;
						// not recovered: Unmanaged memory load: [v372 @ X8_v26 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+698]
						obj10 = 0;
						// not recovered: Indirect call: [v372 @ X8_v26 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+690] (should have been resolved before IL gen)
						// not recovered: Unmanaged memory load: [v205 @ X2_v1 (System.Object)+18]
						obj11 = 0;
						obj14++;
						object obj20 = obj14;
						// not recovered: Unmanaged memory load: [v205 @ X2_v1 (System.Object)+18]
						bool flag4 = (nint)obj20 < 0;
						num4 = num5;
						jsonSerializer = jsonSerializer2;
						// not recovered: Unmanaged memory load: [v372 @ X8_v26 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+698]
						obj13 = 0;
						if (flag4)
						{
							continue;
						}
						goto IL_027a;
					}
					goto IL_035c;
				}
				goto IL_041e;
			}
		}
		else
		{
			bool flag5 = jsonWriter == null;
			ex = (IndexOutOfRangeException)(object)this;
			if (!flag5)
			{
				nint num9 = (nint)jsonWriter;
				// not recovered: Unmanaged memory load: [v139 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+650]
				obj8 = 0;
				// not recovered: Unmanaged memory load: [v139 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+658]
				jsonWriter2 = (JsonWriter)0;
				// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
				bool flag6 = num10 != 0;
				ex2 = (InvalidCastException)(object)this;
				if (!flag6)
				{
					// not recovered: Indirect jump: [v139 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+650] (should have been resolved before IL gen)
					goto IL_035c;
				}
				goto IL_0463;
			}
		}
		goto IL_03c9;
		IL_027a:
		nint num11 = (nint)jsonWriter;
		// not recovered: Unmanaged memory load: [v294 @ X8_v17 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5A8]
		jsonWriter2 = (JsonWriter)0;
		// not recovered: Indirect call: [v294 @ X8_v17 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5A0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num12 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag7 = num12 != 0;
		obj8 = obj10;
		if (!flag7)
		{
			return;
		}
		goto IL_0463;
		IL_0463:
		// not recovered: Method not found @3AE3E30
		return;
		IL_041e:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag8 = num13 != 0;
		ex2 = (InvalidCastException)(object)ex3;
		if (!flag8)
		{
			ex2 = new InvalidCastException();
		}
		goto IL_0463;
		IL_035c:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag9 = num14 != 0;
		num5 = num4;
		jsonSerializer2 = jsonSerializer;
		obj8 = obj13;
		if (!flag9)
		{
			ex = new IndexOutOfRangeException();
			num5 = num4;
			jsonSerializer2 = jsonSerializer;
			obj8 = obj13;
			goto IL_03c9;
		}
		goto IL_0463;
		IL_03c9:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag10 = num15 != 0;
		jsonWriter2 = jsonWriter2;
		ex2 = (InvalidCastException)(object)ex;
		if (!flag10)
		{
			ex3 = new NullReferenceException();
			jsonWriter2 = jsonWriter2;
			goto IL_041e;
		}
		goto IL_0463;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x2715604", Offset = "0x2711604", Length = "0x208")]
	public unsafe override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v25 @ X8_v2 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::ReadJson>)+10]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v27 @ X8_v3+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj6 = default;
		JsonSerializer jsonSerializer = (JsonSerializer)((ref *(byte*)(&obj6)) - (ref *(byte*)obj5));
		bool flag = reader == null;
		JsonReader jsonReader = reader;
		object obj8 = default;
		object obj12;
		JsonSerializer jsonSerializer3;
		Type type4;
		JsonSerializer jsonSerializer2 = default;
		Type type3 = default;
		object obj11 = default;
		InvalidCastException ex = default;
		if (!flag)
		{
			nint num2 = (nint)reader;
			// not recovered: Unmanaged memory load: [v35 @ X8_v27 (Il2CppClass<Newtonsoft.Json.JsonReader>)+238]
			jsonReader = (JsonReader)0;
			// not recovered: Indirect call: [v35 @ X8_v27 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			object obj7 = default;
			if ((nint)obj7 == 11)
			{
				obj8 = null;
				goto IL_0421;
			}
			nint num3 = 0;
			Type type = null;
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v249 @ X8_v29 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::ReadJson>)+28]
			object obj9 = 0;
			// not recovered: Indirect call: [v250 @ X1_v16] (should have been resolved before IL gen)
			nint num5 = (nint)reader;
			// not recovered: Unmanaged memory load: [v253 @ X8_v31 (Il2CppClass<Newtonsoft.Json.JsonReader>)+238]
			jsonReader = (JsonReader)0;
			// not recovered: Indirect call: [v253 @ X8_v31 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			Type type2;
			EnumArrayDescriptionConverter<T> enumArrayDescriptionConverter;
			JsonReader jsonReader2;
			Type type5;
			if ((nint)this == 2)
			{
				nint num6 = (nint)reader;
				// not recovered: Indirect call: [v313 @ X8_v33 (Il2CppClass<Newtonsoft.Json.JsonReader>)+280] (should have been resolved before IL gen)
				nint num7 = (nint)reader;
				// not recovered: Unmanaged memory load: [v296 @ X8_v34 (Il2CppClass<Newtonsoft.Json.JsonReader>)+238]
				jsonReader = (JsonReader)0;
				// not recovered: Indirect call: [v296 @ X8_v34 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
				bool flag2 = (nint)this != 14;
				type2 = type;
				enumArrayDescriptionConverter = this;
				jsonReader2 = reader;
				if (flag2)
				{
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj10 = 0;
					object obj14 = default;
					while (true)
					{
						nint num8 = (nint)jsonReader2;
						// not recovered: Indirect call: [v351 @ X8_v15 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
						if (ex != null)
						{
							jsonReader = (JsonReader)obj10;
							if (ex != obj10)
							{
								break;
							}
						}
						nint num9 = 0;
						obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
						// not recovered: Unmanaged memory load: [v399 @ X8_v17 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::ReadJson>)+30]
						jsonReader = (JsonReader)0;
						// not recovered: Indirect call: v192._tokenType (Newtonsoft.Json.JsonToken) (should have been resolved before IL gen)
						bool flag3 = (object)type2 == null;
						jsonSerializer2 = jsonSerializer;
						type3 = (Type)(object)enumArrayDescriptionConverter;
						if (flag3)
						{
							goto IL_0209;
						}
						nint num10 = 0;
						obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
						// not recovered: Unmanaged memory load: [v402 @ X8_v19 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::ReadJson>)+38]
						object obj13 = 0;
						// not recovered: Indirect call: [v403 @ X1_v10+10] (should have been resolved before IL gen)
						nint num11 = (nint)jsonReader2;
						// not recovered: Indirect call: [v407 @ X8_v21 (Il2CppClass<Newtonsoft.Json.JsonReader>)+280] (should have been resolved before IL gen)
						nint num12 = (nint)jsonReader2;
						// not recovered: Indirect call: [v348 @ X8_v22 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
						bool flag4 = (nint)obj14 != 14;
						jsonSerializer3 = jsonSerializer;
						type4 = type2;
						type5 = type2;
						jsonSerializer2 = jsonSerializer;
						type3 = type2;
						obj11 = obj12;
						if (flag4)
						{
							continue;
						}
						goto IL_0393;
					}
					// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
					if (num13 == 0)
					{
						ex = new InvalidCastException();
					}
					goto IL_0412;
				}
			}
			bool flag5 = (object)type == null;
			object obj15 = !flag5;
			type2 = type;
			enumArrayDescriptionConverter = this;
			jsonReader2 = reader;
			jsonSerializer3 = jsonSerializer2;
			type4 = type3;
			obj12 = obj11;
			type5 = type;
			if (obj15 != null)
			{
				goto IL_0393;
			}
		}
		goto IL_0209;
		IL_0209:
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
		bool flag6 = num14 != 0;
		ex = (InvalidCastException)(object)this;
		if (!flag6)
		{
			throw new NullReferenceException();
		}
		goto IL_0412;
		IL_0393:
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [v384 @ X8_v11 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::ReadJson>)+40]
		jsonReader = (JsonReader)0;
		// not recovered: Indirect call: [v192 @ X1_v2 (Newtonsoft.Json.JsonReader)] (should have been resolved before IL gen)
		jsonSerializer2 = jsonSerializer3;
		type3 = type4;
		obj11 = obj12;
		goto IL_0421;
		IL_0412:
		// not recovered: Method not found @3AE3E30
		object result = default;
		return result;
		IL_0421:
		// not recovered: Unmanaged memory load: [v21 @ SYSREG+28]
		nint num16 = 0;
		// not recovered: Unmanaged memory load: [v18 @ X29_v1-8]
		bool flag7 = num16 != 0;
		ex = (InvalidCastException)obj8;
		if (!flag7)
		{
			return obj8;
		}
		goto IL_0412;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x271580C", Offset = "0x271180C", Length = "0x230")]
	private unsafe string GetDescription(T value)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4 (Il2CppMethodRgctx<EnumArrayDescriptionConverter`1::GetDescription>)+10]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X0_v2+F4]
		object obj4 = (nint)0 + (nint)16;
		object obj5 = obj4 + 15;
		object obj6 = obj5 & 0x1FFFFFFF0L;
		object obj8 = default;
		object obj7 = (ref *(byte*)(&obj8)) - (ref *(byte*)obj6);
		RuntimeTypeHandle runtimeTypeHandle = (RuntimeTypeHandle)((ref *(byte*)(&obj8)) - (ref *(byte*)obj6));
		RuntimeTypeHandle runtimeTypeHandle2 = (RuntimeTypeHandle)((ref *(byte*)(&obj8)) - (ref *(byte*)obj6));
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1834654
		// not recovered: Indirect call: v71 @ X0_v3 (should have been resolved before IL gen)
		nint num2 = 0;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 40));
		// not recovered: Method not found @1834654
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-28]
		RuntimeTypeHandle runtimeTypeHandle3 = (RuntimeTypeHandle)0;
		// not recovered: Indirect call: v85 @ X0_v7 (should have been resolved before IL gen)
		Type type = default;
		bool flag = (object)type == null;
		RuntimeTypeHandle runtimeTypeHandle4 = runtimeTypeHandle;
		T val = value;
		if (flag)
		{
			goto IL_026a;
		}
		string text = default;
		FieldInfo field = type.GetField(text);
		object obj14;
		RuntimeTypeHandle runtimeTypeHandle5;
		IndexOutOfRangeException ex = default;
		if (field != null)
		{
			// not recovered: Unmanaged memory load: [3CE7F58]
			object obj11 = 0;
			runtimeTypeHandle4 = (RuntimeTypeHandle)obj11;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj11);
			bool flag2 = (object)field == null;
			val = (T)null;
			runtimeTypeHandle3 = (RuntimeTypeHandle)0;
			text = (string)(object)typeFromHandle;
			if (flag2)
			{
				goto IL_026a;
			}
			nint num3 = (nint)field;
			// not recovered: Unmanaged memory load: [v258 @ X8_v24 (Il2CppClass<System.Reflection.FieldInfo>)+218]
			obj10 = 0;
			// not recovered: Indirect call: [v258 @ X8_v24 (Il2CppClass<System.Reflection.FieldInfo>)+210] (should have been resolved before IL gen)
			object obj12 = default;
			if (obj12 != null)
			{
				// not recovered: Unmanaged memory load: [3CE7F50]
				object obj13 = 0;
				runtimeTypeHandle4 = (RuntimeTypeHandle)obj13;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				val = (T)null;
				runtimeTypeHandle3 = (RuntimeTypeHandle)obj13;
				if (flag3)
				{
					goto IL_02bf;
				}
				if (((Exception)ex)._message != null)
				{
					bool flag4 = ((Exception)ex)._message == null;
					val = (T)null;
					runtimeTypeHandle3 = (RuntimeTypeHandle)obj13;
					if (flag4)
					{
						goto IL_0314;
					}
					text = (string)(object)((Exception)ex)._data;
					bool flag5 = ((Exception)ex)._data == null;
					val = (T)null;
					runtimeTypeHandle3 = (RuntimeTypeHandle)obj13;
					if (flag5)
					{
						goto IL_026a;
					}
					nint num4 = (nint)text;
					// not recovered: Unmanaged memory load: [v328 @ X8_v28 (Il2CppClass<System.String>)+1A0]
					obj14 = 0;
					// not recovered: Unmanaged memory load: [v328 @ X8_v28 (Il2CppClass<System.String>)+1A8]
					runtimeTypeHandle3 = (RuntimeTypeHandle)0;
					runtimeTypeHandle5 = runtimeTypeHandle;
					val = (T)null;
					goto IL_046a;
				}
			}
		}
		nint num5 = 0;
		obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1834654
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-18]
		runtimeTypeHandle3 = (RuntimeTypeHandle)0;
		runtimeTypeHandle5 = runtimeTypeHandle2;
		val = value;
		object obj15 = default;
		obj14 = obj15;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-10]
		text = (string)0;
		goto IL_046a;
		IL_0361:
		// not recovered: Method not found @3AE3E30
		string result = default;
		return result;
		IL_0314:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		bool flag6 = num6 != 0;
		runtimeTypeHandle5 = runtimeTypeHandle;
		if (!flag6)
		{
			ex = new IndexOutOfRangeException();
			runtimeTypeHandle5 = runtimeTypeHandle;
		}
		goto IL_0361;
		IL_026a:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		bool flag7 = num7 != 0;
		runtimeTypeHandle5 = runtimeTypeHandle;
		ex = (IndexOutOfRangeException)(object)text;
		if (!flag7)
		{
			NullReferenceException ex2 = new NullReferenceException();
			ex = (IndexOutOfRangeException)(object)ex2;
			goto IL_02bf;
		}
		goto IL_0361;
		IL_046a:
		// not recovered: Indirect call: v323 @ X9_v15 (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		bool flag8 = num8 != 0;
		string text2 = default;
		ex = (IndexOutOfRangeException)(object)text2;
		if (!flag8)
		{
			return text2;
		}
		goto IL_0361;
		IL_02bf:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		bool flag9 = num9 != 0;
		runtimeTypeHandle5 = runtimeTypeHandle;
		if (!flag9)
		{
			InvalidCastException ex3 = new InvalidCastException();
			runtimeTypeHandle3 = runtimeTypeHandle4;
			ex = (IndexOutOfRangeException)(object)ex3;
			goto IL_0314;
		}
		goto IL_0361;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x2715A3C", Offset = "0x2711A3C", Length = "0x22C")]
	private T FromDescription(string description)
	{
		// not recovered: Unmanaged memory load: [v24 @ X3+38]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v54 @ X9_v1+10]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X9_v1+58]
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		object obj14 = default;
		if ((object)typeFromHandle != null)
		{
			FieldInfo[] fields = typeFromHandle.GetFields();
			if (fields != null)
			{
				if (fields.Length < 1)
				{
					goto IL_0370;
				}
				// not recovered: Unmanaged memory load: [3CE7F60]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CE7F58]
				object obj4 = 0;
				object obj5 = fields.Length & 0xFFFFFFFFL;
				object obj6 = fields + 32;
				object obj7 = 0;
				string text = default;
				string text2 = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
					object obj8 = !flag;
					if (obj8 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v98 @ X28_v5+v101 @ X25_v6*8]
					MemberInfo memberInfo = (MemberInfo)0;
					Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj4);
					// not recovered: Unmanaged memory load: [v98 @ X28_v5+v101 @ X25_v6*8]
					Attribute customAttribute = Attribute.GetCustomAttribute((MemberInfo)0, typeFromHandle2);
					if (customAttribute != null)
					{
						object obj9 = obj3;
						nint num = (nint)customAttribute;
						// not recovered: Unmanaged memory load: [v183 @ X8_v23 (Il2CppClass<System.Attribute>)+128]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v382 @ X9_v13+128]
						bool flag2 = num2 < 0;
						object obj10 = !flag2;
						object obj11 = ~obj10;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [v183 @ X8_v23 (Il2CppClass<System.Attribute>)+A8]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v382 @ X9_v13+128]
							object obj12 = num3 + 0;
							// not recovered: Unmanaged memory load: [v395 @ X10_v11-8]
							if (0 == (nint)obj9)
							{
								// not recovered: Indirect call: [v183 @ X8_v23 (Il2CppClass<System.Attribute>)+1A0] (should have been resolved before IL gen)
								bool flag3 = text == description;
								bool flag4 = !flag3;
								nint num4 = unchecked((nint)null);
								if (flag4)
								{
									goto IL_0230;
								}
								// not recovered: Unmanaged memory load: [v98 @ X28_v5+v101 @ X25_v6*8]
								if ((nint)0 != 0)
								{
									goto IL_02cd;
								}
								goto IL_03f7;
							}
						}
					}
					// not recovered: Unmanaged memory load: [v98 @ X28_v5+v101 @ X25_v6*8]
					if ((nint)0 != 0)
					{
						nint num5 = (nint)memberInfo;
						// not recovered: Indirect call: [v397 @ X8_v22 (Il2CppClass<System.Reflection.MemberInfo>)+1B0] (should have been resolved before IL gen)
						bool flag5 = text2 == description;
						bool flag6 = !flag5;
						object obj13 = !flag6;
						nint num4 = unchecked((nint)null);
						if (obj13 == null)
						{
							goto IL_0230;
						}
						goto IL_02cd;
					}
					goto IL_03f7;
					IL_02cd:
					nint num6 = (nint)memberInfo;
					// not recovered: Indirect call: [v184 @ X8_v15 (Il2CppClass<System.Reflection.MemberInfo>)+2D0] (should have been resolved before IL gen)
					if (obj14 != null)
					{
						goto IL_02fc;
					}
					goto IL_03f7;
					IL_0230:
					obj5 = fields.Length;
					obj7++;
					if ((nint)obj7 < fields.Length)
					{
						continue;
					}
					goto IL_0370;
				}
				goto IL_03e9;
			}
		}
		goto IL_03f7;
		IL_03f7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0405;
		IL_03e9:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_03f7;
		IL_0370:
		// not recovered: Unmanaged memory load: [v24 @ X3+38]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v285 @ X8_v11+58]
		Type typeFromHandle3 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		// not recovered: Method not found @18338E0
		string format = default;
		string message = string.Format(format, description, typeFromHandle3);
		// not recovered: Method not found @18338E0
		ArgumentException ex3 = new ArgumentException(message);
		ArgumentNullException ex4 = new ArgumentNullException();
		goto IL_03e9;
		IL_02fc:
		// not recovered: Unmanaged memory load: [v24 @ X3+38]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v432 @ X8_v16+10]
		object obj17 = 0;
		object obj18 = obj14;
		// not recovered: Unmanaged memory load: [v433 @ X8_v17+40]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v221 @ X1_v16+40]
		if (num7 == 0)
		{
			object obj19 = obj14 + 16;
			// not recovered: Method not found @3AE3D60
			T result = default;
			return result;
		}
		goto IL_0405;
		IL_0405:
		InvalidCastException ex5 = new InvalidCastException();
		return (T)ex5;
	}
}
