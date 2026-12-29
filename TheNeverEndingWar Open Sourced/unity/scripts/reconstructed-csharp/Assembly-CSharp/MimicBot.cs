using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
			// not recovered: Unmanaged memory load: [3CD5050]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (MimicBot)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x193E854", Offset = "0x193A854", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5050]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001D")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x193E8AC", Offset = "0x193A8AC", Length = "0x10")]
		get
		{
			bool flag = _0024laaQvz == Stage.Hidden;
			return !flag;
		}
	}

	[Token(Token = "0x1700001E")]
	private bool _0024RNniif
	{
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x193E8BC", Offset = "0x193A8BC", Length = "0xB8")]
		get
		{
			if ((bool)_0024IXECqm)
			{
				PlayerNetwork playerNetwork = _0024IXECqm;
				if ((object)_0024IXECqm != null)
				{
					if (!playerNetwork.rooms)
					{
						goto IL_0136;
					}
					PlayerNetwork playerNetwork2 = _0024IXECqm;
					if ((object)_0024IXECqm != null && (object)playerNetwork2.rooms != null)
					{
						if (!playerNetwork2.rooms._0024WGppCI)
						{
							goto IL_0136;
						}
						if ((object)_0024IXECqm != null)
						{
							return _0024IXECqm._0024yOjqiO;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_0136;
			IL_0136:
			return true;
		}
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x193E974", Offset = "0x193A974", Length = "0xEF4")]
	private unsafe void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		UnityEngine.Object obj = (UnityEngine.Object)0;
		// not recovered: Unmanaged memory load: [3CD5050]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v86 @ X9_v1+98]
		GorillaBodyRig gorillaBodyRig = (GorillaBodyRig)0;
		gorillaBodyRig = (GorillaBodyRig)(object)this;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [3CD5090]
		Behaviour behaviour = (Behaviour)0;
		// not recovered: Method not found @1833880
		System.__Canon _Canon = (System.__Canon)(object)behaviour;
		// not recovered: Method not found @1F3AAEC
		UnityEngine.Object obj5 = default;
		bool flag = (object)obj5 == null;
		IEnumerator enumerator = null;
		if (flag)
		{
			goto IL_2c11;
		}
		// not recovered: Unmanaged memory load: [v106 @ X0_v8 (UnityEngine.Object)+18]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X0_v8 (UnityEngine.Object)+18]
		bool flag2 = (nint)0 < (nint)1;
		if (flag2)
		{
			goto IL_01a2;
		}
		Transform transform = null;
		bool flag3 = flag2;
		Transform transform2;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<Transform, UIntPtr>(ref transform) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj7 = !flag4;
			object obj8 = (object)transform - obj6;
			bool flag5 = obj8 == null;
			if (obj7 != null)
			{
				break;
			}
			object obj9 = (object)obj5 + (object)transform;
			// not recovered: Unmanaged memory load: [v664 @ X8_v25+20]
			behaviour = (Behaviour)0;
			// not recovered: Unmanaged memory load: [v664 @ X8_v25+20]
			bool flag6 = (nint)0 == 0;
			enumerator = null;
			transform2 = transform;
			obj = obj5;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v664 @ X8_v25+20]
				if (((Behaviour)0).isActiveAndEnabled)
				{
					// not recovered: Unmanaged memory load: [v281 @ X21_v6 (UnityEngine.Behaviour)+180]
					bool flag7 = (nint)0 == 0;
					object obj10 = !flag7;
					if (obj10 != null)
					{
						goto IL_020a;
					}
				}
				// not recovered: Unmanaged memory load: [v106 @ X0_v8 (UnityEngine.Object)+18]
				obj6 = 0;
				transform2 = (Transform)(transform + 1);
				Transform transform3 = transform2;
				// not recovered: Unmanaged memory load: [v106 @ X0_v8 (UnityEngine.Object)+18]
				flag2 = (nint)transform3 < 0;
				transform = transform2;
				flag3 = flag2;
				_Canon = null;
				if (flag2)
				{
					continue;
				}
				goto IL_01a2;
			}
			goto IL_2c11;
		}
		goto IL_2d41;
		IL_01df:
		bool flag8 = (object)this == null;
		enumerator = null;
		if (!flag8)
		{
			enabled = false;
			return;
		}
		goto IL_2c11;
		IL_2ed5:
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj11 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		GorillaBodyRig gorillaBodyRig2 = _0024TBfJHR;
		bool flag9 = (object)_0024TBfJHR == null;
		enumerator = null;
		_Canon = (System.__Canon)3;
		float num4;
		OutOfMemoryException ex = default;
		object obj23 = default;
		float num8 = default;
		float num6 = default;
		if (!flag9)
		{
			bool flag10 = (object)gorillaBodyRig2.leftUpper == null;
			enumerator = null;
			System.__Canon _Canon2 = default;
			behaviour = (Behaviour)(object)_Canon2;
			_Canon = (System.__Canon)3;
			if (!flag10)
			{
				Transform parent = gorillaBodyRig2.leftUpper.parent;
				bool flag11 = _Canon2 == null;
				enumerator = null;
				behaviour = (Behaviour)(object)_Canon2;
				_Canon = null;
				if (!flag11)
				{
					bool flag12 = (object)parent == null;
					System.__Canon _Canon3 = null;
					if (!flag12)
					{
						nint num = (nint)_Canon2;
						// not recovered: Unmanaged memory load: [v1089 @ X8_v149 (Il2CppClass<System.__Canon>)+40]
						_Canon3 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag13 = ex == null;
						// not recovered: Unmanaged memory load: [v1089 @ X8_v149 (Il2CppClass<System.__Canon>)+40]
						_Canon = (System.__Canon)0;
						if (flag13)
						{
							goto IL_2d6c;
						}
					}
					// not recovered: Unmanaged memory load: [v576 @ X0_v106 (System.__Canon)+18]
					bool flag14 = (nint)0 == 0;
					_Canon = _Canon3;
					if (flag14)
					{
						goto IL_2d41;
					}
					object obj12 = _Canon2 + 32;
					obj12 = parent;
					// not recovered: Method not found @1833880
					GorillaBodyRig gorillaBodyRig3 = _0024TBfJHR;
					bool flag15 = (object)_0024TBfJHR == null;
					enumerator = null;
					behaviour = (Behaviour)(object)_Canon2;
					transform2 = parent;
					_Canon = (System.__Canon)(object)parent;
					if (!flag15)
					{
						bool flag16 = (object)gorillaBodyRig3.rightUpper == null;
						enumerator = null;
						behaviour = (Behaviour)(object)_Canon2;
						transform2 = parent;
						_Canon = (System.__Canon)(object)parent;
						if (!flag16)
						{
							Transform parent2 = gorillaBodyRig3.rightUpper.parent;
							bool flag17 = (object)parent2 == null;
							System.__Canon _Canon4 = null;
							if (!flag17)
							{
								nint num2 = (nint)_Canon2;
								// not recovered: Unmanaged memory load: [v1090 @ X8_v148 (Il2CppClass<System.__Canon>)+40]
								_Canon4 = (System.__Canon)0;
								// not recovered: Method not found @1833984
								bool flag18 = ex == null;
								// not recovered: Unmanaged memory load: [v1090 @ X8_v148 (Il2CppClass<System.__Canon>)+40]
								_Canon = (System.__Canon)0;
								if (flag18)
								{
									goto IL_2d6c;
								}
							}
							// not recovered: Unmanaged memory load: [v576 @ X0_v106 (System.__Canon)+18]
							object obj13 = 0 & 0xFFFFFFFEL;
							bool flag5 = obj13 == null;
							_Canon = _Canon4;
							if (flag5)
							{
								goto IL_2d41;
							}
							object obj14 = _Canon2 + 40;
							obj14 = parent2;
							// not recovered: Method not found @1833880
							GorillaBodyRig gorillaBodyRig4 = _0024TBfJHR;
							bool flag19 = (object)_0024TBfJHR == null;
							enumerator = null;
							behaviour = (Behaviour)(object)_Canon2;
							transform2 = parent2;
							object obj7 = 0;
							_Canon = (System.__Canon)(object)parent2;
							if (!flag19)
							{
								transform2 = gorillaBodyRig4.headBone;
								bool flag20 = (object)gorillaBodyRig4.headBone == null;
								System.__Canon _Canon5 = (System.__Canon)(object)parent2;
								if (!flag20)
								{
									nint num3 = (nint)_Canon2;
									// not recovered: Unmanaged memory load: [v1091 @ X8_v147 (Il2CppClass<System.__Canon>)+40]
									_Canon5 = (System.__Canon)0;
									// not recovered: Method not found @1833984
									bool flag21 = ex == null;
									// not recovered: Unmanaged memory load: [v1091 @ X8_v147 (Il2CppClass<System.__Canon>)+40]
									_Canon = (System.__Canon)0;
									if (flag21)
									{
										goto IL_2d6c;
									}
								}
								// not recovered: Unmanaged memory load: [v576 @ X0_v106 (System.__Canon)+18]
								bool flag22 = (nint)0 < (nint)2;
								obj7 = !flag22;
								// not recovered: Unmanaged memory load: [v576 @ X0_v106 (System.__Canon)+18]
								object obj8 = -2;
								flag5 = obj8 == null;
								object obj15 = ~obj7;
								flag3 = (byte)((obj15 | flag5) ? 1 : 0) != 0;
								_Canon = _Canon5;
								if (flag3)
								{
									goto IL_2d41;
								}
								object obj16 = _Canon2 + 48;
								obj16 = transform2;
								// not recovered: Method not found @1833880
								object obj17 = this + 408;
								_0024HdZCyu = (Transform[])(object)_Canon2;
								// not recovered: Method not found @1833880
								Transform[] array = _0024HdZCyu;
								bool flag23 = _0024HdZCyu == null;
								enumerator = null;
								behaviour = (Behaviour)(object)_Canon2;
								_Canon = _Canon2;
								if (!flag23)
								{
									// not recovered: Unmanaged memory load: [3CD4930]
									gorillaBodyRig = (GorillaBodyRig)0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									System.__Canon _Canon6 = default;
									_0024pBMqOa = (Vector3[])(object)_Canon6;
									object obj18 = this + 416;
									// not recovered: Method not found @1833880
									Transform[] array2 = _0024HdZCyu;
									bool flag24 = _0024HdZCyu == null;
									enumerator = null;
									behaviour = (Behaviour)(object)_Canon2;
									_Canon = _Canon6;
									if (!flag24)
									{
										behaviour = null;
										transform2 = null;
										_Canon = _Canon6;
										while (true)
										{
											gorillaBodyRig = (GorillaBodyRig)array2.Length;
											bool flag25 = (nint)behaviour < array2.Length;
											obj7 = !flag25;
											obj8 = behaviour - array2.Length;
											flag5 = obj8 == null;
											if ((nint)behaviour >= array2.Length)
											{
												break;
											}
											bool flag26 = (nint)behaviour < array2.Length;
											obj7 = !flag26;
											obj8 = behaviour - array2.Length;
											flag5 = obj8 == null;
											if (obj7 == null)
											{
												object obj19 = (object)array2 + (object)behaviour;
												// not recovered: Unmanaged memory load: [v686 @ X8_v143+20]
												bool flag27 = (nint)0 == 0;
												enumerator = null;
												if (!flag27)
												{
													Vector3[] array3 = _0024pBMqOa;
													// not recovered: Unmanaged memory load: [v686 @ X8_v143+20]
													Vector3 localPosition = ((Transform)0).localPosition;
													bool flag28 = _0024pBMqOa == null;
													enumerator = null;
													_Canon = null;
													if (!flag28)
													{
														behaviour = (Behaviour)(behaviour + 1);
														gorillaBodyRig = (GorillaBodyRig)(behaviour - 1);
														bool flag29 = (nint)gorillaBodyRig < array3.Length;
														obj7 = !flag29;
														obj8 = gorillaBodyRig - array3.Length;
														flag5 = obj8 == null;
														_Canon = null;
														if (obj7 != null)
														{
															goto IL_2d41;
														}
														object obj20 = (object)_0024pBMqOa + (object)transform2;
														transform2 = (Transform)(transform2 + 12);
														array2 = _0024HdZCyu;
														bool flag30 = _0024HdZCyu == null;
														object obj21 = !flag30;
														_Canon = null;
														if (obj21 != null)
														{
															continue;
														}
														enumerator = null;
														_Canon = null;
													}
												}
												goto IL_2c11;
											}
											goto IL_2d41;
										}
										if (!obj)
										{
											// not recovered: Unmanaged memory load: [A1DF3C]
											num4 = 0f;
											goto IL_2f94;
										}
										bool flag31 = (object)obj == null;
										enumerator = null;
										_Canon = null;
										if (!flag31)
										{
											Vector3 position = ((Transform)obj).position;
											GorillaBodyRig gorillaBodyRig5 = _0024TBfJHR;
											bool flag32 = (object)_0024TBfJHR == null;
											enumerator = null;
											_Canon = null;
											if (!flag32)
											{
												bool flag33 = (object)gorillaBodyRig5.headBone == null;
												enumerator = null;
												_Canon = null;
												if (!flag33)
												{
													Vector3 position2 = gorillaBodyRig5.headBone.position;
													float num5 = num6 - num6;
													float num7 = num8 - num8;
													object obj22 = obj23 - obj23;
													float num9 = num5 * num5;
													float num10 = num7 * num7;
													float num11 = num9 + num10;
													object obj24 = obj22 * obj22;
													num4 = (float)obj24 + num11;
													// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
													goto IL_2f94;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_2c11;
		IL_2157:
		NullReferenceException ex2 = new NullReferenceException();
		object obj25 = (object)(&enumerator);
		num6 = num4;
		object obj27;
		object obj26 = obj27;
		ArgumentNullException ex3 = (ArgumentNullException)(object)ex2;
		goto IL_3173;
		IL_240d:
		NullReferenceException ex4 = new NullReferenceException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		obj26 = 0;
		ex3 = (ArgumentNullException)(object)ex4;
		goto IL_3173;
		IL_30c1:
		obj25 = (object)(&enumerator);
		num6 = num4;
		goto IL_2d5e;
		IL_2d41:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		// not recovered: Method not found @186C100
		goto IL_2d5e;
		IL_020a:
		// not recovered: Unmanaged memory load: [v664 @ X8_v25+20]
		if (!(UnityEngine.Object)0)
		{
			goto IL_01df;
		}
		// not recovered: Unmanaged memory load: [v664 @ X8_v25+20]
		GameObject gameObject = ((Component)0).gameObject;
		// not recovered: Unmanaged memory load: [3CD5098]
		object obj28 = 0;
		_Canon = (System.__Canon)obj28;
		// not recovered: Method not found @1F3ACEC
		UnityEngine.Object obj29 = default;
		bool flag34 = (object)obj29 == null;
		enumerator = null;
		transform2 = transform;
		obj = obj5;
		Behaviour behaviour2 = default;
		if (!flag34)
		{
			// not recovered: Unmanaged memory load: [3CD50C8]
			object obj30 = 0;
			obj29.name = (string)obj30;
			((GameObject)obj29).SetActive(false);
			// not recovered: Unmanaged memory load: [3CD5068]
			object obj31 = 0;
			obj26 = obj31;
			// not recovered: Method not found @1E8B618
			bool flag35 = (object)behaviour2 == null;
			enumerator = null;
			transform2 = transform;
			_Canon = (System.__Canon)1;
			obj = obj29;
			if (!flag35)
			{
				// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
				object obj32 = 0;
				// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
				bool flag36 = (nint)0 < (nint)1;
				object obj7 = !flag36;
				// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
				object obj8 = -1;
				bool flag5 = obj8 == null;
				// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
				flag3 = (nint)0 < (nint)1;
				if (flag3)
				{
					goto IL_0551;
				}
				obj11 = behaviour2 + 32;
				object obj33 = obj31;
				transform2 = null;
				bool flag37 = flag3;
				_Canon = (System.__Canon)1;
				while (true)
				{
					bool flag38 = System.Runtime.CompilerServices.Unsafe.As<Transform, UIntPtr>(ref transform2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
					obj7 = !flag38;
					obj8 = (object)transform2 - obj32;
					flag5 = obj8 == null;
					obj26 = obj33;
					if (obj7 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v255 @ X23_v11+v301 @ X22_v3 (UnityEngine.Transform)*8]
					bool flag39 = (nint)0 == 0;
					enumerator = null;
					obj26 = obj33;
					behaviour = behaviour2;
					flag3 = flag37;
					obj = obj29;
					if (!flag39)
					{
						// not recovered: Unmanaged memory load: [v255 @ X23_v11+v301 @ X22_v3 (UnityEngine.Transform)*8]
						GameObject gameObject2 = ((Component)0).gameObject;
						bool flag40 = (object)gameObject2 == null;
						enumerator = null;
						obj26 = obj33;
						behaviour = behaviour2;
						flag3 = flag37;
						_Canon = null;
						obj = obj29;
						if (!flag40)
						{
							gameObject2.layer = 0;
							// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
							obj32 = 0;
							transform = (Transform)(transform2 + 1);
							Transform transform4 = transform;
							// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
							bool flag41 = (nint)transform4 < 0;
							obj7 = !flag41;
							Transform transform5 = transform;
							// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
							obj8 = transform5 - 0;
							flag5 = obj8 == null;
							Transform transform6 = transform;
							// not recovered: Unmanaged memory load: [v555 @ X0_v48 (UnityEngine.Behaviour)+18]
							flag3 = (nint)transform6 < 0;
							obj26 = 0;
							obj33 = 0;
							transform2 = transform;
							flag37 = flag3;
							_Canon = null;
							if (flag3)
							{
								continue;
							}
							goto IL_0551;
						}
					}
					goto IL_2c11;
				}
				goto IL_2d41;
			}
		}
		goto IL_2c11;
		IL_2d5e:
		ex = new OutOfMemoryException();
		goto IL_2d6c;
		IL_3173:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_2c27:
		GorillaBodyRig gorillaBodyRig6 = _0024TBfJHR;
		bool flag42 = (object)_0024TBfJHR == null;
		Vector3 vector;
		num6 = (float)vector;
		if (!flag42)
		{
			bool flag43 = gorillaBodyRig6.jaw;
			bool flag44 = !flag43;
			_Canon = null;
			if (flag44)
			{
				goto IL_326e;
			}
			GorillaBodyRig gorillaBodyRig7 = _0024TBfJHR;
			bool flag45 = (object)_0024TBfJHR == null;
			num6 = (float)vector;
			_Canon = null;
			if (!flag45)
			{
				bool flag46 = (object)gorillaBodyRig7.jaw == null;
				num6 = (float)vector;
				_Canon = null;
				if (!flag46)
				{
					Vector3 localScale = gorillaBodyRig7.jaw.localScale;
					_0024OpCBuu = vector;
					_Canon = null;
					goto IL_326e;
				}
			}
		}
		goto IL_2c11;
		IL_326e:
		GorillaBodyRig gorillaBodyRig8 = _0024TBfJHR;
		bool flag47 = (object)_0024TBfJHR == null;
		num6 = (float)vector;
		if (!flag47)
		{
			_0024dAYoTi = gorillaBodyRig8.jawOpenAngle;
			_0024pBjitE = armStretch;
			return;
		}
		goto IL_2c11;
		IL_2d6c:
		// not recovered: Method not found @1833D8C
		ex3 = new ArgumentNullException();
		string text = null;
		goto IL_3173;
		IL_243c:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		obj26 = 0;
		ex3 = (ArgumentNullException)(object)ex6;
		goto IL_3173;
		IL_2396:
		NullReferenceException ex7 = new NullReferenceException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		ex3 = (ArgumentNullException)(object)ex7;
		goto IL_3173;
		IL_23e2:
		NullReferenceException ex8 = new NullReferenceException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		text = null;
		ex3 = (ArgumentNullException)(object)ex8;
		goto IL_3173;
		IL_0551:
		// not recovered: Unmanaged memory load: [3CD5060]
		object obj34 = 0;
		// not recovered: Method not found @1E8AD04
		System.__Canon _Canon7 = default;
		_0024TBfJHR = (GorillaBodyRig)(object)_Canon7;
		object obj35 = this + 280;
		// not recovered: Method not found @1833880
		GorillaBodyRig gorillaBodyRig9 = _0024TBfJHR;
		bool flag48 = (object)_0024TBfJHR == null;
		enumerator = null;
		behaviour = behaviour2;
		transform2 = transform;
		_Canon = _Canon7;
		obj = obj29;
		if (!flag48)
		{
			gorillaBodyRig9.useMicrophone = false;
			GorillaBodyRig gorillaBodyRig10 = _0024TBfJHR;
			bool flag49 = (object)_0024TBfJHR == null;
			enumerator = null;
			behaviour = behaviour2;
			transform2 = transform;
			_Canon = _Canon7;
			obj = obj29;
			if (!flag49)
			{
				gorillaBodyRig10.readControllers = false;
				GorillaBodyRig gorillaBodyRig11 = _0024TBfJHR;
				bool flag50 = (object)_0024TBfJHR == null;
				enumerator = null;
				behaviour = behaviour2;
				transform2 = transform;
				_Canon = _Canon7;
				obj = obj29;
				if (!flag50)
				{
					num6 = restArmStretch;
					gorillaBodyRig11.armBoneStretch = restArmStretch;
					bool flag51 = (object)_0024TBfJHR == null;
					enumerator = null;
					behaviour = behaviour2;
					transform2 = transform;
					_Canon = _Canon7;
					obj = obj29;
					if (!flag51)
					{
						_0024TBfJHR._0024VNDTfR();
						// not recovered: Unmanaged memory load: [3CD50B8]
						object _ = 0;
						Transform transform7 = _0024zdLtEj((string)_);
						_0024MwWfoP = transform7;
						object obj36 = this + 288;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD50A8]
						object _2 = 0;
						Transform transform8 = _0024zdLtEj((string)_2);
						_0024ZrpFxo = transform8;
						object obj37 = this + 296;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD50A0]
						object _3 = 0;
						Transform transform9 = _0024zdLtEj((string)_3);
						_0024EQedPe = transform9;
						object obj38 = this + 304;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD50B0]
						object _4 = 0;
						Transform transform10 = _0024zdLtEj((string)_4);
						_0024rJxfMx = transform10;
						object obj39 = this + 312;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD50C0]
						object _5 = 0;
						Transform transform11 = (_0024InyAsa = _0024zdLtEj((string)_5));
						object obj40 = this + 320;
						// not recovered: Method not found @1833880
						bool flag52 = (object)_0024TBfJHR == null;
						enumerator = null;
						behaviour = behaviour2;
						transform2 = transform;
						_Canon = (System.__Canon)(object)transform11;
						obj = obj29;
						if (!flag52)
						{
							_Canon = (System.__Canon)(object)_0024MwWfoP;
							object obj41 = _0024TBfJHR + 32;
							obj41 = _0024MwWfoP;
							// not recovered: Method not found @1833880
							bool flag53 = (object)_0024TBfJHR == null;
							enumerator = null;
							behaviour = behaviour2;
							transform2 = transform;
							obj = obj29;
							if (!flag53)
							{
								_Canon = (System.__Canon)(object)_0024ZrpFxo;
								object obj42 = _0024TBfJHR + 40;
								obj42 = _0024ZrpFxo;
								// not recovered: Method not found @1833880
								bool flag54 = (object)_0024TBfJHR == null;
								enumerator = null;
								behaviour = behaviour2;
								transform2 = transform;
								obj = obj29;
								if (!flag54)
								{
									_Canon = (System.__Canon)(object)_0024EQedPe;
									object obj43 = _0024TBfJHR + 48;
									obj43 = _0024EQedPe;
									// not recovered: Method not found @1833880
									bool flag55 = (object)_0024TBfJHR == null;
									enumerator = null;
									behaviour = behaviour2;
									transform2 = transform;
									obj = obj29;
									if (!flag55)
									{
										_Canon = (System.__Canon)(object)_0024rJxfMx;
										object obj44 = _0024TBfJHR + 56;
										obj44 = _0024rJxfMx;
										// not recovered: Method not found @1833880
										bool flag56 = (object)_0024TBfJHR == null;
										enumerator = null;
										behaviour = behaviour2;
										transform2 = transform;
										obj = obj29;
										if (!flag56)
										{
											object obj45 = _0024TBfJHR + 64;
											obj45 = _0024InyAsa;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD5058]
											object obj46 = 0;
											obj26 = obj46;
											// not recovered: Method not found @1E8AFE8
											UnityEngine.Object obj47 = default;
											Transform[] bones = default;
											if ((bool)obj47)
											{
												bool flag57 = (object)obj47 == null;
												enumerator = null;
												behaviour = behaviour2;
												transform2 = transform;
												_Canon = null;
												obj = obj47;
												if (flag57)
												{
													goto IL_2c11;
												}
												bones = ((SkinnedMeshRenderer)obj47).bones;
											}
											else
											{
												// not recovered: Unmanaged memory load: [3CD4D18]
												object obj48 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
											}
											_0024wvjFdN = bones;
											object obj49 = this + 384;
											// not recovered: Method not found @1833880
											Transform[] array4 = _0024wvjFdN;
											bool flag58 = _0024wvjFdN == null;
											enumerator = null;
											behaviour = behaviour2;
											transform2 = transform;
											_Canon = (System.__Canon)(object)bones;
											obj = obj47;
											if (!flag58)
											{
												// not recovered: Unmanaged memory load: [3CD4D30]
												gorillaBodyRig = (GorillaBodyRig)0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												System.__Canon _Canon8 = default;
												_0024DQxnFh = (Quaternion[])(object)_Canon8;
												object obj50 = this + 392;
												// not recovered: Method not found @1833880
												Transform[] array5 = _0024wvjFdN;
												bool flag59 = _0024wvjFdN == null;
												enumerator = null;
												behaviour = behaviour2;
												transform2 = transform;
												_Canon = _Canon8;
												obj = obj47;
												if (!flag59)
												{
													// not recovered: Unmanaged memory load: [3CD4D50]
													behaviour = (Behaviour)0;
													transform2 = (Transform)4;
													_Canon = _Canon8;
													obj = null;
													while (true)
													{
														gorillaBodyRig = (GorillaBodyRig)array5.Length;
														obj11 = transform2 - 4;
														bool flag60 = (nint)obj11 < array5.Length;
														object obj7 = !flag60;
														object obj8 = obj11 - array5.Length;
														bool flag5 = obj8 == null;
														if ((nint)obj11 >= array5.Length)
														{
															break;
														}
														bool flag61 = (nint)obj11 < array5.Length;
														obj7 = !flag61;
														obj8 = obj11 - array5.Length;
														flag5 = obj8 == null;
														if (obj7 != null)
														{
															goto IL_2d41;
														}
														Quaternion[] array6 = _0024DQxnFh;
														// not recovered: Unmanaged memory load: [v858 @ X8_v57 (UnityEngine.Transform[])+v301 @ X22_v3 (UnityEngine.Transform)*8]
														if ((bool)(UnityEngine.Object)0)
														{
															Transform[] array7 = _0024wvjFdN;
															bool flag62 = _0024wvjFdN == null;
															enumerator = null;
															_Canon = null;
															if (!flag62)
															{
																gorillaBodyRig = (GorillaBodyRig)array7.Length;
																bool flag63 = (nint)obj11 < array7.Length;
																obj7 = !flag63;
																obj8 = obj11 - array7.Length;
																flag5 = obj8 == null;
																_Canon = null;
																if (obj7 != null)
																{
																	goto IL_2d41;
																}
																// not recovered: Unmanaged memory load: [v677 @ X8_v157 (UnityEngine.Transform[])+v301 @ X22_v3 (UnityEngine.Transform)*8]
																bool flag64 = (nint)0 == 0;
																enumerator = null;
																_Canon = null;
																if (!flag64)
																{
																	// not recovered: Unmanaged memory load: [v677 @ X8_v157 (UnityEngine.Transform[])+v301 @ X22_v3 (UnityEngine.Transform)*8]
																	Quaternion localRotation = ((Transform)0).localRotation;
																	_Canon = null;
																	goto IL_2e3c;
																}
															}
															goto IL_2c11;
														}
														nint num12 = (nint)behaviour;
														// not recovered: Unmanaged memory load: [v1550 @ X8_v155 (Il2CppClass<UnityEngine.Behaviour>)+98]
														object obj51 = 0;
														num6 = (float)obj51;
														// not recovered: Unmanaged memory load: [v1551 @ X8_v156+4]
														num8 = 0f;
														// not recovered: Unmanaged memory load: [v1551 @ X8_v156+8]
														obj23 = 0;
														_Canon = null;
														goto IL_2e3c;
														IL_2e3c:
														bool flag65 = array6 == null;
														enumerator = null;
														if (!flag65)
														{
															bool flag66 = (nint)obj11 < array6.Length;
															obj7 = !flag66;
															obj8 = obj11 - array6.Length;
															flag5 = obj8 == null;
															if (obj7 != null)
															{
																goto IL_2d41;
															}
															object obj52 = (object)array6 + (object)obj;
															transform2 = (Transform)(transform2 + 1);
															obj = (UnityEngine.Object)(obj + 16);
															// not recovered: Unmanaged memory load: [v1551 @ X8_v156+C]
															int num27 = 0;
															array5 = _0024wvjFdN;
															bool flag67 = _0024wvjFdN == null;
															object obj53 = !flag67;
															if (obj53 != null)
															{
																continue;
															}
															enumerator = null;
														}
														goto IL_2c11;
													}
													GorillaBodyRig gorillaBodyRig12 = _0024TBfJHR;
													bool flag68 = (object)_0024TBfJHR == null;
													enumerator = null;
													if (!flag68)
													{
														bool flag69 = (object)gorillaBodyRig12.leftUpper == null;
														enumerator = null;
														if (!flag69)
														{
															Transform parent3 = gorillaBodyRig12.leftUpper.parent;
															bool flag70 = parent3;
															bool flag71 = !flag70;
															obj = null;
															if (flag71)
															{
																goto IL_2ed5;
															}
															GorillaBodyRig gorillaBodyRig13 = _0024TBfJHR;
															bool flag72 = (object)_0024TBfJHR == null;
															enumerator = null;
															_Canon = null;
															obj = null;
															if (!flag72)
															{
																bool flag73 = (object)gorillaBodyRig13.leftUpper == null;
																enumerator = null;
																_Canon = null;
																obj = null;
																if (!flag73)
																{
																	Transform parent4 = gorillaBodyRig13.leftUpper.parent;
																	bool flag74 = (object)parent4 == null;
																	enumerator = null;
																	_Canon = null;
																	obj = null;
																	if (!flag74)
																	{
																		Transform parent5 = parent4.parent;
																		obj = parent5;
																		goto IL_2ed5;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_2c11;
		IL_23bc:
		NullReferenceException ex9 = new NullReferenceException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		ex3 = (ArgumentNullException)(object)ex9;
		goto IL_3173;
		IL_2370:
		InvalidCastException ex10 = new InvalidCastException();
		obj25 = (object)(&enumerator);
		num6 = num4;
		ex3 = (ArgumentNullException)(object)ex10;
		goto IL_3173;
		IL_30fb:
		// not recovered: Unmanaged memory load: [v2054 @ X0_v179+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v2054 @ X0_v179] (should have been resolved before IL gen)
		IEnumerator enumerator3 = default;
		IEnumerator enumerator2 = enumerator3;
		goto IL_30c1;
		IL_2229:
		// not recovered: Method not found @186D9C8
		obj26 = 0;
		goto IL_30fb;
		IL_2f94:
		// not recovered: Unmanaged memory load: [A1DB10]
		obj23 = 0;
		// not recovered: Unmanaged memory load: [3CD5088]
		object obj54 = 0;
		_0024QIYDhP = num4;
		float num13 = eyeHeight;
		// not recovered: Unmanaged memory load: [A1DB10]
		num8 = num13 + 0f;
		_0024KLHpAo = num8;
		List<System.__Canon> list = new List<System.__Canon>();
		// not recovered: Unknown call target operand: "SzArrayNew"
		GorillaBodyRig gorillaBodyRig14 = _0024TBfJHR;
		bool flag75 = (object)_0024TBfJHR == null;
		enumerator = null;
		num6 = num4;
		_Canon = (System.__Canon)2;
		obj = (UnityEngine.Object)(object)list;
		if (!flag75)
		{
			Behaviour behaviour3 = default;
			bool flag76 = (object)behaviour3 == null;
			enumerator = null;
			num6 = num4;
			behaviour = behaviour3;
			_Canon = (System.__Canon)2;
			obj = (UnityEngine.Object)(object)list;
			if (!flag76)
			{
				bool flag77 = (object)gorillaBodyRig14.leftUpper == null;
				System.__Canon _Canon9 = (System.__Canon)2;
				if (!flag77)
				{
					nint num14 = (nint)behaviour3;
					// not recovered: Unmanaged memory load: [v1092 @ X8_v134 (Il2CppClass<UnityEngine.Behaviour>)+40]
					_Canon9 = (System.__Canon)0;
					// not recovered: Method not found @1833984
					bool flag78 = ex == null;
					num6 = num4;
					// not recovered: Unmanaged memory load: [v1092 @ X8_v134 (Il2CppClass<UnityEngine.Behaviour>)+40]
					_Canon = (System.__Canon)0;
					if (flag78)
					{
						goto IL_2d6c;
					}
				}
				// not recovered: Unmanaged memory load: [v589 @ X0_v136 (UnityEngine.Behaviour)+18]
				bool flag79 = (nint)0 == 0;
				num6 = num4;
				_Canon = _Canon9;
				if (flag79)
				{
					goto IL_2d41;
				}
				object obj55 = behaviour3 + 32;
				obj55 = gorillaBodyRig14.leftUpper;
				// not recovered: Method not found @1833880
				GorillaBodyRig gorillaBodyRig15 = _0024TBfJHR;
				bool flag80 = (object)_0024TBfJHR == null;
				enumerator = null;
				num6 = num4;
				behaviour = behaviour3;
				transform2 = gorillaBodyRig14.leftUpper;
				_Canon = (System.__Canon)(object)gorillaBodyRig14.leftUpper;
				obj = (UnityEngine.Object)(object)list;
				if (!flag80)
				{
					bool flag81 = (object)gorillaBodyRig15.rightUpper == null;
					System.__Canon _Canon10 = (System.__Canon)(object)gorillaBodyRig14.leftUpper;
					if (!flag81)
					{
						nint num15 = (nint)behaviour3;
						// not recovered: Unmanaged memory load: [v1093 @ X8_v133 (Il2CppClass<UnityEngine.Behaviour>)+40]
						_Canon10 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag82 = ex == null;
						num6 = num4;
						// not recovered: Unmanaged memory load: [v1093 @ X8_v133 (Il2CppClass<UnityEngine.Behaviour>)+40]
						_Canon = (System.__Canon)0;
						if (flag82)
						{
							goto IL_2d6c;
						}
					}
					// not recovered: Unmanaged memory load: [v589 @ X0_v136 (UnityEngine.Behaviour)+18]
					object obj56 = 0 & 0xFFFFFFFEL;
					bool flag83 = obj56 == null;
					num6 = num4;
					_Canon = _Canon10;
					if (flag83)
					{
						goto IL_2d41;
					}
					obj11 = behaviour3 + 40;
					obj11 = gorillaBodyRig15.rightUpper;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v255 @ X23_v11-10]
					object obj57 = 0;
					// not recovered: Unmanaged memory load: [v255 @ X23_v11-10]
					bool flag84 = (nint)0 < (nint)1;
					object obj7 = !flag84;
					// not recovered: Unmanaged memory load: [v255 @ X23_v11-10]
					object obj8 = -1;
					bool flag5 = obj8 == null;
					// not recovered: Unmanaged memory load: [v255 @ X23_v11-10]
					flag3 = (nint)0 < (nint)1;
					enumerator = null;
					transform2 = gorillaBodyRig15.rightUpper;
					_Canon = (System.__Canon)(object)gorillaBodyRig15.rightUpper;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CD4D08]
						object obj58 = 0;
						// not recovered: Unmanaged memory load: [3CD4D10]
						object obj59 = 0;
						// not recovered: Unmanaged memory load: [3CD4D20]
						object obj60 = 0;
						// not recovered: Unmanaged memory load: [3CD4D28]
						object obj61 = 0;
						// not recovered: Unmanaged memory load: [3CD5070]
						object obj62 = 0;
						enumerator = null;
						obj11 = 0;
						transform2 = gorillaBodyRig15.rightUpper;
						_Canon = (System.__Canon)(object)gorillaBodyRig15.rightUpper;
						bool flag85 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj57);
						obj7 = !flag85;
						obj8 = obj11 - obj57;
						flag5 = obj8 == null;
						num6 = num4;
						if (obj7 != null)
						{
							goto IL_2d41;
						}
						object obj63 = (object)behaviour3 + obj11;
						// not recovered: Unmanaged memory load: [v692 @ X8_v102+20]
						bool flag86 = (nint)0 == 0;
						num6 = num4;
						behaviour = behaviour3;
						obj = (UnityEngine.Object)(object)list;
						if (!flag86)
						{
							// not recovered: Unmanaged memory load: [v692 @ X8_v102+20]
							IEnumerator enumerator4 = ((Transform)0).GetEnumerator();
							bool flag87 = enumerator4 == null;
							enumerator2 = enumerator4;
							obj27 = obj26;
							text = null;
							if (flag87)
							{
								goto IL_2157;
							}
							UnityEngine.Object obj66 = default;
							object obj79 = default;
							int num18;
							while (true)
							{
								nint num16 = (nint)enumerator2;
								// not recovered: Unmanaged memory load: [v1791 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+126]
								gorillaBodyRig = (GorillaBodyRig)0;
								// not recovered: Unmanaged memory load: [v1791 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+126]
								if ((nint)0 == 0)
								{
									goto IL_1d39;
								}
								// not recovered: Unmanaged memory load: [v1791 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+90]
								int num17 = (int)((nint)0 + (nint)8);
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1831 @ X10_v42 (System.Int32)-8]
									if (0 == (nint)obj59)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v1791 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+126]
									gorillaBodyRig = (GorillaBodyRig)(-1);
									num18 = num17 + 16;
									bool flag88 = (nint)gorillaBodyRig != 1;
									num17 = num18;
									if (flag88)
									{
										continue;
									}
									goto IL_1d39;
								}
								gorillaBodyRig = (GorillaBodyRig)((int*)num17)->m_value;
								object obj64 = num16 + ((int*)num17)->m_value;
								object obj65 = obj64 + 304;
								num18 = num17;
								goto IL_3020;
								IL_308a:
								// not recovered: Unmanaged memory load: [v1978 @ X0_v186+8]
								text = (string)0;
								// not recovered: Indirect call: [v1978 @ X0_v186] (should have been resolved before IL gen)
								if ((object)obj66 != null)
								{
									text = (string)obj60;
									nint num19 = (nint)obj66;
									// not recovered: Unmanaged memory load: [v2013 @ X8_v122 (Il2CppClass<UnityEngine.Object>)+128]
									num18 = 0;
									// not recovered: Unmanaged memory load: [v2013 @ X8_v122 (Il2CppClass<UnityEngine.Object>)+128]
									nint num20 = 0;
									// not recovered: Unmanaged memory load: [v1211 @ X1_v14 (System.String)+128]
									bool flag89 = num20 < 0;
									object obj67 = !flag89;
									object obj68 = ~obj67;
									if (obj68 == null)
									{
										// not recovered: Unmanaged memory load: [v2013 @ X8_v122 (Il2CppClass<UnityEngine.Object>)+A8]
										nint num21 = 0;
										// not recovered: Unmanaged memory load: [v1211 @ X1_v14 (System.String)+128]
										object obj69 = num21 + 0;
										// not recovered: Unmanaged memory load: [v2047 @ X8_v125-8]
										if (0 == (nint)text)
										{
											string text2 = obj66.name;
											if (text2 == null)
											{
												goto IL_23e2;
											}
											text = (string)obj61;
											bool flag90 = text2.EndsWith((string)obj61);
											bool flag91 = !flag90;
											object obj70 = !flag91;
											obj26 = 0;
											if (obj70 != null)
											{
												goto IL_211f;
											}
											if (list != null)
											{
												System.__Canon[] items = list._items;
												object obj71 = obj62;
												int version = list._version + 1;
												list._version = version;
												if (list._items != null)
												{
													num18 = list._size;
													bool flag92 = list._size < items.Length;
													object obj72 = !flag92;
													if (obj72 == null)
													{
														int size = list._size + 1;
														list._size = size;
														bool flag93 = list._size < items.Length;
														object obj73 = !flag93;
														if (obj73 != null)
														{
															goto IL_243c;
														}
														object obj74 = list._items + list._size;
														object obj75 = obj74 + 32;
														obj75 = obj66;
														// not recovered: Method not found @1833880
														obj26 = 0;
														text = (string)(object)obj66;
													}
													else
													{
														// not recovered: Unmanaged memory load: [v2081 @ X9_v50+38]
														object obj76 = 0;
														// not recovered: Unmanaged memory load: [v2096 @ X8_v130+58]
														obj26 = 0;
														list.AddWithResize((System.__Canon)(object)obj66);
														text = (string)(object)obj66;
													}
													goto IL_211f;
												}
											}
											goto IL_240d;
										}
									}
									goto IL_2370;
								}
								goto IL_2396;
								IL_211f:
								bool flag94 = enumerator4 == null;
								object obj77 = !flag94;
								enumerator2 = enumerator4;
								obj27 = obj26;
								if (obj77 != null)
								{
									continue;
								}
								goto IL_2157;
								IL_1e3c:
								// not recovered: Method not found @186D9C8
								obj26 = 1;
								goto IL_308a;
								IL_1d39:
								// not recovered: Method not found @186D9C8
								obj26 = 0;
								goto IL_3020;
								IL_3020:
								// not recovered: Unmanaged memory load: [v1864 @ X0_v172+8]
								text = (string)0;
								// not recovered: Indirect call: [v1864 @ X0_v172] (should have been resolved before IL gen)
								object obj78 = obj79 & 1;
								if (obj78 == null)
								{
									break;
								}
								if (enumerator4 == null)
								{
									goto IL_23bc;
								}
								nint num22 = (nint)enumerator4;
								// not recovered: Unmanaged memory load: [v1885 @ X8_v119 (Il2CppClass<System.Collections.IEnumerator>)+126]
								object obj80 = 0;
								// not recovered: Unmanaged memory load: [v1885 @ X8_v119 (Il2CppClass<System.Collections.IEnumerator>)+126]
								if ((nint)0 == 0)
								{
									goto IL_1e3c;
								}
								// not recovered: Unmanaged memory load: [v1885 @ X8_v119 (Il2CppClass<System.Collections.IEnumerator>)+90]
								object obj81 = (nint)0 + (nint)8;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1926 @ X10_v37-8]
									if (0 == (nint)obj59)
									{
										break;
									}
									obj80--;
									obj81 += 16;
									if ((nint)obj80 != 1)
									{
										continue;
									}
									goto IL_1e3c;
								}
								object obj82 = obj81 + 1;
								object obj83 = num22 + obj82;
								object obj84 = obj83 + 304;
								goto IL_308a;
							}
							object obj85 = (object)(&enumerator);
							_Canon = (System.__Canon)obj58;
							// not recovered: Method not found @1833984
							object obj87 = default;
							object obj86 = (object)(&obj87);
							obj86 = enumerator3;
							if (enumerator3 == null)
							{
								goto IL_30c1;
							}
							nint num23 = (nint)enumerator3;
							// not recovered: Unmanaged memory load: [v1946 @ X8_v115 (Il2CppClass<System.Collections.IEnumerator>)+126]
							gorillaBodyRig = (GorillaBodyRig)0;
							// not recovered: Unmanaged memory load: [v1946 @ X8_v115 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_2229;
							}
							// not recovered: Unmanaged memory load: [v1946 @ X8_v115 (Il2CppClass<System.Collections.IEnumerator>)+90]
							int num24 = (int)((nint)0 + (nint)8);
							while (true)
							{
								// not recovered: Unmanaged memory load: [v2025 @ X10_v25 (System.Int32)-8]
								if (0 == (nint)obj58)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1946 @ X8_v115 (Il2CppClass<System.Collections.IEnumerator>)+126]
								gorillaBodyRig = (GorillaBodyRig)(-1);
								num18 = num24 + 16;
								bool flag95 = (nint)gorillaBodyRig != 1;
								num24 = num18;
								if (flag95)
								{
									continue;
								}
								goto IL_2229;
							}
							gorillaBodyRig = (GorillaBodyRig)((int*)num24)->m_value;
							object obj88 = num23 + ((int*)num24)->m_value;
							object obj89 = obj88 + 304;
							num18 = num24;
							goto IL_30fb;
						}
					}
					else
					{
						gorillaBodyRig = _0024TBfJHR;
						bool flag96 = (object)_0024TBfJHR == null;
						num6 = num4;
						behaviour = behaviour3;
						obj = (UnityEngine.Object)(object)list;
						if (!flag96)
						{
							// not recovered: Unmanaged memory load: [3CD4930]
							transform2 = (Transform)0;
							bool flag97 = list == null;
							num6 = num4;
							behaviour = behaviour3;
							obj = (UnityEngine.Object)(object)list;
							if (!flag97)
							{
								// not recovered: Unmanaged memory load: [3CD5070]
								behaviour = (Behaviour)0;
								System.__Canon[] items2 = list._items;
								_Canon = (System.__Canon)(object)gorillaBodyRig.leftHand;
								nint num25 = (nint)behaviour;
								int num18 = list._version + 1;
								list._version = num18;
								bool flag98 = list._items == null;
								gorillaBodyRig = (GorillaBodyRig)behaviour;
								num6 = num4;
								obj = (UnityEngine.Object)(object)list;
								if (!flag98)
								{
									num18 = list._size;
									bool flag99 = list._size < items2.Length;
									obj7 = !flag99;
									obj8 = list._size - items2.Length;
									flag5 = obj8 == null;
									if (obj7 == null)
									{
										int size2 = list._size + 1;
										list._size = size2;
										bool flag100 = list._size < items2.Length;
										obj7 = !flag100;
										obj8 = list._size - items2.Length;
										flag5 = obj8 == null;
										num6 = num4;
										if (obj7 != null)
										{
											goto IL_2d41;
										}
										object obj90 = list._items + list._size;
										object obj91 = obj90 + 32;
										obj91 = gorillaBodyRig.leftHand;
										// not recovered: Method not found @1833880
									}
									else
									{
										// not recovered: Unmanaged memory load: [v192 @ X9_v21 (Il2CppClass<UnityEngine.Behaviour>)+38]
										object obj92 = 0;
										// not recovered: Unmanaged memory load: [v1753 @ X8_v100+58]
										obj26 = 0;
										list.AddWithResize((System.__Canon)(object)gorillaBodyRig.leftHand);
									}
									gorillaBodyRig = _0024TBfJHR;
									bool flag101 = (object)_0024TBfJHR == null;
									num6 = num4;
									obj = (UnityEngine.Object)(object)list;
									if (!flag101)
									{
										System.__Canon[] items3 = list._items;
										_Canon = (System.__Canon)(object)gorillaBodyRig.rightHand;
										nint num26 = (nint)behaviour;
										num18 = list._version + 1;
										list._version = num18;
										bool flag102 = list._items == null;
										gorillaBodyRig = (GorillaBodyRig)behaviour;
										num6 = num4;
										obj = (UnityEngine.Object)(object)list;
										if (!flag102)
										{
											bool flag103 = list._size < items3.Length;
											obj7 = !flag103;
											obj8 = list._size - items3.Length;
											flag5 = obj8 == null;
											if (obj7 == null)
											{
												int size3 = list._size + 1;
												list._size = size3;
												num26 = items3.Length;
												bool flag104 = list._size < items3.Length;
												obj7 = !flag104;
												obj8 = list._size - items3.Length;
												flag5 = obj8 == null;
												num6 = num4;
												if (obj7 != null)
												{
													goto IL_2d41;
												}
												object obj93 = list._items + list._size;
												object obj94 = obj93 + 32;
												obj94 = gorillaBodyRig.rightHand;
												// not recovered: Method not found @1833880
											}
											else
											{
												// not recovered: Unmanaged memory load: [v195 @ X9_v25 (Il2CppClass<UnityEngine.Behaviour>)+38]
												object obj95 = 0;
												// not recovered: Unmanaged memory load: [v1872 @ X8_v99+58]
												obj26 = 0;
												list.AddWithResize((System.__Canon)(object)gorillaBodyRig.rightHand);
											}
											System.__Canon[] array8 = (System.__Canon[])(object)(_0024EQixyO = (Transform[])(object)list.ToArray());
											object obj96 = this + 424;
											// not recovered: Method not found @1833880
											Transform[] array9 = _0024EQixyO;
											bool flag105 = _0024EQixyO == null;
											gorillaBodyRig = (GorillaBodyRig)num26;
											num6 = num4;
											_Canon = (System.__Canon)(object)array8;
											obj = (UnityEngine.Object)(object)list;
											if (!flag105)
											{
												// not recovered: Unknown call target operand: "SzArrayNew"
												System.__Canon _Canon11 = default;
												_0024lEwBPI = (Vector3[])(object)_Canon11;
												object obj97 = this + 432;
												// not recovered: Method not found @1833880
												Transform[] array10 = _0024EQixyO;
												bool flag106 = _0024EQixyO == null;
												gorillaBodyRig = (GorillaBodyRig)num26;
												num6 = num4;
												_Canon = _Canon11;
												obj = (UnityEngine.Object)(object)list;
												if (!flag106)
												{
													Behaviour behaviour4 = null;
													Transform transform12 = transform2;
													System.__Canon _Canon12 = _Canon11;
													UnityEngine.Object obj98 = null;
													while (true)
													{
														gorillaBodyRig = (GorillaBodyRig)array10.Length;
														bool flag107 = (nint)obj98 < array10.Length;
														obj7 = !flag107;
														obj8 = obj98 - array10.Length;
														flag5 = obj8 == null;
														flag3 = (nint)obj98 >= array10.Length;
														vector = (Vector3)num4;
														behaviour = behaviour4;
														transform2 = transform12;
														_Canon = _Canon12;
														obj = obj98;
														if (flag3)
														{
															break;
														}
														bool flag108 = (nint)obj98 < array10.Length;
														obj7 = !flag108;
														obj8 = obj98 - array10.Length;
														flag5 = obj8 == null;
														num6 = num4;
														_Canon = _Canon12;
														if (obj7 == null)
														{
															object obj99 = (object)array10 + (object)obj98;
															// not recovered: Unmanaged memory load: [v699 @ X8_v95+20]
															bool flag109 = (nint)0 == 0;
															num6 = num4;
															behaviour = behaviour4;
															transform2 = transform12;
															_Canon = _Canon12;
															obj = obj98;
															if (!flag109)
															{
																transform2 = (Transform)(object)_0024lEwBPI;
																// not recovered: Unmanaged memory load: [v699 @ X8_v95+20]
																Vector3 localPosition2 = ((Transform)0).localPosition;
																bool flag110 = _0024lEwBPI == null;
																num6 = num4;
																behaviour = behaviour4;
																_Canon = null;
																obj = obj98;
																if (!flag110)
																{
																	obj = (UnityEngine.Object)(obj98 + 1);
																	gorillaBodyRig = (GorillaBodyRig)(obj - 1);
																	GorillaBodyRig gorillaBodyRig16 = gorillaBodyRig;
																	// not recovered: Unmanaged memory load: [v301 @ X22_v3 (UnityEngine.Transform)+18]
																	bool flag111 = (nint)gorillaBodyRig16 < 0;
																	obj7 = !flag111;
																	GorillaBodyRig gorillaBodyRig17 = gorillaBodyRig;
																	// not recovered: Unmanaged memory load: [v301 @ X22_v3 (UnityEngine.Transform)+18]
																	obj8 = gorillaBodyRig17 - 0;
																	flag5 = obj8 == null;
																	num6 = num4;
																	_Canon = null;
																	if (obj7 != null)
																	{
																		goto IL_2d41;
																	}
																	object obj100 = (object)_0024lEwBPI + (object)behaviour4;
																	behaviour = (Behaviour)(behaviour4 + 12);
																	array10 = _0024EQixyO;
																	bool flag112 = _0024EQixyO == null;
																	object obj101 = !flag112;
																	num6 = num4;
																	_Canon = null;
																	behaviour4 = behaviour;
																	transform12 = (Transform)(object)_0024lEwBPI;
																	_Canon12 = null;
																	obj98 = obj;
																	if (obj101 != null)
																	{
																		continue;
																	}
																}
															}
															goto IL_2c11;
														}
														goto IL_2d41;
													}
													goto IL_2c27;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_2c11;
		IL_01a2:
		bool flag113 = (UnityEngine.Object)null;
		bool flag114 = !flag113;
		object obj102 = !flag114;
		enumerator = null;
		_Canon = null;
		if (obj102 == null)
		{
			goto IL_01df;
		}
		goto IL_2c11;
		IL_2c11:
		NullReferenceException ex11 = new NullReferenceException();
		vector = (Vector3)num6;
		goto IL_2c27;
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x193F868", Offset = "0x193B868", Length = "0xA8")]
	private Transform _0024zdLtEj(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					transform.SetParent(parent, worldPositionStays: false);
					return transform;
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x193F910", Offset = "0x193B910", Length = "0x4B8")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				Transform transform = main2.transform;
				obj = transform;
				// not recovered: Method not found @1833880
			}
		}
		// not recovered: Unmanaged memory load: [3CD50F0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD50E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj5 = 0;
		// not recovered: Method not found @1F3A69C
		RetroStyle retroStyle = default;
		_0024LdOlpb = retroStyle;
		object obj6 = this + 360;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1F3A69C
		MonsterStalker monsterStalker = default;
		_0024rOiJUr = monsterStalker;
		object obj7 = this + 368;
		// not recovered: Method not found @1833880
		object obj8 = obj5;
		// not recovered: Unmanaged memory load: [3CD50D8]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v278 @ X0_v21+98]
		object obj10 = 0;
		object obj11 = this + 376;
		_0024IXECqm = (PlayerNetwork)obj10;
		// not recovered: Method not found @1833880
		NavMeshPath navMeshPath = new NavMeshPath();
		object obj12 = this + 336;
		_0024yWrfOn = navMeshPath;
		// not recovered: Method not found @1833880
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD50D0]
		object obj13 = 0;
		// not recovered: Method not found @1E8AC94
		NavMeshAgent navMeshAgent = default;
		_0024gjPVIx = navMeshAgent;
		object obj14 = this + 328;
		// not recovered: Method not found @1833880
		_0024gjPVIx.speed = walkSpeed;
		_0024gjPVIx.angularSpeed = 240f;
		_0024gjPVIx.acceleration = 6f;
		NavMeshAgent navMeshAgent2 = _0024gjPVIx;
		// not recovered: Unmanaged memory load: [A1DC98]
		navMeshAgent2.radius = 0f;
		NavMeshAgent navMeshAgent3 = _0024gjPVIx;
		// not recovered: Unmanaged memory load: [A1D994]
		navMeshAgent3.height = 0f;
		NavMeshAgent navMeshAgent4 = _0024gjPVIx;
		// not recovered: Unmanaged memory load: [A1DE08]
		navMeshAgent4.stoppingDistance = 0f;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD50F8]
		object obj16 = 0;
		_0024gjPVIx.enabled = false;
		GameObject gameObject2 = new GameObject((string)obj16);
		Transform transform2 = gameObject2.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj17 = 0;
		transform2.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		AudioSource audioSource = default;
		_0024GRyfRf = audioSource;
		object obj18 = this + 344;
		// not recovered: Method not found @1833880
		_0024GRyfRf.spatialBlend = 1f;
		_0024GRyfRf.rolloffMode = AudioRolloffMode.Linear;
		_0024GRyfRf.minDistance = 0.5f;
		_0024GRyfRf.maxDistance = 15f;
		_0024GRyfRf.playOnAwake = false;
		GameObject gameObject3 = _0024MwWfoP.gameObject;
		// not recovered: Method not found @1E8AC94
		AudioSource audioSource2 = default;
		_0024wgupDE = audioSource2;
		object obj19 = this + 352;
		// not recovered: Method not found @1833880
		_0024wgupDE.spatialBlend = 1f;
		_0024wgupDE.rolloffMode = AudioRolloffMode.Linear;
		_0024wgupDE.minDistance = 3f;
		_0024wgupDE.maxDistance = 60f;
		_0024wgupDE.playOnAwake = false;
		_0024wgupDE.ignoreListenerVolume = true;
		object obj20 = this + 56;
		object obj21 = obj20;
		if (obj20 != null)
		{
			// not recovered: Unmanaged memory load: [v319 @ X8_v19+18]
			bool flag3 = (nint)0 == 0;
			object obj22 = !flag3;
			if (obj22 != null)
			{
				goto IL_04fa;
			}
		}
		// not recovered: Unmanaged memory load: [3CD50E0]
		object obj23 = 0;
		// not recovered: Method not found @1F3A69C
		UnityEngine.Object obj24 = default;
		if ((bool)obj24)
		{
			// not recovered: Unmanaged memory load: [v328 @ X0_v75 (UnityEngine.Object)+28]
			obj20 = 0;
			// not recovered: Method not found @1833880
		}
		goto IL_04fa;
		IL_04fa:
		bool flag4 = _0024RNniif;
		_0024sBBowS = flag4;
		IEnumerator routine = _0024YSuqqs();
		Coroutine coroutine = StartCoroutine(routine);
		_0024FbYIFp = true;
	}

	[IteratorStateMachine(typeof(_0024H))]
	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x193FDC8", Offset = "0x193BDC8", Length = "0x6C")]
	private IEnumerator _0024YSuqqs()
	{
		// not recovered: Unmanaged memory load: [3CD5100]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x193FE5C", Offset = "0x193BE5C", Length = "0xD8")]
	private bool _0024uujQFg()
	{
		if ((bool)_0024rOiJUr)
		{
			MonsterStalker monsterStalker = _0024rOiJUr;
			if ((object)_0024rOiJUr != null)
			{
				if (!monsterStalker.model)
				{
					goto IL_014c;
				}
				MonsterStalker monsterStalker2 = _0024rOiJUr;
				if ((object)_0024rOiJUr != null && (object)monsterStalker2.model != null)
				{
					// not recovered: Unmanaged memory load: [3CD5108]
					object obj = 0;
					// not recovered: Method not found @1E45A58
					UnityEngine.Object obj2 = default;
					if (!obj2)
					{
						goto IL_014c;
					}
					if ((object)obj2 != null)
					{
						return ((Renderer)obj2).enabled;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_014c;
		IL_014c:
		return false;
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x193FF34", Offset = "0x193BF34", Length = "0xA00")]
	private unsafe void _0024yLyVXW()
	{
		List<_0024XCVPTZ> list = _0024zuaYzR;
		bool flag = _0024zuaYzR == null;
		object obj = 0;
		float value = 0f;
		Vector3 value2 = (Vector3)0;
		float num = default;
		Vector3 vector = (Vector3)num;
		List<_0024XCVPTZ>.Enumerator enumerator = (List<_0024XCVPTZ>.Enumerator)0;
		List<_0024XCVPTZ>.Enumerator enumerator3 = default;
		List<_0024XCVPTZ>.Enumerator enumerator2 = enumerator3;
		List<_0024XCVPTZ>.Enumerator enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
		object obj11;
		nint num5 = default;
		nint num7;
		nint num6 = default;
		nint num4;
		bool flag4;
		int num2;
		object obj10;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
			num2 = 0;
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+1C]
			object obj2 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
			bool flag2 = (nint)0 < (nint)1;
			object obj3 = !flag2;
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
			object obj4 = -1;
			bool flag3 = obj4 == null;
			_ = 0;
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
			flag4 = (nint)0 < (nint)1;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
				Array.Clear((Array)num3, 0, 0);
				object obj5 = 0;
			}
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj7 = 0;
			object obj8 = obj6;
			object obj9 = obj7;
			// not recovered: Unmanaged memory load: [v588 @ X0_v83+DC]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v589 @ X8_v41+98]
			obj11 = 0;
			UnityEngine.Object obj12 = (UnityEngine.Object)obj11;
			bool flag5 = (UnityEngine.Object)obj11;
			bool flag6 = !flag5;
			enumerator = (List<_0024XCVPTZ>.Enumerator)0;
			enumerator2 = enumerator3;
			num4 = num5;
			enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
			if (!flag6)
			{
				bool flag7 = head;
				bool flag8 = !flag7;
				enumerator = (List<_0024XCVPTZ>.Enumerator)0;
				enumerator2 = enumerator3;
				num4 = num5;
				enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
				if (!flag8)
				{
					object obj13 = (object)(&enumerator);
					List<_0024XCVPTZ> list2 = _0024zuaYzR;
					_ = 0;
					_ = 0;
					_ = 0;
					if (!_0024IXECqm)
					{
						goto IL_02ee;
					}
					bool flag9 = (object)_0024IXECqm == null;
					obj = 0;
					value = 0f;
					value2 = (Vector3)0;
					vector = (Vector3)num;
					enumerator = (List<_0024XCVPTZ>.Enumerator)0;
					enumerator2 = enumerator3;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					num6 = unchecked((nint)null);
					if (!flag9)
					{
						string text = _0024IXECqm._0024RNniif;
						if (text == null)
						{
							goto IL_02ee;
						}
						bool flag10 = (object)_0024IXECqm == null;
						obj = 0;
						value = 0f;
						value2 = (Vector3)0;
						vector = (Vector3)num;
						enumerator = (List<_0024XCVPTZ>.Enumerator)0;
						enumerator2 = enumerator3;
						enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
						num6 = unchecked((nint)null);
						if (!flag10)
						{
							string text2 = _0024IXECqm._0024RNniif;
							num7 = (nint)text2;
							goto IL_1eff;
						}
					}
					goto IL_1ce0;
				}
			}
			goto IL_085b;
		}
		goto IL_1ce0;
		IL_1d58:
		// not recovered: Method not found @186C100
		goto IL_1d67;
		IL_1cee:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1cfc;
		IL_1d8b:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		flag4 = num6 != 2;
		List<_0024XCVPTZ>.Enumerator enumerator5 = default;
		NullReferenceException ex3 = default;
		if (!flag4)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator5 = (List<_0024XCVPTZ>.Enumerator)1;
		}
		else
		{
			flag4 = num6 != 1;
			if (flag4)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex3 = (NullReferenceException)obj14;
		}
		object obj15 = 0;
		goto IL_22f1;
		IL_1d67:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		nint num8 = (nint)enumerator;
		goto IL_1d7d;
		IL_22f1:
		NullReferenceException ex5 = default;
		nint num9 = (nint)ex5;
		if (ex5 == null)
		{
			goto IL_21cf;
		}
		object obj16 = num9;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v2168 @ X8_v8+126]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v2168 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_17de;
		}
		// not recovered: Unmanaged memory load: [v2168 @ X8_v8+90]
		object obj18 = (nint)0 + (nint)8;
		bool flag11 = flag4;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v2362 @ X10_v9-8]
			if (0 == (nint)obj17)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v2168 @ X8_v8+126]
			obj10 = -1;
			obj17 = obj18 + 16;
			flag4 = (nint)obj10 != 1;
			obj18 = obj17;
			flag11 = flag4;
			if (flag4)
			{
				continue;
			}
			goto IL_17de;
		}
		obj10 = obj18;
		object obj19 = obj16 + obj18;
		object obj20 = obj19 + 304;
		obj17 = obj18;
		flag4 = flag11;
		goto IL_221b;
		IL_16c1:
		num8 = (nint)enumerator;
		throw new NullReferenceException();
		IL_21cf:
		bool flag12 = ex3 == null;
		object obj21 = !flag12;
		NullReferenceException ex6;
		if (obj21 == null)
		{
			bool flag13 = enumerator5 == (List<_0024XCVPTZ>.Enumerator)(object)0;
			object obj22 = !flag13;
			enumerator = (List<_0024XCVPTZ>.Enumerator)num8;
			ex6 = ex3;
			if (obj22 == null)
			{
				bool flag14 = (nint)obj15 == 6;
				enumerator = (List<_0024XCVPTZ>.Enumerator)num8;
				num4 = num5;
				if (!flag14)
				{
					bool flag15 = obj15 == null;
					object obj23 = !flag15;
					enumerator = (List<_0024XCVPTZ>.Enumerator)num8;
					num4 = num5;
					if (obj23 != null)
					{
						return;
					}
				}
				goto IL_18cb;
			}
			goto IL_1d58;
		}
		goto IL_1d7d;
		IL_02ee:
		// not recovered: Unmanaged memory load: [3CD5148]
		object obj24 = 0;
		num7 = (nint)obj24;
		goto IL_1eff;
		IL_1d0a:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1d18;
		IL_17de:
		// not recovered: Method not found @186D9C8
		num2 = 0;
		goto IL_221b;
		IL_1eff:
		// not recovered: Method not found @1833880
		bool flag16 = (object)head == null;
		obj = 0;
		value = 0f;
		value2 = (Vector3)0;
		vector = (Vector3)num;
		enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
		enumerator2 = enumerator3;
		enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
		num6 = num7;
		List<_0024XCVPTZ>.Enumerator enumerator6 = default;
		if (!flag16)
		{
			Vector3 position = head.position;
			bool flag17 = (object)head == null;
			obj = 0;
			value = 0f;
			value2 = (Vector3)0;
			vector = (Vector3)num;
			enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
			enumerator2 = enumerator3;
			enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
			num6 = unchecked((nint)null);
			if (!flag17)
			{
				Vector3 forward = head.forward;
				bool flag18 = obj11 == null;
				obj = 0;
				value = 0f;
				value2 = (Vector3)0;
				vector = (Vector3)num;
				enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
				enumerator2 = enumerator3;
				enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
				num6 = unchecked((nint)null);
				if (!flag18)
				{
					// not recovered: Unmanaged memory load: [v316 @ X21_v23 (UnityEngine.Object)+30]
					bool flag19 = (nint)0 == 0;
					obj = 0;
					value = 0f;
					value2 = (Vector3)0;
					vector = (Vector3)num;
					enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
					enumerator2 = enumerator3;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					num6 = unchecked((nint)null);
					if (!flag19)
					{
						// not recovered: Unmanaged memory load: [v316 @ X21_v23 (UnityEngine.Object)+30]
						Vector3 position2 = ((Transform)0).position;
						// not recovered: Unmanaged memory load: [v316 @ X21_v23 (UnityEngine.Object)+38]
						bool flag20 = (nint)0 == 0;
						obj = 0;
						value = 0f;
						value2 = (Vector3)0;
						vector = (Vector3)num;
						enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
						enumerator2 = enumerator3;
						enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
						num6 = unchecked((nint)null);
						if (!flag20)
						{
							// not recovered: Unmanaged memory load: [v316 @ X21_v23 (UnityEngine.Object)+38]
							Vector3 position3 = ((Transform)0).position;
							bool flag21 = _0024zuaYzR == null;
							obj = 0;
							value = 0f;
							value2 = (Vector3)0;
							vector = (Vector3)num;
							enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
							enumerator2 = enumerator3;
							enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
							num6 = unchecked((nint)null);
							if (!flag21)
							{
								// not recovered: Unmanaged memory load: [3CD5140]
								object obj25 = 0;
								// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
								obj10 = 0;
								object obj26 = obj25;
								// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+1C]
								obj17 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
								bool flag22 = (nint)0 == 0;
								obj = 0;
								value = 0f;
								value2 = (Vector3)0;
								vector = (Vector3)num;
								enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
								enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
								enumerator4 = enumerator3;
								num6 = unchecked((nint)null);
								if (!flag22)
								{
									// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									obj17 = 0;
									// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									nint num10 = 0;
									// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
									bool flag23 = num10 < 0;
									object obj3 = !flag23;
									// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									nint num11 = 0;
									// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
									object obj4 = num11 - 0;
									bool flag3 = obj4 == null;
									if (obj3 == null)
									{
										// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										object obj27 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										nint num12 = 0;
										// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
										bool flag24 = num12 < 0;
										obj3 = !flag24;
										// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										nint num13 = 0;
										// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
										obj4 = num13 - 0;
										flag3 = obj4 == null;
										obj = 0;
										value = 0f;
										value2 = (Vector3)0;
										num8 = num7;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
										enumerator4 = enumerator3;
										num6 = unchecked((nint)null);
										if (obj3 != null)
										{
											goto IL_1d8b;
										}
										// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
										nint num14 = 0;
										// not recovered: Unmanaged memory load: [v432 @ X20_v35 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										object obj28 = num14 + 0;
										object obj29 = obj28 + 32;
										_ = 0;
										// not recovered: Method not found @1833880
										enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
										num4 = num5;
										enumerator4 = enumerator3;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v425 @ X8_v76+38]
										object obj30 = 0;
										// not recovered: Unmanaged memory load: [v926 @ X8_v77+58]
										num2 = 0;
										_0024zuaYzR.AddWithResize((_0024XCVPTZ)(&ex5));
										enumerator = (List<_0024XCVPTZ>.Enumerator)num7;
										enumerator5 = (List<_0024XCVPTZ>.Enumerator)num5;
										ex5 = (NullReferenceException)num7;
										enumerator6 = enumerator3;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)num5;
										num4 = num7;
										enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
									}
									goto IL_085b;
								}
							}
						}
					}
				}
			}
		}
		goto IL_1ce0;
		IL_1cfc:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_1d0a;
		IL_1d7d:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		goto IL_1d8b;
		IL_0c01:
		// not recovered: Method not found @186D9C8
		num2 = 0;
		goto IL_1fd1;
		IL_1fd1:
		// not recovered: Unmanaged memory load: [v2150 @ X0_v94+8]
		num6 = 0;
		// not recovered: Indirect call: [v2150 @ X0_v94] (should have been resolved before IL gen)
		object obj31 = default;
		if (obj31 == null)
		{
			goto IL_16c1;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		Dictionary<System.__Canon, float> dictionary = (Dictionary<System.__Canon, float>)0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj32 = 0;
		// not recovered: Unmanaged memory load: [3CD5140]
		object obj33 = 0;
		List<_0024XCVPTZ>.Enumerator enumerator7 = enumerator6;
		object obj34 = obj17;
		List<_0024XCVPTZ>.Enumerator enumerator8 = enumerator2;
		num5 = num4;
		List<_0024XCVPTZ>.Enumerator enumerator9 = enumerator4;
		bool flag25 = flag4;
		int num15 = num2;
		object obj35 = obj31;
		UnityEngine.Object obj40 = default;
		nint num21 = default;
		object obj49 = default;
		while (true)
		{
			object obj36 = obj35;
			// not recovered: Unmanaged memory load: [v2348 @ X8_v54+126]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v2348 @ X8_v54+126]
			if ((nint)0 == 0)
			{
				goto IL_0d7a;
			}
			// not recovered: Unmanaged memory load: [v2348 @ X8_v54+90]
			object obj37 = (nint)0 + (nint)8;
			bool flag26 = flag25;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2434 @ X10_v45-8]
				bool flag27 = 0 < (nint)dictionary;
				object obj3 = !flag27;
				// not recovered: Unmanaged memory load: [v2434 @ X10_v45-8]
				object obj4 = 0 - dictionary;
				// not recovered: Unmanaged memory load: [v2434 @ X10_v45-8]
				if (0 == (nint)dictionary)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2348 @ X8_v54+126]
				obj10 = -1;
				bool flag28 = (nint)obj10 < 1;
				obj3 = !flag28;
				obj4 = obj10 - 1;
				bool flag3 = obj4 == null;
				obj34 = obj37 + 16;
				flag25 = (nint)obj10 != 1;
				obj37 = obj34;
				flag26 = flag25;
				if (flag25)
				{
					continue;
				}
				goto IL_0d7a;
			}
			obj10 = obj37;
			object obj38 = obj36 + obj37;
			object obj39 = obj38 + 304;
			obj34 = obj37;
			flag25 = flag26;
			num2 = num15;
			goto IL_2068;
			IL_2145:
			// not recovered: Indirect call: [v2538 @ X0_v104] (should have been resolved before IL gen)
			bool flag29 = obj40;
			bool flag30 = !flag29;
			enumerator2 = enumerator8;
			num4 = num5;
			_0024XCVPTZ obj41 = (_0024XCVPTZ)0;
			if (!flag30)
			{
				bool flag31 = (object)obj40 == null;
				obj = obj31;
				value = 0f;
				value2 = (Vector3)0;
				vector = (Vector3)num;
				ex3 = null;
				enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
				ex5 = (NullReferenceException)(&obj);
				enumerator6 = enumerator7;
				obj17 = obj34;
				enumerator2 = enumerator8;
				enumerator4 = enumerator9;
				num6 = unchecked((nint)null);
				if (flag31)
				{
					goto IL_1d0a;
				}
				// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+B8]
				bool flag32 = (nint)0 == 0;
				enumerator2 = enumerator8;
				num4 = num5;
				obj41 = (_0024XCVPTZ)0;
				if (!flag32)
				{
					List<_0024XCVPTZ> list3 = _0024zuaYzR;
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+20]
					num6 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+38]
					bool flag33 = (nint)0 == 0;
					obj = obj31;
					value = 0f;
					value2 = (Vector3)0;
					vector = (Vector3)num;
					ex3 = null;
					enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
					ex5 = (NullReferenceException)(&obj);
					enumerator6 = enumerator7;
					obj17 = obj34;
					enumerator2 = enumerator8;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					if (flag33)
					{
						goto IL_1d34;
					}
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+38]
					Vector3 position4 = ((Transform)0).position;
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+38]
					bool flag34 = (nint)0 == 0;
					obj = obj31;
					value = 0f;
					value2 = (Vector3)0;
					vector = (Vector3)num;
					ex3 = null;
					enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
					ex5 = (NullReferenceException)(&obj);
					enumerator6 = enumerator7;
					obj17 = obj34;
					enumerator2 = enumerator8;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					num6 = unchecked((nint)null);
					if (flag34)
					{
						goto IL_1d26;
					}
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+38]
					Vector3 forward2 = ((Transform)0).forward;
					// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+40]
					bool flag35 = (nint)0 == 0;
					obj = obj31;
					value = 0f;
					value2 = (Vector3)0;
					ex3 = null;
					enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
					ex5 = (NullReferenceException)(&obj);
					enumerator6 = enumerator7;
					obj17 = obj34;
					enumerator2 = enumerator8;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					num6 = unchecked((nint)null);
					if (!flag35)
					{
						// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+40]
						Vector3 position5 = ((Transform)0).position;
						// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+48]
						bool flag36 = (nint)0 == 0;
						obj = obj31;
						value = 0f;
						value2 = (Vector3)0;
						vector = (Vector3)num;
						ex3 = null;
						enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
						ex5 = (NullReferenceException)(&obj);
						enumerator6 = enumerator7;
						obj17 = obj34;
						enumerator2 = enumerator8;
						enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
						num6 = unchecked((nint)null);
						if (!flag36)
						{
							// not recovered: Unmanaged memory load: [v2542 @ X0_v106 (UnityEngine.Object)+48]
							Vector3 position6 = ((Transform)0).position;
							bool flag37 = _0024zuaYzR == null;
							obj = obj31;
							value = 0f;
							value2 = (Vector3)0;
							vector = (Vector3)num;
							ex3 = null;
							enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
							ex5 = (NullReferenceException)(&obj);
							enumerator6 = enumerator7;
							obj17 = obj34;
							enumerator2 = enumerator8;
							enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
							num6 = unchecked((nint)null);
							if (!flag37)
							{
								// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
								obj10 = 0;
								// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+1C]
								obj17 = (nint)0 + (nint)1;
								object obj42 = obj33;
								// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
								bool flag38 = (nint)0 == 0;
								obj = obj31;
								value = 0f;
								value2 = (Vector3)0;
								vector = (Vector3)num;
								ex3 = null;
								enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
								ex5 = (NullReferenceException)(&obj);
								enumerator6 = enumerator7;
								enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
								enumerator4 = enumerator8;
								num6 = unchecked((nint)null);
								if (!flag38)
								{
									// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									obj17 = 0;
									// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									nint num16 = 0;
									// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
									bool flag39 = num16 < 0;
									object obj3 = !flag39;
									// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
									nint num17 = 0;
									// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
									object obj4 = num17 - 0;
									bool flag3 = obj4 == null;
									if (obj3 == null)
									{
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										object obj43 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										nint num18 = 0;
										// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
										bool flag40 = num18 < 0;
										obj3 = !flag40;
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										nint num19 = 0;
										// not recovered: Unmanaged memory load: [v1163 @ X9_v2+18]
										obj4 = num19 - 0;
										flag3 = obj4 == null;
										obj = obj31;
										value = 0f;
										value2 = (Vector3)0;
										ex3 = null;
										enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
										ex5 = (NullReferenceException)(&obj);
										enumerator6 = enumerator7;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
										enumerator4 = enumerator8;
										num6 = unchecked((nint)null);
										if (obj3 != null)
										{
											goto IL_1d67;
										}
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+10]
										nint num20 = 0;
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										object obj44 = num20 + 0;
										_ = 0;
										object obj45 = obj44 + 32;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										obj34 = 0;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
										num4 = num5;
										enumerator9 = enumerator8;
										obj41 = (_0024XCVPTZ)0;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v708 @ X8_v63+38]
										object obj46 = 0;
										// not recovered: Unmanaged memory load: [v2571 @ X8_v64+58]
										num2 = 0;
										_0024zuaYzR.AddWithResize((_0024XCVPTZ)(&num21));
										num21 = (nint)enumerator;
										enumerator7 = enumerator8;
										// not recovered: Unmanaged memory load: [v710 @ X20_v34 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
										obj34 = 0;
										enumerator2 = (List<_0024XCVPTZ>.Enumerator)num5;
										num4 = (nint)enumerator;
										enumerator9 = (List<_0024XCVPTZ>.Enumerator)0;
										obj41 = (_0024XCVPTZ)(&num21);
									}
									goto IL_1651;
								}
							}
							goto IL_1cfc;
						}
						goto IL_1d18;
					}
					goto IL_1d4a;
				}
			}
			goto IL_1651;
			IL_1651:
			bool flag41 = obj31 == null;
			object obj47 = !flag41;
			enumerator6 = enumerator7;
			obj17 = obj34;
			enumerator4 = enumerator9;
			num6 = (nint)obj41;
			flag4 = flag25;
			enumerator8 = enumerator2;
			num5 = num4;
			num15 = num2;
			obj35 = obj31;
			if (obj47 != null)
			{
				continue;
			}
			goto IL_16c1;
			IL_0f37:
			// not recovered: Method not found @186D9C8
			num2 = 0;
			goto IL_2145;
			IL_0d7a:
			// not recovered: Method not found @186D9C8
			num2 = 0;
			goto IL_2068;
			IL_2068:
			// not recovered: Unmanaged memory load: [v2474 @ X0_v101+8]
			num6 = 0;
			// not recovered: Indirect call: [v2474 @ X0_v101] (should have been resolved before IL gen)
			object obj48 = obj49 & 1;
			bool flag42 = obj48 == null;
			num8 = (nint)enumerator;
			enumerator6 = enumerator7;
			obj17 = obj34;
			enumerator2 = enumerator8;
			num4 = num5;
			enumerator4 = enumerator9;
			flag4 = flag25;
			if (flag42)
			{
				break;
			}
			bool flag43 = obj31 == null;
			obj = obj31;
			value = 0f;
			value2 = (Vector3)0;
			vector = (Vector3)num;
			ex3 = null;
			enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
			ex5 = (NullReferenceException)(&obj);
			enumerator6 = enumerator7;
			obj17 = obj34;
			enumerator2 = enumerator8;
			enumerator4 = enumerator9;
			if (flag43)
			{
				goto IL_1cee;
			}
			object obj50 = obj31;
			// not recovered: Unmanaged memory load: [v2480 @ X8_v57+126]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v2480 @ X8_v57+126]
			if ((nint)0 == 0)
			{
				goto IL_0f37;
			}
			// not recovered: Unmanaged memory load: [v2480 @ X8_v57+90]
			object obj51 = (nint)0 + (nint)8;
			bool flag44 = flag25;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2514 @ X10_v40-8]
				bool flag45 = 0 < (nint)obj32;
				object obj3 = !flag45;
				// not recovered: Unmanaged memory load: [v2514 @ X10_v40-8]
				object obj4 = 0 - obj32;
				// not recovered: Unmanaged memory load: [v2514 @ X10_v40-8]
				if (0 == (nint)obj32)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2480 @ X8_v57+126]
				obj10 = -1;
				bool flag46 = (nint)obj10 < 1;
				obj3 = !flag46;
				obj4 = obj10 - 1;
				bool flag3 = obj4 == null;
				obj34 = obj51 + 16;
				flag25 = (nint)obj10 != 1;
				obj51 = obj34;
				flag44 = flag25;
				if (flag25)
				{
					continue;
				}
				goto IL_0f37;
			}
			obj10 = obj51;
			object obj52 = obj50 + obj51;
			object obj53 = obj52 + 304;
			obj34 = obj51;
			flag25 = flag44;
			goto IL_2145;
		}
		obj = obj31;
		value = 0f;
		value2 = (Vector3)0;
		ex3 = null;
		enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
		ex5 = (NullReferenceException)(&obj);
		num5 = num4;
		obj15 = 6;
		goto IL_22f1;
		IL_18cb:
		bool flag47 = _0024zuaYzR == null;
		vector = (Vector3)num;
		num5 = num4;
		if (flag47)
		{
			goto IL_1ce0;
		}
		// not recovered: Unmanaged memory load: [3CD5118]
		obj32 = 0;
		// not recovered: Unmanaged memory load: [3CD5120]
		obj33 = 0;
		// not recovered: Unmanaged memory load: [3CD5110]
		object obj54 = 0;
		// not recovered: Unmanaged memory load: [3CD5128]
		object obj55 = 0;
		List<_0024XCVPTZ>.Enumerator enumerator10 = _0024zuaYzR.GetEnumerator();
		// not recovered: Method not found @3AE3D60
		num2 = 80;
		List<_0024XCVPTZ>.Enumerator enumerator11 = default;
		Vector3 vector2 = default;
		List<_0024XCVPTZ>.Enumerator enumerator12 = default;
		while (enumerator11.MoveNext())
		{
			bool flag48 = _0024GmnuhQ == null;
			vector = (Vector3)num;
			num6 = unchecked((nint)null);
			if (!flag48)
			{
				object obj5 = obj32;
				bool flag49 = ((Dictionary<System.__Canon, Vector3>)(object)_0024GmnuhQ).TryGetValue((System.__Canon)null, out value2);
				bool flag50 = !flag49;
				float num22 = 0f;
				if (!flag50)
				{
					float deltaTime = Time.deltaTime;
					flag4 = !(deltaTime > 0f);
					num22 = 0f;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)deltaTime;
					if (!flag4)
					{
						float deltaTime2 = Time.deltaTime;
						object obj56 = vector2 - value2;
						object obj57 = obj56 * obj56;
						enumerator2 = (List<_0024XCVPTZ>.Enumerator)(enumerator12 * enumerator12);
						num4 = (nint)(obj57 + enumerator2);
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						num22 = (float)num4 / deltaTime2;
						flag4 = !(num22 > 1.1093934E+09f);
						enumerator4 = (List<_0024XCVPTZ>.Enumerator)1109393408;
						if (!flag4)
						{
							num22 = 0f;
							enumerator4 = (List<_0024XCVPTZ>.Enumerator)1109393408;
						}
					}
				}
				bool flag51 = _0024GmnuhQ == null;
				vector = vector2;
				num6 = unchecked((nint)null);
				num2 = (int)(&value2);
				if (flag51)
				{
					goto IL_1caf;
				}
				num2 = (int)obj33;
				((Dictionary<System.__Canon, Vector3>)(object)_0024GmnuhQ)[(System.__Canon)null] = vector2;
				System.__Canon _Canon;
				if (_0024weNYeu != null)
				{
					obj5 = obj54;
					bool flag52 = ((Dictionary<System.__Canon, float>)(object)_0024weNYeu).TryGetValue((System.__Canon)null, out value);
					dictionary = (Dictionary<System.__Canon, float>)(object)_0024weNYeu;
					float deltaTime3 = Time.deltaTime;
					float num23 = deltaTime3 * -2f;
					// not recovered: Method not found @3AE3DA0
					double num24 = 1.0 - (double)num23;
					bool flag53 = num24 < 0.0;
					double num25 = 0.0;
					if (!flag53)
					{
						flag4 = !(num24 > 1.0);
						num25 = num24;
						if (!flag4)
						{
							num25 = 1.0;
						}
					}
					bool flag54 = dictionary == null;
					vector = (Vector3)value;
					num4 = (nint)num25;
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)num24;
					_Canon = null;
					num2 = (int)(&value);
					if (!flag54)
					{
						float num26 = num22 - value;
						num2 = (int)obj55;
						float num27 = num26 * (float)num25;
						float num28 = (dictionary[null] = value + num27);
						num = value;
						enumerator2 = enumerator12;
						num4 = (nint)num25;
						enumerator4 = (List<_0024XCVPTZ>.Enumerator)num28;
						continue;
					}
				}
				else
				{
					NullReferenceException ex10 = new NullReferenceException();
					vector = vector2;
					num4 = unchecked((nint)null);
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)vector2;
					_Canon = null;
				}
				NullReferenceException ex11 = new NullReferenceException();
				enumerator2 = enumerator12;
				num6 = (nint)_Canon;
			}
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_1caf;
			IL_1caf:
			NullReferenceException ex13 = new NullReferenceException();
			ex3 = null;
			enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
			ex5 = (NullReferenceException)(&enumerator11);
			num5 = num4;
			goto IL_1ce0;
		}
		// not recovered: Method not found @277284C
		ex3 = null;
		enumerator5 = (List<_0024XCVPTZ>.Enumerator)0;
		ex5 = (NullReferenceException)(&enumerator11);
		num5 = num4;
		num6 = unchecked((nint)null);
		ex6 = (NullReferenceException)(&enumerator11);
		goto IL_1d58;
		IL_221b:
		// not recovered: Unmanaged memory load: [v2427 @ X0_v5+8]
		num6 = 0;
		// not recovered: Indirect call: [v2427 @ X0_v5] (should have been resolved before IL gen)
		goto IL_21cf;
		IL_1d26:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_1d34;
		IL_1d34:
		NullReferenceException ex15 = new NullReferenceException();
		num = (float)vector;
		goto IL_1d4a;
		IL_1ce0:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_1cee;
		IL_1d18:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_1d26;
		IL_085b:
		bool flag55 = _0024IXECqm;
		bool flag56 = !flag55;
		obj = 0;
		value = 0f;
		value2 = (Vector3)0;
		num6 = unchecked((nint)null);
		if (flag56)
		{
			goto IL_18cb;
		}
		PlayerNetwork playerNetwork = _0024IXECqm;
		bool flag57 = (object)_0024IXECqm == null;
		obj = 0;
		value = 0f;
		value2 = (Vector3)0;
		vector = (Vector3)num;
		num5 = num4;
		num6 = unchecked((nint)null);
		if (!flag57)
		{
			bool flag58 = playerNetwork.rooms;
			bool flag59 = !flag58;
			obj = 0;
			value = 0f;
			value2 = (Vector3)0;
			num6 = unchecked((nint)null);
			if (flag59)
			{
				goto IL_18cb;
			}
			PlayerNetwork playerNetwork2 = _0024IXECqm;
			bool flag60 = (object)_0024IXECqm == null;
			obj = 0;
			value = 0f;
			value2 = (Vector3)0;
			vector = (Vector3)num;
			num5 = num4;
			num6 = unchecked((nint)null);
			if (!flag60)
			{
				bool flag61 = (object)playerNetwork2.rooms == null;
				obj = 0;
				value = 0f;
				value2 = (Vector3)0;
				vector = (Vector3)num;
				num5 = num4;
				num6 = unchecked((nint)null);
				if (!flag61)
				{
					bool flag62 = playerNetwork2.rooms._0024WGppCI;
					bool flag63 = !flag62;
					obj = 0;
					value = 0f;
					value2 = (Vector3)0;
					num6 = unchecked((nint)null);
					if (flag63)
					{
						goto IL_18cb;
					}
					PlayerNetwork playerNetwork3 = _0024IXECqm;
					bool flag64 = (object)_0024IXECqm == null;
					obj = 0;
					value = 0f;
					value2 = (Vector3)0;
					vector = (Vector3)num;
					num5 = num4;
					num6 = unchecked((nint)null);
					if (!flag64)
					{
						List<RemotePlayer> list4 = playerNetwork3._0024SPMkvf;
						bool flag65 = playerNetwork3._0024SPMkvf == null;
						obj = 0;
						value = 0f;
						value2 = (Vector3)0;
						vector = (Vector3)num;
						num5 = num4;
						num6 = unchecked((nint)null);
						if (!flag65)
						{
							nint num30 = (nint)list4;
							// not recovered: Unmanaged memory load: [3CD5130]
							obj17 = 0;
							// not recovered: Unmanaged memory load: [v1870 @ X8_v47 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
							obj10 = 0;
							// not recovered: Unmanaged memory load: [v1870 @ X8_v47 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
							if ((nint)0 == 0)
							{
								goto IL_0c01;
							}
							// not recovered: Unmanaged memory load: [v1870 @ X8_v47 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+90]
							object obj58 = (nint)0 + (nint)8;
							bool flag66 = flag4;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v2039 @ X10_v50-8]
								bool flag67 = 0 < (nint)obj17;
								object obj3 = !flag67;
								// not recovered: Unmanaged memory load: [v2039 @ X10_v50-8]
								object obj4 = 0 - obj17;
								// not recovered: Unmanaged memory load: [v2039 @ X10_v50-8]
								if (0 == (nint)obj17)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1870 @ X8_v47 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
								obj10 = -1;
								bool flag68 = (nint)obj10 < 1;
								obj3 = !flag68;
								obj4 = obj10 - 1;
								bool flag3 = obj4 == null;
								obj17 = obj58 + 16;
								flag4 = (nint)obj10 != 1;
								obj58 = obj17;
								flag66 = flag4;
								if (flag4)
								{
									continue;
								}
								goto IL_0c01;
							}
							obj10 = obj58;
							object obj59 = num30 + obj58;
							object obj60 = obj59 + 304;
							obj17 = obj58;
							flag4 = flag66;
							goto IL_1fd1;
						}
					}
				}
			}
		}
		goto IL_1ce0;
		IL_1d4a:
		ex6 = new NullReferenceException();
		goto IL_1d58;
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1940934", Offset = "0x193C934", Length = "0x220")]
	private unsafe bool _0024Xsnffb(string _1, out _0024XCVPTZ _2)
	{
		List<_0024XCVPTZ>.Enumerator enumerator = default;
		object obj = (object)(&enumerator);
		List<_0024XCVPTZ> list = _0024zuaYzR;
		_ = 0;
		ref _0024XCVPTZ reference;
		object obj3;
		bool flag4;
		object obj4 = default;
		bool flag5 = default;
		List<_0024XCVPTZ> list3 = default;
		string text = default;
		List<_0024XCVPTZ>.Enumerator enumerator4;
		ref _0024XCVPTZ reference2 = default;
		if (_0024zuaYzR != null)
		{
			List<_0024XCVPTZ>.Enumerator enumerator2 = default;
			List<_0024XCVPTZ> list2 = (List<_0024XCVPTZ>)(&enumerator2);
			List<_0024XCVPTZ>.Enumerator enumerator3 = list.GetEnumerator();
			reference = ref reference2;
			enumerator = (List<_0024XCVPTZ>.Enumerator)0;
			enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
			bool flag;
			while (true)
			{
				flag = enumerator2.MoveNext();
				if (flag)
				{
					// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
					enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+38]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+38]
					_ = 0;
					bool flag2 = null == text;
					bool flag3 = !flag2;
					reference = ref *(_0024XCVPTZ*)null;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v21 @ X24_v1+20]
						obj2 = 0;
						reference2._0024wsTEpE = null;
						// not recovered: Unmanaged memory load: [v21 @ X24_v1+20]
						_ = 0;
						ref _0024XCVPTZ reference3 = ref reference2;
						// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
						reference3._0024fZBEle = false;
						ref _0024XCVPTZ reference4 = ref reference2;
						// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+28]
						reference4._0024qaucWm = (Vector3)0;
						// not recovered: Unmanaged memory load: [v42 @ X25_v5 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+48]
						_ = 0;
						// not recovered: Method not found @1833880
						reference = ref *(_0024XCVPTZ*)null;
						obj3 = 4;
						break;
					}
					continue;
				}
				obj3 = 5;
				break;
			}
			// not recovered: Method not found @277284C
			flag4 = flag;
			obj4 = 0;
			flag5 = false;
			list3 = (List<_0024XCVPTZ>)(&enumerator2);
			text = null;
			list = (List<_0024XCVPTZ>)(&enumerator2);
			goto IL_0155;
		}
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		bool flag6 = num != 0;
		enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
		if (!flag6)
		{
			NullReferenceException ex = new NullReferenceException();
			enumerator = (List<_0024XCVPTZ>.Enumerator)0;
			list = (List<_0024XCVPTZ>)(object)ex;
			enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
			goto IL_026c;
		}
		goto IL_0406;
		IL_0406:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_026c:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num2 == 0)
		{
			// not recovered: Method not found @186C100
			if ((nint)text == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				flag4 = flag5;
				obj4 = 1;
			}
			else
			{
				bool flag7 = (nint)text != 1;
				OutOfMemoryException ex3 = default;
				OutOfMemoryException ex2 = ex3;
				if (flag7)
				{
					goto IL_04c4;
				}
				// not recovered: Method not found @3AE3D70
				object obj5 = default;
				flag4 = (byte)(int)obj5 != 0;
				// not recovered: Method not found @3AE3D80
				flag5 = (byte)(int)obj5 != 0;
			}
			// not recovered: Method not found @277284C
			bool flag8 = !flag4;
			object obj6 = !flag8;
			if (obj6 == null)
			{
				reference = ref reference2;
				text = null;
				obj3 = 0;
				list = list3;
				goto IL_0155;
			}
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag9 = num3 != 0;
			text = null;
			list = list3;
			if (!flag9)
			{
				OutOfMemoryException ex4 = new OutOfMemoryException();
				OutOfMemoryException ex2 = ex4;
				text = null;
				goto IL_04c4;
			}
		}
		goto IL_0406;
		IL_04c4:
		// not recovered: Method not found @15D4A5C
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		if (num4 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_0406;
		IL_0155:
		bool flag10 = obj4 == null;
		object obj7 = !flag10;
		reference2 = ref reference;
		if (obj7 != null)
		{
			goto IL_026c;
		}
		if ((nint)obj3 != 5)
		{
			bool flag11 = obj3 == null;
			object obj8 = !flag11;
			if (obj8 != null)
			{
				goto IL_048d;
			}
		}
		reference2._0024wsTEpE = null;
		_ = 0;
		_ = 0;
		reference2._0024nevfEt = (Vector3)0;
		flag4 = false;
		enumerator4 = (List<_0024XCVPTZ>.Enumerator)0;
		goto IL_048d;
		IL_048d:
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		bool flag12 = num5 != 0;
		reference2 = ref reference;
		if (!flag12)
		{
			return flag4;
		}
		goto IL_0406;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1940B54", Offset = "0x193CB54", Length = "0x60C")]
	private bool _0024ktPeBR()
	{
		List<_0024XCVPTZ> list = _0024zuaYzR;
		if (_0024zuaYzR != null)
		{
			// not recovered: Unmanaged memory load: [v56 @ X20_v2 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v56 @ X20_v2 (System.Collections.Generic.List`1<MimicBot+$XCVPTZ>)+18]
				int index = UnityEngine.Random.Range(0, 0);
				_0024XCVPTZ obj = _0024zuaYzR[index];
				Vector3 vector = default;
				if (NavMesh.SamplePosition(vector, out var hit, 2.5f, -1))
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v456 @ X8_v8+98]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [3CD4860]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+18]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+18]
					object obj6 = num * 0;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+1C]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+1C]
					object obj7 = num2 * 0;
					object obj8 = obj5;
					// not recovered: Unmanaged memory load: [v465 @ X8_v12+98]
					object obj9 = 0;
					object obj10 = obj6 + obj7;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+20]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v457 @ X8_v9+20]
					object obj11 = num3 * 0;
					object obj12 = obj11 + obj10;
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
					object obj14 = default;
					object obj13 = obj14;
					object obj16 = default;
					object obj15 = obj16;
					object obj18 = default;
					object obj17 = obj18;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+18]
						object obj19 = obj18 * 0;
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+1C]
						object obj20 = obj16 * 0;
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+20]
						object obj21 = obj14 * 0;
						object obj22 = obj19 + obj20;
						object obj23 = obj21 + obj22;
						object obj24 = obj23 / obj12;
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+18]
						object obj25 = 0 * obj24;
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+1C]
						object obj26 = 0 * obj24;
						// not recovered: Unmanaged memory load: [v457 @ X8_v9+20]
						object obj27 = 0 * obj24;
						obj17 = obj18 - obj25;
						obj15 = obj16 - obj26;
						obj13 = obj14 - obj27;
					}
					object obj28 = obj17 * obj17;
					object obj29 = obj15 * obj15;
					object obj30 = obj28 + obj29;
					object obj31 = obj13 * obj13;
					object obj32 = obj30 + obj31;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					Vector3 vector2;
					float num4;
					object obj33;
					if ((nint)obj32 > 0)
					{
						vector2 = (Vector3)(obj17 / obj32);
						num4 = (float)obj15 / (float)obj32;
						obj33 = obj13 / obj32;
					}
					else
					{
						object obj34 = obj2;
						// not recovered: Unmanaged memory load: [v542 @ X8_v39+98]
						object obj35 = 0;
						vector2 = (Vector3)obj35;
						// not recovered: Unmanaged memory load: [v543 @ X8_v40+4]
						num4 = 0f;
						// not recovered: Unmanaged memory load: [v543 @ X8_v40+8]
						obj33 = 0;
					}
					object obj36 = vector2 * vector2;
					float num5 = num4 * num4;
					float num6 = (float)obj36 + num5;
					object obj37 = obj33 * obj33;
					float num7 = num6 + (float)obj37;
					// not recovered: Unmanaged memory load: [A1DFD4]
					if (num7 < 0f)
					{
						object obj38 = obj2;
						// not recovered: Unmanaged memory load: [v568 @ X8_v37+98]
						object obj39 = 0;
						// not recovered: Unmanaged memory load: [v569 @ X8_v38+48]
						vector2 = (Vector3)0;
						// not recovered: Unmanaged memory load: [v569 @ X8_v38+4C]
						num4 = 0f;
					}
					object obj40 = 30;
					Vector3 euler = default;
					object obj41 = default;
					float num13 = default;
					Vector3 upwards = default;
					object obj51 = default;
					object obj53 = default;
					while (true)
					{
						float num8 = UnityEngine.Random.Range(90f, 270f);
						// not recovered: Unmanaged memory load: [A1DFD0]
						Quaternion quaternion = (Quaternion)(num8 * 0);
						Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
						Vector3 vector3 = quaternion * vector2;
						float num9 = UnityEngine.Random.Range(spawnMinDistance, spawnMaxDistance);
						float num10 = (float)quaternion * num9;
						float num11 = num4 * num9;
						Vector3 sourcePosition = vector + num10;
						float num12 = (float)obj41 + num11;
						if (NavMesh.SamplePosition(sourcePosition, out var hit2, 3f, -1))
						{
							bool flag2 = NavMesh.CalculatePath((Vector3)hit, (Vector3)hit2, -1, _0024yWrfOn);
							bool flag3 = !flag2;
							num12 = num13;
							if (!flag3)
							{
								if (_0024yWrfOn == null)
								{
									break;
								}
								NavMeshPathStatus status = _0024yWrfOn.status;
								bool flag4 = status == NavMeshPathStatus.PathComplete;
								num12 = num13;
								if (flag4)
								{
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.enabled = true;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									bool flag5 = _0024gjPVIx.Warp((Vector3)hit2);
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.isStopped = false;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.speed = walkSpeed;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.acceleration = 6f;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.angularSpeed = 240f;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									_0024gjPVIx.autoBraking = true;
									if ((object)_0024gjPVIx == null)
									{
										break;
									}
									NavMeshAgent navMeshAgent = _0024gjPVIx;
									// not recovered: Unmanaged memory load: [A1DE08]
									navMeshAgent.stoppingDistance = 0f;
									object obj42 = obj2;
									object obj43 = 0f - num4;
									// not recovered: Unmanaged memory load: [v643 @ X8_v26+98]
									object obj44 = 0;
									Quaternion quaternion3 = Quaternion.Internal_LookRotation(in euler, in upwards);
									// not recovered: Unmanaged memory load: [v645 @ X8_v27+18]
									_0024YCZpLh = (Quaternion)0;
									// not recovered: Unmanaged memory load: [v645 @ X8_v27+20]
									int num19 = 0;
									_0024qmAVTv = 0f;
									_0024NEPPsh(0f);
									// not recovered: Unmanaged memory load: [3CD5158]
									object obj45 = 0;
									object obj46 = obj45;
									_0024zWFuIb = 0f;
									// not recovered: Unmanaged memory load: [v207 @ X0_v45+98]
									object obj47 = 0;
									// not recovered: Unmanaged memory load: [v657 @ X8_v29+8]
									object obj48 = 0;
									// not recovered: Unmanaged memory load: [v657 @ X8_v29+8]
									if ((nint)0 == 0)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v224 @ X8_v30+18]
									int num14 = UnityEngine.Random.Range(0, 0);
									_0024nDaZvg = num14;
									if ((object)_0024TBfJHR == null)
									{
										break;
									}
									object obj49 = this + 484;
									GameObject _ = _0024TBfJHR.gameObject;
									PlayerColor._0024mNhEMZ(_, _0024nDaZvg, 0);
									Quaternion quaternion4 = _0024YCZpLh;
									// not recovered: Unmanaged memory load: [A1DB64]
									Vector3 vector4 = quaternion4 * (Vector3)0;
									Vector3 vector5 = (Vector3)(hit2 + _0024YCZpLh);
									// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
									object obj50 = obj51 + 0;
									// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
									object obj52 = obj53 + 0;
									Vector3 vector6 = _0024tojShP(vector5);
									_0024PFtAFg = vector5;
									Quaternion quaternion5 = _0024YCZpLh;
									// not recovered: Unmanaged memory load: [A1DEA0]
									Vector3 vector7 = quaternion5 * (Vector3)0;
									Vector3 vector8 = (Vector3)(hit2 + _0024YCZpLh);
									// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
									object obj54 = obj51 + 0;
									// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
									object obj55 = obj53 + 0;
									Vector3 vector9 = _0024tojShP(vector8);
									_0024PhaPiu = vector8;
									_0024gDOeEh = -1;
									_0024bgDiNE = Mood.Walk;
									float time = Time.time;
									Vector2 vector10 = walkTime;
									// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+8C]
									float num15 = UnityEngine.Random.Range((float)vector10, 0f);
									float num16 = time + num15;
									_0024XSQqAv = num16;
									// not recovered: Unmanaged memory load: [A1DF48]
									nint num17 = 0;
									// not recovered: Unmanaged memory load: [A1D994]
									float num18 = UnityEngine.Random.Range(num17, 0f);
									object obj56 = this + 584;
									object obj57 = this + 632;
									_0024gjkIiC = null;
									_0024tqkpUm = num18;
									_0024vhRvkd = eyeHeight;
									obj56 = 0;
									_0024RLjrFC = 0f;
									// not recovered: Method not found @1833880
									_0024dEJdiv = (Quaternion)obj49;
									_0024laaQvz = Stage.Walking;
									_0024uUODvO(0f, _0024YCZpLh);
									_0024CpaSyt(_1: true);
									_0024CnoydO();
									return true;
								}
							}
						}
						obj40--;
						bool flag6 = (nint)obj40 != 1;
						euler = (Vector3)0;
						num4 = num12;
						if (flag6)
						{
							continue;
						}
						goto IL_04f4;
					}
					goto IL_09b0;
				}
			}
			goto IL_04f4;
		}
		goto IL_09b0;
		IL_09b0:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_04f4:
		return false;
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1942984", Offset = "0x193E984", Length = "0x30")]
	private void _0024CpaSyt(bool _1)
	{
		GameObject gameObject = _0024TBfJHR.gameObject;
		gameObject.SetActive(_1);
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1942AE0", Offset = "0x193EAE0", Length = "0xC4")]
	private void _0024SboqyB()
	{
		_0024laaQvz = Stage.Hidden;
		_0024DBimSs = false;
		_0024tQSdSv();
		_0024qmAVTv = 0f;
		_0024NEPPsh(0f);
		_0024CpaSyt(_1: false);
		if ((bool)_0024gjPVIx && _0024gjPVIx.enabled)
		{
			_0024gjPVIx.enabled = false;
		}
		_0024pauImA(_1: true);
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x19429B4", Offset = "0x193E9B4", Length = "0x12C")]
	private void _0024CnoydO()
	{
		Vector3 vector = (Vector3)0;
		object obj = 10;
		object obj2 = 0;
		NavMeshHit hit;
		while (true)
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Transform transform = base.transform;
			Vector3 position = transform.position;
			bool flag = obj2 == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
				obj2 = 1;
			}
			float num = (float)vector * wanderRadius;
			vector = num + vector;
			bool flag2 = NavMesh.SamplePosition(vector, out hit, 2f, -1);
			bool flag3 = !flag2;
			object obj4 = !flag3;
			if (obj4 != null)
			{
				break;
			}
			obj--;
			if ((nint)obj == 1)
			{
				return;
			}
		}
		bool flag4 = _0024gjPVIx.SetDestination((Vector3)hit);
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1943160", Offset = "0x193F160", Length = "0x4F0")]
	private unsafe string _0024ioUPWh()
	{
		List<_0024XCVPTZ>.Enumerator enumerator = default;
		object obj = (object)(&enumerator);
		_ = 0;
		_ = 0;
		bool flag = (object)this == null;
		float value = 0f;
		double num2 = default;
		float num = (float)num2;
		List<_0024XCVPTZ>.Enumerator enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
		System.__Canon _Canon3;
		object obj8;
		float num56 = default;
		System.__Canon _Canon4 = default;
		object obj9 = default;
		System.__Canon _Canon5 = default;
		NullReferenceException ex2 = default;
		NullReferenceException ex3;
		nint num3 = default;
		if (!flag)
		{
			Transform transform = base.transform;
			bool flag2 = (object)transform == null;
			value = 0f;
			num = (float)num2;
			enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
			num3 = unchecked((nint)null);
			if (!flag2)
			{
				Vector3 position = transform.position;
				bool flag3 = _0024zuaYzR == null;
				value = 0f;
				num = (float)num2;
				enumerator2 = (List<_0024XCVPTZ>.Enumerator)0;
				num3 = unchecked((nint)null);
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj2 = 0;
					object obj3 = obj2;
					float num4 = eyeHeight;
					// not recovered: Unmanaged memory load: [A1DF48]
					float num5 = num4 * 0f;
					// not recovered: Unmanaged memory load: [v325 @ X8_v12+98]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v327 @ X8_v13+18]
					float num6 = 0f * num5;
					// not recovered: Unmanaged memory load: [v327 @ X8_v13+1C]
					float num7 = 0f * num5;
					// not recovered: Unmanaged memory load: [v327 @ X8_v13+20]
					float num8 = 0f * num5;
					// not recovered: Unmanaged memory load: [3CD5110]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CD5128]
					object obj6 = 0;
					float num9 = touchDistance * touchDistance;
					float num11 = default;
					float num10 = num11 + num7;
					float num12 = (float)num2 + num8;
					List<_0024XCVPTZ>.Enumerator enumerator3 = _0024zuaYzR.GetEnumerator();
					// not recovered: Method not found @3AE3D60
					value = 0f;
					float num13 = 0f;
					object obj7 = 80;
					float num14 = num6;
					System.__Canon _Canon = null;
					double num18 = default;
					float num20 = default;
					float num22 = default;
					float num27 = default;
					float num29 = default;
					float num30 = default;
					float num38 = default;
					double num46 = default;
					while (true)
					{
						float num15 = num13;
						float num16 = num12;
						float num17 = num10;
						while (true)
						{
							System.__Canon _Canon2;
							if (enumerator.MoveNext())
							{
								num = (float)num18 - num16;
								float num19 = num20 - num14;
								float num21 = num22 - num17;
								float num23 = num19 * num19;
								float num24 = num21 * num21;
								float num25 = num23 + num24;
								num11 = num * num;
								num15 = num25 + num11;
								if (!(num15 < num9))
								{
									float num26 = num27 - num14;
									float num28 = num29 - num17;
									num = num30 - num16;
									float num31 = num26 * num26;
									float num32 = num28 * num28;
									float num33 = num31 + num32;
									num11 = num * num;
									num15 = num33 + num11;
									bool flag4 = num15 < num9;
									num16 = num29;
									num14 = num30;
									num8 = num9;
									if (!flag4)
									{
										if ((object)_0024MwWfoP == null)
										{
											NullReferenceException ex = new NullReferenceException();
											_Canon2 = null;
											goto IL_0944;
										}
										Vector3 position2 = _0024MwWfoP.position;
										float num34 = num22 - num11;
										num = (float)num18 - num;
										float num35 = num20 * num20;
										float num36 = num34 * num34;
										float num37 = num35 + num36;
										num11 = num * num;
										num15 = num11 + num37;
										bool flag5 = num15 < num9;
										num16 = num29;
										num17 = num38;
										num14 = num30;
										num8 = num9;
										if (!flag5)
										{
											bool flag6 = (object)_0024MwWfoP == null;
											num17 = num38;
											_Canon2 = null;
											if (flag6)
											{
												goto IL_0944;
											}
											Vector3 position3 = _0024MwWfoP.position;
											float num39 = num29 - num11;
											num = num30 - num;
											float num40 = num27 - num15;
											float num41 = num39 * num39;
											float num42 = num40 * num40;
											float num43 = num42 + num41;
											num11 = num * num;
											num15 = num11 + num43;
											bool flag7 = num15 < num9;
											num16 = num29;
											num17 = num38;
											num14 = num30;
											num8 = num27;
											if (!flag7)
											{
												bool flag8 = (object)_0024MwWfoP == null;
												num17 = num38;
												num8 = num27;
												_Canon2 = null;
												if (flag8)
												{
													goto IL_095a;
												}
												Vector3 position4 = _0024MwWfoP.position;
												float num44 = num38 - num15;
												double num45 = num46 - (double)num;
												float num47 = 0f - num11;
												float num48 = num44 * num44;
												float num49 = num47 * num47;
												float num50 = num48 + num49;
												num11 = (float)num45 * (float)num45;
												num15 = num11 + num50;
												bool flag9 = num15 < num9;
												num = (float)num45;
												num16 = num12;
												num17 = num38;
												num14 = num6;
												num8 = 0f;
												if (!flag9)
												{
													Transform transform2 = base.transform;
													bool flag10 = (object)transform2 == null;
													num = (float)num45;
													enumerator2 = (List<_0024XCVPTZ>.Enumerator)num15;
													num16 = num12;
													num17 = num38;
													num14 = num6;
													num8 = 0f;
													num3 = unchecked((nint)null);
													if (!flag10)
													{
														Vector3 position5 = transform2.position;
														bool flag11 = _0024bBkcZw == null;
														num = (float)num45;
														num16 = num12;
														num17 = num15;
														num14 = num6;
														num8 = 0f;
														_Canon2 = null;
														if (!flag11)
														{
															bool flag12 = ((Dictionary<System.__Canon, float>)(object)_0024bBkcZw).TryGetValue((System.__Canon)null, out value);
															// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
															double num52;
															if (num45 < (double)nearDistance)
															{
																float deltaTime = Time.deltaTime;
																double num51 = (double)nearDistance * 0.5;
																num52 = ((!(num45 < num51)) ? 1.0 : 2.0);
																float num53 = deltaTime * (float)num52;
																num15 = value + num53;
																num2 = 2.0;
															}
															else
															{
																float deltaTime2 = Time.deltaTime;
																float num54 = deltaTime2;
																// not recovered: Unmanaged memory load: [A1DA04]
																float num55 = num54 * 0f;
																num15 = value + num55;
																if (num15 < 0f)
																{
																	num52 = 0.0;
																	num2 = num45;
																	num15 = 0f;
																}
																else
																{
																	num52 = 0.0;
																	num2 = num45;
																}
															}
															bool flag13 = _0024bBkcZw == null;
															value = num15;
															num11 = (float)num52;
															num = (float)num2;
															obj7 = (object)(&value);
															num16 = num12;
															num17 = num15;
															num14 = num6;
															num8 = 0f;
															_Canon2 = null;
															if (!flag13)
															{
																obj7 = obj6;
																((Dictionary<System.__Canon, float>)(object)_0024bBkcZw)[(System.__Canon)null] = num15;
																bool flag14 = !(num15 > num13);
																value = num15;
																num11 = num13;
																num16 = num12;
																num17 = num10;
																num14 = num6;
																num8 = 0f;
																if (!flag14)
																{
																	break;
																}
																continue;
															}
															goto IL_0968;
														}
														goto IL_0976;
													}
													goto IL_0994;
												}
											}
										}
									}
								}
								enumerator2 = (List<_0024XCVPTZ>.Enumerator)num15;
								_Canon3 = null;
								obj8 = 6;
							}
							else
							{
								num = (float)num2;
								enumerator2 = (List<_0024XCVPTZ>.Enumerator)num15;
								_Canon3 = null;
								obj8 = 11;
							}
							// not recovered: Method not found @277284C
							num56 = num13;
							_Canon4 = _Canon;
							obj9 = 0;
							_Canon5 = null;
							ex2 = (NullReferenceException)(&enumerator);
							num3 = unchecked((nint)null);
							ex3 = (NullReferenceException)(&enumerator);
							goto IL_0864;
							IL_095a:
							NullReferenceException ex4 = new NullReferenceException();
							goto IL_0968;
							IL_0976:
							NullReferenceException ex5 = new NullReferenceException();
							enumerator2 = (List<_0024XCVPTZ>.Enumerator)num15;
							num3 = (nint)_Canon2;
							goto IL_0994;
							IL_0968:
							NullReferenceException ex6 = new NullReferenceException();
							goto IL_0976;
							IL_0944:
							NullReferenceException ex7 = new NullReferenceException();
							num8 = num9;
							goto IL_095a;
							IL_0994:
							NullReferenceException ex8 = new NullReferenceException();
							num56 = num13;
							_Canon4 = _Canon;
							obj9 = 0;
							_Canon5 = null;
							ex2 = (NullReferenceException)(&enumerator);
							goto end_IL_0b9a;
						}
						value = num15;
						num11 = num13;
						num13 = num15;
						num14 = num6;
						num8 = 0f;
						_Canon = null;
						continue;
						end_IL_0b9a:
						break;
					}
				}
			}
		}
		ex3 = new NullReferenceException();
		goto IL_09da;
		IL_0c02:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_09da:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex9;
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
			_Canon3 = _Canon5;
		}
		else
		{
			bool flag15 = num3 != 1;
			OutOfMemoryException ex10 = default;
			ex9 = ex10;
			if (flag15)
			{
				goto IL_0c02;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			_Canon3 = (System.__Canon)obj10;
			// not recovered: Method not found @3AE3D80
			_Canon5 = (System.__Canon)obj10;
		}
		// not recovered: Method not found @277284C
		bool flag16 = _Canon3 == null;
		object obj11 = !flag16;
		if (obj11 == null)
		{
			num3 = unchecked((nint)null);
			ex3 = ex2;
			obj8 = 0;
			goto IL_0864;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		num3 = unchecked((nint)null);
		ex9 = ex11;
		goto IL_0c02;
		IL_0864:
		bool flag17 = obj9 == null;
		object obj12 = !flag17;
		if (obj12 != null)
		{
			goto IL_09da;
		}
		string result2;
		if ((nint)obj8 != 11)
		{
			bool flag18 = obj8 == null;
			object obj13 = !flag18;
			result2 = (string)(object)_Canon3;
			if (obj13 != null)
			{
				goto IL_0bb7;
			}
		}
		result2 = (string)(object)((num56 < stayTime) ? null : _Canon4);
		goto IL_0bb7;
		IL_0bb7:
		return result2;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1943650", Offset = "0x193F650", Length = "0xF8")]
	private unsafe bool _0024lPrlJC()
	{
		object obj = default;
		bool flag4 = default;
		NullReferenceException ex = default;
		bool flag5;
		Dictionary<System.__Canon, float>.Enumerator enumerator4;
		NullReferenceException ex2;
		nint num = default;
		if (_0024bBkcZw != null)
		{
			Dictionary<System.__Canon, float>.Enumerator enumerator = ((Dictionary<System.__Canon, float>)(object)_0024bBkcZw).GetEnumerator();
			Dictionary<System.__Canon, float>.Enumerator enumerator2 = (Dictionary<System.__Canon, float>.Enumerator)0;
			bool flag;
			Dictionary<System.__Canon, float>.Enumerator enumerator3 = default;
			bool flag3;
			Dictionary<System.__Canon, float>.Enumerator enumerator5 = default;
			do
			{
				flag = enumerator3.MoveNext();
				bool flag2 = !flag;
				enumerator4 = enumerator2;
				if (flag2)
				{
					break;
				}
				flag3 = enumerator5 <= (object)0;
				enumerator4 = enumerator5;
				enumerator2 = enumerator5;
			}
			while (flag3);
			// not recovered: Method not found @27AFA94
			obj = 0;
			flag4 = false;
			ex = (NullReferenceException)(&enumerator3);
			flag5 = flag;
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator3);
			goto IL_00aa;
		}
		ex2 = new NullReferenceException();
		enumerator4 = (Dictionary<System.__Canon, float>.Enumerator)0;
		goto IL_00ee;
		IL_00ee:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			flag5 = flag4;
		}
		else
		{
			bool flag6 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag6)
			{
				goto IL_021f;
			}
			// not recovered: Method not found @3AE3D70
			object obj2 = default;
			flag5 = (byte)(int)obj2 != 0;
			// not recovered: Method not found @3AE3D80
			flag4 = (byte)(int)obj2 != 0;
		}
		// not recovered: Method not found @27AFA94
		bool flag7 = !flag5;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag7)
		{
			goto IL_00aa;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		ex3 = ex5;
		num = unchecked((nint)null);
		goto IL_021f;
		IL_021f:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_00aa:
		bool flag8 = obj == null;
		object obj3 = !flag8;
		if (obj3 == null)
		{
			return flag5;
		}
		goto IL_00ee;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1943748", Offset = "0x193F748", Length = "0x364")]
	private unsafe bool _0024WCUCuK()
	{
		bool flag = _0024zuaYzR == null;
		RaycastHit raycastHit = (RaycastHit)0;
		object obj = 66646016;
		object obj2 = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		List<_0024XCVPTZ>.Enumerator enumerator2 = default;
		object obj3;
		object obj4 = default;
		object obj5;
		object obj6 = default;
		object obj7;
		object obj8 = default;
		float num;
		float num2 = default;
		Vector3 vector;
		Vector3 vector2 = default;
		int num3;
		int num4 = default;
		object obj9;
		object obj10 = default;
		object obj11;
		object obj12 = default;
		object obj13;
		object obj14 = default;
		object obj15;
		object obj16 = default;
		object obj17;
		object obj18 = default;
		object obj19;
		object obj20 = default;
		object obj21;
		object obj22 = default;
		object obj23;
		object obj24 = default;
		Vector3 vector3;
		Vector3 vector4 = default;
		object obj25;
		object obj26 = default;
		object obj27;
		object obj28 = default;
		object obj29;
		object obj30 = default;
		object obj31;
		object obj32 = default;
		object obj33;
		object obj34 = default;
		object obj35;
		QueryTriggerInteraction queryTriggerInteraction2;
		bool result;
		object obj60 = default;
		object obj61 = default;
		NullReferenceException ex = default;
		nint num9 = default;
		NullReferenceException ex2;
		if (!flag)
		{
			List<_0024XCVPTZ>.Enumerator enumerator = _0024zuaYzR.GetEnumerator();
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [3CD47E8]
			obj = 0;
			obj2 = 0;
			// not recovered: Unmanaged memory load: [A1DB54]
			raycastHit = (RaycastHit)0;
			queryTriggerInteraction = (QueryTriggerInteraction)80;
			bool flag2;
			Vector3 vector5;
			object obj36 = default;
			object obj37 = default;
			Vector3 vector6 = default;
			object obj44 = default;
			object obj45 = default;
			object obj46 = default;
			while (true)
			{
				flag2 = enumerator2.MoveNext();
				bool flag3 = !flag2;
				obj3 = obj4;
				obj5 = obj6;
				obj7 = obj8;
				num = num2;
				vector = vector2;
				num3 = num4;
				obj9 = obj10;
				obj11 = obj12;
				obj13 = obj14;
				obj15 = obj16;
				obj17 = obj18;
				obj19 = obj20;
				obj21 = obj22;
				obj23 = obj24;
				vector3 = vector4;
				obj25 = obj26;
				obj27 = obj28;
				obj29 = obj30;
				obj31 = obj32;
				obj33 = obj34;
				obj35 = obj2;
				vector5 = (Vector3)raycastHit;
				queryTriggerInteraction2 = queryTriggerInteraction;
				if (flag3)
				{
					break;
				}
				if ((object)_0024MwWfoP != null)
				{
					Vector3 position = _0024MwWfoP.position;
					obj22 = obj18 - obj36;
					obj20 = obj10 - obj37;
					object obj38 = vector6 - vector6;
					object obj39 = obj22 * obj22;
					object obj40 = obj38 * obj38;
					object obj41 = obj40 + obj39;
					object obj42 = obj20 * obj20;
					obj24 = obj42 + obj41;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					object obj43 = obj42 - 1109393408;
					bool flag4 = obj43 == null;
					obj12 = !flag4;
					bool flag5 = (nint)obj42 > 1109393408;
					obj14 = obj42;
					obj16 = obj38;
					obj18 = obj42;
					vector4 = vector6;
					obj26 = obj44;
					obj28 = obj45;
					obj30 = obj46;
					obj32 = obj37;
					obj34 = obj36;
					raycastHit = (RaycastHit)1109393408;
					if (flag5)
					{
						continue;
					}
					object obj47 = obj46 * obj46;
					object obj48 = obj45 * obj45;
					object obj49 = obj47 + obj48;
					object obj50 = obj44 * obj44;
					object obj51 = obj50 + obj49;
					object obj52 = obj51 * obj24;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1D700]
					bool flag6 = (nint)obj52 < 0;
					obj11 = obj12;
					if (!flag6)
					{
						object obj53 = obj45 * obj22;
						object obj54 = obj46 * obj38;
						object obj55 = obj54 + obj53;
						obj10 = obj44 * obj20;
						object obj56 = obj10 + obj55;
						double num5 = (double)obj56 / (double)obj52;
						bool flag7 = num5 < -1.0;
						double num6 = -1.0;
						if (!flag7)
						{
							bool flag8 = !(num5 > 1.0);
							num6 = num5;
							if (!flag8)
							{
								num6 = 1.0;
							}
						}
						// not recovered: Method not found @3AE3DF0
						double num7 = num6;
						// not recovered: Unmanaged memory load: [A1DB54]
						raycastHit = (RaycastHit)(num7 * 0);
						object obj57 = raycastHit - 1112014848;
						bool flag9 = obj57 == null;
						obj11 = !flag9;
						bool flag10 = raycastHit > (object)1112014848;
						obj12 = obj11;
						obj14 = obj42;
						obj16 = obj38;
						obj18 = 1112014848;
						vector4 = vector6;
						obj26 = obj44;
						obj28 = obj45;
						obj30 = obj46;
						obj32 = obj37;
						obj34 = obj36;
						if (flag10)
						{
							continue;
						}
					}
					num3 = (int)sightLayers;
					bool flag11 = obj2 == null;
					object obj58 = !flag11;
					if (obj58 == null)
					{
						obj2 = 1;
					}
					vector = (Vector3)(obj38 / obj42);
					float num8 = (float)obj42;
					// not recovered: Unmanaged memory load: [A1DE54]
					num = num8 + 0f;
					obj7 = obj22 / obj42;
					obj5 = obj20 / obj42;
					bool flag12 = Physics.Raycast(vector6, vector, out var _, num, num3, QueryTriggerInteraction.Ignore);
					bool flag13 = !flag12;
					object obj59 = !flag13;
					obj3 = 0;
					obj9 = obj37;
					obj13 = obj42;
					obj15 = obj38;
					obj17 = obj36;
					obj19 = obj20;
					obj21 = obj22;
					obj23 = obj24;
					vector3 = vector6;
					obj25 = obj44;
					obj27 = obj45;
					obj29 = obj46;
					obj31 = obj37;
					obj33 = obj36;
					obj35 = obj2;
					vector5 = vector6;
					queryTriggerInteraction2 = QueryTriggerInteraction.Ignore;
					obj4 = 0;
					obj6 = obj5;
					obj8 = obj7;
					num2 = num;
					vector2 = vector;
					num4 = num3;
					obj10 = obj37;
					obj12 = obj11;
					obj14 = obj42;
					obj16 = obj38;
					obj18 = obj36;
					vector4 = vector6;
					obj26 = obj44;
					obj28 = obj45;
					obj30 = obj46;
					obj32 = obj37;
					obj34 = obj36;
					raycastHit = (RaycastHit)vector6;
					queryTriggerInteraction = QueryTriggerInteraction.Ignore;
					if (obj59 == null)
					{
						break;
					}
					continue;
				}
				goto IL_044a;
			}
			// not recovered: Method not found @277284C
			result = flag2;
			obj60 = 0;
			raycastHit = (RaycastHit)vector5;
			obj61 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num9 = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_036d;
		}
		goto IL_047e;
		IL_048c:
		// not recovered: Method not found @186C100
		object obj62;
		OutOfMemoryException ex3;
		if (num9 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj60 = 1;
			obj62 = obj61;
		}
		else
		{
			bool flag14 = num9 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag14)
			{
				goto IL_09db;
			}
			// not recovered: Method not found @3AE3D70
			object obj63 = default;
			obj62 = obj63;
			// not recovered: Method not found @3AE3D80
			obj61 = obj63;
		}
		// not recovered: Method not found @277284C
		bool flag15 = obj62 == null;
		object obj64 = !flag15;
		if (obj64 == null)
		{
			obj3 = obj4;
			obj5 = obj6;
			obj7 = obj8;
			num = num2;
			vector = vector2;
			num3 = num4;
			obj9 = obj10;
			obj11 = obj12;
			obj13 = obj14;
			obj15 = obj16;
			obj17 = obj18;
			obj19 = obj20;
			obj21 = obj22;
			obj23 = obj24;
			vector3 = vector4;
			obj25 = obj26;
			obj27 = obj28;
			obj29 = obj30;
			obj31 = obj32;
			obj33 = obj34;
			result = false;
			obj35 = obj2;
			queryTriggerInteraction2 = queryTriggerInteraction;
			num9 = unchecked((nint)null);
			ex2 = ex;
			goto IL_036d;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num9 = unchecked((nint)null);
		ex3 = ex5;
		goto IL_09db;
		IL_09db:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_036d:
		bool flag16 = obj60 == null;
		object obj65 = !flag16;
		obj4 = obj3;
		obj6 = obj5;
		obj8 = obj7;
		num2 = num;
		vector2 = vector;
		num4 = num3;
		obj10 = obj9;
		obj12 = obj11;
		obj14 = obj13;
		obj16 = obj15;
		obj18 = obj17;
		obj20 = obj19;
		obj22 = obj21;
		obj24 = obj23;
		vector4 = vector3;
		obj26 = obj25;
		obj28 = obj27;
		obj30 = obj29;
		obj32 = obj31;
		obj34 = obj33;
		obj2 = obj35;
		queryTriggerInteraction = queryTriggerInteraction2;
		if (obj65 == null)
		{
			return result;
		}
		goto IL_048c;
		IL_044a:
		NullReferenceException ex6 = new NullReferenceException();
		obj60 = 0;
		obj61 = 0;
		ex = (NullReferenceException)(&enumerator2);
		num9 = unchecked((nint)null);
		goto IL_047e;
		IL_047e:
		ex2 = new NullReferenceException();
		goto IL_048c;
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1943AAC", Offset = "0x193FAAC", Length = "0x12C")]
	private void Update()
	{
		if (~(_0024DBimSs ? 1u : 0u) == 0)
		{
			_0024tQSdSv();
		}
		bool flag = _0024RNniif;
		if (_0024sBBowS != flag)
		{
			_0024sBBowS = flag;
			if (_0024laaQvz != Stage.Hidden)
			{
				_0024SboqyB();
			}
		}
		if (flag)
		{
			if (_0024laaQvz != Stage.Walking)
			{
				return;
			}
			_0024sziHoG();
			bool flag2 = _0024bgDiNE == Mood.Walk;
			object obj = !flag2;
			if (obj == null)
			{
				bool pathPending = _0024gjPVIx.pathPending;
				bool flag3 = !pathPending;
				object obj2 = !flag3;
				if (obj2 == null)
				{
					float remainingDistance = _0024gjPVIx.remainingDistance;
					// not recovered: Unmanaged memory load: [A1D90C]
					if (remainingDistance < 0f)
					{
						_0024CnoydO();
					}
				}
			}
			float deltaTime = Time.deltaTime;
			if (_0024bgDiNE != Mood.Walk)
			{
				Quaternion quaternion = _0024YpJxXB();
			}
			else
			{
				Quaternion quaternion2 = _0024OYIfeH();
			}
			_0024uUODvO(deltaTime, (Quaternion)deltaTime);
		}
		else if (_0024laaQvz != Stage.Hidden)
		{
			_0024odvgcx();
		}
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1944AA0", Offset = "0x1940AA0", Length = "0x2E8")]
	private void LateUpdate()
	{
		if (~(_0024DBimSs ? 1u : 0u) == 0)
		{
			float time = Time.time;
			Transform[] array = _0024wvjFdN;
			if (_0024wvjFdN == null)
			{
				goto IL_0450;
			}
			float num = time * twitchSpeed;
			float y = num + 10f;
			float num2 = num + 20f;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			nint num4 = default;
			nint num3 = num4;
			object obj = 5;
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [A1D74C]
			Quaternion quaternion = (Quaternion)0;
			float num5 = default;
			object obj11 = default;
			Vector3 euler = default;
			while (true)
			{
				object obj3 = obj - 4;
				bool flag = (nint)obj3 >= array.Length;
				num4 = num3;
				if (flag)
				{
					break;
				}
				bool flag2 = (nint)obj3 < array.Length;
				object obj4 = !flag2;
				if (obj4 == null)
				{
					bool flag3 = obj2 == null;
					object obj5 = !flag3;
					if (obj5 == null)
					{
						obj2 = 1;
					}
					// not recovered: Unmanaged memory load: [v241 @ X8_v9 (UnityEngine.Transform[])+v202 @ X23_v5*8]
					bool flag4 = (UnityEngine.Object)0;
					bool flag5 = !flag4;
					num5 = num5;
					num4 = unchecked((nint)null);
					if (flag5)
					{
						goto IL_0406;
					}
					object obj6 = obj - 4;
					// not recovered: Unmanaged memory load: [A1DA90]
					object obj7 = obj6 * 0;
					float x = (float)obj7 + _0024DKVAdj;
					float num6 = Mathf.PerlinNoise(x, num);
					// not recovered: Unmanaged memory load: [A1DC28]
					object obj8 = obj6 * 0;
					float x2 = (float)obj8 + _0024DKVAdj;
					float num7 = Mathf.PerlinNoise(x2, y);
					// not recovered: Unmanaged memory load: [A1D74C]
					object obj9 = obj6 * 0;
					float x3 = (float)obj9 + _0024DKVAdj;
					float num8 = Mathf.PerlinNoise(x3, num2);
					Transform[] array2 = _0024wvjFdN;
					bool flag6 = _0024wvjFdN == null;
					num4 = unchecked((nint)null);
					if (!flag6)
					{
						bool flag7 = (nint)obj3 < array2.Length;
						object obj10 = !flag7;
						if (obj10 != null)
						{
							goto IL_04d9;
						}
						// not recovered: Unmanaged memory load: [v334 @ X8_v15 (UnityEngine.Transform[])+v202 @ X23_v5*8]
						bool flag8 = (nint)0 == 0;
						num4 = unchecked((nint)null);
						if (!flag8)
						{
							float num9 = num6 + 191f;
							float num10 = num8 + -0.5f;
							float num11 = num9 + num9;
							float num12 = num10 + num10;
							// not recovered: Unmanaged memory load: [v334 @ X8_v15 (UnityEngine.Transform[])+v202 @ X23_v5*8]
							Quaternion localRotation = ((Transform)0).localRotation;
							float num13 = num11 * (float)obj11;
							float num14 = num12 * twitchAngle;
							float num15 = num13 * num2;
							float num16 = num14;
							// not recovered: Unmanaged memory load: [A1DFD0]
							float num17 = num16 * 0f;
							Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
							float num18 = num5 * num17;
							float num19 = num10 * num5;
							float num20 = num5 * num5;
							float num21 = num10 * num17;
							float num22 = num18 + num19;
							float num23 = num9 * num2;
							double num24 = -0.5 * (double)num15;
							double num25 = -0.5 * (double)num2;
							float num26 = num20 - num21;
							float num27 = num9 * num15;
							float num28 = num23 + num22;
							float num29 = num26 - num27;
							quaternion = (Quaternion)((double)num28 - num24);
							num5 = num29 - (float)num25;
							// not recovered: Unmanaged memory load: [v334 @ X8_v15 (UnityEngine.Transform[])+v202 @ X23_v5*8]
							((Transform)0).localRotation = quaternion;
							euler = (Vector3)num15;
							num4 = unchecked((nint)null);
							goto IL_0406;
						}
					}
					goto IL_0450;
				}
				goto IL_04d9;
				IL_04d9:
				throw new IndexOutOfRangeException();
				IL_0406:
				array = _0024wvjFdN;
				obj++;
				bool flag9 = _0024wvjFdN == null;
				object obj12 = !flag9;
				num3 = num4;
				if (obj12 != null)
				{
					continue;
				}
				goto IL_0450;
			}
		}
		if (_0024RNniif && _0024laaQvz != Stage.Hidden)
		{
			float time2 = Time.time;
			if (!(time2 < _0024rBiAzq))
			{
				_0024pauImA(_1: false);
			}
		}
		return;
		IL_0450:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x19448AC", Offset = "0x19408AC", Length = "0x1F4")]
	private unsafe Quaternion _0024OYIfeH()
	{
		if ((object)_0024gjPVIx != null)
		{
			bool flag = _0024gjPVIx.enabled;
			object obj;
			object obj5 = default;
			if (flag)
			{
				if ((object)_0024gjPVIx == null)
				{
					goto IL_0138;
				}
				Vector3 velocity = _0024gjPVIx.velocity;
				object obj2 = default;
				obj = obj2;
				flag = (byte)(int)velocity != 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v53 @ X8_v22+98]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v54 @ X8_v23+8]
				obj = 0;
			}
			object obj6 = obj5 * obj5;
			object obj7 = obj * obj;
			object obj8 = obj6 + obj7;
			// not recovered: Unmanaged memory load: [A1DBB4]
			bool flag2 = (nint)obj8 <= 0;
			Quaternion result = (Quaternion)flag;
			if (!flag2)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				object obj9 = default;
				if ((nint)obj9 > 0)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				}
				Vector3 forward = default;
				Vector3 upwards = default;
				Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
				float deltaTime = Time.deltaTime;
				float num = deltaTime * -6f;
				// not recovered: Method not found @3AE3DA0
				float num2 = 1f - num;
				Quaternion b = default;
				result = Quaternion.Internal_Slerp(in *(Quaternion*)(&forward), in b, num2);
				_0024YCZpLh = (Quaternion)num2;
				_ = 1.0;
			}
			return result;
		}
		goto IL_0138;
		IL_0138:
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1943F24", Offset = "0x193FF24", Length = "0x1E8")]
	private void _0024sziHoG()
	{
		bool flag = _0024bgDiNE == Mood.Walk;
		object obj = !flag;
		if (obj == null)
		{
			float num = _0024tqkpUm * walkSpeed;
			float num2 = _0024xHsfmm;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num3 = num2 + 0f;
			float speed = num3 * num;
			_0024gjPVIx.speed = speed;
			_0024gjPVIx.acceleration = 14f;
		}
		float time = Time.time;
		if (!(time < _0024XSQqAv))
		{
			if (_0024bgDiNE != Mood.Walk)
			{
				_0024bgDiNE = Mood.Walk;
				float time2 = Time.time;
				Vector2 vector = walkTime;
				// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+8C]
				float num4 = UnityEngine.Random.Range((float)vector, 0f);
				float num5 = time2 + num4;
				_0024XSQqAv = num5;
				// not recovered: Unmanaged memory load: [A1DF48]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [A1D994]
				float num7 = UnityEngine.Random.Range(num6, 0f);
				_0024tqkpUm = num7;
				_0024gjPVIx.isStopped = false;
				_0024CnoydO();
				return;
			}
			float value = UnityEngine.Random.value;
			Mood mood = ((!(value < standChance)) ? Mood.Sit : Mood.Stand);
			_0024bgDiNE = mood;
			float time3 = Time.time;
			Vector2 vector2 = idleTime;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+94]
			float num8 = UnityEngine.Random.Range((float)vector2, 0f);
			float num9 = time3 + num8;
			_0024XSQqAv = num9;
			_0024gjPVIx.isStopped = true;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v209 @ X8_v10+98]
			object obj4 = 0;
			_0024gjPVIx.velocity = (Vector3)obj4;
			Quaternion rotation = _0024MwWfoP.rotation;
			object obj5 = this + 632;
			_0024dEJdiv = (Quaternion)obj4;
			// not recovered: Unmanaged memory load: [v114 @ X8_v11+4]
			_ = 0;
			// not recovered: Unmanaged memory load: [v114 @ X8_v11+8]
			_ = 0;
			// not recovered: Unmanaged memory load: [A1DF18]
			_ = 0;
			_0024gjkIiC = null;
			// not recovered: Method not found @1833880
			float time4 = Time.time;
			// not recovered: Unmanaged memory load: [A1DE08]
			nint num10 = 0;
			// not recovered: Unmanaged memory load: [A1D994]
			float num11 = UnityEngine.Random.Range(num10, 0f);
			float num12 = time4 + num11;
			_0024icxJjF = num12;
			float time5 = Time.time;
			float num13 = UnityEngine.Random.Range(1.5f, 4f);
			float num14 = time5 + num13;
			_0024llgKtP = num14;
		}
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x194410C", Offset = "0x194010C", Length = "0x7A0")]
	private unsafe Quaternion _0024YpJxXB()
	{
		bool flag = (object)_0024MwWfoP == null;
		double num2 = default;
		double num = num2;
		_0024XCVPTZ obj = (_0024XCVPTZ)0;
		float num3 = default;
		_0024XCVPTZ obj2 = default;
		object obj3 = default;
		float num9;
		object obj6 = default;
		object obj7 = default;
		Vector3 euler = default;
		object obj8;
		NullReferenceException ex;
		nint num8 = default;
		float num4 = default;
		if (!flag)
		{
			Vector3 position = _0024MwWfoP.position;
			float time = Time.time;
			bool flag2 = time < _0024icxJjF;
			num3 = num4;
			obj2 = (_0024XCVPTZ)0;
			if (flag2)
			{
				goto IL_0a35;
			}
			float time2 = Time.time;
			// not recovered: Unmanaged memory load: [A1D994]
			float num5 = UnityEngine.Random.Range(0f, 4f);
			float num6 = time2 + num5;
			_0024icxJjF = num6;
			float value = UnityEngine.Random.value;
			bool flag3 = (double)value < 0.25;
			num = 0.25;
			obj = (_0024XCVPTZ)18.0;
			if (!flag3)
			{
				float num7 = UnityEngine.Random.Range(2.5f, 5f);
				num = 5.0;
				obj = (_0024XCVPTZ)num7;
			}
			obj3 = this + 632;
			_0024ExLoai = (float)obj;
			_0024gjkIiC = null;
			// not recovered: Method not found @1833880
			bool flag4 = _0024zuaYzR == null;
			num3 = num4;
			obj2 = (_0024XCVPTZ)0;
			num8 = unchecked((nint)null);
			if (!flag4)
			{
				List<_0024XCVPTZ>.Enumerator enumerator = _0024zuaYzR.GetEnumerator();
				// not recovered: Method not found @3AE3D60
				num9 = num4;
				double num10 = 15.0;
				List<_0024XCVPTZ>.Enumerator enumerator2 = default;
				double num12 = default;
				object obj5 = default;
				while (enumerator2.MoveNext())
				{
					double num11 = num12 - (double)num4;
					double num13 = 0.0 - num2;
					object obj4 = obj5 * obj5;
					double num14 = num13 * num13;
					double num15 = (double)obj4 + num14;
					num = num11 * num11;
					obj = (_0024XCVPTZ)(num + num15);
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag5 = !(num12 < num10);
					num9 = (float)num11;
					if (!flag5)
					{
						obj3 = 0;
						// not recovered: Method not found @1833880
						num9 = (float)num11;
						num10 = num12;
					}
				}
				// not recovered: Method not found @277284C
				obj6 = 0;
				obj7 = 0;
				euler = (Vector3)(&enumerator2);
				obj8 = 7;
				num3 = num4;
				obj2 = (_0024XCVPTZ)0;
				num8 = unchecked((nint)null);
				ex = (NullReferenceException)(&enumerator2);
				goto IL_0ddf;
			}
		}
		ex = new NullReferenceException();
		goto IL_090c;
		IL_0a35:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj9 = 0;
		Vector3 upwards = default;
		if (_0024gjkIiC != null && _0024Xsnffb(_0024gjkIiC, out var _))
		{
			object obj11 = default;
			object obj10 = (object)(&obj11);
			// not recovered: Unmanaged memory load: [v518 @ X8_v41+FF]
			object obj12 = 0 - obj2;
			object obj13 = default;
			float num16 = (float)obj13 - num3;
			object obj14 = obj12 * obj12;
			float num17 = num16 * num16;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num18 = (float)obj14 + num17;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (num18 > 0f)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DBB4]
				nint num19 = 0;
				// not recovered: Unmanaged memory load: [A1DF8C]
				if (num19 > 0)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj15 = obj9;
					// not recovered: Unmanaged memory load: [v925 @ X8_v52+98]
					object obj16 = 0;
				}
				else
				{
					object obj17 = obj9;
					// not recovered: Unmanaged memory load: [v928 @ X8_v50+98]
					object obj16 = 0;
				}
				Quaternion quaternion = Quaternion.Internal_LookRotation(in euler, in upwards);
				// not recovered: Unmanaged memory load: [v376 @ X8_v49+20]
				_0024dEJdiv = (Quaternion)0;
				// not recovered: Unmanaged memory load: [v376 @ X8_v49+18]
				int num36 = 0;
				// not recovered: Unmanaged memory load: [v376 @ X8_v49+18]
				upwards = (Vector3)0;
			}
		}
		object obj18 = obj9;
		// not recovered: Unmanaged memory load: [v420 @ X8_v12+98]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v426 @ X8_v13+50]
		object obj20 = 0;
		Quaternion quaternion2 = _0024dEJdiv;
		// not recovered: Unmanaged memory load: [v426 @ X8_v13+48]
		Vector3 vector = quaternion2 * (Vector3)0;
		object obj21 = obj9;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v447 @ X8_v14+98]
		object obj23 = 0;
		object obj24 = obj22;
		// not recovered: Unmanaged memory load: [v454 @ X9_v8+98]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+18]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+18]
		object obj26 = num20 * 0;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+1C]
		nint num21 = 0;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+1C]
		object obj27 = num21 * 0;
		object obj28 = obj26 + obj27;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
		nint num22 = 0;
		// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
		object obj29 = num22 * 0;
		object obj30 = obj29 + obj28;
		object obj31 = obj25;
		bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+288]
		object obj32 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+284]
		object obj33 = 0;
		Quaternion quaternion3 = _0024dEJdiv;
		if (!flag6)
		{
			Quaternion quaternion4 = _0024dEJdiv;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+18]
			object obj34 = quaternion4 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+284]
			nint num23 = 0;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+1C]
			obj31 = num23 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+288]
			nint num24 = 0;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
			obj20 = num24 * 0;
			object obj35 = obj34 + obj31;
			object obj36 = obj20 + obj35;
			object obj37 = obj36 / obj30;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+18]
			object obj38 = 0 * obj37;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+1C]
			object obj39 = 0 * obj37;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
			object obj40 = 0 * obj37;
			quaternion3 = (Quaternion)(_0024dEJdiv - obj38);
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+284]
			obj33 = 0 - obj39;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+288]
			obj32 = 0 - obj40;
		}
		object obj41 = quaternion3 * quaternion3;
		object obj42 = obj33 * obj33;
		object obj43 = obj41 + obj42;
		object obj44 = obj32 * obj32;
		object obj45 = obj43 + obj44;
		// not recovered: Unmanaged memory load: [A1DFD4]
		bool flag7 = (nint)obj45 <= 0;
		Quaternion result = (Quaternion)vector;
		if (!flag7)
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			object obj48;
			if ((nint)obj45 > 0)
			{
				object obj46 = obj9;
				// not recovered: Unmanaged memory load: [v933 @ X8_v38+98]
				object obj47 = 0;
				obj48 = obj33 / obj45;
			}
			else
			{
				object obj49 = obj9;
				// not recovered: Unmanaged memory load: [v937 @ X8_v36+98]
				object obj47 = 0;
				// not recovered: Unmanaged memory load: [v977 @ X8_v23+4]
				obj48 = 0;
			}
			result = Quaternion.Internal_LookRotation(in euler, in upwards);
			Quaternion quaternion5 = _0024YCZpLh;
			// not recovered: Unmanaged memory load: [v977 @ X8_v23+20]
			object obj50 = quaternion5 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
			nint num25 = 0;
			// not recovered: Unmanaged memory load: [v977 @ X8_v23+18]
			object obj51 = num25 * 0;
			object obj52 = obj50 + obj51;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
			object obj53 = 0 * obj48;
			object obj54 = obj53 + obj52;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1F0]
			nint num26 = 0;
			// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
			object obj55 = num26 * 0;
			object obj56 = obj55 + obj54;
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			// not recovered: Unmanaged memory load: [A1DE58]
			if ((nint)obj56 <= 0)
			{
				// not recovered: Method not found @3AE3DB0
				object obj57 = obj56 + obj56;
				// not recovered: Unmanaged memory load: [A1DB54]
				object obj58 = obj57 * 0;
				if ((nint)obj58 > 1116471296)
				{
					// not recovered: Unmanaged memory load: [A1DF8C]
					if ((nint)obj45 > 0)
					{
						object obj59 = obj9;
						// not recovered: Unmanaged memory load: [v1139 @ X8_v33+98]
						object obj60 = 0;
						object obj61 = obj33 / obj45;
					}
					else
					{
						object obj62 = obj9;
						// not recovered: Unmanaged memory load: [v1143 @ X8_v31+98]
						object obj60 = 0;
						// not recovered: Unmanaged memory load: [v640 @ X8_v30+4]
						object obj61 = 0;
					}
					Quaternion quaternion6 = Quaternion.Internal_LookRotation(in euler, in upwards);
					float deltaTime = Time.deltaTime;
					float num27 = deltaTime * -1.5f;
					// not recovered: Method not found @3AE3DA0
					float num28 = 1f - num27;
					Quaternion b = default;
					result = Quaternion.Internal_Slerp(in *(Quaternion*)(&euler), in b, num28);
					_0024YCZpLh = (Quaternion)num28;
					double num37 = 1.0;
					// not recovered: Unmanaged memory load: [v453 @ X8_v15+20]
					int num38 = 0;
				}
			}
		}
		goto IL_0a93;
		IL_0a93:
		return result;
		IL_090c:
		// not recovered: Method not found @186C100
		object obj63;
		OutOfMemoryException ex2;
		if (num8 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
			obj63 = obj7;
		}
		else
		{
			bool flag8 = num8 != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag8)
			{
				goto IL_0dbc;
			}
			// not recovered: Method not found @3AE3D70
			object obj64 = default;
			obj63 = obj64;
			// not recovered: Method not found @3AE3D80
			obj7 = obj64;
		}
		// not recovered: Method not found @277284C
		bool flag9 = obj63 == null;
		object obj65 = !flag9;
		if (obj65 == null)
		{
			num9 = num4;
			obj8 = 0;
			num8 = unchecked((nint)null);
			ex = (NullReferenceException)euler;
			goto IL_0ddf;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		ex2 = ex4;
		num8 = unchecked((nint)null);
		goto IL_0dbc;
		IL_0ddf:
		bool flag10 = obj6 == null;
		object obj66 = !flag10;
		num4 = num9;
		if (obj66 != null)
		{
			goto IL_090c;
		}
		if ((nint)obj8 != 7)
		{
			bool flag11 = obj8 == null;
			object obj67 = !flag11;
			result = (Quaternion)ex;
			if (obj67 != null)
			{
				goto IL_0a93;
			}
		}
		if (obj3 != null)
		{
			float value2 = UnityEngine.Random.value;
			// not recovered: Unmanaged memory load: [A1DF3C]
			if (value2 > 0f)
			{
				obj3 = 0;
				// not recovered: Method not found @1833880
			}
			bool flag12 = obj3 == null;
			object obj68 = !flag12;
			num4 = num9;
			if (obj68 != null)
			{
				goto IL_0a35;
			}
		}
		float num29 = UnityEngine.Random.Range(-15f, 20f);
		float num30 = UnityEngine.Random.Range(-100f, 100f);
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		float num31 = num29 * num30;
		Quaternion quaternion7 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		float num32 = num29 * num31;
		object obj70 = default;
		object obj69 = _0024YCZpLh * obj70;
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		float num33 = num32 + (float)obj69;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		float num34 = 0f * num9;
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		num4 = num33 + num34;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj71 = obj70 * obj69;
		float num35 = num4 - (float)obj71;
		_0024dEJdiv = (Quaternion)num35;
		goto IL_0a35;
		IL_0dbc:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		Quaternion result2 = default;
		return result2;
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1941818", Offset = "0x193D818", Length = "0x116C")]
	private void _0024uUODvO(float _1, Quaternion _2)
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		bool flag = _0024gjPVIx.enabled;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		double num;
		double num2 = default;
		float num3;
		if (flag)
		{
			Vector3 velocity = _0024gjPVIx.velocity;
			num = num2;
			num3 = _1;
			int num4 = 0;
		}
		else
		{
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v562 @ X8_v90+98]
			object obj3 = 0;
			num3 = (float)obj3;
			// not recovered: Unmanaged memory load: [v563 @ X8_v91+8]
			num = 0.0;
			int num4 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj4 = 0;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		double num5 = (double)walkSpeed * 0.5;
		double num6 = num5;
		// not recovered: Unmanaged memory load: [A1DDC8]
		if (num6 < 0.0)
		{
			// not recovered: Unmanaged memory load: [A1DDC8]
			num5 = 0.0;
		}
		Vector3 vector = default;
		double num7 = (double)vector / num5;
		bool flag2 = num7 < 0.0;
		double num8 = 0.0;
		if (!flag2)
		{
			bool flag3 = !(num7 > 1.0);
			num8 = num7;
			if (!flag3)
			{
				num8 = 1.0;
			}
		}
		double num9 = (double)vector * 3.0;
		double num10 = num9 + 1.5;
		double num11 = num10 * (double)_1;
		double num12 = num11 + (double)_0024DxAjez;
		_0024DxAjez = (float)num12;
		object obj5;
		bool flag4;
		if (_0024laaQvz == Stage.Walking)
		{
			if (_0024bgDiNE != Mood.Sit)
			{
				if (_0024bgDiNE == Mood.Stand)
				{
					obj5 = this + 160;
					flag4 = false;
				}
				else
				{
					bool flag5 = _0024bgDiNE == Mood.Walk;
					obj5 = this + 120;
					flag4 = flag5;
				}
			}
			else
			{
				obj5 = this + 156;
				flag4 = false;
			}
		}
		else
		{
			obj5 = this + 120;
			flag4 = true;
		}
		double num13 = (double)obj5;
		bool flag6 = _1 < 0f;
		object obj6 = !flag6;
		bool flag7 = _1 == 0f;
		object obj7 = ~obj6;
		object obj8 = obj7 | flag7;
		if (obj8 == null)
		{
			bool flag8 = _0024vhRvkd < 0f;
			object obj9 = !flag8;
			bool flag9 = _0024vhRvkd == 0f;
			object obj10 = ~obj9;
			object obj11 = obj10 | flag9;
			if (obj11 == null)
			{
				float num14 = _1 * -3f;
				// not recovered: Method not found @3AE3DA0
				double num15 = 1.0 - (double)num14;
				bool flag10 = num15 < 0.0;
				double num16 = 0.0;
				if (!flag10)
				{
					bool flag11 = !(num15 > 1.0);
					num16 = num15;
					if (!flag11)
					{
						num16 = 1.0;
					}
				}
				double num17 = num13 - (double)_0024vhRvkd;
				double num18 = num17 * num16;
				num13 = (double)_0024vhRvkd + num18;
			}
		}
		_0024vhRvkd = (float)num13;
		bool flag12 = _0024laaQvz != Stage.Walking;
		double num19 = 0.0;
		if (!flag12)
		{
			num19 = ((_0024bgDiNE != Mood.Stand) ? 0.0 : 1.0);
		}
		double num20 = num19 - (double)_0024RLjrFC;
		float num21 = _1 * 2.5f;
		float num22 = _1 * 2.5f;
		float num23 = 0f - num22;
		bool flag13 = num20 < 0.0;
		object obj12 = num20 ^ num20;
		object obj13 = num20 & obj12;
		bool flag14 = (nint)obj13 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag15 = flag13 == flag14;
		object obj14 = !flag15;
		object obj15 = ~obj14;
		if (obj15 != null)
		{
			num23 = num21;
		}
		bool flag16 = num20 < (double)num21;
		object obj16 = !flag16;
		float num24 = (float)num20 - num21;
		bool flag17 = num24 == 0f;
		float num25 = _0024RLjrFC + num23;
		object obj17 = !flag17;
		object obj18 = obj16 & obj17;
		object obj19 = ~obj18;
		if (obj19 != null)
		{
			num25 = (float)num19;
		}
		bool flag18 = num8 < 0.0;
		_0024RLjrFC = num25;
		double num26 = 0.0;
		if (!flag18)
		{
			bool flag19 = !(num8 > 1.0);
			num26 = num8;
			if (!flag19)
			{
				num26 = 1.0;
			}
		}
		bool flag20 = !flag4;
		// not recovered: Unmanaged memory load: [A1D830]
		object obj20 = 0;
		object obj21 = !flag20;
		object obj22 = ~obj21;
		if (obj22 == null)
		{
			// not recovered: Unmanaged memory load: [A1DEA0]
			obj20 = 0;
		}
		object obj23 = !flag20;
		object obj24 = ~obj23;
		object obj25;
		if (obj24 == null)
		{
			// not recovered: Unmanaged memory load: [A1DE08]
			obj25 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DB10]
			obj25 = 0;
		}
		double num27 = num26 * 0.5;
		float num28 = num3;
		// not recovered: Unmanaged memory load: [A1DE08]
		float num29 = num28 * 0f;
		double num30 = num;
		// not recovered: Unmanaged memory load: [A1DE08]
		double num31 = num30 * 0.0;
		float num32 = (float)obj20 * _0024zWFuIb;
		float num33 = (float)obj25 * _0024zWFuIb;
		float num34 = (float)obj20 * _0024zWFuIb;
		Vector3 vector2 = (Vector3)(0f - num34);
		double num35 = num27 + 0.5;
		_0024lDUBuK = (float)num35;
		Vector3 vector3 = _0024YCZpLh * vector2;
		float num36 = _1 + (float)_0024YCZpLh;
		double num37 = (double)_2;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		double num38 = num37 + 0.0;
		double num39 = num2;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
		double num40 = num39 + 0.0;
		Vector3 vector4 = (Vector3)(num29 + num36);
		double num41 = num31 + num40;
		Vector3 vector5 = _0024tojShP(vector4);
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1F0]
		Vector3 vector6 = (Vector3)0;
		Vector3 vector7 = _0024YCZpLh * (Vector3)num32;
		float num42 = _1 + (float)_0024YCZpLh;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		object obj26 = _2 + 0;
		double num43 = num2;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
		double num44 = num43 + 0.0;
		Vector3 vector8 = (Vector3)(num29 + num42);
		double num45 = num31 + num44;
		Vector3 vector9 = _0024tojShP(vector8);
		int num46 = (int)(_0024gDOeEh & 0x80000000L);
		bool flag21 = num46 == 0;
		object obj27 = !flag21;
		float num53;
		double num57;
		Vector3 vector14;
		Vector3 vector15;
		Vector3 vector16;
		Vector3 euler = default;
		double num56;
		Vector3 vector12;
		double num54;
		if (obj27 == null)
		{
			float num47 = swingTime;
			float num48 = swingTime;
			// not recovered: Unmanaged memory load: [A1DBBC]
			if (num48 < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DBBC]
				num47 = 0f;
			}
			float num49 = _0024sRKsNu * _1;
			float num50 = num49 / num47;
			float num51 = (_0024RoAUTI += num50);
			bool flag22 = (byte)(~(_0024zjrwHC ? 1u : 0u)) != 0;
			object obj28 = !flag22;
			double num52 = _0024sRKsNu;
			if (obj28 == null)
			{
				Vector3 vector10 = ((_0024gDOeEh != 0) ? vector8 : vector4);
				num52 = ((_0024gDOeEh != 0) ? ((double)obj26) : num38);
				if (_0024gDOeEh == 0)
				{
					vector6 = (Vector3)num41;
				}
				else
				{
					vector6 = (Vector3)num45;
				}
				_0024MmiRck = vector10;
			}
			bool flag23 = (double)num51 < 1.0;
			num53 = num33;
			num54 = 0.0;
			double num55 = (double)obj26;
			Vector3 vector11 = (Vector3)num52;
			num56 = 1.0;
			num57 = num8;
			MimicBot mimicBot = (MimicBot)vector9;
			if (!flag23)
			{
				object obj29 = this + 536;
				if (_0024gDOeEh != 0)
				{
					_0024PhaPiu = (Vector3)obj29;
					// not recovered: Unmanaged memory load: [v1109 @ X8_v74+8]
					_ = 0;
				}
				else
				{
					object obj30 = this + 500;
					obj30 = obj29;
					// not recovered: Unmanaged memory load: [v1109 @ X8_v74+8]
					_ = 0;
				}
				bool flag24 = num8 < 0.0;
				object obj31 = this + 536;
				double num58 = 0.0;
				if (!flag24)
				{
					bool flag25 = !(num8 > 1.0);
					num58 = num8;
					if (!flag25)
					{
						num58 = 1.0;
					}
				}
				double num59 = num58;
				// not recovered: Unmanaged memory load: [A1DBC4]
				double num60 = num59 * 0.0;
				float num61 = (float)num60;
				// not recovered: Unmanaged memory load: [A1DC98]
				float _3 = num61 + 0f;
				_0024yHERCl(_0024MmiRck, _3);
				bool flag26 = num8 < 0.0;
				_0024avAggf = (Vector3)obj31;
				byte b = (byte)(_0024WdpXRj + 1);
				_0024gDOeEh = -1;
				// not recovered: Unmanaged memory load: [v1119 @ X20_v8+8]
				_ = 0;
				_0024WdpXRj = b;
				_0024zjrwHC = false;
				double num62 = 0.0;
				if (!flag26)
				{
					bool flag27 = !(num8 > 1.0);
					num62 = num8;
					if (!flag27)
					{
						num62 = 1.0;
					}
				}
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				double num63 = num62;
				// not recovered: Unmanaged memory load: [A1D960]
				double num64 = num63 * 0.0;
				double num65 = num64;
				// not recovered: Unmanaged memory load: [A1DB10]
				double num66 = num65 + 0.0;
				double num67 = (double)bounce * num66;
				double num68 = num8 * (double)pushSurge;
				double num69 = num67 * (double)_0024zWFuIb;
				double num70 = (double)_0024xHsfmm + num68;
				double num71 = (double)_0024YSajSS + num69;
				num56 = ((_0024gDOeEh != 0) ? 1.0 : (-1.0));
				_0024xHsfmm = (float)num70;
				_0024YSajSS = (float)num71;
				_0024dRgsNs = (float)num56;
				num53 = num33;
				num54 = -1.0;
				num55 = 1.0;
				vector6 = (Vector3)num68;
				vector11 = (Vector3)num70;
				num57 = num8;
				mimicBot = this;
			}
		}
		else
		{
			double num55 = (double)obj26;
			object obj32 = obj4;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1F8]
			double num72 = 0.0 - num38;
			object obj33 = _0024PFtAFg - vector4;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1FC]
			object obj34 = 0 - num41;
			// not recovered: Unmanaged memory load: [v1033 @ X0_v68+DC]
			if ((nint)0 == 0)
			{
				num55 = (double)obj26;
			}
			object obj35 = obj33 * obj33;
			double num73 = num72 * num72;
			double num74 = (double)obj35 + num73;
			object obj36 = obj34 * obj34;
			double num75 = num74 + (double)obj36;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			MimicBot mimicBot = (MimicBot)obj4;
			object obj37 = _0024PhaPiu - vector8;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+204]
			double num76 = 0.0 - num55;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+208]
			object obj38 = 0 - num45;
			object obj39 = obj37 * obj37;
			double num77 = num76 * num76;
			object obj40 = this + 500;
			object obj41 = this + 512;
			double num78 = (double)obj39 + num77;
			object obj42 = obj38 * obj38;
			float num79 = (float)vector;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num80 = num79 - 0f;
			bool flag28 = num80 < 0f;
			bool flag29 = num80 == 0f;
			// not recovered: Unmanaged memory load: [A1DDC8]
			object obj43 = vector ^ 0;
			object obj44 = vector ^ num80;
			object obj45 = obj43 & obj44;
			bool flag30 = (nint)obj45 < 0;
			double num81 = num78 + (double)obj42;
			float num82 = stepLength;
			float num83 = stepLength;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num84 = num83 * 0f;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			bool flag31 = flag28 == flag30;
			object obj46 = !flag29;
			object obj47 = flag31 & obj46;
			object obj48 = ~obj47;
			if (obj48 != null)
			{
				num82 = num84;
			}
			float num85 = num82 * _0024zWFuIb;
			double num86 = ((_0024FmaycP != 1) ? num81 : num75);
			Vector3 vector11;
			if (num86 > (double)num85)
			{
				int num87 = 1 - _0024FmaycP;
				_0024RoAUTI = 0f;
				if (_0024FmaycP == 1)
				{
					vector12 = (Vector3)num41;
				}
				else
				{
					vector12 = (Vector3)num45;
				}
				if (_0024FmaycP != 1)
				{
					num38 = num55;
				}
				vector11 = ((_0024FmaycP != 1) ? vector8 : vector4);
				_0024gDOeEh = num87;
				_0024FmaycP = num87;
				_0024zjrwHC = false;
				Vector3 vector13;
				if (_0024FmaycP == 1)
				{
					vector13 = (Vector3)obj40;
					// not recovered: Unmanaged memory load: [v1130 @ X27_v5+8]
					object obj49 = 0;
				}
				else
				{
					vector13 = (Vector3)obj41;
					// not recovered: Unmanaged memory load: [v1117 @ X25_v7+8]
					object obj49 = 0;
				}
				object obj50 = this + 524;
				_0024MmiRck = vector11;
				obj50 = vector13;
				euler = vector13;
				vector6 = vector8;
				num56 = num38;
				num57 = num8;
				goto IL_2735;
			}
			// not recovered: Unmanaged memory load: [A1D98C]
			vector11 = (Vector3)0;
			if (_0024FmaycP != 1)
			{
				num81 = num75;
			}
			num56 = (double)num85 * (double)vector11;
			if (num81 > num56)
			{
				object obj52;
				if (_0024FmaycP == 1)
				{
					object obj51 = this + 548;
					obj51 = 1;
					_0024FmaycP = 1;
					_0024zjrwHC = false;
					vector14 = vector8;
					double num88 = num55;
					vector15 = (Vector3)num45;
				}
				else
				{
					_0024gDOeEh = _0024FmaycP;
					_0024FmaycP = _0024FmaycP;
					_0024RoAUTI = 0f;
					_0024zjrwHC = false;
					bool flag32 = _0024FmaycP == 0;
					vector14 = vector4;
					double num88 = num38;
					vector15 = (Vector3)num41;
					if (flag32)
					{
						vector16 = (Vector3)obj40;
						// not recovered: Unmanaged memory load: [v1130 @ X27_v5+8]
						obj52 = 0;
						vector14 = vector4;
						num88 = num38;
						vector15 = (Vector3)num41;
						goto IL_2566;
					}
				}
				vector16 = (Vector3)obj41;
				// not recovered: Unmanaged memory load: [v1117 @ X25_v7+8]
				obj52 = 0;
				goto IL_2566;
			}
			bool flag33 = !flag4;
			object obj53 = !flag33;
			num53 = num33;
			num54 = 0.0;
			vector6 = vector;
			num57 = num8;
			if (obj53 == null)
			{
				bool flag34 = _0024bgDiNE != Mood.Sit;
				num53 = num33;
				num54 = 0.0;
				vector6 = vector;
				num57 = num8;
				if (!flag34)
				{
					float time = Time.time;
					num56 = _0024llgKtP;
					bool flag35 = time < _0024llgKtP;
					num53 = num33;
					num54 = 0.0;
					vector6 = vector;
					num57 = num8;
					mimicBot = null;
					if (!flag35)
					{
						float time2 = Time.time;
						float num89 = UnityEngine.Random.Range(2.5f, 6f);
						float num90 = time2 + num89;
						_0024llgKtP = num90;
						int num91 = UnityEngine.Random.Range(0, 2);
						// not recovered: Unmanaged memory load: [A1DBC0]
						nint num92 = 0;
						// not recovered: Unmanaged memory load: [A1DCDC]
						float num93 = UnityEngine.Random.Range(num92, 0f);
						// not recovered: Unmanaged memory load: [A1DD44]
						nint num94 = 0;
						// not recovered: Unmanaged memory load: [A1DDC8]
						float num95 = UnityEngine.Random.Range(num94, 0f);
						Vector3 vector17 = _0024YCZpLh * (Vector3)num93;
						vector6 = ((num91 != 0) ? ((Vector3)num45) : ((Vector3)num41));
						num55 = ((num91 != 0) ? ((double)obj26) : num38);
						num54 = ((num91 != 0) ? ((double)vector8) : ((double)vector4));
						Vector3 vector18 = (Vector3)(num54 + _0024YCZpLh);
						double num96 = num55;
						// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
						num56 = num96 + 0.0;
						Vector3 vector19 = vector6;
						// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
						vector11 = vector19 + 0;
						Vector3 vector20 = _0024tojShP(vector18);
						_0024gDOeEh = num91;
						_0024FmaycP = num91;
						_0024RoAUTI = 0f;
						Vector3 vector21;
						if (num91 != 0)
						{
							vector21 = (Vector3)obj41;
							// not recovered: Unmanaged memory load: [v1117 @ X25_v7+8]
							object obj54 = 0;
						}
						else
						{
							vector21 = (Vector3)obj40;
							// not recovered: Unmanaged memory load: [v1130 @ X27_v5+8]
							object obj54 = 0;
						}
						object obj55 = this + 524;
						_0024MmiRck = vector18;
						obj55 = vector21;
						_0024zjrwHC = true;
						euler = vector21;
						num53 = (float)vector8;
						num57 = num8;
						mimicBot = (MimicBot)vector20;
						int num4 = 2;
					}
				}
			}
		}
		goto IL_20a6;
		IL_20a6:
		if (_1 > 0f)
		{
			float num97 = _1 * -5f;
			// not recovered: Method not found @3AE3DA0
			float num98 = num97 * _0024xHsfmm;
			float num99 = bounceGravity * _1;
			_0024xHsfmm = num98;
			float num100 = _0024YSajSS - num99;
			float num101 = num100 * _1;
			_0024YSajSS = num100;
			float num102 = _0024uvoSCb + num101;
			bool flag36 = num102 < 0f;
			object obj56 = !flag36;
			bool flag37 = num102 == 0f;
			object obj57 = !flag37;
			object obj58 = obj56 & obj57;
			if (obj58 == null)
			{
				bool flag38 = !(num100 < 0f);
				num102 = 0f;
				if (!flag38)
				{
					_0024YSajSS = 0f;
					num102 = 0f;
				}
			}
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			float num103 = _1 * -3f;
			_0024uvoSCb = num102;
			// not recovered: Method not found @3AE3DA0
			double num104 = 1.0 - (double)num103;
			bool flag39 = num104 < 0.0;
			double num105 = 0.0;
			if (!flag39)
			{
				bool flag40 = !(num104 > 1.0);
				num105 = num104;
				if (!flag40)
				{
					num105 = 1.0;
				}
			}
			float num106 = 0f - _0024dRgsNs;
			double num107 = (double)num106 * num105;
			double num108 = (double)_0024dRgsNs + num107;
			_0024dRgsNs = (float)num108;
		}
		Vector3 vector22 = _0024oFommr(0, _0024PFtAFg);
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+208]
		double num109 = 0.0;
		Vector3 vector23 = _0024oFommr(1, _0024PhaPiu);
		bool flag41 = !(_0024RLjrFC > 0f);
		double num110 = num53;
		Vector3 position2 = _0024PFtAFg;
		Vector3 position3 = _0024PhaPiu;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+208]
		double num111 = 0.0;
		if (!flag41)
		{
			float num112 = _0024RLjrFC + _0024RLjrFC;
			float num113 = _0024RLjrFC * _0024RLjrFC;
			double num114 = 3.0 - (double)num112;
			double num115 = (double)num113 * num114;
			float time3 = Time.time;
			float num116 = time3;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num117 = num116 * 0f;
			// not recovered: Method not found @3AE3DE0
			float num118 = _0024vhRvkd;
			// not recovered: Unmanaged memory load: [A1DA04]
			float num119 = num118 + 0f;
			double num120 = ((!((double)num119 < 0.25)) ? ((double)num119) : 0.25);
			double num121 = (double)_2 + num120;
			Quaternion quaternion = _0024YCZpLh;
			// not recovered: Unmanaged memory load: [A1DF4C]
			Vector3 vector24 = quaternion * (Vector3)0;
			float num122 = _1 + (float)_0024YCZpLh;
			double num123 = num2;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
			double num124 = num123 + 0.0;
			Quaternion quaternion2 = _0024YCZpLh;
			// not recovered: Unmanaged memory load: [A1DE0C]
			Vector3 vector25 = quaternion2 * (Vector3)0;
			bool flag42 = num115 < 0.0;
			double num125 = 0.0;
			if (!flag42)
			{
				bool flag43 = !(num115 > 1.0);
				num125 = num115;
				if (!flag43)
				{
					num125 = 1.0;
				}
			}
			float num126 = num122 - (float)_0024PFtAFg;
			bool flag44 = num115 < 0.0;
			double num127 = num121;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1F8]
			num110 = num127 - 0.0;
			double num128 = num124;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1FC]
			double num129 = num128 - 0.0;
			float num130 = _1 + (float)_0024YCZpLh;
			double num131 = num2;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
			double num132 = num131 + 0.0;
			float num133 = num126 * (float)num125;
			double num134 = 0.0;
			if (!flag44)
			{
				bool flag45 = !(num115 > 1.0);
				num134 = num115;
				if (!flag45)
				{
					num134 = 1.0;
				}
			}
			float num135 = num130 - (float)_0024PhaPiu;
			double num136 = num121;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+204]
			double num137 = num136 - 0.0;
			position2 = _0024PFtAFg + num133;
			double num138 = num132 - num109;
			double num55 = (double)num135 * num134;
			num54 = num137 * num134;
			double num139 = num138 * num134;
			position3 = _0024PhaPiu + num55;
			num111 = num109 + num139;
			num109 = num139;
			num57 = num8;
		}
		_0024ZrpFxo.position = position2;
		_0024EQedPe.position = position3;
		int num140 = (int)(_0024gDOeEh & 0x80000000L);
		bool flag46 = num140 == 0;
		object obj59 = !flag46;
		double num146;
		if (obj59 == null)
		{
			bool flag47 = _0024RoAUTI < 0f;
			double num141 = 0.0;
			if (!flag47)
			{
				bool flag48 = !((double)_0024RoAUTI > 1.0);
				num141 = _0024RoAUTI;
				if (!flag48)
				{
					num141 = 1.0;
				}
			}
			double num142 = num141;
			// not recovered: Unmanaged memory load: [A1DE50]
			double num143 = num142 * 0.0;
			// not recovered: Method not found @3AE3DE0
			double num144 = num143;
			// not recovered: Unmanaged memory load: [A1D7F0]
			double num145 = num144 * 0.0;
			num146 = num57 * num145;
		}
		else
		{
			num146 = 0.0;
		}
		float time4 = Time.time;
		object obj60 = obj;
		// not recovered: Unmanaged memory load: [v1854 @ X8_v16+98]
		object obj61 = 0;
		Quaternion quaternion3 = _0024YCZpLh;
		// not recovered: Unmanaged memory load: [v1859 @ X8_v17+3C]
		Vector3 vector26 = quaternion3 * (Vector3)0;
		object obj62 = obj;
		// not recovered: Unmanaged memory load: [v1900 @ X8_v18+98]
		object obj63 = 0;
		Quaternion quaternion4 = _0024YCZpLh;
		// not recovered: Unmanaged memory load: [v363 @ X8_v19+48]
		Vector3 vector27 = quaternion4 * (Vector3)0;
		float num147 = _0024vhRvkd + _0024uvoSCb;
		double num148 = (double)num147 - num146;
		float num149 = time4;
		// not recovered: Unmanaged memory load: [A1D98C]
		float num150 = num149 * 0f;
		// not recovered: Method not found @3AE3DE0
		float num151 = _0024dRgsNs;
		// not recovered: Unmanaged memory load: [A1D7F0]
		float num152 = num151 * 0f;
		float num153 = num150;
		// not recovered: Unmanaged memory load: [A1DFDC]
		float num154 = num153 * 0f;
		double num155 = num146;
		// not recovered: Unmanaged memory load: [A1DBBC]
		double num156 = num155 + 0.0;
		double num157 = num8 * (double)num152;
		float num158 = num154 + (float)num148;
		double num159 = num156;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		double num160 = num159 * 0.0;
		// not recovered: Unmanaged memory load: [v363 @ X8_v19+20]
		float num161 = 0f * num158;
		// not recovered: Unmanaged memory load: [v363 @ X8_v19+1C]
		float num162 = 0f * num158;
		// not recovered: Unmanaged memory load: [v363 @ X8_v19+18]
		float num163 = 0f * num158;
		double num164 = num156;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
		double num165 = num164 * 0.0;
		double num166 = num156 * (double)_0024YCZpLh;
		float num167 = (float)num2 + num161;
		float num168 = (float)_2 + num162;
		float num169 = _1 + num163;
		float num170 = num167 + (float)num165;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
		double num171 = 0.0 * num157;
		float num172 = num168 + (float)num160;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		double num173 = 0.0 * num157;
		float num174 = num169 + (float)num166;
		double num175 = (double)_0024YCZpLh * num157;
		float num176 = num170 + (float)num171;
		float num177 = num172 + (float)num173;
		Vector3 position4 = (Vector3)((double)num174 + num175);
		_0024MwWfoP.position = position4;
		double num178;
		Quaternion a;
		double num179;
		float num180;
		float num181 = default;
		Quaternion quaternion5;
		double num182;
		if (_0024laaQvz == Stage.Walking)
		{
			if (_0024bgDiNE != Mood.Walk)
			{
				num178 = _0024ExLoai;
				a = (Quaternion)euler;
				num179 = (double)vector;
				num180 = num181;
				quaternion5 = _2;
				num182 = num2;
			}
			else
			{
				float time5 = Time.time;
				float x = time5 * 0.25f;
				// not recovered: Unmanaged memory load: [A1DB60]
				float num183 = Mathf.PerlinNoise(x, 0f);
				float num184 = num183 + -0.5f;
				double num185 = (double)_0024dRgsNs * -6.0;
				float num186 = num184 * 1.1120148E+09f;
				double num187 = num8 * num185;
				float num188 = num186;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num189 = num188 * 0f;
				double num190 = num187;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num191 = num190 * 0.0;
				Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
				float num192 = num181 * num189;
				float num193 = (float)_2 * _0024dRgsNs;
				double num194 = (double)num181 * num191;
				double num195 = num2 * (double)_0024dRgsNs;
				float num196 = num181;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num197 = num196 * 0f;
				double num198 = (double)vector * (double)_0024dRgsNs;
				float num199 = num181 * _0024dRgsNs;
				float num200 = (float)_2 * num189;
				float num201 = num192 + num193;
				double num202 = num2;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num203 = num202 * 0.0;
				double num204 = num194 + num195;
				float num205 = (float)vector * num189;
				float num206 = (float)num2 * num189;
				float num207 = num197 + (float)num198;
				double num208 = (double)_2 * num191;
				float num209 = num199 - num200;
				double num210 = num2 * num191;
				num177 = (float)vector * (float)num191;
				num172 = (float)num203 + num201;
				num173 = (double)num205 + num204;
				double num211 = (double)_2;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num175 = num211 * 0.0;
				float num212 = (float)vector;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num176 = num212 * 0f;
				num171 = num208 + (double)num207;
				num170 = num209 - (float)num210;
				quaternion5 = (Quaternion)(num172 - num177);
				num182 = num173 - num175;
				num179 = num171 - (double)num206;
				num180 = num170 - num176;
				a = (Quaternion)1043511490;
				num178 = 6.0;
			}
		}
		else
		{
			a = (Quaternion)euler;
			num179 = (double)vector;
			num180 = num181;
			quaternion5 = _2;
			num182 = num2;
			num178 = 14.0;
		}
		Quaternion b2 = default;
		if (_1 > 0f)
		{
			Quaternion rotation = _0024MwWfoP.rotation;
			double num213 = num178 * (double)_1;
			object obj64 = 0.0 - num213;
			// not recovered: Method not found @3AE3DA0
			float num214 = 1f - (float)obj64;
			Quaternion quaternion7 = Quaternion.Internal_Slerp(in a, in b2, num214);
			b2 = quaternion5;
			euler = (Vector3)_1;
			num179 = num176;
			num180 = num170;
			quaternion5 = (Quaternion)num214;
			num182 = 1.0;
		}
		else
		{
			euler = (Vector3)a;
		}
		_0024MwWfoP.rotation = quaternion5;
		Quaternion quaternion8 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1F0]
		nint num215 = 0;
		// not recovered: Unmanaged memory load: [A1D158]
		object obj65 = num215 * 0;
		float num216 = (float)_0024YCZpLh * num180;
		float num217 = (float)obj65 + num216;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1E8]
		double num218 = 0.0 * num179;
		// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1EC]
		double num219 = 0.0 * num182;
		double num220 = num218 + (double)num217;
		double num221 = num220 - num219;
		bool flag49 = !(_0024RLjrFC > 0f);
		Quaternion rotation2 = (Quaternion)num221;
		if (!flag49)
		{
			Quaternion quaternion9 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			Quaternion a2 = default;
			Quaternion quaternion10 = Quaternion.Internal_Slerp(in a2, in b2, _0024RLjrFC);
			rotation2 = (Quaternion)_0024RLjrFC;
		}
		_0024rJxfMx.SetPositionAndRotation(position2, rotation2);
		_0024InyAsa.SetPositionAndRotation(position3, rotation2);
		bool flag50 = _0024RLjrFC < 0f;
		double num222 = 0.0;
		if (!flag50)
		{
			bool flag51 = !((double)_0024RLjrFC > 1.0);
			num222 = _0024RLjrFC;
			if (!flag51)
			{
				num222 = 1.0;
			}
		}
		GorillaBodyRig gorillaBodyRig = _0024TBfJHR;
		double num223 = num222 * -0.5;
		double num224 = num223;
		// not recovered: Unmanaged memory load: [A1D990]
		double num225 = num224 + 0.0;
		gorillaBodyRig.leftGripInput = (float)num225;
		GorillaBodyRig gorillaBodyRig2 = _0024TBfJHR;
		gorillaBodyRig2.rightGripInput = (float)num225;
		return;
		IL_2566:
		object obj66 = this + 524;
		_0024MmiRck = vector14;
		obj66 = vector16;
		euler = vector16;
		vector6 = vector;
		num56 = (double)vector14;
		vector12 = vector15;
		num57 = num8;
		goto IL_2735;
		IL_2735:
		num53 = num33;
		num54 = 0.0;
		goto IL_20a6;
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x1944F2C", Offset = "0x1940F2C", Length = "0x124")]
	private Vector3 _0024oFommr(int _1, Vector3 _2)
	{
		if (_0024gDOeEh == _1)
		{
			bool flag = _0024RoAUTI < 0f;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)_0024RoAUTI > 1.0);
				num = _0024RoAUTI;
				if (!flag2)
				{
					num = 1.0;
				}
			}
			double num2 = num - 1.0;
			bool flag3 = num2 < 0.0;
			bool flag4 = num2 == 0.0;
			object obj = num ^ 1.0;
			object obj2 = num ^ num2;
			object obj3 = obj & obj2;
			bool flag5 = (nint)obj3 < 0;
			bool flag6 = flag3 == flag5;
			object obj4 = !flag6;
			object obj5 = obj4 | flag4;
			object obj6 = ~obj5;
			double num3 = ((obj6 != null) ? 1.0 : num);
			if (num < 0.0)
			{
				num3 = 0.0;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+220]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+214]
			object obj7 = num4 - 0;
			double num5 = num;
			// not recovered: Unmanaged memory load: [A1DE50]
			double num6 = num5 * 0.0;
			double num7 = (double)obj7 * num3;
			// not recovered: Method not found @3AE3DE0
			Vector3 result = default;
			return result;
		}
		return (Vector3)this;
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x1944D88", Offset = "0x1940D88", Length = "0x68")]
	private void _0024FMPHtS(int _1, Vector3 _2)
	{
		_0024gDOeEh = _1;
		_0024FmaycP = _1;
		_0024RoAUTI = 0f;
		_0024zjrwHC = false;
		Vector3 vector;
		if (_1 != 0)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+208]
			object obj = 0;
			vector = _0024PhaPiu;
		}
		else
		{
			object obj2 = this + 500;
			// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1FC]
			object obj = 0;
			vector = (Vector3)obj2;
		}
		object obj3 = this + 524;
		_0024MmiRck = _2;
		obj3 = vector;
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x19416E4", Offset = "0x193D6E4", Length = "0x134")]
	private Vector3 _0024tojShP(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X8_v6+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1D994]
		object obj4 = num * 0;
		Vector3 origin = _1 + obj4;
		// not recovered: Unmanaged memory load: [v68 @ X8_v6+24]
		bool flag = Physics.Raycast(origin, (Vector3)0, out var _, 3f, (int)sightLayers, QueryTriggerInteraction.Ignore);
		if (flag)
		{
			return (Vector3)flag;
		}
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			return transform.position;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x1945050", Offset = "0x1941050", Length = "0x8")]
	private void _0024lFyytD(Vector3 _1)
	{
		_0024yHERCl(_1, 1f);
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x1944DF0", Offset = "0x1940DF0", Length = "0x13C")]
	private void _0024yHERCl(Vector3 _1, float _2)
	{
		AudioClip[] array = stepClips;
		if (stepClips == null || array.Length == 0)
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, array.Length);
		bool flag = num < array.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = stepClips + num;
			// not recovered: Unmanaged memory load: [v57 @ X9_v3+20]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			if ((object)_0024GRyfRf != null)
			{
				Transform transform = _0024GRyfRf.transform;
				if ((object)transform != null)
				{
					transform.position = _1;
					// not recovered: Unmanaged memory load: [A1D790]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [A1D998]
					float pitch = UnityEngine.Random.Range(num2, 0f);
					if ((object)_0024GRyfRf != null)
					{
						_0024GRyfRf.pitch = pitch;
						if ((object)_0024GRyfRf != null)
						{
							float volumeScale = stepVolume * _2;
							AudioSource audioSource = _0024GRyfRf;
							// not recovered: Unmanaged memory load: [v57 @ X9_v3+20]
							audioSource.PlayOneShot((AudioClip)0, volumeScale);
							return;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x1945058", Offset = "0x1941058", Length = "0x9C")]
	private void _0024SUcMTm()
	{
		if ((bool)crackClip)
		{
			_0024wgupDE.pitch = 1f;
			_0024wgupDE.PlayOneShot(crackClip, 1.5f);
		}
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x19450F4", Offset = "0x19410F4", Length = "0x9C")]
	private void _0024CiqyPf()
	{
		if ((bool)yellClip)
		{
			_0024wgupDE.pitch = yellPitch;
			_0024wgupDE.PlayOneShot(yellClip, yellVolume);
		}
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x1945190", Offset = "0x1941190", Length = "0x2DC")]
	private unsafe Quaternion _0024nEdceE(Vector3 _1)
	{
		if ((object)_0024MwWfoP != null)
		{
			Vector3 position = _0024MwWfoP.position;
			object obj = _1 - _1;
			object obj3 = default;
			object obj2 = obj3 - obj3;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj4 = 0;
			object obj6 = default;
			object obj5 = obj6 - obj6;
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v58 @ X8_v1+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD4860]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+18]
			object obj10 = num * 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+1C]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+1C]
			object obj11 = num2 * 0;
			object obj12 = obj9;
			// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
			object obj13 = 0;
			object obj14 = obj10 + obj11;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+20]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v2+20]
			object obj15 = num3 * 0;
			object obj16 = obj15 + obj14;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
			object obj17 = obj5;
			object obj18 = obj2;
			object obj19 = obj;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+18]
				object obj20 = obj * 0;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+1C]
				object obj21 = obj2 * 0;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+20]
				object obj22 = obj5 * 0;
				object obj23 = obj20 + obj21;
				object obj24 = obj22 + obj23;
				object obj25 = obj24 / obj16;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+18]
				object obj26 = 0 * obj25;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+1C]
				object obj27 = 0 * obj25;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+20]
				object obj28 = 0 * obj25;
				obj19 = obj - obj26;
				obj18 = obj2 - obj27;
				obj17 = obj5 - obj28;
			}
			object obj29 = obj19 * obj19;
			object obj30 = obj18 * obj18;
			object obj31 = obj29 + obj30;
			object obj32 = obj17 * obj17;
			object obj33 = obj31 + obj32;
			// not recovered: Unmanaged memory load: [A1DFD4]
			bool flag2 = (nint)obj33 <= 0;
			Quaternion result = (Quaternion)position;
			Vector3 forward = default;
			Vector3 upwards = default;
			if (!flag2)
			{
				object obj34 = this + 484;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [v235 @ X8_v19+8]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [A1DF8C]
				if (num4 > 0)
				{
					object obj35 = obj4;
					// not recovered: Unmanaged memory load: [v369 @ X8_v25+98]
					object obj36 = 0;
					object obj37 = obj18;
					// not recovered: Unmanaged memory load: [v235 @ X8_v19+8]
					object obj38 = obj37 / 0;
				}
				else
				{
					object obj39 = obj4;
					// not recovered: Unmanaged memory load: [v373 @ X8_v23+98]
					object obj36 = 0;
					// not recovered: Unmanaged memory load: [v285 @ X8_v22+4]
					object obj38 = 0;
				}
				Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
				float deltaTime = Time.deltaTime;
				float num5 = deltaTime * -8f;
				// not recovered: Method not found @3AE3DA0
				float num6 = 1f - num5;
				Quaternion b = default;
				result = Quaternion.Internal_Slerp(in *(Quaternion*)(&forward), in b, num6);
				_0024YCZpLh = (Quaternion)num6;
				_ = 1.0;
				// not recovered: Unmanaged memory load: [v235 @ X8_v19+8]
				_ = 0;
				// not recovered: Unmanaged memory load: [v61 @ X8_v2+1C]
				_ = 0;
				// not recovered: Unmanaged memory load: [v285 @ X8_v22+20]
				upwards = (Vector3)0;
			}
			object obj40 = obj * obj;
			object obj41 = obj2 * obj2;
			object obj42 = obj40 + obj41;
			object obj43 = obj5 * obj5;
			object obj44 = obj43 + obj42;
			// not recovered: Unmanaged memory load: [A1DFD4]
			if ((nint)obj44 > 0)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				if ((nint)obj42 > 0)
				{
				}
				result = Quaternion.Internal_LookRotation(in forward, in upwards);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
	}

	[IteratorStateMachine(typeof(_0024h))]
	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x194546C", Offset = "0x194146C", Length = "0x88")]
	private IEnumerator _0024iyNxQo(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD5160]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x194551C", Offset = "0x194151C", Length = "0x16C")]
	private void _0024gdjjzY()
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v151 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v152 @ X8_v6+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DB10]
		object obj4 = num * 0;
		// not recovered: Unmanaged memory load: [v152 @ X8_v6+18]
		bool flag = Physics.Raycast((Vector3)obj4, (Vector3)0, out var _, 50f, (int)sightLayers, QueryTriggerInteraction.Ignore);
		bool flag2 = !flag;
		object obj5 = default;
		float num2 = (float)obj5;
		// not recovered: Unmanaged memory load: [A1DB10]
		float num3 = num2 + 0f;
		object obj6 = !flag2;
		object obj7 = ~obj6;
		if (obj7 != null)
		{
			num3 = 1.1120148E+09f;
		}
		float num4 = num3 - _0024KLHpAo;
		float num5 = num4 - ceilingMargin;
		double num6 = (double)heightMultiplier + -1.0;
		double num7 = (double)_0024KLHpAo * num6;
		if (num5 < 0f)
		{
			num5 = 0f;
		}
		float num8 = ((!(num7 < (double)num5)) ? num5 : ((float)num7));
		_0024MELCFn = num8;
		_0024NEPPsh(_0024qmAVTv);
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x1941160", Offset = "0x193D160", Length = "0x584")]
	private void _0024NEPPsh(float _1)
	{
		Transform[] array = _0024HdZCyu;
		if (_0024HdZCyu == null)
		{
			return;
		}
		bool flag = _1 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		double num2 = _0024QIYDhP;
		float num3 = _0024QIYDhP;
		// not recovered: Unmanaged memory load: [A1DBB4]
		bool flag3 = !(num3 > 0f);
		double num4 = 1.0;
		if (!flag3)
		{
			double num5 = (double)_0024MELCFn * num;
			num = num5 / (double)_0024QIYDhP;
			num4 = num + 1.0;
			num2 = 1.0;
		}
		object obj = 0;
		object obj2 = 4;
		object obj3 = 0;
		double num6 = _0024MELCFn;
		UnityEngine.Object obj4 = (UnityEngine.Object)66646016;
		float num14 = default;
		nint num8 = default;
		while (true)
		{
			Vector3[] array2 = (Vector3[])array.Length;
			object obj5 = obj2 - 4;
			float num13;
			double num15;
			double num9;
			object obj6;
			float num7;
			bool flag5;
			bool flag6;
			if ((nint)obj5 < array.Length)
			{
				bool flag4 = (nint)obj5 < array.Length;
				obj6 = !flag4;
				num7 = (float)obj5 - (float)array.Length;
				flag5 = num7 < 0f;
				flag6 = num7 == 0f;
				if (obj6 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v369 @ X8_v5 (UnityEngine.Transform[])+v116 @ X24_v6*8]
				obj4 = (UnityEngine.Object)0;
				bool flag7 = obj3 == null;
				object obj7 = !flag7;
				if (obj7 == null)
				{
					obj3 = 1;
				}
				bool flag8 = obj4;
				bool flag9 = !flag8;
				num8 = unchecked((nint)null);
				if (flag9)
				{
					goto IL_0330;
				}
				Transform[] array3 = _0024HdZCyu;
				bool flag10 = _0024HdZCyu == null;
				num8 = unchecked((nint)null);
				num9 = _1;
				if (!flag10)
				{
					bool flag11 = (nint)obj5 < array3.Length;
					obj6 = !flag11;
					num7 = (float)obj5 - (float)array3.Length;
					flag5 = num7 < 0f;
					flag6 = num7 == 0f;
					if (obj6 != null)
					{
						break;
					}
					array2 = _0024pBMqOa;
					bool flag12 = _0024pBMqOa == null;
					num8 = unchecked((nint)null);
					num9 = _1;
					if (!flag12)
					{
						bool flag13 = (nint)obj5 < array2.Length;
						obj6 = !flag13;
						num7 = (float)obj5 - (float)array2.Length;
						flag5 = num7 < 0f;
						flag6 = num7 == 0f;
						if (obj6 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v488 @ X8_v49 (UnityEngine.Transform[])+v116 @ X24_v6*8]
						bool flag14 = (nint)0 == 0;
						num8 = unchecked((nint)null);
						num9 = _1;
						if (!flag14)
						{
							object obj8 = (object)_0024pBMqOa + obj;
							double num10 = num4;
							// not recovered: Unmanaged memory load: [v769 @ X8_v50+28]
							num6 = num10 * 0.0;
							double num11 = num4;
							// not recovered: Unmanaged memory load: [v769 @ X8_v50+24]
							num2 = num11 * 0.0;
							double num12 = num4;
							// not recovered: Unmanaged memory load: [v769 @ X8_v50+20]
							Vector3 vector = (Vector3)(num12 * 0);
							// not recovered: Unmanaged memory load: [v488 @ X8_v49 (UnityEngine.Transform[])+v116 @ X24_v6*8]
							((Transform)0).localPosition = vector;
							num8 = unchecked((nint)null);
							num = (double)vector;
							goto IL_0330;
						}
					}
				}
			}
			else
			{
				bool flag15 = _1 < 0f;
				obj6 = !flag15;
				flag5 = _1 < 0f;
				flag6 = _1 == 0f;
				if (_1 < 0f)
				{
					num13 = _0024pBjitE;
					num14 = 0f;
					num15 = 0.0;
					num7 = _1;
					goto IL_1164;
				}
				bool flag16 = (double)_1 < 1.0;
				obj6 = !flag16;
				num7 = _1 - 1f;
				flag5 = num7 < 0f;
				flag6 = num7 == 0f;
				object obj9 = !flag6;
				bool flag17 = (double)_1 > 1.0;
				num14 = 1f;
				if (!flag17)
				{
					bool flag18 = _1 < 0f;
					obj6 = !flag18;
					flag5 = _1 < 0f;
					flag6 = _1 == 0f;
					flag17 = !(_1 > 0f);
					num14 = _1;
					num7 = _1;
					if (flag17)
					{
						num14 = _1;
						goto IL_1217;
					}
				}
				GorillaBodyRig gorillaBodyRig = _0024TBfJHR;
				bool flag19 = (object)_0024TBfJHR == null;
				num9 = _1;
				if (!flag19)
				{
					obj4 = gorillaBodyRig.leftUpper;
					bool flag20 = obj3 == null;
					object obj10 = !flag20;
					if (obj10 == null)
					{
						obj3 = 1;
					}
					bool flag21 = obj4;
					bool flag22 = !flag21;
					num8 = unchecked((nint)null);
					if (flag22)
					{
						goto IL_1217;
					}
					GorillaBodyRig gorillaBodyRig2 = _0024TBfJHR;
					bool flag23 = (object)_0024TBfJHR == null;
					num8 = unchecked((nint)null);
					num9 = _1;
					if (!flag23)
					{
						bool flag24 = gorillaBodyRig2.leftLower;
						bool flag25 = !flag24;
						num8 = unchecked((nint)null);
						if (flag25)
						{
							goto IL_1217;
						}
						GorillaBodyRig gorillaBodyRig3 = _0024TBfJHR;
						bool flag26 = (object)_0024TBfJHR == null;
						num8 = unchecked((nint)null);
						num9 = _1;
						if (!flag26)
						{
							bool flag27 = gorillaBodyRig3.leftHand;
							bool flag28 = !flag27;
							num8 = unchecked((nint)null);
							if (flag28)
							{
								goto IL_1217;
							}
							GorillaBodyRig gorillaBodyRig4 = _0024TBfJHR;
							bool flag29 = (object)_0024TBfJHR == null;
							num8 = unchecked((nint)null);
							num9 = _1;
							if (!flag29)
							{
								bool flag30 = (object)gorillaBodyRig4.leftUpper == null;
								num8 = unchecked((nint)null);
								num9 = _1;
								if (!flag30)
								{
									Vector3 position = gorillaBodyRig4.leftUpper.position;
									Transform transform = base.transform;
									bool flag31 = (object)transform == null;
									num8 = unchecked((nint)null);
									num9 = _1;
									if (!flag31)
									{
										Vector3 position2 = transform.position;
										GorillaBodyRig gorillaBodyRig5 = _0024TBfJHR;
										bool flag32 = (object)_0024TBfJHR == null;
										num8 = unchecked((nint)null);
										num9 = _1;
										if (!flag32)
										{
											bool flag33 = (object)gorillaBodyRig5.leftUpper == null;
											num8 = unchecked((nint)null);
											num9 = _1;
											if (!flag33)
											{
												Vector3 position3 = gorillaBodyRig5.leftUpper.position;
												GorillaBodyRig gorillaBodyRig6 = _0024TBfJHR;
												bool flag34 = (object)_0024TBfJHR == null;
												double num16 = num2;
												num8 = unchecked((nint)null);
												num9 = _1;
												if (!flag34)
												{
													bool flag35 = (object)gorillaBodyRig6.leftLower == null;
													num16 = num2;
													num8 = unchecked((nint)null);
													num9 = _1;
													if (!flag35)
													{
														Vector3 position4 = gorillaBodyRig6.leftLower.position;
														// not recovered: Unmanaged memory load: [3CD47E8]
														obj = 0;
														GorillaBodyRig gorillaBodyRig7 = _0024TBfJHR;
														bool flag36 = (object)_0024TBfJHR == null;
														num16 = num2;
														num8 = unchecked((nint)null);
														obj4 = (UnityEngine.Object)66646016;
														num9 = num2;
														if (!flag36)
														{
															bool flag37 = (object)gorillaBodyRig7.leftLower == null;
															num16 = num2;
															num8 = unchecked((nint)null);
															obj4 = (UnityEngine.Object)66646016;
															num9 = num2;
															if (!flag37)
															{
																Vector3 position5 = gorillaBodyRig7.leftLower.position;
																GorillaBodyRig gorillaBodyRig8 = _0024TBfJHR;
																bool flag38 = (object)_0024TBfJHR == null;
																num16 = num2;
																num8 = unchecked((nint)null);
																obj4 = (UnityEngine.Object)66646016;
																num9 = num2;
																if (!flag38)
																{
																	bool flag39 = (object)gorillaBodyRig8.leftHand == null;
																	num16 = num2;
																	num8 = unchecked((nint)null);
																	obj4 = (UnityEngine.Object)66646016;
																	num9 = num2;
																	if (!flag39)
																	{
																		double num17 = num - num;
																		double num18 = num2 - num2;
																		double num19 = num6 - num6;
																		double num20 = num17 * num17;
																		double num21 = num18 * num18;
																		double num22 = num20 + num21;
																		double num23 = num19 * num19;
																		Vector3 position6 = gorillaBodyRig8.leftHand.position;
																		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																		num16 = num2 - num2;
																		double num24 = num - num22;
																		double num25 = num2 - num23;
																		double num26 = num6 - num19;
																		double num27 = num24 * num24;
																		double num28 = num25 * num25;
																		double num29 = num26 * num26;
																		double num30 = num27 + num28;
																		float num31 = _0024nkHZpu;
																		double num32 = num29 + num30;
																		float num33 = _0024nkHZpu;
																		// not recovered: Unmanaged memory load: [A1DBB4]
																		if (num33 < 0f)
																		{
																			// not recovered: Unmanaged memory load: [A1DBB4]
																			num31 = 0f;
																		}
																		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																		double num34 = num2 + num32;
																		double num35 = num34 / (double)num31;
																		double num36 = num35;
																		// not recovered: Unmanaged memory load: [A1DBBC]
																		if (num36 < 0.0)
																		{
																			// not recovered: Unmanaged memory load: [A1DBBC]
																			num35 = 0.0;
																		}
																		double num37 = num16;
																		// not recovered: Unmanaged memory load: [A1D994]
																		double num38 = num37 * 0.0;
																		double num39 = num38 / num35;
																		double num40 = (double)armStretch - num39;
																		bool flag40 = num40 < 0.0;
																		bool flag41 = num40 == 0.0;
																		object obj11 = (double)armStretch ^ num39;
																		object obj12 = (double)armStretch ^ num40;
																		object obj13 = obj11 & obj12;
																		bool flag42 = (nint)obj13 < 0;
																		bool flag43 = flag40 == flag42;
																		obj9 = !flag41;
																		flag17 = (byte)((flag43 & obj9) ? 1 : 0) != 0;
																		object obj14 = !flag17;
																		if (obj14 == null)
																		{
																			num39 = armStretch;
																		}
																		_0024pBjitE = (float)num39;
																		num8 = unchecked((nint)null);
																		obj4 = (UnityEngine.Object)66646016;
																		goto IL_1217;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0e8a;
			IL_102f:
			GorillaBodyRig gorillaBodyRig9 = _0024TBfJHR;
			if ((object)_0024TBfJHR != null)
			{
				float num41 = num14 * jawOpenExtra;
				float jawOpenAngle = _0024dAYoTi + num41;
				gorillaBodyRig9.jawOpenAngle = jawOpenAngle;
				return;
			}
			goto IL_0e8a;
			IL_1217:
			bool flag44 = num14 < 0f;
			obj6 = !flag44;
			flag5 = num14 < 0f;
			flag6 = num14 == 0f;
			num13 = _0024pBjitE;
			num15 = 0.0;
			num7 = num14;
			if (!flag5)
			{
				bool flag45 = (double)num14 < 1.0;
				obj6 = !flag45;
				num7 = num14 - 1f;
				flag5 = num7 < 0f;
				flag6 = num7 == 0f;
				object obj9 = !flag6;
				bool flag17 = (double)num14 > 1.0;
				num15 = 1.0;
				if (!flag17)
				{
					num15 = num14;
				}
			}
			goto IL_1164;
			IL_0330:
			array = _0024HdZCyu;
			obj2++;
			obj += 12;
			bool flag46 = _0024HdZCyu == null;
			object obj15 = !flag46;
			if (obj15 != null)
			{
				continue;
			}
			goto IL_0e8a;
			IL_0e8a:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0e98;
			IL_0e98:
			GorillaBodyRig gorillaBodyRig10 = _0024TBfJHR;
			if ((object)_0024TBfJHR != null)
			{
				obj4 = gorillaBodyRig10.jaw;
				bool flag47 = obj3 == null;
				object obj16 = !flag47;
				if (obj16 == null)
				{
				}
				bool flag48 = obj4;
				bool flag49 = !flag48;
				num8 = unchecked((nint)null);
				if (flag49)
				{
					goto IL_102f;
				}
				GorillaBodyRig gorillaBodyRig11 = _0024TBfJHR;
				bool flag50 = (object)_0024TBfJHR == null;
				num8 = unchecked((nint)null);
				if (!flag50)
				{
					bool flag51 = (object)gorillaBodyRig11.jaw == null;
					num8 = unchecked((nint)null);
					if (!flag51)
					{
						double num42 = (double)jawStretch + -1.0;
						float num43 = num14;
						// not recovered: Unmanaged memory load: [A1DE08]
						float num44 = num43 * 0f;
						float num45 = num14 * (float)num42;
						float num46 = num44 + 1f;
						float num47 = num45 + 1f;
						double num48 = num46;
						// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1D8]
						num6 = num48 * 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (MimicBot)+1D4]
						num2 = 0.0 * (double)num47;
						gorillaBodyRig11.jaw.localScale = _0024OpCBuu;
						num8 = unchecked((nint)null);
						goto IL_102f;
					}
				}
			}
			goto IL_0e8a;
			IL_1164:
			Transform[] array4 = _0024EQixyO;
			double num49 = (double)num13 + -1.0;
			num = num49 * num15;
			num9 = num + 1.0;
			_0024nkHZpu = (float)num9;
			bool flag52 = _0024EQixyO == null;
			num2 = 1.0;
			num6 = -1.0;
			if (flag52)
			{
				goto IL_0e8a;
			}
			object obj17 = 0;
			object obj18 = 4;
			nint num50 = num8;
			object obj19 = obj3;
			UnityEngine.Object obj20 = obj4;
			while (true)
			{
				obj5 = obj18 - 4;
				bool flag53 = (nint)obj5 < array4.Length;
				obj6 = !flag53;
				num7 = (float)obj5 - (float)array4.Length;
				flag5 = num7 < 0f;
				flag6 = num7 == 0f;
				bool flag17 = (nint)obj5 >= array4.Length;
				obj = obj17;
				obj2 = obj18;
				num8 = num50;
				obj3 = obj19;
				obj4 = obj20;
				if (flag17)
				{
					break;
				}
				bool flag54 = (nint)obj5 < array4.Length;
				obj6 = !flag54;
				num7 = (float)obj5 - (float)array4.Length;
				flag5 = num7 < 0f;
				flag6 = num7 == 0f;
				if (obj6 != null)
				{
					goto end_IL_112b;
				}
				// not recovered: Unmanaged memory load: [v489 @ X8_v18 (UnityEngine.Transform[])+v419 @ X24_v9*8]
				obj4 = (UnityEngine.Object)0;
				bool flag55 = obj19 == null;
				object obj21 = !flag55;
				if (obj21 == null)
				{
					obj19 = 1;
				}
				bool flag56 = obj4;
				bool flag57 = !flag56;
				num8 = unchecked((nint)null);
				if (flag57)
				{
					goto IL_0e12;
				}
				Transform[] array5 = _0024EQixyO;
				bool flag58 = _0024EQixyO == null;
				obj = obj17;
				obj2 = obj18;
				num8 = unchecked((nint)null);
				obj3 = obj19;
				if (!flag58)
				{
					bool flag59 = (nint)obj5 < array5.Length;
					obj6 = !flag59;
					num7 = (float)obj5 - (float)array5.Length;
					flag5 = num7 < 0f;
					flag6 = num7 == 0f;
					if (obj6 != null)
					{
						goto end_IL_112b;
					}
					Vector3[] array6 = _0024lEwBPI;
					bool flag60 = _0024lEwBPI == null;
					obj = obj17;
					obj2 = obj18;
					num8 = unchecked((nint)null);
					array2 = _0024lEwBPI;
					obj3 = obj19;
					if (!flag60)
					{
						bool flag61 = (nint)obj5 < array6.Length;
						obj6 = !flag61;
						num7 = (float)obj5 - (float)array6.Length;
						flag5 = num7 < 0f;
						flag6 = num7 == 0f;
						if (obj6 != null)
						{
							goto end_IL_112b;
						}
						// not recovered: Unmanaged memory load: [v490 @ X8_v22 (UnityEngine.Transform[])+v419 @ X24_v9*8]
						bool flag62 = (nint)0 == 0;
						obj = obj17;
						obj2 = obj18;
						num8 = unchecked((nint)null);
						array2 = _0024lEwBPI;
						obj3 = obj19;
						if (!flag62)
						{
							object obj22 = (object)_0024lEwBPI + obj17;
							double num51 = num9;
							// not recovered: Unmanaged memory load: [v895 @ X8_v23+20]
							Vector3 localPosition = (Vector3)(num51 * 0);
							// not recovered: Unmanaged memory load: [v490 @ X8_v22 (UnityEngine.Transform[])+v419 @ X24_v9*8]
							((Transform)0).localPosition = localPosition;
							num8 = unchecked((nint)null);
							array2 = _0024lEwBPI;
							goto IL_0e12;
						}
					}
				}
				goto IL_0e8a;
				IL_0e12:
				array4 = _0024EQixyO;
				obj2 = obj18 + 1;
				obj = obj17 + 12;
				bool flag63 = _0024EQixyO == null;
				object obj23 = !flag63;
				obj3 = obj19;
				obj17 = obj;
				obj18 = obj2;
				num50 = num8;
				obj20 = obj4;
				if (obj23 != null)
				{
					continue;
				}
				goto IL_0e8a;
			}
			goto IL_0e98;
			continue;
			end_IL_112b:
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1942CA8", Offset = "0x193ECA8", Length = "0x4B8")]
	private void _0024pauImA(bool _1)
	{
		if (!_0024IXECqm)
		{
			return;
		}
		PlayerNetwork playerNetwork = _0024IXECqm;
		double num6;
		double num7;
		double num8 = default;
		if ((object)_0024IXECqm != null)
		{
			if (!playerNetwork.rooms)
			{
				return;
			}
			PlayerNetwork playerNetwork2 = _0024IXECqm;
			if ((object)_0024IXECqm != null && (object)playerNetwork2.rooms != null)
			{
				if (!playerNetwork2.rooms._0024WGppCI)
				{
					return;
				}
				bool flag = !_1;
				object obj = !flag;
				if (obj == null)
				{
					float time = Time.time;
					if (time < _0024rBiAzq)
					{
						return;
					}
				}
				float time2 = Time.time;
				double num = ((!((double)sendRate < 1.0)) ? ((double)sendRate) : 1.0);
				double num2 = 1.0 / num;
				float num3 = time2 + (float)num2;
				_0024rBiAzq = num3;
				if (_0024lUeiTJ != null)
				{
					byte[] array = default;
					array[0] = 6;
					if (_0024lUeiTJ != null)
					{
						byte[] array2 = default;
						array2[1] = (byte)_0024laaQvz;
						byte[] array3 = _0024lUeiTJ;
						if (_0024lUeiTJ != null)
						{
							bool flag2 = array3.Length < 2;
							object obj2 = !flag2;
							object obj3 = array3.Length - 2;
							bool flag3 = obj3 == null;
							object obj4 = ~obj2;
							object obj5 = obj4 | flag3;
							if (obj5 != null)
							{
								goto IL_0938;
							}
							array3[2] = (byte)_0024nDaZvg;
							bool flag4 = _0024qmAVTv < 0f;
							double num4 = 0.0;
							if (!flag4)
							{
								bool flag5 = !((double)_0024qmAVTv > 1.0);
								num4 = _0024qmAVTv;
								if (!flag5)
								{
									num4 = 1.0;
								}
							}
							double num5 = num4 * 1132396544.0;
							// not recovered: Method not found @3AE3D50
							if (num5 < 0.0)
							{
								if (num5 == -0.5)
								{
									num6 = -1.0;
									num7 = num8;
									goto IL_09a5;
								}
								num7 = num5 + -0.5;
								// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
							}
							else
							{
								if (num5 == 0.5)
								{
									num6 = 1.0;
									num7 = num8;
									goto IL_09a5;
								}
								num7 = num5 + 0.5;
								// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
							}
							goto IL_09ef;
						}
					}
				}
			}
		}
		goto IL_092a;
		IL_0a77:
		int _2 = default;
		byte[] array4;
		if (_0024lUeiTJ != null)
		{
			bool flag6 = _2 < array4.Length;
			object obj6 = !flag6;
			if (obj6 != null)
			{
				goto IL_0938;
			}
			object obj7 = _0024lUeiTJ + _2;
			if ((object)_0024IXECqm != null)
			{
				int _3 = _2 + 1;
				_0024IXECqm._0024JyIUcS(_0024lUeiTJ, _3, _1);
				return;
			}
		}
		goto IL_092a;
		IL_0938:
		throw new IndexOutOfRangeException();
		IL_09ef:
		double num11;
		double num12;
		if (_0024lUeiTJ != null)
		{
			byte[] array5 = default;
			array5[3] = (byte)(int)num7;
			_0024uXIFMp(ref _2, _0024MELCFn);
			byte[] array6 = _0024lUeiTJ;
			if (_0024lUeiTJ != null)
			{
				bool flag7 = _2 < array6.Length;
				object obj8 = !flag7;
				if (obj8 != null)
				{
					goto IL_0938;
				}
				object obj9 = _0024lUeiTJ + _2;
				_ = _0024WdpXRj;
				byte[] array7 = _0024lUeiTJ;
				if (_0024lUeiTJ != null)
				{
					object obj10 = _2 + 1;
					bool flag8 = (nint)obj10 < array7.Length;
					object obj11 = !flag8;
					if (obj11 != null)
					{
						goto IL_0938;
					}
					object obj12 = (object)_0024lUeiTJ + obj10;
					_ = _0024cvSeOf;
					byte[] array8 = _0024lUeiTJ;
					if (_0024lUeiTJ != null)
					{
						object obj13 = _2 + 2;
						bool flag9 = (nint)obj13 < array8.Length;
						object obj14 = !flag9;
						if (obj14 != null)
						{
							goto IL_0938;
						}
						object obj15 = (object)_0024lUeiTJ + obj13;
						_ = _0024kgmDSW;
						if ((object)_0024MwWfoP != null)
						{
							Vector3 position = _0024MwWfoP.position;
							_0024VhTJQx(ref _2, (Vector3)_0024MELCFn);
							if ((object)_0024MwWfoP != null)
							{
								Quaternion rotation = _0024MwWfoP.rotation;
								_0024jpRXfD(ref _2, (Quaternion)_0024MELCFn);
								if ((object)_0024ZrpFxo != null)
								{
									Vector3 position2 = _0024ZrpFxo.position;
									_0024VhTJQx(ref _2, (Vector3)_0024MELCFn);
									if ((object)_0024EQedPe != null)
									{
										Vector3 position3 = _0024EQedPe.position;
										_0024VhTJQx(ref _2, (Vector3)_0024MELCFn);
										if ((object)_0024rJxfMx != null)
										{
											Quaternion rotation2 = _0024rJxfMx.rotation;
											_0024jpRXfD(ref _2, (Quaternion)_0024MELCFn);
											if ((object)_0024InyAsa != null)
											{
												Quaternion rotation3 = _0024InyAsa.rotation;
												_0024jpRXfD(ref _2, (Quaternion)_0024MELCFn);
												_0024VhTJQx(ref _2, _0024avAggf);
												GorillaBodyRig gorillaBodyRig = _0024TBfJHR;
												if ((object)_0024TBfJHR != null)
												{
													bool flag10 = gorillaBodyRig.voiceLevel < 0f;
													double num9 = 0.0;
													if (!flag10)
													{
														bool flag11 = !((double)gorillaBodyRig.voiceLevel > 1.0);
														num9 = gorillaBodyRig.voiceLevel;
														if (!flag11)
														{
															num9 = 1.0;
														}
													}
													array4 = _0024lUeiTJ;
													double num10 = num9 * 1132396544.0;
													// not recovered: Method not found @3AE3D50
													if (num10 < 0.0)
													{
														if (num10 == -0.5)
														{
															num11 = -1.0;
															num12 = num8;
															goto IL_0a2d;
														}
														num12 = num10 + -0.5;
														// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
													}
													else
													{
														if (num10 == 0.5)
														{
															num11 = 1.0;
															num12 = num8;
															goto IL_0a2d;
														}
														num12 = num10 + 0.5;
														// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
													}
													goto IL_0a77;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_092a;
		IL_092a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0938;
		IL_0a2d:
		double num13 = num12 + num11;
		object obj16 = num12 & 1;
		bool flag12 = obj16 == null;
		object obj17 = !flag12;
		if (obj17 != null)
		{
			num12 = num13;
		}
		goto IL_0a77;
		IL_09a5:
		double num14 = num7 + num6;
		object obj18 = num7 & 1;
		bool flag13 = obj18 == null;
		object obj19 = !flag13;
		if (obj19 != null)
		{
			num7 = num14;
		}
		goto IL_09ef;
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1945800", Offset = "0x1941800", Length = "0x498")]
	public void _0024lYtFlL(string _1, byte[] _2, int _3)
	{
		if (_2.Length != 0)
		{
			if (_2[0] != 6)
			{
				if (_2[0] == 7)
				{
					bool flag = (byte)(~(_0024NRvoah ? 1u : 0u)) != 0;
					object obj = !flag;
					if (obj == null)
					{
						IEnumerator routine = _0024jjHKCa();
						Coroutine coroutine = StartCoroutine(routine);
					}
				}
				return;
			}
			bool flag2 = _0024RNniif;
			if (_3 < 9)
			{
				return;
			}
			bool flag3 = !flag2;
			object obj2 = !flag3;
			if (obj2 != null)
			{
				return;
			}
			bool flag4 = _2.Length < 1;
			object obj3 = !flag4;
			object obj4 = _2.Length - 1;
			bool flag5 = obj4 == null;
			object obj5 = ~obj3;
			object obj6 = obj5 | flag5;
			if (obj6 == null && _2.Length != 2)
			{
				bool flag6 = _2.Length < 3;
				object obj7 = !flag6;
				object obj8 = _2.Length - 3;
				bool flag7 = obj8 == null;
				object obj9 = ~obj7;
				object obj10 = obj9 | flag7;
				if (obj10 == null)
				{
					int _4 = default;
					float num = _0024dOzMMq(_2, ref _4);
					bool flag8 = _4 < _2.Length;
					object obj11 = !flag8;
					if (obj11 == null)
					{
						object obj12 = _4 + 1;
						bool flag9 = (nint)obj12 < _2.Length;
						object obj13 = !flag9;
						if (obj13 == null)
						{
							object obj14 = (object)_2 + obj12;
							object obj15 = _2 + _4;
							object obj16 = _4 + 2;
							bool flag10 = (nint)obj16 < _2.Length;
							object obj17 = !flag10;
							if (obj17 == null)
							{
								if (_2[1] == 0)
								{
									if (_0024laaQvz != Stage.Hidden)
									{
										_0024laaQvz = Stage.Hidden;
										_0024DBimSs = false;
										_0024tQSdSv();
										_0024qmAVTv = 0f;
										_0024NEPPsh(0f);
										_0024CpaSyt(_1: false);
									}
									return;
								}
								object obj18 = _4 + 100;
								if ((nint)obj18 > _3)
								{
									return;
								}
								object obj19 = (object)_2 + obj16;
								Vector3 vector = _0024TDyUZl(_2, ref _4);
								_0024ueTJMh = (Vector3)num;
								Quaternion quaternion = _0024KKtiVw(_2, ref _4);
								_0024YOWqWp = (Quaternion)num;
								Vector3 vector2 = _0024TDyUZl(_2, ref _4);
								_0024mevzyS = (Vector3)num;
								Vector3 vector3 = _0024TDyUZl(_2, ref _4);
								_0024lVJQFZ = (Vector3)num;
								Quaternion quaternion2 = _0024KKtiVw(_2, ref _4);
								_0024wsiogm = (Quaternion)num;
								Quaternion quaternion3 = _0024KKtiVw(_2, ref _4);
								_0024tjqLUM = (Quaternion)num;
								Vector3 vector4 = _0024TDyUZl(_2, ref _4);
								bool flag11 = _4 < _2.Length;
								object obj20 = !flag11;
								if (obj20 == null)
								{
									object obj21 = _2 + _4;
									// not recovered: Unmanaged memory load: [v561 @ X8_v14+20]
									float num2 = 0f / 1.1323965E+09f;
									_0024ifgMAg = num2;
									if (_0024laaQvz == Stage.Hidden || _0024nDaZvg != _2[2])
									{
										_0024nDaZvg = _2[2];
										GameObject _5 = _0024TBfJHR.gameObject;
										PlayerColor._0024mNhEMZ(_5, _0024nDaZvg, 0);
										bool flag12 = _0024laaQvz == Stage.Hidden;
										object obj22 = !flag12;
										if (obj22 == null)
										{
											// not recovered: Unmanaged memory load: [v528 @ X11_v4+20]
											_0024xGDoJR = 0;
											// not recovered: Unmanaged memory load: [v98 @ X12_v4+20]
											_0024vgPGfD = 0;
											// not recovered: Unmanaged memory load: [v532 @ X8_v12+20]
											_0024ogyeXt = 0;
											_0024MwWfoP.SetPositionAndRotation(_0024ueTJMh, _0024YOWqWp);
											_0024ZrpFxo.position = _0024mevzyS;
											_0024EQedPe.position = _0024lVJQFZ;
											_0024rJxfMx.SetPositionAndRotation(_0024mevzyS, _0024wsiogm);
											_0024InyAsa.SetPositionAndRotation(_0024lVJQFZ, _0024tjqLUM);
											_0024CpaSyt(_1: true);
										}
									}
									object obj23 = _2[1] - 3;
									bool flag13 = obj23 == null;
									_0024DBimSs = flag13;
									_0024laaQvz = (Stage)_2[1];
									float num3 = (float)(int)_2[3] / 1.1323965E+09f;
									_0024MELCFn = num;
									_0024qmAVTv = num3;
									_0024NEPPsh(num3);
									// not recovered: Unmanaged memory load: [v528 @ X11_v4+20]
									if ((nint)0 != (int)_0024xGDoJR)
									{
										// not recovered: Unmanaged memory load: [v528 @ X11_v4+20]
										_0024xGDoJR = 0;
										_0024yHERCl((Vector3)num, 1f);
									}
									// not recovered: Unmanaged memory load: [v98 @ X12_v4+20]
									if ((nint)0 != (int)_0024vgPGfD)
									{
										// not recovered: Unmanaged memory load: [v98 @ X12_v4+20]
										_0024vgPGfD = 0;
										_0024SUcMTm();
									}
									// not recovered: Unmanaged memory load: [v532 @ X8_v12+20]
									if ((nint)0 != (int)_0024ogyeXt)
									{
										// not recovered: Unmanaged memory load: [v532 @ X8_v12+20]
										_0024ogyeXt = 0;
										_0024CiqyPf();
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1943BD8", Offset = "0x193FBD8", Length = "0x34C")]
	private void _0024odvgcx()
	{
		float deltaTime = Time.deltaTime;
		float num = deltaTime * -15f;
		// not recovered: Method not found @3AE3DA0
		double num2 = 1.0 - (double)num;
		Vector3 position = _0024MwWfoP.position;
		bool flag = num2 < 0.0;
		double num3 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num2 > 1.0);
			num3 = num2;
			if (!flag2)
			{
				num3 = 1.0;
			}
		}
		float num4 = (float)_0024ueTJMh - num;
		float num5 = num4 * (float)num3;
		Vector3 position2 = (Vector3)(num + num5);
		_0024MwWfoP.position = position2;
		Quaternion rotation = _0024MwWfoP.rotation;
		Quaternion a = default;
		Quaternion b = default;
		Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, (float)num2);
		_0024MwWfoP.rotation = (Quaternion)num2;
		Vector3 position3 = _0024ZrpFxo.position;
		bool flag3 = num2 < 0.0;
		double num6 = 0.0;
		if (!flag3)
		{
			bool flag4 = !(num2 > 1.0);
			num6 = num2;
			if (!flag4)
			{
				num6 = 1.0;
			}
		}
		float num7 = (float)_0024mevzyS - (float)num2;
		float num8 = num7 * (float)num6;
		Vector3 vector = (Vector3)(num2 + (double)num8);
		_0024ZrpFxo.position = vector;
		Vector3 position4 = _0024EQedPe.position;
		bool flag5 = num2 < 0.0;
		double num9 = 0.0;
		if (!flag5)
		{
			bool flag6 = !(num2 > 1.0);
			num9 = num2;
			if (!flag6)
			{
				num9 = 1.0;
			}
		}
		object obj = _0024lVJQFZ - vector;
		double num10 = (double)obj * num9;
		Vector3 position5 = vector + num10;
		_0024EQedPe.position = position5;
		Vector3 position6 = _0024ZrpFxo.position;
		Quaternion rotation2 = _0024rJxfMx.rotation;
		Quaternion quaternion2 = Quaternion.Internal_Slerp(in a, in b, (float)num2);
		_0024rJxfMx.SetPositionAndRotation(position5, (Quaternion)num2);
		Vector3 position7 = _0024EQedPe.position;
		Quaternion rotation3 = _0024InyAsa.rotation;
		Quaternion quaternion3 = Quaternion.Internal_Slerp(in a, in b, (float)num2);
		_0024InyAsa.SetPositionAndRotation(position5, (Quaternion)num2);
		GorillaBodyRig gorillaBodyRig = _0024TBfJHR;
		object obj2 = 10600448 + 3584;
		object obj3 = _0024laaQvz - 4;
		bool flag7 = obj3 == null;
		// not recovered: Unmanaged memory load: [v45 @ X10_v3+v155 @ Z_v8 (System.Boolean)*4]
		gorillaBodyRig.leftGripInput = 0f;
		GorillaBodyRig gorillaBodyRig2 = _0024TBfJHR;
		gorillaBodyRig2.rightGripInput = gorillaBodyRig2.leftGripInput;
		GorillaBodyRig gorillaBodyRig3 = _0024TBfJHR;
		gorillaBodyRig3.voiceLevel = _0024ifgMAg;
	}

	[IteratorStateMachine(typeof(_0024G))]
	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1945C98", Offset = "0x1941C98", Length = "0x6C")]
	private IEnumerator _0024jjHKCa()
	{
		// not recovered: Unmanaged memory load: [3CD5168]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1945EC0", Offset = "0x1941EC0", Length = "0x1E0")]
	private void _0024sWkvlz(float _1)
	{
		bool flag = _0024LdOlpb;
		UnityEngine.Object obj = _0024LdOlpb;
		bool flag2 = !flag;
		double num = 24.0;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [v66 @ X0_v6 (UnityEngine.Object)+28]
			num = 0.0;
		}
		bool flag3 = obj;
		UnityEngine.Object obj2 = _0024LdOlpb;
		bool flag4 = !flag3;
		object obj3 = 0;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [v89 @ X0_v8 (UnityEngine.Object)+20]
			obj3 = 0;
		}
		bool flag5 = obj2;
		bool flag6 = !flag5;
		float num2 = 0f;
		if (!flag6)
		{
			RetroStyle retroStyle = _0024LdOlpb;
			num2 = retroStyle.textureWarp;
		}
		bool flag7 = num < 0.0;
		object obj4 = !flag7;
		bool flag8 = num == 0.0;
		// not recovered: Unmanaged memory load: [3CD5170]
		object obj5 = 0;
		object obj6 = !flag8;
		object obj7 = obj4 & obj6;
		object obj8 = ~obj7;
		double num3 = ((obj8 != null) ? 1115684864.0 : num);
		double num6;
		if (_1 < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD5180]
			object obj9 = 0;
			double num4 = 3.0 - num3;
			double num5 = num4 * 0.0;
			float value = (float)num3 + (float)num5;
			Shader.SetGlobalFloat((string)obj9, value);
			num6 = 0.0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD5180]
			object obj10 = 0;
			float num7 = _1 - 1f;
			bool flag9 = num7 < 0f;
			bool flag10 = num7 == 0f;
			object obj11 = (double)_1 ^ 1.0;
			object obj12 = _1 ^ num7;
			object obj13 = obj11 & obj12;
			bool flag11 = (nint)obj13 < 0;
			double num8 = 3.0 - num3;
			bool flag12 = flag9 == flag11;
			object obj14 = !flag10;
			object obj15 = flag12 & obj14;
			object obj16 = ~obj15;
			float num9 = ((obj16 != null) ? _1 : 1f);
			float num10 = num9 * (float)num8;
			float value2 = (float)num3 + num10;
			Shader.SetGlobalFloat((string)obj10, value2);
			bool flag13 = !((double)_1 > 1.0);
			num6 = _1;
			if (!flag13)
			{
				num6 = 1.0;
			}
		}
		// not recovered: Unmanaged memory load: [3CD5178]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [A1DE4C]
		object obj18 = 0 - obj3;
		double num11 = (double)obj18 * num6;
		float value3 = (float)obj3 + (float)num11;
		Shader.SetGlobalFloat((string)obj5, value3);
		bool flag14 = _1 < 0f;
		double num12 = 0.0;
		if (!flag14)
		{
			bool flag15 = !((double)_1 > 1.0);
			num12 = _1;
			if (!flag15)
			{
				num12 = 1.0;
			}
		}
		double num13 = 1.0 - (double)num2;
		double num14 = num13 * num12;
		float value4 = num2 + (float)num14;
		Shader.SetGlobalFloat((string)obj17, value4);
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1942BA4", Offset = "0x193EBA4", Length = "0x104")]
	private void _0024tQSdSv()
	{
		Transform[] array = _0024wvjFdN;
		object obj = 4;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj - 4;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj4 < array.Length;
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			bool flag2 = obj2 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v168 @ X8_v6 (UnityEngine.Transform[])+v131 @ X23_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				Transform[] array2 = _0024wvjFdN;
				bool flag3 = (nint)obj4 < array2.Length;
				object obj7 = !flag3;
				if (obj7 != null)
				{
					break;
				}
				Quaternion[] array3 = _0024DQxnFh;
				bool flag4 = (nint)obj4 < array3.Length;
				object obj8 = !flag4;
				if (obj8 != null)
				{
					break;
				}
				object obj9 = (object)array3 + obj3;
				// not recovered: Unmanaged memory load: [v149 @ X8_v11 (UnityEngine.Transform[])+v131 @ X23_v5*8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v280 @ X8_v12+20]
				((Transform)num).localRotation = (Quaternion)0;
			}
			array = _0024wvjFdN;
			obj++;
			obj3 += 16;
			bool flag5 = _0024wvjFdN == null;
			object obj10 = !flag5;
			if (obj10 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1945688", Offset = "0x1941688", Length = "0xC4")]
	private void _0024uXIFMp(ref int _1, float _2)
	{
		byte[] array = _0024lUeiTJ;
		int value = _1.m_value + 1;
		_1.m_value = value;
		if (_0024lUeiTJ == null)
		{
			goto IL_026b;
		}
		bool flag = _1.m_value < array.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _0024lUeiTJ + _1.m_value;
			byte[] array2 = _0024lUeiTJ;
			int value2 = _1.m_value + 1;
			_1.m_value = value2;
			if (_0024lUeiTJ == null)
			{
				goto IL_026b;
			}
			bool flag2 = _1.m_value < array2.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2 >> 8;
				object obj5 = _0024lUeiTJ + _1.m_value;
				byte[] array3 = _0024lUeiTJ;
				int value3 = _1.m_value + 1;
				_1.m_value = value3;
				if (_0024lUeiTJ == null)
				{
					goto IL_026b;
				}
				bool flag3 = _1.m_value < array3.Length;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					object obj7 = _2 >> 16;
					object obj8 = _0024lUeiTJ + _1.m_value;
					byte[] array4 = _0024lUeiTJ;
					int value4 = _1.m_value + 1;
					_1.m_value = value4;
					if (_0024lUeiTJ == null)
					{
						goto IL_026b;
					}
					bool flag4 = _1.m_value < array4.Length;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						object obj10 = _2 >> 24;
						object obj11 = _0024lUeiTJ + _1.m_value;
						return;
					}
				}
			}
		}
		goto IL_0279;
		IL_026b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0279;
		IL_0279:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x194574C", Offset = "0x194174C", Length = "0x4C")]
	private void _0024VhTJQx(ref int _1, Vector3 _2)
	{
		_0024uXIFMp(ref _1, (float)_2);
		float _3 = default;
		_0024uXIFMp(ref _1, _3);
		float _4 = default;
		_0024uXIFMp(ref _1, _4);
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1945798", Offset = "0x1941798", Length = "0x68")]
	private void _0024jpRXfD(ref int _1, Quaternion _2)
	{
		_0024uXIFMp(ref _1, (float)_2);
		float _3 = default;
		_0024uXIFMp(ref _1, _3);
		float _4 = default;
		_0024uXIFMp(ref _1, _4);
		float _5 = default;
		_0024uXIFMp(ref _1, _5);
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1945D04", Offset = "0x1941D04", Length = "0x80")]
	private static float _0024dOzMMq(byte[] _1, ref int _2)
	{
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2.m_value + 2;
				bool flag3 = (nint)obj4 < _1.Length;
				object obj5 = !flag3;
				if (obj5 == null)
				{
					object obj6 = _2.m_value + 3;
					bool flag4 = (nint)obj6 < _1.Length;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						object obj8 = (object)_1 + obj2;
						object obj9 = _1 + _2.m_value;
						object obj10 = _1 + 32;
						int value = _2.m_value + 4;
						_2.m_value = value;
						// not recovered: Unmanaged memory load: [v127 @ X12_v4+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v126 @ X11_v3+20]
						object obj11 = num | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v81 @ X9_v3]
						object obj12 = obj11 | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v80 @ X10_v3]
						return obj12 | 0;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1945D84", Offset = "0x1941D84", Length = "0x54")]
	private static Vector3 _0024TDyUZl(byte[] _1, ref int _2)
	{
		float num = _0024dOzMMq(_1, ref _2);
		float num2 = _0024dOzMMq(_1, ref _2);
		float num3 = _0024dOzMMq(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1945DD8", Offset = "0x1941DD8", Length = "0xC0")]
	private static Quaternion _0024KKtiVw(byte[] _1, ref int _2)
	{
		float num = _0024dOzMMq(_1, ref _2);
		float num2 = _0024dOzMMq(_1, ref _2);
		float num3 = _0024dOzMMq(_1, ref _2);
		float num4 = _0024dOzMMq(_1, ref _2);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj = default;
		if ((nint)obj < 0)
		{
		}
		return (Quaternion)_1;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x19460A0", Offset = "0x19420A0", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5188]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1946120", Offset = "0x1942120", Length = "0x184")]
	private void _0024cfSIsi()
	{
		if (~(_0024FbYIFp ? 1u : 0u) != 0)
		{
			return;
		}
		bool flag = (byte)(~(_0024NRvoah ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			StopAllCoroutines();
			_0024laaQvz = Stage.Hidden;
			_0024DBimSs = false;
			_0024tQSdSv();
			_0024qmAVTv = 0f;
			_0024NEPPsh(0f);
			_0024CpaSyt(_1: false);
			if ((bool)_0024gjPVIx && _0024gjPVIx.enabled)
			{
				_0024gjPVIx.enabled = false;
			}
			if ((bool)_0024wgupDE)
			{
				_0024wgupDE.Stop();
			}
			// not recovered: Method not found @26BF84C
			// not recovered: Method not found @26BF84C
			// not recovered: Method not found @26BF84C
			if ((bool)_0024LdOlpb)
			{
				_0024sWkvlz(0f);
			}
			bool flag2 = _0024RNniif;
			_0024sBBowS = flag2;
			if (isActiveAndEnabled)
			{
				IEnumerator routine = _0024YSuqqs();
				Coroutine coroutine = StartCoroutine(routine);
			}
		}
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x19462A4", Offset = "0x19422A4", Length = "0xD4")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5188]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
		if ((bool)_0024LdOlpb)
		{
			_0024sWkvlz(0f);
		}
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1946378", Offset = "0x1942378", Length = "0xDC")]
	private void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD5050]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v5+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v79 @ X8_v9+98]
			object obj5 = 0;
			obj5 = 0;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1946454", Offset = "0x1942454", Length = "0x2B8")]
	public MimicBot()
	{
		// not recovered: Unmanaged memory load: [3CD5190]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD51B0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj4 = 0;
		lifetime = 120f;
		// not recovered: Unmanaged memory load: [A204E0]
		firstSpawnDelay = (Vector2)0;
		// not recovered: Unmanaged memory load: [A218A0]
		spawnChance = 0f;
		LayerMask layerMask = -261;
		sightLayers = layerMask;
		// not recovered: Unmanaged memory load: [A1E240]
		walkSpeed = 0f;
		// not recovered: Unmanaged memory load: [A1C780]
		swingTime = 0f;
		// not recovered: Unmanaged memory load: [A218B0]
		walkTime = (Vector2)0;
		// not recovered: Unmanaged memory load: [A20FD0]
		standChance = 0f;
		// not recovered: Unmanaged memory load: [A1EE50]
		bounceGravity = 0f;
		// not recovered: Unmanaged memory load: [A1FFB0]
		nearDistance = 0f;
		// not recovered: Unmanaged memory load: [A21170]
		stretchTime = 0f;
		// not recovered: Unmanaged memory load: [A1EBE0]
		jawStretch = 0f;
		// not recovered: Unmanaged memory load: [A218C0]
		minChaseSpeed = 0f;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1D068]
		twitchSpeed = 0f;
		// not recovered: Unmanaged memory load: [A1EBF0]
		yellPitch = 0f;
		object obj6 = obj5;
		_0024pBjitE = 0f;
		// not recovered: Unmanaged memory load: [v101 @ X8_v14+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v103 @ X8_v15+C]
		_0024OpCBuu = (Vector3)0;
		// not recovered: Unmanaged memory load: [v103 @ X8_v15+14]
		_ = 0;
		// not recovered: Unmanaged memory load: [v108 @ X8_v16+98]
		object obj10 = 0;
		object obj11 = this + 484;
		_0024gDOeEh = -1;
		_0024zWFuIb = 0f;
		obj11 = obj10;
		_0024tqkpUm = 1f;
		_0024lDUBuK = 1f;
		_0024FmaycP = 1;
		_0024ExLoai = 4f;
		// not recovered: Unmanaged memory load: [v108 @ X8_v16+98]
		object obj12 = 0;
		_0024dEJdiv = (Quaternion)obj12;
		List<_0024XCVPTZ> list = new List<_0024XCVPTZ>();
		object obj13 = this + 656;
		_0024zuaYzR = list;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj14 = this + 664;
		_0024bBkcZw = (Dictionary<string, float>)(object)dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, Vector3> dictionary2 = new Dictionary<System.__Canon, Vector3>();
		object obj15 = this + 672;
		_0024GmnuhQ = (Dictionary<string, Vector3>)(object)dictionary2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary3 = new Dictionary<System.__Canon, float>();
		object obj16 = this + 680;
		_0024weNYeu = (Dictionary<string, float>)(object)dictionary3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		_0024lUeiTJ = array;
		object obj17 = this + 720;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
