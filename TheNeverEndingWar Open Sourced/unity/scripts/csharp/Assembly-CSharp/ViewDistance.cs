using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000155")]
public class ViewDistance : MonoBehaviour
{
	[Token(Token = "0x4000CC8")]
	[FieldOffset(Offset = "0x20")]
	public float minFar;

	[Token(Token = "0x4000CC9")]
	[FieldOffset(Offset = "0x24")]
	public float maxFar;

	[Token(Token = "0x4000CCA")]
	[FieldOffset(Offset = "0x28")]
	public float fogCutoff;

	[Token(Token = "0x4000CCB")]
	[FieldOffset(Offset = "0x2C")]
	public float checkEvery;

	[Token(Token = "0x4000CCC")]
	[FieldOffset(Offset = "0x30")]
	private Camera _0024gAHjbU;

	[Token(Token = "0x4000CCD")]
	[FieldOffset(Offset = "0x38")]
	private float _0024qJELVR;

	[Token(Token = "0x6000A49")]
	[Address(RVA = "0x194B7E4", Offset = "0x19477E4", Length = "0x60")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A4A")]
	[Address(RVA = "0x194B844", Offset = "0x1947844", Length = "0x1BC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A4B")]
	[Address(RVA = "0x194BA00", Offset = "0x1947A00", Length = "0x14")]
	public ViewDistance()
	{
	}
}
