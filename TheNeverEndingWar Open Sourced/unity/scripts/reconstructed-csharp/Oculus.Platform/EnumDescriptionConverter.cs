using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000B")]
public class EnumDescriptionConverter<T> : JsonConverter<T> where T : struct
{
	[Preserve]
	[Token(Token = "0x6000021")]
	[Address(RVA = "0x27162DC", Offset = "0x27122DC", Length = "0x14")]
	public EnumDescriptionConverter()
	{
		nint num = 0;
		IntPtr intPtr = num;
		object obj = (nint)intPtr;
		// not recovered: Indirect jump: v4 @ X2_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x27162F0", Offset = "0x27122F0", Length = "0xD8")]
	public unsafe override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v17 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v25 @ X23_v1 (Il2CppMethodRgctx<EnumDescriptionConverter`1::WriteJson>)+8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v27 @ X9_v2+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj7 = default;
		object obj6 = (ref *(byte*)(&obj7)) - (ref *(byte*)obj5);
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v25 @ X23_v1 (Il2CppMethodRgctx<EnumDescriptionConverter`1::WriteJson>)+10]
		object obj8 = 0;
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 16));
		// not recovered: Indirect call: [v108 @ X1_v3+10] (should have been resolved before IL gen)
		if (writer != null)
		{
			nint num2 = (nint)writer;
			// not recovered: Unmanaged memory load: [v14 @ X29_v1-10]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+698]
			EnumDescriptionConverter<T> enumDescriptionConverter = (EnumDescriptionConverter<T>)0;
			// not recovered: Indirect call: [v58 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+690] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [v17 @ SYSREG+28]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v14 @ X29_v1-8]
			if (num3 == 0)
			{
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v17 @ SYSREG+28]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v14 @ X29_v1-8]
			bool flag = num4 != 0;
			EnumDescriptionConverter<T> enumDescriptionConverter = this;
			if (!flag)
			{
				NullReferenceException ex = new NullReferenceException();
				enumDescriptionConverter = this;
			}
		}
		// not recovered: Method not found @3AE3E30
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x27163C8", Offset = "0x27123C8", Length = "0x270")]
	public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		bool flag = reader == null;
		JsonReader jsonReader = reader;
		JsonReader jsonReader2 = default;
		object obj16 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v24 @ X7+38]
			object obj = 0;
			nint num = (nint)reader;
			// not recovered: Unmanaged memory load: [v53 @ X8_v9+8]
			object obj2 = 0;
			// not recovered: Indirect call: [v54 @ X9_v6 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
			if (jsonReader2 != null)
			{
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj3 = 0;
				if (jsonReader2 != obj3)
				{
					InvalidCastException ex = new InvalidCastException();
					return (T)ex;
				}
			}
			// not recovered: Unmanaged memory load: [v24 @ X7+38]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v170 @ X8_v15+18]
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			bool flag2 = (object)typeFromHandle == null;
			jsonReader = jsonReader2;
			if (!flag2)
			{
				FieldInfo[] fields = typeFromHandle.GetFields();
				bool flag3 = fields == null;
				jsonReader = jsonReader2;
				if (!flag3)
				{
					bool flag4 = fields.Length < 1;
					jsonReader = jsonReader2;
					if (flag4)
					{
						goto IL_0460;
					}
					// not recovered: Unmanaged memory load: [3CE7F60]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CE7F58]
					object obj6 = 0;
					object obj7 = fields.Length & 0xFFFFFFFFL;
					object obj8 = fields + 32;
					object obj9 = 0;
					string text = default;
					string text2 = default;
					while (true)
					{
						bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
						object obj10 = !flag5;
						if (obj10 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v80 @ X28_v6+v82 @ X25_v7*8]
						MemberInfo memberInfo = (MemberInfo)0;
						Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj6);
						// not recovered: Unmanaged memory load: [v80 @ X28_v6+v82 @ X25_v7*8]
						Attribute customAttribute = Attribute.GetCustomAttribute((MemberInfo)0, typeFromHandle2);
						Type type;
						if (customAttribute != null)
						{
							object obj11 = obj5;
							nint num2 = (nint)customAttribute;
							// not recovered: Unmanaged memory load: [v172 @ X8_v28 (Il2CppClass<System.Attribute>)+128]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v454 @ X9_v15+128]
							bool flag6 = num3 < 0;
							object obj12 = !flag6;
							object obj13 = ~obj12;
							if (obj13 == null)
							{
								// not recovered: Unmanaged memory load: [v172 @ X8_v28 (Il2CppClass<System.Attribute>)+A8]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [v454 @ X9_v15+128]
								object obj14 = num4 + 0;
								// not recovered: Unmanaged memory load: [v466 @ X10_v11-8]
								if (0 == (nint)obj11)
								{
									// not recovered: Indirect call: [v172 @ X8_v28 (Il2CppClass<System.Attribute>)+1A0] (should have been resolved before IL gen)
									bool flag7 = text == (string)(object)jsonReader2;
									bool flag8 = !flag7;
									type = null;
									if (flag8)
									{
										goto IL_02e8;
									}
									// not recovered: Unmanaged memory load: [v80 @ X28_v6+v82 @ X25_v7*8]
									bool flag9 = (nint)0 == 0;
									type = null;
									jsonReader = jsonReader2;
									if (!flag9)
									{
										goto IL_039a;
									}
									goto IL_0455;
								}
							}
						}
						// not recovered: Unmanaged memory load: [v80 @ X28_v6+v82 @ X25_v7*8]
						bool flag10 = (nint)0 == 0;
						type = null;
						jsonReader = jsonReader2;
						if (!flag10)
						{
							nint num5 = (nint)memberInfo;
							// not recovered: Indirect call: [v468 @ X8_v27 (Il2CppClass<System.Reflection.MemberInfo>)+1B0] (should have been resolved before IL gen)
							bool flag11 = text2 == (string)(object)jsonReader2;
							bool flag12 = !flag11;
							object obj15 = !flag12;
							type = null;
							if (obj15 == null)
							{
								goto IL_02e8;
							}
							goto IL_039a;
						}
						goto IL_0455;
						IL_039a:
						nint num6 = (nint)memberInfo;
						// not recovered: Unmanaged memory load: [v173 @ X8_v20 (Il2CppClass<System.Reflection.MemberInfo>)+2D8]
						type = (Type)0;
						// not recovered: Indirect call: [v173 @ X8_v20 (Il2CppClass<System.Reflection.MemberInfo>)+2D0] (should have been resolved before IL gen)
						bool flag13 = obj16 == null;
						jsonReader = jsonReader2;
						if (!flag13)
						{
							goto IL_03e1;
						}
						goto IL_0455;
						IL_02e8:
						obj7 = fields.Length;
						obj9++;
						if ((nint)obj9 < fields.Length)
						{
							continue;
						}
						goto IL_031e;
					}
					goto IL_04d9;
				}
			}
		}
		goto IL_0455;
		IL_0455:
		throw new NullReferenceException();
		IL_04e7:
		throw new InvalidCastException();
		IL_04d9:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_04e7;
		IL_03e1:
		// not recovered: Unmanaged memory load: [v24 @ X7+38]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v502 @ X8_v21+8]
		object obj18 = 0;
		object obj19 = obj16;
		// not recovered: Unmanaged memory load: [v503 @ X8_v22+40]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v450 @ X1_v19+40]
		if (num7 == 0)
		{
			object obj20 = obj16 + 16;
			// not recovered: Method not found @3AE3D60
			T result = default;
			return result;
		}
		goto IL_04e7;
		IL_0460:
		// not recovered: Unmanaged memory load: [v24 @ X7+38]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v250 @ X8_v7+18]
		Type typeFromHandle3 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		// not recovered: Method not found @18338E0
		string format = default;
		string message = string.Format(format, jsonReader, typeFromHandle3);
		// not recovered: Method not found @18338E0
		ArgumentException ex3 = new ArgumentException(message);
		ArgumentNullException ex4 = new ArgumentNullException();
		goto IL_04d9;
		IL_031e:
		jsonReader = jsonReader2;
		goto IL_0460;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x2716638", Offset = "0x2712638", Length = "0x230")]
	private unsafe string GetDescription(T value)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4 (Il2CppMethodRgctx<EnumDescriptionConverter`1::GetDescription>)+8]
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
}
