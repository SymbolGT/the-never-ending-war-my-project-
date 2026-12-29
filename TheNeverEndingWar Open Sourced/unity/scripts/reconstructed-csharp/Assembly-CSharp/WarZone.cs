using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200022A")]
public class WarZone : MonoBehaviour
{
	[Token(Token = "0x400174E")]
	private static WarZone[] _0024gRKAmI;

	[Token(Token = "0x400174F")]
	[FieldOffset(Offset = "0x20")]
	public bool trench;

	[Token(Token = "0x4001750")]
	[FieldOffset(Offset = "0x21")]
	public bool treeline;

	[Token(Token = "0x4001751")]
	[FieldOffset(Offset = "0x22")]
	public bool plains;

	[Token(Token = "0x6001279")]
	[Address(RVA = "0x1A62808", Offset = "0x1A5E808", Length = "0x80")]
	public bool _0024OuRpsO(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj = default;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
				object obj2 = !flag;
				double num = (double)obj - 0.5;
				bool flag2 = num == 0.0;
				object obj3 = !flag2;
				object obj4 = obj2 & obj3;
				bool result = false;
				if (obj4 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					object obj5 = default;
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
					object obj6 = !flag3;
					double num2 = (double)obj5 - 0.5;
					bool flag4 = num2 == 0.0;
					object obj7 = !flag4;
					object obj8 = obj6 & obj7;
					result = false;
					if (obj8 == null)
					{
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						bool flag5 = 0.5 < 0.5;
						object obj9 = !flag5;
						double num3 = 0.5 - 0.5;
						bool flag6 = num3 == 0.0;
						object obj10 = ~obj9;
						bool flag7 = (byte)((obj10 | flag6) ? 1 : 0) != 0;
						result = flag7;
					}
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600127A")]
	[Address(RVA = "0x1A62888", Offset = "0x1A5E888", Length = "0x88")]
	public static bool _0024xEzOEk(Vector3 _1)
	{
		WarZone warZone = _0024dIlSQi(_1);
		return warZone;
	}

	[Token(Token = "0x600127B")]
	[Address(RVA = "0x1A5AE10", Offset = "0x1A56E10", Length = "0x18C")]
	public static WarZone _0024dIlSQi(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD8440]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		object obj5;
		if (obj3 != null)
		{
			obj5 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD8448]
			object obj6 = 0;
			// not recovered: Method not found @1F3AAEC
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v143 @ X8_v18+98]
			object obj8 = 0;
			object obj9 = default;
			obj8 = obj9;
			object obj10 = obj;
			// not recovered: Method not found @1833880
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v213 @ X8_v21+98]
			object obj12 = 0;
			obj4 = obj12;
			if (obj12 == null)
			{
				goto IL_0237;
			}
			obj5 = 1;
		}
		// not recovered: Unmanaged memory load: [v69 @ X21_v2+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_021f;
		}
		// not recovered: Unmanaged memory load: [v69 @ X21_v2+18]
		object obj13 = 0 & 0xFFFFFFFFL;
		object obj14 = obj4 + 32;
		object obj15 = 0;
		WarZone result;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
			object obj16 = !flag;
			if (obj16 == null)
			{
				bool flag2 = obj5 == null;
				object obj17 = !flag2;
				if (obj17 == null)
				{
					obj5 = 1;
				}
				// not recovered: Unmanaged memory load: [v102 @ X24_v4+v159 @ X23_v5*8]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v102 @ X24_v4+v159 @ X23_v5*8]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v102 @ X24_v4+v159 @ X23_v5*8]
					if (((Behaviour)0).isActiveAndEnabled)
					{
						// not recovered: Unmanaged memory load: [v102 @ X24_v4+v159 @ X23_v5*8]
						bool flag3 = ((WarZone)0)._0024OuRpsO(_1);
						bool flag4 = !flag3;
						object obj18 = !flag4;
						// not recovered: Unmanaged memory load: [v102 @ X24_v4+v159 @ X23_v5*8]
						result = (WarZone)0;
						if (obj18 != null)
						{
							goto IL_02d9;
						}
					}
				}
				// not recovered: Unmanaged memory load: [v69 @ X21_v2+18]
				obj13 = 0;
				obj15++;
				object obj19 = obj15;
				// not recovered: Unmanaged memory load: [v69 @ X21_v2+18]
				if ((nint)obj19 < 0)
				{
					continue;
				}
				goto IL_021f;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			break;
		}
		goto IL_0237;
		IL_021f:
		result = null;
		goto IL_02d9;
		IL_0237:
		return (WarZone)(object)new NullReferenceException();
		IL_02d9:
		return result;
	}

	[Token(Token = "0x600127C")]
	[Address(RVA = "0x1A62910", Offset = "0x1A5E910", Length = "0xF0")]
	private unsafe void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		// not recovered: Unmanaged memory load: [A1D960]
		Gizmos.color = (Color)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v111 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v112 @ X8_v4+C]
		Gizmos.DrawCube((Vector3)obj4, (Vector3)0);
		// not recovered: Unmanaged memory load: [A1D960]
		Gizmos.color = (Color)0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v125 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+C]
		Gizmos.DrawWireCube((Vector3)obj6, (Vector3)0);
	}

	[Token(Token = "0x600127D")]
	[Address(RVA = "0x1A62A00", Offset = "0x1A5EA00", Length = "0x8")]
	public WarZone()
	{
	}
}
