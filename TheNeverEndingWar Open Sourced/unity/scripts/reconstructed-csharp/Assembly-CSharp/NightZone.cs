using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000104")]
public class NightZone : MonoBehaviour
{
	[Token(Token = "0x6000739")]
	[Address(RVA = "0x1AED928", Offset = "0x1AE9928", Length = "0x80")]
	public bool _0024ODghCo(Vector3 _1)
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

	[Token(Token = "0x600073A")]
	[Address(RVA = "0x1AED9A8", Offset = "0x1AE99A8", Length = "0xD8")]
	private unsafe void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		// not recovered: Unmanaged memory load: [A1DB10]
		Gizmos.color = (Color)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v95 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v96 @ X8_v4+C]
		Gizmos.DrawCube((Vector3)obj4, (Vector3)0);
		// not recovered: Unmanaged memory load: [A1DE08]
		Gizmos.color = (Color)0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v109 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+C]
		Gizmos.DrawWireCube((Vector3)obj6, (Vector3)0);
	}

	[Token(Token = "0x600073B")]
	[Address(RVA = "0x1AEDA80", Offset = "0x1AE9A80", Length = "0x8")]
	public NightZone()
	{
	}
}
