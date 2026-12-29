using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

[Token(Token = "0x20000C2")]
public static class _0024lPEDlQ
{
	[Serializable]
	[Token(Token = "0x20000C3")]
	public class Report
	{
		[Token(Token = "0x400072C")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x400072D")]
		[FieldOffset(Offset = "0x18")]
		public string target;

		[Token(Token = "0x400072E")]
		[FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x400072F")]
		[FieldOffset(Offset = "0x28")]
		public int reason;

		[Token(Token = "0x4000730")]
		[FieldOffset(Offset = "0x30")]
		public long time;

		[Token(Token = "0x4000731")]
		[FieldOffset(Offset = "0x38")]
		public string room;

		[Token(Token = "0x4000732")]
		[FieldOffset(Offset = "0x40")]
		public string by;

		[Token(Token = "0x4000733")]
		[FieldOffset(Offset = "0x48")]
		public bool auto;

		[Token(Token = "0x4000734")]
		[FieldOffset(Offset = "0x50")]
		public string version;

		[Token(Token = "0x4000735")]
		[FieldOffset(Offset = "0x58")]
		public bool proof;

		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x1AC4554", Offset = "0x1AC0554", Length = "0x58")]
		public Report()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000C4")]
	public class Case
	{
		[Token(Token = "0x4000736")]
		[FieldOffset(Offset = "0x10")]
		public string target;

		[Token(Token = "0x4000737")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000738")]
		[FieldOffset(Offset = "0x20")]
		public int[] counts;

		[Token(Token = "0x4000739")]
		[FieldOffset(Offset = "0x28")]
		public long last;

		[Token(Token = "0x400073A")]
		[FieldOffset(Offset = "0x30")]
		public string room;

		[Token(Token = "0x400073B")]
		[FieldOffset(Offset = "0x38")]
		public string version;

		[Token(Token = "0x400073C")]
		[FieldOffset(Offset = "0x40")]
		public long stamp;

		[Token(Token = "0x400073D")]
		[FieldOffset(Offset = "0x48")]
		public List<string> from;

		[Token(Token = "0x400073E")]
		[FieldOffset(Offset = "0x50")]
		public List<string> who;

		[Token(Token = "0x400073F")]
		[FieldOffset(Offset = "0x58")]
		public List<string> hands;

		[Token(Token = "0x4000740")]
		[FieldOffset(Offset = "0x60")]
		public List<string> tags;

		[Token(Token = "0x4000741")]
		[FieldOffset(Offset = "0x68")]
		public List<string> checks;

		[Token(Token = "0x4000742")]
		[FieldOffset(Offset = "0x70")]
		public List<string> rooms;

		[Token(Token = "0x4000743")]
		[FieldOffset(Offset = "0x78")]
		public List<string> proofs;

		[Token(Token = "0x170000CB")]
		public bool Proven
		{
			[Token(Token = "0x60005A2")]
			[Address(RVA = "0x1AC71C4", Offset = "0x1AC31C4", Length = "0x160")]
			get
			{
				return false;
			}
		}

		[Token(Token = "0x170000CC")]
		public int People
		{
			[Token(Token = "0x60005A3")]
			[Address(RVA = "0x1AC70D8", Offset = "0x1AC30D8", Length = "0xEC")]
			get
			{
				return 0;
			}
		}

		[Token(Token = "0x170000CD")]
		public bool Solid
		{
			[Token(Token = "0x60005A5")]
			[Address(RVA = "0x1AC8670", Offset = "0x1AC4670", Length = "0x54")]
			get
			{
				return false;
			}
		}

		[Token(Token = "0x170000CE")]
		public int Reason
		{
			[Token(Token = "0x60005A6")]
			[Address(RVA = "0x1AC40B4", Offset = "0x1AC00B4", Length = "0xB0")]
			get
			{
				return 0;
			}
		}

		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x1AC85E4", Offset = "0x1AC45E4", Length = "0x8C")]
		public bool _0024zCGjMh(string _1)
		{
			return false;
		}

		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x1AC6F1C", Offset = "0x1AC2F1C", Length = "0x1BC")]
		public Case()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000C5")]
	private class Sent
	{
		[Token(Token = "0x4000744")]
		[FieldOffset(Offset = "0x10")]
		public List<Report> list;

		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x1AC86C4", Offset = "0x1AC46C4", Length = "0x88")]
		public Sent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000C6")]
	private class Inbox
	{
		[Token(Token = "0x4000745")]
		[FieldOffset(Offset = "0x10")]
		public List<Case> cases;

		[Token(Token = "0x4000746")]
		[FieldOffset(Offset = "0x18")]
		public List<string> seen;

		[Token(Token = "0x4000747")]
		[FieldOffset(Offset = "0x20")]
		public List<string> wrong;

		[Token(Token = "0x4000748")]
		[FieldOffset(Offset = "0x28")]
		public int turn;

		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x1AC874C", Offset = "0x1AC474C", Length = "0x100")]
		public Inbox()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000C7")]
	private class Carried
	{
		[Token(Token = "0x4000749")]
		[FieldOffset(Offset = "0x10")]
		public List<string> lines;

		[Token(Token = "0x400074A")]
		[FieldOffset(Offset = "0x18")]
		public List<bool> posted;

		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x1AC884C", Offset = "0x1AC484C", Length = "0xDC")]
		public Carried()
		{
		}
	}

	[Token(Token = "0x20000C8")]
	public class _0024dEKtnL
	{
		[Token(Token = "0x400074B")]
		[FieldOffset(Offset = "0x10")]
		public string _0024piUAzS;

		[Token(Token = "0x400074C")]
		[FieldOffset(Offset = "0x18")]
		public string _0024uHYyJm;

		[Token(Token = "0x400074D")]
		[FieldOffset(Offset = "0x20")]
		public float _0024NXlGFu;

		[Token(Token = "0x400074E")]
		[FieldOffset(Offset = "0x24")]
		public float _0024TsLlxJ;

		[Token(Token = "0x400074F")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024vTNgQT;

		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x1AC44C0", Offset = "0x1AC04C0", Length = "0x8")]
		public _0024dEKtnL()
		{
		}
	}

	[Token(Token = "0x400070E")]
	public const byte _0024rStOrT = 43;

	[Token(Token = "0x400070F")]
	public static readonly string[] _0024dalYKP;

	[Token(Token = "0x4000710")]
	private static readonly string[] _0024IveVSh;

	[Token(Token = "0x4000711")]
	private const string _0024VemeJe = "";

	[Token(Token = "0x4000712")]
	private const string _0024aeJczw = "";

	[Token(Token = "0x4000713")]
	private const string _0024vyFEdR = "";

	[Token(Token = "0x4000714")]
	private const int _0024iSfOyv = 8;

	[Token(Token = "0x4000715")]
	private const int _0024oStaPm = 60;

	[Token(Token = "0x4000716")]
	private const int _0024yFDdxU = 24;

	[Token(Token = "0x4000717")]
	private const int _0024PVbepE = 8;

	[Token(Token = "0x4000718")]
	private const int _0024VLKPej = 2;

	[Token(Token = "0x4000719")]
	private const long _0024UPFJUS = 345600L;

	[Token(Token = "0x400071A")]
	private const long _0024RAZKps = 86400L;

	[Token(Token = "0x400071B")]
	private const long _0024wXBdOD = 43200L;

	[Token(Token = "0x400071C")]
	private const int _0024ZgSFJz = 5;

	[Token(Token = "0x400071D")]
	private const float _0024phJMeV = 60f;

	[Token(Token = "0x400071E")]
	private const int _0024NnCjqv = 20;

	[Token(Token = "0x400071F")]
	private static Sent _0024JAtQKN;

	[Token(Token = "0x4000720")]
	private static Inbox _0024QnzHWa;

	[Token(Token = "0x4000721")]
	private static Carried _0024mjODaw;

	[Token(Token = "0x4000722")]
	private static Dictionary<string, int> _0024iIFfCF;

	[Token(Token = "0x4000723")]
	private static readonly Queue<KeyValuePair<string, string>> _0024lOkIaM;

	[Token(Token = "0x4000724")]
	private static readonly HashSet<ulong> _0024igwUdp;

	[Token(Token = "0x4000725")]
	private static readonly HashSet<string> _0024LCUxSk;

	[Token(Token = "0x4000726")]
	private static readonly Dictionary<string, int> _0024KMBOQg;

	[Token(Token = "0x4000727")]
	private static long _0024DciKCw;

	[Token(Token = "0x4000728")]
	private static readonly Stopwatch _0024rcwrti;

	[Token(Token = "0x4000729")]
	private static string _0024mRvFVV;

	[Token(Token = "0x400072A")]
	public static readonly List<_0024dEKtnL> _0024LbtzEX;

	[CompilerGenerated]
	[Token(Token = "0x400072B")]
	private static int _0024dBFjSs;

	[Token(Token = "0x170000C8")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x1AC35EC", Offset = "0x1ABF5EC", Length = "0x58")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x1AC3644", Offset = "0x1ABF644", Length = "0x5C")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C9")]
	private static long _0024TuhcKq
	{
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x1AC382C", Offset = "0x1ABF82C", Length = "0x6C")]
		get
		{
			return 0L;
		}
	}

	[Token(Token = "0x170000CA")]
	public static List<Case> _0024RNniif
	{
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x1AC4164", Offset = "0x1AC0164", Length = "0x5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600057E")]
	[Address(RVA = "0x1AC36A0", Offset = "0x1ABF6A0", Length = "0x18C")]
	public static void _0024EQKfAZ()
	{
	}

	[Token(Token = "0x6000580")]
	[Address(RVA = "0x1DA7EDC", Offset = "0x1DA3EDC", Length = "0xFC")]
	private static T _0024HDZHzv<T>(string _1) where T : class, new()
	{
		return null;
	}

	[Token(Token = "0x6000581")]
	[Address(RVA = "0x1AC3898", Offset = "0x1ABF898", Length = "0xF0")]
	private static void _0024JStfVL(string _1, object _2)
	{
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x1AC3B34", Offset = "0x1ABFB34", Length = "0xD0")]
	private static Sent _0024WdBLpQ()
	{
		return null;
	}

	[Token(Token = "0x6000583")]
	[Address(RVA = "0x1AC3C04", Offset = "0x1ABFC04", Length = "0x4B0")]
	private static Inbox _0024dzUqyH()
	{
		return null;
	}

	[Token(Token = "0x6000585")]
	[Address(RVA = "0x1AC41C0", Offset = "0x1AC01C0", Length = "0xF0")]
	public static Case _0024lrDfyk(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000586")]
	[Address(RVA = "0x1AC42B8", Offset = "0x1AC02B8", Length = "0x200")]
	public static void _0024uMtqJG(string _1, string _2, float _3, bool _4)
	{
	}

	[Token(Token = "0x6000587")]
	[Address(RVA = "0x1AC1B2C", Offset = "0x1ABDB2C", Length = "0xF8")]
	public static bool _0024pEzvlL(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x1AC2648", Offset = "0x1ABE648", Length = "0x428")]
	public static string _0024tFyDxg(string _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6000589")]
	[Address(RVA = "0x1AC44D8", Offset = "0x1AC04D8", Length = "0x74")]
	private static bool _0024HuZGnx(string _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x600058A")]
	[Address(RVA = "0x1AC2A70", Offset = "0x1ABEA70", Length = "0xA28")]
	public static void _0024eJHNFm(string _1, string _2, int _3, bool _4 = false)
	{
	}

	[Token(Token = "0x600058B")]
	[Address(RVA = "0x1AC4A28", Offset = "0x1AC0A28", Length = "0x4B0")]
	private static void _0024YMMuzt(Report _1)
	{
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x1AC4ED8", Offset = "0x1AC0ED8", Length = "0x464")]
	public static List<string> _0024pNLqVo()
	{
		return null;
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x1AC5344", Offset = "0x1AC1344", Length = "0x178")]
	private static Carried _0024czAVBi()
	{
		return null;
	}

	[Token(Token = "0x600058E")]
	[Address(RVA = "0x1AC54BC", Offset = "0x1AC14BC", Length = "0x568")]
	public static void _0024poRTAn(List<string> _1)
	{
	}

	[Token(Token = "0x600058F")]
	[Address(RVA = "0x1AC5A24", Offset = "0x1AC1A24", Length = "0x58")]
	private static long _0024ebuTcU(string _1)
	{
		return 0L;
	}

	[Token(Token = "0x6000590")]
	[Address(RVA = "0x1AC45AC", Offset = "0x1AC05AC", Length = "0x47C")]
	private static string _0024TbmRRk(Report _1)
	{
		return null;
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0x1AC5A7C", Offset = "0x1AC1A7C", Length = "0x150")]
	private static string _0024ouJYqF(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1AC5BCC", Offset = "0x1AC1BCC", Length = "0xBC")]
	public static void _0024APVxhr(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0x1AC67CC", Offset = "0x1AC27CC", Length = "0xC4")]
	private static ulong _0024pEqQhB(string _1, string _2)
	{
		return 0uL;
	}

	[Token(Token = "0x6000594")]
	[Address(RVA = "0x1AC6890", Offset = "0x1AC2890", Length = "0x238")]
	public static void _0024XRUsLe(string _1, List<string> _2)
	{
	}

	[Token(Token = "0x6000595")]
	[Address(RVA = "0x1AC6AC8", Offset = "0x1AC2AC8", Length = "0x150")]
	public static void _0024GYqiPF()
	{
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x1AC5C88", Offset = "0x1AC1C88", Length = "0xB44")]
	private static void _0024sBZtPP(string _1, string _2, bool _3 = false)
	{
	}

	[Token(Token = "0x6000597")]
	[Address(RVA = "0x1AC6DF8", Offset = "0x1AC2DF8", Length = "0x124")]
	private static bool _0024vQqGAq(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000598")]
	[Address(RVA = "0x1AC75D0", Offset = "0x1AC35D0", Length = "0x10C")]
	private static string _0024KlAWMF(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0x1AC7324", Offset = "0x1AC3324", Length = "0x2AC")]
	private static void _0024EvBMRP(Case _1, string _2, string _3, string _4, int _5)
	{
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x1AC6C20", Offset = "0x1AC2C20", Length = "0x1D8")]
	private static bool _0024qeMpxs(Case _1, string _2, string _3)
	{
		return false;
	}

	[Token(Token = "0x600059B")]
	[Address(RVA = "0x1AC76E4", Offset = "0x1AC36E4", Length = "0x150")]
	public static void _0024mFbxSW(string _1)
	{
	}

	[Token(Token = "0x600059C")]
	[Address(RVA = "0x1AC783C", Offset = "0x1AC383C", Length = "0x460")]
	public static void _0024LrUuEK(string _1)
	{
	}

	[Token(Token = "0x600059D")]
	[Address(RVA = "0x1AC7CAC", Offset = "0x1AC3CAC", Length = "0x168")]
	public static void _0024WdmTvR()
	{
	}

	[Token(Token = "0x600059E")]
	[Address(RVA = "0x1AC7E14", Offset = "0x1AC3E14", Length = "0x170")]
	public static int _0024uIDtxU()
	{
		return 0;
	}

	[Token(Token = "0x600059F")]
	[Address(RVA = "0x1AC7F84", Offset = "0x1AC3F84", Length = "0x1E8")]
	public static string _0024BJOAFD(long _1)
	{
		return null;
	}
}
