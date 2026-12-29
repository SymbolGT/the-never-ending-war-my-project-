using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(620)]
[Token(Token = "0x200020D")]
public class Traitors : MonoBehaviour
{
	[Token(Token = "0x200020E")]
	public enum Role : byte
	{
		[Token(Token = "0x40015EF")]
		None,
		[Token(Token = "0x40015F0")]
		Innocent,
		[Token(Token = "0x40015F1")]
		Traitor,
		[Token(Token = "0x40015F2")]
		Hero
	}

	[Token(Token = "0x200020F")]
	private class _0024vUpSgj
	{
		[Token(Token = "0x40015F3")]
		[FieldOffset(Offset = "0x10")]
		public Role _0024ERgGZO;

		[Token(Token = "0x40015F4")]
		[FieldOffset(Offset = "0x11")]
		public bool _0024AYlJEB;

		[Token(Token = "0x600116E")]
		[Address(RVA = "0x1A2202C", Offset = "0x1A1E02C", Length = "0x8")]
		public _0024vUpSgj()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40015C7")]
	private static Traitors _0024uGUuRz;

	[Token(Token = "0x40015C8")]
	public const byte _0024gCZgVl = 23;

	[Token(Token = "0x40015C9")]
	public const byte _0024iYzKZh = 26;

	[Token(Token = "0x40015CA")]
	[FieldOffset(Offset = "0x20")]
	public string traitorGun;

	[Token(Token = "0x40015CB")]
	[FieldOffset(Offset = "0x28")]
	public string heroGun;

	[Token(Token = "0x40015CC")]
	[FieldOffset(Offset = "0x30")]
	public int heroMistakes;

	[Token(Token = "0x40015CD")]
	[FieldOffset(Offset = "0x34")]
	public int playersPerTraitor;

	[Token(Token = "0x40015CE")]
	[FieldOffset(Offset = "0x38")]
	public float graceTime;

	[Token(Token = "0x40015CF")]
	[FieldOffset(Offset = "0x3C")]
	public float takeReach;

	[Token(Token = "0x40015D0")]
	[FieldOffset(Offset = "0x40")]
	public Color innocentColor;

	[Token(Token = "0x40015D1")]
	[FieldOffset(Offset = "0x50")]
	public Color traitorColor;

	[Token(Token = "0x40015D2")]
	[FieldOffset(Offset = "0x60")]
	public Color heroColor;

	[Token(Token = "0x40015D3")]
	[FieldOffset(Offset = "0x70")]
	private readonly Dictionary<uint, _0024vUpSgj> _0024vKxyeH;

	[Token(Token = "0x40015D4")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<uint> _0024dnPpag;

	[Token(Token = "0x40015D5")]
	private const int _0024KdLJEM = 64;

	[Token(Token = "0x40015D6")]
	[FieldOffset(Offset = "0x80")]
	private readonly byte[] _0024GBFcNL;

	[Token(Token = "0x40015D7")]
	[FieldOffset(Offset = "0x88")]
	private readonly byte[] _0024pyGTWG;

	[Token(Token = "0x40015D8")]
	[FieldOffset(Offset = "0x90")]
	private byte _0024lBCkWn;

	[Token(Token = "0x40015D9")]
	[FieldOffset(Offset = "0x91")]
	private bool _0024QDppVp;

	[Token(Token = "0x40015DA")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024lgEEke;

	[Token(Token = "0x40015DB")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<uint, float> _0024nMpBRS;

	[Token(Token = "0x40015DC")]
	[FieldOffset(Offset = "0xA0")]
	private readonly Dictionary<uint, float> _0024tFZZhR;

	[Token(Token = "0x40015DD")]
	[FieldOffset(Offset = "0xA8")]
	private int _0024HLpqAO;

	[Token(Token = "0x40015DE")]
	[FieldOffset(Offset = "0xAC")]
	private bool _0024qxpnVV;

	[Token(Token = "0x40015DF")]
	[FieldOffset(Offset = "0xAD")]
	private bool _0024mWBpZi;

	[Token(Token = "0x40015E0")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024tOBbEG;

	[Token(Token = "0x40015E1")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024zlcHIm;

	[Token(Token = "0x40015E2")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024MQkxAE;

	[Token(Token = "0x40015E3")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024psPvzT;

	[Token(Token = "0x40015E4")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024vngHOx;

	[Token(Token = "0x40015E5")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024pqQroy;

	[Token(Token = "0x40015E6")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 _0024zsrtnU;

	[Token(Token = "0x40015E7")]
	[FieldOffset(Offset = "0xD4")]
	private Vector3 _0024NFAimS;

	[Token(Token = "0x40015E8")]
	[FieldOffset(Offset = "0xE0")]
	private bool _0024ezZEhy;

	[Token(Token = "0x40015E9")]
	[FieldOffset(Offset = "0xE8")]
	private GameObject _0024CHuQhx;

	[Token(Token = "0x40015EA")]
	[FieldOffset(Offset = "0xF0")]
	private float _0024DQwrxg;

	[Token(Token = "0x40015EB")]
	[FieldOffset(Offset = "0xF4")]
	private int _0024NFskef;

	[Token(Token = "0x40015EC")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024ZRRDef;

	[CompilerGenerated]
	[Token(Token = "0x40015ED")]
	[FieldOffset(Offset = "0x100")]
	private string _0024Jjwszv;

	[Token(Token = "0x17000249")]
	public static Traitors _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001137")]
		[Address(RVA = "0x1A20E00", Offset = "0x1A1CE00", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001138")]
		[Address(RVA = "0x1A20E48", Offset = "0x1A1CE48", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x1700024A")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6001139")]
		[Address(RVA = "0x1A20EA0", Offset = "0x1A1CEA0", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x600113A")]
		[Address(RVA = "0x1A20EA8", Offset = "0x1A1CEA8", Length = "0x10")]
		private set
		{
		}
	}

	[Token(Token = "0x1700024B")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600113B")]
		[Address(RVA = "0x1A1941C", Offset = "0x1A1541C", Length = "0x14C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700024C")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x600113C")]
		[Address(RVA = "0x1A1A7BC", Offset = "0x1A167BC", Length = "0x80")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700024D")]
	public Role _0024RDPaOs
	{
		[Token(Token = "0x600113D")]
		[Address(RVA = "0x1A1F190", Offset = "0x1A1B190", Length = "0x38")]
		get
		{
			return Role.None;
		}
	}

	[Token(Token = "0x1700024E")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600113E")]
		[Address(RVA = "0x1A2105C", Offset = "0x1A1D05C", Length = "0x50")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700024F")]
	public int _0024WGppCI
	{
		[Token(Token = "0x600113F")]
		[Address(RVA = "0x1A210AC", Offset = "0x1A1D0AC", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000250")]
	public byte _0024OrCBuW
	{
		[Token(Token = "0x6001140")]
		[Address(RVA = "0x1A210B4", Offset = "0x1A1D0B4", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x6001141")]
	[Address(RVA = "0x1A210BC", Offset = "0x1A1D0BC", Length = "0x90")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001142")]
	[Address(RVA = "0x1A2114C", Offset = "0x1A1D14C", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001143")]
	[Address(RVA = "0x1A211CC", Offset = "0x1A1D1CC", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001144")]
	[Address(RVA = "0x1A2124C", Offset = "0x1A1D24C", Length = "0x2C")]
	private void _0024yhnZuX()
	{
	}

	[Token(Token = "0x6001145")]
	[Address(RVA = "0x1A20EB8", Offset = "0x1A1CEB8", Length = "0x108")]
	private static string _0024nsvnMH()
	{
		return null;
	}

	[Token(Token = "0x6001146")]
	[Address(RVA = "0x1A21304", Offset = "0x1A1D304", Length = "0x78")]
	public static uint _0024uQCQau(string _1)
	{
		return 0u;
	}

	[Token(Token = "0x6001147")]
	[Address(RVA = "0x1A20FC0", Offset = "0x1A1CFC0", Length = "0x9C")]
	private _0024vUpSgj _0024BDThnj(string _1)
	{
		return null;
	}

	[Token(Token = "0x6001148")]
	[Address(RVA = "0x1A1AA24", Offset = "0x1A16A24", Length = "0x84")]
	public static bool _0024JcZzpy(string _1)
	{
		return false;
	}

	[Token(Token = "0x6001149")]
	[Address(RVA = "0x1A2137C", Offset = "0x1A1D37C", Length = "0xB8")]
	public static bool _0024UybcHR(string _1)
	{
		return false;
	}

	[Token(Token = "0x600114A")]
	[Address(RVA = "0x1A21434", Offset = "0x1A1D434", Length = "0x78")]
	public Color _0024lLWtUp(Role _1)
	{
		return default;
	}

	[Token(Token = "0x600114B")]
	[Address(RVA = "0x1A214AC", Offset = "0x1A1D4AC", Length = "0x8C")]
	public static string _0024uwqcCi(Role _1)
	{
		return null;
	}

	[Token(Token = "0x600114C")]
	[Address(RVA = "0x1A21538", Offset = "0x1A1D538", Length = "0x30")]
	private static int _0024syNLyw(int _1, int _2)
	{
		return 0;
	}

	[Token(Token = "0x600114D")]
	[Address(RVA = "0x1A21568", Offset = "0x1A1D568", Length = "0x5C0")]
	public void _0024MSXrjR()
	{
	}

	[Token(Token = "0x600114E")]
	[Address(RVA = "0x1A21B28", Offset = "0x1A1DB28", Length = "0x27C")]
	private void _0024tdFoRS(List<uint> _1)
	{
	}

	[Token(Token = "0x600114F")]
	[Address(RVA = "0x1A21F14", Offset = "0x1A1DF14", Length = "0x118")]
	private static void _0024odXkkS(List<uint> _1, int _2, Dictionary<uint, float> _3)
	{
	}

	[Token(Token = "0x6001150")]
	[Address(RVA = "0x1A22068", Offset = "0x1A1E068", Length = "0x84")]
	private static float _0024HCUGyN(uint _1, Dictionary<uint, float> _2)
	{
		return 0f;
	}

	[Token(Token = "0x6001151")]
	[Address(RVA = "0x1A22034", Offset = "0x1A1E034", Length = "0x34")]
	private void _0024dECRsB()
	{
	}

	[Token(Token = "0x6001152")]
	[Address(RVA = "0x1A220EC", Offset = "0x1A1E0EC", Length = "0x1D0")]
	private void _0024fLuOSx(Dictionary<uint, float> _1, Role _2)
	{
	}

	[Token(Token = "0x6001153")]
	[Address(RVA = "0x1A21DA4", Offset = "0x1A1DDA4", Length = "0x170")]
	private void _0024XQabfF(bool _1)
	{
	}

	[Token(Token = "0x6001154")]
	[Address(RVA = "0x1A222BC", Offset = "0x1A1E2BC", Length = "0x3D8")]
	private int _0024QufWsN()
	{
		return 0;
	}

	[Token(Token = "0x6001155")]
	[Address(RVA = "0x1A22694", Offset = "0x1A1E694", Length = "0x2D4")]
	public void _0024zefFVP(byte[] _1, int _2)
	{
	}

	[Token(Token = "0x6001156")]
	[Address(RVA = "0x1A22968", Offset = "0x1A1E968", Length = "0x14C")]
	private bool _0024pTJGdU()
	{
		return false;
	}

	[Token(Token = "0x6001157")]
	[Address(RVA = "0x1A21278", Offset = "0x1A1D278", Length = "0x8C")]
	private void _0024MSDdNr()
	{
	}

	[Token(Token = "0x6001158")]
	[Address(RVA = "0x1A22AB4", Offset = "0x1A1EAB4", Length = "0x4E0")]
	private void _0024UXXjkF()
	{
	}

	[Token(Token = "0x6001159")]
	[Address(RVA = "0x1A22F94", Offset = "0x1A1EF94", Length = "0x22C")]
	private void _0024PyNaME()
	{
	}

	[Token(Token = "0x600115A")]
	[Address(RVA = "0x1A231C0", Offset = "0x1A1F1C0", Length = "0x378")]
	private void _0024fMRRYb()
	{
	}

	[Token(Token = "0x600115B")]
	[Address(RVA = "0x1A23538", Offset = "0x1A1F538", Length = "0xA0")]
	public bool _0024ofUhRw(Vector3 _1, float _2, out Vector3 _3)
	{
		_3 = default;
		return false;
	}

	[Token(Token = "0x600115C")]
	[Address(RVA = "0x1A235D8", Offset = "0x1A1F5D8", Length = "0x318")]
	public bool _0024EITAWi(Vector3 _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x600115D")]
	[Address(RVA = "0x1A1DD4C", Offset = "0x1A19D4C", Length = "0x20")]
	public static bool _0024JtdXCW(uint _1)
	{
		return false;
	}

	[Token(Token = "0x600115E")]
	[Address(RVA = "0x1A1FA4C", Offset = "0x1A1BA4C", Length = "0x34")]
	public bool _0024OHCQlu(string _1)
	{
		return false;
	}

	[Token(Token = "0x600115F")]
	[Address(RVA = "0x1A23A5C", Offset = "0x1A1FA5C", Length = "0xE8")]
	public bool _0024vdFSZv(int _1)
	{
		return false;
	}

	[Token(Token = "0x6001160")]
	[Address(RVA = "0x1A1DD6C", Offset = "0x1A19D6C", Length = "0x180")]
	public void _0024hTfbEL(int _1)
	{
	}

	[Token(Token = "0x6001161")]
	[Address(RVA = "0x1A238F0", Offset = "0x1A1F8F0", Length = "0x16C")]
	public void _0024zfhqWf(string _1, byte _2, int _3)
	{
	}

	[Token(Token = "0x6001162")]
	[Address(RVA = "0x1A23B44", Offset = "0x1A1FB44", Length = "0x1B8")]
	public static void _0024VLIPvU(string _1)
	{
	}

	[Token(Token = "0x6001163")]
	[Address(RVA = "0x1A23CFC", Offset = "0x1A1FCFC", Length = "0x3EC")]
	public static void _0024sHNNHQ(string _1)
	{
	}

	[Token(Token = "0x6001164")]
	[Address(RVA = "0x1A241D8", Offset = "0x1A201D8", Length = "0x1F0")]
	private void Update()
	{
	}

	[Token(Token = "0x6001165")]
	[Address(RVA = "0x1A243C8", Offset = "0x1A203C8", Length = "0x2F4")]
	private void _0024NCIZpM()
	{
	}

	[Token(Token = "0x6001166")]
	[Address(RVA = "0x1A246BC", Offset = "0x1A206BC", Length = "0x3C8")]
	private void _0024qGNnyx()
	{
	}

	[Token(Token = "0x6001167")]
	[Address(RVA = "0x1A25384", Offset = "0x1A21384", Length = "0x530")]
	private string _0024DmAAUQ()
	{
		return null;
	}

	[Token(Token = "0x6001168")]
	[Address(RVA = "0x1A25CE8", Offset = "0x1A21CE8", Length = "0x40C")]
	public string _0024WkMttg()
	{
		return null;
	}

	[Token(Token = "0x6001169")]
	[Address(RVA = "0x1A24A84", Offset = "0x1A20A84", Length = "0x26C")]
	private void _0024lGrbQr()
	{
	}

	[Token(Token = "0x600116A")]
	[Address(RVA = "0x1A24CF0", Offset = "0x1A20CF0", Length = "0x55C")]
	private void _0024ITGsZS(MapVote _1)
	{
	}

	[Token(Token = "0x600116B")]
	[Address(RVA = "0x1A2621C", Offset = "0x1A2221C", Length = "0x3D0")]
	private bool _0024rWzBJY()
	{
		return false;
	}

	[Token(Token = "0x600116C")]
	[Address(RVA = "0x1A260F4", Offset = "0x1A220F4", Length = "0x128")]
	private void _0024FJQHHb(string _1, ref int _2, ref int _3, ref bool _4)
	{
	}

	[Token(Token = "0x600116D")]
	[Address(RVA = "0x1A265EC", Offset = "0x1A225EC", Length = "0x224")]
	public Traitors()
	{
	}
}
