using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000102")]
public class VoiceReverbZone : MonoBehaviour
{
	[Range(0f, 1f)]
	[Token(Token = "0x40008C9")]
	[FieldOffset(Offset = "0x20")]
	public float amount;

	[Token(Token = "0x40008CA")]
	[FieldOffset(Offset = "0x24")]
	public float blendDistance;

	[Token(Token = "0x40008CB")]
	private static readonly List<VoiceReverbZone> _0024Kutwax;

	[Token(Token = "0x6000726")]
	[Address(RVA = "0x1AEC608", Offset = "0x1AE8608", Length = "0xDC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000727")]
	[Address(RVA = "0x1AEC6E4", Offset = "0x1AE86E4", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000728")]
	[Address(RVA = "0x1AEC764", Offset = "0x1AE8764", Length = "0xD0")]
	public static float _0024bKbWqv(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000729")]
	[Address(RVA = "0x1AEC834", Offset = "0x1AE8834", Length = "0x17C")]
	private float _0024dYUWEk(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x600072A")]
	[Address(RVA = "0x1AEC9B0", Offset = "0x1AE89B0", Length = "0xE0")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x600072B")]
	[Address(RVA = "0x1AECA90", Offset = "0x1AE8A90", Length = "0x14")]
	public VoiceReverbZone()
	{
	}
}
