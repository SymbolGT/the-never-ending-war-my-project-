using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(1000)]
[Token(Token = "0x200001D")]
public class MimicBot : MonoBehaviour
{
	[Token(Token = "0x200001E")]
	private enum Stage
	{
		[Token(Token = "0x4000215")]
		Hidden,
		[Token(Token = "0x4000216")]
		Walking,
		[Token(Token = "0x4000217")]
		Staring,
		[Token(Token = "0x4000218")]
		Stretching,
		[Token(Token = "0x4000219")]
		Chasing
	}

	[Token(Token = "0x200001F")]
	private struct _0024XCVPTZ
	{
		[Token(Token = "0x400021A")]
		[FieldOffset(Offset = "0x0")]
		public string _0024wsTEpE;

		[Token(Token = "0x400021B")]
		[FieldOffset(Offset = "0x8")]
		public bool _0024fZBEle;

		[Token(Token = "0x400021C")]
		[FieldOffset(Offset = "0xC")]
		public Vector3 _0024qzGuYa;

		[Token(Token = "0x400021D")]
		[FieldOffset(Offset = "0x18")]
		public Vector3 _0024qaucWm;

		[Token(Token = "0x400021E")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 _0024NVDOyy;

		[Token(Token = "0x400021F")]
		[FieldOffset(Offset = "0x30")]
		public Vector3 _0024nevfEt;
	}

	[Token(Token = "0x2000020")]
	private enum Mood
	{
		[Token(Token = "0x4000221")]
		Walk,
		[Token(Token = "0x4000222")]
		Sit,
		[Token(Token = "0x4000223")]
		Stand
	}

	[Token(Token = "0x2000024")]
	public class _0024H
	{
	}

	[Token(Token = "0x2000025")]
	public class _0024h
	{
	}

	[Token(Token = "0x2000026")]
	public class _0024G
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x400018D")]
	private static MimicBot _0024aVlRVl;

	[Token(Token = "0x400018E")]
	[FieldOffset(Offset = "0x20")]
	public Transform head;

	[Token(Token = "0x400018F")]
	[FieldOffset(Offset = "0x28")]
	public AudioClip crackClip;

	[Token(Token = "0x4000190")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip yellClip;

	[Token(Token = "0x4000191")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip[] stepClips;

	[Token(Token = "0x4000192")]
	[FieldOffset(Offset = "0x40")]
	public Material fadeMaterial;

	[Token(Token = "0x4000193")]
	[FieldOffset(Offset = "0x48")]
	public Vector2 firstSpawnDelay;

	[Token(Token = "0x4000194")]
	[FieldOffset(Offset = "0x50")]
	public Vector2 respawnDelay;

	[Range(0f, 1f)]
	[Token(Token = "0x4000195")]
	[FieldOffset(Offset = "0x58")]
	public float spawnChance;

	[Token(Token = "0x4000196")]
	[FieldOffset(Offset = "0x5C")]
	public float retryDelay;

	[Token(Token = "0x4000197")]
	[FieldOffset(Offset = "0x60")]
	public float spawnMinDistance;

	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x64")]
	public float spawnMaxDistance;

	[Token(Token = "0x4000199")]
	[FieldOffset(Offset = "0x68")]
	public float lifetime;

	[Token(Token = "0x400019A")]
	[FieldOffset(Offset = "0x6C")]
	public LayerMask sightLayers;

	[Token(Token = "0x400019B")]
	[FieldOffset(Offset = "0x70")]
	public float walkSpeed;

	[Token(Token = "0x400019C")]
	[FieldOffset(Offset = "0x74")]
	public float wanderRadius;

	[Token(Token = "0x400019D")]
	[FieldOffset(Offset = "0x78")]
	public float eyeHeight;

	[Token(Token = "0x400019E")]
	[FieldOffset(Offset = "0x7C")]
	public float stepLength;

	[Token(Token = "0x400019F")]
	[FieldOffset(Offset = "0x80")]
	public float swingTime;

	[Token(Token = "0x40001A0")]
	[FieldOffset(Offset = "0x84")]
	public float swingHeight;

	[Token(Token = "0x40001A1")]
	[FieldOffset(Offset = "0x88")]
	public Vector2 walkTime;

	[Token(Token = "0x40001A2")]
	[FieldOffset(Offset = "0x90")]
	public Vector2 idleTime;

	[Range(0f, 1f)]
	[Token(Token = "0x40001A3")]
	[FieldOffset(Offset = "0x98")]
	public float standChance;

	[Token(Token = "0x40001A4")]
	[FieldOffset(Offset = "0x9C")]
	public float sitEyeHeight;

	[Token(Token = "0x40001A5")]
	[FieldOffset(Offset = "0xA0")]
	public float standEyeHeight;

	[Token(Token = "0x40001A6")]
	[FieldOffset(Offset = "0xA4")]
	public float bounce;

	[Token(Token = "0x40001A7")]
	[FieldOffset(Offset = "0xA8")]
	public float bounceGravity;

	[Token(Token = "0x40001A8")]
	[FieldOffset(Offset = "0xAC")]
	public float pushSurge;

	[Token(Token = "0x40001A9")]
	[FieldOffset(Offset = "0xB0")]
	public float plantHeight;

	[Range(0f, 1f)]
	[Token(Token = "0x40001AA")]
	[FieldOffset(Offset = "0xB4")]
	public float stepVolume;

	[Token(Token = "0x40001AB")]
	[FieldOffset(Offset = "0xB8")]
	public float nearDistance;

	[Token(Token = "0x40001AC")]
	[FieldOffset(Offset = "0xBC")]
	public float stayTime;

	[Token(Token = "0x40001AD")]
	[FieldOffset(Offset = "0xC0")]
	public float touchDistance;

	[Token(Token = "0x40001AE")]
	[FieldOffset(Offset = "0xC4")]
	public float stareTime;

	[Token(Token = "0x40001AF")]
	[FieldOffset(Offset = "0xC8")]
	public float stretchTime;

	[Token(Token = "0x40001B0")]
	[FieldOffset(Offset = "0xCC")]
	public float heightMultiplier;

	[Token(Token = "0x40001B1")]
	[FieldOffset(Offset = "0xD0")]
	public float armStretch;

	[Token(Token = "0x40001B2")]
	[FieldOffset(Offset = "0xD4")]
	public float restArmStretch;

	[Token(Token = "0x40001B3")]
	[FieldOffset(Offset = "0xD8")]
	public float jawStretch;

	[Token(Token = "0x40001B4")]
	[FieldOffset(Offset = "0xDC")]
	public float jawOpenExtra;

	[Token(Token = "0x40001B5")]
	[FieldOffset(Offset = "0xE0")]
	public float ceilingMargin;

	[Token(Token = "0x40001B6")]
	[FieldOffset(Offset = "0xE4")]
	public float chaseSpeedMultiplier;

	[Token(Token = "0x40001B7")]
	[FieldOffset(Offset = "0xE8")]
	public float minChaseSpeed;

	[Token(Token = "0x40001B8")]
	[FieldOffset(Offset = "0xEC")]
	public float chaseTimeout;

	[Token(Token = "0x40001B9")]
	[FieldOffset(Offset = "0xF0")]
	public float catchDistance;

	[Token(Token = "0x40001BA")]
	[FieldOffset(Offset = "0xF4")]
	public float yellInterval;

	[Token(Token = "0x40001BB")]
	[FieldOffset(Offset = "0xF8")]
	public float yellPitch;

	[Range(0f, 2f)]
	[Token(Token = "0x40001BC")]
	[FieldOffset(Offset = "0xFC")]
	public float yellVolume;

	[Token(Token = "0x40001BD")]
	[FieldOffset(Offset = "0x100")]
	public float crashTime;

	[Token(Token = "0x40001BE")]
	[FieldOffset(Offset = "0x104")]
	public float twitchAngle;

	[Token(Token = "0x40001BF")]
	[FieldOffset(Offset = "0x108")]
	public float twitchSpeed;

	[Token(Token = "0x40001C0")]
	[FieldOffset(Offset = "0x10C")]
	public float sendRate;

	[Token(Token = "0x40001C1")]
	private const byte _0024PBlnvp = 6;

	[Token(Token = "0x40001C2")]
	private const byte _0024xXbGZI = 7;

	[Token(Token = "0x40001C3")]
	[FieldOffset(Offset = "0x110")]
	private Stage _0024laaQvz;

	[Token(Token = "0x40001C4")]
	[FieldOffset(Offset = "0x118")]
	private GorillaBodyRig _0024TBfJHR;

	[Token(Token = "0x40001C5")]
	[FieldOffset(Offset = "0x120")]
	private Transform _0024MwWfoP;

	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x128")]
	private Transform _0024ZrpFxo;

	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x130")]
	private Transform _0024EQedPe;

	[Token(Token = "0x40001C8")]
	[FieldOffset(Offset = "0x138")]
	private Transform _0024rJxfMx;

	[Token(Token = "0x40001C9")]
	[FieldOffset(Offset = "0x140")]
	private Transform _0024InyAsa;

	[Token(Token = "0x40001CA")]
	[FieldOffset(Offset = "0x148")]
	private NavMeshAgent _0024gjPVIx;

	[Token(Token = "0x40001CB")]
	[FieldOffset(Offset = "0x150")]
	private NavMeshPath _0024yWrfOn;

	[Token(Token = "0x40001CC")]
	[FieldOffset(Offset = "0x158")]
	private AudioSource _0024GRyfRf;

	[Token(Token = "0x40001CD")]
	[FieldOffset(Offset = "0x160")]
	private AudioSource _0024wgupDE;

	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x168")]
	private RetroStyle _0024LdOlpb;

	[Token(Token = "0x40001CF")]
	[FieldOffset(Offset = "0x170")]
	private MonsterStalker _0024rOiJUr;

	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x178")]
	private PlayerNetwork _0024IXECqm;

	[Token(Token = "0x40001D1")]
	[FieldOffset(Offset = "0x180")]
	private Transform[] _0024wvjFdN;

	[Token(Token = "0x40001D2")]
	[FieldOffset(Offset = "0x188")]
	private Quaternion[] _0024DQxnFh;

	[Token(Token = "0x40001D3")]
	[FieldOffset(Offset = "0x190")]
	private bool _0024DBimSs;

	[Token(Token = "0x40001D4")]
	[FieldOffset(Offset = "0x194")]
	private float _0024DKVAdj;

	[Token(Token = "0x40001D5")]
	[FieldOffset(Offset = "0x198")]
	private Transform[] _0024HdZCyu;

	[Token(Token = "0x40001D6")]
	[FieldOffset(Offset = "0x1A0")]
	private Vector3[] _0024pBMqOa;

	[Token(Token = "0x40001D7")]
	[FieldOffset(Offset = "0x1A8")]
	private Transform[] _0024EQixyO;

	[Token(Token = "0x40001D8")]
	[FieldOffset(Offset = "0x1B0")]
	private Vector3[] _0024lEwBPI;

	[Token(Token = "0x40001D9")]
	[FieldOffset(Offset = "0x1B8")]
	private float _0024QIYDhP;

	[Token(Token = "0x40001DA")]
	[FieldOffset(Offset = "0x1BC")]
	private float _0024KLHpAo;

	[Token(Token = "0x40001DB")]
	[FieldOffset(Offset = "0x1C0")]
	private float _0024qmAVTv;

	[Token(Token = "0x40001DC")]
	[FieldOffset(Offset = "0x1C4")]
	private float _0024MELCFn;

	[Token(Token = "0x40001DD")]
	[FieldOffset(Offset = "0x1C8")]
	private float _0024pBjitE;

	[Token(Token = "0x40001DE")]
	[FieldOffset(Offset = "0x1CC")]
	private float _0024nkHZpu;

	[Token(Token = "0x40001DF")]
	[FieldOffset(Offset = "0x1D0")]
	private Vector3 _0024OpCBuu;

	[Token(Token = "0x40001E0")]
	[FieldOffset(Offset = "0x1DC")]
	private float _0024dAYoTi;

	[Token(Token = "0x40001E1")]
	[FieldOffset(Offset = "0x1E0")]
	private int _0024nDaZvg;

	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x1E4")]
	private Quaternion _0024YCZpLh;

	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x1F4")]
	private Vector3 _0024PFtAFg;

	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x200")]
	private Vector3 _0024PhaPiu;

	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x20C")]
	private Vector3 _0024TlvUty;

	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x218")]
	private Vector3 _0024MmiRck;

	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x224")]
	private int _0024gDOeEh;

	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x228")]
	private float _0024RoAUTI;

	[Token(Token = "0x40001E9")]
	[FieldOffset(Offset = "0x22C")]
	private float _0024DxAjez;

	[Token(Token = "0x40001EA")]
	[FieldOffset(Offset = "0x230")]
	private float _0024zWFuIb;

	[Token(Token = "0x40001EB")]
	[FieldOffset(Offset = "0x234")]
	private float _0024sRKsNu;

	[Token(Token = "0x40001EC")]
	[FieldOffset(Offset = "0x238")]
	private Mood _0024bgDiNE;

	[Token(Token = "0x40001ED")]
	[FieldOffset(Offset = "0x23C")]
	private float _0024XSQqAv;

	[Token(Token = "0x40001EE")]
	[FieldOffset(Offset = "0x240")]
	private float _0024tqkpUm;

	[Token(Token = "0x40001EF")]
	[FieldOffset(Offset = "0x244")]
	private float _0024vhRvkd;

	[Token(Token = "0x40001F0")]
	[FieldOffset(Offset = "0x248")]
	private float _0024uvoSCb;

	[Token(Token = "0x40001F1")]
	[FieldOffset(Offset = "0x24C")]
	private float _0024YSajSS;

	[Token(Token = "0x40001F2")]
	[FieldOffset(Offset = "0x250")]
	private float _0024xHsfmm;

	[Token(Token = "0x40001F3")]
	[FieldOffset(Offset = "0x254")]
	private float _0024dRgsNs;

	[Token(Token = "0x40001F4")]
	[FieldOffset(Offset = "0x258")]
	private float _0024RLjrFC;

	[Token(Token = "0x40001F5")]
	[FieldOffset(Offset = "0x25C")]
	private float _0024lDUBuK;

	[Token(Token = "0x40001F6")]
	[FieldOffset(Offset = "0x260")]
	private bool _0024zjrwHC;

	[Token(Token = "0x40001F7")]
	[FieldOffset(Offset = "0x264")]
	private int _0024FmaycP;

	[Token(Token = "0x40001F8")]
	[FieldOffset(Offset = "0x268")]
	private float _0024llgKtP;

	[Token(Token = "0x40001F9")]
	[FieldOffset(Offset = "0x26C")]
	private float _0024icxJjF;

	[Token(Token = "0x40001FA")]
	[FieldOffset(Offset = "0x270")]
	private float _0024ExLoai;

	[Token(Token = "0x40001FB")]
	[FieldOffset(Offset = "0x278")]
	private string _0024gjkIiC;

	[Token(Token = "0x40001FC")]
	[FieldOffset(Offset = "0x280")]
	private Quaternion _0024dEJdiv;

	[Token(Token = "0x40001FD")]
	[FieldOffset(Offset = "0x290")]
	private readonly List<_0024XCVPTZ> _0024zuaYzR;

	[Token(Token = "0x40001FE")]
	[FieldOffset(Offset = "0x298")]
	private readonly Dictionary<string, float> _0024bBkcZw;

	[Token(Token = "0x40001FF")]
	[FieldOffset(Offset = "0x2A0")]
	private readonly Dictionary<string, Vector3> _0024GmnuhQ;

	[Token(Token = "0x4000200")]
	[FieldOffset(Offset = "0x2A8")]
	private readonly Dictionary<string, float> _0024weNYeu;

	[Token(Token = "0x4000201")]
	[FieldOffset(Offset = "0x2B0")]
	private byte _0024WdpXRj;

	[Token(Token = "0x4000202")]
	[FieldOffset(Offset = "0x2B1")]
	private byte _0024cvSeOf;

	[Token(Token = "0x4000203")]
	[FieldOffset(Offset = "0x2B2")]
	private byte _0024kgmDSW;

	[Token(Token = "0x4000204")]
	[FieldOffset(Offset = "0x2B3")]
	private byte _0024xGDoJR;

	[Token(Token = "0x4000205")]
	[FieldOffset(Offset = "0x2B4")]
	private byte _0024vgPGfD;

	[Token(Token = "0x4000206")]
	[FieldOffset(Offset = "0x2B5")]
	private byte _0024ogyeXt;

	[Token(Token = "0x4000207")]
	[FieldOffset(Offset = "0x2B8")]
	private Vector3 _0024avAggf;

	[Token(Token = "0x4000208")]
	[FieldOffset(Offset = "0x2C4")]
	private bool _0024sBBowS;

	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x2C5")]
	private bool _0024NRvoah;

	[Token(Token = "0x400020A")]
	[FieldOffset(Offset = "0x2C6")]
	private bool _0024FbYIFp;

	[Token(Token = "0x400020B")]
	[FieldOffset(Offset = "0x2C8")]
	private float _0024rBiAzq;

	[Token(Token = "0x400020C")]
	[FieldOffset(Offset = "0x2D0")]
	private readonly byte[] _0024lUeiTJ;

	[Token(Token = "0x400020D")]
	[FieldOffset(Offset = "0x2D8")]
	private Vector3 _0024ueTJMh;

	[Token(Token = "0x400020E")]
	[FieldOffset(Offset = "0x2E4")]
	private Vector3 _0024mevzyS;

	[Token(Token = "0x400020F")]
	[FieldOffset(Offset = "0x2F0")]
	private Vector3 _0024lVJQFZ;

	[Token(Token = "0x4000210")]
	[FieldOffset(Offset = "0x2FC")]
	private Quaternion _0024YOWqWp;

	[Token(Token = "0x4000211")]
	[FieldOffset(Offset = "0x30C")]
	private Quaternion _0024wsiogm;

	[Token(Token = "0x4000212")]
	[FieldOffset(Offset = "0x31C")]
	private Quaternion _0024tjqLUM;

	[Token(Token = "0x4000213")]
	[FieldOffset(Offset = "0x32C")]
	private float _0024ifgMAg;

	[Token(Token = "0x1700001C")]
	public static MimicBot _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x193E80C", Offset = "0x193A80C", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x193E854", Offset = "0x193A854", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x1700001D")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x193E8AC", Offset = "0x193A8AC", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700001E")]
	private bool _0024RNniif
	{
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x193E8BC", Offset = "0x193A8BC", Length = "0xB8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x193E974", Offset = "0x193A974", Length = "0xEF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x193F868", Offset = "0x193B868", Length = "0xA8")]
	private Transform _0024zdLtEj(string _1)
	{
		return null;
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x193F910", Offset = "0x193B910", Length = "0x4B8")]
	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_0024H))]
	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x193FDC8", Offset = "0x193BDC8", Length = "0x6C")]
	private IEnumerator _0024YSuqqs()
	{
		return null;
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x193FE5C", Offset = "0x193BE5C", Length = "0xD8")]
	private bool _0024uujQFg()
	{
		return false;
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x193FF34", Offset = "0x193BF34", Length = "0xA00")]
	private void _0024yLyVXW()
	{
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1940934", Offset = "0x193C934", Length = "0x220")]
	private bool _0024Xsnffb(string _1, out _0024XCVPTZ _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1940B54", Offset = "0x193CB54", Length = "0x60C")]
	private bool _0024ktPeBR()
	{
		return false;
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1942984", Offset = "0x193E984", Length = "0x30")]
	private void _0024CpaSyt(bool _1)
	{
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1942AE0", Offset = "0x193EAE0", Length = "0xC4")]
	private void _0024SboqyB()
	{
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x19429B4", Offset = "0x193E9B4", Length = "0x12C")]
	private void _0024CnoydO()
	{
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1943160", Offset = "0x193F160", Length = "0x4F0")]
	private string _0024ioUPWh()
	{
		return null;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1943650", Offset = "0x193F650", Length = "0xF8")]
	private bool _0024lPrlJC()
	{
		return false;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1943748", Offset = "0x193F748", Length = "0x364")]
	private bool _0024WCUCuK()
	{
		return false;
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1943AAC", Offset = "0x193FAAC", Length = "0x12C")]
	private void Update()
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1944AA0", Offset = "0x1940AA0", Length = "0x2E8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x19448AC", Offset = "0x19408AC", Length = "0x1F4")]
	private Quaternion _0024OYIfeH()
	{
		return default;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1943F24", Offset = "0x193FF24", Length = "0x1E8")]
	private void _0024sziHoG()
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x194410C", Offset = "0x194010C", Length = "0x7A0")]
	private Quaternion _0024YpJxXB()
	{
		return default;
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1941818", Offset = "0x193D818", Length = "0x116C")]
	private void _0024uUODvO(float _1, Quaternion _2)
	{
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x1944F2C", Offset = "0x1940F2C", Length = "0x124")]
	private Vector3 _0024oFommr(int _1, Vector3 _2)
	{
		return default;
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x1944D88", Offset = "0x1940D88", Length = "0x68")]
	private void _0024FMPHtS(int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x19416E4", Offset = "0x193D6E4", Length = "0x134")]
	private Vector3 _0024tojShP(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1945050", Offset = "0x1941050", Length = "0x8")]
	private void _0024lFyytD(Vector3 _1)
	{
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1944DF0", Offset = "0x1940DF0", Length = "0x13C")]
	private void _0024yHERCl(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1945058", Offset = "0x1941058", Length = "0x9C")]
	private void _0024SUcMTm()
	{
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x19450F4", Offset = "0x19410F4", Length = "0x9C")]
	private void _0024CiqyPf()
	{
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x1945190", Offset = "0x1941190", Length = "0x2DC")]
	private Quaternion _0024nEdceE(Vector3 _1)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_0024h))]
	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x194546C", Offset = "0x194146C", Length = "0x88")]
	private IEnumerator _0024iyNxQo(string _1)
	{
		return null;
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x194551C", Offset = "0x194151C", Length = "0x16C")]
	private void _0024gdjjzY()
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x1941160", Offset = "0x193D160", Length = "0x584")]
	private void _0024NEPPsh(float _1)
	{
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1942CA8", Offset = "0x193ECA8", Length = "0x4B8")]
	private void _0024pauImA(bool _1)
	{
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1945800", Offset = "0x1941800", Length = "0x498")]
	public void _0024lYtFlL(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1943BD8", Offset = "0x193FBD8", Length = "0x34C")]
	private void _0024odvgcx()
	{
	}

	[IteratorStateMachine(typeof(_0024G))]
	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1945C98", Offset = "0x1941C98", Length = "0x6C")]
	private IEnumerator _0024jjHKCa()
	{
		return null;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1945EC0", Offset = "0x1941EC0", Length = "0x1E0")]
	private void _0024sWkvlz(float _1)
	{
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1942BA4", Offset = "0x193EBA4", Length = "0x104")]
	private void _0024tQSdSv()
	{
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1945688", Offset = "0x1941688", Length = "0xC4")]
	private void _0024uXIFMp(ref int _1, float _2)
	{
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x194574C", Offset = "0x194174C", Length = "0x4C")]
	private void _0024VhTJQx(ref int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1945798", Offset = "0x1941798", Length = "0x68")]
	private void _0024jpRXfD(ref int _1, Quaternion _2)
	{
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1945D04", Offset = "0x1941D04", Length = "0x80")]
	private static float _0024dOzMMq(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1945D84", Offset = "0x1941D84", Length = "0x54")]
	private static Vector3 _0024TDyUZl(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1945DD8", Offset = "0x1941DD8", Length = "0xC0")]
	private static Quaternion _0024KKtiVw(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x19460A0", Offset = "0x19420A0", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1946120", Offset = "0x1942120", Length = "0x184")]
	private void _0024cfSIsi()
	{
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x19462A4", Offset = "0x19422A4", Length = "0xD4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1946378", Offset = "0x1942378", Length = "0xDC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1946454", Offset = "0x1942454", Length = "0x2B8")]
	public MimicBot()
	{
	}
}
