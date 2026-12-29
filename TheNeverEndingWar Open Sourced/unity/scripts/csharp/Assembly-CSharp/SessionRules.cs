using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20000E0")]
public class SessionRules : MonoBehaviour
{
	[Token(Token = "0x20000E1")]
	public enum Tab
	{
		[Token(Token = "0x4000801")]
		Players,
		[Token(Token = "0x4000802")]
		Reports,
		[Token(Token = "0x4000803")]
		Bans,
		[Token(Token = "0x4000804")]
		Mods,
		[Token(Token = "0x4000805")]
		Look
	}

	[Token(Token = "0x20000E2")]
	public class _0024HMoClb
	{
		[Token(Token = "0x4000806")]
		[FieldOffset(Offset = "0x10")]
		public ulong _0024PMhzxd;

		[Token(Token = "0x4000807")]
		[FieldOffset(Offset = "0x18")]
		public string _0024QTYMNT;

		[Token(Token = "0x4000808")]
		[FieldOffset(Offset = "0x20")]
		public string _0024yJzsMi;

		[Token(Token = "0x4000809")]
		[FieldOffset(Offset = "0x28")]
		public string _0024MyzbnF;

		[Token(Token = "0x400080A")]
		[FieldOffset(Offset = "0x30")]
		public string _0024aDkhel;

		[Token(Token = "0x400080B")]
		[FieldOffset(Offset = "0x38")]
		public string _0024mGvdiW;

		[Token(Token = "0x400080C")]
		[FieldOffset(Offset = "0x40")]
		public bool _0024GsHclK;

		[Token(Token = "0x400080D")]
		[FieldOffset(Offset = "0x41")]
		public bool _0024YnSYgH;

		[Token(Token = "0x400080E")]
		[FieldOffset(Offset = "0x44")]
		public Badge _0024sfPdmB;

		[Token(Token = "0x6000675")]
		[Address(RVA = "0x1AD7258", Offset = "0x1AD3258", Length = "0x68")]
		public _0024HMoClb()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000E3")]
	private class Crew
	{
		[Token(Token = "0x400080F")]
		[FieldOffset(Offset = "0x10")]
		public List<string> ids;

		[Token(Token = "0x4000810")]
		[FieldOffset(Offset = "0x18")]
		public List<string> names;

		[Token(Token = "0x4000811")]
		[FieldOffset(Offset = "0x20")]
		public List<string> trials;

		[Token(Token = "0x4000812")]
		[FieldOffset(Offset = "0x28")]
		public List<string> givers;

		[Token(Token = "0x4000813")]
		[FieldOffset(Offset = "0x30")]
		public List<string> devs;

		[Token(Token = "0x4000814")]
		[FieldOffset(Offset = "0x38")]
		public List<int> kinds;

		[Token(Token = "0x6000676")]
		[Address(RVA = "0x1AD9830", Offset = "0x1AD5830", Length = "0x16C")]
		public Crew()
		{
		}
	}

	[Token(Token = "0x20000E4")]
	private class _0024cjsOiz
	{
		[Token(Token = "0x4000815")]
		[FieldOffset(Offset = "0x10")]
		public string _0024DlIEAE;

		[Token(Token = "0x4000816")]
		[FieldOffset(Offset = "0x18")]
		public ulong _0024FdIAau;

		[Token(Token = "0x4000817")]
		[FieldOffset(Offset = "0x20")]
		public string _0024Cpotbt;

		[Token(Token = "0x4000818")]
		[FieldOffset(Offset = "0x28")]
		public int _0024aztUsb;

		[Token(Token = "0x4000819")]
		[FieldOffset(Offset = "0x2C")]
		public int _0024LszGDp;

		[Token(Token = "0x400081A")]
		[FieldOffset(Offset = "0x30")]
		public uint _0024yLraFo;

		[Token(Token = "0x400081B")]
		[FieldOffset(Offset = "0x34")]
		public bool _0024IaOupH;

		[Token(Token = "0x6000677")]
		[Address(RVA = "0x1AD94BC", Offset = "0x1AD54BC", Length = "0x8")]
		public _0024cjsOiz()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40007C7")]
	private static SessionRules _0024RLJUVz;

	[Token(Token = "0x40007C8")]
	public const byte _0024XHzwHJ = 40;

	[Token(Token = "0x40007C9")]
	public const int _0024CakPcz = 10;

	[Token(Token = "0x40007CA")]
	private const string _0024otejee = "";

	[Token(Token = "0x40007CB")]
	private const string _0024mNhEMZ = "";

	[Token(Token = "0x40007CC")]
	private const string _0024rrQcXg = "";

	[Token(Token = "0x40007CD")]
	private const int _0024wpptCW = 10;

	[Token(Token = "0x40007CE")]
	private const string _0024dGHHYs = "";

	[Token(Token = "0x40007CF")]
	private const string _0024eUJaqJ = "";

	[Token(Token = "0x40007D0")]
	private const string _0024yzwmjp = "";

	[Token(Token = "0x40007D1")]
	public const string _0024knTXUv = "";

	[Token(Token = "0x40007D2")]
	public const string _0024bCaRTc = "";

	[Token(Token = "0x40007D3")]
	[FieldOffset(Offset = "0x20")]
	private Crew _0024ESiAwg;

	[Token(Token = "0x40007D4")]
	[FieldOffset(Offset = "0x28")]
	private readonly HashSet<string> _0024iRpqIZ;

	[Token(Token = "0x40007D5")]
	[FieldOffset(Offset = "0x30")]
	private char _0024bBvrSn;

	[Token(Token = "0x40007D6")]
	[FieldOffset(Offset = "0x38")]
	private ulong _0024HmvSBE;

	[Token(Token = "0x40007D7")]
	[FieldOffset(Offset = "0x40")]
	private float _0024scyhXV;

	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x44")]
	private float _0024bPUIfp;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x48")]
	private float _0024Lpztiz;

	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024dnhbUj;

	[CompilerGenerated]
	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x50")]
	private bool _0024baHOvT;

	[CompilerGenerated]
	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x54")]
	private int _0024isYYhB;

	[CompilerGenerated]
	[Token(Token = "0x40007DD")]
	[FieldOffset(Offset = "0x58")]
	private string _0024QCzkNK;

	[CompilerGenerated]
	[Token(Token = "0x40007DE")]
	[FieldOffset(Offset = "0x60")]
	private Tab _0024VPdItf;

	[CompilerGenerated]
	[Token(Token = "0x40007DF")]
	[FieldOffset(Offset = "0x64")]
	private int _0024annIjO;

	[Token(Token = "0x40007E0")]
	[FieldOffset(Offset = "0x68")]
	public readonly List<_0024HMoClb> Listed;

	[Token(Token = "0x40007E1")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024HMoClb> _0024yUhhkf;

	[Token(Token = "0x40007E2")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024asCRaI._0024ByQdil> _0024UPDycz;

	[Token(Token = "0x40007E3")]
	[FieldOffset(Offset = "0x80")]
	private ulong _0024EiVgFn;

	[Token(Token = "0x40007E4")]
	[FieldOffset(Offset = "0x88")]
	private string _0024SJKeVH;

	[Token(Token = "0x40007E5")]
	[FieldOffset(Offset = "0x90")]
	private string _0024UGkRVt;

	[Token(Token = "0x40007E6")]
	[FieldOffset(Offset = "0x98")]
	private Task<bool> _0024AwnkRO;

	[Token(Token = "0x40007E7")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024qxMTzV;

	[Token(Token = "0x40007E8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024vWXqhk;

	[Token(Token = "0x40007E9")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024EtSKYp;

	[Token(Token = "0x40007EA")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024EmUQrk;

	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0xB0")]
	private string _0024SwSWaF;

	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0xB8")]
	private string _0024gaLOuf;

	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024WzAmNf;

	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0xC4")]
	private float _0024JrMUOP;

	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0xC8")]
	private string _0024OnqNup;

	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0xD0")]
	private ulong _0024QkndYG;

	[Token(Token = "0x40007F1")]
	private const string _0024ChooSc = "";

	[Token(Token = "0x40007F2")]
	[FieldOffset(Offset = "0xD8")]
	private int _0024QyvyRF;

	[Token(Token = "0x40007F3")]
	[FieldOffset(Offset = "0xE0")]
	public AudioClip alertClip;

	[Range(0f, 1f)]
	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0xE8")]
	public float alertVolume;

	[Token(Token = "0x40007F5")]
	[FieldOffset(Offset = "0xF0")]
	private readonly List<_0024lPEDlQ.Case> _0024qypdej;

	[Token(Token = "0x40007F6")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024yUYurn;

	[Token(Token = "0x40007F7")]
	[FieldOffset(Offset = "0xFC")]
	private float _0024GUtEga;

	[Token(Token = "0x40007F8")]
	[FieldOffset(Offset = "0x100")]
	private AudioSource _0024UYaZaH;

	[Token(Token = "0x40007F9")]
	private const int _0024VkOXao = 42;

	[CompilerGenerated]
	[Token(Token = "0x40007FA")]
	[FieldOffset(Offset = "0x108")]
	private bool _0024SehLLw;

	[CompilerGenerated]
	[Token(Token = "0x40007FB")]
	[FieldOffset(Offset = "0x109")]
	private bool _0024iFLoyJ;

	[CompilerGenerated]
	[Token(Token = "0x40007FC")]
	[FieldOffset(Offset = "0x110")]
	private string _0024TeAxne;

	[Token(Token = "0x40007FD")]
	[FieldOffset(Offset = "0x118")]
	private readonly List<_0024cjsOiz> _0024vgxdLO;

	[Token(Token = "0x40007FE")]
	[FieldOffset(Offset = "0x120")]
	private readonly Dictionary<ulong, _0024cjsOiz> _0024QyniRi;

	[Token(Token = "0x40007FF")]
	[FieldOffset(Offset = "0x128")]
	private int _0024Yvaqdv;

	[Token(Token = "0x170000D2")]
	public static SessionRules _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x1AD0B78", Offset = "0x1ACCB78", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x1AD0BC0", Offset = "0x1ACCBC0", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170000D3")]
	public static int _0024TuhcKq
	{
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x1AD0C18", Offset = "0x1ACCC18", Length = "0x64")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000D4")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x1AD0C7C", Offset = "0x1ACCC7C", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x1AD0C84", Offset = "0x1ACCC84", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000D5")]
	public bool _0024rBVOZE
	{
		[MethodImpl((MethodImplOptions)8)]
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x1AD0C8C", Offset = "0x1ACCC8C", Length = "0x74")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000D6")]
	public bool _0024RDPaOs
	{
		[MethodImpl((MethodImplOptions)8)]
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x1AD0D00", Offset = "0x1ACCD00", Length = "0x70")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000D7")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x1AD0D70", Offset = "0x1ACCD70", Length = "0x14")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000D8")]
	public char _0024WGppCI
	{
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x1AD0D84", Offset = "0x1ACCD84", Length = "0x50")]
		get
		{
			return '\0';
		}
	}

	[Token(Token = "0x170000D9")]
	public string _0024OrCBuW
	{
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x1AD0DD4", Offset = "0x1ACCDD4", Length = "0x70")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000DA")]
	public int _0024IVYkWz
	{
		[CompilerGenerated]
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x1AD0E44", Offset = "0x1ACCE44", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x1AD0E4C", Offset = "0x1ACCE4C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000DB")]
	public string _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x1AD0E54", Offset = "0x1ACCE54", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x1AD0E5C", Offset = "0x1ACCE5C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000DC")]
	public Tab _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x1AD0E64", Offset = "0x1ACCE64", Length = "0x8")]
		get
		{
			return Tab.Players;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x1AD0E6C", Offset = "0x1ACCE6C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000DD")]
	public int _0024vnTxuA
	{
		[CompilerGenerated]
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x1AD0E74", Offset = "0x1ACCE74", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x1AD0E7C", Offset = "0x1ACCE7C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000DE")]
	public int _0024lcpame
	{
		[Token(Token = "0x600061A")]
		[Address(RVA = "0x1AD0E84", Offset = "0x1ACCE84", Length = "0x44")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000DF")]
	public int _0024FWzkhM
	{
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x1AD0EC8", Offset = "0x1ACCEC8", Length = "0x60")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000E0")]
	public bool _0024rmOuMZ
	{
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x1AD0F28", Offset = "0x1ACCF28", Length = "0x28")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000E1")]
	public int _0024nlBMfZ
	{
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x1AD0F50", Offset = "0x1ACCF50", Length = "0xA0")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000E2")]
	public bool _0024dYERMN
	{
		[CompilerGenerated]
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x1AD0FF0", Offset = "0x1ACCFF0", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x1AD0FF8", Offset = "0x1ACCFF8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000E3")]
	public bool _0024nYEpEC
	{
		[CompilerGenerated]
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x1AD1000", Offset = "0x1ACD000", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x1AD1008", Offset = "0x1ACD008", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000E4")]
	public string _0024COwAOF
	{
		[CompilerGenerated]
		[Token(Token = "0x6000622")]
		[Address(RVA = "0x1AD1010", Offset = "0x1ACD010", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000623")]
		[Address(RVA = "0x1AD1018", Offset = "0x1ACD018", Length = "0x10")]
		private set
		{
		}
	}

	[Token(Token = "0x170000E5")]
	public string _0024JUAOow
	{
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x1AD1028", Offset = "0x1ACD028", Length = "0xE0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000E6")]
	private static int _0024BJlIFZ
	{
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x1AD1108", Offset = "0x1ACD108", Length = "0xF0")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000E7")]
	public bool _0024jOehAC
	{
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x1AD11F8", Offset = "0x1ACD1F8", Length = "0x7C")]
		get
		{
			return false;
		}
		[Token(Token = "0x6000627")]
		[Address(RVA = "0x1AD1274", Offset = "0x1ACD274", Length = "0x80")]
		set
		{
		}
	}

	[Token(Token = "0x170000E8")]
	public bool _0024PrXNTc
	{
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x1AD3CE8", Offset = "0x1ACFCE8", Length = "0x108")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000E9")]
	public int _0024GIXhmU
	{
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x1ADA458", Offset = "0x1AD6458", Length = "0x278")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170000EA")]
	public bool _0024HjHnKL
	{
		[Token(Token = "0x6000645")]
		[Address(RVA = "0x1ADA6D0", Offset = "0x1AD66D0", Length = "0x14")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000EB")]
	public bool _0024OzKTqy
	{
		[Token(Token = "0x6000646")]
		[Address(RVA = "0x1ADA6E4", Offset = "0x1AD66E4", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000628")]
	[Address(RVA = "0x1AD12F4", Offset = "0x1ACD2F4", Length = "0x314")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000629")]
	[Address(RVA = "0x1AD1608", Offset = "0x1ACD608", Length = "0xE0")]
	public static string _0024ticQTo()
	{
		return null;
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x1AD16E8", Offset = "0x1ACD6E8", Length = "0x490")]
	private void Update()
	{
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x1AD3944", Offset = "0x1ACF944", Length = "0x258")]
	private void _0024JrBgCo()
	{
	}

	[Token(Token = "0x600062D")]
	[Address(RVA = "0x1AD3DF0", Offset = "0x1ACFDF0", Length = "0x208")]
	private string _0024ZQMdPg()
	{
		return null;
	}

	[Token(Token = "0x600062E")]
	[Address(RVA = "0x1AD3FF8", Offset = "0x1ACFFF8", Length = "0x1D8")]
	private void _0024cOKDlY(_0024HMoClb _1)
	{
	}

	[Token(Token = "0x600062F")]
	[Address(RVA = "0x1AD372C", Offset = "0x1ACF72C", Length = "0x218")]
	private void _0024wvutya()
	{
	}

	[Token(Token = "0x6000630")]
	[Address(RVA = "0x1AD6FC8", Offset = "0x1AD2FC8", Length = "0x290")]
	private _0024HMoClb _0024PbQjsq(string _1, ulong _2, string _3, string _4)
	{
		return null;
	}

	[Token(Token = "0x6000631")]
	[Address(RVA = "0x1AD41D0", Offset = "0x1AD01D0", Length = "0x6E4")]
	private void _0024uvolEK()
	{
	}

	[Token(Token = "0x6000632")]
	[Address(RVA = "0x1AD48B4", Offset = "0x1AD08B4", Length = "0x938")]
	private void _0024DVzPGb()
	{
	}

	[Token(Token = "0x6000633")]
	[Address(RVA = "0x1AD51EC", Offset = "0x1AD11EC", Length = "0x2B8")]
	private void _0024QdOnAW()
	{
	}

	[Token(Token = "0x6000634")]
	[Address(RVA = "0x1AD54A4", Offset = "0x1AD14A4", Length = "0x8D0")]
	private void _0024wYEiea()
	{
	}

	[Token(Token = "0x6000635")]
	[Address(RVA = "0x1AD8830", Offset = "0x1AD4830", Length = "0x248")]
	private string _0024CVXoJB(string _1, ulong _2)
	{
		return null;
	}

	[Token(Token = "0x6000636")]
	[Address(RVA = "0x1AD7620", Offset = "0x1AD3620", Length = "0x1210")]
	private void _0024vSiGVg()
	{
	}

	[Token(Token = "0x6000637")]
	[Address(RVA = "0x1AD8D34", Offset = "0x1AD4D34", Length = "0x390")]
	private void _0024ynLMXz(string _1, ulong _2, string _3)
	{
	}

	[Token(Token = "0x6000638")]
	[Address(RVA = "0x1AD72C0", Offset = "0x1AD32C0", Length = "0x218")]
	private string _0024WfroyN(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000639")]
	[Address(RVA = "0x1AD94CC", Offset = "0x1AD54CC", Length = "0x2C8")]
	private Badge _0024sbwwYW(ulong _1)
	{
		return Badge.None;
	}

	[Token(Token = "0x600063A")]
	[Address(RVA = "0x1AD979C", Offset = "0x1AD579C", Length = "0x94")]
	private bool _0024JArvWr(_0024fEzwKg._0024WpMnIc _1)
	{
		return false;
	}

	[Token(Token = "0x600063B")]
	[Address(RVA = "0x1AD24BC", Offset = "0x1ACE4BC", Length = "0x2C0")]
	private void _0024hOZaRG()
	{
	}

	[Token(Token = "0x600063C")]
	[Address(RVA = "0x1AD90C4", Offset = "0x1AD50C4", Length = "0x3F8")]
	private Crew _0024HLwpaZ()
	{
		return null;
	}

	[Token(Token = "0x600063D")]
	[Address(RVA = "0x1AD999C", Offset = "0x1AD599C", Length = "0x108")]
	private string _0024cWMRXt()
	{
		return null;
	}

	[Token(Token = "0x600063E")]
	[Address(RVA = "0x1AD5D74", Offset = "0x1AD1D74", Length = "0x1254")]
	private void _0024kvODVT()
	{
	}

	[Token(Token = "0x600063F")]
	[Address(RVA = "0x1AD9E20", Offset = "0x1AD5E20", Length = "0x10C")]
	private void _0024ttzEAt(string _1, ulong _2, string _3, Badge _4, string _5)
	{
	}

	[Token(Token = "0x6000640")]
	[Address(RVA = "0x1ADA394", Offset = "0x1AD6394", Length = "0xC4")]
	private static int _0024gsvfwg(_0024HMoClb _1, _0024HMoClb _2)
	{
		return 0;
	}

	[Token(Token = "0x6000641")]
	[Address(RVA = "0x1AD9F34", Offset = "0x1AD5F34", Length = "0x138")]
	private static int _0024navGjn(string _1)
	{
		return 0;
	}

	[Token(Token = "0x6000642")]
	[Address(RVA = "0x1AD9D28", Offset = "0x1AD5D28", Length = "0xF8")]
	private static string _0024eFwuGP(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000644")]
	[Address(RVA = "0x1AD8BA8", Offset = "0x1AD4BA8", Length = "0x78")]
	public bool _0024upEjhp(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000647")]
	[Address(RVA = "0x1ADA6EC", Offset = "0x1AD66EC", Length = "0xD8")]
	public bool _0024oaMVOp(Badge _1)
	{
		return false;
	}

	[Token(Token = "0x6000648")]
	[Address(RVA = "0x1ADA7C4", Offset = "0x1AD67C4", Length = "0x78")]
	public bool _0024KJGWkx(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000649")]
	[Address(RVA = "0x1ADA83C", Offset = "0x1AD683C", Length = "0x70")]
	public bool _0024wffNvM(string _1)
	{
		return false;
	}

	[Token(Token = "0x600064A")]
	[Address(RVA = "0x1ADA8AC", Offset = "0x1AD68AC", Length = "0x1CC")]
	private void _0024WnNQRG(_0024HMoClb _1)
	{
	}

	[Token(Token = "0x600064B")]
	[Address(RVA = "0x1ADAAB8", Offset = "0x1AD6AB8", Length = "0x2A4")]
	private void _0024DFQVPF(_0024HMoClb _1)
	{
	}

	[Token(Token = "0x600064C")]
	[Address(RVA = "0x1ADAD5C", Offset = "0x1AD6D5C", Length = "0x298")]
	private void _0024FXORTQ(_0024HMoClb _1, Badge _2)
	{
	}

	[Token(Token = "0x600064D")]
	[Address(RVA = "0x1ADB094", Offset = "0x1AD7094", Length = "0x214")]
	private void _0024uRaFPa(_0024HMoClb _1, Badge _2)
	{
	}

	[Token(Token = "0x600064E")]
	[Address(RVA = "0x1ADB35C", Offset = "0x1AD735C", Length = "0x30C")]
	private void _0024xdVGzt(string _1, string _2, Badge _3, Badge _4, string _5)
	{
	}

	[Token(Token = "0x600064F")]
	[Address(RVA = "0x1ADB668", Offset = "0x1AD7668", Length = "0x328")]
	private static string _0024chLipt(string _1, string _2)
	{
		return null;
	}

	[Token(Token = "0x6000650")]
	[Address(RVA = "0x1AD8C20", Offset = "0x1AD4C20", Length = "0x114")]
	public Badge _0024Mzvdqy(string _1)
	{
		return Badge.None;
	}

	[Token(Token = "0x6000651")]
	[Address(RVA = "0x1AD277C", Offset = "0x1ACE77C", Length = "0x6D8")]
	private void _0024KjgAWu()
	{
	}

	[Token(Token = "0x6000652")]
	[Address(RVA = "0x1ADAA78", Offset = "0x1AD6A78", Length = "0x40")]
	public bool _0024DmrRaM(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000653")]
	[Address(RVA = "0x1ADA06C", Offset = "0x1AD606C", Length = "0x328")]
	private void _0024ZGHSUh(string _1, string _2, Badge _3 = Badge.Mod)
	{
	}

	[Token(Token = "0x6000654")]
	[Address(RVA = "0x1ADB998", Offset = "0x1AD7998", Length = "0x130")]
	private void _0024rXaUgL(string _1)
	{
	}

	[Token(Token = "0x6000655")]
	[Address(RVA = "0x1AD74D8", Offset = "0x1AD34D8", Length = "0x148")]
	private static string _0024GfDVMU(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000656")]
	[Address(RVA = "0x1ADBAC8", Offset = "0x1AD7AC8", Length = "0xC10")]
	public string _0024cXcAKT()
	{
		return null;
	}

	[Token(Token = "0x6000657")]
	[Address(RVA = "0x1ADC704", Offset = "0x1AD8704", Length = "0x1C8")]
	public void _0024xHDuUM(_0024lPEDlQ.Case _1, bool _2)
	{
	}

	[Token(Token = "0x6000658")]
	[Address(RVA = "0x1AD3B9C", Offset = "0x1ACFB9C", Length = "0x144")]
	private void _0024XOtNck()
	{
	}

	[Token(Token = "0x6000659")]
	[Address(RVA = "0x1ADC8CC", Offset = "0x1AD88CC", Length = "0x120")]
	private void _0024wWZBCl(float _1)
	{
	}

	[Token(Token = "0x600065A")]
	[Address(RVA = "0x1ADC9EC", Offset = "0x1AD89EC", Length = "0x428")]
	public static string _0024BJQTgK(List<_0024lPEDlQ.Case> _1)
	{
		return null;
	}

	[Token(Token = "0x600065B")]
	[Address(RVA = "0x1ADCE14", Offset = "0x1AD8E14", Length = "0x8C")]
	public void _0024SxCbfA(Tab _1)
	{
	}

	[Token(Token = "0x600065C")]
	[Address(RVA = "0x1ADCEA0", Offset = "0x1AD8EA0", Length = "0x54")]
	public void _0024IzKbbz(int _1)
	{
	}

	[Token(Token = "0x600065D")]
	[Address(RVA = "0x1ADCEF4", Offset = "0x1AD8EF4", Length = "0xE8")]
	public bool _0024claHJu(string _1)
	{
		return false;
	}

	[Token(Token = "0x600065E")]
	[Address(RVA = "0x1ADCFDC", Offset = "0x1AD8FDC", Length = "0x28C")]
	public static bool _0024EtIUmn(out int _1, out string _2)
	{
		_1 = default;
		_2 = null;
		return false;
	}

	[Token(Token = "0x600065F")]
	[Address(RVA = "0x1ADC6D8", Offset = "0x1AD86D8", Length = "0x2C")]
	private static int _0024apjmZm(char _1)
	{
		return 0;
	}

	[Token(Token = "0x6000660")]
	[Address(RVA = "0x1ADD268", Offset = "0x1AD9268", Length = "0x1F0")]
	public void _0024CbhqUi()
	{
	}

	[Token(Token = "0x6000661")]
	[Address(RVA = "0x1ADD600", Offset = "0x1AD9600", Length = "0x98")]
	public void _0024QqiWAD()
	{
	}

	[Token(Token = "0x6000662")]
	[Address(RVA = "0x1ADD458", Offset = "0x1AD9458", Length = "0x1A8")]
	private void _0024CXIQWA(_0024HMoClb _1, int _2)
	{
	}

	[Token(Token = "0x6000663")]
	[Address(RVA = "0x1ADD7B4", Offset = "0x1AD97B4", Length = "0x1F0")]
	public void _0024LAGNLi(string _1, int _2)
	{
	}

	[Token(Token = "0x6000664")]
	[Address(RVA = "0x1ADD698", Offset = "0x1AD9698", Length = "0x11C")]
	public void _0024wibmLs(char _1)
	{
	}

	[Token(Token = "0x6000665")]
	[Address(RVA = "0x1ADD9A4", Offset = "0x1AD99A4", Length = "0x10")]
	public void _0024gVJNpU(char _1)
	{
	}

	[Token(Token = "0x6000666")]
	[Address(RVA = "0x1ADD9B4", Offset = "0x1AD99B4", Length = "0xADC")]
	public void _0024WwTiYo(char _1)
	{
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x1ADEDB0", Offset = "0x1ADADB0", Length = "0xFC")]
	private void _0024LHJmhz(_0024HMoClb _1)
	{
	}

	[Token(Token = "0x6000668")]
	[Address(RVA = "0x1ADEEAC", Offset = "0x1ADAEAC", Length = "0x2F0")]
	private void _0024OVAUEN(_0024HMoClb _1, int _2, bool _3)
	{
	}

	[Token(Token = "0x6000669")]
	[Address(RVA = "0x1ADE5B4", Offset = "0x1ADA5B4", Length = "0x204")]
	private void _0024mDTZTS(_0024HMoClb _1)
	{
	}

	[Token(Token = "0x600066A")]
	[Address(RVA = "0x1ADE7B8", Offset = "0x1ADA7B8", Length = "0x4F8")]
	private void _0024YXfenn(_0024HMoClb _1, Badge _2)
	{
	}

	[Token(Token = "0x600066B")]
	[Address(RVA = "0x1ADF37C", Offset = "0x1ADB37C", Length = "0x15C")]
	private static void _0024qhOLel(_0024HMoClb _1, Badge _2, Badge _3)
	{
	}

	[Token(Token = "0x600066C")]
	[Address(RVA = "0x1ADF19C", Offset = "0x1ADB19C", Length = "0x1E0")]
	private void _0024sKEztr(string _1, int _2)
	{
	}

	[Token(Token = "0x600066D")]
	[Address(RVA = "0x1ADF4E0", Offset = "0x1ADB4E0", Length = "0x304")]
	public static void _0024sQwhxj(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x600066E")]
	[Address(RVA = "0x1ADF7E4", Offset = "0x1ADB7E4", Length = "0x290")]
	public SessionRules()
	{
	}
}
