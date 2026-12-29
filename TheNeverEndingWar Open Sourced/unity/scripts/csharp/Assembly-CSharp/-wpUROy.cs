using System;
using System.Collections.Generic;
using Cpp2ILInjected;

[Token(Token = "0x200007F")]
public static class _0024wpUROy
{
	[Serializable]
	[Token(Token = "0x2000080")]
	public class Kill
	{
		[Token(Token = "0x40004F9")]
		[FieldOffset(Offset = "0x10")]
		public string n;

		[Token(Token = "0x40004FA")]
		[FieldOffset(Offset = "0x18")]
		public string killer;

		[Token(Token = "0x40004FB")]
		[FieldOffset(Offset = "0x20")]
		public string victim;

		[Token(Token = "0x40004FC")]
		[FieldOffset(Offset = "0x28")]
		public string gun;

		[Token(Token = "0x40004FD")]
		[FieldOffset(Offset = "0x30")]
		public string mode;

		[Token(Token = "0x40004FE")]
		[FieldOffset(Offset = "0x38")]
		public int killer_team;

		[Token(Token = "0x40004FF")]
		[FieldOffset(Offset = "0x3C")]
		public int victim_team;

		[Token(Token = "0x4000500")]
		[FieldOffset(Offset = "0x40")]
		public int ago;

		[Token(Token = "0x6000395")]
		[Address(RVA = "0x1A9A758", Offset = "0x1A96758", Length = "0x74")]
		public Kill()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000081")]
	public class Sight
	{
		[Token(Token = "0x4000501")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4000502")]
		[FieldOffset(Offset = "0x18")]
		public string what;

		[Token(Token = "0x4000503")]
		[FieldOffset(Offset = "0x20")]
		public int times;

		[Token(Token = "0x6000396")]
		[Address(RVA = "0x1A9AED0", Offset = "0x1A96ED0", Length = "0x8")]
		public Sight()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000082")]
	private class Page
	{
		[Token(Token = "0x4000504")]
		[FieldOffset(Offset = "0x10")]
		public string room;

		[Token(Token = "0x4000505")]
		[FieldOffset(Offset = "0x18")]
		public long listed;

		[Token(Token = "0x4000506")]
		[FieldOffset(Offset = "0x20")]
		public int cut;

		[Token(Token = "0x4000507")]
		[FieldOffset(Offset = "0x24")]
		public int tries;

		[Token(Token = "0x4000508")]
		[FieldOffset(Offset = "0x28")]
		public int nat;

		[Token(Token = "0x4000509")]
		[FieldOffset(Offset = "0x2C")]
		public bool back;

		[Token(Token = "0x400050A")]
		[FieldOffset(Offset = "0x30")]
		public List<Kill> list;

		[Token(Token = "0x400050B")]
		[FieldOffset(Offset = "0x38")]
		public List<Kill> saw;

		[Token(Token = "0x400050C")]
		[FieldOffset(Offset = "0x40")]
		public List<string> here;

		[Token(Token = "0x400050D")]
		[FieldOffset(Offset = "0x48")]
		public List<string> none;

		[Token(Token = "0x400050E")]
		[FieldOffset(Offset = "0x50")]
		public List<Sight> seen;

		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1A9B0E8", Offset = "0x1A970E8", Length = "0x178")]
		public Page()
		{
		}
	}

	[Token(Token = "0x2000083")]
	private class _0024JoBSwh
	{
		[Token(Token = "0x400050F")]
		[FieldOffset(Offset = "0x10")]
		public Kill _0024sSclBt;

		[Token(Token = "0x4000510")]
		[FieldOffset(Offset = "0x18")]
		public string _0024AynqvE;

		[Token(Token = "0x4000511")]
		[FieldOffset(Offset = "0x20")]
		public float _0024QVlDOa;

		[Token(Token = "0x6000398")]
		[Address(RVA = "0x1A9A544", Offset = "0x1A96544", Length = "0x8")]
		public _0024JoBSwh()
		{
		}
	}

	[Token(Token = "0x2000084")]
	private class _0024oMigOg
	{
		[Token(Token = "0x4000512")]
		[FieldOffset(Offset = "0x10")]
		public Sight _0024RHjpdD;

		[Token(Token = "0x4000513")]
		[FieldOffset(Offset = "0x18")]
		public string _0024JyIUcS;

		[Token(Token = "0x4000514")]
		[FieldOffset(Offset = "0x20")]
		public float _0024lwBgJM;

		[Token(Token = "0x6000399")]
		[Address(RVA = "0x1A9AEC8", Offset = "0x1A96EC8", Length = "0x8")]
		public _0024oMigOg()
		{
		}
	}

	[Token(Token = "0x40004E7")]
	public const int _0024qMpZIU = 16;

	[Token(Token = "0x40004E8")]
	private const int _0024OlOFte = 30;

	[Token(Token = "0x40004E9")]
	private const int _0024nqJbxC = 120;

	[Token(Token = "0x40004EA")]
	private const float _0024qoUIpY = 590f;

	[Token(Token = "0x40004EB")]
	private const float _0024qIggyw = 60f;

	[Token(Token = "0x40004EC")]
	private static readonly List<_0024JoBSwh> _0024NTIZfM;

	[Token(Token = "0x40004ED")]
	private static readonly List<_0024JoBSwh> _0024wnDeBf;

	[Token(Token = "0x40004EE")]
	private static readonly List<_0024JoBSwh> _0024EcOQgA;

	[Token(Token = "0x40004EF")]
	private static readonly List<_0024oMigOg> _0024GnkWLT;

	[Token(Token = "0x40004F0")]
	private static readonly Dictionary<string, float> _0024mPcxzZ;

	[Token(Token = "0x40004F1")]
	private static readonly List<_0024JoBSwh> _0024gvTRqa;

	[Token(Token = "0x40004F2")]
	private static readonly List<_0024JoBSwh> _0024QPXlyn;

	[Token(Token = "0x40004F3")]
	private static readonly List<_0024oMigOg> _0024bqkAEZ;

	[Token(Token = "0x40004F4")]
	private static float _0024VvUjPW;

	[Token(Token = "0x40004F5")]
	private static float _0024OltaMN;

	[Token(Token = "0x40004F6")]
	private static float _0024YdZOal;

	[Token(Token = "0x40004F7")]
	private static int _0024ZsTCYE;

	[Token(Token = "0x40004F8")]
	private static int _0024lJxjfi;

	[Token(Token = "0x17000082")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x1A8AF44", Offset = "0x1A86F44", Length = "0x6C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000083")]
	private static float _0024TuhcKq
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1A99D10", Offset = "0x1A95D10", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000084")]
	private static string _0024RNniif
	{
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1A99D18", Offset = "0x1A95D18", Length = "0xBC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000085")]
	private static string _0024rBVOZE
	{
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x1A99DD4", Offset = "0x1A95DD4", Length = "0x154")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000086")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x1A9AED8", Offset = "0x1A96ED8", Length = "0x178")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000087")]
	public static bool _0024yOjqiO
	{
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x1A8AAC4", Offset = "0x1A86AC4", Length = "0x1D8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x1A99AFC", Offset = "0x1A95AFC", Length = "0x214")]
	public static void _0024VwfQJM()
	{
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1A99F28", Offset = "0x1A95F28", Length = "0x1C")]
	private static bool _0024YpFesa(char _1)
	{
		return false;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1A99F44", Offset = "0x1A95F44", Length = "0xC8")]
	private static bool _0024xmGlge(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x1A9A00C", Offset = "0x1A9600C", Length = "0x188")]
	private static string _0024gUOXSi(byte[] _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x1A9A194", Offset = "0x1A96194", Length = "0xF0")]
	private static void _0024rCQbQW(string _1, byte[] _2, ref int _3)
	{
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x1A9A284", Offset = "0x1A96284", Length = "0x2B8")]
	private static void _0024rnFdOm(List<_0024JoBSwh> _1, Kill _2, string _3)
	{
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x1A9A54C", Offset = "0x1A9654C", Length = "0x20C")]
	public static string _0024wxHTdq(string _1, string _2)
	{
		return null;
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x1A9A7CC", Offset = "0x1A967CC", Length = "0xA0")]
	public static void _0024zZoWhm(string _1, string _2, byte[] _3, ref int _4)
	{
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x1A9A86C", Offset = "0x1A9686C", Length = "0x80")]
	public static void _0024rnXzel(string _1, byte[] _2, ref int _3)
	{
	}

	[Token(Token = "0x600038B")]
	[Address(RVA = "0x1A9A8EC", Offset = "0x1A968EC", Length = "0x154")]
	public static void _0024zPwvMd(string _1, byte[] _2, int _3, int _4)
	{
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x1A9AA40", Offset = "0x1A96A40", Length = "0x1B0")]
	public static void _0024hWCTsa(string _1, string _2, byte[] _3, int _4, int _5)
	{
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x1A9ABF0", Offset = "0x1A96BF0", Length = "0x2D0")]
	public static void _0024NkypUc(string _1, string _2, int _3 = 1)
	{
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x1A91FFC", Offset = "0x1A8DFFC", Length = "0x168")]
	public static void _0024VBvPCo(string _1)
	{
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x1A8F7C0", Offset = "0x1A8B7C0", Length = "0x1158")]
	public static string _0024mIMdbD()
	{
		return null;
	}

	[Token(Token = "0x6000392")]
	[Address(RVA = "0x1A90918", Offset = "0x1A8C918", Length = "0x60C")]
	public static void _0024YCtVcC(int _1, string[] _2)
	{
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x1A90F24", Offset = "0x1A8CF24", Length = "0xB0")]
	public static void _0024UtfJDD()
	{
	}
}
