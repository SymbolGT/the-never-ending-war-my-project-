using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[RequireComponent(typeof(AudioListener))]
[Token(Token = "0x2000156")]
public class Acoustics : MonoBehaviour
{
	[Token(Token = "0x2000157")]
	private struct _0024prsIKP
	{
		[Token(Token = "0x4000CE6")]
		[FieldOffset(Offset = "0x0")]
		public float _0024tdGbxF;

		[Token(Token = "0x4000CE7")]
		[FieldOffset(Offset = "0x4")]
		public float _0024UWUIcN;

		[Token(Token = "0x4000CE8")]
		[FieldOffset(Offset = "0x8")]
		public float _0024LMmINR;

		[Token(Token = "0x4000CE9")]
		[FieldOffset(Offset = "0xC")]
		public float _0024FvceXU;

		[Token(Token = "0x4000CEA")]
		[FieldOffset(Offset = "0x10")]
		public float _0024SeNvVP;

		[Token(Token = "0x4000CEB")]
		[FieldOffset(Offset = "0x14")]
		public float _0024JKlNCh;

		[Token(Token = "0x4000CEC")]
		[FieldOffset(Offset = "0x18")]
		public float _0024FlOPdp;

		[Token(Token = "0x4000CED")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024TBLdot;

		[Token(Token = "0x4000CEE")]
		[FieldOffset(Offset = "0x20")]
		public float _0024CZjpjO;

		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x194D090", Offset = "0x1949090", Length = "0xE4")]
		public static _0024prsIKP _0024NCNYIT(_0024prsIKP _1, _0024prsIKP _2, float _3)
		{
			return default;
		}
	}

	[Token(Token = "0x2000158")]
	private class _0024DhjpAR
	{
		[Token(Token = "0x4000CEF")]
		[FieldOffset(Offset = "0x10")]
		public AudioSource _0024CULyLB;

		[Token(Token = "0x4000CF0")]
		[FieldOffset(Offset = "0x18")]
		public AudioLowPassFilter _0024IxGExq;

		[Token(Token = "0x4000CF1")]
		[FieldOffset(Offset = "0x20")]
		public float _0024kbONog;

		[Token(Token = "0x4000CF2")]
		[FieldOffset(Offset = "0x24")]
		public float _0024qYKfFe;

		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x194C554", Offset = "0x1948554", Length = "0x18")]
		public _0024DhjpAR()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000CCE")]
	private static Acoustics _0024GeOpnp;

	[Token(Token = "0x4000CCF")]
	[FieldOffset(Offset = "0x20")]
	public LayerMask walls;

	[Token(Token = "0x4000CD0")]
	[FieldOffset(Offset = "0x24")]
	public float probeInterval;

	[Token(Token = "0x4000CD1")]
	[FieldOffset(Offset = "0x28")]
	public float probeRange;

	[Token(Token = "0x4000CD2")]
	[FieldOffset(Offset = "0x2C")]
	public float blendSpeed;

	[Token(Token = "0x4000CD3")]
	[FieldOffset(Offset = "0x30")]
	public float occludedCutoff;

	[Token(Token = "0x4000CD4")]
	[FieldOffset(Offset = "0x34")]
	public float farCutoff;

	[Token(Token = "0x4000CD5")]
	[FieldOffset(Offset = "0x38")]
	public float muffleDistance;

	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0x3C")]
	public int checksPerFrame;

	[CompilerGenerated]
	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0x40")]
	private string _0024XRKiGD;

	[Token(Token = "0x4000CD8")]
	private static readonly _0024prsIKP _0024dPwKnt;

	[Token(Token = "0x4000CD9")]
	private static readonly _0024prsIKP _0024iLuuaj;

	[Token(Token = "0x4000CDA")]
	private static readonly _0024prsIKP _0024aypSyc;

	[Token(Token = "0x4000CDB")]
	private static readonly _0024prsIKP _0024XEOENN;

	[Token(Token = "0x4000CDC")]
	private static readonly _0024prsIKP _0024DzaKYe;

	[Token(Token = "0x4000CDD")]
	private static readonly List<AudioSource> _0024KLnDxQ;

	[Token(Token = "0x4000CDE")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<_0024DhjpAR> _0024JwFlQA;

	[Token(Token = "0x4000CDF")]
	[FieldOffset(Offset = "0x50")]
	private readonly Vector3[] _0024iNGopb;

	[Token(Token = "0x4000CE0")]
	[FieldOffset(Offset = "0x58")]
	private readonly float[] _0024DaTuBy;

	[Token(Token = "0x4000CE1")]
	[FieldOffset(Offset = "0x60")]
	private AudioReverbFilter _0024KMLQpC;

	[Token(Token = "0x4000CE2")]
	[FieldOffset(Offset = "0x68")]
	private _0024prsIKP _0024pRHyLd;

	[Token(Token = "0x4000CE3")]
	[FieldOffset(Offset = "0x8C")]
	private _0024prsIKP _0024PDJidM;

	[Token(Token = "0x4000CE4")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024JagUXk;

	[Token(Token = "0x4000CE5")]
	[FieldOffset(Offset = "0xB4")]
	private int _0024iJIUzs;

	[Token(Token = "0x17000154")]
	public static Acoustics _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0x194BA14", Offset = "0x1947A14", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x194BA6C", Offset = "0x1947A6C", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x17000155")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0x194BAD4", Offset = "0x1947AD4", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A4F")]
		[Address(RVA = "0x194BADC", Offset = "0x1947ADC", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0x194BAE4", Offset = "0x1947AE4", Length = "0x1B0")]
	public static void _0024ZYTqWZ(AudioSource _1)
	{
	}

	[Token(Token = "0x6000A51")]
	[Address(RVA = "0x194BFDC", Offset = "0x1947FDC", Length = "0x4A8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A52")]
	[Address(RVA = "0x194BC94", Offset = "0x1947C94", Length = "0x348")]
	private void _0024FyGboV(AudioSource _1)
	{
	}

	[Token(Token = "0x6000A53")]
	[Address(RVA = "0x194C56C", Offset = "0x194856C", Length = "0x484")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A54")]
	[Address(RVA = "0x194D174", Offset = "0x1949174", Length = "0x410")]
	private float _0024UdZMbb(Vector3 _1, Vector3 _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0x194C9F0", Offset = "0x19489F0", Length = "0x6A0")]
	private void _0024GsQJAD(Vector3 _1)
	{
	}

	[Token(Token = "0x6000A56")]
	[Address(RVA = "0x194D584", Offset = "0x1949584", Length = "0x5C")]
	private float _0024gJjATG(int _1, int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000A57")]
	[Address(RVA = "0x194C484", Offset = "0x1948484", Length = "0xD0")]
	private void _0024SECsbI(_0024prsIKP _1)
	{
	}

	[Token(Token = "0x6000A58")]
	[Address(RVA = "0x194D5E0", Offset = "0x19495E0", Length = "0x1AC")]
	public Acoustics()
	{
	}
}
