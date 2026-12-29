using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001BA")]
public class KeepOut : MonoBehaviour
{
	[Token(Token = "0x40012E8")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x40012E9")]
	[FieldOffset(Offset = "0x24")]
	public Vector3 size;

	[Token(Token = "0x40012EA")]
	[FieldOffset(Offset = "0x30")]
	public float behind;

	[Token(Token = "0x40012EB")]
	private static readonly List<KeepOut> _0024bCwwFl;

	[Token(Token = "0x6000EC8")]
	[Address(RVA = "0x19E6FD0", Offset = "0x19E2FD0", Length = "0xDC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD6E98]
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
					int num = list._size + 1;
					list._size = num;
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

	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0x19E70AC", Offset = "0x19E30AC", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD6E98]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
	}

	[Token(Token = "0x6000ECA")]
	[Address(RVA = "0x19E712C", Offset = "0x19E312C", Length = "0x250")]
	public unsafe static bool _0024lyJEQS(int _1, Vector3 _2, out Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD6E98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v6+8]
		float num = 0f;
		ref Vector3 reference = default;
		reference.x = (float)obj4;
		object obj5 = obj;
		ref Vector3 reference2 = ref reference;
		// not recovered: Unmanaged memory load: [v58 @ X8_v6+8]
		reference2.z = 0f;
		// not recovered: Unmanaged memory load: [v66 @ X0_v3+98]
		object obj6 = 0;
		bool flag = obj6 == null;
		Component component2 = default;
		Component component = component2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)obj4;
		if (flag)
		{
			goto IL_02b2;
		}
		List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)obj6).GetEnumerator();
		List<System.__Canon>.Enumerator enumerator4 = default;
		enumerator2 = enumerator4;
		bool flag2;
		float num2 = default;
		float num3 = default;
		float num5 = default;
		object obj7 = default;
		NullReferenceException ex3 = default;
		while (true)
		{
			flag2 = enumerator.MoveNext();
			bool flag3 = !flag2;
			num2 = num3;
			if (flag3)
			{
				break;
			}
			ref Vector3 reference3;
			if ((object)component2 != null)
			{
				// not recovered: Unmanaged memory load: [v113 @ stack_-78 (UnityEngine.Component)+20]
				if ((nint)0 == _1)
				{
					continue;
				}
				Transform transform = component2.transform;
				bool flag4 = (object)transform == null;
				reference3 = ref *(Vector3*)null;
				if (!flag4)
				{
					Vector3 vector = transform.InverseTransformPoint(_2);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Unmanaged memory load: [v113 @ stack_-78 (UnityEngine.Component)+24]
					double num4 = 0.0 * 0.5;
					bool flag5 = _2 > (object)num4;
					num = num5;
					enumerator2 = (List<System.__Canon>.Enumerator)_2;
					if (flag5)
					{
						continue;
					}
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Unmanaged memory load: [v113 @ stack_-78 (UnityEngine.Component)+28]
					enumerator2 = (List<System.__Canon>.Enumerator)(0 * 0.5);
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) > System.Runtime.CompilerServices.Unsafe.As<List<System.__Canon>.Enumerator, UIntPtr>(ref enumerator2);
					num = num5;
					if (flag6)
					{
						continue;
					}
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Unmanaged memory load: [v113 @ stack_-78 (UnityEngine.Component)+2C]
					enumerator2 = (List<System.__Canon>.Enumerator)(0 * 0.5);
					bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) > System.Runtime.CompilerServices.Unsafe.As<List<System.__Canon>.Enumerator, UIntPtr>(ref enumerator2);
					num = num5;
					if (flag7)
					{
						continue;
					}
					goto IL_019c;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
				reference3 = ref *(Vector3*)null;
			}
			NullReferenceException ex2 = new NullReferenceException();
			component = null;
			enumerator = enumerator4;
			obj7 = 0;
			reference = ref reference3;
			ex3 = (NullReferenceException)(&enumerator);
			goto IL_02b2;
		}
		goto IL_0466;
		IL_02b2:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_02c0;
		IL_02c0:
		// not recovered: Method not found @186C100
		ref Vector3 reference4 = ref reference;
		goto IL_02d7;
		IL_02d7:
		NullReferenceException ex5 = new NullReferenceException();
		object obj8;
		NullReferenceException ex6;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			component = (Component)1;
			obj8 = obj7;
		}
		else
		{
			bool flag8 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) != (void*)1;
			ex6 = ex5;
			if (flag8)
			{
				goto IL_04dc;
			}
			// not recovered: Method not found @3AE3D70
			object obj9 = default;
			obj8 = obj9;
			// not recovered: Method not found @3AE3D80
			obj7 = obj9;
		}
		// not recovered: Method not found @277284C
		bool flag9 = obj8 == null;
		object obj10 = !flag9;
		bool result;
		if (obj10 == null)
		{
			num2 = num2;
			reference = ref *(Vector3*)null;
			ex4 = ex3;
			result = false;
			goto IL_023c;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		reference4 = ref *(Vector3*)null;
		ex6 = (NullReferenceException)(object)ex7;
		goto IL_04dc;
		IL_0466:
		// not recovered: Method not found @277284C
		component = null;
		enumerator = enumerator4;
		obj7 = 0;
		reference = ref *(Vector3*)null;
		ex3 = (NullReferenceException)(&enumerator);
		ex4 = (NullReferenceException)(&enumerator);
		result = flag2;
		goto IL_023c;
		IL_023c:
		bool flag10 = (object)component == null;
		object obj11 = !flag10;
		if (obj11 == null)
		{
			return result;
		}
		goto IL_02c0;
		IL_04dc:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_019c:
		Transform transform2 = component2.transform;
		bool flag11 = (object)transform2 == null;
		num = num5;
		component = null;
		enumerator = enumerator4;
		obj7 = 0;
		reference4 = ref *(Vector3*)null;
		ex3 = (NullReferenceException)(&enumerator);
		if (flag11)
		{
			goto IL_02d7;
		}
		Vector3 forward = transform2.forward;
		reference.x = (float)enumerator2;
		reference.y = num5;
		reference.z = num3;
		num2 = num3;
		num = num5;
		goto IL_0466;
	}

	[Token(Token = "0x6000ECB")]
	[Address(RVA = "0x19E737C", Offset = "0x19E337C", Length = "0x394")]
	public unsafe static bool _0024GpYhQV(Vector3 _1, Quaternion _2, Bounds _3, out Vector3 _4)
	{
		// not recovered: Unmanaged memory load: [3CD6E98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v73 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v74 @ X8_v4+8]
		float num = 0f;
		ref Vector3 reference = default;
		reference.x = (float)obj4;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X8_v4+8]
		reference.z = 0f;
		// not recovered: Unmanaged memory load: [v82 @ X0_v3+98]
		object obj6 = 0;
		bool flag = obj6 == null;
		Vector3 vector = default;
		double num2 = (double)vector;
		Quaternion quaternion = (Quaternion)obj4;
		if (flag)
		{
			goto IL_07cf;
		}
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)obj6).GetEnumerator();
		Quaternion quaternion3 = default;
		Quaternion quaternion2 = quaternion3;
		double num4 = default;
		double num3 = num4;
		Quaternion quaternion5 = default;
		Quaternion quaternion4 = quaternion5;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		Vector3 vector4 = vector;
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator2 = enumerator3;
		List<System.__Canon>.Enumerator enumerator4 = default;
		Component component;
		object obj7 = default;
		OutOfMemoryException ex = default;
		Vector3 vector5;
		double num6;
		Vector3 vector6;
		ref Vector3 reference2 = default;
		Component component2 = default;
		object obj16 = default;
		double num15;
		while (true)
		{
			bool flag2 = enumerator4.MoveNext();
			bool flag3 = !flag2;
			num2 = (double)vector4;
			component = null;
			obj7 = 0;
			ex = (OutOfMemoryException)(&enumerator4);
			if (flag3)
			{
				break;
			}
			object obj8 = obj2;
			// not recovered: Unmanaged memory load: [v342 @ X8_v19+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+60]
			vector5 = (Vector3)0;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+64]
			float num5 = 0f;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+68]
			num6 = 0.0;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+6C]
			vector6 = (Vector3)0;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+70]
			float num7 = 0f;
			// not recovered: Unmanaged memory load: [v179 @ X8_v20+74]
			double num8 = 0.0;
			object obj10 = 0;
			reference2 = ref *(Vector3*)null;
			double num10;
			while (true)
			{
				quaternion = (Quaternion)_3.m_Extents;
				// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+14]
				num = 0f;
				object obj11 = obj10 & 1;
				bool flag4 = obj11 == null;
				num2 = (double)(0 - _3.m_Extents);
				// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+14]
				Quaternion quaternion6 = (Quaternion)(-0);
				object obj12 = !flag4;
				Quaternion quaternion7 = ((obj12 != null) ? ((Quaternion)num2) : ((Quaternion)_3.m_Extents));
				bool flag5 = (nint)obj10 < 2;
				object obj13 = !flag5;
				object obj14 = ~obj13;
				object obj15 = ~obj14;
				Quaternion quaternion8 = ((obj15 != null) ? quaternion6 : ((Quaternion)num));
				if ((object)component2 != null)
				{
					Transform transform = component2.transform;
					vector2 = _3.m_Center + quaternion7;
					// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+8]
					quaternion4 = (Quaternion)(0 + quaternion8);
					Vector3 vector7 = quaternion3 * vector2;
					if ((object)transform != null)
					{
						float num9 = (float)obj16 + (float)vector3;
						num10 = (double)vector + num4;
						Vector3 vector8 = _1 + quaternion3;
						Vector3 vector9 = transform.InverseTransformPoint(vector8);
						obj10++;
						if (vector5 >= vector8)
						{
							vector5 = vector8;
						}
						if (!(num5 < num9))
						{
							num5 = num9;
						}
						if (!(num6 < num10))
						{
							num6 = num10;
						}
						object obj17 = vector6 - vector8;
						bool flag6 = (nint)obj17 < 0;
						bool flag7 = obj17 == null;
						object obj18 = vector6 ^ vector8;
						object obj19 = vector6 ^ obj17;
						object obj20 = obj18 & obj19;
						bool flag8 = (nint)obj20 < 0;
						bool flag9 = flag6 == flag8;
						object obj21 = !flag7;
						object obj22 = flag9 & obj21;
						object obj23 = ~obj22;
						if (obj23 != null)
						{
							vector6 = vector8;
						}
						float num11 = num7 - num9;
						bool flag10 = num11 < 0f;
						bool flag11 = num11 == 0f;
						object obj24 = num7 ^ num9;
						object obj25 = num7 ^ num11;
						object obj26 = obj24 & obj25;
						bool flag12 = (nint)obj26 < 0;
						bool flag13 = flag10 == flag12;
						object obj27 = !flag11;
						object obj28 = flag13 & obj27;
						object obj29 = ~obj28;
						if (obj29 != null)
						{
							num7 = num9;
						}
						double num12 = num8 - num10;
						bool flag14 = num12 < 0.0;
						bool flag15 = num12 == 0.0;
						object obj30 = num8 ^ num10;
						object obj31 = num8 ^ num12;
						object obj32 = obj30 & obj31;
						bool flag16 = (nint)obj32 < 0;
						bool flag17 = flag14 == flag16;
						object obj33 = !flag15;
						object obj34 = flag17 & obj33;
						object obj35 = ~obj34;
						if (obj35 != null)
						{
							num8 = num10;
						}
						bool flag18 = (nint)obj10 != 4;
						// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+4]
						num3 = 0.0;
						vector2 = vector;
						reference2 = ref *(Vector3*)null;
						if (!flag18)
						{
							break;
						}
						continue;
					}
					NullReferenceException ex2 = new NullReferenceException();
					quaternion6 = quaternion5;
					// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+4]
					num3 = 0.0;
					num2 = num4;
					num = (float)vector3;
					quaternion = quaternion3;
					reference2 = ref *(Vector3*)null;
				}
				NullReferenceException ex3 = new NullReferenceException();
				quaternion3 = quaternion6;
				num4 = num3;
				quaternion5 = quaternion4;
				vector3 = vector2;
				component2 = null;
				obj7 = 0;
				ex = (OutOfMemoryException)(&enumerator4);
				goto IL_07cf;
			}
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+28]
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+28]
			double num13 = 0.0 * 0.5;
			bool flag19 = (double)num5 > num13;
			quaternion2 = (Quaternion)_1;
			// not recovered: Unmanaged memory load: [_3 @ X0 (UnityEngine.Bounds)+4]
			num3 = 0.0;
			vector2 = vector;
			vector4 = (Vector3)num10;
			num = (float)num13;
			if (flag19)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+28]
			double num14 = 0.0 * -0.5;
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+24]
			num15 = 0.0 * 0.5;
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+24]
			double num16 = 0.0 * 0.5;
			object obj36 = 0.0 - num16;
			double num17 = (double)num7 - num14;
			bool flag20 = num17 < 0.0;
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+30]
			quaternion2 = (Quaternion)0;
			object obj37 = !flag20;
			object obj38 = ~obj37;
			bool flag21;
			bool flag22;
			if (obj38 == null)
			{
				double num18 = (double)vector5 - num15;
				flag21 = num18 < 0.0;
				object obj39 = vector5 ^ num15;
				object obj40 = vector5 ^ num18;
				object obj41 = obj39 & obj40;
				flag22 = (nint)obj41 < 0;
			}
			else
			{
				flag22 = false;
				flag21 = false;
			}
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+2C]
			double num19 = 0.0 * 0.5;
			vector2 = (Vector3)(0.0 - num19);
			// not recovered: Unmanaged memory load: [v237 @ stack_-A8_v5 (UnityEngine.Component)+2C]
			enumerator2 = (List<System.__Canon>.Enumerator)(0 * 0.5);
			bool flag23 = flag21 == flag22;
			object obj42 = !flag23;
			object obj43 = ~obj42;
			object obj44;
			bool flag25;
			if (obj43 == null)
			{
				bool flag24 = vector6 < obj36;
				obj44 = !flag24;
				object obj45 = vector6 - obj36;
				flag25 = obj45 == null;
			}
			else
			{
				flag25 = false;
				obj44 = 0;
			}
			vector4 = vector2 - quaternion2;
			object obj46 = !flag25;
			object obj47 = obj44 & obj46;
			object obj48 = ~obj47;
			bool flag26;
			bool flag27;
			if (obj48 == null)
			{
				double num20 = num6 - (double)enumerator2;
				flag26 = num20 < 0.0;
				object obj49 = num6 ^ enumerator2;
				object obj50 = num6 ^ num20;
				object obj51 = obj49 & obj50;
				flag27 = (nint)obj51 < 0;
			}
			else
			{
				flag27 = false;
				flag26 = false;
			}
			bool flag28 = flag26 == flag27;
			object obj52 = !flag28;
			object obj53 = ~obj52;
			object obj54;
			bool flag30;
			if (obj53 == null)
			{
				bool flag29 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) < System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector4);
				obj54 = !flag29;
				double num21 = num8 - (double)vector4;
				flag30 = num21 == 0.0;
			}
			else
			{
				flag30 = false;
				obj54 = 0;
			}
			object obj55 = ~obj54;
			object obj56 = obj55 | flag30;
			num3 = 0.5;
			num = (float)num15;
			if (obj56 != null)
			{
				continue;
			}
			goto IL_0504;
		}
		goto IL_085d;
		IL_07cf:
		NullReferenceException ex4 = new NullReferenceException();
		enumerator2 = (List<System.__Canon>.Enumerator)quaternion;
		ref Vector3 reference3 = ref reference2;
		goto IL_07ed;
		IL_0e4b:
		// not recovered: Method not found @277284C
		object obj57;
		bool flag31 = obj57 == null;
		object obj58 = !flag31;
		bool result;
		if (obj58 == null)
		{
			bool flag32 = (object)component == null;
			object obj59 = !flag32;
			OutOfMemoryException ex5 = ex;
			if (obj59 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex5 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		quaternion3 = quaternion2;
		num4 = num3;
		quaternion5 = quaternion4;
		vector3 = vector2;
		reference3 = ref *(Vector3*)null;
		NullReferenceException ex7 = default;
		NullReferenceException ex6 = ex7;
		goto IL_0e28;
		IL_0504:
		num2 = (double)enumerator2 - num6;
		double num22 = num15 - (double)vector5;
		double num23 = (double)vector6 + num15;
		bool flag33 = num2 < num22;
		object obj60 = !flag33;
		double num24 = num2 - num22;
		bool flag34 = num24 == 0.0;
		object obj61 = ~obj60;
		object obj62 = obj61 | flag34;
		object obj63 = ~obj62;
		object obj64;
		bool flag36;
		if (obj63 == null)
		{
			bool flag35 = num2 < num23;
			obj64 = !flag35;
			double num25 = num2 - num23;
			flag36 = num25 == 0.0;
		}
		else
		{
			flag36 = false;
			obj64 = 1;
		}
		object obj65 = ~obj64;
		object obj66 = obj65 | flag36;
		object obj69;
		object obj70;
		double num26;
		if (obj66 == null)
		{
			object obj67 = obj2;
			// not recovered: Unmanaged memory load: [v915 @ X8_v26+98]
			object obj68 = 0;
			if (!(num22 < num23))
			{
				// not recovered: Unmanaged memory load: [v925 @ X8_v27+30]
				obj69 = 0;
				obj70 = obj68 + 56;
				num26 = num23;
				goto IL_0f2c;
			}
			// not recovered: Unmanaged memory load: [v925 @ X8_v27+3C]
			obj69 = 0;
			obj70 = obj68 + 68;
		}
		else
		{
			object obj71 = obj2;
			// not recovered: Unmanaged memory load: [v927 @ X8_v23+98]
			object obj72 = 0;
			// not recovered: Unmanaged memory load: [v929 @ X8_v24+48]
			obj69 = 0;
			obj70 = obj72 + 80;
			num22 = num2;
		}
		num26 = num22;
		goto IL_0f2c;
		IL_0e1b:
		obj57 = obj7;
		goto IL_0e4b;
		IL_0e28:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_085d:
		result = false;
		goto IL_0e1b;
		IL_07ed:
		NullReferenceException ex8 = new NullReferenceException();
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			quaternion2 = quaternion3;
			num3 = num4;
			quaternion4 = quaternion5;
			vector2 = vector3;
			component = (Component)1;
			goto IL_085d;
		}
		bool flag37 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != (void*)1;
		ex6 = ex8;
		if (flag37)
		{
			goto IL_0e28;
		}
		// not recovered: Method not found @3AE3D70
		object obj73 = default;
		obj57 = obj73;
		// not recovered: Method not found @3AE3D80
		quaternion2 = quaternion3;
		num3 = num4;
		quaternion4 = quaternion5;
		vector2 = vector3;
		component = component2;
		result = false;
		goto IL_0e4b;
		IL_0f2c:
		Transform transform2 = component2.transform;
		bool flag38 = (object)transform2 == null;
		quaternion3 = quaternion2;
		num4 = 0.5;
		quaternion5 = quaternion4;
		vector3 = vector2;
		num = (float)num23;
		component2 = null;
		obj7 = 0;
		enumerator2 = (List<System.__Canon>.Enumerator)num22;
		reference3 = ref *(Vector3*)null;
		ex = (OutOfMemoryException)(&enumerator4);
		if (flag38)
		{
			goto IL_07ed;
		}
		object obj74 = default;
		Vector3 vector10 = (Vector3)(obj69 * obj74);
		num2 = num26 * (double)obj70;
		Vector3 vector11 = transform2.TransformDirection(vector10);
		reference.x = (float)vector10;
		reference.z = (float)num2;
		reference.y = 0f;
		num3 = 0.5;
		float num27 = default;
		num = num27;
		component = null;
		obj7 = 0;
		enumerator2 = (List<System.__Canon>.Enumerator)vector10;
		ex = (OutOfMemoryException)(&enumerator4);
		result = true;
		goto IL_0e1b;
	}

	[Token(Token = "0x6000ECC")]
	[Address(RVA = "0x19E7710", Offset = "0x19E3710", Length = "0xD0")]
	private unsafe void OnDrawGizmosSelected()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		Gizmos.color = (Color)1.0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v95 @ X8_v2+98]
		object obj4 = 0;
		Gizmos.DrawWireCube((Vector3)obj4, size);
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v100 @ X8_v4+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v5+48]
		Vector3 to = (Vector3)((nint)0 * (nint)0);
		Gizmos.DrawLine((Vector3)obj6, to);
	}

	[Token(Token = "0x6000ECD")]
	[Address(RVA = "0x19E77E0", Offset = "0x19E37E0", Length = "0x14")]
	public KeepOut()
	{
		// not recovered: Unmanaged memory load: [A20680]
		size = (Vector3)0;
		base._002Ector();
	}

	[Token(Token = "0x6000ECE")]
	[Address(RVA = "0x19E77F4", Offset = "0x19E37F4", Length = "0x98")]
	static KeepOut()
	{
		// not recovered: Unmanaged memory load: [3CD6EB0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6E98]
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
