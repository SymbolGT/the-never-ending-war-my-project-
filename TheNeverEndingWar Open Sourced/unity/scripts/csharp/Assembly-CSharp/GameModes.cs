using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000190")]
public class GameModes : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000FA0")]
	private static GameModes _0024JGEADs;

	[Token(Token = "0x4000FA1")]
	public const byte _0024slUokr = 22;

	[Token(Token = "0x4000FA2")]
	public const int _0024CUzvlJ = 0;

	[Token(Token = "0x4000FA3")]
	public const int _0024AaKlrz = 1;

	[Token(Token = "0x4000FA4")]
	public const int _0024ZPtZjJ = 2;

	[Token(Token = "0x4000FA5")]
	[FieldOffset(Offset = "0x20")]
	public string[] titles;

	[Token(Token = "0x4000FA6")]
	[FieldOffset(Offset = "0x28")]
	public string[] shortTitles;

	[Token(Token = "0x4000FA7")]
	[FieldOffset(Offset = "0x30")]
	public string[] abouts;

	[Token(Token = "0x4000FA8")]
	[FieldOffset(Offset = "0x38")]
	public int[] onlyOnMap;

	[Token(Token = "0x4000FA9")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] modePads;

	[Token(Token = "0x4000FAA")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshPro[] modeLabels;

	[Token(Token = "0x4000FAB")]
	[FieldOffset(Offset = "0x50")]
	public Renderer[] modeLights;

	[Token(Token = "0x4000FAC")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 padSize;

	[Token(Token = "0x4000FAD")]
	[FieldOffset(Offset = "0x68")]
	public HillZone[] hills;

	[Token(Token = "0x4000FAE")]
	[FieldOffset(Offset = "0x70")]
	public int killLimit;

	[Token(Token = "0x4000FAF")]
	[FieldOffset(Offset = "0x74")]
	public int hillLimit;

	[Token(Token = "0x4000FB0")]
	[FieldOffset(Offset = "0x78")]
	public float captureTime;

	[Token(Token = "0x4000FB1")]
	[FieldOffset(Offset = "0x7C")]
	public float bannerTime;

	[Token(Token = "0x4000FB2")]
	[FieldOffset(Offset = "0x80")]
	public float townTime;

	[CompilerGenerated]
	[Token(Token = "0x4000FB3")]
	[FieldOffset(Offset = "0x84")]
	private int _0024TxPTxp;

	[CompilerGenerated]
	[Token(Token = "0x4000FB4")]
	[FieldOffset(Offset = "0x88")]
	private int _0024qaekZp;

	[CompilerGenerated]
	[Token(Token = "0x4000FB5")]
	[FieldOffset(Offset = "0x8C")]
	private int _0024mmkovw;

	[CompilerGenerated]
	[Token(Token = "0x4000FB6")]
	[FieldOffset(Offset = "0x90")]
	private float _0024HaNRLd;

	[CompilerGenerated]
	[Token(Token = "0x4000FB7")]
	[FieldOffset(Offset = "0x94")]
	private bool _0024GJIVcr;

	[Token(Token = "0x4000FB8")]
	[FieldOffset(Offset = "0x98")]
	public readonly int[] scores;

	[Token(Token = "0x4000FB9")]
	[FieldOffset(Offset = "0xA0")]
	public readonly int[] votes;

	[Token(Token = "0x4000FBA")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Dictionary<string, int> _0024TUgupD;

	[Token(Token = "0x4000FBB")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024rGsUdC;

	[Token(Token = "0x4000FBC")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024irqLsO;

	[Token(Token = "0x4000FBD")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024DDINac;

	[Token(Token = "0x4000FBE")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024ZRYxtq;

	[Token(Token = "0x4000FBF")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024gtIWNV;

	[Token(Token = "0x4000FC0")]
	[FieldOffset(Offset = "0xC8")]
	private MaterialPropertyBlock _0024pDWGUj;

	[Token(Token = "0x4000FC1")]
	[FieldOffset(Offset = "0xD0")]
	private readonly Transform[] _0024JnRunL;

	[Token(Token = "0x4000FC2")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024UaZOsn;

	[Token(Token = "0x4000FC3")]
	[FieldOffset(Offset = "0xDC")]
	private bool _0024yLBYgI;

	[Token(Token = "0x17000184")]
	public static GameModes _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0x19A4240", Offset = "0x19A0240", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x19A4288", Offset = "0x19A0288", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000185")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x19A42E0", Offset = "0x19A02E0", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x19A42E8", Offset = "0x19A02E8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000186")]
	public int _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0x19A42F0", Offset = "0x19A02F0", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0x19A42F8", Offset = "0x19A02F8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000187")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0x19A4300", Offset = "0x19A0300", Length = "0x24")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000188")]
	public int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0x19A4324", Offset = "0x19A0324", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0x19A432C", Offset = "0x19A032C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000189")]
	public float _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x19A4334", Offset = "0x19A0334", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x19A433C", Offset = "0x19A033C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700018A")]
	public bool _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x19A4344", Offset = "0x19A0344", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x19A434C", Offset = "0x19A034C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700018B")]
	public int _0024OrCBuW
	{
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x19A4354", Offset = "0x19A0354", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x1700018C")]
	public int _0024IVYkWz
	{
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x19A435C", Offset = "0x19A035C", Length = "0x58")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x6000C6E")]
	[Address(RVA = "0x19A43B4", Offset = "0x19A03B4", Length = "0xA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000C6F")]
	[Address(RVA = "0x19A4458", Offset = "0x19A0458", Length = "0xFC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000C70")]
	[Address(RVA = "0x19A4554", Offset = "0x19A0554", Length = "0xFC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000C71")]
	[Address(RVA = "0x19A4650", Offset = "0x19A0650", Length = "0x2C")]
	private void _0024TyWGSE()
	{
	}

	[Token(Token = "0x6000C72")]
	[Address(RVA = "0x19A467C", Offset = "0x19A067C", Length = "0x108")]
	private static string _0024bIcsRO()
	{
		return null;
	}

	[Token(Token = "0x6000C73")]
	[Address(RVA = "0x19A4784", Offset = "0x19A0784", Length = "0x78")]
	public string _0024rmuYvm(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000C74")]
	[Address(RVA = "0x19A47FC", Offset = "0x19A07FC", Length = "0x70")]
	public string _0024hPjZeE(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000C75")]
	[Address(RVA = "0x19A486C", Offset = "0x19A086C", Length = "0x168")]
	public string _0024YeKBhk()
	{
		return null;
	}

	[Token(Token = "0x6000C76")]
	[Address(RVA = "0x19A49D4", Offset = "0x19A09D4", Length = "0x78")]
	public string _0024ByBBgR(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000C77")]
	[Address(RVA = "0x19A4A4C", Offset = "0x19A0A4C", Length = "0x9C")]
	public void _0024fVCjSD(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000C78")]
	[Address(RVA = "0x19A4AE8", Offset = "0x19A0AE8", Length = "0x1C8")]
	public void _0024iesTdb(Func<string, bool> _1)
	{
	}

	[Token(Token = "0x6000C79")]
	[Address(RVA = "0x19A4CB0", Offset = "0x19A0CB0", Length = "0x40")]
	public bool _0024zRzbjN(int _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x6000C7A")]
	[Address(RVA = "0x19A4CF0", Offset = "0x19A0CF0", Length = "0x1E4")]
	public int _0024ybevpS(int _1)
	{
		return 0;
	}

	[Token(Token = "0x6000C7B")]
	[Address(RVA = "0x19A4ED4", Offset = "0x19A0ED4", Length = "0x150")]
	public void _0024hxiOuc(int _1)
	{
	}

	[Token(Token = "0x6000C7C")]
	[Address(RVA = "0x19A5024", Offset = "0x19A1024", Length = "0x14")]
	public float _0024ihPMkp(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000C7D")]
	[Address(RVA = "0x19A5038", Offset = "0x19A1038", Length = "0x34")]
	public void _0024TdJmZy()
	{
	}

	[Token(Token = "0x6000C7E")]
	[Address(RVA = "0x19A506C", Offset = "0x19A106C", Length = "0x28")]
	public void _0024AhDRrh(int _1)
	{
	}

	[Token(Token = "0x6000C7F")]
	[Address(RVA = "0x19A5094", Offset = "0x19A1094", Length = "0x58")]
	public int _0024lnRWvQ()
	{
		return 0;
	}

	[Token(Token = "0x6000C80")]
	[Address(RVA = "0x19A50EC", Offset = "0x19A10EC", Length = "0x154")]
	private void _0024VeyRBt(int _1, int _2)
	{
	}

	[Token(Token = "0x6000C81")]
	[Address(RVA = "0x19A5240", Offset = "0x19A1240", Length = "0xAA0")]
	public void _0024jSfytL(bool _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000C82")]
	[Address(RVA = "0x19A6594", Offset = "0x19A2594", Length = "0x2F8")]
	public int _0024FhUNUQ(byte[] _1, int _2)
	{
		return 0;
	}

	[Token(Token = "0x6000C83")]
	[Address(RVA = "0x19A688C", Offset = "0x19A288C", Length = "0x20C")]
	public void _0024RgafhA(byte[] _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000C84")]
	[Address(RVA = "0x19A5CE0", Offset = "0x19A1CE0", Length = "0x424")]
	private void _0024XKlEqu(int _1)
	{
	}

	[Token(Token = "0x6000C85")]
	[Address(RVA = "0x19A6A98", Offset = "0x19A2A98", Length = "0x1D4")]
	private void _0024bqKxRD(int _1)
	{
	}

	[Token(Token = "0x6000C86")]
	[Address(RVA = "0x19A6104", Offset = "0x19A2104", Length = "0x490")]
	private void _0024GjEKxJ(int _1)
	{
	}

	[Token(Token = "0x6000C87")]
	[Address(RVA = "0x19A6C6C", Offset = "0x19A2C6C", Length = "0x4C8")]
	public string _0024KwZDrl(float _1)
	{
		return null;
	}

	[Token(Token = "0x6000C88")]
	[Address(RVA = "0x19A7134", Offset = "0x19A3134", Length = "0x3A4")]
	private static string _0024YYSJTw(float _1)
	{
		return null;
	}

	[Token(Token = "0x6000C89")]
	[Address(RVA = "0x19A7604", Offset = "0x19A3604", Length = "0x104")]
	public string _0024lQxBLT()
	{
		return null;
	}

	[Token(Token = "0x6000C8A")]
	[Address(RVA = "0x19A74D8", Offset = "0x19A34D8", Length = "0x12C")]
	private static string _0024OOKYvw(float _1)
	{
		return null;
	}

	[Token(Token = "0x6000C8B")]
	[Address(RVA = "0x19A7708", Offset = "0x19A3708", Length = "0x408")]
	public GameModes()
	{
	}
}
