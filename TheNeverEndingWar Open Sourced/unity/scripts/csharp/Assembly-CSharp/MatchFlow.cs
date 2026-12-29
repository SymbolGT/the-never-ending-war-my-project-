using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x20001C9")]
public class MatchFlow : MonoBehaviour
{
	[Token(Token = "0x20001CA")]
	private class _0024mXlxUE
	{
		[Token(Token = "0x40013EE")]
		[FieldOffset(Offset = "0x10")]
		public GorillaBodyRig _0024FtanBA;

		[Token(Token = "0x40013EF")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024wLVcAp;

		[Token(Token = "0x40013F0")]
		[FieldOffset(Offset = "0x20")]
		public Transform _0024twLbfk;

		[Token(Token = "0x40013F1")]
		[FieldOffset(Offset = "0x28")]
		public Transform _0024NJTYBq;

		[Token(Token = "0x6000FA2")]
		[Address(RVA = "0x19FA2B4", Offset = "0x19F62B4", Length = "0x8")]
		public _0024mXlxUE()
		{
		}
	}

	[Token(Token = "0x20001DB")]
	public class _0024dC
	{
	}

	[Token(Token = "0x20001DC")]
	public class _0024Yc
	{
	}

	[Token(Token = "0x20001DD")]
	public class _0024eC
	{
	}

	[Token(Token = "0x20001DE")]
	public class _0024DC
	{
	}

	[Token(Token = "0x20001DF")]
	public class _0024bC
	{
	}

	[Token(Token = "0x20001E0")]
	public class _0024AC
	{
	}

	[Token(Token = "0x20001E1")]
	public class _0024BC
	{
	}

	[Token(Token = "0x20001E2")]
	public class _0024Zc
	{
	}

	[Token(Token = "0x20001E3")]
	public class _0024aC
	{
	}

	[Token(Token = "0x20001E4")]
	public class _0024zc
	{
	}

	[Token(Token = "0x20001E5")]
	public class _0024cC
	{
	}

	[Token(Token = "0x20001E6")]
	public class _0024CC
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x40013B6")]
	private static MatchFlow _0024ueIhQd;

	[Token(Token = "0x40013B7")]
	[FieldOffset(Offset = "0x20")]
	public Transform room;

	[Token(Token = "0x40013B8")]
	[FieldOffset(Offset = "0x28")]
	public Transform standPoint;

	[Token(Token = "0x40013B9")]
	[FieldOffset(Offset = "0x30")]
	public GameObject[] maps;

	[Token(Token = "0x40013BA")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] mapViews;

	[Token(Token = "0x40013BB")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] pedestals;

	[Token(Token = "0x40013BC")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshPro title;

	[Token(Token = "0x40013BD")]
	[FieldOffset(Offset = "0x50")]
	public TextMeshPro status;

	[Token(Token = "0x40013BE")]
	[FieldOffset(Offset = "0x58")]
	public Transform bar;

	[Token(Token = "0x40013BF")]
	[FieldOffset(Offset = "0x60")]
	public Material picture;

	[Token(Token = "0x40013C0")]
	[FieldOffset(Offset = "0x68")]
	public Material fadeMaterial;

	[Token(Token = "0x40013C1")]
	[FieldOffset(Offset = "0x70")]
	public float beamLength;

	[Token(Token = "0x40013C2")]
	[FieldOffset(Offset = "0x74")]
	public float beamWidth;

	[Token(Token = "0x40013C3")]
	[FieldOffset(Offset = "0x78")]
	public float displayHeadHeight;

	[Token(Token = "0x40013C4")]
	[FieldOffset(Offset = "0x7C")]
	public float seatHeight;

	[Token(Token = "0x40013C5")]
	[FieldOffset(Offset = "0x80")]
	public Light sun;

	[Token(Token = "0x40013C6")]
	[FieldOffset(Offset = "0x88")]
	public Light[] spots;

	[Token(Token = "0x40013C7")]
	[FieldOffset(Offset = "0x90")]
	public Vector2 spotPower;

	[Token(Token = "0x40013C8")]
	[FieldOffset(Offset = "0x98")]
	public Vector3 choiceSpot;

	[Token(Token = "0x40013C9")]
	[FieldOffset(Offset = "0xA4")]
	public Vector3 outfitSpot;

	[Token(Token = "0x40013CA")]
	[FieldOffset(Offset = "0xB0")]
	public Vector3 loadoutSpot;

	[Token(Token = "0x40013CB")]
	[FieldOffset(Offset = "0xBC")]
	public float loadoutTurn;

	[Token(Token = "0x40013CC")]
	[FieldOffset(Offset = "0xC0")]
	public AudioClip music;

	[Token(Token = "0x40013CD")]
	[FieldOffset(Offset = "0xC8")]
	public float musicVolume;

	[Token(Token = "0x40013CE")]
	[FieldOffset(Offset = "0xCC")]
	public float musicFadeIn;

	[Token(Token = "0x40013CF")]
	[FieldOffset(Offset = "0xD0")]
	public float musicFadeOut;

	[Range(0f, 1f)]
	[Token(Token = "0x40013D0")]
	[FieldOffset(Offset = "0xD4")]
	public float foveation;

	[CompilerGenerated]
	[Token(Token = "0x40013D1")]
	[FieldOffset(Offset = "0xD8")]
	private bool _0024oKmcUV;

	[CompilerGenerated]
	[Token(Token = "0x40013D2")]
	[FieldOffset(Offset = "0xD9")]
	private bool _0024cKAtAM;

	[Token(Token = "0x40013D3")]
	private static readonly string[] _0024pOuLPQ;

	[Token(Token = "0x40013D4")]
	[FieldOffset(Offset = "0xE0")]
	private readonly float[] _0024xwvARl;

	[Token(Token = "0x40013D5")]
	private static readonly Vector3 _0024fFHhqz;

	[Token(Token = "0x40013D6")]
	[FieldOffset(Offset = "0xE8")]
	private LoadingBoard _0024xbGSMv;

	[Token(Token = "0x40013D7")]
	private static readonly string[] _0024FcCgmL;

	[Token(Token = "0x40013D8")]
	[FieldOffset(Offset = "0xF0")]
	private readonly LineRenderer[] _0024aQymvt;

	[Token(Token = "0x40013D9")]
	[FieldOffset(Offset = "0xF8")]
	private readonly bool[] _0024bmDZIa;

	[Token(Token = "0x40013DA")]
	[FieldOffset(Offset = "0x100")]
	private readonly List<GameObject> _0024JjcDWJ;

	[Token(Token = "0x40013DB")]
	[FieldOffset(Offset = "0x108")]
	private readonly List<_0024mXlxUE> _0024CSkFmi;

	[Token(Token = "0x40013DC")]
	[FieldOffset(Offset = "0x110")]
	private Player _0024ttkkCp;

	[Token(Token = "0x40013DD")]
	[FieldOffset(Offset = "0x118")]
	private Rigidbody _0024OMVCfT;

	[Token(Token = "0x40013DE")]
	[FieldOffset(Offset = "0x120")]
	private RigidbodyConstraints _0024bchSSG;

	[Token(Token = "0x40013DF")]
	[FieldOffset(Offset = "0x124")]
	private bool _0024wwqtey;

	[Token(Token = "0x40013E0")]
	[FieldOffset(Offset = "0x128")]
	private int _0024OuRpsO;

	[Token(Token = "0x40013E1")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024xEzOEk;

	[Token(Token = "0x40013E2")]
	[FieldOffset(Offset = "0x130")]
	private int _0024dIlSQi;

	[Token(Token = "0x40013E3")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024yfyhXf;

	[Token(Token = "0x40013E4")]
	[FieldOffset(Offset = "0x138")]
	private Material _0024CLBzCD;

	[Token(Token = "0x40013E5")]
	[FieldOffset(Offset = "0x140")]
	private AudioSource _0024oSDJOG;

	[Token(Token = "0x40013E6")]
	[FieldOffset(Offset = "0x148")]
	private float _0024LbsdCn;

	[Token(Token = "0x40013E7")]
	[FieldOffset(Offset = "0x14C")]
	private float _0024FUPQtM;

	[Token(Token = "0x40013E8")]
	[FieldOffset(Offset = "0x150")]
	private bool _0024YsWynl;

	[Token(Token = "0x40013E9")]
	[FieldOffset(Offset = "0x151")]
	private bool _0024kfgjds;

	[Token(Token = "0x40013EA")]
	[FieldOffset(Offset = "0x158")]
	private FloorRest _0024ZxhPXT;

	[Token(Token = "0x40013EB")]
	[FieldOffset(Offset = "0x160")]
	private float _0024mxKqLx;

	[Token(Token = "0x40013EC")]
	[FieldOffset(Offset = "0x168")]
	private readonly float[] _0024oIqFVX;

	[Token(Token = "0x40013ED")]
	[FieldOffset(Offset = "0x170")]
	private readonly List<XRInputSubsystem> _0024fzjsan;

	[Token(Token = "0x17000207")]
	public static MatchFlow _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F67")]
		[Address(RVA = "0x19F7B54", Offset = "0x19F3B54", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F68")]
		[Address(RVA = "0x19F7BAC", Offset = "0x19F3BAC", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x17000208")]
	public bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F69")]
		[Address(RVA = "0x19F7C14", Offset = "0x19F3C14", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F6A")]
		[Address(RVA = "0x19F7C1C", Offset = "0x19F3C1C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000209")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F6B")]
		[Address(RVA = "0x19F7C24", Offset = "0x19F3C24", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F6C")]
		[Address(RVA = "0x19F7C2C", Offset = "0x19F3C2C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020A")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6000F6F")]
		[Address(RVA = "0x19F7D60", Offset = "0x19F3D60", Length = "0x44")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700020B")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000F7A")]
		[Address(RVA = "0x19F91E0", Offset = "0x19F51E0", Length = "0x6C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000F6D")]
	[Address(RVA = "0x19F7C34", Offset = "0x19F3C34", Length = "0x98")]
	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_0024dC))]
	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0x19F7CCC", Offset = "0x19F3CCC", Length = "0x6C")]
	private IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x6000F70")]
	[Address(RVA = "0x19F7DA4", Offset = "0x19F3DA4", Length = "0x1FC")]
	public static void _0024gLLaQY(Action<bool> _1)
	{
	}

	[Token(Token = "0x6000F71")]
	[Address(RVA = "0x19F7FA8", Offset = "0x19F3FA8", Length = "0x990")]
	public static void _0024yAPEjB()
	{
	}

	[IteratorStateMachine(typeof(_0024Yc))]
	[Token(Token = "0x6000F72")]
	[Address(RVA = "0x19F8938", Offset = "0x19F4938", Length = "0x6C")]
	private IEnumerator _0024Ylxemz()
	{
		return null;
	}

	[Token(Token = "0x6000F73")]
	[Address(RVA = "0x19F89CC", Offset = "0x19F49CC", Length = "0x1AC")]
	private void _0024aToWMR()
	{
	}

	[Token(Token = "0x6000F74")]
	[Address(RVA = "0x19F8B78", Offset = "0x19F4B78", Length = "0x178")]
	private void _0024rJZYcz()
	{
	}

	[Token(Token = "0x6000F75")]
	[Address(RVA = "0x19F8CF0", Offset = "0x19F4CF0", Length = "0x130")]
	private void _0024OVCubu()
	{
	}

	[Token(Token = "0x6000F76")]
	[Address(RVA = "0x19F8E20", Offset = "0x19F4E20", Length = "0xA0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000F77")]
	[Address(RVA = "0x19F8EC0", Offset = "0x19F4EC0", Length = "0xA0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000F78")]
	[Address(RVA = "0x19F8F60", Offset = "0x19F4F60", Length = "0x114")]
	private static void _0024prQSzu()
	{
	}

	[Token(Token = "0x6000F79")]
	[Address(RVA = "0x19F9074", Offset = "0x19F5074", Length = "0x16C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000F7B")]
	[Address(RVA = "0x19F924C", Offset = "0x19F524C", Length = "0xC")]
	private void _0024LCJBwz(XRInputSubsystem _1)
	{
	}

	[Token(Token = "0x6000F7C")]
	[Address(RVA = "0x19F9258", Offset = "0x19F5258", Length = "0x10")]
	private void OnApplicationFocus(bool _1)
	{
	}

	[Token(Token = "0x6000F7D")]
	[Address(RVA = "0x19F9268", Offset = "0x19F5268", Length = "0x10")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x6000F7E")]
	[Address(RVA = "0x19F9278", Offset = "0x19F5278", Length = "0xE0")]
	private static bool _0024FpwTeG()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_0024eC))]
	[Token(Token = "0x6000F7F")]
	[Address(RVA = "0x19F9358", Offset = "0x19F5358", Length = "0x58")]
	private IEnumerator _0024tRPYlc()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024DC))]
	[Token(Token = "0x6000F80")]
	[Address(RVA = "0x19F93D8", Offset = "0x19F53D8", Length = "0x6C")]
	private IEnumerator _0024BkGhMQ()
	{
		return null;
	}

	[Token(Token = "0x6000F81")]
	[Address(RVA = "0x19F946C", Offset = "0x19F546C", Length = "0x10C")]
	private void _0024jDGlar()
	{
	}

	[Token(Token = "0x6000F82")]
	[Address(RVA = "0x19F97BC", Offset = "0x19F57BC", Length = "0x1DC")]
	private bool _0024qmIsJu()
	{
		return false;
	}

	[Token(Token = "0x6000F83")]
	[Address(RVA = "0x19F9998", Offset = "0x19F5998", Length = "0x134")]
	private void _0024xvkztg(bool _1)
	{
	}

	[Token(Token = "0x6000F84")]
	[Address(RVA = "0x19F9ACC", Offset = "0x19F5ACC", Length = "0x1E0")]
	private void _0024rABUmC()
	{
	}

	[Token(Token = "0x6000F85")]
	[Address(RVA = "0x19F9664", Offset = "0x19F5664", Length = "0x158")]
	private void _0024ICrXBV()
	{
	}

	[IteratorStateMachine(typeof(_0024bC))]
	[Token(Token = "0x6000F86")]
	[Address(RVA = "0x19F9CAC", Offset = "0x19F5CAC", Length = "0x6C")]
	private IEnumerator _0024boLtui()
	{
		return null;
	}

	[Token(Token = "0x6000F87")]
	[Address(RVA = "0x19F9D40", Offset = "0x19F5D40", Length = "0x4AC")]
	private GameObject _0024PZRvGx(GameObject _1, Transform _2)
	{
		return null;
	}

	[Token(Token = "0x6000F88")]
	[Address(RVA = "0x19FA1EC", Offset = "0x19F61EC", Length = "0xC8")]
	private static Transform _0024ybpOkR(Transform _1, string _2, Vector3 _3)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024AC))]
	[Token(Token = "0x6000F89")]
	[Address(RVA = "0x19FA2BC", Offset = "0x19F62BC", Length = "0x6C")]
	private IEnumerator _0024XvoyHb()
	{
		return null;
	}

	[Token(Token = "0x6000F8A")]
	[Address(RVA = "0x19FA350", Offset = "0x19F6350", Length = "0xC8")]
	private void _0024BACOGT(Camera _1)
	{
	}

	[IteratorStateMachine(typeof(_0024BC))]
	[Token(Token = "0x6000F8B")]
	[Address(RVA = "0x19FA418", Offset = "0x19F6418", Length = "0x6C")]
	private IEnumerator _0024TdmGrH()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024Zc))]
	[Token(Token = "0x6000F8C")]
	[Address(RVA = "0x19FA4AC", Offset = "0x19F64AC", Length = "0x6C")]
	private IEnumerator _0024QuBwot()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024aC))]
	[Token(Token = "0x6000F8D")]
	[Address(RVA = "0x19FA540", Offset = "0x19F6540", Length = "0x6C")]
	private IEnumerator _0024kAUWUe()
	{
		return null;
	}

	[Token(Token = "0x6000F8E")]
	[Address(RVA = "0x19FA5D4", Offset = "0x19F65D4", Length = "0x1BC")]
	private void _0024xphBWc()
	{
	}

	[Token(Token = "0x6000F8F")]
	[Address(RVA = "0x19FA790", Offset = "0x19F6790", Length = "0x260")]
	private void _0024uCOLUZ()
	{
	}

	[IteratorStateMachine(typeof(_0024zc))]
	[Token(Token = "0x6000F90")]
	[Address(RVA = "0x19FA9F0", Offset = "0x19F69F0", Length = "0x6C")]
	private IEnumerator _0024aklfyW()
	{
		return null;
	}

	[Token(Token = "0x6000F91")]
	[Address(RVA = "0x19FAA84", Offset = "0x19F6A84", Length = "0x9C")]
	private static bool _0024OYFQbM(InputDevice _1)
	{
		return false;
	}

	[Token(Token = "0x6000F92")]
	[Address(RVA = "0x19FAB20", Offset = "0x19F6B20", Length = "0x790")]
	private void _0024bSYbkP()
	{
	}

	[Token(Token = "0x6000F93")]
	[Address(RVA = "0x19FB2C4", Offset = "0x19F72C4", Length = "0x10")]
	private static Vector3 _0024ZoQaUv(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x6000F94")]
	[Address(RVA = "0x19FB2B0", Offset = "0x19F72B0", Length = "0x8")]
	private static Vector3 _0024dpcjdn(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x6000F95")]
	[Address(RVA = "0x19FB2B8", Offset = "0x19F72B8", Length = "0xC")]
	private static Quaternion _0024LjMIcT(Quaternion _1)
	{
		return default;
	}

	[Token(Token = "0x6000F96")]
	[Address(RVA = "0x19FB2D4", Offset = "0x19F72D4", Length = "0x4EC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F97")]
	[Address(RVA = "0x19FB7C0", Offset = "0x19F77C0", Length = "0x17C")]
	private Transform _0024eZseCW(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000F98")]
	[Address(RVA = "0x19FB93C", Offset = "0x19F793C", Length = "0x154")]
	private void _0024RUHgSh()
	{
	}

	[IteratorStateMachine(typeof(_0024cC))]
	[Token(Token = "0x6000F99")]
	[Address(RVA = "0x19FBB0C", Offset = "0x19F7B0C", Length = "0x7C")]
	private IEnumerator _0024RtSDdf(int _1)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024CC))]
	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0x19FBA90", Offset = "0x19F7A90", Length = "0x7C")]
	private IEnumerator _0024uBZwJi(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000F9B")]
	[Address(RVA = "0x19FBBD8", Offset = "0x19F7BD8", Length = "0x180")]
	private void _0024JWLRVE(bool _1)
	{
	}

	[Token(Token = "0x6000F9C")]
	[Address(RVA = "0x19F9578", Offset = "0x19F5578", Length = "0xEC")]
	private void _0024KRDFKO(Transform _1)
	{
	}

	[Token(Token = "0x6000F9D")]
	[Address(RVA = "0x19FBD58", Offset = "0x19F7D58", Length = "0x34C")]
	private void _0024wCxPjg()
	{
	}

	[Token(Token = "0x6000F9E")]
	[Address(RVA = "0x19FC0A4", Offset = "0x19F80A4", Length = "0x3B0")]
	private string _0024VRnlMQ(out LoadingBoard.Tone _1)
	{
		_1 = default;
		return null;
	}

	[Token(Token = "0x6000F9F")]
	[Address(RVA = "0x19FC454", Offset = "0x19F8454", Length = "0x98")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000FA0")]
	[Address(RVA = "0x19FC4EC", Offset = "0x19F84EC", Length = "0x23C")]
	public MatchFlow()
	{
	}
}
