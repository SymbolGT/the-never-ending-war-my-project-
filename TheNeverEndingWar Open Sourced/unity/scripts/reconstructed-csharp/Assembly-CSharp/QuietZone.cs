using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000108")]
public class QuietZone : MonoBehaviour
{
	[Token(Token = "0x400090A")]
	private static readonly List<QuietZone> _0024TejLbp;

	[Token(Token = "0x6000757")]
	[Address(RVA = "0x1AEF65C", Offset = "0x1AEB65C", Length = "0xDC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD8600]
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

	[Token(Token = "0x6000758")]
	[Address(RVA = "0x1AEF738", Offset = "0x1AEB738", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD8600]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
	}

	[Token(Token = "0x6000759")]
	[Address(RVA = "0x1AEF7B8", Offset = "0x1AEB7B8", Length = "0x100")]
	public static bool _0024rrQcXg(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD8600]
		object obj = 0;
		object obj2 = 0;
		int num = 0;
		object obj10 = default;
		while (true)
		{
			object obj3 = obj;
			bool flag = obj2 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v113 @ X0_v14+98]
			object obj5 = 0;
			List<System.__Canon> list = (List<System.__Canon>)obj5;
			if (obj5 == null)
			{
				break;
			}
			if (num < list._size)
			{
				System.__Canon _Canon = ((List<System.__Canon>)obj5)[num];
				if (_Canon == null)
				{
					break;
				}
				Transform transform = ((Component)(object)_Canon).transform;
				if ((object)transform == null)
				{
					break;
				}
				Vector3 vector = transform.InverseTransformPoint(_1);
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				num++;
				bool flag2 = _1 < (object)0.5;
				object obj6 = !flag2;
				double num2 = (double)_1 - 0.5;
				bool flag3 = num2 == 0.0;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj7 = ~obj6;
				object obj8 = obj7 | flag3;
				object obj9 = ~obj8;
				object obj11;
				bool flag5;
				if (obj9 == null)
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
					obj11 = !flag4;
					double num3 = (double)obj10 - 0.5;
					flag5 = num3 == 0.0;
				}
				else
				{
					flag5 = false;
					obj11 = 1;
				}
				object obj12 = ~obj11;
				object obj13 = obj12 | flag5;
				object obj14 = ~obj13;
				object obj15;
				bool flag7;
				if (obj14 == null)
				{
					bool flag6 = _1 < (object)0.5;
					obj15 = !flag6;
					double num4 = (double)_1 - 0.5;
					flag7 = num4 == 0.0;
				}
				else
				{
					flag7 = false;
					obj15 = 1;
				}
				object obj16 = !flag7;
				object obj17 = obj15 & obj16;
				if (obj17 != null)
				{
					continue;
				}
			}
			object obj18 = num - list._size;
			bool flag8 = (nint)obj18 < 0;
			int num5 = num ^ list._size;
			int num6 = num ^ obj18;
			int num7 = num5 & num6;
			bool flag9 = num7 < 0;
			bool flag10 = flag8 == flag9;
			return !flag10;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600075A")]
	[Address(RVA = "0x1AEF8B8", Offset = "0x1AEB8B8", Length = "0x98")]
	private unsafe void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		// not recovered: Unmanaged memory load: [A1DE08]
		Gizmos.color = (Color)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v6+C]
		Gizmos.DrawWireCube((Vector3)obj4, (Vector3)0);
	}

	[Token(Token = "0x600075B")]
	[Address(RVA = "0x1AEF950", Offset = "0x1AEB950", Length = "0x8")]
	public QuietZone()
	{
	}

	[Token(Token = "0x600075C")]
	[Address(RVA = "0x1AEF958", Offset = "0x1AEB958", Length = "0x98")]
	static QuietZone()
	{
		// not recovered: Unmanaged memory load: [3CDA9A8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8600]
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
