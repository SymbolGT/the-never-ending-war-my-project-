using System;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

[DefaultExecutionOrder(500)]
[Token(Token = "0x20001A6")]
public class GunHands : MonoBehaviour
{
	[Token(Token = "0x20001A7")]
	public class _0024ZSYPRu
	{
		[Token(Token = "0x40011EA")]
		[FieldOffset(Offset = "0x10")]
		public int _0024hlTGix;

		[Token(Token = "0x40011EB")]
		[FieldOffset(Offset = "0x14")]
		public XRNode _0024ZLUEpK;

		[Token(Token = "0x40011EC")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024ThVkQD;

		[Token(Token = "0x40011ED")]
		[FieldOffset(Offset = "0x20")]
		public Transform _0024MFsFaP;

		[Token(Token = "0x40011EE")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024xpHPVU;

		[Token(Token = "0x40011EF")]
		[FieldOffset(Offset = "0x29")]
		public bool _0024MKQlql;

		[Token(Token = "0x40011F0")]
		[FieldOffset(Offset = "0x2A")]
		public bool _0024pOQedw;

		[Token(Token = "0x40011F1")]
		[FieldOffset(Offset = "0x2B")]
		public bool _0024Sksjvb;

		[Token(Token = "0x40011F2")]
		[FieldOffset(Offset = "0x2C")]
		public bool _0024mlgUtU;

		[Token(Token = "0x40011F3")]
		[FieldOffset(Offset = "0x30")]
		public float _0024IJKBqT;

		[Token(Token = "0x40011F4")]
		[FieldOffset(Offset = "0x34")]
		public bool _0024psNCjs;

		[Token(Token = "0x40011F5")]
		[FieldOffset(Offset = "0x35")]
		public bool _0024aeOeod;

		[Token(Token = "0x40011F6")]
		[FieldOffset(Offset = "0x36")]
		public bool _0024MTlUtt;

		[Token(Token = "0x40011F7")]
		[FieldOffset(Offset = "0x37")]
		public bool _0024PzliMO;

		[Token(Token = "0x40011F8")]
		[FieldOffset(Offset = "0x38")]
		public Gun _0024wSjgHQ;

		[Token(Token = "0x40011F9")]
		[FieldOffset(Offset = "0x40")]
		public Gun _0024bCnyMw;

		[Token(Token = "0x40011FA")]
		[FieldOffset(Offset = "0x48")]
		public Gun _0024iBGtKe;

		[Token(Token = "0x40011FB")]
		[FieldOffset(Offset = "0x50")]
		public Gun _0024GzQnpO;

		[Token(Token = "0x40011FC")]
		[FieldOffset(Offset = "0x58")]
		public Gun _0024wzNBVu;

		[Token(Token = "0x40011FD")]
		[FieldOffset(Offset = "0x60")]
		public float _0024dgxwhT;

		[Token(Token = "0x40011FE")]
		[FieldOffset(Offset = "0x64")]
		public float _0024pwiuZU;

		[Token(Token = "0x40011FF")]
		[FieldOffset(Offset = "0x68")]
		public GunMag _0024zsIrrk;

		[Token(Token = "0x4001200")]
		[FieldOffset(Offset = "0x70")]
		public VestPickup _0024SaeuOU;

		[Token(Token = "0x4001201")]
		[FieldOffset(Offset = "0x78")]
		public GunPart _0024iQuVTs;

		[Token(Token = "0x4001202")]
		[FieldOffset(Offset = "0x80")]
		public readonly _0024zZFFGA _0024XAASAs;

		[Token(Token = "0x4001203")]
		[FieldOffset(Offset = "0x88")]
		public bool _0024ctturm;

		[Token(Token = "0x4001204")]
		[FieldOffset(Offset = "0x89")]
		public bool _0024xEToiG;

		[Token(Token = "0x4001205")]
		[FieldOffset(Offset = "0x8A")]
		public bool _0024rblynt;

		[Token(Token = "0x4001206")]
		[FieldOffset(Offset = "0x8B")]
		public bool _0024hSIqcX;

		[Token(Token = "0x4001207")]
		[FieldOffset(Offset = "0x8C")]
		public bool _0024bAeakI;

		[Token(Token = "0x4001208")]
		[FieldOffset(Offset = "0x8D")]
		public bool _0024FskLXs;

		[Token(Token = "0x4001209")]
		[FieldOffset(Offset = "0x8E")]
		public bool _0024pGJhbq;

		[Token(Token = "0x400120A")]
		[FieldOffset(Offset = "0x8F")]
		public bool _0024MVTLNc;

		[Token(Token = "0x400120B")]
		[FieldOffset(Offset = "0x90")]
		public Quaternion _0024puazkm;

		[Token(Token = "0x400120C")]
		[FieldOffset(Offset = "0xA0")]
		public Vector3 _0024ZLvRZY;

		[Token(Token = "0x400120D")]
		[FieldOffset(Offset = "0xAC")]
		public Vector3 _0024pbHbyH;

		[Token(Token = "0x400120E")]
		[FieldOffset(Offset = "0xB8")]
		public Quaternion _0024Mxemte;

		[Token(Token = "0x400120F")]
		[FieldOffset(Offset = "0xC8")]
		public Vector3 _0024vcDYkx;

		[Token(Token = "0x4001210")]
		[FieldOffset(Offset = "0xD4")]
		public Quaternion _0024UkJxAf;

		[Token(Token = "0x4001211")]
		[FieldOffset(Offset = "0xE8")]
		public Transform _0024sHvKvU;

		[Token(Token = "0x4001212")]
		[FieldOffset(Offset = "0xF0")]
		public Vector3 _0024iyJeqF;

		[Token(Token = "0x4001213")]
		[FieldOffset(Offset = "0xFC")]
		public float _0024FBQaWr;

		[Token(Token = "0x4001214")]
		[FieldOffset(Offset = "0x100")]
		public float _0024IBRtwS;

		[Token(Token = "0x4001215")]
		[FieldOffset(Offset = "0x104")]
		public Vector3 _0024qEJIHU;

		[Token(Token = "0x4001216")]
		[FieldOffset(Offset = "0x110")]
		public Vector3 _0024reADzt;

		[Token(Token = "0x4001217")]
		[FieldOffset(Offset = "0x11C")]
		public Vector3 _0024XMoqKF;

		[Token(Token = "0x4001218")]
		[FieldOffset(Offset = "0x128")]
		public Quaternion _0024vrBHiy;

		[Token(Token = "0x4001219")]
		[FieldOffset(Offset = "0x138")]
		public Quaternion _0024szNFds;

		[Token(Token = "0x400121A")]
		[FieldOffset(Offset = "0x148")]
		public Vector3 _0024SMYvNF;

		[Token(Token = "0x400121B")]
		[FieldOffset(Offset = "0x154")]
		public float _0024cKJnRO;

		[Token(Token = "0x400121C")]
		[FieldOffset(Offset = "0x158")]
		public Vector3 _0024HDhugr;

		[Token(Token = "0x400121D")]
		[FieldOffset(Offset = "0x164")]
		public Quaternion _0024iOLPNG;

		[Token(Token = "0x400121E")]
		[FieldOffset(Offset = "0x174")]
		public int _0024EYtABC;

		[Token(Token = "0x400121F")]
		[FieldOffset(Offset = "0x178")]
		public float _0024JeXmag;

		[Token(Token = "0x4001220")]
		[FieldOffset(Offset = "0x17C")]
		public float _0024tryCFo;

		[Token(Token = "0x4001221")]
		[FieldOffset(Offset = "0x180")]
		public float _0024WTJpHD;

		[Token(Token = "0x4001222")]
		[FieldOffset(Offset = "0x184")]
		public float _0024bNSnyG;

		[Token(Token = "0x4001223")]
		[FieldOffset(Offset = "0x188")]
		public float _0024MFaQcv;

		[Token(Token = "0x4001224")]
		[FieldOffset(Offset = "0x18C")]
		public bool _0024AhOwlI;

		[Token(Token = "0x4001225")]
		[FieldOffset(Offset = "0x18D")]
		public bool _0024MXvSPm;

		[Token(Token = "0x4001226")]
		[FieldOffset(Offset = "0x190")]
		public float _0024eRlIJj;

		[Token(Token = "0x4001227")]
		[FieldOffset(Offset = "0x194")]
		public float _0024bEUNGr;

		[Token(Token = "0x4001228")]
		[FieldOffset(Offset = "0x198")]
		public Vector3 _0024yXPsUc;

		[Token(Token = "0x4001229")]
		[FieldOffset(Offset = "0x1A4")]
		public Quaternion _0024ahlndd;

		[Token(Token = "0x400122A")]
		[FieldOffset(Offset = "0x1B4")]
		public Vector3 _0024UJkoAc;

		[Token(Token = "0x400122B")]
		[FieldOffset(Offset = "0x1C0")]
		public Quaternion _0024EeLiDX;

		[Token(Token = "0x400122C")]
		[FieldOffset(Offset = "0x1D0")]
		public Gun _0024VjcOwg;

		[Token(Token = "0x400122D")]
		[FieldOffset(Offset = "0x1D8")]
		public int _0024tzKinL;

		[Token(Token = "0x400122E")]
		[FieldOffset(Offset = "0x1DC")]
		public bool _0024MEBtuJ;

		[Token(Token = "0x400122F")]
		[FieldOffset(Offset = "0x1E0")]
		public Vector3 _0024VHEQIG;

		[Token(Token = "0x4001230")]
		[FieldOffset(Offset = "0x1EC")]
		public Vector3 _0024qZsCsv;

		[Token(Token = "0x4001231")]
		[FieldOffset(Offset = "0x1F8")]
		public Vector3 _0024fBMzoD;

		[Token(Token = "0x4001232")]
		[FieldOffset(Offset = "0x204")]
		public Quaternion _0024mizgPE;

		[Token(Token = "0x4001233")]
		[FieldOffset(Offset = "0x218")]
		public BoxCollider[] _0024xlbeCs;

		[Token(Token = "0x170001E5")]
		public bool _0024ZMneaX
		{
			[Token(Token = "0x6000E52")]
			[Address(RVA = "0x19DB804", Offset = "0x19D7804", Length = "0x120")]
			get
			{
				bool flag = _0024wSjgHQ;
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj == null)
				{
					bool flag3 = _0024bCnyMw;
					bool flag4 = !flag3;
					object obj2 = !flag4;
					if (obj2 == null)
					{
						bool flag5 = _0024iBGtKe;
						bool flag6 = !flag5;
						object obj3 = !flag6;
						if (obj3 == null)
						{
							bool flag7 = _0024GzQnpO;
							bool flag8 = !flag7;
							object obj4 = !flag8;
							if (obj4 == null)
							{
								bool flag9 = _0024wzNBVu;
								bool flag10 = !flag9;
								object obj5 = !flag10;
								if (obj5 == null)
								{
									bool flag11 = _0024zsIrrk;
									bool flag12 = !flag11;
									object obj6 = !flag12;
									if (obj6 == null)
									{
										bool flag13 = _0024SaeuOU;
										bool flag14 = !flag13;
										object obj7 = !flag14;
										if (obj7 == null)
										{
											bool flag15 = _0024iQuVTs;
											bool flag16 = !flag15;
											object obj8 = !flag16;
											if (obj8 == null)
											{
												bool flag17 = (byte)(~(_0024ctturm ? 1u : 0u)) != 0;
												object obj9 = !flag17;
												if (obj9 == null)
												{
													bool flag18 = (byte)(~(_0024xEToiG ? 1u : 0u)) != 0;
													object obj10 = !flag18;
													if (obj10 == null)
													{
														bool flag19 = (byte)(~(_0024rblynt ? 1u : 0u)) != 0;
														object obj11 = !flag19;
														if (obj11 == null)
														{
															bool flag20 = (byte)(~(_0024hSIqcX ? 1u : 0u)) != 0;
															object obj12 = !flag20;
															if (obj12 == null)
															{
																bool flag21 = (byte)(~(_0024bAeakI ? 1u : 0u)) != 0;
																object obj13 = !flag21;
																if (obj13 == null)
																{
																	bool flag22 = (byte)(~(_0024FskLXs ? 1u : 0u)) != 0;
																	object obj14 = !flag22;
																	if (obj14 == null && ~(_0024pGJhbq ? 1u : 0u) != 0)
																	{
																		return !_0024MVTLNc;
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
				return false;
			}
		}

		[Token(Token = "0x6000E53")]
		[Address(RVA = "0x19DB924", Offset = "0x19D7924", Length = "0x3B8")]
		public _0024ZSYPRu()
		{
			// not recovered: Unmanaged memory load: [3CD6AE0]
			object obj = 0;
			object obj2 = this + 296;
			_0024zZFFGA obj3 = new _0024zZFFGA();
			object obj4 = this + 128;
			obj4 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			_0024puazkm = (Quaternion)(object)0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			_0024Mxemte = (Quaternion)(object)0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			_0024UkJxAf = (Quaternion)(object)0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			_0024EeLiDX = (Quaternion)(object)0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
			object obj9 = 0;
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400116E")]
	private static GunHands _0024xTzoCe;

	[Token(Token = "0x400116F")]
	[FieldOffset(Offset = "0x20")]
	public float grabRadius;

	[Token(Token = "0x4001170")]
	[FieldOffset(Offset = "0x24")]
	public float ammoGrabRadius;

	[Token(Token = "0x4001171")]
	[FieldOffset(Offset = "0x28")]
	public float rackRadius;

	[Token(Token = "0x4001172")]
	[FieldOffset(Offset = "0x2C")]
	public float supportRadius;

	[Token(Token = "0x4001173")]
	[FieldOffset(Offset = "0x30")]
	public float pouchRadius;

	[Token(Token = "0x4001174")]
	[FieldOffset(Offset = "0x34")]
	public float pouchGunClearance;

	[Token(Token = "0x4001175")]
	[FieldOffset(Offset = "0x38")]
	public float insertRadius;

	[Token(Token = "0x4001176")]
	[FieldOffset(Offset = "0x3C")]
	public Vector3 holdRotation;

	[Token(Token = "0x4001177")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 restRotation;

	[Token(Token = "0x4001178")]
	[FieldOffset(Offset = "0x54")]
	public float holdBlendSpeed;

	[Token(Token = "0x4001179")]
	[FieldOffset(Offset = "0x58")]
	public float stiffness;

	[Token(Token = "0x400117A")]
	[FieldOffset(Offset = "0x5C")]
	public float twoHandStiffness;

	[Token(Token = "0x400117B")]
	[FieldOffset(Offset = "0x60")]
	public float damping;

	[Token(Token = "0x400117C")]
	[FieldOffset(Offset = "0x64")]
	public float maxTuck;

	[Token(Token = "0x400117D")]
	[FieldOffset(Offset = "0x68")]
	public float tuckSpeed;

	[Token(Token = "0x400117E")]
	[FieldOffset(Offset = "0x6C")]
	public float maxSwayOffset;

	[Token(Token = "0x400117F")]
	[FieldOffset(Offset = "0x70")]
	public float magWellWidth;

	[Token(Token = "0x4001180")]
	[FieldOffset(Offset = "0x74")]
	public float magWellReach;

	[Token(Token = "0x4001181")]
	[FieldOffset(Offset = "0x78")]
	public float magWellAngle;

	[Token(Token = "0x4001182")]
	[FieldOffset(Offset = "0x7C")]
	public float magGlide;

	[Token(Token = "0x4001183")]
	[FieldOffset(Offset = "0x80")]
	public float magClick;

	[Token(Token = "0x4001184")]
	[FieldOffset(Offset = "0x84")]
	public float climbPerShot;

	[Token(Token = "0x4001185")]
	[FieldOffset(Offset = "0x88")]
	public float maxClimb;

	[Token(Token = "0x4001186")]
	[FieldOffset(Offset = "0x8C")]
	public float climbRecover;

	[Token(Token = "0x4001187")]
	[FieldOffset(Offset = "0x90")]
	public float kickRise;

	[Token(Token = "0x4001188")]
	[FieldOffset(Offset = "0x94")]
	public float kickPush;

	[Token(Token = "0x4001189")]
	[FieldOffset(Offset = "0x98")]
	public float kickSnap;

	[Token(Token = "0x400118A")]
	[FieldOffset(Offset = "0x9C")]
	public float thumpBack;

	[Token(Token = "0x400118B")]
	[FieldOffset(Offset = "0xA0")]
	public float thumpUp;

	[Token(Token = "0x400118C")]
	[FieldOffset(Offset = "0xA4")]
	public float thumpBite;

	[Token(Token = "0x400118D")]
	[FieldOffset(Offset = "0xA8")]
	public float thumpSettle;

	[Token(Token = "0x400118E")]
	[FieldOffset(Offset = "0xAC")]
	public float thumpMost;

	[Token(Token = "0x400118F")]
	[FieldOffset(Offset = "0xB0")]
	public float riseDamping;

	[Token(Token = "0x4001190")]
	[FieldOffset(Offset = "0xB4")]
	public float coverRadius;

	[Token(Token = "0x4001191")]
	[FieldOffset(Offset = "0xB8")]
	public float beltRadius;

	[Token(Token = "0x4001192")]
	[FieldOffset(Offset = "0xBC")]
	public float boltRadius;

	[Token(Token = "0x4001193")]
	[FieldOffset(Offset = "0xC0")]
	public float palmGap;

	[Token(Token = "0x4001194")]
	[FieldOffset(Offset = "0xC4")]
	public float inertia;

	[Token(Token = "0x4001195")]
	[FieldOffset(Offset = "0xC8")]
	public float grabEase;

	[Token(Token = "0x4001196")]
	[FieldOffset(Offset = "0xCC")]
	public float maxDropSpin;

	[Token(Token = "0x4001197")]
	[FieldOffset(Offset = "0xD0")]
	public float maxShake;

	[Token(Token = "0x4001198")]
	[FieldOffset(Offset = "0xD4")]
	public LayerMask blockLayers;

	[Token(Token = "0x4001199")]
	[FieldOffset(Offset = "0xD8")]
	public Transform[] pouches;

	[Token(Token = "0x400119A")]
	[FieldOffset(Offset = "0xE0")]
	public Transform belt;

	[Token(Token = "0x400119B")]
	[FieldOffset(Offset = "0xE8")]
	public float beltDrop;

	[Token(Token = "0x400119C")]
	[FieldOffset(Offset = "0xEC")]
	public float beltForward;

	[Token(Token = "0x400119D")]
	[FieldOffset(Offset = "0xF0")]
	public float beltTurnSpeed;

	[Token(Token = "0x400119E")]
	[FieldOffset(Offset = "0xF4")]
	public bool showPouches;

	[Token(Token = "0x400119F")]
	[FieldOffset(Offset = "0xF8")]
	public float chestForward;

	[Token(Token = "0x40011A0")]
	[FieldOffset(Offset = "0xFC")]
	public float bodyTurnLimit;

	[Token(Token = "0x40011A1")]
	[FieldOffset(Offset = "0x100")]
	public float bodyRecenterSpeed;

	[Token(Token = "0x40011A2")]
	[FieldOffset(Offset = "0x104")]
	public Vector3 neckOffset;

	[Token(Token = "0x40011A3")]
	[FieldOffset(Offset = "0x110")]
	public float chestDrop;

	[Token(Token = "0x40011A4")]
	[FieldOffset(Offset = "0x114")]
	public float chestReach;

	[CompilerGenerated]
	[Token(Token = "0x40011A5")]
	private static bool _0024ZKvJqo;

	[Token(Token = "0x40011A6")]
	[FieldOffset(Offset = "0x118")]
	public readonly _0024ZSYPRu[] hands;

	[Token(Token = "0x40011A7")]
	[FieldOffset(Offset = "0x120")]
	private Player _0024jhbZwt;

	[Token(Token = "0x40011A8")]
	[FieldOffset(Offset = "0x128")]
	private GorillaBodyRig _0024PKkjdg;

	[Token(Token = "0x40011A9")]
	[FieldOffset(Offset = "0x130")]
	private AudioSource _0024cKFhAx;

	[Token(Token = "0x40011AA")]
	[FieldOffset(Offset = "0x138")]
	private bool _0024NKXjQr;

	[Token(Token = "0x40011AB")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024KmDVHW;

	[Token(Token = "0x40011AC")]
	[FieldOffset(Offset = "0x140")]
	private Transform _0024ldFdUo;

	[Token(Token = "0x40011AD")]
	[FieldOffset(Offset = "0x148")]
	private Vector3 _0024EiptgU;

	[Token(Token = "0x40011AE")]
	[FieldOffset(Offset = "0x154")]
	private Vector3 _0024EIHROF;

	[Token(Token = "0x40011AF")]
	[FieldOffset(Offset = "0x160")]
	private Vector3 _0024zKOvar;

	[Token(Token = "0x40011B0")]
	[FieldOffset(Offset = "0x16C")]
	private float _0024vmyhHc;

	[Token(Token = "0x40011B1")]
	[FieldOffset(Offset = "0x170")]
	private bool _0024Oxxxfn;

	[Token(Token = "0x40011B2")]
	[FieldOffset(Offset = "0x174")]
	private Vector3 _0024YMbsPP;

	[Token(Token = "0x40011B3")]
	[FieldOffset(Offset = "0x180")]
	public float rideReach;

	[Token(Token = "0x40011B4")]
	[FieldOffset(Offset = "0x184")]
	public float bodyReach;

	[Token(Token = "0x40011B5")]
	[FieldOffset(Offset = "0x188")]
	public float throwPower;

	[Token(Token = "0x40011B6")]
	[FieldOffset(Offset = "0x18C")]
	private float _0024senZHS;

	[Token(Token = "0x40011B7")]
	[FieldOffset(Offset = "0x190")]
	private float _0024DTOHAR;

	[Token(Token = "0x40011B8")]
	[FieldOffset(Offset = "0x198")]
	public Transform grenadePouch;

	[Token(Token = "0x40011B9")]
	[FieldOffset(Offset = "0x1A0")]
	public Renderer grenadeMarker;

	[Token(Token = "0x40011BA")]
	[FieldOffset(Offset = "0x1A8")]
	public AudioClip backGrab;

	[Token(Token = "0x40011BB")]
	[FieldOffset(Offset = "0x1B0")]
	public AudioClip otherHandGrab;

	[Token(Token = "0x40011BC")]
	[FieldOffset(Offset = "0x1B8")]
	public float holsterFollow;

	[Token(Token = "0x40011BD")]
	[FieldOffset(Offset = "0x1BC")]
	public float backReach;

	[Token(Token = "0x40011BE")]
	[FieldOffset(Offset = "0x1C0")]
	public float hoverDelay;

	[Token(Token = "0x40011BF")]
	[FieldOffset(Offset = "0x1C4")]
	public float hoverSpeed;

	[Token(Token = "0x40011C0")]
	[FieldOffset(Offset = "0x1C8")]
	public float hoverBuzz;

	[Token(Token = "0x40011C1")]
	[FieldOffset(Offset = "0x1CC")]
	public float hoverLimit;

	[Token(Token = "0x40011C2")]
	public const int _0024SgHBmj = 0;

	[Token(Token = "0x40011C3")]
	[FieldOffset(Offset = "0x1D0")]
	public readonly Gun[] holsters;

	[Token(Token = "0x40011C4")]
	[FieldOffset(Offset = "0x1D8")]
	private float _0024qqedtD;

	[Token(Token = "0x40011C5")]
	[FieldOffset(Offset = "0x1DC")]
	private bool _0024OkKzvu;

	[Token(Token = "0x40011C6")]
	[FieldOffset(Offset = "0x1DD")]
	private bool _0024kAOLoP;

	[Token(Token = "0x40011C7")]
	[FieldOffset(Offset = "0x1E0")]
	private Rigidbody _0024vazTUM;

	[Token(Token = "0x40011C8")]
	[FieldOffset(Offset = "0x1E8")]
	public Transform bellyPouch;

	[Token(Token = "0x40011C9")]
	[FieldOffset(Offset = "0x1F0")]
	public Vector3 bellyOffset;

	[Token(Token = "0x40011CA")]
	[FieldOffset(Offset = "0x1FC")]
	public Vector3 bellyTurn;

	[Token(Token = "0x40011CB")]
	[FieldOffset(Offset = "0x208")]
	public float bellyReach;

	[Token(Token = "0x40011CC")]
	[FieldOffset(Offset = "0x210")]
	private Gun _0024fLoKiv;

	[Token(Token = "0x40011CD")]
	private const string _0024UbfkmO = "holster_drawn";

	[Token(Token = "0x40011CE")]
	private const string _0024ZUmCfN = "holster_back_used";

	[Token(Token = "0x40011CF")]
	[FieldOffset(Offset = "0x218")]
	private bool _0024mgeJrf;

	[Token(Token = "0x40011D0")]
	[FieldOffset(Offset = "0x21C")]
	public float grenadePouchRadius;

	[Token(Token = "0x40011D1")]
	[FieldOffset(Offset = "0x220")]
	public Vector3 grenadeHip;

	[Token(Token = "0x40011D2")]
	private static readonly Collider[] _0024jwYtwk;

	[Token(Token = "0x40011D3")]
	[FieldOffset(Offset = "0x230")]
	private Transform _0024KtSKNm;

	[Token(Token = "0x40011D4")]
	[FieldOffset(Offset = "0x238")]
	private Transform _0024AQqGDM;

	[Token(Token = "0x40011D5")]
	[FieldOffset(Offset = "0x240")]
	private Transform _0024aBBJfJ;

	[Token(Token = "0x40011D6")]
	[FieldOffset(Offset = "0x248")]
	private Transform _0024sLYDZg;

	[Token(Token = "0x40011D7")]
	[FieldOffset(Offset = "0x250")]
	private Vector3 _0024CVjtLD;

	[Token(Token = "0x40011D8")]
	[FieldOffset(Offset = "0x260")]
	private _0024ZSYPRu _0024hynEJu;

	[Token(Token = "0x40011D9")]
	[FieldOffset(Offset = "0x268")]
	private bool _0024FIkWzh;

	[Token(Token = "0x40011DA")]
	[FieldOffset(Offset = "0x26C")]
	private int _0024XkOzto;

	[CompilerGenerated]
	[Token(Token = "0x40011DB")]
	[FieldOffset(Offset = "0x270")]
	private int _0024PrIfcx;

	[Token(Token = "0x40011DC")]
	[FieldOffset(Offset = "0x274")]
	private float _0024REtIPr;

	[Token(Token = "0x40011DD")]
	[FieldOffset(Offset = "0x278")]
	private float _0024ZeFbnf;

	[Token(Token = "0x40011DE")]
	[FieldOffset(Offset = "0x280")]
	private string _0024mRSvQd;

	[Token(Token = "0x40011DF")]
	[FieldOffset(Offset = "0x288")]
	private int _0024KKsIfJ;

	[Token(Token = "0x40011E0")]
	[FieldOffset(Offset = "0x28C")]
	public float partSnap;

	[Token(Token = "0x40011E1")]
	[FieldOffset(Offset = "0x290")]
	public float sightReach;

	[Token(Token = "0x40011E2")]
	[FieldOffset(Offset = "0x294")]
	public float canWrist;

	[Token(Token = "0x40011E3")]
	public const float _0024uajplw = 2f;

	[Token(Token = "0x40011E4")]
	[FieldOffset(Offset = "0x298")]
	private _0024ZSYPRu _0024vRUaeC;

	[Token(Token = "0x40011E5")]
	[FieldOffset(Offset = "0x2A0")]
	private Transform _0024rMgyQk;

	[Token(Token = "0x40011E6")]
	[FieldOffset(Offset = "0x2A8")]
	private AudioSource _0024pdYuVU;

	[Token(Token = "0x40011E7")]
	[FieldOffset(Offset = "0x2B0")]
	private float _0024WKPJkU;

	[Token(Token = "0x40011E8")]
	[FieldOffset(Offset = "0x2B4")]
	private float _0024FUMKpk;

	[Token(Token = "0x40011E9")]
	private static AudioClip _0024Liylag;

	[Token(Token = "0x170001D6")]
	public static GunHands _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x19B71DC", Offset = "0x19B31DC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (GunHands)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000DD0")]
		[Address(RVA = "0x19B7234", Offset = "0x19B3234", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001D7")]
	public static bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0x19B729C", Offset = "0x19B329C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x19B72F4", Offset = "0x19B32F4", Length = "0x60")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x170001D8")]
	public static Vector3 _0024RNniif
	{
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0x19B7354", Offset = "0x19B3354", Length = "0x118")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			Vector3 result;
			if (!flag)
			{
				result = (Vector3)flag;
			}
			else
			{
				result = (Vector3)obj;
				// not recovered: Unmanaged memory load: [returnVal1 @ X0_v10 (UnityEngine.Vector3)+98]
				object obj4 = 0;
				if (obj4 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (Vector3)ex;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x170001D9")]
	public Vector3 _0024rBVOZE
	{
		[Token(Token = "0x6000DD8")]
		[Address(RVA = "0x19B7DA8", Offset = "0x19B3DA8", Length = "0xA4")]
		get
		{
			Vector3 vector = (Vector3)(bool)_0024PKkjdg;
			object obj = vector & 1;
			if (obj != null && (object)_0024PKkjdg == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			return vector;
		}
	}

	[Token(Token = "0x170001DA")]
	private float _0024RDPaOs
	{
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x19C04DC", Offset = "0x19BC4DC", Length = "0x24")]
		get
		{
			bool flag = Vehicles._0024RDPaOs;
			bool flag2 = !flag;
			float result = 1f;
			if (!flag2)
			{
				result = rideReach;
			}
			return result;
		}
	}

	[Token(Token = "0x170001DB")]
	private static Vector3 _0024yOjqiO
	{
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0x19C0500", Offset = "0x19BC500", Length = "0x90")]
		get
		{
			bool flag = Vehicles._0024RDPaOs;
			if (!flag)
			{
				return (Vector3)flag;
			}
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v41 @ X8_v10+98]
			object obj3 = 0;
			object obj4 = obj3;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v43 @ X8_v12+90]
				if ((nint)0 != 0)
				{
					return (Vector3)flag;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x170001DC")]
	public float _0024WGppCI
	{
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0x19C2144", Offset = "0x19BE144", Length = "0x8")]
		get
		{
			return _0024KmDVHW;
		}
	}

	[Token(Token = "0x170001DD")]
	public float _0024OrCBuW
	{
		[Token(Token = "0x6000DF1")]
		[Address(RVA = "0x19C48B4", Offset = "0x19C08B4", Length = "0x8")]
		get
		{
			return _0024qqedtD;
		}
	}

	[Token(Token = "0x170001DE")]
	public static bool _0024IVYkWz
	{
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0x19C15AC", Offset = "0x19BD5AC", Length = "0x1D8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X8_v7+8]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v145 @ X0_v12+98]
				object obj6 = 0;
				if ((bool)(UnityEngine.Object)obj6)
				{
					object obj7 = obj4;
					// not recovered: Unmanaged memory load: [v83 @ X0_v31+98]
					object obj8 = 0;
					object obj9 = obj8;
					if (obj8 == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					// not recovered: Unmanaged memory load: [v131 @ X8_v29+E0]
					bool flag = (nint)0 == 0;
					object obj10 = !flag;
					if (obj10 != null)
					{
						goto IL_001a;
					}
				}
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj11 = 0;
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v199 @ X0_v21+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v201 @ X8_v22+10]
				return (byte)((nint)0 >> 31) != 0;
			}
			goto IL_001a;
			IL_001a:
			return true;
		}
	}

	[Token(Token = "0x170001DF")]
	public int _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E37")]
		[Address(RVA = "0x19C8F9C", Offset = "0x19C4F9C", Length = "0x8")]
		get
		{
			return _0024PrIfcx;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E38")]
		[Address(RVA = "0x19C8FA4", Offset = "0x19C4FA4", Length = "0x8")]
		private set
		{
			_0024PrIfcx = value;
		}
	}

	[Token(Token = "0x170001E0")]
	public byte _0024eBNpgR
	{
		[Token(Token = "0x6000E39")]
		[Address(RVA = "0x19C8FAC", Offset = "0x19C4FAC", Length = "0x28")]
		get
		{
			_0024ZSYPRu obj = _0024hynEJu;
			if (_0024hynEJu != null)
			{
				bool flag = !_0024FIkWzh;
				byte result = (byte)(obj._0024hlTGix + 3);
				object obj2 = !flag;
				object obj3 = ~obj2;
				if (obj3 == null)
				{
					return result;
				}
				return (byte)(obj._0024hlTGix + 1);
			}
			return 0;
		}
	}

	[Token(Token = "0x170001E1")]
	private bool _0024vnTxuA
	{
		[Token(Token = "0x6000E3B")]
		[Address(RVA = "0x19C90EC", Offset = "0x19C50EC", Length = "0x1AC")]
		get
		{
			object obj15;
			if ((bool)_0024ldFdUo)
			{
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v124 @ X0_v13+98]
				object obj3 = 0;
				if ((bool)(UnityEngine.Object)obj3)
				{
					bool flag = _0024IVYkWz;
					bool flag2 = !flag;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						bool flag3 = Loadout._0024WGppCI;
						bool flag4 = !flag3;
						object obj5 = !flag4;
						if (obj5 == null)
						{
							bool flag5 = Traitors._0024RNniif;
							bool flag6 = !flag5;
							object obj6 = !flag6;
							if (obj6 == null)
							{
								// not recovered: Method not found @19A2EBC
								object obj8 = default;
								object obj7 = obj8 & 1;
								bool flag7 = obj7 == null;
								object obj9 = !flag7;
								if (obj9 == null)
								{
									bool flag8 = Drones._0024TuhcKq;
									bool flag9 = !flag8;
									object obj10 = !flag9;
									if (obj10 == null)
									{
										bool flag10 = Vehicles._0024RDPaOs;
										bool flag11 = !flag10;
										object obj11 = !flag11;
										if (obj11 == null)
										{
											// not recovered: Unmanaged memory load: [3CD48C0]
											object obj12 = 0;
											object obj13 = obj12;
											// not recovered: Unmanaged memory load: [v169 @ X8_v22+98]
											object obj14 = 0;
											if (obj14 == null)
											{
												bool flag12 = TeleportFade._0024ZMneaX;
												obj15 = (flag12 ? 1 : 0) ^ 1;
												goto IL_0211;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			obj15 = 0;
			goto IL_0211;
			IL_0211:
			return (byte)(obj15 & 1) != 0;
		}
	}

	[Token(Token = "0x170001E2")]
	public static AudioClip _0024lcpame
	{
		[Token(Token = "0x6000E4B")]
		[Address(RVA = "0x19CA34C", Offset = "0x19C634C", Length = "0xEC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v49 @ X9_v1+18]
			bool flag = (UnityEngine.Object)0;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD65E8]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD65E0]
				object obj6 = 0;
				// not recovered: Method not found @1FC30BC
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v89 @ X8_v10+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v89 @ X8_v10+98]
				object obj9 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
			}
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v83 @ X8_v6+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v86 @ X8_v7+18]
			return (AudioClip)0;
		}
	}

	[Token(Token = "0x170001E3")]
	private bool _0024FWzkhM
	{
		[Token(Token = "0x6000E4C")]
		[Address(RVA = "0x19C18A8", Offset = "0x19BD8A8", Length = "0x14C")]
		get
		{
			if (Loadout._0024WGppCI)
			{
				bool flag = _0024IVYkWz;
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj == null)
				{
					// not recovered: Unmanaged memory load: [3CD5540]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v57 @ X0_v13+98]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v117 @ X8_v11+14]
					bool flag3 = (nint)0 == 0;
					object obj5 = !flag3;
					if (obj5 == null)
					{
						bool flag4 = Drones._0024TuhcKq;
						bool flag5 = !flag4;
						object obj6 = !flag5;
						if (obj6 == null)
						{
							// not recovered: Unmanaged memory load: [3CD48C0]
							object obj7 = 0;
							object obj8 = obj7;
							// not recovered: Unmanaged memory load: [v132 @ X8_v17+98]
							object obj9 = 0;
							if (obj9 == null)
							{
								return grenadePouch;
							}
						}
					}
				}
			}
			return false;
		}
	}

	[Token(Token = "0x170001E4")]
	public byte _0024rmOuMZ
	{
		[Token(Token = "0x6000E4D")]
		[Address(RVA = "0x19CA438", Offset = "0x19C6438", Length = "0x60")]
		get
		{
			if (Loadout._0024WGppCI)
			{
				_0024ZSYPRu obj = _0024vRUaeC;
				object obj2;
				if (_0024vRUaeC != null)
				{
					int num = obj._0024hlTGix << 2;
					obj2 = num + 6;
				}
				else
				{
					obj2 = 2;
				}
				float unscaledTime = Time.unscaledTime;
				float num2 = unscaledTime - _0024WKPJkU;
				bool flag = num2 < 0f;
				return (byte)((obj2 | flag) ? 1 : 0);
			}
			return 0;
		}
	}

	[Token(Token = "0x6000DD4")]
	[Address(RVA = "0x19B746C", Offset = "0x19B346C", Length = "0x98")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000DD5")]
	[Address(RVA = "0x19B7504", Offset = "0x19B3504", Length = "0x5D8")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = this + 288;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj5 = 0;
		_0024jhbZwt = (Player)obj5;
		// not recovered: Method not found @1833880
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v96 @ X0_v9+98]
		object obj7 = 0;
		bool flag = (UnityEngine.Object)obj7;
		bool flag2 = !flag;
		string text = null;
		string text2;
		if (!flag2)
		{
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v124 @ X0_v114+98]
			object obj9 = 0;
			object obj10 = obj9;
			bool flag3 = obj9 == null;
			text2 = null;
			if (flag3)
			{
				goto IL_0d61;
			}
			// not recovered: Unmanaged memory load: [v128 @ X8_v65+28]
			text = (string)0;
		}
		object obj11 = this + 296;
		_0024PKkjdg = (GorillaBodyRig)(object)text;
		// not recovered: Method not found @1833880
		bool flag4 = _0024PKkjdg;
		bool flag5 = !flag4;
		object obj12 = !flag5;
		if (obj12 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5090]
			object obj13 = 0;
			text2 = (string)obj13;
			// not recovered: Method not found @1F3AAEC
			object obj14 = default;
			if (obj14 == null)
			{
				goto IL_0d61;
			}
			// not recovered: Unmanaged memory load: [v258 @ X0_v102+18]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v258 @ X0_v102+18]
				object obj15 = ~(nint)0;
				// not recovered: Unmanaged memory load: [v258 @ X0_v102+18]
				object obj16 = 0 & obj15;
				object obj17 = 0;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v258 @ X0_v102+18]
					if (0 == (nint)obj17)
					{
						break;
					}
					object obj18 = obj14 + obj17;
					// not recovered: Unmanaged memory load: [v171 @ X11_v3+20]
					text2 = (string)0;
					// not recovered: Unmanaged memory load: [v171 @ X11_v3+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v425 @ X1_v57 (System.String)+180]
						bool flag6 = (nint)0 == 0;
						object obj19 = !flag6;
						if (obj19 == null)
						{
							obj17++;
							if (obj16 != obj17)
							{
								continue;
							}
						}
						else
						{
							object obj20 = this + 296;
							// not recovered: Unmanaged memory load: [v171 @ X11_v3+20]
							_0024PKkjdg = (GorillaBodyRig)0;
							// not recovered: Method not found @1833880
						}
						goto IL_01bb;
					}
					goto IL_0d61;
				}
				goto IL_0d6f;
			}
		}
		goto IL_01bb;
		IL_01bb:
		if (!_0024jhbZwt)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6540]
		object obj21 = 0;
		_0024ZSYPRu[] array = hands;
		_0024ZSYPRu obj22 = new _0024ZSYPRu();
		bool flag7 = obj22 == null;
		text2 = null;
		object obj24;
		if (!flag7)
		{
			// not recovered: Unmanaged memory load: [A1C6E0]
			double num = 0.0;
			// not recovered: Unmanaged memory load: [A1C6E0]
			obj22._0024hlTGix = 0;
			Player player = _0024jhbZwt;
			bool flag8 = (object)_0024jhbZwt == null;
			text2 = null;
			if (!flag8)
			{
				object obj23 = obj22 + 24;
				obj23 = player.leftHandFollower;
				// not recovered: Method not found @1833880
				bool flag9 = _0024PKkjdg;
				bool flag10 = !flag9;
				text2 = null;
				if (flag10)
				{
					goto IL_037b;
				}
				GorillaBodyRig gorillaBodyRig = _0024PKkjdg;
				bool flag11 = (object)_0024PKkjdg == null;
				text2 = null;
				if (!flag11)
				{
					bool flag12 = gorillaBodyRig.leftController;
					bool flag13 = !flag12;
					text2 = null;
					if (flag13)
					{
						goto IL_037b;
					}
					bool flag14 = (object)_0024PKkjdg == null;
					text2 = null;
					if (!flag14)
					{
						obj24 = _0024PKkjdg + 56;
						goto IL_0e3d;
					}
				}
			}
		}
		goto IL_0d61;
		IL_037b:
		if ((object)_0024jhbZwt == null)
		{
			goto IL_0d61;
		}
		obj24 = _0024jhbZwt + 72;
		goto IL_0e3d;
		IL_0d51:
		_0024NKXjQr = true;
		return;
		IL_0efb:
		if ((bool)belt)
		{
			bool flag15 = (byte)(~(showPouches ? 1u : 0u)) != 0;
			object obj25 = !flag15;
			if (obj25 == null)
			{
				bool flag16 = (object)belt == null;
				object obj26 = 0;
				bool flag17 = false;
				double num = 10.0;
				text2 = null;
				if (!flag16)
				{
					// not recovered: Unmanaged memory load: [3CD5350]
					object obj27 = 0;
					flag17 = (byte)(int)obj27 != 0;
					// not recovered: Method not found @1E46280
					object obj28 = default;
					bool flag18 = obj28 == null;
					obj26 = 0;
					num = 10.0;
					text2 = (string)1;
					if (!flag18)
					{
						// not recovered: Unmanaged memory load: [v282 @ X0_v83+18]
						object obj29 = 0;
						// not recovered: Unmanaged memory load: [v282 @ X0_v83+18]
						if ((nint)0 < (nint)1)
						{
							goto IL_0d51;
						}
						object obj30 = obj28 + 32;
						object obj31 = 0;
						text2 = (string)1;
						while (true)
						{
							bool flag19 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
							object obj32 = !flag19;
							obj26 = 0;
							num = 10.0;
							if (obj32 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v256 @ X22_v7+v168 @ X21_v10*8]
							bool flag20 = (nint)0 == 0;
							obj26 = 0;
							num = 10.0;
							if (!flag20)
							{
								// not recovered: Unmanaged memory load: [v256 @ X22_v7+v168 @ X21_v10*8]
								((Renderer)0).enabled = false;
								// not recovered: Unmanaged memory load: [v282 @ X0_v83+18]
								obj29 = 0;
								obj31++;
								object obj33 = obj31;
								// not recovered: Unmanaged memory load: [v282 @ X0_v83+18]
								bool flag21 = (nint)obj33 < 0;
								flag17 = false;
								text2 = null;
								if (flag21)
								{
									continue;
								}
								goto IL_0d51;
							}
							goto IL_0d61;
						}
						goto IL_0d6f;
					}
				}
				goto IL_0d61;
			}
		}
		goto IL_0d51;
		IL_05e1:
		Player player2;
		object obj34 = player2 + 64;
		text2 = (string)obj34;
		_0024ZSYPRu obj36;
		object obj35 = obj36 + 32;
		obj35 = obj34;
		// not recovered: Method not found @1833880
		_0024ZSYPRu[] array2;
		IndexOutOfRangeException ex = default;
		if (hands != null)
		{
			nint num2 = (nint)array2;
			// not recovered: Unmanaged memory load: [v433 @ X8_v26 (Il2CppClass<$ZSYPRu[]>)+40]
			text2 = (string)0;
			// not recovered: Method not found @1833984
			if (ex == null)
			{
				goto IL_0d7d;
			}
			object obj37 = array2.Length & 0xFFFFFFFEL;
			if (obj37 == null)
			{
				goto IL_0d6f;
			}
			object obj38 = hands + 40;
			obj38 = obj36;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj39 = 0;
			object obj40 = default;
			GameObject gameObject = new GameObject((string)obj40);
			// not recovered: Unmanaged memory load: [3CD6548]
			obj40 = 0;
			text2 = (string)obj40;
			bool flag22 = (object)gameObject == null;
			bool flag17 = false;
			if (!flag22)
			{
				Transform transform = gameObject.transform;
				Transform parent = base.transform;
				bool flag23 = (object)transform == null;
				flag17 = false;
				text2 = null;
				if (!flag23)
				{
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Unmanaged memory load: [3CD4888]
					object obj41 = 0;
					// not recovered: Method not found @1E8AC94
					string text3 = default;
					_0024cKFhAx = (AudioSource)(object)text3;
					object obj42 = this + 304;
					// not recovered: Method not found @1833880
					bool flag24 = (object)_0024cKFhAx == null;
					object obj26 = 0;
					flag17 = false;
					text2 = text3;
					if (!flag24)
					{
						_0024cKFhAx.spatialBlend = 1f;
						bool flag25 = (object)_0024cKFhAx == null;
						obj26 = 0;
						flag17 = false;
						double num = 1.0;
						text2 = null;
						if (!flag25)
						{
							_0024cKFhAx.minDistance = 0.5f;
							bool flag26 = (object)_0024cKFhAx == null;
							obj26 = 0;
							flag17 = false;
							num = 0.5;
							text2 = null;
							if (!flag26)
							{
								_0024cKFhAx.maxDistance = 10f;
								bool flag27 = (object)_0024cKFhAx == null;
								obj26 = 0;
								flag17 = false;
								num = 10.0;
								text2 = null;
								if (!flag27)
								{
									_0024cKFhAx.playOnAwake = false;
									Camera main = Camera.main;
									bool flag28 = main;
									bool flag29 = !flag28;
									string text4 = null;
									if (!flag29)
									{
										Camera main2 = Camera.main;
										bool flag30 = (object)main2 == null;
										obj26 = 0;
										flag17 = false;
										num = 10.0;
										text2 = null;
										if (flag30)
										{
											goto IL_0d61;
										}
										Transform transform2 = main2.transform;
										text4 = (string)(object)transform2;
									}
									object obj43 = this + 320;
									_0024ldFdUo = (Transform)(object)text4;
									// not recovered: Method not found @1833880
									if ((bool)_0024ldFdUo)
									{
										bool flag31 = (object)_0024ldFdUo == null;
										obj26 = 0;
										flag17 = false;
										num = 10.0;
										text2 = null;
										if (flag31)
										{
											goto IL_0d61;
										}
										Vector3 eulerAngles = _0024ldFdUo.eulerAngles;
										float num3 = default;
										_0024KmDVHW = num3;
									}
									if (!_0024PKkjdg)
									{
										goto IL_0efb;
									}
									GorillaBodyRig gorillaBodyRig2 = _0024PKkjdg;
									bool flag32 = (object)_0024PKkjdg == null;
									obj26 = 0;
									flag17 = false;
									num = 10.0;
									text2 = null;
									if (!flag32)
									{
										bool flag33 = (object)gorillaBodyRig2.leftHand == null;
										obj26 = 0;
										flag17 = false;
										num = 10.0;
										text2 = null;
										if (!flag33)
										{
											Vector3 localPosition = gorillaBodyRig2.leftHand.localPosition;
											GorillaBodyRig gorillaBodyRig3 = _0024PKkjdg;
											_0024EiptgU = (Vector3)10.0;
											bool flag34 = (object)_0024PKkjdg == null;
											obj26 = 0;
											flag17 = false;
											num = 10.0;
											text2 = null;
											if (!flag34)
											{
												bool flag35 = (object)gorillaBodyRig3.rightHand == null;
												obj26 = 0;
												flag17 = false;
												num = 10.0;
												text2 = null;
												if (!flag35)
												{
													Vector3 localPosition2 = gorillaBodyRig3.rightHand.localPosition;
													_0024EIHROF = (Vector3)10.0;
													goto IL_0efb;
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
		goto IL_0d61;
		IL_05b8:
		player2 = _0024jhbZwt;
		if ((object)_0024jhbZwt != null)
		{
			goto IL_05e1;
		}
		goto IL_0d61;
		IL_0e3d:
		text2 = (string)obj24;
		object obj44 = obj22 + 32;
		obj44 = obj24;
		// not recovered: Method not found @1833880
		if (hands != null)
		{
			nint num4 = (nint)array;
			// not recovered: Unmanaged memory load: [v432 @ X8_v20 (Il2CppClass<$ZSYPRu[]>)+40]
			text2 = (string)0;
			// not recovered: Method not found @1833984
			if (ex == null)
			{
				goto IL_0d7d;
			}
			if (array.Length == 0)
			{
				goto IL_0d6f;
			}
			object obj45 = hands + 32;
			obj45 = obj22;
			// not recovered: Method not found @1833880
			array2 = hands;
			obj36 = new _0024ZSYPRu();
			bool flag36 = obj36 == null;
			text2 = null;
			if (!flag36)
			{
				// not recovered: Unmanaged memory load: [A1D010]
				double num = 0.0;
				// not recovered: Unmanaged memory load: [A1D010]
				obj36._0024hlTGix = 0;
				Player player3 = _0024jhbZwt;
				bool flag37 = (object)_0024jhbZwt == null;
				text2 = null;
				if (!flag37)
				{
					object obj46 = obj36 + 24;
					obj46 = player3.rightHandFollower;
					// not recovered: Method not found @1833880
					bool flag38 = _0024PKkjdg;
					bool flag39 = !flag38;
					text2 = null;
					if (flag39)
					{
						goto IL_05b8;
					}
					GorillaBodyRig gorillaBodyRig4 = _0024PKkjdg;
					bool flag40 = (object)_0024PKkjdg == null;
					text2 = null;
					if (!flag40)
					{
						bool flag41 = gorillaBodyRig4.rightController;
						bool flag42 = !flag41;
						text2 = null;
						if (flag42)
						{
							goto IL_05b8;
						}
						player2 = (Player)(object)_0024PKkjdg;
						bool flag43 = (object)_0024PKkjdg == null;
						object obj47 = !flag43;
						if (obj47 != null)
						{
							goto IL_05e1;
						}
						text2 = null;
					}
				}
			}
		}
		goto IL_0d61;
		IL_0d61:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0d6f;
		IL_0d7d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0d6f:
		ex = new IndexOutOfRangeException();
		goto IL_0d7d;
	}

	[Token(Token = "0x6000DD6")]
	[Address(RVA = "0x19B7ADC", Offset = "0x19B3ADC", Length = "0x244")]
	public void _0024EBqgRg(GorillaBodyRig _1)
	{
		object obj4 = default;
		if ((bool)_0024PKkjdg)
		{
			GorillaBodyRig gorillaBodyRig = _0024PKkjdg;
			if ((object)_0024PKkjdg != null && (object)gorillaBodyRig.leftHand != null)
			{
				gorillaBodyRig.leftHand.localPosition = _0024EiptgU;
				GorillaBodyRig gorillaBodyRig2 = _0024PKkjdg;
				if ((object)_0024PKkjdg != null && (object)gorillaBodyRig2.rightHand != null)
				{
					gorillaBodyRig2.rightHand.localPosition = _0024EIHROF;
					GorillaBodyRig gorillaBodyRig3 = _0024PKkjdg;
					if ((object)_0024PKkjdg != null)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj = 0;
						object obj2 = obj;
						// not recovered: Unmanaged memory load: [v144 @ X8_v26+98]
						object obj3 = 0;
						gorillaBodyRig3.leftHoldOffset = (Vector3)obj3;
						// not recovered: Unmanaged memory load: [v93 @ X10_v4+8]
						_ = 0;
						if ((object)_0024PKkjdg != null)
						{
							// not recovered: Unmanaged memory load: [v144 @ X8_v26+98]
							obj4 = 0;
							object obj5 = _0024PKkjdg + 524;
							obj5 = obj4;
							// not recovered: Unmanaged memory load: [v74 @ X8_v27+8]
							_ = 0;
							goto IL_052b;
						}
					}
				}
			}
			goto IL_0511;
		}
		goto IL_052b;
		IL_0511:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_052b:
		object obj6 = this + 296;
		_0024PKkjdg = _1;
		// not recovered: Method not found @1833880
		if (!_0024PKkjdg)
		{
			return;
		}
		GorillaBodyRig gorillaBodyRig4 = _0024PKkjdg;
		_0024ZSYPRu[] array2;
		Player player;
		if ((object)_0024PKkjdg != null && (object)gorillaBodyRig4.leftHand != null)
		{
			Vector3 localPosition = gorillaBodyRig4.leftHand.localPosition;
			GorillaBodyRig gorillaBodyRig5 = _0024PKkjdg;
			_0024EiptgU = (Vector3)obj4;
			// not recovered: Unmanaged memory load: [v74 @ X8_v27+8]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+15C]
			_ = 0;
			if ((object)_0024PKkjdg != null && (object)gorillaBodyRig5.rightHand != null)
			{
				Vector3 localPosition2 = gorillaBodyRig5.rightHand.localPosition;
				_0024EIHROF = (Vector3)obj4;
				// not recovered: Unmanaged memory load: [v74 @ X8_v27+8]
				_ = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+15C]
				_ = 0;
				if (!_0024jhbZwt)
				{
					return;
				}
				_0024ZSYPRu[] array = hands;
				if (hands != null)
				{
					if (array[0] == null)
					{
						return;
					}
					GorillaBodyRig gorillaBodyRig6 = _0024PKkjdg;
					if ((object)_0024PKkjdg != null)
					{
						object obj7;
						if ((bool)gorillaBodyRig6.leftController)
						{
							if ((object)_0024PKkjdg == null)
							{
								goto IL_0511;
							}
							obj7 = _0024PKkjdg + 56;
						}
						else
						{
							if ((object)_0024jhbZwt == null)
							{
								goto IL_0511;
							}
							obj7 = _0024jhbZwt + 72;
						}
						object obj8 = array[0] + 32;
						obj8 = obj7;
						// not recovered: Method not found @1833880
						array2 = hands;
						if (hands != null)
						{
							GorillaBodyRig gorillaBodyRig7 = _0024PKkjdg;
							if ((object)_0024PKkjdg != null)
							{
								if ((bool)gorillaBodyRig7.rightController)
								{
									bool flag = (object)_0024PKkjdg == null;
									object obj9 = !flag;
									player = (Player)(object)_0024PKkjdg;
									if (obj9 != null)
									{
										goto IL_04b1;
									}
								}
								else
								{
									player = _0024jhbZwt;
									if ((object)_0024jhbZwt != null)
									{
										goto IL_04b1;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0511;
		IL_04b1:
		object obj10 = player + 64;
		if (array2[1] != null)
		{
			object obj11 = array2[1] + 32;
			obj11 = obj10;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_0511;
	}

	[Token(Token = "0x6000DD7")]
	[Address(RVA = "0x19B7D20", Offset = "0x19B3D20", Length = "0x88")]
	public static void _0024HuNPDX(int _1, float _2, float _3)
	{
		bool flag = _1 < 1;
		object obj = !flag;
		object obj2 = _1 - 1;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		if (obj4 != null)
		{
			return;
		}
		bool flag3 = _1 == 0;
		object obj5 = !flag3;
		object obj6 = ~obj5;
		XRNode node = ((obj6 != null) ? XRNode.LeftHand : XRNode.RightHand);
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
		InputDevice inputDevice = default;
		if (!inputDevice.isValid)
		{
			return;
		}
		bool flag4 = _2 < 0f;
		float amplitude = 0f;
		if (!flag4)
		{
			bool flag5 = !((double)_2 > 1.0);
			amplitude = _2;
			if (!flag5)
			{
				amplitude = 1f;
			}
		}
		bool flag6 = inputDevice.SendHapticImpulse(0u, amplitude, _3);
	}

	[Token(Token = "0x6000DD9")]
	[Address(RVA = "0x19B7E4C", Offset = "0x19B3E4C", Length = "0x118")]
	public Vector3 _0024edQxcJ(_0024ZSYPRu _1)
	{
		object obj;
		if ((bool)_0024PKkjdg)
		{
			if ((object)_0024PKkjdg == null)
			{
				goto IL_0115;
			}
			obj = _0024PKkjdg + 432;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v69 @ X8_v8+98]
			obj = 0;
		}
		if (_1 != null && (object)_1._0024ThVkQD != null)
		{
			Vector3 position = _1._0024ThVkQD.position;
			if ((object)_1._0024MFsFaP != null)
			{
				Quaternion rotation = _1._0024MFsFaP.rotation;
				Quaternion quaternion = default;
				return quaternion * (Vector3)obj;
			}
		}
		goto IL_0115;
		IL_0115:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000DDA")]
	[Address(RVA = "0x19B7F64", Offset = "0x19B3F64", Length = "0x198")]
	public Quaternion _0024RwQrvr(_0024ZSYPRu _1)
	{
		if ((bool)_0024PKkjdg)
		{
			if (_1 == null)
			{
				goto IL_0108;
			}
			if (_1._0024hlTGix != 0)
			{
				if ((object)_0024PKkjdg == null)
				{
					goto IL_0108;
				}
			}
			else if ((object)_0024PKkjdg == null)
			{
				goto IL_0108;
			}
		}
		else if (_1 == null)
		{
			goto IL_0108;
		}
		if ((object)_1._0024MFsFaP != null)
		{
			Quaternion rotation = _1._0024MFsFaP.rotation;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			Vector3 euler = default;
			return Quaternion.Internal_FromEulerRad(in euler);
		}
		goto IL_0108;
		IL_0108:
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
	}

	[Token(Token = "0x6000DDB")]
	[Address(RVA = "0x19B80FC", Offset = "0x19B40FC", Length = "0xC0")]
	private void Update()
	{
		if (~(_0024NKXjQr ? 1u : 0u) == 0 && (bool)_0024PKkjdg)
		{
			GorillaBodyRig gorillaBodyRig = _0024PKkjdg;
			gorillaBodyRig.leftHand.localPosition = _0024EiptgU;
			GorillaBodyRig gorillaBodyRig2 = _0024PKkjdg;
			gorillaBodyRig2.rightHand.localPosition = _0024EIHROF;
		}
	}

	[Token(Token = "0x6000DDC")]
	[Address(RVA = "0x19B81BC", Offset = "0x19B41BC", Length = "0x6B4")]
	private void LateUpdate()
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		// not recovered: Unmanaged memory load: [A1DF14]
		float num = 0f;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		_0024cKjkaC(deltaTime);
		_0024KOyVpe(deltaTime);
		_0024TbAKCg(deltaTime);
		_0024ZSYPRu[] array = hands;
		if (hands == null)
		{
			goto IL_0e1a;
		}
		object obj = array.Length;
		object obj2 = 66646016;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj3 = 0;
		object obj5;
		object obj6;
		nint num2;
		object obj22 = default;
		if (array.Length >= 1)
		{
			object obj4 = 0;
			obj5 = 0;
			obj6 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj7 = !flag;
				if (obj7 != null)
				{
					break;
				}
				object obj8 = (object)hands + obj4;
				// not recovered: Unmanaged memory load: [v479 @ X8_v55+20]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v479 @ X8_v55+20]
				if ((nint)0 != 0)
				{
					bool flag2 = obj6 == null;
					object obj10 = !flag2;
					if (obj10 == null)
					{
						obj6 = 1;
					}
					// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
					bool flag3 = (UnityEngine.Object)0;
					bool flag4 = !flag3;
					num2 = unchecked((nint)null);
					if (flag4)
					{
						goto IL_02c1;
					}
					// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
					if ((nint)0 != 0)
					{
						bool flag5 = obj5 == null;
						object obj12 = !flag5;
						if (obj12 == null)
						{
							obj5 = 1;
						}
						object obj13 = obj3;
						// not recovered: Unmanaged memory load: [v449 @ X0_v91+98]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v480 @ X8_v59+218]
						bool flag6 = (nint)0 == 0;
						object obj15 = !flag6;
						// not recovered: Unmanaged memory load: [v855 @ X8_v63+8]
						bool flag7 = (nint)0 == 0;
						object obj16 = !flag7;
						bool flag8 = obj15 == obj16;
						num2 = unchecked((nint)null);
						if (flag8)
						{
							goto IL_02c1;
						}
						// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v449 @ X0_v91+98]
							object obj18 = 0;
							// not recovered: Unmanaged memory load: [v990 @ X8_v68+8]
							_ = 0;
							// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v449 @ X0_v91+98]
								object obj19 = 0;
								// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v1055 @ X8_v72+8]
								((Gun)num3)._0024lMBnxl(_1: false);
								object obj20 = obj3;
								// not recovered: Unmanaged memory load: [v710 @ X0_v95+98]
								object obj21 = 0;
								// not recovered: Unmanaged memory load: [v1087 @ X8_v75+8]
								bool flag9 = (nint)0 == 0;
								// not recovered: Unmanaged memory load: [v1055 @ X8_v72+8]
								num2 = 0;
								obj22 = 0;
								if (!flag9)
								{
									// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
									Gun gun = (Gun)0;
									// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
									if ((nint)0 == 0)
									{
										goto IL_0e1a;
									}
									bool flag10 = (byte)(~(gun._0024CyNfqD ? 1u : 0u)) != 0;
									// not recovered: Unmanaged memory load: [v1055 @ X8_v72+8]
									num2 = 0;
									obj22 = 0;
									if (!flag10)
									{
										// not recovered: Unmanaged memory load: [v292 @ X29_v8+38]
										((Gun)0)._0024ZLzpCp();
										num2 = unchecked((nint)null);
										obj22 = 0;
									}
								}
								goto IL_02c1;
							}
						}
					}
				}
				goto IL_0e1a;
				IL_02c1:
				obj = array.Length;
				obj4++;
				if ((nint)obj4 < array.Length)
				{
					continue;
				}
				goto IL_02f7;
			}
			goto IL_0e28;
		}
		object obj23 = 0;
		IntPtr intPtr = default;
		num2 = intPtr;
		object obj24 = obj22;
		obj6 = 0;
		goto IL_0379;
		IL_0e13:
		_0024LsFGmh();
		return;
		IL_02f7:
		bool flag11 = obj5 == null;
		object obj25 = !flag11;
		obj24 = obj22;
		if (obj25 == null)
		{
			obj23 = obj6;
			num2 = num2;
			obj24 = obj22;
			obj6 = obj23;
		}
		goto IL_0379;
		IL_0c9e:
		_0024ZSYPRu[] array2 = hands;
		if (hands == null)
		{
			goto IL_0e1a;
		}
		if (array2.Length < 1)
		{
			goto IL_0e13;
		}
		object obj26 = array2.Length & 0xFFFFFFFFL;
		object obj27 = hands + 32;
		object obj28 = 0;
		GunHands gunHands = this;
		_0024ZSYPRu obj30;
		while (true)
		{
			bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
			object obj29 = !flag12;
			if (obj29 != null)
			{
				break;
			}
			GunHands gunHands2 = gunHands;
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			gunHands2._0024wISNjj((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024EqAWph((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024setoaH((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024GmypeF((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024PNZwtP((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024yAhoOv((_0024ZSYPRu)0, deltaTime);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024bIESdY((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			_0024vlqzCv((_0024ZSYPRu)0);
			obj26 = array2.Length;
			obj28++;
			bool flag13 = (nint)obj28 < array2.Length;
			// not recovered: Unmanaged memory load: [v516 @ X23_v9+v536 @ X22_v12*8]
			obj30 = (_0024ZSYPRu)0;
			gunHands = this;
			if (flag13)
			{
				continue;
			}
			goto IL_0e13;
		}
		goto IL_0e28;
		IL_0a2d:
		_0024ZSYPRu[] array3 = hands;
		if (hands == null)
		{
			goto IL_0e1a;
		}
		object obj31 = array3.Length;
		if (array3.Length < 1)
		{
			goto IL_0bb7;
		}
		_0024ZSYPRu obj32 = obj30;
		object obj33 = 0;
		_0024ZSYPRu obj37;
		while (true)
		{
			bool flag14 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31);
			object obj34 = !flag14;
			if (obj34 != null)
			{
				break;
			}
			object obj35 = (object)hands + obj33;
			// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
			_0024ZSYPRu obj36 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
			if ((nint)0 != 0)
			{
				bool flag15 = (byte)(~(obj36._0024pOQedw ? 1u : 0u)) != 0;
				GunHands gunHands3 = (GunHands)(object)obj37;
				if (!flag15)
				{
					// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
					_0024nLnkyX((_0024ZSYPRu)0);
					// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
					obj32 = (_0024ZSYPRu)0;
					gunHands3 = this;
				}
				bool flag16 = (byte)(~(obj36._0024MKQlql ? 1u : 0u)) != 0;
				obj37 = (_0024ZSYPRu)(object)gunHands3;
				if (!flag16)
				{
					// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
					_0024zHiaBc((_0024ZSYPRu)0);
					// not recovered: Unmanaged memory load: [v491 @ X8_v30+20]
					obj32 = (_0024ZSYPRu)0;
					obj37 = (_0024ZSYPRu)(object)this;
				}
				obj31 = array3.Length;
				obj33++;
				bool flag17 = (nint)obj33 < array3.Length;
				obj30 = obj32;
				if (flag17)
				{
					continue;
				}
				goto IL_0bb7;
			}
			goto IL_0e1a;
		}
		goto IL_0e28;
		IL_0bb7:
		_0024nikPTM();
		_0024MlFHEe();
		_0024ZSYPRu[] array4 = hands;
		if (hands == null)
		{
			goto IL_0e1a;
		}
		if (array4.Length < 1)
		{
			goto IL_0c9e;
		}
		object obj38 = array4.Length & 0xFFFFFFFFL;
		object obj39 = hands + 32;
		object obj40 = 0;
		while (true)
		{
			bool flag18 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38);
			object obj41 = !flag18;
			if (obj41 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v535 @ X22_v14+v514 @ X21_v12*8]
			obj30 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v535 @ X22_v14+v514 @ X21_v12*8]
			_0024eeSHRw((_0024ZSYPRu)0, deltaTime);
			obj38 = array4.Length;
			obj40++;
			if ((nint)obj40 < array4.Length)
			{
				continue;
			}
			goto IL_0c9e;
		}
		goto IL_0e28;
		IL_0379:
		// not recovered: Unmanaged memory load: [v219 @ X22_v4+4A0]
		bool flag19 = (nint)0 == 0;
		object obj42 = !flag19;
		if (obj42 == null)
		{
			_ = 1;
		}
		obj37 = (_0024ZSYPRu)obj3;
		// not recovered: Unmanaged memory load: [v458 @ X0_v30 (GunHands+$ZSYPRu)+98]
		object obj43 = 0;
		_0024ZSYPRu[] array5 = hands;
		// not recovered: Unmanaged memory load: [v631 @ X8_v12+8]
		if ((nint)0 != 0)
		{
			if (hands == null)
			{
				goto IL_0e1a;
			}
			object obj44 = array5.Length;
			if (array5.Length < 1)
			{
				goto IL_0792;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj45 = 0;
			Vector3 vector2 = default;
			Vector3 vector = vector2;
			object obj47 = default;
			object obj46 = obj47;
			object obj48 = 0;
			float num4 = num;
			float num5 = deltaTime;
			while (true)
			{
				bool flag20 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj48) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44);
				object obj49 = !flag20;
				if (obj49 != null)
				{
					break;
				}
				object obj50 = (object)array5 + obj48;
				// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
				_0024ZSYPRu obj51 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
					object obj52 = (nint)0 + (nint)104;
					bool flag21 = obj6 == null;
					object obj53 = !flag21;
					if (obj53 == null)
					{
						obj6 = 1;
					}
					if ((bool)(UnityEngine.Object)obj52)
					{
						if (obj52 == null)
						{
							goto IL_0e1a;
						}
						GameObject obj54 = ((Component)obj52).gameObject;
						UnityEngine.Object.Destroy(obj54);
						obj52 = 0;
						// not recovered: Method not found @1833880
					}
					// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
					object obj55 = (nint)0 + (nint)64;
					if ((bool)(UnityEngine.Object)obj55)
					{
						object obj56 = obj55;
						if (obj55 == null)
						{
							goto IL_0e1a;
						}
						_ = 4294967295L;
						obj55 = 0;
						// not recovered: Method not found @1833880
					}
					// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
					object obj57 = (nint)0 + (nint)72;
					bool flag22 = (UnityEngine.Object)obj57;
					bool flag23 = !flag22;
					GunHands gunHands4 = (GunHands)flag22;
					if (!flag23)
					{
						if (obj57 == null)
						{
							goto IL_0e1a;
						}
						((Gun)obj57)._0024SNxNgT();
						obj57 = 0;
						// not recovered: Method not found @1833880
					}
					// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
					gunHands4._0024oIPYkI((_0024ZSYPRu)0);
					bool flag24 = obj51._0024iQuVTs;
					bool flag25 = !flag24;
					_0024ZSYPRu obj58 = null;
					GunHands gunHands5 = (GunHands)flag24;
					if (!flag25)
					{
						// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
						_0024JtVfEr((_0024ZSYPRu)0);
						// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
						obj58 = (_0024ZSYPRu)0;
						gunHands5 = this;
					}
					bool flag26 = (byte)(~(obj51._0024ctturm ? 1u : 0u)) != 0;
					num2 = (nint)obj58;
					if (!flag26)
					{
						object obj59 = obj45;
						// not recovered: Unmanaged memory load: [v1088 @ X8_v47+98]
						object obj60 = 0;
						// not recovered: Unmanaged memory load: [v1091 @ X8_v48+4]
						num4 = 0f;
						// not recovered: Unmanaged memory load: [v1091 @ X8_v48+8]
						obj46 = 0;
						// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
						_0024uhlGDY((_0024ZSYPRu)0, (Vector3)obj60, (Vector3)obj60);
						vector = (Vector3)obj60;
						// not recovered: Unmanaged memory load: [v485 @ X8_v41+20]
						num2 = 0;
						num5 = (float)obj60;
						gunHands5 = this;
					}
					obj44 = array5.Length;
					obj48++;
					bool flag27 = (nint)obj48 < array5.Length;
					num = num4;
					obj37 = (_0024ZSYPRu)(object)gunHands5;
					if (flag27)
					{
						continue;
					}
					goto IL_0792;
				}
				goto IL_0e1a;
			}
			goto IL_0e28;
		}
		goto IL_0f44;
		IL_0f44:
		if (array5 == null)
		{
			goto IL_0e1a;
		}
		object obj61 = array5.Length;
		bool flag28 = array5.Length < 1;
		obj30 = (_0024ZSYPRu)num2;
		if (flag28)
		{
			goto IL_0a2d;
		}
		object obj62 = array5 + 32;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj63 = 0;
		GunHands gunHands6 = (GunHands)(object)obj37;
		object obj70 = default;
		while (true)
		{
			bool flag29 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj63) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj61);
			object obj64 = !flag29;
			if (obj64 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
			_0024ZSYPRu obj65 = (_0024ZSYPRu)0;
			GunHands gunHands7 = gunHands6;
			// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
			gunHands7._0024obUygj((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
			Vector3 vector3 = _0024edQxcJ((_0024ZSYPRu)0);
			// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
			if ((nint)0 != 0)
			{
				obj65._0024qEJIHU = (Vector3)deltaTime;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				object obj66 = (nint)0 + (nint)260;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				Quaternion quaternion = _0024RwQrvr((_0024ZSYPRu)0);
				object obj67 = obj66 - obj65._0024reADzt;
				obj65._0024vrBHiy = (Quaternion)deltaTime;
				// not recovered: Unmanaged memory load: [v497 @ X20_v18 (GunHands+$ZSYPRu)+10C]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v497 @ X20_v18 (GunHands+$ZSYPRu)+118]
				object obj68 = num6 - 0;
				// not recovered: Unmanaged memory load: [v753 @ X23_v11+8]
				_ = 0;
				object obj69 = obj67 / obj70;
				obj65._0024reADzt = (Vector3)obj66;
				float num7 = (float)obj68 / deltaTime;
				// not recovered: Unmanaged memory load: [v753 @ X23_v11+18]
				object obj71 = obj69 - 0;
				object obj72 = obj71 * 63;
				// not recovered: Unmanaged memory load: [v753 @ X23_v11+18]
				object obj73 = 0 + obj72;
				float num8 = num7;
				// not recovered: Unmanaged memory load: [v497 @ X20_v18 (GunHands+$ZSYPRu)+124]
				float num9 = num8 - 0f;
				float num10 = num9 * 0.5f;
				// not recovered: Unmanaged memory load: [v497 @ X20_v18 (GunHands+$ZSYPRu)+124]
				num = 0f + num10;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				_0024OjoQYv((_0024ZSYPRu)0, deltaTime);
				obj61 = array5.Length;
				obj63++;
				bool flag30 = (nint)obj63 < array5.Length;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				obj30 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				obj37 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v426 @ X22_v18+v287 @ X21_v15*8]
				gunHands6 = (GunHands)0;
				if (flag30)
				{
					continue;
				}
				goto IL_0a2d;
			}
			goto IL_0e1a;
		}
		goto IL_0e28;
		IL_0792:
		array5 = hands;
		goto IL_0f44;
		IL_0e1a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0e28;
		IL_0e28:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DDF")]
	[Address(RVA = "0x19B8870", Offset = "0x19B4870", Length = "0x35C")]
	private void _0024cKjkaC(float _1)
	{
		if (!_0024jhbZwt)
		{
			return;
		}
		Transform transform = _0024jhbZwt.transform;
		Vector3 position = transform.position;
		float num = _1 - (float)_0024zKOvar;
		// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+164]
		object obj2 = default;
		object obj = obj2 - 0;
		float num2 = num / _1;
		// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+168]
		object obj4 = default;
		object obj3 = obj4 - 0;
		float num3 = (float)obj / _1;
		float num4 = num2 * num2;
		_0024YMbsPP = (Vector3)num2;
		float num5 = (float)obj3 / _1;
		float num6 = num3 * num3;
		float num7 = num4 + num6;
		float num8 = num5 * num5;
		float num9 = num7 + num8;
		if (num9 > 1.1639849E+09f)
		{
			object obj5 = this + 372;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v382 @ X8_v25+98]
			object obj8 = 0;
			num2 = (float)obj8;
			// not recovered: Unmanaged memory load: [v383 @ X8_v26+8]
			num3 = 0f;
			obj5 = obj8;
			// not recovered: Unmanaged memory load: [v383 @ X8_v26+8]
			_ = 0;
		}
		Vector3 position2 = transform.position;
		_0024zKOvar = (Vector3)num2;
		float num10 = _0024odnYlF(transform);
		bool flag = Vehicles._0024RDPaOs;
		bool flag2 = !flag;
		float num11 = num10;
		float num15;
		if (!flag2)
		{
			bool flag3 = (byte)(~(_0024Oxxxfn ? 1u : 0u)) != 0;
			num11 = num10;
			if (!flag3)
			{
				float num12 = num10 - _0024vmyhHc;
				num5 = num12 / 1.13587E+09f;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				float num13 = num5 * 1.13587E+09f;
				float num14 = num12 - num13;
				bool flag4 = num14 < 0f;
				num15 = 0f;
				if (!flag4)
				{
					bool flag5 = num14 > 1.13587E+09f;
					float num16 = 1.13587E+09f;
					if (!flag5)
					{
						bool flag6 = !(num14 > 1.1274813E+09f);
						num16 = num14;
						num15 = num14;
						if (flag6)
						{
							goto IL_0572;
						}
					}
					num15 = num16 + 3.2833536E+09f;
				}
				goto IL_0572;
			}
		}
		goto IL_02f9;
		IL_0572:
		num11 = num15 + _0024KmDVHW;
		num3 = num15 + _0024qqedtD;
		_0024KmDVHW = num11;
		_0024qqedtD = num3;
		if ((bool)_0024PKkjdg)
		{
			_0024PKkjdg._0024cldPwn(num15);
		}
		goto IL_02f9;
		IL_02f9:
		bool flag7 = Vehicles._0024RDPaOs;
		_0024ZSYPRu[] array = hands;
		_0024vmyhHc = num10;
		_0024Oxxxfn = flag7;
		if (array.Length < 1)
		{
			return;
		}
		object obj9 = array.Length & 0xFFFFFFFFL;
		object obj10 = array + 32;
		object obj11 = 0;
		while (true)
		{
			bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
			object obj12 = !flag8;
			if (obj12 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v97 @ X24_v4+v221 @ X23_v5*8]
			_0024ZSYPRu obj13 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v97 @ X24_v4+v221 @ X23_v5*8]
			Transform transform2 = _0024pmxWmr((_0024ZSYPRu)0);
			if ((bool)transform2)
			{
				bool flag9 = transform2 != obj13._0024sHvKvU;
				bool flag10 = !flag9;
				object obj14 = !flag10;
				if (obj14 == null)
				{
					Vector3 vector = transform.TransformPoint(obj13._0024vcDYkx);
					Quaternion rotation = transform.rotation;
					float num17 = num9 * (float)obj13._0024UkJxAf;
					Vector3 vector2 = obj13._0024vcDYkx;
					// not recovered: Unmanaged memory load: [v179 @ X21_v6 (GunHands+$ZSYPRu)+E0]
					object obj15 = vector2 * 0;
					float num18 = (float)obj15 + num17;
					// not recovered: Unmanaged memory load: [v179 @ X21_v6 (GunHands+$ZSYPRu)+CC]
					float num19 = 0f;
					// not recovered: Unmanaged memory load: [v179 @ X21_v6 (GunHands+$ZSYPRu)+DC]
					float num20 = num19 * 0f;
					// not recovered: Unmanaged memory load: [v179 @ X21_v6 (GunHands+$ZSYPRu)+D0]
					float num21 = 0f;
					// not recovered: Unmanaged memory load: [v179 @ X21_v6 (GunHands+$ZSYPRu)+D8]
					float num22 = num21 * 0f;
					float num23 = num18 + num20;
					Quaternion rotation2 = (Quaternion)(num23 - num22);
					transform2.SetPositionAndRotation(obj13._0024vcDYkx, rotation2);
				}
			}
			obj9 = array.Length;
			obj11++;
			if ((nint)obj11 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000DE0")]
	[Address(RVA = "0x19C06D4", Offset = "0x19BC6D4", Length = "0xA0")]
	private static Transform _0024pmxWmr(_0024ZSYPRu _1)
	{
		Component component;
		if ((bool)_1._0024wSjgHQ)
		{
			component = _1._0024wSjgHQ;
		}
		else
		{
			if (!_1._0024zsIrrk)
			{
				return null;
			}
			component = _1._0024zsIrrk;
			bool flag = (object)_1._0024zsIrrk == null;
			object obj = !flag;
			if (obj == null)
			{
				throw new NullReferenceException();
			}
		}
		return component.transform;
	}

	[Token(Token = "0x6000DE1")]
	[Address(RVA = "0x19C02B0", Offset = "0x19BC2B0", Length = "0x22C")]
	private void _0024LsFGmh()
	{
		if (!_0024jhbZwt)
		{
			return;
		}
		if ((object)_0024jhbZwt != null)
		{
			Transform transform = _0024jhbZwt.transform;
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj = array.Length;
				if (array.Length < 1)
				{
					return;
				}
				object obj2 = 0;
				object obj3 = 0;
				Vector3 vector = default;
				object obj9 = default;
				object obj10 = default;
				Vector3 vector2 = default;
				Quaternion rotation2 = default;
				object obj12 = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
					object obj4 = !flag;
					if (obj4 != null)
					{
						break;
					}
					object obj5 = (object)hands + obj2;
					// not recovered: Unmanaged memory load: [v400 @ X8_v9+20]
					_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
					bool flag2 = obj3 == null;
					object obj7 = !flag2;
					if (obj7 == null)
					{
						obj3 = 1;
					}
					// not recovered: Unmanaged memory load: [v400 @ X8_v9+20]
					Transform transform2 = _0024pmxWmr((_0024ZSYPRu)0);
					// not recovered: Unmanaged memory load: [v400 @ X8_v9+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v400 @ X8_v9+20]
						object obj8 = (nint)0 + (nint)232;
						obj8 = transform2;
						// not recovered: Method not found @1833880
						bool flag3 = (UnityEngine.Object)obj8;
						bool flag4 = !flag3;
						vector = vector;
						obj9 = obj9;
						obj10 = obj10;
						vector2 = vector2;
						if (flag4)
						{
							goto IL_03d6;
						}
						if (obj8 != null)
						{
							Vector3 position = ((Transform)obj8).position;
							if ((object)transform != null)
							{
								Vector3 vector3 = transform.InverseTransformPoint(vector);
								obj6._0024vcDYkx = vector;
								Quaternion rotation = transform.rotation;
								Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
								if ((object)obj6._0024sHvKvU != null)
								{
									Quaternion rotation3 = obj6._0024sHvKvU.rotation;
									// not recovered: Not implemented instruction: "Instruction TRN2 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									object obj11 = vector * obj12;
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
									object obj13 = obj9 * vector;
									// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									obj9 = vector * obj9;
									object obj14 = obj11 + obj13;
									// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
									object obj15 = obj11 - obj13;
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									object obj16 = obj14 + obj9;
									obj10 = obj15 - obj9;
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									object obj17 = obj9 * vector;
									vector = (Vector3)(obj6._0024UkJxAf = (Quaternion)(obj16 - obj17));
									vector2 = vector;
									rotation2 = (Quaternion)vector;
									goto IL_03d6;
								}
							}
						}
					}
					goto IL_0382;
					IL_03d6:
					obj = array.Length;
					obj2++;
					if ((nint)obj2 >= array.Length)
					{
						return;
					}
				}
				goto IL_0390;
			}
		}
		goto IL_0382;
		IL_0382:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0390;
		IL_0390:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DE2")]
	[Address(RVA = "0x19C0774", Offset = "0x19BC774", Length = "0x238")]
	private bool _0024vTNQeh(_0024ZSYPRu _1)
	{
		if (!Vehicles._0024RDPaOs)
		{
			goto IL_0219;
		}
		if (_1 != null)
		{
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj = 1 - _1._0024hlTGix;
				bool flag = (nint)obj < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_03ca;
				}
				object obj3 = (object)hands + obj;
				// not recovered: Unmanaged memory load: [v284 @ X8_v8+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v284 @ X8_v8+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v110 @ X8_v9+38]
					if ((bool)(UnityEngine.Object)0)
					{
						Vector3 _2 = _1._0024qEJIHU;
						// not recovered: Unmanaged memory load: [v110 @ X8_v9+38]
						bool flag2 = _0024bLEmNG(_2, (Gun)0);
						bool flag3 = !flag2;
						object obj5 = !flag3;
						if (obj5 == null)
						{
							Vector3 _3 = _1._0024qEJIHU;
							// not recovered: Unmanaged memory load: [v110 @ X8_v9+38]
							if (!_0024Ivculs(_3, (Gun)0))
							{
								goto IL_0193;
							}
						}
						return true;
					}
					goto IL_0193;
				}
			}
		}
		goto IL_03bc;
		IL_03ca:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_03bc:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_03ca;
		IL_0219:
		return false;
		IL_0193:
		int num = _0024tzpUKc(_1._0024qEJIHU, null);
		int num2 = (int)(num & 0x80000000L);
		bool flag4 = num2 == 0;
		object obj6 = !flag4;
		if (obj6 == null)
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v335 @ X8_v14+98]
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_03bc;
			}
			if (!((Vehicles)obj9)._0024SWruRt(_1._0024qEJIHU))
			{
				float num3 = _0024qqedtD;
				// not recovered: Unmanaged memory load: [A1DFD0]
				Quaternion quaternion = (Quaternion)(num3 * 0);
				Vector3 euler = default;
				Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v346 @ X8_v19+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v347 @ X8_v20+54]
				Vector3 vector = quaternion * (Vector3)0;
				Vector3 vector2 = _0024HBTQUV(_0024ldFdUo);
				object obj13 = _1._0024qEJIHU - quaternion;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj14 = num4 - 0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj15 = num5 - 0;
				object obj16 = quaternion * obj13;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj17 = 0 * obj14;
				object obj18 = obj16 + obj17;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj19 = 0 * obj15;
				object obj20 = obj19 + obj18;
				bool flag5 = (nint)obj20 < 0;
				bool flag6 = obj20 == null;
				object obj21 = obj20 ^ obj20;
				object obj22 = obj20 & obj21;
				bool flag7 = (nint)obj22 < 0;
				bool flag8 = flag5 == flag7;
				object obj23 = !flag6;
				return (byte)((flag8 & obj23) ? 1 : 0) != 0;
			}
		}
		goto IL_0219;
	}

	[Token(Token = "0x6000DE3")]
	[Address(RVA = "0x19B9BB8", Offset = "0x19B5BB8", Length = "0x1FC")]
	private static void _0024OjoQYv(_0024ZSYPRu _1, float _2)
	{
		object obj = _1 + 312;
		object obj2 = _1 + 296;
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj4 = default;
		object obj3 = obj4 * obj;
		object obj6 = default;
		object obj5 = _1._0024vrBHiy * obj6;
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		object obj7 = obj3 + obj5;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+134]
		object obj9 = default;
		object obj8 = 0 * obj9;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		object obj10 = obj7 + obj8;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		Quaternion.Internal_ToAxisAngleRad(in rotation, out Vector3 axis, out float angle);
		float num = angle;
		// not recovered: Unmanaged memory load: [A1DB54]
		float num2 = num * 0f;
		obj = obj2;
		if (num2 > 1.1274813E+09f)
		{
			num2 += 3.2833536E+09f;
		}
		object obj11 = axis >> 23;
		object obj12 = obj11 & 0xFF;
		bool flag = (nint)obj12 < 254;
		object obj13 = !flag;
		object obj14 = obj12 - 254;
		bool flag2 = obj14 == null;
		object obj15 = ~obj13;
		object obj16 = obj15 | flag2;
		object obj20;
		float num3;
		if (obj16 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj17 = 0;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v219 @ X8_v16+98]
			object obj19 = 0;
			obj20 = obj19;
			// not recovered: Unmanaged memory load: [v220 @ X8_v17+8]
			num3 = 0f;
		}
		else
		{
			float num4 = num2;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num5 = num4 * 0f;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			float num6 = num5 / _2;
			object obj21 = default;
			obj20 = axis * obj21;
			num3 = 0f * num6;
		}
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj22 = obj20 - _1._0024SMYvNF;
		float num7 = num3;
		// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+150]
		float num8 = num7 - 0f;
		object obj23 = obj22 * obj10;
		float num9 = num8;
		// not recovered: Unmanaged memory load: [A1DF3C]
		float num10 = num9 * 0f;
		Vector3 vector = _1._0024SMYvNF + obj23;
		// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+150]
		float num11 = 0f + num10;
		_1._0024SMYvNF = vector;
	}

	[Token(Token = "0x6000DE4")]
	[Address(RVA = "0x19BFFBC", Offset = "0x19BBFBC", Length = "0x2F4")]
	private void _0024vlqzCv(_0024ZSYPRu _1)
	{
		int num;
		if (_0024IVYkWz)
		{
			_0024nXYCqi(_1, _2: false);
			bool flag = _1 == null;
			object obj = !flag;
			num = 0;
			if (obj != null)
			{
				goto IL_0345;
			}
		}
		else if (_1 != null)
		{
			if ((bool)_1._0024wSjgHQ)
			{
				int num2 = _0024tzpUKc(_1._0024qEJIHU, _1._0024wSjgHQ);
				int num3 = (int)(num2 & 0x80000000L);
				bool flag2 = num3 == 0;
				object obj2 = !flag2;
				if (obj2 == null)
				{
					num = 1;
					goto IL_0522;
				}
			}
			else if (_1._0024ZMneaX)
			{
				_0024ZSYPRu[] array = hands;
				if (hands != null)
				{
					object obj3 = 1 - _1._0024hlTGix;
					bool flag3 = (nint)obj3 < array.Length;
					object obj4 = !flag3;
					if (obj4 != null)
					{
						goto IL_0516;
					}
					object obj5 = (object)hands + obj3;
					// not recovered: Unmanaged memory load: [v398 @ X8_v17+20]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v398 @ X8_v17+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v122 @ X8_v18+38]
						UnityEngine.Object obj7 = (UnityEngine.Object)0;
						if (_0024qIXNks(_1._0024qEJIHU))
						{
							bool flag4 = _0024FWzkhM;
							bool flag5 = !flag4;
							object obj8 = !flag5;
							if (obj8 != null)
							{
								goto IL_02a2;
							}
							// not recovered: Unmanaged memory load: [3CD5418]
							object obj9 = 0;
							object obj10 = obj9;
							// not recovered: Unmanaged memory load: [v450 @ X8_v28+98]
							object obj11 = 0;
							if ((bool)(UnityEngine.Object)obj11)
							{
								object obj12 = obj9;
								// not recovered: Unmanaged memory load: [v478 @ X8_v32+98]
								object obj13 = 0;
								if (obj13 == null)
								{
									goto IL_0508;
								}
								int num4 = ((Grenades)obj13)._0024TuhcKq;
								if (num4 > 0)
								{
									goto IL_02a2;
								}
							}
							goto IL_0337;
						}
						// not recovered: Unmanaged memory load: [v122 @ X8_v18+38]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v122 @ X8_v18+38]
							if ((nint)0 == 0)
							{
								goto IL_0508;
							}
							// not recovered: Unmanaged memory load: [v127 @ X21_v11 (UnityEngine.Object)+34]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v127 @ X21_v11 (UnityEngine.Object)+1F8]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v127 @ X21_v11 (UnityEngine.Object)+38]
								if (num5 < 0)
								{
									goto IL_0430;
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [v127 @ X21_v11 (UnityEngine.Object)+200]
								bool flag6 = (nint)0 == 0;
								object obj14 = !flag6;
								if (obj14 == null)
								{
									goto IL_0430;
								}
							}
						}
						goto IL_046e;
					}
				}
				goto IL_0508;
			}
			goto IL_0337;
		}
		goto IL_0508;
		IL_0522:
		_0024nXYCqi(_1, _2: false);
		bool flag7 = _1._0024EYtABC == 0;
		object obj15 = !flag7;
		if (obj15 == null)
		{
			float time = Time.time;
			if (!(time < _1._0024JeXmag))
			{
				int _2 = _1._0024hlTGix;
				// not recovered: Unmanaged memory load: [A1D9F4]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [A1D93C]
				_0024HuNPDX(_2, num6, 0f);
				float time2 = Time.time;
				float num7 = time2;
				// not recovered: Unmanaged memory load: [A1DE08]
				float num8 = num7 + 0f;
				_1._0024JeXmag = num8;
			}
		}
		goto IL_0345;
		IL_046e:
		if ((bool)_0024fLoKiv && _0024PZqEsS(_1._0024qEJIHU))
		{
			num = 4;
		}
		else
		{
			int num9 = _0024tzpUKc(_1._0024qEJIHU, null);
			int num10 = ~num9;
			num = 4 & num10;
		}
		goto IL_05e5;
		IL_0508:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0516;
		IL_05e5:
		object obj16 = num - 4;
		bool _3 = obj16 == null;
		_0024nXYCqi(_1, _3);
		goto IL_0345;
		IL_0516:
		throw new IndexOutOfRangeException();
		IL_0345:
		_1._0024EYtABC = num;
		return;
		IL_0430:
		if (!_0024DVDwFC(_1._0024qEJIHU))
		{
			goto IL_046e;
		}
		num = 3;
		goto IL_0522;
		IL_02a2:
		num = 2;
		goto IL_0522;
		IL_0337:
		num = 0;
		goto IL_05e5;
	}

	[Token(Token = "0x6000DE5")]
	[Address(RVA = "0x19C1E94", Offset = "0x19BDE94", Length = "0x2B0")]
	private void _0024nXYCqi(_0024ZSYPRu _1, bool _2)
	{
		bool flag;
		object obj4;
		object obj5;
		object obj6;
		if (_2)
		{
			flag = Vehicles._0024RDPaOs;
			if (flag)
			{
				Vector3 vector = _0024yOjqiO;
			}
			else
			{
				if (!_0024vazTUM)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v268 @ X8_v25+98]
					object obj3 = 0;
					obj4 = obj3;
					// not recovered: Unmanaged memory load: [v84 @ X8_v26+4]
					obj5 = 0;
					// not recovered: Unmanaged memory load: [v84 @ X8_v26+8]
					obj6 = 0;
					bool flag2 = _1 == null;
					object obj7 = !flag2;
					if (obj7 != null)
					{
						goto IL_0416;
					}
					throw new NullReferenceException();
				}
				Vector3 linearVelocity = _0024vazTUM.linearVelocity;
			}
			object obj8 = default;
			obj6 = obj8;
			object obj9 = default;
			obj5 = obj9;
			object obj10 = default;
			obj4 = obj10;
			goto IL_0416;
		}
		_1._0024tryCFo = 0f;
		return;
		IL_0416:
		object obj11 = _1._0024XMoqKF - obj4;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
		object obj12 = 0 - obj5;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
		object obj13 = 0 - obj6;
		object obj14 = obj11 * obj11;
		object obj15 = obj12 * obj12;
		object obj16 = obj14 + obj15;
		object obj17 = obj13 * obj13;
		object obj18 = obj16 + obj17;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)hoverSpeed))
		{
			double num = (double)hoverDelay * 0.5;
			if ((double)_1._0024tryCFo < num)
			{
				num = _1._0024tryCFo;
			}
			_1._0024tryCFo = (float)num;
			return;
		}
		float deltaTime = Time.deltaTime;
		float num2 = (_1._0024tryCFo += deltaTime);
		if (num2 < hoverDelay || num2 > hoverLimit)
		{
			return;
		}
		float time = Time.time;
		if (time < _1._0024JeXmag)
		{
			return;
		}
		float num3 = _1._0024tryCFo - hoverDelay;
		double num4 = (double)num3 * 3.0;
		bool flag3 = num4 < 0.0;
		double num5 = 0.0;
		if (!flag3)
		{
			bool flag4 = !(num4 > 1.0);
			num5 = num4;
			if (!flag4)
			{
				num5 = 1.0;
			}
		}
		float num6 = hoverLimit - _1._0024tryCFo;
		float num7 = num6 + num6;
		bool flag5 = num7 < 0f;
		double num8 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)num7 > 1.0);
			num8 = num7;
			if (!flag6)
			{
				num8 = 1.0;
			}
		}
		bool flag7 = !flag;
		object obj19 = !flag7;
		if (obj19 == null)
		{
		}
		double num9 = num5;
		// not recovered: Unmanaged memory load: [A1D90C]
		double num10 = num9 * 0.0;
		double num11 = num10;
		// not recovered: Unmanaged memory load: [A1DF3C]
		double num12 = num11 + 0.0;
		double num13 = num12 * (double)hoverBuzz;
		float _3 = (float)num8 * (float)num13;
		int _4 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_4, _3, 0f);
		float time2 = Time.time;
		float num14 = time2;
		// not recovered: Unmanaged memory load: [A1DBBC]
		float num15 = num14 + 0f;
		_1._0024JeXmag = num15;
	}

	[Token(Token = "0x6000DE6")]
	[Address(RVA = "0x19C19F4", Offset = "0x19BD9F4", Length = "0x38")]
	private static bool _0024OKwjUy(Gun _1)
	{
		if ((object)_1 != null)
		{
			if (_1.feed != GunFeed.Magazine)
			{
				object obj = _1.rounds - _1.capacity;
				bool flag = (nint)obj < 0;
				int num = _1.rounds ^ _1.capacity;
				int num2 = _1.rounds ^ obj;
				int num3 = num & num2;
				bool flag2 = num3 < 0;
				bool flag3 = flag == flag2;
				return !flag3;
			}
			return !_1.hasMag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000DE8")]
	[Address(RVA = "0x19C214C", Offset = "0x19BE14C", Length = "0x178")]
	public Vector3 _0024fzgRzZ()
	{
		if ((bool)_0024ldFdUo)
		{
			if ((object)_0024ldFdUo != null)
			{
				Vector3 position = _0024ldFdUo.position;
				if ((object)_0024ldFdUo != null)
				{
					Quaternion rotation = _0024ldFdUo.rotation;
					Quaternion quaternion = default;
					Vector3 vector = quaternion * neckOffset;
					Quaternion quaternion2 = (Quaternion)(quaternion + quaternion);
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj = 0;
					Vector3 euler = default;
					Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v169 @ X8_v8+98]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v143 @ X8_v9+48]
					return quaternion2 * (Vector3)0;
				}
			}
		}
		else
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				return transform.position;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000DE9")]
	[Address(RVA = "0x19B8BCC", Offset = "0x19B4BCC", Length = "0x5C8")]
	private void _0024KOyVpe(float _1)
	{
		bool flag = _0024ldFdUo;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				Transform transform = main2.transform;
				_0024ldFdUo = transform;
				object obj2 = this + 320;
				// not recovered: Method not found @1833880
			}
		}
		if (!_0024ldFdUo)
		{
			return;
		}
		Vector3 eulerAngles = _0024ldFdUo.eulerAngles;
		float num2 = default;
		float num = num2 - _0024KmDVHW;
		float num3 = num / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num4 = num3 * 1.13587E+09f;
		float num5 = num - num4;
		bool flag3 = num5 < 0f;
		float num6 = 0f;
		if (!flag3)
		{
			bool flag4 = num5 > 1.13587E+09f;
			float num7 = 1.13587E+09f;
			if (!flag4)
			{
				bool flag5 = !(num5 > 1.1274813E+09f);
				num7 = num5;
				num3 = num5;
				num6 = num5;
				if (flag5)
				{
					goto IL_08ef;
				}
			}
			num6 = num7 + 3.2833536E+09f;
			num3 = num7;
		}
		goto IL_08ef;
		IL_08ef:
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num8 = bodyTurnLimit;
		if (num3 > bodyTurnLimit)
		{
			num3 = 0f - bodyTurnLimit;
			bool flag6 = num6 < 0f;
			object obj3 = num6 ^ num6;
			object obj4 = num6 & obj3;
			bool flag7 = (nint)obj4 < 0;
			bool flag8 = flag6 == flag7;
			object obj5 = !flag8;
			object obj6 = ~obj5;
			if (obj6 == null)
			{
				num8 = num3;
			}
			num8 = (_0024KmDVHW = num2 - num8);
		}
		bool flag9 = _0024vazTUM;
		bool flag10 = !flag9;
		object obj7 = !flag10;
		if (obj7 == null && (bool)_0024jhbZwt)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj8 = 0;
			// not recovered: Method not found @1E45870
			Rigidbody rigidbody = default;
			_0024vazTUM = rigidbody;
			object obj9 = this + 480;
			// not recovered: Method not found @1833880
		}
		if ((bool)_0024vazTUM)
		{
			Vector3 linearVelocity = _0024vazTUM.linearVelocity;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v554 @ X8_v58+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [3CD4860]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+18]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+18]
			object obj14 = num9 * 0;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+1C]
			nint num10 = 0;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+1C]
			object obj15 = num10 * 0;
			object obj16 = obj13;
			// not recovered: Unmanaged memory load: [v560 @ X8_v62+98]
			object obj17 = 0;
			object obj18 = obj14 + obj15;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+20]
			nint num11 = 0;
			// not recovered: Unmanaged memory load: [v555 @ X8_v59+20]
			object obj19 = num11 * 0;
			object obj20 = obj19 + obj18;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17))
			{
				float num12 = num8;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+18]
				float num13 = num12 * 0f;
				float num14 = num6;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+1C]
				float num15 = num14 * 0f;
				float num16 = num3;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+20]
				float num17 = num16 * 0f;
				float num18 = num13 + num15;
				float num19 = num17 + num18;
				float num20 = num19 / (float)obj20;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+18]
				float num21 = 0f * num20;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+1C]
				float num22 = 0f * num20;
				// not recovered: Unmanaged memory load: [v555 @ X8_v59+20]
				float num23 = 0f * num20;
				num8 -= num21;
				num6 -= num22;
				num3 -= num23;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj21 = 0;
			object obj22 = obj21;
			// not recovered: Unmanaged memory load: [v481 @ X8_v54+98]
			object obj23 = 0;
			num8 = (float)obj23;
			// not recovered: Unmanaged memory load: [v482 @ X8_v55+4]
			num6 = 0f;
			// not recovered: Unmanaged memory load: [v482 @ X8_v55+8]
			num3 = 0f;
		}
		float num24 = num8 * num8;
		float num25 = num6 * num6;
		float num26 = num24 + num25;
		float num27 = num3 * num3;
		float num28 = num26 + num27;
		float num29 = num28;
		// not recovered: Unmanaged memory load: [A1D994]
		float num34;
		float num35;
		if (num29 > 0f)
		{
			num28 = _0024KmDVHW;
			float num30 = num2 - _0024KmDVHW;
			float num31 = num30 / 1.13587E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num32 = num31 * 1.13587E+09f;
			float num33 = num30 - num32;
			num34 = bodyRecenterSpeed * _1;
			bool flag11 = num33 < 0f;
			num35 = 0f;
			if (!flag11)
			{
				bool flag12 = num33 > 1.13587E+09f;
				float num36 = 1.13587E+09f;
				if (!flag12)
				{
					bool flag13 = !(num33 > 1.1274813E+09f);
					num36 = num33;
					num35 = num33;
					if (flag13)
					{
						goto IL_09b4;
					}
				}
				num35 = num36 + 3.2833536E+09f;
			}
			goto IL_09b4;
		}
		goto IL_0b2e;
		IL_09b4:
		float num37 = 0f - num34;
		float num38;
		if (num35 > num37)
		{
			bool flag14 = num35 < num34;
			num38 = num2;
			if (flag14)
			{
				goto IL_09dc;
			}
		}
		float num39 = num28 + num35;
		float num40 = num39 - num28;
		bool flag15 = num40 < 0f;
		object obj24 = num40 ^ num40;
		object obj25 = num40 & obj24;
		bool flag16 = (nint)obj25 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag17 = flag15 == flag16;
		object obj26 = !flag17;
		object obj27 = ~obj26;
		if (obj27 != null)
		{
			num37 = num34;
		}
		bool flag18 = num40 < num34;
		object obj28 = !flag18;
		float num41 = num40 - num34;
		bool flag19 = num41 == 0f;
		num28 += num37;
		object obj29 = !flag19;
		object obj30 = obj28 & obj29;
		object obj31 = ~obj30;
		num38 = ((obj31 != null) ? num39 : num28);
		goto IL_09dc;
		IL_07b1:
		bool flag20 = false;
		goto IL_07bf;
		IL_09dc:
		_0024KmDVHW = num38;
		goto IL_0b2e;
		IL_0b2e:
		if (!belt)
		{
			return;
		}
		Vector3 vector = _0024fzgRzZ();
		float num42 = _0024KmDVHW;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num43 = num42 * 0f;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		belt.SetPositionAndRotation((Vector3)num28, (Quaternion)num43);
		if (!grenadeMarker)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj32 = 0;
		object obj33 = obj32;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj34 = 0;
		// not recovered: Unmanaged memory load: [v755 @ X0_v33+98]
		object obj35 = 0;
		UnityEngine.Object obj36 = (UnityEngine.Object)obj35;
		object obj37 = obj34;
		// not recovered: Unmanaged memory load: [v780 @ X0_v37+98]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [v782 @ X8_v21+10]
		object obj39 = 0 & 0x80000000L;
		bool flag21 = obj39 == null;
		object obj40 = !flag21;
		if (obj40 == null)
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj41 = 0;
			object obj42 = obj41;
			// not recovered: Unmanaged memory load: [v795 @ X0_v47+98]
			object obj43 = 0;
			// not recovered: Unmanaged memory load: [v839 @ X8_v30+8]
			if ((nint)0 == 0)
			{
				if ((bool)(UnityEngine.Object)obj35)
				{
					// not recovered: Unmanaged memory load: [v308 @ X20_v10 (UnityEngine.Object)+E0]
					bool flag22 = (nint)0 == 0;
					object obj44 = !flag22;
					if (obj44 != null)
					{
						goto IL_07b1;
					}
				}
				// not recovered: Unmanaged memory load: [3CD5418]
				object obj45 = 0;
				object obj46 = obj45;
				// not recovered: Unmanaged memory load: [v857 @ X8_v35+98]
				object obj47 = 0;
				if ((bool)(UnityEngine.Object)obj47)
				{
					object obj48 = obj45;
					// not recovered: Unmanaged memory load: [v869 @ X8_v39+98]
					object obj49 = 0;
					int num44 = ((Grenades)obj49)._0024TuhcKq;
					bool flag23 = num44 < 0;
					bool flag24 = num44 == 0;
					int num45 = num44 ^ num44;
					int num46 = num44 & num45;
					bool flag25 = num46 < 0;
					bool flag26 = flag23 == flag25;
					object obj50 = !flag24;
					bool flag27 = (byte)((flag26 & obj50) ? 1 : 0) != 0;
					flag20 = flag27;
					goto IL_07bf;
				}
			}
		}
		goto IL_07b1;
		IL_07bf:
		bool flag28 = grenadeMarker.enabled;
		if (flag20 != flag28)
		{
			grenadeMarker.enabled = flag20;
		}
	}

	[Token(Token = "0x6000DEA")]
	[Address(RVA = "0x19C22C4", Offset = "0x19BE2C4", Length = "0x10")]
	public void _0024YkbEYi(float _1)
	{
		float num = _0024KmDVHW + _1;
		_0024KmDVHW = num;
	}

	[Token(Token = "0x6000DEB")]
	[Address(RVA = "0x19B99E0", Offset = "0x19B59E0", Length = "0x1D8")]
	private void _0024obUygj(_0024ZSYPRu _1)
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(_1._0024ZLUEpK);
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		float num = 0f;
		bool value = false;
		bool value2 = false;
		float value3 = 0f;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v198 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v200 @ X8_v19+80]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out var value4);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v208 @ X8_v20+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v212 @ X8_v21+78]
			bool flag3 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out value3);
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v230 @ X8_v22+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v234 @ X8_v23+8]
			bool flag4 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out value2);
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v239 @ X8_v24+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v154 @ X8_v25+18]
			bool flag5 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out value);
			num = value4;
		}
		_1._0024IJKBqT = 0f;
		float num2 = 0f;
		// not recovered: Unmanaged memory load: [A1DC98]
		float num3 = num2 - 0f;
		bool flag6 = num3 < 0f;
		bool flag7 = num3 == 0f;
		// not recovered: Unmanaged memory load: [A1DC98]
		object obj10 = (nint)0 ^ (nint)0;
		object obj11 = 0 ^ num3;
		object obj12 = obj10 & obj11;
		bool flag8 = (nint)obj12 < 0;
		bool flag9 = flag6 == flag8;
		object obj13 = !flag7;
		bool flag10 = (byte)((flag9 & obj13) ? 1 : 0) != 0;
		float num4 = 0f;
		// not recovered: Unmanaged memory load: [A1DF48]
		float num5 = num4 - 0f;
		bool flag11 = num5 < 0f;
		bool flag12 = num5 == 0f;
		// not recovered: Unmanaged memory load: [A1DF48]
		object obj14 = (nint)0 ^ (nint)0;
		object obj15 = 0 ^ num5;
		object obj16 = obj14 & obj15;
		bool flag13 = (nint)obj16 < 0;
		bool flag14 = flag11 == flag13;
		object obj17 = !flag12;
		bool flag15 = (byte)((flag14 & obj17) ? 1 : 0) != 0;
		bool flag16 = !_1._0024Sksjvb;
		bool flag17 = (_1._0024Sksjvb ? flag10 : flag15);
		float num6 = 0f;
		// not recovered: Unmanaged memory load: [A1DF48]
		float num7 = num6 - 0f;
		bool flag18 = num7 < 0f;
		bool flag19 = num7 == 0f;
		// not recovered: Unmanaged memory load: [A1DF48]
		object obj18 = (nint)0 ^ (nint)0;
		object obj19 = 0 ^ num7;
		object obj20 = obj18 & obj19;
		bool flag20 = (nint)obj20 < 0;
		_1._0024Sksjvb = flag17;
		bool flag21 = flag18 == flag20;
		object obj21 = !flag21;
		object obj22 = obj21 | flag19;
		object obj23 = ~obj22;
		bool flag22 = obj23 != null && flag16;
		float num8 = num;
		// not recovered: Unmanaged memory load: [A1DC98]
		float num9 = num8 - 0f;
		bool flag23 = num9 < 0f;
		bool flag24 = num9 == 0f;
		float num10 = num;
		// not recovered: Unmanaged memory load: [A1DC98]
		object obj24 = num10 ^ 0;
		object obj25 = num ^ num9;
		object obj26 = obj24 & obj25;
		bool flag25 = (nint)obj26 < 0;
		_1._0024mlgUtU = flag22;
		bool flag26 = flag23 == flag25;
		object obj27 = !flag24;
		bool flag27 = (byte)((flag26 & obj27) ? 1 : 0) != 0;
		float num11 = num;
		// not recovered: Unmanaged memory load: [A1DBC4]
		float num12 = num11 - 0f;
		bool flag28 = num12 < 0f;
		bool flag29 = num12 == 0f;
		float num13 = num;
		// not recovered: Unmanaged memory load: [A1DBC4]
		object obj28 = num13 ^ 0;
		object obj29 = num ^ num12;
		object obj30 = obj28 & obj29;
		bool flag30 = (nint)obj30 < 0;
		bool flag31 = flag28 == flag30;
		object obj31 = !flag29;
		bool flag32 = (byte)((flag31 & obj31) ? 1 : 0) != 0;
		bool flag33 = (_1._0024xpHPVU ? flag27 : flag32);
		bool flag34 = (byte)((_1._0024xpHPVU ? 1u : 0u) ^ 1u) != 0;
		bool flag35 = (byte)((flag33 ? 1u : 0u) ^ 1u) != 0;
		_1._0024xpHPVU = flag33;
		if (!_1._0024xpHPVU)
		{
			flag35 = false;
		}
		bool flag36 = !flag33;
		object obj32 = !flag36;
		object obj33 = ~obj32;
		if (obj33 != null)
		{
			flag34 = false;
		}
		_1._0024pOQedw = flag35;
		_1._0024MKQlql = flag34;
		bool flag38;
		if (~0 == 0)
		{
			bool flag37 = !_1._0024psNCjs;
			flag38 = flag37;
		}
		else
		{
			flag38 = false;
		}
		_1._0024aeOeod = flag38;
		_1._0024psNCjs = false;
		bool flag40;
		if (~0 == 0)
		{
			bool flag39 = !_1._0024MTlUtt;
			flag40 = flag39;
		}
		else
		{
			flag40 = false;
		}
		_1._0024PzliMO = flag40;
		_1._0024MTlUtt = false;
	}

	[Token(Token = "0x6000DEC")]
	[Address(RVA = "0x19BA2DC", Offset = "0x19B62DC", Length = "0xA14")]
	private void _0024zHiaBc(_0024ZSYPRu _1)
	{
		_0024ZSYPRu obj = default;
		object obj21 = default;
		if (obj != null)
		{
			bool flag = Blades._0024kZiQZQ(obj._0024hlTGix);
			obj._0024bAeakI = flag;
			if (!obj._0024ZMneaX || Drones._0024TuhcKq)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v701 @ X0_v19+98]
			object obj4 = 0;
			if ((bool)(UnityEngine.Object)obj4)
			{
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v745 @ X0_v180+98]
				object obj6 = 0;
				if (obj6 == null)
				{
					goto IL_0d48;
				}
				bool flag2 = ((WarNet)obj6)._0024qpRVuG;
				bool flag3 = !flag2;
				object obj7 = !flag3;
				if (obj7 != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v758 @ X0_v28+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v760 @ X8_v22+8]
			if ((nint)0 != 0)
			{
				bool flag4 = Blades._0024yqzeca(obj, _0024qqedtD);
				return;
			}
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v775 @ X8_v26+98]
			object obj13 = 0;
			if ((bool)(UnityEngine.Object)obj13)
			{
				bool flag5 = _0024vTNQeh(obj);
				bool flag6 = !flag5;
				object obj14 = !flag6;
				if (obj14 == null)
				{
					if ((object)obj._0024MFsFaP != null)
					{
						object obj15 = obj11;
						// not recovered: Unmanaged memory load: [v806 @ X8_v84+98]
						object obj16 = 0;
						Quaternion rotation = obj._0024MFsFaP.rotation;
						if (obj16 != null)
						{
							Quaternion _2 = default;
							bool flag7 = ((Vehicles)obj16)._0024YdsBBn(obj, _2);
							bool flag8 = !flag7;
							nint num = unchecked((nint)null);
							if (flag8)
							{
								goto IL_0270;
							}
							bool flag9 = _0024PKkjdg;
							bool flag10 = !flag9;
							UnityEngine.Object obj17 = null;
							if (!flag10)
							{
								object obj18;
								if (obj._0024hlTGix != 0)
								{
									if ((object)_0024PKkjdg == null)
									{
										goto IL_0d48;
									}
									obj18 = _0024PKkjdg + 120;
								}
								else
								{
									if ((object)_0024PKkjdg == null)
									{
										goto IL_0d48;
									}
									obj18 = _0024PKkjdg + 96;
								}
								obj17 = (UnityEngine.Object)obj18;
							}
							if (!obj17)
							{
								// not recovered: Unmanaged memory load: [3CD4D50]
								object obj19 = 0;
								object obj20 = obj19;
								// not recovered: Unmanaged memory load: [v858 @ X8_v90+98]
								obj21 = 0;
								goto IL_0f08;
							}
							if ((object)obj._0024MFsFaP != null)
							{
								Quaternion rotation2 = obj._0024MFsFaP.rotation;
								Quaternion rotation3 = default;
								Quaternion quaternion = Quaternion.Internal_Inverse(in rotation3);
								if ((object)obj17 != null)
								{
									Quaternion rotation4 = ((Transform)obj17).rotation;
									// not recovered: Method not found @198C690
									goto IL_0f08;
								}
							}
						}
					}
					goto IL_0d48;
				}
			}
			goto IL_0270;
		}
		goto IL_0d48;
		IL_0d56:
		throw new IndexOutOfRangeException();
		IL_0f08:
		obj._0024puazkm = (Quaternion)obj21;
		// not recovered: Unmanaged memory load: [v859 @ X8_v91+4]
		_ = 0;
		// not recovered: Unmanaged memory load: [v859 @ X8_v91+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v859 @ X8_v91+C]
		_ = 0;
		return;
		IL_0d48:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0d56;
		IL_08c5:
		// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
		_0024wHNUAG(obj, (Gun)0);
		return;
		IL_04e1:
		object obj23;
		object obj22;
		Vector3 vector;
		if ((bool)_0024fLoKiv)
		{
			vector = obj._0024qEJIHU;
			// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+108]
			obj22 = 0;
			// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+10C]
			obj23 = 0;
			if (_0024PZqEsS(obj._0024qEJIHU))
			{
				_0024oqdURf(obj);
				return;
			}
		}
		_0024ZSYPRu[] array = hands;
		int _10;
		float _11;
		float _12;
		if (hands != null)
		{
			object obj24 = 1 - obj._0024hlTGix;
			bool flag11 = (nint)obj24 < array.Length;
			object obj25 = !flag11;
			if (obj25 != null)
			{
				goto IL_0d56;
			}
			object obj26 = (object)hands + obj24;
			// not recovered: Unmanaged memory load: [v936 @ X8_v39+20]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v936 @ X8_v39+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
				Gun gun = (Gun)0;
				// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
				bool flag12 = _0024aSUQfl(obj, (Gun)0);
				bool flag13 = !flag12;
				object obj28 = !flag13;
				if (obj28 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
				bool flag14 = (UnityEngine.Object)0;
				bool flag15 = !flag14;
				// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
				Gun gun2 = (Gun)0;
				if (!flag15)
				{
					// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
					if ((nint)0 == 0)
					{
						goto IL_0d48;
					}
					if (gun.action == GunAction.Pump && (bool)gun.rack)
					{
						// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
						Vector3 vector2 = ((Gun)0)._0024uFuNyi;
						// not recovered: Method not found @1963D4C
						double num2 = (double)rackRadius * 1.5;
						if (obj._0024qEJIHU < (object)num2)
						{
							// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
							_0024dAcJdH(obj, (Gun)0);
							goto IL_08c5;
						}
					}
					Vector3 _3 = obj._0024qEJIHU;
					// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
					if (_0024Ivculs(_3, (Gun)0))
					{
						goto IL_08c5;
					}
					bool flag16 = (byte)(~(gun.belted ? 1u : 0u)) != 0;
					// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
					gun2 = (Gun)0;
					if (!flag16)
					{
						// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
						bool flag17 = _0024SkeXRG(obj, (Gun)0);
						bool flag18 = !flag17;
						object obj29 = !flag18;
						// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
						gun2 = (Gun)0;
						if (obj29 != null)
						{
							return;
						}
					}
					Vector3 _4 = obj._0024qEJIHU;
					// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
					if (_0024bLEmNG(_4, (Gun)0))
					{
						// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
						_0024dAcJdH(obj, (Gun)0);
						return;
					}
					if (_0024DVDwFC(obj._0024qEJIHU))
					{
						Vector3 _5 = obj._0024qEJIHU;
						// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
						if (_0024tynqdt(_5, (Gun)0))
						{
							// not recovered: Unmanaged memory load: [3CD52E0]
							object obj30 = 0;
							object obj31 = obj30;
							// not recovered: Unmanaged memory load: [v1096 @ X8_v58+98]
							object obj32 = 0;
							if ((bool)(UnityEngine.Object)obj32)
							{
								object obj33 = obj30;
								// not recovered: Unmanaged memory load: [v1120 @ X8_v62+98]
								object obj34 = 0;
								if (obj34 != null)
								{
									// not recovered: Unmanaged memory load: [v235 @ X8_v40+38]
									GunMag gunMag = ((Armory)obj34)._0024iMDzoc((Gun)0, obj._0024qEJIHU, obj._0024vrBHiy);
									bool flag19 = gunMag;
									if (flag19)
									{
										((GunHands)flag19)._0024sfFbBL(obj, gunMag);
										// not recovered: Unmanaged memory load: [3CD63E0]
										object _6 = 0;
										Vector3 _7 = obj._0024qEJIHU;
										// not recovered: Unmanaged memory load: [A1DF48]
										_0024iiGCsC((string)_6, _7, 0f);
									}
									return;
								}
								goto IL_0d48;
							}
						}
					}
				}
				int num3 = _0024tzpUKc(obj._0024qEJIHU, null);
				int num4 = (int)(num3 & 0x80000000L);
				bool flag20 = num4 == 0;
				object obj35 = !flag20;
				if (obj35 == null)
				{
					_0024Bfbvcd(obj, num3);
					return;
				}
				GunMag gunMag2 = _0024oSIviq(obj._0024qEJIHU);
				bool flag21 = gunMag2;
				if (flag21)
				{
					((GunHands)flag21)._0024sfFbBL(obj, gunMag2);
					return;
				}
				if (!Traitors._0024RNniif)
				{
					VestPickup vestPickup = Helmets._0024CUzvlJ(obj._0024qEJIHU, grabRadius);
					bool flag22 = vestPickup;
					if (!flag22)
					{
						Gun gun3 = ((GunHands)flag22)._0024ffiXtA(obj._0024qEJIHU, grabRadius);
						if ((bool)gun3)
						{
							_0024zvWuTf(obj, gun3);
							return;
						}
						goto IL_0d3d;
					}
					object obj36 = obj + 112;
					obj36 = vestPickup;
					// not recovered: Method not found @1833880
					if ((object)vestPickup != null)
					{
						vestPickup._0024oBrIbk();
						// not recovered: Unmanaged memory load: [3CD54F8]
						object _8 = 0;
						Vector3 _9 = obj._0024qEJIHU;
						// not recovered: Unmanaged memory load: [A1DF48]
						_0024iiGCsC((string)_8, _9, 0f);
						_10 = obj._0024hlTGix;
						// not recovered: Unmanaged memory load: [A1DE08]
						_11 = 0f;
						// not recovered: Unmanaged memory load: [A1DBBC]
						_12 = 0f;
						goto IL_100d;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD6238]
					object obj37 = 0;
					object obj38 = obj37;
					// not recovered: Unmanaged memory load: [v1071 @ X8_v51+98]
					object obj39 = 0;
					if (obj39 != null)
					{
						bool flag23 = ((Traitors)obj39)._0024EITAWi(obj._0024qEJIHU, obj._0024hlTGix);
						bool flag24 = !flag23;
						object obj40 = !flag24;
						if (obj40 != null)
						{
							return;
						}
						gun2 = null;
						goto IL_0d3d;
					}
				}
			}
		}
		goto IL_0d48;
		IL_0270:
		bool flag25 = _0024csZAKx(obj);
		bool flag26 = !flag25;
		object obj41 = !flag26;
		if (obj41 != null)
		{
			return;
		}
		bool flag27 = Blades._0024yqzeca(obj, _0024qqedtD);
		bool flag28 = !flag27;
		object obj42 = !flag28;
		if (obj42 != null)
		{
			return;
		}
		bool flag29 = Radios._0024lzFggp(obj, _0024qqedtD);
		bool flag30 = !flag29;
		object obj43 = !flag30;
		if (obj43 != null)
		{
			return;
		}
		vector = obj._0024qEJIHU;
		// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+108]
		obj22 = 0;
		// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+10C]
		obj23 = 0;
		if (_0024qIXNks(obj._0024qEJIHU))
		{
			if (!_0024FWzkhM)
			{
				return;
			}
			bool flag31 = _0024vRUaeC == null;
			object obj44 = !flag31;
			if (obj44 != null)
			{
				return;
			}
			object obj45 = this + 664;
			obj45 = obj;
			// not recovered: Method not found @1833880
			_10 = obj._0024hlTGix;
			// not recovered: Unmanaged memory load: [A1DBBC]
			_12 = 0f;
			obj._0024pGJhbq = true;
			_11 = 0.25f;
			goto IL_100d;
		}
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj46 = 0;
		object obj47 = obj46;
		// not recovered: Unmanaged memory load: [v845 @ X8_v35+98]
		object obj48 = 0;
		if (!(UnityEngine.Object)obj48)
		{
			goto IL_04e1;
		}
		object obj49 = obj46;
		// not recovered: Unmanaged memory load: [v905 @ X8_v70+98]
		object obj50 = 0;
		if (obj50 != null)
		{
			bool flag32 = ((Grenades)obj50)._0024qQkqzt(obj);
			bool flag33 = !flag32;
			object obj51 = !flag33;
			if (obj51 != null)
			{
				return;
			}
			object obj52 = obj46;
			// not recovered: Unmanaged memory load: [v944 @ X8_v74+98]
			object obj53 = 0;
			if (obj53 != null)
			{
				// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+10C]
				obj23 = 0;
				// not recovered: Unmanaged memory load: [v512 @ X1_v13 (GunHands+$ZSYPRu)+108]
				obj22 = 0;
				vector = obj._0024qEJIHU;
				bool flag34 = ((Grenades)obj53)._0024vNvTqs(obj._0024qEJIHU);
				bool flag35 = !flag34;
				object obj54 = !flag35;
				nint num = unchecked((nint)null);
				if (obj54 != null)
				{
					return;
				}
				goto IL_04e1;
			}
		}
		goto IL_0d48;
		IL_100d:
		_0024HuNPDX(_10, _11, _12);
		return;
		IL_0d3d:
		_0024pgWIbS(obj);
	}

	[Token(Token = "0x6000DED")]
	[Address(RVA = "0x19C3858", Offset = "0x19BF858", Length = "0x284")]
	private void _0024pgWIbS(_0024ZSYPRu _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v109 @ X0_v29+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v163 @ X8_v27+E0]
			bool flag = (nint)0 == 0;
			object obj7 = !flag;
			if (obj7 != null)
			{
				return;
			}
		}
		WarCorpse warCorpse = WarCorpse._0024WmhpOk(_1._0024qEJIHU, bodyReach, out var _2, out var _3);
		if ((bool)warCorpse)
		{
			WarNet._0024aWnQiF(_1._0024hlTGix, warCorpse, _2, _3);
			_1._0024XAASAs._0024xIrZIF(warCorpse, _2, _3, _1._0024qEJIHU, _1._0024vrBHiy);
			// not recovered: Unmanaged memory load: [3CD54F8]
			object _4 = 0;
			_1._0024ctturm = true;
			Vector3 _5 = _1._0024qEJIHU;
			// not recovered: Unmanaged memory load: [A1D90C]
			_0024iiGCsC((string)_4, _5, 0f);
			int _6 = _1._0024hlTGix;
			// not recovered: Unmanaged memory load: [A1DF3C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D99C]
			_0024HuNPDX(_6, num, 0f);
		}
	}

	[Token(Token = "0x6000DEE")]
	[Address(RVA = "0x19B97E4", Offset = "0x19B57E4", Length = "0x1FC")]
	private void _0024uhlGDY(_0024ZSYPRu _1, Vector3 _2, Vector3 _3)
	{
		_1._0024ctturm = false;
		float num = (float)_2 * throwPower;
		object obj = default;
		float num2 = (float)obj * throwPower;
		object obj2 = default;
		float num3 = (float)obj2 * throwPower;
		float num4 = num * num;
		float num5 = num2 * num2;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj3 = 0;
		float num6 = num4 + num5;
		float num7 = num3 * num3;
		float num8 = num7 + num6;
		float num9;
		Vector3 vector;
		if (num8 > 1.1324621E+09f)
		{
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v157 @ X0_v15+DC]
			if ((nint)0 != 0)
			{
			}
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			num9 = maxDropSpin;
			float num10 = num / 1.1324621E+09f;
			double num11 = (double)num10 * 16.0;
			vector = (Vector3)num11;
		}
		else
		{
			num9 = maxDropSpin;
			vector = (Vector3)num;
		}
		object obj5 = _3 * _3;
		object obj7 = default;
		object obj6 = obj7 * obj7;
		object obj8 = obj5 + obj6;
		object obj10 = default;
		object obj9 = obj10 * obj10;
		object obj11 = obj9 + obj8;
		float num12 = num9 * num9;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num12);
		Vector3 vector2 = _3;
		if (!flag)
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			float num13 = (float)_3 / num12;
			vector2 = (Vector3)(num13 * num9);
		}
		_1._0024XAASAs._0024gWysSe(vector, vector2);
		WarNet._0024lToQXB(_1._0024hlTGix, vector, vector2);
	}

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0x19C4104", Offset = "0x19C0104", Length = "0x120")]
	private void FixedUpdate()
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		float fixedDeltaTime = Time.fixedDeltaTime;
		_0024ZSYPRu[] array = hands;
		if (hands == null)
		{
			goto IL_020a;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			goto IL_01fe;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			object obj5 = (object)hands + obj3;
			// not recovered: Unmanaged memory load: [v186 @ X8_v7+20]
			_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v186 @ X8_v7+20]
			if ((nint)0 != 0)
			{
				if (~(obj6._0024ctturm ? 1u : 0u) == 0)
				{
					if (obj6._0024XAASAs == null)
					{
						goto IL_020a;
					}
					float num = fixedDeltaTime * (float)obj6._0024XMoqKF;
					Vector3 _ = obj6._0024qEJIHU + num;
					bool flag2 = obj6._0024XAASAs._0024uXDFAf(_, obj6._0024vrBHiy, fixedDeltaTime);
					bool flag3 = !flag2;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						object obj8 = obj2;
						// not recovered: Unmanaged memory load: [v271 @ X8_v11+98]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [v186 @ X8_v7+20]
						_0024uhlGDY((_0024ZSYPRu)0, (Vector3)obj9, (Vector3)obj9);
					}
				}
				obj = array.Length;
				obj3++;
				if ((nint)obj3 < array.Length)
				{
					continue;
				}
				goto IL_01fe;
			}
			goto IL_020a;
		}
		goto IL_0218;
		IL_0218:
		throw new IndexOutOfRangeException();
		IL_01fe:
		_0024joTlpY(fixedDeltaTime);
		return;
		IL_020a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0218;
	}

	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0x19C4224", Offset = "0x19C0224", Length = "0x690")]
	private void _0024joTlpY(float _1)
	{
		_0024ZSYPRu[] array = hands;
		if (hands != null)
		{
			_0024ZSYPRu obj = array[0];
			if (array[0] != null)
			{
				_0024ZSYPRu obj2 = array[1];
				if (array[1] != null)
				{
					if (~(obj._0024ctturm ? 1u : 0u) == 0 && ~(obj2._0024ctturm ? 1u : 0u) == 0)
					{
						_0024zZFFGA obj3 = obj._0024XAASAs;
						if (obj._0024XAASAs == null)
						{
							goto IL_0a9b;
						}
						_0024zZFFGA obj4 = obj2._0024XAASAs;
						if (obj._0024XAASAs._0024yOjqiO)
						{
							if (obj2._0024XAASAs == null)
							{
								goto IL_0a9b;
							}
							if (obj2._0024XAASAs._0024yOjqiO)
							{
								bool flag = obj3._0024zGZDxA != obj4._0024zGZDxA;
								bool flag2 = !flag;
								object obj5 = !flag2;
								if (obj5 == null && WarCorpse._0024RDPaOs)
								{
									Vector3 vector = obj2._0024XAASAs._0024RDPaOs;
									Vector3 vector2 = obj._0024XAASAs._0024RDPaOs;
									float num = _1 - _1;
									object obj7 = default;
									object obj6 = obj7 - obj7;
									object obj9 = default;
									object obj8 = obj9 - obj9;
									float num2 = obj._0024XAASAs._0024rBVOZE;
									float num3 = obj2._0024XAASAs._0024rBVOZE;
									float num4 = num2 + num3;
									Vector3 vector3 = obj2._0024XAASAs._0024RNniif;
									Vector3 vector4 = obj._0024XAASAs._0024RNniif;
									float num5 = num3 - num3;
									object obj10 = obj7 - obj7;
									object obj11 = obj9 - obj9;
									float num6 = num * num5;
									object obj12 = obj6 * obj10;
									float num7 = num6 + (float)obj12;
									object obj13 = obj8 * obj11;
									float num8 = num4;
									// not recovered: Unmanaged memory load: [A1DBC0]
									float num9 = num8 + 0f;
									float num10 = (float)obj13 + num7;
									float num11 = num4;
									// not recovered: Unmanaged memory load: [A1D9F8]
									float num12 = num11 - 0f;
									bool flag3 = num12 < 0f;
									bool flag4 = num12 == 0f;
									// not recovered: Unmanaged memory load: [A1D9F8]
									object obj14 = num4 ^ 0;
									object obj15 = num4 ^ num12;
									object obj16 = obj14 & obj15;
									bool flag5 = (nint)obj16 < 0;
									float num13 = num9 * 5f;
									bool flag6 = flag3 == flag5;
									object obj17 = !flag4;
									object obj18 = flag6 & obj17;
									object obj19 = ~obj18;
									bool flag7;
									bool flag8;
									bool flag9;
									if (obj19 == null)
									{
										flag7 = num10 < 0f;
										flag8 = num10 == 0f;
										object obj20 = num10 ^ num10;
										object obj21 = num10 & obj20;
										flag9 = (nint)obj21 < 0;
									}
									else
									{
										flag9 = false;
										flag8 = true;
										flag7 = false;
									}
									bool flag10 = flag7 == flag9;
									object obj22 = !flag8;
									object obj23 = flag10 & obj22;
									object obj24 = ~obj23;
									double num14 = ((obj24 != null) ? (-1.5) : ((double)num13));
									double num15 = num14 * (double)_1;
									double num16 = (double)_0024senZHS + num15;
									if (!(num16 < 0.0))
									{
										if (num16 > 1.0)
										{
											_0024senZHS = 1f;
										}
										else
										{
											_0024senZHS = (float)num16;
											// not recovered: Unmanaged memory load: [A1DBBC]
											bool flag11 = num16 < 0.0;
											object obj25 = !flag11;
											double num17 = num16;
											// not recovered: Unmanaged memory load: [A1DBBC]
											double num18 = num17 - 0.0;
											bool flag12 = num18 == 0.0;
											object obj26 = ~obj25;
											object obj27 = obj26 | flag12;
											if (obj27 != null)
											{
												return;
											}
										}
										Vector3 vector5 = obj._0024XAASAs._0024RNniif;
										Vector3 vector6 = obj2._0024XAASAs._0024RNniif;
										float time = Time.time;
										object obj28;
										if (!(time > _0024DTOHAR))
										{
											obj28 = 1;
										}
										else
										{
											double num19 = num16 + num16;
											float num20 = num13 + num13;
											float time2 = Time.time;
											bool flag13 = _0024senZHS < 0f;
											double num21 = 0.0;
											if (!flag13)
											{
												bool flag14 = !((double)_0024senZHS > 1.0);
												num21 = _0024senZHS;
												if (!flag14)
												{
													num21 = 1.0;
												}
											}
											double num22 = num19 * 0.5;
											float num23 = num20 * 0.5f;
											double num24 = num21;
											// not recovered: Unmanaged memory load: [A1DC78]
											double num25 = num24 * 0.0;
											// not recovered: Unmanaged memory load: [A1DE08]
											num13 = 0f;
											double num26 = num25;
											// not recovered: Unmanaged memory load: [A1DE08]
											double num27 = num26 + 0.0;
											float num28 = time2 + (float)num27;
											_0024DTOHAR = num28;
											GoreChoice goreChoice = GoreChoice._0024ZMneaX;
											if ((bool)goreChoice)
											{
												GoreChoice goreChoice2 = GoreChoice._0024ZMneaX;
												if ((object)goreChoice2 == null)
												{
													goto IL_0a9b;
												}
												float num29 = _0024senZHS;
												// not recovered: Unmanaged memory load: [A1DF3C]
												float num30 = num29 * 0f;
												float _2 = num30 + 0.25f;
												bool flag15 = GoreChoice._0024MQXyVF(goreChoice2.stretches, (Vector3)num22, _2, 9f);
												num13 = num23;
											}
											float num31 = _0024senZHS;
											float num32 = _0024senZHS;
											// not recovered: Unmanaged memory load: [A1DF3C]
											float num33 = num32 - 0f;
											bool flag16 = num33 < 0f;
											bool flag17 = num33 == 0f;
											float num34 = _0024senZHS;
											// not recovered: Unmanaged memory load: [A1DF3C]
											object obj29 = num34 ^ 0;
											object obj30 = _0024senZHS ^ num33;
											object obj31 = obj29 & obj30;
											bool flag18 = (nint)obj31 < 0;
											bool flag19 = flag16 == flag18;
											object obj32 = !flag19;
											object obj33 = obj32 | flag17;
											float num35 = _0024senZHS;
											// not recovered: Unmanaged memory load: [A1DF3C]
											if (num35 > 0f)
											{
												Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
												float num36 = _0024senZHS;
												// not recovered: Unmanaged memory load: [A1DB10]
												float num37 = num36 * 0f;
												float num38 = num37;
												// not recovered: Unmanaged memory load: [A1D9F8]
												float _3 = num38 + 0f;
												// not recovered: Unmanaged memory load: [A1DF3C]
												GunFX._0024qtYPYC((Vector3)num22, (Vector3)0, _3);
												num31 = _0024senZHS;
												num13 = num23;
											}
											double num39 = (double)num31 * 0.5;
											float num40 = (float)num39;
											// not recovered: Unmanaged memory load: [A1DAC0]
											float _4 = num40 + 0f;
											// not recovered: Unmanaged memory load: [A1DDC8]
											_0024HuNPDX(0, _4, 0f);
											double num41 = (double)_0024senZHS * 0.5;
											float num42 = (float)num41;
											// not recovered: Unmanaged memory load: [A1DAC0]
											float _5 = num42 + 0f;
											// not recovered: Unmanaged memory load: [A1DDC8]
											_0024HuNPDX(1, _5, 0f);
											obj28 = obj33;
										}
										if ((double)_0024senZHS < 1.0)
										{
											return;
										}
										_0024senZHS = 0f;
										Vector3 vector7 = obj._0024XAASAs._0024RNniif;
										Vector3 vector8 = obj2._0024XAASAs._0024RNniif;
										if ((object)obj3._0024zGZDxA != null)
										{
											if (!obj3._0024zGZDxA._0024Kahcmf(obj3._0024jFwhUY, obj4._0024jFwhUY, (Vector3)1.0, (Vector3)1.0, out var _6, out var _7, out var _8, out var _9))
											{
												return;
											}
											// not recovered: Method not found @198C704
											if (_9)
											{
												if (!obj3._0024zGZDxA._0024gTCcfV(_8))
												{
													return;
												}
											}
											else
											{
												double num43 = 1.0 * 1.5;
												if (!Blades._0024lBYxAw(obj3._0024zGZDxA, _6, _7, _8, (Vector3)num43))
												{
													return;
												}
											}
											if (_9)
											{
												WarNet._0024BShGbd(obj3._0024zGZDxA, _8);
												if (obj28 != null)
												{
												}
												GunFX._0024VxwcOq(_7, _2: true);
											}
											if (!(time > _0024DTOHAR))
											{
											}
											// not recovered: Unmanaged memory load: [A1DB10]
											_0024HuNPDX(0, 1f, 0f);
											// not recovered: Unmanaged memory load: [A1DB10]
											_0024HuNPDX(1, 1f, 0f);
											return;
										}
										goto IL_0a9b;
									}
								}
							}
						}
					}
					_0024senZHS = 0f;
					return;
				}
			}
		}
		goto IL_0a9b;
		IL_0a9b:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0x19C48BC", Offset = "0x19C08BC", Length = "0x64")]
	public void _0024ryxRmB(int _1)
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		if (hands != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_012c;
			}
			object obj5 = hands + _1;
			// not recovered: Unmanaged memory load: [v57 @ X8_v6+20]
			_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
			_0024kAOLoP = true;
			// not recovered: Unmanaged memory load: [v57 @ X8_v6+20]
			_0024nLnkyX((_0024ZSYPRu)0);
			_0024kAOLoP = false;
			// not recovered: Unmanaged memory load: [v57 @ X8_v6+20]
			if ((nint)0 != 0)
			{
				obj6._0024bAeakI = true;
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_012c;
		IL_012c:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0x19B9DB4", Offset = "0x19B5DB4", Length = "0x528")]
	private void _0024nLnkyX(_0024ZSYPRu _1)
	{
		_0024ZSYPRu obj = default;
		object obj14;
		if (obj != null)
		{
			bool flag = (byte)(~(obj._0024MVTLNc ? 1u : 0u)) != 0;
			GunHands gunHands = this;
			if (!flag)
			{
				_0024yQbkfy();
				gunHands = this;
			}
			if (~(obj._0024pGJhbq ? 1u : 0u) == 0)
			{
				object obj2 = this + 664;
				obj._0024pGJhbq = false;
				_0024vRUaeC = null;
				// not recovered: Method not found @1833880
			}
			bool flag2 = (byte)(~(obj._0024hSIqcX ? 1u : 0u)) != 0;
			_0024ZSYPRu obj3 = (_0024ZSYPRu)(object)gunHands;
			if (!flag2)
			{
				Blades._0024Zbilyy(obj);
				obj3 = obj;
			}
			if (~(obj._0024FskLXs ? 1u : 0u) == 0)
			{
				Radios._0024ECPdoz(obj);
				obj3 = obj;
			}
			bool flag3 = (byte)(~(obj._0024ctturm ? 1u : 0u)) != 0;
			GunHands gunHands2 = (GunHands)(object)obj3;
			if (!flag3)
			{
				Vector3 vector = obj._0024SMYvNF;
				// not recovered: Unmanaged memory load: [v379 @ X1_v20 (GunHands+$ZSYPRu)+14C]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v379 @ X1_v20 (GunHands+$ZSYPRu)+150]
				object obj5 = 0;
				_0024uhlGDY(obj, obj._0024XMoqKF, obj._0024SMYvNF);
				gunHands2 = this;
			}
			if (~(obj._0024xEToiG ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v461 @ X8_v33+98]
				object obj8 = 0;
				bool flag4 = (UnityEngine.Object)obj8;
				bool flag5 = !flag4;
				gunHands2 = (GunHands)flag4;
				if (!flag5)
				{
					object obj9 = obj6;
					// not recovered: Unmanaged memory load: [v498 @ X8_v37+98]
					object obj10 = 0;
					if (obj10 == null)
					{
						goto IL_0867;
					}
					((Vehicles)obj10)._0024bEPrUw(obj);
					gunHands2 = (GunHands)obj10;
				}
			}
			obj._0024xEToiG = false;
			gunHands2._0024oIPYkI(obj);
			object obj11 = obj + 72;
			bool flag6 = (byte)(~(obj._0024xEToiG ? 1u : 0u)) != 0;
			object obj12 = !flag6;
			if (obj12 == null)
			{
			}
			if ((bool)(UnityEngine.Object)obj11)
			{
				if (obj11 == null)
				{
					goto IL_0867;
				}
				((Gun)obj11)._0024SNxNgT();
				obj11 = 0;
				// not recovered: Method not found @1833880
			}
			object obj13 = obj + 64;
			if ((bool)(UnityEngine.Object)obj13)
			{
				if (obj13 == null)
				{
					goto IL_0867;
				}
				_ = 4294967295L;
				obj13 = 0;
				// not recovered: Method not found @1833880
			}
			obj14 = obj + 104;
			if (!(UnityEngine.Object)obj14)
			{
				goto IL_05fa;
			}
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj15 = 1 - obj._0024hlTGix;
				bool flag7 = (nint)obj15 < array.Length;
				object obj16 = !flag7;
				if (obj16 != null)
				{
					goto IL_0875;
				}
				object obj17 = (object)hands + obj15;
				// not recovered: Unmanaged memory load: [v226 @ X8_v23+20]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v226 @ X8_v23+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v141 @ X24_v9+38]
					if (!(UnityEngine.Object)0)
					{
						goto IL_05a4;
					}
					// not recovered: Unmanaged memory load: [v141 @ X24_v9+38]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v141 @ X24_v9+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v227 @ X8_v28+434]
						if ((nint)0 == 0)
						{
							goto IL_05a4;
						}
						if (obj14 != null)
						{
							Transform transform = ((Component)obj14).transform;
							// not recovered: Unmanaged memory load: [v227 @ X8_v28+E8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v227 @ X8_v28+E8]
								Vector3 position = ((Transform)0).position;
								// not recovered: Unmanaged memory load: [v227 @ X8_v28+E8]
								Quaternion rotation = ((Transform)0).rotation;
								if ((object)transform != null)
								{
									transform.SetPositionAndRotation(obj._0024XMoqKF, (Quaternion)obj._0024XMoqKF);
									// not recovered: Unmanaged memory load: [v141 @ X24_v9+38]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v141 @ X24_v9+38]
										((Gun)0)._0024ZLzpCp();
										// not recovered: Unmanaged memory load: [v379 @ X1_v20 (GunHands+$ZSYPRu)+124]
										object obj5 = 0;
										// not recovered: Unmanaged memory load: [v379 @ X1_v20 (GunHands+$ZSYPRu)+120]
										object obj4 = 0;
										Vector3 vector = obj._0024XMoqKF;
										goto IL_05a4;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0867;
		IL_092a:
		int _2;
		_0024AdYpAH(obj, _2);
		return;
		IL_05a4:
		_0024RCEbBV((GunMag)obj14, _2: true);
		if (obj14 != null)
		{
			((GunMag)obj14)._0024hZESaB(obj._0024XMoqKF);
			obj._0024zsIrrk = null;
			// not recovered: Method not found @1833880
			goto IL_05fa;
		}
		goto IL_0867;
		IL_0731:
		_0024Thtetg(obj);
		return;
		IL_0867:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0875;
		IL_05fa:
		object obj20 = obj + 112;
		if ((bool)(UnityEngine.Object)obj20)
		{
			if (obj20 == null)
			{
				goto IL_0867;
			}
			((VestPickup)obj20)._0024tYomgm(obj._0024XMoqKF);
			obj._0024SaeuOU = null;
			// not recovered: Method not found @1833880
		}
		if ((bool)obj._0024iQuVTs)
		{
			_0024JtVfEr(obj);
		}
		if (!obj._0024wSjgHQ)
		{
			return;
		}
		if (~(_0024kAOLoP ? 1u : 0u) == 0)
		{
			bool flag8 = Traitors._0024RNniif;
			bool flag9 = !flag8;
			object obj21 = !flag9;
			if (obj21 == null)
			{
				goto IL_0731;
			}
		}
		else
		{
			int num = _0024tzpUKc(obj._0024qEJIHU, obj._0024wSjgHQ);
			if (!Traitors._0024RNniif)
			{
				int num2 = (int)(num & 0x80000000L);
				bool flag10 = num2 == 0;
				object obj22 = !flag10;
				if (obj22 != null)
				{
					goto IL_0731;
				}
				_2 = num;
				goto IL_092a;
			}
		}
		Gun gun = obj._0024wSjgHQ;
		if ((object)obj._0024wSjgHQ != null)
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v611 @ X9_v9+98]
			object obj25 = 0;
			if (obj25 != null)
			{
				if (((Traitors)obj25)._0024vdFSZv(gun.typeIndex))
				{
					_0024gjeomE(obj);
					return;
				}
				_0024yYgBtS();
				_2 = 0;
				goto IL_092a;
			}
		}
		goto IL_0867;
		IL_0875:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0x19C5180", Offset = "0x19C1180", Length = "0x17C")]
	private void _0024ztHoVq(_0024ZSYPRu _1)
	{
		object obj;
		if (_1 != null)
		{
			obj = _1 + 56;
			UnityEngine.Object obj2 = (UnityEngine.Object)obj;
			obj = 0;
			// not recovered: Method not found @1833880
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj3 = 1 - _1._0024hlTGix;
				bool flag = (nint)obj3 < array.Length;
				object obj4 = !flag;
				if (obj4 != null)
				{
					goto IL_02b8;
				}
				object obj5 = (object)hands + obj3;
				// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
				_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
					object obj7 = (nint)0 + (nint)64;
					if ((UnityEngine.Object)obj7 == (UnityEngine.Object)obj)
					{
						obj7 = 0;
						// not recovered: Method not found @1833880
						if (obj == null)
						{
							goto IL_02aa;
						}
						_ = 4294967295L;
					}
					// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
					object obj8 = (nint)0 + (nint)72;
					if ((UnityEngine.Object)obj8 == (UnityEngine.Object)obj)
					{
						if (obj == null)
						{
							goto IL_02aa;
						}
						((Gun)obj)._0024SNxNgT();
						obj8 = 0;
						// not recovered: Method not found @1833880
					}
					bool flag2 = obj6._0024GzQnpO == (UnityEngine.Object)obj;
					bool flag3 = !flag2;
					object obj9 = !flag3;
					GunHands gunHands = (GunHands)flag2;
					if (obj9 == null)
					{
						bool flag4 = obj6._0024wzNBVu == (UnityEngine.Object)obj;
						bool flag5 = !flag4;
						gunHands = (GunHands)flag4;
						if (flag5)
						{
							goto IL_023a;
						}
					}
					GunHands gunHands2 = gunHands;
					// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
					gunHands2._0024oIPYkI((_0024ZSYPRu)0);
					goto IL_023a;
				}
			}
		}
		goto IL_02aa;
		IL_02aa:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02b8;
		IL_023a:
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [v43 @ X19_v4 (UnityEngine.Object)+434]
			if ((nint)0 != 0)
			{
				((Gun)obj)._0024ZLzpCp();
			}
			_ = 4294967295L;
			_ = 0;
			((Gun)obj)._0024oIdKWi();
			_ = 0;
			return;
		}
		goto IL_02aa;
		IL_02b8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DF5")]
	[Address(RVA = "0x19C52FC", Offset = "0x19C12FC", Length = "0x3E4")]
	public void _0024xhpKpn()
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		if (hands == null)
		{
			goto IL_06b6;
		}
		object obj = array.Length;
		object obj4;
		if (array.Length >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = 0;
			obj4 = 0;
			GunHands gunHands = this;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj5 = !flag;
				if (obj5 != null)
				{
					break;
				}
				object obj6 = (object)array + obj3;
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				_0024ZSYPRu obj7 = (_0024ZSYPRu)0;
				GunHands gunHands2 = gunHands;
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				gunHands2._0024oIPYkI((_0024ZSYPRu)0);
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				if ((nint)0 == 0)
				{
					goto IL_06b6;
				}
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				object obj8 = (nint)0 + (nint)72;
				bool flag2 = obj4 == null;
				object obj9 = !flag2;
				if (obj9 == null)
				{
					obj4 = 1;
				}
				if ((bool)(UnityEngine.Object)obj8)
				{
					if (obj8 == null)
					{
						goto IL_06b6;
					}
					((Gun)obj8)._0024SNxNgT();
				}
				obj7._0024iBGtKe = null;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				object obj10 = (nint)0 + (nint)64;
				if ((bool)(UnityEngine.Object)obj10)
				{
					object obj11 = obj10;
					if (obj10 == null)
					{
						goto IL_06b6;
					}
					long num = 4294967295L;
				}
				obj7._0024bCnyMw = null;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				object obj12 = (nint)0 + (nint)104;
				if ((bool)(UnityEngine.Object)obj12)
				{
					if (obj12 == null)
					{
						goto IL_06b6;
					}
					GameObject obj13 = ((Component)obj12).gameObject;
					UnityEngine.Object.Destroy(obj13);
				}
				obj7._0024zsIrrk = null;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
				object obj14 = (nint)0 + (nint)112;
				if ((bool)(UnityEngine.Object)obj14)
				{
					if (obj14 == null)
					{
						goto IL_06b6;
					}
					object obj15 = obj2;
					// not recovered: Unmanaged memory load: [v649 @ X8_v42+98]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [v645 @ X8_v43+4]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v645 @ X8_v43+8]
					object obj18 = 0;
					Vector3 vector = (Vector3)obj16;
					((VestPickup)obj14)._0024tYomgm((Vector3)obj16);
				}
				obj7._0024SaeuOU = null;
				// not recovered: Method not found @1833880
				bool flag3 = obj7._0024iQuVTs;
				bool flag4 = !flag3;
				gunHands = (GunHands)flag3;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
					_0024JtVfEr((_0024ZSYPRu)0);
					gunHands = this;
				}
				if (~(obj7._0024ctturm ? 1u : 0u) == 0)
				{
					object obj19 = obj2;
					// not recovered: Unmanaged memory load: [v660 @ X8_v40+98]
					object obj20 = 0;
					Vector3 vector = (Vector3)obj20;
					// not recovered: Unmanaged memory load: [v663 @ X8_v41+4]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v663 @ X8_v41+8]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v237 @ X8_v33+20]
					_0024uhlGDY((_0024ZSYPRu)0, (Vector3)obj20, (Vector3)obj20);
					gunHands = this;
				}
				obj = array.Length;
				obj3++;
				if ((nint)obj3 < array.Length)
				{
					continue;
				}
				goto IL_0839;
			}
			goto IL_0774;
		}
		obj4 = 0;
		goto IL_0839;
		IL_0774:
		throw new IndexOutOfRangeException();
		IL_08cb:
		Gun[] array2 = holsters;
		if (holsters == null)
		{
			goto IL_06b6;
		}
		object obj21 = 0;
		object obj22 = 32;
		object obj23 = obj4;
		_0024ZSYPRu[] array3 = array;
		while (true)
		{
			bool flag5 = (nint)obj21 >= array2.Length;
			obj4 = obj23;
			array = array3;
			if (!flag5)
			{
				bool flag6 = (nint)obj21 < array2.Length;
				object obj24 = !flag6;
				if (obj24 != null)
				{
					break;
				}
				object obj25 = (object)array2 + obj21;
				object obj26 = (object)array2 + obj22;
				int num2 = 0;
				// not recovered: Method not found @1833880
				bool flag7 = obj23 == null;
				object obj27 = !flag7;
				if (obj27 == null)
				{
					obj23 = 1;
				}
				// not recovered: Unmanaged memory load: [v83 @ X9_v5+20]
				if ((bool)(UnityEngine.Object)0)
				{
					bool flag8 = array3 == null;
					object obj28 = !flag8;
					if (obj28 == null)
					{
						array3 = (_0024ZSYPRu[])1;
					}
					// not recovered: Unmanaged memory load: [v83 @ X9_v5+20]
					WarNet._0024phFFAo((Gun)0);
				}
				array2 = holsters;
				obj21++;
				obj22 += 8;
				bool flag9 = holsters == null;
				object obj29 = !flag9;
				obj4 = obj23;
				array = array3;
				if (obj29 != null)
				{
					continue;
				}
				goto IL_06b6;
			}
			bool flag10 = obj4 == null;
			object obj30 = !flag10;
			if (obj30 == null)
			{
			}
			object _ = this + 528;
			if ((bool)_0024fLoKiv)
			{
				bool flag11 = array == null;
				object obj31 = !flag11;
				if (obj31 == null)
				{
				}
				WarNet._0024phFFAo((Gun)_);
			}
			_ = 0;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_0774;
		IL_0839:
		_0024ZSYPRu[] array4 = hands;
		if (hands == null)
		{
			goto IL_06b6;
		}
		object obj32 = array4.Length;
		if (array4.Length >= 1)
		{
			object obj33 = 0;
			array = null;
			while (true)
			{
				bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
				object obj34 = !flag12;
				if (obj34 != null)
				{
					break;
				}
				object obj35 = (object)hands + obj33;
				// not recovered: Unmanaged memory load: [v241 @ X8_v24+20]
				_0024ZSYPRu obj36 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v241 @ X8_v24+20]
				if ((nint)0 == 0)
				{
					goto IL_06b6;
				}
				bool flag13 = obj4 == null;
				object obj37 = !flag13;
				if (obj37 == null)
				{
					obj4 = 1;
				}
				if ((bool)obj36._0024wSjgHQ)
				{
					// not recovered: Unmanaged memory load: [v241 @ X8_v24+20]
					_0024ztHoVq((_0024ZSYPRu)0);
					bool flag14 = array == null;
					object obj38 = !flag14;
					if (obj38 == null)
					{
						array = (_0024ZSYPRu[])1;
					}
					WarNet._0024phFFAo(obj36._0024wSjgHQ);
				}
				obj32 = array4.Length;
				obj33++;
				if ((nint)obj33 < array4.Length)
				{
					continue;
				}
				goto IL_08cb;
			}
			goto IL_0774;
		}
		array = null;
		goto IL_08cb;
		IL_06b6:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000DF6")]
	[Address(RVA = "0x19C56E0", Offset = "0x19C16E0", Length = "0x80")]
	public void _0024mUsgcC()
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		_0024kAOLoP = true;
		if (array.Length >= 1)
		{
			object obj = array.Length & 0xFFFFFFFFL;
			object obj2 = array + 32;
			object obj3 = 0;
			do
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj4 = !flag;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [v80 @ X22_v5+v82 @ X21_v6*8]
					_0024nLnkyX((_0024ZSYPRu)0);
					obj = array.Length;
					obj3++;
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				throw new NullReferenceException();
			}
			while ((nint)obj3 < array.Length);
		}
		_0024kAOLoP = false;
	}

	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0x19C5760", Offset = "0x19C1760", Length = "0x24")]
	public void _0024oJorvO()
	{
		if (~(_0024NKXjQr ? 1u : 0u) == 0)
		{
			_0024mUsgcC();
			_0024tqyxod();
		}
	}

	[Token(Token = "0x6000DF8")]
	[Address(RVA = "0x19C3F28", Offset = "0x19BFF28", Length = "0x1DC")]
	private void _0024zvWuTf(_0024ZSYPRu _1, Gun _2)
	{
		if (_1 != null)
		{
			object obj = _1 + 56;
			obj = _2;
			// not recovered: Method not found @1833880
			if ((object)_2 != null)
			{
				_2._0024YigsTH = _1._0024hlTGix;
				float time = Time.time;
				_2._0024HVLGBM = time;
				_2._0024lMBnxl(_1: false);
				if ((bool)_2._0024iVIMjA)
				{
					if ((object)_2._0024iVIMjA == null)
					{
						goto IL_0261;
					}
					_2._0024iVIMjA.isKinematic = true;
				}
				// not recovered: Unmanaged memory load: [3CD63C0]
				object obj2 = 0;
				// not recovered: Method not found @1E46204
				object obj3 = default;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v96 @ X0_v17+18]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v96 @ X0_v17+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_01f3;
					}
					object obj5 = obj3 + 32;
					object obj6 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
						object obj7 = !flag;
						if (obj7 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v54 @ X24_v5+v56 @ X23_v8*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v54 @ X24_v5+v56 @ X23_v8*8]
							((Collider)0).enabled = false;
							// not recovered: Unmanaged memory load: [v96 @ X0_v17+18]
							obj4 = 0;
							obj6++;
							object obj8 = obj6;
							// not recovered: Unmanaged memory load: [v96 @ X0_v17+18]
							if ((nint)obj8 < 0)
							{
								continue;
							}
							goto IL_01f3;
						}
						goto IL_0261;
					}
					goto IL_026f;
				}
			}
		}
		goto IL_0261;
		IL_026f:
		throw new IndexOutOfRangeException();
		IL_01f3:
		// not recovered: Unmanaged memory load: [3CD54F8]
		object _3 = 0;
		WarNet._0024QvmyUG(_2);
		Vector3 _4 = _1._0024qEJIHU;
		// not recovered: Unmanaged memory load: [A1D960]
		_0024iiGCsC((string)_3, _4, 0f);
		int _5 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DC98]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_5, num, 0f);
		return;
		IL_0261:
		NullReferenceException ex = new NullReferenceException();
		goto IL_026f;
	}

	[Token(Token = "0x6000DF9")]
	[Address(RVA = "0x19C5964", Offset = "0x19C1964", Length = "0x230")]
	public void _0024cEkPnQ(Gun _1)
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0 || !_1)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		if (hands == null)
		{
			goto IL_0427;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			return;
		}
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			object obj5 = (object)hands + obj2;
			// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
			_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
			object obj8;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
				object obj7 = (nint)0 + (nint)64;
				if ((UnityEngine.Object)obj7 == _1)
				{
					obj7 = 0;
					// not recovered: Method not found @1833880
					if ((object)_1 != null)
					{
						_1._0024geXtMp = -1;
						// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
						obj8 = (nint)0 + (nint)72;
						bool flag2 = (UnityEngine.Object)obj8 == _1;
						bool flag3 = !flag2;
						object obj9 = !flag3;
						object obj10 = 0;
						if (obj9 != null)
						{
							goto IL_022e;
						}
						goto IL_024f;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
					obj8 = (nint)0 + (nint)72;
					if (!((UnityEngine.Object)obj8 == _1))
					{
						goto IL_024f;
					}
					bool flag4 = (object)_1 == null;
					object obj10 = 0;
					if (!flag4)
					{
						goto IL_022e;
					}
				}
			}
			goto IL_0427;
			IL_024f:
			bool flag5 = obj6._0024GzQnpO == _1;
			bool flag6 = !flag5;
			object obj11 = !flag6;
			GunHands gunHands = (GunHands)flag5;
			if (obj11 == null)
			{
				bool flag7 = obj6._0024wzNBVu == _1;
				bool flag8 = !flag7;
				gunHands = (GunHands)flag7;
				if (flag8)
				{
					goto IL_02ec;
				}
			}
			GunHands gunHands2 = gunHands;
			// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
			gunHands2._0024oIPYkI((_0024ZSYPRu)0);
			goto IL_02ec;
			IL_022e:
			_1._0024SNxNgT();
			obj8 = 0;
			// not recovered: Method not found @1833880
			goto IL_024f;
			IL_02ec:
			// not recovered: Unmanaged memory load: [v266 @ X8_v12+20]
			object obj12 = (nint)0 + (nint)56;
			bool flag9 = (UnityEngine.Object)obj12 != _1;
			bool flag10 = !flag9;
			object obj13 = !flag10;
			if (obj13 == null)
			{
				obj12 = 0;
				// not recovered: Method not found @1833880
				if ((object)_1 == null)
				{
					goto IL_0427;
				}
				_1._0024YigsTH = -1;
				_1._0024slufuB = 0f;
				_1._0024CDvhrV = false;
				_1._0024lMBnxl(_1: false);
				_1._0024oIdKWi();
				bool flag11 = obj3 == null;
				object obj14 = !flag11;
				if (obj14 == null)
				{
					obj3 = 1;
				}
				int _2 = obj6._0024hlTGix;
				// not recovered: Unmanaged memory load: [A1DB10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [A1DBBC]
				_0024HuNPDX(_2, num, 0f);
			}
			obj = array.Length;
			obj2++;
			if ((nint)obj2 >= array.Length)
			{
				return;
			}
		}
		goto IL_0435;
		IL_0427:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0435;
		IL_0435:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DFA")]
	[Address(RVA = "0x19C4D98", Offset = "0x19C0D98", Length = "0x3E8")]
	private void _0024Thtetg(_0024ZSYPRu _1)
	{
		Gun gun;
		float num = default;
		object obj;
		if (_1 != null)
		{
			obj = _1 + 56;
			gun = (Gun)obj;
			bool flag = (byte)(~(_0024kAOLoP ? 1u : 0u)) != 0;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
				num = 0f;
				if (Drones._0024qJELVR((Gun)obj, _1._0024XMoqKF))
				{
					_0024ztHoVq(_1);
					WarNet._0024phFFAo((Gun)obj);
					return;
				}
			}
			obj = 0;
			// not recovered: Method not found @1833880
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj3 = 1 - _1._0024hlTGix;
				bool flag2 = (nint)obj3 < array.Length;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					goto IL_0661;
				}
				object obj5 = (object)hands + obj3;
				// not recovered: Unmanaged memory load: [v220 @ X8_v7+20]
				_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v220 @ X8_v7+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v220 @ X8_v7+20]
					object obj7 = (nint)0 + (nint)64;
					if ((UnityEngine.Object)obj7 == (UnityEngine.Object)obj)
					{
						obj7 = 0;
						// not recovered: Method not found @1833880
						if (obj == null)
						{
							goto IL_0653;
						}
						gun._0024geXtMp = -1;
					}
					// not recovered: Unmanaged memory load: [v220 @ X8_v7+20]
					object obj8 = (nint)0 + (nint)72;
					if ((UnityEngine.Object)obj8 == (UnityEngine.Object)obj)
					{
						if (obj == null)
						{
							goto IL_0653;
						}
						((Gun)obj)._0024SNxNgT();
						obj8 = 0;
						// not recovered: Method not found @1833880
					}
					bool flag3 = obj6._0024GzQnpO == (UnityEngine.Object)obj;
					bool flag4 = !flag3;
					object obj9 = !flag4;
					GunHands gunHands = (GunHands)flag3;
					if (obj9 == null)
					{
						bool flag5 = obj6._0024wzNBVu == (UnityEngine.Object)obj;
						bool flag6 = !flag5;
						gunHands = (GunHands)flag5;
						if (flag6)
						{
							goto IL_02c2;
						}
					}
					GunHands gunHands2 = gunHands;
					// not recovered: Unmanaged memory load: [v220 @ X8_v7+20]
					gunHands2._0024oIPYkI((_0024ZSYPRu)0);
					goto IL_02c2;
				}
			}
		}
		goto IL_0653;
		IL_0649:
		WarNet._0024PIVREI((Gun)obj);
		return;
		IL_02c2:
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CD5398]
			object obj10 = 0;
			gun._0024YigsTH = -1;
			gun._0024slufuB = 0f;
			((Gun)obj)._0024oIdKWi();
			// not recovered: Method not found @1E46280
			object obj11 = default;
			if (obj11 != null)
			{
				// not recovered: Unmanaged memory load: [v202 @ X0_v22+18]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v202 @ X0_v22+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_0412;
				}
				object obj13 = obj11 + 32;
				object obj14 = 0;
				while (true)
				{
					bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
					object obj15 = !flag7;
					if (obj15 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v167 @ X24_v6+v163 @ X23_v10*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v167 @ X24_v6+v163 @ X23_v10*8]
						((Collider)0).enabled = true;
						// not recovered: Unmanaged memory load: [v202 @ X0_v22+18]
						obj12 = 0;
						obj14++;
						object obj16 = obj14;
						// not recovered: Unmanaged memory load: [v202 @ X0_v22+18]
						if ((nint)obj16 < 0)
						{
							continue;
						}
						goto IL_0412;
					}
					goto IL_0653;
				}
				goto IL_0661;
			}
		}
		goto IL_0653;
		IL_0653:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0661;
		IL_0412:
		gun._0024CDvhrV = false;
		((Gun)obj)._0024lMBnxl(false);
		if (~(gun._0024CyNfqD ? 1u : 0u) == 0)
		{
			((Gun)obj)._0024ZLzpCp();
		}
		if ((bool)gun._0024iVIMjA)
		{
			if ((object)gun._0024iVIMjA != null)
			{
				gun._0024iVIMjA.isKinematic = false;
				Vector3 angularVelocity = _1._0024SMYvNF;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+14C]
				float num2 = 0f;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+150]
				float num3 = 0f;
				object obj17 = _1._0024SMYvNF * _1._0024SMYvNF;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+14C]
				float num4 = 0f;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+14C]
				float num5 = num4 * 0f;
				float num6 = (float)obj17 + num5;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+150]
				float num7 = 0f;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+150]
				float num8 = num7 * 0f;
				float num9 = num8 + num6;
				float num10 = maxDropSpin * maxDropSpin;
				if (num9 > num10)
				{
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					num8 = (float)_1._0024SMYvNF / num10;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+14C]
					num = 0f / num10;
					angularVelocity = (Vector3)(maxDropSpin * num8);
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+150]
					float num11 = 0f / num10;
					num2 = maxDropSpin * num;
					num3 = maxDropSpin * num11;
				}
				if ((object)gun._0024iVIMjA != null)
				{
					Vector3 worldCenterOfMass = gun._0024iVIMjA.worldCenterOfMass;
					float num12 = num8;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
					float num13 = num12 - 0f;
					float num14 = num;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
					float num15 = num14 - 0f;
					float num16 = num2 * num15;
					float num17 = num3 * num13;
					float num18 = num16 - num17;
					Vector3 linearVelocity = _1._0024XMoqKF + num18;
					gun._0024iVIMjA.linearVelocity = linearVelocity;
					if ((object)gun._0024iVIMjA != null)
					{
						gun._0024iVIMjA.angularVelocity = angularVelocity;
						goto IL_0649;
					}
				}
			}
			goto IL_0653;
		}
		goto IL_0649;
		IL_0661:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000DFB")]
	[Address(RVA = "0x19C2854", Offset = "0x19BE854", Length = "0x2CC")]
	private void _0024dAcJdH(_0024ZSYPRu _1, Gun _2)
	{
		object obj = _1 + 64;
		obj = _2;
		// not recovered: Method not found @1833880
		_2._0024geXtMp = _1._0024hlTGix;
		Transform transform = _2.transform;
		Transform transform2 = _2.transform;
		Vector3 position = transform2.position;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
		object obj3 = default;
		object obj2 = 0 - obj3;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
		object obj5 = default;
		object obj4 = 0 - obj5;
		object obj6 = default;
		Vector3 vector = _1._0024qEJIHU - obj6;
		Vector3 vector2 = transform.InverseTransformDirection(vector);
		_1._0024ZLvRZY = vector;
		Vector3 vector3 = _0024UaddDy(_2, _1._0024qEJIHU);
		_1._0024pbHbyH = _1._0024qEJIHU;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
		_ = 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
		_ = 0;
		bool flag = _0024PKkjdg;
		bool flag2 = !flag;
		UnityEngine.Object obj7 = null;
		if (!flag2)
		{
			object obj8 = ((_1._0024hlTGix == 0) ? ((object)(_0024PKkjdg + 96)) : ((object)(_0024PKkjdg + 120)));
			obj7 = (UnityEngine.Object)obj8;
		}
		Quaternion quaternion2;
		if ((bool)obj7)
		{
			Transform transform3 = _2.transform;
			Quaternion rotation = transform3.rotation;
			Quaternion rotation2 = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
			Quaternion rotation3 = ((Transform)obj7).rotation;
			// not recovered: Not implemented instruction: "Instruction TRN2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj10 = default;
			object obj9 = _1._0024qEJIHU * obj10;
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj11 = _1._0024qEJIHU * _1._0024qEJIHU;
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj12 = _1._0024qEJIHU * _1._0024qEJIHU;
			object obj13 = obj9 + obj11;
			// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj14 = obj13 + obj12;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj15 = obj12 * _1._0024qEJIHU;
			quaternion2 = (Quaternion)(obj14 - obj15);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v250 @ X8_v14+98]
			object obj18 = 0;
			quaternion2 = (Quaternion)obj18;
		}
		_1._0024Mxemte = quaternion2;
		if ((bool)otherHandGrab)
		{
			AudioClip _3 = otherHandGrab;
			Vector3 _4 = _1._0024qEJIHU;
			// not recovered: Unmanaged memory load: [A1DF48]
			_0024pBebzH(_3, _4, 0f);
		}
		int _5 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_5, 0.25f, 0f);
	}

	[Token(Token = "0x6000DFC")]
	[Address(RVA = "0x19C2B20", Offset = "0x19BEB20", Length = "0x2A0")]
	private void _0024wHNUAG(_0024ZSYPRu _1, Gun _2)
	{
		object obj = _1 + 72;
		obj = _2;
		// not recovered: Method not found @1833880
		bool flag = _0024PKkjdg;
		bool flag2 = !flag;
		UnityEngine.Object obj2 = null;
		if (!flag2)
		{
			object obj3 = ((_1._0024hlTGix == 0) ? ((object)(_0024PKkjdg + 96)) : ((object)(_0024PKkjdg + 120)));
			obj2 = (UnityEngine.Object)obj3;
		}
		object obj5 = default;
		object obj13 = default;
		Quaternion quaternion2;
		if ((bool)obj2)
		{
			Transform transform = _2.transform;
			Quaternion rotation = transform.rotation;
			Quaternion rotation2 = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
			Quaternion rotation3 = ((Transform)obj2).rotation;
			// not recovered: Not implemented instruction: "Instruction TRN2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj6 = default;
			object obj4 = obj5 * obj6;
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj8 = default;
			object obj7 = obj8 * obj5;
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj9 = obj5 * obj8;
			object obj10 = obj4 + obj7;
			// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
			object obj11 = obj4 - obj7;
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			object obj12 = obj10 + obj9;
			obj13 = obj11 - obj9;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj14 = obj9 * obj5;
			quaternion2 = (_1._0024Mxemte = (Quaternion)(obj12 - obj14));
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v258 @ X8_v12+98]
			object obj17 = 0;
			quaternion2 = (Quaternion)obj17;
			_1._0024Mxemte = (Quaternion)obj17;
		}
		_2._0024VRPWtZ = true;
		Transform transform2 = _2.transform;
		Vector3 position = transform2.position;
		Transform transform3 = _2.transform;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
		object obj18 = 0 - obj13;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
		object obj19 = 0 - obj5;
		object obj20 = _1._0024qEJIHU - quaternion2;
		Vector3 forward = transform3.forward;
		object obj21 = obj20 * quaternion2;
		object obj22 = obj19 * obj5;
		object obj23 = obj21 + obj22;
		object obj24 = obj18 * obj13;
		float num = (float)obj24 + (float)obj23;
		_1._0024FBQaWr = num;
		_1._0024IBRtwS = _2._0024Ywsolz;
		int _3 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_3, 0.25f, 0f);
	}

	[Token(Token = "0x6000DFD")]
	[Address(RVA = "0x19C3314", Offset = "0x19BF314", Length = "0xA0")]
	private void _0024sfFbBL(_0024ZSYPRu _1, GunMag _2)
	{
		object obj = _1 + 104;
		obj = _2;
		// not recovered: Method not found @1833880
		_ = 1;
		_2._0024PmJyKj();
		int _3 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DB10]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_3, num, 0f);
	}

	[Token(Token = "0x6000DFE")]
	[Address(RVA = "0x19C0CBC", Offset = "0x19BCCBC", Length = "0x2AC")]
	private bool _0024Ivculs(Vector3 _1, Gun _2)
	{
		if ((object)_2 == null)
		{
			goto IL_0345;
		}
		if (!_2.rack)
		{
			goto IL_025a;
		}
		bool flag = _2.action == GunAction.Pump;
		bool result = false;
		float num2;
		object obj3;
		object obj4;
		if (!flag)
		{
			bool flag2 = _2.action == GunAction.Revolver;
			result = false;
			if (!flag2)
			{
				if ((object)_2.rack != null)
				{
					Vector3 position = _2.rack.position;
					Transform transform = _2.transform;
					if ((object)transform != null)
					{
						Vector3 forward = transform.forward;
						if ((object)_2.rack != null)
						{
							Vector3 position2 = _2.rack.position;
							Transform transform2 = _2.transform;
							if ((object)transform2 != null)
							{
								float num = (float)_1 * _2.rackTravel;
								Vector3 _3 = _1 - num;
								Vector3 forward2 = transform2.forward;
								// not recovered: Unmanaged memory load: [A1DE44]
								object obj2 = default;
								object obj = obj2 * 0;
								Vector3 _4 = _1 + obj;
								num2 = _0024CVkeJJ(_1, _4, _3);
								if (_2.action != GunAction.Bolt)
								{
									float casingSize = _2.casingSize;
									// not recovered: Unmanaged memory load: [A1DE3C]
									if (!(casingSize > 0f))
									{
										obj3 = this + 40;
										obj4 = obj3;
										goto IL_0375;
									}
								}
								obj4 = this + 188;
								obj3 = this + 40;
								goto IL_0375;
							}
						}
					}
				}
				goto IL_0345;
			}
		}
		goto IL_0370;
		IL_0370:
		return result;
		IL_0345:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_025a:
		result = false;
		goto IL_0370;
		IL_0375:
		bool flag3 = Vehicles._0024RDPaOs;
		bool flag4 = !flag3;
		double num3 = 1.0;
		if (!flag4)
		{
			num3 = rideReach;
		}
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		double num4 = (double)obj4 * num3;
		if (!((double)num2 > num4))
		{
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [A1D90C]
			object obj6 = obj5 * 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) && (bool)_2.foregrip)
			{
				if ((object)_2.foregrip == null)
				{
					goto IL_0345;
				}
				Vector3 position3 = _2.foregrip.position;
				// not recovered: Method not found @1963D4C
				float num5 = num2 - (float)_1;
				bool flag5 = num5 < 0f;
				result = flag5;
			}
			else
			{
				result = true;
			}
			goto IL_0370;
		}
		goto IL_025a;
	}

	[Token(Token = "0x6000DFF")]
	[Address(RVA = "0x19C5B94", Offset = "0x19C1B94", Length = "0x440")]
	private Vector3 _0024UaddDy(Gun _1, Vector3 _2)
	{
		Vector3 result;
		object obj11;
		object obj17;
		if ((object)_1 != null)
		{
			Transform transform = _1.transform;
			if ((object)transform != null)
			{
				Quaternion rotation = transform.rotation;
				Quaternion rotation2 = default;
				Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
				Transform transform2 = _1.transform;
				if ((object)transform2 != null)
				{
					Vector3 position = transform2.position;
					Vector3 vector = _2 - _2;
					Vector3 vector2 = (Quaternion)_2 * vector;
					bool flag = _1.foregrip;
					bool flag2 = !flag;
					result = (Vector3)flag;
					if (!flag2)
					{
						bool flag3 = _1.shape;
						bool flag4 = !flag3;
						result = (Vector3)flag3;
						if (!flag4)
						{
							bool flag5 = _1.feed == GunFeed.Break;
							result = (Vector3)flag3;
							if (!flag5)
							{
								Transform transform3 = _1.transform;
								if ((object)transform3 != null)
								{
									Quaternion rotation3 = transform3.rotation;
									Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation2);
									if ((object)_1.foregrip != null)
									{
										Vector3 position2 = _1.foregrip.position;
										Transform transform4 = _1.transform;
										if ((object)transform4 != null)
										{
											Vector3 position3 = transform4.position;
											Vector3 vector3 = _2 - _2;
											object obj2 = default;
											object obj = obj2 - obj2;
											object obj4 = default;
											object obj3 = obj4 - obj4;
											Vector3 vector4 = (Quaternion)_2 * vector3;
											if (~(_1.uprightGrip ? 1u : 0u) == 0)
											{
												// not recovered: Unmanaged memory load: [A1DF64]
												object obj5 = obj2 + 0;
												if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
												{
													// not recovered: Unmanaged memory load: [A1DE4C]
													object obj6 = obj2 + 0;
													if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
													{
														goto IL_02b7;
													}
												}
												object obj7 = _2 - _2;
												// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
												object obj8 = obj7 * obj7;
												object obj9 = obj2 * obj2;
												object obj10 = obj8 + obj9;
												// not recovered: Unmanaged memory load: [A1DD00]
												if ((nint)obj10 < 0)
												{
													goto IL_02b7;
												}
												// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
												// not recovered: Unmanaged memory load: [A1DD00]
												nint num = 0;
												// not recovered: Unmanaged memory load: [A1DF8C]
												if (num > 0)
												{
													// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
													obj11 = 0 / obj4;
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CD4870]
													object obj12 = 0;
													object obj13 = obj12;
													// not recovered: Unmanaged memory load: [v636 @ X8_v32+98]
													object obj14 = 0;
													obj11 = obj14;
												}
												goto IL_0544;
											}
											// not recovered: Unmanaged memory load: [A1DC3C]
											object obj15 = obj4 + 0;
											if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
											{
												// not recovered: Unmanaged memory load: [A1DCD0]
												object obj16 = obj4 + 0;
												if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16))
												{
													goto IL_0354;
												}
											}
											obj17 = obj2 - obj2;
											object obj18 = _2 - _2;
											// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
											object obj19 = obj18 * obj18;
											object obj20 = obj17 * obj17;
											object obj21 = obj19 + obj20;
											// not recovered: Unmanaged memory load: [A1DD00]
											if ((nint)obj21 >= 0)
											{
												// not recovered: Method not found @198C704
												goto IL_03c2;
											}
											goto IL_0354;
										}
									}
								}
								goto IL_04af;
							}
						}
					}
					goto IL_04da;
				}
			}
		}
		goto IL_04af;
		IL_048b:
		result = (Vector3)_1.shape;
		goto IL_04da;
		IL_04da:
		return result;
		IL_04af:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_049d:
		result = (Vector3)_1.shape;
		goto IL_04da;
		IL_0354:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj22 = 0;
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v530 @ X8_v17+98]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v531 @ X8_v18+24]
		obj17 = 0;
		goto IL_03c2;
		IL_03c2:
		object obj25 = obj17;
		goto IL_05c8;
		IL_0544:
		obj25 = obj11;
		goto IL_05c8;
		IL_02b7:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v520 @ X8_v37+98]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [v521 @ X8_v38+54]
		obj11 = 0;
		goto IL_0544;
		IL_05c8:
		object obj29 = 0;
		while ((object)_1.shape != null)
		{
			object obj30 = obj29 * obj25;
			Vector3 _3 = _2 + obj30;
			float num2 = _1.shape._0024zmsMdS(_3);
			if (!(num2 > palmGap))
			{
				object obj31 = obj29;
				// not recovered: Unmanaged memory load: [A1DE1C]
				obj29 = obj31 + 0;
				object obj32 = obj29;
				// not recovered: Unmanaged memory load: [A1DD50]
				if ((nint)obj32 < 0)
				{
					continue;
				}
				goto IL_048b;
			}
			goto IL_049d;
		}
		goto IL_04af;
	}

	[Token(Token = "0x6000E00")]
	[Address(RVA = "0x19C09AC", Offset = "0x19BC9AC", Length = "0x310")]
	private bool _0024bLEmNG(Vector3 _1, Gun _2)
	{
		Vector3 vector;
		object obj = default;
		float num4 = default;
		object obj2;
		float num5;
		if ((object)_2 != null)
		{
			bool flag = _2.foregrip;
			bool flag2 = !flag;
			vector = _1;
			if (!flag2)
			{
				if ((object)_2.foregrip == null)
				{
					goto IL_049f;
				}
				Vector3 position = _2.foregrip.position;
				obj -= obj;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				bool flag3 = Vehicles._0024RDPaOs;
				bool flag4 = !flag3;
				double num = 1.0;
				if (!flag4)
				{
					num = rideReach;
				}
				float num2 = supportRadius;
				// not recovered: Unmanaged memory load: [A1DCE0]
				float num3 = num2 * 0f;
				vector = (Vector3)((double)num3 * num);
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector);
				num4 = num3;
				if (!flag5)
				{
					return true;
				}
			}
			if (!_2.muzzle)
			{
				goto IL_0491;
			}
			if ((bool)_2.foregrip)
			{
				if ((object)_2.foregrip != null)
				{
					Vector3 position2 = _2.foregrip.position;
					obj2 = obj;
					num5 = num4;
					goto IL_0521;
				}
			}
			else
			{
				Transform transform = _2.transform;
				if ((object)transform != null)
				{
					Vector3 position3 = transform.position;
					Transform transform2 = _2.transform;
					if ((object)transform2 != null)
					{
						Vector3 forward = transform2.forward;
						Vector3 vector2 = vector;
						// not recovered: Unmanaged memory load: [A1D9F8]
						object obj3 = vector2 * 0;
						float num6 = num4;
						// not recovered: Unmanaged memory load: [A1D9F8]
						float num7 = num6 * 0f;
						object obj4 = obj;
						// not recovered: Unmanaged memory load: [A1D9F8]
						object obj5 = obj4 * 0;
						vector += obj3;
						num5 = num4 + num7;
						obj2 = obj + obj5;
						obj = obj5;
						num4 = num7;
						goto IL_0521;
					}
				}
			}
		}
		goto IL_049f;
		IL_0491:
		return false;
		IL_0521:
		if ((object)_2.muzzle != null)
		{
			Vector3 position4 = _2.muzzle.position;
			Transform transform3 = _2.transform;
			if ((object)transform3 != null)
			{
				Vector3 forward2 = transform3.forward;
				Transform transform4 = _2.transform;
				if ((object)transform4 != null)
				{
					Vector3 vector3 = vector;
					// not recovered: Unmanaged memory load: [A1DBBC]
					object obj6 = vector3 * 0;
					float num8 = num4;
					// not recovered: Unmanaged memory load: [A1DBBC]
					float num9 = num8 * 0f;
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [A1DBBC]
					object obj8 = obj7 * 0;
					Vector3 vector4 = vector - obj6;
					float num10 = num4 - num9;
					object obj9 = obj - obj8;
					float num11 = num10 - num5;
					object obj10 = vector4 - vector;
					object obj11 = obj9 - obj2;
					Vector3 forward3 = transform4.forward;
					object obj12 = obj10 * vector;
					float num12 = num11 * (float)obj6;
					float num13 = (float)obj12 + num12;
					float num14 = (float)obj11 * num9;
					float num15 = num14 + num13;
					bool flag6 = num15 < 0f;
					object obj13 = !flag6;
					bool flag7 = num15 == 0f;
					object obj14 = ~obj13;
					object obj15 = obj14 | flag7;
					if (obj15 == null)
					{
						float num16 = _0024CVkeJJ(_1, vector, vector4);
						bool flag8 = Vehicles._0024RDPaOs;
						bool flag9 = !flag8;
						double num17 = 1.0;
						if (!flag9)
						{
							num17 = rideReach;
						}
						double num18 = (double)supportRadius * num17;
						float num19 = num16 - (float)num18;
						return num19 < 0f;
					}
					goto IL_0491;
				}
			}
		}
		goto IL_049f;
		IL_049f:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000E01")]
	[Address(RVA = "0x19C30D8", Offset = "0x19BF0D8", Length = "0x23C")]
	private bool _0024tynqdt(Vector3 _1, Gun _2)
	{
		if (!_2)
		{
			goto IL_0386;
		}
		object obj4;
		object obj5 = default;
		float num;
		float num2 = default;
		Vector3 vector;
		if ((object)_2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD63C0]
			object obj = 0;
			// not recovered: Method not found @1E46204
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v161 @ X0_v14+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v161 @ X0_v14+18]
				bool flag = (nint)0 < (nint)1;
				obj4 = obj5;
				num = num2;
				vector = _1;
				if (flag)
				{
					goto IL_0272;
				}
				object obj6 = obj5;
				float num3 = num2;
				Vector3 vector2 = _1;
				object obj7 = 0;
				while (true)
				{
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj8 = !flag2;
					if (obj8 != null)
					{
						break;
					}
					object obj9 = obj2 + obj7;
					// not recovered: Unmanaged memory load: [v209 @ X8_v18+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v209 @ X8_v18+20]
						if (((Collider)0).enabled)
						{
							// not recovered: Unmanaged memory load: [v209 @ X8_v18+20]
							Vector3 vector3 = ((Collider)0).ClosestPoint(_1);
							object obj10 = _1 - _1;
							float num4 = num2 - num2;
							obj6 = obj5 - obj5;
							object obj11 = obj10 * obj10;
							float num5 = num4 * num4;
							float num6 = (float)obj11 + num5;
							object obj12 = obj6 * obj6;
							vector2 = (Vector3)(obj12 + num6);
							num3 = pouchGunClearance;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							if (vector2 < (object)pouchGunClearance)
							{
								goto IL_0394;
							}
						}
						// not recovered: Unmanaged memory load: [v161 @ X0_v14+18]
						obj3 = 0;
						obj7++;
						object obj13 = obj7;
						// not recovered: Unmanaged memory load: [v161 @ X0_v14+18]
						bool flag3 = (nint)obj13 < 0;
						obj4 = obj6;
						num = num3;
						vector = vector2;
						if (flag3)
						{
							continue;
						}
						goto IL_0272;
					}
					goto IL_03a2;
				}
				goto IL_03b0;
			}
		}
		goto IL_03a2;
		IL_0386:
		return true;
		IL_0394:
		return false;
		IL_03a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03b0;
		IL_03b0:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_0272:
		if ((bool)_2.magwell)
		{
			if ((object)_2.magwell == null)
			{
				goto IL_03a2;
			}
			Vector3 position = _2.magwell.position;
			object obj14 = vector - _1;
			float num7 = num - num2;
			object obj15 = obj4 - obj5;
			object obj16 = obj14 * obj14;
			float num8 = num7 * num7;
			float num9 = (float)obj16 + num8;
			object obj17 = obj15 * obj15;
			float num10 = (float)obj17 + num9;
			double num11 = (double)pouchGunClearance * 1.5;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if ((double)num10 < num11)
			{
				goto IL_0394;
			}
		}
		goto IL_0386;
	}

	[Token(Token = "0x6000E03")]
	[Address(RVA = "0x19C6238", Offset = "0x19C2238", Length = "0x1BC")]
	public static void _0024vwHEps(Vector3 _1, float _2, out Vector3 _3, out Quaternion _4)
	{
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(_2 * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [A1DCDC]
		Vector3 vector = quaternion * (Vector3)0;
		float x = (float)_1 + (float)quaternion;
		object obj = default;
		float y = (float)obj + (float)obj;
		object obj2 = default;
		float z = (float)obj2 + (float)obj2;
		_3.x = x;
		_3.y = y;
		_3.z = z;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v84 @ X8_v10+98]
		object obj5 = 0;
		Vector3 upwards = default;
		Quaternion quaternion3 = Quaternion.Internal_LookRotation(in euler, in upwards);
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		// not recovered: Unmanaged memory load: [v86 @ X8_v11+54]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v86 @ X8_v11+5C]
		object obj6 = num * 0;
		// not recovered: Unmanaged memory load: [A1DCDC]
		object obj7 = quaternion * 0;
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		object obj8 = obj6 + obj7;
		object obj9 = quaternion * obj2;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		object obj10 = obj8 + obj9;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj11 = obj7 * obj2;
		float x2 = (float)obj10 - (float)obj11;
		_4.x = x2;
	}

	[Token(Token = "0x6000E04")]
	[Address(RVA = "0x19C133C", Offset = "0x19BD33C", Length = "0x270")]
	public static Vector3 _0024HBTQUV(Transform _1)
	{
		if ((object)_1 != null)
		{
			Vector3 forward = _1.forward;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v51 @ X8_v1+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4860]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+18]
			object obj5 = num * 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+1C]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+1C]
			object obj6 = num2 * 0;
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v59 @ X8_v3+98]
			object obj8 = 0;
			object obj9 = obj5 + obj6;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+20]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2+20]
			object obj10 = num3 * 0;
			object obj11 = obj10 + obj9;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
			object obj13 = default;
			object obj12 = obj13;
			object obj15 = default;
			object obj14 = obj15;
			object obj17 = default;
			object obj16 = obj17;
			object obj26 = default;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+18]
				object obj18 = obj17 * 0;
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+1C]
				object obj19 = obj15 * 0;
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+20]
				object obj20 = obj13 * 0;
				object obj21 = obj18 + obj19;
				object obj22 = obj20 + obj21;
				object obj23 = obj22 / obj11;
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+18]
				object obj24 = 0 * obj23;
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+1C]
				object obj25 = 0 * obj23;
				// not recovered: Unmanaged memory load: [v52 @ X8_v2+20]
				obj26 = 0 * obj23;
				obj16 = obj17 - obj24;
				obj14 = obj15 - obj25;
				obj12 = obj13 - obj26;
			}
			object obj27 = obj16 * obj16;
			object obj28 = obj14 * obj14;
			object obj29 = obj27 + obj28;
			object obj30 = obj12 * obj12;
			object obj31 = obj29 + obj30;
			// not recovered: Unmanaged memory load: [A1DF14]
			if ((nint)obj31 < 0)
			{
				Vector3 up = _1.up;
				object obj32 = obj;
				// not recovered: Unmanaged memory load: [v250 @ X8_v20+98]
				object obj33 = 0;
				object obj34 = obj4;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+18]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+18]
				object obj35 = num4 * 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+1C]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+1C]
				object obj36 = num5 * 0;
				// not recovered: Unmanaged memory load: [v252 @ X8_v22+98]
				object obj37 = 0;
				object obj38 = obj35 + obj36;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+20]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v21+20]
				object obj39 = num6 * 0;
				object obj40 = obj39 + obj38;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj37);
				obj12 = obj26;
				// not recovered: Unmanaged memory load: [A1DF14]
				obj14 = 0;
				obj16 = obj31;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+18]
					object obj41 = obj31 * 0;
					// not recovered: Unmanaged memory load: [A1DF14]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+1C]
					object obj42 = num7 * 0;
					object obj43 = obj26;
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+20]
					object obj44 = obj43 * 0;
					object obj45 = obj41 + obj42;
					object obj46 = obj44 + obj45;
					object obj47 = obj46 / obj40;
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+18]
					object obj48 = 0 * obj47;
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+1C]
					object obj49 = 0 * obj47;
					// not recovered: Unmanaged memory load: [v251 @ X8_v21+20]
					object obj50 = 0 * obj47;
					obj16 = obj31 - obj48;
					// not recovered: Unmanaged memory load: [A1DF14]
					obj14 = 0 - obj49;
					obj12 = obj26 - obj50;
				}
			}
			Vector3 position = _1.position;
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj51 = 0;
			object obj52 = obj16 * obj16;
			object obj53 = obj14 * obj14;
			object obj54 = obj52 + obj53;
			object obj55 = obj12 * obj12;
			object obj56 = obj54 + obj55;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			if ((nint)obj56 > 0)
			{
			}
			return (Vector3)obj51;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000E05")]
	[Address(RVA = "0x19C0590", Offset = "0x19BC590", Length = "0x144")]
	public static float _0024odnYlF(Transform _1)
	{
		Vector3 forward = _1.forward;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v1+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+18]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+18]
		object obj7 = num * 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+1C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+1C]
		object obj8 = num2 * 0;
		object obj9 = obj6;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj10 = 0;
		object obj11 = obj7 + obj8;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
		object obj12 = num3 * 0;
		object obj13 = obj12 + obj11;
		object obj14 = obj10;
		object obj16 = default;
		object obj19 = default;
		object obj22 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
		{
			object obj15 = obj16;
			// not recovered: Unmanaged memory load: [v33 @ X8_v2+18]
			object obj17 = obj15 * 0;
			object obj18 = obj19;
			// not recovered: Unmanaged memory load: [v33 @ X8_v2+1C]
			object obj20 = obj18 * 0;
			object obj21 = obj22;
			// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
			object obj23 = obj21 * 0;
			object obj24 = obj17 + obj20;
			obj14 = obj23 + obj24;
			obj13 = obj14 / obj13;
			obj4 *= obj13;
			// not recovered: Unmanaged memory load: [v33 @ X8_v2+1C]
			object obj25 = 0 * obj13;
			obj5 *= obj13;
			obj16 -= obj4;
			obj19 -= obj25;
			obj22 -= obj5;
		}
		object obj26 = obj16 * obj16;
		object obj27 = obj19 * obj19;
		object obj28 = obj26 + obj27;
		object obj29 = obj22 * obj22;
		object obj30 = obj28 + obj29;
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [A1DF14]
		bool flag = (nint)obj30 >= 0;
		object obj32 = 0;
		if (!flag)
		{
			forward = _1.up;
			object obj33 = obj;
			// not recovered: Unmanaged memory load: [v183 @ X8_v8+98]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+18]
			obj31 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+1C]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+20]
			obj4 = 0;
			object obj35 = obj6;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+18]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+18]
			object obj36 = num4 * 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+1C]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+1C]
			object obj37 = num5 * 0;
			// not recovered: Unmanaged memory load: [v185 @ X8_v10+98]
			object obj38 = 0;
			object obj39 = obj36 + obj37;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+20]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v184 @ X8_v9+20]
			object obj40 = num6 * 0;
			obj13 = obj40 + obj39;
			obj14 = obj38;
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38);
			obj32 = 0;
			if (!flag2)
			{
				object obj41 = obj16;
				// not recovered: Unmanaged memory load: [v184 @ X8_v9+18]
				obj14 = obj41 * 0;
				// not recovered: Unmanaged memory load: [v184 @ X8_v9+1C]
				object obj42 = obj30 * 0;
				object obj43 = obj22;
				// not recovered: Unmanaged memory load: [v184 @ X8_v9+20]
				obj5 = obj43 * 0;
				object obj44 = obj14 + obj42;
				object obj45 = obj5 + obj44;
				object obj46 = obj45 / obj13;
				obj31 *= obj46;
				// not recovered: Unmanaged memory load: [v184 @ X8_v9+20]
				object obj47 = 0 * obj46;
				obj16 -= obj31;
				obj22 -= obj47;
				obj32 = 0;
			}
		}
		// not recovered: Method not found @3AE3E50
		float num7 = (float)obj16;
		// not recovered: Unmanaged memory load: [A1DB54]
		return num7 * 0f;
	}

	[Token(Token = "0x6000E06")]
	[Address(RVA = "0x19B9194", Offset = "0x19B5194", Length = "0x34C")]
	private void _0024TbAKCg(float _1)
	{
		if (!_0024ldFdUo)
		{
			return;
		}
		float num = _0024odnYlF(_0024ldFdUo);
		float num2;
		if (~(_0024OkKzvu ? 1u : 0u) == 0)
		{
			num2 = _0024qqedtD;
		}
		else
		{
			_0024OkKzvu = true;
			num2 = num;
		}
		float num3 = holsterFollow * _1;
		object obj = 0f - num3;
		// not recovered: Method not found @3AE3DA0
		float num4 = num - num2;
		float num5 = num4 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num6 = num5 * 1.13587E+09f;
		float num7 = num4 - num6;
		double num8 = 1.0 - (double)obj;
		bool flag = num7 < 0f;
		double num9 = 0.0;
		double num10 = 1.0;
		if (!flag)
		{
			bool flag2 = num7 > 1.13587E+09f;
			double num11 = 1135869952.0;
			if (!flag2)
			{
				bool flag3 = !(num7 > 1.1274813E+09f);
				num11 = num7;
				num9 = num7;
				num10 = num7;
				if (flag3)
				{
					goto IL_058c;
				}
			}
			num9 = num11 + 3283353600.0;
			num10 = num11;
		}
		goto IL_058c;
		IL_058c:
		bool flag4 = num8 < 0.0;
		double num12 = 0.0;
		if (!flag4)
		{
			bool flag5 = !(num8 > 1.0);
			num12 = num8;
			if (!flag5)
			{
				num12 = 1.0;
			}
		}
		double num13 = num9 * num12;
		float num14 = (_0024qqedtD = num2 + (float)num13);
		Vector3 vector = _0024HBTQUV(_0024ldFdUo);
		bool flag6 = _0024IVYkWz;
		Gun[] array = holsters;
		if (holsters == null)
		{
			goto IL_04be;
		}
		Quaternion _2 = (Quaternion)0;
		Vector3 _3 = (Vector3)0;
		object obj2 = 32;
		object obj3 = 4;
		float num15 = num14;
		double num16 = default;
		double num17 = default;
		Vector3 euler = default;
		while (true)
		{
			object obj4 = obj3 - 4;
			if ((nint)obj4 < array.Length)
			{
				bool flag7 = (nint)obj4 < array.Length;
				object obj5 = !flag7;
				if (obj5 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
				UnityEngine.Object obj6 = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
				if (!(UnityEngine.Object)0)
				{
					goto IL_02dd;
				}
				// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
					bool flag8 = ((Gun)0)._0024BJlIFZ;
					bool flag9 = !flag8;
					object obj7 = !flag9;
					if (obj7 == null)
					{
						// not recovered: Unmanaged memory load: [v513 @ X21_v7 (UnityEngine.Object)+208]
						if ((nint)0 == 0)
						{
							// not recovered: Unmanaged memory load: [v513 @ X21_v7 (UnityEngine.Object)+219]
							if ((nint)0 != 0)
							{
								_0024vwHEps((Vector3)num14, _0024qqedtD, out _3, out _2);
								// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
								Transform transform = ((Component)0).transform;
								if ((object)transform != null)
								{
									transform.SetPositionAndRotation(_3, _2);
									// not recovered: Unmanaged memory load: [v183 @ X8_v15 (Gun[])+v122 @ X22_v6*8]
									((Gun)0)._0024lMBnxl(flag6);
									num7 = (float)_2;
									num9 = 0.0;
									num10 = num16;
									num8 = num17;
									num15 = (float)_3;
									goto IL_02dd;
								}
								goto IL_04be;
							}
						}
					}
					Gun[] array2 = holsters;
					if (holsters != null)
					{
						bool flag10 = (nint)obj4 < array2.Length;
						object obj8 = !flag10;
						if (obj8 != null)
						{
							break;
						}
						object obj9 = (object)holsters + obj2;
						_ = 0;
						// not recovered: Method not found @1833880
						goto IL_02dd;
					}
				}
			}
			else
			{
				_0024ziPGKz((Vector3)num14, flag6);
				if (!grenadePouch)
				{
					return;
				}
				float num18 = _0024qqedtD;
				// not recovered: Unmanaged memory load: [A1DFD0]
				Quaternion quaternion = (Quaternion)(num18 * 0);
				Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
				Vector3 vector2 = quaternion * grenadeHip;
				if ((object)grenadePouch != null)
				{
					Vector3 position = (Vector3)(num14 + quaternion);
					grenadePouch.SetPositionAndRotation(position, quaternion);
					return;
				}
			}
			goto IL_04be;
			IL_02dd:
			array = holsters;
			obj3++;
			obj2 += 8;
			bool flag11 = holsters == null;
			object obj10 = !flag11;
			if (obj10 != null)
			{
				continue;
			}
			goto IL_04be;
		}
		goto IL_04cc;
		IL_04be:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04cc;
		IL_04cc:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E07")]
	[Address(RVA = "0x19C1CF4", Offset = "0x19BDCF4", Length = "0x1A0")]
	private bool _0024PZqEsS(Vector3 _1)
	{
		if (!_0024ldFdUo || _0024IVYkWz)
		{
			return false;
		}
		Vector3 vector = _0024HBTQUV(_0024ldFdUo);
		float num = _0024qqedtD;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(num * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		Vector3 vector2 = quaternion * bellyOffset;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj2 = default;
		object obj = obj2 + 0;
		object obj4 = default;
		object obj3 = obj4 + obj4;
		object obj5 = _1 + quaternion;
		object obj6 = _1 - obj5;
		object obj7 = obj2 - obj;
		object obj8 = obj4 - obj3;
		object obj9 = obj6 * obj6;
		object obj10 = obj7 * obj7;
		object obj11 = obj9 + obj10;
		object obj12 = obj8 * obj8;
		object obj13 = obj12 + obj11;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num2 = (float)obj13 - bellyReach;
		return num2 < 0f;
	}

	[Token(Token = "0x6000E08")]
	[Address(RVA = "0x19C63F4", Offset = "0x19C23F4", Length = "0x2EC")]
	private void _0024ziPGKz(Vector3 _1, bool _2)
	{
		float num = _0024qqedtD;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(num * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		Vector3 vector = quaternion * bellyOffset;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj = this + 508;
		object obj2 = obj * quaternion;
		// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+204]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj3 = num2 * 0;
		Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
		object obj5 = default;
		object obj4 = obj5 * obj2;
		object obj6 = quaternion * obj5;
		object obj7 = obj4 + obj6;
		// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+204]
		object obj9 = default;
		object obj8 = obj9 * 0;
		object obj11 = default;
		object obj10 = obj11 * obj3;
		object obj12 = obj8 + obj7;
		Quaternion rotation = (Quaternion)(obj12 - obj10);
		Vector3 position = _1 + quaternion;
		if ((bool)_0024fLoKiv)
		{
			Transform transform = _0024fLoKiv.transform;
			transform.SetPositionAndRotation(position, rotation);
			_0024fLoKiv._0024lMBnxl(_2);
		}
		if ((bool)bellyPouch)
		{
			bool flag = !_2;
			object obj13 = !flag;
			bool flag3;
			if (obj13 == null && Traitors._0024RNniif)
			{
				// not recovered: Unmanaged memory load: [3CD6238]
				object obj14 = 0;
				object obj15 = obj14;
				// not recovered: Unmanaged memory load: [v349 @ X8_v16+98]
				object obj16 = 0;
				bool flag2 = ((Traitors)obj16)._0024yOjqiO;
				flag3 = flag2;
			}
			else
			{
				flag3 = false;
			}
			GameObject gameObject = bellyPouch.gameObject;
			bool activeSelf = gameObject.activeSelf;
			if (flag3 != activeSelf)
			{
				GameObject gameObject2 = bellyPouch.gameObject;
				gameObject2.SetActive(flag3);
			}
			if (flag3)
			{
				bellyPouch.SetPositionAndRotation(position, rotation);
			}
		}
	}

	[Token(Token = "0x6000E09")]
	[Address(RVA = "0x19C4A08", Offset = "0x19C0A08", Length = "0xF0")]
	private void _0024gjeomE(_0024ZSYPRu _1)
	{
		_0024ztHoVq(_1);
		_0024GBlPyj(_1._0024wSjgHQ);
		if ((bool)backGrab)
		{
			AudioClip _2 = backGrab;
			Vector3 _3 = _1._0024qEJIHU;
			// not recovered: Unmanaged memory load: [A1DC98]
			_0024pBebzH(_2, _3, 0f);
		}
		int _4 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_4, num, 0f);
	}

	[Token(Token = "0x6000E0A")]
	[Address(RVA = "0x19C24D4", Offset = "0x19BE4D4", Length = "0x58")]
	private void _0024oqdURf(_0024ZSYPRu _1)
	{
		Gun gun = _0024fLoKiv;
		_0024fLoKiv = null;
		object obj = this + 528;
		// not recovered: Method not found @1833880
		gun._0024PjesxR = false;
		gun._0024lMBnxl(_1: false);
		_0024zvWuTf(_1, gun);
	}

	[Token(Token = "0x6000E0B")]
	[Address(RVA = "0x19C66E0", Offset = "0x19C26E0", Length = "0x170")]
	private void _0024GBlPyj(Gun _1)
	{
		object obj = this + 528;
		if ((bool)_0024fLoKiv)
		{
			bool flag = (UnityEngine.Object)obj != _1;
			bool flag2 = !flag;
			nint num = unchecked((nint)null);
			if (!flag2)
			{
				WarNet._0024phFFAo((Gun)obj);
				num = unchecked((nint)null);
			}
		}
		obj = _1;
		// not recovered: Method not found @1833880
		if ((object)_1 != null)
		{
			_1._0024PjesxR = true;
			if ((bool)_1._0024iVIMjA)
			{
				if ((object)_1._0024iVIMjA == null)
				{
					goto IL_0233;
				}
				_1._0024iVIMjA.isKinematic = true;
			}
			// not recovered: Unmanaged memory load: [3CD5398]
			object obj2 = 0;
			// not recovered: Method not found @1E46280
			object obj3 = default;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v124 @ X0_v17+18]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v124 @ X0_v17+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj5 = obj3 + 32;
				object obj6 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					object obj7 = !flag3;
					if (obj7 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v138 @ X21_v9+v131 @ X20_v8*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v138 @ X21_v9+v131 @ X20_v8*8]
						((Collider)0).enabled = false;
						// not recovered: Unmanaged memory load: [v124 @ X0_v17+18]
						obj4 = 0;
						obj6++;
						object obj8 = obj6;
						// not recovered: Unmanaged memory load: [v124 @ X0_v17+18]
						if ((nint)obj8 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_0233;
				}
				goto IL_0241;
			}
		}
		goto IL_0233;
		IL_0241:
		throw new IndexOutOfRangeException();
		IL_0233:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0241;
	}

	[Token(Token = "0x6000E0C")]
	[Address(RVA = "0x19C6850", Offset = "0x19C2850", Length = "0x228")]
	public void _0024ppypiO(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3 || !_0024ldFdUo)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v161 @ X9_v3+98]
		object obj5 = 0;
		Vector3 vector = _0024HBTQUV(_0024ldFdUo);
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v175 @ X8_v16+98]
		object obj8 = 0;
		Vector3 _2 = default;
		Gun gun = ((Armory)obj5)._0024HzxQsj(_1, _2, (Quaternion)obj8);
		if ((bool)gun)
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v208 @ X0_v24+98]
			object obj11 = 0;
			bool flag = (UnityEngine.Object)obj11;
			bool flag2 = !flag;
			string text = null;
			if (!flag2)
			{
				object obj12 = obj9;
				// not recovered: Unmanaged memory load: [v235 @ X0_v33+98]
				object obj13 = 0;
				string text2 = ((WarNet)obj13)._0024IVYkWz;
				text = text2;
			}
			object obj14 = gun + 528;
			gun._0024UfrxeY = text;
			// not recovered: Method not found @1833880
			_0024GBlPyj(gun);
		}
	}

	[Token(Token = "0x6000E0D")]
	[Address(RVA = "0x19C6A78", Offset = "0x19C2A78", Length = "0x100")]
	public bool _0024iqETLW(int _1)
	{
		if ((bool)_0024fLoKiv)
		{
			Gun gun = _0024fLoKiv;
			if ((object)_0024fLoKiv == null)
			{
				goto IL_0218;
			}
			if (gun.typeIndex == _1)
			{
				goto IL_007e;
			}
		}
		if (~(_0024NKXjQr ? 1u : 0u) == 0)
		{
			_0024ZSYPRu[] array = hands;
			if (hands == null)
			{
				goto IL_0218;
			}
			object obj = array.Length;
			if (array.Length >= 1)
			{
				object obj2 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
					object obj3 = !flag;
					if (obj3 != null)
					{
						break;
					}
					object obj4 = (object)hands + obj2;
					// not recovered: Unmanaged memory load: [v119 @ X8_v12+20]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v119 @ X8_v12+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v124 @ X22_v8+38]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v124 @ X22_v8+38]
							object obj6 = 0;
							// not recovered: Unmanaged memory load: [v124 @ X22_v8+38]
							if ((nint)0 == 0)
							{
								goto IL_0218;
							}
							// not recovered: Unmanaged memory load: [v120 @ X8_v15+20]
							if ((nint)0 == _1)
							{
								goto IL_007e;
							}
						}
						obj = array.Length;
						obj2++;
						if ((nint)obj2 < array.Length)
						{
							continue;
						}
						goto IL_020a;
					}
					goto IL_0218;
				}
				goto IL_0226;
			}
		}
		goto IL_020a;
		IL_0226:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0218:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0226;
		IL_020a:
		return false;
		IL_007e:
		return true;
	}

	[Token(Token = "0x6000E0E")]
	[Address(RVA = "0x19C6B78", Offset = "0x19C2B78", Length = "0xD8")]
	private void _0024yYgBtS()
	{
		Gun[] array = holsters;
		if (holsters != null)
		{
			if (!array[0])
			{
				return;
			}
			if (holsters != null)
			{
				object obj = holsters + 32;
				obj = 0;
				// not recovered: Method not found @1833880
				if ((object)array[0] != null)
				{
					_ = 0;
					WarNet._0024phFFAo(array[0]);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E0F")]
	[Address(RVA = "0x19C4AF8", Offset = "0x19C0AF8", Length = "0x2C")]
	private void _0024oocDMo(_0024ZSYPRu _1)
	{
		_0024yYgBtS();
		_0024AdYpAH(_1, 0);
	}

	[Token(Token = "0x6000E10")]
	[Address(RVA = "0x19C6C50", Offset = "0x19C2C50", Length = "0x1A0")]
	public void _0024CqOZAc(int _1, int _2)
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0 || !_0024ldFdUo)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v203 @ X8_v10+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		if (hands != null)
		{
			bool flag = array.Length < _2;
			object obj4 = !flag;
			object obj5 = array.Length - _2;
			bool flag2 = obj5 == null;
			object obj6 = ~obj4;
			object obj7 = obj6 | flag2;
			if (obj7 != null)
			{
				goto IL_01ed;
			}
			object obj8 = hands + _2;
			// not recovered: Unmanaged memory load: [v228 @ X8_v15+20]
			_0024ZSYPRu obj9 = (_0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v228 @ X8_v15+20]
			if ((nint)0 != 0)
			{
				if (~(obj9._0024xpHPVU ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [v228 @ X8_v15+20]
					if (((_0024ZSYPRu)0)._0024ZMneaX)
					{
						object obj10 = obj;
						// not recovered: Unmanaged memory load: [v249 @ X8_v19+98]
						object obj11 = 0;
						if (obj11 != null)
						{
							Gun gun = ((Armory)obj11)._0024HzxQsj(_1, obj9._0024qEJIHU, obj9._0024vrBHiy);
							if ((bool)gun)
							{
								// not recovered: Unmanaged memory load: [v228 @ X8_v15+20]
								_0024zvWuTf((_0024ZSYPRu)0, gun);
							}
							return;
						}
						goto IL_01df;
					}
				}
				_0024yYgBtS();
				_0024qrMAwO(0, _1);
				return;
			}
		}
		goto IL_01df;
		IL_01df:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01ed;
		IL_01ed:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E11")]
	[Address(RVA = "0x19C716C", Offset = "0x19C316C", Length = "0xC4")]
	public void _0024JDQCSH(int _1)
	{
		if (~(_0024NKXjQr ? 1u : 0u) != 0)
		{
			return;
		}
		_0024ZSYPRu[] array = hands;
		if (hands != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = hands + _1;
				// not recovered: Unmanaged memory load: [v83 @ X8_v6+20]
				_0024ZSYPRu obj6 = (_0024ZSYPRu)0;
				// not recovered: Unmanaged memory load: [v83 @ X8_v6+20]
				if ((nint)0 != 0 && (bool)_0024fLoKiv && ~(obj6._0024xpHPVU ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [v83 @ X8_v6+20]
					if (((_0024ZSYPRu)0)._0024ZMneaX)
					{
						// not recovered: Unmanaged memory load: [v83 @ X8_v6+20]
						_0024oqdURf((_0024ZSYPRu)0);
					}
				}
				return;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E12")]
	[Address(RVA = "0x19C7230", Offset = "0x19C3230", Length = "0xB8")]
	private static bool _0024BFXnKl(Gun _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD64C0]
			object obj = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj2 = default;
			if (!obj2)
			{
				return false;
			}
			if ((object)obj2 != null)
			{
				Vector3 size = ((BoxCollider)obj2).size;
				// not recovered: Unmanaged memory load: [A1DAD0]
				object obj4 = default;
				object obj3 = obj4 - 0;
				return (nint)obj3 < 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000E13")]
	[Address(RVA = "0x19C0F68", Offset = "0x19BCF68", Length = "0x3D4")]
	private int _0024tzpUKc(Vector3 _1, Gun _2)
	{
		int result;
		if (!_0024ldFdUo || _0024IVYkWz)
		{
			result = -1;
		}
		else
		{
			Vector3 vector = _0024HBTQUV(_0024ldFdUo);
			Gun[] array = holsters;
			if (holsters == null)
			{
				goto IL_04f8;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			Quaternion _3 = (Quaternion)0;
			Vector3 _4 = (Vector3)0;
			float num = 2.139095E+09f;
			int num2 = 0;
			// not recovered: Unmanaged memory load: [A1DE08]
			double num3 = 0.0;
			result = -1;
			object obj8 = default;
			object obj10 = default;
			while (num2 < array.Length)
			{
				bool flag = num2 < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_0506;
				}
				object obj3 = array + num2;
				// not recovered: Unmanaged memory load: [v467 @ X8_v13+20]
				UnityEngine.Object obj4 = (UnityEngine.Object)0;
				if ((bool)_2)
				{
					// not recovered: Unmanaged memory load: [v467 @ X8_v13+20]
					if (!((UnityEngine.Object)0 != null))
					{
						goto IL_01e5;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v467 @ X8_v13+20]
					bool flag2 = (UnityEngine.Object)0 == null;
					bool flag3 = !flag2;
					object obj5 = !flag3;
					if (obj5 == null)
					{
						goto IL_01e5;
					}
				}
				goto IL_051e;
				IL_01e5:
				_0024vwHEps(_1, _0024qqedtD, out _4, out _3);
				Vector3 vector2;
				Vector3 vector3;
				if ((bool)_2)
				{
					if ((object)_2 != null)
					{
						bool flag4 = _2.muzzle;
						bool flag5 = !flag4;
						// not recovered: Unmanaged memory load: [A1DE08]
						vector2 = (Vector3)0;
						if (flag5)
						{
							goto IL_0560;
						}
						Transform transform = _2.transform;
						if ((object)transform != null)
						{
							Vector3 position = transform.position;
							if ((object)_2.muzzle != null)
							{
								Vector3 position2 = _2.muzzle.position;
								// not recovered: Unmanaged memory load: [A1DE08]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [A1DE08]
								object obj6 = num4 - 0;
								object obj7 = obj8 - obj8;
								object obj9 = obj10 - obj10;
								object obj11 = obj6 * obj6;
								object obj12 = obj7 * obj7;
								object obj13 = obj11 + obj12;
								object obj14 = obj9 * obj9;
								vector2 = (Vector3)(obj14 + obj13);
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								goto IL_0560;
							}
						}
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v467 @ X8_v13+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v400 @ X23_v6 (UnityEngine.Object)+F8]
						bool flag6 = (UnityEngine.Object)0;
						bool flag7 = !flag6;
						// not recovered: Unmanaged memory load: [A1DE08]
						vector3 = (Vector3)0;
						if (flag7)
						{
							goto IL_0591;
						}
						// not recovered: Unmanaged memory load: [v467 @ X8_v13+20]
						Transform transform2 = ((Component)0).transform;
						if ((object)transform2 != null)
						{
							Vector3 position3 = transform2.position;
							// not recovered: Unmanaged memory load: [v400 @ X23_v6 (UnityEngine.Object)+F8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v400 @ X23_v6 (UnityEngine.Object)+F8]
								Vector3 position4 = ((Transform)0).position;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								vector3 = _1;
								goto IL_0591;
							}
						}
					}
				}
				goto IL_04f8;
				IL_051e:
				array = holsters;
				num2++;
				bool flag8 = holsters == null;
				object obj15 = !flag8;
				if (obj15 != null)
				{
					continue;
				}
				goto IL_04f8;
				IL_0560:
				Vector3 vector4 = vector2;
				// not recovered: Unmanaged memory load: [A1DAC0]
				if (vector4 < (object)0)
				{
					// not recovered: Unmanaged memory load: [A1DAC0]
					vector3 = (Vector3)0;
				}
				else
				{
					vector3 = vector2;
				}
				goto IL_0591;
				IL_0591:
				object obj16 = obj;
				// not recovered: Unmanaged memory load: [v632 @ X8_v17+98]
				object obj17 = 0;
				Quaternion quaternion = _3;
				// not recovered: Unmanaged memory load: [v640 @ X8_v18+48]
				Vector3 vector5 = quaternion * (Vector3)0;
				object obj18 = vector3 * _3;
				Vector3 _5 = _4 + obj18;
				float num5 = _0024CVkeJJ(_1, _4, _5);
				bool flag9 = Vehicles._0024RDPaOs;
				bool flag10 = !flag9;
				double num6 = 1.0;
				if (!flag10)
				{
					num6 = rideReach;
				}
				num3 = (double)backReach * num6;
				float num7 = num5 - (float)num3;
				bool flag11 = num7 < 0f;
				float num8 = num5 - num;
				bool flag12 = num8 < 0f;
				object obj19 = flag11 & flag12;
				bool flag13 = obj19 == null;
				object obj20 = !flag13;
				object obj21 = ~obj20;
				if (obj21 == null)
				{
					num = num5;
				}
				object obj22 = !flag13;
				object obj23 = ~obj22;
				if (obj23 == null)
				{
					result = num2;
				}
				goto IL_051e;
			}
		}
		return result;
		IL_04f8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0506;
		IL_0506:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (int)ex2;
	}

	[Token(Token = "0x6000E14")]
	[Address(RVA = "0x19C4B24", Offset = "0x19C0B24", Length = "0x274")]
	private void _0024AdYpAH(_0024ZSYPRu _1, int _2)
	{
		bool flag = _1 == null;
		int num = _2;
		_0024ZSYPRu obj = _1;
		if (!flag)
		{
			Gun gun = _1._0024wSjgHQ;
			_0024ztHoVq(_1);
			bool flag2 = (object)_1._0024wSjgHQ == null;
			num = _2;
			obj = _1;
			if (!flag2)
			{
				gun._0024PjesxR = true;
				if ((bool)gun._0024iVIMjA)
				{
					bool flag3 = (object)gun._0024iVIMjA == null;
					num = _2;
					obj = null;
					if (flag3)
					{
						goto IL_0481;
					}
					gun._0024iVIMjA.isKinematic = true;
				}
				// not recovered: Unmanaged memory load: [3CD5398]
				object obj2 = 0;
				num = (int)obj2;
				// not recovered: Method not found @1E46280
				object obj3 = default;
				bool flag4 = obj3 == null;
				obj = (_0024ZSYPRu)1;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v114 @ X0_v16+18]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v114 @ X0_v16+18]
					bool flag5 = (nint)0 < (nint)1;
					obj = (_0024ZSYPRu)1;
					if (flag5)
					{
						goto IL_0233;
					}
					object obj5 = obj3 + 32;
					object obj6 = 0;
					int num2 = (int)obj2;
					_0024ZSYPRu obj7 = (_0024ZSYPRu)1;
					while (true)
					{
						bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
						object obj8 = !flag6;
						num = num2;
						obj = obj7;
						if (obj8 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v55 @ X25_v6+v58 @ X24_v7*8]
						bool flag7 = (nint)0 == 0;
						num = num2;
						obj = obj7;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v55 @ X25_v6+v58 @ X24_v7*8]
							((Collider)0).enabled = false;
							// not recovered: Unmanaged memory load: [v114 @ X0_v16+18]
							obj4 = 0;
							obj6++;
							object obj9 = obj6;
							// not recovered: Unmanaged memory load: [v114 @ X0_v16+18]
							bool flag8 = (nint)obj9 < 0;
							num = 0;
							obj = null;
							num2 = 0;
							obj7 = null;
							if (flag8)
							{
								continue;
							}
							goto IL_0233;
						}
						goto IL_0481;
					}
					goto IL_048f;
				}
			}
		}
		goto IL_0481;
		IL_0233:
		Gun[] array = holsters;
		if (holsters == null)
		{
			goto IL_0481;
		}
		nint num3 = (nint)array;
		// not recovered: Unmanaged memory load: [v194 @ X8_v13 (Il2CppClass<Gun[]>)+40]
		obj = (_0024ZSYPRu)0;
		// not recovered: Method not found @1833984
		IndexOutOfRangeException ex = default;
		if (ex != null)
		{
			bool flag9 = array.Length < _2;
			object obj10 = !flag9;
			object obj11 = array.Length - _2;
			bool flag10 = obj11 == null;
			object obj12 = ~obj10;
			object obj13 = obj12 | flag10;
			if (obj13 == null)
			{
				object obj14 = holsters + _2;
				object obj15 = obj14 + 32;
				obj15 = _1._0024wSjgHQ;
				// not recovered: Method not found @1833880
				bool flag11 = _2 == 0;
				object obj16 = !flag11;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [3CD65B0]
					object key = 0;
					int num4 = PlayerPrefs.GetInt((string)key, 0);
					bool flag12 = num4 == 0;
					object obj17 = !flag12;
					num = 0;
					if (obj17 == null)
					{
						PlayerPrefs.SetInt((string)key, 1);
						Saves._0024BwxHZw();
						num = 0;
					}
					if ((bool)backGrab)
					{
						AudioClip _3 = backGrab;
						Vector3 _4 = _1._0024qEJIHU;
						// not recovered: Unmanaged memory load: [A1D960]
						_0024pBebzH(_3, _4, 0f);
						goto IL_045a;
					}
				}
				// not recovered: Unmanaged memory load: [3CD54F8]
				object _5 = 0;
				Vector3 _6 = _1._0024qEJIHU;
				// not recovered: Unmanaged memory load: [A1DF48]
				_0024iiGCsC((string)_5, _6, 0f);
				goto IL_045a;
			}
			goto IL_048f;
		}
		goto IL_049d;
		IL_0481:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_048f;
		IL_045a:
		int _7 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_7, num5, 0f);
		return;
		IL_049d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_048f:
		ex = new IndexOutOfRangeException();
		goto IL_049d;
	}

	[Token(Token = "0x6000E15")]
	[Address(RVA = "0x19C72E8", Offset = "0x19C32E8", Length = "0x264")]
	public unsafe bool _0024lXMXvH(out string _1, out Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		UnityEngine.Object obj = (UnityEngine.Object)0;
		ref string reference = ref *(string*)null;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj4 = 0;
		float num = (float)obj4;
		// not recovered: Unmanaged memory load: [v60 @ X8_v6+8]
		float num2 = 0f;
		_2.x = (float)obj4;
		// not recovered: Unmanaged memory load: [v60 @ X8_v6+8]
		_2.z = 0f;
		bool flag = _0024IVYkWz;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 == null && ~(_0024mgeJrf ? 1u : 0u) != 0)
		{
			// not recovered: Unmanaged memory load: [3CD65B0]
			object key = 0;
			if (PlayerPrefs.GetInt((string)key, 0) != 0)
			{
				_0024mgeJrf = true;
				return false;
			}
			Gun[] array = holsters;
			bool flag3 = holsters == null;
			object obj6 = 66646016;
			if (flag3)
			{
				goto IL_02da;
			}
			if (array.Length == 0)
			{
				goto IL_058a;
			}
			obj = array[0];
			bool flag4 = array[0];
			bool flag5 = !flag4;
			object obj7 = !flag5;
			if (obj7 == null)
			{
				_0024ZSYPRu[] array2 = hands;
				bool flag6 = hands == null;
				obj6 = 66646016;
				if (flag6)
				{
					goto IL_02da;
				}
				object obj8 = 0;
				double num6 = default;
				while ((nint)obj8 < array2.Length)
				{
					bool flag7 = (nint)obj8 < array2.Length;
					object obj9 = !flag7;
					if (obj9 == null)
					{
						object obj10 = (object)array2 + obj8;
						// not recovered: Unmanaged memory load: [v309 @ X8_v25+20]
						obj = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v309 @ X8_v25+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
								flag4 = _0024BFXnKl((Gun)0);
								bool flag8 = !flag4;
								obj6 = obj8;
								if (flag8)
								{
									// not recovered: Unmanaged memory load: [3CD65B8]
									object obj11 = 0;
									reference = ref *(string*)obj11;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
									object obj12 = 0;
									// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v288 @ X8_v17+F8]
										if ((bool)(UnityEngine.Object)0)
										{
											// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
												Transform transform = ((Component)0).transform;
												if ((object)transform != null)
												{
													Vector3 position = transform.position;
													// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
													object obj13 = 0;
													// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
													if ((nint)0 != 0)
													{
														// not recovered: Unmanaged memory load: [v290 @ X8_v20+F8]
														if ((nint)0 != 0)
														{
															// not recovered: Unmanaged memory load: [v290 @ X8_v20+F8]
															Vector3 position2 = ((Transform)0).position;
															float num3 = num - num;
															float num4 = num2 - num2;
															double num5 = num6 - num6;
															double num7 = (double)num3 * 0.5;
															double num8 = (double)num4 * 0.5;
															double num9 = num5 * 0.5;
															double num10 = (double)num + num7;
															double num11 = (double)num2 + num8;
															num6 += num9;
															num2 = (float)num11;
															num = (float)num10;
															goto IL_0555;
														}
													}
												}
											}
										}
										else
										{
											// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v183 @ X22_v6 (UnityEngine.Object)+38]
												Transform transform2 = ((Component)0).transform;
												if ((object)transform2 != null)
												{
													Vector3 position3 = transform2.position;
													goto IL_0555;
												}
											}
										}
									}
									goto IL_02da;
								}
							}
						}
						array2 = hands;
						obj6 = obj8 + 1;
						bool flag9 = hands == null;
						object obj14 = !flag9;
						obj8 = obj6;
						if (obj14 != null)
						{
							continue;
						}
						goto IL_02da;
					}
					goto IL_058a;
					IL_0555:
					_2.x = num;
					_2.y = num2;
					_2.z = (float)num6;
					return true;
				}
			}
		}
		return false;
		IL_02da:
		throw new NullReferenceException();
		IL_058a:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000E16")]
	[Address(RVA = "0x19C34FC", Offset = "0x19BF4FC", Length = "0x178")]
	private void _0024Bfbvcd(_0024ZSYPRu _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD6590]
		object key = 0;
		int num = PlayerPrefs.GetInt((string)key, 0);
		bool flag = _2 == 0;
		object obj = !flag;
		object obj2 = ~obj;
		object obj3 = ((obj2 != null) ? ((object)1) : ((object)(1 + 1)));
		int num2 = num & obj3;
		bool flag2 = num2 == 0;
		object obj4 = !flag2;
		object obj5 = 0;
		if (obj4 == null)
		{
			int value = num | obj3;
			PlayerPrefs.SetInt((string)key, value);
			Saves._0024BwxHZw();
			obj5 = 0;
		}
		Gun[] array = holsters;
		if (holsters != null)
		{
			bool flag3 = array.Length < _2;
			object obj6 = !flag3;
			object obj7 = array.Length - _2;
			bool flag4 = obj7 == null;
			object obj8 = ~obj6;
			object obj9 = obj8 | flag4;
			if (obj9 != null)
			{
				goto IL_021a;
			}
			object obj10 = holsters + _2;
			object obj11 = obj10 + 32;
			Gun gun = (Gun)obj11;
			obj11 = 0;
			// not recovered: Method not found @1833880
			if (obj11 != null)
			{
				gun._0024PjesxR = false;
				((Gun)obj11)._0024lMBnxl(false);
				_0024zvWuTf(_1, (Gun)obj11);
				bool flag5 = _2 == 0;
				object obj12 = !flag5;
				if (obj12 != null || !backGrab)
				{
					return;
				}
				if (_1 != null)
				{
					AudioClip _3 = backGrab;
					Vector3 _4 = _1._0024qEJIHU;
					// not recovered: Unmanaged memory load: [A1D960]
					_0024pBebzH(_3, _4, 0f);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_021a;
		IL_021a:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E17")]
	[Address(RVA = "0x19C6DF0", Offset = "0x19C2DF0", Length = "0x37C")]
	public unsafe void _0024qrMAwO(int _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3 || !_0024ldFdUo)
		{
			return;
		}
		Gun[] array = holsters;
		bool flag = holsters == null;
		int num2 = default;
		int num = num2;
		Gun gun = null;
		if (!flag)
		{
			bool flag2 = array.Length < _1;
			object obj4 = !flag2;
			object obj5 = array.Length - _1;
			bool flag3 = obj5 == null;
			object obj6 = ~obj4;
			object obj7 = obj6 | flag3;
			gun = null;
			if (obj7 != null)
			{
				goto IL_0724;
			}
			object obj8 = holsters + _1;
			// not recovered: Unmanaged memory load: [v361 @ X8_v14+20]
			UnityEngine.Object obj9 = (UnityEngine.Object)0;
			// not recovered: Unmanaged memory load: [v361 @ X8_v14+20]
			bool flag4 = (UnityEngine.Object)0;
			bool flag5 = !flag4;
			num = num2;
			if (flag5)
			{
				goto IL_029b;
			}
			Gun[] array2 = holsters;
			bool flag6 = holsters == null;
			num = num2;
			gun = null;
			if (!flag6)
			{
				bool flag7 = array2.Length < _1;
				object obj10 = !flag7;
				object obj11 = array2.Length - _1;
				bool flag8 = obj11 == null;
				object obj12 = ~obj10;
				object obj13 = obj12 | flag8;
				gun = null;
				if (obj13 != null)
				{
					goto IL_0724;
				}
				object obj14 = holsters + _1;
				object obj15 = obj14 + 32;
				obj15 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v361 @ X8_v14+20]
				bool flag9 = (nint)0 == 0;
				num = num2;
				gun = null;
				if (!flag9)
				{
					_ = 0;
					bool flag10 = obj3 == null;
					num = num2;
					gun = null;
					if (!flag10)
					{
						// not recovered: Unmanaged memory load: [v361 @ X8_v14+20]
						((Armory)obj3)._0024xtDVgV((Gun)0);
						num = 0;
						goto IL_029b;
					}
				}
			}
		}
		goto IL_070e;
		IL_0732:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0724:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0732;
		IL_0576:
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj16 = 0;
		Gun gun2;
		gun2._0024PjesxR = true;
		object obj17 = obj16;
		// not recovered: Unmanaged memory load: [v508 @ X0_v35+98]
		object obj18 = 0;
		bool flag11 = (UnityEngine.Object)obj18;
		bool flag12 = !flag11;
		gun = null;
		object obj23 = default;
		object obj25 = default;
		object obj27 = default;
		Quaternion _3;
		Vector3 _4;
		object obj21;
		object obj22;
		object obj24;
		object obj26;
		object obj28;
		float num3;
		Vector3 vector = default;
		if (!flag12)
		{
			object obj19 = obj16;
			// not recovered: Unmanaged memory load: [v537 @ X0_v48+98]
			object obj20 = 0;
			bool flag13 = obj20 == null;
			obj21 = 0;
			obj22 = obj23;
			obj24 = obj25;
			obj26 = obj27;
			obj28 = 0;
			num3 = (float)_3;
			vector = _4;
			gun = null;
			if (flag13)
			{
				goto IL_070e;
			}
			string text = ((WarNet)obj20)._0024IVYkWz;
			gun = (Gun)(object)text;
		}
		object obj29 = gun2 + 528;
		gun2._0024UfrxeY = (string)(object)gun;
		// not recovered: Method not found @1833880
		Gun[] array3 = holsters;
		bool flag14 = holsters == null;
		obj21 = 0;
		obj22 = obj23;
		obj24 = obj25;
		obj26 = obj27;
		obj28 = 0;
		num3 = (float)_3;
		vector = _4;
		if (flag14)
		{
			goto IL_070e;
		}
		nint num4 = (nint)array3;
		// not recovered: Unmanaged memory load: [v402 @ X8_v31 (Il2CppClass<Gun[]>)+40]
		gun = (Gun)0;
		// not recovered: Method not found @1833984
		bool flag15 = ex == null;
		obj21 = 0;
		obj22 = obj23;
		obj24 = obj25;
		obj26 = obj27;
		obj28 = 0;
		num3 = (float)_3;
		vector = _4;
		num2 = num;
		if (!flag15)
		{
			bool flag16 = array3.Length < _1;
			object obj30 = !flag16;
			object obj31 = array3.Length - _1;
			bool flag17 = obj31 == null;
			object obj32 = ~obj30;
			object obj33 = obj32 | flag17;
			obj21 = 0;
			obj22 = obj23;
			obj24 = obj25;
			obj26 = obj27;
			obj28 = 0;
			num3 = (float)_3;
			vector = _4;
			num2 = num;
			if (obj33 == null)
			{
				object obj34 = holsters + _1;
				object obj35 = obj34 + 32;
				obj35 = gun2;
				// not recovered: Method not found @1833880
				return;
			}
			goto IL_0724;
		}
		goto IL_0732;
		IL_070e:
		NullReferenceException ex2 = new NullReferenceException();
		num2 = num;
		goto IL_0724;
		IL_029b:
		Transform _5 = _0024ldFdUo;
		if (~(_0024OkKzvu ? 1u : 0u) != 0)
		{
			float num5 = _0024odnYlF(_0024ldFdUo);
			_5 = _0024ldFdUo;
			_0024qqedtD = num5;
			_0024OkKzvu = true;
			vector = (Vector3)num5;
		}
		Vector3 vector2 = _0024HBTQUV(_5);
		num3 = _0024qqedtD;
		_0024vwHEps(vector, _0024qqedtD, out _4, out _3);
		bool flag18 = obj3 == null;
		gun = (Gun)(&_3);
		if (!flag18)
		{
			gun2 = ((Armory)obj3)._0024HzxQsj(num2, _4, _3);
			if (!gun2)
			{
				return;
			}
			bool flag19 = (object)gun2 == null;
			obj21 = 0;
			obj22 = obj23;
			obj24 = obj25;
			obj26 = obj27;
			obj28 = 0;
			num3 = (float)_3;
			vector = _4;
			num = 0;
			gun = null;
			if (!flag19)
			{
				// not recovered: Unmanaged memory load: [3CD5398]
				object obj36 = 0;
				num = (int)obj36;
				// not recovered: Method not found @1E46280
				object obj37 = default;
				bool flag20 = obj37 == null;
				obj21 = 0;
				obj22 = obj23;
				obj24 = obj25;
				obj26 = obj27;
				obj28 = 0;
				num3 = (float)_3;
				vector = _4;
				gun = (Gun)1;
				if (!flag20)
				{
					// not recovered: Unmanaged memory load: [v334 @ X0_v29+18]
					object obj38 = 0;
					// not recovered: Unmanaged memory load: [v334 @ X0_v29+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0576;
					}
					object obj39 = obj37 + 32;
					num2 = (int)obj36;
					object obj40 = 0;
					bool flag21 = true;
					while (true)
					{
						bool flag22 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38);
						object obj41 = !flag22;
						obj21 = 0;
						obj22 = obj23;
						obj24 = obj25;
						obj26 = obj27;
						obj28 = 0;
						num3 = (float)_3;
						vector = _4;
						gun = (Gun)flag21;
						if (obj41 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v262 @ X25_v7+v281 @ X23_v14*8]
						bool flag23 = (nint)0 == 0;
						obj21 = 0;
						obj22 = obj23;
						obj24 = obj25;
						obj26 = obj27;
						obj28 = 0;
						num3 = (float)_3;
						vector = _4;
						num = num2;
						gun = (Gun)flag21;
						if (!flag23)
						{
							// not recovered: Unmanaged memory load: [v262 @ X25_v7+v281 @ X23_v14*8]
							((Collider)0).enabled = false;
							// not recovered: Unmanaged memory load: [v334 @ X0_v29+18]
							obj38 = 0;
							obj40++;
							object obj42 = obj40;
							// not recovered: Unmanaged memory load: [v334 @ X0_v29+18]
							bool flag24 = (nint)obj42 < 0;
							num = 0;
							num2 = 0;
							flag21 = false;
							if (flag24)
							{
								continue;
							}
							goto IL_0576;
						}
						goto IL_070e;
					}
					goto IL_0724;
				}
			}
		}
		goto IL_070e;
	}

	[Token(Token = "0x6000E18")]
	[Address(RVA = "0x19C754C", Offset = "0x19C354C", Length = "0x144")]
	public void _0024HehspS(int _1)
	{
		Gun[] array = holsters;
		if (holsters != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_01b8;
			}
			object obj5 = holsters + _1;
			// not recovered: Unmanaged memory load: [v110 @ X8_v6+20]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			Gun[] array2 = holsters;
			if (holsters != null)
			{
				bool flag3 = array2.Length < _1;
				object obj6 = !flag3;
				object obj7 = array2.Length - _1;
				bool flag4 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag4;
				if (obj9 != null)
				{
					goto IL_01b8;
				}
				object obj10 = holsters + _1;
				object obj11 = obj10 + 32;
				obj11 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v110 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					_ = 0;
					// not recovered: Unmanaged memory load: [3CD52E0]
					object obj12 = 0;
					object obj13 = obj12;
					// not recovered: Unmanaged memory load: [v203 @ X8_v11+98]
					object obj14 = 0;
					if (!(UnityEngine.Object)obj14)
					{
						return;
					}
					object obj15 = obj12;
					// not recovered: Unmanaged memory load: [v215 @ X8_v15+98]
					object obj16 = 0;
					if (obj16 != null)
					{
						// not recovered: Unmanaged memory load: [v110 @ X8_v6+20]
						((Armory)obj16)._0024xtDVgV((Gun)0);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b8;
		IL_01b8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E19")]
	[Address(RVA = "0x19C7690", Offset = "0x19C3690", Length = "0x34")]
	public Gun _0024fIRNkO(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			Gun[] array = holsters;
			if (holsters == null)
			{
				return (Gun)(object)new NullReferenceException();
			}
			if (array.Length > _1)
			{
				object obj2 = holsters + _1;
				// not recovered: Unmanaged memory load: [v76 @ X8_v3+20]
				return (Gun)0;
			}
		}
		return null;
	}

	[Token(Token = "0x6000E1A")]
	[Address(RVA = "0x19C5784", Offset = "0x19C1784", Length = "0x1E0")]
	private void _0024tqyxod()
	{
		Gun[] array = holsters;
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		object obj14 = default;
		while (true)
		{
			if ((nint)obj5 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj5 < array.Length;
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			object obj7 = (object)array + obj5;
			object obj8 = obj7 + 32;
			UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
			obj8 = 0;
			// not recovered: Method not found @1833880
			bool flag2 = obj3 == null;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				obj3 = 1;
			}
			if ((bool)(UnityEngine.Object)obj8)
			{
				_ = 0;
				((Gun)obj8)._0024lMBnxl(false);
				object obj11 = obj;
				// not recovered: Method not found @1E46280
				// not recovered: Unmanaged memory load: [v175 @ X0_v17+18]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v175 @ X0_v17+18]
				if ((nint)0 >= (nint)1)
				{
					object obj13 = obj14 + 32;
					object obj15 = 0;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
						object obj16 = !flag3;
						if (obj16 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v83 @ X25_v7+v87 @ X29_v9*8]
						((Collider)0).enabled = true;
						// not recovered: Unmanaged memory load: [v175 @ X0_v17+18]
						obj12 = 0;
						object obj17 = obj15 + 1;
						// not recovered: Unmanaged memory load: [v175 @ X0_v17+18]
						bool flag4 = (nint)obj17 < 0;
						obj11 = 0;
						obj15 = obj17;
						if (flag4)
						{
							continue;
						}
						goto IL_01c4;
					}
					break;
				}
				goto IL_01c4;
			}
			goto IL_0287;
			IL_01c4:
			// not recovered: Unmanaged memory load: [v192 @ X20_v7 (UnityEngine.Object)+2B0]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v192 @ X20_v7 (UnityEngine.Object)+2B0]
				((Rigidbody)0).isKinematic = false;
				object obj18 = obj2;
				// not recovered: Unmanaged memory load: [v413 @ X8_v18+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v192 @ X20_v7 (UnityEngine.Object)+2B0]
				((Rigidbody)0).linearVelocity = (Vector3)obj19;
				object obj11 = 0;
			}
			bool flag5 = obj4 == null;
			object obj20 = !flag5;
			if (obj20 == null)
			{
				obj4 = 1;
			}
			WarNet._0024PIVREI((Gun)obj8);
			goto IL_0287;
			IL_0287:
			array = holsters;
			obj5++;
			bool flag6 = holsters == null;
			object obj21 = !flag6;
			if (obj21 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E1B")]
	[Address(RVA = "0x19C1784", Offset = "0x19BD784", Length = "0x124")]
	public bool _0024qIXNks(Vector3 _1)
	{
		bool flag = Traitors._0024RNniif;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && (bool)grenadePouch)
		{
			if ((object)grenadePouch != null)
			{
				Vector3 position = grenadePouch.position;
				object obj2 = _1 - _1;
				object obj4 = default;
				object obj3 = obj4 - obj4;
				object obj6 = default;
				object obj5 = obj6 - obj6;
				object obj7 = obj2 * obj2;
				object obj8 = obj3 * obj3;
				object obj9 = obj7 + obj8;
				object obj10 = obj5 * obj5;
				object obj11 = obj10 + obj9;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num = (float)obj11 - grenadePouchRadius;
				return num < 0f;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000E1C")]
	[Address(RVA = "0x19C1A2C", Offset = "0x19BDA2C", Length = "0x2C8")]
	public bool _0024DVDwFC(Vector3 _1)
	{
		Transform[] array;
		object obj5;
		object obj6 = default;
		object obj7;
		object obj8 = default;
		Vector3 vector;
		if (pouches != null)
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v149 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v337 @ X8_v10+8]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				array = pouches;
				if (pouches != null)
				{
					if (array.Length < 1)
					{
						obj5 = obj6;
						obj7 = obj8;
						vector = (Vector3)2139095039;
						goto IL_049b;
					}
					object obj9 = array.Length & 0xFFFFFFFFL;
					object obj10 = pouches + 32;
					object obj11 = obj6;
					object obj12 = obj8;
					Vector3 vector2 = _1;
					object obj13 = 0;
					object obj14 = 0;
					vector = (Vector3)2139095039;
					while (true)
					{
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
						object obj15 = !flag2;
						if (obj15 == null)
						{
							bool flag3 = obj14 == null;
							object obj16 = !flag3;
							if (obj16 == null)
							{
								obj14 = 1;
							}
							// not recovered: Unmanaged memory load: [v362 @ X25_v6+v363 @ X24_v7*8]
							bool flag4 = (UnityEngine.Object)0;
							bool flag5 = !flag4;
							obj5 = obj11;
							obj7 = obj12;
							Vector3 vector3 = vector2;
							if (!flag5)
							{
								// not recovered: Unmanaged memory load: [v362 @ X25_v6+v363 @ X24_v7*8]
								if ((nint)0 == 0)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v362 @ X25_v6+v363 @ X24_v7*8]
								Vector3 position = ((Transform)0).position;
								object obj17 = _1 - vector2;
								object obj18 = obj8 - obj12;
								obj5 = obj6 - obj11;
								object obj19 = obj17 * obj17;
								object obj20 = obj18 * obj18;
								object obj21 = obj19 + obj20;
								obj7 = obj5 * obj5;
								vector3 = (Vector3)(obj7 + obj21);
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								if (vector >= vector3)
								{
									vector = vector3;
								}
							}
							obj9 = array.Length;
							obj13++;
							bool flag6 = (nint)obj13 < array.Length;
							obj11 = obj5;
							obj12 = obj7;
							vector2 = vector3;
							if (flag6)
							{
								continue;
							}
							goto IL_049b;
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						break;
					}
				}
				goto IL_03c4;
			}
		}
		goto IL_039a;
		IL_039a:
		return false;
		IL_049b:
		if (vector >= (object)pouchRadius)
		{
			goto IL_039a;
		}
		if (array.Length <= 0)
		{
		}
		if ((bool)grenadePouch)
		{
			if ((object)grenadePouch != null)
			{
				Vector3 position2 = grenadePouch.position;
				float num = (float)_1 - pouchRadius;
				object obj22 = obj8 - obj7;
				object obj23 = obj6 - obj5;
				float num2 = num * num;
				object obj24 = obj22 * obj22;
				float num3 = num2 + (float)obj24;
				object obj25 = obj23 * obj23;
				float num4 = (float)obj25 + num3;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num5 = num4 - (float)vector;
				bool flag7 = num5 < 0f;
				bool flag8 = num5 == 0f;
				object obj26 = num4 ^ vector;
				object obj27 = num4 ^ num5;
				object obj28 = obj26 & obj27;
				bool flag9 = (nint)obj28 < 0;
				bool flag10 = flag7 == flag9;
				object obj29 = !flag8;
				return (byte)((flag10 & obj29) ? 1 : 0) != 0;
			}
			goto IL_03c4;
		}
		return true;
		IL_03c4:
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000E1D")]
	[Address(RVA = "0x19C76C4", Offset = "0x19C36C4", Length = "0x12C")]
	public bool _0024cTRcXz(_0024ZSYPRu _1, float _2)
	{
		if (_1 != null)
		{
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj = 1 - _1._0024hlTGix;
				bool flag = (nint)obj < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_026f;
				}
				object obj3 = (object)hands + obj;
				// not recovered: Unmanaged memory load: [v121 @ X8_v6+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v121 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v94 @ X8_v7+38]
					UnityEngine.Object obj5 = (UnityEngine.Object)0;
					// not recovered: Unmanaged memory load: [v94 @ X8_v7+38]
					if (!(UnityEngine.Object)0 || !_0024DVDwFC(_1._0024qEJIHU))
					{
						return false;
					}
					// not recovered: Unmanaged memory load: [v94 @ X8_v7+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+34]
						bool result;
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+1F8]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+38]
							object obj6 = num - 0;
							bool flag2 = (nint)obj6 < 0;
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+1F8]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+38]
							object obj7 = num2 ^ 0;
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+1F8]
							object obj8 = 0 ^ obj6;
							object obj9 = obj7 & obj8;
							bool flag3 = (nint)obj9 < 0;
							bool flag4 = flag2 == flag3;
							bool flag5 = !flag4;
							result = flag5;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v97 @ X21_v4 (UnityEngine.Object)+200]
							bool flag6 = (nint)0 == 0;
							result = flag6;
						}
						float num3 = _2;
						// not recovered: Unmanaged memory load: [A1D92C]
						float num4 = num3 - 0f;
						bool flag7 = num4 < 0f;
						bool flag8 = num4 == 0f;
						// not recovered: Unmanaged memory load: [A1D92C]
						object obj10 = _2 ^ 0;
						object obj11 = _2 ^ num4;
						object obj12 = obj10 & obj11;
						bool flag9 = (nint)obj12 < 0;
						bool flag10 = flag7 == flag9;
						object obj13 = !flag10;
						object obj14 = obj13 | flag8;
						object obj15 = ~obj14;
						if (obj15 == null)
						{
							return result;
						}
						return true;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_026f;
		IL_026f:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000E1E")]
	[Address(RVA = "0x19C3674", Offset = "0x19BF674", Length = "0x1E4")]
	private GunMag _0024oSIviq(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD6598]
		object obj = 0;
		float num = ammoGrabRadius;
		// not recovered: Method not found @1F3AAEC
		object obj2 = default;
		if (obj2 == null)
		{
			goto IL_02c4;
		}
		// not recovered: Unmanaged memory load: [v79 @ X0_v5+18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X0_v5+18]
		GunMag result;
		if ((nint)0 >= (nint)1)
		{
			object obj5 = default;
			object obj4 = obj5;
			object obj7 = default;
			object obj6 = obj7;
			Vector3 vector = _1;
			object obj8 = 0;
			result = null;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
				object obj9 = !flag;
				if (obj9 != null)
				{
					break;
				}
				object obj10 = obj2 + obj8;
				// not recovered: Unmanaged memory load: [v172 @ X8_v9+20]
				Component component = (Component)0;
				// not recovered: Unmanaged memory load: [v172 @ X8_v9+20]
				object obj12;
				object obj13;
				Vector3 vector2;
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v124 @ X22_v6 (UnityEngine.Component)+68]
					bool flag2 = (nint)0 == 0;
					object obj11 = !flag2;
					obj12 = obj4;
					obj13 = obj6;
					vector2 = vector;
					if (obj11 != null)
					{
						goto IL_02ff;
					}
					// not recovered: Unmanaged memory load: [v172 @ X8_v9+20]
					Transform transform = ((Component)0).transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						// not recovered: Unmanaged memory load: [v172 @ X8_v9+20]
						Transform transform2 = ((Component)0).transform;
						if ((object)transform2 != null)
						{
							Vector3 up = transform2.up;
							Vector3 vector3 = vector;
							// not recovered: Unmanaged memory load: [v124 @ X22_v6 (UnityEngine.Component)+2C]
							object obj14 = vector3 * 0;
							object obj15 = obj6;
							// not recovered: Unmanaged memory load: [v124 @ X22_v6 (UnityEngine.Component)+2C]
							object obj16 = obj15 * 0;
							object obj17 = obj4;
							// not recovered: Unmanaged memory load: [v124 @ X22_v6 (UnityEngine.Component)+2C]
							object obj18 = obj17 * 0;
							object obj19 = vector - obj14;
							object obj20 = obj6 - obj16;
							object obj21 = obj4 - obj18;
							object obj22 = _1 - obj19;
							object obj23 = obj7 - obj20;
							obj12 = obj5 - obj21;
							object obj24 = obj22 * obj22;
							object obj25 = obj23 * obj23;
							object obj26 = obj24 + obj25;
							obj13 = obj12 * obj12;
							vector2 = (Vector3)(obj13 + obj26);
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							if (vector2 < (object)num)
							{
								num = (float)vector2;
								// not recovered: Unmanaged memory load: [v172 @ X8_v9+20]
								result = (GunMag)0;
							}
							goto IL_02ff;
						}
					}
				}
				goto IL_02c4;
				IL_02ff:
				// not recovered: Unmanaged memory load: [v79 @ X0_v5+18]
				obj3 = 0;
				obj8++;
				object obj27 = obj8;
				// not recovered: Unmanaged memory load: [v79 @ X0_v5+18]
				bool flag3 = (nint)obj27 < 0;
				obj4 = obj12;
				obj6 = obj13;
				vector = vector2;
				if (flag3)
				{
					continue;
				}
				goto IL_035f;
			}
			goto IL_02d2;
		}
		result = null;
		goto IL_035f;
		IL_02c4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02d2;
		IL_02d2:
		return (GunMag)(object)new IndexOutOfRangeException();
		IL_035f:
		return result;
	}

	[Token(Token = "0x6000E1F")]
	[Address(RVA = "0x19C3ADC", Offset = "0x19BFADC", Length = "0x44C")]
	public Gun _0024ffiXtA(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		Gun result = null;
		if (!flag2)
		{
			bool flag3 = Traitors._0024RNniif;
			bool flag4 = !flag3;
			result = null;
			if (flag4)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [A1DC98]
						float num = 0f;
						float num2 = _2;
						// not recovered: Unmanaged memory load: [A1DD40]
						float num3 = num2 + 0f;
						float num4 = num3 * num3;
						float num5 = _2;
						// not recovered: Unmanaged memory load: [A1DC98]
						float num6 = num5 * 0f;
						// not recovered: Unmanaged memory load: [3CD65A0]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [3CD65A8]
						object obj7 = 0;
						float num7 = num4;
						float num8 = num6;
						object obj8 = 0;
						result = null;
						float num9 = _2;
						UnityEngine.Object obj16 = default;
						float num12 = default;
						float num13 = default;
						bool flag11 = default;
						float num28 = default;
						object obj26 = default;
						while (true)
						{
							object obj9 = obj5;
							// not recovered: Unmanaged memory load: [v493 @ X8_v15+126]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v493 @ X8_v15+126]
							if ((nint)0 == 0)
							{
								goto IL_01ad;
							}
							// not recovered: Unmanaged memory load: [v493 @ X8_v15+90]
							object obj11 = (nint)0 + (nint)8;
							object obj12;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v536 @ X10_v15-8]
								if (0 == (nint)obj6)
								{
									break;
								}
								obj10--;
								obj12 = obj11 + 16;
								bool flag5 = (nint)obj10 != 1;
								obj11 = obj12;
								if (flag5)
								{
									continue;
								}
								goto IL_01ad;
							}
							object obj13 = obj9 + obj11;
							object obj14 = obj13 + 304;
							obj12 = obj11;
							goto IL_085b;
							IL_02c6:
							// not recovered: Method not found @186D9C8
							goto IL_08a9;
							IL_08a9:
							// not recovered: Unmanaged memory load: [v622 @ X0_v19+8]
							object obj15 = 0;
							// not recovered: Indirect call: [v622 @ X0_v19] (should have been resolved before IL gen)
							float num22;
							float num24;
							if ((bool)obj16)
							{
								if ((object)obj16 == null)
								{
									goto IL_0815;
								}
								bool flag6 = ((Gun)obj16)._0024RDPaOs;
								bool flag7 = !flag6;
								object obj17 = !flag7;
								if (obj17 == null)
								{
									// not recovered: Unmanaged memory load: [v626 @ X0_v21 (UnityEngine.Object)+218]
									bool flag8 = (nint)0 == 0;
									object obj18 = !flag8;
									if (obj18 == null)
									{
										// not recovered: Unmanaged memory load: [v626 @ X0_v21 (UnityEngine.Object)+488]
										bool flag9 = (nint)0 == 0;
										object obj19 = !flag9;
										if (obj19 == null)
										{
											Transform transform = ((Component)obj16).transform;
											if ((object)transform != null)
											{
												Vector3 position = transform.position;
												float num10 = num8 - (float)_1;
												float num11 = num - num12;
												num7 -= num13;
												float num14 = num10 * num10;
												float num15 = num11 * num11;
												float num16 = num14 + num15;
												float num17 = num7 * num7;
												num8 = num17 + num16;
												bool flag10 = num8 > num4;
												num = num4;
												if (flag10)
												{
													goto IL_08ed;
												}
												Transform transform2 = ((Component)obj16).transform;
												if ((object)transform2 != null)
												{
													Vector3 position2 = transform2.position;
													Collider[] array = ((Gun)obj16)._0024QjUwZA;
													if (array != null)
													{
														float num18 = (float)_1 - num8;
														float num19 = num12 - num4;
														float num20 = num13 - num7;
														float num21 = num18 * num18;
														num = num19 * num19;
														num22 = num20 * num20;
														float num23 = num21 + num;
														num24 = num22 + num23;
														// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
														if (array.Length < 1)
														{
															goto IL_07c1;
														}
														object obj20 = array.Length & 0xFFFFFFFFL;
														object obj21 = array + 32;
														flag11 = flag11;
														float num25 = num22;
														float num26 = num;
														float num27 = num24;
														num28 = num28;
														object obj22 = 0;
														while (true)
														{
															bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
															object obj23 = !flag12;
															if (obj23 != null)
															{
																break;
															}
															// not recovered: Unmanaged memory load: [v648 @ X28_v7+v404 @ X29_v9*8]
															if ((bool)(UnityEngine.Object)0)
															{
																// not recovered: Unmanaged memory load: [v648 @ X28_v7+v404 @ X29_v9*8]
																if ((nint)0 == 0)
																{
																	goto IL_0815;
																}
																// not recovered: Unmanaged memory load: [v648 @ X28_v7+v404 @ X29_v9*8]
																if (((Collider)0).enabled)
																{
																	// not recovered: Unmanaged memory load: [v648 @ X28_v7+v404 @ X29_v9*8]
																	GameObject gameObject = ((Component)0).gameObject;
																	if ((object)gameObject == null)
																	{
																		goto IL_0815;
																	}
																	if (gameObject.activeInHierarchy)
																	{
																		// not recovered: Unmanaged memory load: [v648 @ X28_v7+v404 @ X29_v9*8]
																		Vector3 vector = ((Collider)0).ClosestPoint(_1);
																		float num29 = (float)_1 - (float)_1;
																		float num30 = num12 - num12;
																		num25 = num13 - num13;
																		float num31 = num29 * num29;
																		float num32 = num30 * num30;
																		float num33 = num31 + num32;
																		float num34 = num25 * num25;
																		float num35 = num34 + num33;
																		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																		num27 = num6 + num35;
																		flag11 = !(num28 < num27);
																		if (!flag11)
																		{
																			num26 = num6;
																		}
																		else
																		{
																			num26 = num6;
																			num28 = num27;
																		}
																	}
																}
															}
															obj20 = array.Length;
															object obj24 = obj22 + 1;
															bool flag13 = (nint)obj24 < array.Length;
															num22 = num25;
															num = num26;
															num24 = num27;
															obj22 = obj24;
															if (flag13)
															{
																continue;
															}
															goto IL_07c1;
														}
														goto IL_0823;
													}
												}
											}
											goto IL_0815;
										}
									}
								}
							}
							goto IL_08ed;
							IL_08ed:
							// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
							obj5 = 0;
							obj8++;
							// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
							bool flag14 = (nint)0 == 0;
							object obj25 = !flag14;
							if (obj25 != null)
							{
								continue;
							}
							goto IL_0815;
							IL_01ad:
							// not recovered: Method not found @186D9C8
							obj15 = 0;
							goto IL_085b;
							IL_085b:
							// not recovered: Indirect call: [v559 @ X0_v16] (should have been resolved before IL gen)
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26))
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
							object obj27 = 0;
							// not recovered: Unmanaged memory load: [v93 @ X19_v4 (UnityEngine.Object)+70]
							if ((nint)0 == 0)
							{
								goto IL_0815;
							}
							object obj28 = obj27;
							// not recovered: Unmanaged memory load: [v563 @ X8_v18+126]
							object obj29 = 0;
							// not recovered: Unmanaged memory load: [v563 @ X8_v18+126]
							if ((nint)0 == 0)
							{
								goto IL_02c6;
							}
							// not recovered: Unmanaged memory load: [v563 @ X8_v18+90]
							object obj30 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v607 @ X10_v10-8]
								if (0 == (nint)obj7)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v563 @ X8_v18+126]
								obj29 = -1;
								obj12 = obj30 + 16;
								bool flag15 = (nint)obj29 != 1;
								obj30 = obj12;
								if (flag15)
								{
									continue;
								}
								goto IL_02c6;
							}
							obj29 = obj30;
							object obj31 = obj28 + obj30;
							object obj32 = obj31 + 304;
							obj12 = obj30;
							goto IL_08a9;
							IL_07c1:
							bool flag16 = !(num28 < num9);
							num7 = num22;
							num8 = num24;
							if (!flag16)
							{
								num7 = num22;
								num8 = num24;
								result = (Gun)obj16;
								num9 = num28;
							}
							goto IL_08ed;
						}
						goto IL_005f;
					}
				}
				goto IL_0815;
			}
		}
		goto IL_005f;
		IL_0815:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0823;
		IL_0823:
		return (Gun)(object)new IndexOutOfRangeException();
		IL_005f:
		return result;
	}

	[Token(Token = "0x6000E20")]
	[Address(RVA = "0x19C60F8", Offset = "0x19C20F8", Length = "0x140")]
	private static float _0024CVkeJJ(Vector3 _1, Vector3 _2, Vector3 _3)
	{
		object obj = _3 - _2;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		Vector3 vector = default;
		object obj5 = vector - _2;
		object obj7 = default;
		object obj6 = obj7 - obj4;
		object obj9 = default;
		object obj10 = default;
		object obj8 = obj9 - obj10;
		object obj12 = default;
		object obj11 = obj12 - obj10;
		object obj13 = obj5 * obj;
		object obj14 = obj6 * obj2;
		object obj15 = obj13 + obj14;
		object obj16 = obj8 * obj11;
		object obj17 = obj16 + obj15;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		double num = (double)obj17;
		// not recovered: Unmanaged memory load: [A1DF14]
		double num2 = num / 0.0;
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
		double num4 = (double)obj2 * num3;
		double num5 = (double)obj * num3;
		double num6 = (double)obj11 * num3;
		double num7 = (double)obj4 + num4;
		double num8 = (double)_2 + num5;
		double num9 = (double)obj10 + num6;
		double num10 = (double)vector - num8;
		double num11 = (double)obj7 - num7;
		double num12 = (double)obj9 - num9;
		double num13 = num10 * num10;
		double num14 = num11 * num11;
		double num15 = num13 + num14;
		double num16 = num12 * num12;
		float result = (float)num16 + (float)num15;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		return result;
	}

	[Token(Token = "0x6000E21")]
	[Address(RVA = "0x19BBB14", Offset = "0x19B7B14", Length = "0x1F18")]
	private void _0024eeSHRw(_0024ZSYPRu _1, float _2)
	{
		if (_1 == null)
		{
			goto IL_23cc;
		}
		UnityEngine.Object obj = _1._0024wSjgHQ;
		bool flag = _1._0024wSjgHQ;
		bool flag2 = !flag;
		object obj2 = !flag2;
		object obj8;
		object obj10;
		object obj9;
		object obj7;
		if (obj2 == null)
		{
			bool flag3 = (byte)(~(_1._0024hSIqcX ? 1u : 0u)) != 0;
			object obj3 = !flag3;
			if (obj3 == null)
			{
				bool flag4 = (byte)(~(_1._0024FskLXs ? 1u : 0u)) != 0;
				object obj4 = !flag4;
				if (obj4 == null)
				{
					bool flag5 = (byte)(~(_1._0024pGJhbq ? 1u : 0u)) != 0;
					object obj5 = !flag5;
					if (obj5 == null && ~(_1._0024MVTLNc ? 1u : 0u) != 0)
					{
						flag = _1._0024bCnyMw;
						bool flag6 = !flag;
						object obj6 = !flag6;
						obj7 = 0;
						if (obj6 == null)
						{
							flag = _1._0024iBGtKe;
							bool flag7 = !flag;
							obj7 = 0;
							if (flag7)
							{
								obj8 = this + 72;
								obj9 = this + 76;
								obj10 = this + 80;
								obj7 = 0;
								goto IL_3d2f;
							}
						}
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj11 = 0;
						object obj12 = obj11;
						// not recovered: Unmanaged memory load: [v1247 @ X8_v139+98]
						obj8 = 0;
						// not recovered: Unmanaged memory load: [v1247 @ X8_v139+98]
						obj9 = (nint)0 + (nint)4;
						// not recovered: Unmanaged memory load: [v1247 @ X8_v139+98]
						obj10 = (nint)0 + (nint)8;
						goto IL_3d2f;
					}
				}
			}
		}
		obj8 = this + 60;
		obj9 = this + 64;
		obj10 = this + 68;
		obj7 = 0;
		goto IL_3d2f;
		IL_34a5:
		double num;
		double num2;
		Quaternion quaternion = _0024CgXiEr(_1, _1._0024wSjgHQ, (Vector3)num, (Quaternion)num2);
		object obj14;
		object obj13 = obj14;
		// not recovered: Unmanaged memory load: [v2766 @ X8_v57+98]
		object obj15 = 0;
		object obj16 = num * obj15;
		double num4;
		double num3 = num4;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+4]
		double num5 = num3 * 0.0;
		double num6 = (double)obj16 + num5;
		float num8;
		float num7 = num8;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+8]
		float num9 = num7 * 0f;
		float num10 = num9 + (float)num6;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+C]
		object obj17 = num2 * 0;
		float num11 = (float)obj17 + num10;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		// not recovered: Unmanaged memory load: [A1DE58]
		bool flag8 = num11 > 0f;
		float num12 = 0f;
		double num13 = 0.0;
		if (!flag8)
		{
			// not recovered: Method not found @3AE3DB0
			float num14 = num11 + num11;
			float num15 = num14;
			// not recovered: Unmanaged memory load: [A1DB54]
			num12 = num15 * 0f;
			num13 = 0.0;
		}
		Vector3 vector;
		float num16 = (float)vector;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+C]
		float num17 = num16 * 0f;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		// not recovered: Unmanaged memory load: [A1DE58]
		bool flag9 = 1.0 > 0.0;
		// not recovered: Unmanaged memory load: [A1DE58]
		object obj18 = 0;
		if (!flag9)
		{
			// not recovered: Method not found @3AE3DB0
			double num18 = 1.0 + 1.0;
			double num19 = num18;
			// not recovered: Unmanaged memory load: [A1DB54]
			num13 = num19 * 0.0;
			// not recovered: Unmanaged memory load: [A1DE58]
			obj18 = 0;
			// not recovered: Unmanaged memory load: [A1DB54]
			num17 = 0f;
		}
		bool flag10 = !((double)num12 > num13);
		Quaternion quaternion2 = (Quaternion)vector;
		float num20 = 1f;
		double num21;
		if (!flag10)
		{
			quaternion2 = (Quaternion)num2;
			num21 = num4;
			num20 = num11;
			num17 = num8;
		}
		bool flag11 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num20) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
		float num22 = 0f;
		float num23 = 0f;
		if (!flag11)
		{
			// not recovered: Method not found @3AE3DB0
			float num24 = num20 + num20;
			float num25 = num24;
			// not recovered: Unmanaged memory load: [A1DB54]
			num22 = num25 * 0f;
			num23 = 0f;
			// not recovered: Unmanaged memory load: [A1DE58]
			obj18 = 0;
		}
		object obj19 = obj15 * _1._0024mizgPE;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+4]
		nint num26 = 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+208]
		object obj20 = num26 * 0;
		object obj21 = obj19 + obj20;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+8]
		nint num27 = 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+20C]
		object obj22 = num27 * 0;
		object obj23 = obj22 + obj21;
		// not recovered: Unmanaged memory load: [v2768 @ X8_v58+C]
		nint num28 = 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+210]
		object obj24 = num28 * 0;
		object obj25 = obj24 + obj23;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18))
		{
			// not recovered: Method not found @3AE3DB0
			object obj26 = obj25 + obj25;
			float num29 = (float)obj26;
			// not recovered: Unmanaged memory load: [A1DB54]
			num23 = num29 * 0f;
		}
		float num30 = num22 - num23;
		bool flag12 = num30 < 0f;
		bool flag13 = num30 == 0f;
		object obj27 = num22 ^ num23;
		object obj28 = num22 ^ num30;
		object obj29 = obj27 & obj28;
		bool flag14 = (nint)obj29 < 0;
		object obj30 = 10600448 + 2512;
		bool flag15 = flag12 == flag14;
		object obj31 = !flag13;
		object obj32 = flag15 & obj31;
		float num31 = tuckSpeed;
		// not recovered: Unmanaged memory load: [v725 @ X9_v14+v573 @ TEMPCOND_v42*4]
		float num32 = num31 * 0f;
		object obj33 = 0f - num32;
		float num33 = (float)obj33 * _2;
		// not recovered: Method not found @3AE3DA0
		float num34 = 1f - num33;
		Quaternion a;
		Quaternion b;
		Quaternion quaternion3 = Quaternion.Internal_Slerp(in a, in b, num34);
		double num36;
		double num35 = num36 * (double)num34;
		double num37 = num2 * (double)obj18;
		_1._0024mizgPE = (Quaternion)num34;
		double num39;
		double num38 = num39 * (double)obj18;
		double num40 = num36 * (double)quaternion2;
		double num42;
		double num41 = num42 * (double)obj18;
		double num43 = num36 * num21;
		double num44 = num36 * (double)obj18;
		double num45 = num2 * (double)num34;
		double num46 = num37 + num35;
		double num47 = num42 * (double)quaternion2;
		double num48;
		object obj34 = num48;
		double num49 = num38 + num40;
		double num50 = num2 * num21;
		double num51 = num2 * (double)quaternion2;
		double num52 = num41 + num43;
		double num53 = num39 * (double)num34;
		double num54 = num44 - num45;
		double num55 = num39 * (double)quaternion2;
		double num56 = num47 + num46;
		double num57 = num39 * num21;
		double num58 = num42 * (double)num34;
		double num59 = num50 + num49;
		double num60 = num52 + num53;
		double num61 = num54 - num55;
		double num62 = num42 * num21;
		double num63 = num56 - num57;
		double num64 = num59 - num58;
		double num65 = num60 - num51;
		double num66 = num61 - num62;
		bool flag16;
		Vector3 vector4;
		object obj40;
		float num77;
		Quaternion a2;
		Quaternion quaternion5;
		if (flag16)
		{
			Quaternion rotation = default;
			Quaternion quaternion4 = Quaternion.Internal_Inverse(in rotation);
			Transform transform = _1._0024wSjgHQ.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Vector3 vector2 = (Vector3)(num63 - num);
				Vector3 vector3 = (Quaternion)num63 * vector2;
				_1._0024HDhugr = (Vector3)num63;
				Transform transform2 = _1._0024wSjgHQ.transform;
				if ((object)transform2 != null)
				{
					Quaternion rotation2 = transform2.rotation;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
					double num67 = num64 * num63;
					// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
					double num68 = num63 * (double)vector2;
					vector4 = _1._0024HDhugr;
					// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
					object obj35 = _1._0024HDhugr * _1._0024HDhugr;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+15C]
					nint num69 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+15C]
					object obj36 = num69 * 0;
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					double num70 = num67 + num68;
					// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
					double num71 = num66 * num65;
					object obj37 = obj35 + obj36;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+160]
					nint num72 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+160]
					object obj38 = num72 * 0;
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					double num73 = num70 + num71;
					// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
					object obj39 = obj37 + obj38;
					double num74 = num66 * num64;
					double num75 = num73 - num74;
					double num76 = ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj39) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0)) ? 0.0 : 1.0);
					obj40 = num75;
					num77 = (float)num76;
					a2 = (Quaternion)num63;
					quaternion5 = (Quaternion)num63;
					goto IL_4469;
				}
			}
			goto IL_23cc;
		}
		float num78 = grabEase;
		float num79 = grabEase;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if (num79 < 0f)
		{
			// not recovered: Unmanaged memory load: [A1DBB4]
			num78 = 0f;
		}
		float num80 = _2 / num78;
		float num81 = 0f - _1._0024cKJnRO;
		bool flag17 = num81 < 0f;
		object obj41 = num81 ^ num81;
		object obj42 = num81 & obj41;
		bool flag18 = (nint)obj42 < 0;
		float num82 = 0f - num80;
		bool flag19 = flag17 == flag18;
		object obj43 = !flag19;
		object obj44 = ~obj43;
		float num83 = ((obj44 != null) ? num80 : num82);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num84 = _1._0024cKJnRO + num83;
		bool flag20 = num82 < num80;
		object obj45 = !flag20;
		float num85 = num82 - num80;
		bool flag21 = num85 == 0f;
		vector4 = _1._0024HDhugr;
		object obj46 = !flag21;
		object obj47 = obj45 & obj46;
		object obj48 = ~obj47;
		num77 = ((obj48 != null) ? 0f : num84);
		a2 = _1._0024mizgPE;
		quaternion5 = (Quaternion)num63;
		goto IL_4469;
		IL_23cc:
		NullReferenceException ex = new NullReferenceException();
		goto IL_23da;
		IL_26c2:
		obj40 = _1 + 356;
		double num87;
		double num88;
		double num86 = num87 - num88;
		object obj49;
		double num90;
		double num89 = (double)obj49 - num90;
		flag16 = _1._0024VjcOwg != _1._0024wSjgHQ;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj50 = 0;
		bool flag22 = !flag16;
		UnityEngine.Object obj51 = _1._0024wSjgHQ;
		bool flag23 = flag16;
		double num91;
		if (!flag22)
		{
			object obj52 = _1 + 464;
			_1._0024VjcOwg = _1._0024wSjgHQ;
			// not recovered: Method not found @1833880
			if ((object)_1._0024wSjgHQ == null)
			{
				goto IL_23cc;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj53 = 0;
			_1._0024VHEQIG = (Vector3)num86;
			object obj54 = obj53;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+23C]
			_1._0024tzKinL = 0;
			// not recovered: Unmanaged memory load: [v1564 @ X8_v117+98]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v1494 @ X9_v26+8]
			_ = 0;
			// not recovered: Unmanaged memory load: [v1564 @ X8_v117+98]
			object obj56 = 0;
			// not recovered: Unmanaged memory load: [v1567 @ X8_v118+8]
			num91 = 0.0;
			object obj57 = obj50;
			_1._0024fBMzoD = (Vector3)obj56;
			// not recovered: Unmanaged memory load: [v1567 @ X8_v118+8]
			_ = 0;
			// not recovered: Unmanaged memory load: [v1569 @ X8_v119+98]
			object obj58 = 0;
			// not recovered: Unmanaged memory load: [3CD6580]
			object obj59 = 0;
			// not recovered: Method not found @1E46204
			UnityEngine.Object obj60 = default;
			_1._0024xlbeCs = (BoxCollider[])(object)obj60;
			object obj61 = _1 + 536;
			// not recovered: Method not found @1833880
			obj51 = obj60;
		}
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num92 = num86 - (double)_1._0024VHEQIG;
		double num93 = num92 / num91;
		double num94 = num89;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+1E8]
		double num95 = num94 - 0.0;
		float num96 = (float)num95 / _2;
		double num97 = num93;
		// not recovered: Unmanaged memory load: [v431 @ X27_v4+88]
		double num98 = num97 - 0.0;
		double num99 = num98 / num91;
		float num100 = num96;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+1F4]
		float num101 = num100 - 0f;
		float num102 = num101 / _2;
		double num103 = num99 * num99;
		float num104 = num102 * num102;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj62 = 0;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		float num105 = num104 + (float)num103;
		float num106 = maxShake * maxShake;
		double num109 = default;
		if (num105 > num106)
		{
			flag23 = (byte)(int)obj62 != 0;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			double num107 = num99 / (double)num104;
			float num108 = num102 / num106;
			num99 = num107 * num109;
			num102 = maxShake * num108;
		}
		_1._0024VHEQIG = (Vector3)num86;
		float num110 = _2 * -25f;
		// not recovered: Method not found @3AE3DA0
		double num111 = 1.0 - (double)num110;
		bool flag24 = num111 < 0.0;
		double num112 = 0.0;
		if (!flag24)
		{
			bool flag25 = !(num111 > 1.0);
			num112 = num111;
			if (!flag25)
			{
				num112 = 1.0;
			}
		}
		double num113 = num99 - (double)_1._0024fBMzoD;
		float num114 = num102;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+200]
		float num115 = num114 - 0f;
		double num117 = default;
		double num116 = num113 * num117;
		float num118 = num115 * (float)num112;
		double num119 = (double)_1._0024fBMzoD + num116;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+200]
		float num120 = 0f + num118;
		_1._0024fBMzoD = (Vector3)num119;
		bool flag29;
		Vector3 vector6;
		double num166;
		double num168;
		double num183;
		double num202;
		Quaternion rotation3;
		Vector3 euler = default;
		if ((object)_1._0024wSjgHQ != null)
		{
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+2B0]
			bool flag26 = (UnityEngine.Object)0;
			bool flag27 = !flag26;
			float num121 = 1.5f;
			object obj63 = 0;
			Rigidbody rigidbody = (Rigidbody)flag26;
			if (!flag27)
			{
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+2B0]
				rigidbody = (Rigidbody)0;
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+2B0]
				if ((nint)0 == 0)
				{
					goto IL_23cc;
				}
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+2B0]
				num121 = ((Rigidbody)0).mass;
				obj63 = 0;
			}
			obj34 = _1._0024wSjgHQ + 604;
			float num122 = num121;
			// not recovered: Unmanaged memory load: [A1DE08]
			if (num122 < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DE08]
				num121 = 0f;
			}
			// not recovered: Method not found @3AE3E40
			float num123 = stiffness / num121;
			float num124 = num123;
			// not recovered: Unmanaged memory load: [A1DD40]
			float num125 = num124 * 0f;
			bool flag28 = !flag29;
			float num126 = num123;
			float num127 = num125;
			double num128 = 1.0;
			if (!flag28)
			{
				num126 = num123 * twoHandStiffness;
				float num129 = num125;
				// not recovered: Unmanaged memory load: [A1DCE0]
				num127 = num129 * 0f;
				num128 = 0.5;
			}
			float num130 = climbRecover * _2;
			object obj64 = 0f - num130;
			// not recovered: Method not found @3AE3DA0
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+28C]
			double num131 = 0.0 * (double)obj64;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+290]
			float num132 = 0f * (float)obj64;
			float num133 = thumpSettle * _2;
			object obj65 = 0f - num133;
			// not recovered: Method not found @3AE3DA0
			// not recovered: Unmanaged memory load: [v433 @ X28_v4+38]
			float num134 = 0f * (float)num117;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+23C]
			object obj66 = -_1._0024tzKinL;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+23C]
			bool flag30 = 0 == (nint)obj66;
			double num135 = num109;
			float num136 = num132;
			double num137 = num131;
			Vector3 vector5 = vector6;
			double num138 = num128;
			if (!flag30)
			{
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+23C]
				_1._0024tzKinL = 0;
				bool flag31 = (nint)obj66 < 1;
				num135 = num109;
				num136 = num132;
				num137 = num131;
				vector5 = vector6;
				num138 = num128;
				if (!flag31)
				{
					object obj67 = obj66 - 4;
					bool flag32 = (nint)obj67 < 0;
					object obj68 = obj66 ^ 4;
					object obj69 = obj66 ^ obj67;
					object obj70 = obj68 & obj69;
					bool flag33 = (nint)obj70 < 0;
					bool flag34 = flag32 == flag33;
					object obj71 = !flag34;
					object obj72 = ~obj71;
					object obj73 = ((obj72 != null) ? ((object)4) : obj66);
					num136 = num132;
					num137 = num131;
					double num161;
					float num163;
					object obj75 = default;
					do
					{
						// not recovered: Unmanaged memory load: [A1D794]
						nint num139 = 0;
						// not recovered: Unmanaged memory load: [A1DBC8]
						float num140 = UnityEngine.Random.Range(num139, 0f);
						// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+58]
						float num141 = 0f * kickRise;
						float num142 = num141;
						// not recovered: Unmanaged memory load: [A1DFD0]
						float num143 = num142 * 0f;
						float num144 = num123 * num143;
						float num145 = num144;
						// not recovered: Unmanaged memory load: [A1D940]
						float num146 = num145 * 0f;
						float num147 = num140 * num146;
						// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+280]
						float num148 = 0f - num147;
						// not recovered: Unmanaged memory load: [A1D9AC]
						nint num149 = 0;
						// not recovered: Unmanaged memory load: [A1E028]
						float num150 = UnityEngine.Random.Range(num149, 0f);
						// not recovered: Unmanaged memory load: [A1DA9C]
						nint num151 = 0;
						// not recovered: Unmanaged memory load: [A1DB10]
						float num152 = UnityEngine.Random.Range(num151, 0f);
						float num153 = num150 * (float)num117;
						// not recovered: Unmanaged memory load: [v433 @ X28_v4+28]
						float num154 = 0f + num153;
						// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+54]
						float num155 = 0f * kickPush;
						float num156 = num125 * num155;
						float num157 = num156;
						// not recovered: Unmanaged memory load: [A1D940]
						float num158 = num157 * 0f;
						float num159 = num156;
						// not recovered: Unmanaged memory load: [A1D940]
						float num160 = num159 * 0f;
						num161 = 0f - num160;
						float num162 = num158;
						// not recovered: Unmanaged memory load: [A1DDC8]
						num163 = num162 * 0f;
						// not recovered: Unmanaged memory load: [A1DD44]
						nint num164 = 0;
						// not recovered: Unmanaged memory load: [A1DBBC]
						float num165 = UnityEngine.Random.Range(num164, 0f);
						vector5 = (Vector3)(num158 * num165);
						Vector3 vector7 = (Quaternion)num166 * vector5;
						// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+264]
						double num167 = 0.0 + num168;
						object obj74 = obj34 + num166;
						obj34 = obj74;
						// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+54]
						float num169 = 0f * thumpBack;
						float num172;
						double num173;
						if (flag29)
						{
							float num170 = num169;
							// not recovered: Unmanaged memory load: [A1D420]
							float num171 = num170 * 0f;
							num172 = num134 + num171;
							// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+30]
							bool flag35 = (nint)0 != 1;
							// not recovered: Unmanaged memory load: [A1DF3C]
							num173 = 0.0;
							num134 = num172;
							// not recovered: Unmanaged memory load: [A1D420]
							num138 = 0.0;
							if (!flag35)
							{
								goto IL_1089;
							}
						}
						else
						{
							num172 = num134 + num169;
							// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+30]
							bool flag36 = (nint)0 == 1;
							num173 = 1.0;
							if (flag36)
							{
								goto IL_1089;
							}
							num134 = num172;
							num138 = num168;
						}
						goto IL_2a37;
						IL_2a37:
						obj73--;
						continue;
						IL_1089:
						num138 = climbPerShot;
						double num174 = (double)climbPerShot * (double)obj75;
						double num175 = num174 * num173;
						double num176 = num137 + num175;
						// not recovered: Unmanaged memory load: [A1DE54]
						nint num177 = 0;
						// not recovered: Unmanaged memory load: [A1DF18]
						float num178 = UnityEngine.Random.Range(num177, 0f);
						float num179 = num178 * (float)num175;
						float num180 = num136 + num179;
						num136 = num180;
						num137 = num176;
						num134 = num172;
						vector7 = (Vector3)0;
						goto IL_2a37;
					}
					while ((nint)obj73 != 1);
					num135 = num117;
					double num181 = num161;
					double num182 = num163;
					num123 = (float)num183;
				}
			}
			bool flag37 = !flag29;
			float num184 = maxClimb;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num185 = num184 * 0f;
			object obj76 = !flag37;
			object obj77 = ~obj76;
			float num186 = ((obj77 != null) ? maxClimb : num185);
			double num187 = num137 * num137;
			float num188 = num136 * num136;
			double num189 = num187 + (double)num188;
			float num190 = num186 * num186;
			bool flag38 = !(num189 > (double)num190);
			float num191 = num136;
			double num192 = num137;
			if (!flag38)
			{
				Vector3 vector7 = (Vector3)obj62;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				num188 = (float)num137 / num190;
				float num193 = num136 / num190;
				num192 = (double)num188 * (double)num186;
				num191 = num193 * num186;
			}
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
			float num194 = thumpBite * _2;
			object obj78 = 0f - num194;
			// not recovered: Method not found @3AE3DA0
			double num195 = 1.0 - (double)obj78;
			double num205 = default;
			double num213 = default;
			Quaternion quaternion6 = default;
			if (num195 < 0.0 || !(num195 > 1.0))
			{
				float num196 = num188;
				// not recovered: Unmanaged memory load: [v433 @ X28_v4+40]
				float num197 = num196 - 0f;
				float num198 = num197 * (float)num117;
				// not recovered: Unmanaged memory load: [v433 @ X28_v4+40]
				float num199 = 0f + num198;
				double num200 = num166;
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+244]
				Vector3 vector8 = (Quaternion)num200 * (Vector3)0;
				object obj79 = num166 * num166;
				double num201 = num202 * num202;
				double num203 = num168 * num168;
				double num204 = num202;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+200]
				num205 = num204 * 0.0;
				double num206 = (double)obj79 + num201;
				double num207 = num168;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+1FC]
				double num208 = num207 * 0.0;
				double num209 = num203 + num206;
				double num210 = num208 - num205;
				double num211 = num209;
				// not recovered: Unmanaged memory load: [A1DBB4]
				double num212 = num211 + 0.0;
				num213 = (double)_1._0024fBMzoD * num202;
				double num214 = num210 / num212;
				double num215 = num166;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+1FC]
				object obj80 = num215 * 0;
				quaternion6 = (Quaternion)(num213 - obj80);
				Quaternion quaternion7 = Quaternion.Internal_Inverse(in rotation3);
				Vector3 vector9 = quaternion6 * (Vector3)num214;
			}
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+258]
			float num216 = 0f;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+250]
			double num217 = 0.0;
			num48 = (double)obj34;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+264]
			float num218 = 0f;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+268]
			float num219 = 0f;
			// not recovered: Unmanaged memory load: [v433 @ X28_v4+10]
			double num220 = 0.0;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+274]
			float num221 = 0f;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+280]
			float num222 = 0f;
			double num223 = num128 * (double)inertia;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+278]
			double num224 = 0.0;
			// not recovered: Unmanaged memory load: [v433 @ X28_v4+28]
			object obj81 = 0;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			object obj82 = default;
			double num225 = num213 * (double)obj82;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+200]
			double num226 = 0.0 * num223;
			object obj83 = 0.0 - num226;
			float num227 = inertia - 12f;
			bool flag39 = num227 < 0f;
			object obj84 = inertia ^ 0xC;
			object obj85 = inertia ^ num227;
			object obj86 = obj84 & obj85;
			bool flag40 = (nint)obj86 < 0;
			bool flag41 = flag39 == flag40;
			object obj87 = !flag41;
			object obj88 = ~obj87;
			float num228 = ((obj88 != null) ? 12f : inertia);
			float num229 = num228 - 1f;
			bool flag42 = num229 < 0f;
			bool flag43 = num229 == 0f;
			object obj89 = num228 ^ 1;
			object obj90 = num228 ^ num229;
			object obj91 = obj89 & obj90;
			bool flag44 = (nint)obj91 < 0;
			bool flag45 = flag42 == flag44;
			object obj92 = !flag43;
			object obj93 = flag45 & obj92;
			object obj94 = ~obj93;
			if (obj94 != null)
			{
				num228 = 1f;
			}
			float num230 = _2 / num228;
			float num231 = damping + damping;
			float num232 = num230 * kickSnap;
			float num233 = riseDamping + riseDamping;
			double num234 = num192;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num235 = num234 * 0.0;
			float num236 = num232 - 1f;
			bool flag46 = num236 < 0f;
			bool flag47 = num236 == 0f;
			object obj95 = (double)num232 ^ 1.0;
			object obj96 = num232 ^ num236;
			object obj97 = obj95 & obj96;
			bool flag48 = (nint)obj97 < 0;
			double num237 = (double)quaternion6 * num223;
			double num238 = num205 * (double)obj82;
			bool flag49 = flag46 == flag48;
			object obj98 = !flag47;
			object obj99 = flag49 & obj98;
			object obj100 = ~obj99;
			if (obj100 == null)
			{
				num232 = 1f;
			}
			float num239 = num127 * num231;
			float num240 = num127 * num127;
			float num241 = num126 * num126;
			float num242 = num126 * num233;
			double num243 = default;
			num220 = num243;
			float num244 = default;
			num219 = num244;
			double num245 = default;
			num217 = num245;
			float num246 = default;
			num218 = num246;
			double num247 = default;
			num224 = num247;
			float num248 = default;
			num216 = num248;
			object obj101 = default;
			obj81 = obj101;
			float num249 = default;
			num221 = num249;
			float num250 = default;
			num222 = num250;
			double num251 = default;
			num48 = num251;
			float num252 = default;
			num228 = num252;
			object obj102 = default;
			object obj103 = default;
			object obj104 = default;
			object obj105 = default;
			object obj106 = default;
			object obj108 = default;
			do
			{
				float num253 = num221 * num242;
				float num254 = num219 + (float)num235;
				double num255 = num217 * (double)obj102;
				float num256 = num218 * num239;
				double num257 = num224 * (double)obj103;
				double num258 = num48 * (double)obj104;
				num228--;
				float num259 = num241 * num254;
				double num260 = num238 - num255;
				double num261 = num220 * (double)obj105;
				float num262 = num240 * num216;
				double num263 = num237 - (double)num259;
				double num264 = num260 - num258;
				double num265 = num225 - num261;
				float num266 = (float)obj83 - num262;
				double num267 = num263 - (double)num253;
				float num268 = num222 * num232;
				double num269 = num264 * (double)obj106;
				double num270 = num265 - num257;
				float num271 = num266 - num256;
				object obj107 = obj81 * obj108;
				float num272 = num230 * (float)num267;
				num48 += num269;
				num222 -= num268;
				double num273 = num270 * (double)obj106;
				float num274 = num230 * num271;
				obj81 -= obj107;
				float num275 = num268 + num272;
				double num276 = (double)obj107 + num273;
				num218 += num274;
				num221 += num275;
				double num277 = num48 * (double)obj106;
				num224 += num276;
				float num278 = num230 * num218;
				float num279 = num230 * num221;
				num217 += num277;
				double num280 = num224 * (double)obj106;
				num216 += num278;
				num219 += num279;
				num220 += num280;
			}
			while (num228 != 1f);
			double num281 = num217 * num217;
			float num282 = num216 * num216;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num283 = num282 + (float)num281;
			float num284 = maxSwayOffset * maxSwayOffset;
			bool flag50 = !(num283 > num284);
			double num285 = num220;
			float num286 = num219;
			if (!flag50)
			{
				object obj109 = obj62;
				// not recovered: Unmanaged memory load: [v2437 @ X0_v151+DC]
				if ((nint)0 != 0)
				{
				}
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				double num287 = num217 / (double)num282;
				float num288 = num216 / num284;
				num217 = num287 * num109;
				num216 = num288 * maxSwayOffset;
				num285 = num220;
				num286 = num219;
			}
			float num289 = num286 * num286;
			double num290 = num285 * num285;
			// not recovered: Unmanaged memory load: [3CD4D50]
			obj14 = 0;
			float num291 = num289 + (float)num290;
			float num292 = (float)num135 + num291;
			// not recovered: Unmanaged memory load: [A1DCA8]
			float num293 = 0f;
			// not recovered: Unmanaged memory load: [A1DCA8]
			bool flag51 = !(num292 > 0f);
			double num294 = num135;
			if (!flag51)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				num293 = num286 / num293;
				num294 = num285 / num135;
				float num295 = num293;
				// not recovered: Unmanaged memory load: [A1DE3C]
				num286 = num295 * 0f;
				num285 = num294 * (double)maxSwayOffset;
			}
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num296 = num293 * (float)num294;
			// not recovered: Unmanaged memory load: [A1DB54]
			object obj110 = default;
			float num297 = 0f * (float)obj110;
			Vector3 vector10 = (Vector3)(num296 * maxSwayOffset);
			float num298 = num297;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num299 = num298 * 0f;
			Quaternion quaternion8 = Quaternion.Internal_FromEulerRad(in euler);
			double num300 = num183 * (double)vector10;
			double num301 = num166;
			// not recovered: Unmanaged memory load: [A1DB54]
			double num302 = num301 * 0.0;
			double num303 = num183 * (double)num299;
			double num304 = num202;
			// not recovered: Unmanaged memory load: [A1DB54]
			double num305 = num304 * 0.0;
			double num306 = num183;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num307 = num306 * 0.0;
			double num308 = num168;
			// not recovered: Unmanaged memory load: [A1DB54]
			double num309 = num308 * 0.0;
			double num310 = num183;
			// not recovered: Unmanaged memory load: [A1DB54]
			double num311 = num310 * 0.0;
			double num312 = num166 * (double)vector10;
			double num313 = num300 + num302;
			double num314 = num202;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num315 = num314 * 0.0;
			double num316 = num303 + num305;
			double num317 = num168 * (double)vector10;
			double num318 = num202 * (double)vector10;
			double num319 = num307 + num309;
			double num320 = num166 * (double)num299;
			double num321 = num311 - num312;
			double num322 = num202 * (double)num299;
			double num323 = num168 * (double)num299;
			double num324 = num315 + num313;
			double num325 = num317 + num316;
			double num326 = num166;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num327 = num326 * 0.0;
			double num328 = num168;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num329 = num328 * 0.0;
			double num330 = num320 + num319;
			double num331 = num321 - num322;
			double num332 = num324 - num323;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+2A0]
			nint num333 = 0;
			// not recovered: Unmanaged memory load: [A1DCA0]
			Vector3 vector11 = (Vector3)(num333 * 0);
			double num334 = num330 - num318;
			double num335 = num331 - num329;
			double num336 = num325 - num327;
			Quaternion quaternion9 = Quaternion.Internal_FromEulerRad(in euler);
			double num337 = num335 * num334;
			double num338 = num335 * num336;
			double num339 = num335 * num329;
			double num340 = num332 * num331;
			double num341 = num336 * num331;
			double num342 = num334 * num331;
			double num343 = num335 * num331;
			double num344 = num332 * num334;
			double num345 = num337 + num340;
			double num346 = num336 * num329;
			double num347 = num338 + num341;
			double num348 = num334 * num334;
			double num349 = num339 + num342;
			double num350 = num332 * num336;
			double num351 = num343 - num344;
			double num352 = num336 * num336;
			double num353 = num336 * num334;
			double num354 = num332 * num329;
			double num355 = num334 * num329;
			double num356 = num346 + num345;
			double num357 = num334 * num336;
			double num358 = num348 + num347;
			double num359 = num350 + num349;
			double num360 = num351 - num352;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj111 = 0;
			num2 = num356 - num357;
			object obj112 = obj111;
			double num361 = num87 + num217;
			num42 = num359 - num353;
			// not recovered: Unmanaged memory load: [v2607 @ X8_v52+98]
			object obj113 = 0;
			num39 = num358 - num354;
			num36 = num360 - num355;
			float num363 = default;
			float num362 = (float)vector6 + num363;
			float num364 = (float)obj49 + num216;
			double num365 = num166;
			// not recovered: Unmanaged memory load: [v2609 @ X8_v53+48]
			Vector3 vector12 = (Quaternion)num365 * (Vector3)0;
			object obj114 = obj14;
			double num366 = num166;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+29C]
			object obj115 = num366 * 0;
			double num367 = num202;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+29C]
			double num368 = num367 * 0.0;
			// not recovered: Unmanaged memory load: [v2623 @ X8_v54+98]
			object obj116 = 0;
			double num369 = num168;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+29C]
			double num370 = num369 * 0.0;
			num = num361 - (double)obj115;
			num4 = (double)num362 - num368;
			num8 = num364 - (float)num370;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+F8]
			bool flag52 = (UnityEngine.Object)0;
			bool flag53 = !flag52;
			// not recovered: Unmanaged memory load: [v2628 @ X8_v55+C]
			vector = (Vector3)0;
			// not recovered: Unmanaged memory load: [v2628 @ X8_v55+4]
			num21 = 0.0;
			float num371 = num363;
			a = (Quaternion)vector11;
			if (flag53)
			{
				goto IL_34a5;
			}
			Transform transform3 = _1._0024wSjgHQ.transform;
			// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+F8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+F8]
				Vector3 position2 = ((Transform)0).position;
				if ((object)transform3 != null)
				{
					// not recovered: Unmanaged memory load: [v2628 @ X8_v55+C]
					Vector3 vector13 = transform3.InverseTransformPoint((Vector3)0);
					object obj117 = obj111;
					// not recovered: Unmanaged memory load: [v2897 @ X8_v70+98]
					object obj118 = 0;
					// not recovered: Unmanaged memory load: [v2902 @ X8_v71+48]
					Vector3 vector14 = (Quaternion)num2 * (Vector3)0;
					Vector3 vector15 = (Quaternion)num2 * (Vector3)0;
					// not recovered: Unmanaged memory load: [v2628 @ X8_v55+4]
					float num372 = 0f;
					// not recovered: Unmanaged memory load: [A1DBBC]
					float num373 = num372 + 0f;
					if (num373 > 0f)
					{
						double num374 = num + num2;
						// not recovered: Unmanaged memory load: [A1DE44]
						object obj119 = num2 * 0;
						double num375 = num374 - (double)obj119;
						// not recovered: Unmanaged memory load: [A1DC64]
						bool flag54 = Physics.SphereCast((Vector3)num375, 0f, (Vector3)num2, out var _, num373, (int)blockLayers, QueryTriggerInteraction.Ignore);
						// not recovered: Unmanaged memory load: [3CD4D50]
						obj14 = 0;
						bool flag55 = !flag54;
						object obj120 = 0;
						// not recovered: Unmanaged memory load: [v2628 @ X8_v55+C]
						vector = (Vector3)0;
						// not recovered: Unmanaged memory load: [v2628 @ X8_v55+4]
						num21 = 0.0;
						num371 = num373;
						a = (Quaternion)vector11;
						if (!flag55)
						{
							object obj121 = default;
							float num376 = (float)obj121 / num373;
							bool flag56 = num376 < 0f;
							double num377 = 0.0;
							if (!flag56)
							{
								bool flag57 = !((double)num376 > 1.0);
								num377 = num376;
								if (!flag57)
								{
									num377 = 1.0;
								}
							}
							object obj122 = default;
							double num378 = num39 * (double)obj122;
							double num379 = num42 * 0.0;
							object obj123 = default;
							double num380 = num42 * (double)obj123;
							float num381 = (float)num2 * (float)obj122;
							double num382 = num378 - num379;
							float num383 = (float)num2 * 0f;
							double num384 = num380 - (double)num381;
							double num385 = num39 * (double)obj123;
							double num386 = num382 * num382;
							float num387 = num383 - (float)num385;
							double num388 = num384 * num384;
							double num389 = num386 + num388;
							float num390 = num387 * num387;
							float num391 = num390 + (float)num389;
							double num392 = 1.0 - num377;
							// not recovered: Unmanaged memory load: [A1DBB4]
							bool flag58 = !(num391 < 0f);
							Quaternion quaternion10 = (Quaternion)num382;
							double num393 = num387;
							if (!flag58)
							{
								object obj124 = obj111;
								// not recovered: Unmanaged memory load: [v3168 @ X8_v88+98]
								object obj125 = 0;
								// not recovered: Unmanaged memory load: [v3174 @ X8_v89+30]
								Vector3 vector16 = (Quaternion)num2 * (Vector3)0;
								quaternion10 = (Quaternion)num2;
								num393 = num42;
								num384 = num39;
							}
							double num394 = num392 * (double)maxTuck;
							double num395 = num394;
							// not recovered: Unmanaged memory load: [A1DCE0]
							double num396 = num395 * 0.0;
							double num397 = ((!((double)maxTuck < num396)) ? num396 : ((double)maxTuck));
							object obj126 = quaternion10 * quaternion10;
							double num398 = num384 * num384;
							// not recovered: Unmanaged memory load: [3CD4D50]
							obj14 = 0;
							double num399 = (double)obj126 + num398;
							double num400 = num393 * num393;
							double num401 = num399 + num400;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [A1DF8C]
							double num402;
							double num403;
							if (num401 > 0.0)
							{
								num402 = (double)quaternion10 / num401;
								num403 = num384 / num401;
							}
							else
							{
								object obj127 = obj111;
								// not recovered: Unmanaged memory load: [v3348 @ X8_v85+98]
								object obj128 = 0;
								num402 = (double)obj128;
								// not recovered: Unmanaged memory load: [v3349 @ X8_v86+4]
								num403 = 0.0;
							}
							Quaternion quaternion11 = Quaternion.Internal_AngleAxis((float)num397, in euler);
							obj120 = 0;
							vector = (Vector3)num402;
							num21 = num403;
							num371 = (float)num2;
							a = (Quaternion)num402;
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4D50]
						obj14 = 0;
						// not recovered: Unmanaged memory load: [v2628 @ X8_v55+C]
						vector = (Vector3)0;
						// not recovered: Unmanaged memory load: [v2628 @ X8_v55+4]
						num21 = 0.0;
						num371 = num363;
						a = (Quaternion)vector11;
					}
					goto IL_34a5;
				}
			}
		}
		goto IL_23cc;
		IL_3d2f:
		object obj129 = _1 + 240;
		float num404 = holdBlendSpeed * _2;
		object obj130 = 0f - num404;
		// not recovered: Method not found @3AE3DA0
		double num405 = 1.0 - (double)obj130;
		bool flag59 = num405 < 0.0;
		double num406 = 0.0;
		if (!flag59)
		{
			bool flag60 = !(num405 > 1.0);
			num406 = num405;
			if (!flag60)
			{
				num406 = 1.0;
			}
		}
		object obj131 = obj10;
		// not recovered: Unmanaged memory load: [v449 @ X22_v4+8]
		object obj132 = obj131 - 0;
		object obj133 = obj8 - obj129;
		double num407 = (double)obj133 * num117;
		double num408 = (double)obj132 * num406;
		Vector3 vector17 = (Vector3)(obj129 + num407);
		// not recovered: Unmanaged memory load: [v449 @ X22_v4+8]
		double num409 = 0.0 + num408;
		_1._0024iyJeqF = vector17;
		if ((bool)_0024PKkjdg)
		{
			GorillaBodyRig gorillaBodyRig = _0024PKkjdg;
			if (_1._0024hlTGix != 0)
			{
				if ((object)_0024PKkjdg == null)
				{
					goto IL_23cc;
				}
				object obj134 = _0024PKkjdg + 524;
				// not recovered: Unmanaged memory load: [v449 @ X22_v4+8]
				_ = 0;
				obj134 = obj129;
			}
			else
			{
				if ((object)_0024PKkjdg == null)
				{
					goto IL_23cc;
				}
				// not recovered: Unmanaged memory load: [v449 @ X22_v4+8]
				_ = 0;
				gorillaBodyRig.leftHoldOffset = (Vector3)obj129;
			}
		}
		double num427;
		if ((bool)_1._0024wSjgHQ)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			double num410 = (double)_1._0024iyJeqF * num409;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
			nint num411 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			Vector3 vector18 = (Vector3)(num411 * 0);
			Quaternion quaternion12 = Quaternion.Internal_FromEulerRad(in euler);
			if ((bool)_0024PKkjdg)
			{
				if ((object)_0024PKkjdg == null)
				{
					goto IL_23cc;
				}
				bool _3 = _1._0024hlTGix == 0;
				Vector3 vector19 = _0024PKkjdg._0024AursQd(_3);
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
				obj49 = 0;
				vector6 = vector18;
				num87 = num410;
			}
			else
			{
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				obj49 = 0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
				vector6 = (Vector3)0;
				num87 = (double)_1._0024qEJIHU;
			}
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj135 = 1 - _1._0024hlTGix;
				bool flag61 = (nint)obj135 < array.Length;
				object obj136 = !flag61;
				if (obj136 != null)
				{
					goto IL_23da;
				}
				object obj137 = (object)hands + obj135;
				// not recovered: Unmanaged memory load: [v783 @ X8_v15+20]
				object obj138 = 0;
				// not recovered: Unmanaged memory load: [v783 @ X8_v15+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
					double num412 = 0.0 * num410;
					Quaternion quaternion13 = _1._0024vrBHiy;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj139 = quaternion13 * 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
					object obj140 = 0 * vector18;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
					nint num413 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj141 = num413 * 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
					nint num414 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
					object obj142 = num414 * 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
					nint num415 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj143 = num415 * 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
					nint num416 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj144 = num416 * 0;
					double num417 = (double)_1._0024vrBHiy * num410;
					double num418 = num412 + (double)obj139;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
					nint num419 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
					object obj145 = num419 * 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
					double num420 = 0.0 * num410;
					object obj146 = obj140 + obj141;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
					double num421 = 0.0 * num410;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
					object obj147 = 0 * vector18;
					object obj148 = obj142 + obj143;
					double num182 = (double)_1._0024vrBHiy * (double)vector18;
					Quaternion quaternion14 = _1._0024vrBHiy;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
					object obj149 = quaternion14 * 0;
					double num181 = (double)obj144 - num417;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
					double num422 = 0.0 * (double)vector18;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
					nint num423 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+F8]
					object obj150 = num423 * 0;
					num88 = (double)obj145 + num418;
					num91 = num421 + (double)obj146;
					num90 = num182 + (double)obj148;
					double num424 = num181 - num422;
					double num425 = num88 - (double)obj147;
					double num426 = num91 - (double)obj149;
					num427 = num90 - num420;
					double num428 = num424 - (double)obj150;
					// not recovered: Unmanaged memory load: [v435 @ X25_v4+40]
					flag29 = (UnityEngine.Object)0 == _1._0024wSjgHQ;
					bool flag62 = !flag29;
					Vector3 toDirection = default;
					b = (Quaternion)toDirection;
					num166 = num425;
					num202 = num426;
					num168 = num427;
					num183 = num428;
					rotation3 = (Quaternion)num410;
					if (!flag62)
					{
						float num429 = _2 * -14f;
						// not recovered: Method not found @3AE3DA0
						double num430 = 1.0 - (double)num429;
						bool flag63 = num430 < 0.0;
						double num431 = 0.0;
						if (!flag63)
						{
							bool flag64 = !(num430 > 1.0);
							num431 = num430;
							if (!flag64)
							{
								num431 = 1.0;
							}
						}
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+AC]
						nint num432 = 0;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+A0]
						object obj151 = num432 - 0;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+B4]
						nint num433 = 0;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+A8]
						object obj152 = num433 - 0;
						double num434 = (double)obj151 * num117;
						double num435 = (double)obj152 * num431;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+A0]
						Vector3 vector20 = (Vector3)(0 + num434);
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+A8]
						num181 = 0.0 + num435;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+104]
						double num436 = 0.0 - num87;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+108]
						object obj153 = 0 - vector6;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+10C]
						object obj154 = 0 - obj49;
						Vector3 vector21 = (Quaternion)num425 * vector20;
						double num437 = num436 * num436;
						object obj155 = obj153 * obj153;
						double num438 = num437 + (double)obj155;
						object obj156 = obj154 * obj154;
						double num439 = num438 + (double)obj156;
						// not recovered: Unmanaged memory load: [A1DEAC]
						bool flag65 = !(num439 > 0.0);
						b = (Quaternion)toDirection;
						num166 = num425;
						num202 = num426;
						num168 = num427;
						num183 = num428;
						double num440 = default;
						num182 = num440;
						rotation3 = (Quaternion)num410;
						num88 = num425;
						num91 = num426;
						num90 = num427;
						if (!flag65)
						{
							object obj157 = num425 * num425;
							double num441 = num426 * num426;
							double num442 = (double)obj157 + num441;
							double num443 = num427 * num427;
							double num444 = num443 + num442;
							// not recovered: Unmanaged memory load: [A1DF14]
							bool flag66 = !(num444 > 0.0);
							b = (Quaternion)toDirection;
							num166 = num425;
							num202 = num426;
							num168 = num427;
							num183 = num428;
							num182 = num440;
							rotation3 = (Quaternion)num410;
							num88 = num425;
							num91 = num426;
							num90 = num427;
							if (!flag66)
							{
								Quaternion quaternion15 = Quaternion.Internal_FromToRotation(in euler, in toDirection);
								double num445 = num428 * num425;
								double num446 = num425 * num426;
								double num447 = num428 * num426;
								double num448 = num427 * num426;
								double num449 = num426 * num426;
								double num450 = num428 * num427;
								double num451 = num428 * num426;
								double num452 = num425 * num425;
								double num453 = num446 + num445;
								double num454 = num427 * num426;
								double num455 = num449 + num447;
								double num456 = num425 * num427;
								double num457 = num448 + num450;
								double num458 = num426 * num425;
								double num459 = num427 * num425;
								double num460 = num451 - num452;
								double num461 = num454 + num453;
								double num462 = num426 * num426;
								num91 = num425 * num426;
								num182 = num456 + num455;
								num422 = num426 * num427;
								num90 = num427 * num427;
								num181 = num458 + num457;
								double num463 = num460 - num462;
								double num464 = num182 - num459;
								double num465 = num461 - num422;
								double num466 = num181 - num91;
								num88 = num463 - num90;
								b = (Quaternion)num436;
								num166 = num465;
								num202 = num464;
								num168 = num466;
								num183 = num88;
								rotation3 = (Quaternion)num425;
							}
						}
					}
					if (!_0024jhbZwt)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj158 = 0;
						object obj159 = obj158;
						// not recovered: Unmanaged memory load: [v1454 @ X8_v125+98]
						object obj160 = 0;
						num88 = (double)obj160;
						// not recovered: Unmanaged memory load: [v1455 @ X8_v126+4]
						num91 = 0.0;
						// not recovered: Unmanaged memory load: [v1455 @ X8_v126+8]
						num90 = 0.0;
						goto IL_26c2;
					}
					if ((object)_0024jhbZwt != null)
					{
						Transform transform4 = _0024jhbZwt.transform;
						if ((object)transform4 != null)
						{
							Vector3 position3 = transform4.position;
							goto IL_26c2;
						}
					}
				}
			}
			goto IL_23cc;
		}
		object obj161 = _1 + 464;
		_1._0024VjcOwg = null;
		// not recovered: Method not found @1833880
		return;
		IL_4469:
		_1._0024cKJnRO = num77;
		Vector3 vector22 = quaternion5 * vector4;
		Transform transform5 = _1._0024wSjgHQ.transform;
		if ((object)transform5 != null)
		{
			float num467 = num77 + num77;
			float num468 = num77 * num77;
			double num469 = 3.0 - (double)num467;
			float num470 = num468 * (float)num469;
			float num471 = num470 * (float)num65;
			float num472 = num470 * (float)num64;
			float num473 = num470 * (float)quaternion5;
			float num474 = num8 + num471;
			double num475 = num4 + (double)num472;
			double num476 = num + (double)num473;
			Vector3 position4 = transform5.position;
			double num477 = num476 - num;
			double num478 = num475 - (double)num472;
			float num479 = num474 - num473;
			double num480 = num477 / (double)_2;
			double num481 = num478 / (double)_2;
			float num482 = num479 / _2;
			double num483 = (double)_0024YMbsPP + num480;
			// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+178]
			double num484 = 0.0 + num481;
			float num485 = num482;
			// not recovered: Unmanaged memory load: [this @ X0 (GunHands)+17C]
			float num486 = num485 + 0f;
			Transform transform6 = _1._0024wSjgHQ.transform;
			Quaternion b2 = default;
			Quaternion quaternion16 = Quaternion.Internal_Slerp(in a2, in b2, num470);
			if ((object)transform6 != null)
			{
				double num487 = num66 * (double)num470;
				double num488 = num63 * (double)_0024YMbsPP;
				double num489 = num65 * (double)obj40;
				double num490 = num487 + num488;
				double num491 = num64 * (double)num486;
				double num492 = num491 + num490;
				Quaternion rotation4 = (Quaternion)(num492 - num489);
				transform6.SetPositionAndRotation((Vector3)num476, rotation4);
				if (!_0024PKkjdg)
				{
					return;
				}
				bool _4 = _1._0024hlTGix == 0;
				_1._0024wSjgHQ._0024dAnqVD(_4, out var _5, out var _6);
				double num493 = num66 * (double)_5;
				object obj162 = default;
				double num494 = num63 * (double)obj162;
				object obj163 = default;
				double num495 = num66 * (double)obj163;
				double num496 = num64 * (double)obj162;
				double num497 = num66 * 0.0;
				double num498 = num65 * (double)obj162;
				double num499 = num66 * (double)obj162;
				double num500 = num63 * (double)_5;
				double num501 = num493 + num494;
				double num502 = num64 * 0.0;
				double num503 = num495 + num496;
				double num504 = num65 * (double)_5;
				double num505 = num64 * (double)_5;
				double num506 = num497 + num498;
				double num507 = num63 * (double)obj163;
				double num508 = num499 - num500;
				double num509 = num64 * (double)obj163;
				double num510 = num65 * (double)obj163;
				double num511 = num502 + num501;
				double num512 = num504 + num503;
				double num513 = num63 * 0.0;
				double num514 = num65 * 0.0;
				double num515 = num507 + num506;
				double num516 = num508 - num509;
				double num517 = num511 - num510;
				double num518 = num512 - num513;
				double num519 = num515 - num505;
				double num520 = num516 - num514;
				Quaternion rotation5 = default;
				Quaternion quaternion17 = Quaternion.Internal_Inverse(in rotation5);
				double num521 = num520 * num427;
				double num522 = num517 * num514;
				double num523 = num521 + num522;
				double num524 = num518 * num510;
				double num525 = num519 * num505;
				double num526 = num524 + num523;
				double num527 = num526 - num525;
				Vector3 vector23 = (Quaternion)num63 * _6;
				bool _7 = _1._0024hlTGix == 0;
				Vector3 _8 = (Vector3)(num + num63);
				_0024WHKvic(_7, (Quaternion)num527, _8);
				if ((object)_0024PKkjdg != null)
				{
					bool _9 = _1._0024hlTGix == 0;
					float _10 = 1f - num470;
					_0024PKkjdg._0024mZczfg(_9, _1._0024wSjgHQ, _1._0024IJKBqT, _10);
					if (!flag29)
					{
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+48]
						if ((UnityEngine.Object)0 == _1._0024wSjgHQ)
						{
							// not recovered: Unmanaged memory load: [v85 @ X20_v4 (UnityEngine.Object)+148]
							if ((bool)(UnityEngine.Object)0)
							{
								object obj164 = obj14;
								// not recovered: Unmanaged memory load: [v3612 @ X8_v66+98]
								object obj165 = 0;
								Vector3 vector24 = _1._0024wSjgHQ._0024uFuNyi;
								// not recovered: Unmanaged memory load: [v435 @ X25_v4+10]
								bool _11 = (nint)0 == 0;
								_0024WHKvic(_11, (Quaternion)obj165, (Vector3)_1._0024IJKBqT);
							}
						}
						return;
					}
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
					// not recovered: Unmanaged memory load: [v435 @ X25_v4+A0]
					Vector3 vector25 = (Quaternion)num63 * (Vector3)0;
					// not recovered: Unmanaged memory load: [v435 @ X25_v4+10]
					bool _12 = (nint)0 == 0;
					Vector3 _13 = (Vector3)(num + num63);
					Quaternion _14 = default;
					_0024ZiSyfS(_12, _14, _13);
					if ((object)_0024PKkjdg != null)
					{
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+10]
						bool flag67 = (nint)0 == 0;
						GorillaBodyRig gorillaBodyRig2 = _0024PKkjdg;
						bool _15 = flag67;
						Gun _16 = _1._0024wSjgHQ;
						// not recovered: Unmanaged memory load: [v435 @ X25_v4+30]
						gorillaBodyRig2._0024mZczfg(_15, _16, 0f, 1f);
						return;
					}
				}
			}
		}
		goto IL_23cc;
		IL_23da:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E22")]
	[Address(RVA = "0x19C77F0", Offset = "0x19C37F0", Length = "0x8B0")]
	private unsafe Quaternion _0024CgXiEr(_0024ZSYPRu _1, Gun _2, Vector3 _3, Quaternion _4)
	{
		GunHands gunHands;
		Vector3 vector7;
		Vector3 vector8;
		Quaternion quaternion5;
		Vector3 vector9;
		Vector3 vector10;
		Vector3 vector11;
		Vector3 vector30;
		if (_1 != null)
		{
			bool flag = _1._0024xlbeCs == null;
			gunHands = this;
			if (flag)
			{
				goto IL_0d6a;
			}
			Gun gun = default;
			if ((object)gun != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v767 @ X8_v14+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
				Vector3 vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
				Vector3 vector2 = (Vector3)0;
				Transform transform = gun.transform;
				if ((object)transform != null)
				{
					Quaternion rotation = transform.rotation;
					Quaternion rotation2 = default;
					Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
					BoxCollider[] array = _1._0024xlbeCs;
					if (_1._0024xlbeCs != null)
					{
						int num;
						if (array.Length >= 1)
						{
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							Vector3 vector3 = default;
							object obj4 = vector3 * 0;
							object obj5 = _4 * _4;
							object obj6 = vector3 * obj3;
							Vector3 vector4 = default;
							object obj7 = vector4 * _4;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							object obj8 = vector3 * 0;
							Vector3 vector5 = default;
							object obj9 = vector5 * _4;
							object obj10 = vector3 * _4;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							object obj11 = _4 * 0;
							object obj12 = obj4 + obj5;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							object obj13 = vector4 * 0;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							object obj14 = _4 * 0;
							object obj15 = obj6 + obj7;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							object obj16 = vector5 * 0;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							object obj17 = vector4 * 0;
							object obj18 = obj8 + obj9;
							object obj19 = _4 * obj3;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							object obj20 = vector5 * 0;
							object obj21 = obj10 - obj11;
							object obj22 = vector4 * obj3;
							object obj23 = vector5 * obj3;
							Quaternion quaternion2 = (Quaternion)(obj13 + obj12);
							Quaternion quaternion3 = (Quaternion)(obj16 + obj15);
							object obj24 = array.Length & 0xFFFFFFFFL;
							object obj25 = obj19 + obj18;
							Vector3 vector6 = (Vector3)(obj21 - obj22);
							Quaternion quaternion4 = (Quaternion)(quaternion2 - obj23);
							object obj26 = quaternion3 - obj14;
							object obj27 = obj25 - obj17;
							object obj28 = vector6 - obj20;
							// not recovered: Unmanaged memory load: [3CD54E0]
							object obj29 = 0;
							float distance = 0f;
							Vector3 direction = (Vector3)0;
							Gun gun2 = gun;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							vector7 = (Vector3)0;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							vector8 = (Vector3)0;
							quaternion5 = (Quaternion)obj3;
							object obj30 = 0;
							object obj31 = 0;
							object obj32 = 0;
							Quaternion quaternion6 = quaternion4;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
							vector9 = (Vector3)0;
							// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
							vector10 = (Vector3)0;
							vector11 = (Vector3)obj3;
							Quaternion quaternion7 = (Quaternion)obj3;
							Gun gun3 = gun;
							Vector3 vector12 = _3;
							Quaternion quaternion8 = _4;
							Vector3 vector13 = vector4;
							object obj33 = 0;
							Vector3 vector14 = vector5;
							Vector3 vector21 = default;
							Vector3 vector24 = default;
							object obj73 = default;
							while (true)
							{
								bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24);
								object obj34 = !flag2;
								if (obj34 != null)
								{
									break;
								}
								object obj35 = (object)_1._0024xlbeCs + obj30;
								bool flag3 = obj32 == null;
								object obj36 = !flag3;
								if (obj36 == null)
								{
									obj32 = 1;
								}
								// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
								bool flag4 = (UnityEngine.Object)0;
								bool flag5 = !flag4;
								num = 0;
								gunHands = (GunHands)flag4;
								float num5;
								Vector3 vector29;
								if (!flag5)
								{
									// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
										bool flag6 = ((Collider)0).enabled;
										bool flag7 = !flag6;
										num = 0;
										gunHands = (GunHands)flag6;
										if (flag7)
										{
											goto IL_0e84;
										}
										// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
										Transform transform2 = ((Component)0).transform;
										if ((object)transform2 != null)
										{
											Vector3 position = transform2.position;
											Transform transform3 = gun3.transform;
											if ((object)transform3 != null)
											{
												Vector3 position2 = transform3.position;
												Vector3 vector15 = vector2 - vector2;
												Vector3 vector16 = quaternion4 * vector15;
												// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
												Transform transform4 = ((Component)0).transform;
												if ((object)transform4 != null)
												{
													Quaternion rotation3 = transform4.rotation;
													// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
													Transform transform5 = ((Component)0).transform;
													if ((object)transform5 != null)
													{
														object obj37 = obj28 * obj28;
														object obj38 = obj28 * obj27;
														object obj39 = quaternion4 * quaternion4;
														object obj40 = obj27 * obj28;
														object obj41 = obj28 * obj26;
														object obj42 = obj26 * obj28;
														object obj43 = obj28 * quaternion4;
														object obj44 = quaternion4 * obj28;
														object obj45 = obj37 - obj39;
														object obj46 = obj26 * obj26;
														object obj47 = obj38 + obj40;
														object obj48 = quaternion4 * obj26;
														object obj49 = obj41 + obj42;
														object obj50 = obj27 * quaternion4;
														object obj51 = obj43 + obj44;
														quaternion6 = (Quaternion)(obj26 * obj27);
														object obj52 = obj45 - obj46;
														Vector3 vector17 = (Vector3)(obj48 + obj47);
														Quaternion quaternion9 = (Quaternion)(obj50 + obj49);
														object obj53 = obj26 * quaternion4;
														object obj54 = quaternion4 * obj27;
														object obj55 = quaternion6 + obj51;
														obj18 = obj27 * obj26;
														Quaternion quaternion10 = (Quaternion)(vector17 - obj53);
														Quaternion quaternion11 = (Quaternion)(quaternion9 - obj54);
														Quaternion quaternion12 = (Quaternion)(obj55 - obj18);
														Vector3 lossyScale = transform5.lossyScale;
														// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
														Vector3 center = ((BoxCollider)0).center;
														Vector3 vector18 = (Vector3)(obj52 * obj52);
														Vector3 vector19 = quaternion12 * vector18;
														// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
														Vector3 size = ((BoxCollider)0).size;
														object obj56 = obj29;
														Quaternion quaternion13;
														Vector3 vector20;
														if (obj33 != null)
														{
															quaternion13 = quaternion11;
															vector20 = vector21;
														}
														else
														{
															quaternion13 = quaternion11;
															vector20 = vector21;
															obj33 = 1;
														}
														// not recovered: Unmanaged memory load: [v1460 @ X0_v101+98]
														object obj57 = 0;
														int num2 = (int)blockLayers;
														bool flag8 = obj31 == null;
														object obj58 = !flag8;
														if (obj58 == null)
														{
															obj31 = 1;
														}
														object obj59 = quaternion9 * quaternion10;
														Vector3 vector22 = _3 + quaternion4;
														Quaternion quaternion14 = (Quaternion)(vector20 + obj26);
														object obj60 = obj52 * quaternion12;
														Vector3 vector23 = vector24 + obj27;
														object obj61 = vector17 * quaternion13;
														vector14 = vector22 + quaternion12;
														quaternion8 = (Quaternion)(quaternion14 + quaternion11);
														// not recovered: Unmanaged memory load: [A1DF18]
														vector6 = (Vector3)(obj60 * 0);
														// not recovered: Unmanaged memory load: [A1DF18]
														quaternion2 = (Quaternion)(obj61 * 0);
														// not recovered: Unmanaged memory load: [A1DF18]
														quaternion3 = (Quaternion)(obj59 * 0);
														vector13 = vector23 + quaternion10;
														Vector3 center2 = vector14;
														Vector3 halfExtents = vector6;
														// not recovered: Unmanaged memory load: [v1467 @ X8_v48+10]
														int num3 = Physics.OverlapBoxNonAlloc(center2, halfExtents, (Collider[])0, quaternion12, num2, QueryTriggerInteraction.Ignore);
														bool flag9 = num3 < 1;
														nint num4 = unchecked((nint)null);
														gun2 = (Gun)1;
														// not recovered: Unmanaged memory load: [v1467 @ X8_v48+10]
														UnityEngine.Object obj62 = (UnityEngine.Object)0;
														vector2 = vector14;
														vector = vector13;
														quaternion7 = quaternion8;
														num = num2;
														gunHands = (GunHands)num3;
														vector12 = _3;
														if (flag9)
														{
															goto IL_0e84;
														}
														Quaternion quaternion15 = (Quaternion)(vector14 - _3);
														Vector3 vector25 = quaternion8 - vector20;
														Vector3 vector26 = vector13 - vector24;
														num4 = unchecked((nint)null);
														QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;
														num5 = (float)vector10;
														Vector3 vector27 = vector26;
														Vector3 vector28 = vector13;
														Quaternion quaternion16 = quaternion15;
														vector12 = vector11;
														object obj63 = 0;
														while (true)
														{
															object obj64 = obj29;
															// not recovered: Unmanaged memory load: [v1516 @ X8_v51+98]
															object obj65 = 0;
															// not recovered: Unmanaged memory load: [v1517 @ X8_v52+10]
															object obj66 = 0;
															// not recovered: Unmanaged memory load: [v1517 @ X8_v52+10]
															if ((nint)0 == 0)
															{
																break;
															}
															object obj67 = obj63;
															// not recovered: Unmanaged memory load: [v432 @ X8_v53+18]
															bool flag10 = (nint)obj67 < 0;
															object obj68 = !flag10;
															if (obj68 != null)
															{
																goto end_IL_11a0;
															}
															// not recovered: Unmanaged memory load: [v1517 @ X8_v52+10]
															object obj69 = 0 + obj63;
															// not recovered: Unmanaged memory load: [v1519 @ X8_v54+20]
															obj62 = (UnityEngine.Object)0;
															// not recovered: Unmanaged memory load: [v1519 @ X8_v54+20]
															bool flag11 = (UnityEngine.Object)0;
															bool flag12 = !flag11;
															gun2 = (Gun)queryTriggerInteraction;
															vector29 = vector6;
															vector2 = vector27;
															vector = vector28;
															quaternion7 = quaternion16;
															num = 0;
															gunHands = (GunHands)flag11;
															if (!flag12)
															{
																bool flag13 = obj32 == null;
																object obj70 = !flag13;
																if (obj70 == null)
																{
																	obj32 = 1;
																}
																if ((bool)_0024jhbZwt)
																{
																	if ((object)obj62 == null)
																	{
																		break;
																	}
																	Transform transform6 = ((Component)obj62).transform;
																	if ((object)_0024jhbZwt == null)
																	{
																		break;
																	}
																	Transform transform7 = _0024jhbZwt.transform;
																	if ((object)transform6 == null)
																	{
																		break;
																	}
																	bool flag14 = transform6.IsChildOf(transform7);
																	bool flag15 = !flag14;
																	num2 = (int)transform6;
																	if (!flag15)
																	{
																		gun2 = null;
																		num2 = (int)transform6;
																		vector29 = vector6;
																		vector2 = vector27;
																		vector = vector28;
																		quaternion7 = quaternion16;
																		num = (int)transform7;
																		gunHands = (GunHands)flag14;
																		goto IL_0f20;
																	}
																}
																else
																{
																	bool flag16 = (object)obj62 == null;
																	num2 = (int)_0024jhbZwt;
																	if (flag16)
																	{
																		break;
																	}
																}
																Transform transform8 = ((Component)obj62).transform;
																if ((object)transform8 == null)
																{
																	break;
																}
																Vector3 position3 = transform8.position;
																Transform transform9 = ((Component)obj62).transform;
																if ((object)transform9 == null)
																{
																	break;
																}
																Quaternion rotation4 = transform9.rotation;
																bool flag17 = obj31 == null;
																object obj71 = !flag17;
																if (obj71 == null)
																{
																	obj31 = 1;
																}
																// not recovered: Unmanaged memory load: [v1149 @ X8_v43+20]
																bool flag18 = Physics.ComputePenetration((Collider)0, vector22, quaternion12, (Collider)obj62, vector27, (Quaternion)vector28, out direction, out distance);
																bool flag19 = !flag18;
																num4 = (nint)(&distance);
																object obj72 = 0;
																gun2 = (Gun)(&direction);
																vector29 = (Vector3)quaternion12;
																vector2 = vector22;
																vector = vector23;
																quaternion7 = quaternion14;
																num = (int)obj62;
																gunHands = (GunHands)flag18;
																quaternion8 = (Quaternion)vector27;
																vector13 = (Vector3)quaternion16;
																vector14 = vector28;
																if (!flag19)
																{
																	float num6 = (float)direction * distance;
																	float num7 = (float)obj73 * distance;
																	float num8 = 0f * distance;
																	vector12 += num6;
																	vector29 = vector9 + num7;
																	float num9 = num5 + num8;
																	num4 = (nint)(&distance);
																	obj72 = 0;
																	gun2 = (Gun)(&direction);
																	vector7 = vector26;
																	vector8 = vector25;
																	quaternion5 = quaternion15;
																	vector9 = vector29;
																	num5 = num9;
																	vector2 = vector26;
																	vector = (Vector3)num7;
																	quaternion7 = quaternion15;
																	num = (int)obj62;
																	gunHands = (GunHands)flag18;
																	quaternion8 = (Quaternion)vector27;
																	vector13 = (Vector3)quaternion16;
																	vector14 = vector28;
																}
															}
															goto IL_0f20;
															IL_0f20:
															obj63++;
															bool flag20 = num3 != (nint)obj63;
															queryTriggerInteraction = (QueryTriggerInteraction)gun2;
															vector6 = vector29;
															vector27 = vector2;
															vector28 = vector;
															quaternion16 = quaternion7;
															if (flag20)
															{
																continue;
															}
															goto IL_0b90;
														}
													}
												}
											}
										}
									}
									goto IL_0e08;
								}
								goto IL_0e84;
								IL_0b90:
								vector6 = vector29;
								vector10 = (Vector3)num5;
								vector11 = vector12;
								gun3 = gun;
								goto IL_0e84;
								IL_0e84:
								obj24 = array.Length;
								obj30++;
								if ((nint)obj30 < array.Length)
								{
									continue;
								}
								goto IL_0bb5;
								continue;
								end_IL_11a0:
								break;
							}
							goto IL_0e16;
						}
						// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
						vector7 = (Vector3)0;
						// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
						vector8 = (Vector3)0;
						vector30 = (Vector3)obj3;
						// not recovered: Unmanaged memory load: [v430 @ X8_v15+4]
						vector9 = (Vector3)0;
						// not recovered: Unmanaged memory load: [v430 @ X8_v15+8]
						vector10 = (Vector3)0;
						vector11 = (Vector3)obj3;
						num = 0;
						gunHands = (GunHands)quaternion;
						goto IL_1050;
					}
				}
			}
		}
		goto IL_0e08;
		IL_0bb5:
		vector30 = (Vector3)quaternion5;
		goto IL_1050;
		IL_0d6a:
		return (Quaternion)gunHands;
		IL_1050:
		object obj74 = vector11 * vector11;
		object obj75 = vector9 * vector9;
		object obj76 = obj74 + obj75;
		object obj77 = vector10 * vector10;
		object obj78 = obj76 + obj77;
		// not recovered: Unmanaged memory load: [A1DE9C]
		if ((nint)obj78 >= 0)
		{
			object obj79 = vector30 * vector30;
			object obj80 = vector8 * vector8;
			object obj81 = obj79 + obj80;
			object obj82 = vector7 * vector7;
			object obj83 = obj81 + obj82;
			// not recovered: Unmanaged memory load: [A1DF14]
			if ((nint)obj83 >= 0)
			{
				object obj84 = vector9 * vector7;
				object obj85 = vector11 * vector7;
				object obj86 = vector10 * vector8;
				object obj87 = vector10 * vector30;
				object obj88 = obj86 - obj84;
				object obj89 = obj85 - obj87;
				object obj90 = vector9 * vector30;
				object obj91 = vector11 * vector8;
				object obj92 = obj90 - obj91;
				object obj93 = obj88 * obj88;
				object obj94 = obj89 * obj89;
				object obj95 = obj93 + obj94;
				object obj96 = obj92 * obj92;
				object obj97 = obj96 + obj95;
				// not recovered: Unmanaged memory load: [A1DE9C]
				if ((nint)obj97 >= 0)
				{
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj98 = 0;
					object obj99 = obj98;
					// not recovered: Unmanaged memory load: [v1297 @ X0_v15+DC]
					if ((nint)0 != 0)
					{
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					}
					else
					{
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					}
					object obj100 = obj98;
					// not recovered: Unmanaged memory load: [v1336 @ X0_v18+DC]
					if ((nint)0 == 0)
					{
						object obj101 = default;
						obj100 = obj101;
					}
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Method not found @3AE3E50
					// not recovered: Unmanaged memory load: [A1DB54]
					object obj102 = obj78 * 0;
					float num10 = (float)obj102;
					// not recovered: Unmanaged memory load: [A1DD40]
					float num11 = num10 * 0f;
					float angle = ((!(maxTuck < num11)) ? num11 : maxTuck);
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					if ((nint)obj96 > 0)
					{
					}
					Vector3 axis = default;
					return Quaternion.Internal_AngleAxis(angle, in axis);
				}
			}
		}
		goto IL_0d6a;
		IL_0e08:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0e16;
		IL_0e16:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Quaternion)ex2;
	}

	[Token(Token = "0x6000E23")]
	[Address(RVA = "0x19C8298", Offset = "0x19C4298", Length = "0x24C")]
	private void _0024ZiSyfS(bool _1, Quaternion _2, Vector3 _3)
	{
		object obj = ((!_1) ? ((object)(_0024PKkjdg + 120)) : ((object)(_0024PKkjdg + 96)));
		if ((bool)(UnityEngine.Object)obj)
		{
			Vector3 vector = _0024PKkjdg._0024uREfax(_1);
			Quaternion rotation = ((Transform)obj).rotation;
			Quaternion rotation2 = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
			Vector3 position = ((Transform)obj).position;
			Vector3 vector2 = (Vector3)(_2 - _2);
			Vector3 vector3 = _2 * vector2;
			((Transform)obj).rotation = _2;
			object obj3 = default;
			object obj4 = default;
			object obj2 = obj3 - obj4;
			object obj5 = _3 - _2;
			object obj7 = default;
			object obj8 = default;
			object obj6 = obj7 - obj8;
			object obj9 = obj5 * obj5;
			object obj10 = obj2 * obj2;
			object obj11 = obj9 + obj10;
			object obj12 = obj6 * obj6;
			object obj13 = obj12 + obj11;
			// not recovered: Unmanaged memory load: [A1DDD0]
			if ((nint)obj13 > 0)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj14 = obj5;
				// not recovered: Unmanaged memory load: [A1DDD0]
				object obj15 = obj14 / 0;
				// not recovered: Unmanaged memory load: [A1D9F4]
				obj5 = obj15 * 0;
			}
			object obj16 = _2 + obj5;
			Vector3 vector4 = _2 * (Vector3)_2;
			Vector3 position2 = (Vector3)(obj16 + _2);
			((Transform)obj).position = position2;
		}
	}

	[Token(Token = "0x6000E24")]
	[Address(RVA = "0x19C80A0", Offset = "0x19C40A0", Length = "0x1F8")]
	private void _0024WHKvic(bool _1, Quaternion _2, Vector3 _3)
	{
		object obj = ((!_1) ? ((object)(_0024PKkjdg + 120)) : ((object)(_0024PKkjdg + 96)));
		if ((bool)(UnityEngine.Object)obj)
		{
			Vector3 vector = _0024PKkjdg._0024AursQd(_1);
			Vector3 position = ((Transform)obj).position;
			Vector3 vector2 = (Vector3)(_2 - _2);
			Quaternion rotation = ((Transform)obj).rotation;
			object obj3 = default;
			object obj2 = obj3 * _2;
			object obj4 = _2 * obj3;
			object obj5 = obj2 + obj4;
			object obj7 = default;
			object obj8 = default;
			object obj6 = obj7 * obj8;
			object obj9 = obj8 * obj7;
			object obj10 = obj6 + obj5;
			Quaternion rotation2 = (Quaternion)(obj10 - obj9);
			((Transform)obj).rotation = rotation2;
			Vector3 vector3 = _2 * vector2;
			Vector3 position2 = _3 + _2;
			((Transform)obj).position = position2;
		}
	}

	[Token(Token = "0x6000E25")]
	[Address(RVA = "0x19BE228", Offset = "0x19BA228", Length = "0x1E0")]
	private void _0024setoaH(_0024ZSYPRu _1)
	{
		if (~(_1._0024xEToiG ? 1u : 0u) != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v176 @ X8_v8+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v223 @ X8_v12+98]
		object obj5 = 0;
		Quaternion rotation = _1._0024MFsFaP.rotation;
		Quaternion _2 = default;
		((Vehicles)obj5)._0024Ereyso(_1, _2);
		if (!_0024PKkjdg)
		{
			return;
		}
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v237 @ X8_v16+98]
		object obj7 = 0;
		if (((Vehicles)obj7)._0024MGsXAQ(_1, out Vector3 _3, out Quaternion _4))
		{
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v247 @ X8_v20+98]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v88 @ X8_v22+98]
			if ((nint)0 != 0)
			{
				Quaternion rotation2 = _1._0024MFsFaP.rotation;
				_0024ZSYPRu obj11 = null;
			}
			else
			{
				_0024ZSYPRu obj11 = _1;
			}
			// not recovered: Method not found @198C690
			bool _5 = _1._0024hlTGix == 0;
			_0024ZiSyfS(_5, _4, _3);
		}
	}

	[Token(Token = "0x6000E26")]
	[Address(RVA = "0x19C84E4", Offset = "0x19C44E4", Length = "0xC")]
	public void _0024RdEWjC(float _1)
	{
		_0024KmDVHW = _1;
		_0024qqedtD = _1;
	}

	[Token(Token = "0x6000E27")]
	[Address(RVA = "0x19C84F0", Offset = "0x19C44F0", Length = "0x8C")]
	private static float _0024ECpsTR(Gun _1, Vector3 _2)
	{
		Transform transform = _1.transform;
		Vector3 position = _1.cover.position;
		object obj2 = default;
		object obj = obj2 - obj2;
		object obj4 = default;
		object obj3 = obj4 - obj4;
		Vector3 direction = _2 - _2;
		Vector3 vector = transform.InverseTransformDirection(direction);
		object obj5 = 0 - obj;
		// not recovered: Method not found @3AE3E50
		float num = (float)obj3;
		// not recovered: Unmanaged memory load: [A1DB54]
		return num * 0f;
	}

	[Token(Token = "0x6000E28")]
	[Address(RVA = "0x19C2DC0", Offset = "0x19BEDC0", Length = "0x318")]
	private bool _0024SkeXRG(_0024ZSYPRu _1, Gun _2)
	{
		int num5;
		if ((object)_2 != null)
		{
			Vector3 vector2 = default;
			object obj2 = default;
			UnityEngine.Object cover;
			if (_2._0024FaSGVK && _2._0024TSMwcu)
			{
				if ((bool)_2.beltPart)
				{
					if (_1 == null)
					{
						goto IL_03cd;
					}
					Vector3 vector = _2._0024SYzvHB;
					object obj = _1._0024qEJIHU - vector2;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
					float num2 = default;
					float num = 0f - num2;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
					obj2 = 0 - obj2;
					object obj3 = obj * obj;
					float num3 = num * num;
					float num4 = (float)obj3 + num3;
					object obj4 = obj2 * obj2;
					vector2 = (Vector3)(obj4 + num4);
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					if (vector2 < (object)beltRadius)
					{
						object obj5 = _1 + 88;
						obj5 = _2;
						// not recovered: Method not found @1833880
						Vector3 vector3 = _0024rCyEqt(_1);
						_2._0024nelvsS(vector2);
						// not recovered: Unmanaged memory load: [3CD54F8]
						object _3 = 0;
						_0024iiGCsC((string)_3, _1._0024qEJIHU, 0.5f);
						num5 = _1._0024hlTGix;
						goto IL_03fd;
					}
				}
				cover = _2.cover;
			}
			else
			{
				cover = _2.cover;
			}
			if ((bool)cover && (bool)_2.coverGrip)
			{
				if (_1 == null || (object)_2.coverGrip == null)
				{
					goto IL_03cd;
				}
				Vector3 position = _2.coverGrip.position;
				object obj6 = _1._0024qEJIHU - vector2;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
				float num6 = 0f - beltRadius;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj7 = 0 - obj2;
				object obj8 = obj6 * obj6;
				float num7 = num6 * num6;
				float num8 = (float)obj8 + num7;
				object obj9 = obj7 * obj7;
				float num9 = (float)obj9 + num8;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (!(num9 > coverRadius))
				{
					object obj10 = _1 + 80;
					obj10 = _2;
					// not recovered: Method not found @1833880
					_2._0024upFznL = true;
					_ = _2._0024idRlWa;
					// not recovered: Unmanaged memory load: [v407 @ X21_v5+B4]
					float num10 = _0024ECpsTR(_2, (Vector3)0);
					num5 = _1._0024hlTGix;
					_1._0024pwiuZU = num10;
					goto IL_03fd;
				}
			}
			return false;
		}
		goto IL_03cd;
		IL_03cd:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_03fd:
		int _4 = num5;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_4, 0.25f, 0f);
		return true;
	}

	[Token(Token = "0x6000E29")]
	[Address(RVA = "0x19C857C", Offset = "0x19C457C", Length = "0xA8")]
	private Vector3 _0024rCyEqt(_0024ZSYPRu _1)
	{
		bool flag = _0024PKkjdg;
		if (flag)
		{
			if (_1 != null && (object)_0024PKkjdg != null)
			{
				bool _2 = _1._0024hlTGix == 0;
				return _0024PKkjdg._0024AursQd(_2);
			}
		}
		else if (_1 != null)
		{
			return (Vector3)flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000E2A")]
	[Address(RVA = "0x19B94E0", Offset = "0x19B54E0", Length = "0xB4")]
	private void _0024oIPYkI(_0024ZSYPRu _1)
	{
		object obj = _1 + 80;
		if ((bool)(UnityEngine.Object)obj)
		{
			object obj2 = obj;
			_ = 0;
		}
		object obj3 = _1 + 88;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj3;
			_ = 0;
		}
		obj = 0;
		// not recovered: Method not found @1833880
		obj3 = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E2B")]
	[Address(RVA = "0x19BDCB4", Offset = "0x19B9CB4", Length = "0x574")]
	private void _0024EqAWph(_0024ZSYPRu _1)
	{
		Gun gun;
		GunHands gunHands;
		float num6;
		if (_1 != null)
		{
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj = 1 - _1._0024hlTGix;
				bool flag = (nint)obj < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_099d;
				}
				object obj3 = (object)hands + obj;
				// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
					UnityEngine.Object obj5 = (UnityEngine.Object)0;
					object obj8 = default;
					object obj10 = default;
					object obj12 = default;
					if ((bool)_1._0024GzQnpO)
					{
						gun = _1._0024GzQnpO;
						if ((object)_1._0024GzQnpO != null)
						{
							bool flag2 = _1._0024GzQnpO._0024BJlIFZ;
							bool flag3 = !flag2;
							gunHands = (GunHands)flag2;
							if (!flag3)
							{
								if ((object)gun.cover == null)
								{
									goto IL_098f;
								}
								Vector3 position = gun.cover.position;
								// not recovered: Unmanaged memory load: [3CD47E8]
								object obj6 = 0;
								gunHands = (GunHands)obj6;
								object obj7 = _1._0024qEJIHU - obj8;
								// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
								object obj9 = 0 - obj10;
								// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
								object obj11 = 0 - obj12;
								object obj13 = obj7 * obj7;
								object obj14 = obj9 * obj9;
								object obj15 = obj13 + obj14;
								object obj16 = obj11 * obj11;
								object obj17 = obj16 + obj15;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DF18]
								if ((nint)obj17 <= 0)
								{
									float num = _0024ECpsTR(_1._0024GzQnpO, _1._0024qEJIHU);
									float num2 = num - _1._0024pwiuZU;
									float num3 = num2 / 1.13587E+09f;
									// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
									float num4 = num3 * 1.13587E+09f;
									float num5 = num2 - num4;
									bool flag4 = num5 < 0f;
									num6 = 0f;
									if (!flag4)
									{
										bool flag5 = num5 > 1.13587E+09f;
										float num7 = 1.13587E+09f;
										if (!flag5)
										{
											bool flag6 = !(num5 > 1.1274813E+09f);
											num7 = num5;
											num6 = num5;
											if (flag6)
											{
												goto IL_09de;
											}
										}
										num6 = num7 + 3.2833536E+09f;
									}
									goto IL_09de;
								}
							}
							goto IL_0590;
						}
					}
					else if ((bool)_1._0024wzNBVu)
					{
						Gun gun2 = _1._0024wzNBVu;
						if ((object)_1._0024wzNBVu != null)
						{
							bool flag7 = _1._0024wzNBVu._0024BJlIFZ;
							bool flag8 = !flag7;
							gunHands = (GunHands)flag7;
							if (!flag8)
							{
								bool flag9 = _1._0024wzNBVu._0024FaSGVK;
								bool flag10 = !flag9;
								gunHands = (GunHands)flag9;
								if (!flag10)
								{
									bool flag11 = _1._0024wzNBVu._0024TSMwcu;
									bool flag12 = !flag11;
									gunHands = (GunHands)flag11;
									if (!flag12)
									{
										if ((object)gun2.tray == null)
										{
											goto IL_098f;
										}
										Vector3 position2 = gun2.tray.position;
										// not recovered: Unmanaged memory load: [3CD47E8]
										object obj18 = 0;
										gunHands = (GunHands)obj18;
										object obj19 = _1._0024qEJIHU - obj8;
										// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
										object obj20 = 0 - obj10;
										// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
										object obj21 = 0 - obj12;
										object obj22 = obj19 * obj19;
										object obj23 = obj20 * obj20;
										object obj24 = obj22 + obj23;
										object obj25 = obj21 * obj21;
										Vector3 vector = (Vector3)(obj25 + obj24);
										// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
										// not recovered: Unmanaged memory load: [A1DC98]
										if (vector <= (object)0)
										{
											Vector3 vector2 = _0024rCyEqt(_1);
											_1._0024wzNBVu._0024nelvsS(vector);
											if ((object)gun2.tray == null)
											{
												goto IL_098f;
											}
											Vector3 position3 = gun2.tray.position;
											// not recovered: Method not found @1963D4C
											Vector3 vector3 = _1._0024qEJIHU;
											// not recovered: Unmanaged memory load: [A1DBD8]
											if (vector3 > (object)0)
											{
												return;
											}
											bool flag13 = _1._0024wzNBVu._0024hdEHNP();
											bool flag14 = !flag13;
											gunHands = (GunHands)flag13;
											if (!flag14)
											{
												int _2 = _1._0024hlTGix;
												// not recovered: Unmanaged memory load: [A1DBBC]
												_0024HuNPDX(_2, 0.5f, 0f);
												gunHands = (GunHands)_1._0024hlTGix;
											}
										}
									}
								}
							}
							goto IL_0590;
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
						if (!(UnityEngine.Object)0)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+1B4]
							if ((nint)0 == 0)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
							if (!((Gun)0)._0024TSMwcu)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+1C0]
							if (!(UnityEngine.Object)0)
							{
								return;
							}
							bool flag15 = _1._0024wSjgHQ;
							bool flag16 = !flag15;
							object obj26 = !flag16;
							if (obj26 != null)
							{
								return;
							}
							bool flag17 = _1._0024zsIrrk;
							bool flag18 = !flag17;
							object obj27 = !flag18;
							if (obj27 != null)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+1C0]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+1C0]
								Vector3 position4 = ((Transform)0).position;
								// not recovered: Method not found @1963D4C
								if (_1._0024qEJIHU > (object)coverRadius)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
								Transform transform = ((Component)0).transform;
								if ((object)transform != null)
								{
									// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
									nint num8 = 0;
									// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+2AC]
									object obj28 = num8 - 0;
									// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
									nint num9 = 0;
									// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+2A8]
									object obj29 = num9 - 0;
									Vector3 vector4 = _1._0024XMoqKF;
									// not recovered: Unmanaged memory load: [v209 @ X21_v4 (UnityEngine.Object)+2A4]
									object obj30 = vector4 - 0;
									Vector3 up = transform.up;
									object obj31 = obj30 * _1._0024qEJIHU;
									float num10 = (float)obj29 * coverRadius;
									float num11 = (float)obj31 + num10;
									// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
									object obj32 = obj28 * 0;
									float num12 = (float)obj32 + num11;
									// not recovered: Unmanaged memory load: [A1DC40]
									if (num12 < 0f)
									{
										// not recovered: Unmanaged memory load: [v202 @ X8_v7+38]
										nint num13 = 0;
										// not recovered: Unmanaged memory load: [A1DF18]
										((Gun)num13)._0024xDYHdb(0f);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_098f;
		IL_098f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_099d;
		IL_099d:
		throw new IndexOutOfRangeException();
		IL_09de:
		float num14 = num6 / gun.coverAngle;
		float num15 = _1._0024dgxwhT + num14;
		_1._0024GzQnpO._0024xDYHdb(num15);
		if ((bool)_0024PKkjdg)
		{
			if ((object)gun.coverGrip != null)
			{
				Vector3 position5 = gun.coverGrip.position;
				bool _3 = _1._0024hlTGix == 0;
				_0024ZiSyfS(_3, _1._0024vrBHiy, (Vector3)num15);
				return;
			}
			goto IL_098f;
		}
		return;
		IL_0590:
		gunHands._0024oIPYkI(_1);
	}

	[Token(Token = "0x6000E2C")]
	[Address(RVA = "0x19BDA2C", Offset = "0x19B9A2C", Length = "0x288")]
	private void _0024wISNjj(_0024ZSYPRu _1)
	{
		object obj = _1 + 72;
		UnityEngine.Object obj2 = (UnityEngine.Object)obj;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		if (((Gun)obj)._0024BJlIFZ)
		{
			Transform transform = ((Component)obj).transform;
			Vector3 position = transform.position;
			Transform transform2 = ((Component)obj).transform;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
			float num2 = default;
			float num = 0f - num2;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
			double num4 = default;
			double num3 = 0.0 - num4;
			float num6 = default;
			float num5 = (float)_1._0024qEJIHU - num6;
			Vector3 forward = transform2.forward;
			float num7 = num5 * num6;
			double num8 = num3 * num4;
			double num9 = (double)num7 + num8;
			float num10 = num * num2;
			// not recovered: Unmanaged memory load: [v55 @ X20_v3 (UnityEngine.Object)+70]
			object obj3 = 0;
			double num11 = (double)num10 + num9;
			// not recovered: Unmanaged memory load: [v55 @ X20_v3 (UnityEngine.Object)+70]
			nint num12 = 0;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (num12 < 0)
			{
				// not recovered: Unmanaged memory load: [A1DBB4]
				obj3 = 0;
			}
			double num13 = (double)_1._0024FBQaWr - num11;
			double num14 = num13 / (double)obj3;
			double num15 = (double)_1._0024IBRtwS + num14;
			// not recovered: Unmanaged memory load: [A1D87C]
			float num16 = 0f;
			// not recovered: Unmanaged memory load: [A1D87C]
			if (!(num15 < 0.0))
			{
				// not recovered: Unmanaged memory load: [A1DBC8]
				bool flag = !(num15 > 0.0);
				num16 = (float)num15;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [A1DBC8]
					num16 = 0f;
				}
			}
			float num17 = num16 - (float)num15;
			float num18 = (float)obj3 * num17;
			float num19 = (_1._0024FBQaWr += num18);
			((Gun)obj)._0024zPhPyB(num16);
			// not recovered: Unmanaged memory load: [v55 @ X20_v3 (UnityEngine.Object)+148]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			Vector3 vector = ((Gun)obj)._0024uFuNyi;
			float num20 = (float)_1._0024qEJIHU - num16;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
			float num21 = 0f - num19;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
			num2 = 0f - num18;
			float num22 = num20 * num20;
			float num23 = num21 * num21;
			float num24 = num22 + num23;
			float num25 = num2 * num2;
			num6 = num25 + num24;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (!((double)num6 > 0.5))
			{
				return;
			}
			((Gun)obj)._0024SNxNgT();
			_1._0024iBGtKe = null;
			// not recovered: Method not found @1833880
			object obj4 = _1 + 64;
			if (!((UnityEngine.Object)obj4 == (UnityEngine.Object)obj))
			{
				return;
			}
			_ = 4294967295L;
			obj = obj4;
		}
		else
		{
			((Gun)obj)._0024SNxNgT();
		}
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E2D")]
	[Address(RVA = "0x19BE408", Offset = "0x19BA408", Length = "0xDAC")]
	private void _0024GmypeF(_0024ZSYPRu _1)
	{
		float num;
		Quaternion quaternion2;
		float num2;
		float num3 = default;
		float num4;
		object obj7;
		object obj8 = default;
		float num5;
		float num6;
		Quaternion quaternion4;
		Vector3 vector2;
		float num12;
		object obj12;
		Quaternion a = default;
		Quaternion b = default;
		if (_1 != null)
		{
			UnityEngine.Object obj = _1._0024zsIrrk;
			if ((bool)_1._0024zsIrrk)
			{
				_1._0024bEUNGr = 0f;
				_0024ZSYPRu[] array = hands;
				if (hands != null)
				{
					object obj2 = 1 - _1._0024hlTGix;
					bool flag = (nint)obj2 < array.Length;
					object obj3 = !flag;
					if (obj3 != null)
					{
						goto IL_18e2;
					}
					object obj4 = (object)hands + obj2;
					// not recovered: Unmanaged memory load: [v1019 @ X8_v15+20]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v1019 @ X8_v15+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
						UnityEngine.Object obj6 = (UnityEngine.Object)0;
						num = Time.deltaTime;
						if ((bool)_0024PKkjdg)
						{
							if ((object)_0024PKkjdg == null)
							{
								goto IL_18d4;
							}
							bool _2 = _1._0024hlTGix == 0;
							Quaternion quaternion = _0024PKkjdg._0024SdFBuA(_2);
							Quaternion quaternion3 = default;
							quaternion2 = quaternion3;
							num2 = num3;
							num4 = num;
							obj7 = obj8;
						}
						else
						{
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
							obj7 = 0;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
							num = 0f;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
							quaternion2 = (Quaternion)0;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
							num2 = 0f;
							num4 = (float)_1._0024vrBHiy;
						}
						if ((bool)_0024PKkjdg)
						{
							if ((object)_0024PKkjdg == null)
							{
								goto IL_18d4;
							}
							bool _3 = _1._0024hlTGix == 0;
							Vector3 vector = _0024PKkjdg._0024AursQd(_3);
							num5 = num3;
							num6 = num;
							quaternion4 = _1._0024vrBHiy;
							vector2 = (Vector3)_1._0024vrBHiy;
						}
						else
						{
							vector2 = _1._0024qEJIHU;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
							num = 0f;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
							num5 = 0f;
							num6 = (float)_1._0024qEJIHU;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
							quaternion4 = (Quaternion)0;
						}
						Quaternion quaternion5 = _0024wkYHsF(_1._0024zsIrrk);
						if ((object)_1._0024zsIrrk != null)
						{
							Transform transform = _1._0024zsIrrk.transform;
							if ((object)transform != null)
							{
								Vector3 lossyScale = transform.lossyScale;
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj9 = 0;
								float num7 = num;
								// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+5C]
								float num8 = num7 * 0f;
								object obj10 = obj9;
								// not recovered: Unmanaged memory load: [v1139 @ X8_v23+98]
								object obj11 = 0;
								float num9 = num8;
								// not recovered: Unmanaged memory load: [A1DAA0]
								float num10 = num9 + 0f;
								float num11 = 0f - num10;
								num12 = ((_1._0024hlTGix != 0) ? num11 : num10);
								// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
								if ((bool)(UnityEngine.Object)0)
								{
									// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
									if ((nint)0 == 0)
									{
										goto IL_18d4;
									}
									// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+77]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+34]
										if ((nint)0 == 0)
										{
											// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
											bool flag2 = (UnityEngine.Object)0;
											obj12 = flag2;
											goto IL_1b6e;
										}
									}
								}
								obj12 = 0;
								goto IL_1b6e;
							}
						}
					}
				}
			}
			else
			{
				bool flag3 = _1._0024bEUNGr < 0f;
				object obj13 = !flag3;
				bool flag4 = _1._0024bEUNGr == 0f;
				object obj14 = ~obj13;
				object obj15 = obj14 | flag4;
				if (obj15 != null)
				{
					return;
				}
				float deltaTime = Time.deltaTime;
				float num13 = deltaTime;
				// not recovered: Unmanaged memory load: [A1D9F4]
				float num14 = num13 / 0f;
				float num15 = 0f - _1._0024bEUNGr;
				bool flag5 = num15 < 0f;
				object obj16 = num15 ^ num15;
				object obj17 = num15 & obj16;
				bool flag6 = (nint)obj17 < 0;
				float num16 = 0f - num14;
				bool flag7 = flag5 == flag6;
				object obj18 = !flag7;
				object obj19 = ~obj18;
				float num17 = ((obj19 != null) ? num14 : num16);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num18 = _1._0024bEUNGr + num17;
				bool flag8 = num16 < num14;
				object obj20 = !flag8;
				float num19 = num16 - num14;
				bool flag9 = num19 == 0f;
				object obj21 = !flag9;
				object obj22 = obj20 & obj21;
				object obj23 = ~obj22;
				float num20 = (_1._0024bEUNGr = ((obj23 != null) ? 0f : num18));
				if (!_0024PKkjdg || !_1._0024ZMneaX)
				{
					return;
				}
				float num21 = num20 + num20;
				float num22 = num20 * num20;
				double num23 = 3.0 - (double)num21;
				float num24 = num22 * (float)num23;
				Quaternion quaternion6 = Quaternion.Internal_Slerp(in a, in b, num24);
				if ((object)_0024PKkjdg != null)
				{
					bool _4 = _1._0024hlTGix == 0;
					Vector3 vector3 = _0024PKkjdg._0024AursQd(_4);
					float num25 = num24 * (float)_1._0024yXPsUc;
					Vector3 _5 = (Vector3)(num24 + num25);
					_0024WHKvic(_4, (Quaternion)num24, _5);
					return;
				}
			}
		}
		goto IL_18d4;
		IL_0cd7:
		// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
		bool flag10 = (UnityEngine.Object)0;
		bool flag11 = !flag10;
		float num26;
		Quaternion quaternion7 = (Quaternion)num26;
		if (!flag11)
		{
			// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
			if ((nint)0 == 0)
			{
				goto IL_18d4;
			}
			// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+434]
			bool flag12 = (nint)0 == 0;
			quaternion7 = (Quaternion)num26;
			if (!flag12)
			{
				// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
				((Gun)0)._0024ZLzpCp();
				quaternion7 = (Quaternion)num26;
			}
		}
		goto IL_0d81;
		IL_18e2:
		throw new IndexOutOfRangeException();
		IL_1ba0:
		float num27 = (float)obj7 * num;
		object obj24 = num4 * obj8;
		object obj25 = obj7 * vector2;
		object obj26 = quaternion2 * obj8;
		float num28 = (float)obj7 * num3;
		float num29 = num2 * (float)obj8;
		object obj27 = obj7 * obj8;
		float num30 = num4 * num;
		float num31 = (float)quaternion2 * num3;
		float num32 = num27 + (float)obj24;
		float num33 = num2 * num;
		object obj28 = obj25 + obj26;
		object obj29 = num4 * vector2;
		float num34 = num28 + num29;
		object obj30 = quaternion2 * vector2;
		float num35 = (float)obj27 - num30;
		float num36 = num2 * (float)vector2;
		float num37 = (float)quaternion2 * num;
		float num38 = num31 + num32;
		float num39 = num4 * num3;
		float num40 = num2 * num3;
		float num41 = num33 + (float)obj28;
		float num42 = (float)obj29 + num34;
		float num43 = num35 - (float)obj30;
		num26 = num38 - num36;
		// not recovered: Unmanaged memory load: [v602 @ X8_v24+3C]
		Vector3 vector4 = (Vector3)(0 * num12);
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		float num44 = num41 - num39;
		float num45 = num42 - num37;
		float num47;
		float num46 = num47;
		// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+50]
		float num48 = num46 * 0f;
		float num49 = num43 - num40;
		Vector3 vector5 = (Quaternion)num4 * vector4;
		float num50 = num6 + num4;
		float num51 = num5 + num2;
		object obj31 = quaternion4 + quaternion2;
		Vector3 vector6 = (Quaternion)num26 * (Vector3)num48;
		float num52 = num50 - num26;
		float num53 = (float)obj31 - num44;
		float num54 = num51 - num45;
		if (obj12 == null)
		{
			goto IL_0cd7;
		}
		// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+434]
			bool flag13 = (nint)0 == 0;
			object obj32 = !flag13;
			if (obj32 == null)
			{
				// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
				if (!((Gun)0)._0024hcPpOT(_1._0024zsIrrk))
				{
					goto IL_0cd7;
				}
			}
			// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
			nint num55 = 0;
			GunMag _6 = _1._0024zsIrrk;
			// not recovered: Unmanaged memory load: [A1DF14]
			bool flag14 = _0024VQCsvU(_1, (Gun)num55, _6, (Vector3)num52, (Quaternion)num26, 0f);
			bool flag15 = !flag14;
			object obj33 = !flag15;
			if (obj33 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+434]
			bool flag16 = (nint)0 == 0;
			quaternion7 = (Quaternion)num52;
			if (flag16)
			{
				goto IL_0d81;
			}
			_0024RCEbBV(_1._0024zsIrrk, _2: false);
			// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
			if ((nint)0 != 0)
			{
				bool _7 = _1._0024hlTGix == 0;
				// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
				Quaternion rotation = ((Transform)0).rotation;
				Quaternion quaternion8 = Quaternion.Internal_Inverse(in a);
				Quaternion quaternion9 = Quaternion.Internal_Inverse(in a);
				object obj34 = _1 + 420;
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				object obj35 = default;
				float num56 = num54 * (float)obj35;
				object obj36 = default;
				float num57 = num53 * (float)obj36;
				float num58 = num54 * num54;
				// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				float num59 = num54 * num39;
				object obj37 = default;
				float num60 = num53 * (float)obj37;
				float num61 = num54 * (float)obj37;
				float num62 = num61 + num60;
				float num63 = num53 * (float)obj37;
				float num64 = num63 + num57;
				float num65 = num62 + num56;
				object obj38 = default;
				float num66 = num53 * (float)obj38;
				float num67 = num58 + num64;
				float num68 = num67 - num59;
				float num69 = num65 - num66;
				// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
				object obj40 = default;
				object obj39 = num26 * obj40;
				object obj41 = default;
				float num70 = num54 * (float)obj41;
				object obj42 = num26 * obj41;
				float num71 = (float)obj7 * num69;
				float num72 = num53 * num69;
				float num73 = num53 * num68;
				float num74 = (float)obj7 * num68;
				float num75 = num66 * (float)obj7;
				float num76 = num69 * num26;
				float num77 = num68 * num54;
				float num78 = num70 + (float)obj39;
				// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
				float num79 = (float)obj42 - num71;
				float num80 = num54 * (float)obj40;
				float num81 = num76 + num75;
				float num82 = num72 + num78;
				float num83 = num70 * num26;
				float num84 = num79 - num73;
				float num85 = num77 + num81;
				Quaternion quaternion10 = (Quaternion)(num82 - num74);
				float num86 = num84 - num80;
				float num87 = num85 - num83;
				obj34 = num87;
				// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
				Vector3 position = ((Transform)0).position;
				// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
				Quaternion rotation2 = ((Transform)0).rotation;
				Vector3 vector7 = quaternion10 * (Vector3)num48;
				float num88 = num80 + num80;
				object obj43 = quaternion10 + quaternion10;
				float num89 = num86 + num86;
				Vector3 vector8 = (Quaternion)num69 * vector4;
				object obj44 = obj43 - num69;
				float num90 = num89 - num68;
				object obj45 = default;
				float num91 = num88 - (float)obj45;
				float num92 = (float)obj44 - num6;
				float num93 = num90 - (float)quaternion4;
				float num94 = num91 - num5;
				Vector3 _8 = (Vector3)(num6 + num92);
				_1._0024yXPsUc = (Vector3)num92;
				_0024WHKvic(_7, _1._0024ahlndd, _8);
				if ((bool)_0024PKkjdg)
				{
					if ((object)_0024PKkjdg == null)
					{
						goto IL_18d4;
					}
					bool flag17 = _1._0024hlTGix == 0;
					GorillaBodyRig gorillaBodyRig = _0024PKkjdg;
					bool _9 = flag17;
					// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+E8]
					nint num95 = 0;
					// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+60]
					gorillaBodyRig._0024yAOwPW(_9, (Transform)num95, (GunShape)0, 0f, 1f);
				}
				_1._0024MXvSPm = true;
				return;
			}
		}
		goto IL_18d4;
		IL_1b6e:
		Vector3 vector9 = vector2;
		// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+54]
		object obj46 = vector9 * 0;
		if (obj12 != null)
		{
			// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
			if ((nint)0 == 0)
			{
				goto IL_18d4;
			}
			// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+434]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+30]
				if ((nint)0 == 0)
				{
					// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
					float num96 = ((Gun)0)._0024cyqnfa();
					double num97 = 1.0;
					// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+21C]
					double num98 = num97 - 0.0;
					float num99 = num96 * (float)num98;
					float num100 = num99;
					// not recovered: Unmanaged memory load: [A1DFE8]
					float num101 = num100 + 0f;
					object obj47 = 0f - num101;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj46) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47))
					{
					}
					num47 = num;
					goto IL_1ba0;
				}
			}
		}
		num47 = num;
		goto IL_1ba0;
		IL_0d81:
		if (~(_1._0024AhOwlI ? 1u : 0u) != 0)
		{
			goto IL_0e46;
		}
		_1._0024AhOwlI = false;
		Transform transform2 = _1._0024zsIrrk.transform;
		if ((object)transform2 != null)
		{
			Vector3 position2 = transform2.position;
			Transform transform3 = _1._0024zsIrrk.transform;
			if ((object)transform3 != null)
			{
				Quaternion rotation3 = transform3.rotation;
				_0024bsefBp(_1, (Vector3)quaternion7, quaternion7, (Vector3)num52, (Quaternion)num54);
				goto IL_0e46;
			}
		}
		goto IL_18d4;
		IL_0e46:
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [A1DF14]
		float num102 = 0f;
		// not recovered: Unmanaged memory load: [A1DCD0]
		float num103 = num102 / 0f;
		object obj49 = obj48;
		float num104 = 0f - _1._0024eRlIJj;
		bool flag18 = num104 < 0f;
		object obj50 = num104 ^ num104;
		object obj51 = num104 & obj50;
		bool flag19 = (nint)obj51 < 0;
		float num105 = 0f - num103;
		bool flag20 = flag18 == flag19;
		object obj52 = !flag20;
		object obj53 = ~obj52;
		float num106 = ((obj53 != null) ? num103 : num105);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num107 = _1._0024eRlIJj + num106;
		bool flag21 = num105 < num103;
		object obj54 = !flag21;
		float num108 = num105 - num103;
		bool flag22 = num108 == 0f;
		object obj55 = !flag22;
		object obj56 = obj54 & obj55;
		object obj57 = ~obj56;
		float num109 = ((obj57 != null) ? 0f : num107);
		float num110 = num109 + num109;
		float num111 = num109 * num109;
		_1._0024eRlIJj = num109;
		// not recovered: Unmanaged memory load: [v1318 @ X8_v33+98]
		object obj58 = 0;
		double num112 = 3.0 - (double)num110;
		float num113 = num111 * (float)num112;
		Quaternion quaternion11 = Quaternion.Internal_Slerp(in a, in b, num113);
		Vector3 vector10 = (Quaternion)num26 * _1._0024UJkoAc;
		Transform transform4 = _1._0024zsIrrk.transform;
		if ((object)transform4 != null)
		{
			float num114 = num49 * num113;
			float num115 = num26 * num111;
			float num116 = num49 * (float)_1._0024EeLiDX;
			float num117 = num44 * num111;
			float num118 = num49 * (float)obj58;
			float num119 = num45 * num111;
			float num120 = num49 * num111;
			float num121 = num26 * num113;
			float num122 = num114 + num115;
			float num123 = num44 * (float)obj58;
			float num124 = num44 * num113;
			float num125 = num116 + num117;
			float num126 = num45 * num113;
			float num127 = num45 * (float)_1._0024EeLiDX;
			float num128 = num118 + num119;
			float num129 = num26 * (float)_1._0024EeLiDX;
			float num130 = num26 * (float)obj58;
			float num131 = num120 - num121;
			float num132 = num44 * (float)_1._0024EeLiDX;
			float num133 = num45 * (float)obj58;
			float num134 = num123 + num122;
			float num135 = num126 + num125;
			float num136 = num129 + num128;
			float num137 = num131 - num132;
			float num138 = num113 * num26;
			float num139 = num134 - num127;
			float num140 = num113 * num44;
			float num141 = num113 * num45;
			float num142 = num135 - num130;
			float num143 = num136 - num124;
			float num144 = num137 - num133;
			Vector3 vector11 = (Vector3)(num52 + num138);
			float num145 = num53 + num140;
			float num146 = num54 + num141;
			transform4.SetPositionAndRotation(vector11, (Quaternion)num139);
			_0024RCEbBV(_1._0024zsIrrk, _2: true);
			bool flag23 = !(num113 > 0f);
			float num147 = num146;
			float num148 = num145;
			Quaternion quaternion12 = (Quaternion)vector11;
			if (!flag23)
			{
				bool flag24 = (byte)(~(_1._0024MXvSPm ? 1u : 0u)) != 0;
				num147 = num146;
				num148 = num145;
				quaternion12 = (Quaternion)vector11;
				if (!flag24)
				{
					bool _10 = _1._0024hlTGix == 0;
					Quaternion quaternion13 = Quaternion.Internal_Inverse(in a);
					float num149 = num144 * (float)obj8;
					float num150 = num139 * num139;
					float num151 = num144 * num145;
					float num152 = num142 * num139;
					float num153 = num144 * num146;
					float num154 = num143 * num139;
					float num155 = num144 * num139;
					float num156 = num139 * (float)obj8;
					float num157 = num149 + num150;
					float num158 = num142 * num146;
					float num159 = num151 + num152;
					float num160 = num143 * (float)obj8;
					float num161 = num142 * (float)obj8;
					float num162 = num153 + num154;
					float num163 = num139 * num145;
					float num164 = num155 - num156;
					float num165 = num142 * num145;
					float num166 = num143 * num145;
					float num167 = num158 + num157;
					float num168 = num160 + num159;
					float num169 = num139 * num146;
					float num170 = num143 * num146;
					float num171 = num163 + num162;
					float num172 = num164 - num165;
					float num173 = num167 - num166;
					float num174 = num168 - num169;
					float num175 = num171 - num161;
					float num176 = num172 - num170;
					Quaternion quaternion14 = Quaternion.Internal_Inverse(in a);
					float num177 = num176 * (float)obj7;
					float num178 = num173 * num172;
					float num179 = num176 * num166;
					float num180 = num174 * num172;
					float num181 = num176 * num170;
					float num182 = num175 * num172;
					float num183 = num177 + num178;
					float num184 = num174 * num170;
					float num185 = num179 + num180;
					float num186 = num175 * (float)obj7;
					float num187 = num174 * (float)obj7;
					float num188 = num181 + num182;
					float num189 = num173 * num166;
					float num190 = num175 * num166;
					float num191 = num184 + num183;
					float num192 = num186 + num185;
					float num193 = num173 * num170;
					float num194 = num189 + num188;
					float num195 = num191 - num190;
					float num196 = num194 - num187;
					num148 = num192 - num193;
					Vector3 vector12 = (Quaternion)num139 * (Vector3)num48;
					object obj59 = vector11 + num139;
					Vector3 vector13 = (Quaternion)num173 * vector4;
					Vector3 _11 = (Vector3)(obj59 - num173);
					_0024WHKvic(_10, (Quaternion)num195, _11);
					num147 = num196;
					quaternion12 = (Quaternion)num195;
				}
			}
			bool flag25 = _0024PKkjdg;
			bool flag26 = !flag25;
			double num197 = num148;
			float num198 = (float)quaternion12;
			if (!flag26)
			{
				Transform _12 = _1._0024zsIrrk.transform;
				if ((object)_0024PKkjdg == null)
				{
					goto IL_18d4;
				}
				bool flag27 = _1._0024hlTGix == 0;
				GorillaBodyRig gorillaBodyRig2 = _0024PKkjdg;
				bool _13 = flag27;
				// not recovered: Unmanaged memory load: [v69 @ X21_v4 (UnityEngine.Object)+60]
				gorillaBodyRig2._0024yAOwPW(_13, _12, (GunShape)0, 0f, 1f);
				num197 = 1.0;
				num198 = 0f;
			}
			// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
			bool flag28 = (UnityEngine.Object)0;
			bool flag29 = obj12 == null;
			object obj60 = !flag29;
			if (obj60 != null || !flag28)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+100]
				if (!(UnityEngine.Object)0)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
				if (!((Gun)0)._0024hcPpOT(_1._0024zsIrrk))
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+100]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v430 @ X22_v5 (UnityEngine.Object)+100]
					Vector3 position3 = ((Transform)0).position;
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj61 = 0;
					float num199 = num146 - num147;
					float num200 = (float)vector11 - num198;
					float num201 = num145 - (float)num197;
					float num202 = num200 * num200;
					float num203 = num201 * num201;
					float num204 = num202 + num203;
					float num205 = num199 * num199;
					float num206 = num205 + num204;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					if (num206 < insertRadius)
					{
						// not recovered: Unmanaged memory load: [v599 @ X8_v16+38]
						((GunHands)obj61)._0024yZxehT(_1, (Gun)0);
					}
					return;
				}
			}
		}
		goto IL_18d4;
		IL_18d4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_18e2;
	}

	[Token(Token = "0x6000E2E")]
	[Address(RVA = "0x19C8624", Offset = "0x19C4624", Length = "0x80")]
	private static Quaternion _0024wkYHsF(GunMag _1)
	{
		if ((object)_1 != null)
		{
			Vector3 forward = default;
			Vector3 upwards = default;
			if (_1.kind != AmmoKind.Magazine)
			{
				return Quaternion.Internal_LookRotation(in forward, in upwards);
			}
			return (Quaternion)_1;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
	}

	[Token(Token = "0x6000E2F")]
	[Address(RVA = "0x19C8D30", Offset = "0x19C4D30", Length = "0x168")]
	private static void _0024bsefBp(_0024ZSYPRu _1, Vector3 _2, Quaternion _3, Vector3 _4, Quaternion _5)
	{
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		Vector3 vector = _2 - _4;
		Vector3 vector2 = (Quaternion)_2 * vector;
		_1._0024UJkoAc = _2;
		Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
		object obj = _1._0024UJkoAc * _1._0024UJkoAc;
		object obj3 = default;
		object obj2 = obj3 * _2;
		// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+1B8]
		nint num = 0;
		// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+1B8]
		object obj4 = num * 0;
		object obj6 = default;
		object obj5 = obj6 * _3;
		object obj7 = _3 * _3;
		object obj9 = default;
		object obj8 = obj3 * obj9;
		object obj11 = default;
		object obj10 = obj11 * _3;
		object obj13 = default;
		object obj12 = obj3 * obj13;
		object obj14 = obj3 * _3;
		object obj15 = _3 * _2;
		object obj16 = obj + obj4;
		object obj17 = obj7 + obj2;
		object obj18 = obj11 * obj9;
		object obj19 = obj5 + obj8;
		object obj20 = _3 * obj13;
		object obj21 = obj10 + obj12;
		object obj22 = obj6 * _2;
		object obj23 = obj14 - obj15;
		object obj24 = obj6 * obj9;
		object obj25 = obj11 * _2;
		object obj27 = default;
		object obj26 = obj16 + obj27;
		object obj28 = _3 * obj9;
		object obj29 = obj18 + obj17;
		object obj30 = obj6 * obj13;
		object obj31 = obj11 * obj13;
		object obj32 = obj20 + obj19;
		object obj33 = obj22 + obj21;
		object obj34 = obj23 - obj24;
		Quaternion quaternion3 = (Quaternion)(obj29 - obj30);
		object obj35 = obj32 - obj25;
		object obj36 = obj33 - obj28;
		object obj37 = obj34 - obj31;
		double num2 = ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.25)) ? 0.0 : 1.0);
		_1._0024EeLiDX = quaternion3;
		_1._0024eRlIJj = (float)num2;
	}

	[Token(Token = "0x6000E30")]
	[Address(RVA = "0x19C8E98", Offset = "0x19C4E98", Length = "0x104")]
	private void _0024yZxehT(_0024ZSYPRu _1, Gun _2)
	{
		object obj = _1 + 104;
		if (!_2._0024CyNfqD)
		{
			double num = 0.0;
		}
		else
		{
			double num = 1.0;
		}
		_2._0024eikdzo((GunMag)obj);
		GameObject obj2 = ((Component)obj).gameObject;
		UnityEngine.Object.Destroy(obj2);
		_1._0024zsIrrk = null;
		// not recovered: Method not found @1833880
		int _3 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1D90C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_3, num2, 0f);
	}

	[Token(Token = "0x6000E31")]
	[Address(RVA = "0x19C86A4", Offset = "0x19C46A4", Length = "0x68C")]
	private bool _0024VQCsvU(_0024ZSYPRu _1, Gun _2, GunMag _3, Vector3 _4, Quaternion _5, float _6)
	{
		float num;
		bool result;
		int _8;
		float _9;
		float _10;
		double num54;
		Quaternion quaternion3;
		object obj5;
		if ((object)_2 != null)
		{
			Vector3 vector = _2._0024ticUHQ();
			num = _2._0024cyqnfa();
			float num2 = num;
			// not recovered: Unmanaged memory load: [A1DE4C]
			if (num2 < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DE4C]
				num = 0f;
			}
			Vector3 vector2 = _2._0024GuEOsZ();
			float num3 = (float)_4 - num;
			object obj = default;
			float num4 = (float)obj;
			// not recovered: Unmanaged memory load: [A1DE4C]
			float num5 = num4 - 0f;
			Quaternion quaternion = default;
			object obj2 = quaternion - quaternion;
			float num6 = (float)_4 * num3;
			float num7 = (float)obj * num5;
			object obj3 = quaternion * obj2;
			float num8 = num6 + num7;
			float num9 = (float)obj3 + num8;
			float num10 = (float)_4 * num9;
			float num11 = (float)obj * num9;
			float num12 = (float)quaternion * num9;
			float num13 = num3 - num10;
			float num14 = num5 - num11;
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj4 = 0;
			float num15 = (float)obj2 - num12;
			float num16 = num13 * num13;
			float num17 = num14 * num14;
			float num18 = 0f - num9;
			obj5 = _2 + 604;
			float num19 = num16 + num17;
			float num20 = num15 * num15;
			float num21 = num20 + num19;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (~(_2._0024CyNfqD ? 1u : 0u) != 0)
			{
				if (num21 > magWellWidth)
				{
					goto IL_0819;
				}
				// not recovered: Unmanaged memory load: [A1DE44]
				bool flag = num9 > 0f;
				result = false;
				if (!flag)
				{
					float num22 = num + magWellReach;
					bool flag2 = num22 < num18;
					result = false;
					if (!flag2)
					{
						Quaternion quaternion2 = _2._0024iXWdmz();
						float num23 = (float)_5 * num22;
						object obj6 = default;
						float num24 = (float)obj6 * magWellWidth;
						float num25 = num23 + num24;
						object obj8 = default;
						object obj7 = obj8 * obj3;
						float num26 = (float)obj7 + num25;
						object obj10 = default;
						object obj9 = obj10 * _4;
						float num27 = (float)obj9 + num26;
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
						// not recovered: Unmanaged memory load: [A1DE58]
						bool flag3 = num27 > 0f;
						float num28 = 0f;
						if (!flag3)
						{
							// not recovered: Method not found @3AE3DB0
							float num29 = num27 + num27;
							float num30 = num29;
							// not recovered: Unmanaged memory load: [A1DB54]
							num28 = num30 * 0f;
						}
						if (num28 > magWellAngle)
						{
							goto IL_0819;
						}
						float num31 = num;
						// not recovered: Unmanaged memory load: [A1DF48]
						float num32 = num31 * 0f;
						if (!(num32 > num18))
						{
							float num33 = num + magWellReach;
							bool flag4 = !(num33 < num18);
							num32 = num18;
							if (!flag4)
							{
								num32 = num33;
							}
						}
						if (_1 == null)
						{
							goto IL_08fd;
						}
						_1._0024bNSnyG = num32;
						_1._0024MFaQcv = 1f;
						_1._0024WTJpHD = 1f;
						_1._0024AhOwlI = false;
						_2._0024NvoSIT(_3, 1f);
						_2._0024MaepVi();
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						object obj11 = _4 * obj;
						// not recovered: Unmanaged memory load: [A1D9F8]
						object obj12 = quaternion * 0;
						object obj13 = obj11 + obj5;
						// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+264]
						object obj14 = obj12 + 0;
						obj5 = obj13;
						int _7 = _1._0024hlTGix;
						// not recovered: Unmanaged memory load: [A1DF3C]
						nint num34 = 0;
						// not recovered: Unmanaged memory load: [A1DE44]
						_0024HuNPDX(_7, num34, 0f);
						_8 = _2._0024YigsTH;
						// not recovered: Unmanaged memory load: [A1DB10]
						_9 = 0f;
						// not recovered: Unmanaged memory load: [A1DE44]
						_10 = 0f;
						goto IL_0a65;
					}
				}
				goto IL_0a25;
			}
			float num35 = magWellWidth;
			// not recovered: Unmanaged memory load: [A1DAC8]
			float num36 = num35 * 0f;
			if (!(num21 > num36))
			{
				if (_1 == null)
				{
					goto IL_08fd;
				}
				num21 = _1._0024bNSnyG;
				float num37 = _1._0024bNSnyG;
				// not recovered: Unmanaged memory load: [A1DFE8]
				float num38 = num37 + 0f;
				if (!(num38 < num18))
				{
					float num39 = num18 / _1._0024bNSnyG;
					bool flag5 = num39 < 0f;
					double num40 = 0.0;
					double num41 = num38;
					if (!flag5)
					{
						bool flag6 = !((double)num39 > 1.0);
						num40 = num39;
						num41 = 1.0;
						if (!flag6)
						{
							num40 = 1.0;
							num41 = 1.0;
						}
					}
					float num42 = magGlide * _6;
					object obj15 = 0f - num42;
					// not recovered: Method not found @3AE3DA0
					double num43 = 1.0 - (double)obj15;
					bool flag7 = num43 < 0.0;
					double num44 = 0.0;
					if (!flag7)
					{
						bool flag8 = !(num43 > 1.0);
						num44 = num43;
						if (!flag8)
						{
							num44 = 1.0;
						}
					}
					double num45 = num40 - (double)_1._0024MFaQcv;
					float num46 = _6 * 8f;
					float num47 = _6 * 8f;
					float num48 = 0f - num47;
					double num49 = num45 * num44;
					double num50 = (double)_1._0024MFaQcv + num49;
					double num51 = num50 - (double)_1._0024MFaQcv;
					bool flag9 = num51 < 0.0;
					object obj16 = num51 ^ num51;
					object obj17 = num51 & obj16;
					bool flag10 = (nint)obj17 < 0;
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					bool flag11 = flag9 == flag10;
					object obj18 = !flag11;
					object obj19 = ~obj18;
					if (obj19 != null)
					{
						num48 = num46;
					}
					bool flag12 = num51 < (double)num46;
					object obj20 = !flag12;
					double num52 = num51 - (double)num46;
					bool flag13 = num52 == 0.0;
					float num53 = _1._0024MFaQcv + num48;
					object obj21 = !flag13;
					object obj22 = obj20 & obj21;
					object obj23 = ~obj22;
					num54 = ((obj23 != null) ? num50 : ((double)num53));
					float num55 = magClick;
					if (num54 < (double)magClick)
					{
						double num56 = num40;
						// not recovered: Unmanaged memory load: [A1DDC8]
						if (!(num56 < 0.0))
						{
							object obj24 = _1._0024XMoqKF - _2._0024dajmbN;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
							nint num57 = 0;
							// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+2A8]
							object obj25 = num57 - 0;
							// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
							nint num58 = 0;
							// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+2AC]
							object obj26 = num58 - 0;
							object obj27 = _4 * obj24;
							object obj28 = obj * obj25;
							object obj29 = quaternion * obj26;
							object obj30 = obj27 + obj28;
							object obj31 = obj29 + obj30;
							// not recovered: Unmanaged memory load: [A1DB10]
							if ((nint)obj31 <= 0)
							{
								if (_1._0024MFaQcv < magClick)
								{
									num55 = _1._0024MFaQcv;
								}
								double num59 = num54 - (double)num55;
								bool flag14 = num59 < 0.0;
								bool flag15 = num59 == 0.0;
								object obj32 = num54 ^ (double)num55;
								object obj33 = num54 ^ num59;
								object obj34 = obj32 & obj33;
								bool flag16 = (nint)obj34 < 0;
								bool flag17 = flag14 == flag16;
								object obj35 = !flag15;
								object obj36 = flag17 & obj35;
								object obj37 = ~obj36;
								if (obj37 != null)
								{
									num54 = num55;
								}
								quaternion3 = quaternion;
								goto IL_0d51;
							}
						}
						object obj38 = _4 * 0;
						double num60 = (double)quaternion * 0.75;
						// not recovered: Unmanaged memory load: [v228 @ X23_v4+18]
						nint num61 = 0;
						// not recovered: Unmanaged memory load: [A1CEB0]
						object obj39 = num61 + 0;
						object obj40 = obj38 + obj5;
						double num62 = num60;
						// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+264]
						double num63 = num62 + 0.0;
						obj5 = obj40;
						// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+27C]
						_ = 0;
						int _11 = _2._0024YigsTH;
						// not recovered: Unmanaged memory load: [A1DF18]
						nint num64 = 0;
						// not recovered: Unmanaged memory load: [A1DBBC]
						_0024HuNPDX(_11, num64, 0f);
						((GunHands)_2._0024YigsTH)._0024yZxehT(_1, _2);
						result = true;
						goto IL_0a25;
					}
					quaternion3 = quaternion;
					goto IL_0d51;
				}
			}
			if ((object)_2.magazine != null)
			{
				Vector3 position = _2.magazine.position;
				Quaternion rotation = _2.magazine.rotation;
				_0024bsefBp(_1, (Vector3)num21, (Quaternion)num21, _4, quaternion);
				if (_1 != null)
				{
					_1._0024MXvSPm = true;
					_2._0024ZLzpCp();
					_8 = _1._0024hlTGix;
					// not recovered: Unmanaged memory load: [A1DE44]
					_10 = 0f;
					_9 = 0.25f;
					goto IL_0a65;
				}
			}
		}
		goto IL_08fd;
		IL_0a25:
		return result;
		IL_0d51:
		double num65 = (double)_1._0024MFaQcv - num54;
		float num66 = num * (float)num65;
		float num67 = num66 * 5f;
		object obj42 = default;
		object obj41 = _4 * obj42;
		float num68 = (float)quaternion3 * num67;
		// not recovered: Unmanaged memory load: [_2 @ X2 (Gun)+264]
		float num69 = 0f + num68;
		object obj43 = obj5 + obj41;
		obj5 = obj43;
		_1._0024MFaQcv = (float)num54;
		_2._0024NvoSIT(_3, (float)num54);
		_2._0024MaepVi();
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num70 = _1._0024WTJpHD;
		// not recovered: Unmanaged memory load: [A1DD50]
		if (!(num70 > 0f))
		{
			goto IL_0819;
		}
		bool flag18 = num54 < 0.0;
		_1._0024WTJpHD = (float)num54;
		double num71 = 0.0;
		if (!flag18)
		{
			bool flag19 = !(num54 > 1.0);
			num71 = num54;
			if (!flag19)
			{
				num71 = 1.0;
			}
		}
		double num72 = num71;
		// not recovered: Unmanaged memory load: [A1D87C]
		double num73 = num72 * 0.0;
		double num74 = num73;
		// not recovered: Unmanaged memory load: [A1E028]
		double num75 = num74 + 0.0;
		// not recovered: Unmanaged memory load: [A1DC64]
		_10 = 0f;
		_9 = (float)num75;
		_8 = _1._0024hlTGix;
		goto IL_0a65;
		IL_0a65:
		_0024HuNPDX(_8, _9, _10);
		goto IL_0819;
		IL_08fd:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0819:
		result = false;
		goto IL_0a25;
	}

	[Token(Token = "0x6000E32")]
	[Address(RVA = "0x19C4954", Offset = "0x19C0954", Length = "0xB4")]
	private static void _0024RCEbBV(GunMag _1, bool _2)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5350]
			object obj = 0;
			// not recovered: Method not found @1E46280
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v45 @ X0_v7+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v7+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj4 = (_2 ? 1 : 0) ^ 1;
				object obj5 = obj2 + 32;
				object obj6 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj7 = !flag;
					if (obj7 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v47 @ X22_v5+v91 @ X21_v7*8]
					if ((nint)0 != 0)
					{
						bool forceRenderingOff = (byte)(obj4 & 1) != 0;
						// not recovered: Unmanaged memory load: [v47 @ X22_v5+v91 @ X21_v7*8]
						((Renderer)0).forceRenderingOff = forceRenderingOff;
						// not recovered: Unmanaged memory load: [v45 @ X0_v7+18]
						obj3 = 0;
						obj6++;
						object obj8 = obj6;
						// not recovered: Unmanaged memory load: [v45 @ X0_v7+18]
						if ((nint)obj8 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_0126;
				}
				goto IL_0134;
			}
		}
		goto IL_0126;
		IL_0134:
		throw new IndexOutOfRangeException();
		IL_0126:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0134;
	}

	[Token(Token = "0x6000E33")]
	[Address(RVA = "0x19BF1B4", Offset = "0x19BB1B4", Length = "0x3E0")]
	private void _0024PNZwtP(_0024ZSYPRu _1)
	{
		object obj = _1 + 112;
		UnityEngine.Object obj2 = (UnityEngine.Object)obj;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		Camera main = Camera.main;
		bool flag = main;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		object obj14;
		object obj16;
		object obj18;
		object obj6;
		if (flag)
		{
			Camera main2 = Camera.main;
			Transform transform = main2.transform;
			if ((bool)transform)
			{
				Vector3 forward = transform.forward;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [3CD4860]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v429 @ X8_v45+98]
				obj6 = 0;
				object obj7 = obj5;
				// not recovered: Unmanaged memory load: [v432 @ X9_v8+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+18]
				object obj9 = num * 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+1C]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+1C]
				object obj10 = num2 * 0;
				object obj11 = obj9 + obj10;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+20]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v8+20]
				object obj12 = num3 * 0;
				object obj13 = obj12 + obj11;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
				object obj15 = default;
				obj14 = obj15;
				object obj17 = default;
				obj16 = obj17;
				object obj19 = default;
				obj18 = obj19;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+18]
					object obj20 = obj19 * 0;
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+1C]
					object obj21 = obj17 * 0;
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+20]
					object obj22 = obj15 * 0;
					object obj23 = obj20 + obj21;
					object obj24 = obj22 + obj23;
					object obj25 = obj24 / obj13;
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+18]
					object obj26 = 0 * obj25;
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+1C]
					object obj27 = 0 * obj25;
					// not recovered: Unmanaged memory load: [v204 @ X8_v8+20]
					object obj28 = 0 * obj25;
					obj18 = obj19 - obj26;
					obj16 = obj17 - obj27;
					obj14 = obj15 - obj28;
				}
				goto IL_05b3;
			}
		}
		else
		{
			bool flag3 = (UnityEngine.Object)null;
			bool flag4 = !flag3;
			object obj29 = !flag4;
			if (obj29 != null)
			{
				throw new NullReferenceException();
			}
		}
		object obj30 = obj3;
		// not recovered: Unmanaged memory load: [v355 @ X8_v43+98]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v8+48]
		obj18 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v8+4C]
		obj16 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v8+50]
		obj14 = 0;
		goto IL_05b3;
		IL_05b3:
		object obj31 = obj18 * obj18;
		object obj32 = obj16 * obj16;
		object obj33 = obj31 + obj32;
		object obj34 = obj14 * obj14;
		object obj35 = obj33 + obj34;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if ((nint)obj35 < 0)
		{
			// not recovered: Unmanaged memory load: [v204 @ X8_v8+48]
			obj18 = 0;
			// not recovered: Unmanaged memory load: [v204 @ X8_v8+4C]
			obj16 = 0;
			// not recovered: Unmanaged memory load: [v204 @ X8_v8+50]
			obj14 = 0;
		}
		Transform transform2 = ((Component)obj).transform;
		object obj36 = obj3;
		object obj37 = _1 + 260;
		// not recovered: Unmanaged memory load: [v416 @ X8_v9+98]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X20_v2 (UnityEngine.Object)+28]
		bool flag5 = (nint)0 == 0;
		object obj39 = obj18 * obj18;
		object obj40 = obj16 * obj16;
		object obj41 = obj39 + obj40;
		object obj42 = obj14 * obj14;
		object obj43 = obj41 + obj42;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		Quaternion rotation;
		if ((nint)obj43 > 0)
		{
			object obj44 = obj3;
			// not recovered: Unmanaged memory load: [v467 @ X8_v40+98]
			object obj45 = 0;
			rotation = (Quaternion)(obj14 / obj43);
		}
		else
		{
			object obj46 = obj3;
			// not recovered: Unmanaged memory load: [v471 @ X8_v38+98]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v205 @ X8_v16+8]
			rotation = (Quaternion)0;
		}
		Vector3 forward2 = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
		object obj47 = 10604544 + 728;
		// not recovered: Unmanaged memory load: [v417 @ X8_v10+24]
		object obj49 = default;
		object obj48 = 0 * obj49;
		// not recovered: Unmanaged memory load: [v417 @ X8_v10+2C]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v480 @ X8_v18+v422 @ Z_v5 (System.Boolean)*4]
		object obj50 = num4 * 0;
		Vector3 position = (Vector3)(obj37 + obj48);
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
		object obj51 = 0 + obj50;
		transform2.SetPositionAndRotation(position, rotation);
		// not recovered: Unmanaged memory load: [v61 @ X20_v2 (UnityEngine.Object)+28]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4C18]
			object obj52 = 0;
			object obj53 = obj52;
			// not recovered: Unmanaged memory load: [v506 @ X8_v35+98]
			object obj54 = 0;
			bool flag6 = ((Helmets)obj54)._0024AaKlrz((VestPickup)obj);
			bool flag7 = !flag6;
			object obj55 = !flag7;
			object obj56 = 0;
			if (obj55 == null)
			{
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj57 = 0;
			object obj58 = obj57;
			// not recovered: Unmanaged memory load: [v514 @ X8_v23+98]
			object obj59 = 0;
			if (!(UnityEngine.Object)obj59)
			{
				return;
			}
			object obj60 = obj57;
			// not recovered: Unmanaged memory load: [v531 @ X8_v27+98]
			object obj61 = 0;
			bool flag8 = ((VestArmor)obj61)._0024lwGYMW((VestPickup)obj);
			bool flag9 = !flag8;
			object obj56 = 0;
			if (flag9)
			{
				return;
			}
		}
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E34")]
	[Address(RVA = "0x19BFCCC", Offset = "0x19BBCCC", Length = "0x2F0")]
	private void _0024bIESdY(_0024ZSYPRu _1)
	{
		UnityEngine.Object obj = _1._0024wSjgHQ;
		bool flag = SpawnShield._0024TuhcKq;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			bool flag3 = Drones._0024TuhcKq;
			bool flag4 = !flag3;
			object obj3 = !flag4;
			if (obj3 == null)
			{
				// not recovered: Unmanaged memory load: [3CD48C0]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v257 @ X8_v45+98]
				object obj6 = 0;
				if (obj6 == null)
				{
					goto IL_0091;
				}
			}
		}
		_1._0024MEBtuJ = true;
		goto IL_0091;
		IL_0091:
		if (!_1._0024wSjgHQ)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v57 @ X20_v3 (UnityEngine.Object)+218]
		if ((nint)0 != 0)
		{
			return;
		}
		_ = _1._0024IJKBqT;
		bool flag5 = SpawnShield._0024TuhcKq;
		bool flag6 = !flag5;
		object obj7 = !flag6;
		Vector3 vector = (Vector3)_1._0024IJKBqT;
		object obj13 = default;
		if (obj7 == null)
		{
			bool flag7 = Drones._0024TuhcKq;
			bool flag8 = !flag7;
			object obj8 = !flag8;
			vector = (Vector3)_1._0024IJKBqT;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [3CD48C0]
				object obj9 = 0;
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v355 @ X8_v34+98]
				object obj11 = 0;
				bool flag9 = obj11 == null;
				object obj12 = !flag9;
				vector = (Vector3)_1._0024IJKBqT;
				if (obj12 == null)
				{
					vector = (Vector3)_1._0024IJKBqT;
					// not recovered: Unmanaged memory load: [A1DE08]
					obj13 = 0;
					float num = _1._0024IJKBqT;
					// not recovered: Unmanaged memory load: [A1DE08]
					if (num < 0f)
					{
						_1._0024MEBtuJ = false;
					}
				}
			}
		}
		bool _2;
		if (~(_1._0024mlgUtU ? 1u : 0u) == 0)
		{
			bool flag10 = !_1._0024MEBtuJ;
			_2 = flag10;
		}
		else
		{
			_2 = false;
		}
		bool _3;
		if (~(_1._0024Sksjvb ? 1u : 0u) == 0)
		{
			bool flag11 = !_1._0024MEBtuJ;
			_3 = flag11;
		}
		else
		{
			_3 = false;
		}
		bool flag12 = _1._0024wSjgHQ._0024edTsee(_2, _3);
		if (~(_1._0024aeOeod ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [v57 @ X20_v3 (UnityEngine.Object)+34]
			if ((nint)0 != 0)
			{
				if (_1._0024wSjgHQ._0024dupaYR)
				{
					_1._0024wSjgHQ._0024VzTZzx();
				}
			}
			else
			{
				vector = _1._0024XMoqKF;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
				obj13 = 0;
				_1._0024wSjgHQ._0024FVCXtz(_1._0024XMoqKF);
			}
		}
		// not recovered: Unmanaged memory load: [v57 @ X20_v3 (UnityEngine.Object)+34]
		if ((nint)0 == 4)
		{
			// not recovered: Unmanaged memory load: [v57 @ X20_v3 (UnityEngine.Object)+201]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v57 @ X20_v3 (UnityEngine.Object)+1F8]
				if ((nint)0 >= (nint)1)
				{
					Vector3 vector2 = _0024yOjqiO;
					Transform transform = _1._0024wSjgHQ.transform;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
					object obj14 = num2 - 0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
					object obj15 = 0 - obj13;
					object obj16 = _1._0024XMoqKF - vector;
					Vector3 up = transform.up;
					object obj17 = obj16 * vector;
					object obj18 = obj15 * obj13;
					object obj19 = obj17 + obj18;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
					object obj20 = obj14 * 0;
					object obj21 = obj20 + obj19;
					// not recovered: Unmanaged memory load: [A1DAC8]
					if ((nint)obj21 > 0)
					{
						_1._0024wSjgHQ._0024VzTZzx();
					}
				}
			}
		}
		if (~(_1._0024PzliMO ? 1u : 0u) == 0)
		{
			_1._0024wSjgHQ._0024ZCdTio();
		}
	}

	[Token(Token = "0x6000E35")]
	[Address(RVA = "0x19C5FD4", Offset = "0x19C1FD4", Length = "0x124")]
	private void _0024pBebzH(AudioClip _1, Vector3 _2, float _3)
	{
		// not recovered: Method not found @3AE3BF0
	}

	[Token(Token = "0x6000E36")]
	[Address(RVA = "0x19C33B4", Offset = "0x19BF3B4", Length = "0x148")]
	private void _0024iiGCsC(string _1, Vector3 _2, float _3)
	{
		if ((bool)_0024cKFhAx)
		{
			Transform transform = _0024cKFhAx.transform;
			transform.position = _2;
			// not recovered: Unmanaged memory load: [A1DB18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1E02C]
			float pitch = UnityEngine.Random.Range(num, 0f);
			_0024cKFhAx.pitch = pitch;
			AudioClip clip = _0024JmxsHp._0024syCyPo(_1);
			_0024cKFhAx.PlayOneShot(clip, _3);
		}
	}

	[Token(Token = "0x6000E3A")]
	[Address(RVA = "0x19C8FD4", Offset = "0x19C4FD4", Length = "0x118")]
	public static Transform _0024piuiRO(Transform _1, bool _2)
	{
		// not recovered: Unmanaged memory load: [3CD65D0]
		object obj = 0;
		bool flag = !_2;
		object obj2 = !flag;
		object obj3 = ~obj2;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD65C0]
			object obj4 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD65C8]
			object obj4 = 0;
		}
		// not recovered: Method not found @1FC30BC
		UnityEngine.Object obj5 = default;
		if ((bool)obj5)
		{
			// not recovered: Unmanaged memory load: [3CD65D8]
			object obj6 = 0;
			// not recovered: Method not found @1F3AE70
			GameObject gameObject = default;
			if ((object)gameObject != null)
			{
				return gameObject.transform;
			}
			return (Transform)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6000E3C")]
	[Address(RVA = "0x19C9298", Offset = "0x19C5298", Length = "0xF0")]
	private Vector3 _0024vZKIkF(bool _1)
	{
		Vector3 vector = _0024HBTQUV(_0024ldFdUo);
		float num = _0024qqedtD;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(num * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		bool flag = !_1;
		// not recovered: Unmanaged memory load: [A1DD3C]
		Vector3 vector2 = (Vector3)0;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [A1DE24]
			vector2 = (Vector3)0;
		}
		return quaternion * vector2;
	}

	[Token(Token = "0x6000E3D")]
	[Address(RVA = "0x19C22D4", Offset = "0x19BE2D4", Length = "0x200")]
	private bool _0024csZAKx(_0024ZSYPRu _1)
	{
		bool flag = _0024hynEJu == null;
		object obj = !flag;
		if (obj != null || !_0024vnTxuA)
		{
			goto IL_03dc;
		}
		object obj2;
		object obj4;
		Vector3 vector;
		bool flag6;
		if (_1 != null)
		{
			if (!_1._0024ZMneaX)
			{
				goto IL_03dc;
			}
			bool flag2 = _0024AQqGDM;
			bool flag3 = !flag2;
			object obj3 = default;
			obj2 = obj3;
			object obj5 = default;
			obj4 = obj5;
			Vector3 vector2 = default;
			vector = vector2;
			if (flag3)
			{
				goto IL_020b;
			}
			if ((object)_0024AQqGDM != null)
			{
				GameObject gameObject = _0024AQqGDM.gameObject;
				if ((object)gameObject != null)
				{
					bool activeSelf = gameObject.activeSelf;
					bool flag4 = !activeSelf;
					obj2 = obj3;
					obj4 = obj5;
					vector = vector2;
					if (!flag4)
					{
						Vector3 vector3 = _0024vZKIkF(_1: true);
						// not recovered: Method not found @1963D4C
						// not recovered: Unmanaged memory load: [A1DCF4]
						obj4 = 0;
						Vector3 vector4 = _1._0024qEJIHU;
						// not recovered: Unmanaged memory load: [A1DCF4]
						bool flag5 = vector4 < (object)0;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
						obj2 = 0;
						vector = _1._0024qEJIHU;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [A1DCF4]
						object obj7 = 0;
						Vector3 vector5 = _1._0024qEJIHU;
						object obj8 = obj3;
						object obj9 = obj5;
						Vector3 vector6 = vector2;
						flag6 = true;
						if (flag5)
						{
							goto IL_036c;
						}
					}
					goto IL_020b;
				}
			}
		}
		goto IL_03ea;
		IL_03dc:
		bool result = false;
		goto IL_0422;
		IL_03ea:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0422:
		return result;
		IL_020b:
		if (!_0024KtSKNm)
		{
			goto IL_03dc;
		}
		if ((object)_0024KtSKNm != null)
		{
			GameObject gameObject2 = _0024KtSKNm.gameObject;
			if ((object)gameObject2 != null)
			{
				if (!gameObject2.activeSelf || _0024PrIfcx == 0)
				{
					goto IL_03dc;
				}
				Vector3 vector7 = _0024vZKIkF(_1: false);
				// not recovered: Method not found @1963D4C
				// not recovered: Unmanaged memory load: [A1DCF4]
				object obj7 = 0;
				Vector3 vector8 = _1._0024qEJIHU;
				// not recovered: Unmanaged memory load: [A1DCF4]
				bool flag7 = vector8 >= (object)0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj6 = 0;
				Vector3 vector5 = _1._0024qEJIHU;
				object obj8 = obj2;
				object obj9 = obj4;
				Vector3 vector6 = vector;
				flag6 = false;
				result = false;
				if (!flag7)
				{
					goto IL_036c;
				}
				goto IL_0422;
			}
		}
		goto IL_03ea;
		IL_036c:
		object obj10 = this + 608;
		_0024FIkWzh = flag6;
		_0024hynEJu = _1;
		// not recovered: Method not found @1833880
		_1._0024MVTLNc = true;
		int _2 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1E028]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1D99C]
		_0024HuNPDX(_2, num, 0f);
		result = true;
		goto IL_0422;
	}

	[Token(Token = "0x6000E3E")]
	[Address(RVA = "0x19C9388", Offset = "0x19C5388", Length = "0x19C")]
	private void _0024rmsmPx()
	{
		if (_0024mRSvQd != null)
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X0_v17+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v195 @ X0_v23+98]
				object obj5 = 0;
				((WarNet)obj5)._0024qJnxvT(_0024mRSvQd, _0024KKsIfJ, -1);
			}
		}
		object obj6 = this + 640;
		_0024mRSvQd = null;
		// not recovered: Method not found @1833880
		object obj7 = this + 628;
		obj7 = 0;
		bool flag = _0024mRSvQd == null;
		object obj8 = !flag;
		if (obj8 == null)
		{
		}
		if ((bool)_0024sLYDZg)
		{
			_0024sLYDZg.localPosition = _0024CVjtLD;
		}
	}

	[Token(Token = "0x6000E3F")]
	[Address(RVA = "0x19C4920", Offset = "0x19C0920", Length = "0x34")]
	private void _0024yQbkfy()
	{
		_0024rmsmPx();
		_0024ZSYPRu obj = _0024hynEJu;
		if (_0024hynEJu != null)
		{
			obj._0024MVTLNc = false;
		}
		object obj2 = this + 608;
		_0024hynEJu = null;
		// not recovered: Method not found @1833880
		_0024FIkWzh = false;
	}

	[Token(Token = "0x6000E40")]
	[Address(RVA = "0x19C9524", Offset = "0x19C5524", Length = "0x214")]
	private void _0024KgGJqV(Transform _1, bool _2, bool _3)
	{
		if (!_1)
		{
			return;
		}
		GameObject gameObject = _1.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (activeSelf != _3)
		{
			GameObject gameObject2 = _1.gameObject;
			gameObject2.SetActive(_3);
		}
		if (!_3)
		{
			return;
		}
		_0024ZSYPRu obj = _0024hynEJu;
		if (_0024hynEJu != null && _0024FIkWzh == _2)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v288 @ X8_v13+98]
			object obj4 = 0;
			Quaternion quaternion = obj._0024vrBHiy;
			// not recovered: Unmanaged memory load: [v291 @ X8_v14+48]
			Vector3 vector = quaternion * (Vector3)0;
			Quaternion quaternion2 = obj._0024vrBHiy;
			// not recovered: Unmanaged memory load: [A1D93C]
			object obj5 = quaternion2 * 0;
			Vector3 position = obj._0024qEJIHU + obj5;
			_1.SetPositionAndRotation(position, obj._0024vrBHiy);
		}
		else
		{
			bool flag = !_2;
			object obj6 = !flag;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
			}
			Vector3 vector2 = _0024vZKIkF(_2);
			float num = _0024qqedtD;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num2 = num * 0f;
			Vector3 euler = default;
			Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
			_1.SetPositionAndRotation((Vector3)0, (Quaternion)num2);
		}
	}

	[Token(Token = "0x6000E41")]
	[Address(RVA = "0x19BB1B8", Offset = "0x19B71B8", Length = "0x95C")]
	private void _0024MlFHEe()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v94 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_0d4d;
			}
			int num = _0024XkOzto;
			// not recovered: Unmanaged memory load: [v99 @ X20_v3 (UnityEngine.Object)+128]
			if ((nint)num != 0)
			{
				_0024yQbkfy();
				_0024PrIfcx = 2;
				// not recovered: Unmanaged memory load: [v99 @ X20_v3 (UnityEngine.Object)+128]
				_0024XkOzto = 0;
			}
		}
		object obj6;
		bool _;
		bool _2;
		object obj5;
		if (!_0024vnTxuA)
		{
			if (_0024hynEJu != null)
			{
				_0024yQbkfy();
			}
			obj5 = this + 560;
			obj6 = 0;
			_ = false;
			_2 = false;
			goto IL_0e4b;
		}
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v430 @ X8_v79+98]
		object obj9 = 0;
		bool flag;
		if (!(UnityEngine.Object)obj9)
		{
			flag = false;
		}
		else
		{
			object obj10 = obj7;
			// not recovered: Unmanaged memory load: [v583 @ X8_v107+98]
			object obj11 = 0;
			if (obj11 == null)
			{
				goto IL_0d4d;
			}
			bool flag2 = ((Loadout)obj11)._0024RDPaOs;
			flag = flag2;
		}
		_0024ZSYPRu obj12 = _0024hynEJu;
		if (_0024hynEJu != null)
		{
			if (~(obj12._0024xpHPVU ? 1u : 0u) == 0)
			{
				bool flag3 = (byte)(~(obj12._0024bAeakI ? 1u : 0u)) != 0;
				object obj13 = !flag3;
				if (obj13 == null)
				{
					bool flag4 = !_0024FIkWzh;
					object obj14 = flag4 | flag;
					object obj15 = obj14 & 1;
					bool flag5 = obj15 == null;
					object obj16 = !flag5;
					if (obj16 != null)
					{
						goto IL_01dd;
					}
					flag = false;
				}
			}
			_0024yQbkfy();
		}
		goto IL_01dd;
		IL_0d5b:
		throw new IndexOutOfRangeException();
		IL_0e4b:
		_0024KgGJqV(_0024KtSKNm, _2: false, _2);
		_0024KgGJqV(_0024AQqGDM, _2: true, _);
		_0024ZSYPRu obj17 = _0024hynEJu;
		if (_0024hynEJu == null)
		{
			return;
		}
		Vector3 vector = default;
		if (~(obj17._0024Sksjvb ? 1u : 0u) == 0)
		{
			if (~(_0024FIkWzh ? 1u : 0u) == 0)
			{
				if ((bool)_0024aBBJfJ)
				{
					if ((object)_0024aBBJfJ != null)
					{
						Vector3 position = _0024aBBJfJ.position;
						goto IL_0957;
					}
				}
				else if ((object)_0024AQqGDM != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj18 = 0;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj19 = obj18;
					// not recovered: Unmanaged memory load: [v808 @ X8_v74+98]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v810 @ X8_v75+48]
					vector = 0 * vector;
					// not recovered: Unmanaged memory load: [v810 @ X8_v75+50]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [A1DBE4]
					object obj21 = num2 * 0;
					Vector3 vector2 = _0024AQqGDM.TransformPoint(vector);
					goto IL_0957;
				}
			}
			else
			{
				_0024ZSYPRu[] array = hands;
				if (hands != null)
				{
					object obj22 = 1 - obj17._0024hlTGix;
					bool flag6 = (nint)obj22 < array.Length;
					object obj23 = !flag6;
					if (obj23 != null)
					{
						goto IL_0d5b;
					}
					if (obj5 != null)
					{
						object obj24 = (object)hands + obj22;
						// not recovered: Unmanaged memory load: [v818 @ X8_v14+20]
						object obj25 = 0;
						Vector3 position2 = ((Transform)obj5).position;
						Vector3 vector3 = _0024fzgRzZ();
						object obj26 = vector - vector;
						object obj28 = default;
						object obj27 = obj28 - obj28;
						object obj21 = default;
						object obj29 = obj21 - obj21;
						object obj30 = obj26 * obj26;
						object obj31 = obj27 * obj27;
						object obj32 = obj30 + obj31;
						object obj33 = obj29 * obj29;
						object obj34 = obj33 + obj32;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DD3C]
						if ((nint)obj34 < 0)
						{
							goto IL_07fa;
						}
						if (obj5 != null)
						{
							Vector3 position3 = ((Transform)obj5).position;
							// not recovered: Unmanaged memory load: [v818 @ X8_v14+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v238 @ X23_v5+104]
								object obj35 = obj34 - 0;
								// not recovered: Unmanaged memory load: [A1DD3C]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v238 @ X23_v5+108]
								object obj36 = num3 - 0;
								// not recovered: Unmanaged memory load: [v238 @ X23_v5+10C]
								object obj37 = obj29 - 0;
								object obj38 = obj35 * obj35;
								object obj39 = obj36 * obj36;
								object obj40 = obj38 + obj39;
								object obj41 = obj37 * obj37;
								object obj42 = obj41 + obj40;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1D9F4]
								if ((nint)obj42 < 0)
								{
									goto IL_07fa;
								}
								goto IL_08ac;
							}
						}
					}
				}
			}
			goto IL_0d4d;
		}
		_0024rmsmPx();
		return;
		IL_07fa:
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v99 @ X20_v3 (UnityEngine.Object)+D0]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v99 @ X20_v3 (UnityEngine.Object)+38]
			if (num4 < 0 && _0024PrIfcx >= 1)
			{
				float time = Time.time;
				float num5 = time;
				// not recovered: Unmanaged memory load: [v99 @ X20_v3 (UnityEngine.Object)+D4]
				float num6 = num5 - 0f;
				// not recovered: Unmanaged memory load: [A1DC98]
				if (!(num6 < 0f))
				{
					float num7 = _0024REtIPr;
					if (_0024REtIPr == 0f)
					{
						bool flag7 = obj6 == null;
						object obj43 = !flag7;
						if (obj43 == null)
						{
						}
						int _3 = obj17._0024hlTGix;
						// not recovered: Unmanaged memory load: [A1D9F8]
						nint num8 = 0;
						// not recovered: Unmanaged memory load: [A1DFE0]
						_0024HuNPDX(_3, num8, 0f);
						num7 = _0024REtIPr;
						obj6 = 1;
					}
					float deltaTime = Time.deltaTime;
					float num9 = num7 + deltaTime;
					bool flag8 = (double)num9 < 1.5;
					_0024REtIPr = num9;
					if (flag8)
					{
						return;
					}
					((WarNet)obj3)._0024jhWPQB(45f);
					int num10 = _0024PrIfcx - 1;
					_0024PrIfcx = num10;
					bool flag9 = obj6 == null;
					object obj44 = !flag9;
					if (obj44 == null)
					{
					}
					int _4 = obj17._0024hlTGix;
					// not recovered: Unmanaged memory load: [A1D9F8]
					_0024HuNPDX(_4, 0.5f, 0f);
					// not recovered: Unmanaged memory load: [3CD6578]
					object obj45 = 0;
					object obj46 = obj45;
					// not recovered: Unmanaged memory load: [v1148 @ X8_v29+98]
					object obj47 = 0;
					if ((bool)(UnityEngine.Object)obj47)
					{
						object obj48 = obj45;
						// not recovered: Unmanaged memory load: [v1174 @ X8_v34+98]
						object obj49 = 0;
						int num11 = default;
						string text = num11.ToString();
						// not recovered: Unmanaged memory load: [3CD6568]
						object obj50 = 0;
						string _5 = text + (string)obj50;
						if (obj49 == null)
						{
							goto IL_0d4d;
						}
						// not recovered: Unmanaged memory load: [3CD6570]
						object _6 = 0;
						((RoleCard)obj49)._0024KfTBlU((string)_6, _5, (Color)0, 1.5f);
					}
					_0024yQbkfy();
					return;
				}
			}
			goto IL_08ac;
		}
		goto IL_0d4d;
		IL_0957:
		if (obj3 != null)
		{
			string text2 = ((WarNet)obj3)._0024XyEUcF(vector, out int _7);
			bool flag10 = text2 != _0024mRSvQd;
			bool flag11 = !flag10;
			object obj51 = !flag11;
			if (obj51 != null || _7 != _0024KKsIfJ)
			{
				_0024rmsmPx();
				object obj52 = this + 640;
				_0024mRSvQd = text2;
				// not recovered: Method not found @1833880
				_0024KKsIfJ = _7;
			}
			if (text2 == null)
			{
				return;
			}
			float time2 = Time.time;
			if (!(time2 < _0024ZeFbnf))
			{
				((WarNet)obj3)._0024qJnxvT(text2, _0024KKsIfJ, obj17._0024hlTGix);
				float time3 = Time.time;
				float num12 = time3;
				// not recovered: Unmanaged memory load: [A1DAC0]
				float num13 = num12 + 0f;
				_0024ZeFbnf = num13;
				bool flag12 = obj6 == null;
				object obj53 = !flag12;
				if (obj53 == null)
				{
				}
				int _8 = obj17._0024hlTGix;
				// not recovered: Unmanaged memory load: [A1DDC8]
				nint num14 = 0;
				// not recovered: Unmanaged memory load: [A1D7F0]
				_0024HuNPDX(_8, num14, 0f);
			}
			float deltaTime2 = Time.deltaTime;
			float num15 = _0024REtIPr + deltaTime2;
			_0024REtIPr = num15;
			if (!_0024sLYDZg)
			{
				return;
			}
			double num16 = (double)_0024REtIPr / 1.25;
			if ((!(num16 < 0.0) && num16 > 1.0) || (object)_0024sLYDZg != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj54 = 0;
				object obj55 = obj54;
				// not recovered: Unmanaged memory load: [v1112 @ X8_v61+98]
				object obj56 = 0;
				// not recovered: Unmanaged memory load: [v705 @ X8_v62+48]
				object obj58 = default;
				object obj57 = 0 * obj58;
				Vector3 localPosition = _0024CVjtLD + obj57;
				_0024sLYDZg.localPosition = localPosition;
				return;
			}
		}
		goto IL_0d4d;
		IL_0eb9:
		bool flag13 = _0024PrIfcx < 0;
		bool flag14 = _0024PrIfcx == 0;
		int num17 = _0024PrIfcx ^ _0024PrIfcx;
		int num18 = _0024PrIfcx & num17;
		bool flag15 = num18 < 0;
		bool flag16 = flag13 == flag15;
		object obj59 = !flag14;
		bool flag17 = (byte)((flag16 & obj59) ? 1 : 0) != 0;
		_2 = flag17;
		goto IL_0e4b;
		IL_0d4d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0d5b;
		IL_08ac:
		_0024REtIPr = 0f;
		return;
		IL_0ea9:
		obj5 = this + 560;
		goto IL_0eb9;
		IL_0f3d:
		obj6 = 1;
		goto IL_0ea9;
		IL_01dd:
		bool flag18 = _0024KtSKNm;
		object obj61;
		if (flag18)
		{
			bool flag19 = !flag;
			object obj60 = !flag19;
			obj61 = 0;
			if (obj60 == null)
			{
				obj6 = 0;
				_ = false;
				goto IL_0ea9;
			}
		}
		else
		{
			obj5 = this + 560;
			Transform _9 = base.transform;
			Transform transform = _0024piuiRO(_9, _2: false);
			obj5 = transform;
			// not recovered: Method not found @1833880
			bool flag20 = !flag;
			obj61 = 1;
			obj6 = 1;
			_ = false;
			if (flag20)
			{
				goto IL_0eb9;
			}
		}
		if ((bool)_0024AQqGDM)
		{
			obj6 = obj61;
			_ = true;
			goto IL_0ea9;
		}
		object obj62 = this + 568;
		Transform _10 = base.transform;
		if (flag18)
		{
		}
		Transform transform2 = _0024piuiRO(_10, _2: true);
		obj62 = transform2;
		// not recovered: Method not found @1833880
		bool flag21 = (UnityEngine.Object)obj62;
		bool flag22 = !flag21;
		_ = true;
		if (!flag22)
		{
			if (obj62 != null)
			{
				// not recovered: Unmanaged memory load: [3CD6560]
				object n = 0;
				Transform transform3 = ((Transform)obj62).Find((string)n);
				_0024aBBJfJ = transform3;
				object obj63 = this + 576;
				// not recovered: Method not found @1833880
				if ((object)_0024AQqGDM != null)
				{
					// not recovered: Unmanaged memory load: [3CD6558]
					object n2 = 0;
					Transform transform4 = _0024AQqGDM.Find((string)n2);
					object obj64 = this + 584;
					_0024sLYDZg = transform4;
					// not recovered: Method not found @1833880
					if (!_0024sLYDZg)
					{
						_ = true;
						goto IL_0f3d;
					}
					if (obj64 != null)
					{
						Vector3 localPosition2 = ((Transform)obj64).localPosition;
						_0024CVjtLD = vector;
						obj6 = 1;
						_ = true;
						goto IL_0ea9;
					}
				}
			}
			goto IL_0d4d;
		}
		goto IL_0f3d;
	}

	[Token(Token = "0x6000E42")]
	[Address(RVA = "0x19C9738", Offset = "0x19C5738", Length = "0x264")]
	private bool _0024TjpTRt(_0024ZSYPRu _1, Gun _2, GunPart _3, float _4)
	{
		if ((object)_3 != null)
		{
			if (!_3._0024vuPtSO(_2))
			{
				goto IL_0335;
			}
			if (_1 != null)
			{
				Vector3 vector = _3._0024bIXFxl(_2);
				float num = (float)_1._0024qEJIHU - _4;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
				object obj2 = default;
				object obj = 0 - obj2;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj4 = default;
				object obj3 = 0 - obj4;
				float num2 = num * num;
				object obj5 = obj * obj;
				float num3 = num2 + (float)obj5;
				object obj6 = obj3 * obj3;
				float num4 = (float)obj6 + num3;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (!(_4 < _4))
				{
					goto IL_0335;
				}
				if ((object)_2 != null)
				{
					if ((bool)_2.foregrip)
					{
						if ((object)_2.foregrip == null)
						{
							goto IL_0351;
						}
						Vector3 position = _2.foregrip.position;
						float num5 = (float)_1._0024qEJIHU - num4;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
						object obj7 = 0 - obj6;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
						obj3 = 0 - obj3;
						float num6 = num5 * num5;
						object obj8 = obj7 * obj7;
						float num7 = num6 + (float)obj8;
						obj6 = obj3 * obj3;
						num4 = (float)obj6 + num7;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						if (!(_4 < num4))
						{
							goto IL_0335;
						}
					}
					if (~(_3.sight ? 1u : 0u) == 0)
					{
						Vector3 vector2 = _2._0024uFuNyi;
						float num8 = (float)_1._0024qEJIHU - num4;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
						object obj9 = 0 - obj6;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
						object obj10 = 0 - obj3;
						float num9 = num8 * num8;
						object obj11 = obj9 * obj9;
						float num10 = num9 + (float)obj11;
						object obj12 = obj10 * obj10;
						float num11 = (float)obj12 + num10;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						float num12 = _4 - num11;
						return num12 < 0f;
					}
					return true;
				}
			}
		}
		goto IL_0351;
		IL_0351:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0335:
		return false;
	}

	[Token(Token = "0x6000E43")]
	[Address(RVA = "0x19C252C", Offset = "0x19BE52C", Length = "0x328")]
	private bool _0024aSUQfl(_0024ZSYPRu _1, Gun _2)
	{
		// not recovered: Unmanaged memory load: [3CD6588]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Gun gun = default;
		if ((bool)(UnityEngine.Object)obj3)
		{
			bool flag = Traitors._0024RNniif;
			bool flag2 = !flag;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				bool flag3 = gun;
				if (!flag3)
				{
					goto IL_0210;
				}
				if (obj3 != null)
				{
					bool flag4 = flag3;
					// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+20]
					bool flag5 = ((GunHands)flag4)._0024TjpTRt(_1, gun, (GunPart)0, partSnap);
					bool flag6 = !flag5;
					// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+20]
					nint num = 0;
					if (flag6)
					{
						goto IL_0210;
					}
					if ((object)gun != null && (object)gun.can != null)
					{
						Vector3 position = gun.can.position;
						Transform transform = gun.transform;
						if ((object)transform != null)
						{
							Quaternion rotation = transform.rotation;
							// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+20]
							GunPart gunPart = ((GunParts)obj3)._0024ByinmL((GunPart)0, (Vector3)partSnap, (Quaternion)partSnap);
							if (_1 != null)
							{
								object obj6 = _1 + 120;
								obj6 = gunPart;
								// not recovered: Method not found @1833880
								_0024hGaFjH(_1, gun, gun._0024NbyHUU);
								goto IL_04ed;
							}
						}
					}
				}
				goto IL_0509;
			}
		}
		goto IL_04fb;
		IL_045f:
		if ((bool)_1._0024iQuVTs)
		{
			// not recovered: Unmanaged memory load: [3CD54F8]
			object _3 = 0;
			Vector3 _4 = _1._0024qEJIHU;
			// not recovered: Unmanaged memory load: [A1D90C]
			_0024iiGCsC((string)_3, _4, 0f);
			int _5 = _1._0024hlTGix;
			// not recovered: Unmanaged memory load: [A1DE08]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DBBC]
			_0024HuNPDX(_5, num2, 0f);
			goto IL_04ed;
		}
		goto IL_04fb;
		IL_03ea:
		if (_1 != null && obj3 != null)
		{
			GunPart gunPart2 = ((GunParts)obj3)._0024lYQydt(_1._0024qEJIHU);
			object obj7 = _1 + 120;
			obj7 = gunPart2;
			// not recovered: Method not found @1833880
			goto IL_045f;
		}
		goto IL_0509;
		IL_0509:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_04fb:
		return false;
		IL_0210:
		bool flag7 = gun;
		bool flag8 = !flag7;
		Gun gun2 = gun;
		if (flag8)
		{
			goto IL_03ea;
		}
		if (obj3 != null)
		{
			bool flag9 = flag7;
			// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+28]
			bool flag10 = ((GunHands)flag9)._0024TjpTRt(_1, gun, (GunPart)0, sightReach);
			bool flag11 = !flag10;
			gun2 = gun;
			// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+28]
			nint num = 0;
			if (flag11)
			{
				goto IL_03ea;
			}
			if ((object)gun != null && (object)gun.sight != null)
			{
				Vector3 position2 = gun.sight.position;
				if ((object)gun.sight != null)
				{
					Quaternion rotation2 = gun.sight.rotation;
					// not recovered: Unmanaged memory load: [v70 @ X22_v4 (UnityEngine.Object)+28]
					GunPart gunPart3 = ((GunParts)obj3)._0024ByinmL((GunPart)0, (Vector3)sightReach, (Quaternion)sightReach);
					if (_1 != null)
					{
						object obj8 = _1 + 120;
						obj8 = gunPart3;
						// not recovered: Method not found @1833880
						object obj9 = obj8;
						if (obj8 != null)
						{
							_ = 0;
							gun._0024AByZjD(_1: false);
							gun2 = null;
							goto IL_045f;
						}
					}
				}
			}
		}
		goto IL_0509;
		IL_04ed:
		return true;
	}

	[Token(Token = "0x6000E44")]
	[Address(RVA = "0x19C999C", Offset = "0x19C599C", Length = "0x1D0")]
	private void _0024hGaFjH(_0024ZSYPRu _1, Gun _2, float _3)
	{
		GunPart gunPart = _1._0024iQuVTs;
		object obj = _1._0024iQuVTs + 88;
		obj = _2;
		// not recovered: Method not found @1833880
		float num = _3 - 1f;
		bool flag = num < 0f;
		object obj2 = (double)_3 ^ 1.0;
		object obj3 = _3 ^ num;
		object obj4 = obj2 & obj3;
		bool flag2 = (nint)obj4 < 0;
		bool flag3 = flag == flag2;
		Transform transform = _2.transform;
		// not recovered: Unmanaged memory load: [3CD54F8]
		object _4 = 0;
		Quaternion rotation = transform.rotation;
		Quaternion rotation2 = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
		object obj5 = _1 + 296;
		object obj7 = default;
		object obj6 = obj5 * obj7;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		object obj9 = default;
		object obj8 = obj9 * obj5;
		object obj10 = default;
		double num2 = 1.0 * (double)obj10;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		double num3 = (double)obj6 + num2;
		double num4 = (double)obj6 - num2;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		double num5 = num4 - (double)obj8;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		double num6 = num3 + (double)obj10;
		// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
		double num7 = num6 - num5;
		gunPart.last = (Quaternion)num7;
		_1._0024iQuVTs._0024XfiWCW(_1: false);
		_2._0024ULcJPC(_1: true, _3);
		_0024iiGCsC((string)_4, _1._0024qEJIHU, 0.5f);
		int _5 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DC98]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_5, num8, 0f);
	}

	[Token(Token = "0x6000E45")]
	[Address(RVA = "0x19C9B6C", Offset = "0x19C5B6C", Length = "0x168")]
	private void _0024TlEkoU(_0024ZSYPRu _1)
	{
		object obj = _1._0024iQuVTs + 88;
		Gun gun = (Gun)obj;
		Transform transform = _1._0024iQuVTs.transform;
		Vector3 position = gun.can.position;
		Quaternion rotation = gun.can.rotation;
		Vector3 vector = default;
		transform.SetPositionAndRotation(vector, (Quaternion)vector);
		gun._0024ULcJPC(_1: false, 0f);
		_ = 0;
		// not recovered: Method not found @1833880
		float time = Time.time;
		float num = time;
		// not recovered: Unmanaged memory load: [A1D90C]
		float num2 = num + 0f;
		_1._0024iQuVTs._0024XfiWCW(_1: true);
		int _2 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DC98]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		_0024HuNPDX(_2, num3, 0f);
	}

	[Token(Token = "0x6000E46")]
	[Address(RVA = "0x19C9CD4", Offset = "0x19C5CD4", Length = "0xEC")]
	private void _0024nDWIQJ(_0024ZSYPRu _1, Gun _2)
	{
		_2._0024AByZjD(_1: true);
		// not recovered: Unmanaged memory load: [3CD6500]
		object _3 = 0;
		Vector3 position = _2.sight.position;
		// not recovered: Unmanaged memory load: [A1D90C]
		Vector3 _4 = default;
		_0024iiGCsC((string)_3, _4, 0f);
		int _5 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DF48]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DFE0]
		_0024HuNPDX(_5, num, 0f);
		int _6 = _2._0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_0024HuNPDX(_6, num2, 0f);
		((GunHands)_2._0024YigsTH)._0024JhNXSp(_1);
	}

	[Token(Token = "0x6000E47")]
	[Address(RVA = "0x19C9DC0", Offset = "0x19C5DC0", Length = "0x88")]
	private void _0024JhNXSp(_0024ZSYPRu _1)
	{
		object obj = _1 + 120;
		GameObject obj2 = ((Component)obj).gameObject;
		UnityEngine.Object.Destroy(obj2);
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E48")]
	[Address(RVA = "0x19B9594", Offset = "0x19B5594", Length = "0x250")]
	private void _0024JtVfEr(_0024ZSYPRu _1)
	{
		if (_1 != null)
		{
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj = 1 - _1._0024hlTGix;
				bool flag = (nint)obj < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_03a7;
				}
				object obj3 = (object)hands + obj;
				// not recovered: Unmanaged memory load: [v133 @ X8_v6+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v133 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					object obj5 = _1 + 120;
					GunPart gunPart = (GunPart)obj5;
					if (obj5 != null)
					{
						if (~(gunPart.sight ? 1u : 0u) == 0)
						{
							// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
							Gun gun = (Gun)0;
							// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
							bool flag2 = ((GunPart)obj5)._0024YIxMYG((Gun)0);
							bool flag3 = !flag2;
							nint num = unchecked((nint)null);
							if (!flag3)
							{
								// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
								bool flag4 = ((GunPart)obj5)._0024vuPtSO((Gun)0);
								bool flag5 = !flag4;
								object obj6 = !flag5;
								num = unchecked((nint)null);
								if (obj6 == null)
								{
									// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
									if ((nint)0 == 0)
									{
										goto IL_0399;
									}
									bool flag6 = (byte)(~(gun._0024CDvhrV ? 1u : 0u)) != 0;
									object obj7 = !flag6;
									num = unchecked((nint)null);
									if (obj7 == null)
									{
										Vector3 vector = ((GunPart)obj5)._0024ZMneaX;
										// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
										Vector3 vector2 = ((GunPart)obj5)._0024bIXFxl((Gun)0);
										object obj9 = default;
										object obj8 = obj9 - obj9;
										object obj11 = default;
										object obj10 = obj11 - obj11;
										object obj13 = default;
										object obj12 = obj13 - obj13;
										object obj14 = obj8 * obj8;
										object obj15 = obj10 * obj10;
										object obj16 = obj14 + obj15;
										object obj17 = obj12 * obj12;
										object obj18 = obj17 + obj16;
										// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
										bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)partSnap);
										num = unchecked((nint)null);
										if (!flag7)
										{
											// not recovered: Unmanaged memory load: [v107 @ X8_v7+38]
											_0024nDWIQJ(_1, (Gun)0);
											return;
										}
									}
								}
							}
						}
						bool flag8 = gunPart.on;
						if (flag8)
						{
							float turn = gunPart.turn;
							// not recovered: Unmanaged memory load: [A1DDC8]
							if (turn < 0f)
							{
								((GunHands)flag8)._0024TlEkoU(_1);
							}
						}
						bool flag9 = gunPart.on;
						if (flag9)
						{
							((GunHands)flag9)._0024JhNXSp(_1);
							return;
						}
						((GunPart)obj5)._0024YlPWiv(_1._0024XMoqKF);
						_1._0024iQuVTs = null;
						// not recovered: Method not found @1833880
						return;
					}
				}
			}
		}
		goto IL_0399;
		IL_03a7:
		throw new IndexOutOfRangeException();
		IL_0399:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03a7;
	}

	[Token(Token = "0x6000E49")]
	[Address(RVA = "0x19BF594", Offset = "0x19BB594", Length = "0x738")]
	private unsafe void _0024yAhoOv(_0024ZSYPRu _1, float _2)
	{
		float num3;
		float num4 = default;
		float num5;
		double num6;
		float num8;
		float num11;
		float num12;
		double num13;
		object obj9;
		double num10;
		if (_1 != null)
		{
			UnityEngine.Object obj = _1._0024iQuVTs;
			if (!_1._0024iQuVTs)
			{
				return;
			}
			_0024ZSYPRu[] array = hands;
			if (hands != null)
			{
				object obj2 = 1 - _1._0024hlTGix;
				bool flag = (nint)obj2 < array.Length;
				object obj3 = !flag;
				if (obj3 != null)
				{
					goto IL_0dd4;
				}
				object obj4 = (object)hands + obj2;
				// not recovered: Unmanaged memory load: [v640 @ X8_v10+20]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v640 @ X8_v10+20]
				if ((nint)0 != 0 && (object)_1._0024iQuVTs != null)
				{
					// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
					UnityEngine.Object obj6 = (UnityEngine.Object)0;
					// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+58]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+58]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
						bool flag2 = (UnityEngine.Object)num != (UnityEngine.Object)0;
						if (flag2)
						{
							((GunHands)flag2)._0024JhNXSp(_1);
							return;
						}
						bool _3 = _1._0024hlTGix == 0;
						// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
						_0024NupvNX(_1, (Gun)0, _3);
						return;
					}
					float num2;
					double num7 = default;
					float num9 = default;
					if ((bool)_0024PKkjdg)
					{
						if ((object)_0024PKkjdg == null)
						{
							goto IL_0dc6;
						}
						bool _4 = _1._0024hlTGix == 0;
						Quaternion quaternion = _0024PKkjdg._0024SdFBuA(_4);
						num2 = _2;
						num3 = num4;
						num5 = _2;
						num6 = num7;
						num8 = num9;
					}
					else
					{
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
						num2 = 0f;
						num5 = (float)_1._0024vrBHiy;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
						num6 = 0.0;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
						num8 = 0f;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
						num3 = 0f;
					}
					if ((bool)_0024PKkjdg)
					{
						if ((object)_0024PKkjdg == null)
						{
							goto IL_0dc6;
						}
						bool _5 = _1._0024hlTGix == 0;
						Vector3 vector = _0024PKkjdg._0024AursQd(_5);
						num10 = num7;
						num11 = num9;
						num12 = num2;
					}
					else
					{
						num12 = (float)_1._0024qEJIHU;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
						num10 = 0.0;
						// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
						num11 = 0f;
					}
					GunPart gunPart = _1._0024iQuVTs;
					// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
					bool flag3 = gunPart._0024YIxMYG((Gun)0);
					bool flag4 = !flag3;
					object obj7 = 0;
					if (!flag4)
					{
						GunPart gunPart2 = _1._0024iQuVTs;
						// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
						bool flag5 = gunPart2._0024vuPtSO((Gun)0);
						bool flag6 = !flag5;
						object obj8 = !flag6;
						obj7 = 0;
						if (obj8 == null)
						{
							// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
							if ((nint)0 == 0)
							{
								goto IL_0dc6;
							}
							// not recovered: Unmanaged memory load: [v231 @ X22_v5 (UnityEngine.Object)+218]
							bool flag7 = (nint)0 == 0;
							obj7 = 0;
							if (flag7)
							{
								GunPart gunPart3 = _1._0024iQuVTs;
								// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
								Vector3 vector2 = gunPart3._0024bIXFxl((Gun)0);
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								num13 = num7;
								obj9 = 0;
								obj7 = 0;
								goto IL_0f0d;
							}
						}
					}
					num13 = 1.0;
					obj9 = 1;
					goto IL_0f0d;
				}
			}
		}
		goto IL_0dc6;
		IL_0e68:
		Transform transform = _1._0024iQuVTs.transform;
		Quaternion a;
		Quaternion b;
		float num17;
		if ((object)transform != null)
		{
			Quaternion rotation = transform.rotation;
			float num14 = _2 * -18f;
			// not recovered: Method not found @3AE3DA0
			float num15 = 1f - num14;
			Quaternion quaternion2 = Quaternion.Internal_Slerp(in a, in b, num15);
			Transform transform2 = _1._0024iQuVTs.transform;
			// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+30]
			Vector3 vector3 = (Quaternion)num15 * (Vector3)0;
			if ((object)transform2 != null)
			{
				float num16 = num11 - num17;
				Vector3 position = (Vector3)(num12 - num15);
				transform2.SetPositionAndRotation(position, (Quaternion)num15);
				double num18 = num13;
				// not recovered: Unmanaged memory load: [A1D884]
				if (num18 > 0.0)
				{
					_ = 1;
				}
				object obj10 = obj9 & 1;
				bool flag8 = obj10 == null;
				object obj11 = !flag8;
				if (obj11 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+69]
				if ((nint)0 == 0)
				{
					return;
				}
				float time = Time.time;
				// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+7C]
				if (time < 0f)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+20]
				bool flag9 = (nint)0 == 0;
				double num19 = num13;
				if (!flag9)
				{
					GunPart gunPart4 = _1._0024iQuVTs;
					// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
					Vector3 vector4 = gunPart4._0024bIXFxl((Gun)0);
					// not recovered: Method not found @1963D4C
					num19 = ((!(num13 < (double)num12)) ? ((double)num12) : num13);
				}
				if (num19 < (double)partSnap)
				{
					// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
						_0024nDWIQJ(_1, (Gun)0);
					}
					else
					{
						// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
						_0024hGaFjH(_1, (Gun)0, 0f);
					}
				}
				return;
			}
		}
		goto IL_0dc6;
		IL_0dc6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0dd4;
		IL_0f0d:
		// not recovered: Unmanaged memory load: [v63 @ X21_v4 (UnityEngine.Object)+20]
		Vector3 upwards = default;
		Vector3 forward = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [A1DBBC]
			float num20 = 0f;
			// not recovered: Unmanaged memory load: [A1DE44]
			float num21 = 0f;
			Vector3 vector5 = (Quaternion)num5 * (Vector3)0;
			num12 += num5;
			num10 += num6;
			num11 += num8;
			object obj12 = obj9 & 1;
			bool flag10 = obj12 == null;
			object obj13 = !flag10;
			b = (Quaternion)upwards;
			a = (Quaternion)forward;
			float num22 = num3;
			num17 = num8;
			float num23 = (float)num6;
			Vector3 vector6 = (Vector3)0;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
					Transform transform3 = ((Component)0).transform;
					if ((object)transform3 != null)
					{
						Quaternion rotation2 = transform3.rotation;
						double num24 = num13;
						// not recovered: Unmanaged memory load: [A1D9AC]
						double num25 = num24 + 0.0;
						double num26 = num25;
						// not recovered: Unmanaged memory load: [A1DDCC]
						double num27 = num26 / 0.0;
						bool flag11 = num27 < 0.0;
						vector6 = (Vector3)0;
						if (!flag11)
						{
							bool flag12 = !(num27 > 1.0);
							vector6 = (Vector3)num27;
							if (!flag12)
							{
								vector6 = (Vector3)1.0;
							}
						}
						Quaternion a2 = default;
						Quaternion quaternion3 = Quaternion.Internal_Slerp(in a2, in *(Quaternion*)(&upwards), (float)vector6);
						b = (Quaternion)num5;
						a = (Quaternion)num5;
						num22 = num3;
						num20 = (float)num27;
						num17 = num8;
						num23 = (float)num6;
						object obj7 = 0;
						goto IL_0e68;
					}
				}
				goto IL_0dc6;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v747 @ X8_v21+98]
			object obj16 = 0;
			Quaternion quaternion4 = Quaternion.Internal_LookRotation(in forward, in upwards);
			float num28 = num5 * num4;
			double num29 = num6 * (double)num4;
			float num30 = num8 * num4;
			float num31 = num5;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
			float num32 = num31 * 0f;
			float num33 = num3;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+5C]
			float num34 = num33 * 0f;
			float num35 = num3;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+20]
			float num36 = num35 * 0f;
			float num37 = num3;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
			float num38 = num37 * 0f;
			float num39 = num3 * num4;
			float num40 = num5;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+5C]
			float num41 = num40 * 0f;
			float num42 = num34 + num28;
			double num43 = num6;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
			double num44 = num43 * 0.0;
			float num45 = num36 + (float)num29;
			float num46 = num8;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+5C]
			float num47 = num46 * 0f;
			float num48 = num38 + num30;
			float num49 = num5;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+20]
			float num50 = num49 * 0f;
			float num51 = num39 - num41;
			double num52 = num6;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+20]
			double num53 = num52 * 0.0;
			double num54 = num6;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+5C]
			double num55 = num54 * 0.0;
			float num56 = num8;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+20]
			float num23 = num56 * 0f;
			float num57 = num8;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
			num17 = num57 * 0f;
			float num58 = (float)num44 + num42;
			float num20 = num47 + num45;
			float num21 = num50 + num48;
			float num22 = num51 - (float)num53;
			float num59 = num58 - num23;
			float num60 = num20 - num32;
			float num61 = num21 - (float)num55;
			float num62 = num22 - num17;
			// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
			Vector3 vector6;
			object obj7;
			if ((bool)(UnityEngine.Object)0)
			{
				object obj17 = obj14;
				// not recovered: Unmanaged memory load: [v857 @ X8_v23+98]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v333 @ X8_v24+48]
				vector6 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v333 @ X8_v24+4C]
				num20 = 0f;
				// not recovered: Unmanaged memory load: [v333 @ X8_v24+50]
				num21 = 0f;
				// not recovered: Unmanaged memory load: [v333 @ X8_v24+48]
				Vector3 vector7 = (Quaternion)num59 * (Vector3)0;
				// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v331 @ X8_v11+38]
					Transform transform4 = ((Component)0).transform;
					if ((object)transform4 != null)
					{
						Vector3 forward2 = transform4.forward;
						object obj19 = num59 * num59;
						float num63 = num60 * num60;
						float num64 = (float)obj19 + num63;
						num23 = num61 * num61;
						float num65 = num23 + num64;
						if (num65 < 0f)
						{
							Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in forward);
							float num66 = num62;
							// not recovered: Unmanaged memory load: [A1D160]
							float num67 = num66 * 0f;
							float num68 = num59 * num62;
							float num69 = num62 * num23;
							float num70 = num60 * num62;
							float num71 = num62 * num61;
							float num72 = num61 * num62;
							float num73 = num62 * num62;
							float num74 = num59;
							// not recovered: Unmanaged memory load: [A1D160]
							float num75 = num74 * 0f;
							float num76 = num67 + num68;
							float num77 = num60 * num61;
							float num78 = num69 + num70;
							float num79 = num61;
							// not recovered: Unmanaged memory load: [A1D160]
							num47 = num79 * 0f;
							float num80 = num71 + num72;
							float num81 = num59 * num23;
							num17 = num61 * num61;
							float num82 = num73 - num75;
							float num83 = num60 * num23;
							num23 = num61 * num23;
							float num84 = num77 + num76;
							num20 = num47 + num78;
							num21 = num81 + num80;
							num22 = num82 - num83;
							// not recovered: Unmanaged memory load: [A1D160]
							a = (Quaternion)0;
							vector6 = (Vector3)num84;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v748 @ X8_v22+18]
							a = (Quaternion)0;
							num22 = num62;
							num17 = num61;
						}
						// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
						b = (Quaternion)0;
						obj7 = 0;
						goto IL_0e68;
					}
				}
				goto IL_0dc6;
			}
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+54]
			b = (Quaternion)0;
			// not recovered: Unmanaged memory load: [v748 @ X8_v22+18]
			a = (Quaternion)0;
			vector6 = (Vector3)num58;
			obj7 = 0;
		}
		goto IL_0e68;
		IL_0dd4:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E4A")]
	[Address(RVA = "0x19C9E48", Offset = "0x19C5E48", Length = "0x504")]
	private void _0024NupvNX(_0024ZSYPRu _1, Gun _2, bool _3)
	{
		GunPart gunPart = _1._0024iQuVTs;
		Transform transform = _2.transform;
		Quaternion rotation = transform.rotation;
		Quaternion rotation2 = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
		object obj2 = default;
		object obj = obj2 * 0;
		Quaternion quaternion2 = default;
		object obj3 = quaternion2 * _1._0024vrBHiy;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
		object obj4 = obj2 * 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
		object obj6 = default;
		object obj5 = obj6 * 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
		object obj7 = obj2 * 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
		object obj9 = default;
		object obj8 = obj9 * 0;
		object obj10 = obj2 * _1._0024vrBHiy;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
		object obj11 = quaternion2 * 0;
		object obj12 = obj - obj3;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
		object obj13 = obj6 * 0;
		object obj14 = obj5 + obj4;
		object obj15 = obj9 * _1._0024vrBHiy;
		object obj16 = obj8 + obj7;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
		object obj17 = quaternion2 * 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
		object obj18 = quaternion2 * 0;
		object obj19 = obj11 + obj10;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
		object obj20 = obj6 * 0;
		object obj21 = obj6 * _1._0024vrBHiy;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
		object obj22 = obj9 * 0;
		object obj23 = obj12 - obj13;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
		object obj24 = obj9 * 0;
		object obj25 = obj15 + obj14;
		object obj26 = obj17 + obj16;
		object obj27 = obj19 + obj20;
		object obj28 = obj23 - obj22;
		object obj29 = obj25 - obj18;
		object obj30 = obj26 - obj21;
		Quaternion quaternion3 = (Quaternion)(obj27 - obj24);
		Quaternion quaternion4 = Quaternion.Internal_Inverse(in rotation2);
		object obj31 = obj28 * obj24;
		object obj32 = obj30 * obj27;
		gunPart.last = quaternion3;
		object obj33 = obj28 * obj27;
		object obj34 = quaternion3 * gunPart.last;
		object obj35 = obj29 * gunPart.last;
		object obj36 = obj30 * obj24;
		object obj37 = obj31 + obj32;
		object obj38 = quaternion3 * obj21;
		object obj39 = obj29 * obj21;
		object obj40 = obj33 - obj34;
		object obj41 = obj38 + obj37;
		object obj42 = obj40 - obj39;
		object obj43 = obj41 - obj35;
		object obj44 = obj42 - obj36;
		// not recovered: Method not found @3AE3E50
		object obj45 = obj43 + obj43;
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj46 = obj45 * 0;
		double num = (double)obj46 / 1135869952.0;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		double num2 = num * 1135869952.0;
		double num3 = (double)obj46 - num2;
		bool flag = num3 < 0.0;
		double num4 = 0.0;
		if (!flag)
		{
			bool flag2 = num3 > 1135869952.0;
			double num5 = 1135869952.0;
			if (!flag2)
			{
				bool flag3 = !(num3 > 1127481344.0);
				num5 = num3;
				num4 = num3;
				num2 = num3;
				if (flag3)
				{
					goto IL_0871;
				}
			}
			num4 = num5 + 3283353600.0;
			num2 = num5;
		}
		goto IL_0871;
		IL_0871:
		float num6 = (float)num4 / canWrist;
		float num7 = gunPart.turn + num6;
		bool flag4 = num7 < 0f;
		double num8 = 0.0;
		if (!flag4)
		{
			bool flag5 = !((double)num7 > 1.0);
			num8 = num7;
			num2 = 1.0;
			if (!flag5)
			{
				num8 = 1.0;
				num2 = 1.0;
			}
		}
		double num9 = (double)gunPart.most - num8;
		bool flag6 = num9 < 0.0;
		bool flag7 = num9 == 0.0;
		object obj47 = (double)gunPart.most ^ num8;
		object obj48 = (double)gunPart.most ^ num9;
		object obj49 = obj47 & obj48;
		bool flag8 = (nint)obj49 < 0;
		bool flag9 = flag6 == flag8;
		object obj50 = !flag7;
		object obj51 = flag9 & obj50;
		object obj52 = ~obj51;
		double num10 = ((obj52 != null) ? num8 : ((double)gunPart.most));
		gunPart.turn = (float)num8;
		gunPart.most = (float)num10;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj53 = 0;
		object obj54 = obj53;
		// not recovered: Unmanaged memory load: [v419 @ X0_v13+DC]
		double num11;
		if ((nint)0 != 0)
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num11 = num10;
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num11 = num10;
		}
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		bool flag10 = num11 == 9.0;
		float num12 = (float)num2;
		if (!flag10)
		{
			// not recovered: Unmanaged memory load: [A1DC64]
			num12 = 0f;
			int _4 = _1._0024hlTGix;
			// not recovered: Unmanaged memory load: [A1DB10]
			nint num13 = 0;
			// not recovered: Unmanaged memory load: [A1DC64]
			_0024HuNPDX(_4, num13, 0f);
		}
		_2._0024ULcJPC(_1: true, gunPart.turn);
		Vector3 vector = gunPart._0024bIXFxl(_2);
		GunHands gunHands = (GunHands)obj53;
		float num14 = (float)_1._0024qEJIHU - gunPart.turn;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
		float num15 = 0f - num12;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
		double num16 = 0.0 - num4;
		float num17 = num14 * num14;
		float num18 = num15 * num15;
		float num19 = num17 + num18;
		double num20 = num16 * num16;
		float num21 = (float)num20 + num19;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DB10]
		GunHands gunHands2;
		if (num21 > 0f)
		{
			float turn = gunPart.turn;
			// not recovered: Unmanaged memory load: [A1DDC8]
			bool flag11 = !(turn < 0f);
			gunHands2 = gunHands;
			if (!flag11)
			{
				goto IL_065f;
			}
		}
		else
		{
			bool flag12 = _0024PKkjdg;
			bool flag13 = !flag12;
			gunHands = (GunHands)flag12;
			if (!flag13)
			{
				_0024ZiSyfS(_3, _1._0024vrBHiy, (Vector3)gunPart.turn);
				gunHands = this;
			}
			if (!((double)gunPart.turn < 1.0) || (double)gunPart.turn < 1.0)
			{
				bool flag14 = gunPart.turn < 0f;
				object obj55 = !flag14;
				bool flag15 = gunPart.turn == 0f;
				object obj56 = !flag15;
				object obj57 = obj55 & obj56;
				if (obj57 != null)
				{
					return;
				}
				float most = gunPart.most;
				// not recovered: Unmanaged memory load: [A1DDC8]
				if (!(most > 0f))
				{
					return;
				}
				goto IL_065f;
			}
			// not recovered: Unmanaged memory load: [3CD6500]
			object _5 = 0;
			float turn2 = gunPart.turn;
			// not recovered: Unmanaged memory load: [A1D90C]
			_0024iiGCsC((string)_5, (Vector3)turn2, 0f);
			if (num11 == 9.0)
			{
			}
			int _6 = _1._0024hlTGix;
			// not recovered: Unmanaged memory load: [A1DF48]
			nint num22 = 0;
			// not recovered: Unmanaged memory load: [A1DFE0]
			_0024HuNPDX(_6, num22, 0f);
			int _7 = _2._0024YigsTH;
			// not recovered: Unmanaged memory load: [A1DF3C]
			nint num23 = 0;
			// not recovered: Unmanaged memory load: [A1DBBC]
			_0024HuNPDX(_7, num23, 0f);
			gunHands2 = (GunHands)_2._0024YigsTH;
		}
		gunHands2._0024JhNXSp(_1);
		return;
		IL_065f:
		gunHands._0024TlEkoU(_1);
	}

	[Token(Token = "0x6000E4E")]
	[Address(RVA = "0x19CA498", Offset = "0x19C6498", Length = "0x18C")]
	public static Transform _0024tCeRix(Transform _1)
	{
		// not recovered: Unmanaged memory load: [3CD65F0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD65D0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD65F8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD63B8]
		object obj4 = 0;
		// not recovered: Method not found @1FC30BC
		// not recovered: Method not found @1FC30BC
		UnityEngine.Object obj5 = default;
		UnityEngine.Object obj6 = default;
		if ((bool)obj5 && (bool)obj6)
		{
			// not recovered: Unmanaged memory load: [3CD65D8]
			object obj7 = 0;
			// not recovered: Method not found @1F3AE70
			GameObject gameObject = default;
			if ((object)gameObject != null)
			{
				// not recovered: Unmanaged memory load: [3CD6600]
				object obj8 = 0;
				// not recovered: Method not found @1E8AEEC
				Renderer renderer = default;
				if ((object)renderer != null)
				{
					renderer.sharedMaterial = (Material)obj6;
					renderer.shadowCastingMode = ShadowCastingMode.Off;
					return gameObject.transform;
				}
			}
			return (Transform)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6000E4F")]
	[Address(RVA = "0x19BACF0", Offset = "0x19B6CF0", Length = "0x4C8")]
	private void _0024nikPTM()
	{
		bool flag = _0024FWzkhM;
		_0024ZSYPRu obj = _0024vRUaeC;
		object obj2 = this + 664;
		if (_0024vRUaeC != null)
		{
			if (flag && ~(obj._0024xpHPVU ? 1u : 0u) == 0 && ~(obj._0024bAeakI ? 1u : 0u) != 0)
			{
				goto IL_00a2;
			}
			obj._0024pGJhbq = false;
			obj2 = 0;
			// not recovered: Method not found @1833880
		}
		if (flag)
		{
			goto IL_00a2;
		}
		if ((bool)_0024rMgyQk)
		{
			GameObject gameObject = _0024rMgyQk.gameObject;
			if (gameObject.activeSelf)
			{
				GameObject gameObject2 = _0024rMgyQk.gameObject;
				gameObject2.SetActive(value: false);
			}
		}
		return;
		IL_00a2:
		object obj3 = this + 672;
		bool flag2 = _0024rMgyQk;
		bool flag3 = !flag2;
		object obj4 = !flag3;
		if (obj4 == null)
		{
			Transform _ = base.transform;
			Transform transform = _0024tCeRix(_);
			obj3 = transform;
			// not recovered: Method not found @1833880
			if (!(UnityEngine.Object)obj3)
			{
				return;
			}
			GameObject gameObject3 = base.gameObject;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj5 = 0;
			// not recovered: Method not found @1E8AC94
			object obj6 = this + 680;
			AudioSource audioSource = default;
			_0024pdYuVU = audioSource;
			// not recovered: Method not found @1833880
			_0024pdYuVU.playOnAwake = false;
			((AudioSource)obj6).spatialBlend = 0f;
			Loudness._0024bXEbpR((AudioSource)obj6);
		}
		GameObject gameObject4 = ((Component)obj3).gameObject;
		bool activeSelf = gameObject4.activeSelf;
		bool flag4 = !activeSelf;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			GameObject gameObject5 = ((Component)obj3).gameObject;
			gameObject5.SetActive(value: true);
		}
		object obj8 = obj2;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [v230 @ X23_v5+128]
			Vector3 vector = (Quaternion)0 * (Vector3)0;
			// not recovered: Unmanaged memory load: [v230 @ X23_v5+104]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v230 @ X23_v5+128]
			Vector3 position = (Vector3)(num + 0);
			object obj9 = obj3;
			// not recovered: Unmanaged memory load: [v230 @ X23_v5+128]
			((Transform)obj9).SetPositionAndRotation(position, (Quaternion)0);
			// not recovered: Unmanaged memory load: [v230 @ X23_v5+2C]
			if ((nint)0 == 0)
			{
				return;
			}
			float unscaledTime = Time.unscaledTime;
			if (!(unscaledTime < _0024FUMKpk))
			{
				if (flag2)
				{
				}
				AudioClip audioClip = _0024lcpame;
				if ((bool)audioClip)
				{
					float unscaledTime2 = Time.unscaledTime;
					float num2 = unscaledTime2;
					// not recovered: Unmanaged memory load: [A1DF18]
					float num3 = num2 + 0f;
					_0024WKPJkU = num3;
					float unscaledTime3 = Time.unscaledTime;
					float num4 = unscaledTime3 + 2f;
					_0024FUMKpk = num4;
					AudioClip clip = _0024lcpame;
					AudioSource audioSource2 = _0024pdYuVU;
					// not recovered: Unmanaged memory load: [A1D800]
					audioSource2.PlayOneShot(clip, 0f);
					// not recovered: Unmanaged memory load: [v230 @ X23_v5+10]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [A1DD50]
					_0024HuNPDX((int)num5, num6, 0f);
				}
			}
		}
		else
		{
			Vector3 position2 = grenadePouch.position;
			Quaternion rotation = grenadePouch.rotation;
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [A1C808]
			object obj11 = default;
			object obj10 = obj11 * 0;
			float num7 = 0f * (float)obj11;
			object obj13 = default;
			object obj14 = default;
			object obj12 = obj13 * obj14;
			float num8 = (float)obj10 + num7;
			object obj15 = obj14 * obj13;
			float num9 = (float)obj15 + num8;
			Quaternion rotation2 = (Quaternion)(num9 - obj12);
			((Transform)obj3).SetPositionAndRotation((Vector3)0, rotation2);
		}
	}

	[Token(Token = "0x6000E50")]
	[Address(RVA = "0x19CA624", Offset = "0x19C6624", Length = "0x1D8")]
	public GunHands()
	{
		// not recovered: Unmanaged memory load: [3CD6608]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6610]
		object obj2 = 0;
		object obj3 = this + 264;
		// not recovered: Unmanaged memory load: [A1E560]
		grabRadius = 0f;
		// not recovered: Unmanaged memory load: [A1FFE0]
		pouchRadius = 0f;
		// not recovered: Unmanaged memory load: [A1FFF0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20000]
		_ = 0;
		// not recovered: Unmanaged memory load: [A21660]
		damping = 0f;
		// not recovered: Unmanaged memory load: [A1F620]
		magWellWidth = 0f;
		// not recovered: Unmanaged memory load: [A201D0]
		magClick = 0f;
		// not recovered: Unmanaged memory load: [A20010]
		kickRise = 0f;
		// not recovered: Unmanaged memory load: [A1E0C0]
		thumpUp = 0f;
		// not recovered: Unmanaged memory load: [A1F9C0]
		riseDamping = 0f;
		// not recovered: Unmanaged memory load: [A1E0D0]
		palmGap = 0f;
		maxShake = 45f;
		LayerMask layerMask = 1;
		blockLayers = layerMask;
		// not recovered: Unmanaged memory load: [A20340]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [A1D4C0]
		beltDrop = 0f;
		beltTurnSpeed = 10f;
		// not recovered: Unmanaged memory load: [A207F0]
		chestForward = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		_0024ZSYPRu[] array = default;
		hands = array;
		object obj4 = this + 280;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1F040]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1C550]
		rideReach = 0f;
		throwPower = 1.2f;
		// not recovered: Unmanaged memory load: [A1D428]
		hoverBuzz = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Gun[] array2 = default;
		holsters = array2;
		object obj5 = this + 464;
		// not recovered: Method not found @1833880
		object obj6 = obj3 + 276;
		// not recovered: Unmanaged memory load: [A21000]
		obj6 = 0;
		_0024XkOzto = -1;
		// not recovered: Unmanaged memory load: [A1CF78]
		_ = 0;
		// not recovered: Unmanaged memory load: [A21670]
		bellyOffset = (Vector3)0;
		bellyReach = 0.16f;
		partSnap = 0.1f;
		// not recovered: Unmanaged memory load: [A1C6E8]
		sightReach = 0f;
		base._002Ector();
	}

	[Token(Token = "0x6000E51")]
	[Address(RVA = "0x19CA7FC", Offset = "0x19C67FC", Length = "0x74")]
	static GunHands()
	{
		// not recovered: Unmanaged memory load: [3CD4F00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
	}
}
