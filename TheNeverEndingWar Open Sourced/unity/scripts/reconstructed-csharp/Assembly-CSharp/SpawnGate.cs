using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001FB")]
public class SpawnGate : MonoBehaviour
{
	[Token(Token = "0x4001527")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x4001528")]
	[FieldOffset(Offset = "0x24")]
	public Vector2 size = (Vector2)64;

	[Token(Token = "0x4001529")]
	[FieldOffset(Offset = "0x2C")]
	private float _0024fXMjvh;

	[Token(Token = "0x400152A")]
	[FieldOffset(Offset = "0x30")]
	private float _0024PSjsiy = -1f;

	[Token(Token = "0x600108F")]
	[Address(RVA = "0x1A106A4", Offset = "0x1A0C6A4", Length = "0x104")]
	public bool _0024jhbZwt(Vector3 _1)
	{
		bool result;
		float num2 = default;
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				float time = Time.time;
				float num = time - _0024PSjsiy;
				if ((double)num < 0.25)
				{
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					if (0.25 < 1.5)
					{
						bool flag = !(_0024fXMjvh < 0f);
						result = false;
						if (!flag)
						{
							bool flag2 = num2 < 0f;
							result = false;
							if (!flag2)
							{
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								double num3 = (double)size * 0.5;
								double num4 = num3;
								// not recovered: Unmanaged memory load: [A1DE08]
								double num5 = num4 + 0.0;
								object obj = default;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
								{
									goto IL_00c5;
								}
								// not recovered: Unmanaged memory load: [this @ X0 (SpawnGate)+28]
								double num6 = 0.0 * 0.5;
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								double num7 = num6;
								// not recovered: Unmanaged memory load: [A1DE08]
								double num8 = num7 + 0.0;
								// not recovered: Unmanaged memory load: [this @ X0 (SpawnGate)+28]
								double num9 = 0.0 - num8;
								bool flag3 = num9 < 0.0;
								result = flag3;
							}
						}
						goto IL_01fb;
					}
				}
				goto IL_00c5;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01fb:
		_0024fXMjvh = num2;
		float time2 = Time.time;
		_0024PSjsiy = time2;
		return result;
		IL_00c5:
		result = false;
		goto IL_01fb;
	}

	[Token(Token = "0x6001090")]
	[Address(RVA = "0x1A107A8", Offset = "0x1A0C7A8", Length = "0xC0")]
	private unsafe void OnDrawGizmosSelected()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		Gizmos.color = (Color)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v94 @ X8_v2+98]
		object obj4 = 0;
		Gizmos.DrawWireCube((Vector3)obj4, size);
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v101 @ X8_v5+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v6+48]
		Gizmos.DrawLine((Vector3)obj6, (Vector3)0);
	}

	[Token(Token = "0x6001091")]
	[Address(RVA = "0x1A10868", Offset = "0x1A0C868", Length = "0x18")]
	public SpawnGate()
	{
	}
}
