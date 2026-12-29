using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Token(Token = "0x200007B")]
public class DataArrayConverter<T> : JsonConverter
{
	[Token(Token = "0x1700001D")]
	public override bool CanWrite
	{
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x257C054", Offset = "0x2578054", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Preserve]
	[Token(Token = "0x600017F")]
	[Address(RVA = "0x257BBC4", Offset = "0x2577BC4", Length = "0x8")]
	public DataArrayConverter()
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x257BBCC", Offset = "0x2577BCC", Length = "0x50")]
	public override bool CanConvert(Type objectType)
	{
		nint num = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)num);
		return objectType == typeFromHandle;
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x257BC1C", Offset = "0x2577C1C", Length = "0x438")]
	public unsafe override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [3CE5EB0]
		JToken jToken = (JToken)0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4 (Il2CppMethodRgctx<Oculus.Platform.DataArrayConverter`1::ReadJson>)+18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X8_v5+F4]
		object obj4 = (nint)0 + (nint)15;
		object obj5 = obj4 & 0x1FFFFFFF0L;
		object obj6 = default;
		JsonSerializer jsonSerializer = (JsonSerializer)((ref *(byte*)(&obj6)) - (ref *(byte*)obj5));
		JToken jToken2 = JToken.Load(reader);
		bool flag = jToken2 == null;
		JsonSerializer jsonSerializer3 = default;
		JsonSerializer jsonSerializer2 = jsonSerializer3;
		int num2 = 0;
		if (flag)
		{
			goto IL_0660;
		}
		nint num3 = (nint)jToken2;
		// not recovered: Indirect call: [v87 @ X8_v23 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
		JToken jToken3;
		Type type2;
		Type type;
		InvalidCastException ex = default;
		if ((nint)ex == 2)
		{
			// not recovered: Unmanaged memory load: [3CE7D50]
			object obj7 = 0;
			num2 = (int)obj7;
			nint num4 = (nint)jToken2;
			// not recovered: Unmanaged memory load: [v178 @ X8_v57 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+128]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
			bool flag2 = num5 < 0;
			object obj8 = !flag2;
			object obj9 = ~obj8;
			jToken = jToken2;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [v178 @ X8_v57 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+A8]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
				object obj10 = num6 + 0;
				// not recovered: Unmanaged memory load: [v345 @ X8_v59-8]
				bool flag3 = (nint)0 != num2;
				jToken = jToken2;
				if (!flag3)
				{
					jToken3 = jToken2;
					goto IL_03b3;
				}
			}
		}
		else
		{
			nint num7 = (nint)jToken2;
			// not recovered: Unmanaged memory load: [v191 @ X8_v39 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+228]
			num2 = 0;
			// not recovered: Indirect call: [v191 @ X8_v39 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
			bool flag4 = (nint)ex != 1;
			jToken = jToken2;
			if (flag4)
			{
				goto IL_0734;
			}
			// not recovered: Unmanaged memory load: [3CE7D58]
			object obj11 = 0;
			num2 = (int)obj11;
			nint num8 = (nint)jToken2;
			// not recovered: Unmanaged memory load: [v390 @ X8_v42 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+128]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
			bool flag5 = num9 < 0;
			object obj12 = !flag5;
			object obj13 = ~obj12;
			jToken = jToken2;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [v390 @ X8_v42 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+A8]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
				object obj14 = num10 + 0;
				// not recovered: Unmanaged memory load: [v472 @ X8_v44-8]
				bool flag6 = (nint)0 != num2;
				jToken = jToken2;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [3CE7D60]
					object obj15 = 0;
					JToken jToken4 = ((JObject)jToken2)[(string)obj15];
					bool flag7 = jToken4 == null;
					type = null;
					num2 = (int)obj15;
					jToken = jToken2;
					if (!flag7)
					{
						nint num11 = (nint)jToken4;
						// not recovered: Unmanaged memory load: [v432 @ X8_v48 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+228]
						num2 = 0;
						// not recovered: Indirect call: [v432 @ X8_v48 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
						bool flag8 = (nint)ex != 2;
						type = null;
						jToken = jToken2;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [3CE7D50]
							object obj16 = 0;
							num2 = (int)obj16;
							nint num12 = (nint)jToken4;
							// not recovered: Unmanaged memory load: [v593 @ X8_v51 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+128]
							nint num13 = 0;
							// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
							bool flag9 = num13 < 0;
							object obj17 = !flag9;
							object obj18 = ~obj17;
							type2 = null;
							if (obj18 == null)
							{
								// not recovered: Unmanaged memory load: [v593 @ X8_v51 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+A8]
								nint num14 = 0;
								// not recovered: Unmanaged memory load: [v420 @ X1_v4 (System.Int32)+128]
								object obj19 = num14 + 0;
								// not recovered: Unmanaged memory load: [v636 @ X8_v53-8]
								bool flag10 = (nint)0 != num2;
								type = null;
								jToken3 = jToken4;
								type2 = null;
								if (!flag10)
								{
									goto IL_03b3;
								}
							}
							goto IL_0873;
						}
					}
					goto IL_0734;
				}
			}
		}
		goto IL_06f2;
		IL_062c:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		JToken jToken5 = default;
		if (num15 == 0)
		{
			return jToken5;
		}
		goto IL_08d0;
		IL_0873:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num16 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag11 = num16 != 0;
		jsonSerializer2 = jsonSerializer2;
		type = type2;
		if (!flag11)
		{
			ex = new InvalidCastException();
			jsonSerializer2 = jsonSerializer2;
			type = type2;
		}
		goto IL_08d0;
		IL_06f2:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num17 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag12 = num17 != 0;
		jsonSerializer2 = jsonSerializer2;
		if (!flag12)
		{
			throw new InvalidCastException();
		}
		goto IL_08d0;
		IL_06ad:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		if (num18 == 0)
		{
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			ex = (InvalidCastException)(object)ex2;
			goto IL_06f2;
		}
		goto IL_08d0;
		IL_03b3:
		int count = ((JContainer)jToken3).Count;
		nint num19 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int count2 = ((JContainer)jToken3).Count;
		bool flag13 = count2 < 1;
		jsonSerializer2 = jsonSerializer3;
		num2 = 0;
		ex = (InvalidCastException)count2;
		if (flag13)
		{
			goto IL_062c;
		}
		object obj20 = jToken5 + 32;
		JsonSerializer jsonSerializer4 = jsonSerializer3;
		object obj22 = default;
		object obj21 = obj22;
		int num20 = 0;
		while (true)
		{
			JToken jToken6 = ((JArray)jToken3)[num20];
			bool flag14 = jToken6 == null;
			jsonSerializer2 = jsonSerializer4;
			obj22 = obj21;
			type = null;
			num2 = num20;
			jToken2 = jToken6;
			jToken = jToken5;
			if (flag14)
			{
				break;
			}
			nint num21 = 0;
			obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
			// not recovered: Unmanaged memory load: [v672 @ X8_v30 (Il2CppMethodRgctx<Oculus.Platform.DataArrayConverter`1::ReadJson>)+10]
			num2 = 0;
			// not recovered: Indirect call: [v420 @ X1_v4 (System.Int32)+10] (should have been resolved before IL gen)
			bool flag15 = jToken5 == null;
			jsonSerializer2 = jsonSerializer;
			type = (Type)(object)jToken6;
			jToken = jToken5;
			if (flag15)
			{
				break;
			}
			bool flag16 = num20 < (nint)jToken5._previous;
			object obj23 = !flag16;
			jsonSerializer2 = jsonSerializer;
			type = (Type)(object)jToken6;
			ex = (InvalidCastException)(object)jToken2;
			jToken = jToken5;
			if (obj23 == null)
			{
				nint num22 = (nint)jToken5;
				int num23 = num20;
				// not recovered: Unmanaged memory load: [v678 @ X8_v33 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+FC]
				object obj24 = (nint)num23 * (nint)0;
				object obj25 = obj20 + obj24;
				// not recovered: Method not found @3AE3D60
				bool flag17 = num20 < (nint)jToken5._previous;
				object obj26 = !flag17;
				jsonSerializer2 = jsonSerializer;
				// not recovered: Unmanaged memory load: [v61 @ X8_v5+F4]
				type = (Type)0;
				num2 = (int)jsonSerializer;
				jToken = jToken5;
				if (obj26 == null)
				{
					nint num24 = (nint)jToken5;
					int num25 = num20;
					// not recovered: Unmanaged memory load: [v683 @ X8_v36 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+FC]
					object obj27 = (nint)num25 * (nint)0;
					object obj28 = obj20 + obj27;
					nint num26 = 0;
					// not recovered: Method not found @1833884
					num20++;
					int count3 = ((JContainer)jToken3).Count;
					bool flag18 = num20 < count3;
					jsonSerializer2 = jsonSerializer;
					type = (Type)(object)jsonSerializer;
					num2 = 0;
					ex = (InvalidCastException)count3;
					jsonSerializer4 = jsonSerializer;
					obj21 = obj22;
					if (flag18)
					{
						continue;
					}
					goto IL_062c;
				}
			}
			goto IL_06ad;
		}
		goto IL_0660;
		IL_08d0:
		// not recovered: Method not found @3AE3E30
		object result = default;
		return result;
		IL_0734:
		// not recovered: Method not found @16023F8
		nint num27 = (nint)jToken;
		// not recovered: Indirect call: [v474 @ X8_v12 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
		// not recovered: Method not found @18338E0
		object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		// not recovered: Method not found @1833988
		nint num28 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)num28);
		// not recovered: Method not found @18338E0
		string format = default;
		object arg = default;
		string text = string.Format(format, arg, typeFromHandle);
		// not recovered: Method not found @18338E0
		string text3 = default;
		string text2 = text + text3;
		// not recovered: Method not found @18338E0
		JsonSerializationException ex3 = new JsonSerializationException(text2);
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num29 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag19 = num29 != 0;
		jsonSerializer2 = jsonSerializer2;
		obj22 = null;
		type = null;
		num2 = (int)text2;
		ex = (InvalidCastException)(object)ex3;
		if (!flag19)
		{
			ArgumentNullException ex4 = new ArgumentNullException();
			obj22 = null;
			type2 = null;
			IntPtr intPtr = default;
			num2 = (int)(nint)intPtr;
			ex = (InvalidCastException)(object)ex4;
			goto IL_0873;
		}
		goto IL_08d0;
		IL_0660:
		// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
		nint num30 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X29_v1-8]
		bool flag20 = num30 != 0;
		ex = (InvalidCastException)(object)jToken2;
		if (!flag20)
		{
			NullReferenceException ex5 = new NullReferenceException();
			ex = (InvalidCastException)(object)ex5;
			goto IL_06ad;
		}
		goto IL_08d0;
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x257C05C", Offset = "0x257805C", Length = "0x34")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		// not recovered: Method not found @18338E0
		NotImplementedException ex = new NotImplementedException();
		throw new ArgumentNullException();
	}
}
