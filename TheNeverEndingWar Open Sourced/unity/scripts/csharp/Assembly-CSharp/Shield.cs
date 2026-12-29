using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20000EE")]
public static class Shield
{
	[Serializable]
	[Token(Token = "0x20000EF")]
	private class Row
	{
		[Token(Token = "0x4000837")]
		[FieldOffset(Offset = "0x10")]
		public string k;

		[Token(Token = "0x4000838")]
		[FieldOffset(Offset = "0x18")]
		public long u;

		[Token(Token = "0x4000839")]
		[FieldOffset(Offset = "0x20")]
		public int r;

		[Token(Token = "0x400083A")]
		[FieldOffset(Offset = "0x28")]
		public long at;

		[Token(Token = "0x400083B")]
		[FieldOffset(Offset = "0x30")]
		public string n;

		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x1AE0CEC", Offset = "0x1ADCCEC", Length = "0x68")]
		public Row()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000F0")]
	private class Book
	{
		[Token(Token = "0x400083C")]
		[FieldOffset(Offset = "0x10")]
		public long ver;

		[Token(Token = "0x400083D")]
		[FieldOffset(Offset = "0x18")]
		public List<Row> bans;

		[Token(Token = "0x400083E")]
		[FieldOffset(Offset = "0x20")]
		public List<string> ids;

		[Token(Token = "0x400083F")]
		[FieldOffset(Offset = "0x28")]
		public List<string> marks;

		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x1AE046C", Offset = "0x1ADC46C", Length = "0x100")]
		public Book()
		{
		}
	}

	[Token(Token = "0x400082D")]
	private const string _0024SHimOZ = "sys_guard_v2";

	[Token(Token = "0x400082E")]
	private const string _0024cNJeqE = "sys_guard_mirror";

	[Token(Token = "0x400082F")]
	private const long _0024JpPbYT = 1577836800L;

	[Token(Token = "0x4000830")]
	private const int _0024YMiTls = 160;

	[Token(Token = "0x4000831")]
	private const int _0024PEsZWf = 12;

	[Token(Token = "0x4000832")]
	private const int _0024vflRDu = 8;

	[Token(Token = "0x4000833")]
	private const int _0024eBkjxz = 256;

	[Token(Token = "0x4000834")]
	private const int _0024SeNSSS = 10;

	[Token(Token = "0x4000835")]
	private const int _0024vvoxAN = 80;

	[Token(Token = "0x4000836")]
	private static Book _0024pEBioO;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600068D")]
	[Address(RVA = "0x1AE0078", Offset = "0x1ADC078", Length = "0x54")]
	private static void Clear()
	{
	}

	[Token(Token = "0x600068E")]
	[Address(RVA = "0x1AE00CC", Offset = "0x1ADC0CC", Length = "0x298")]
	private static Book _0024DoUTIy()
	{
		return null;
	}

	[Token(Token = "0x600068F")]
	[Address(RVA = "0x1AE0364", Offset = "0x1ADC364", Length = "0x108")]
	private static Book _0024VNzcFO(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000690")]
	[Address(RVA = "0x1AE056C", Offset = "0x1ADC56C", Length = "0x13C")]
	private static void _0024YiDhdj()
	{
	}

	[Token(Token = "0x6000691")]
	[Address(RVA = "0x1AE06B0", Offset = "0x1ADC6B0", Length = "0x6C")]
	private static long _0024dbxbvS()
	{
		return 0L;
	}

	[Token(Token = "0x6000692")]
	[Address(RVA = "0x1AE071C", Offset = "0x1ADC71C", Length = "0x1C")]
	private static long _0024QcSwEz(uint _1)
	{
		return 0L;
	}

	[Token(Token = "0x6000693")]
	[Address(RVA = "0x1AE0738", Offset = "0x1ADC738", Length = "0x4C")]
	private static uint _0024rStOrT(long _1)
	{
		return 0u;
	}

	[Token(Token = "0x6000694")]
	[Address(RVA = "0x1AE0784", Offset = "0x1ADC784", Length = "0x20")]
	private static bool _0024dalYKP(Row _1, long _2)
	{
		return false;
	}

	[Token(Token = "0x6000695")]
	[Address(RVA = "0x1AE07A4", Offset = "0x1ADC7A4", Length = "0x50")]
	private static string _0024IveVSh(ulong _1)
	{
		return null;
	}

	[Token(Token = "0x6000696")]
	[Address(RVA = "0x1AE07F4", Offset = "0x1ADC7F4", Length = "0x7C")]
	private static bool _0024VemeJe(string _1, out ulong _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000697")]
	[Address(RVA = "0x1AE0870", Offset = "0x1ADC870", Length = "0x18")]
	private static ulong _0024aeJczw(string _1)
	{
		return 0uL;
	}

	[Token(Token = "0x6000698")]
	[Address(RVA = "0x1AE0888", Offset = "0x1ADC888", Length = "0x98")]
	private static Row _0024vyFEdR(string _1, long _2)
	{
		return null;
	}

	[Token(Token = "0x6000699")]
	[Address(RVA = "0x1AE0920", Offset = "0x1ADC920", Length = "0x128")]
	private static void _0024iSfOyv(List<string> _1, string _2, int _3)
	{
	}

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x1AE0A48", Offset = "0x1ADCA48", Length = "0x29C")]
	public static void _0024oStaPm(ulong _1, uint _2, byte _3, string _4)
	{
	}

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x1ADECB0", Offset = "0x1ADACB0", Length = "0x100")]
	public static void _0024yFDdxU(ulong _1)
	{
	}

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x1AE0D5C", Offset = "0x1ADCD5C", Length = "0x70")]
	private static uint _0024PVbepE(byte[] _1, int _2)
	{
		return 0u;
	}

	[Token(Token = "0x600069D")]
	[Address(RVA = "0x1AE0DCC", Offset = "0x1ADCDCC", Length = "0x368")]
	public static void _0024VLKPej(byte[] _1)
	{
	}

	[Token(Token = "0x600069E")]
	[Address(RVA = "0x1AE1134", Offset = "0x1ADD134", Length = "0x250")]
	private static void _0024UPFJUS()
	{
	}

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x1AE138C", Offset = "0x1ADD38C", Length = "0x2C0")]
	private static List<ulong> _0024RAZKps()
	{
		return null;
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x1AE164C", Offset = "0x1ADD64C", Length = "0x94")]
	private static bool _0024wXBdOD(_0024asCRaI._0024ByQdil _1, Badge _2)
	{
		return false;
	}

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x1AE16E0", Offset = "0x1ADD6E0", Length = "0x17C")]
	private static _0024asCRaI._0024ByQdil _0024ZgSFJz(Row _1)
	{
		return null;
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x1AE185C", Offset = "0x1ADD85C", Length = "0xFC")]
	private static ulong _0024phJMeV(ulong _1, ulong _2)
	{
		return 0uL;
	}

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x1AE1958", Offset = "0x1ADD958", Length = "0xD8")]
	private static _0024asCRaI._0024ByQdil _0024NnCjqv(ulong _1, long _2, Badge _3)
	{
		return null;
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x1AE1A30", Offset = "0x1ADDA30", Length = "0xBC")]
	private static bool _0024JAtQKN(ulong _1, ulong _2, long _3)
	{
		return false;
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x1AE1AEC", Offset = "0x1ADDAEC", Length = "0xD8")]
	private static _0024asCRaI._0024ByQdil _0024QnzHWa(ulong _1, ulong _2, long _3, Badge _4)
	{
		return null;
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x1AD30D8", Offset = "0x1ACF0D8", Length = "0x654")]
	public static bool _0024mjODaw(out _0024asCRaI._0024ByQdil _1)
	{
		_1 = null;
		return false;
	}

	[Token(Token = "0x60006A7")]
	[Address(RVA = "0x1AE1BC4", Offset = "0x1ADDBC4", Length = "0x190")]
	public static bool _0024iIFfCF(string _1)
	{
		return false;
	}
}
