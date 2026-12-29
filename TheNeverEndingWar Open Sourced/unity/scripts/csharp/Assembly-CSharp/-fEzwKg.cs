using System;
using System.Collections.Generic;
using Cpp2ILInjected;

[Token(Token = "0x200008D")]
public static class _0024fEzwKg
{
	[Token(Token = "0x200008E")]
	public class _0024WpMnIc
	{
		[Token(Token = "0x4000562")]
		[FieldOffset(Offset = "0x10")]
		public string _0024pKReZN;

		[Token(Token = "0x4000563")]
		[FieldOffset(Offset = "0x18")]
		public ulong _0024NFlFzU;

		[Token(Token = "0x4000564")]
		[FieldOffset(Offset = "0x20")]
		public uint _0024fnLtHT;

		[Token(Token = "0x4000565")]
		[FieldOffset(Offset = "0x24")]
		public uint _0024ALHJpo;

		[Token(Token = "0x4000566")]
		[FieldOffset(Offset = "0x28")]
		public byte _0024cTmIgK;

		[Token(Token = "0x4000567")]
		[FieldOffset(Offset = "0x29")]
		public bool _0024GdsFEk;

		[Token(Token = "0x4000568")]
		[FieldOffset(Offset = "0x2C")]
		public Badge _0024BeEvpN;

		[Token(Token = "0x4000569")]
		[FieldOffset(Offset = "0x30")]
		public string _0024iqoLve;

		[Token(Token = "0x17000096")]
		public bool _0024ZMneaX
		{
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x1AA24E8", Offset = "0x1A9E4E8", Length = "0x10")]
			get
			{
				return false;
			}
		}

		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x1AA24F8", Offset = "0x1A9E4F8", Length = "0x8")]
		public _0024WpMnIc()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200008F")]
	private class Shelf
	{
		[Token(Token = "0x400056A")]
		[FieldOffset(Offset = "0x10")]
		public List<string> mods;

		[Token(Token = "0x400056B")]
		[FieldOffset(Offset = "0x18")]
		public List<string> lines;

		[Token(Token = "0x400056C")]
		[FieldOffset(Offset = "0x20")]
		public List<int> trials;

		[Token(Token = "0x400056D")]
		[FieldOffset(Offset = "0x28")]
		public List<int> devs;

		[Token(Token = "0x400056E")]
		[FieldOffset(Offset = "0x30")]
		public List<int> ranks;

		[Token(Token = "0x400056F")]
		[FieldOffset(Offset = "0x38")]
		public List<string> homes;

		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x1AA2500", Offset = "0x1A9E500", Length = "0x16C")]
		public Shelf()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000090")]
	private class Marks
	{
		[Token(Token = "0x4000570")]
		[FieldOffset(Offset = "0x10")]
		public List<string> list;

		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x1AA266C", Offset = "0x1A9E66C", Length = "0x88")]
		public Marks()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000091")]
	private class Shift
	{
		[Token(Token = "0x4000571")]
		[FieldOffset(Offset = "0x10")]
		public string badge;

		[Token(Token = "0x4000572")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000573")]
		[FieldOffset(Offset = "0x20")]
		public string room;

		[Token(Token = "0x4000574")]
		[FieldOffset(Offset = "0x28")]
		public long since;

		[Token(Token = "0x4000575")]
		[FieldOffset(Offset = "0x30")]
		public long listed;

		[Token(Token = "0x4000576")]
		[FieldOffset(Offset = "0x38")]
		public long sheeted;

		[Token(Token = "0x4000577")]
		[FieldOffset(Offset = "0x40")]
		public List<string> orders;

		[Token(Token = "0x4000578")]
		[FieldOffset(Offset = "0x48")]
		public List<string> told;

		[Token(Token = "0x4000579")]
		[FieldOffset(Offset = "0x50")]
		public List<string> homes;

		[Token(Token = "0x400057A")]
		[FieldOffset(Offset = "0x58")]
		public string list;

		[Token(Token = "0x400057B")]
		[FieldOffset(Offset = "0x60")]
		public string sheet;

		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x1AA26F4", Offset = "0x1A9E6F4", Length = "0x114")]
		public Shift()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000092")]
	private class Seat
	{
		[Token(Token = "0x400057C")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x400057D")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x400057E")]
		[FieldOffset(Offset = "0x20")]
		public string room;

		[Token(Token = "0x400057F")]
		[FieldOffset(Offset = "0x28")]
		public int kind;

		[Token(Token = "0x4000580")]
		[FieldOffset(Offset = "0x30")]
		public List<string> told;

		[Token(Token = "0x6000400")]
		[Address(RVA = "0x1AA2808", Offset = "0x1A9E808", Length = "0x8")]
		public Seat()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000093")]
	private class Answer
	{
		[Token(Token = "0x4000581")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x4000582")]
		[FieldOffset(Offset = "0x18")]
		public long now;

		[Token(Token = "0x4000583")]
		[FieldOffset(Offset = "0x20")]
		public int every;

		[Token(Token = "0x4000584")]
		[FieldOffset(Offset = "0x28")]
		public Seat[] on;

		[Token(Token = "0x4000585")]
		[FieldOffset(Offset = "0x30")]
		public string[] orders;

		[Token(Token = "0x4000586")]
		[FieldOffset(Offset = "0x38")]
		public string[] homes;

		[Token(Token = "0x4000587")]
		[FieldOffset(Offset = "0x40")]
		public string[] crew;

		[Token(Token = "0x4000588")]
		[FieldOffset(Offset = "0x48")]
		public long list_at;

		[Token(Token = "0x4000589")]
		[FieldOffset(Offset = "0x50")]
		public long sheet_at;

		[Token(Token = "0x400058A")]
		[FieldOffset(Offset = "0x58")]
		public string list;

		[Token(Token = "0x400058B")]
		[FieldOffset(Offset = "0x60")]
		public string sheet;

		[Token(Token = "0x6000401")]
		[Address(RVA = "0x1AA2810", Offset = "0x1A9E810", Length = "0x8")]
		public Answer()
		{
		}
	}

	[Token(Token = "0x2000094")]
	public class _0024HeiwbG
	{
		[Token(Token = "0x400058C")]
		[FieldOffset(Offset = "0x10")]
		public string _0024PHcpQz;

		[Token(Token = "0x400058D")]
		[FieldOffset(Offset = "0x18")]
		public string _0024vkcDqb;

		[Token(Token = "0x400058E")]
		[FieldOffset(Offset = "0x20")]
		public float _0024IiQKUm;

		[Token(Token = "0x400058F")]
		[FieldOffset(Offset = "0x24")]
		public Badge _0024kQvfbm;

		[Token(Token = "0x6000402")]
		[Address(RVA = "0x1AA2818", Offset = "0x1A9E818", Length = "0x8")]
		public _0024HeiwbG()
		{
		}
	}

	[Token(Token = "0x400053F")]
	public const byte _0024SrBUzD = 44;

	[Token(Token = "0x4000540")]
	public const int _0024ubpXtf = 60;

	[Token(Token = "0x4000541")]
	private const uint _0024pdNxAl = 63360u;

	[Token(Token = "0x4000542")]
	private const uint _0024OUpqwt = 1440u;

	[Token(Token = "0x4000543")]
	private const int _0024OLtEzF = 60;

	[Token(Token = "0x4000544")]
	private const int _0024ZFzrum = 400;

	[Token(Token = "0x4000545")]
	private const int _0024HVQfVv = 40;

	[Token(Token = "0x4000546")]
	private const int _0024OXjgpt = 20;

	[Token(Token = "0x4000547")]
	private const float _0024jursOQ = 150f;

	[Token(Token = "0x4000548")]
	private const string _0024SojBte = "";

	[Token(Token = "0x4000549")]
	private const string _0024dWaxTc = "";

	[Token(Token = "0x400054A")]
	private const string _0024ytmzZJ = "";

	[Token(Token = "0x400054B")]
	private static readonly List<_0024WpMnIc> _0024phkcKh;

	[Token(Token = "0x400054C")]
	private static readonly HashSet<string> _0024AOMjQs;

	[Token(Token = "0x400054D")]
	private static readonly List<string> _0024HBqfGo;

	[Token(Token = "0x400054E")]
	private static readonly List<string> _0024omMpAy;

	[Token(Token = "0x400054F")]
	private static readonly List<string> _0024dDMzqi;

	[Token(Token = "0x4000550")]
	private static string _0024bkmfpt;

	[Token(Token = "0x4000551")]
	private static bool _0024pwflqk;

	[Token(Token = "0x4000552")]
	private static float _0024XwaMVn;

	[Token(Token = "0x4000553")]
	private static float _0024aqotWg;

	[Token(Token = "0x4000554")]
	private static float _0024MqyrSQ;

	[Token(Token = "0x4000555")]
	private static int _0024JjvyOM;

	[Token(Token = "0x4000556")]
	private static long _0024AGbrAn;

	[Token(Token = "0x4000557")]
	private static long _0024kgjKVc;

	[Token(Token = "0x4000558")]
	private static long _0024IfNkPY;

	[Token(Token = "0x4000559")]
	private static long _0024qOZBlu;

	[Token(Token = "0x400055A")]
	private static string _0024SQRAef;

	[Token(Token = "0x400055B")]
	public static readonly Dictionary<string, _0024HeiwbG> _0024CITTpo;

	[Token(Token = "0x400055C")]
	private static readonly Dictionary<string, float> _0024lcKOpn;

	[Token(Token = "0x400055D")]
	private const float _0024YNEIcj = 8f;

	[Token(Token = "0x400055E")]
	private static Marks _0024nwsfXn;

	[Token(Token = "0x400055F")]
	private static bool _0024VGfnOF;

	[Token(Token = "0x4000560")]
	private static bool _0024SDiUNJ;

	[Token(Token = "0x4000561")]
	private static float _0024aturfe;

	[Token(Token = "0x17000093")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x1AA0EF8", Offset = "0x1A9CEF8", Length = "0x74")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000094")]
	private static string _0024TuhcKq
	{
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x1AA0F6C", Offset = "0x1A9CF6C", Length = "0x120")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000095")]
	private static bool _0024RNniif
	{
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x1AA108C", Offset = "0x1A9D08C", Length = "0x1DC")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x1A9D308", Offset = "0x1A99308", Length = "0x234")]
	public static void _0024WzKmdn()
	{
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x1A9D53C", Offset = "0x1A9953C", Length = "0x4B0")]
	private static void _0024abQbYA()
	{
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x1A9DDC4", Offset = "0x1A99DC4", Length = "0x3E4")]
	private static void _0024YXIOfv()
	{
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x1A9E1A8", Offset = "0x1A9A1A8", Length = "0x29C")]
	private static string _0024QenCdt(_0024WpMnIc _1)
	{
		return null;
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x1A9D9EC", Offset = "0x1A999EC", Length = "0x3D8")]
	private static _0024WpMnIc _0024SfBsUS(string _1, string _2, Badge _3)
	{
		return null;
	}

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x1A9E444", Offset = "0x1A9A444", Length = "0xE4")]
	private static bool _0024lZzPIg(_0024WpMnIc _1)
	{
		return false;
	}

	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x1A9E5A4", Offset = "0x1A9A5A4", Length = "0xF4")]
	private static bool _0024SXnTcl(_0024WpMnIc _1, ulong _2, Badge _3)
	{
		return false;
	}

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x1A9E698", Offset = "0x1A9A698", Length = "0x2C8")]
	public static bool _0024jbdOkt(ulong _1, Badge _2)
	{
		return false;
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x1A9E960", Offset = "0x1A9A960", Length = "0x1A0")]
	private static _0024WpMnIc _0024ofZfsZ(ulong _1, bool _2)
	{
		return null;
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x1A9EB00", Offset = "0x1A9AB00", Length = "0x180")]
	public static _0024asCRaI._0024ByQdil _0024TBryfP(ulong _1, _0024asCRaI._0024ByQdil _2, uint _3)
	{
		return null;
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x1A9EC80", Offset = "0x1A9AC80", Length = "0x178")]
	public static void _0024cLVDJx(HashSet<ulong> _1)
	{
	}

	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x1A9EDF8", Offset = "0x1A9ADF8", Length = "0xF0")]
	public static bool _0024LSJSZl(ulong _1)
	{
		return false;
	}

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x1A9EEE8", Offset = "0x1A9AEE8", Length = "0x68")]
	public static string _0024IMDIFZ(ulong _1)
	{
		return null;
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x1A9EF50", Offset = "0x1A9AF50", Length = "0x338")]
	private static bool _0024fGpmMY(_0024WpMnIc _1)
	{
		return false;
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x1A9F288", Offset = "0x1A9B288", Length = "0x750")]
	private static void _0024jNRcix(ulong _1, string _2, uint _3, int _4, bool _5)
	{
	}

	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x1A9F9D8", Offset = "0x1A9B9D8", Length = "0x11C")]
	private static void _0024DvNfXr(string _1, _0024WpMnIc _2)
	{
	}

	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x1A9FBE4", Offset = "0x1A9BBE4", Length = "0x54C")]
	private static void _0024kAalJb()
	{
	}

	[Token(Token = "0x60003E2")]
	[Address(RVA = "0x1AA0244", Offset = "0x1A9C244", Length = "0xBC")]
	public static void _0024ViTbTy(ulong _1, string _2, int _3, int _4)
	{
	}

	[Token(Token = "0x60003E3")]
	[Address(RVA = "0x1AA0300", Offset = "0x1A9C300", Length = "0x70")]
	public static void _0024XuuaCD(ulong _1, string _2)
	{
	}

	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x1AA0370", Offset = "0x1A9C370", Length = "0x40C")]
	public static void _0024gfPIEI(ulong _1, string _2, int _3, int _4, bool _5)
	{
	}

	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x1AA077C", Offset = "0x1A9C77C", Length = "0x388")]
	private static string _0024xBkHoK(string _1)
	{
		return null;
	}

	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x1AA0B04", Offset = "0x1A9CB04", Length = "0x70")]
	public static string _0024bIzplP()
	{
		return null;
	}

	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x1A9FAF4", Offset = "0x1A9BAF4", Length = "0xF0")]
	private static byte[] _0024GGLjSv(_0024WpMnIc _1)
	{
		return null;
	}

	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x1AA0130", Offset = "0x1A9C130", Length = "0x114")]
	private static List<_0024WpMnIc> _0024UGbRFg()
	{
		return null;
	}

	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x1AA0B74", Offset = "0x1A9CB74", Length = "0x284")]
	public static void _0024wyQqwn(string _1)
	{
	}

	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x1AA0DF8", Offset = "0x1A9CDF8", Length = "0x100")]
	public static void _0024fGxtZX(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1A8A7C0", Offset = "0x1A867C0", Length = "0x1D4")]
	public static bool _0024alhRQu(float _1)
	{
		return false;
	}

	[Token(Token = "0x60003EF")]
	[Address(RVA = "0x1A8E508", Offset = "0x1A8A508", Length = "0x670")]
	public static string _0024VNfhzt()
	{
		return null;
	}

	[Token(Token = "0x60003F0")]
	[Address(RVA = "0x1A8AA1C", Offset = "0x1A86A1C", Length = "0xA8")]
	public static void _0024LwNVQe(float _1)
	{
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x1A8EB78", Offset = "0x1A8AB78", Length = "0x8CC")]
	public static void _0024KBpCre(string _1, float _2)
	{
	}

	[Token(Token = "0x60003F2")]
	[Address(RVA = "0x1A8CE68", Offset = "0x1A88E68", Length = "0x194")]
	public static void _0024VsPeYO(string[] _1, bool _2)
	{
	}

	[Token(Token = "0x60003F3")]
	[Address(RVA = "0x1AA1268", Offset = "0x1A9D268", Length = "0x1D8")]
	private static void _0024ctJfcT(string[] _1, string _2 = "")
	{
	}

	[Token(Token = "0x60003F4")]
	[Address(RVA = "0x1A9E528", Offset = "0x1A9A528", Length = "0x7C")]
	private static bool _0024uZUssQ(_0024WpMnIc _1)
	{
		return false;
	}

	[Token(Token = "0x60003F5")]
	[Address(RVA = "0x1AA1440", Offset = "0x1A9D440", Length = "0x108")]
	public static string _0024fvhcyL(string _1)
	{
		return null;
	}

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x1AA1548", Offset = "0x1A9D548", Length = "0x198")]
	public static void _0024YNpUEa()
	{
	}

	[Token(Token = "0x60003F7")]
	[Address(RVA = "0x1AA16E0", Offset = "0x1A9D6E0", Length = "0x1CC")]
	private static bool _0024flDROk(_0024WpMnIc _1)
	{
		return false;
	}

	[Token(Token = "0x60003F8")]
	[Address(RVA = "0x1AA18AC", Offset = "0x1A9D8AC", Length = "0x1BC")]
	private static Marks _0024IkBxaR()
	{
		return null;
	}

	[Token(Token = "0x60003F9")]
	[Address(RVA = "0x1AA1A68", Offset = "0x1A9DA68", Length = "0x59C")]
	public static bool _0024tSsIWr(Predicate<_0024WpMnIc> _1, out _0024WpMnIc _2)
	{
		_2 = null;
		return false;
	}
}
