using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Rendering;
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
			// not recovered: Unmanaged memory load: [3CD4C48]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (MatchFlow)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F68")]
		[Address(RVA = "0x19F7BAC", Offset = "0x19F3BAC", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C48]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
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
			return _0024oKmcUV;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F6A")]
		[Address(RVA = "0x19F7C1C", Offset = "0x19F3C1C", Length = "0x8")]
		private set
		{
			_0024oKmcUV = value;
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
			return _0024cKAtAM;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F6C")]
		[Address(RVA = "0x19F7C2C", Offset = "0x19F3C2C", Length = "0x8")]
		private set
		{
			_0024cKAtAM = value;
		}
	}

	[Token(Token = "0x1700020A")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6000F6F")]
		[Address(RVA = "0x19F7D60", Offset = "0x19F3D60", Length = "0x44")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4DD0]
			object permission = 0;
			return Permission.HasUserAuthorizedPermission((string)permission);
		}
	}

	[Token(Token = "0x1700020B")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000F7A")]
		[Address(RVA = "0x19F91E0", Offset = "0x19F51E0", Length = "0x6C")]
		get
		{
			if (Application.isEditor)
			{
				return true;
			}
			return Application.isFocused;
		}
	}

	[Token(Token = "0x6000F6D")]
	[Address(RVA = "0x19F7C34", Offset = "0x19F3C34", Length = "0x98")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C48]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[IteratorStateMachine(typeof(_0024dC))]
	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0x19F7CCC", Offset = "0x19F3CCC", Length = "0x6C")]
	private IEnumerator Start()
	{
		// not recovered: Unmanaged memory load: [3CD7308]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F70")]
	[Address(RVA = "0x19F7DA4", Offset = "0x19F3DA4", Length = "0x1FC")]
	public static void _0024gLLaQY(Action<bool> _1)
	{
		// not recovered: Unmanaged memory load: [3CD7310]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = _1;
		// not recovered: Method not found @1833880
		if (_0024rBVOZE)
		{
			object obj4 = obj3;
			if (obj3 == null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v117 @ X8_v15+40]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X8_v15+28]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X8_v15+18]
			object obj7 = 0;
			// not recovered: Indirect jump: v99 @ X3_v5 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CD7320]
		object obj8 = 0;
		PermissionCallbacks permissionCallbacks = new PermissionCallbacks();
		// not recovered: Unmanaged memory load: [3CD7318]
		object obj9 = 0;
		object obj10 = default;
		Action<System.__Canon> value = new Action<System.__Canon>(obj2, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CD7338]
		obj10 = 0;
		permissionCallbacks.PermissionGranted += (Action<string>)value;
		object obj11 = default;
		Action<System.__Canon> value2 = new Action<System.__Canon>(obj2, (IntPtr)obj11);
		// not recovered: Unmanaged memory load: [3CD7328]
		obj11 = 0;
		permissionCallbacks.PermissionDenied += (Action<string>)value2;
		object obj12 = default;
		Action<System.__Canon> value3 = new Action<System.__Canon>(obj2, (IntPtr)obj12);
		// not recovered: Unmanaged memory load: [3CD7330]
		obj12 = 0;
		permissionCallbacks.PermissionRequestDismissed += (Action<string>)value3;
		// not recovered: Unmanaged memory load: [3CD4DD0]
		object permission = 0;
		Permission.RequestUserPermission((string)permission, permissionCallbacks);
	}

	[Token(Token = "0x6000F71")]
	[Address(RVA = "0x19F7FA8", Offset = "0x19F3FA8", Length = "0x990")]
	public unsafe static void _0024yAPEjB()
	{
		// not recovered: Unmanaged memory load: [3CD4DD0]
		object permission = 0;
		bool flag = Permission.ShouldShowRequestPermissionRationale((string)permission);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F18]
		object obj2 = 0;
		object className = default;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass((string)className);
		// not recovered: Unmanaged memory load: [3CD4F88]
		className = 0;
		string text = (string)className;
		bool flag3 = androidJavaClass == null;
		AndroidJavaObject androidJavaObject = null;
		object obj3 = 0;
		AndroidJavaClass androidJavaClass2 = null;
		AndroidJavaObject androidJavaObject2 = null;
		object[] array = null;
		AndroidJavaClass androidJavaClass3;
		string text5 = default;
		object obj13 = default;
		IndexOutOfRangeException ex4 = default;
		object obj14 = default;
		OutOfMemoryException ex5 = default;
		object obj15;
		OutOfMemoryException ex6;
		AndroidJavaObject androidJavaObject3;
		object obj25;
		IndexOutOfRangeException ex10;
		object obj26;
		object obj18;
		OutOfMemoryException ex7;
		object obj19;
		object obj17;
		object obj9;
		object obj11;
		string text3;
		object obj8;
		IndexOutOfRangeException ex;
		object obj10;
		OutOfMemoryException ex2;
		object obj12;
		OutOfMemoryException ex3;
		object[] array3;
		string text4;
		ArgumentNullException ex9 = default;
		string text7;
		ArgumentNullException ex8 = default;
		string text6;
		ArgumentNullException ex11 = default;
		string text8;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [3CD4FD8]
			object fieldName = 0;
			// not recovered: Unmanaged memory load: [3CD4F40]
			object obj4 = 0;
			System.__Canon _Canon = androidJavaClass.GetStatic<System.__Canon>((string)fieldName);
			object className2 = default;
			androidJavaClass3 = new AndroidJavaClass((string)className2);
			// not recovered: Unmanaged memory load: [3CD7378]
			className2 = 0;
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj5 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string identifier = Application.identifier;
			// not recovered: Unmanaged memory load: [3CD7358]
			object obj6 = 0;
			string text2 = (string)obj6 + identifier;
			object[] array2 = default;
			bool flag4 = array2 == null;
			text = identifier;
			if (!flag4)
			{
				bool flag5 = text2 == null;
				text = identifier;
				if (!flag5)
				{
					nint num = (nint)array2;
					// not recovered: Unmanaged memory load: [v862 @ X8_v114 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					object obj7 = default;
					bool flag6 = obj7 == null;
					androidJavaObject = null;
					obj3 = 0;
					text3 = text2;
					obj8 = 0;
					ex = null;
					obj9 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj10 = 0;
					ex2 = null;
					obj11 = (object)(&androidJavaObject2);
					obj12 = 0;
					ex3 = null;
					array3 = null;
					// not recovered: Unmanaged memory load: [v862 @ X8_v114 (Il2CppClass<System.Object[]>)+40]
					text4 = (string)0;
					if (flag6)
					{
						goto IL_15bb;
					}
				}
				bool flag7 = array2.Length == 0;
				androidJavaObject = null;
				obj3 = 0;
				text5 = text2;
				obj13 = 0;
				ex4 = null;
				obj9 = (object)(&androidJavaClass2);
				androidJavaClass2 = androidJavaClass3;
				obj14 = 0;
				ex5 = null;
				obj11 = (object)(&androidJavaObject2);
				obj15 = 0;
				ex6 = null;
				array = null;
				if (flag7)
				{
					goto IL_14e4;
				}
				object obj16 = array2 + 32;
				obj16 = text2;
				// not recovered: Method not found @1833880
				bool flag8 = androidJavaClass3 == null;
				text5 = text2;
				text = text2;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [3CD7360]
					object methodName = 0;
					// not recovered: Unmanaged memory load: [3CD7340]
					obj4 = 0;
					obj17 = obj4;
					System.__Canon _Canon2 = androidJavaClass3.CallStatic<System.__Canon>((string)methodName, array2);
					// not recovered: Unknown call target operand: "SzArrayNew"
					object[] array4 = default;
					bool flag9 = array4 == null;
					androidJavaObject = null;
					obj18 = 0;
					ex7 = null;
					obj19 = (object)(&obj3);
					text5 = text2;
					obj13 = 0;
					ex4 = null;
					obj9 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj14 = 0;
					ex5 = null;
					obj11 = (object)(&androidJavaObject2);
					obj15 = 0;
					ex6 = null;
					array = array2;
					text = (string)2;
					if (flag9)
					{
						goto IL_1501;
					}
					// not recovered: Unmanaged memory load: [3CD7368]
					object obj20 = 0;
					bool flag10 = obj20 == null;
					text = (string)2;
					if (!flag10)
					{
						nint num2 = (nint)array4;
						// not recovered: Unmanaged memory load: [v1220 @ X8_v113 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag11 = ex8 == null;
						androidJavaObject = null;
						obj18 = 0;
						ex7 = null;
						obj19 = (object)(&obj3);
						text3 = text2;
						obj8 = 0;
						ex = null;
						obj9 = (object)(&androidJavaClass2);
						androidJavaClass2 = androidJavaClass3;
						obj10 = 0;
						ex2 = null;
						obj11 = (object)(&androidJavaObject2);
						obj12 = 0;
						ex3 = null;
						array3 = array2;
						// not recovered: Unmanaged memory load: [v1220 @ X8_v113 (Il2CppClass<System.Object[]>)+40]
						text6 = (string)0;
						if (flag11)
						{
							goto IL_15d8;
						}
					}
					bool flag12 = array4.Length == 0;
					androidJavaObject = null;
					obj18 = 0;
					ex7 = null;
					obj19 = (object)(&obj3);
					text5 = text2;
					obj13 = 0;
					ex4 = null;
					obj9 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj14 = 0;
					ex5 = null;
					obj11 = (object)(&androidJavaObject2);
					obj15 = 0;
					ex6 = null;
					array = array2;
					if (flag12)
					{
						goto IL_150f;
					}
					text = (string)obj20;
					object obj21 = array4 + 32;
					obj21 = obj20;
					// not recovered: Method not found @1833880
					if (obj3 != null)
					{
						nint num3 = (nint)array4;
						// not recovered: Unmanaged memory load: [v1372 @ X8_v112 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag13 = ex9 == null;
						androidJavaObject = null;
						obj18 = 0;
						ex7 = null;
						obj19 = (object)(&obj3);
						text3 = text2;
						obj8 = 0;
						ex = null;
						obj9 = (object)(&androidJavaClass2);
						androidJavaClass2 = androidJavaClass3;
						obj10 = 0;
						ex2 = null;
						obj11 = (object)(&androidJavaObject2);
						obj12 = 0;
						ex3 = null;
						array3 = array2;
						// not recovered: Unmanaged memory load: [v1372 @ X8_v112 (Il2CppClass<System.Object[]>)+40]
						text7 = (string)0;
						if (flag13)
						{
							goto IL_15f5;
						}
					}
					object obj22 = array4.Length & 0xFFFFFFFEL;
					bool flag14 = obj22 == null;
					androidJavaObject = null;
					obj18 = 0;
					ex7 = null;
					obj19 = (object)(&obj3);
					text5 = text2;
					obj13 = 0;
					ex4 = null;
					obj9 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj14 = 0;
					ex5 = null;
					obj11 = (object)(&androidJavaObject2);
					obj15 = 0;
					ex6 = null;
					array = array2;
					if (!flag14)
					{
						object obj23 = array4 + 40;
						obj23 = obj3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD7348]
						object obj24 = 0;
						object className3 = default;
						androidJavaObject3 = new AndroidJavaObject((string)className3, array4);
						// not recovered: Unmanaged memory load: [3CD7370]
						className3 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object[] array5 = default;
						bool flag15 = array5 == null;
						obj25 = 0;
						ex10 = null;
						obj26 = (object)(&androidJavaObject);
						androidJavaObject = androidJavaObject3;
						obj18 = 0;
						ex7 = null;
						obj19 = (object)(&obj3);
						obj17 = 0;
						text5 = text2;
						array = array4;
						text = (string)1;
						if (!flag15)
						{
							bool flag16 = androidJavaObject3 == null;
							text = (string)1;
							if (!flag16)
							{
								nint num4 = (nint)array5;
								// not recovered: Unmanaged memory load: [v1406 @ X8_v111 (Il2CppClass<System.Object[]>)+40]
								text = (string)0;
								// not recovered: Method not found @1833984
								bool flag17 = ex11 == null;
								obj25 = 0;
								ex10 = null;
								obj26 = (object)(&androidJavaObject);
								androidJavaObject = androidJavaObject3;
								obj18 = 0;
								ex7 = null;
								obj19 = (object)(&obj3);
								obj17 = 0;
								text3 = (string)(object)androidJavaObject3;
								obj8 = 0;
								ex = null;
								obj9 = (object)(&androidJavaClass2);
								androidJavaClass2 = androidJavaClass3;
								obj10 = 0;
								ex2 = null;
								obj11 = (object)(&androidJavaObject2);
								obj12 = 0;
								ex3 = null;
								array3 = array4;
								// not recovered: Unmanaged memory load: [v1406 @ X8_v111 (Il2CppClass<System.Object[]>)+40]
								text8 = (string)0;
								if (flag17)
								{
									goto IL_1612;
								}
							}
							bool flag18 = array5.Length == 0;
							obj25 = 0;
							ex10 = null;
							obj26 = (object)(&androidJavaObject);
							androidJavaObject = androidJavaObject3;
							obj18 = 0;
							ex7 = null;
							obj19 = (object)(&obj3);
							obj17 = 0;
							text5 = (string)(object)androidJavaObject3;
							obj13 = 0;
							ex4 = null;
							obj9 = (object)(&androidJavaClass2);
							androidJavaClass2 = androidJavaClass3;
							obj14 = 0;
							ex5 = null;
							obj11 = (object)(&androidJavaObject2);
							obj15 = 0;
							ex6 = null;
							array = array4;
							if (flag18)
							{
								goto IL_1556;
							}
							object obj27 = array5 + 32;
							obj27 = androidJavaObject3;
							// not recovered: Method not found @1833880
							bool flag19 = androidJavaObject2 == null;
							obj25 = 0;
							ex10 = null;
							obj26 = (object)(&androidJavaObject);
							androidJavaObject = androidJavaObject3;
							obj18 = 0;
							ex7 = null;
							obj19 = (object)(&obj3);
							obj17 = 0;
							text5 = (string)(object)androidJavaObject3;
							array = array4;
							text = (string)(object)androidJavaObject3;
							if (!flag19)
							{
								// not recovered: Unmanaged memory load: [3CD7350]
								object obj28 = 0;
								text = (string)obj28;
								androidJavaObject2.Call((string)obj28, array5);
								object obj29 = (object)(&androidJavaObject);
								object obj30 = obj29;
								bool flag20 = obj29 == null;
								array = array5;
								if (flag20)
								{
									goto IL_1b08;
								}
								object obj31 = obj30;
								// not recovered: Unmanaged memory load: [3CD4D08]
								object obj32 = 0;
								// not recovered: Unmanaged memory load: [v1779 @ X8_v107+126]
								obj4 = 0;
								// not recovered: Unmanaged memory load: [v1779 @ X8_v107+126]
								if ((nint)0 == 0)
								{
									goto IL_0b1b;
								}
								// not recovered: Unmanaged memory load: [v1779 @ X8_v107+90]
								object obj33 = (nint)0 + (nint)8;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1910 @ X10_v67-8]
									object obj34 = 0;
									// not recovered: Unmanaged memory load: [v1910 @ X10_v67-8]
									if (0 == (nint)obj32)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v1779 @ X8_v107+126]
									obj4 = -1;
									obj32 = obj33 + 16;
									bool flag21 = (nint)obj4 != 1;
									obj33 = obj32;
									if (flag21)
									{
										continue;
									}
									goto IL_0b1b;
								}
								obj4 = obj33;
								object obj35 = obj31 + obj33;
								object obj36 = obj35 + 304;
								obj32 = obj33;
								array = array5;
								goto IL_1bc8;
							}
						}
						goto IL_1446;
					}
					goto IL_153a;
				}
			}
			NullReferenceException ex12 = new NullReferenceException();
			androidJavaObject = null;
			obj3 = 0;
			array = null;
			goto IL_1446;
		}
		goto IL_1480;
		IL_1612:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex13 = new ArgumentNullException();
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		string text9 = null;
		ArgumentNullException ex14 = ex13;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1bc8:
		// not recovered: Unmanaged memory load: [v1960 @ X0_v181+8]
		text = (string)0;
		// not recovered: Indirect call: [v1960 @ X0_v181] (should have been resolved before IL gen)
		goto IL_1b08;
		IL_1b08:
		obj25 = 0;
		ex10 = null;
		obj26 = (object)(&androidJavaObject);
		androidJavaObject = androidJavaObject3;
		obj18 = 0;
		ex7 = null;
		obj19 = (object)(&obj3);
		obj17 = 0;
		text5 = (string)(object)androidJavaObject3;
		obj13 = 0;
		ex4 = null;
		obj9 = (object)(&androidJavaClass2);
		androidJavaClass2 = androidJavaClass3;
		obj14 = 0;
		ex5 = null;
		obj11 = (object)(&androidJavaObject2);
		obj15 = 0;
		ex6 = null;
		goto IL_1548;
		IL_1480:
		NullReferenceException ex15 = new NullReferenceException();
		obj15 = 0;
		ex6 = null;
		OutOfMemoryException ex16 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		OutOfMemoryException ex17 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		OutOfMemoryException ex18 = new OutOfMemoryException();
		goto IL_14e4;
		IL_1446:
		NullReferenceException ex19 = new NullReferenceException();
		obj13 = 0;
		ex4 = null;
		obj9 = (object)(&androidJavaClass2);
		obj14 = 0;
		ex5 = null;
		obj11 = (object)(&androidJavaObject2);
		goto IL_1480;
		IL_14e4:
		IndexOutOfRangeException ex20 = new IndexOutOfRangeException();
		// not recovered: Method not found @186C100
		goto IL_1501;
		IL_0b1b:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_1bc8;
		IL_1501:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_150f;
		IL_150f:
		IndexOutOfRangeException ex22 = new IndexOutOfRangeException();
		OutOfMemoryException ex23 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_153a;
		IL_1548:
		OutOfMemoryException ex24 = new OutOfMemoryException();
		goto IL_1556;
		IL_153a:
		IndexOutOfRangeException ex25 = new IndexOutOfRangeException();
		goto IL_1548;
		IL_1556:
		IndexOutOfRangeException ex26 = new IndexOutOfRangeException();
		// not recovered: Method not found @186C100
		text3 = text5;
		obj8 = obj13;
		ex = ex4;
		obj10 = obj14;
		ex2 = ex5;
		obj12 = obj15;
		ex3 = ex6;
		array3 = array;
		text4 = text;
		goto IL_15bb;
		IL_15d8:
		// not recovered: Method not found @1833D8C
		ex9 = new ArgumentNullException();
		text7 = null;
		goto IL_15f5;
		IL_15bb:
		// not recovered: Method not found @1833D8C
		ex8 = new ArgumentNullException();
		text6 = null;
		goto IL_15d8;
		IL_15f5:
		// not recovered: Method not found @1833D8C
		ex11 = new ArgumentNullException();
		text8 = null;
		goto IL_1612;
	}

	[IteratorStateMachine(typeof(_0024Yc))]
	[Token(Token = "0x6000F72")]
	[Address(RVA = "0x19F8938", Offset = "0x19F4938", Length = "0x6C")]
	private IEnumerator _0024Ylxemz()
	{
		// not recovered: Unmanaged memory load: [3CD7388]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F73")]
	[Address(RVA = "0x19F89CC", Offset = "0x19F49CC", Length = "0x1AC")]
	private unsafe void _0024aToWMR()
	{
		// not recovered: Unmanaged memory load: [3CD7390]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD73A8]
		object obj2 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = obj2;
		// not recovered: Method not found @1FEE328
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj4 = default;
		object obj5 = default;
		NullReferenceException ex;
		NullReferenceException ex2;
		if (list != null)
		{
			List<System.__Canon>.Enumerator enumerator = list.GetEnumerator();
			if (!enumerator2.MoveNext())
			{
				// not recovered: Method not found @277284C
				obj4 = 0;
				obj5 = 0;
				ex = (NullReferenceException)(&enumerator2);
				obj3 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00a8;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj4 = 0;
			obj5 = 0;
			obj3 = 0;
		}
		ex2 = new NullReferenceException();
		ex = (NullReferenceException)(&enumerator2);
		goto IL_0111;
		IL_0111:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex4;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			obj6 = obj5;
		}
		else
		{
			bool flag = (nint)obj3 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag)
			{
				goto IL_0266;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj5 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag2 = obj6 == null;
		obj3 = 0;
		ex2 = ex;
		if (flag2)
		{
			goto IL_00a8;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj3 = 0;
		ex4 = ex6;
		goto IL_0266;
		IL_0266:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00a8:
		bool flag3 = obj4 == null;
		object obj8 = !flag3;
		if (obj8 == null)
		{
			return;
		}
		goto IL_0111;
	}

	[Token(Token = "0x6000F74")]
	[Address(RVA = "0x19F8B78", Offset = "0x19F4B78", Length = "0x178")]
	private void _0024rJZYcz()
	{
		if ((bool)music)
		{
			GameObject gameObject = base.gameObject;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj = 0;
			// not recovered: Method not found @1E8AC94
			AudioSource audioSource = default;
			_0024oSDJOG = audioSource;
			object obj2 = this + 320;
			// not recovered: Method not found @1833880
			_0024oSDJOG.clip = music;
			_0024oSDJOG.loop = true;
			_0024oSDJOG.playOnAwake = false;
			_0024oSDJOG.spatialBlend = 0f;
			_0024oSDJOG.bypassListenerEffects = true;
			_0024oSDJOG.bypassReverbZones = true;
			_0024oSDJOG.priority = 0;
			_0024oSDJOG.volume = 0f;
			_0024oSDJOG.Play();
			float num = musicFadeIn;
			float num2 = musicFadeIn;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (num2 < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DBB4]
				num = 0f;
			}
			_0024LbsdCn = musicVolume;
			float num3 = musicVolume / num;
			_0024FUPQtM = num3;
		}
	}

	[Token(Token = "0x6000F75")]
	[Address(RVA = "0x19F8CF0", Offset = "0x19F4CF0", Length = "0x130")]
	private void _0024OVCubu()
	{
		if (!_0024oSDJOG)
		{
			return;
		}
		float volume = _0024oSDJOG.volume;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float num = _0024LbsdCn - volume;
		float num2 = _0024FUPQtM * unscaledDeltaTime;
		float num3 = _0024FUPQtM * unscaledDeltaTime;
		float num4 = 0f - num3;
		bool flag = num < 0f;
		object obj = num ^ num;
		object obj2 = num & obj;
		bool flag2 = (nint)obj2 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag3 = flag == flag2;
		object obj3 = !flag3;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num4 = num2;
		}
		bool flag4 = num < num2;
		object obj5 = !flag4;
		float num5 = num - num2;
		bool flag5 = num5 == 0f;
		float volume2 = volume + num4;
		object obj6 = !flag5;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		if (obj8 != null)
		{
			volume2 = _0024LbsdCn;
		}
		_0024oSDJOG.volume = volume2;
		bool flag6 = _0024LbsdCn < 0f;
		object obj9 = !flag6;
		bool flag7 = _0024LbsdCn == 0f;
		object obj10 = !flag7;
		object obj11 = obj9 & obj10;
		if (obj11 == null)
		{
			float volume3 = _0024oSDJOG.volume;
			bool flag8 = volume3 < 0f;
			object obj12 = !flag8;
			bool flag9 = volume3 == 0f;
			object obj13 = ~obj12;
			object obj14 = obj13 | flag9;
			if (obj14 != null)
			{
				_0024oSDJOG.Stop();
				UnityEngine.Object.Destroy(_0024oSDJOG);
				object obj15 = this + 320;
				_0024oSDJOG = null;
				// not recovered: Method not found @1833880
			}
		}
	}

	[Token(Token = "0x6000F76")]
	[Address(RVA = "0x19F8E20", Offset = "0x19F4E20", Length = "0xA0")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD73B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD73B8]
		object obj2 = 0;
		Application.LowMemoryCallback value = new Application.LowMemoryCallback(null, (IntPtr)obj2);
		Application.lowMemory += value;
	}

	[Token(Token = "0x6000F77")]
	[Address(RVA = "0x19F8EC0", Offset = "0x19F4EC0", Length = "0xA0")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD73B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD73B8]
		object obj2 = 0;
		Application.LowMemoryCallback value = new Application.LowMemoryCallback(null, (IntPtr)obj2);
		Application.lowMemory -= value;
	}

	[Token(Token = "0x6000F78")]
	[Address(RVA = "0x19F8F60", Offset = "0x19F4F60", Length = "0x114")]
	private static void _0024prQSzu()
	{
		// not recovered: Unmanaged memory load: [3CD4B80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+100]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+18]
		int num = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+18]
		if ((nint)0 >= (nint)1)
		{
			object obj5 = 0;
			do
			{
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v172 @ X8_v9+98]
				object obj7 = 0;
				num--;
				// not recovered: Unmanaged memory load: [v119 @ X8_v10+100]
				System.__Canon _Canon = ((List<System.__Canon>)0)[num];
				bool flag = obj5 == null;
				object obj8 = !flag;
				if (obj8 == null)
				{
					obj5 = 1;
				}
				if ((bool)(UnityEngine.Object)(object)_Canon)
				{
					object obj9 = obj;
					// not recovered: Unmanaged memory load: [v212 @ X8_v13+98]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [v120 @ X8_v14+100]
					System.__Canon _Canon2 = ((List<System.__Canon>)0)[num];
					GameObject obj11 = ((Component)(object)_Canon2).gameObject;
					UnityEngine.Object.Destroy(obj11);
				}
			}
			while (num > 0);
		}
		AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
	}

	[Token(Token = "0x6000F79")]
	[Address(RVA = "0x19F9074", Offset = "0x19F5074", Length = "0x16C")]
	private unsafe void OnDestroy()
	{
		object obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (_0024fzjsan != null)
		{
			// not recovered: Unmanaged memory load: [3CD73C0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD73C8]
			object obj2 = 0;
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024fzjsan).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
			}
			// not recovered: Method not found @277284C
			obj3 = 0;
			obj4 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_009a;
		}
		ex2 = new NullReferenceException();
		goto IL_00d2;
		IL_009a:
		bool flag = obj3 == null;
		object obj5 = !flag;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00d2;
		IL_021f:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00d2:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			obj6 = obj4;
		}
		else
		{
			bool flag2 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_021f;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj6 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag3)
		{
			goto IL_009a;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_021f;
	}

	[Token(Token = "0x6000F7B")]
	[Address(RVA = "0x19F924C", Offset = "0x19F524C", Length = "0xC")]
	private void _0024LCJBwz(XRInputSubsystem _1)
	{
		_0024YsWynl = true;
	}

	[Token(Token = "0x6000F7C")]
	[Address(RVA = "0x19F9258", Offset = "0x19F5258", Length = "0x10")]
	private void OnApplicationFocus(bool _1)
	{
		if (_1)
		{
			_0024YsWynl = true;
		}
	}

	[Token(Token = "0x6000F7D")]
	[Address(RVA = "0x19F9268", Offset = "0x19F5268", Length = "0x10")]
	private void OnApplicationPause(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		if (obj == null)
		{
			_0024YsWynl = true;
		}
	}

	[Token(Token = "0x6000F7E")]
	[Address(RVA = "0x19F9278", Offset = "0x19F5278", Length = "0xE0")]
	private static bool _0024FpwTeG()
	{
		if (XRSettings.isDeviceActive)
		{
			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
			InputDevice inputDevice = default;
			bool isValid = inputDevice.isValid;
			bool flag = !isValid;
			object obj = !flag;
			inputDevice = deviceAtXRNode;
			if (obj == null)
			{
				InputDevice deviceAtXRNode2 = InputDevices.GetDeviceAtXRNode(XRNode.Head);
				inputDevice = deviceAtXRNode2;
			}
			if (inputDevice.isValid)
			{
				// not recovered: Unmanaged memory load: [3CD4B50]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v121 @ X0_v15+98]
				object obj4 = 0;
				bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)obj4, out var value);
				object obj5 = !flag2;
				object obj6 = 1 & obj5;
				object obj7 = value | obj6;
				bool flag3 = obj7 == null;
				return !flag3;
			}
			return false;
		}
		return true;
	}

	[IteratorStateMachine(typeof(_0024eC))]
	[Token(Token = "0x6000F7F")]
	[Address(RVA = "0x19F9358", Offset = "0x19F5358", Length = "0x58")]
	private IEnumerator _0024tRPYlc()
	{
		// not recovered: Unmanaged memory load: [3CD73D0]
		object obj = 0;
		object result = new object();
		_ = 0;
		return (IEnumerator)result;
	}

	[IteratorStateMachine(typeof(_0024DC))]
	[Token(Token = "0x6000F80")]
	[Address(RVA = "0x19F93D8", Offset = "0x19F53D8", Length = "0x6C")]
	private IEnumerator _0024BkGhMQ()
	{
		// not recovered: Unmanaged memory load: [3CD73D8]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F81")]
	[Address(RVA = "0x19F946C", Offset = "0x19F546C", Length = "0x10C")]
	private void _0024jDGlar()
	{
		_0024YsWynl = false;
		bool flag = standPoint;
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 40;
		}
		else
		{
			object obj3 = 32;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v62 @ X8_v5]
		_0024KRDFKO((Transform)0);
		_0024ICrXBV();
		if ((bool)_0024OMVCfT)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v97 @ X8_v11+98]
			object obj6 = 0;
			_0024OMVCfT.linearVelocity = (Vector3)obj6;
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v118 @ X8_v13+98]
			object obj8 = 0;
			_0024OMVCfT.angularVelocity = (Vector3)obj8;
		}
		_0024oAPMFi._0024bCaRTc();
	}

	[Token(Token = "0x6000F82")]
	[Address(RVA = "0x19F97BC", Offset = "0x19F57BC", Length = "0x1DC")]
	private bool _0024qmIsJu()
	{
		Camera main = Camera.main;
		bool flag = standPoint;
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 40;
		}
		else
		{
			object obj3 = 32;
		}
		bool result;
		if ((bool)main)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v75 @ X8_v5]
			if ((bool)(UnityEngine.Object)0)
			{
				if ((object)main != null)
				{
					Transform transform = main.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v75 @ X8_v5]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v75 @ X8_v5]
							Vector3 position2 = ((Transform)0).position;
							object obj5 = default;
							object obj4 = obj5 - obj5;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
							float num = seatHeight;
							// not recovered: Unmanaged memory load: [A1DE08]
							if (num > 0f)
							{
								float deltaTime = Time.deltaTime;
								float num2 = (_0024mxKqLx += deltaTime);
								bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)2.5);
								result = true;
								if (!flag3)
								{
									// not recovered: Unmanaged memory load: [A1D994]
									if (!(num2 > 0f))
									{
										goto IL_0231;
									}
									result = true;
								}
							}
							else
							{
								_0024mxKqLx = 0f;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)2.5))
								{
									goto IL_0231;
								}
								result = true;
							}
							goto IL_033b;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}
		result = false;
		goto IL_033b;
		IL_0231:
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		double num3 = (double)seatHeight - 2.0;
		bool flag4 = num3 < 0.0;
		bool flag5 = num3 == 0.0;
		object obj6 = (double)seatHeight ^ 2.0;
		object obj7 = (double)seatHeight ^ num3;
		object obj8 = obj6 & obj7;
		bool flag6 = (nint)obj8 < 0;
		bool flag7 = flag4 == flag6;
		object obj9 = !flag5;
		bool flag8 = (byte)((flag7 & obj9) ? 1 : 0) != 0;
		result = flag8;
		goto IL_033b;
		IL_033b:
		return result;
	}

	[Token(Token = "0x6000F83")]
	[Address(RVA = "0x19F9998", Offset = "0x19F5998", Length = "0x134")]
	private void _0024xvkztg(bool _1)
	{
		if ((bool)sun)
		{
			object obj = !_1;
			bool flag = (byte)(1 & obj) != 0;
			sun.enabled = flag;
		}
		bool flag2 = _0024ZxhPXT;
		if (_1)
		{
			bool flag3 = !flag2;
			object obj2 = !flag3;
			if (obj2 == null && (bool)standPoint)
			{
				GameObject gameObject = base.gameObject;
				// not recovered: Unmanaged memory load: [3CD73E8]
				object obj3 = 0;
				// not recovered: Method not found @1E8AC94
				FloorRest floorRest = default;
				_0024ZxhPXT = floorRest;
				object obj4 = this + 344;
				// not recovered: Method not found @1833880
				FloorRest floorRest2 = _0024ZxhPXT;
				Vector3 position = standPoint.position;
				object obj5 = default;
				float num = (float)obj5;
				// not recovered: Unmanaged memory load: [A1E014]
				float floor = num + 0f;
				floorRest2.floor = floor;
			}
		}
		else if (flag2)
		{
			UnityEngine.Object.Destroy(_0024ZxhPXT);
		}
	}

	[Token(Token = "0x6000F84")]
	[Address(RVA = "0x19F9ACC", Offset = "0x19F5ACC", Length = "0x1E0")]
	private void _0024rABUmC()
	{
		Light[] array = spots;
		if (spots == null)
		{
			return;
		}
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			if ((nint)obj2 >= array.Length)
			{
				return;
			}
			float[] array2 = _0024oIqFVX;
			if ((nint)obj2 >= array2.Length)
			{
				return;
			}
			bool flag = (nint)obj2 < array2.Length;
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			bool flag2 = (nint)obj2 == _0024xEzOEk;
			double num = 1.0;
			if (!flag2)
			{
				bool flag3 = (nint)obj2 == _0024dIlSQi;
				num = 1.0;
				if (!flag3)
				{
					num = (_0024yfyhXf ? 1.0 : 0.0);
				}
			}
			object obj4 = (object)array2 + obj2;
			float deltaTime = Time.deltaTime;
			bool flag4 = (nint)obj2 < array2.Length;
			object obj5 = !flag4;
			if (obj5 != null)
			{
				break;
			}
			double num2 = num;
			// not recovered: Unmanaged memory load: [v65 @ X24_v6+20]
			double num3 = num2 - 0.0;
			float num4 = deltaTime * 5f;
			float num5 = deltaTime * 5f;
			float num6 = 0f - num5;
			bool flag5 = num3 < 0.0;
			object obj6 = num3 ^ num3;
			object obj7 = num3 & obj6;
			bool flag6 = (nint)obj7 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag7 = flag5 == flag6;
			object obj8 = !flag7;
			object obj9 = ~obj8;
			if (obj9 != null)
			{
				num6 = num4;
			}
			bool flag8 = num3 < (double)num4;
			object obj10 = !flag8;
			double num7 = num3 - (double)num4;
			bool flag9 = num7 == 0.0;
			// not recovered: Unmanaged memory load: [v65 @ X24_v6+20]
			float num8 = 0f + num6;
			object obj11 = !flag9;
			object obj12 = obj10 & obj11;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				double num9 = num8;
			}
			else
			{
				double num9 = num;
			}
			Light[] array3 = spots;
			bool flag10 = (nint)obj2 < array3.Length;
			object obj14 = !flag10;
			if (obj14 != null)
			{
				break;
			}
			object obj15 = (object)array3 + obj2;
			bool flag11 = obj == null;
			object obj16 = !flag11;
			if (obj16 == null)
			{
				obj = 1;
			}
			// not recovered: Unmanaged memory load: [v419 @ X8_v14+20]
			if ((bool)(UnityEngine.Object)0)
			{
				Light[] array4 = spots;
				bool flag12 = (nint)obj2 < array4.Length;
				object obj17 = !flag12;
				if (obj17 != null)
				{
					break;
				}
				float[] array5 = _0024oIqFVX;
				bool flag13 = (nint)obj2 < array5.Length;
				object obj18 = !flag13;
				if (obj18 != null)
				{
					break;
				}
				object obj19 = (object)array5 + obj2;
				// not recovered: Unmanaged memory load: [v252 @ X9_v9+20]
				bool flag14 = (nint)0 < (nint)0;
				double num10 = 0.0;
				if (!flag14)
				{
					// not recovered: Unmanaged memory load: [v252 @ X9_v9+20]
					bool flag15 = !(0.0 > 1.0);
					// not recovered: Unmanaged memory load: [v252 @ X9_v9+20]
					num10 = 0.0;
					if (!flag15)
					{
						num10 = 1.0;
					}
				}
				object obj20 = (object)array4 + obj2;
				// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+94]
				object obj21 = 0 - spotPower;
				double num11 = (double)obj21 * num10;
				float intensity = (float)spotPower + (float)num11;
				// not recovered: Unmanaged memory load: [v320 @ X8_v19+20]
				((Light)0).intensity = intensity;
			}
			array = spots;
			obj2++;
			bool flag16 = spots == null;
			object obj22 = !flag16;
			if (obj22 == null)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000F85")]
	[Address(RVA = "0x19F9664", Offset = "0x19F5664", Length = "0x158")]
	private void _0024ICrXBV()
	{
		_0024mxKqLx = 0f;
		Camera main = Camera.main;
		bool flag = standPoint;
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 40;
		}
		else
		{
			object obj3 = 32;
		}
		if ((bool)main)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v75 @ X8_v5]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v150 @ X8_v9+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (MatchFlow)+v75 @ X8_v5]
				Vector3 position = ((Transform)0).position;
				Transform transform = main.transform;
				Vector3 position2 = transform.position;
				object obj7 = default;
				float num = (float)obj7 + seatHeight;
				float num2 = num - (float)obj7;
				// not recovered: Unmanaged memory load: [v135 @ X8_v10+18]
				Vector3 _ = (Vector3)(0 * num2);
				_0024ttkkCp._0024YsWynl(_);
			}
		}
	}

	[IteratorStateMachine(typeof(_0024bC))]
	[Token(Token = "0x6000F86")]
	[Address(RVA = "0x19F9CAC", Offset = "0x19F5CAC", Length = "0x6C")]
	private IEnumerator _0024boLtui()
	{
		// not recovered: Unmanaged memory load: [3CD73F0]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F87")]
	[Address(RVA = "0x19F9D40", Offset = "0x19F5D40", Length = "0x4AC")]
	private GameObject _0024PZRvGx(GameObject _1, Transform _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD73F8]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform2;
		Transform transform3;
		Transform transform4;
		object obj5 = default;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD50B8]
				object _3 = 0;
				// not recovered: Unmanaged memory load: [3CD6008]
				object _4 = 0;
				// not recovered: Unmanaged memory load: [3CD6000]
				object _5 = 0;
				transform.SetParent(_2, worldPositionStays: false);
				Transform _6 = gameObject.transform;
				transform2 = _0024ybpOkR(_6, (string)_3, (Vector3)0);
				Transform _7 = gameObject.transform;
				// not recovered: Unmanaged memory load: [A1DB64]
				transform3 = _0024ybpOkR(_7, (string)_4, (Vector3)0);
				Transform _8 = gameObject.transform;
				// not recovered: Unmanaged memory load: [A1DEA0]
				transform4 = _0024ybpOkR(_8, (string)_5, (Vector3)0);
				Vector3 euler = default;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
				if ((object)transform3 != null)
				{
					// not recovered: Unmanaged memory load: [A1DEA0]
					transform3.localRotation = (Quaternion)0;
					Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
					if ((object)transform4 != null)
					{
						// not recovered: Unmanaged memory load: [3CD5EF8]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [A1DEA0]
						transform4.localRotation = (Quaternion)0;
						Transform transform5 = gameObject.transform;
						// not recovered: Method not found @1F3AE00
						GameObject gameObject2 = default;
						if ((object)gameObject2 != null)
						{
							// not recovered: Unmanaged memory load: [3CD5060]
							object obj4 = 0;
							// not recovered: Method not found @1E8AD04
							if (obj5 != null)
							{
								// not recovered: Unmanaged memory load: [3CD5948]
								object obj6 = 0;
								object obj7 = obj5 + 32;
								obj7 = transform2;
								// not recovered: Method not found @1833880
								object obj8 = obj5 + 40;
								obj8 = transform3;
								// not recovered: Method not found @1833880
								object obj9 = obj5 + 48;
								obj9 = transform4;
								// not recovered: Method not found @1833880
								object obj10 = obj5 + 56;
								obj10 = transform3;
								// not recovered: Method not found @1833880
								object obj11 = obj5 + 64;
								obj11 = transform4;
								// not recovered: Method not found @1833880
								_ = 0;
								gameObject2.SetActive(value: true);
								object obj12 = obj6;
								// not recovered: Method not found @1E8B618
								object obj13 = default;
								if (obj13 != null)
								{
									// not recovered: Unmanaged memory load: [v179 @ X0_v48+18]
									object obj14 = 0;
									// not recovered: Unmanaged memory load: [v179 @ X0_v48+18]
									if ((nint)0 < (nint)1)
									{
										goto IL_042d;
									}
									object obj15 = obj13 + 32;
									object obj16 = 0;
									while (true)
									{
										bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
										object obj17 = !flag;
										if (obj17 != null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v115 @ X27_v7+v156 @ X26_v14*8]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v115 @ X27_v7+v156 @ X26_v14*8]
											GameObject gameObject3 = ((Component)0).gameObject;
											if ((object)gameObject3 != null)
											{
												gameObject3.layer = 0;
												// not recovered: Unmanaged memory load: [v179 @ X0_v48+18]
												obj14 = 0;
												obj16++;
												object obj18 = obj16;
												// not recovered: Unmanaged memory load: [v179 @ X0_v48+18]
												bool flag2 = (nint)obj18 < 0;
												obj12 = 0;
												if (flag2)
												{
													continue;
												}
												goto IL_042d;
											}
										}
										goto IL_06a9;
									}
									goto IL_06b7;
								}
							}
						}
					}
				}
			}
		}
		goto IL_06a9;
		IL_06a9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06b7;
		IL_042d:
		// not recovered: Unmanaged memory load: [3CD7408]
		object obj19 = 0;
		Vector3 vector = GunHands._0024RNniif;
		// not recovered: Unmanaged memory load: [A1DEA0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1D99C]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1DB10]
		_ = 0;
		Vector3 vector2 = GunHands._0024RNniif;
		// not recovered: Unmanaged memory load: [A1DEA0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1D99C]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1DB10]
		_ = 0;
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024CSkFmi;
		object obj20 = new object();
		if (obj20 != null)
		{
			object obj21 = obj20 + 16;
			obj21 = obj5;
			// not recovered: Method not found @1833880
			object obj22 = obj20 + 24;
			obj22 = transform2;
			// not recovered: Method not found @1833880
			object obj23 = obj20 + 32;
			obj23 = transform3;
			// not recovered: Method not found @1833880
			object obj24 = obj20 + 40;
			obj24 = transform4;
			// not recovered: Method not found @1833880
			if (_0024CSkFmi != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag3 = list._size < items.Length;
					object obj25 = !flag3;
					if (obj25 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag4 = list._size < items.Length;
						object obj26 = !flag4;
						if (obj26 != null)
						{
							goto IL_06b7;
						}
						object obj27 = list._items + list._size;
						object obj28 = obj27 + 32;
						obj28 = obj20;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)_0024CSkFmi).AddWithResize((System.__Canon)obj20);
					}
					return gameObject;
				}
			}
		}
		goto IL_06a9;
		IL_06b7:
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F88")]
	[Address(RVA = "0x19FA1EC", Offset = "0x19F61EC", Length = "0xC8")]
	private static Transform _0024ybpOkR(Transform _1, string _2, Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				transform.localPosition = _3;
				return transform;
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[IteratorStateMachine(typeof(_0024AC))]
	[Token(Token = "0x6000F89")]
	[Address(RVA = "0x19FA2BC", Offset = "0x19F62BC", Length = "0x6C")]
	private IEnumerator _0024XvoyHb()
	{
		// not recovered: Unmanaged memory load: [3CD7410]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F8A")]
	[Address(RVA = "0x19FA350", Offset = "0x19F6350", Length = "0xC8")]
	private void _0024BACOGT(Camera _1)
	{
		if ((bool)sun)
		{
			sun.enabled = true;
		}
		_1.Render();
		if ((bool)sun)
		{
			sun.enabled = false;
		}
	}

	[IteratorStateMachine(typeof(_0024BC))]
	[Token(Token = "0x6000F8B")]
	[Address(RVA = "0x19FA418", Offset = "0x19F6418", Length = "0x6C")]
	private IEnumerator _0024TdmGrH()
	{
		// not recovered: Unmanaged memory load: [3CD7418]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[IteratorStateMachine(typeof(_0024Zc))]
	[Token(Token = "0x6000F8C")]
	[Address(RVA = "0x19FA4AC", Offset = "0x19F64AC", Length = "0x6C")]
	private IEnumerator _0024QuBwot()
	{
		// not recovered: Unmanaged memory load: [3CD7420]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[IteratorStateMachine(typeof(_0024aC))]
	[Token(Token = "0x6000F8D")]
	[Address(RVA = "0x19FA540", Offset = "0x19F6540", Length = "0x6C")]
	private IEnumerator _0024kAUWUe()
	{
		// not recovered: Unmanaged memory load: [3CD7428]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F8E")]
	[Address(RVA = "0x19FA5D4", Offset = "0x19F65D4", Length = "0x1BC")]
	private void _0024xphBWc()
	{
		_0024cKAtAM = true;
		if ((bool)title)
		{
			TextMeshPro textMeshPro = title;
			if ((object)title == null)
			{
				goto IL_0339;
			}
			// not recovered: Unmanaged memory load: [3CD7430]
			object obj = 0;
			nint num = (nint)textMeshPro;
			// not recovered: Indirect call: [v66 @ X9_v6 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		if (!status)
		{
			goto IL_012c;
		}
		TextMeshPro textMeshPro2 = status;
		if ((object)status != null)
		{
			// not recovered: Unmanaged memory load: [3CD7438]
			object obj2 = 0;
			nint num2 = (nint)textMeshPro2;
			// not recovered: Indirect call: [v122 @ X9_v3 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			if ((object)status != null)
			{
				Transform transform = status.transform;
				if ((object)transform != null)
				{
					transform.localPosition = choiceSpot;
					goto IL_012c;
				}
			}
		}
		goto IL_0339;
		IL_0347:
		throw new IndexOutOfRangeException();
		IL_012c:
		if (!bar)
		{
			goto IL_01e3;
		}
		if ((object)bar != null)
		{
			Transform parent = bar.parent;
			if ((object)parent != null)
			{
				GameObject gameObject = parent.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: false);
					goto IL_01e3;
				}
			}
		}
		goto IL_0339;
		IL_0339:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0347;
		IL_01e3:
		Transform[] array = pedestals;
		if (pedestals == null || array.Length < 1)
		{
			goto IL_0332;
		}
		object obj3 = array.Length & 0xFFFFFFFFL;
		object obj4 = pedestals + 32;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v81 @ X23_v3+v83 @ X22_v4*8]
			if (!(UnityEngine.Object)0)
			{
				goto IL_02fc;
			}
			// not recovered: Unmanaged memory load: [v81 @ X23_v3+v83 @ X22_v4*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v81 @ X23_v3+v83 @ X22_v4*8]
				GameObject gameObject2 = ((Component)0).gameObject;
				if ((object)gameObject2 != null)
				{
					gameObject2.SetActive(value: true);
					goto IL_02fc;
				}
			}
			goto IL_0339;
			IL_02fc:
			obj3 = array.Length;
			obj5++;
			if ((nint)obj5 < array.Length)
			{
				continue;
			}
			goto IL_0332;
		}
		goto IL_0347;
		IL_0332:
		_0024uCOLUZ();
	}

	[Token(Token = "0x6000F8F")]
	[Address(RVA = "0x19FA790", Offset = "0x19F6790", Length = "0x260")]
	private void _0024uCOLUZ()
	{
		bool flag = _0024CLBzCD;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD7448]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj3 = 0;
		Shader shader = Shader.Find((string)obj2);
		Material material = new Material(shader);
		if ((object)material != null)
		{
			material.color = (Color)1.0;
			object obj4 = this + 312;
			_0024CLBzCD = material;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD6098]
			object obj6 = 0;
			object obj7 = 0;
			object obj8 = 1;
			LineRenderer lineRenderer = default;
			while (true)
			{
				object obj9 = obj8 & 1;
				bool flag3 = obj9 == null;
				object obj10 = !flag3;
				object obj11 = ~obj10;
				object obj12;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CD7440]
					obj12 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD7450]
					obj12 = 0;
				}
				GameObject gameObject = new GameObject((string)obj12);
				if ((object)gameObject == null)
				{
					break;
				}
				Transform transform = gameObject.transform;
				Transform parent = base.transform;
				if ((object)transform == null)
				{
					break;
				}
				transform.SetParent(parent, worldPositionStays: false);
				// not recovered: Method not found @1E8AC94
				if ((object)lineRenderer == null)
				{
					break;
				}
				lineRenderer.positionCount = 2;
				lineRenderer.useWorldSpace = true;
				lineRenderer.widthMultiplier = beamWidth;
				lineRenderer.sharedMaterial = _0024CLBzCD;
				lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
				lineRenderer.receiveShadows = false;
				LineRenderer[] array = _0024aQymvt;
				if (_0024aQymvt == null)
				{
					break;
				}
				bool flag4 = (nint)obj7 < array.Length;
				object obj13 = !flag4;
				if (obj13 == null)
				{
					object obj14 = (object)_0024aQymvt + obj7;
					object obj15 = obj14 + 32;
					obj15 = lineRenderer;
					// not recovered: Method not found @1833880
					object obj16 = obj8 & 1;
					bool flag5 = obj16 == null;
					object obj17 = !flag5;
					obj7 = 1;
					obj8 = 0;
					if (obj17 == null)
					{
						return;
					}
					continue;
				}
				goto IL_02e4;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02e4;
		IL_02e4:
		throw new IndexOutOfRangeException();
	}

	[IteratorStateMachine(typeof(_0024zc))]
	[Token(Token = "0x6000F90")]
	[Address(RVA = "0x19FA9F0", Offset = "0x19F69F0", Length = "0x6C")]
	private IEnumerator _0024aklfyW()
	{
		// not recovered: Unmanaged memory load: [3CD7458]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F91")]
	[Address(RVA = "0x19FAA84", Offset = "0x19F6A84", Length = "0x9C")]
	private static bool _0024OYFQbM(InputDevice _1)
	{
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		bool result = false;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v98 @ X0_v7+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v100 @ X8_v6+78]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out var value);
			float num = value;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num2 = num - 0f;
			bool flag3 = num2 < 0f;
			bool flag4 = num2 == 0f;
			float num3 = value;
			// not recovered: Unmanaged memory load: [A1DF48]
			object obj4 = num3 ^ 0;
			object obj5 = value ^ num2;
			object obj6 = obj4 & obj5;
			bool flag5 = (nint)obj6 < 0;
			bool flag6 = flag3 == flag5;
			object obj7 = !flag4;
			bool flag7 = (byte)((flag6 & obj7) ? 1 : 0) != 0;
			result = flag7;
		}
		return result;
	}

	[Token(Token = "0x6000F92")]
	[Address(RVA = "0x19FAB20", Offset = "0x19F6B20", Length = "0x790")]
	private unsafe void _0024bSYbkP()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		Camera main = Camera.main;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v94 @ X0_v7+98]
		bool flag = (UnityEngine.Object)((Vector3)0).x;
		bool flag2 = !flag;
		UnityEngine.Object obj3 = null;
		object obj7;
		object obj8 = default;
		List<System.__Canon>.Enumerator enumerator;
		Quaternion quaternion2 = default;
		Quaternion quaternion4 = default;
		Camera camera;
		Quaternion quaternion;
		Quaternion quaternion3;
		object obj9;
		if (!flag2)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v115 @ X0_v118+98]
			object obj5 = 0;
			object obj6 = obj5;
			bool flag3 = obj5 == null;
			obj7 = obj8;
			enumerator = (List<System.__Canon>.Enumerator)0;
			quaternion = quaternion2;
			quaternion3 = quaternion4;
			obj9 = 0;
			camera = main;
			if (flag3)
			{
				goto IL_1582;
			}
			// not recovered: Unmanaged memory load: [v119 @ X8_v52+40]
			obj3 = (UnityEngine.Object)0;
		}
		if (!main || !obj3)
		{
			return;
		}
		bool flag4 = (object)obj3 == null;
		obj7 = obj8;
		enumerator = (List<System.__Canon>.Enumerator)0;
		quaternion = quaternion2;
		quaternion3 = quaternion4;
		obj9 = 0;
		camera = main;
		Vector3 euler = default;
		Quaternion quaternion8 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		Quaternion quaternion19 = default;
		NullReferenceException ex;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+38]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+40]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			bool flag5 = (object)main == null;
			obj7 = obj8;
			enumerator = (List<System.__Canon>.Enumerator)0;
			quaternion = quaternion2;
			quaternion3 = quaternion4;
			obj9 = 0;
			camera = main;
			if (!flag5)
			{
				Transform transform = main.transform;
				bool flag6 = (object)transform == null;
				obj7 = obj8;
				enumerator = (List<System.__Canon>.Enumerator)0;
				quaternion = quaternion2;
				quaternion3 = quaternion4;
				obj9 = 0;
				camera = main;
				if (!flag6)
				{
					Vector3 eulerAngles = transform.eulerAngles;
					// not recovered: Unmanaged memory load: [A1DFD0]
					Quaternion quaternion5 = quaternion4 * 0;
					Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
					Quaternion rotation = default;
					Quaternion quaternion7 = Quaternion.Internal_Inverse(in rotation);
					Player player = _0024ttkkCp;
					bool flag7 = (object)_0024ttkkCp == null;
					obj7 = obj8;
					enumerator = (List<System.__Canon>.Enumerator)0;
					quaternion = quaternion2;
					quaternion3 = quaternion4;
					Quaternion quaternion9 = default;
					quaternion8 = quaternion9;
					euler = (Vector3)quaternion5;
					Quaternion quaternion10 = quaternion5;
					obj9 = 0;
					camera = (Camera)(object)transform;
					if (!flag7)
					{
						bool flag8 = (object)player.leftHandFollower == null;
						obj7 = obj8;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion = quaternion2;
						quaternion3 = quaternion4;
						quaternion8 = quaternion9;
						euler = (Vector3)quaternion5;
						quaternion10 = quaternion5;
						obj9 = 0;
						camera = (Camera)(object)transform;
						if (!flag8)
						{
							Vector3 position = player.leftHandFollower.position;
							Vector3 position2 = transform.position;
							Vector3 vector = (Vector3)(quaternion5 - quaternion5);
							Quaternion quaternion11 = (Quaternion)(quaternion4 - quaternion4);
							object obj10 = quaternion9 - quaternion9;
							Vector3 vector2 = quaternion5 * vector;
							Player player2 = _0024ttkkCp;
							bool flag9 = (object)_0024ttkkCp == null;
							obj7 = obj8;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion = quaternion2;
							quaternion3 = quaternion4;
							Quaternion quaternion12 = quaternion9;
							Quaternion quaternion13 = quaternion4;
							Quaternion quaternion14 = quaternion2;
							Quaternion quaternion15 = quaternion9;
							Quaternion quaternion16 = quaternion4;
							Quaternion quaternion17 = quaternion5;
							quaternion8 = quaternion9;
							euler = (Vector3)quaternion5;
							quaternion10 = quaternion5;
							obj9 = 0;
							camera = (Camera)(object)transform;
							if (!flag9)
							{
								bool flag10 = (object)player2.rightHandFollower == null;
								obj7 = obj8;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion = quaternion2;
								quaternion3 = quaternion4;
								quaternion12 = quaternion9;
								quaternion13 = quaternion4;
								quaternion14 = quaternion2;
								quaternion15 = quaternion9;
								quaternion16 = quaternion4;
								quaternion17 = quaternion5;
								quaternion8 = quaternion9;
								euler = (Vector3)quaternion5;
								quaternion10 = quaternion5;
								obj9 = 0;
								camera = (Camera)(object)transform;
								if (!flag10)
								{
									Vector3 position3 = player2.rightHandFollower.position;
									Vector3 position4 = transform.position;
									vector = (Vector3)(quaternion5 - quaternion5);
									quaternion11 = (Quaternion)(quaternion4 - quaternion4);
									obj10 = quaternion9 - quaternion9;
									Vector3 vector3 = quaternion5 * vector;
									// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+38]
									bool flag11 = (nint)0 == 0;
									obj7 = obj8;
									enumerator = (List<System.__Canon>.Enumerator)0;
									quaternion = quaternion2;
									quaternion3 = quaternion4;
									quaternion12 = quaternion9;
									quaternion13 = quaternion4;
									quaternion14 = quaternion2;
									quaternion15 = quaternion9;
									quaternion16 = quaternion4;
									quaternion17 = quaternion5;
									quaternion8 = quaternion9;
									euler = (Vector3)quaternion5;
									quaternion10 = quaternion5;
									obj9 = 0;
									camera = (Camera)(object)transform;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+38]
										Quaternion rotation2 = ((Transform)0).rotation;
										// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+40]
										bool flag12 = (nint)0 == 0;
										obj7 = obj8;
										enumerator = (List<System.__Canon>.Enumerator)0;
										quaternion = quaternion2;
										quaternion3 = quaternion4;
										quaternion12 = quaternion9;
										quaternion13 = quaternion4;
										quaternion14 = quaternion2;
										quaternion15 = quaternion9;
										quaternion16 = quaternion4;
										quaternion17 = quaternion5;
										quaternion8 = quaternion9;
										euler = (Vector3)quaternion5;
										quaternion10 = quaternion5;
										obj9 = 0;
										camera = (Camera)(object)transform;
										if (!flag12)
										{
											// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+40]
											Quaternion rotation3 = ((Transform)0).rotation;
											Quaternion rotation4 = transform.rotation;
											bool flag13 = _0024CSkFmi == null;
											obj7 = obj8;
											enumerator = (List<System.__Canon>.Enumerator)0;
											Quaternion quaternion18 = quaternion2;
											quaternion = quaternion2;
											quaternion3 = quaternion4;
											quaternion12 = quaternion5;
											quaternion13 = quaternion2;
											quaternion14 = quaternion2;
											quaternion15 = quaternion9;
											quaternion16 = quaternion4;
											quaternion17 = quaternion5;
											quaternion8 = quaternion9;
											euler = (Vector3)quaternion5;
											quaternion10 = quaternion5;
											obj9 = 0;
											camera = (Camera)(object)transform;
											if (!flag13)
											{
												object obj11 = quaternion2 * quaternion4;
												object obj12 = quaternion4 * quaternion2;
												object obj13 = quaternion2 * quaternion5;
												object obj14 = quaternion5 * quaternion2;
												object obj15 = quaternion2 * quaternion9;
												object obj16 = quaternion9 * quaternion2;
												object obj17 = quaternion2 * quaternion2;
												object obj18 = quaternion5 * quaternion5;
												object obj19 = obj11 + obj12;
												object obj20 = quaternion2 * quaternion9;
												object obj21 = quaternion9 * quaternion2;
												object obj22 = quaternion9 * quaternion5;
												object obj23 = quaternion5 * quaternion4;
												object obj24 = obj13 + obj14;
												object obj25 = obj15 + obj16;
												object obj26 = quaternion2 * quaternion4;
												object obj27 = quaternion4 * quaternion2;
												object obj28 = obj17 - obj18;
												object obj29 = quaternion4 * quaternion4;
												object obj30 = quaternion5 * quaternion4;
												object obj31 = obj20 + obj21;
												object obj32 = quaternion4 * quaternion9;
												object obj33 = quaternion9 * quaternion5;
												object obj34 = obj22 + obj19;
												object obj35 = quaternion4 * quaternion5;
												object obj36 = quaternion5 * quaternion9;
												object obj37 = obj23 + obj25;
												object obj38 = obj26 + obj27;
												object obj39 = quaternion2 * quaternion5;
												object obj40 = obj28 - obj29;
												object obj41 = obj30 + obj31;
												object obj42 = quaternion4 * quaternion2;
												object obj43 = quaternion5 * quaternion2;
												object obj44 = quaternion2 * quaternion4;
												object obj45 = quaternion2 * quaternion2;
												object obj46 = obj32 + obj24;
												object obj47 = obj37 - obj35;
												object obj48 = quaternion5 * quaternion5;
												object obj49 = quaternion4 * quaternion5;
												object obj50 = quaternion2 * quaternion9;
												object obj51 = quaternion9 * quaternion2;
												obj10 = obj34 - obj36;
												object obj52 = obj39 + obj43;
												object obj53 = quaternion2 * quaternion5;
												object obj54 = quaternion5 * quaternion5;
												object obj55 = obj44 + obj42;
												object obj56 = quaternion5 * quaternion2;
												object obj57 = obj33 + obj38;
												object obj58 = obj45 - obj48;
												object obj59 = quaternion2 * quaternion2;
												object obj60 = obj41 - obj49;
												object obj61 = quaternion5 * quaternion4;
												object obj62 = obj50 + obj51;
												object obj63 = quaternion5 * quaternion9;
												object obj64 = quaternion9 * quaternion5;
												object obj65 = quaternion4 * quaternion9;
												object obj66 = obj53 + obj56;
												object obj67 = quaternion9 * quaternion4;
												object obj68 = quaternion4 * quaternion9;
												object obj69 = obj59 - obj54;
												object obj70 = quaternion9 * quaternion9;
												quaternion19 = quaternion9 * quaternion9;
												object obj71 = obj61 + obj62;
												object obj72 = quaternion4 * quaternion4;
												object obj73 = obj57 - obj63;
												object obj74 = obj64 + obj55;
												object obj75 = quaternion4 * quaternion5;
												object obj76 = quaternion5 * quaternion9;
												Quaternion quaternion20 = (Quaternion)(obj46 - obj67);
												object obj77 = quaternion4 * quaternion4;
												object obj78 = obj65 + obj52;
												quaternion3 = quaternion9 * quaternion4;
												object obj79 = obj68 + obj66;
												Quaternion quaternion21 = (Quaternion)(0 - obj60);
												quaternion = (Quaternion)(obj58 - obj72);
												object obj80 = quaternion9 * quaternion4;
												quaternion13 = (Quaternion)(0 - obj73);
												object obj81 = obj71 - obj75;
												object obj82 = obj74 - obj76;
												Quaternion quaternion22 = (Quaternion)(obj40 - obj70);
												object obj83 = obj69 - obj77;
												object obj84 = quaternion9 * quaternion9;
												quaternion11 = (Quaternion)(0 - obj10);
												quaternion12 = (Quaternion)(obj78 - quaternion3);
												quaternion18 = (Quaternion)(quaternion - quaternion19);
												quaternion16 = (Quaternion)(obj79 - obj80);
												quaternion17 = (Quaternion)(0 - obj81);
												quaternion15 = (Quaternion)(0 - obj82);
												Vector3 vector4 = (Vector3)(0 - obj47);
												quaternion14 = (Quaternion)(obj83 - obj84);
												List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024CSkFmi).GetEnumerator();
												camera = (Camera)(obj3 + 524);
												obj = obj3 + 512;
												vector = vector4;
												quaternion10 = (Quaternion)enumerator3;
												Vector3 vector5 = (Vector3)(&enumerator);
												while (enumerator.MoveNext())
												{
													if (obj8 == null)
													{
														goto IL_1549;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
													if (!(UnityEngine.Object)0)
													{
														continue;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													bool flag14 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													obj9 = 0;
													if (flag14)
													{
														goto IL_15de;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													((Transform)0).localRotation = quaternion12;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													bool flag15 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion18;
													quaternion19 = quaternion21;
													quaternion3 = quaternion13;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = quaternion12;
													obj9 = 0;
													if (flag15)
													{
														goto IL_15fa;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													Vector3 localPosition = ((Transform)0).localPosition;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+20]
													bool flag16 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion18;
													quaternion19 = quaternion21;
													quaternion3 = quaternion13;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = quaternion12;
													obj9 = 0;
													if (flag16)
													{
														goto IL_15b4;
													}
													quaternion3 = (Quaternion)(quaternion4 + quaternion13);
													quaternion19 = (Quaternion)(quaternion9 + quaternion21);
													Vector3 vector6 = (Vector3)(quaternion12 - quaternion5);
													// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+20]
													((Transform)0).localPosition = vector6;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+20]
													bool flag17 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion5;
													vector = (Vector3)quaternion4;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = (Quaternion)vector6;
													obj9 = 0;
													if (flag17)
													{
														goto IL_1616;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+20]
													((Transform)0).localRotation = quaternion16;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													bool flag18 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion14;
													quaternion19 = quaternion17;
													quaternion3 = quaternion15;
													vector = (Vector3)quaternion4;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = quaternion16;
													obj9 = 0;
													if (flag18)
													{
														goto IL_1632;
													}
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+18]
													Vector3 localPosition2 = ((Transform)0).localPosition;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+28]
													bool flag19 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion14;
													quaternion19 = quaternion17;
													quaternion3 = quaternion15;
													vector = (Vector3)quaternion4;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = quaternion16;
													obj9 = 0;
													if (flag19)
													{
														goto IL_1608;
													}
													quaternion3 = (Quaternion)(quaternion4 + quaternion15);
													Vector3 vector7 = (Vector3)(quaternion16 - quaternion5);
													quaternion19 = (Quaternion)(quaternion9 + quaternion17);
													// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+28]
													((Transform)0).localPosition = vector7;
													// not recovered: Unmanaged memory load: [v177 @ stack_-98+28]
													bool flag20 = (nint)0 == 0;
													obj7 = 0;
													enumerator = enumerator3;
													quaternion = quaternion9;
													vector = (Vector3)quaternion4;
													quaternion8 = (Quaternion)0;
													euler = (Vector3)(&enumerator);
													quaternion10 = (Quaternion)vector7;
													obj9 = 0;
													if (!flag20)
													{
														// not recovered: Unmanaged memory load: [v177 @ stack_-98+28]
														((Transform)0).localRotation = quaternion20;
														// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
														object obj85 = 0;
														// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
														bool flag21 = (nint)0 == 0;
														obj7 = 0;
														enumerator = enumerator3;
														quaternion = quaternion22;
														quaternion19 = (Quaternion)vector4;
														quaternion3 = quaternion11;
														vector = (Vector3)quaternion4;
														quaternion8 = (Quaternion)0;
														euler = (Vector3)(&enumerator);
														quaternion10 = quaternion20;
														obj9 = 0;
														if (flag21)
														{
															goto IL_15d0;
														}
														// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+308]
														quaternion10 = (Quaternion)0;
														// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+308]
														_ = 0;
														// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
														object obj86 = 0;
														// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
														bool flag22 = (nint)0 == 0;
														obj7 = 0;
														enumerator = enumerator3;
														quaternion = quaternion22;
														quaternion19 = (Quaternion)vector4;
														quaternion3 = quaternion11;
														vector = (Vector3)quaternion4;
														quaternion8 = (Quaternion)0;
														euler = (Vector3)(&enumerator);
														obj9 = 0;
														if (!flag22)
														{
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+300]
															quaternion10 = (Quaternion)0;
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+300]
															_ = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															object obj87 = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															bool flag23 = (nint)0 == 0;
															obj7 = 0;
															enumerator = enumerator3;
															quaternion = quaternion22;
															quaternion19 = (Quaternion)vector4;
															quaternion3 = quaternion11;
															vector = (Vector3)quaternion4;
															quaternion8 = (Quaternion)0;
															euler = (Vector3)(&enumerator);
															obj9 = 0;
															if (flag23)
															{
																goto IL_15a6;
															}
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+318]
															quaternion10 = (Quaternion)0;
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+318]
															_ = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															object obj88 = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															bool flag24 = (nint)0 == 0;
															obj7 = 0;
															enumerator = enumerator3;
															quaternion = quaternion22;
															quaternion19 = (Quaternion)vector4;
															quaternion3 = quaternion11;
															vector = (Vector3)quaternion4;
															quaternion8 = (Quaternion)0;
															euler = (Vector3)(&enumerator);
															obj9 = 0;
															if (flag24)
															{
																goto IL_15c2;
															}
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+314]
															quaternion10 = (Quaternion)0;
															// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+314]
															_ = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															object obj89 = 0;
															// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
															bool flag25 = (nint)0 == 0;
															obj7 = 0;
															enumerator = enumerator3;
															quaternion = quaternion22;
															quaternion19 = (Quaternion)vector4;
															quaternion3 = quaternion11;
															vector = (Vector3)quaternion4;
															quaternion8 = (Quaternion)0;
															euler = (Vector3)(&enumerator);
															obj9 = 0;
															if (!flag25)
															{
																// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+16C]
																quaternion10 = (Quaternion)0;
																// not recovered: Unmanaged memory load: [v120 @ X19_v6 (UnityEngine.Object)+16C]
																_ = 0;
																// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
																object obj90 = 0;
																// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
																bool flag26 = (nint)0 == 0;
																obj7 = 0;
																enumerator = enumerator3;
																quaternion = quaternion22;
																quaternion19 = (Quaternion)vector4;
																quaternion3 = quaternion11;
																vector = (Vector3)quaternion4;
																quaternion8 = (Quaternion)0;
																euler = (Vector3)(&enumerator);
																obj9 = 0;
																if (flag26)
																{
																	goto IL_1598;
																}
																// not recovered: Unmanaged memory load: [v316 @ X21_v22 (UnityEngine.Camera)+8]
																vector5 = (Vector3)0;
																// not recovered: Unmanaged memory load: [v316 @ X21_v22 (UnityEngine.Camera)+8]
																_ = 0;
																// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
																object obj91 = 0;
																// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
																bool flag27 = (nint)0 == 0;
																obj7 = 0;
																enumerator = enumerator3;
																quaternion = quaternion22;
																quaternion19 = (Quaternion)vector4;
																quaternion3 = quaternion11;
																vector = (Vector3)quaternion4;
																quaternion8 = (Quaternion)0;
																euler = (Vector3)(&enumerator);
																obj9 = 0;
																if (!flag27)
																{
																	// not recovered: Unmanaged memory load: [v331 @ X22_v22+8]
																	vector5 = (Vector3)0;
																	// not recovered: Unmanaged memory load: [v177 @ stack_-98+10]
																	object obj92 = (nint)0 + (nint)524;
																	// not recovered: Unmanaged memory load: [v331 @ X22_v22+8]
																	_ = 0;
																	obj92 = obj;
																	quaternion = quaternion22;
																	quaternion19 = (Quaternion)vector4;
																	quaternion3 = quaternion11;
																	vector = (Vector3)quaternion4;
																	continue;
																}
																goto IL_15ec;
															}
															goto IL_1624;
														}
														goto IL_1640;
													}
													goto IL_164e;
												}
												// not recovered: Method not found @277284C
												obj7 = 0;
												enumerator = enumerator3;
												quaternion8 = (Quaternion)0;
												euler = (Vector3)(&enumerator);
												obj9 = 0;
												ex = (NullReferenceException)(&enumerator);
												goto IL_1520;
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
		goto IL_1582;
		IL_1549:
		NullReferenceException ex2 = new NullReferenceException();
		obj7 = 0;
		enumerator = enumerator3;
		quaternion8 = (Quaternion)0;
		euler = (Vector3)(&enumerator);
		obj9 = 0;
		goto IL_1582;
		IL_1582:
		NullReferenceException ex3 = new NullReferenceException();
		quaternion19 = quaternion19;
		goto IL_1598;
		IL_15ec:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_15fa;
		IL_17e5:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_15fa:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1608;
		IL_1520:
		bool flag28 = obj7 == null;
		object obj93 = !flag28;
		if (obj93 == null)
		{
			return;
		}
		goto IL_165c;
		IL_15b4:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_15c2;
		IL_15c2:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_15d0;
		IL_15de:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_15ec;
		IL_15d0:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_15de;
		IL_165c:
		// not recovered: Method not found @186C100
		Quaternion quaternion23;
		OutOfMemoryException ex10;
		if ((nint)obj9 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
			quaternion23 = quaternion8;
		}
		else
		{
			bool flag29 = (nint)obj9 != 1;
			OutOfMemoryException ex11 = default;
			ex10 = ex11;
			if (flag29)
			{
				goto IL_17e5;
			}
			// not recovered: Method not found @3AE3D70
			object obj94 = default;
			quaternion23 = (Quaternion)obj94;
			// not recovered: Method not found @3AE3D80
			quaternion8 = (Quaternion)obj94;
		}
		// not recovered: Method not found @277284C
		bool flag30 = quaternion23 == (Quaternion)(object)0;
		obj9 = 0;
		ex = (NullReferenceException)euler;
		if (flag30)
		{
			goto IL_1520;
		}
		OutOfMemoryException ex12 = new OutOfMemoryException();
		obj9 = 0;
		ex10 = ex12;
		goto IL_17e5;
		IL_164e:
		ex = new NullReferenceException();
		goto IL_165c;
		IL_1640:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_164e;
		IL_1632:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_1640;
		IL_1624:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_1632;
		IL_1616:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_1624;
		IL_1608:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_1616;
		IL_1598:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_15a6;
		IL_15a6:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_15b4;
	}

	[Token(Token = "0x6000F93")]
	[Address(RVA = "0x19FB2C4", Offset = "0x19F72C4", Length = "0x10")]
	private static Vector3 _0024ZoQaUv(Vector3 _1)
	{
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		IntPtr intPtr = default;
		return (Vector3)(nint)intPtr;
	}

	[Token(Token = "0x6000F94")]
	[Address(RVA = "0x19FB2B0", Offset = "0x19F72B0", Length = "0x8")]
	private static Vector3 _0024dpcjdn(Vector3 _1)
	{
		IntPtr intPtr = default;
		return (Vector3)(nint)intPtr;
	}

	[Token(Token = "0x6000F95")]
	[Address(RVA = "0x19FB2B8", Offset = "0x19F72B8", Length = "0xC")]
	private static Quaternion _0024LjMIcT(Quaternion _1)
	{
		IntPtr intPtr = default;
		return (Quaternion)(nint)intPtr;
	}

	[Token(Token = "0x6000F96")]
	[Address(RVA = "0x19FB2D4", Offset = "0x19F72D4", Length = "0x4EC")]
	private void Update()
	{
		_0024OVCubu();
		if (~(_0024cKAtAM ? 1u : 0u) == 0)
		{
			_0024rABUmC();
		}
		if ((bool)_0024ttkkCp)
		{
			List<_0024mXlxUE> list = _0024CSkFmi;
			if (_0024CSkFmi == null)
			{
				goto IL_0a76;
			}
			if (list._size >= 1 && (int)(_0024dIlSQi & 0x80000000L) != 0)
			{
				_0024bSYbkP();
			}
		}
		float num2 = default;
		float num3 = default;
		if ((bool)_0024OMVCfT)
		{
			int num = (int)(_0024OuRpsO & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null && (int)(_0024dIlSQi & 0x80000000L) != 0)
			{
				if ((object)_0024OMVCfT != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v677 @ X8_v45+98]
					object obj4 = 0;
					_0024OMVCfT.linearVelocity = (Vector3)obj4;
					if ((object)_0024OMVCfT != null)
					{
						object obj5 = obj2;
						// not recovered: Unmanaged memory load: [v704 @ X8_v47+98]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v502 @ X8_v48+4]
						num2 = 0f;
						// not recovered: Unmanaged memory load: [v502 @ X8_v48+8]
						num3 = 0f;
						_0024OMVCfT.angularVelocity = (Vector3)obj6;
						goto IL_0222;
					}
				}
				goto IL_0a76;
			}
		}
		goto IL_0222;
		IL_0a84:
		throw new IndexOutOfRangeException();
		IL_0a76:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a84;
		IL_0222:
		if (~(_0024cKAtAM ? 1u : 0u) != 0 || (int)(_0024dIlSQi & 0x80000000L) == 0)
		{
			return;
		}
		bool flag2 = (byte)(~(_0024yfyhXf ? 1u : 0u)) != 0;
		object obj7 = !flag2;
		if (obj7 != null)
		{
			return;
		}
		InputDevice inputDevice = (InputDevice)0;
		RaycastHit hitInfo = (RaycastHit)0;
		int num4 = -1;
		object obj8 = 0;
		object obj9 = 0;
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [A1DE44]
		float num5 = 0f;
		int num6 = 0;
		float num10 = default;
		float num13 = default;
		while (true)
		{
			Transform transform = _0024eZseCW(num6);
			LineRenderer[] array = _0024aQymvt;
			if (_0024aQymvt == null)
			{
				break;
			}
			bool flag3 = num6 < array.Length;
			object obj11 = !flag3;
			if (obj11 != null)
			{
				goto IL_0a84;
			}
			object obj12 = _0024aQymvt + num6;
			int num7;
			float num12;
			InputDevice deviceAtXRNode;
			Vector3 vector;
			float num18;
			if ((bool)transform)
			{
				// not recovered: Unmanaged memory load: [v399 @ X8_v16+20]
				if ((bool)(UnityEngine.Object)0)
				{
					if ((object)transform == null)
					{
						break;
					}
					Vector3 position = transform.position;
					Vector3 forward = transform.forward;
					bool flag4 = obj8 == null;
					object obj13 = !flag4;
					if (obj13 == null)
					{
						obj8 = 1;
					}
					float num9;
					float num11;
					object obj19;
					if (Physics.Raycast((Vector3)num5, (Vector3)num5, out hitInfo, beamLength, 32, QueryTriggerInteraction.Collide))
					{
						Transform[] array2 = pedestals;
						if (pedestals == null)
						{
							break;
						}
						num7 = -1;
						int num8 = 0;
						while (true)
						{
							bool flag5 = num8 >= array2.Length;
							num9 = num10;
							num11 = (float)hitInfo;
							num12 = num13;
							if (flag5)
							{
								break;
							}
							bool flag6 = num8 < array2.Length;
							object obj14 = !flag6;
							if (obj14 == null)
							{
								object obj15 = array2 + num8;
								// not recovered: Unmanaged memory load: [v401 @ X8_v35+20]
								if ((bool)(UnityEngine.Object)0)
								{
									Collider collider = hitInfo.collider;
									if ((object)collider == null)
									{
										goto end_IL_0c09;
									}
									Transform transform2 = collider.transform;
									Transform[] array3 = pedestals;
									if (pedestals == null)
									{
										goto end_IL_0c09;
									}
									bool flag7 = num8 < array3.Length;
									object obj16 = !flag7;
									if (obj16 != null)
									{
										goto IL_0a84;
									}
									if ((object)transform2 == null)
									{
										goto end_IL_0c09;
									}
									object obj17 = pedestals + num8;
									// not recovered: Unmanaged memory load: [v840 @ X8_v39+20]
									bool flag8 = transform2.IsChildOf((Transform)0);
									bool flag9 = !flag8;
									object obj18 = !flag9;
									obj19 = ~obj18;
									if (obj19 == null)
									{
										num7 = num8;
									}
								}
								array2 = pedestals;
								num8++;
								bool flag10 = pedestals == null;
								object obj20 = !flag10;
								if (obj20 == null)
								{
									goto end_IL_0c09;
								}
								continue;
							}
							goto IL_0a84;
						}
					}
					else
					{
						float num14 = num5 * beamLength;
						float num15 = num2 * beamLength;
						float num16 = num3 * beamLength;
						num11 = num5 + num14;
						num9 = num2 + num15;
						num12 = num3 + num16;
						num7 = -1;
					}
					// not recovered: Unmanaged memory load: [v399 @ X8_v16+20]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v399 @ X8_v16+20]
					((LineRenderer)0).SetPosition(0, (Vector3)num5);
					// not recovered: Unmanaged memory load: [v399 @ X8_v16+20]
					((LineRenderer)0).SetPosition(1, (Vector3)num11);
					bool flag11 = num6 == 0;
					object obj21 = !flag11;
					obj19 = ~obj21;
					XRNode node = ((obj19 != null) ? XRNode.LeftHand : XRNode.RightHand);
					deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
					bool flag12 = obj9 == null;
					object obj22 = !flag12;
					if (obj22 == null)
					{
						obj9 = 1;
					}
					if (_0024OYFQbM(deviceAtXRNode))
					{
						bool[] array4 = _0024bmDZIa;
						if (_0024bmDZIa == null)
						{
							break;
						}
						bool flag13 = num6 < array4.Length;
						object obj23 = !flag13;
						if (obj23 != null)
						{
							goto IL_0a84;
						}
						object obj24 = _0024bmDZIa + num6;
						// not recovered: Unmanaged memory load: [v890 @ X8_v30+20]
						bool flag14 = (nint)0 == 0;
						object obj25 = !flag14;
						if (obj25 == null)
						{
							int num17 = (int)(num7 & 0x80000000L);
							bool flag15 = num17 == 0;
							object obj26 = !flag15;
							if (obj26 == null)
							{
								bool isValid = inputDevice.isValid;
								bool flag16 = !isValid;
								vector = (Vector3)num11;
								num18 = num9;
								if (!flag16)
								{
									// not recovered: Unmanaged memory load: [A1DCDC]
									bool flag17 = inputDevice.SendHapticImpulse(0u, 0.5f, 0f);
									vector = (Vector3)0.5;
									// not recovered: Unmanaged memory load: [A1DCDC]
									num18 = 0f;
								}
								obj10 = 1;
								goto IL_0be0;
							}
						}
					}
					int num19 = (int)(num7 & 0x80000000L);
					bool flag18 = num19 == 0;
					object obj27 = !flag18;
					if (obj27 == null)
					{
						bool flag19 = _0024xEzOEk == num7;
						vector = (Vector3)num11;
						num18 = num9;
						if (!flag19)
						{
							bool isValid2 = inputDevice.isValid;
							bool flag20 = !isValid2;
							vector = (Vector3)num11;
							num18 = num9;
							if (!flag20)
							{
								// not recovered: Unmanaged memory load: [A1DAC0]
								nint num20 = 0;
								// not recovered: Unmanaged memory load: [A1DE44]
								bool flag21 = inputDevice.SendHapticImpulse(0u, num20, 0f);
								// not recovered: Unmanaged memory load: [A1DAC0]
								vector = (Vector3)0;
								// not recovered: Unmanaged memory load: [A1DE44]
								num18 = 0f;
							}
						}
					}
					else
					{
						num7 = num4;
						vector = (Vector3)num11;
						num18 = num9;
					}
					goto IL_0be0;
				}
			}
			goto IL_0aaa;
			IL_0be0:
			bool[] array5 = _0024bmDZIa;
			if (_0024bmDZIa == null)
			{
				break;
			}
			bool flag22 = num6 < array5.Length;
			object obj28 = !flag22;
			if (obj28 != null)
			{
				goto IL_0a84;
			}
			object obj29 = _0024bmDZIa + num6;
			inputDevice = deviceAtXRNode;
			num4 = num7;
			num5 = (float)vector;
			num3 = num12;
			num2 = num18;
			goto IL_0aaa;
			IL_0aaa:
			num6++;
			if (num6 == 2)
			{
				if (num4 != _0024xEzOEk)
				{
					_0024xEzOEk = num4;
					_0024RUHgSh();
				}
				bool flag23 = num4 < 0;
				int num21 = num4 ^ num4;
				int num22 = num4 & num21;
				bool flag24 = num22 < 0;
				bool flag25 = flag23 == flag24;
				object obj30 = obj10 & flag25;
				if ((nint)obj30 == 1)
				{
					IEnumerator routine = _0024uBZwJi(num4);
					Coroutine coroutine = StartCoroutine(routine);
				}
				return;
			}
			continue;
			end_IL_0c09:
			break;
		}
		goto IL_0a76;
	}

	[Token(Token = "0x6000F97")]
	[Address(RVA = "0x19FB7C0", Offset = "0x19F77C0", Length = "0x17C")]
	private Transform _0024eZseCW(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		if (!flag2)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v90 @ X0_v25+98]
			object obj6 = 0;
			object obj7 = obj6;
			if (obj6 == null)
			{
				goto IL_01bf;
			}
			// not recovered: Unmanaged memory load: [v94 @ X8_v17+40]
			obj4 = (UnityEngine.Object)0;
		}
		object obj8;
		if ((bool)obj4)
		{
			if (_1 != 0)
			{
				if ((object)obj4 == null)
				{
					goto IL_01bf;
				}
				obj8 = obj4 + 64;
				if (!(UnityEngine.Object)obj8)
				{
					goto IL_00f7;
				}
			}
			else
			{
				if ((object)obj4 == null)
				{
					goto IL_01bf;
				}
				obj8 = obj4 + 56;
				bool flag3 = (UnityEngine.Object)obj8;
				bool flag4 = !flag3;
				object obj9 = !flag4;
				if (obj9 == null)
				{
					goto IL_018b;
				}
			}
			goto IL_0216;
		}
		if (_1 != 0)
		{
			goto IL_00f7;
		}
		goto IL_018b;
		IL_00f7:
		if ((object)_0024ttkkCp == null)
		{
			goto IL_01bf;
		}
		obj8 = _0024ttkkCp + 64;
		goto IL_0216;
		IL_01bf:
		return (Transform)(object)new NullReferenceException();
		IL_018b:
		if ((object)_0024ttkkCp == null)
		{
			goto IL_01bf;
		}
		obj8 = _0024ttkkCp + 72;
		goto IL_0216;
		IL_0216:
		return (Transform)obj8;
	}

	[Token(Token = "0x6000F98")]
	[Address(RVA = "0x19FB93C", Offset = "0x19F793C", Length = "0x154")]
	private void _0024RUHgSh()
	{
		Transform[] array = pedestals;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = 0;
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return;
			}
			bool flag = num < array.Length;
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			object obj4 = array + num;
			bool flag2 = obj2 == null;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v259 @ X8_v7+20]
			if ((bool)(UnityEngine.Object)0)
			{
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024JjcDWJ;
				if (num < list._size)
				{
					System.__Canon _Canon = list[num];
					if ((bool)(UnityEngine.Object)(object)_Canon)
					{
						System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024JjcDWJ)[num];
						Transform transform = ((GameObject)(object)_Canon2).transform;
						object obj6 = obj;
						double num2;
						if (num == _0024xEzOEk)
						{
							// not recovered: Unmanaged memory load: [A1DE10]
							num2 = 0.0;
						}
						else
						{
							num2 = 1.0;
						}
						// not recovered: Unmanaged memory load: [v300 @ X8_v12+98]
						object obj7 = 0;
						double num3 = num2;
						// not recovered: Unmanaged memory load: [v294 @ X8_v13+C]
						Vector3 localScale = (Vector3)(num3 * 0);
						transform.localScale = localScale;
					}
				}
			}
			array = pedestals;
			num++;
			bool flag3 = pedestals == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[IteratorStateMachine(typeof(_0024cC))]
	[Token(Token = "0x6000F99")]
	[Address(RVA = "0x19FBB0C", Offset = "0x19F7B0C", Length = "0x7C")]
	private IEnumerator _0024RtSDdf(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7468]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[IteratorStateMachine(typeof(_0024CC))]
	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0x19FBA90", Offset = "0x19F7A90", Length = "0x7C")]
	private IEnumerator _0024uBZwJi(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7460]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 40;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000F9B")]
	[Address(RVA = "0x19FBBD8", Offset = "0x19F7BD8", Length = "0x180")]
	private void _0024JWLRVE(bool _1)
	{
		if (!_0024ttkkCp)
		{
			return;
		}
		Player player = _0024ttkkCp;
		player.disableMovement = _1;
		if ((bool)_0024OMVCfT)
		{
			if (_1)
			{
				RigidbodyConstraints constraints = _0024OMVCfT.constraints;
				_0024bchSSG = constraints;
				bool useGravity = _0024OMVCfT.useGravity;
				_0024wwqtey = useGravity;
				_0024OMVCfT.useGravity = false;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v153 @ X8_v16+98]
				object obj3 = 0;
				_0024OMVCfT.linearVelocity = (Vector3)obj3;
				_0024OMVCfT.constraints = RigidbodyConstraints.FreezeAll;
			}
			else
			{
				_0024OMVCfT.constraints = _0024bchSSG;
				_0024OMVCfT.useGravity = _0024wwqtey;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v150 @ X8_v9+98]
				object obj6 = 0;
				_0024OMVCfT.linearVelocity = (Vector3)obj6;
			}
		}
	}

	[Token(Token = "0x6000F9C")]
	[Address(RVA = "0x19F9578", Offset = "0x19F5578", Length = "0xEC")]
	private void _0024KRDFKO(Transform _1)
	{
		if ((bool)_1 && (bool)_0024ttkkCp)
		{
			Vector3 position = _1.position;
			Vector3 eulerAngles = _1.eulerAngles;
			Vector3 _2 = default;
			float _3 = default;
			TeleportFade._0024TMDkee(_0024ttkkCp, _2, _3);
		}
	}

	[Token(Token = "0x6000F9D")]
	[Address(RVA = "0x19FBD58", Offset = "0x19F7D58", Length = "0x34C")]
	private void _0024wCxPjg()
	{
		object obj = this + 232;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null && (bool)status)
		{
			Transform transform = status.transform;
			Transform parent = transform.parent;
			if ((bool)parent)
			{
				bool flag3 = bar;
				bool flag4 = !flag3;
				UnityEngine.Object obj3 = null;
				if (!flag4)
				{
					Transform parent2 = bar.parent;
					// not recovered: Unmanaged memory load: [3CD7470]
					object obj4 = 0;
					// not recovered: Method not found @1E45BD8
					UnityEngine.Object obj5 = default;
					obj3 = obj5;
				}
				if (!obj3)
				{
					return;
				}
				Transform transform2 = status.transform;
				Transform parent3 = transform2.parent;
				// not recovered: Unmanaged memory load: [3CD4C48]
				object obj6 = 0;
				object obj7 = obj6;
				TextMeshPro textMeshPro = status;
				// not recovered: Unmanaged memory load: [v283 @ X8_v18+98]
				object obj8 = 0;
				Material sharedMaterial = ((Renderer)obj3).sharedMaterial;
				// not recovered: Unmanaged memory load: [v401 @ X8_v19+10]
				LoadingBoard loadingBoard = LoadingBoard._0024XgFnJz(parent3, (Vector3)0, seatHeight, ((TMP_Text)textMeshPro).m_fontAsset, picture, sharedMaterial);
				_0024xbGSMv = loadingBoard;
				// not recovered: Method not found @1833880
				TextMeshPro textMeshPro2 = title;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj9 = 0;
				nint num = (nint)textMeshPro2;
				// not recovered: Indirect call: [v285 @ X8_v23 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				TextMeshPro textMeshPro3 = status;
				nint num2 = (nint)textMeshPro3;
				// not recovered: Indirect call: [v123 @ X8_v24 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			}
		}
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		GameObject gameObject = ((Component)obj).gameObject;
		bool flag5 = _0024uJNaVh._0024ZMneaX;
		object obj10 = !flag5;
		bool active = (byte)(1 & obj10) != 0;
		gameObject.SetActive(active);
		float[] array = _0024xwvARl;
		bool flag6 = array.Length < 1;
		object obj11 = 0;
		if (!flag6)
		{
			object obj12 = ~array.Length;
			object obj13 = array.Length & obj12;
			object obj14 = array.Length & 0xFFFFFFFFL;
			object obj15 = array + 32;
			do
			{
				if (obj14 != null)
				{
					obj15 += 4;
					obj14--;
					obj11 = 0 + obj15;
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				throw new NullReferenceException();
			}
			while ((nint)obj13 != 1);
		}
		string _ = _0024VRnlMQ(out var _2);
		float[] array2 = _0024xwvARl;
		float _3 = (float)obj11 / (float)array2.Length;
		_0024xbGSMv._0024UTzBHu(_, _3, _2);
	}

	[Token(Token = "0x6000F9E")]
	[Address(RVA = "0x19FC0A4", Offset = "0x19F80A4", Length = "0x3B0")]
	private string _0024VRnlMQ(out LoadingBoard.Tone _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C48]
		object obj = 0;
		_1.value__ = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+8]
		object obj8;
		if ((nint)0 != 0)
		{
			int num = _0024OuRpsO;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+18]
			if ((nint)num >= (nint)0)
			{
				// not recovered: Unmanaged memory load: [3CD7488]
				return (string)0;
			}
			if (_0024OuRpsO <= 3)
			{
				int num2 = ~_0024OuRpsO;
				int num3 = _0024OuRpsO & num2;
				// not recovered: Unmanaged memory load: [v54 @ X8_v5+18]
				bool flag = (nint)num3 < (nint)0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v53 @ X8_v4+8]
					object obj6 = (nint)0 + (nint)num3;
					// not recovered: Unmanaged memory load: [v210 @ X8_v11+20]
					return (string)0;
				}
				goto IL_0425;
			}
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CD7478]
			obj8 = 0;
			object obj9 = obj7;
			// not recovered: Unmanaged memory load: [v232 @ X8_v16+98]
			object obj10 = 0;
			UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
			if (_0024mgHCdO._0024yOjqiO)
			{
				_1.value__ = 2;
				object obj12 = obj8;
				// not recovered: Unmanaged memory load: [v330 @ X0_v63+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v211 @ X8_v57+30]
				return (string)0;
			}
			if (!(UnityEngine.Object)obj10)
			{
				goto IL_04bf;
			}
			if (obj10 != null)
			{
				if (!((RoomManager)obj10)._0024lcpame)
				{
					goto IL_04bf;
				}
				_1.value__ = 1;
				string text = RoomManager._0024nlBMfZ;
				// not recovered: Unmanaged memory load: [v127 @ X21_v7 (UnityEngine.Object)+88]
				string text2 = (string)0;
				// not recovered: Unmanaged memory load: [v127 @ X21_v7 (UnityEngine.Object)+88]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD7498]
					object obj14 = 0;
					string text4;
					if (text2._stringLength > 0)
					{
						// not recovered: Unmanaged memory load: [3CD74A0]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [v127 @ X21_v7 (UnityEngine.Object)+88]
						string text3 = (string)obj15 + (string)0;
						text4 = text3;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj16 = 0;
						text4 = (string)obj16;
					}
					return (string)obj14 + text + text4;
				}
			}
		}
		goto IL_0417;
		IL_0425:
		return (string)(object)new IndexOutOfRangeException();
		IL_04bf:
		object obj17 = obj8;
		// not recovered: Unmanaged memory load: [v392 @ X0_v29+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v356 @ X8_v24+38]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v356 @ X8_v24+38]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v123 @ X8_v25+10]
			if ((nint)0 == 0)
			{
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v363 @ X8_v27+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v364 @ X8_v28+8]
				object obj22 = 0;
				// not recovered: Unmanaged memory load: [v364 @ X8_v28+8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v125 @ X8_v29+18]
					bool flag2 = (nint)0 < (nint)4;
					object obj23 = !flag2;
					// not recovered: Unmanaged memory load: [v125 @ X8_v29+18]
					object obj24 = -4;
					bool flag3 = obj24 == null;
					object obj25 = ~obj23;
					object obj26 = obj25 | flag3;
					if (obj26 == null)
					{
						string text5 = _0024mgHCdO._0024qpRVuG;
						// not recovered: Unmanaged memory load: [3CD7480]
						object obj27 = 0;
						// not recovered: Unmanaged memory load: [3CD6268]
						object obj28 = 0;
						// not recovered: Unmanaged memory load: [v125 @ X8_v29+40]
						return (string)0 + (string)obj27 + text5 + (string)obj28;
					}
					goto IL_0425;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v392 @ X0_v29+98]
				object obj29 = 0;
				// not recovered: Unmanaged memory load: [v124 @ X8_v35+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD7490]
					object value = 0;
					// not recovered: Unmanaged memory load: [v124 @ X8_v35+38]
					bool flag4 = ((string)0).StartsWith((string)value);
					bool flag5 = !flag4;
					object obj30 = !flag5;
					if (obj30 == null)
					{
						_1.value__ = 1;
					}
					object obj31 = obj8;
					// not recovered: Unmanaged memory load: [v424 @ X0_v34+98]
					object obj32 = 0;
					// not recovered: Unmanaged memory load: [v212 @ X8_v42+38]
					return (string)0;
				}
			}
		}
		goto IL_0417;
		IL_0417:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0425;
	}

	[Token(Token = "0x6000F9F")]
	[Address(RVA = "0x19FC454", Offset = "0x19F8454", Length = "0x98")]
	private void LateUpdate()
	{
		if (~(_0024kfgjds ? 1u : 0u) != 0 || (int)(_0024dIlSQi & 0x80000000L) == 0)
		{
			return;
		}
		bool flag = TeleportFade._0024ZMneaX;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			bool flag3 = (byte)(~(_0024YsWynl ? 1u : 0u)) != 0;
			object obj2 = !flag3;
			if ((obj2 != null || _0024qmIsJu()) && _0024RDPaOs)
			{
				_0024jDGlar();
			}
		}
	}

	[Token(Token = "0x6000FA0")]
	[Address(RVA = "0x19FC4EC", Offset = "0x19F84EC", Length = "0x23C")]
	public MatchFlow()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD74A8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5768]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6AB0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD74B0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD74C0]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [A1E250]
		beamLength = 0f;
		// not recovered: Unmanaged memory load: [A1C968]
		spotPower = (Vector2)0;
		// not recovered: Unmanaged memory load: [A1F060]
		choiceSpot = (Vector3)0;
		// not recovered: Unmanaged memory load: [A20820]
		_ = 0;
		_ = 1072483533;
		// not recovered: Unmanaged memory load: [A21040]
		musicVolume = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 224;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 240;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj11 = this + 248;
		object obj12 = default;
		obj11 = obj12;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj13 = this + 256;
		_0024JjcDWJ = (List<GameObject>)(object)list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj14 = this + 264;
		_0024CSkFmi = (List<_0024mXlxUE>)(object)list2;
		// not recovered: Method not found @1833880
		_0024dIlSQi = -1;
		_0024OuRpsO = -1;
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array = default;
		_0024oIqFVX = array;
		object obj15 = this + 360;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj16 = this + 368;
		_0024fzjsan = (List<XRInputSubsystem>)(object)list3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000FA1")]
	[Address(RVA = "0x19FC728", Offset = "0x19F8728", Length = "0x440")]
	static MatchFlow()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD74E0]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v124 @ X20_v4-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD74E8]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v242 @ X20_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v242 @ X20_v6-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CD74F0]
					object obj12 = 0;
					object obj13 = obj4 + 48;
					obj13 = obj12;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v243 @ X20_v8-18]
					object obj14 = 0 & 0xFFFFFFFCL;
					if (obj14 != null)
					{
						// not recovered: Unmanaged memory load: [3CD74D0]
						object obj15 = 0;
						object obj16 = obj4 + 56;
						obj16 = obj15;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v104 @ X20_v10-20]
						bool flag3 = (nint)0 < (nint)4;
						object obj17 = !flag3;
						// not recovered: Unmanaged memory load: [v104 @ X20_v10-20]
						object obj18 = -4;
						bool flag4 = obj18 == null;
						object obj19 = ~obj17;
						object obj20 = obj19 | flag4;
						if (obj20 == null)
						{
							// not recovered: Unmanaged memory load: [3CD74D8]
							object obj21 = 0;
							// not recovered: Unmanaged memory load: [3CD4C48]
							object obj22 = 0;
							object obj23 = obj4 + 64;
							obj23 = obj21;
							// not recovered: Method not found @1833880
							object obj24 = obj22;
							// not recovered: Unmanaged memory load: [v372 @ X8_v20+98]
							object obj25 = 0;
							// not recovered: Unmanaged memory load: [v372 @ X8_v20+98]
							object obj26 = (nint)0 + (nint)8;
							// not recovered: Method not found @1833880
							object obj27 = obj22;
							// not recovered: Unmanaged memory load: [v381 @ X8_v22+98]
							object obj28 = 0;
							// not recovered: Unmanaged memory load: [A1D168]
							_ = 0;
							_ = 1076677837;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [v107 @ X0_v22+18]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [3CD68A0]
								object obj29 = 0;
								object obj31 = default;
								object obj30 = obj31 + 32;
								obj30 = obj29;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v244 @ X20_v12-8]
								object obj32 = 0 & 0xFFFFFFFEL;
								if (obj32 != null)
								{
									// not recovered: Unmanaged memory load: [3CD64C8]
									object obj33 = 0;
									object obj34 = obj31 + 40;
									obj34 = obj33;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v245 @ X20_v14-10]
									bool flag5 = (nint)0 < (nint)2;
									object obj35 = !flag5;
									// not recovered: Unmanaged memory load: [v245 @ X20_v14-10]
									object obj36 = -2;
									bool flag6 = obj36 == null;
									object obj37 = ~obj35;
									object obj38 = obj37 | flag6;
									if (obj38 == null)
									{
										// not recovered: Unmanaged memory load: [3CD54F8]
										object obj39 = 0;
										object obj40 = obj31 + 48;
										obj40 = obj39;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v246 @ X20_v16-18]
										object obj41 = 0 & 0xFFFFFFFCL;
										if (obj41 != null)
										{
											// not recovered: Unmanaged memory load: [3CD63E0]
											object obj42 = 0;
											object obj43 = obj31 + 56;
											obj43 = obj42;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v247 @ X20_v18-20]
											bool flag7 = (nint)0 < (nint)4;
											object obj44 = !flag7;
											// not recovered: Unmanaged memory load: [v247 @ X20_v18-20]
											object obj45 = -4;
											bool flag8 = obj45 == null;
											object obj46 = ~obj44;
											object obj47 = obj46 | flag8;
											if (obj47 == null)
											{
												// not recovered: Unmanaged memory load: [3CD6700]
												object obj48 = 0;
												object obj49 = obj31 + 64;
												obj49 = obj48;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v248 @ X20_v20-28]
												bool flag9 = (nint)0 < (nint)5;
												object obj50 = !flag9;
												// not recovered: Unmanaged memory load: [v248 @ X20_v20-28]
												object obj51 = -5;
												bool flag10 = obj51 == null;
												object obj52 = ~obj50;
												object obj53 = obj52 | flag10;
												if (obj53 == null)
												{
													// not recovered: Unmanaged memory load: [3CD66F0]
													object obj54 = 0;
													object obj55 = obj31 + 72;
													obj55 = obj54;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v249 @ X20_v22-30]
													bool flag11 = (nint)0 < (nint)6;
													object obj56 = !flag11;
													// not recovered: Unmanaged memory load: [v249 @ X20_v22-30]
													object obj57 = -6;
													bool flag12 = obj57 == null;
													object obj58 = ~obj56;
													object obj59 = obj58 | flag12;
													if (obj59 == null)
													{
														// not recovered: Unmanaged memory load: [3CD6720]
														object obj60 = 0;
														object obj61 = obj31 + 80;
														obj61 = obj60;
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [v250 @ X20_v24-38]
														object obj62 = 0 & 0xFFFFFFF8L;
														if (obj62 != null)
														{
															// not recovered: Unmanaged memory load: [3CD66D0]
															object obj63 = 0;
															object obj64 = obj31 + 88;
															obj64 = obj63;
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [v251 @ X20_v26-40]
															bool flag13 = (nint)0 < (nint)8;
															object obj65 = !flag13;
															// not recovered: Unmanaged memory load: [v251 @ X20_v26-40]
															object obj66 = -8;
															bool flag14 = obj66 == null;
															object obj67 = ~obj65;
															object obj68 = obj67 | flag14;
															if (obj68 == null)
															{
																// not recovered: Unmanaged memory load: [3CD6760]
																object obj69 = 0;
																object obj70 = obj31 + 96;
																obj70 = obj69;
																// not recovered: Method not found @1833880
																// not recovered: Unmanaged memory load: [v252 @ X20_v28-48]
																bool flag15 = (nint)0 < (nint)9;
																object obj71 = !flag15;
																// not recovered: Unmanaged memory load: [v252 @ X20_v28-48]
																object obj72 = -9;
																bool flag16 = obj72 == null;
																object obj73 = ~obj71;
																object obj74 = obj73 | flag16;
																if (obj74 == null)
																{
																	// not recovered: Unmanaged memory load: [3CD63F8]
																	object obj75 = 0;
																	object obj76 = obj31 + 104;
																	obj76 = obj75;
																	// not recovered: Method not found @1833880
																	// not recovered: Unmanaged memory load: [v253 @ X20_v30-50]
																	bool flag17 = (nint)0 < (nint)10;
																	object obj77 = !flag17;
																	// not recovered: Unmanaged memory load: [v253 @ X20_v30-50]
																	object obj78 = -10;
																	bool flag18 = obj78 == null;
																	object obj79 = ~obj77;
																	object obj80 = obj79 | flag18;
																	if (obj80 == null)
																	{
																		// not recovered: Unmanaged memory load: [3CD66F8]
																		object obj81 = 0;
																		object obj82 = obj31 + 112;
																		obj82 = obj81;
																		// not recovered: Method not found @1833880
																		// not recovered: Unmanaged memory load: [v254 @ X20_v32-58]
																		bool flag19 = (nint)0 < (nint)11;
																		object obj83 = !flag19;
																		// not recovered: Unmanaged memory load: [v254 @ X20_v32-58]
																		object obj84 = -11;
																		bool flag20 = obj84 == null;
																		object obj85 = ~obj83;
																		object obj86 = obj85 | flag20;
																		if (obj86 == null)
																		{
																			// not recovered: Unmanaged memory load: [3CD6748]
																			object obj87 = 0;
																			object obj88 = obj31 + 120;
																			obj88 = obj87;
																			// not recovered: Method not found @1833880
																			object obj89 = obj22;
																			// not recovered: Unmanaged memory load: [v465 @ X8_v60+98]
																			object obj90 = 0;
																			// not recovered: Unmanaged memory load: [v465 @ X8_v60+98]
																			object obj91 = (nint)0 + (nint)32;
																			// not recovered: Method not found @1833880
																			return;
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
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
