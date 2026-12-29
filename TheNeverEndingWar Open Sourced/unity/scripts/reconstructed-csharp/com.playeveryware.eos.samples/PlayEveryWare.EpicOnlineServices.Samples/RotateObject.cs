using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000D1")]
public class RotateObject : MonoBehaviour
{
	[Token(Token = "0x400040A")]
	[FieldOffset(Offset = "0x20")]
	public float rotationSpeed = 25f;

	[Token(Token = "0x600056D")]
	[Address(RVA = "0x1C546A8", Offset = "0x1C506A8", Length = "0x78")]
	private void Update()
	{
		Transform transform = base.transform;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+98]
		object obj3 = 0;
		float deltaTime = Time.deltaTime;
		float angle = rotationSpeed * deltaTime;
		// not recovered: Unmanaged memory load: [v30 @ X8_v5+18]
		transform.Rotate((Vector3)0, angle, Space.Self);
	}

	[Token(Token = "0x600056E")]
	[Address(RVA = "0x1C54720", Offset = "0x1C50720", Length = "0x10")]
	public RotateObject()
	{
	}
}
