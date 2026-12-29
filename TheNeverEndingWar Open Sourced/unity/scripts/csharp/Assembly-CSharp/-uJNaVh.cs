using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000051")]
public class _0024uJNaVh : MonoBehaviour
{
	[Token(Token = "0x2000052")]
	private class _0024MmuTVa
	{
		[Token(Token = "0x400037A")]
		[FieldOffset(Offset = "0x10")]
		public float _0024RzEwUY;

		[Token(Token = "0x400037B")]
		[FieldOffset(Offset = "0x14")]
		public int _0024PeIsvq;

		[Token(Token = "0x400037C")]
		[FieldOffset(Offset = "0x18")]
		public int _0024theTnG;

		[Token(Token = "0x400037D")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024PUtzuD;

		[Token(Token = "0x400037E")]
		[FieldOffset(Offset = "0x20")]
		public float _0024tpvgvN;

		[Token(Token = "0x400037F")]
		[FieldOffset(Offset = "0x28")]
		public readonly Queue<float> _0024sHEBWy;

		[Token(Token = "0x4000380")]
		[FieldOffset(Offset = "0x30")]
		public int _0024kfYswv;

		[Token(Token = "0x4000381")]
		[FieldOffset(Offset = "0x34")]
		public int _0024EPwTJp;

		[Token(Token = "0x4000382")]
		[FieldOffset(Offset = "0x38")]
		public float _0024zRtdKq;

		[Token(Token = "0x4000383")]
		[FieldOffset(Offset = "0x3C")]
		public bool _0024SdLlLJ;

		[Token(Token = "0x4000384")]
		[FieldOffset(Offset = "0x40")]
		public Vector3 _0024KTldah;

		[Token(Token = "0x4000385")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024BJFEMe;

		[Token(Token = "0x4000386")]
		[FieldOffset(Offset = "0x50")]
		public float _0024dIAnCT;

		[Token(Token = "0x4000387")]
		[FieldOffset(Offset = "0x54")]
		public float _0024Fbhvuo;

		[Token(Token = "0x4000388")]
		[FieldOffset(Offset = "0x58")]
		public float _0024ZQSKBR;

		[Token(Token = "0x4000389")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024hIVQEO;

		[Token(Token = "0x400038A")]
		[FieldOffset(Offset = "0x60")]
		public readonly Queue<float> _0024UuqLes;

		[Token(Token = "0x400038B")]
		[FieldOffset(Offset = "0x68")]
		public float _0024RKJSJK;

		[Token(Token = "0x400038C")]
		[FieldOffset(Offset = "0x6C")]
		public float _0024csWoWS;

		[Token(Token = "0x400038D")]
		[FieldOffset(Offset = "0x70")]
		public int _0024IsABqP;

		[Token(Token = "0x400038E")]
		[FieldOffset(Offset = "0x74")]
		public float _0024lHOhuS;

		[Token(Token = "0x400038F")]
		[FieldOffset(Offset = "0x78")]
		public int _0024hnCNAB;

		[Token(Token = "0x4000390")]
		[FieldOffset(Offset = "0x80")]
		public readonly HashSet<int> _0024iTMjVi;

		[Token(Token = "0x4000391")]
		[FieldOffset(Offset = "0x88")]
		public float _0024czhMSA;

		[Token(Token = "0x4000392")]
		[FieldOffset(Offset = "0x8C")]
		public float _0024fsTMOS;

		[Token(Token = "0x4000393")]
		[FieldOffset(Offset = "0x90")]
		public int _0024WPgqUP;

		[Token(Token = "0x4000394")]
		[FieldOffset(Offset = "0x94")]
		public int _0024uYiaAI;

		[Token(Token = "0x4000395")]
		[FieldOffset(Offset = "0x98")]
		public float _0024qeYWVp;

		[Token(Token = "0x4000396")]
		[FieldOffset(Offset = "0x9C")]
		public float _0024VFmWEa;

		[Token(Token = "0x4000397")]
		[FieldOffset(Offset = "0xA0")]
		public float _0024biTkPu;

		[Token(Token = "0x4000398")]
		[FieldOffset(Offset = "0xA4")]
		public float _0024bmvldY;

		[Token(Token = "0x4000399")]
		[FieldOffset(Offset = "0xA8")]
		public float _0024blBopk;

		[Token(Token = "0x400039A")]
		[FieldOffset(Offset = "0xAC")]
		public float _0024WacPPb;

		[Token(Token = "0x400039B")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024RVtRlD;

		[Token(Token = "0x400039C")]
		[FieldOffset(Offset = "0xB4")]
		public float _0024tfbrBs;

		[Token(Token = "0x400039D")]
		[FieldOffset(Offset = "0xB8")]
		public float _0024qLkSfO;

		[Token(Token = "0x400039E")]
		[FieldOffset(Offset = "0xBC")]
		public int _0024xxCeAt;

		[Token(Token = "0x400039F")]
		[FieldOffset(Offset = "0xC0")]
		public int _0024qFcyka;

		[Token(Token = "0x40003A0")]
		[FieldOffset(Offset = "0xC4")]
		public float _0024ZmDfdE;

		[Token(Token = "0x40003A1")]
		[FieldOffset(Offset = "0xC8")]
		public int _0024ViynPM;

		[Token(Token = "0x40003A2")]
		[FieldOffset(Offset = "0xCC")]
		public int _0024CRrKtC;

		[Token(Token = "0x40003A3")]
		[FieldOffset(Offset = "0xD0")]
		public int _0024VxtMcU;

		[Token(Token = "0x40003A4")]
		[FieldOffset(Offset = "0xD4")]
		public int _0024WPzEMS;

		[Token(Token = "0x40003A5")]
		[FieldOffset(Offset = "0xD8")]
		public float _0024jTZxIO;

		[Token(Token = "0x40003A6")]
		[FieldOffset(Offset = "0xDC")]
		public float _0024OUHOBr;

		[Token(Token = "0x40003A7")]
		[FieldOffset(Offset = "0xE0")]
		public float _0024GZxftN;

		[Token(Token = "0x40003A8")]
		[FieldOffset(Offset = "0xE4")]
		public int _0024ovhaTF;

		[Token(Token = "0x40003A9")]
		[FieldOffset(Offset = "0xE8")]
		public readonly List<Vector4> _0024BqaEbo;

		[Token(Token = "0x40003AA")]
		[FieldOffset(Offset = "0xF0")]
		public int _0024DgfXEd;

		[Token(Token = "0x40003AB")]
		[FieldOffset(Offset = "0xF4")]
		public float _0024MAfaHi;

		[Token(Token = "0x40003AC")]
		[FieldOffset(Offset = "0xF8")]
		public float _0024uIEqQZ;

		[Token(Token = "0x40003AD")]
		[FieldOffset(Offset = "0x100")]
		public byte[] _0024LvtIoJ;

		[Token(Token = "0x40003AE")]
		[FieldOffset(Offset = "0x108")]
		public float _0024SrGHFB;

		[Token(Token = "0x40003AF")]
		[FieldOffset(Offset = "0x10C")]
		public int _0024YcqAwe;

		[Token(Token = "0x40003B0")]
		[FieldOffset(Offset = "0x110")]
		public int _0024MKmtxA;

		[Token(Token = "0x40003B1")]
		[FieldOffset(Offset = "0x114")]
		public bool _0024PFnPyi;

		[Token(Token = "0x40003B2")]
		[FieldOffset(Offset = "0x115")]
		public bool _0024nUjIOe;

		[Token(Token = "0x600026E")]
		[Address(RVA = "0x1A83048", Offset = "0x1A7F048", Length = "0x1C0")]
		public _0024MmuTVa()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000053")]
	private class Shelf
	{
		[Token(Token = "0x40003B3")]
		[FieldOffset(Offset = "0x10")]
		public List<string> seen;

		[Token(Token = "0x40003B4")]
		[FieldOffset(Offset = "0x18")]
		public List<string> shared;

		[Token(Token = "0x600026F")]
		[Address(RVA = "0x1A83208", Offset = "0x1A7F208", Length = "0xAC")]
		public Shelf()
		{
		}
	}

	[Token(Token = "0x400034E")]
	private static readonly byte[] _0024DxMduA;

	[Token(Token = "0x400034F")]
	private static readonly byte[] _0024hxCJyg;

	[Token(Token = "0x4000350")]
	private static readonly string[] _0024NyhMvM;

	[Token(Token = "0x4000351")]
	public static readonly string[] _0024yXFdpR;

	[Token(Token = "0x4000352")]
	public static readonly string _0024GxksJU;

	[Token(Token = "0x4000353")]
	public static readonly string _0024npUFsC;

	[Token(Token = "0x4000354")]
	public static readonly string _0024uuKyEx;

	[Token(Token = "0x4000355")]
	private static readonly string _0024dvhxDD;

	[Token(Token = "0x4000356")]
	private static readonly string _0024TMGaXf;

	[Token(Token = "0x4000357")]
	private static readonly string _0024fLeGBP;

	[Token(Token = "0x4000358")]
	private static readonly string _0024xOzkaq;

	[Token(Token = "0x4000359")]
	public const byte _0024AYenUS = 57;

	[Token(Token = "0x400035A")]
	private const byte _0024XmUPWV = 255;

	[Token(Token = "0x400035B")]
	private const int _0024fmrOJf = 52;

	[Token(Token = "0x400035C")]
	private const int _0024tXQzEP = 5;

	[Token(Token = "0x400035D")]
	private static readonly Dictionary<string, ulong> _0024pfjtYa;

	[Token(Token = "0x400035E")]
	private static readonly Dictionary<string, ulong> _0024PxGouu;

	[Token(Token = "0x400035F")]
	private static readonly Dictionary<string, float> _0024LhXjto;

	[Token(Token = "0x4000360")]
	private static readonly ConcurrentQueue<Action> _0024GFwdLQ;

	[Token(Token = "0x4000361")]
	private static string _0024sHDBSi;

	[Token(Token = "0x4000362")]
	private static byte[] _0024rjYukK;

	[Token(Token = "0x4000363")]
	private static bool _0024LpKyPe;

	[Token(Token = "0x4000364")]
	private static bool _0024AgqTEF;

	[Token(Token = "0x4000365")]
	private static _0024uJNaVh _0024BzjHma;

	[Token(Token = "0x4000366")]
	private static readonly Dictionary<string, _0024MmuTVa> _0024ROHXVq;

	[Token(Token = "0x4000367")]
	private const int _0024OlbZWb = 6;

	[Token(Token = "0x4000368")]
	private const int _0024yQfXow = 10;

	[Token(Token = "0x4000369")]
	private const int _0024FBhnQU = 10;

	[Token(Token = "0x400036A")]
	private static readonly Queue<Vector3> _0024lREQNm;

	[Token(Token = "0x400036B")]
	[FieldOffset(Offset = "0x20")]
	private float _0024wxKxiN;

	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x24")]
	private float _0024NoumCn;

	[Token(Token = "0x400036D")]
	[FieldOffset(Offset = "0x28")]
	private Task<int> _0024jkGHfV;

	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x30")]
	private int _0024VZBShi;

	[Token(Token = "0x400036F")]
	private const int _0024wTyKFh = 4096;

	[Token(Token = "0x4000370")]
	private static byte[] _0024btzCWI;

	[Token(Token = "0x4000371")]
	private static readonly HashSet<ulong> _0024gBEMuS;

	[Token(Token = "0x4000372")]
	private const string _0024zkzHNj = "";

	[Token(Token = "0x4000373")]
	private const int _0024LzKpyf = 4;

	[Token(Token = "0x4000374")]
	private static Shelf _0024QFsBRu;

	[Token(Token = "0x4000375")]
	private static ulong _0024WOsIow;

	[Token(Token = "0x4000376")]
	private static bool _0024CJAbDF;

	[Token(Token = "0x4000377")]
	private static ulong _0024QbrEcw;

	[Token(Token = "0x4000378")]
	private static float _0024bBUvTt;

	[Token(Token = "0x4000379")]
	private const int _0024KfdsNz = 513;

	[Token(Token = "0x17000041")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x1A4E040", Offset = "0x1A4A040", Length = "0xC4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000042")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x1A4E104", Offset = "0x1A4A104", Length = "0x94")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000043")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x1A4E198", Offset = "0x1A4A198", Length = "0xC4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000044")]
	public static ulong _0024rBVOZE
	{
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x1A48460", Offset = "0x1A44460", Length = "0xB4")]
		get
		{
			return 0uL;
		}
	}

	[Token(Token = "0x17000045")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1A52780", Offset = "0x1A4E780", Length = "0x68")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000046")]
	public static ulong _0024yOjqiO
	{
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x1A480EC", Offset = "0x1A440EC", Length = "0x110")]
		get
		{
			return 0uL;
		}
	}

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1A4DE34", Offset = "0x1A49E34", Length = "0x114")]
	public static string[] _0024UiEzog(params string[] _1)
	{
		return null;
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1A4DF48", Offset = "0x1A49F48", Length = "0xF8")]
	public static string _0024LysFVa(string _1)
	{
		return null;
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1A4E25C", Offset = "0x1A4A25C", Length = "0x16C")]
	public static void _0024lIihLt()
	{
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1A4E3C8", Offset = "0x1A4A3C8", Length = "0x168")]
	public static void _0024BEGnyL()
	{
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1A4E530", Offset = "0x1A4A530", Length = "0x3D8")]
	private void Update()
	{
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1A4F7AC", Offset = "0x1A4B7AC", Length = "0x5B4")]
	private static int _0024kTHItz(string _1)
	{
		return 0;
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1A50AF0", Offset = "0x1A4CAF0", Length = "0x218")]
	private static int _0024SbkLrr(string _1, ref byte[] _2)
	{
		return 0;
	}

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1A50778", Offset = "0x1A4C778", Length = "0x378")]
	private static bool _0024GHvoEV()
	{
		return false;
	}

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1A50DE8", Offset = "0x1A4CDE8", Length = "0x440")]
	private static int _0024TtycBS(string _1)
	{
		return 0;
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1A50D08", Offset = "0x1A4CD08", Length = "0xE0")]
	private static bool _0024yqfnEs(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1A506F0", Offset = "0x1A4C6F0", Length = "0x88")]
	public static bool _0024qIXcOe(byte[] _1)
	{
		return false;
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1A51228", Offset = "0x1A4D228", Length = "0xA0")]
	private static bool _0024jZFQRy(byte[] _1, byte[] _2)
	{
		return false;
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1A4FD60", Offset = "0x1A4BD60", Length = "0x990")]
	public static byte[] _0024yugFFa(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1A512C8", Offset = "0x1A4D2C8", Length = "0x100")]
	private static _0024MmuTVa _0024QCdQyw(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000238")]
	[Address(RVA = "0x1A513C8", Offset = "0x1A4D3C8", Length = "0xE8")]
	public static bool _0024YrXLtI(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000239")]
	[Address(RVA = "0x1A514B0", Offset = "0x1A4D4B0", Length = "0x158")]
	public static bool _0024lHhBwU(string _1)
	{
		return false;
	}

	[Token(Token = "0x600023A")]
	[Address(RVA = "0x1A51608", Offset = "0x1A4D608", Length = "0x6C")]
	private static bool _0024KTqrBt(string _1)
	{
		return false;
	}

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1A51674", Offset = "0x1A4D674", Length = "0x1BC")]
	private static Shelf _0024pTPjmf()
	{
		return null;
	}

	[Token(Token = "0x600023C")]
	[Address(RVA = "0x1A48514", Offset = "0x1A44514", Length = "0xD0")]
	public static bool _0024TDCwLj(ulong _1)
	{
		return false;
	}

	[Token(Token = "0x600023D")]
	[Address(RVA = "0x1A51830", Offset = "0x1A4D830", Length = "0xD8")]
	private static uint _0024dSNovf(ulong _1)
	{
		return 0u;
	}

	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1A51908", Offset = "0x1A4D908", Length = "0x1B0")]
	private static void _0024JebzBu(ulong _1)
	{
	}

	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1A51AB8", Offset = "0x1A4DAB8", Length = "0x48C")]
	private static void _0024flITlU(string _1, ulong _2)
	{
	}

	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1A47AB0", Offset = "0x1A43AB0", Length = "0x108")]
	public static ulong _0024FBVmFq(string _1)
	{
		return 0uL;
	}

	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1A51F44", Offset = "0x1A4DF44", Length = "0x6B4")]
	private static ulong _0024ypMWgh()
	{
		return 0uL;
	}

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1A525F8", Offset = "0x1A4E5F8", Length = "0x188")]
	private static ulong _0024IqQYAu(sbyte[] _1)
	{
		return 0uL;
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1A527E8", Offset = "0x1A4E7E8", Length = "0x314")]
	private static void _0024UrODZB(RemotePlayer _1, _0024MmuTVa _2, float _3)
	{
	}

	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1A52AFC", Offset = "0x1A4EAFC", Length = "0x1EC")]
	private static void _0024kwYQnd(string _1, _0024MmuTVa _2)
	{
	}

	[Token(Token = "0x6000248")]
	[Address(RVA = "0x1A52CE8", Offset = "0x1A4ECE8", Length = "0x798")]
	public static void _0024Dmcwbi(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1A53480", Offset = "0x1A4F480", Length = "0x154")]
	private static void _0024PkmQUD(string _1, _0024MmuTVa _2, ulong _3, ulong _4, bool _5)
	{
	}

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1A535D4", Offset = "0x1A4F5D4", Length = "0x118")]
	private static void _0024uaegKH(string _1, _0024MmuTVa _2, ulong _3, ulong _4, byte[] _5, byte[] _6, bool _7)
	{
	}

	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1A536EC", Offset = "0x1A4F6EC", Length = "0x70")]
	public static bool _0024qtQnUy(byte[] _1, byte[] _2)
	{
		return false;
	}

	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1A5375C", Offset = "0x1A4F75C", Length = "0x910")]
	public static byte[] _0024Sdpjic(string _1, byte[] _2, ulong _3, ulong _4, string _5, string _6)
	{
		return null;
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1A5406C", Offset = "0x1A5006C", Length = "0xB0")]
	private static void _0024aSAqRA(Stream _1, byte[] _2)
	{
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1A5411C", Offset = "0x1A5011C", Length = "0x2A8")]
	public static void _0024VKUPwO(string _1, int _2, Vector3 _3, Vector3 _4, float _5)
	{
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1A543C4", Offset = "0x1A503C4", Length = "0x140")]
	private static bool _0024nqusLY(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1A54504", Offset = "0x1A50504", Length = "0x34")]
	private static bool _0024xqmYwJ(_0024MmuTVa _1)
	{
		return false;
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1A54538", Offset = "0x1A50538", Length = "0x2E0")]
	public static bool _0024pzvkLN(string _1, byte[] _2, int _3)
	{
		return false;
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1A54B0C", Offset = "0x1A50B0C", Length = "0x238")]
	public static void _0024lBmirJ(string _1, float _2)
	{
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x1A54D44", Offset = "0x1A50D44", Length = "0xB8")]
	public static bool _0024UqTaeL(string _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000254")]
	[Address(RVA = "0x1A54FCC", Offset = "0x1A50FCC", Length = "0x78")]
	public static bool _0024Idfrvv(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x1A54DFC", Offset = "0x1A50DFC", Length = "0x1D0")]
	public static bool _0024GeBMpQ(string _1, Vector3 _2, float _3)
	{
		return false;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1A55044", Offset = "0x1A51044", Length = "0xAC")]
	private static bool _0024OGOLgX(Vector3 _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1A550F0", Offset = "0x1A510F0", Length = "0x2A0")]
	private static bool _0024ZrFgnT(RemotePlayer _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1A55390", Offset = "0x1A51390", Length = "0x328")]
	public static bool _0024zJNzpE(string _1, RemotePlayer _2, Vector3 _3)
	{
		return false;
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1A556B8", Offset = "0x1A516B8", Length = "0x74")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1A54818", Offset = "0x1A50818", Length = "0x2F4")]
	private static void _0024FhlyUt(string _1, _0024MmuTVa _2, int _3, string _4 = null)
	{
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1A5572C", Offset = "0x1A5172C", Length = "0x4A8")]
	public static bool _0024amYFSn(string _1, int _2, Vector3 _3, Vector3 _4, float _5)
	{
		return false;
	}

	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1A55BD4", Offset = "0x1A51BD4", Length = "0x434")]
	public static bool _0024TVQKYt(string _1, float _2, bool _3, float _4, bool _5)
	{
		return false;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1A56008", Offset = "0x1A52008", Length = "0x7C")]
	private static bool _0024Wgkzzm(ref float _1, ref float _2, float _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1A56084", Offset = "0x1A52084", Length = "0x74")]
	public static bool _0024mZoiZB(string _1)
	{
		return false;
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1A560F8", Offset = "0x1A520F8", Length = "0x88")]
	public static bool _0024uZnmHc(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1A56180", Offset = "0x1A52180", Length = "0x1C0")]
	public static bool _0024BrWIem(string _1, Vector3 _2, float _3)
	{
		return false;
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1A56340", Offset = "0x1A52340", Length = "0xF4")]
	public static bool _0024XivJNt(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1A4E908", Offset = "0x1A4A908", Length = "0xA2C")]
	private static void _0024oTOArn()
	{
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1A56C30", Offset = "0x1A52C30", Length = "0x478")]
	public static void _0024oyNJyG(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1A570A8", Offset = "0x1A530A8", Length = "0xE8")]
	private static bool _0024PTljdJ(RemotePlayer _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1A57190", Offset = "0x1A53190", Length = "0xE8")]
	private static bool _0024dlinDW(Transform _1)
	{
		return false;
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1A4F334", Offset = "0x1A4B334", Length = "0x478")]
	private static void _0024YabRqe()
	{
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1A57278", Offset = "0x1A53278", Length = "0x13C")]
	private static bool _0024CJoJlL(List<Vector4> _1, int _2, int _3)
	{
		return false;
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1A568BC", Offset = "0x1A528BC", Length = "0x374")]
	private static void _0024ofVvgZ(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, float _4, float _5, bool _6)
	{
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1A56434", Offset = "0x1A52434", Length = "0x188")]
	private static void _0024TVkEou(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, float _4, bool _5)
	{
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1A565BC", Offset = "0x1A525BC", Length = "0x198")]
	private static void _0024iSDeVJ(RemotePlayer _1, _0024MmuTVa _2, float _3, float _4, bool _5)
	{
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1A56754", Offset = "0x1A52754", Length = "0x168")]
	private static void _0024PSZdSw(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, bool _4)
	{
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1A573B4", Offset = "0x1A533B4", Length = "0x8")]
	public _0024uJNaVh()
	{
	}
}
