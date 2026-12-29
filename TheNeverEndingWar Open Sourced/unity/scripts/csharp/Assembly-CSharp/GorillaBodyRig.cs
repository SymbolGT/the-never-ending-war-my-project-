using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000010")]
public class GorillaBodyRig : MonoBehaviour
{
	[Token(Token = "0x2000011")]
	private class _0024oWzuQa
	{
		[Token(Token = "0x4000136")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024EiseMC;

		[Token(Token = "0x4000137")]
		[FieldOffset(Offset = "0x18")]
		public Quaternion _0024XRQlmR;

		[Token(Token = "0x4000138")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 _0024mCUmKi;

		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x193570C", Offset = "0x193170C", Length = "0x8")]
		public _0024oWzuQa()
		{
		}
	}

	[Token(Token = "0x2000013")]
	public class _0024e
	{
	}

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x20")]
	public Transform head;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x28")]
	public Transform leftHandTarget;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x30")]
	public Transform rightHandTarget;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x38")]
	public Transform leftController;

	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x40")]
	public Transform rightController;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x48")]
	public Transform headBone;

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x50")]
	public Transform leftUpper;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x58")]
	public Transform leftLower;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x60")]
	public Transform leftHand;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x68")]
	public Transform rightUpper;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x70")]
	public Transform rightLower;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x78")]
	public Transform rightHand;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x80")]
	public Transform[] leftFingers;

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x88")]
	public Transform[] leftThumb;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x90")]
	public Transform[] rightFingers;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x98")]
	public Transform[] rightThumb;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0xA0")]
	public Transform jaw;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0xA8")]
	public Quaternion[] leftFingerOpen;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0xB0")]
	public Quaternion[] leftFingerFist;

	[Token(Token = "0x40000CA")]
	[FieldOffset(Offset = "0xB8")]
	public Quaternion[] rightFingerOpen;

	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0xC0")]
	public Quaternion[] rightFingerFist;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0xC8")]
	public float armLength;

	[Range(0.5f, 2f)]
	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0xCC")]
	public float handScale;

	[Range(0f, 0.3f)]
	[Token(Token = "0x40000CE")]
	[FieldOffset(Offset = "0xD0")]
	public float armSoftness;

	[Token(Token = "0x40000CF")]
	[FieldOffset(Offset = "0xD4")]
	public float modelYawOffset;

	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0xD8")]
	public Vector3 headOffset;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0xE4")]
	public float bodyTurnSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0xE8")]
	public float headPitchFollow;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0xEC")]
	public float maxBodyPitch;

	[Range(0f, 1f)]
	[Token(Token = "0x40000D4")]
	[FieldOffset(Offset = "0xF0")]
	public float headRollFollow;

	[Token(Token = "0x40000D5")]
	[FieldOffset(Offset = "0xF4")]
	public float maxBodyRoll;

	[Token(Token = "0x40000D6")]
	[FieldOffset(Offset = "0xF8")]
	public Vector3 elbowHint;

	[Token(Token = "0x40000D7")]
	[FieldOffset(Offset = "0x104")]
	public bool followControllerRotation;

	[Token(Token = "0x40000D8")]
	[FieldOffset(Offset = "0x108")]
	public Vector3 leftHandRotationOffset;

	[Token(Token = "0x40000D9")]
	[FieldOffset(Offset = "0x114")]
	public Vector3 rightHandRotationOffset;

	[Token(Token = "0x40000DA")]
	[FieldOffset(Offset = "0x120")]
	public float fingerCurlAngle;

	[Token(Token = "0x40000DB")]
	[FieldOffset(Offset = "0x124")]
	public float thumbCurlAngle;

	[Token(Token = "0x40000DC")]
	[FieldOffset(Offset = "0x128")]
	public bool curlAroundBindAxis;

	[Token(Token = "0x40000DD")]
	[FieldOffset(Offset = "0x129")]
	public bool hideHeadInFirstPerson;

	[Token(Token = "0x40000DE")]
	[FieldOffset(Offset = "0x12C")]
	public Vector3 leftGripOffset;

	[Token(Token = "0x40000DF")]
	[FieldOffset(Offset = "0x138")]
	public Vector3 rightGripOffset;

	[Token(Token = "0x40000E0")]
	[FieldOffset(Offset = "0x144")]
	public float curlSpeed;

	[Token(Token = "0x40000E1")]
	[FieldOffset(Offset = "0x148")]
	public bool useMicrophone;

	[Token(Token = "0x40000E2")]
	[FieldOffset(Offset = "0x150")]
	public string preferredMicName;

	[Token(Token = "0x40000E3")]
	[FieldOffset(Offset = "0x158")]
	public float jawOpenAngle;

	[Token(Token = "0x40000E4")]
	[FieldOffset(Offset = "0x15C")]
	public float micSensitivity;

	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x160")]
	public float micFloorDb;

	[Token(Token = "0x40000E6")]
	[FieldOffset(Offset = "0x164")]
	public float micLoudDb;

	[Token(Token = "0x40000E7")]
	[FieldOffset(Offset = "0x168")]
	public float jawSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x16C")]
	public float voiceLevel;

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x170")]
	public float talkNod;

	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x174")]
	public float talkTilt;

	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x178")]
	public float talkLift;

	[Token(Token = "0x40000EC")]
	[FieldOffset(Offset = "0x17C")]
	public float headLift;

	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x180")]
	public bool readControllers;

	[Range(0f, 1.5f)]
	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x184")]
	public float palmCenter;

	[Range(0f, 1f)]
	[Token(Token = "0x40000EF")]
	[FieldOffset(Offset = "0x188")]
	public float triggerCurl;

	[Token(Token = "0x40000F0")]
	[FieldOffset(Offset = "0x18C")]
	public int indexStart;

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x190")]
	public Vector3 leftTip;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x19C")]
	public Vector3 rightTip;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x1A8")]
	public int indexCount;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x1AC")]
	public float fingerRadius;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x1B0")]
	public Vector3 handPositionOffset;

	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x1BC")]
	public float armBoneStretch;

	[Token(Token = "0x40000F7")]
	[FieldOffset(Offset = "0x1C0")]
	public bool leanOnFloor;

	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x1C4")]
	public LayerMask floorLayers;

	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x1C8")]
	public float floorClearance;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x1CC")]
	public float leanSpeed;

	[SerializeField]
	[HideInInspector]
	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x1D0")]
	private bool armsStretched;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x1D4")]
	public float maxFloorLean;

	[Token(Token = "0x40000FD")]
	[FieldOffset(Offset = "0x1D8")]
	public float maxFloorLift;

	[Token(Token = "0x40000FE")]
	[FieldOffset(Offset = "0x1DC")]
	public float supportRadius;

	[Token(Token = "0x40000FF")]
	[FieldOffset(Offset = "0x1E0")]
	public float freeTurnBoost;

	[Token(Token = "0x4000100")]
	[FieldOffset(Offset = "0x1E4")]
	public float supportBlendSpeed;

	[Token(Token = "0x4000101")]
	[FieldOffset(Offset = "0x1E8")]
	private float m__0024VRwOLw;

	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x1EC")]
	private float m__0024zgWaJj;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x1F0")]
	private float m__0024mZczfg;

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x1F4")]
	private float m__0024yAOwPW;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x1F8")]
	private float m__0024ZcjcUc;

	[HideInInspector]
	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x1FC")]
	public bool micMuted;

	[HideInInspector]
	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x200")]
	public Vector3 leftHoldOffset;

	[HideInInspector]
	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x20C")]
	public Vector3 rightHoldOffset;

	[HideInInspector]
	[Token(Token = "0x4000109")]
	[FieldOffset(Offset = "0x218")]
	public float leftGripInput;

	[HideInInspector]
	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x21C")]
	public float rightGripInput;

	[HideInInspector]
	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x220")]
	public float leftIndexInput;

	[HideInInspector]
	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x224")]
	public float rightIndexInput;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x228")]
	private Transform[] m__0024sdXECt;

	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x230")]
	private Quaternion m__0024fbWyew;

	[Token(Token = "0x400010F")]
	[FieldOffset(Offset = "0x240")]
	private Vector3 m__0024PZyrXk;

	[Token(Token = "0x4000110")]
	[FieldOffset(Offset = "0x24C")]
	private Vector3 m__0024tPSVjn;

	[Token(Token = "0x4000111")]
	[FieldOffset(Offset = "0x258")]
	private bool m__0024fIEqec;

	[Token(Token = "0x4000112")]
	[FieldOffset(Offset = "0x260")]
	private Quaternion[] m__0024VpEDHa;

	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x268")]
	private Vector3 m__0024DAwejf;

	[Token(Token = "0x4000114")]
	[FieldOffset(Offset = "0x274")]
	private Vector3 m__0024iuuWuJ;

	[Token(Token = "0x4000115")]
	[FieldOffset(Offset = "0x280")]
	private float m__0024FsETfm;

	[Token(Token = "0x4000116")]
	[FieldOffset(Offset = "0x284")]
	private Quaternion m__0024ByOpyf;

	[Token(Token = "0x4000117")]
	[FieldOffset(Offset = "0x294")]
	private Quaternion m__0024svfnfy;

	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x2A4")]
	private Vector3 m__0024mwUnVK;

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x2B0")]
	private Vector3 m__0024ebgUFM;

	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x2BC")]
	private Vector3 _0024BAeZdI;

	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x2C8")]
	private Vector3 _0024QDuKnb;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x2D8")]
	private _0024oWzuQa[] _0024aBGFKP;

	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x2E0")]
	private _0024oWzuQa[] _0024yrYXJT;

	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x2E8")]
	private _0024oWzuQa[] _0024xpKlfq;

	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x2F0")]
	private _0024oWzuQa[] _0024ZSgHMv;

	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x2F8")]
	private _0024oWzuQa _0024CLWpzp;

	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x300")]
	private float _0024IhoVJJ;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x304")]
	private float _0024bLpSOb;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x308")]
	private float _0024sZxrVT;

	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x30C")]
	private float _0024bqWrbD;

	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x310")]
	private float _0024qIKhyp;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x314")]
	private float _0024pCheiJ;

	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x318")]
	private float _0024GinKPI;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x320")]
	private AudioClip _0024HzKbYQ;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x328")]
	private string _0024FPyBUP;

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x330")]
	private string _0024BtHjfS;

	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x338")]
	private bool _0024MnlRhS;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x33C")]
	private int _0024tciJLT;

	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x340")]
	private float _0024zulFLz;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x344")]
	private float _0024XmvJmZ;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x348")]
	private float _0024ZrKDIP;

	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x350")]
	private float[] _0024LIuvoZ;

	[NonSerialized]
	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x358")]
	public int every;

	[Token(Token = "0x4000132")]
	private static int _0024UHEuhs;

	[Token(Token = "0x4000133")]
	[FieldOffset(Offset = "0x35C")]
	private readonly int _0024NyeGbI;

	[Token(Token = "0x4000134")]
	[FieldOffset(Offset = "0x360")]
	private _0024aoZiGt _0024bXEbpR;

	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x368")]
	private _0024aoZiGt _0024EtRqUo;

	[Token(Token = "0x1700000B")]
	public AudioClip _0024ZMneaX
	{
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1933504", Offset = "0x192F504", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700000C")]
	public string _0024TuhcKq
	{
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x193350C", Offset = "0x192F50C", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700000D")]
	public float _0024RNniif
	{
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x1933514", Offset = "0x192F514", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700000E")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x193351C", Offset = "0x192F51C", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700000F")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1933524", Offset = "0x192F524", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000010")]
	public float _0024yOjqiO
	{
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x193352C", Offset = "0x192F52C", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000011")]
	public bool _0024WGppCI
	{
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1938348", Offset = "0x1934348", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1933534", Offset = "0x192F534", Length = "0x4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1933538", Offset = "0x192F538", Length = "0x5A8")]
	public void _0024VNDTfR()
	{
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1933AE0", Offset = "0x192FAE0", Length = "0x7B8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1934C10", Offset = "0x1930C10", Length = "0x174")]
	private void Update()
	{
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1934DF0", Offset = "0x1930DF0", Length = "0x3C")]
	private void _0024szNXul()
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1934E2C", Offset = "0x1930E2C", Length = "0x34")]
	private void OnDisable()
	{
	}

	[IteratorStateMachine(typeof(_0024e))]
	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1934D84", Offset = "0x1930D84", Length = "0x6C")]
	private IEnumerator _0024gvAjKh()
	{
		return null;
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1934E88", Offset = "0x1930E88", Length = "0xE4")]
	public Vector3 _0024uREfax(bool _1)
	{
		return default;
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1934F6C", Offset = "0x1930F6C", Length = "0x318")]
	public bool _0024tKqhdC(bool _1, out Vector3 _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x19317C4", Offset = "0x192D7C4", Length = "0x180")]
	public static Vector3 _0024MDzDwd(int _1, Transform _2)
	{
		return default;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1935284", Offset = "0x1931284", Length = "0x10")]
	public void _0024cldPwn(float _1)
	{
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1935294", Offset = "0x1931294", Length = "0x194")]
	public Quaternion _0024SdFBuA(bool _1)
	{
		return default;
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1935428", Offset = "0x1931428", Length = "0x120")]
	public Vector3 _0024AursQd(bool _1)
	{
		return default;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1934AF0", Offset = "0x1930AF0", Length = "0x120")]
	private Vector3 _0024yQqSYN(Transform _1, Transform[] _2)
	{
		return default;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1935548", Offset = "0x1931548", Length = "0xA4")]
	private Vector3 _0024vfQrKx(Transform _1)
	{
		return default;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x19355EC", Offset = "0x19315EC", Length = "0x120")]
	private Vector3 _0024vUePtc(Transform _1, Vector3 _2, Quaternion _3)
	{
		return default;
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x1934298", Offset = "0x1930298", Length = "0x360")]
	private Quaternion _0024zkHNHJ(Transform _1, Transform[] _2, Quaternion _3)
	{
		return default;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x19345F8", Offset = "0x19305F8", Length = "0x404")]
	private _0024oWzuQa[] _0024pLzTZZ(Transform[] _1)
	{
		return null;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x1935714", Offset = "0x1931714", Length = "0x100")]
	private bool _0024xjAMYk(Transform _1)
	{
		return false;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x1935814", Offset = "0x1931814", Length = "0x1084")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x1936898", Offset = "0x1932898", Length = "0x1EC")]
	private Quaternion _0024nicOyw()
	{
		return default;
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1936A84", Offset = "0x1932A84", Length = "0x1F0")]
	private Quaternion _0024vZgKrH()
	{
		return default;
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x1937338", Offset = "0x1933338", Length = "0x21C")]
	private void _0024rUeMsV(XRNode _1, ref float _2, ref float _3, ref float _4, float _5)
	{
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x1937A74", Offset = "0x1933A74", Length = "0x8D4")]
	private void _0024JnBfaf()
	{
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1938350", Offset = "0x1934350", Length = "0x118")]
	public void _0024QvGCRo(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x19349FC", Offset = "0x19309FC", Length = "0xF4")]
	public void _0024VRwOLw(bool _1)
	{
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1938468", Offset = "0x1934468", Length = "0xF0")]
	public void _0024zgWaJj(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x1938558", Offset = "0x1934558", Length = "0xC0")]
	public void _0024mZczfg(bool _1, Gun _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1938618", Offset = "0x1934618", Length = "0x1E0")]
	public void _0024yAOwPW(bool _1, Transform _2, GunShape _3, float _4, float _5)
	{
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x19387F8", Offset = "0x19347F8", Length = "0x28")]
	private bool _0024ZcjcUc(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x1937554", Offset = "0x1933554", Length = "0x38C")]
	private void _0024sdXECt(Transform[] _1, Quaternion[] _2, Quaternion[] _3, _0024oWzuQa[] _4, float _5, float _6, Quaternion _7)
	{
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x19378E0", Offset = "0x19338E0", Length = "0x194")]
	private static void _0024fbWyew(_0024oWzuQa[] _1, float _2)
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x1938C3C", Offset = "0x1934C3C", Length = "0x164")]
	private static Quaternion[] _0024PZyrXk(Transform[] _1)
	{
		return null;
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1938DA0", Offset = "0x1934DA0", Length = "0x110")]
	private static void _0024tPSVjn(Transform[] _1, Quaternion[] _2)
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1938EB0", Offset = "0x1934EB0", Length = "0x4")]
	private void _0024fIEqec(string _1)
	{
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1938EB4", Offset = "0x1934EB4", Length = "0x4")]
	private void _0024VpEDHa()
	{
	}

	[ContextMenu("Fist Pose/Save Current Fingers As Fist")]
	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1938EB8", Offset = "0x1934EB8", Length = "0xE8")]
	private void _0024DAwejf()
	{
	}

	[ContextMenu("Fist Pose/Save Current Fingers As Open")]
	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1938FA0", Offset = "0x1934FA0", Length = "0x64")]
	private void _0024iuuWuJ()
	{
	}

	[ContextMenu("Fist Pose/Preview Fist")]
	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1939004", Offset = "0x1935004", Length = "0x4C")]
	private void _0024FsETfm()
	{
	}

	[ContextMenu("Fist Pose/Back To Open")]
	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1939050", Offset = "0x1935050", Length = "0x4C")]
	private void _0024ByOpyf()
	{
	}

	[ContextMenu("Fist Pose/Clear Fist")]
	[Token(Token = "0x600009D")]
	[Address(RVA = "0x193909C", Offset = "0x193509C", Length = "0x88")]
	private void _0024svfnfy()
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1938820", Offset = "0x1934820", Length = "0x41C")]
	private void _0024mwUnVK(_0024oWzuQa[] _1, float _2, Vector3 _3)
	{
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1936C74", Offset = "0x1932C74", Length = "0x6C4")]
	private void _0024ebgUFM(Transform _1, Transform _2, Transform _3, Vector3 _4, Vector3 _5)
	{
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1939124", Offset = "0x1935124", Length = "0x7C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x19391A0", Offset = "0x19351A0", Length = "0x248")]
	public GorillaBodyRig()
	{
	}
}
