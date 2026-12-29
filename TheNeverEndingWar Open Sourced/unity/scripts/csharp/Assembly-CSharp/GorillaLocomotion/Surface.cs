using Cpp2ILInjected;
using UnityEngine;

namespace GorillaLocomotion;

[Token(Token = "0x200022E")]
public class Surface : MonoBehaviour
{
	[Token(Token = "0x400178B")]
	[FieldOffset(Offset = "0x20")]
	public float slipPercentage;

	[Token(Token = "0x6001299")]
	[Address(RVA = "0x1A65F04", Offset = "0x1A61F04", Length = "0x8")]
	public Surface()
	{
	}
}
