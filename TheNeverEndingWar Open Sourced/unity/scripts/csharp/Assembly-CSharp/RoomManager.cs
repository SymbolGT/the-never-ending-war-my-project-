using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using UnityEngine;

[Token(Token = "0x2000112")]
public class RoomManager : MonoBehaviour
{
	[Token(Token = "0x2000113")]
	public class _0024MSbhlf
	{
		[Token(Token = "0x40009E9")]
		[FieldOffset(Offset = "0x10")]
		public string _0024Ereyso;

		[Token(Token = "0x40009EA")]
		[FieldOffset(Offset = "0x18")]
		public string _0024dimbue;

		[Token(Token = "0x40009EB")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024aVTkrm;

		[Token(Token = "0x40009EC")]
		[FieldOffset(Offset = "0x21")]
		public bool _0024XGzfsu;

		[Token(Token = "0x40009ED")]
		[FieldOffset(Offset = "0x24")]
		public int _0024fZswoz;

		[Token(Token = "0x40009EE")]
		[FieldOffset(Offset = "0x28")]
		public int _0024ZAvdOq;

		[Token(Token = "0x6000831")]
		[Address(RVA = "0x1B029E4", Offset = "0x1AFE9E4", Length = "0x8")]
		public _0024MSbhlf()
		{
		}
	}

	[Token(Token = "0x2000131")]
	public class _0024RB
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x4000983")]
	private static RoomManager _0024SyFQiE;

	[CompilerGenerated]
	[Token(Token = "0x4000984")]
	private static Action _0024SoBBha;

	[Token(Token = "0x4000985")]
	[FieldOffset(Offset = "0x20")]
	public string bucketId;

	[Token(Token = "0x4000986")]
	[FieldOffset(Offset = "0x28")]
	public uint maxPlayers;

	[Token(Token = "0x4000987")]
	[FieldOffset(Offset = "0x2C")]
	public int randomCodeLength;

	[Token(Token = "0x4000988")]
	[FieldOffset(Offset = "0x30")]
	public float refreshInterval;

	[Token(Token = "0x4000989")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip joinClip;

	[Range(0f, 1f)]
	[Token(Token = "0x400098A")]
	[FieldOffset(Offset = "0x40")]
	public float joinVolume;

	[CompilerGenerated]
	[Token(Token = "0x400098B")]
	[FieldOffset(Offset = "0x48")]
	private string _0024CXcMXE;

	[CompilerGenerated]
	[Token(Token = "0x400098C")]
	[FieldOffset(Offset = "0x50")]
	private string _0024vxzzyN;

	[CompilerGenerated]
	[Token(Token = "0x400098D")]
	[FieldOffset(Offset = "0x58")]
	private int _0024XAnCoK;

	[CompilerGenerated]
	[Token(Token = "0x400098E")]
	[FieldOffset(Offset = "0x5C")]
	private bool _0024EeLtfN;

	[CompilerGenerated]
	[Token(Token = "0x400098F")]
	[FieldOffset(Offset = "0x60")]
	private string _0024LvZsCC;

	[CompilerGenerated]
	[Token(Token = "0x4000990")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024gFSvdO;

	[CompilerGenerated]
	[Token(Token = "0x4000991")]
	[FieldOffset(Offset = "0x69")]
	private bool _0024TqSyLa;

	[Token(Token = "0x4000992")]
	[FieldOffset(Offset = "0x6C")]
	public float busyTimeout;

	[Token(Token = "0x4000993")]
	[FieldOffset(Offset = "0x70")]
	public float mergeInterval;

	[Token(Token = "0x4000994")]
	[FieldOffset(Offset = "0x74")]
	public float mergeWindow;

	[Token(Token = "0x4000995")]
	[FieldOffset(Offset = "0x78")]
	public float codeMergeWindow;

	[Token(Token = "0x4000996")]
	[FieldOffset(Offset = "0x7C")]
	public int codeTries;

	[Token(Token = "0x4000997")]
	[FieldOffset(Offset = "0x80")]
	public float versionCheckEvery;

	[CompilerGenerated]
	[Token(Token = "0x4000998")]
	[FieldOffset(Offset = "0x88")]
	private string _0024WYnFbH;

	[Token(Token = "0x4000999")]
	private const string _0024PsKpnu = "CODE";

	[Token(Token = "0x400099A")]
	private const string _0024bKAZuJ = "MODE";

	[Token(Token = "0x400099B")]
	private const string _0024EFIbuh = "VER";

	[Token(Token = "0x400099C")]
	private const string _0024guVmpC = "training";

	[Token(Token = "0x400099D")]
	private const string _0024pkwpuK = "WAS";

	[Token(Token = "0x400099E")]
	private const string _0024xeKTJi = "WAR";

	[Token(Token = "0x400099F")]
	private const string _0024iesUas = "TOP";

	[Token(Token = "0x40009A0")]
	public const byte _0024GLcmvc = 51;

	[Token(Token = "0x40009A1")]
	private const int _0024fTcOHi = 20;

	[Token(Token = "0x40009A2")]
	private const string _0024vqGurA = "ABCDEFGHJKLMNPQRSTUVWXYZ";

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x90")]
	private ProductUserId _0024RMAdzb;

	[Token(Token = "0x40009A4")]
	private const float _0024nYntJP = 20f;

	[Token(Token = "0x40009A5")]
	[FieldOffset(Offset = "0x98")]
	private int _0024bmFZlz;

	[Token(Token = "0x40009A6")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024xsCeyd;

	[Token(Token = "0x40009A7")]
	[FieldOffset(Offset = "0xA0")]
	private string _0024zmtAXF;

	[Token(Token = "0x40009A8")]
	[FieldOffset(Offset = "0xA8")]
	private bool _0024VajFhv;

	[Token(Token = "0x40009A9")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024aHQlUP;

	[Token(Token = "0x40009AA")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024PLMAiI;

	[Token(Token = "0x40009AB")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024ozfznm;

	[Token(Token = "0x40009AC")]
	[FieldOffset(Offset = "0xB8")]
	private bool _0024TBOPSW;

	[Token(Token = "0x40009AD")]
	[FieldOffset(Offset = "0xB9")]
	private bool _0024NBXgcl;

	[Token(Token = "0x40009AE")]
	[FieldOffset(Offset = "0xBA")]
	private bool _0024iydBtf;

	[Token(Token = "0x40009AF")]
	[FieldOffset(Offset = "0xBB")]
	private bool _0024WnHxMn;

	[Token(Token = "0x40009B0")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024gUcrKj;

	[Token(Token = "0x40009B1")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024uaUlGp;

	[Token(Token = "0x40009B2")]
	[FieldOffset(Offset = "0xC8")]
	private AudioSource _0024mktgnT;

	[Token(Token = "0x40009B3")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024EntUVk;

	[Token(Token = "0x40009B4")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024GtdcWU;

	[Token(Token = "0x40009B5")]
	[FieldOffset(Offset = "0xD8")]
	private bool _0024iuNxbH;

	[Token(Token = "0x40009B6")]
	[FieldOffset(Offset = "0xDC")]
	private int _0024xDLJts;

	[Token(Token = "0x40009B7")]
	[FieldOffset(Offset = "0xE0")]
	public float emptyRoomTime;

	[Token(Token = "0x40009B8")]
	[FieldOffset(Offset = "0xE4")]
	public float lostRoomTime;

	[Token(Token = "0x40009B9")]
	[FieldOffset(Offset = "0xE8")]
	private readonly Dictionary<string, float> _0024DTSHYD;

	[Token(Token = "0x40009BA")]
	[FieldOffset(Offset = "0xF0")]
	private readonly Dictionary<string, int> _0024vVEisL;

	[Token(Token = "0x40009BB")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024TlDQxI;

	[Token(Token = "0x40009BC")]
	[FieldOffset(Offset = "0xFC")]
	private int _0024QKLKEn;

	[Token(Token = "0x40009BD")]
	[FieldOffset(Offset = "0x100")]
	private string _0024dOXRSV;

	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x108")]
	private float _0024JhxKZv;

	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x10C")]
	private bool _0024kiikBD;

	[Token(Token = "0x40009C0")]
	[FieldOffset(Offset = "0x110")]
	private float _0024iIayIR;

	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x114")]
	private float _0024RicGkI;

	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x118")]
	private string _0024sAesNg;

	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x120")]
	private ulong _0024taQOss;

	[Token(Token = "0x40009C4")]
	[FieldOffset(Offset = "0x128")]
	private readonly List<KeyValuePair<string, float>> _0024zZyQmL;

	[Token(Token = "0x40009C5")]
	[FieldOffset(Offset = "0x130")]
	private readonly HashSet<string> _0024bStCri;

	[Token(Token = "0x40009C6")]
	[FieldOffset(Offset = "0x138")]
	private float _0024fTaSpu;

	[Token(Token = "0x40009C7")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024HPmrJd;

	[Token(Token = "0x40009C8")]
	[FieldOffset(Offset = "0x140")]
	private float _0024jJGEpw;

	[Token(Token = "0x40009C9")]
	[FieldOffset(Offset = "0x148")]
	private string _0024PbNFSr;

	[Token(Token = "0x40009CA")]
	[FieldOffset(Offset = "0x150")]
	private string _0024TYOrEK;

	[Token(Token = "0x40009CB")]
	[FieldOffset(Offset = "0x158")]
	private float _0024FaNDBv;

	[Token(Token = "0x40009CC")]
	[FieldOffset(Offset = "0x15C")]
	private bool _0024cVTbvV;

	[Token(Token = "0x40009CD")]
	[FieldOffset(Offset = "0x15D")]
	private bool _0024SwHrQB;

	[Token(Token = "0x40009CE")]
	[FieldOffset(Offset = "0x160")]
	public int spareSlots;

	[Token(Token = "0x40009CF")]
	[FieldOffset(Offset = "0x164")]
	public uint staffSlots;

	[Token(Token = "0x40009D0")]
	[FieldOffset(Offset = "0x168")]
	public uint trainingPlayers;

	[Token(Token = "0x40009D1")]
	[FieldOffset(Offset = "0x16C")]
	public uint comfyPlayers;

	[Token(Token = "0x40009D2")]
	[FieldOffset(Offset = "0x170")]
	private bool _0024KsxFcP;

	[Token(Token = "0x40009D3")]
	private const string _0024HMkRiY = "ZONE";

	[Token(Token = "0x40009D4")]
	[FieldOffset(Offset = "0x171")]
	private bool _0024PBLtFb;

	[Token(Token = "0x40009D5")]
	public const byte _0024SWruRt = 54;

	[Token(Token = "0x40009D6")]
	[FieldOffset(Offset = "0x174")]
	public int smallRoom;

	[Token(Token = "0x40009D7")]
	[FieldOffset(Offset = "0x178")]
	public int tinyRoom;

	[Token(Token = "0x40009D8")]
	[FieldOffset(Offset = "0x17C")]
	public float gatherEvery;

	[Token(Token = "0x40009D9")]
	[FieldOffset(Offset = "0x180")]
	public float gatherAfter;

	[Token(Token = "0x40009DA")]
	[FieldOffset(Offset = "0x184")]
	public float gatherNotice;

	[Token(Token = "0x40009DB")]
	private const int _0024fsJbry = 4;

	[Token(Token = "0x40009DC")]
	private const int _0024dQSjCt = 4;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x188")]
	private int _0024DbtWLS;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x18C")]
	private float _0024ZkpfdI;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x190")]
	private float _0024GSzxeE;

	[Token(Token = "0x40009E0")]
	[FieldOffset(Offset = "0x198")]
	private string _0024buwxHn;

	[Token(Token = "0x40009E1")]
	[FieldOffset(Offset = "0x1A0")]
	private string _0024FlAjnm;

	[Token(Token = "0x40009E2")]
	[FieldOffset(Offset = "0x1A8")]
	private float _0024qOOWXQ;

	[Token(Token = "0x40009E3")]
	[FieldOffset(Offset = "0x1AC")]
	public float codeRoomTime;

	[CompilerGenerated]
	[Token(Token = "0x40009E4")]
	[FieldOffset(Offset = "0x1B0")]
	private string _0024zIdTaq;

	[Token(Token = "0x40009E5")]
	[FieldOffset(Offset = "0x1B8")]
	public readonly List<_0024MSbhlf> Servers;

	[CompilerGenerated]
	[Token(Token = "0x40009E6")]
	[FieldOffset(Offset = "0x1C0")]
	private bool _0024YdsBBn;

	[Token(Token = "0x40009E7")]
	[FieldOffset(Offset = "0x1C4")]
	private float _0024bEPrUw;

	[Token(Token = "0x40009E8")]
	private const int _0024MGsXAQ = 3;

	[Token(Token = "0x170000FF")]
	public static RoomManager _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x1AFA9E8", Offset = "0x1AF69E8", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x1AFAA30", Offset = "0x1AF6A30", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000100")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B6")]
		[Address(RVA = "0x1AFAC38", Offset = "0x1AF6C38", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x1AFAC40", Offset = "0x1AF6C40", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000101")]
	public string _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B8")]
		[Address(RVA = "0x1AFAC48", Offset = "0x1AF6C48", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B9")]
		[Address(RVA = "0x1AFAC50", Offset = "0x1AF6C50", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000102")]
	public int _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x60007BA")]
		[Address(RVA = "0x1AFAC58", Offset = "0x1AF6C58", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x1AFAC60", Offset = "0x1AF6C60", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000103")]
	public bool _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x1AFAC68", Offset = "0x1AF6C68", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007BD")]
		[Address(RVA = "0x1AFAC70", Offset = "0x1AF6C70", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000104")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x60007BE")]
		[Address(RVA = "0x1AFAC78", Offset = "0x1AF6C78", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000105")]
	public bool _0024WGppCI
	{
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0x1AF9788", Offset = "0x1AF5788", Length = "0x20")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000106")]
	public string _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C0")]
		[Address(RVA = "0x1AFAC88", Offset = "0x1AF6C88", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x1AFAC90", Offset = "0x1AF6C90", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000107")]
	public ProductUserId _0024IVYkWz
	{
		[Token(Token = "0x60007C2")]
		[Address(RVA = "0x1AFAC98", Offset = "0x1AF6C98", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000108")]
	public bool _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C3")]
		[Address(RVA = "0x1AFACA0", Offset = "0x1AF6CA0", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C4")]
		[Address(RVA = "0x1AFACA8", Offset = "0x1AF6CA8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000109")]
	public bool _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0x1AFACB0", Offset = "0x1AF6CB0", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0x1AFACB8", Offset = "0x1AF6CB8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700010A")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x1AFACC0", Offset = "0x1AF6CC0", Length = "0x3C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700010B")]
	public bool _0024lcpame
	{
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x1AFACFC", Offset = "0x1AF6CFC", Length = "0x6C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700010C")]
	public string _0024FWzkhM
	{
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x1AFAD68", Offset = "0x1AF6D68", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700010D")]
	public string _0024rmOuMZ
	{
		[CompilerGenerated]
		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x1AFAD70", Offset = "0x1AF6D70", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x1AFAD78", Offset = "0x1AF6D78", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700010E")]
	public static string _0024nlBMfZ
	{
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x1AEB458", Offset = "0x1AE7458", Length = "0x50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700010F")]
	private static string _0024dYERMN
	{
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x1AFAD80", Offset = "0x1AF6D80", Length = "0xA8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000110")]
	public string _0024nYEpEC
	{
		[CompilerGenerated]
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x1AFAE28", Offset = "0x1AF6E28", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x1AFAE30", Offset = "0x1AF6E30", Length = "0x10")]
		private set
		{
		}
	}

	[Token(Token = "0x17000111")]
	public string _0024COwAOF
	{
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x1AFAE40", Offset = "0x1AF6E40", Length = "0x2C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000112")]
	public uint _0024JUAOow
	{
		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x1AF990C", Offset = "0x1AF590C", Length = "0x1C")]
		get
		{
			return 0u;
		}
	}

	[Token(Token = "0x17000113")]
	public string _0024BJlIFZ
	{
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x1AF9860", Offset = "0x1AF5860", Length = "0xAC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000114")]
	public bool _0024jOehAC
	{
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x1AFAE6C", Offset = "0x1AF6E6C", Length = "0x68")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000115")]
	private LobbyInterface _0024PrXNTc
	{
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x1AFAED4", Offset = "0x1AF6ED4", Length = "0x60")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000116")]
	private static int _0024GIXhmU
	{
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x1AFF63C", Offset = "0x1AFB63C", Length = "0x158")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000117")]
	public bool _0024HjHnKL
	{
		[CompilerGenerated]
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x1B015FC", Offset = "0x1AFD5FC", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x1B01604", Offset = "0x1AFD604", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x14000002")]
	public static event Action _0024OzKTqy
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0x1AFAA88", Offset = "0x1AF6A88", Length = "0xD8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0x1AFAB60", Offset = "0x1AF6B60", Length = "0xD8")]
		remove
		{
		}
	}

	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x1AFAF34", Offset = "0x1AF6F34", Length = "0x128")]
	private void Awake()
	{
	}

	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x1AFB05C", Offset = "0x1AF705C", Length = "0xD4")]
	private void Start()
	{
	}

	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x1AFB3CC", Offset = "0x1AF73CC", Length = "0x7A8")]
	private void Update()
	{
	}

	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x1AFBB9C", Offset = "0x1AF7B9C", Length = "0x1D4")]
	private void _0024vaTGWM()
	{
	}

	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x1AFCC20", Offset = "0x1AF8C20", Length = "0x30")]
	public void _0024BRUYBz()
	{
	}

	[Token(Token = "0x60007DA")]
	[Address(RVA = "0x1AFCA30", Offset = "0x1AF8A30", Length = "0x1F0")]
	private void _0024KKtBWt()
	{
	}

	[Token(Token = "0x60007DB")]
	[Address(RVA = "0x1AFCC50", Offset = "0x1AF8C50", Length = "0x12C")]
	public void _0024dTyohg(ProductUserId _1)
	{
	}

	[Token(Token = "0x60007DC")]
	[Address(RVA = "0x1AFCD7C", Offset = "0x1AF8D7C", Length = "0xCC")]
	public void _0024PUHDmB()
	{
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1AFCE48", Offset = "0x1AF8E48", Length = "0xC")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x1AFCE54", Offset = "0x1AF8E54", Length = "0x1C4")]
	private void _0024SiVBHT()
	{
	}

	[Token(Token = "0x60007DF")]
	[Address(RVA = "0x1AFBD70", Offset = "0x1AF7D70", Length = "0x360")]
	private void _0024hHaKYK()
	{
	}

	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x1AFD424", Offset = "0x1AF9424", Length = "0x244")]
	public void _0024jXFMhT(byte[] _1, int _2)
	{
	}

	[Token(Token = "0x60007E1")]
	[Address(RVA = "0x1AFC47C", Offset = "0x1AF847C", Length = "0x130")]
	private bool _0024DzitgT()
	{
		return false;
	}

	[Token(Token = "0x60007E2")]
	[Address(RVA = "0x1AFD7DC", Offset = "0x1AF97DC", Length = "0x90")]
	private bool _0024eGGBEG(string _1)
	{
		return false;
	}

	[Token(Token = "0x60007E3")]
	[Address(RVA = "0x1AF2D74", Offset = "0x1AEED74", Length = "0x44")]
	public void _0024WGUZED(string _1)
	{
	}

	[Token(Token = "0x60007E4")]
	[Address(RVA = "0x1AFD86C", Offset = "0x1AF986C", Length = "0x34")]
	public void _0024JbnXTU()
	{
	}

	[Token(Token = "0x60007E5")]
	[Address(RVA = "0x1AFD8A0", Offset = "0x1AF98A0", Length = "0x14")]
	public void _0024YpgWlo()
	{
	}

	[Token(Token = "0x60007E6")]
	[Address(RVA = "0x1AFD8B4", Offset = "0x1AF98B4", Length = "0x10")]
	public void _0024AmoYOu()
	{
	}

	[Token(Token = "0x60007E7")]
	[Address(RVA = "0x1AFC18C", Offset = "0x1AF818C", Length = "0x14C")]
	private void _0024KjmesM()
	{
	}

	[Token(Token = "0x60007E8")]
	[Address(RVA = "0x1AFDEC8", Offset = "0x1AF9EC8", Length = "0xB8")]
	private bool _0024QWfNAw(bool _1)
	{
		return false;
	}

	[Token(Token = "0x60007E9")]
	[Address(RVA = "0x1AFDC74", Offset = "0x1AF9C74", Length = "0x3C")]
	private void _0024GtnWat(string _1)
	{
	}

	[Token(Token = "0x60007EA")]
	[Address(RVA = "0x1AFDF80", Offset = "0x1AF9F80", Length = "0x180")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x60007EB")]
	[Address(RVA = "0x1AFB130", Offset = "0x1AF7130", Length = "0x29C")]
	private void Login()
	{
	}

	[Token(Token = "0x60007EC")]
	[Address(RVA = "0x1AFE100", Offset = "0x1AFA100", Length = "0xE0")]
	private void _0024fGgbaN(Result _1)
	{
	}

	[Token(Token = "0x60007ED")]
	[Address(RVA = "0x1AFE1E0", Offset = "0x1AFA1E0", Length = "0x148")]
	private void _0024LrlLmm(int _1)
	{
	}

	[Token(Token = "0x60007EE")]
	[Address(RVA = "0x1AFE328", Offset = "0x1AFA328", Length = "0xA4")]
	public void _0024lcGpPQ()
	{
	}

	[Token(Token = "0x60007EF")]
	[Address(RVA = "0x1AF64BC", Offset = "0x1AF24BC", Length = "0x18C")]
	public void _0024VfoFzz()
	{
	}

	[Token(Token = "0x60007F0")]
	[Address(RVA = "0x1AFE3CC", Offset = "0x1AFA3CC", Length = "0x190")]
	private void _0024CLgepg(string _1, int _2, uint _3, Action<List<LobbyDetails>> _4)
	{
	}

	[Token(Token = "0x60007F1")]
	[Address(RVA = "0x1AFC5AC", Offset = "0x1AF85AC", Length = "0x25C")]
	private void _0024hoHdxz()
	{
	}

	[Token(Token = "0x60007F2")]
	[Address(RVA = "0x1AFE9D8", Offset = "0x1AFA9D8", Length = "0xC8")]
	private static bool _0024EbBQxN(string _1)
	{
		return false;
	}

	[Token(Token = "0x60007F3")]
	[Address(RVA = "0x1AFEAA0", Offset = "0x1AFAAA0", Length = "0x190")]
	private void _0024CyxDCr(string _1, float _2)
	{
	}

	[Token(Token = "0x60007F4")]
	[Address(RVA = "0x1AFEC30", Offset = "0x1AFAC30", Length = "0x100")]
	public void _0024GepSKO(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60007F5")]
	[Address(RVA = "0x1AFE844", Offset = "0x1AFA844", Length = "0x194")]
	private void _0024GOQKby(string _1)
	{
	}

	[Token(Token = "0x60007F6")]
	[Address(RVA = "0x1AFC808", Offset = "0x1AF8808", Length = "0x228")]
	private void _0024sMweSG(string _1, string _2)
	{
	}

	[Token(Token = "0x60007F7")]
	[Address(RVA = "0x1AFED58", Offset = "0x1AFAD58", Length = "0x368")]
	private LobbyDetails _0024hAJfTE(List<LobbyDetails> _1, string _2, uint _3 = 0u)
	{
		return null;
	}

	[Token(Token = "0x60007F8")]
	[Address(RVA = "0x1AFF43C", Offset = "0x1AFB43C", Length = "0x44")]
	public static int _0024ZToxZd(int _1, int _2, bool _3)
	{
		return 0;
	}

	[Token(Token = "0x60007F9")]
	[Address(RVA = "0x1AFF5B0", Offset = "0x1AFB5B0", Length = "0x8C")]
	public static int _0024EUsahb(int _1, int _2, int _3, int _4, int _5, bool _6)
	{
		return 0;
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x1AFF3AC", Offset = "0x1AFB3AC", Length = "0x90")]
	private static bool _0024RcWYHz(string _1)
	{
		return false;
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x1AFF794", Offset = "0x1AFB794", Length = "0x64")]
	private bool _0024wbznoE(LobbyDetails _1, uint _2)
	{
		return false;
	}

	[Token(Token = "0x60007FD")]
	[Address(RVA = "0x1AFF7F8", Offset = "0x1AFB7F8", Length = "0xFC")]
	private static void _0024XfEIdA(List<LobbyDetails> _1)
	{
	}

	[Token(Token = "0x60007FE")]
	[Address(RVA = "0x1AF5DBC", Offset = "0x1AF1DBC", Length = "0x3BC")]
	public void _0024NJZMZt(string _1)
	{
	}

	[Token(Token = "0x60007FF")]
	[Address(RVA = "0x1AFF8F4", Offset = "0x1AFB8F4", Length = "0x134")]
	private void _0024UDDZPD(string _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000800")]
	[Address(RVA = "0x1AFFA4C", Offset = "0x1AFBA4C", Length = "0x174")]
	private void _0024DVvDxY(string _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000801")]
	[Address(RVA = "0x1AFFC44", Offset = "0x1AFBC44", Length = "0x168")]
	private void _0024CyKblJ(string _1, int _2, int _3)
	{
	}

	[IteratorStateMachine(typeof(_0024RB))]
	[Token(Token = "0x6000802")]
	[Address(RVA = "0x1AFFBC0", Offset = "0x1AFBBC0", Length = "0x84")]
	private IEnumerator _0024uMerNg(float _1, Action _2)
	{
		return null;
	}

	[Token(Token = "0x6000803")]
	[Address(RVA = "0x1AFFDAC", Offset = "0x1AFBDAC", Length = "0x120")]
	public void _0024pZoXJh()
	{
	}

	[Token(Token = "0x6000804")]
	[Address(RVA = "0x1AFFECC", Offset = "0x1AFBECC", Length = "0x1A0")]
	public void _0024qOQtOr(Action<int> _1)
	{
	}

	[Token(Token = "0x6000805")]
	[Address(RVA = "0x1B0006C", Offset = "0x1AFC06C", Length = "0x1E8")]
	public void _0024WBvVNc(string _1, Action<string, int> _2)
	{
	}

	[Token(Token = "0x6000806")]
	[Address(RVA = "0x1AF6648", Offset = "0x1AF2648", Length = "0xE4")]
	public void _0024Jflghp()
	{
	}

	[Token(Token = "0x6000807")]
	[Address(RVA = "0x1AFD8C4", Offset = "0x1AF98C4", Length = "0x3B0")]
	private bool _0024qkTDXM()
	{
		return false;
	}

	[Token(Token = "0x6000808")]
	[Address(RVA = "0x1AFBB74", Offset = "0x1AF7B74", Length = "0x28")]
	private void _0024rLgniB(string _1)
	{
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x1AFED30", Offset = "0x1AFAD30", Length = "0x28")]
	private void _0024gHRXSN(string _1, string _2, bool _3, Action<List<LobbyDetails>> _4)
	{
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x1AFFA28", Offset = "0x1AFBA28", Length = "0x24")]
	private void _0024ileVyY(string _1, string _2, bool _3, bool _4, Action<List<LobbyDetails>> _5)
	{
	}

	[Token(Token = "0x600080B")]
	[Address(RVA = "0x1AFE55C", Offset = "0x1AFA55C", Length = "0x2E8")]
	private void _0024XBJRrN(string _1, string _2, bool _3, bool _4, int _5, uint _6, Action<List<LobbyDetails>> _7)
	{
	}

	[Token(Token = "0x600080C")]
	[Address(RVA = "0x1B00254", Offset = "0x1AFC254", Length = "0x158")]
	private void _0024AVVkug(LobbySearch _1, string _2, string _3)
	{
	}

	[Token(Token = "0x600080D")]
	[Address(RVA = "0x1B003AC", Offset = "0x1AFC3AC", Length = "0x130")]
	private static void _0024oitpcD(LobbySearch _1, Utf8String _2, long _3)
	{
	}

	[Token(Token = "0x600080E")]
	[Address(RVA = "0x1B004DC", Offset = "0x1AFC4DC", Length = "0x1D4")]
	private void _0024NTliDE(string _1, bool _2, bool _3 = false)
	{
	}

	[Token(Token = "0x600080F")]
	[Address(RVA = "0x1AFD018", Offset = "0x1AF9018", Length = "0x40C")]
	private void _0024LUBddn(string _1, string _2, int _3 = 1)
	{
	}

	[Token(Token = "0x6000810")]
	[Address(RVA = "0x1B006B0", Offset = "0x1AFC6B0", Length = "0x158")]
	private void _0024iTjzIV(LobbyModification _1, string _2, string _3)
	{
	}

	[Token(Token = "0x6000811")]
	[Address(RVA = "0x1B00808", Offset = "0x1AFC808", Length = "0x1CC")]
	private void _0024RlHEAn(LobbyDetails _1, string _2, bool _3, bool _4 = false, bool _5 = false, bool _6 = false, Action _7 = null)
	{
	}

	[Token(Token = "0x6000812")]
	[Address(RVA = "0x1B009D4", Offset = "0x1AFC9D4", Length = "0x178")]
	private void _0024UGLySj(Result _1, string _2, bool _3, bool _4, bool _5, bool _6, Action _7)
	{
	}

	[Token(Token = "0x6000813")]
	[Address(RVA = "0x1B00B4C", Offset = "0x1AFCB4C", Length = "0x100")]
	private uint _0024nuwynd(string _1)
	{
		return 0u;
	}

	[Token(Token = "0x6000814")]
	[Address(RVA = "0x1B00C4C", Offset = "0x1AFCC4C", Length = "0xCC")]
	private void _0024vAKMLI()
	{
	}

	[Token(Token = "0x6000815")]
	[Address(RVA = "0x1AFDCB0", Offset = "0x1AF9CB0", Length = "0x218")]
	private void _0024YSeaJC(Action _1)
	{
	}

	[Token(Token = "0x6000816")]
	[Address(RVA = "0x1B00D18", Offset = "0x1AFCD18", Length = "0x280")]
	public bool _0024nCjiJC(List<ProductUserId> _1)
	{
		return false;
	}

	[Token(Token = "0x6000817")]
	[Address(RVA = "0x1B00F98", Offset = "0x1AFCF98", Length = "0x1F0")]
	public void _0024MZudVf(ProductUserId _1)
	{
	}

	[Token(Token = "0x6000818")]
	[Address(RVA = "0x1AFD668", Offset = "0x1AF9668", Length = "0x174")]
	public string _0024kDMGGA()
	{
		return null;
	}

	[Token(Token = "0x6000819")]
	[Address(RVA = "0x1AFC2D8", Offset = "0x1AF82D8", Length = "0x1A4")]
	private void _0024TslJIh()
	{
	}

	[Token(Token = "0x600081A")]
	[Address(RVA = "0x1B01318", Offset = "0x1AFD318", Length = "0x2AC")]
	public bool _0024DUzifI(string _1)
	{
		return false;
	}

	[Token(Token = "0x600081B")]
	[Address(RVA = "0x1B01188", Offset = "0x1AFD188", Length = "0x190")]
	private void _0024lIUqHg()
	{
	}

	[Token(Token = "0x600081C")]
	[Address(RVA = "0x1AFF0C0", Offset = "0x1AFB0C0", Length = "0x13C")]
	private uint _0024pGVUht(LobbyDetails _1, out string _2)
	{
		_2 = null;
		return 0u;
	}

	[Token(Token = "0x600081D")]
	[Address(RVA = "0x1AFF480", Offset = "0x1AFB480", Length = "0x130")]
	private uint _0024QQePkO(LobbyDetails _1)
	{
		return 0u;
	}

	[Token(Token = "0x600081E")]
	[Address(RVA = "0x1B015C4", Offset = "0x1AFD5C4", Length = "0x38")]
	public static uint _0024wTzIsp(uint _1, uint _2, uint _3, bool _4)
	{
		return 0u;
	}

	[Token(Token = "0x6000821")]
	[Address(RVA = "0x1AF9928", Offset = "0x1AF5928", Length = "0x104")]
	public void _0024CnNWGc()
	{
	}

	[Token(Token = "0x6000822")]
	[Address(RVA = "0x1B0160C", Offset = "0x1AFD60C", Length = "0x4B4")]
	private void _0024bsKSOl(List<LobbyDetails> _1)
	{
	}

	[Token(Token = "0x6000823")]
	[Address(RVA = "0x1AFC0D0", Offset = "0x1AF80D0", Length = "0xBC")]
	private void _0024WQkmwM()
	{
	}

	[Token(Token = "0x6000824")]
	[Address(RVA = "0x1B01C8C", Offset = "0x1AFDC8C", Length = "0x108")]
	private static void _0024pFEZdn(Dictionary<string, HashSet<string>> _1, string _2, string _3)
	{
	}

	[Token(Token = "0x6000825")]
	[Address(RVA = "0x1B01D94", Offset = "0x1AFDD94", Length = "0x180")]
	private static string _0024CSiNhK(Dictionary<string, HashSet<string>> _1)
	{
		return null;
	}

	[Token(Token = "0x6000826")]
	[Address(RVA = "0x1B02028", Offset = "0x1AFE028", Length = "0xA0")]
	private static string _0024NMeeVw(LobbyDetails _1)
	{
		return null;
	}

	[Token(Token = "0x6000827")]
	[Address(RVA = "0x1B01F14", Offset = "0x1AFDF14", Length = "0x114")]
	public static bool _0024MpQrlz(string _1, string _2)
	{
		return false;
	}

	[Token(Token = "0x6000828")]
	[Address(RVA = "0x1AFF1FC", Offset = "0x1AFB1FC", Length = "0x1B0")]
	private string _0024IGntYT(LobbyDetails _1, string _2)
	{
		return null;
	}

	[Token(Token = "0x6000829")]
	[Address(RVA = "0x1B01AC0", Offset = "0x1AFDAC0", Length = "0x1CC")]
	private string _0024PWnMLr(LobbyDetails _1)
	{
		return null;
	}

	[Token(Token = "0x600082A")]
	[Address(RVA = "0x1B020C8", Offset = "0x1AFE0C8", Length = "0xE8")]
	private string _0024UVaRuM()
	{
		return null;
	}

	[Token(Token = "0x600082B")]
	[Address(RVA = "0x1B021B0", Offset = "0x1AFE1B0", Length = "0x30C")]
	public RoomManager()
	{
	}
}
