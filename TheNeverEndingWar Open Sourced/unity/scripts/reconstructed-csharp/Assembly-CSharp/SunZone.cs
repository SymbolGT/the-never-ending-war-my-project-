using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000136")]
public class SunZone : MonoBehaviour
{
	[Token(Token = "0x6000891")]
	[Address(RVA = "0x1B089A4", Offset = "0x1B049A4", Length = "0x80")]
	public bool _0024zgaomM(Vector3 _1)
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

	[Token(Token = "0x6000892")]
	[Address(RVA = "0x1B08A24", Offset = "0x1B04A24", Length = "0xE0")]
	private unsafe void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		Gizmos.color = (Color)1.0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v103 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v104 @ X8_v4+C]
		Gizmos.DrawCube((Vector3)obj4, (Vector3)0);
		Gizmos.color = (Color)1.0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v117 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+C]
		Gizmos.DrawWireCube((Vector3)obj6, (Vector3)0);
	}

	[Token(Token = "0x6000893")]
	[Address(RVA = "0x1B08B04", Offset = "0x1B04B04", Length = "0x8")]
	public SunZone()
	{
	}
}
