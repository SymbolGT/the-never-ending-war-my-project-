using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000D1")]
public class RotateObject : MonoBehaviour
{
	[Token(Token = "0x400040A")]
	[FieldOffset(Offset = "0x20")]
	public float rotationSpeed;

	[Token(Token = "0x600056D")]
	[Address(RVA = "0x1C546A8", Offset = "0x1C506A8", Length = "0x78")]
	private void Update()
	{
	}

	[Token(Token = "0x600056E")]
	[Address(RVA = "0x1C54720", Offset = "0x1C50720", Length = "0x10")]
	public RotateObject()
	{
	}
}
