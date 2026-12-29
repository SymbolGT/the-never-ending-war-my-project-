using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000002")]
public class CrashGlitch : MonoBehaviour
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x20")]
	public float loopSeconds;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x24")]
	public float buzzVolume;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x28")]
	private float[] m__0024ZMneaX;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x30")]
	private int _0024TuhcKq;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x34")]
	private int _0024RNniif;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x38")]
	private bool _0024rBVOZE;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x3C")]
	private int _0024RDPaOs;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x40")]
	private double _0024yOjqiO;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1928F14", Offset = "0x1924F14", Length = "0x10C")]
	public static CrashGlitch _0024ZMneaX()
	{
		return null;
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1929020", Offset = "0x1925020", Length = "0x2C4")]
	private void OnAudioFilterRead(float[] _1, int _2)
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x19292E4", Offset = "0x19252E4", Length = "0x14")]
	public CrashGlitch()
	{
	}
}
