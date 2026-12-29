using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000147")]
public class Tank : Vehicle
{
	[Serializable]
	[Token(Token = "0x2000148")]
	public class Hatch
	{
		[Token(Token = "0x4000BD7")]
		[FieldOffset(Offset = "0x10")]
		public Transform[] lids;

		[Token(Token = "0x4000BD8")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] farLids;

		[Token(Token = "0x4000BD9")]
		[FieldOffset(Offset = "0x20")]
		public Vector3[] open;

		[Token(Token = "0x4000BDA")]
		[FieldOffset(Offset = "0x28")]
		public Transform[] grips;

		[Token(Token = "0x4000BDB")]
		[FieldOffset(Offset = "0x30")]
		public int[] seats;

		[Token(Token = "0x4000BDC")]
		[FieldOffset(Offset = "0x38")]
		public Transform hole;

		[Token(Token = "0x4000BDD")]
		[FieldOffset(Offset = "0x40")]
		public Vector2 holeSize;

		[NonSerialized]
		[Token(Token = "0x4000BDE")]
		[FieldOffset(Offset = "0x48")]
		public bool shut;

		[NonSerialized]
		[Token(Token = "0x4000BDF")]
		[FieldOffset(Offset = "0x4C")]
		public float swing;

		[NonSerialized]
		[Token(Token = "0x4000BE0")]
		[FieldOffset(Offset = "0x50")]
		public float changedAt;

		[NonSerialized]
		[Token(Token = "0x4000BE1")]
		[FieldOffset(Offset = "0x54")]
		public float emptyFor;

		[NonSerialized]
		[Token(Token = "0x4000BE2")]
		[FieldOffset(Offset = "0x58")]
		public AudioSource voice;

		[Token(Token = "0x17000131")]
		public bool Open
		{
			[Token(Token = "0x600095E")]
			[Address(RVA = "0x1B14A8C", Offset = "0x1B10A8C", Length = "0x18")]
			get
			{
				return false;
			}
		}

		[Token(Token = "0x600095D")]
		[Address(RVA = "0x1B149E0", Offset = "0x1B109E0", Length = "0x64")]
		public bool _0024vOVxwk(int _1)
		{
			return false;
		}

		[Token(Token = "0x600095F")]
		[Address(RVA = "0x1B14F24", Offset = "0x1B10F24", Length = "0x2C")]
		public bool _0024mGMrTn(float _1, float _2)
		{
			return false;
		}

		[Token(Token = "0x6000960")]
		[Address(RVA = "0x1B16978", Offset = "0x1B12978", Length = "0x204")]
		public void _0024hmhedp()
		{
		}

		[Token(Token = "0x6000961")]
		[Address(RVA = "0x1B1CCC4", Offset = "0x1B18CC4", Length = "0x14")]
		public Hatch()
		{
		}
	}

	[Token(Token = "0x4000B7F")]
	public const byte _0024fNKEOk = 0;

	[Token(Token = "0x4000B80")]
	public const byte _0024RMaZfh = 1;

	[Token(Token = "0x4000B81")]
	public const byte _0024sHNksc = 2;

	[Token(Token = "0x4000B82")]
	public const byte _0024SqUdxa = 100;

	[Token(Token = "0x4000B83")]
	private const int _0024GMiZmB = 64;

	[Token(Token = "0x4000B84")]
	private const int _0024BSpjXx = 128;

	[Token(Token = "0x4000B85")]
	[FieldOffset(Offset = "0x140")]
	public Transform turret;

	[Token(Token = "0x4000B86")]
	[FieldOffset(Offset = "0x148")]
	public TankGun cannon;

	[Token(Token = "0x4000B87")]
	[FieldOffset(Offset = "0x150")]
	public TankTracks tracks;

	[Token(Token = "0x4000B88")]
	[FieldOffset(Offset = "0x158")]
	public Transform[] levers;

	[Token(Token = "0x4000B89")]
	[FieldOffset(Offset = "0x160")]
	public Transform[] leverGrips;

	[Token(Token = "0x4000B8A")]
	[FieldOffset(Offset = "0x168")]
	public Transform farTurret;

	[Token(Token = "0x4000B8B")]
	[FieldOffset(Offset = "0x170")]
	public Transform farGun;

	[Token(Token = "0x4000B8C")]
	[FieldOffset(Offset = "0x178")]
	public GameObject[] interior;

	[Token(Token = "0x4000B8D")]
	[FieldOffset(Offset = "0x180")]
	public float interiorRange;

	[Token(Token = "0x4000B8E")]
	[FieldOffset(Offset = "0x184")]
	public int loaderSeat;

	[Token(Token = "0x4000B8F")]
	[FieldOffset(Offset = "0x188")]
	public int openSeat;

	[Token(Token = "0x4000B90")]
	[FieldOffset(Offset = "0x18C")]
	public int bowSeat;

	[Token(Token = "0x4000B91")]
	[FieldOffset(Offset = "0x190")]
	public Transform shellSpot;

	[Token(Token = "0x4000B92")]
	[FieldOffset(Offset = "0x198")]
	public Transform gunnerSpot;

	[Token(Token = "0x4000B93")]
	[FieldOffset(Offset = "0x1A0")]
	public Transform shell3D;

	[Token(Token = "0x4000B94")]
	[FieldOffset(Offset = "0x1A8")]
	public float shellReach;

	[Token(Token = "0x4000B95")]
	[FieldOffset(Offset = "0x1AC")]
	public float breechReach;

	[Token(Token = "0x4000B96")]
	[FieldOffset(Offset = "0x1B0")]
	public AudioClip grabClip;

	[Token(Token = "0x4000B97")]
	[FieldOffset(Offset = "0x1B8")]
	public AudioClip driveClip;

	[Token(Token = "0x4000B98")]
	[FieldOffset(Offset = "0x1C0")]
	public AudioClip trackClip;

	[Token(Token = "0x4000B99")]
	[FieldOffset(Offset = "0x1C8")]
	public AudioClip hatchClip;

	[Token(Token = "0x4000B9A")]
	[FieldOffset(Offset = "0x1D0")]
	public AudioClip creakClip;

	[Token(Token = "0x4000B9B")]
	[FieldOffset(Offset = "0x1D8")]
	public Hatch[] hatches;

	[Token(Token = "0x4000B9C")]
	[FieldOffset(Offset = "0x1E0")]
	public Transform duck;

	[Token(Token = "0x4000B9D")]
	[FieldOffset(Offset = "0x1E8")]
	public Renderer[] outside;

	[Token(Token = "0x4000B9E")]
	[FieldOffset(Offset = "0x1F0")]
	public Renderer[] inside;

	[Token(Token = "0x4000B9F")]
	[FieldOffset(Offset = "0x1F8")]
	public Renderer[] plugs;

	[Token(Token = "0x4000BA0")]
	[FieldOffset(Offset = "0x200")]
	public Renderer barrel;

	[Token(Token = "0x4000BA1")]
	[FieldOffset(Offset = "0x208")]
	public float hatchTime;

	[Token(Token = "0x4000BA2")]
	[FieldOffset(Offset = "0x20C")]
	public float hatchReach;

	[Token(Token = "0x4000BA3")]
	[FieldOffset(Offset = "0x210")]
	public float driveVolume;

	[Token(Token = "0x4000BA4")]
	[FieldOffset(Offset = "0x214")]
	public float trackVolume;

	[Token(Token = "0x4000BA5")]
	[FieldOffset(Offset = "0x218")]
	public float holdBack;

	[Token(Token = "0x4000BA6")]
	[FieldOffset(Offset = "0x21C")]
	public float trackHalf;

	[Token(Token = "0x4000BA7")]
	[FieldOffset(Offset = "0x220")]
	public float trackFront;

	[Token(Token = "0x4000BA8")]
	[FieldOffset(Offset = "0x224")]
	public float topSpeed;

	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x228")]
	public float reverseSpeed;

	[Token(Token = "0x4000BAA")]
	[FieldOffset(Offset = "0x22C")]
	public float turnRate;

	[Token(Token = "0x4000BAB")]
	[FieldOffset(Offset = "0x230")]
	public float pull;

	[Token(Token = "0x4000BAC")]
	[FieldOffset(Offset = "0x234")]
	public float brakes;

	[Token(Token = "0x4000BAD")]
	[FieldOffset(Offset = "0x238")]
	public float turnPull;

	[Token(Token = "0x4000BAE")]
	[FieldOffset(Offset = "0x23C")]
	public float leverTravel;

	[Token(Token = "0x4000BAF")]
	[FieldOffset(Offset = "0x240")]
	public float leverTilt;

	[Token(Token = "0x4000BB0")]
	[FieldOffset(Offset = "0x244")]
	public float leverReach;

	[Token(Token = "0x4000BB1")]
	[FieldOffset(Offset = "0x248")]
	public float weight;

	[Token(Token = "0x4000BB2")]
	[FieldOffset(Offset = "0x24C")]
	public float kickTilt;

	[Token(Token = "0x4000BB3")]
	[FieldOffset(Offset = "0x250")]
	public float kickShove;

	[Token(Token = "0x4000BB4")]
	[FieldOffset(Offset = "0x254")]
	public float rockSpeed;

	[Token(Token = "0x4000BB5")]
	[FieldOffset(Offset = "0x258")]
	public float rockFade;

	[Token(Token = "0x4000BB6")]
	[FieldOffset(Offset = "0x25C")]
	private float _0024SlpDvZ;

	[Token(Token = "0x4000BB7")]
	[FieldOffset(Offset = "0x260")]
	private float _0024dLIJmN;

	[Token(Token = "0x4000BB8")]
	[FieldOffset(Offset = "0x264")]
	private float _0024muuRnK;

	[Token(Token = "0x4000BB9")]
	[FieldOffset(Offset = "0x268")]
	private float _0024rkHFya;

	[Token(Token = "0x4000BBA")]
	[FieldOffset(Offset = "0x26C")]
	private Vector2 _0024zmFQJu;

	[Token(Token = "0x4000BBB")]
	[FieldOffset(Offset = "0x274")]
	private Vector2 _0024kktxzG;

	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x27C")]
	private float _0024QoXTXy;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x280")]
	private float _0024ahqiDY;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x284")]
	private float _0024HMXABw;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x288")]
	private Vector3 _0024MHbEGM;

	[Token(Token = "0x4000BC0")]
	[FieldOffset(Offset = "0x298")]
	private readonly float[] _0024EuGxUG;

	[Token(Token = "0x4000BC1")]
	[FieldOffset(Offset = "0x2A0")]
	private readonly float[] _0024RaNAYD;

	[Token(Token = "0x4000BC2")]
	[FieldOffset(Offset = "0x2A8")]
	private readonly bool[] _0024QjnkUx;

	[Token(Token = "0x4000BC3")]
	[FieldOffset(Offset = "0x2B0")]
	private readonly int[] _0024jnFcxg;

	[Token(Token = "0x4000BC4")]
	[FieldOffset(Offset = "0x2B8")]
	private readonly float[] _0024QUIgda;

	[Token(Token = "0x4000BC5")]
	[FieldOffset(Offset = "0x2C0")]
	private readonly float[] _0024eTeNwQ;

	[Token(Token = "0x4000BC6")]
	[FieldOffset(Offset = "0x2C8")]
	private readonly Quaternion[] _0024zPOUWP;

	[Token(Token = "0x4000BC7")]
	[FieldOffset(Offset = "0x2D0")]
	private Quaternion[] _0024npQpEM;

	[Token(Token = "0x4000BC8")]
	[FieldOffset(Offset = "0x2D8")]
	private int _0024AiarpR;

	[Token(Token = "0x4000BC9")]
	[FieldOffset(Offset = "0x2DC")]
	private float _0024UoweBL;

	[Token(Token = "0x4000BCA")]
	[FieldOffset(Offset = "0x2E0")]
	private int _0024vuhxVH;

	[Token(Token = "0x4000BCB")]
	[FieldOffset(Offset = "0x2E4")]
	private int _0024oKMYqZ;

	[Token(Token = "0x4000BCC")]
	[FieldOffset(Offset = "0x2E8")]
	private bool _0024dtNOBV;

	[Token(Token = "0x4000BCD")]
	[FieldOffset(Offset = "0x2EC")]
	private float _0024LEbjIk;

	[Token(Token = "0x4000BCE")]
	[FieldOffset(Offset = "0x2F0")]
	private float _0024PwXmig;

	[Token(Token = "0x4000BCF")]
	[FieldOffset(Offset = "0x2F4")]
	private Quaternion _0024cSXepU;

	[Token(Token = "0x4000BD0")]
	[FieldOffset(Offset = "0x304")]
	private float _0024ootuuA;

	[Token(Token = "0x4000BD1")]
	[FieldOffset(Offset = "0x308")]
	private bool _0024EkgorS;

	[Token(Token = "0x4000BD2")]
	[FieldOffset(Offset = "0x30C")]
	private Vector3 _0024lgaArS;

	[Token(Token = "0x4000BD3")]
	[FieldOffset(Offset = "0x318")]
	private AudioSource _0024VacRte;

	[Token(Token = "0x4000BD4")]
	[FieldOffset(Offset = "0x320")]
	private AudioSource[] _0024dMImsH;

	[Token(Token = "0x4000BD5")]
	[FieldOffset(Offset = "0x328")]
	private readonly List<AudioLowPassFilter> _0024VVjcDb;

	[Token(Token = "0x4000BD6")]
	private static readonly Vector3[] _0024ZthUCN;

	[Token(Token = "0x1700012D")]
	public new float _0024ZMneaX
	{
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x1B144BC", Offset = "0x1B104BC", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700012E")]
	public new bool _0024TuhcKq
	{
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x1B144C4", Offset = "0x1B104C4", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700012F")]
	public override string _0024RNniif
	{
		[Token(Token = "0x600091A")]
		[Address(RVA = "0x1B144D4", Offset = "0x1B104D4", Length = "0x40")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000130")]
	public override byte _0024rBVOZE
	{
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x1B16490", Offset = "0x1B12490", Length = "0xA0")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x1B14514", Offset = "0x1B10514", Length = "0x30")]
	public override Transform _0024PLyezO(int _1)
	{
		return null;
	}

	[Token(Token = "0x600091C")]
	[Address(RVA = "0x1B14544", Offset = "0x1B10544", Length = "0x70")]
	public void _0024GxbOcR(float _1)
	{
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0x1B145B4", Offset = "0x1B105B4", Length = "0x134")]
	private void _0024bitvyL(float _1)
	{
	}

	[Token(Token = "0x600091E")]
	[Address(RVA = "0x1B146E8", Offset = "0x1B106E8", Length = "0x23C")]
	private void _0024weaREB()
	{
	}

	[Token(Token = "0x600091F")]
	[Address(RVA = "0x1B14924", Offset = "0x1B10924", Length = "0x24")]
	public override bool _0024anyXqY(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000920")]
	[Address(RVA = "0x1B14948", Offset = "0x1B10948", Length = "0x98")]
	private Hatch _0024RsxoEJ(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000921")]
	[Address(RVA = "0x1B14A44", Offset = "0x1B10A44", Length = "0x1C")]
	public override bool _0024CGRKzA(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000922")]
	[Address(RVA = "0x1B14A60", Offset = "0x1B10A60", Length = "0x2C")]
	public override bool _0024RbCDYO(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000923")]
	[Address(RVA = "0x1B14AA4", Offset = "0x1B10AA4", Length = "0x148")]
	public override bool _0024PSvtlW(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000924")]
	[Address(RVA = "0x1B14BEC", Offset = "0x1B10BEC", Length = "0x338")]
	public override bool _0024WTKJLb(int _1, Vector3 _2, Vector3 _3)
	{
		return false;
	}

	[Token(Token = "0x6000925")]
	[Address(RVA = "0x1B14F50", Offset = "0x1B10F50", Length = "0xEC")]
	public override bool _0024WJZbWi(int _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		return false;
	}

	[Token(Token = "0x6000926")]
	[Address(RVA = "0x1B1503C", Offset = "0x1B1103C", Length = "0x2D4")]
	private bool _0024RcSnGc(int _1, Vector3 _2, Vector3 _3, bool _4)
	{
		return false;
	}

	[Token(Token = "0x6000927")]
	[Address(RVA = "0x1B15310", Offset = "0x1B11310", Length = "0x38")]
	public override bool _0024vIRzzz(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000928")]
	[Address(RVA = "0x1B15348", Offset = "0x1B11348", Length = "0xCC")]
	public override Vector3 _0024dCpMkJ(int _1)
	{
		return default;
	}

	[Token(Token = "0x6000929")]
	[Address(RVA = "0x1B15414", Offset = "0x1B11414", Length = "0x434")]
	private bool _0024rCNgcU(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x600092A")]
	[Address(RVA = "0x1B15A24", Offset = "0x1B11A24", Length = "0xAC")]
	public bool _0024nKjbPr(int _1)
	{
		return false;
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x1B15908", Offset = "0x1B11908", Length = "0xE4")]
	private bool _0024DfRgVX(int _1)
	{
		return false;
	}

	[Token(Token = "0x600092C")]
	[Address(RVA = "0x1B15B9C", Offset = "0x1B11B9C", Length = "0x38")]
	private Transform _0024MHfGKw(int _1)
	{
		return null;
	}

	[Token(Token = "0x600092D")]
	[Address(RVA = "0x1B159EC", Offset = "0x1B119EC", Length = "0x38")]
	private Transform _0024UFIJfU(int _1)
	{
		return null;
	}

	[Token(Token = "0x600092E")]
	[Address(RVA = "0x1B15BD4", Offset = "0x1B11BD4", Length = "0x70")]
	public string _0024ApJcJl(int _1)
	{
		return null;
	}

	[Token(Token = "0x600092F")]
	[Address(RVA = "0x1B15C44", Offset = "0x1B11C44", Length = "0x104")]
	public override bool _0024yiKBxh(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x1B16128", Offset = "0x1B12128", Length = "0x98")]
	public void _0024cWiQrS(int _1, int _2)
	{
	}

	[Token(Token = "0x6000931")]
	[Address(RVA = "0x1B15D48", Offset = "0x1B11D48", Length = "0xD0")]
	private void _0024sPblar(Hatch _1, bool _2)
	{
	}

	[Token(Token = "0x6000932")]
	[Address(RVA = "0x1B161C0", Offset = "0x1B121C0", Length = "0xD4")]
	private static void _0024rsQLCk(Hatch _1, AudioClip _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6000933")]
	[Address(RVA = "0x1B16294", Offset = "0x1B12294", Length = "0xB0")]
	public override void _0024JjlHSc(Vector3 _1)
	{
	}

	[Token(Token = "0x6000934")]
	[Address(RVA = "0x1B16344", Offset = "0x1B12344", Length = "0xBC")]
	public override string _0024jLxwhC(int _1, Vector3 _2)
	{
		return null;
	}

	[Token(Token = "0x6000935")]
	[Address(RVA = "0x1B16400", Offset = "0x1B12400", Length = "0x90")]
	public override string _0024NVDzTe(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000937")]
	[Address(RVA = "0x1B16530", Offset = "0x1B12530", Length = "0xB0")]
	public override void _0024RNbxMr(byte _1)
	{
	}

	[Token(Token = "0x6000938")]
	[Address(RVA = "0x1B16660", Offset = "0x1B12660", Length = "0x270")]
	private void _0024PqcOFC(float _1)
	{
	}

	[Token(Token = "0x6000939")]
	[Address(RVA = "0x1B16B7C", Offset = "0x1B12B7C", Length = "0x334")]
	private void _0024ACtank()
	{
	}

	[Token(Token = "0x600093A")]
	[Address(RVA = "0x1B17088", Offset = "0x1B13088", Length = "0xEC")]
	private static void _0024ePoOmH(Renderer[] _1, bool _2)
	{
	}

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x1B171E8", Offset = "0x1B131E8", Length = "0xE0")]
	public override string _0024RqQiAR(int _1)
	{
		return null;
	}

	[Token(Token = "0x600093C")]
	[Address(RVA = "0x1B172C8", Offset = "0x1B132C8", Length = "0x2C0")]
	public override string _0024PfCcnE(int _1, bool _2, float _3, bool _4)
	{
		return null;
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x1B176A4", Offset = "0x1B136A4", Length = "0x90")]
	private string _0024AcVcAU()
	{
		return null;
	}

	[Token(Token = "0x600093E")]
	[Address(RVA = "0x1B17754", Offset = "0x1B13754", Length = "0x11C")]
	public override bool _0024ykaOax(int _1, out Vector3 _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x600093F")]
	[Address(RVA = "0x1B17870", Offset = "0x1B13870", Length = "0x558")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000940")]
	[Address(RVA = "0x1B180A0", Offset = "0x1B140A0", Length = "0x114")]
	private AudioSource _0024ANKixx(Transform _1, AudioClip _2, float _3)
	{
		return null;
	}

	[Token(Token = "0x6000941")]
	[Address(RVA = "0x1B181B4", Offset = "0x1B141B4", Length = "0x1A4")]
	private void _0024gpaetr(AudioSource _1)
	{
	}

	[Token(Token = "0x6000942")]
	[Address(RVA = "0x1B18358", Offset = "0x1B14358", Length = "0x1A4")]
	private static void _0024ayERmw(AudioSource _1, float _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6000943")]
	[Address(RVA = "0x1B184FC", Offset = "0x1B144FC", Length = "0x470")]
	private void _0024dBxbHK(float _1)
	{
	}

	[Token(Token = "0x6000944")]
	[Address(RVA = "0x1B1896C", Offset = "0x1B1496C", Length = "0xA4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000945")]
	[Address(RVA = "0x1B18A10", Offset = "0x1B14A10", Length = "0xA4")]
	protected override void _0024PaBRSF()
	{
	}

	[Token(Token = "0x6000946")]
	[Address(RVA = "0x1B18AB4", Offset = "0x1B14AB4", Length = "0x134")]
	protected override void _0024HBjpFK()
	{
	}

	[Token(Token = "0x6000947")]
	[Address(RVA = "0x1B18C60", Offset = "0x1B14C60", Length = "0x3C")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x6000948")]
	[Address(RVA = "0x1B15848", Offset = "0x1B11848", Length = "0xC0")]
	private int _0024uSSuId(Vector3 _1)
	{
		return 0;
	}

	[Token(Token = "0x6000949")]
	[Address(RVA = "0x1B18C9C", Offset = "0x1B14C9C", Length = "0x30C")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		return false;
	}

	[Token(Token = "0x600094A")]
	[Address(RVA = "0x1B18FA8", Offset = "0x1B14FA8", Length = "0x12C")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
	}

	[Token(Token = "0x600094B")]
	[Address(RVA = "0x1B190D4", Offset = "0x1B150D4", Length = "0x30")]
	public override void _0024UKjRdG(int _1)
	{
	}

	[Token(Token = "0x600094C")]
	[Address(RVA = "0x1B19104", Offset = "0x1B15104", Length = "0x144")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x600094D")]
	[Address(RVA = "0x1B19248", Offset = "0x1B15248", Length = "0x44")]
	private static float _0024GXbzdt(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x600094E")]
	[Address(RVA = "0x1B1928C", Offset = "0x1B1528C", Length = "0xF4C")]
	public override void _0024rNtmZz(float _1, bool _2)
	{
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0x1B1A62C", Offset = "0x1B1662C", Length = "0x2F4")]
	private void _0024aztxPy(ref Vector3 _1, Quaternion _2, float _3)
	{
	}

	[Token(Token = "0x6000950")]
	[Address(RVA = "0x1B1A2E0", Offset = "0x1B162E0", Length = "0x64")]
	private void _0024OBavyh(float _1)
	{
	}

	[Token(Token = "0x6000951")]
	[Address(RVA = "0x1B1B210", Offset = "0x1B17210", Length = "0x4")]
	public override void _0024dCORgi(float _1, string _2)
	{
	}

	[Token(Token = "0x6000952")]
	[Address(RVA = "0x1B1B214", Offset = "0x1B17214", Length = "0xA0")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		_1 = default;
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x6000953")]
	[Address(RVA = "0x1B1B2B4", Offset = "0x1B172B4", Length = "0x4C")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
	}

	[Token(Token = "0x6000954")]
	[Address(RVA = "0x1B1B300", Offset = "0x1B17300", Length = "0x5F8")]
	protected override void _0024nXmHnV(float _1)
	{
	}

	[Token(Token = "0x6000955")]
	[Address(RVA = "0x1B1BCE8", Offset = "0x1B17CE8", Length = "0x19C")]
	public override bool _0024NsQqwM(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000956")]
	[Address(RVA = "0x1B1BE84", Offset = "0x1B17E84", Length = "0x1B8")]
	public override bool _0024jlOQYp(int _1, int _2, Vector3 _3)
	{
		return false;
	}

	[Token(Token = "0x6000957")]
	[Address(RVA = "0x1B1C074", Offset = "0x1B18074", Length = "0x384")]
	private void _0024FRonDu(Vector3 _1)
	{
	}

	[Token(Token = "0x6000958")]
	[Address(RVA = "0x1B1C3F8", Offset = "0x1B183F8", Length = "0x74")]
	public override bool _0024PImDKY(int _1, int _2, out Vector3 _3)
	{
		_3 = default;
		return false;
	}

	[Token(Token = "0x6000959")]
	[Address(RVA = "0x1B1C46C", Offset = "0x1B1846C", Length = "0x1A4")]
	public override void _0024tHCxUZ(int _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x600095A")]
	[Address(RVA = "0x1B1C740", Offset = "0x1B18740", Length = "0x128")]
	public override void _0024RVeAib(int _1)
	{
	}

	[Token(Token = "0x600095B")]
	[Address(RVA = "0x1B1C8E0", Offset = "0x1B188E0", Length = "0x29C")]
	public Tank()
	{
	}
}
