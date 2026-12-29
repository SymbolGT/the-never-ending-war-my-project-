using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.IL2CPP.Metadata;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000E2")]
public class UserOptions
{
	[JsonProperty("max_users")]
	[Preserve]
	[Token(Token = "0x4000295")]
	[FieldOffset(Offset = "0x10")]
	public uint MaxUsers;

	[JsonProperty("service_providers")]
	[JsonConverter(typeof(EnumArrayDescriptionConverter<ServiceProvider>))]
	[Preserve]
	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x18")]
	public ServiceProvider[] ServiceProviders;

	[JsonProperty("time_window")]
	[JsonConverter(typeof(EnumDescriptionConverter<TimeWindow>))]
	[Preserve]
	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x20")]
	public TimeWindow TimeWindow;

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x2F8AA40", Offset = "0x2F86A40", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x600031E")]
	[Address(RVA = "0x2F8AA9C", Offset = "0x2F86A9C", Length = "0x8")]
	public UserOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x600031F")]
	[Address(RVA = "0x2F8AAA4", Offset = "0x2F86AA4", Length = "0x8")]
	public void SetMaxUsers(uint value)
	{
		MaxUsers = value;
	}

	[Preserve]
	[Token(Token = "0x6000320")]
	[Address(RVA = "0x2F8AAAC", Offset = "0x2F86AAC", Length = "0x8")]
	public void SetServiceProviders(ServiceProvider[] value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000321")]
	[Address(RVA = "0x2F8AAB4", Offset = "0x2F86AB4", Length = "0x154")]
	public void AddServiceProvider(ServiceProvider value)
	{
		// not recovered: Unmanaged memory load: [3CEDB30]
		object obj = 0;
		object obj2 = this + 24;
		List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list = new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)obj2);
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3D00040]
			object obj3 = 0;
			nint num = (nint)obj3;
			list._002Ector((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)obj2);
			bool flag = list == null;
			object obj4 = !flag;
			if (obj4 != null)
			{
				goto IL_008e;
			}
		}
		else
		{
			list._002Ector();
			if (list != null)
			{
				goto IL_008e;
			}
		}
		goto IL_01fe;
		IL_01fe:
		NullReferenceException ex = new NullReferenceException();
		goto IL_020c;
		IL_020c:
		throw new IndexOutOfRangeException();
		IL_008e:
		// not recovered: Unmanaged memory load: [3D00048]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
		object obj6 = 0;
		object obj7 = obj5;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]
		object obj8 = (nint)0 + (nint)1;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
			bool flag2 = num2 < 0;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
				object obj10 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
				bool flag3 = num3 < 0;
				object obj11 = !flag3;
				if (obj11 != null)
				{
					goto IL_020c;
				}
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
				object obj12 = num4 + 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v80 @ X9_v5+38]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v141 @ X8_v10+58]
				nint num = 0;
				list.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)value);
			}
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum[] array = list.ToArray();
			obj2 = array;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_01fe;
	}

	[Preserve]
	[Token(Token = "0x6000322")]
	[Address(RVA = "0x2F8AC08", Offset = "0x2F86C08", Length = "0xC")]
	public void ClearServiceProviders()
	{
		object obj = this + 24;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000323")]
	[Address(RVA = "0x2F8AC14", Offset = "0x2F86C14", Length = "0x8")]
	public void SetTimeWindow(TimeWindow value)
	{
		TimeWindow = value;
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x2F8AC1C", Offset = "0x2F86C1C", Length = "0x14")]
	~UserOptions()
	{
		base.Finalize();
	}
}
