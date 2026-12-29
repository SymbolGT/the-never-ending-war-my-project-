using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000AA")]
public class RosterOptions
{
	[JsonProperty("suggested_users")]
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[Preserve]
	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x10")]
	public ulong[] SuggestedUsers;

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x2F77BCC", Offset = "0x2F73BCC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x600024F")]
	[Address(RVA = "0x2F77C28", Offset = "0x2F73C28", Length = "0x8")]
	public RosterOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000250")]
	[Address(RVA = "0x2F77C30", Offset = "0x2F73C30", Length = "0x8")]
	public void SetSuggestedUsers(ulong[] value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000251")]
	[Address(RVA = "0x2F77C38", Offset = "0x2F73C38", Length = "0x154")]
	public void AddSuggestedUser(ulong userID)
	{
		// not recovered: Unmanaged memory load: [3CDA330]
		object obj = 0;
		object obj2 = this + 16;
		List<ulong> list = new List<ulong>((IEnumerable<ulong>)obj2);
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3D003E8]
			object obj3 = 0;
			nint num = (nint)obj3;
			list._002Ector((IEnumerable<ulong>)obj2);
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
		// not recovered: Unmanaged memory load: [3CDA2C8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
		object obj6 = 0;
		object obj7 = obj5;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+1C]
		object obj8 = (nint)0 + (nint)1;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
			bool flag2 = num2 < 0;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj10 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
				bool flag3 = num3 < 0;
				object obj11 = !flag3;
				if (obj11 != null)
				{
					goto IL_020c;
				}
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj12 = num4 + 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v80 @ X9_v5+38]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v141 @ X8_v10+58]
				nint num = 0;
				list.AddWithResize(userID);
			}
			ulong[] array = list.ToArray();
			obj2 = array;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_01fe;
	}

	[Preserve]
	[Token(Token = "0x6000252")]
	[Address(RVA = "0x2F77D8C", Offset = "0x2F73D8C", Length = "0xC")]
	public void ClearSuggestedUsers()
	{
		object obj = this + 16;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x2F77D98", Offset = "0x2F73D98", Length = "0x14")]
	~RosterOptions()
	{
		base.Finalize();
	}
}
