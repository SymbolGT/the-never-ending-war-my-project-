using System;
using System.Collections.Generic;
using UnityEngine;

[Token(Token = "0x2000102")]
public class VoiceReverbZone : MonoBehaviour
{
	[Range(0f, 1f)]
	[Token(Token = "0x40008C9")]
	[FieldOffset(Offset = "0x20")]
	public float amount;

	[Token(Token = "0x40008CA")]
	[FieldOffset(Offset = "0x24")]
	public float blendDistance;

	[Token(Token = "0x40008CB")]
	private static readonly List<VoiceReverbZone> _0024Kutwax;

	[Token(Token = "0x6000726")]
	[Address(RVA = "0x1AEC608", Offset = "0x1AE8608", Length = "0xDC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD52A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		List<System.__Canon> list = (List<System.__Canon>)obj3;
		if (obj3 != null)
		{
			System.__Canon[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._items != null)
			{
				bool flag = list._size < items.Length;
				object obj4 = !flag;
				if (obj4 == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag2 = list._size < items.Length;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						object obj6 = list._items + list._size;
						object obj7 = obj6 + 32;
						obj7 = this;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0131;
				}
				((List<System.__Canon>)obj3).AddWithResize((System.__Canon)(object)this);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0131;
		IL_0131:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000727")]
	[Address(RVA = "0x1AEC6E4", Offset = "0x1AE86E4", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD52A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
	}

	[Token(Token = "0x6000728")]
	[Address(RVA = "0x1AEC764", Offset = "0x1AE8764", Length = "0xD0")]
	public static float _0024bKbWqv(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD52A0]
		object obj = 0;
		object obj2 = 0;
		float num = 0f;
		int num2 = 0;
		while (true)
		{
			object obj3 = obj;
			bool flag = obj2 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v114 @ X0_v10+98]
			object obj5 = 0;
			List<System.__Canon> list = (List<System.__Canon>)obj5;
			if (num2 >= list._size)
			{
				break;
			}
			System.__Canon _Canon = list[num2];
			float num3 = ((VoiceReverbZone)(object)_Canon)._0024dYUWEk(_1);
			float num4 = num3 - num;
			bool flag2 = num4 < 0f;
			bool flag3 = num4 == 0f;
			object obj6 = num3 ^ num;
			object obj7 = num3 ^ num4;
			object obj8 = obj6 & obj7;
			bool flag4 = (nint)obj8 < 0;
			num2++;
			bool flag5 = flag2 == flag4;
			object obj9 = !flag3;
			object obj10 = flag5 & obj9;
			object obj11 = ~obj10;
			if (obj11 == null)
			{
				num = num3;
			}
		}
		return num;
	}

	[Token(Token = "0x6000729")]
	[Address(RVA = "0x1AEC834", Offset = "0x1AE8834", Length = "0x17C")]
	private float _0024dYUWEk(Vector3 _1)
	{
		bool flag = (object)this == null;
		float num = (float)_1;
		if (!flag)
		{
			Transform transform = base.transform;
			bool flag2 = (object)transform == null;
			num = (float)_1;
			if (!flag2)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				Transform transform2 = base.transform;
				bool flag3 = (object)transform2 == null;
				num = (float)_1;
				if (!flag3)
				{
					Vector3 lossyScale = transform2.lossyScale;
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					object obj = default;
					double num2 = (double)obj + -0.5;
					object obj2 = default;
					double num3 = (double)obj2 + -0.5;
					object obj3 = default;
					double num4 = (double)obj3 + -0.5;
					if (num2 < 0.0)
					{
					}
					if (num3 < 0.0)
					{
					}
					double num5 = ((!(num4 < 0.0)) ? num4 : 0.0);
					object obj4 = default;
					double num6 = num5 * (double)obj4;
					double num7 = num6 * num6;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag4 = blendDistance < 0f;
					object obj5 = !flag4;
					bool flag5 = blendDistance == 0f;
					object obj6 = ~obj5;
					object obj7 = obj6 | flag5;
					float result;
					if (obj7 == null)
					{
						double num8 = num7 / (double)blendDistance;
						bool flag6 = num8 < 0.0;
						double num9 = 0.0;
						if (!flag6)
						{
							bool flag7 = !(num8 > 1.0);
							num9 = num8;
							if (!flag7)
							{
								num9 = 1.0;
							}
						}
						double num10 = 1.0 - num9;
						double num11 = (double)amount * num10;
						result = (float)num11;
					}
					else
					{
						bool flag8 = num7 > 0.0;
						result = 0f;
						if (!flag8)
						{
							result = amount;
						}
					}
					return result;
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600072A")]
	[Address(RVA = "0x1AEC9B0", Offset = "0x1AE89B0", Length = "0xE0")]
	private unsafe void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		// not recovered: Unmanaged memory load: [A1D90C]
		Gizmos.color = (Color)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v103 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v104 @ X8_v4+C]
		Gizmos.DrawCube((Vector3)obj4, (Vector3)0);
		// not recovered: Unmanaged memory load: [A1D90C]
		Gizmos.color = (Color)0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v117 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+C]
		Gizmos.DrawWireCube((Vector3)obj6, (Vector3)0);
	}

	[Token(Token = "0x600072B")]
	[Address(RVA = "0x1AECA90", Offset = "0x1AE8A90", Length = "0x14")]
	public VoiceReverbZone()
	{
		// not recovered: Unmanaged memory load: [A1D380]
		amount = 0f;
		base._002Ector();
	}

	[Token(Token = "0x600072C")]
	[Address(RVA = "0x1AECAA4", Offset = "0x1AE8AA4", Length = "0x98")]
	static VoiceReverbZone()
	{
		// not recovered: Unmanaged memory load: [3CDA8A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD52A0]
		object obj2 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = list;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
