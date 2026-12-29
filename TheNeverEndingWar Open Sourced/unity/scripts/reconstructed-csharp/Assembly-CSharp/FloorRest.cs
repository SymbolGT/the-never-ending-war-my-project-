using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(-50)]
[Token(Token = "0x200018E")]
public class FloorRest : MonoBehaviour
{
	[Token(Token = "0x4000F97")]
	[FieldOffset(Offset = "0x20")]
	public float floor;

	[Token(Token = "0x6000C58")]
	[Address(RVA = "0x19A3CDC", Offset = "0x199FCDC", Length = "0xBC")]
	private void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+30]
			_0024uSNNkm((Transform)0);
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+38]
			_0024uSNNkm((Transform)0);
		}
	}

	[Token(Token = "0x6000C59")]
	[Address(RVA = "0x19A3D98", Offset = "0x199FD98", Length = "0x54")]
	private void _0024uSNNkm(Transform _1)
	{
		Vector3 position = _1.position;
		object obj = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)floor))
		{
			Vector3 position2 = default;
			_1.position = position2;
		}
	}

	[Token(Token = "0x6000C5A")]
	[Address(RVA = "0x19A3DEC", Offset = "0x199FDEC", Length = "0x8")]
	public FloorRest()
	{
	}
}
