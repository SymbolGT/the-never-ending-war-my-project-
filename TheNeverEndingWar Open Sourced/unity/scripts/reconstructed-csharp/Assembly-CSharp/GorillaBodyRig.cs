using System;
using System.Collections;
using System.Runtime.CompilerServices;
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
			return _0024HzKbYQ;
		}
	}

	[Token(Token = "0x1700000C")]
	public string _0024TuhcKq
	{
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x193350C", Offset = "0x192F50C", Length = "0x8")]
		get
		{
			return _0024FPyBUP;
		}
	}

	[Token(Token = "0x1700000D")]
	public float _0024RNniif
	{
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x1933514", Offset = "0x192F514", Length = "0x8")]
		get
		{
			return _0024IhoVJJ;
		}
	}

	[Token(Token = "0x1700000E")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x193351C", Offset = "0x192F51C", Length = "0x8")]
		get
		{
			return _0024sZxrVT;
		}
	}

	[Token(Token = "0x1700000F")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1933524", Offset = "0x192F524", Length = "0x8")]
		get
		{
			return _0024pCheiJ;
		}
	}

	[Token(Token = "0x17000010")]
	public float _0024yOjqiO
	{
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x193352C", Offset = "0x192F52C", Length = "0x8")]
		get
		{
			return _0024GinKPI;
		}
	}

	[Token(Token = "0x17000011")]
	public bool _0024WGppCI
	{
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1938348", Offset = "0x1934348", Length = "0x8")]
		get
		{
			return this.m__0024fIEqec;
		}
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1933534", Offset = "0x192F534", Length = "0x4")]
	private void Awake()
	{
		_0024VNDTfR();
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1933538", Offset = "0x192F538", Length = "0x5A8")]
	public unsafe void _0024VNDTfR()
	{
		bool flag = (byte)(~(armsStretched ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		float num = armBoneStretch;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj2 = 0;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		object obj3 = obj2;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+98]
		object obj4 = 0;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		object obj5 = default;
		float num2 = (float)obj5;
		// not recovered: Unmanaged memory load: [A1DE9C]
		float num3 = num2 * 0f;
		// not recovered: Unmanaged memory load: [v68 @ X8_v8+4]
		float num4 = 0f;
		float num5 = num3;
		// not recovered: Unmanaged memory load: [v68 @ X8_v8+4]
		float num6 = num5 - 0f;
		bool flag2 = num6 < 0f;
		bool flag3 = num6 == 0f;
		float num7 = num3;
		// not recovered: Unmanaged memory load: [v68 @ X8_v8+4]
		object obj6 = num7 ^ 0;
		object obj7 = num3 ^ num6;
		object obj8 = obj6 & obj7;
		bool flag4 = (nint)obj8 < 0;
		bool flag5 = flag2 == flag4;
		object obj9 = !flag3;
		object obj10 = flag5 & obj9;
		object obj11 = ~obj10;
		if (obj11 != null)
		{
			// not recovered: Unmanaged memory load: [v68 @ X8_v8+4]
			num3 = 0f;
		}
		if (num < num3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj12 = 0;
		armsStretched = true;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj13 = default;
		bool flag6 = obj13 == null;
		Transform transform = (Transform)2;
		double num8 = 1.0;
		object obj19;
		UnityEngine.Object obj20;
		object obj21;
		object obj22;
		object obj23;
		object obj24;
		IEnumerator enumerator;
		bool flag13;
		OutOfMemoryException ex = default;
		Transform transform2;
		if (!flag6)
		{
			bool flag7 = (object)leftUpper == null;
			transform = (Transform)2;
			if (!flag7)
			{
				object obj14 = obj13;
				// not recovered: Unmanaged memory load: [v459 @ X8_v62+40]
				transform = (Transform)0;
				// not recovered: Method not found @1833984
				bool flag8 = ex == null;
				// not recovered: Unmanaged memory load: [v459 @ X8_v62+40]
				transform2 = (Transform)0;
				num8 = 1.0;
				if (flag8)
				{
					goto IL_0cef;
				}
			}
			// not recovered: Unmanaged memory load: [v342 @ X0_v4+18]
			bool flag9 = (nint)0 == 0;
			num8 = 1.0;
			if (!flag9)
			{
				object obj15 = obj13 + 32;
				obj15 = leftUpper;
				// not recovered: Method not found @1833880
				bool flag10 = (object)rightUpper == null;
				transform = leftUpper;
				if (!flag10)
				{
					object obj16 = obj13;
					// not recovered: Unmanaged memory load: [v619 @ X8_v61+40]
					transform = (Transform)0;
					// not recovered: Method not found @1833984
					bool flag11 = ex == null;
					// not recovered: Unmanaged memory load: [v619 @ X8_v61+40]
					transform2 = (Transform)0;
					num8 = 1.0;
					if (flag11)
					{
						goto IL_0cef;
					}
				}
				// not recovered: Unmanaged memory load: [v342 @ X0_v4+18]
				object obj17 = 0 & 0xFFFFFFFEL;
				bool flag12 = obj17 == null;
				num8 = 1.0;
				if (!flag12)
				{
					object obj18 = obj13 + 40;
					obj18 = rightUpper;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v717 @ X22_v10-10]
					if ((nint)0 <= (nint)0)
					{
						obj19 = this + 96;
						obj20 = (UnityEngine.Object)obj19;
						num8 = 1.0;
						goto IL_0f38;
					}
					// not recovered: Unmanaged memory load: [3CD4D08]
					obj21 = 0;
					// not recovered: Unmanaged memory load: [3CD4D10]
					obj22 = 0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					obj23 = 0;
					// not recovered: Unmanaged memory load: [3CD4D28]
					obj24 = 0;
					// not recovered: Unmanaged memory load: [v717 @ X22_v10-10]
					object obj25 = 0 & 0xFFFFFFFFL;
					enumerator = null;
					object obj26 = 0;
					object obj27 = 0;
					transform = rightUpper;
					flag13 = true;
					num8 = 1.0;
					while (true)
					{
						bool flag14 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
						object obj28 = !flag14;
						if (obj28 != null)
						{
							break;
						}
						object obj29 = obj13 + obj27;
						bool flag15 = obj26 == null;
						object obj30 = !flag15;
						if (obj30 == null)
						{
							obj26 = 1;
						}
						// not recovered: Unmanaged memory load: [v842 @ X8_v29+20]
						bool flag16 = (UnityEngine.Object)0;
						bool flag17 = !flag16;
						transform = null;
						if (flag17)
						{
							// not recovered: Unmanaged memory load: [v342 @ X0_v4+18]
							obj25 = 0;
							obj27++;
							object obj31 = obj27;
							// not recovered: Unmanaged memory load: [v342 @ X0_v4+18]
							if ((nint)obj31 < 0)
							{
								continue;
							}
							goto IL_0b0b;
						}
						goto IL_0469;
					}
				}
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		}
		goto IL_0cbc;
		IL_0e4f:
		object obj32 = (object)(&enumerator);
		Vector3 vector;
		num = (float)vector;
		goto IL_0cd9;
		IL_0983:
		// not recovered: Method not found @186D9C8
		object obj33 = 0;
		goto IL_0e88;
		IL_0e88:
		// not recovered: Unmanaged memory load: [v1161 @ X0_v61+8]
		transform = (Transform)0;
		// not recovered: Indirect call: [v1161 @ X0_v61] (should have been resolved before IL gen)
		goto IL_0e4f;
		IL_0b0b:
		obj19 = this + 96;
		obj20 = (UnityEngine.Object)obj19;
		// not recovered: Unmanaged memory load: [v717 @ X22_v10-10]
		bool flag18 = (nint)0 > (nint)0;
		Vector3 vector2 = (Vector3)num;
		if (flag18)
		{
			goto IL_0b75;
		}
		goto IL_0f38;
		IL_0f38:
		vector2 = (Vector3)num;
		goto IL_0b75;
		IL_08a7:
		NullReferenceException ex3 = new NullReferenceException();
		object obj34;
		obj33 = obj34;
		obj32 = (object)(&enumerator);
		float num9;
		num3 = num9;
		float num10;
		num4 = num10;
		double num11;
		num8 = num11;
		ArgumentNullException ex4 = (ArgumentNullException)(object)ex3;
		goto IL_0ece;
		IL_0b75:
		if ((bool)obj20)
		{
			bool flag19 = obj19 == null;
			transform = null;
			num = (float)vector2;
			if (flag19)
			{
				goto IL_0cbc;
			}
			Vector3 localPosition = ((Transform)obj19).localPosition;
			num4 = armBoneStretch;
			vector2 *= armBoneStretch;
			num3 *= armBoneStretch;
			num8 *= (double)armBoneStretch;
			((Transform)obj19).localPosition = vector2;
		}
		if ((bool)rightHand)
		{
			bool flag20 = (object)rightHand == null;
			transform = null;
			num = (float)vector2;
			if (!flag20)
			{
				Vector3 localPosition2 = rightHand.localPosition;
				Vector3 localPosition3 = vector2 * armBoneStretch;
				rightHand.localPosition = localPosition3;
				return;
			}
			goto IL_0cbc;
		}
		return;
		IL_0cef:
		// not recovered: Method not found @1833D8C
		ex4 = new ArgumentNullException();
		string text = null;
		goto IL_0ece;
		IL_0ece:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0ae0:
		NullReferenceException ex5 = new NullReferenceException();
		obj32 = (object)(&enumerator);
		text = null;
		num = (float)vector;
		ex4 = (ArgumentNullException)(object)ex5;
		goto IL_0ece;
		IL_0469:
		// not recovered: Unmanaged memory load: [v842 @ X8_v29+20]
		bool flag21 = (nint)0 == 0;
		transform = null;
		if (flag21)
		{
			goto IL_0cbc;
		}
		// not recovered: Unmanaged memory load: [v842 @ X8_v29+20]
		IEnumerator enumerator2 = ((Transform)0).GetEnumerator();
		bool flag22 = enumerator2 == null;
		IEnumerator enumerator3 = enumerator2;
		vector = (Vector3)num;
		obj34 = obj33;
		text = null;
		num9 = num3;
		num10 = num4;
		num11 = num8;
		if (flag22)
		{
			goto IL_08a7;
		}
		object obj40 = default;
		UnityEngine.Object obj46 = default;
		object obj36;
		while (true)
		{
			nint num12 = (nint)enumerator3;
			// not recovered: Unmanaged memory load: [v932 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
			flag13 = false;
			// not recovered: Unmanaged memory load: [v932 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((uint)(~(nuint)0u) != 0)
			{
				goto IL_0598;
			}
			// not recovered: Unmanaged memory load: [v932 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+90]
			object obj35 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v967 @ X10_v32-8]
				if (0 == (nint)obj22)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v932 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
				flag13 = (byte)(-1) != 0;
				obj36 = obj35 + 16;
				bool flag23 = !flag13;
				obj35 = obj36;
				if (flag23)
				{
					continue;
				}
				goto IL_0598;
			}
			flag13 = (byte)(int)obj35 != 0;
			object obj37 = num12 + obj35;
			object obj38 = obj37 + 304;
			obj36 = obj35;
			goto IL_0dae;
			IL_0dae:
			// not recovered: Unmanaged memory load: [v991 @ X0_v54+8]
			text = (string)0;
			// not recovered: Indirect call: [v991 @ X0_v54] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			if (obj39 == null)
			{
				break;
			}
			if (enumerator2 == null)
			{
				goto IL_0aba;
			}
			nint num13 = (nint)enumerator2;
			// not recovered: Unmanaged memory load: [v997 @ X8_v48 (Il2CppClass<System.Collections.IEnumerator>)+126]
			object obj41 = 0;
			// not recovered: Unmanaged memory load: [v997 @ X8_v48 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0691;
			}
			// not recovered: Unmanaged memory load: [v997 @ X8_v48 (Il2CppClass<System.Collections.IEnumerator>)+90]
			object obj42 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1037 @ X10_v27-8]
				if (0 == (nint)obj22)
				{
					break;
				}
				obj41--;
				obj42 += 16;
				if ((nint)obj41 != 1)
				{
					continue;
				}
				goto IL_0691;
			}
			object obj43 = obj42 + 1;
			object obj44 = num13 + obj43;
			object obj45 = obj44 + 304;
			goto IL_0e18;
			IL_0e18:
			// not recovered: Unmanaged memory load: [v1086 @ X0_v68+8]
			text = (string)0;
			// not recovered: Indirect call: [v1086 @ X0_v68] (should have been resolved before IL gen)
			if ((object)obj46 != null)
			{
				text = (string)obj23;
				nint num14 = (nint)obj46;
				// not recovered: Unmanaged memory load: [v1120 @ X8_v51 (Il2CppClass<UnityEngine.Object>)+128]
				obj36 = 0;
				// not recovered: Unmanaged memory load: [v1120 @ X8_v51 (Il2CppClass<UnityEngine.Object>)+128]
				nint num15 = 0;
				// not recovered: Unmanaged memory load: [v289 @ X1_v3 (System.String)+128]
				bool flag24 = num15 < 0;
				object obj47 = !flag24;
				object obj48 = ~obj47;
				if (obj48 == null)
				{
					// not recovered: Unmanaged memory load: [v1120 @ X8_v51 (Il2CppClass<UnityEngine.Object>)+A8]
					nint num16 = 0;
					// not recovered: Unmanaged memory load: [v289 @ X1_v3 (System.String)+128]
					object obj49 = num16 + 0;
					// not recovered: Unmanaged memory load: [v1154 @ X8_v54-8]
					if (0 == (nint)text)
					{
						string text2 = obj46.name;
						if (text2 != null)
						{
							text = (string)obj24;
							bool flag25 = text2.EndsWith((string)obj24);
							bool flag26 = !flag25;
							object obj50 = !flag26;
							if (obj50 == null)
							{
								Vector3 localPosition4 = ((Transform)obj46).localPosition;
								num4 = armBoneStretch;
								vector *= armBoneStretch;
								num3 *= armBoneStretch;
								num8 *= (double)armBoneStretch;
								((Transform)obj46).localPosition = vector;
								text = null;
							}
							bool flag27 = enumerator2 == null;
							object obj51 = !flag27;
							obj33 = 0;
							enumerator3 = enumerator2;
							obj34 = 0;
							num9 = num3;
							num10 = num4;
							num11 = num8;
							num = (float)vector;
							if (obj51 != null)
							{
								continue;
							}
							goto IL_08a7;
						}
						goto IL_0ae0;
					}
				}
				goto IL_0a6e;
			}
			goto IL_0a94;
			IL_0691:
			// not recovered: Method not found @186D9C8
			obj33 = 1;
			goto IL_0e18;
			IL_0598:
			// not recovered: Method not found @186D9C8
			obj33 = 0;
			goto IL_0dae;
		}
		object obj52 = (object)(&enumerator);
		transform = (Transform)obj21;
		// not recovered: Method not found @1833984
		object obj54 = default;
		object obj53 = (object)(&obj54);
		object obj55 = default;
		obj53 = obj55;
		if (obj55 == null)
		{
			goto IL_0e4f;
		}
		object obj56 = obj55;
		// not recovered: Unmanaged memory load: [v1057 @ X8_v44+126]
		flag13 = false;
		// not recovered: Unmanaged memory load: [v1057 @ X8_v44+126]
		if ((uint)(~(nuint)0u) != 0)
		{
			goto IL_0983;
		}
		// not recovered: Unmanaged memory load: [v1057 @ X8_v44+90]
		object obj57 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1132 @ X10_v20-8]
			if (0 == (nint)obj21)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1057 @ X8_v44+126]
			flag13 = (byte)(-1) != 0;
			obj36 = obj57 + 16;
			bool flag28 = !flag13;
			obj57 = obj36;
			if (flag28)
			{
				continue;
			}
			goto IL_0983;
		}
		flag13 = (byte)(int)obj57 != 0;
		object obj58 = obj56 + obj57;
		object obj59 = obj58 + 304;
		obj36 = obj57;
		goto IL_0e88;
		IL_0a94:
		NullReferenceException ex6 = new NullReferenceException();
		obj32 = (object)(&enumerator);
		num = (float)vector;
		ex4 = (ArgumentNullException)(object)ex6;
		goto IL_0ece;
		IL_0cbc:
		NullReferenceException ex7 = new NullReferenceException();
		// not recovered: Method not found @186C100
		goto IL_0cd9;
		IL_0aba:
		NullReferenceException ex8 = new NullReferenceException();
		obj32 = (object)(&enumerator);
		num = (float)vector;
		ex4 = (ArgumentNullException)(object)ex8;
		goto IL_0ece;
		IL_0a6e:
		InvalidCastException ex9 = new InvalidCastException();
		obj32 = (object)(&enumerator);
		num = (float)vector;
		ex4 = (ArgumentNullException)(object)ex9;
		goto IL_0ece;
		IL_0cd9:
		ex = new OutOfMemoryException();
		transform2 = transform;
		goto IL_0cef;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1933AE0", Offset = "0x192FAE0", Length = "0x7B8")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3F8F26B]
		Transform transform = (Transform)0;
		bool flag = (object)leftUpper == null;
		double num2 = default;
		double num = num2;
		double num4 = default;
		double num3 = num4;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		Transform transform2 = (Transform)66646016;
		Transform[] array;
		Vector3 vector6;
		Quaternion quaternion3;
		double num8;
		Vector3 vector3;
		double num7;
		double num13 = default;
		Vector3 euler = default;
		IndexOutOfRangeException ex = default;
		Transform[] array2;
		double num30;
		double num31;
		if (!flag)
		{
			Vector3 position = leftUpper.position;
			bool flag2 = (object)leftLower == null;
			num = num2;
			num3 = num4;
			vector = vector2;
			transform2 = (Transform)66646016;
			if (!flag2)
			{
				Vector3 position2 = leftLower.position;
				// not recovered: Unmanaged memory load: [3CD47E8]
				Transform transform3 = (Transform)0;
				nint num5 = (nint)transform3;
				// not recovered: Unmanaged memory load: [v398 @ X0_v88 (Il2CppClass<UnityEngine.Transform>)+DC]
				transform = (Transform)0;
				bool flag3 = (object)leftLower == null;
				num = num2;
				num3 = num4;
				vector = vector2;
				double num6 = (double)vector2;
				num7 = num2;
				num8 = num4;
				vector3 = vector2;
				transform2 = (Transform)66646016;
				if (!flag3)
				{
					Vector3 position3 = leftLower.position;
					bool flag4 = (object)leftHand == null;
					num = num2;
					num3 = num4;
					vector = vector2;
					num6 = (double)vector2;
					num7 = num2;
					num8 = num4;
					vector3 = vector2;
					transform2 = (Transform)66646016;
					if (!flag4)
					{
						object obj = vector2 - vector2;
						double num9 = num4 - num4;
						double num10 = num2 - num2;
						Vector3 vector4 = (Vector3)(obj * obj);
						double num11 = num9 * num9;
						Vector3 position4 = leftHand.position;
						object obj2 = vector2 - vector4;
						double num12 = num4 - num11;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						num13 = num2 - num10;
						object obj3 = obj2 * obj2;
						double num14 = num12 * num12;
						double num15 = (double)obj3 + num14;
						double num16 = num13 * num13;
						double num17 = num16 + num15;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						num = ((~(armsStretched ? 1u : 0u) != 0) ? 1.0 : ((double)armBoneStretch));
						double num18 = (double)vector4 + num17;
						// not recovered: Unmanaged memory load: [A1DBB4]
						num3 = 0.0;
						num6 = num18 / num;
						vector = (Vector3)armLength;
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						float num19 = armLength;
						// not recovered: Unmanaged memory load: [A1DBB4]
						bool flag5 = num19 < 0f;
						object obj4 = !flag5;
						double num20 = armLength;
						// not recovered: Unmanaged memory load: [A1DBB4]
						double num21 = num20 - 0.0;
						bool flag6 = num21 == 0.0;
						float num22 = armLength;
						// not recovered: Unmanaged memory load: [A1DBB4]
						bool flag7 = !(num22 > 0f);
						transform2 = (Transform)66646016;
						if (!flag7)
						{
							Transform transform4 = base.transform;
							bool flag8 = (object)transform4 == null;
							num7 = num2;
							num8 = num11;
							vector3 = vector4;
							transform = (Transform)10604544;
							transform2 = (Transform)66646016;
							if (flag8)
							{
								goto IL_0b18;
							}
							Vector3 localScale = transform4.localScale;
							num13 = (double)armLength / num6;
							vector *= num13;
							num3 *= num13;
							num *= num13;
							transform4.localScale = vector;
							transform2 = transform4;
						}
						Transform transform5 = base.transform;
						transform = headBone;
						bool flag9 = (object)headBone == null;
						num7 = num2;
						num8 = num11;
						vector3 = vector4;
						if (!flag9)
						{
							Vector3 position5 = headBone.position;
							bool flag10 = (object)transform5 == null;
							num7 = num2;
							num8 = num11;
							vector3 = vector4;
							transform2 = transform5;
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [3CD4D18]
								object obj5 = 0;
								Vector3 vector5 = transform5.InverseTransformPoint(vector);
								this.m__0024DAwejf = vector;
								// not recovered: Unknown call target operand: "SzArrayNew"
								Transform transform6 = default;
								bool flag11 = (object)transform6 == null;
								num7 = num2;
								num8 = num11;
								vector3 = vector4;
								transform2 = transform5;
								if (!flag11)
								{
									bool flag12 = (object)leftUpper == null;
									array = (Transform[])4;
									if (!flag12)
									{
										nint num23 = (nint)transform6;
										// not recovered: Unmanaged memory load: [v552 @ X8_v44 (Il2CppClass<UnityEngine.Transform>)+40]
										array = (Transform[])0;
										// not recovered: Method not found @1833984
										bool flag13 = ex == null;
										// not recovered: Unmanaged memory load: [v552 @ X8_v44 (Il2CppClass<UnityEngine.Transform>)+40]
										array2 = (Transform[])0;
										if (flag13)
										{
											goto IL_1663;
										}
									}
									// not recovered: Unmanaged memory load: [v299 @ X0_v105 (UnityEngine.Transform)+18]
									if ((nint)0 != 0)
									{
										object obj6 = transform6 + 32;
										obj6 = leftUpper;
										// not recovered: Method not found @1833880
										bool flag14 = (object)leftLower == null;
										array = (Transform[])(object)leftUpper;
										if (!flag14)
										{
											nint num24 = (nint)transform6;
											// not recovered: Unmanaged memory load: [v711 @ X8_v43 (Il2CppClass<UnityEngine.Transform>)+40]
											array = (Transform[])0;
											// not recovered: Method not found @1833984
											bool flag15 = ex == null;
											// not recovered: Unmanaged memory load: [v711 @ X8_v43 (Il2CppClass<UnityEngine.Transform>)+40]
											array2 = (Transform[])0;
											if (flag15)
											{
												goto IL_1663;
											}
										}
										// not recovered: Unmanaged memory load: [v299 @ X0_v105 (UnityEngine.Transform)+18]
										object obj7 = 0 & 0xFFFFFFFEL;
										if (obj7 != null)
										{
											object obj8 = transform6 + 40;
											obj8 = leftLower;
											// not recovered: Method not found @1833880
											bool flag16 = (object)rightUpper == null;
											array = (Transform[])(object)leftLower;
											if (!flag16)
											{
												nint num25 = (nint)transform6;
												// not recovered: Unmanaged memory load: [v712 @ X8_v42 (Il2CppClass<UnityEngine.Transform>)+40]
												array = (Transform[])0;
												// not recovered: Method not found @1833984
												bool flag17 = ex == null;
												// not recovered: Unmanaged memory load: [v712 @ X8_v42 (Il2CppClass<UnityEngine.Transform>)+40]
												array2 = (Transform[])0;
												if (flag17)
												{
													goto IL_1663;
												}
											}
											// not recovered: Unmanaged memory load: [v299 @ X0_v105 (UnityEngine.Transform)+18]
											bool flag18 = (nint)0 < (nint)2;
											object obj9 = !flag18;
											// not recovered: Unmanaged memory load: [v299 @ X0_v105 (UnityEngine.Transform)+18]
											num21 = 0.0 - 2.0;
											bool flag19 = num21 == 0.0;
											object obj10 = ~obj9;
											if (((obj10 | flag19) ? 1 : 0) == 0)
											{
												object obj11 = transform6 + 48;
												obj11 = rightUpper;
												// not recovered: Method not found @1833880
												bool flag20 = (object)rightLower == null;
												array = (Transform[])(object)rightUpper;
												if (!flag20)
												{
													nint num26 = (nint)transform6;
													// not recovered: Unmanaged memory load: [v713 @ X8_v41 (Il2CppClass<UnityEngine.Transform>)+40]
													array = (Transform[])0;
													// not recovered: Method not found @1833984
													bool flag21 = ex == null;
													// not recovered: Unmanaged memory load: [v713 @ X8_v41 (Il2CppClass<UnityEngine.Transform>)+40]
													array2 = (Transform[])0;
													if (flag21)
													{
														goto IL_1663;
													}
												}
												// not recovered: Unmanaged memory load: [v299 @ X0_v105 (UnityEngine.Transform)+18]
												object obj12 = 0 & 0xFFFFFFFCL;
												if (obj12 != null)
												{
													object obj13 = transform6 + 56;
													obj13 = rightLower;
													// not recovered: Method not found @1833880
													transform3 = (Transform)(this + 552);
													this.m__0024sdXECt = (Transform[])(object)transform6;
													// not recovered: Method not found @1833880
													transform = (Transform)(object)this.m__0024sdXECt;
													bool flag22 = this.m__0024sdXECt == null;
													obj4 = 0;
													num7 = num2;
													num8 = num11;
													vector3 = vector4;
													transform2 = transform6;
													if (!flag22)
													{
														// not recovered: Unmanaged memory load: [3CD4D30]
														object obj14 = 0;
														// not recovered: Unknown call target operand: "SzArrayNew"
														transform2 = (Transform)(this + 608);
														Transform[] array3 = default;
														this.m__0024VpEDHa = (Quaternion[])(object)array3;
														// not recovered: Method not found @1833880
														transform = (Transform)(object)this.m__0024sdXECt;
														bool flag23 = this.m__0024sdXECt == null;
														obj4 = 0;
														num7 = num2;
														num8 = num11;
														vector3 = vector4;
														if (!flag23)
														{
															// not recovered: Unmanaged memory load: [3CD47C0]
															object obj15 = 0;
															nint num28 = default;
															nint num27 = num28;
															object obj16 = 0;
															object obj17 = 0;
															array = array3;
															Transform transform7 = (Transform)(object)this.m__0024sdXECt;
															while (true)
															{
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																obj14 = 0;
																object obj18 = obj16;
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																bool flag24 = (nint)obj18 < 0;
																obj4 = !flag24;
																double num29 = (double)obj16;
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																num21 = num29 - 0.0;
																flag6 = num21 == 0.0;
																object obj19 = obj16;
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																flag7 = (nint)obj19 >= 0;
																num28 = num27;
																object obj20 = obj16;
																object obj21 = obj17;
																num30 = num13;
																num31 = num;
																num7 = num2;
																num8 = num11;
																vector3 = vector4;
																transform = transform7;
																if (flag7)
																{
																	break;
																}
																object obj22 = obj16;
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																bool flag25 = (nint)obj22 < 0;
																obj4 = !flag25;
																double num32 = (double)obj16;
																// not recovered: Unmanaged memory load: [v383 @ X8_v36 (UnityEngine.Transform)+18]
																num21 = num32 - 0.0;
																flag6 = num21 == 0.0;
																if (obj4 == null)
																{
																	transform = (Transform)(object)((object)transform7 + obj16);
																	// not recovered: Unmanaged memory load: [v350 @ X8_v5 (UnityEngine.Transform)+20]
																	bool flag26 = (nint)0 == 0;
																	num28 = num27;
																	obj20 = obj16;
																	obj21 = obj17;
																	num7 = num2;
																	num8 = num11;
																	vector3 = vector4;
																	if (!flag26)
																	{
																		num28 = (nint)transform2;
																		// not recovered: Unmanaged memory load: [v350 @ X8_v5 (UnityEngine.Transform)+20]
																		Quaternion localRotation = ((Transform)0).localRotation;
																		bool flag27 = (object)transform2 == null;
																		obj20 = obj16;
																		obj21 = obj17;
																		num7 = num2;
																		num8 = num11;
																		vector3 = vector4;
																		if (!flag27)
																		{
																			obj20 = obj16 + 1;
																			obj14 = obj20 - 1;
																			object obj23 = obj14;
																			// not recovered: Unmanaged memory load: [v121 @ X26_v3 (Il2CppClass<UnityEngine.Transform>)+18]
																			bool flag28 = (nint)obj23 < 0;
																			obj4 = !flag28;
																			double num33 = (double)obj14;
																			// not recovered: Unmanaged memory load: [v121 @ X26_v3 (Il2CppClass<UnityEngine.Transform>)+18]
																			num21 = num33 - 0.0;
																			flag6 = num21 == 0.0;
																			array = null;
																			if (obj4 != null)
																			{
																				goto IL_164d;
																			}
																			object obj24 = (object)transform2 + obj17;
																			obj21 = obj17 + 16;
																			transform = transform3;
																			bool flag29 = (object)transform3 == null;
																			object obj25 = !flag29;
																			num7 = num2;
																			num8 = num11;
																			vector3 = vector4;
																			num27 = (nint)transform2;
																			obj16 = obj20;
																			obj17 = obj21;
																			array = null;
																			transform7 = transform3;
																			if (obj25 != null)
																			{
																				continue;
																			}
																		}
																	}
																	goto IL_0b18;
																}
																goto IL_164d;
															}
															Transform transform8 = base.transform;
															bool flag30 = (object)transform8 == null;
															num13 = num30;
															num = num31;
															if (!flag30)
															{
																Quaternion rotation = transform8.rotation;
																float num34 = modelYawOffset;
																// not recovered: Unmanaged memory load: [A1DFD0]
																vector6 = (Vector3)(num34 * 0);
																Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
																Quaternion rotation2 = default;
																Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation2);
																double num35 = num30 * (double)vector6;
																double num36 = (double)vector * num30;
																double num37 = num30;
																// not recovered: Unmanaged memory load: [A1DFD0]
																double num38 = num37 * 0.0;
																double num39 = num3 * num30;
																double num40 = num30 * num31;
																double num41 = num31 * num30;
																double num42 = num30 * num30;
																object obj26 = vector * vector6;
																double num43 = num35 + num36;
																double num44 = num3 * num31;
																double num45 = (double)vector * num31;
																double num46 = num38 + num39;
																double num47 = num31 * (double)vector6;
																double num48 = num3 * (double)vector6;
																double num49 = num40 + num41;
																Vector3 vector7 = vector;
																// not recovered: Unmanaged memory load: [A1DFD0]
																object obj27 = vector7 * 0;
																double num50 = num31 * num31;
																double num51 = num42 - (double)obj26;
																double num52 = num3;
																// not recovered: Unmanaged memory load: [A1DFD0]
																double num53 = num52 * 0.0;
																double num54 = num31;
																// not recovered: Unmanaged memory load: [A1DFD0]
																double num55 = num54 * 0.0;
																double num56 = num44 + num43;
																double num57 = num47 + num46;
																double num58 = (double)obj27 + num49;
																double num59 = num51 - num53;
																quaternion3 = (Quaternion)(num56 - num55);
																num8 = num57 - num45;
																vector3 = (Vector3)(num58 - num48);
																num7 = num59 - num50;
																Quaternion quaternion4 = ((GorillaBodyRig)quaternion2)._0024zkHNHJ(leftHand, leftFingers, quaternion3);
																this.m__0024ByOpyf = quaternion3;
																Transform[] array4 = rightFingers;
																Quaternion quaternion5 = ((GorillaBodyRig)quaternion4)._0024zkHNHJ(rightHand, rightFingers, quaternion3);
																this.m__0024svfnfy = quaternion3;
																_0024oWzuQa[] array5 = _0024pLzTZZ(leftFingers);
																_0024aBGFKP = array5;
																object obj28 = this + 728;
																// not recovered: Method not found @1833880
																_0024oWzuQa[] array6 = _0024pLzTZZ(leftThumb);
																_0024yrYXJT = array6;
																object obj29 = this + 736;
																// not recovered: Method not found @1833880
																_0024oWzuQa[] array7 = _0024pLzTZZ(rightFingers);
																_0024xpKlfq = array7;
																object obj30 = this + 744;
																// not recovered: Method not found @1833880
																_0024oWzuQa[] array8 = _0024pLzTZZ(rightThumb);
																_0024ZSgHMv = array8;
																object obj31 = this + 752;
																// not recovered: Method not found @1833880
																object obj32 = obj15;
																// not recovered: Unmanaged memory load: [v525 @ X0_v34+DC]
																transform = (Transform)0;
																if (!jaw)
																{
																	goto IL_1139;
																}
																// not recovered: Unknown call target operand: "SzArrayNew"
																UnityEngine.Object obj33 = default;
																bool flag31 = (object)obj33 == null;
																euler = vector6;
																num13 = num7;
																num = (double)vector3;
																num3 = num8;
																vector = (Vector3)quaternion3;
																if (!flag31)
																{
																	transform3 = jaw;
																	bool flag32 = (object)jaw == null;
																	array = (Transform[])1;
																	if (!flag32)
																	{
																		nint num60 = (nint)obj33;
																		// not recovered: Unmanaged memory load: [v563 @ X8_v15 (Il2CppClass<UnityEngine.Object>)+40]
																		array = (Transform[])0;
																		// not recovered: Method not found @1833984
																		bool flag33 = ex == null;
																		num13 = num7;
																		num = (double)vector3;
																		num3 = num8;
																		vector = (Vector3)quaternion3;
																		// not recovered: Unmanaged memory load: [v563 @ X8_v15 (Il2CppClass<UnityEngine.Object>)+40]
																		array2 = (Transform[])0;
																		if (flag33)
																		{
																			goto IL_1663;
																		}
																	}
																	// not recovered: Unmanaged memory load: [v304 @ X0_v70 (UnityEngine.Object)+18]
																	transform = (Transform)0;
																	// not recovered: Unmanaged memory load: [v304 @ X0_v70 (UnityEngine.Object)+18]
																	bool flag34 = (nint)0 == 0;
																	num13 = num7;
																	num = (double)vector3;
																	num3 = num8;
																	vector = (Vector3)quaternion3;
																	if (!flag34)
																	{
																		object obj34 = obj33 + 32;
																		obj34 = transform3;
																		// not recovered: Method not found @1833880
																		_0024oWzuQa[] array9 = _0024pLzTZZ((Transform[])(object)obj33);
																		bool flag35 = array9 == null;
																		euler = vector6;
																		num13 = num7;
																		num = (double)vector3;
																		num3 = num8;
																		vector = (Vector3)quaternion3;
																		if (flag35)
																		{
																			goto IL_0b18;
																		}
																		transform = (Transform)array9.Length;
																		bool flag36 = array9.Length == 0;
																		num13 = num7;
																		num = (double)vector3;
																		num3 = num8;
																		vector = (Vector3)quaternion3;
																		array = (Transform[])(object)obj33;
																		if (!flag36)
																		{
																			object obj35 = this + 760;
																			_0024CLWpzp = array9[0];
																			// not recovered: Method not found @1833880
																			goto IL_1139;
																		}
																	}
																	goto IL_164d;
																}
															}
														}
													}
													goto IL_0b18;
												}
											}
										}
									}
									goto IL_164d;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0b18;
		IL_18a7:
		float num61;
		this.m__0024zgWaJj = num61;
		return;
		IL_187d:
		UnityEngine.Object obj36;
		if ((bool)obj36)
		{
			bool flag37 = (object)headBone == null;
			Transform[] array4 = rightFingers;
			euler = vector6;
			num13 = num7;
			num = (double)vector3;
			num3 = num8;
			vector = (Vector3)quaternion3;
			if (!flag37)
			{
				Vector3 position6 = headBone.position;
				bool flag38 = (object)obj36 == null;
				array4 = rightFingers;
				euler = vector6;
				num13 = num7;
				num = (double)vector3;
				num3 = num8;
				vector = (Vector3)quaternion3;
				if (!flag38)
				{
					Vector3 position7 = ((Transform)obj36).position;
					double num62 = num8 - num8;
					double num63 = num62;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+DC]
					double num64 = num63 - 0.0;
					num61 = (float)num64;
					goto IL_18a7;
				}
			}
			goto IL_0b18;
		}
		// not recovered: Unmanaged memory load: [A1D90C]
		num61 = 0f;
		goto IL_18a7;
		IL_1663:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_1139:
		bool flag39 = (object)headBone == null;
		euler = vector6;
		num13 = num7;
		num = (double)vector3;
		num3 = num8;
		vector = (Vector3)quaternion3;
		if (!flag39)
		{
			Quaternion localRotation2 = headBone.localRotation;
			this.m__0024fbWyew = quaternion3;
			bool flag40 = (object)headBone == null;
			euler = vector6;
			num13 = num7;
			num = (double)vector3;
			num3 = num8;
			vector = (Vector3)quaternion3;
			if (!flag40)
			{
				Vector3 localPosition = headBone.localPosition;
				transform = (Transform)hideHeadInFirstPerson;
				this.m__0024PZyrXk = (Vector3)quaternion3;
				if (hideHeadInFirstPerson)
				{
					_0024VRwOLw(_1: true);
				}
				bool flag41 = (object)leftHand == null;
				euler = vector6;
				num13 = num7;
				num = (double)vector3;
				num3 = num8;
				vector = (Vector3)quaternion3;
				if (!flag41)
				{
					Vector3 localScale2 = leftHand.localScale;
					this.m__0024mwUnVK = (Vector3)quaternion3;
					bool flag42 = (object)rightHand == null;
					euler = vector6;
					num13 = num7;
					num = (double)vector3;
					num3 = num8;
					vector = (Vector3)quaternion3;
					if (!flag42)
					{
						Vector3 localScale3 = rightHand.localScale;
						this.m__0024ebgUFM = (Vector3)quaternion3;
						Vector3 vector8 = _0024yQqSYN(leftHand, leftFingers);
						_0024BAeZdI = (Vector3)quaternion3;
						Vector3 vector9 = _0024yQqSYN(rightHand, rightFingers);
						_0024QDuKnb = (Vector3)quaternion3;
						bool flag43 = (object)head == null;
						Transform[] array4 = rightFingers;
						euler = vector6;
						num13 = num7;
						num = (double)vector3;
						num3 = num8;
						vector = (Vector3)quaternion3;
						if (!flag43)
						{
							Vector3 eulerAngles = head.eulerAngles;
							this.m__0024FsETfm = (float)num8;
							bool flag44 = (object)leftUpper == null;
							array4 = rightFingers;
							euler = vector6;
							num13 = num7;
							num = (double)vector3;
							num3 = num8;
							vector = (Vector3)quaternion3;
							if (!flag44)
							{
								Transform parent = leftUpper.parent;
								bool flag45 = parent;
								bool flag46 = !flag45;
								obj36 = null;
								if (flag46)
								{
									goto IL_187d;
								}
								bool flag47 = (object)leftUpper == null;
								array4 = rightFingers;
								euler = vector6;
								num13 = num7;
								num = (double)vector3;
								num3 = num8;
								vector = (Vector3)quaternion3;
								transform2 = null;
								if (!flag47)
								{
									Transform parent2 = leftUpper.parent;
									bool flag48 = (object)parent2 == null;
									array4 = rightFingers;
									euler = vector6;
									num13 = num7;
									num = (double)vector3;
									num3 = num8;
									vector = (Vector3)quaternion3;
									transform2 = null;
									if (!flag48)
									{
										Transform parent3 = parent2.parent;
										obj36 = parent3;
										goto IL_187d;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0b18;
		IL_164d:
		ex = new IndexOutOfRangeException();
		array2 = array;
		goto IL_1663;
		IL_0b18:
		num30 = num13;
		num31 = num;
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1934C10", Offset = "0x1930C10", Length = "0x174")]
	private void Update()
	{
		if (~(useMicrophone ? 1u : 0u) != 0 || ~(_0024MnlRhS ? 1u : 0u) == 0)
		{
			return;
		}
		if (_0024HzKbYQ == null)
		{
			float unscaledTime = Time.unscaledTime;
			if (!(unscaledTime < _0024ZrKDIP))
			{
				_0024MnlRhS = true;
				IEnumerator routine = _0024gvAjKh();
				Coroutine coroutine = StartCoroutine(routine);
			}
			return;
		}
		int position = Microphone.GetPosition(_0024FPyBUP);
		if (position == _0024tciJLT)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			_0024tciJLT = position;
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			float num = _0024zulFLz + unscaledDeltaTime;
			bool flag = (double)num < 3.0;
			_0024zulFLz = num;
			if (!flag)
			{
				Microphone.End(_0024FPyBUP);
				object obj = this + 800;
				_0024HzKbYQ = null;
				// not recovered: Method not found @1833880
				object obj2 = this + 808;
				_0024FPyBUP = null;
				// not recovered: Method not found @1833880
				_0024zulFLz = 0f;
				float unscaledTime2 = Time.unscaledTime;
				float num2 = unscaledTime2 + _0024XmvJmZ;
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				_0024ZrKDIP = num2;
				_0024XmvJmZ = 60f;
			}
		}
		else
		{
			_0024zulFLz = 0f;
			_0024tciJLT = position;
		}
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1934DF0", Offset = "0x1930DF0", Length = "0x3C")]
	private void _0024szNXul()
	{
		_0024zulFLz = 0f;
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + _0024XmvJmZ;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		_0024ZrKDIP = num;
		_0024XmvJmZ = 60f;
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1934E2C", Offset = "0x1930E2C", Length = "0x34")]
	private void OnDisable()
	{
		if (_0024BtHjfS != null)
		{
			Microphone.End(_0024BtHjfS);
		}
		object obj = this + 816;
		_0024BtHjfS = null;
		// not recovered: Method not found @1833880
		_0024MnlRhS = false;
	}

	[IteratorStateMachine(typeof(_0024e))]
	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1934D84", Offset = "0x1930D84", Length = "0x6C")]
	private IEnumerator _0024gvAjKh()
	{
		// not recovered: Unmanaged memory load: [3CD4D48]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1934E88", Offset = "0x1930E88", Length = "0xE4")]
	public Vector3 _0024uREfax(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 96;
		}
		else
		{
			object obj3 = 120;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
		bool flag2 = (UnityEngine.Object)0;
		if (flag2)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
			if ((nint)0 != 0)
			{
				bool flag3 = !_1;
				object obj4 = !flag3;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
				}
				object obj6 = !flag3;
				object obj7 = ~obj6;
				if (obj7 == null)
				{
				}
				object obj8 = !flag3;
				object obj9 = ~obj8;
				if (obj9 == null)
				{
					object obj10 = 700;
				}
				else
				{
					object obj10 = 712;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
				nint num = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v105 @ X10_v3]
				return ((Transform)num).TransformPoint((Vector3)0);
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		return (Vector3)flag2;
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1934F6C", Offset = "0x1930F6C", Length = "0x318")]
	public bool _0024tKqhdC(bool _1, out Vector3 _2)
	{
		bool flag = !_1;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = !flag;
		object obj3 = ~obj2;
		if (obj3 == null)
		{
			object obj4 = 96;
		}
		else
		{
			object obj4 = 120;
		}
		object obj5 = obj;
		object obj6 = !flag;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			object obj8 = 128;
		}
		else
		{
			object obj8 = 144;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v87 @ X10_v3]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v82 @ X8_v3+98]
		object obj10 = 0;
		_2.x = (float)obj10;
		// not recovered: Unmanaged memory load: [v90 @ X8_v4+8]
		_2.z = 0f;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v80 @ X9_v2]
		bool flag2 = (UnityEngine.Object)0;
		bool flag3 = !flag2;
		bool result = false;
		float num5;
		float num9;
		float num10;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v87 @ X10_v3]
			bool flag4 = (nint)0 == 0;
			result = false;
			if (!flag4)
			{
				object obj11 = obj;
				bool flag5 = !_1;
				// not recovered: Unmanaged memory load: [v230 @ X8_v8+98]
				object obj12 = 0;
				object obj13 = !flag5;
				object obj14 = ~obj13;
				if (obj14 == null)
				{
					object obj15 = 400;
				}
				else
				{
					object obj15 = 412;
				}
				object obj16 = !flag5;
				object obj17 = ~obj16;
				if (obj17 == null)
				{
					object obj18 = 404;
				}
				else
				{
					object obj18 = 416;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v319 @ X10_v6]
				Vector3 vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v324 @ X9_v5]
				float num = 0f;
				object obj19 = !flag5;
				object obj20 = ~obj19;
				if (obj20 == null)
				{
					object obj21 = 408;
				}
				else
				{
					object obj21 = 420;
				}
				float num2 = num;
				// not recovered: Unmanaged memory load: [v238 @ X8_v9+4]
				float num3 = num2 - 0f;
				object obj22 = vector - obj12;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v331 @ X9_v7]
				float num4 = 0f;
				// not recovered: Unmanaged memory load: [v238 @ X8_v9+8]
				num5 = num4 - 0f;
				object obj23 = obj22 * obj22;
				float num6 = num3 * num3;
				float num7 = (float)obj23 + num6;
				float num8 = num5 * num5;
				num9 = num8 + num7;
				// not recovered: Unmanaged memory load: [A1D78C]
				num10 = 0f;
				float num11 = num9;
				// not recovered: Unmanaged memory load: [A1D78C]
				if (!(num11 < 0f))
				{
					object obj24 = indexStart + 2;
					// not recovered: Unmanaged memory load: [v89 @ X23_v1+18]
					bool flag6 = (nint)obj24 < 0;
					object obj25 = !flag6;
					// not recovered: Unmanaged memory load: [v89 @ X23_v1+18]
					if ((nint)obj24 < 0)
					{
						if (obj25 == null)
						{
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v87 @ X10_v3]
							object obj26 = 0 + obj24;
							object obj27 = obj26 + 32;
							if (!(UnityEngine.Object)obj27)
							{
								goto IL_0290;
							}
							// not recovered: Unmanaged memory load: [v89 @ X23_v1+18]
							bool flag7 = (nint)obj24 < 0;
							object obj28 = !flag7;
							if (obj28 == null)
							{
								if (obj27 == null)
								{
									goto IL_071a;
								}
								Vector3 vector2 = ((Transform)obj27).TransformPoint(vector);
								_2.x = (float)vector;
								_2.y = num;
								// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v331 @ X9_v7]
								_2.z = 0f;
								result = true;
								goto IL_07da;
							}
						}
						goto IL_070c;
					}
				}
				goto IL_0290;
			}
		}
		goto IL_07da;
		IL_07da:
		return result;
		IL_071a:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0290:
		object obj29 = 10604544 + 1672;
		float num12 = 0f;
		object obj30 = 0;
		float num13;
		object obj44;
		do
		{
			object obj31 = obj30 + 2;
			// not recovered: Unmanaged memory load: [v89 @ X23_v1+18]
			bool flag8 = (nint)obj31 >= 0;
			num13 = num12;
			if (flag8)
			{
				break;
			}
			object obj32 = obj31 - 1;
			// not recovered: Unmanaged memory load: [v89 @ X23_v1+18]
			bool flag9 = (nint)obj32 < 0;
			object obj33 = !flag9;
			if (obj33 != null)
			{
				goto IL_070c;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v87 @ X10_v3]
			object obj34 = 0 + obj30;
			// not recovered: Unmanaged memory load: [v551 @ X8_v17+30]
			bool flag10 = (UnityEngine.Object)0;
			bool flag11 = !flag10;
			float num14 = num5;
			float num15 = num10;
			float num16 = num9;
			if (!flag11)
			{
				// not recovered: Unmanaged memory load: [v551 @ X8_v17+28]
				bool flag12 = (UnityEngine.Object)0;
				bool flag13 = !flag12;
				num14 = num5;
				num15 = num10;
				num16 = num9;
				if (!flag13)
				{
					// not recovered: Unmanaged memory load: [v551 @ X8_v17+30]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v551 @ X8_v17+30]
						Vector3 position = ((Transform)0).position;
						// not recovered: Unmanaged memory load: [v551 @ X8_v17+30]
						Vector3 position2 = ((Transform)0).position;
						// not recovered: Unmanaged memory load: [v551 @ X8_v17+28]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v551 @ X8_v17+28]
							Vector3 position3 = ((Transform)0).position;
							// not recovered: Unmanaged memory load: [v551 @ X8_v17+30]
							int childCount = ((Transform)0).childCount;
							bool flag14 = childCount < 0;
							bool flag15 = childCount == 0;
							int num17 = childCount ^ childCount;
							int num18 = childCount & num17;
							bool flag16 = num18 < 0;
							bool flag17 = flag14 == flag16;
							object obj35 = !flag15;
							object obj36 = flag17 & obj35;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v80 @ X9_v2]
							if ((nint)0 != 0)
							{
								float num19 = num9 - num9;
								float num20 = num10 - num10;
								float num21 = num5 - num5;
								float num22 = num19;
								// not recovered: Unmanaged memory load: [v212 @ X25_v8+v535 @ TEMPCOND_v19*4]
								float num23 = num22 * 0f;
								float num24 = num20;
								// not recovered: Unmanaged memory load: [v212 @ X25_v8+v535 @ TEMPCOND_v19*4]
								float num25 = num24 * 0f;
								float num26 = num21;
								// not recovered: Unmanaged memory load: [v212 @ X25_v8+v535 @ TEMPCOND_v19*4]
								float num27 = num26 * 0f;
								float num28 = num9 + num23;
								float num = num10 + num25;
								Vector3 vector = (Vector3)(num5 + num27);
								// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v80 @ X9_v2]
								Vector3 position4 = ((Transform)0).position;
								float num29 = num28 - num23;
								float num30 = num - num25;
								num14 = (float)vector - num27;
								float num31 = num29 * num29;
								float num32 = num30 * num30;
								float num33 = num31 + num32;
								num15 = num14 * num14;
								num16 = num15 + num33;
								bool flag18 = num16 < num12;
								object obj37 = !flag18;
								float num34 = num16 - num12;
								bool flag19 = num34 == 0f;
								object obj38 = ~obj37;
								object obj39 = obj38 | flag19;
								if (obj39 == null)
								{
									_2.x = num28;
									_2.y = num;
									_2.z = (float)vector;
									num12 = num16;
								}
								goto IL_0903;
							}
						}
					}
					goto IL_071a;
				}
			}
			goto IL_0903;
			IL_0903:
			object obj40 = obj32 + 1;
			obj30 += 3;
			bool flag20 = (nint)obj40 < 2;
			object obj41 = !flag20;
			object obj42 = obj40 - 2;
			bool flag21 = obj42 == null;
			object obj43 = ~obj41;
			obj44 = obj43 | flag21;
			num13 = num12;
			num5 = num14;
			num10 = num15;
			num9 = num16;
		}
		while (obj44 != null);
		bool flag22 = num13 < 0f;
		bool flag23 = num13 == 0f;
		object obj45 = num13 ^ num13;
		object obj46 = num13 & obj45;
		bool flag24 = (nint)obj46 < 0;
		bool flag25 = flag22 == flag24;
		object obj47 = !flag23;
		bool flag26 = (byte)((flag25 & obj47) ? 1 : 0) != 0;
		result = flag26;
		goto IL_07da;
		IL_070c:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_071a;
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x19317C4", Offset = "0x192D7C4", Length = "0x180")]
	public static Vector3 _0024MDzDwd(int _1, Transform _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v74 @ X21_v3 (UnityEngine.Object)+28]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v74 @ X21_v3 (UnityEngine.Object)+28]
					if ((nint)0 == 0)
					{
						goto IL_01d8;
					}
					// not recovered: Unmanaged memory load: [v74 @ X21_v3 (UnityEngine.Object)+28]
					if (((Behaviour)0).isActiveAndEnabled)
					{
						bool _3 = _1 == 0;
						// not recovered: Unmanaged memory load: [v74 @ X21_v3 (UnityEngine.Object)+28]
						bool flag = ((GorillaBodyRig)0)._0024tKqhdC(_3, out var _);
						if (flag)
						{
							return (Vector3)flag;
						}
					}
				}
				goto IL_0172;
			}
		}
		else
		{
			bool flag2 = (UnityEngine.Object)null;
			bool flag3 = !flag2;
			object obj5 = !flag3;
			if (obj5 == null)
			{
				goto IL_0172;
			}
		}
		goto IL_01d8;
		IL_01d8:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_0172:
		bool flag4 = _2;
		if (flag4)
		{
			if ((object)_2 != null)
			{
				return _2.position;
			}
			goto IL_01d8;
		}
		return (Vector3)flag4;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1935284", Offset = "0x1931284", Length = "0x10")]
	public void _0024cldPwn(float _1)
	{
		float num = this.m__0024FsETfm + _1;
		this.m__0024FsETfm = num;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1935294", Offset = "0x1931294", Length = "0x194")]
	public Quaternion _0024SdFBuA(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 96;
		}
		else
		{
			object obj3 = 120;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v61 @ X8_v4]
		bool flag2 = (UnityEngine.Object)0;
		if (flag2)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v61 @ X8_v4]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v61 @ X8_v4]
				Quaternion rotation = ((Transform)0).rotation;
				if (_1)
				{
				}
				Quaternion rotation2 = default;
				return Quaternion.Internal_Inverse(in rotation2);
			}
			NullReferenceException ex = new NullReferenceException();
			return (Quaternion)ex;
		}
		return (Quaternion)flag2;
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1935428", Offset = "0x1931428", Length = "0x120")]
	public Vector3 _0024AursQd(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 96;
		}
		else
		{
			object obj3 = 120;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
		bool flag2 = (UnityEngine.Object)0;
		if (flag2)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
			if ((nint)0 != 0)
			{
				bool flag3 = !_1;
				object obj4 = !flag3;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
				}
				object obj6 = !flag3;
				object obj7 = ~obj6;
				if (obj7 == null)
				{
				}
				object obj8 = !flag3;
				object obj9 = ~obj8;
				if (obj9 == null)
				{
				}
				object obj10 = !flag3;
				object obj11 = ~obj10;
				if (obj11 == null)
				{
				}
				object obj12 = !flag3;
				object obj13 = ~obj12;
				if (obj13 == null)
				{
					object obj14 = 700;
				}
				else
				{
					object obj14 = 712;
				}
				object obj15 = !flag3;
				object obj16 = ~obj15;
				if (obj16 == null)
				{
					object obj17 = 300;
				}
				else
				{
					object obj17 = 312;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v118 @ X9_v7]
				nint num = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v116 @ X10_v5]
				Vector3 position = (Vector3)(num + 0);
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v53 @ X8_v4]
				return ((Transform)0).TransformPoint(position);
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		return (Vector3)flag2;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1934AF0", Offset = "0x1930AF0", Length = "0x120")]
	private Vector3 _0024yQqSYN(Transform _1, Transform[] _2)
	{
		bool flag = _2 == null;
		GorillaBodyRig gorillaBodyRig = this;
		if (!flag)
		{
			bool flag2 = _2.Length == 0;
			gorillaBodyRig = this;
			if (!flag2)
			{
				if (_2.Length == 0)
				{
					goto IL_0163;
				}
				bool flag3 = _2[0];
				bool flag4 = !flag3;
				gorillaBodyRig = (GorillaBodyRig)flag3;
				if (!flag4)
				{
					if ((object)_1 != null)
					{
						Vector3 position = _1.position;
						if (_2.Length == 0)
						{
							goto IL_0163;
						}
						if ((object)_2[0] != null)
						{
							Vector3 position2 = _2[0].position;
							object obj2 = default;
							object obj = obj2 - obj2;
							float num = palmCenter * (float)obj;
							Vector3 position3 = (Vector3)(obj2 + num);
							return _1.InverseTransformPoint(position3);
						}
					}
					goto IL_0171;
				}
			}
		}
		return (Vector3)gorillaBodyRig;
		IL_0171:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_0163:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_0171;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1935548", Offset = "0x1931548", Length = "0xA4")]
	private Vector3 _0024vfQrKx(Transform _1)
	{
		bool flag = _1;
		if (flag)
		{
			if ((object)_1 != null)
			{
				Quaternion rotation = _1.rotation;
				Quaternion quaternion = default;
				return quaternion * handPositionOffset;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		return (Vector3)flag;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x19355EC", Offset = "0x19315EC", Length = "0x120")]
	private Vector3 _0024vUePtc(Transform _1, Vector3 _2, Quaternion _3)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v28 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v29 @ X8_v4+8]
		object obj5 = default;
		object obj4 = obj5 - 0;
		// not recovered: Unmanaged memory load: [v29 @ X8_v4+4]
		object obj7 = default;
		object obj6 = obj7 - 0;
		object obj8 = _2 - obj3;
		object obj9 = obj8 * obj8;
		object obj10 = obj6 * obj6;
		object obj11 = obj9 + obj10;
		object obj12 = obj4 * obj4;
		object obj13 = obj12 + obj11;
		// not recovered: Unmanaged memory load: [A1D78C]
		bool flag = (nint)obj13 < 0;
		Vector3 result = (Vector3)this;
		if (!flag)
		{
			if ((object)_1 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			Vector3 vector = _1.TransformVector(_2);
			Quaternion rotation = _1.rotation;
			Quaternion rotation2 = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
			Vector3 vector2 = (Quaternion)_2 * _2;
			result = _3 * _2;
		}
		return result;
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x1934298", Offset = "0x1930298", Length = "0x360")]
	private unsafe Quaternion _0024zkHNHJ(Transform _1, Transform[] _2, Quaternion _3)
	{
		if (_2 == null || _2.Length == 0)
		{
			goto IL_00f6;
		}
		object obj;
		object obj2 = default;
		object obj3;
		object obj4 = default;
		Quaternion quaternion;
		if (_2.Length != 0)
		{
			if (!_2[0])
			{
				goto IL_00f6;
			}
			if (_2.Length != 0)
			{
				if ((object)_2[0] == null)
				{
					goto IL_023b;
				}
				Vector3 position = _2[0].position;
				obj = obj2;
				obj3 = obj4;
				quaternion = _3;
				goto IL_0274;
			}
		}
		goto IL_0249;
		IL_0249:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Quaternion)ex;
		IL_023b:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0249;
		IL_0274:
		Quaternion rotation = default;
		Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
		if ((object)_1 != null)
		{
			Vector3 position2 = _1.position;
			object obj5 = quaternion - _3;
			object obj6 = obj3 - obj4;
			object obj7 = obj - obj2;
			object obj8 = obj5 * obj5;
			object obj9 = obj6 * obj6;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj10 = 0;
			object obj11 = obj8 + obj9;
			object obj12 = obj7 * obj7;
			object obj13 = obj12 + obj11;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 vector;
			if ((nint)obj13 > 0)
			{
				vector = (Vector3)(obj5 / obj13);
			}
			else
			{
				object obj14 = obj10;
				// not recovered: Unmanaged memory load: [v333 @ X8_v13+98]
				object obj15 = 0;
				vector = (Vector3)obj15;
			}
			Vector3 vector2 = _3 * vector;
			Vector3 fromDirection = default;
			Vector3 toDirection = default;
			Quaternion quaternion3 = Quaternion.Internal_FromToRotation(in fromDirection, in toDirection);
			Quaternion quaternion4 = Quaternion.Internal_Inverse(in *(Quaternion*)(&fromDirection));
			return _1.rotation;
		}
		goto IL_023b;
		IL_00f6:
		if ((object)_1 == null)
		{
			goto IL_023b;
		}
		Vector3 position3 = _1.position;
		Vector3 up = _1.up;
		quaternion = (Quaternion)(_3 + _3);
		obj3 = obj4 + obj4;
		obj = obj2 + obj2;
		goto IL_0274;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x19345F8", Offset = "0x19305F8", Length = "0x404")]
	private _0024oWzuQa[] _0024pLzTZZ(Transform[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD4D38]
		object obj = 0;
		if (_1 != null)
		{
			object obj2 = _1.Length;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj3 = _1.Length;
			_0024oWzuQa[] array = default;
			if (_1.Length >= 1)
			{
				// not recovered: Unmanaged memory load: [3CD4D40]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj5 = 0;
				object obj6 = 32;
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [A1DF14]
				Quaternion quaternion = (Quaternion)0;
				object obj14 = default;
				Quaternion quaternion2 = default;
				Quaternion rotation2 = default;
				IndexOutOfRangeException ex2 = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj8 = !flag;
					Transform transform = (Transform)obj2;
					object obj9;
					object obj31;
					object obj32;
					object obj34;
					Vector3 vector;
					if (obj8 == null)
					{
						obj9 = new object();
						bool flag2 = obj9 == null;
						transform = null;
						if (!flag2)
						{
							object obj10 = obj9 + 16;
							// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
							obj10 = 0;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
							bool flag3 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
							transform = (Transform)0;
							if (!flag3)
							{
								// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
								Quaternion localRotation = ((Transform)0).localRotation;
								// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
								int childCount = ((Transform)0).childCount;
								Quaternion quaternion3;
								Quaternion quaternion4;
								object obj20;
								if (childCount > 0)
								{
									// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
									Transform child = ((Transform)0).GetChild(0);
									bool flag4 = (object)child == null;
									nint num = unchecked((nint)null);
									transform = null;
									if (flag4)
									{
										goto IL_0610;
									}
									Vector3 position = child.position;
									// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
									Vector3 position2 = ((Transform)0).position;
									object obj11 = quaternion - quaternion;
									object obj12 = quaternion2 - quaternion2;
									object obj13 = obj14 - obj14;
									object obj15 = obj11 * obj11;
									object obj16 = obj12 * obj12;
									object obj17 = obj15 + obj16;
									object obj18 = obj13 * obj13;
									object obj19 = obj18 + obj17;
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									// not recovered: Unmanaged memory load: [A1DF8C]
									if ((nint)obj19 > 0)
									{
										quaternion3 = (Quaternion)(obj11 / obj19);
										quaternion4 = (Quaternion)(obj12 / obj19);
										obj20 = obj13 / obj19;
										num = unchecked((nint)null);
										transform = null;
									}
									else
									{
										object obj21 = obj5;
										// not recovered: Unmanaged memory load: [v651 @ X8_v27+98]
										object obj22 = 0;
										quaternion3 = (Quaternion)obj22;
										// not recovered: Unmanaged memory load: [v578 @ X8_v28+4]
										quaternion4 = (Quaternion)0;
										// not recovered: Unmanaged memory load: [v578 @ X8_v28+8]
										obj20 = 0;
										num = unchecked((nint)null);
										transform = null;
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
									Vector3 up = ((Transform)0).up;
									obj20 = obj14;
									quaternion4 = quaternion2;
									quaternion3 = quaternion;
									transform = null;
								}
								object obj23 = obj5;
								// not recovered: Unmanaged memory load: [v580 @ X8_v12+98]
								object obj24 = 0;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+24]
								obj14 = 0;
								object obj25 = obj20;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+24]
								object obj26 = obj25 * 0;
								Quaternion quaternion5 = quaternion4;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+2C]
								object obj27 = quaternion5 * 0;
								object obj28 = obj20;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+28]
								vector = (Vector3)(obj28 * 0);
								Quaternion quaternion6 = quaternion3;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+2C]
								object obj29 = quaternion6 * 0;
								Quaternion quaternion7 = quaternion3;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+28]
								object obj30 = quaternion7 * 0;
								obj31 = obj27 - vector;
								obj32 = obj26 - obj29;
								Quaternion quaternion8 = quaternion4;
								// not recovered: Unmanaged memory load: [v514 @ X8_v13+24]
								object obj33 = quaternion8 * 0;
								obj34 = obj30 - obj33;
								object obj35 = obj31 * obj31;
								object obj36 = obj32 * obj32;
								object obj37 = obj35 + obj36;
								object obj38 = obj34 * obj34;
								quaternion = (Quaternion)(obj38 + obj37);
								Quaternion quaternion9 = quaternion;
								// not recovered: Unmanaged memory load: [A1DF14]
								bool flag5 = quaternion9 >= (object)0;
								// not recovered: Unmanaged memory load: [A1DF14]
								quaternion2 = (Quaternion)0;
								if (flag5)
								{
									goto IL_0836;
								}
								bool flag6 = (object)this == null;
								// not recovered: Unmanaged memory load: [A1DF14]
								quaternion2 = (Quaternion)0;
								if (!flag6)
								{
									Transform transform2 = base.transform;
									bool flag7 = (object)transform2 == null;
									// not recovered: Unmanaged memory load: [A1DF14]
									quaternion2 = (Quaternion)0;
									transform = null;
									if (!flag7)
									{
										Vector3 forward = transform2.forward;
										Quaternion quaternion10 = quaternion4;
										// not recovered: Unmanaged memory load: [v514 @ X8_v13+24]
										obj27 = quaternion10 * 0;
										object obj39 = obj20;
										// not recovered: Unmanaged memory load: [A1DF14]
										object obj40 = obj39 * 0;
										object obj41 = obj20 * quaternion;
										obj14 = quaternion3 * obj14;
										Quaternion quaternion11 = quaternion3;
										// not recovered: Unmanaged memory load: [A1DF14]
										quaternion2 = quaternion11 * 0;
										quaternion = quaternion4 * quaternion;
										obj31 = obj27 - obj40;
										obj32 = obj41 - obj14;
										obj34 = quaternion2 - quaternion;
										goto IL_0836;
									}
								}
							}
						}
						goto IL_0610;
					}
					goto IL_061e;
					IL_062c:
					// not recovered: Method not found @1833D8C
					return (_0024oWzuQa[])(object)new ArgumentNullException();
					IL_0610:
					NullReferenceException ex = new NullReferenceException();
					goto IL_061e;
					IL_0836:
					// not recovered: Unmanaged memory load: [_1 @ X1 (UnityEngine.Transform[])+v278 @ X28_v5]
					Quaternion rotation = ((Transform)0).rotation;
					Quaternion quaternion12 = Quaternion.Internal_Inverse(in rotation2);
					object obj42 = obj31 * obj31;
					object obj43 = obj32 * obj32;
					object obj44 = obj42 + obj43;
					object obj45 = obj34 * obj34;
					object obj46 = obj44 + obj45;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					if ((nint)obj46 > 0)
					{
						vector = (Vector3)(obj31 / obj46);
						object obj26 = obj32 / obj46;
						object obj47 = obj34 / obj46;
					}
					else
					{
						object obj48 = obj5;
						// not recovered: Unmanaged memory load: [v665 @ X8_v21+98]
						object obj49 = 0;
						vector = (Vector3)obj49;
						// not recovered: Unmanaged memory load: [v666 @ X8_v22+4]
						object obj26 = 0;
						// not recovered: Unmanaged memory load: [v666 @ X8_v22+8]
						object obj47 = 0;
					}
					Vector3 vector2 = quaternion * vector;
					bool flag8 = array == null;
					transform = null;
					if (flag8)
					{
						goto IL_0610;
					}
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v461 @ X8_v18 (Il2CppClass<$oWzuQa[]>)+40]
					transform = (Transform)0;
					// not recovered: Method not found @1833984
					if (ex2 != null)
					{
						bool flag9 = (nint)obj7 < array.Length;
						object obj50 = !flag9;
						if (obj50 == null)
						{
							object obj51 = (object)array + obj6;
							// not recovered: Method not found @1833880
							obj3 = _1.Length;
							obj7++;
							obj6 += 8;
							bool flag10 = (nint)obj7 < _1.Length;
							rotation2 = quaternion;
							obj2 = obj9;
							if (!flag10)
							{
								break;
							}
							continue;
						}
						goto IL_061e;
					}
					goto IL_062c;
					IL_061e:
					ex2 = new IndexOutOfRangeException();
					goto IL_062c;
				}
			}
			return array;
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		_0024oWzuQa[] result = default;
		return result;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x1935714", Offset = "0x1931714", Length = "0x100")]
	private bool _0024xjAMYk(Transform _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				Vector3 position = _1.position;
				Vector3 position2 = default;
				return Physics.CheckSphere(position2, supportRadius, (int)floorLayers, QueryTriggerInteraction.Ignore);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x1935814", Offset = "0x1931814", Length = "0x1084")]
	private unsafe void LateUpdate()
	{
		int num = every;
		int num2;
		if (every >= 2)
		{
			int frameCount = Time.frameCount;
			num2 = every;
			object obj = _0024NyeGbI + frameCount;
			int num3 = obj / every;
			object obj2 = num3 * every;
			num = obj - obj2;
			if (obj != obj2)
			{
				return;
			}
		}
		Transform transform = leftHandTarget;
		float num4;
		float deltaTime;
		bool flag;
		double num5;
		if (_0024xjAMYk(leftHandTarget))
		{
			num4 = this.m__0024VRwOLw;
			deltaTime = Time.deltaTime;
			num5 = 1.0;
			flag = false;
		}
		else
		{
			transform = rightHandTarget;
			bool flag2 = _0024xjAMYk(rightHandTarget);
			num4 = this.m__0024VRwOLw;
			deltaTime = Time.deltaTime;
			bool flag3 = !flag2;
			object obj3 = !flag3;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				num5 = 1.0;
				flag = flag2;
			}
			else
			{
				num5 = 0.0;
				flag = flag2;
			}
		}
		double num6 = num5 - (double)num4;
		Vector3 vector = (Vector3)supportBlendSpeed;
		float num7 = deltaTime * supportBlendSpeed;
		float num8 = deltaTime * supportBlendSpeed;
		float num9 = 0f - num8;
		bool flag4 = num6 < 0.0;
		object obj5 = num6 ^ num6;
		object obj6 = num6 & obj5;
		bool flag5 = (nint)obj6 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag6 = flag4 == flag5;
		object obj7 = !flag6;
		object obj8 = ~obj7;
		if (obj8 != null)
		{
			num9 = num7;
		}
		bool flag7 = num6 < (double)num7;
		object obj9 = !flag7;
		double num10 = num6 - (double)num7;
		bool flag8 = num10 < 0.0;
		bool flag9 = num10 == 0.0;
		float num11 = num4 + num9;
		object obj10 = !flag9;
		double num12 = (((obj9 & obj10) == 0) ? num5 : ((double)num11));
		this.m__0024VRwOLw = (float)num12;
		bool flag10 = (object)head == null;
		Vector3 vector2 = (Vector3)num7;
		double num13 = default;
		Vector3 vector3 = (Vector3)num13;
		Quaternion quaternion = (Quaternion)num12;
		double num14 = num4;
		Transform transform2 = (Transform)num;
		if (flag10)
		{
			goto IL_19ce;
		}
		Vector3 eulerAngles = head.eulerAngles;
		num6 = this.m__0024VRwOLw;
		bool flag11 = this.m__0024VRwOLw < 0f;
		double num15 = 0.0;
		if (!flag11)
		{
			bool flag12 = !((double)this.m__0024VRwOLw > 1.0);
			num15 = this.m__0024VRwOLw;
			if (!flag12)
			{
				num15 = 1.0;
			}
		}
		bool flag13 = bodyTurnSpeed < 0f;
		obj9 = !flag13;
		flag8 = bodyTurnSpeed < 0f;
		flag9 = bodyTurnSpeed == 0f;
		object obj11 = ~obj9;
		bool flag14 = (byte)((obj11 | flag9) ? 1 : 0) != 0;
		vector2 = (Vector3)num7;
		num10 = bodyTurnSpeed;
		num14 = num5;
		object obj14;
		if (!flag14)
		{
			double num16 = 1.0 - (double)freeTurnBoost;
			double num17 = num16 * num15;
			double num18 = (double)freeTurnBoost + num17;
			float deltaTime2 = Time.deltaTime;
			double num19 = (double)bodyTurnSpeed * num18;
			object obj12 = 0.0 - num19;
			float num20 = (float)obj12 * deltaTime2;
			// not recovered: Method not found @3AE3DA0
			double num21 = num5 - (double)this.m__0024FsETfm;
			double num22 = num21 / 1135869952.0;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			double num23 = num22 * 1135869952.0;
			vector = (Vector3)(num21 - num23);
			num5 = 1.0 - (double)num20;
			bool flag15 = vector < (object)0;
			vector2 = (Vector3)num7;
			num6 = 0.0;
			if (!flag15)
			{
				object obj13 = vector - 1135869952;
				bool flag16 = obj13 == null;
				obj14 = !flag16;
				bool flag17 = vector > (object)1135869952;
				Vector3 vector4 = (Vector3)1135869952;
				if (!flag17)
				{
					flag17 = vector <= (object)1127481344;
					vector4 = vector;
					vector2 = vector;
					flag14 = flag17;
					num6 = (double)vector;
					if (flag17)
					{
						goto IL_2d9b;
					}
				}
				num6 = (double)vector4 + 3283353600.0;
				vector2 = vector4;
				flag14 = flag17;
			}
			goto IL_2d9b;
		}
		goto IL_3a40;
		IL_3362:
		Transform transform3 = (Transform)(this + 628);
		double num25;
		double num24 = num25 * (double)headRollFollow;
		double num26 = 0f - maxBodyRoll;
		if (!(num24 < num26))
		{
			bool flag18 = !(num24 > (double)maxBodyRoll);
			num26 = num24;
			if (!flag18)
			{
				num26 = maxBodyRoll;
			}
		}
		num2 = this + 640;
		double num28;
		double num27 = num26 * num28;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		double num30;
		double num29 = num30 * num24;
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		Transform transform4;
		nint num31 = (nint)transform4;
		// not recovered: Unmanaged memory load: [v2134 @ X8_v35 (Il2CppClass<UnityEngine.Transform>)+98]
		transform2 = (Transform)0;
		double num32 = (double)transform2;
		// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+8]
		Vector3 vector5 = (Vector3)0;
		float deltaTime3 = Time.deltaTime;
		float num33 = deltaTime3 * -8f;
		// not recovered: Method not found @3AE3DA0
		double num34 = 1.0 - (double)num33;
		bool flag19 = num34 < 0.0;
		double num35 = 0.0;
		if (!flag19)
		{
			bool flag20 = !(num34 > 1.0);
			num35 = num34;
			if (!flag20)
			{
				num35 = 1.0;
			}
		}
		double num36 = num32 - (double)transform3;
		double num37 = (double)vector5;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+27C]
		num6 = num37 - 0.0;
		Quaternion quaternion3 = default;
		double num38 = num36 * (double)quaternion3;
		double num39 = num6 * num35;
		double num40 = (double)transform3 + num38;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+27C]
		num28 = 0.0 + num39;
		double num41 = num40 * num40;
		double num42 = num28 * num28;
		transform3 = (Transform)num40;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		double num43 = num42 + num41;
		bool flag21 = num43 < num14;
		obj9 = !flag21;
		num10 = num43 - num14;
		flag8 = num10 < 0.0;
		flag9 = num10 == 0.0;
		Vector3 vector6;
		double num44;
		Vector3 vector7;
		double num45;
		Vector3 vector8;
		double num56 = default;
		if (!(num43 > num14))
		{
			euler = (Vector3)num29;
			vector6 = vector;
			num44 = num30;
			vector7 = (Vector3)num27;
			num45 = num29;
			vector8 = vector;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v2340 @ X0_v107+DC]
			transform2 = (Transform)0;
			double num46 = num40 * num40;
			double num47 = num28 * num28;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num48 = (float)num46 + (float)num47;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			Quaternion quaternion4 = Quaternion.Internal_AngleAxis(num48, in euler);
			double num49 = num27 * num47;
			double num50 = num29 * num47;
			double num51 = num30 * num47;
			float num52 = (float)num27 * num48;
			float num53 = (float)vector * num48;
			double num54 = (double)vector * num28;
			object obj17 = vector * num40;
			double num55 = (double)vector * num47;
			num56 = num29 * num40;
			double num57 = num49 + (double)num53;
			double num58 = num30 * num28;
			double num59 = num50 + num54;
			double num60 = num27 * num40;
			double num61 = num51 + (double)obj17;
			double num62 = num29 * (double)num48;
			double num63 = num55 - (double)num52;
			double num64 = num29 * num28;
			double num65 = num27 * num28;
			double num66 = num30 * (double)num48;
			num6 = num30 * num40;
			vector2 = (Vector3)(num58 + num57);
			double num67 = num60 + num59;
			float num68 = (float)num62 + (float)num61;
			vector6 = (Vector3)(num63 - num64);
			double num69 = (double)vector2 - num56;
			num45 = num67 - num66;
			num44 = (double)num68 - num65;
			vector8 = vector6 - num6;
			euler = (Vector3)num40;
			vector7 = (Vector3)num69;
		}
		Transform transform5 = base.transform;
		float num70 = modelYawOffset;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion5 = (Quaternion)(num70 * 0);
		Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
		bool flag22 = (byte)(int)(~transform5) != 0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		double num71 = 0.0;
		euler = (Vector3)0;
		vector = vector6;
		double num72 = num44;
		vector3 = vector7;
		double num73 = num45;
		// not recovered: Unmanaged memory load: [A1DFD0]
		num5 = 0.0;
		quaternion = quaternion5;
		num14 = (double)vector8;
		transform = null;
		flag = (byte)(int)transform5 != 0;
		if (!flag22)
		{
			object obj18 = vector8 * vector6;
			object obj19 = vector7 * quaternion5;
			double num74 = (double)vector8 * num6;
			double num75 = num44 * (double)vector6;
			double num76 = (double)vector8;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num77 = num76 * 0.0;
			double num78 = num45 * (double)vector6;
			object obj20 = vector8 * quaternion5;
			object obj21 = vector7 * vector6;
			object obj22 = obj18 - obj19;
			double num79 = num45;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num80 = num79 * 0.0;
			double num81 = num74 + num75;
			double num82 = (double)vector7;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num83 = num82 * 0.0;
			double num84 = num77 + num78;
			double num85 = num44 * (double)quaternion5;
			double num86 = num45 * (double)quaternion5;
			object obj23 = obj20 + obj21;
			double num87 = num45 * num6;
			vector2 = (Vector3)(obj22 - num80);
			double num67 = num83 + num81;
			double num60 = num44 * num6;
			double num88 = num85 + num84;
			double num61 = (double)vector7 * num6;
			double num89 = num44;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num62 = num89 * 0.0;
			double num64 = num87 + (double)obj23;
			vector = vector2 - num60;
			num6 = num67 - num86;
			num5 = num88 - num61;
			quaternion = (Quaternion)(num64 - num62);
			transform5.rotation = quaternion;
			Transform transform6 = base.transform;
			bool flag23 = (object)transform6 == null;
			// not recovered: Unmanaged memory load: [A1DFD0]
			num71 = 0.0;
			euler = (Vector3)0;
			float num68 = (float)num88;
			num72 = num44;
			vector3 = vector7;
			num73 = num45;
			num14 = (double)vector8;
			transform = null;
			flag = (byte)(int)transform5 != 0;
			if (!flag23)
			{
				Vector3 vector9 = transform6.TransformPoint(this.m__0024DAwejf);
				Transform transform7 = base.transform;
				bool flag24 = (object)transform7 == null;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num71 = 0.0;
				euler = (Vector3)0;
				num68 = (float)num88;
				num72 = num44;
				vector3 = vector7;
				num73 = num45;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
				num6 = 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
				num5 = 0.0;
				quaternion = (Quaternion)this.m__0024DAwejf;
				num14 = (double)this.m__0024DAwejf;
				transform = null;
				flag = (byte)(int)transform5 != 0;
				if (!flag24)
				{
					Vector3 position = transform7.position;
					Transform transform8 = base.transform;
					transform2 = head;
					bool flag25 = (object)head == null;
					num71 = num45;
					Quaternion quaternion7 = (Quaternion)vector7;
					double num90 = num44;
					euler = (Vector3)0;
					num68 = (float)num88;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
					num72 = 0.0;
					vector3 = vector7;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
					num73 = 0.0;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
					num6 = 0.0;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
					num5 = 0.0;
					quaternion = (Quaternion)this.m__0024DAwejf;
					num14 = (double)this.m__0024DAwejf;
					transform = null;
					flag = (byte)(int)transform5 != 0;
					if (!flag25)
					{
						Vector3 position2 = head.position;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+E0]
						num68 = 0f;
						vector2 = headOffset;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+DC]
						num67 = 0.0;
						Vector3 vector10 = (Quaternion)vector7 * headOffset;
						bool flag26 = (byte)(int)(~transform8) != 0;
						num71 = num45;
						quaternion7 = (Quaternion)vector7;
						num90 = num44;
						euler = (Vector3)0;
						vector = vector8;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
						num28 = 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
						num72 = 0.0;
						vector3 = this.m__0024DAwejf;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
						num73 = 0.0;
						num6 = num44;
						num5 = num45;
						quaternion = (Quaternion)vector7;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
						num14 = 0.0;
						transform = null;
						flag = (byte)(int)transform8 != 0;
						if (!flag26)
						{
							nint num91 = (nint)transform4;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
							double num92 = 0.0 + num44;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
							double num93 = 0.0;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
							double num94 = num93 - 0.0;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
							double num95 = 0.0 + num45;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
							double num96 = 0.0;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
							double num97 = num96 - 0.0;
							// not recovered: Unmanaged memory load: [v2494 @ X8_v39 (Il2CppClass<UnityEngine.Transform>)+98]
							transform2 = (Transform)0;
							object obj24 = this.m__0024DAwejf + vector7;
							object obj25 = this.m__0024DAwejf - this.m__0024DAwejf;
							num68 = this.m__0024ZcjcUc;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+1C]
							num61 = 0.0;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+20]
							num60 = 0.0;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+18]
							num62 = 0.0;
							double num98 = num92 - num94;
							double num99 = num95 - num97;
							object obj26 = obj24 - obj25;
							double num100 = this.m__0024ZcjcUc;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+18]
							num67 = num100 * 0.0;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+20]
							vector = (Vector3)(0 * this.m__0024ZcjcUc);
							float num101 = this.m__0024ZcjcUc;
							// not recovered: Unmanaged memory load: [v917 @ X8_v8 (UnityEngine.Transform)+1C]
							vector2 = (Vector3)(num101 * 0);
							Vector3 vector11 = (Vector3)(obj26 + num67);
							num6 = num98 + (double)vector;
							num5 = num99 + (double)vector2;
							transform8.position = vector11;
							num2 = (int)this.m__0024sdXECt;
							bool flag27 = this.m__0024sdXECt == null;
							num71 = num45;
							quaternion7 = (Quaternion)vector7;
							num90 = num44;
							euler = (Vector3)0;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
							num28 = 0.0;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
							num72 = 0.0;
							vector3 = this.m__0024DAwejf;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
							num73 = 0.0;
							quaternion = (Quaternion)vector11;
							// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
							num14 = 0.0;
							transform = null;
							flag = (byte)(int)transform8 != 0;
							if (!flag27)
							{
								Transform transform9 = transform4;
								object obj28 = default;
								object obj27 = obj28;
								Vector3 vector12 = vector;
								double num102 = num6;
								double num103 = num5;
								Quaternion quaternion8 = (Quaternion)vector11;
								Transform transform10 = null;
								bool flag28 = false;
								int num104 = (int)this.m__0024sdXECt;
								Transform transform11 = null;
								bool flag29 = (byte)(int)transform8 != 0;
								Vector3 vector21 = default;
								double num130 = default;
								object obj33 = default;
								double num112 = default;
								GorillaBodyRig gorillaBodyRig = default;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
									Quaternion[] array = (Quaternion[])0;
									bool flag30 = flag28;
									// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
									bool flag31 = (nint)(flag30 ? 1 : 0) < (nint)0;
									obj9 = !flag31;
									double num105 = (flag28 ? 1 : 0);
									// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
									num10 = num105 - 0.0;
									flag8 = num10 < 0.0;
									flag9 = num10 == 0.0;
									bool flag32 = flag28;
									// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
									flag14 = (nint)(flag32 ? 1 : 0) >= (nint)0;
									transform4 = transform9;
									obj28 = obj27;
									num71 = num45;
									quaternion7 = (Quaternion)vector7;
									num90 = num44;
									euler = (Vector3)0;
									vector = vector12;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
									num28 = 0.0;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
									num72 = 0.0;
									vector3 = this.m__0024DAwejf;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
									num73 = 0.0;
									num6 = num102;
									num5 = num103;
									quaternion = quaternion8;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
									num14 = 0.0;
									transform = transform10;
									num2 = num104;
									flag = flag29;
									if (!flag14)
									{
										bool flag33 = flag28;
										// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
										bool flag34 = (nint)(flag33 ? 1 : 0) < (nint)0;
										obj9 = !flag34;
										double num106 = (flag28 ? 1 : 0);
										// not recovered: Unmanaged memory load: [v414 @ X9_v8 (System.Int32)+18]
										num10 = num106 - 0.0;
										flag8 = num10 < 0.0;
										flag9 = num10 == 0.0;
										if (obj9 == null)
										{
											array = this.m__0024VpEDHa;
											bool flag35 = this.m__0024VpEDHa == null;
											transform4 = transform9;
											obj28 = obj27;
											num71 = num45;
											quaternion7 = (Quaternion)vector7;
											num90 = num44;
											euler = (Vector3)0;
											vector = vector12;
											// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
											num28 = 0.0;
											// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
											num72 = 0.0;
											vector3 = this.m__0024DAwejf;
											// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
											num73 = 0.0;
											num6 = num102;
											num5 = num103;
											quaternion = quaternion8;
											// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
											num14 = 0.0;
											transform = transform10;
											num2 = num104;
											flag = flag29;
											if (flag35)
											{
												break;
											}
											flag = (byte)((flag28 ? 1u : 0u) + 1u) != 0;
											obj28 = (flag ? 1 : 0) - 1;
											bool flag36 = (nint)obj28 < array.Length;
											obj9 = !flag36;
											num10 = (double)obj28 - (double)array.Length;
											flag8 = num10 < 0.0;
											flag9 = num10 == 0.0;
											if (obj9 == null)
											{
												num2 = num104 + (flag28 ? 1 : 0);
												// not recovered: Unmanaged memory load: [v862 @ X9_v5 (System.Int32)+20]
												bool flag37 = (nint)0 == 0;
												transform4 = transform9;
												num71 = num45;
												quaternion7 = (Quaternion)vector7;
												num90 = num44;
												euler = (Vector3)0;
												vector = vector12;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
												num28 = 0.0;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
												num72 = 0.0;
												vector3 = this.m__0024DAwejf;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
												num73 = 0.0;
												num6 = num102;
												num5 = num103;
												quaternion = quaternion8;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
												num14 = 0.0;
												transform = transform10;
												if (flag37)
												{
													break;
												}
												object obj29 = (object)this.m__0024VpEDHa + (object)transform11;
												transform4 = (Transform)(transform11 + 16);
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+28]
												num6 = 0.0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+2C]
												vector = (Vector3)0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+20]
												quaternion = (Quaternion)0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+24]
												num5 = 0.0;
												// not recovered: Unmanaged memory load: [v862 @ X9_v5 (System.Int32)+20]
												nint num107 = 0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+20]
												((Transform)num107).localRotation = (Quaternion)0;
												num2 = (int)this.m__0024sdXECt;
												bool flag38 = this.m__0024sdXECt == null;
												object obj30 = !flag38;
												num71 = num45;
												quaternion7 = (Quaternion)vector7;
												num90 = num44;
												euler = (Vector3)0;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
												num28 = 0.0;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
												num72 = 0.0;
												vector3 = this.m__0024DAwejf;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+270]
												num73 = 0.0;
												// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+26C]
												num14 = 0.0;
												transform = null;
												transform9 = transform4;
												obj27 = obj28;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+2C]
												vector12 = (Vector3)0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+28]
												num102 = 0.0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+24]
												num103 = 0.0;
												// not recovered: Unmanaged memory load: [v2520 @ X9_v10+20]
												quaternion8 = (Quaternion)0;
												transform10 = null;
												flag28 = flag;
												num104 = (int)this.m__0024sdXECt;
												flag29 = flag;
												if (obj30 == null)
												{
													break;
												}
												continue;
											}
										}
										throw new IndexOutOfRangeException();
									}
									if ((object)leftHand == null)
									{
										break;
									}
									vector = (Vector3)handScale;
									vector2 = this.m__0024mwUnVK;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2AC]
									num6 = 0.0 * (double)handScale;
									double num108 = handScale;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2A8]
									num5 = num108 * 0.0;
									Vector3 vector13 = handScale * this.m__0024mwUnVK;
									leftHand.localScale = vector13;
									bool flag39 = (object)rightHand == null;
									quaternion = (Quaternion)vector13;
									transform = null;
									if (flag39)
									{
										break;
									}
									vector = (Vector3)handScale;
									vector2 = this.m__0024ebgUFM;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2B8]
									num6 = 0.0 * (double)handScale;
									double num109 = handScale;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2B4]
									num5 = num109 * 0.0;
									Vector3 vector14 = handScale * this.m__0024ebgUFM;
									rightHand.localScale = vector14;
									transform2 = (Transform)followControllerRotation;
									bool flag40;
									Transform transform12;
									Transform transform13;
									Vector3 vector15;
									double num110;
									object obj32;
									double num111;
									object obj34;
									double num113;
									double num114;
									double num115;
									double num116;
									double num117;
									double num118;
									Vector3 vector16;
									Vector3 vector17;
									double num119;
									Vector3 vector18;
									double num120;
									object obj35;
									double num121;
									double num122;
									Vector3 vector19;
									if (followControllerRotation)
									{
										flag40 = leftController;
										if (followControllerRotation)
										{
											bool flag41 = rightController;
											bool flag42 = !flag40;
											transform12 = (Transform)flag41;
											transform13 = null;
											transform4 = (Transform)flag41;
											transform = null;
											if (!flag42)
											{
												goto IL_1b92;
											}
										}
										else
										{
											bool flag43 = !flag40;
											object obj31 = !flag43;
											transform12 = null;
											transform13 = null;
											transform4 = null;
											transform = null;
											if (obj31 != null)
											{
												goto IL_1b92;
											}
										}
										bool flag44 = (object)leftHand == null;
										quaternion = (Quaternion)vector14;
										flag = flag40;
										if (flag44)
										{
											break;
										}
										Quaternion rotation = leftHand.rotation;
										bool flag45 = (object)transform4 == null;
										vector15 = vector;
										num110 = num6;
										obj32 = obj33;
										num111 = num112;
										obj34 = 0;
										transform12 = transform4;
										num113 = num5;
										num114 = num56;
										num115 = num62;
										num116 = num60;
										num117 = num64;
										num118 = num61;
										vector16 = vector14;
										vector17 = vector;
										num119 = num6;
										transform13 = null;
										vector18 = vector;
										num120 = num6;
										obj35 = 0;
										num121 = num5;
										num122 = num68;
										vector19 = vector14;
										quaternion = (Quaternion)vector14;
										transform = null;
										flag = flag40;
										if (!flag45)
										{
											goto IL_2046;
										}
									}
									else
									{
										bool flag46 = (object)leftHand == null;
										quaternion = (Quaternion)vector14;
										transform = null;
										if (flag46)
										{
											break;
										}
										Quaternion rotation2 = leftHand.rotation;
										vector18 = (Vector3)handScale;
										num120 = num6;
										obj35 = 0;
										num121 = num5;
										num122 = num68;
										vector19 = vector14;
										quaternion = (Quaternion)vector14;
										transform = null;
									}
									goto IL_21cc;
									IL_2046:
									Quaternion quaternion9 = _0024vZgKrH();
									// not recovered: Unmanaged memory load: [v503 @ X22_v3 (UnityEngine.Transform)+20]
									vector2 = (Vector3)0;
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									double num123 = num119;
									// not recovered: Unmanaged memory load: [v503 @ X22_v3 (UnityEngine.Transform)+20]
									num67 = num123 * 0.0;
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
									double num124 = num119 * (double)vector17;
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									num60 = num116 + num124;
									// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
									double num125 = num60 + (double)vector14;
									double num126 = num119;
									// not recovered: Unmanaged memory load: [v503 @ X22_v3 (UnityEngine.Transform)+20]
									double num127 = num126 * 0.0;
									num6 = num125 - num127;
									double num128 = num6;
									object obj36 = 0;
									vector18 = vector15;
									num120 = num110;
									obj33 = obj32;
									num112 = num111;
									obj35 = obj34;
									transform4 = transform12;
									num121 = num113;
									num56 = num114;
									num62 = num115;
									num64 = num117;
									num61 = num118;
									num122 = num119;
									vector19 = vector16;
									Vector3 vector20 = vector21;
									double num129 = num130;
									Quaternion quaternion10 = quaternion3;
									flag = flag40;
									goto IL_3784;
									IL_1b92:
									Quaternion quaternion11 = _0024nicOyw();
									object obj37 = vector * this.m__0024ByOpyf;
									Vector3 vector22 = vector14;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+290]
									object obj38 = vector22 * 0;
									Vector3 vector23 = vector;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+288]
									object obj39 = vector23 * 0;
									double num131 = num5;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+290]
									double num132 = num131 * 0.0;
									Vector3 vector24 = vector;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+28C]
									object obj40 = vector24 * 0;
									double num133 = num6;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+290]
									double num134 = num133 * 0.0;
									Vector3 vector25 = vector;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+290]
									object obj41 = vector25 * 0;
									object obj42 = vector14 * this.m__0024ByOpyf;
									object obj43 = obj37 + obj38;
									double num135 = num5;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+28C]
									num115 = num135 * 0.0;
									num117 = (double)obj39 + num132;
									num114 = num6 * (double)this.m__0024ByOpyf;
									num111 = (double)obj40 + num134;
									Vector3 vector26 = vector14;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+288]
									obj32 = vector26 * 0;
									Vector3 vector27 = vector14;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+28C]
									object obj44 = vector27 * 0;
									object obj45 = obj41 - obj42;
									double num136 = num5;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+288]
									num67 = num136 * 0.0;
									num5 *= (double)this.m__0024ByOpyf;
									double num137 = num6;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+288]
									double num138 = num137 * 0.0;
									double num139 = num6;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+28C]
									num119 = num139 * 0.0;
									num122 = num115 + (double)obj43;
									num116 = num114 + num117;
									num118 = (double)obj32 + num111;
									vector17 = (Vector3)(obj45 - num67);
									vector16 = (Vector3)(num122 - num138);
									vector2 = (Vector3)(num116 - obj44);
									double num140 = num118 - num5;
									quaternion = (Quaternion)(vector17 - num119);
									bool flag47 = (object)transform12 == null;
									object obj46 = !flag47;
									vector15 = (Vector3)quaternion;
									num110 = num140;
									obj34 = 1;
									num113 = (double)vector2;
									vector14 = (Vector3)quaternion;
									if (obj46 != null)
									{
										goto IL_2046;
									}
									vector18 = (Vector3)quaternion;
									num120 = num140;
									obj33 = obj32;
									num112 = num111;
									obj35 = 1;
									transform4 = transform12;
									num121 = (double)vector2;
									num56 = num114;
									num62 = num115;
									num60 = num116;
									num64 = num117;
									num61 = num118;
									vector19 = vector16;
									vector = vector17;
									num6 = num119;
									transform = transform13;
									flag = flag40;
									goto IL_21cc;
									IL_21cc:
									bool flag48 = (object)rightHand == null;
									num68 = (float)num122;
									if (flag48)
									{
										break;
									}
									Quaternion rotation3 = rightHand.rotation;
									num128 = num6;
									obj36 = 1;
									vector20 = vector;
									num129 = num5;
									quaternion10 = quaternion;
									transform13 = null;
									goto IL_3784;
									IL_3784:
									bool flag49 = (object)leftHandTarget == null;
									num68 = (float)num122;
									vector = vector20;
									num5 = num129;
									quaternion = quaternion10;
									transform = transform13;
									if (flag49)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+FC]
									num14 = 0.0;
									transform4 = leftLower;
									flag = (byte)(int)leftHand != 0;
									transform3 = leftUpper;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+100]
									num73 = 0.0;
									Vector3 vector28 = 0 - elbowHint;
									Vector3 position3 = leftHandTarget.position;
									Vector3 vector29 = _0024vfQrKx(leftController);
									object obj47 = elbowHint + elbowHint;
									double num141 = num129 + num129;
									double num142 = num6 + num6;
									Vector3 vector30 = ((GorillaBodyRig)vector29)._0024vUePtc(leftHand, _0024BAeZdI, (Quaternion)vector19);
									double num143 = num141;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2C0]
									num28 = num143 - 0.0;
									double num144 = num142;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2C4]
									double num145 = num144 - 0.0;
									vector3 = obj47 - _0024BAeZdI;
									Vector3 vector31 = quaternion7 * vector28;
									_0024ebgUFM(leftUpper, leftLower, leftHand, vector3, (Vector3)quaternion7);
									bool flag50 = (object)rightHandTarget == null;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+100]
									num68 = 0f;
									Transform transform14 = leftLower;
									num67 = num90;
									vector2 = (Vector3)num71;
									vector = (Vector3)quaternion7;
									num72 = (double)vector28;
									num6 = num145;
									num5 = num28;
									quaternion = (Quaternion)vector3;
									transform = leftUpper;
									if (flag50)
									{
										break;
									}
									flag = (byte)(int)rightHand != 0;
									transform3 = rightUpper;
									Vector3 position4 = rightHandTarget.position;
									Vector3 vector32 = _0024vfQrKx(rightController);
									object obj48 = vector3 + vector3;
									double num146 = num28 + num28;
									double num147 = num145 + num145;
									Vector3 vector33 = ((GorillaBodyRig)vector32)._0024vUePtc(rightHand, _0024QDuKnb, quaternion10);
									double num148 = num147;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2D0]
									num73 = num148 - 0.0;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+100]
									num68 = 0f;
									Vector3 vector34 = obj48 - _0024QDuKnb;
									double num149 = num146;
									// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+2CC]
									num72 = num149 - 0.0;
									Vector3 vector35 = quaternion7 * elbowHint;
									_0024ebgUFM(rightUpper, rightLower, rightHand, vector34, (Vector3)quaternion7);
									bool flag51 = obj35 == null;
									vector = (Vector3)quaternion7;
									num6 = num73;
									num5 = num72;
									quaternion = (Quaternion)vector34;
									transform = rightUpper;
									if (!flag51)
									{
										bool flag52 = (object)leftHand == null;
										transform4 = rightLower;
										transform14 = rightLower;
										num67 = num90;
										vector2 = (Vector3)num71;
										vector = (Vector3)quaternion7;
										num28 = num129;
										vector3 = (Vector3)quaternion10;
										num6 = num73;
										num5 = num72;
										quaternion = (Quaternion)vector34;
										num14 = (double)vector34;
										transform = rightUpper;
										if (flag52)
										{
											break;
										}
										leftHand.rotation = (Quaternion)vector19;
										vector = vector18;
										num6 = num120;
										num5 = num121;
										quaternion = (Quaternion)vector19;
										transform = null;
									}
									object obj49 = obj36 & 1;
									bool flag53 = obj49 == null;
									object obj50 = !flag53;
									if (obj50 == null)
									{
										bool flag54 = (object)rightHand == null;
										transform4 = rightLower;
										transform14 = rightLower;
										num67 = num90;
										vector2 = (Vector3)num71;
										num28 = num129;
										vector3 = (Vector3)quaternion10;
										num14 = (double)vector34;
										if (flag54)
										{
											break;
										}
										rightHand.rotation = quaternion10;
										vector = vector20;
										num6 = num128;
										num5 = num129;
										transform = null;
									}
									float deltaTime4 = Time.deltaTime;
									float num150 = curlSpeed * deltaTime4;
									object obj51 = 0f - num150;
									// not recovered: Method not found @3AE3DA0
									double num151 = 1.0 - (double)obj51;
									float num152;
									if (~(readControllers ? 1u : 0u) == 0)
									{
										gorillaBodyRig._0024rUeMsV(XRNode.LeftHand, ref *(float*)(this + 768), ref *(float*)(this + 772), ref *(float*)(this + 788), (float)num151);
										gorillaBodyRig._0024rUeMsV(XRNode.RightHand, ref *(float*)(this + 776), ref *(float*)(this + 780), ref *(float*)(this + 792), (float)num151);
										num152 = (float)num151;
										transform = (Transform)5;
									}
									else
									{
										float num162;
										float num163;
										double num164;
										object obj52;
										if (num151 < 0.0)
										{
											float num153 = leftGripInput - _0024IhoVJJ;
											float num154 = rightGripInput - _0024sZxrVT;
											obj52 = this + 792;
											float num155 = leftIndexInput - _0024pCheiJ;
											float num156 = num153 * 0f;
											float num157 = num154 * 0f;
											float num158 = num155 * 0f;
											float num159 = _0024IhoVJJ + num156;
											float num160 = _0024sZxrVT + num157;
											float num161 = _0024pCheiJ + num158;
											_0024IhoVJJ = num159;
											num162 = _0024GinKPI;
											_0024sZxrVT = num160;
											num163 = rightIndexInput;
											_0024pCheiJ = num161;
											num164 = 0.0;
										}
										else
										{
											float num165 = leftGripInput - _0024IhoVJJ;
											float num166 = rightGripInput - _0024sZxrVT;
											obj52 = this + 792;
											double num167 = num151 - 1.0;
											bool flag55 = num167 < 0.0;
											bool flag56 = num167 == 0.0;
											object obj53 = num151 ^ 1.0;
											object obj54 = num151 ^ num167;
											object obj55 = obj53 & obj54;
											bool flag57 = (nint)obj55 < 0;
											float num168 = leftIndexInput - _0024pCheiJ;
											bool flag58 = flag55 == flag57;
											object obj56 = !flag56;
											object obj57 = flag58 & obj56;
											object obj58 = ~obj57;
											double num169 = ((obj58 != null) ? num151 : 1.0);
											double num170 = num169 * (double)num165;
											double num171 = num169 * (double)num166;
											double num172 = num169 * (double)num168;
											double num173 = (double)_0024IhoVJJ + num170;
											double num174 = (double)_0024sZxrVT + num171;
											double num175 = (double)_0024pCheiJ + num172;
											_0024IhoVJJ = (float)num173;
											num162 = _0024GinKPI;
											_0024sZxrVT = (float)num174;
											num163 = rightIndexInput;
											_0024pCheiJ = (float)num175;
											bool flag59 = num151 > 1.0;
											num164 = 1.0;
											if (!flag59)
											{
												num164 = num151;
											}
										}
										float num176 = num163 - num162;
										double num177 = (double)num176 * num164;
										num152 = num162 + (float)num177;
										obj52 = num152;
									}
									Quaternion quaternion12 = _0024nicOyw();
									Quaternion quaternion13 = _0024vZgKrH();
									_0024sdXECt(leftFingers, leftFingerOpen, leftFingerFist, _0024aBGFKP, _0024IhoVJJ, _0024pCheiJ, (Quaternion)num152);
									_0024sdXECt(rightFingers, rightFingerOpen, rightFingerFist, _0024xpKlfq, _0024sZxrVT, _0024GinKPI, (Quaternion)num152);
									if (~(curlAroundBindAxis ? 1u : 0u) == 0)
									{
										float num178 = _0024IhoVJJ;
										// not recovered: Unmanaged memory load: [A1D960]
										float num179 = num178 * 0f;
										float num180 = _0024bLpSOb - num179;
										bool flag60 = num180 < 0f;
										bool flag61 = num180 == 0f;
										object obj59 = _0024bLpSOb ^ num179;
										object obj60 = _0024bLpSOb ^ num180;
										object obj61 = obj59 & obj60;
										bool flag62 = (nint)obj61 < 0;
										bool flag63 = flag60 == flag62;
										object obj62 = !flag61;
										object obj63 = flag63 & obj62;
										object obj64 = ~obj63;
										if (obj64 == null)
										{
											num179 = _0024bLpSOb;
										}
										float _ = thumbCurlAngle * num179;
										_0024fbWyew(_0024yrYXJT, _);
										float num181 = _0024sZxrVT;
										// not recovered: Unmanaged memory load: [A1D960]
										float num182 = num181 * 0f;
										float num183 = _0024bqWrbD - num182;
										bool flag64 = num183 < 0f;
										bool flag65 = num183 == 0f;
										object obj65 = _0024bqWrbD ^ num182;
										object obj66 = _0024bqWrbD ^ num183;
										object obj67 = obj65 & obj66;
										bool flag66 = (nint)obj67 < 0;
										bool flag67 = flag64 == flag66;
										object obj68 = !flag65;
										object obj69 = flag67 & obj68;
										object obj70 = ~obj69;
										if (obj70 == null)
										{
											num182 = _0024bqWrbD;
										}
										float _2 = thumbCurlAngle * num182;
										_0024fbWyew(_0024ZSgHMv, _2);
									}
									_0024JnBfaf();
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_19ce;
		IL_2d9b:
		bool flag68 = num5 < 0.0;
		obj9 = !flag68;
		flag8 = num5 < 0.0;
		flag9 = num5 == 0.0;
		num10 = num5;
		double num184 = 0.0;
		if (!flag8)
		{
			bool flag69 = num5 < 1.0;
			obj9 = !flag69;
			num10 = num5 - 1.0;
			flag8 = num10 < 0.0;
			flag9 = num10 == 0.0;
			flag14 = !(num5 > 1.0);
			num184 = num5;
			if (!flag14)
			{
				num184 = 1.0;
			}
		}
		double num185 = num6 * num184;
		num14 = (double)this.m__0024FsETfm + num185;
		num72 = this.m__0024FsETfm;
		goto IL_3a40;
		IL_2e28:
		object obj71;
		num5 = (double)obj71 * (double)headPitchFollow;
		num6 = 0f - maxBodyPitch;
		if (!(num5 < num6))
		{
			bool flag70 = !(num5 > (double)maxBodyPitch);
			num6 = num5;
			if (!flag70)
			{
				num6 = maxBodyPitch;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		transform4 = (Transform)0;
		double num193;
		double num199;
		double num192;
		if (~(leanOnFloor ? 1u : 0u) == 0)
		{
			quaternion = (Quaternion)this.m__0024zgWaJj;
			// not recovered: Unmanaged memory load: [A1DBBC]
			num5 = 0.0;
			float num186 = this.m__0024zgWaJj;
			// not recovered: Unmanaged memory load: [A1DBBC]
			bool flag71 = num186 < 0f;
			obj9 = !flag71;
			double num187 = this.m__0024zgWaJj;
			// not recovered: Unmanaged memory load: [A1DBBC]
			num10 = num187 - 0.0;
			flag8 = num10 < 0.0;
			flag9 = num10 == 0.0;
			float num188 = this.m__0024zgWaJj;
			// not recovered: Unmanaged memory load: [A1DBBC]
			if (num188 > 0f)
			{
				bool flag72 = (object)head == null;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num71 = 0.0;
				euler = (Vector3)0;
				vector5 = (Vector3)0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num28 = 0.0;
				vector3 = (Vector3)1.0;
				num73 = bodyTurnSpeed;
				transform = null;
				transform2 = (Transform)10604544;
				if (flag72)
				{
					goto IL_19ce;
				}
				Vector3 position5 = head.position;
				nint num189 = (nint)transform4;
				// not recovered: Unmanaged memory load: [3CD48D8]
				object obj72 = 0;
				// not recovered: Unmanaged memory load: [v1458 @ X8_v57 (Il2CppClass<UnityEngine.Transform>)+98]
				object obj73 = 0;
				num32 = this.m__0024zgWaJj;
				flag = (byte)(int)floorLayers != 0;
				object obj74 = obj72;
				// not recovered: Unmanaged memory load: [v1461 @ X0_v123+DC]
				num2 = 0;
				float num68 = this.m__0024zgWaJj + 0.5f;
				float num190 = this.m__0024zgWaJj;
				// not recovered: Unmanaged memory load: [v1433 @ X8_v58+24]
				Transform transform15;
				Transform transform14;
				double num67;
				if (Physics.Raycast((Vector3)num190, (Vector3)0, out var _, num68, (int)floorLayers, QueryTriggerInteraction.Ignore))
				{
					num5 = floorClearance;
					object obj75 = default;
					double num191 = (double)obj75 - (double)floorClearance;
					num72 = ((!(num191 < 0.0)) ? num191 : 0.0);
					bool flag73 = !(num72 < (double)this.m__0024zgWaJj);
					transform15 = null;
					transform14 = (Transform)1;
					// not recovered: Unmanaged memory load: [v1433 @ X8_v58+2C]
					num67 = 0.0;
					num40 = num6;
					// not recovered: Unmanaged memory load: [v1433 @ X8_v58+28]
					vector2 = (Vector3)0;
					// not recovered: Unmanaged memory load: [v1433 @ X8_v58+24]
					vector = (Vector3)0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					num28 = 0.0;
					num192 = num6;
					num193 = 0.0;
					transform = (Transform)flag;
					if (!flag73)
					{
						double num194 = num72 / (double)this.m__0024zgWaJj;
						// not recovered: Method not found @3AE3DB0
						vector2 = (Vector3)this.m__0024VRwOLw;
						bool flag74 = this.m__0024VRwOLw < 0f;
						double num195 = 0.0;
						if (!flag74)
						{
							bool flag75 = !((double)this.m__0024VRwOLw > 1.0);
							num195 = this.m__0024VRwOLw;
							if (!flag75)
							{
								num195 = 1.0;
							}
						}
						float num196 = maxFloorLean - maxBodyPitch;
						num192 = (double)num196 * num195;
						// not recovered: Unmanaged memory load: [A1DB54]
						vector = (Vector3)0;
						double num197 = num194;
						// not recovered: Unmanaged memory load: [A1DB54]
						double num198 = num197 * 0.0;
						num5 = (double)maxBodyPitch + num192;
						num193 = ((!(num198 < num5)) ? num5 : num198);
						transform15 = null;
						transform14 = (Transform)1;
						// not recovered: Unmanaged memory load: [v1433 @ X8_v58+2C]
						num67 = 0.0;
						num40 = num6;
						// not recovered: Unmanaged memory load: [A1DFD0]
						num28 = 0.0;
						transform = (Transform)flag;
					}
					goto IL_3ad2;
				}
				transform15 = null;
				transform14 = (Transform)1;
				// not recovered: Unmanaged memory load: [v1433 @ X8_v58+2C]
				num67 = 0.0;
				num40 = num6;
				// not recovered: Unmanaged memory load: [v1433 @ X8_v58+28]
				vector2 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v1433 @ X8_v58+24]
				vector = (Vector3)0;
				transform = (Transform)floorLayers;
				num199 = 2139095039.0;
				goto IL_3a12;
			}
		}
		transform = null;
		num199 = 2139095039.0;
		goto IL_3a12;
		IL_3a12:
		// not recovered: Unmanaged memory load: [A1DFD0]
		num28 = 0.0;
		num72 = num199;
		num192 = num6;
		num193 = 0.0;
		goto IL_3ad2;
		IL_3a40:
		this.m__0024FsETfm = (float)num14;
		double num200 = num14;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion14 = (Quaternion)(num200 * 0);
		Quaternion quaternion15 = Quaternion.Internal_FromEulerRad(in euler);
		bool flag76 = (object)head == null;
		euler = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		num28 = 0.0;
		vector3 = (Vector3)1.0;
		num73 = bodyTurnSpeed;
		quaternion = quaternion14;
		transform = null;
		transform2 = (Transform)10604544;
		if (flag76)
		{
			goto IL_19ce;
		}
		Vector3 eulerAngles2 = head.eulerAngles;
		object obj76 = quaternion14 / 1135869952;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		object obj77 = obj76 * 1135869952;
		object obj78 = quaternion14 - obj77;
		bool flag77 = (nint)obj78 < 0;
		obj71 = 0;
		if (!flag77)
		{
			object obj79 = obj78 - 1135869952;
			bool flag78 = obj79 == null;
			obj14 = !flag78;
			bool flag79 = (nint)obj78 > 1135869952;
			object obj80 = 1135869952;
			if (!flag79)
			{
				bool flag80 = (nint)obj78 <= 1127481344;
				obj80 = obj78;
				obj71 = obj78;
				if (flag80)
				{
					goto IL_2e28;
				}
			}
			obj71 = obj80 + 3283353600L;
		}
		goto IL_2e28;
		IL_3ad2:
		float deltaTime5 = Time.deltaTime;
		float num201 = leanSpeed * deltaTime5;
		object obj81 = 0f - num201;
		// not recovered: Method not found @3AE3DA0
		num73 = 1.0 - (double)obj81;
		bool flag81 = num73 < 0.0;
		double num202 = 0.0;
		if (!flag81)
		{
			bool flag82 = !(num73 > 1.0);
			num202 = num73;
			if (!flag82)
			{
				num202 = 1.0;
			}
		}
		double num203 = num193 - (double)this.m__0024mZczfg;
		bool flag83 = this.m__0024VRwOLw < 0f;
		double num204 = num203 * num202;
		vector2 = (Vector3)((double)this.m__0024mZczfg + num204);
		double num205 = (double)this.m__0024VRwOLw * 5.0;
		this.m__0024mZczfg = (float)vector2;
		double num206 = 0.0;
		if (!flag83)
		{
			bool flag84 = !((double)this.m__0024VRwOLw > 1.0);
			num206 = this.m__0024VRwOLw;
			if (!flag84)
			{
				num206 = 1.0;
			}
		}
		double num207 = num206 * -8.0;
		double num208 = num207 + 12.0;
		float num209;
		float deltaTime6;
		double num210;
		double num211;
		double num212;
		if (num6 > num205)
		{
			num209 = this.m__0024yAOwPW;
			deltaTime6 = Time.deltaTime;
			num210 = 1.0;
			object obj82 = 0;
		}
		else
		{
			object obj83 = 0.0 - num205;
			num209 = this.m__0024yAOwPW;
			bool flag85 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj83);
			vector = (Vector3)5.0;
			num211 = this.m__0024yAOwPW;
			num212 = 12.0;
			if (flag85)
			{
				goto IL_313d;
			}
			deltaTime6 = Time.deltaTime;
			num210 = -1.0;
			object obj82 = 0;
		}
		num212 = num210 - (double)num209;
		double num213 = num208 * (double)deltaTime6;
		double num214 = num208 * (double)deltaTime6;
		double num215 = 0.0 - num214;
		bool flag86 = num212 < 0.0;
		object obj84 = num212 ^ num212;
		object obj85 = num212 & obj84;
		bool flag87 = (nint)obj85 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag88 = flag86 == flag87;
		object obj86 = !flag88;
		object obj87 = ~obj86;
		if (obj87 != null)
		{
			num215 = num213;
		}
		bool flag89 = num212 < num213;
		object obj88 = !flag89;
		double num216 = num212 - num213;
		bool flag90 = num216 == 0.0;
		double num217 = (double)num209 + num215;
		object obj89 = !flag90;
		object obj90 = obj88 & obj89;
		num211 = (((int)(~obj90) != 0) ? num210 : num217);
		this.m__0024yAOwPW = (float)num211;
		vector = (Vector3)num213;
		goto IL_313d;
		IL_313d:
		// not recovered: Unmanaged memory load: [A1DBB4]
		num14 = 0.0;
		float num218 = this.m__0024mZczfg;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if (num218 > 0f)
		{
			double num219 = (double)this.m__0024mZczfg * num211;
			if (num211 < 0.0)
			{
				num30 = ((!(num6 < num219)) ? num219 : num6);
			}
			else
			{
				double num220 = num6 - num219;
				bool flag91 = num220 < 0.0;
				bool flag92 = num220 == 0.0;
				object obj91 = num6 ^ num219;
				object obj92 = num6 ^ num220;
				object obj93 = obj91 & obj92;
				bool flag93 = (nint)obj93 < 0;
				bool flag94 = flag91 == flag93;
				obj14 = !flag92;
				object obj94 = flag94 & obj14;
				num30 = (((int)(~obj94) != 0) ? num219 : num6);
			}
		}
		else
		{
			num30 = num6;
		}
		double num223;
		float num224;
		double num225;
		if (num72 < 2139095039.0)
		{
			double num221 = num30 * num28;
			// not recovered: Method not found @3AE3DC0
			double num222 = num221 * (double)this.m__0024zgWaJj;
			num223 = num222 - num72;
			num224 = this.m__0024ZcjcUc;
			flag14 = !(num223 < 0.0);
			num211 = this.m__0024zgWaJj;
			if (!flag14)
			{
				vector3 = (Vector3)this.m__0024zgWaJj;
				num225 = 0.0;
				goto IL_3285;
			}
		}
		else
		{
			num224 = this.m__0024ZcjcUc;
			num223 = 0.0;
		}
		double num226 = num223 - (double)maxFloorLift;
		bool flag95 = num226 == 0.0;
		obj14 = !flag95;
		flag14 = num223 > (double)maxFloorLift;
		vector3 = (Vector3)num211;
		num225 = maxFloorLift;
		if (!flag14)
		{
			vector3 = (Vector3)num211;
			num225 = num223;
		}
		goto IL_3285;
		IL_3285:
		bool flag96 = num73 < 0.0;
		obj9 = !flag96;
		flag8 = num73 < 0.0;
		flag9 = num73 == 0.0;
		num10 = num73;
		num6 = 0.0;
		if (!flag8)
		{
			bool flag97 = num73 < 1.0;
			obj9 = !flag97;
			num10 = num73 - 1.0;
			flag8 = num10 < 0.0;
			flag9 = num10 == 0.0;
			flag14 = !(num73 > 1.0);
			num6 = num73;
			if (!flag14)
			{
				num6 = 1.0;
			}
		}
		double num227 = num225 - (double)num224;
		num5 = num227 * num6;
		quaternion = (Quaternion)((double)num224 + num5);
		this.m__0024ZcjcUc = (float)quaternion;
		bool flag98 = (object)head == null;
		// not recovered: Unmanaged memory load: [A1DFD0]
		num71 = 0.0;
		euler = (Vector3)0;
		vector5 = (Vector3)num202;
		transform2 = (Transform)2139095039;
		if (flag98)
		{
			goto IL_19ce;
		}
		Vector3 eulerAngles3 = head.eulerAngles;
		double num228 = num6 / 1135869952.0;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		double num229 = num228 * 1135869952.0;
		double num230 = num6 - num229;
		bool flag99 = num230 < 0.0;
		num25 = 0.0;
		if (!flag99)
		{
			double num231 = num230 - 1135869952.0;
			bool flag100 = num231 == 0.0;
			obj14 = !flag100;
			bool flag101 = num230 > 1135869952.0;
			double num232 = 1135869952.0;
			if (!flag101)
			{
				bool flag102 = !(num230 > 1127481344.0);
				num232 = num230;
				num25 = num230;
				if (flag102)
				{
					goto IL_3362;
				}
			}
			num25 = num232 + 3283353600.0;
		}
		goto IL_3362;
		IL_19ce:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x1936898", Offset = "0x1932898", Length = "0x1EC")]
	private Quaternion _0024nicOyw()
	{
		Transform transform;
		if ((bool)leftController)
		{
			transform = leftController;
			if ((object)leftController != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			transform = leftHand;
			bool flag = (object)leftHand == null;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_005a;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
		IL_005a:
		Quaternion rotation = transform.rotation;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		return Quaternion.Internal_FromEulerRad(in euler);
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1936A84", Offset = "0x1932A84", Length = "0x1F0")]
	private Quaternion _0024vZgKrH()
	{
		Transform transform;
		if ((bool)rightController)
		{
			transform = rightController;
			if ((object)rightController != null)
			{
				goto IL_005a;
			}
		}
		else
		{
			transform = rightHand;
			bool flag = (object)rightHand == null;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_005a;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
		IL_005a:
		Quaternion rotation = transform.rotation;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		return Quaternion.Internal_FromEulerRad(in euler);
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x1937338", Offset = "0x1933338", Length = "0x21C")]
	private void _0024rUeMsV(XRNode _1, ref float _2, ref float _3, ref float _4, float _5)
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(_1);
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		double num = 0.0;
		float num2 = 0f;
		float value = 0f;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v149 @ X0_v8+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v151 @ X8_v5+80]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out var value2);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v182 @ X8_v6+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v186 @ X8_v7+78]
			bool flag3 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out value);
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v223 @ X8_v8+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v227 @ X8_v9+8]
			bool flag4 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value3);
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v237 @ X8_v10+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v241 @ X8_v11+18]
			bool flag5 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value4);
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v244 @ X8_v12+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v248 @ X8_v13+10]
			bool flag6 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value5);
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v251 @ X8_v14+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v253 @ X8_v15+20]
			bool flag7 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value6);
			object obj14 = value4 | value3;
			object obj15 = value5 | value6;
			object obj16 = obj14 | obj15;
			if (obj16 == null)
			{
				num = 0.0;
				num2 = value2;
			}
			else
			{
				num = 1.0;
				num2 = value2;
			}
		}
		float value9;
		double num7;
		if (_5 < 0f)
		{
			float num3 = num2 - _2.m_value;
			float num4 = num3 * 0f;
			float value7 = _2.m_value + num4;
			_2.m_value = value7;
			float num5 = 0f - _4.m_value;
			float num6 = num5 * 0f;
			float value8 = _4.m_value + num6;
			_4.m_value = value8;
			value9 = _3.m_value;
			num7 = 0.0;
		}
		else
		{
			float num8 = num2 - _2.m_value;
			float num9 = _5 - 1f;
			bool flag8 = num9 < 0f;
			bool flag9 = num9 == 0f;
			object obj17 = (double)_5 ^ 1.0;
			object obj18 = _5 ^ num9;
			object obj19 = obj17 & obj18;
			bool flag10 = (nint)obj19 < 0;
			bool flag11 = flag8 == flag10;
			object obj20 = !flag9;
			object obj21 = flag11 & obj20;
			object obj22 = ~obj21;
			float num10 = ((obj22 != null) ? _5 : 1f);
			float num11 = num10 * num8;
			float value10 = _2.m_value + num11;
			_2.m_value = value10;
			float num12 = 0f - _4.m_value;
			float num13 = num12 * num10;
			float value11 = _4.m_value + num13;
			_4.m_value = value11;
			value9 = _3.m_value;
			bool flag12 = (double)_5 > 1.0;
			num7 = 1.0;
			if (!flag12)
			{
				num7 = _5;
			}
		}
		double num14 = num - (double)value9;
		double num15 = num14 * num7;
		double num16 = (double)value9 + num15;
		_3.m_value = (float)num16;
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x1937A74", Offset = "0x1933A74", Length = "0x8D4")]
	private void _0024JnBfaf()
	{
		UnityEngine.Object obj = _0024HzKbYQ;
		double num;
		int num2;
		UnityEngine.Object obj3;
		if (~(micMuted ? 1u : 0u) == 0)
		{
			bool flag = _0024HzKbYQ != null;
			bool flag2 = !flag;
			object obj2 = !flag2;
			num = 0.0;
			num2 = 0;
			obj3 = null;
			if (obj2 != null)
			{
				goto IL_106c;
			}
			obj = _0024HzKbYQ;
		}
		bool flag3 = obj != null;
		bool flag4 = !flag3;
		num2 = 0;
		obj3 = null;
		if (!flag4)
		{
			int position = Microphone.GetPosition(_0024FPyBUP);
			float[] array = _0024LIuvoZ;
			int num3 = position - array.Length;
			if (position < array.Length)
			{
				int samples = _0024HzKbYQ.samples;
				num3 = samples + num3;
				bool flag5 = num3 < 0;
				num2 = 0;
				obj3 = null;
				if (flag5)
				{
					goto IL_107b;
				}
			}
			bool data = _0024HzKbYQ.GetData(_0024LIuvoZ, num3);
			float[] array2 = _0024LIuvoZ;
			if (array2.Length >= 1)
			{
				object obj4 = ~array2.Length;
				object obj5 = array2.Length & obj4;
				object obj6 = array2.Length & 0xFFFFFFFFL;
				do
				{
					if (obj6 != null)
					{
						obj6--;
						continue;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				while ((nint)obj5 != 1);
			}
			bool flag6 = micFloorDb == micLoudDb;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			double num4 = 0.0;
			if (!flag6)
			{
				// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
				// not recovered: Method not found @3AE3DD0
				// not recovered: Unmanaged memory load: [A1DE9C]
				double num5 = 0.0 * 20.0;
				float num6 = micLoudDb - micFloorDb;
				double num7 = num5 - (double)micFloorDb;
				double num8 = num7 / (double)num6;
				bool flag7 = num8 < 0.0;
				num4 = 0.0;
				if (!flag7)
				{
					bool flag8 = !(num8 > 1.0);
					num4 = num8;
					if (!flag8)
					{
						num4 = 1.0;
					}
				}
			}
			object obj7 = default;
			float num9 = (float)obj7 * micSensitivity;
			bool flag9 = num9 < 0f;
			num = 0.0;
			if (!flag9)
			{
				bool flag10 = !((double)num9 > 1.0);
				num = num9;
				if (!flag10)
				{
					num = 1.0;
				}
			}
			double num10 = num4 - num;
			bool flag11 = num10 < 0.0;
			bool flag12 = num10 == 0.0;
			object obj8 = num4 ^ num;
			object obj9 = num4 ^ num10;
			object obj10 = obj8 & obj9;
			bool flag13 = (nint)obj10 < 0;
			bool flag14 = flag11 == flag13;
			object obj11 = !flag12;
			object obj12 = flag14 & obj11;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				object obj14 = 0;
				num = num4;
				num2 = num3;
				obj3 = (UnityEngine.Object)(object)_0024LIuvoZ;
			}
			else
			{
				object obj14 = 0;
				num2 = num3;
				obj3 = (UnityEngine.Object)(object)_0024LIuvoZ;
			}
			goto IL_106c;
		}
		goto IL_107b;
		IL_106c:
		voiceLevel = (float)num;
		goto IL_107b;
		IL_107b:
		float deltaTime = Time.deltaTime;
		float num11 = jawSpeed * deltaTime;
		object obj15 = 0f - num11;
		// not recovered: Method not found @3AE3DA0
		double num12 = 1.0 - (double)obj15;
		bool flag15 = num12 < 0.0;
		double num13 = 0.0;
		if (!flag15)
		{
			bool flag16 = !(num12 > 1.0);
			num13 = num12;
			if (!flag16)
			{
				num13 = 1.0;
			}
		}
		float num14 = voiceLevel - _0024qIKhyp;
		_0024oWzuQa obj16 = _0024CLWpzp;
		double num15 = (double)num14 * num13;
		double num16 = (double)_0024qIKhyp + num15;
		_0024qIKhyp = (float)num16;
		Vector3 axis = default;
		if (_0024CLWpzp != null)
		{
			float num17 = (float)num16 * jawOpenAngle;
			Quaternion quaternion = Quaternion.Internal_AngleAxis(num17, in axis);
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+24]
			nint num18 = 0;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+30]
			object obj17 = num18 * 0;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+20]
			object obj19 = default;
			object obj18 = 0 * obj19;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+24]
			object obj20 = 0 * obj16._0024mCUmKi;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+1C]
			object obj21 = 0 * obj19;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+24]
			float num19 = 0f * num17;
			object obj22 = obj16._0024XRQlmR * obj19;
			object obj23 = obj17 + obj18;
			object obj24 = obj16._0024XRQlmR * obj16._0024mCUmKi;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+20]
			object obj25 = 0 * obj16._0024mCUmKi;
			object obj26 = obj20 + obj21;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+20]
			float num20 = 0f * num17;
			float num21 = num19 + (float)obj22;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+1C]
			nint num22 = 0;
			// not recovered: Unmanaged memory load: [v508 @ X8_v5 (GorillaBodyRig+$oWzuQa)+30]
			object obj27 = num22 * 0;
			object obj28 = obj24 + obj23;
			float num23 = num20 + (float)obj26;
			float num24 = (float)obj27 + num21;
			Quaternion localRotation = (Quaternion)(num24 - obj25);
			obj16._0024EiseMC.localRotation = localRotation;
			axis = obj16._0024mCUmKi;
		}
		if (talkNod > 0f && (bool)headBone)
		{
			headBone.localRotation = this.m__0024fbWyew;
			float time = Time.time;
			Transform transform = base.transform;
			float num25 = _0024qIKhyp * talkNod;
			float num26 = num25;
			// not recovered: Unmanaged memory load: [A1DC98]
			float num27 = num26 * 0f;
			float num28 = time;
			// not recovered: Unmanaged memory load: [A1DB60]
			float num29 = num28 * 0f;
			// not recovered: Method not found @3AE3DE0
			float num30 = num29 * num27;
			float num31 = time * 16f;
			// not recovered: Method not found @3AE3DE0
			float num32 = time;
			// not recovered: Unmanaged memory load: [A1DEB4]
			float num33 = num32 * 0f;
			float num34 = num31;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num35 = num34 * 0f;
			float num36 = num33 + 1f;
			// not recovered: Method not found @3AE3DE0
			float num37 = num35 * num36;
			float num38 = num37;
			// not recovered: Unmanaged memory load: [A1DEB8]
			float num39 = num38 + 0f;
			float num40 = num25 * num39;
			Quaternion rotation = transform.rotation;
			float num41 = modelYawOffset;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num42 = num41 * 0f;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in axis);
			Quaternion rotation2 = default;
			Quaternion quaternion3 = Quaternion.Internal_Inverse(in rotation2);
			// not recovered: Unmanaged memory load: [A1DF18]
			float num43 = 0f * num42;
			float num44 = num39;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num45 = num44 * 0f;
			// not recovered: Unmanaged memory load: [A1DF18]
			nint num46 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj29 = num46 * 0;
			// not recovered: Unmanaged memory load: [A1DEB8]
			nint num47 = 0;
			// not recovered: Unmanaged memory load: [A1DF18]
			object obj30 = num47 * 0;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [A1DF18]
			double num48 = 0.0 * 1.0;
			double num49 = 1.0;
			// not recovered: Unmanaged memory load: [A1DF18]
			double num50 = num49 * 0.0;
			// not recovered: Unmanaged memory load: [A1DF18]
			nint num51 = 0;
			// not recovered: Unmanaged memory load: [A1DF18]
			object obj32 = num51 * 0;
			float num52 = num39 * num42;
			object obj33 = obj31;
			float num53 = num43 + num45;
			// not recovered: Unmanaged memory load: [A1DEB8]
			double num54 = 0.0 * 1.0;
			object obj34 = obj29 + obj30;
			double num55 = 1.0 * (double)num42;
			// not recovered: Unmanaged memory load: [A1DEB8]
			float num56 = 0f * num42;
			double num57 = num48 + num50;
			float num58 = num39;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num59 = num58 * 0f;
			// not recovered: Unmanaged memory load: [v964 @ X8_v18+98]
			object obj35 = 0;
			float num60 = (float)obj32 - num52;
			// not recovered: Unmanaged memory load: [A1DEB8]
			nint num61 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj36 = num61 * 0;
			double num62 = 1.0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num63 = num62 * 0.0;
			double num64 = num54 + (double)num53;
			float num65 = num39 * 1f;
			double num66 = 1.0 * 1.0;
			double num67 = num55 + (double)obj34;
			float num68 = num59 + (float)num57;
			float num69 = num60 - (float)obj36;
			double num70 = num64 - num63;
			double num71 = num67 - (double)num65;
			float num72 = num68 - num56;
			float num73 = num69 - (float)num66;
			// not recovered: Unmanaged memory load: [v971 @ X8_v19+3C]
			Vector3 vector = (Quaternion)num70 * (Vector3)0;
			Quaternion quaternion4 = Quaternion.Internal_AngleAxis(num40, in axis);
			object obj37 = obj31;
			// not recovered: Unmanaged memory load: [v997 @ X8_v20+98]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v509 @ X8_v21+48]
			Vector3 vector2 = (Quaternion)num70 * (Vector3)0;
			Quaternion quaternion5 = Quaternion.Internal_AngleAxis(num30, in axis);
			Quaternion rotation3 = headBone.rotation;
			float num74 = num73 * num73;
			float num75 = num40 * num30;
			float num76 = num73 * num30;
			float num77 = num40 * num73;
			float num78 = num73 * num72;
			float num79 = num72 * num73;
			float num80 = num73 * (float)num71;
			double num81 = num71 * (double)num73;
			float num82 = num74 - num75;
			double num83 = num71 * num71;
			float num84 = num72 * (float)num71;
			float num85 = num76 + num77;
			double num86 = num71 * (double)num72;
			float num87 = num72 * num72;
			float num88 = num78 + num79;
			float num89 = num40 * (float)num71;
			float num90 = num80 + (float)num81;
			float num91 = num72 * num30;
			float num92 = num82 - (float)num83;
			double num93 = num86 + (double)num85;
			double num94 = num71 * (double)num30;
			float num95 = num89 + num88;
			float num96 = num40 * num72;
			float num97 = num91 + num90;
			float num98 = num92 - num87;
			double num99 = num93 - (double)num84;
			float num100 = num95 - (float)num94;
			float num101 = num97 - num96;
			float num102 = num98 * num30;
			double num103 = num99 * (double)num73;
			float num104 = num101 * num72;
			float num105 = num102 + (float)num103;
			float num106 = num100 * (float)num71;
			float num107 = num104 + num105;
			Quaternion rotation4 = (Quaternion)(num107 - num106);
			headBone.rotation = rotation4;
			axis = (Vector3)num70;
		}
		if (talkTilt > 0f && (bool)headBone)
		{
			headBone.localRotation = this.m__0024fbWyew;
			headBone.localPosition = this.m__0024PZyrXk;
			Transform transform2 = base.transform;
			Quaternion rotation5 = transform2.rotation;
			float num108 = modelYawOffset;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num109 = num108 * 0f;
			Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in axis);
			Quaternion rotation6 = default;
			Quaternion quaternion7 = Quaternion.Internal_Inverse(in rotation6);
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			float num110 = 0f * num109;
			Vector3 vector3 = this.m__0024PZyrXk;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			object obj39 = vector3 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			nint num111 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj40 = num111 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+244]
			nint num112 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			object obj41 = num112 * 0;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			nint num113 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			object obj43 = num113 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			nint num114 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+23C]
			object obj44 = num114 * 0;
			object obj45 = obj42;
			float num115 = num110 + (float)obj39;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+244]
			nint num116 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			object obj46 = num116 * 0;
			object obj47 = obj40 + obj41;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			float num117 = 0f * num109;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+244]
			float num118 = 0f * num109;
			object obj48 = obj43 + obj44;
			Vector3 vector4 = this.m__0024PZyrXk;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj49 = vector4 * 0;
			// not recovered: Unmanaged memory load: [v938 @ X8_v9+98]
			object obj50 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			nint num119 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj51 = num119 * 0;
			float num120 = (float)obj46 + num115;
			Vector3 vector5 = this.m__0024PZyrXk;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+248]
			object obj52 = vector5 * 0;
			float num121 = num117 + (float)obj47;
			object obj53 = obj49 + obj48;
			Quaternion quaternion8 = (Quaternion)(num120 - obj51);
			float num122 = num121 - (float)obj52;
			float num123 = (float)obj53 - num118;
			// not recovered: Unmanaged memory load: [v511 @ X8_v10+3C]
			Vector3 vector6 = quaternion8 * (Vector3)0;
			float num124 = _0024qIKhyp * talkTilt;
			float num125 = 0f - num124;
			Quaternion quaternion9 = Quaternion.Internal_AngleAxis(num125, in axis);
			Quaternion rotation7 = headBone.rotation;
			float num126 = num125 * num125;
			float num127 = num125 * num125;
			float num128 = num123 * num122;
			float num129 = num126 + num127;
			float num130 = num122 * num123;
			float num131 = num130 + num129;
			Quaternion quaternion10 = (Quaternion)(num131 - num128);
			headBone.rotation = quaternion10;
			Vector3 position2 = headBone.position;
			object obj54 = obj42;
			// not recovered: Unmanaged memory load: [v1059 @ X8_v11+98]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v741 @ X8_v12+18]
			Vector3 vector7 = quaternion8 * (Vector3)0;
			float num132 = _0024qIKhyp * talkLift;
			float num133 = (float)quaternion8 * num132;
			Vector3 position3 = (Vector3)(quaternion10 + num133);
			headBone.position = position3;
		}
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x1938350", Offset = "0x1934350", Length = "0x118")]
	public void _0024QvGCRo(Vector3 _1, float _2)
	{
		object obj = this + 628;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v22 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v23 @ X8_v4+18]
		object obj6 = default;
		object obj5 = obj6 * 0;
		// not recovered: Unmanaged memory load: [v23 @ X8_v4+1C]
		object obj8 = default;
		object obj7 = obj8 * 0;
		// not recovered: Unmanaged memory load: [v23 @ X8_v4+1C]
		object obj9 = _1 * 0;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Unmanaged memory load: [v23 @ X8_v4+1C]
		object obj10 = obj8 * 0;
		object obj11 = obj9 - obj5;
		object obj12 = obj7 - obj10;
		float num = (float)obj11 * _2;
		object obj14 = default;
		object obj13 = obj12 * obj14;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+27C]
		float num2 = 0f + num;
		float num3 = (float)obj + (float)obj13;
		float num4 = _2 + _2;
		float num5 = num3 * num3;
		float num6 = num2 * num2;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		float num7 = num6 + num5;
		float num8 = num4 * num4;
		if (num7 > num8)
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num9 = num3 / num6;
			float num10 = num2 / num8;
			object obj15 = default;
			num3 = num9 * (float)obj15;
			num2 = num4 * num10;
		}
		obj = num3;
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x19349FC", Offset = "0x19309FC", Length = "0xF4")]
	public void _0024VRwOLw(bool _1)
	{
		if ((bool)headBone && this.m__0024fIEqec != _1)
		{
			Vector3 localScale2;
			if (_1)
			{
				Vector3 localScale = headBone.localScale;
				// not recovered: Unmanaged memory load: [A1DFD4]
				Vector3 vector = default;
				localScale2 = vector * 0;
				this.m__0024tPSVjn = vector;
			}
			else
			{
				localScale2 = this.m__0024tPSVjn;
			}
			this.m__0024fIEqec = _1;
			headBone.localScale = localScale2;
		}
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x1938468", Offset = "0x1934468", Length = "0xF0")]
	public void _0024zgWaJj(GorillaBodyRig _1)
	{
		if ((bool)_1)
		{
			bool flag = _1 == this;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null && !(_1._0024HzKbYQ == null))
			{
				object obj2 = this + 800;
				_0024HzKbYQ = _1._0024HzKbYQ;
				// not recovered: Method not found @1833880
				object obj3 = this + 808;
				_0024FPyBUP = _1._0024FPyBUP;
				// not recovered: Method not found @1833880
				object obj4 = _1 + 800;
				micMuted = _1.micMuted;
				_1._0024HzKbYQ = null;
				// not recovered: Method not found @1833880
				object obj5 = _1 + 808;
				_1._0024FPyBUP = null;
				// not recovered: Method not found @1833880
			}
		}
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x1938558", Offset = "0x1934558", Length = "0xC0")]
	public void _0024mZczfg(bool _1, Gun _2, float _3, float _4)
	{
		if ((bool)_2)
		{
			Transform _5 = _2.transform;
			_0024yAOwPW(_1, _5, _2.shape, _3, _4);
		}
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0x1938618", Offset = "0x1934618", Length = "0x1E0")]
	public void _0024yAOwPW(bool _1, Transform _2, GunShape _3, float _4, float _5)
	{
		if (!_2)
		{
			return;
		}
		bool flag = _3;
		bool flag2 = _5 < 0f;
		object obj = !flag2;
		bool flag3 = _5 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag3;
		if (obj3 != null || !flag)
		{
			return;
		}
		bool flag4 = !_1;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			object obj6 = 96;
		}
		else
		{
			object obj6 = 120;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v156 @ X8_v6]
		if ((bool)(UnityEngine.Object)0)
		{
			bool flag5 = _0024bXEbpR == null;
			object obj7 = !flag5;
			if (obj7 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4D58]
				object obj8 = 0;
				_0024aoZiGt obj9 = new _0024aoZiGt(leftFingers, leftFingerOpen, leftFingerFist, indexStart);
				object obj10 = this + 864;
				_0024bXEbpR = obj9;
				// not recovered: Method not found @1833880
				_0024aoZiGt obj11 = new _0024aoZiGt(rightFingers, rightFingerOpen, rightFingerFist, indexStart);
				object obj12 = this + 872;
				_0024EtRqUo = obj11;
				// not recovered: Method not found @1833880
			}
			bool flag6 = !_1;
			object obj13 = !flag6;
			object obj14 = ~obj13;
			if (obj14 == null)
			{
				object obj15 = 864;
			}
			else
			{
				object obj15 = 872;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v157 @ X8_v9]
			if (((_0024aoZiGt)0)._0024ZMneaX)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v157 @ X8_v9]
				nint num = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaBodyRig)+v156 @ X8_v6]
				((_0024aoZiGt)num)._0024HSTTyt((Transform)0, _2, _3, fingerRadius, _4, _5);
			}
		}
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0x19387F8", Offset = "0x19347F8", Length = "0x28")]
	private bool _0024ZcjcUc(int _1)
	{
		if (indexStart > _1)
		{
			return false;
		}
		object obj = indexCount + indexStart;
		object obj2 = obj - _1;
		bool flag = (nint)obj2 < 0;
		bool flag2 = obj2 == null;
		int num = obj ^ _1;
		object obj3 = obj ^ obj2;
		int num2 = num & obj3;
		bool flag3 = num2 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		return (byte)((flag4 & obj4) ? 1 : 0) != 0;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x1937554", Offset = "0x1933554", Length = "0x38C")]
	private void _0024sdXECt(Transform[] _1, Quaternion[] _2, Quaternion[] _3, _0024oWzuQa[] _4, float _5, float _6, Quaternion _7)
	{
		int num = default;
		Vector3 axis = default;
		Transform[] array = default;
		if (array != null && _3 != null && _2 != null)
		{
			num = array.Length;
			if (array.Length != 0 && _2.Length == array.Length)
			{
				num = _3.Length;
				if (_3.Length == _2.Length)
				{
					if (_2.Length < 1)
					{
						return;
					}
					object obj = _2.Length & 0xFFFFFFFFL;
					object obj2 = array + 32;
					object obj3 = _2 + 32;
					object obj4 = _3 + 32;
					Quaternion a = (Quaternion)axis;
					float num2 = _5;
					object obj5 = 0;
					object obj6 = 0;
					Quaternion b = default;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						object obj7 = !flag;
						if (obj7 != null)
						{
							break;
						}
						bool flag2 = obj5 == null;
						object obj8 = !flag2;
						if (obj8 == null)
						{
							obj5 = 1;
						}
						// not recovered: Unmanaged memory load: [v204 @ X27_v6+v567 @ X24_v9*8]
						if (!(UnityEngine.Object)0)
						{
							goto IL_02b1;
						}
						bool flag3 = (nint)obj6 < array.Length;
						object obj9 = !flag3;
						if (obj9 != null)
						{
							break;
						}
						bool flag4 = (nint)obj6 < _2.Length;
						object obj10 = !flag4;
						if (obj10 != null)
						{
							break;
						}
						bool flag5 = (nint)obj6 < _3.Length;
						object obj11 = !flag5;
						if (obj11 != null)
						{
							break;
						}
						int num3;
						if ((nint)obj6 >= indexStart)
						{
							num = indexCount;
							object obj12 = indexCount + indexStart;
							bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
							num2 = _6;
							num3 = indexCount;
							if (flag6)
							{
								goto IL_0789;
							}
						}
						num2 = _5;
						num3 = num;
						goto IL_0789;
						IL_02b1:
						obj = array.Length;
						obj6++;
						if ((nint)obj6 >= array.Length)
						{
							return;
						}
						continue;
						IL_0789:
						Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, num2);
						// not recovered: Unmanaged memory load: [v204 @ X27_v6+v567 @ X24_v9*8]
						((Transform)0).localRotation = (Quaternion)num2;
						// not recovered: Unmanaged memory load: [v202 @ X28_v6+v567 @ X24_v9*16]
						a = (Quaternion)0;
						// not recovered: Unmanaged memory load: [v200 @ X29_v6+v567 @ X24_v9*16]
						b = (Quaternion)0;
						num = num3;
						goto IL_02b1;
					}
					goto IL_0725;
				}
			}
		}
		Quaternion quaternion3 = default;
		if (~(curlAroundBindAxis ? 1u : 0u) == 0)
		{
			if (_4 == null || _4.Length < 1)
			{
				return;
			}
			object obj13 = _4.Length & 0xFFFFFFFFL;
			object obj14 = _4 + 32;
			object obj15 = 0;
			object obj16 = 0;
			Quaternion[] array2 = _3;
			float num8 = default;
			while (true)
			{
				bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
				object obj17 = !flag7;
				if (obj17 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v272 @ X24_v7+v452 @ X22_v8*8]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v272 @ X24_v7+v452 @ X22_v8*8]
				float num4;
				int num5;
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v209 @ X26_v7+10]
					array2 = (Quaternion[])0;
					bool flag8 = obj15 == null;
					object obj19 = !flag8;
					if (obj19 == null)
					{
						obj15 = 1;
					}
					bool flag9 = (UnityEngine.Object)(object)array2;
					bool flag10 = !flag9;
					array = null;
					if (!flag10)
					{
						if ((nint)obj16 >= indexStart)
						{
							num = indexCount;
							object obj20 = indexCount + indexStart;
							bool flag11 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
							num4 = _6;
							num5 = indexCount;
							if (flag11)
							{
								goto IL_07f9;
							}
						}
						num4 = _5;
						num5 = num;
						goto IL_07f9;
					}
				}
				goto IL_0681;
				IL_0681:
				obj13 = _4.Length;
				obj16++;
				if ((nint)obj16 >= _4.Length)
				{
					return;
				}
				continue;
				IL_07f9:
				float num6 = num4 * fingerCurlAngle;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+10]
				array2 = (Quaternion[])0;
				Quaternion quaternion2 = Quaternion.Internal_AngleAxis(num6, in axis);
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+24]
				float num7 = 0f * num8;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+18]
				float num9 = 0f * num6;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+24]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+30]
				object obj21 = num10 * 0;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+20]
				float num11 = 0f * num8;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+24]
				float num12 = 0f * num6;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+18]
				float num13 = 0f * num8;
				float num14 = num7 - num9;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+1C]
				float num15 = 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+28]
				float num16 = num15 * 0f;
				float num17 = (float)obj21 + num11;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+18]
				float num18 = 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+28]
				float num19 = num18 * 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+20]
				float num20 = 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+28]
				float num21 = num20 * 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+1C]
				float num22 = 0f * num6;
				float num23 = num12 + num13;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+1C]
				float num24 = 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+30]
				float num25 = num24 * 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+20]
				float num26 = 0f;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+30]
				float num27 = num26 * 0f;
				float num28 = num14 - num16;
				float num29 = num19 + num17;
				float num30 = num25 + num23;
				num8 = num28 - num27;
				quaternion3 = (Quaternion)(num29 - num22);
				Quaternion localRotation = (Quaternion)(num30 - num21);
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+10]
				((Transform)0).localRotation = localRotation;
				// not recovered: Unmanaged memory load: [v209 @ X26_v7+28]
				axis = (Vector3)0;
				array = null;
				num = num5;
				goto IL_0681;
			}
			goto IL_0725;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj22 = 0;
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v132 @ X8_v10+98]
		object obj24 = 0;
		Quaternion quaternion4 = quaternion3;
		// not recovered: Unmanaged memory load: [v133 @ X8_v11+24]
		Vector3 vector = quaternion4 * (Vector3)0;
		float _8 = fingerCurlAngle * _5;
		((GorillaBodyRig)vector)._0024mwUnVK(_4, _8, (Vector3)quaternion3);
		return;
		IL_0725:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x19378E0", Offset = "0x19338E0", Length = "0x194")]
	private static void _0024fbWyew(_0024oWzuQa[] _1, float _2)
	{
		_0024oWzuQa[] array = default;
		if (array == null || array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		Vector3 axis = default;
		float num2 = default;
		float num5 = default;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v118 @ X23_v3+v224 @ X21_v4*8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v118 @ X23_v3+v224 @ X21_v4*8]
			if ((nint)0 != 0)
			{
				bool flag2 = obj3 == null;
				object obj7 = !flag2;
				if (obj7 == null)
				{
					obj3 = 1;
				}
				// not recovered: Unmanaged memory load: [v116 @ X25_v5+10]
				if ((bool)(UnityEngine.Object)0)
				{
					Quaternion quaternion = Quaternion.Internal_AngleAxis(_2, in axis);
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+24]
					float num = 0f * num2;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+18]
					float num3 = 0f * _2;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+24]
					float num4 = 0f * num5;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+20]
					float num6 = 0f * num2;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+24]
					float num7 = 0f * _2;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+18]
					float num8 = 0f * num2;
					float num9 = num - num3;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+1C]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+30]
					object obj8 = num10 * 0;
					float num11 = num4 + num6;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+18]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+30]
					object obj9 = num12 * 0;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+20]
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+30]
					object obj10 = num13 * 0;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+1C]
					float num14 = 0f * _2;
					float num15 = num7 + num8;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+1C]
					float num16 = 0f * num5;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+20]
					float num17 = 0f * num5;
					float num18 = num9 - (float)obj8;
					float num19 = (float)obj9 + num11;
					float num20 = num16 + num15;
					num2 = num18 - num17;
					num5 = num19 - num14;
					Quaternion localRotation = (Quaternion)(num20 - obj10);
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+10]
					((Transform)0).localRotation = localRotation;
					// not recovered: Unmanaged memory load: [v116 @ X25_v5+28]
					axis = (Vector3)0;
				}
			}
			obj = array.Length;
			obj4++;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x1938C3C", Offset = "0x1934C3C", Length = "0x164")]
	private static Quaternion[] _0024PZyrXk(Transform[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj = 0;
		if (_1 != null)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			Quaternion[] array = default;
			if (_1.Length >= 1)
			{
				// not recovered: Unmanaged memory load: [3CD4D50]
				object obj2 = 0;
				object obj3 = _1.Length & 0xFFFFFFFFL;
				object obj4 = _1 + 32;
				object obj5 = array + 44;
				object obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj8 = !flag;
					if (obj8 == null)
					{
						bool flag2 = obj6 == null;
						object obj9 = !flag2;
						if (obj9 == null)
						{
							obj6 = 1;
						}
						// not recovered: Unmanaged memory load: [v90 @ X26_v4+v165 @ X22_v5*8]
						if ((bool)(UnityEngine.Object)0)
						{
							bool flag3 = (nint)obj7 < _1.Length;
							object obj10 = !flag3;
							if (obj10 != null)
							{
								goto IL_01f5;
							}
							// not recovered: Unmanaged memory load: [v90 @ X26_v4+v165 @ X22_v5*8]
							if ((nint)0 == 0)
							{
								goto IL_0203;
							}
							// not recovered: Unmanaged memory load: [v90 @ X26_v4+v165 @ X22_v5*8]
							Quaternion localRotation = ((Transform)0).localRotation;
						}
						else
						{
							object obj11 = obj2;
							// not recovered: Unmanaged memory load: [v299 @ X8_v15+98]
							object obj12 = 0;
						}
						if (array == null)
						{
							goto IL_0203;
						}
						bool flag4 = (nint)obj7 < array.Length;
						object obj13 = !flag4;
						if (obj13 == null)
						{
							// not recovered: Unmanaged memory load: [v300 @ X8_v16+4]
							_ = 0;
							obj7++;
							// not recovered: Unmanaged memory load: [v300 @ X8_v16+8]
							_ = 0;
							// not recovered: Unmanaged memory load: [v300 @ X8_v16+C]
							obj5 = 0;
							obj5 += 16;
							obj3 = _1.Length;
							if ((nint)obj7 >= _1.Length)
							{
								break;
							}
							continue;
						}
					}
					goto IL_01f5;
					IL_0203:
					return (Quaternion[])(object)new NullReferenceException();
					IL_01f5:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					goto IL_0203;
				}
			}
			return array;
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		Quaternion[] result = default;
		return result;
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1938DA0", Offset = "0x1934DA0", Length = "0x110")]
	private static void _0024tPSVjn(Transform[] _1, Quaternion[] _2)
	{
		if (_1 == null || _2 == null || _2.Length != _1.Length || _2.Length < 1)
		{
			return;
		}
		object obj = _2.Length & 0xFFFFFFFFL;
		object obj2 = _1 + 32;
		object obj3 = _2 + 44;
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			bool flag2 = obj4 == null;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [v62 @ X25_v3+v153 @ X22_v4*8]
			if ((bool)(UnityEngine.Object)0)
			{
				bool flag3 = (nint)obj5 < _1.Length;
				object obj8 = !flag3;
				if (obj8 != null)
				{
					break;
				}
				bool flag4 = (nint)obj5 < _2.Length;
				object obj9 = !flag4;
				if (obj9 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v62 @ X25_v3+v153 @ X22_v4*8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v148 @ X26_v4-C]
				((Transform)num).localRotation = (Quaternion)0;
			}
			obj = _1.Length;
			obj5++;
			obj3 += 16;
			if ((nint)obj5 >= _1.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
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
		Quaternion[] array = leftFingerOpen;
		if (array.Length != 0)
		{
			Quaternion[] array2 = rightFingerOpen;
			bool flag = array2.Length == 0;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_0080;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4D68]
		object message = 0;
		Debug.LogWarning(message);
		goto IL_0080;
		IL_0080:
		Quaternion[] array3 = _0024PZyrXk(leftFingers);
		object obj2 = this + 176;
		obj2 = array3;
		// not recovered: Method not found @1833880
		Quaternion[] array4 = _0024PZyrXk(rightFingers);
		object obj3 = this + 192;
		obj3 = array4;
		// not recovered: Method not found @1833880
		Transform[] _ = leftFingers;
		// not recovered: Unmanaged memory load: [v93 @ X20_v4-18]
		_0024tPSVjn(_, (Quaternion[])0);
		Transform[] _2 = rightFingers;
		// not recovered: Unmanaged memory load: [v93 @ X20_v4-8]
		_0024tPSVjn(_2, (Quaternion[])0);
	}

	[ContextMenu("Fist Pose/Save Current Fingers As Open")]
	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1938FA0", Offset = "0x1934FA0", Length = "0x64")]
	private void _0024iuuWuJ()
	{
		Quaternion[] array = _0024PZyrXk(leftFingers);
		object obj = this + 168;
		obj = array;
		// not recovered: Method not found @1833880
		Quaternion[] array2 = _0024PZyrXk(rightFingers);
		object obj2 = this + 184;
		obj2 = array2;
		// not recovered: Method not found @1833880
	}

	[ContextMenu("Fist Pose/Preview Fist")]
	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1939004", Offset = "0x1935004", Length = "0x4C")]
	private void _0024FsETfm()
	{
		_0024tPSVjn(leftFingers, leftFingerFist);
		_0024tPSVjn(rightFingers, rightFingerFist);
	}

	[ContextMenu("Fist Pose/Back To Open")]
	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1939050", Offset = "0x1935050", Length = "0x4C")]
	private void _0024ByOpyf()
	{
		_0024tPSVjn(leftFingers, leftFingerOpen);
		_0024tPSVjn(rightFingers, rightFingerOpen);
	}

	[ContextMenu("Fist Pose/Clear Fist")]
	[Token(Token = "0x600009D")]
	[Address(RVA = "0x193909C", Offset = "0x193509C", Length = "0x88")]
	private void _0024svfnfy()
	{
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj = 0;
		_0024ByOpyf();
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 176;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = this + 192;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1938820", Offset = "0x1934820", Length = "0x41C")]
	private void _0024mwUnVK(_0024oWzuQa[] _1, float _2, Vector3 _3)
	{
		if (_1 == null)
		{
			goto IL_0653;
		}
		object obj = _1.Length;
		if (_1.Length < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj2 = 0;
		object obj3 = _3 * _3;
		float num2 = default;
		float num = num2 * num2;
		object obj5 = default;
		object obj4 = obj5 * obj5;
		float num3 = (float)obj3 + num;
		float num4 = (float)obj4 + num3;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj6 = 0;
		object obj7 = 0;
		Vector3 axis = default;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj8 = !flag;
			if (obj8 != null)
			{
				break;
			}
			object obj9 = (object)_1 + obj7;
			// not recovered: Unmanaged memory load: [v487 @ X8_v6+20]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v487 @ X8_v6+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v219 @ X8_v7+18]
					((Transform)num5).localRotation = (Quaternion)0;
					// not recovered: Unmanaged memory load: [A1DBB4]
					bool flag2 = _2 < 0f;
					object obj11 = !flag2;
					float num6 = _2;
					// not recovered: Unmanaged memory load: [A1DBB4]
					float num7 = num6 - 0f;
					bool flag3 = num7 == 0f;
					object obj12 = ~obj11;
					object obj13 = obj12 | flag3;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
						int childCount = ((Transform)0).childCount;
						float num21;
						float num20;
						float num19;
						if (childCount > 0)
						{
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
							Transform child = ((Transform)0).GetChild(0);
							if ((object)child == null)
							{
								goto IL_0653;
							}
							Vector3 position = child.position;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
							Vector3 position2 = ((Transform)0).position;
							// not recovered: Unmanaged memory load: [A1DBB4]
							float num8 = 0f;
							// not recovered: Unmanaged memory load: [A1DBB4]
							float num9 = num8 - 0f;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+1C]
							float num10 = 0f;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+1C]
							float num11 = num10 - 0f;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+20]
							float num12 = 0f;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+20]
							float num13 = num12 - 0f;
							float num14 = num9 * num9;
							float num15 = num11 * num11;
							float num16 = num14 + num15;
							float num17 = num13 * num13;
							float num18 = num17 + num16;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [A1DF8C]
							if (num18 > 0f)
							{
								num19 = num9 / num18;
								num20 = num11 / num18;
								num21 = num13 / num18;
								nint num22 = unchecked((nint)null);
								object obj14 = 0;
							}
							else
							{
								object obj15 = obj6;
								// not recovered: Unmanaged memory load: [v751 @ X8_v20+98]
								object obj16 = 0;
								num19 = (float)obj16;
								// not recovered: Unmanaged memory load: [v632 @ X8_v21+4]
								num20 = 0f;
								// not recovered: Unmanaged memory load: [v632 @ X8_v21+8]
								num21 = 0f;
								nint num22 = unchecked((nint)null);
								object obj14 = 0;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
							Vector3 up = ((Transform)0).up;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+20]
							num21 = 0f;
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+1C]
							num20 = 0f;
							// not recovered: Unmanaged memory load: [A1DBB4]
							num19 = 0f;
							object obj14 = 0;
						}
						float num23 = (float)_3 * num21;
						float num24 = (float)obj5 * num20;
						float num25 = num2 * num21;
						float num26 = (float)obj5 * num19;
						float num27 = num24 - num25;
						float num28 = num2 * num19;
						float num29 = (float)_3 * num20;
						float num30 = num23 - num26;
						float num31 = num28 - num29;
						float num32 = num27 * num27;
						float num33 = num30 * num30;
						float num34 = num32 + num33;
						float num35 = num31 * num31;
						float num36 = num35 + num34;
						// not recovered: Unmanaged memory load: [A1DF14]
						if (!(num36 < 0f))
						{
							float num37 = num19 * num19;
							float num38 = num20 * num20;
							float num39 = num37 + num38;
							float num40 = num21 * num21;
							float num41 = num40 + num39;
							float num42 = num4 * num41;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [A1D700]
							bool flag4 = num42 < 0f;
							// not recovered: Unmanaged memory load: [A1D700]
							float num43 = 0f;
							double num44 = 0.0;
							if (!flag4)
							{
								float num45 = (float)_3 * num19;
								float num46 = num2 * num20;
								float num47 = num45 + num46;
								num43 = (float)obj5 * num21;
								float num48 = num43 + num47;
								float num49 = num48 / num42;
								bool flag5 = (double)num49 < -1.0;
								double num50 = -1.0;
								if (!flag5)
								{
									bool flag6 = !((double)num49 > 1.0);
									num50 = num49;
									if (!flag6)
									{
										num50 = 1.0;
									}
								}
								// not recovered: Method not found @3AE3DF0
								double num51 = num50;
								// not recovered: Unmanaged memory load: [A1DB54]
								num44 = num51 * 0.0;
							}
							float num52 = (float)num44 - _2;
							bool flag7 = num52 < 0f;
							bool flag8 = num52 == 0f;
							object obj17 = num44 ^ (double)_2;
							object obj18 = num44 ^ (double)num52;
							object obj19 = obj17 & obj18;
							bool flag9 = (nint)obj19 < 0;
							bool flag10 = flag7 == flag9;
							object obj20 = !flag8;
							object obj21 = flag10 & obj20;
							object obj22 = ~obj21;
							float num53 = ((obj22 != null) ? ((float)num44) : _2);
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							float num54 = num43;
							// not recovered: Unmanaged memory load: [A1DF8C]
							float num55;
							float num56;
							if (num54 > 0f)
							{
								num55 = num30 / num43;
								num56 = num31 / num43;
							}
							else
							{
								object obj23 = obj6;
								// not recovered: Unmanaged memory load: [v790 @ X8_v16+98]
								object obj24 = 0;
								// not recovered: Unmanaged memory load: [v791 @ X8_v17+4]
								num55 = 0f;
								// not recovered: Unmanaged memory load: [v791 @ X8_v17+8]
								num56 = 0f;
							}
							Quaternion quaternion = Quaternion.Internal_AngleAxis(num53, in axis);
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
							Quaternion rotation = ((Transform)0).rotation;
							float num57 = num26 * num53;
							float num58 = num53 * num26;
							float num59 = num26 * num55;
							float num60 = num55 * num26;
							float num61 = num57 + num58;
							float num62 = num55 * num56;
							float num63 = num59 + num60;
							float num64 = num56 * num53;
							float num65 = num56 * num55;
							float num66 = num62 + num61;
							Quaternion rotation2 = (Quaternion)(num66 - num65);
							// not recovered: Unmanaged memory load: [v219 @ X8_v7+10]
							((Transform)0).rotation = rotation2;
							num30 = num55;
							num27 = num53;
							num20 = num26;
							num19 = num56;
						}
					}
					obj = _1.Length;
					obj7++;
					if ((nint)obj7 >= _1.Length)
					{
						return;
					}
					continue;
				}
			}
			goto IL_0653;
		}
		goto IL_0661;
		IL_0661:
		throw new IndexOutOfRangeException();
		IL_0653:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0661;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1936C74", Offset = "0x1932C74", Length = "0x6C4")]
	private void _0024ebgUFM(Transform _1, Transform _2, Transform _3, Vector3 _4, Vector3 _5)
	{
		Vector3 position = _1.position;
		Vector3 position2 = _2.position;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj = 0;
		Vector3 position3 = _2.position;
		Vector3 position4 = _3.position;
		object obj2 = default;
		double num = (double)obj2 - (double)obj2;
		object obj3 = _4 - _4;
		object obj5 = default;
		object obj4 = obj5 - obj5;
		object obj6 = obj2 - obj2;
		object obj7 = obj3 * obj3;
		object obj8 = obj4 * obj4;
		object obj9 = obj6 * obj6;
		object obj10 = obj7 + obj8;
		object obj11 = obj9 + obj10;
		object obj12 = _4 - _4;
		object obj13 = obj5 - obj5;
		object obj14 = obj2 - obj2;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		object obj15 = obj14 * obj14;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		double num2 = num;
		// not recovered: Unmanaged memory load: [A1DF8C]
		double num4;
		double num5;
		double num6;
		if (num2 > 0.0)
		{
			double num3 = (double)obj13 / num;
			num4 = (double)obj12 / num;
			num5 = (double)obj14 / num;
			num6 = num3;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v366 @ X8_v33+98]
			object obj18 = 0;
			num4 = (double)obj18;
			// not recovered: Unmanaged memory load: [v367 @ X8_v34+8]
			num5 = 0.0;
			// not recovered: Unmanaged memory load: [v367 @ X8_v34+4]
			num6 = 0.0;
		}
		object obj19 = _4 + obj11;
		float num7 = (float)obj19 * armSoftness;
		bool flag = !(num7 > 0f);
		Vector3 vector = _5;
		if (!flag)
		{
			float num8 = (float)obj19 - num7;
			if (num > (double)num8)
			{
				double num9 = num - (double)num8;
				object obj20 = 0.0 - num9;
				float num10 = (float)obj20 / num7;
				// not recovered: Method not found @3AE3DA0
				double num11 = 1.0 - (double)num10;
				double num12 = (double)num7 * num11;
				num = (double)num8 + num12;
			}
			vector = _5;
		}
		// not recovered: Unmanaged memory load: [A1DFD4]
		double num13 = 0.0;
		double num14 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (!(num14 < 0.0))
		{
			double num15 = (double)obj19;
			// not recovered: Unmanaged memory load: [A1D874]
			double num16 = num15 + 0.0;
			bool flag2 = !(num > num16);
			num13 = num;
			if (!flag2)
			{
				num13 = num16;
			}
		}
		object obj21 = _4 * _4;
		double num17 = num13 * num13;
		object obj22 = _4 + _4;
		double num18 = (double)obj21 + num17;
		object obj23 = obj11 * obj11;
		double num19 = num18 - (double)obj23;
		double num20 = (double)obj22 * num13;
		double num21 = num19 / num20;
		bool flag3 = num21 < -1.0;
		double num22 = -1.0;
		if (!flag3)
		{
			bool flag4 = !(num21 > 1.0);
			num22 = num21;
			if (!flag4)
			{
				num22 = 1.0;
			}
		}
		object obj24 = default;
		double num23 = (double)obj24 * num6;
		double num24 = (double)obj24 * num4;
		double num26 = default;
		double num25 = num26 * num5;
		double num27 = (double)vector * num5;
		double num28 = num23 - num25;
		double num29 = num27 - num24;
		double num30 = num26 * num4;
		double num31 = (double)vector * num6;
		double num32 = num30 - num31;
		double num33 = num28 * num28;
		double num34 = num29 * num29;
		double num35 = num33 + num34;
		double num36 = num32 * num32;
		double num37 = num36 + num35;
		// not recovered: Unmanaged memory load: [A1DF14]
		bool flag5 = !(num37 < 0.0);
		double num38 = num6;
		if (!flag5)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj25 = 0;
			object obj26 = obj25;
			// not recovered: Unmanaged memory load: [v566 @ X8_v27+98]
			object obj27 = 0;
			double num39 = num6;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+20]
			double num40 = num39 * 0.0;
			double num41 = num5;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+1C]
			num26 = num41 * 0.0;
			double num42 = num5;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+18]
			num38 = num42 * 0.0;
			double num43 = num4;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+20]
			double num44 = num43 * 0.0;
			double num45 = num4;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+1C]
			double num46 = num45 * 0.0;
			double num47 = num6;
			// not recovered: Unmanaged memory load: [v567 @ X8_v28+18]
			double num48 = num47 * 0.0;
			num28 = num40 - num26;
			num29 = num38 - num44;
			num32 = num46 - num48;
		}
		double num49 = num28 * num28;
		double num50 = num29 * num29;
		double num51 = num49 + num50;
		double num52 = num32 * num32;
		double num53 = num51 + num52;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		bool flag6 = !(num53 > 0.0);
		double num54 = 0.0;
		double num55 = 0.0;
		if (!flag6)
		{
			num55 = num28 / num53;
			num54 = num32 / num53;
		}
		// not recovered: Method not found @3AE3DB0
		double num56 = num5 * num13;
		double num57 = num6 * num13;
		double num58 = num4 * num13;
		float num59 = (float)num22;
		// not recovered: Unmanaged memory load: [A1DB54]
		float num60 = num59 * 0f;
		double num61 = (double)obj2 + num56;
		double num62 = (double)obj5 + num57;
		double num63 = (double)_4 + num58;
		Vector3 axis = default;
		Quaternion quaternion = Quaternion.Internal_AngleAxis(num60, in axis);
		Vector3 vector2 = (Quaternion)num60 * (Vector3)num4;
		float num64 = (float)_4 * num60;
		double num65 = (double)_4 * num54;
		double num66 = (double)_4 * num57;
		double num67 = (double)obj2 + num66;
		Vector3 position5 = _2.position;
		float num68 = num64 - (float)_4;
		double num69 = num65 - (double)obj5;
		double num70 = num66 - (double)obj2;
		double num71 = num67 - (double)obj2;
		Vector3 toDirection = default;
		Quaternion quaternion2 = Quaternion.Internal_FromToRotation(in axis, in toDirection);
		Quaternion rotation = _1.rotation;
		float num72 = (float)num71 * num68;
		float num73 = num68 * (float)num71;
		double num74 = num71 * num69;
		double num75 = num69 * num71;
		double num76 = num71 * num70;
		double num77 = num70 * num71;
		float num78 = num72 + num73;
		double num79 = num69 * num70;
		float num80 = (float)num69 * num68;
		double num81 = num74 + num75;
		float num82 = (float)num70 * num68;
		double num83 = num70 * num69;
		double num84 = num76 + num77;
		float num85 = num68 * (float)num69;
		float num86 = num68 * (float)num70;
		float num87 = (float)num79 + num78;
		float num88 = num82 + (float)num81;
		float num89 = num85 + (float)num84;
		Quaternion quaternion3 = (Quaternion)((double)num87 - num83);
		float num90 = num88 - num86;
		float num91 = num89 - num80;
		_1.rotation = quaternion3;
		Vector3 position6 = _3.position;
		Vector3 position7 = _2.position;
		Vector3 position8 = _2.position;
		float num92 = (float)num62 - num90;
		double num93 = num63 - (double)quaternion3;
		float num94 = (float)num61 - num91;
		Quaternion quaternion4 = Quaternion.Internal_FromToRotation(in axis, in toDirection);
		Quaternion rotation2 = _2.rotation;
		double num95 = num61 * num93;
		double num96 = num93 * num61;
		double num97 = num95 + num96;
		float num98 = num92 * num94;
		float num99 = num94 * num92;
		float num100 = num98 + (float)num97;
		Quaternion rotation3 = (Quaternion)(num100 - num99);
		_2.rotation = rotation3;
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1939124", Offset = "0x1935124", Length = "0x7C")]
	private void OnDestroy()
	{
		if (_0024HzKbYQ != null)
		{
			Microphone.End(_0024FPyBUP);
		}
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x19391A0", Offset = "0x19351A0", Length = "0x248")]
	public GorillaBodyRig()
	{
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D98]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4DA0]
		object obj4 = 0;
		object obj5 = this + 264;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = this + 168;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj8 = this + 176;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 184;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj12 = this + 192;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		object obj14 = this + 336;
		followControllerRotation = true;
		// not recovered: Unmanaged memory load: [A1F7D0]
		armLength = 0f;
		// not recovered: Unmanaged memory load: [A1E950]
		headOffset = (Vector3)0;
		_ = 3201092813L;
		// not recovered: Unmanaged memory load: [A21870]
		headPitchFollow = 0f;
		// not recovered: Unmanaged memory load: [A1CBC8]
		elbowHint = (Vector3)0;
		curlSpeed = 20f;
		// not recovered: Unmanaged memory load: [A1FB50]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [A204D0]
		_ = 0;
		useMicrophone = true;
		preferredMicName = (string)obj2;
		// not recovered: Method not found @1833880
		object obj15 = this + 388;
		readControllers = true;
		obj15 = 4532422664333033472L;
		jawSpeed = 18f;
		armBoneStretch = 1f;
		// not recovered: Unmanaged memory load: [A21880]
		_ = 0;
		indexCount = 3;
		// not recovered: Unmanaged memory load: [A1E230]
		_ = 0;
		leanOnFloor = true;
		floorLayers = -261;
		object obj16 = this + 484;
		// not recovered: Unmanaged memory load: [A21890]
		_ = 0;
		obj16 = 4575657222490554368L;
		// not recovered: Unmanaged memory load: [A1CBD0]
		floorClearance = 0f;
		this.m__0024yAOwPW = 1f;
		_0024XmvJmZ = 3f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array = default;
		_0024LIuvoZ = array;
		object obj17 = this + 848;
		// not recovered: Method not found @1833880
		object obj18 = obj4;
		every = 1;
		// not recovered: Unmanaged memory load: [v137 @ X8_v16+98]
		object obj19 = 0;
		object obj20 = obj19 + 1;
		int num = obj19 & 7;
		obj19 = obj20;
		_0024NyeGbI = num;
		base._002Ector();
	}
}
