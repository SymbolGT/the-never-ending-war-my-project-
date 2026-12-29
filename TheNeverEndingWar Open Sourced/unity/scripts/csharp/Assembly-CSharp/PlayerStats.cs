using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.PlayerDataStorage;
using UnityEngine;

[Token(Token = "0x20000B4")]
public class PlayerStats : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000B5")]
	public class Record
	{
		[Token(Token = "0x4000659")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x400065A")]
		[FieldOffset(Offset = "0x18")]
		public int kills;

		[Token(Token = "0x400065B")]
		[FieldOffset(Offset = "0x1C")]
		public int deaths;

		[Token(Token = "0x400065C")]
		[FieldOffset(Offset = "0x20")]
		public int bestStreak;

		[Token(Token = "0x400065D")]
		[FieldOffset(Offset = "0x24")]
		public int matches;

		[Token(Token = "0x400065E")]
		[FieldOffset(Offset = "0x28")]
		public int stims;

		[Token(Token = "0x400065F")]
		[FieldOffset(Offset = "0x30")]
		public double seconds;

		[Token(Token = "0x4000660")]
		[FieldOffset(Offset = "0x38")]
		public long firstPlayed;

		[Token(Token = "0x4000661")]
		[FieldOffset(Offset = "0x40")]
		public long lastPlayed;

		[Token(Token = "0x4000662")]
		[FieldOffset(Offset = "0x48")]
		public int version;

		[Token(Token = "0x6000504")]
		[Address(RVA = "0x1AB5D90", Offset = "0x1AB1D90", Length = "0x58")]
		public Record()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000643")]
	private static PlayerStats _0024XdQEHE;

	[CompilerGenerated]
	[Token(Token = "0x4000644")]
	private static Action _0024PbSfUQ;

	[Token(Token = "0x4000645")]
	[FieldOffset(Offset = "0x20")]
	public float cloudSaveEvery;

	[Token(Token = "0x4000646")]
	[FieldOffset(Offset = "0x24")]
	public float localSaveEvery;

	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x28")]
	public float changeSaveDelay;

	[Token(Token = "0x4000648")]
	public const int _0024qhpptN = 1000000;

	[Token(Token = "0x4000649")]
	private const string _0024xBADZv = "war_stats";

	[Token(Token = "0x400064A")]
	private const string _0024HrDSkI = "stats.json";

	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x30")]
	private Record _0024SNOtem;

	[Token(Token = "0x400064C")]
	[FieldOffset(Offset = "0x38")]
	private int _0024FrUggh;

	[Token(Token = "0x400064D")]
	[FieldOffset(Offset = "0x3C")]
	private bool _0024FCFbru;

	[Token(Token = "0x400064E")]
	[FieldOffset(Offset = "0x3D")]
	private bool _0024IFjELh;

	[Token(Token = "0x400064F")]
	[FieldOffset(Offset = "0x3E")]
	private bool _0024noLiGP;

	[Token(Token = "0x4000650")]
	[FieldOffset(Offset = "0x3F")]
	private bool _0024eDuvLK;

	[Token(Token = "0x4000651")]
	[FieldOffset(Offset = "0x40")]
	private float _0024CHGyUz;

	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x44")]
	private float _0024gHStWU;

	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x48")]
	private float _0024HsFkHv;

	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024cFMYMw;

	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x50")]
	private ProductUserId _0024qMkYzo;

	[Token(Token = "0x4000656")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<byte> _0024BwxHZw;

	[Token(Token = "0x4000657")]
	[FieldOffset(Offset = "0x60")]
	private byte[] _0024DQyVbm;

	[Token(Token = "0x4000658")]
	[FieldOffset(Offset = "0x68")]
	private int _0024LdrHIc;

	[Token(Token = "0x170000AF")]
	public static PlayerStats _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1AB54A8", Offset = "0x1AB14A8", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x1AB54F0", Offset = "0x1AB14F0", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170000B0")]
	public static Record _0024TuhcKq
	{
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x1AB56F8", Offset = "0x1AB16F8", Length = "0xD0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000B1")]
	public static int _0024RNniif
	{
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x1AB5950", Offset = "0x1AB1950", Length = "0xCC")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000B2")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x1AB5A1C", Offset = "0x1AB1A1C", Length = "0xD4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x14000001")]
	public static event Action _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x1AB5548", Offset = "0x1AB1548", Length = "0xD8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x1AB5620", Offset = "0x1AB1620", Length = "0xD8")]
		remove
		{
		}
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x1AA8830", Offset = "0x1AA4830", Length = "0x18C")]
	public static string _0024JjvyOM()
	{
		return null;
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x1AB5B80", Offset = "0x1AB1B80", Length = "0x168")]
	public static void _0024AGbrAn(string _1)
	{
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x1AB57C8", Offset = "0x1AB17C8", Length = "0x188")]
	private static Record _0024kgjKVc()
	{
		return null;
	}

	[Token(Token = "0x60004EC")]
	[Address(RVA = "0x1AB5AF0", Offset = "0x1AB1AF0", Length = "0x90")]
	private static void _0024IfNkPY(Record _1)
	{
	}

	[Token(Token = "0x60004ED")]
	[Address(RVA = "0x1AB5DE8", Offset = "0x1AB1DE8", Length = "0x13C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60004EE")]
	[Address(RVA = "0x1AB5F24", Offset = "0x1AB1F24", Length = "0x280")]
	private void Update()
	{
	}

	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x1AB65D4", Offset = "0x1AB25D4", Length = "0x3C")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x1AB6610", Offset = "0x1AB2610", Length = "0x10")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x1AB5CE8", Offset = "0x1AB1CE8", Length = "0xA8")]
	private void _0024qOZBlu()
	{
	}

	[Token(Token = "0x60004F2")]
	[Address(RVA = "0x1AB6620", Offset = "0x1AB2620", Length = "0x124")]
	public static void _0024SQRAef()
	{
	}

	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x1AB6744", Offset = "0x1AB2744", Length = "0x14")]
	public static bool _0024CITTpo(int _1)
	{
		return false;
	}

	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x1AB6758", Offset = "0x1AB2758", Length = "0x1A8")]
	public static bool _0024lcKOpn(int _1)
	{
		return false;
	}

	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x1AB6900", Offset = "0x1AB2900", Length = "0xFC")]
	public static void _0024YNEIcj()
	{
	}

	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x1AB69FC", Offset = "0x1AB29FC", Length = "0xEC")]
	public static void _0024nwsfXn()
	{
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x1AB6AE8", Offset = "0x1AB2AE8", Length = "0xEC")]
	public static void _0024VGfnOF()
	{
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x1AB6BD4", Offset = "0x1AB2BD4", Length = "0xD0")]
	private static PlayerDataStorageInterface _0024SDiUNJ()
	{
		return null;
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x1AB61A4", Offset = "0x1AB21A4", Length = "0x1CC")]
	private void _0024aturfe(ProductUserId _1)
	{
	}

	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x1AB6CA4", Offset = "0x1AB2CA4", Length = "0x12C")]
	private ReadResult _0024pKReZN(ref ReadFileDataCallbackInfo _1)
	{
		return (ReadResult)0;
	}

	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x1AB6DD0", Offset = "0x1AB2DD0", Length = "0x244")]
	private void _0024NFlFzU(ref ReadFileCallbackInfo _1)
	{
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x1AA7834", Offset = "0x1AA3834", Length = "0x14")]
	public static string _0024fnLtHT()
	{
		return null;
	}

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1AA84D8", Offset = "0x1AA44D8", Length = "0x358")]
	public static bool _0024ALHJpo(string _1)
	{
		return false;
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1AB7014", Offset = "0x1AB3014", Length = "0x210")]
	private void _0024cTmIgK(Record _1)
	{
	}

	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x1AB6370", Offset = "0x1AB2370", Length = "0x264")]
	private void _0024GdsFEk()
	{
	}

	[Token(Token = "0x6000500")]
	[Address(RVA = "0x1AB7224", Offset = "0x1AB3224", Length = "0xE8")]
	private WriteResult _0024BeEvpN(ref WriteFileDataCallbackInfo _1, out ArraySegment<byte> _2)
	{
		_2 = default;
		return (WriteResult)0;
	}

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1AB730C", Offset = "0x1AB330C", Length = "0xFC")]
	private void _0024iqoLve(ref WriteFileCallbackInfo _1)
	{
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1AB7408", Offset = "0x1AB3408", Length = "0xF0")]
	public static string _0024PHcpQz(double _1)
	{
		return null;
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x1AB74F8", Offset = "0x1AB34F8", Length = "0x9C")]
	public PlayerStats()
	{
	}
}
