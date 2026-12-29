using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001B3")]
public class Helmets : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001B4")]
	public class Variant
	{
		[Token(Token = "0x40012AB")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x40012AC")]
		[FieldOffset(Offset = "0x18")]
		public Material material;

		[Token(Token = "0x6000EAB")]
		[Address(RVA = "0x19E3FCC", Offset = "0x19DFFCC", Length = "0x8")]
		public Variant()
		{
		}
	}

	[Token(Token = "0x20001B5")]
	private class _0024IODVCH
	{
		[Token(Token = "0x40012AD")]
		[FieldOffset(Offset = "0x10")]
		public VestPickup _0024WkMttg;

		[Token(Token = "0x40012AE")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024lGrbQr;

		[Token(Token = "0x40012AF")]
		[FieldOffset(Offset = "0x20")]
		public float _0024ITGsZS;

		[Token(Token = "0x6000EAC")]
		[Address(RVA = "0x19E23B0", Offset = "0x19DE3B0", Length = "0x8")]
		public _0024IODVCH()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400129B")]
	private static Helmets _0024zfhqWf;

	[Token(Token = "0x400129C")]
	[FieldOffset(Offset = "0x20")]
	public Mesh mesh;

	[Token(Token = "0x400129D")]
	[FieldOffset(Offset = "0x28")]
	public Variant[] variants;

	[Token(Token = "0x400129E")]
	[FieldOffset(Offset = "0x30")]
	public Transform anchor;

	[Token(Token = "0x400129F")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] slots;

	[Token(Token = "0x40012A0")]
	[FieldOffset(Offset = "0x40")]
	public float returnDelay;

	[Token(Token = "0x40012A1")]
	[FieldOffset(Offset = "0x44")]
	public float refillDelay;

	[Token(Token = "0x40012A2")]
	[FieldOffset(Offset = "0x48")]
	public float equipDistance;

	[Token(Token = "0x40012A3")]
	[FieldOffset(Offset = "0x4C")]
	public float spareTime;

	[Token(Token = "0x40012A4")]
	[FieldOffset(Offset = "0x50")]
	public float knockTime;

	[Token(Token = "0x40012A5")]
	[FieldOffset(Offset = "0x54")]
	public float strapLength;

	[Token(Token = "0x40012A6")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<_0024IODVCH> _0024VLIPvU;

	[Token(Token = "0x40012A7")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<VestPickup> _0024sHNNHQ;

	[Token(Token = "0x40012A8")]
	[FieldOffset(Offset = "0x68")]
	private float _0024NCIZpM;

	[Token(Token = "0x40012A9")]
	[FieldOffset(Offset = "0x6C")]
	private bool _0024qGNnyx;

	[CompilerGenerated]
	[Token(Token = "0x40012AA")]
	[FieldOffset(Offset = "0x70")]
	private int _0024DmAAUQ;

	[Token(Token = "0x170001ED")]
	public static Helmets _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E93")]
		[Address(RVA = "0x19E20D4", Offset = "0x19DE0D4", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0x19E211C", Offset = "0x19DE11C", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170001EE")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x19E2174", Offset = "0x19DE174", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E96")]
		[Address(RVA = "0x19E217C", Offset = "0x19DE17C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000E97")]
	[Address(RVA = "0x19E2184", Offset = "0x19DE184", Length = "0x58")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E98")]
	[Address(RVA = "0x19E21DC", Offset = "0x19DE1DC", Length = "0x1D4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000E99")]
	[Address(RVA = "0x19E23B8", Offset = "0x19DE3B8", Length = "0xE4")]
	private void _0024JGEADs(_0024IODVCH _1)
	{
	}

	[Token(Token = "0x6000E9A")]
	[Address(RVA = "0x19E24D4", Offset = "0x19DE4D4", Length = "0x2DC")]
	private VestPickup _0024slUokr(Mesh _1, int _2, Vector3 _3, Quaternion _4, float _5)
	{
		return null;
	}

	[Token(Token = "0x6000E9B")]
	[Address(RVA = "0x19DF058", Offset = "0x19DB058", Length = "0x2C8")]
	public static VestPickup _0024CUzvlJ(Vector3 _1, float _2)
	{
		return null;
	}

	[Token(Token = "0x6000E9C")]
	[Address(RVA = "0x19E27B0", Offset = "0x19DE7B0", Length = "0x268")]
	public bool _0024AaKlrz(VestPickup _1)
	{
		return false;
	}

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x19E2FF8", Offset = "0x19DEFF8", Length = "0x64")]
	public void _0024ZPtZjJ(int _1)
	{
	}

	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0x19E2E1C", Offset = "0x19DEE1C", Length = "0x1DC")]
	public void _0024TxPTxp()
	{
	}

	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0x19E305C", Offset = "0x19DF05C", Length = "0xCC")]
	public void _0024qaekZp()
	{
	}

	[Token(Token = "0x6000EA0")]
	[Address(RVA = "0x19E3128", Offset = "0x19DF128", Length = "0x3C")]
	public void _0024mmkovw()
	{
	}

	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0x19E2B38", Offset = "0x19DEB38", Length = "0x2E4")]
	private void _0024HaNRLd()
	{
	}

	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0x19E3164", Offset = "0x19DF164", Length = "0xD0")]
	public bool _0024GJIVcr(Vector3 _1, out bool _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0x19E3234", Offset = "0x19DF234", Length = "0x440")]
	public void _0024TUgupD(Transform _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0x19E3674", Offset = "0x19DF674", Length = "0x138")]
	public void _0024rGsUdC(bool _1)
	{
	}

	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0x19E37AC", Offset = "0x19DF7AC", Length = "0xC0")]
	public void _0024irqLsO(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0x19E249C", Offset = "0x19DE49C", Length = "0x38")]
	public void _0024DDINac(Transform _1, int _2)
	{
	}

	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0x19E386C", Offset = "0x19DF86C", Length = "0x238")]
	public void _0024ZRYxtq(Transform _1, int _2, bool _3)
	{
	}

	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0x19E3AA4", Offset = "0x19DFAA4", Length = "0xAC")]
	public static Transform _0024gtIWNV(GorillaBodyRig _1)
	{
		return null;
	}

	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0x19E3B50", Offset = "0x19DFB50", Length = "0x378")]
	private void Update()
	{
	}

	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0x19E3EC8", Offset = "0x19DFEC8", Length = "0x104")]
	public Helmets()
	{
	}
}
