using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000210")]
public class VestArmor : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000211")]
	public class Variant
	{
		[Token(Token = "0x400160B")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x400160C")]
		[FieldOffset(Offset = "0x18")]
		public int design;

		[Token(Token = "0x400160D")]
		[FieldOffset(Offset = "0x20")]
		public Material material;

		[Token(Token = "0x400160E")]
		[FieldOffset(Offset = "0x28")]
		public float armor;

		[Token(Token = "0x600118D")]
		[Address(RVA = "0x1A28F08", Offset = "0x1A24F08", Length = "0x10")]
		public Variant()
		{
		}
	}

	[Token(Token = "0x2000212")]
	private class _0024zTXbOH
	{
		[Token(Token = "0x400160F")]
		[FieldOffset(Offset = "0x10")]
		public VestPickup _0024nyFIBj;

		[Token(Token = "0x4001610")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024mfjBJl;

		[Token(Token = "0x4001611")]
		[FieldOffset(Offset = "0x20")]
		public int _0024iJJNLo;

		[Token(Token = "0x4001612")]
		[FieldOffset(Offset = "0x24")]
		public float _0024MUUzln;

		[Token(Token = "0x600118E")]
		[Address(RVA = "0x1A270C4", Offset = "0x1A230C4", Length = "0x8")]
		public _0024zTXbOH()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40015F5")]
	private static VestArmor _0024iXuRnY;

	[Token(Token = "0x40015F6")]
	[FieldOffset(Offset = "0x20")]
	public Mesh[] designs;

	[Token(Token = "0x40015F7")]
	[FieldOffset(Offset = "0x28")]
	public Mesh[] fullShapes;

	[Token(Token = "0x40015F8")]
	[FieldOffset(Offset = "0x30")]
	public Mesh[] farShapes;

	[Token(Token = "0x40015F9")]
	[FieldOffset(Offset = "0x38")]
	public float[] designOffsets;

	[Token(Token = "0x40015FA")]
	[FieldOffset(Offset = "0x40")]
	public Vector3 wornScale;

	[Token(Token = "0x40015FB")]
	[FieldOffset(Offset = "0x50")]
	public Variant[] variants;

	[Token(Token = "0x40015FC")]
	[FieldOffset(Offset = "0x58")]
	public Transform anchor;

	[Token(Token = "0x40015FD")]
	[FieldOffset(Offset = "0x60")]
	public Transform[] slots;

	[Range(0f, 1f)]
	[Token(Token = "0x40015FE")]
	[FieldOffset(Offset = "0x68")]
	public float absorb;

	[Token(Token = "0x40015FF")]
	[FieldOffset(Offset = "0x6C")]
	public float returnDelay;

	[Token(Token = "0x4001600")]
	[FieldOffset(Offset = "0x70")]
	public float equipDistance;

	[Token(Token = "0x4001601")]
	[FieldOffset(Offset = "0x74")]
	public int wallKinds;

	[Token(Token = "0x4001602")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024zTXbOH> _0024WmIjEt;

	[Token(Token = "0x4001603")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<VestPickup> _0024fLBRXz;

	[Token(Token = "0x4001604")]
	[FieldOffset(Offset = "0x88")]
	private AudioSource _0024meaJTn;

	[Token(Token = "0x4001605")]
	[FieldOffset(Offset = "0x90")]
	private float _0024PwkiKr;

	[CompilerGenerated]
	[Token(Token = "0x4001606")]
	[FieldOffset(Offset = "0x94")]
	private int _0024rUEHwm;

	[CompilerGenerated]
	[Token(Token = "0x4001607")]
	[FieldOffset(Offset = "0x98")]
	private float _0024jPZihm;

	[Token(Token = "0x4001608")]
	[FieldOffset(Offset = "0x9C")]
	private bool _0024RaQtIN;

	[Token(Token = "0x4001609")]
	[FieldOffset(Offset = "0xA0")]
	public int peopleLayer;

	[Token(Token = "0x400160A")]
	[FieldOffset(Offset = "0xA8")]
	private Collider[] _0024FeOkjZ;

	[Token(Token = "0x17000251")]
	public static VestArmor _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600116F")]
		[Address(RVA = "0x1A26810", Offset = "0x1A22810", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001170")]
		[Address(RVA = "0x1A26858", Offset = "0x1A22858", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000252")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6001171")]
		[Address(RVA = "0x1A268B0", Offset = "0x1A228B0", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001172")]
		[Address(RVA = "0x1A268B8", Offset = "0x1A228B8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000253")]
	public float _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6001173")]
		[Address(RVA = "0x1A268C0", Offset = "0x1A228C0", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001174")]
		[Address(RVA = "0x1A268C8", Offset = "0x1A228C8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000254")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6001175")]
		[Address(RVA = "0x1A268D0", Offset = "0x1A228D0", Length = "0x40")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000255")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6001176")]
		[Address(RVA = "0x1A26910", Offset = "0x1A22910", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000256")]
	public Vector3 _0024yOjqiO
	{
		[Token(Token = "0x6001177")]
		[Address(RVA = "0x1A26918", Offset = "0x1A22918", Length = "0x84")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001178")]
	[Address(RVA = "0x1A2524C", Offset = "0x1A2124C", Length = "0x138")]
	public void _0024ZYdlvF(bool _1)
	{
	}

	[Token(Token = "0x6001179")]
	[Address(RVA = "0x1A269CC", Offset = "0x1A229CC", Length = "0x58")]
	private void Awake()
	{
	}

	[Token(Token = "0x600117A")]
	[Address(RVA = "0x1A26A24", Offset = "0x1A22A24", Length = "0x3DC")]
	private void Start()
	{
	}

	[Token(Token = "0x600117B")]
	[Address(RVA = "0x1A270CC", Offset = "0x1A230CC", Length = "0x2A4")]
	public void _0024CAjAhz(Collider _1)
	{
	}

	[Token(Token = "0x600117C")]
	[Address(RVA = "0x1A26E00", Offset = "0x1A22E00", Length = "0x1A0")]
	public VestPickup _0024CkBMnJ(int _1, Vector3 _2, Quaternion _3, float _4)
	{
		return null;
	}

	[Token(Token = "0x600117D")]
	[Address(RVA = "0x1A27370", Offset = "0x1A23370", Length = "0x3F4")]
	public VestPickup _0024zvDCyJ(string _1, Mesh _2, Vector3 _3, Material _4, Vector3 _5, Quaternion _6)
	{
		return null;
	}

	[Token(Token = "0x600117E")]
	[Address(RVA = "0x1A27764", Offset = "0x1A23764", Length = "0x164")]
	public static float _0024VcbSNE(VestPickup _1, Vector3 _2)
	{
		return 0f;
	}

	[Token(Token = "0x600117F")]
	[Address(RVA = "0x1A278C8", Offset = "0x1A238C8", Length = "0x144")]
	public VestPickup _0024fsuNLW(Vector3 _1, float _2)
	{
		return null;
	}

	[Token(Token = "0x6001180")]
	[Address(RVA = "0x1A27A0C", Offset = "0x1A23A0C", Length = "0x2C4")]
	public bool _0024lwGYMW(VestPickup _1)
	{
		return false;
	}

	[Token(Token = "0x6001181")]
	[Address(RVA = "0x1A280A4", Offset = "0x1A240A4", Length = "0x80")]
	public void _0024IECaKA(int _1)
	{
	}

	[Token(Token = "0x6001182")]
	[Address(RVA = "0x1A28124", Offset = "0x1A24124", Length = "0xA0")]
	public void _0024gDQmLH()
	{
	}

	[Token(Token = "0x6001183")]
	[Address(RVA = "0x1A2699C", Offset = "0x1A2299C", Length = "0x30")]
	public void _0024cSXLNs()
	{
	}

	[Token(Token = "0x6001184")]
	[Address(RVA = "0x1A27CD0", Offset = "0x1A23CD0", Length = "0x2CC")]
	private void _0024diLujz(float _1)
	{
	}

	[Token(Token = "0x6001185")]
	[Address(RVA = "0x1A2835C", Offset = "0x1A2435C", Length = "0xC4")]
	public float _0024tDaBNE(float _1, bool _2)
	{
		return 0f;
	}

	[Token(Token = "0x6001186")]
	[Address(RVA = "0x1A28420", Offset = "0x1A24420", Length = "0x198")]
	private void _0024lVKaWX()
	{
	}

	[Token(Token = "0x6001187")]
	[Address(RVA = "0x1A1B400", Offset = "0x1A17400", Length = "0x100")]
	public void _0024CbLaza(Transform _1, int _2)
	{
	}

	[Token(Token = "0x6001188")]
	[Address(RVA = "0x1A285B8", Offset = "0x1A245B8", Length = "0x35C")]
	public void _0024NHxANv(Transform _1, int _2, bool _3)
	{
	}

	[Token(Token = "0x6001189")]
	[Address(RVA = "0x1A1B500", Offset = "0x1A17500", Length = "0x108")]
	public static Transform _0024ghyaHj(GorillaBodyRig _1)
	{
		return null;
	}

	[Token(Token = "0x600118A")]
	[Address(RVA = "0x1A27F9C", Offset = "0x1A23F9C", Length = "0x108")]
	public void _0024zyxqko(string _1, float _2)
	{
	}

	[Token(Token = "0x600118B")]
	[Address(RVA = "0x1A28914", Offset = "0x1A24914", Length = "0x4D0")]
	private void Update()
	{
	}

	[Token(Token = "0x600118C")]
	[Address(RVA = "0x1A28DE4", Offset = "0x1A24DE4", Length = "0x124")]
	public VestArmor()
	{
	}
}
