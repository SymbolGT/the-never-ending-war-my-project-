using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Leaderboards;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000079")]
public class Leaderboard : MonoBehaviour
{
	[Token(Token = "0x200007A")]
	public struct _0024YDBuXa
	{
		[Token(Token = "0x40004D9")]
		[FieldOffset(Offset = "0x0")]
		public string _0024wBmMtP;

		[Token(Token = "0x40004DA")]
		[FieldOffset(Offset = "0x8")]
		public ulong _0024bENowp;

		[Token(Token = "0x40004DB")]
		[FieldOffset(Offset = "0x10")]
		public string _0024RKdOvI;

		[Token(Token = "0x40004DC")]
		[FieldOffset(Offset = "0x18")]
		public int _0024dmLyPq;

		[Token(Token = "0x40004DD")]
		[FieldOffset(Offset = "0x1C")]
		public uint _0024VueDdB;
	}

	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x20")]
	public string statName;

	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x28")]
	public string boardName;

	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x30")]
	public int rows;

	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x34")]
	public float refreshEvery;

	[Token(Token = "0x40004BA")]
	[FieldOffset(Offset = "0x38")]
	public float uploadEvery;

	[Token(Token = "0x40004BB")]
	[FieldOffset(Offset = "0x3C")]
	public float seeRange;

	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x40")]
	public TextMeshPro title;

	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshPro names;

	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x50")]
	public TextMeshPro scores;

	[Token(Token = "0x40004BF")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro mine;

	[Token(Token = "0x40004C0")]
	[FieldOffset(Offset = "0x60")]
	public string highlight;

	[Token(Token = "0x40004C1")]
	private static readonly string[] _0024cRfowH;

	[Token(Token = "0x40004C2")]
	private const string _0024OkCbnb = "#7f857f";

	[Token(Token = "0x40004C3")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024YDBuXa> _0024MDJazM;

	[Token(Token = "0x40004C4")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024YDBuXa> _0024wNrfDk;

	[Token(Token = "0x40004C5")]
	[FieldOffset(Offset = "0x78")]
	private readonly StringBuilder _0024ShBhFx;

	[Token(Token = "0x40004C6")]
	[FieldOffset(Offset = "0x80")]
	private readonly StringBuilder _0024xGStaJ;

	[Token(Token = "0x40004C7")]
	[FieldOffset(Offset = "0x88")]
	private uint _0024UUEaux;

	[Token(Token = "0x40004C8")]
	[FieldOffset(Offset = "0x8C")]
	private uint _0024pRzoJU;

	[Token(Token = "0x40004C9")]
	[FieldOffset(Offset = "0x90")]
	private bool _0024aqaPFw;

	[Token(Token = "0x40004CA")]
	[FieldOffset(Offset = "0x91")]
	private bool _0024jsyoPU;

	[Token(Token = "0x40004CB")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024mMddQf;

	[Token(Token = "0x40004CC")]
	[FieldOffset(Offset = "0x94")]
	private int _0024VnTLwJ;

	[Token(Token = "0x40004CD")]
	[FieldOffset(Offset = "0x98")]
	private float _0024NgdwDt;

	[Token(Token = "0x40004CE")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024fxzHjg;

	[Token(Token = "0x40004CF")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024syKsMe;

	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0xA8")]
	private string _0024aNkGNy;

	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0xB0")]
	private readonly List<string> _0024soyYMY;

	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0xB8")]
	private readonly HashSet<string> _0024DWqCwa;

	[Token(Token = "0x40004D3")]
	public static readonly List<_0024YDBuXa> _0024EfDuBD;

	[CompilerGenerated]
	[Token(Token = "0x40004D4")]
	private static int _0024YGPGkk;

	[Token(Token = "0x40004D5")]
	private static float _0024KCzIhQ;

	[Token(Token = "0x40004D6")]
	private static float _0024jwOZWO;

	[Token(Token = "0x40004D7")]
	private static int _0024ysIizl;

	[Token(Token = "0x40004D8")]
	private static readonly Dictionary<ulong, int> _0024DSkUwf;

	[Token(Token = "0x1700007F")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x1A96940", Offset = "0x1A92940", Length = "0x58")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x1A96998", Offset = "0x1A92998", Length = "0x5C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000080")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x1A969F4", Offset = "0x1A929F4", Length = "0x8C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000081")]
	private static ProductUserId _0024RNniif
	{
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x1A96F20", Offset = "0x1A92F20", Length = "0xCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x1A96A80", Offset = "0x1A92A80", Length = "0x94")]
	public static void _0024EOmVto()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000366")]
	[Address(RVA = "0x1A96B14", Offset = "0x1A92B14", Length = "0xC0")]
	private static void Clear()
	{
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x1A96BD4", Offset = "0x1A92BD4", Length = "0xA0")]
	public static int _0024jHRuhy(ulong _1)
	{
		return 0;
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x1A96C74", Offset = "0x1A92C74", Length = "0x2AC")]
	private static void _0024lmzpvA()
	{
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x1A96FEC", Offset = "0x1A92FEC", Length = "0x224")]
	private void Update()
	{
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x1A97798", Offset = "0x1A93798", Length = "0x100")]
	private bool _0024yZAruT()
	{
		return false;
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x1A97210", Offset = "0x1A93210", Length = "0x318")]
	private void _0024siKVqQ(int _1)
	{
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x1A97528", Offset = "0x1A93528", Length = "0x270")]
	private void _0024mwaKOV()
	{
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x1A97E98", Offset = "0x1A93E98", Length = "0x54C")]
	private void _0024XVeSJA(LeaderboardsInterface _1)
	{
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x1A983E4", Offset = "0x1A943E4", Length = "0x354")]
	private void _0024Hzlctm(string _1, string _2, int _3, uint _4, string _5, bool _6)
	{
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x1A98738", Offset = "0x1A94738", Length = "0x468")]
	private void _0024URpIDE()
	{
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x1A98BA8", Offset = "0x1A94BA8", Length = "0x6F8")]
	private void _0024ycTrhY()
	{
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x1A97898", Offset = "0x1A93898", Length = "0x5F0")]
	private void _0024czrLOB()
	{
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x1A992A0", Offset = "0x1A952A0", Length = "0x22C")]
	public Leaderboard()
	{
	}
}
