using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000100")]
public class VoiceCapture : MonoBehaviour
{
	[Token(Token = "0x40008B1")]
	public const int _0024ZpYtMT = 16000;

	[Token(Token = "0x40008B2")]
	public const int _0024LjWGrx = 640;

	[Token(Token = "0x40008B3")]
	[FieldOffset(Offset = "0x20")]
	public GorillaBodyRig rig;

	[Token(Token = "0x40008B4")]
	[FieldOffset(Offset = "0x28")]
	public float threshold;

	[Token(Token = "0x40008B5")]
	[FieldOffset(Offset = "0x2C")]
	public float hangover;

	[Token(Token = "0x40008B6")]
	[FieldOffset(Offset = "0x30")]
	public int maxQueued;

	[Token(Token = "0x40008B7")]
	[FieldOffset(Offset = "0x34")]
	public float loudness;

	[Token(Token = "0x40008B8")]
	[FieldOffset(Offset = "0x38")]
	public float mostGain;

	[Token(Token = "0x40008B9")]
	[FieldOffset(Offset = "0x3C")]
	private float _0024juDyiX;

	[Token(Token = "0x40008BA")]
	[FieldOffset(Offset = "0x40")]
	public bool muted;

	[CompilerGenerated]
	[Token(Token = "0x40008BB")]
	[FieldOffset(Offset = "0x41")]
	private bool _0024loHSNe;

	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x48")]
	private readonly Queue<byte[]> _0024UtVmpV;

	[Token(Token = "0x40008BD")]
	[FieldOffset(Offset = "0x50")]
	private readonly float[] _0024QzREXj;

	[Token(Token = "0x40008BE")]
	[FieldOffset(Offset = "0x58")]
	private float[] _0024ASpCKe;

	[Token(Token = "0x40008BF")]
	[FieldOffset(Offset = "0x60")]
	private int _0024MyeRkG;

	[Token(Token = "0x40008C0")]
	[FieldOffset(Offset = "0x64")]
	private int _0024KBiAkr;

	[Token(Token = "0x40008C1")]
	[FieldOffset(Offset = "0x68")]
	private float _0024zjbSvB;

	[Token(Token = "0x40008C2")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024DmGBxu;

	[Token(Token = "0x40008C3")]
	[FieldOffset(Offset = "0x70")]
	private float _0024PzaZyA;

	[Token(Token = "0x40008C4")]
	[FieldOffset(Offset = "0x74")]
	private int _0024awgdRr;

	[Token(Token = "0x40008C5")]
	[FieldOffset(Offset = "0x78")]
	private int _0024BWvfPy;

	[Token(Token = "0x40008C6")]
	[FieldOffset(Offset = "0x80")]
	private AudioClip _0024NEAsBt;

	[Token(Token = "0x170000F7")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600071A")]
		[Address(RVA = "0x1AEB6A8", Offset = "0x1AE76A8", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x1AEB6B0", Offset = "0x1AE76B0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x600071C")]
	[Address(RVA = "0x1AEB6B8", Offset = "0x1AE76B8", Length = "0x88")]
	public bool _0024zuEXlq(out byte[] _1)
	{
		_1 = null;
		return false;
	}

	[Token(Token = "0x600071D")]
	[Address(RVA = "0x1AEB740", Offset = "0x1AE7740", Length = "0x18")]
	public void _0024uiUpFs()
	{
	}

	[Token(Token = "0x600071E")]
	[Address(RVA = "0x1AEB758", Offset = "0x1AE7758", Length = "0x2EC")]
	private void Update()
	{
	}

	[Token(Token = "0x600071F")]
	[Address(RVA = "0x1AEBA44", Offset = "0x1AE7A44", Length = "0x3D4")]
	private void _0024jmieAQ(float _1)
	{
	}

	[Token(Token = "0x6000720")]
	[Address(RVA = "0x1AEBF64", Offset = "0x1AE7F64", Length = "0xF4")]
	public VoiceCapture()
	{
	}
}
