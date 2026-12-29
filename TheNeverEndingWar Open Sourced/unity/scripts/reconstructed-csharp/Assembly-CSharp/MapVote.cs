using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x20001C5")]
public class MapVote : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001C6")]
	public class Map
	{
		[Token(Token = "0x40013A4")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x40013A5")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] gorillaSpawns;

		[Token(Token = "0x40013A6")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] capuchinSpawns;

		[Token(Token = "0x40013A7")]
		[FieldOffset(Offset = "0x28")]
		public BoxCollider gorillaSafe;

		[Token(Token = "0x40013A8")]
		[FieldOffset(Offset = "0x30")]
		public BoxCollider capuchinSafe;

		[Token(Token = "0x40013A9")]
		[FieldOffset(Offset = "0x38")]
		public float spawnSpread;

		[Token(Token = "0x40013AA")]
		[FieldOffset(Offset = "0x3C")]
		public bool closed;

		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x19F7A84", Offset = "0x19F3A84", Length = "0x64")]
		public Map()
		{
			// not recovered: Unmanaged memory load: [3CD7300]
			object obj = 0;
			object obj2 = this + 16;
			obj2 = obj;
			// not recovered: Method not found @1833880
			spawnSpread = 1.2f;
			base._002Ector();
		}
	}

	[Token(Token = "0x20001C7")]
	private class _0024NfgsOl
	{
		[Token(Token = "0x40013AB")]
		[FieldOffset(Offset = "0x10")]
		public byte[] _0024Zejkzw;

		[Token(Token = "0x40013AC")]
		[FieldOffset(Offset = "0x18")]
		public int _0024qRwTSV;

		[Token(Token = "0x40013AD")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024CxyTrM;

		[Token(Token = "0x40013AE")]
		[FieldOffset(Offset = "0x20")]
		public float _0024VImxqn;

		[Token(Token = "0x40013AF")]
		[FieldOffset(Offset = "0x24")]
		public int _0024CYwoNA;

		[Token(Token = "0x40013B0")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024OMLJpc;

		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x19F2AE0", Offset = "0x19EEAE0", Length = "0x8")]
		public _0024NfgsOl()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400134E")]
	private static MapVote _0024taarnF;

	[Token(Token = "0x400134F")]
	public const byte _0024ovnvHZ = 20;

	[Token(Token = "0x4001350")]
	public const byte _0024geeIPA = 21;

	[Token(Token = "0x4001351")]
	[FieldOffset(Offset = "0x20")]
	public Map[] maps;

	[Token(Token = "0x4001352")]
	[FieldOffset(Offset = "0x28")]
	public Transform[] lobbySpawns;

	[Token(Token = "0x4001353")]
	[FieldOffset(Offset = "0x30")]
	public Transform lobbyArea;

	[Token(Token = "0x4001354")]
	[FieldOffset(Offset = "0x38")]
	public float lobbySpread;

	[Token(Token = "0x4001355")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] pads;

	[Token(Token = "0x4001356")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 padSize;

	[Token(Token = "0x4001357")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro board;

	[Token(Token = "0x4001358")]
	[FieldOffset(Offset = "0x60")]
	public TextMeshPro timerText;

	[Token(Token = "0x4001359")]
	[FieldOffset(Offset = "0x68")]
	public TextMeshPro infoText;

	[Token(Token = "0x400135A")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshPro[] padLabels;

	[Token(Token = "0x400135B")]
	[FieldOffset(Offset = "0x78")]
	public TextMeshPro[] voteTexts;

	[Token(Token = "0x400135C")]
	[FieldOffset(Offset = "0x80")]
	public Renderer[] padLights;

	[Token(Token = "0x400135D")]
	[FieldOffset(Offset = "0x88")]
	public Color padIdle;

	[Token(Token = "0x400135E")]
	[FieldOffset(Offset = "0x98")]
	public Color padPicked;

	[Token(Token = "0x400135F")]
	[FieldOffset(Offset = "0xA8")]
	public Color padLocked;

	[Token(Token = "0x4001360")]
	[FieldOffset(Offset = "0xB8")]
	public Material fadeMaterial;

	[Token(Token = "0x4001361")]
	[FieldOffset(Offset = "0xC0")]
	public float voteTime;

	[Token(Token = "0x4001362")]
	[FieldOffset(Offset = "0xC4")]
	public float modeTime;

	[Token(Token = "0x4001363")]
	[FieldOffset(Offset = "0xC8")]
	public float allVotedTime;

	[Token(Token = "0x4001364")]
	[FieldOffset(Offset = "0xD0")]
	public Transform[] mapCards;

	[Token(Token = "0x4001365")]
	[FieldOffset(Offset = "0xD8")]
	public Transform[] modeCards;

	[Token(Token = "0x4001366")]
	[FieldOffset(Offset = "0xE0")]
	public float matchTime;

	[Token(Token = "0x4001367")]
	[FieldOffset(Offset = "0xE4")]
	public float padCooldown;

	[Token(Token = "0x4001368")]
	public const byte _0024RTgTEF = 45;

	[Token(Token = "0x4001369")]
	public const byte _0024oSfSmM = 46;

	[Token(Token = "0x400136A")]
	[FieldOffset(Offset = "0xE8")]
	public float askEvery;

	[Token(Token = "0x400136B")]
	[FieldOffset(Offset = "0xEC")]
	public float hostQuiet;

	[Token(Token = "0x400136C")]
	[FieldOffset(Offset = "0xF0")]
	private readonly Dictionary<string, _0024NfgsOl> _0024lgedBM;

	[Token(Token = "0x400136D")]
	[FieldOffset(Offset = "0xF8")]
	private readonly byte[] _0024ScvrHs;

	[Token(Token = "0x400136E")]
	[FieldOffset(Offset = "0x100")]
	private float _0024Ppxhyw;

	[Token(Token = "0x400136F")]
	[FieldOffset(Offset = "0x104")]
	private float _0024CJNlhI;

	[Token(Token = "0x4001370")]
	[FieldOffset(Offset = "0x108")]
	private float _0024QFEJjM;

	[Token(Token = "0x4001371")]
	[FieldOffset(Offset = "0x10C")]
	private float _0024swHltg;

	[Token(Token = "0x4001372")]
	[FieldOffset(Offset = "0x110")]
	private int _0024bqQNyy;

	[Token(Token = "0x4001373")]
	[FieldOffset(Offset = "0x114")]
	private int _0024tHepou;

	[Token(Token = "0x4001374")]
	[FieldOffset(Offset = "0x118")]
	private float _0024MCorJX;

	[Token(Token = "0x4001375")]
	[FieldOffset(Offset = "0x11C")]
	private int _0024CDRCzP;

	[Token(Token = "0x4001376")]
	[FieldOffset(Offset = "0x120")]
	private int[] _0024KlejpE;

	[Token(Token = "0x4001377")]
	[FieldOffset(Offset = "0x128")]
	private float _0024rpryjo;

	[Token(Token = "0x4001378")]
	[FieldOffset(Offset = "0x12C")]
	private float _0024RRAluS;

	[Token(Token = "0x4001379")]
	[FieldOffset(Offset = "0x130")]
	private bool _0024tLFzXc;

	[Token(Token = "0x400137A")]
	[FieldOffset(Offset = "0x134")]
	private float _0024SnRXZg;

	[Token(Token = "0x400137B")]
	[FieldOffset(Offset = "0x138")]
	private bool _0024FICTKE;

	[Token(Token = "0x400137C")]
	[FieldOffset(Offset = "0x13C")]
	private int _0024kVySEe;

	[Token(Token = "0x400137D")]
	[FieldOffset(Offset = "0x140")]
	private float _0024fHmMBs;

	[Token(Token = "0x400137E")]
	[FieldOffset(Offset = "0x148")]
	private string _0024VELNFm;

	[Token(Token = "0x400137F")]
	[FieldOffset(Offset = "0x150")]
	private string _0024aZOHwU;

	[Token(Token = "0x4001380")]
	[FieldOffset(Offset = "0x158")]
	private float _0024GUTsKi;

	[Token(Token = "0x4001381")]
	[FieldOffset(Offset = "0x15C")]
	private float _0024NkrkDA;

	[Token(Token = "0x4001382")]
	[FieldOffset(Offset = "0x160")]
	public float leaderPatience;

	[Token(Token = "0x4001383")]
	[FieldOffset(Offset = "0x168")]
	private readonly Dictionary<string, float> _0024nxLVGA;

	[Token(Token = "0x4001384")]
	[FieldOffset(Offset = "0x170")]
	private float _0024WAIhLi;

	[Token(Token = "0x4001385")]
	[FieldOffset(Offset = "0x174")]
	private float _0024nYAQTu;

	[Token(Token = "0x4001386")]
	[FieldOffset(Offset = "0x178")]
	private string _0024mzfyiQ;

	[Token(Token = "0x4001387")]
	[FieldOffset(Offset = "0x180")]
	private ushort _0024jWBtsT;

	[Token(Token = "0x4001388")]
	[FieldOffset(Offset = "0x182")]
	private ushort _0024eXJUYO;

	[Token(Token = "0x4001389")]
	[FieldOffset(Offset = "0x184")]
	private float _0024XyEUcF;

	[Token(Token = "0x400138A")]
	[FieldOffset(Offset = "0x188")]
	private float _0024qJnxvT;

	[Token(Token = "0x400138B")]
	[FieldOffset(Offset = "0x18C")]
	private bool _0024WqITfF;

	[Token(Token = "0x400138C")]
	[FieldOffset(Offset = "0x190")]
	private float _0024ubdjVh;

	[Token(Token = "0x400138D")]
	[FieldOffset(Offset = "0x194")]
	private float _0024lAuNDB;

	[Token(Token = "0x400138E")]
	[FieldOffset(Offset = "0x198")]
	private float _0024pTlmac;

	[Token(Token = "0x400138F")]
	[FieldOffset(Offset = "0x1A0")]
	private string _0024qkqfQB;

	[Token(Token = "0x4001390")]
	[FieldOffset(Offset = "0x1A8")]
	private readonly Dictionary<string, int> _0024kKOncL;

	[Token(Token = "0x4001391")]
	[FieldOffset(Offset = "0x1B0")]
	private readonly byte[] _0024EDhKVv;

	[Token(Token = "0x4001392")]
	[FieldOffset(Offset = "0x1B8")]
	private MaterialPropertyBlock _0024jcOuBs;

	[Token(Token = "0x4001393")]
	[FieldOffset(Offset = "0x1C0")]
	private AudioSource _0024BLanoJ;

	[Token(Token = "0x4001394")]
	[FieldOffset(Offset = "0x1C8")]
	private readonly Transform[] _0024xAnOKg;

	[Token(Token = "0x4001395")]
	[FieldOffset(Offset = "0x1D0")]
	private float _0024wdmfnY;

	[Token(Token = "0x4001396")]
	[FieldOffset(Offset = "0x1D4")]
	private bool _0024jgVvhp;

	[Token(Token = "0x4001397")]
	[FieldOffset(Offset = "0x1D5")]
	private bool _0024Shxmwv;

	[Token(Token = "0x4001398")]
	[FieldOffset(Offset = "0x1D8")]
	private int _0024DOWDCx;

	[Token(Token = "0x4001399")]
	[FieldOffset(Offset = "0x1DC")]
	private float _0024BFtLtT;

	[Token(Token = "0x400139A")]
	[FieldOffset(Offset = "0x1E0")]
	private Vector3[] _0024NRrXYv;

	[Token(Token = "0x400139B")]
	[FieldOffset(Offset = "0x1E8")]
	private Vector3[] _0024PqxNer;

	[Token(Token = "0x400139C")]
	[FieldOffset(Offset = "0x1F0")]
	private Vector3 _0024nQQeuE;

	[Token(Token = "0x400139D")]
	[FieldOffset(Offset = "0x1FC")]
	private Vector3 _0024bEpeKx;

	[Token(Token = "0x400139E")]
	[FieldOffset(Offset = "0x208")]
	private string _0024cvGoXg;

	[Token(Token = "0x400139F")]
	[FieldOffset(Offset = "0x210")]
	private string _0024LIIKuO;

	[Token(Token = "0x40013A0")]
	[FieldOffset(Offset = "0x218")]
	private float _0024AvJPvy;

	[Token(Token = "0x40013A1")]
	[FieldOffset(Offset = "0x21C")]
	private float _0024TVxOwl;

	[Token(Token = "0x40013A2")]
	[FieldOffset(Offset = "0x220")]
	private float _0024NaVwlW;

	[Token(Token = "0x40013A3")]
	[FieldOffset(Offset = "0x224")]
	public float longestFollow;

	[Token(Token = "0x170001FC")]
	public static MapVote _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x19EF03C", Offset = "0x19EB03C", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (MapVote)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x19EF084", Offset = "0x19EB084", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001FD")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x19EF0DC", Offset = "0x19EB0DC", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v10+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+110]
					return (nint)0 == 0;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x170001FE")]
	public bool _0024RNniif
	{
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x19EF1B0", Offset = "0x19EB1B0", Length = "0x8")]
		get
		{
			return _0024tLFzXc;
		}
	}

	[Token(Token = "0x170001FF")]
	public int _0024rBVOZE
	{
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x19EF7F4", Offset = "0x19EB7F4", Length = "0x8")]
		get
		{
			return _0024bqQNyy;
		}
	}

	[Token(Token = "0x17000200")]
	public int _0024RDPaOs
	{
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x19EF7FC", Offset = "0x19EB7FC", Length = "0x8")]
		get
		{
			return _0024tHepou;
		}
	}

	[Token(Token = "0x17000201")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000F20")]
		[Address(RVA = "0x19EF804", Offset = "0x19EB804", Length = "0x20")]
		get
		{
			if (_0024bqQNyy != 0)
			{
				return false;
			}
			int num = ~_0024tHepou;
			return (byte)(num >> 31) != 0;
		}
	}

	[Token(Token = "0x17000202")]
	public float _0024WGppCI
	{
		[Token(Token = "0x6000F21")]
		[Address(RVA = "0x19EF824", Offset = "0x19EB824", Length = "0x3C")]
		get
		{
			bool flag = _0024MCorJX < 0f;
			float num = -1f;
			if (!flag)
			{
				float time = Time.time;
				num = _0024MCorJX - time;
				if (num < 0f)
				{
					num = 0f;
				}
			}
			return num;
		}
	}

	[Token(Token = "0x17000203")]
	private bool _0024OrCBuW
	{
		[Token(Token = "0x6000F22")]
		[Address(RVA = "0x19EF860", Offset = "0x19EB860", Length = "0x3C")]
		get
		{
			if (_0024mzfyiQ != null)
			{
				float time = Time.time;
				float num = time - _0024XyEUcF;
				float num2 = num - hostQuiet;
				return num2 < 0f;
			}
			return false;
		}
	}

	[Token(Token = "0x17000204")]
	private bool _0024IVYkWz
	{
		[Token(Token = "0x6000F23")]
		[Address(RVA = "0x19EF89C", Offset = "0x19EB89C", Length = "0x40")]
		get
		{
			if (~(_0024tLFzXc ? 1u : 0u) == 0 && ~(_0024FICTKE ? 1u : 0u) == 0 && _0024aZOHwU != null)
			{
				string text = _0024PxpxDo();
				return _0024aZOHwU != text;
			}
			return false;
		}
	}

	[Token(Token = "0x17000205")]
	private bool _0024qpRVuG
	{
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x19EF9E4", Offset = "0x19EB9E4", Length = "0x2C")]
		get
		{
			float time = Time.time;
			float num = time - _0024QFEJjM;
			float num2 = num - 5f;
			return num2 < 0f;
		}
	}

	[Token(Token = "0x17000206")]
	private bool _0024eBNpgR
	{
		[Token(Token = "0x6000F3B")]
		[Address(RVA = "0x19F1F9C", Offset = "0x19EDF9C", Length = "0x24")]
		get
		{
			float time = Time.time;
			float num = time - _0024NkrkDA;
			return num < 0f;
		}
	}

	[Token(Token = "0x6000F1C")]
	[Address(RVA = "0x19EF1B8", Offset = "0x19EB1B8", Length = "0x48")]
	public void _0024zbKrHR()
	{
		if (~(_0024tLFzXc ? 1u : 0u) == 0)
		{
			float time = Time.time;
			float num = _0024rpryjo;
			// not recovered: Unmanaged memory load: [A1D930]
			float num2 = num + 0f;
			if (time > num2)
			{
				_0024HSScGz(_1: false);
			}
		}
	}

	[Token(Token = "0x6000F1D")]
	[Address(RVA = "0x19EF3CC", Offset = "0x19EB3CC", Length = "0xEC")]
	public void _0024BPZROg(int _1)
	{
		if (~(_0024tLFzXc ? 1u : 0u) == 0 && _0024bqQNyy == 1)
		{
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v123 @ X8_v10+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				((GameModes)obj3)._0024AhDRrh(_1);
			}
			_0024mtDWfz(0, -1, -1f);
			_0024HSScGz(_1: true);
		}
	}

	[Token(Token = "0x6000F25")]
	[Address(RVA = "0x19EFA10", Offset = "0x19EBA10", Length = "0xE4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v55 @ X9_v1+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj6 = 0;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj7 = this + 440;
		_0024jcOuBs = materialPropertyBlock;
		// not recovered: Method not found @1833880
		Map[] array = maps;
		if (maps != null)
		{
			object obj8 = array.Length;
		}
		else
		{
			object obj8 = 0;
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 288;
		int[] array2 = default;
		_0024KlejpE = array2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000F26")]
	[Address(RVA = "0x19EFAF4", Offset = "0x19EBAF4", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7198]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6000F27")]
	[Address(RVA = "0x19EFB74", Offset = "0x19EBB74", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7198]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x6000F28")]
	[Address(RVA = "0x19EFBF4", Offset = "0x19EBBF4", Length = "0x2B0")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD71A0]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD4888]
					object obj3 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					AudioSource audioSource = default;
					_0024BLanoJ = audioSource;
					object obj4 = this + 448;
					// not recovered: Method not found @1833880
					if ((object)_0024BLanoJ != null)
					{
						_0024BLanoJ.playOnAwake = false;
						if ((object)_0024BLanoJ != null)
						{
							_0024BLanoJ.spatialBlend = 0f;
							Vector3[] array = _0024hvfkkL(mapCards);
							_0024NRrXYv = array;
							object obj5 = this + 480;
							// not recovered: Method not found @1833880
							Vector3[] array2 = _0024hvfkkL(modeCards);
							_0024PqxNer = array2;
							object obj6 = this + 488;
							// not recovered: Method not found @1833880
							Transform[] array3 = modeCards;
							if (modeCards == null || array3.Length < 2 || !array3[0])
							{
								goto IL_04f7;
							}
							Transform[] array4 = modeCards;
							if (modeCards != null)
							{
								if (!array4[1])
								{
									goto IL_04f7;
								}
								Transform[] array5 = modeCards;
								if (modeCards != null && (object)array5[0] != null)
								{
									Vector3 position = array5[0].position;
									Transform[] array6 = modeCards;
									if (modeCards != null && (object)array6[1] != null)
									{
										Vector3 position2 = array6[1].position;
										object obj8 = default;
										object obj7 = obj8 + obj8;
										Transform[] array7 = modeCards;
										object obj10 = default;
										object obj9 = obj10 + obj10;
										float num = 0f * 0.5f;
										double num2 = (double)obj7 * 0.5;
										double num3 = (double)obj9 * 0.5;
										_0024nQQeuE = (Vector3)num;
										if (modeCards != null && (object)array7[1] != null)
										{
											Vector3 position3 = array7[1].position;
											Transform[] array8 = modeCards;
											if (modeCards != null && (object)array8[0] != null)
											{
												Vector3 position4 = array8[0].position;
												float num4 = num - num;
												double num5 = num2 - num2;
												double num6 = num3 - num3;
												_0024bEpeKx = (Vector3)num4;
												goto IL_04f7;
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
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_04f7:
		_0024nHgUnV(0f);
		_0024rdYIDz();
	}

	[Token(Token = "0x6000F29")]
	[Address(RVA = "0x19F041C", Offset = "0x19EC41C", Length = "0x154")]
	private void _0024dhriqo()
	{
		// not recovered: Method not found @26BF84C
		_0024RRAluS = 0f;
		_0024CDRCzP = -1;
		float time = Time.time;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v128 @ X8_v7+98]
		object obj3 = 0;
		object obj4 = obj3;
		object obj5 = this + 328;
		// not recovered: Unmanaged memory load: [v61 @ X8_v9+58]
		object obj6 = -2;
		bool flag = (nint)obj6 < 0;
		// not recovered: Unmanaged memory load: [v61 @ X8_v9+58]
		object obj7 = (nint)0 ^ (nint)2;
		// not recovered: Unmanaged memory load: [v61 @ X8_v9+58]
		object obj8 = 0 ^ obj6;
		object obj9 = obj7 & obj8;
		bool flag2 = (nint)obj9 < 0;
		_0024FICTKE = false;
		bool flag3 = flag == flag2;
		object obj10 = !flag3;
		object obj11 = ~obj10;
		double num;
		if (obj11 == null)
		{
			// not recovered: Unmanaged memory load: [A1DE08]
			num = 0.0;
		}
		else
		{
			num = 2.5;
		}
		_0024fHmMBs = 0f;
		_0024VELNFm = null;
		float num2 = time + (float)num;
		_0024SnRXZg = num2;
		// not recovered: Method not found @1833880
		object obj12 = this + 336;
		_0024aZOHwU = null;
		// not recovered: Method not found @1833880
		_0024WAIhLi = 0f;
		_0024NkrkDA = 0f;
		float time2 = Time.time;
		_0024nYAQTu = time2;
		float time3 = Time.time;
		_0024GUTsKi = time3;
		// not recovered: Method not found @26BF84C
		object obj13 = this + 376;
		_0024mzfyiQ = null;
		// not recovered: Method not found @1833880
		_0024qJnxvT = -1f;
		// not recovered: Method not found @26BF84C
		object obj14 = this + 520;
		_0024cvGoXg = null;
		// not recovered: Unmanaged memory load: [A1E5A0]
		_0024Ppxhyw = 0f;
		// not recovered: Method not found @1833880
		object obj15 = this + 528;
		_0024LIIKuO = null;
		// not recovered: Method not found @1833880
		bool flag4 = _0024bLxmmn();
	}

	[Token(Token = "0x6000F2A")]
	[Address(RVA = "0x19F0854", Offset = "0x19EC854", Length = "0x6C")]
	private static long _0024upFznL()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = default;
		return dateTimeOffset.ToUnixTimeSeconds();
	}

	[Token(Token = "0x6000F2B")]
	[Address(RVA = "0x19F08C0", Offset = "0x19EC8C0", Length = "0x3D8")]
	private unsafe void _0024idRlWa()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3 || !((RoomManager)obj3)._0024jOehAC)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v68 @ X20_v4 (UnityEngine.Object)+69]
		if ((nint)0 != 0 || ~(_0024FICTKE ? 1u : 0u) != 0)
		{
			return;
		}
		bool flag = TrainingGrounds._0024TuhcKq;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 != null)
		{
			return;
		}
		if (~(_0024tLFzXc ? 1u : 0u) != 0)
		{
			if (_0024mzfyiQ == null)
			{
				return;
			}
			float time = Time.time;
			float num = time - _0024XyEUcF;
			float num2 = hostQuiet;
			if (!(num < hostQuiet))
			{
				return;
			}
			flag = false;
		}
		float num3 = _0024MCorJX;
		if (!(_0024MCorJX < 0f))
		{
			long num4 = _0024upFznL();
			float time2 = Time.time;
			num3 = _0024MCorJX - time2;
			// not recovered: Method not found @15D4870
		}
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj6 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Method not found @15D4AC4
		// not recovered: Unmanaged memory load: [3CD71C0]
		object obj7 = 0;
		// not recovered: Method not found @15D4AC4
		int num5 = this + 272;
		string text = ((int*)num5)->ToString();
		// not recovered: Method not found @15D4AC4
		// not recovered: Method not found @15D4AC4
		int num6 = this + 276;
		string text2 = ((int*)num6)->ToString();
		// not recovered: Method not found @15D4AC4
		// not recovered: Method not found @15D4AC4
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v372 @ X8_v18+98]
		object obj10 = 0;
		if ((bool)(UnityEngine.Object)obj10)
		{
		}
		int num7 = default;
		string text3 = num7.ToString();
		// not recovered: Method not found @15D4AC4
		string[] array = default;
		string text4 = string.Concat(array);
		if (text4 == _0024LIIKuO)
		{
			num3 = Time.time;
			float num2 = _0024AvJPvy;
			if (num3 < _0024AvJPvy)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj11 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array2 = default;
		int length = _0024ZlFhWa(array2, 0);
		long num8 = default;
		string text5 = num8.ToString();
		string text6 = Convert.ToBase64String(array2, 0, length);
		// not recovered: Unmanaged memory load: [3CD71B8]
		object obj12 = 0;
		string _ = text5 + (string)obj12 + text6;
		if (((RoomManager)obj3)._0024DUzifI(_))
		{
			object obj13 = this + 528;
			_0024LIIKuO = text4;
			// not recovered: Method not found @1833880
			float time3 = Time.time;
			object obj14 = ((_0024bqQNyy != 1) ? ((object)1125515264) : ((object)1117126656));
			float num9 = time3 + (float)obj14;
			_0024AvJPvy = num9;
		}
	}

	[Token(Token = "0x6000F2C")]
	[Address(RVA = "0x19F0F04", Offset = "0x19ECF04", Length = "0x180")]
	private unsafe static bool _0024hAJoxj(string _1, out long _2, out byte[] _3)
	{
		_2.m_value = 0L;
		ref byte[] reference = ref *(byte[]*)null;
		// not recovered: Method not found @1833880
		bool flag = _1 == null;
		byte[] array = null;
		if (flag)
		{
			goto IL_019e;
		}
		int num = _1.IndexOf(';');
		if (num < 1)
		{
			goto IL_0239;
		}
		string s = _1.Substring(0, num);
		bool flag2 = long.TryParse(s, out _2);
		bool flag3 = !flag2;
		bool result = false;
		if (!flag3)
		{
			int startIndex = num + 1;
			string s2 = _1.Substring(startIndex);
			byte[] array2 = Convert.FromBase64String(s2);
			reference = ref *(byte[]*)array2;
			// not recovered: Method not found @1833880
			byte[] array3 = reference;
			bool flag4 = reference == null;
			reference = ref *(byte[]*)null;
			array = array2;
			if (flag4)
			{
				goto IL_019e;
			}
			object obj = array3.Length - 3;
			bool flag5 = (nint)obj < 0;
			bool flag6 = obj == null;
			object obj2 = array3.Length ^ 3;
			object obj3 = array3.Length ^ obj;
			object obj4 = obj2 & obj3;
			bool flag7 = (nint)obj4 < 0;
			bool flag8 = flag5 == flag7;
			object obj5 = !flag6;
			bool flag9 = (byte)((flag8 & obj5) ? 1 : 0) != 0;
			result = flag9;
		}
		goto IL_02f4;
		IL_019e:
		NullReferenceException ex = new NullReferenceException();
		bool flag10 = (nint)array != 1;
		NullReferenceException ex2 = ex;
		if (!flag10)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj7 = default;
			object obj6 = obj7;
			// not recovered: Method not found @1834088
			object obj9 = default;
			object obj8 = obj9 & 1;
			if (obj8 != null)
			{
				// not recovered: Method not found @3AE3D80
				goto IL_0239;
			}
			// not recovered: Method not found @3AE3E10
			object obj10 = obj7;
			array = (byte[])(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			reference = ref *(byte[]*)null;
			NullReferenceException ex3 = default;
			ex2 = ex3;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0239:
		result = false;
		goto IL_02f4;
		IL_02f4:
		return result;
	}

	[Token(Token = "0x6000F2D")]
	[Address(RVA = "0x19F1084", Offset = "0x19ED084", Length = "0x178")]
	private bool _0024HBqJFo(string _1, bool _2, out byte[] _3, out float _4)
	{
		_4.m_value = -1f;
		if (!_0024hAJoxj(_1, out var _, out _3))
		{
			goto IL_01c1;
		}
		byte[] array = _3;
		if (_3 != null)
		{
			int[] array2 = _0024KlejpE;
			if (_0024KlejpE != null)
			{
				object obj = array2.Length + 4;
				if ((nint)obj <= array.Length)
				{
					if (array.Length == 0)
					{
						goto IL_03c5;
					}
					bool flag = array[0] < 1;
					object obj2 = !flag;
					object obj3 = array[0] - 1;
					bool flag2 = obj3 == null;
					object obj4 = !flag2;
					object obj5 = obj2 & obj4;
					if (obj5 == null)
					{
						if (array.Length == 1)
						{
							goto IL_03c5;
						}
						Map[] array3 = maps;
						if (maps == null)
						{
							goto IL_03b7;
						}
						if (array3.Length >= array[1])
						{
							return true;
						}
					}
				}
				goto IL_01c1;
			}
		}
		goto IL_03b7;
		IL_01c1:
		return false;
		IL_03b7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03c5;
		IL_03c5:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000F2E")]
	[Address(RVA = "0x19F0570", Offset = "0x19EC570", Length = "0x2E4")]
	private bool _0024bLxmmn()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X0_v7+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		if ((bool)(UnityEngine.Object)obj4)
		{
			bool flag = (UnityEngine.Object)obj7;
			if (flag && ((MapVote)flag)._0024KuFVaG())
			{
				if (obj4 == null)
				{
					goto IL_0591;
				}
				// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+69]
				bool flag2 = (nint)0 == 0;
				object obj9 = !flag2;
				if (obj9 == null)
				{
					bool flag3 = ((RoomManager)obj4)._0024jOehAC;
					bool flag4 = !flag3;
					object obj10 = !flag4;
					if (obj10 == null)
					{
						// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
						if ((nint)0 == 0)
						{
							goto IL_0591;
						}
						// not recovered: Unmanaged memory load: [v365 @ X8_v18+10]
						if ((nint)0 != 0)
						{
							if (_0024mzfyiQ != null)
							{
								float time = Time.time;
								float num = time - _0024XyEUcF;
								if (num < hostQuiet)
								{
									goto IL_0412;
								}
							}
							float time2 = Time.time;
							float num2 = time2 - _0024QFEJjM;
							if (!((double)num2 < 5.0))
							{
								bool flag5 = _0024avArnZ();
								bool flag6 = !flag5;
								object obj12 = !flag6;
								if (obj12 == null)
								{
									if (obj7 == null)
									{
										goto IL_0591;
									}
									// not recovered: Unmanaged memory load: [v88 @ X21_v3 (UnityEngine.Object)+F4]
									bool flag7 = (nint)0 == 0;
									double num3 = 5.0;
									if (!flag7)
									{
										num2 = ((PlayerNetwork)obj7)._0024OrCBuW;
										bool flag8 = (double)num2 < 5.0;
										num3 = 5.0;
										if (flag8)
										{
											goto IL_0412;
										}
									}
									// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
									float _3;
									if ((string)0 != _0024cvGoXg)
									{
										bool flag9 = _0024cvGoXg == null;
										bool _ = !flag9;
										// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
										if (_0024HBqJFo((string)0, _, out var _2, out _3))
										{
											object obj13 = this + 520;
											// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
											_0024cvGoXg = (string)0;
											// not recovered: Method not found @1833880
											float time3 = Time.time;
											_0024TVxOwl = time3;
											object obj14 = default;
											if (_3 < 0f)
											{
												obj14 = 65535;
											}
											else
											{
												// not recovered: Method not found @194AC38
											}
											if (_2 != null)
											{
												bool flag10 = _2.Length < 2;
												object obj15 = !flag10;
												object obj16 = _2.Length - 2;
												bool flag11 = obj16 == null;
												object obj17 = ~obj15;
												object obj18 = obj17 | flag11;
												if (obj18 != null)
												{
													goto IL_059f;
												}
												_2[2] = (byte)(int)obj14;
												if (_2 != null)
												{
													object obj19 = _2.Length & 0xFFFFFFFCL;
													if (obj19 == null)
													{
														goto IL_059f;
													}
													object obj20 = obj14 >> 8;
													_2[3] = (byte)(int)obj20;
													_0024tLFzXc = false;
													_0024SnRXZg = 0f;
													_0024FICTKE = true;
													if (_2 != null)
													{
														_0024fDNVtJ(_2, 0, _2.Length, 0f);
														return true;
													}
												}
											}
											goto IL_0591;
										}
									}
									else
									{
										float time4 = Time.time;
										float num4 = time4 - _0024TVxOwl;
										if (!(num4 > longestFollow))
										{
											// not recovered: Unmanaged memory load: [v61 @ X20_v3 (UnityEngine.Object)+1B0]
											byte[] _4;
											return _0024HBqJFo((string)0, _2: false, out _4, out _3);
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0412;
		IL_059f:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0412:
		return false;
		IL_0591:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_059f;
	}

	[Token(Token = "0x6000F2F")]
	[Address(RVA = "0x19F1618", Offset = "0x19ED618", Length = "0x94")]
	private void _0024mMZunV()
	{
		bool flag = (byte)(~(_0024FICTKE ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null || !_0024KuFVaG())
		{
			return;
		}
		float time = Time.time;
		if (time < _0024SnRXZg)
		{
			return;
		}
		_0024SnRXZg = 0f;
		if (~(_0024tLFzXc ? 1u : 0u) != 0)
		{
			return;
		}
		int num = ((MapVote)null)._0024TmjqgA();
		if (num >= 2)
		{
			if (_0024CJNlhI < 0f)
			{
				return;
			}
			float time2 = Time.time;
			float num2 = time2 - _0024CJNlhI;
			if ((double)num2 < 6.0)
			{
				return;
			}
		}
		_0024FICTKE = true;
		_0024mtDWfz(0, -1, -1f);
	}

	[Token(Token = "0x6000F30")]
	[Address(RVA = "0x19EF8DC", Offset = "0x19EB8DC", Length = "0x108")]
	private string _0024PxpxDo()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		string text = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				return (string)(object)new NullReferenceException();
			}
			string text2 = ((PlayerNetwork)obj3)._0024RNniif;
			text = text2;
		}
		// not recovered: Unmanaged memory load: [3CD5148]
		object result = 0;
		bool flag3 = string.IsNullOrEmpty(text);
		bool flag4 = !flag3;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			return (string)result;
		}
		return text;
	}

	[Token(Token = "0x6000F31")]
	[Address(RVA = "0x19F11FC", Offset = "0x19ED1FC", Length = "0xB0")]
	private bool _0024KuFVaG()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				return ((RoomManager)obj3)._0024WGppCI;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000F32")]
	[Address(RVA = "0x19F1A78", Offset = "0x19EDA78", Length = "0x188")]
	private void _0024RngQpQ()
	{
		float time = Time.time;
		if (time < _0024RRAluS)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + 1f;
		_0024RRAluS = num;
		if (((MapVote)null)._0024KuFVaG())
		{
			bool flag = _0024bLxmmn();
			string text = _0024qJtnpq();
			string text2 = ((MapVote)(object)text)._0024PxpxDo();
			bool flag3;
			if (text == text2)
			{
				float time3 = Time.time;
				object obj = (flag ? 1 : 0) ^ 1;
				float num2 = time3 - _0024QFEJjM;
				float num3 = num2 - 5f;
				bool flag2 = num3 < 0f;
				object obj2 = !flag2;
				flag3 = (byte)(obj2 & obj) != 0;
			}
			else
			{
				flag3 = false;
			}
			_0024tLFzXc = flag3;
			_0024idRlWa();
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v162 @ X9_v2+98]
		object obj5 = 0;
		bool flag4;
		if (!(UnityEngine.Object)obj5)
		{
			flag4 = true;
		}
		else
		{
			object obj6 = obj3;
			// not recovered: Unmanaged memory load: [v191 @ X8_v13+98]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v138 @ X8_v15+5C]
			bool flag5 = (nint)0 == 0;
			flag4 = flag5;
		}
		_0024tLFzXc = flag4;
	}

	[Token(Token = "0x6000F33")]
	[Address(RVA = "0x19F1D24", Offset = "0x19EDD24", Length = "0x278")]
	private void _0024JTXddx()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		if (flag && ((MapVote)flag)._0024KuFVaG())
		{
			bool flag2 = _0024avArnZ();
			bool flag3 = !flag2;
			object obj5 = !flag3;
			if (obj5 == null)
			{
				float time = Time.time;
				if (!(time < _0024NkrkDA))
				{
					if (_0024mzfyiQ != null)
					{
						float time2 = Time.time;
						float num = time2 - _0024XyEUcF;
						if (num < hostQuiet)
						{
							goto IL_02e2;
						}
					}
					if (~(_0024FICTKE ? 1u : 0u) == 0 && ~(_0024tLFzXc ? 1u : 0u) == 0 && !_0024IVYkWz)
					{
						goto IL_02e2;
					}
					if (_0024swHltg > 0f)
					{
						float time3 = Time.time;
						if (!(time3 < _0024swHltg))
						{
							_0024tnThJF();
						}
					}
					float time4 = Time.time;
					if (time4 < _0024Ppxhyw)
					{
						return;
					}
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Object)+50]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CD4E90]
							object obj6 = 0;
							// not recovered: Method not found @15D4F50
							object obj7 = default;
							if (obj7 == null)
							{
								return;
							}
							float time5 = Time.time;
							float time6 = Time.time;
							float num2 = time6 - _0024QFEJjM;
							float num3;
							if ((double)num2 < 5.0)
							{
								num3 = askEvery + askEvery;
							}
							else
							{
								bool flag4 = _0024IVYkWz;
								bool flag5 = !flag4;
								double num4 = (double)askEvery * 4.0;
								object obj8 = !flag5;
								object obj9 = ~obj8;
								num3 = ((obj9 != null) ? askEvery : ((float)num4));
							}
							float num5 = time5 + num3;
							_0024Ppxhyw = num5;
							if (_0024CJNlhI < 0f)
							{
								float time7 = Time.time;
								_0024CJNlhI = time7;
							}
							if (_0024ScvrHs != null)
							{
								byte[] array = default;
								array[0] = 45;
								((PlayerNetwork)obj3)._0024JyIUcS(_0024ScvrHs, 1, true);
								return;
							}
						}
					}
					goto IL_03d8;
				}
			}
		}
		_0024CJNlhI = -1f;
		return;
		IL_03d8:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_02e2:
		_0024CJNlhI = -1f;
		if (_0024lgedBM != null)
		{
			// not recovered: Method not found @26BF84C
			_0024swHltg = -1f;
			return;
		}
		goto IL_03d8;
	}

	[Token(Token = "0x6000F34")]
	[Address(RVA = "0x19F25DC", Offset = "0x19EE5DC", Length = "0x78")]
	private static int _0024EsQYah(string _1)
	{
		if (_1 != null)
		{
			bool flag = _1._stringLength < 1;
			int result = -2128831035;
			if (!flag)
			{
				int num = 0;
				do
				{
					char c = _1[num];
					int num2 = c & 0xFFFF;
					num++;
					int num3 = (int)(0x811C9DC5L ^ num2);
					result = num3 * 16777619;
				}
				while (num < _1._stringLength);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6000F35")]
	[Address(RVA = "0x19F2654", Offset = "0x19EE654", Length = "0x23C")]
	private void _0024jugtDy(string _1)
	{
		if (~(_0024FICTKE ? 1u : 0u) != 0 || !_0024KuFVaG())
		{
			return;
		}
		bool flag = _0024avArnZ();
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		float time = Time.time;
		if (time < _0024NkrkDA)
		{
			return;
		}
		bool flag3 = (byte)(~(_0024tLFzXc ? 1u : 0u)) != 0;
		MapVote mapVote = null;
		if (!flag3)
		{
			goto IL_00a3;
		}
		if (_0024mzfyiQ != null)
		{
			float time2 = Time.time;
			float num = time2 - _0024XyEUcF;
			bool flag4 = num < hostQuiet;
			mapVote = null;
			if (flag4)
			{
				goto IL_0360;
			}
		}
		string text = _0024qJtnpq();
		string text2 = default;
		bool flag5 = text != text2;
		bool flag6 = !flag5;
		mapVote = (MapVote)flag5;
		if (!flag6)
		{
			return;
		}
		goto IL_0360;
		IL_0360:
		bool flag7 = (byte)(~(_0024tLFzXc ? 1u : 0u)) != 0;
		object obj2 = !flag7;
		if (obj2 != null)
		{
			goto IL_00a3;
		}
		bool flag8 = _0024mzfyiQ == null;
		string _2 = text2;
		if (!flag8)
		{
			float time3 = Time.time;
			float num2 = time3 - _0024XyEUcF;
			bool flag9 = !(num2 < hostQuiet);
			_2 = text2;
			if (!flag9)
			{
				_2 = _0024mzfyiQ;
			}
		}
		goto IL_00b5;
		IL_0266:
		byte[] array = default;
		object obj3;
		array[1] = (byte)(int)obj3;
		object obj4 = 34;
		object obj5 = 0;
		int num4;
		while (true)
		{
			byte[] array2 = _0024ScvrHs;
			if (_0024ScvrHs == null)
			{
				break;
			}
			object obj6 = obj4 - 32;
			bool flag10 = (nint)obj6 < array2.Length;
			object obj7 = !flag10;
			if (obj7 == null)
			{
				int num3 = num4 >> (int)obj5;
				obj5 += 8;
				obj4++;
				if ((nint)obj4 == 38)
				{
					int _3 = _0024ZlFhWa(_0024ScvrHs, 6);
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj8 = 0;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v439 @ X0_v28+98]
					object obj10 = 0;
					if (obj10 == null)
					{
						break;
					}
					((PlayerNetwork)obj10)._0024QVlDOa(text2, _0024ScvrHs, _3, true);
					return;
				}
				continue;
			}
			goto IL_040f;
		}
		goto IL_0401;
		IL_040f:
		throw new IndexOutOfRangeException();
		IL_0401:
		NullReferenceException ex = new NullReferenceException();
		goto IL_040f;
		IL_00a3:
		_2 = mapVote._0024PxpxDo();
		goto IL_00b5;
		IL_010d:
		bool flag11 = _0024ScvrHs == null;
		object obj11 = !flag11;
		obj3 = 3;
		if (obj11 != null)
		{
			goto IL_0266;
		}
		goto IL_0401;
		IL_00b5:
		num4 = _0024EsQYah(_2);
		if (_0024ScvrHs != null)
		{
			byte[] array3 = default;
			array3[0] = 46;
			if (~(_0024tLFzXc ? 1u : 0u) == 0)
			{
				goto IL_010d;
			}
			if (_0024mzfyiQ != null)
			{
				float time4 = Time.time;
				float num5 = time4 - _0024XyEUcF;
				if (num5 < hostQuiet)
				{
					goto IL_010d;
				}
			}
			bool flag12 = _0024ScvrHs == null;
			obj3 = 1;
			if (!flag12)
			{
				goto IL_0266;
			}
		}
		goto IL_0401;
	}

	[Token(Token = "0x6000F36")]
	[Address(RVA = "0x19F2890", Offset = "0x19EE890", Length = "0x250")]
	private unsafe void _0024ZDoQfO(string _1, byte[] _2, int _3)
	{
		int[] array = _0024KlejpE;
		if (_0024KlejpE != null)
		{
			object obj = array.Length + 10;
			if ((nint)obj > _3)
			{
				return;
			}
			if (_0024mzfyiQ != null)
			{
				float time = Time.time;
				float num = time - _0024XyEUcF;
				if (num < hostQuiet)
				{
					bool flag = (byte)(~(_0024FICTKE ? 1u : 0u)) != 0;
					object obj2 = !flag;
					if (obj2 != null)
					{
						return;
					}
				}
			}
			if (~(_0024tLFzXc ? 1u : 0u) == 0 && ~(_0024FICTKE ? 1u : 0u) == 0 && !_0024IVYkWz)
			{
				return;
			}
			if (_0024lgedBM != null)
			{
				// not recovered: Unmanaged memory load: [3CD71D8]
				object obj3 = 0;
				object obj4 = obj3;
				bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024lgedBM).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
				bool flag3 = !flag2;
				object obj5 = !flag3;
				System.__Canon _Canon = (System.__Canon)(&value);
				MapVote mapVote = (MapVote)flag2;
				object obj7 = default;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [3CD71E8]
					object obj6 = 0;
					obj7 = new object();
					if (_0024lgedBM == null)
					{
						goto IL_04dc;
					}
					// not recovered: Unmanaged memory load: [3CD71E0]
					object obj8 = 0;
					obj4 = obj8;
					((Dictionary<System.__Canon, System.__Canon>)(object)_0024lgedBM)[(System.__Canon)(object)_1] = (System.__Canon)obj7;
					_Canon = (System.__Canon)obj7;
					mapVote = (MapVote)(object)_0024lgedBM;
				}
				if (_2 != null && obj7 != null)
				{
					_ = _2[1];
					bool flag4 = _2.Length < 2;
					object obj9 = !flag4;
					object obj10 = _2.Length - 2;
					bool flag5 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag5;
					if (obj12 == null)
					{
						bool flag6 = _2.Length < 4;
						object obj13 = !flag6;
						object obj14 = _2.Length - 4;
						bool flag7 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag7;
						if (obj16 == null)
						{
							string _4 = mapVote._0024PxpxDo();
							int num2 = _0024EsQYah(_4);
							int num3 = _2[2] | _2[3];
							int num4 = num3 | _2[4];
							int num5 = num4 | _2[5];
							object obj17 = num5 - num2;
							bool flag8 = obj17 == null;
							if (obj7 != null)
							{
								object obj18 = _3 - 6;
								// not recovered: Unmanaged memory load: [3CD48C8]
								object obj19 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								object obj20 = obj7 + 16;
								object obj21 = default;
								obj20 = obj21;
								// not recovered: Method not found @1833880
								if (obj7 != null)
								{
									// not recovered: Unmanaged memory load: [v147 @ X0_v22 (System.Object)+10]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v147 @ X0_v22 (System.Object)+18]
									Array.Copy(_2, 6, (Array)num6, 0, 0);
									float time2 = Time.time;
									if (obj7 != null)
									{
										if (_0024swHltg < 0f)
										{
											float time3 = Time.time;
											float num7 = time3 + 0.5f;
											_0024swHltg = num7;
										}
										return;
									}
								}
							}
							goto IL_04dc;
						}
					}
					goto IL_04ea;
				}
			}
		}
		goto IL_04dc;
		IL_04ea:
		throw new IndexOutOfRangeException();
		IL_04dc:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04ea;
	}

	[Token(Token = "0x6000F37")]
	[Address(RVA = "0x19F1FC0", Offset = "0x19EDFC0", Length = "0x61C")]
	private unsafe void _0024tnThJF()
	{
		_0024swHltg = -1f;
		bool flag = _0024lgedBM == null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		object obj = default;
		NullReferenceException ex = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator5 = default;
		float num2;
		NullReferenceException ex3 = default;
		object obj3;
		object obj4;
		object obj5 = default;
		NullReferenceException ex4;
		object obj6 = default;
		NullReferenceException ex5 = default;
		nint num = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD71D0]
			obj = 0;
			num = (nint)obj;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024lgedBM).Values;
			bool flag2 = values == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			if (!flag2)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = values.GetEnumerator();
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				ex = null;
				object obj2 = 0;
				NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
				enumerator4 = enumerator5;
				while (enumerator2.MoveNext())
				{
					num2 = Time.time;
					if (ex3 != null)
					{
						IDictionary data = ((Exception)ex3)._data;
						enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(num2 - ((Exception)ex3)._data);
						if (enumerator4 > (object)4.0)
						{
							continue;
						}
						goto IL_0101;
					}
					goto IL_0ece;
				}
				obj3 = 8;
				obj4 = obj5;
				ex4 = null;
				obj6 = 0;
				enumerator2 = enumerator5;
				ex5 = (NullReferenceException)(&enumerator2);
				goto IL_114a;
			}
		}
		goto IL_0fb1;
		IL_07a2:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		obj4 = 0;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator6 = default;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		goto IL_117e;
		IL_0f93:
		NullReferenceException ex7 = new NullReferenceException();
		obj5 = obj4;
		NullReferenceException ex8;
		ex3 = ex8;
		goto IL_0fb1;
		IL_06f6:
		NullReferenceException ex9 = new NullReferenceException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		ex6 = (IndexOutOfRangeException)(object)ex9;
		goto IL_117e;
		IL_088c:
		ex6 = new IndexOutOfRangeException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		goto IL_117e;
		IL_117e:
		// not recovered: Method not found @15D4D00
		float num3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 0;
			ex4 = (NullReferenceException)1;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
			goto IL_114a;
		}
		object obj7;
		if (num == 1)
		{
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @3AE3D80
			obj3 = 0;
			obj6 = obj8;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
			goto IL_1319;
		}
		// not recovered: Method not found @15D4D00
		IndexOutOfRangeException ex10 = ex6;
		goto IL_109e;
		IL_0ece:
		NullReferenceException ex11 = new NullReferenceException();
		num = unchecked((nint)null);
		goto IL_0ee1;
		IL_11e5:
		_0024SnRXZg = 0f;
		_0024FICTKE = true;
		byte[] className = (byte[])(object)((Exception)ex)._className;
		bool flag3 = ((Exception)ex)._className == null;
		object obj10;
		object obj9 = obj10;
		obj5 = obj4;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
		if (flag3)
		{
			goto IL_0fb1;
		}
		bool flag4 = className.Length == 0;
		obj9 = obj10;
		obj5 = obj4;
		if (!flag4)
		{
			if (className[0] == 1)
			{
				float time = Time.time;
				if (time < _0024fHmMBs)
				{
					return;
				}
				className = (byte[])(object)((Exception)ex)._className;
			}
			float time2 = Time.time;
			float _ = time2 - (float)((Exception)ex)._data;
			_0024fDNVtJ(className, 0, (int)((Exception)ex)._message, _);
			return;
		}
		goto IL_0fd6;
		IL_0101:
		bool flag5 = _0024lgedBM == null;
		num = unchecked((nint)null);
		object obj16;
		if (!flag5)
		{
			num = (nint)obj;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024lgedBM).Values;
			bool flag6 = values2 == null;
			num2 = (float)enumerator4;
			if (flag6)
			{
				goto IL_0ee1;
			}
			Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator7 = values2.GetEnumerator();
			object obj11 = 0;
			enumerator4 = enumerator6;
			while (enumerator.MoveNext())
			{
				num3 = Time.time;
				if (obj5 == null)
				{
					goto IL_06a0;
				}
				// not recovered: Unmanaged memory load: [v737 @ stack_-C0_v14+20]
				IDictionary data = (IDictionary)0;
				float num4 = num3;
				// not recovered: Unmanaged memory load: [v737 @ stack_-C0_v14+20]
				num3 = num4 - 0f;
				bool flag7 = (double)num3 < 4.0;
				object obj12 = !flag7;
				float num5 = num3 - 4f;
				bool flag8 = num5 == 0f;
				object obj13 = !flag8;
				object obj14 = obj12 & obj13;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
				if (obj14 != null)
				{
					continue;
				}
				// not recovered: Unmanaged memory load: [v737 @ stack_-C0_v14+10]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v737 @ stack_-C0_v14+10]
				if ((nint)0 == 0)
				{
					goto IL_074c;
				}
				// not recovered: Unmanaged memory load: [v511 @ X8_v50+18]
				if ((nint)0 == 0)
				{
					goto IL_07a2;
				}
				NullReferenceException ex2 = (NullReferenceException)(object)((Exception)ex3)._className;
				if (((Exception)ex3)._className == null)
				{
					goto IL_06f6;
				}
				if (((Exception)ex2)._message == null)
				{
					goto IL_07f0;
				}
				// not recovered: Unmanaged memory load: [v511 @ X8_v50+20]
				bool flag9 = 0 != (nint)((Exception)ex2)._data;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
				if (flag9)
				{
					continue;
				}
				// not recovered: Unmanaged memory load: [v511 @ X8_v50+18]
				if ((nint)0 == 1)
				{
					goto IL_083e;
				}
				if ((nint)((Exception)ex2)._message != 1)
				{
					// not recovered: Unmanaged memory load: [v580 @ X9_v24 (System.NullReferenceException)+21]
					ex2 = (NullReferenceException)0;
					// not recovered: Unmanaged memory load: [v511 @ X8_v50+21]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v580 @ X9_v24 (System.NullReferenceException)+21]
					bool flag10 = num6 != 0;
					enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
					if (!flag10)
					{
						// not recovered: Unmanaged memory load: [v737 @ stack_-C0_v14+24]
						obj11 = 0 + obj11;
						enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num3;
					}
					continue;
				}
				goto IL_088c;
			}
			// not recovered: Method not found @27B0764
			obj16 = 0;
			enumerator = enumerator6;
			enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
			num = unchecked((nint)null);
			goto IL_0f0e;
		}
		goto IL_0f24;
		IL_07f0:
		ex6 = new IndexOutOfRangeException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		goto IL_117e;
		IL_0ee1:
		NullReferenceException ex12 = new NullReferenceException();
		obj16 = obj5;
		// not recovered: Method not found @186C100
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num2;
		goto IL_0f0e;
		IL_109e:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1319:
		// not recovered: Method not found @27B0764
		bool flag11 = obj7 == null;
		object obj17 = !flag11;
		NullReferenceException ex13;
		if (obj17 == null)
		{
			bool flag12 = ex4 == null;
			object obj18 = !flag12;
			obj5 = obj4;
			ex3 = ex4;
			num = unchecked((nint)null);
			ex13 = ex5;
			if (obj18 != null)
			{
				goto IL_0fbf;
			}
			object obj19 = obj3 | 8;
			if ((nint)obj19 != 8 || ex == null)
			{
				return;
			}
			bool flag13 = (byte)(~(_0024tLFzXc ? 1u : 0u)) != 0;
			ex3 = ex4;
			nint num7 = unchecked((nint)null);
			if (!flag13)
			{
				bool flag14 = (byte)(~(_0024FICTKE ? 1u : 0u)) != 0;
				ex3 = ex4;
				num7 = unchecked((nint)null);
				if (!flag14)
				{
					bool flag15 = _0024lgedBM == null;
					obj5 = obj4;
					ex3 = ex4;
					num = unchecked((nint)null);
					if (!flag15)
					{
						num = (nint)obj;
						Dictionary<System.__Canon, System.__Canon>.ValueCollection values3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024lgedBM).Values;
						bool flag16 = values3 == null;
						obj5 = obj4;
						ex3 = ex4;
						if (!flag16)
						{
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator8 = values3.GetEnumerator();
							object obj20 = 3;
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator9 = default;
							enumerator4 = enumerator9;
							NullReferenceException ex2;
							while (enumerator2.MoveNext())
							{
								bool flag17 = ex4 == null;
								ex8 = null;
								obj6 = 0;
								enumerator2 = enumerator9;
								ex2 = (NullReferenceException)(&enumerator2);
								ex5 = (NullReferenceException)(&enumerator2);
								num = unchecked((nint)null);
								if (!flag17)
								{
									if (((Exception)ex4)._innerException != null)
									{
										float time3 = Time.time;
										IDictionary data = ((Exception)ex4)._data;
										enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(time3 - ((Exception)ex4)._data);
										bool flag18 = enumerator4 < (object)4.0;
										object obj21 = !flag18;
										double num8 = (double)enumerator4 - 4.0;
										bool flag19 = num8 == 0.0;
										object obj22 = !flag19;
										object obj23 = obj21 & obj22;
										if (obj23 == null)
										{
											// not recovered: Unmanaged memory load: [v180 @ stack_-A8_v1 (System.NullReferenceException)+24]
											obj20 = 0 + obj20;
										}
									}
									continue;
								}
								goto IL_0f93;
							}
							// not recovered: Method not found @27B0764
							obj5 = obj4;
							ex3 = null;
							obj6 = 0;
							enumerator2 = enumerator9;
							ex2 = null;
							ex5 = (NullReferenceException)(&enumerator2);
							num = unchecked((nint)null);
							ex13 = (NullReferenceException)(&enumerator2);
							goto IL_0fbf;
						}
					}
					goto IL_0fb1;
				}
			}
			bool flag20 = ((Exception)ex)._innerException == null;
			string text = (string)num7;
			if (!flag20)
			{
				string text2 = _0024qJtnpq();
				string text3 = ((MapVote)(object)text2)._0024PxpxDo();
				bool flag21 = text2 == text3;
				bool flag22 = !flag21;
				object obj24 = !flag22;
				obj9 = 0;
				text = text3;
				obj10 = 0;
				num3 = (float)enumerator4;
				num = (nint)text3;
				if (obj24 != null)
				{
					goto IL_11e5;
				}
			}
			num3 = Time.time;
			_0024tLFzXc = false;
			_0024QFEJjM = num3;
			obj10 = obj9;
			num = (nint)text;
			goto IL_11e5;
		}
		OutOfMemoryException ex14 = new OutOfMemoryException();
		// not recovered: Method not found @15D4D00
		num3 = (float)enumerator4;
		num = unchecked((nint)null);
		ex10 = (IndexOutOfRangeException)(object)ex14;
		goto IL_109e;
		IL_083e:
		ex6 = new IndexOutOfRangeException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		goto IL_117e;
		IL_0f0e:
		OutOfMemoryException ex15 = new OutOfMemoryException();
		obj5 = obj16;
		goto IL_0f24;
		IL_0f24:
		NullReferenceException ex16 = new NullReferenceException();
		obj4 = obj5;
		IndexOutOfRangeException ex17 = new IndexOutOfRangeException();
		NullReferenceException ex18 = new NullReferenceException();
		IndexOutOfRangeException ex19 = new IndexOutOfRangeException();
		NullReferenceException ex20 = new NullReferenceException();
		ex8 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		goto IL_0f93;
		IL_114a:
		obj7 = obj6;
		goto IL_1319;
		IL_06a0:
		NullReferenceException ex21 = new NullReferenceException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		ex6 = (IndexOutOfRangeException)(object)ex21;
		goto IL_117e;
		IL_0fd6:
		ex6 = new IndexOutOfRangeException();
		obj4 = obj5;
		ex4 = ex3;
		goto IL_117e;
		IL_0fbf:
		// not recovered: Method not found @186C100
		num3 = (float)enumerator4;
		goto IL_0fd6;
		IL_074c:
		NullReferenceException ex22 = new NullReferenceException();
		obj4 = 0;
		enumerator = enumerator6;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator);
		ex4 = null;
		obj6 = 0;
		enumerator2 = enumerator5;
		ex5 = (NullReferenceException)(&enumerator2);
		num = unchecked((nint)null);
		ex6 = (IndexOutOfRangeException)(object)ex22;
		goto IL_117e;
		IL_0fb1:
		ex13 = new NullReferenceException();
		goto IL_0fbf;
	}

	[Token(Token = "0x6000F38")]
	[Address(RVA = "0x19F138C", Offset = "0x19ED38C", Length = "0x28C")]
	private unsafe void _0024fDNVtJ(byte[] _1, int _2, int _3, float _4)
	{
		bool flag = _1 == null;
		int num = _2;
		float num2 = _4;
		int num4 = default;
		int num3 = num4;
		double num8 = default;
		float num12;
		if (!flag)
		{
			object obj = _2 + 2;
			bool flag2 = (nint)obj < _1.Length;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				object obj3 = _2 + 3;
				bool flag3 = (nint)obj3 < _1.Length;
				object obj4 = !flag3;
				if (obj4 == null)
				{
					int num5 = _1 + 32;
					// not recovered: Unmanaged memory load: [v179 @ X10_v2 (System.Int32)+v56 @ X8_v21]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v179 @ X10_v2 (System.Int32)+v208 @ X9_v9]
					object obj5 = num6 | 0;
					bool flag4 = (nint)obj5 < 65535;
					object obj6 = !flag4;
					float num7 = (float)obj5 - 65535f;
					bool flag5 = (nint)obj5 == 65535;
					num2 = _4;
					num8 = -1.0;
					if (!flag5)
					{
						num2 = Time.time;
						float num9 = (float)obj5 - _4;
						bool flag6 = num9 < 0f;
						obj6 = !flag6;
						flag5 = num9 == 0f;
						float num10 = ((!(num9 < 0f)) ? num9 : 0f);
						num8 = (double)num10 + (double)num2;
						num7 = num9;
					}
					int[] array = _0024KlejpE;
					bool flag7 = _0024KlejpE == null;
					num = _2;
					num3 = num4;
					if (flag7)
					{
						goto IL_038c;
					}
					object obj7 = _2 + 4;
					object obj8 = (object)_1 + obj7;
					object obj10 = default;
					object obj9 = obj10;
					object obj12 = default;
					object obj11 = obj12;
					object obj13 = 0;
					while (true)
					{
						bool flag8 = (nint)obj13 < array.Length;
						obj6 = !flag8;
						num7 = (float)obj13 - (float)array.Length;
						flag5 = num7 == 0f;
						bool flag9 = (nint)obj13 >= array.Length;
						num = _2;
						obj10 = obj9;
						obj12 = obj11;
						int num11 = _2;
						object obj14 = obj7;
						num12 = (float)num8;
						num3 = num4;
						if (!flag9)
						{
							obj12 = obj7 + obj13;
							bool flag10 = (nint)obj12 < num4;
							obj6 = !flag10;
							num7 = (float)obj12 - (float)num4;
							flag5 = num7 == 0f;
							flag9 = (nint)obj12 >= num4;
							num = _2;
							obj10 = obj9;
							num11 = _2;
							obj14 = obj7;
							num12 = (float)num8;
							num3 = num4;
							if (!flag9)
							{
								obj12 = _1.Length;
								object obj15 = _2 + obj13;
								obj10 = obj15 + 4;
								bool flag11 = (nint)obj10 < _1.Length;
								object obj16 = !flag11;
								if (obj16 != null)
								{
									break;
								}
								bool flag12 = (nint)obj13 < array.Length;
								obj6 = !flag12;
								num7 = (float)obj13 - (float)array.Length;
								flag5 = num7 == 0f;
								if (obj6 != null)
								{
									break;
								}
								object obj17 = obj8 + obj13;
								object obj18 = (object)array + obj13;
								obj13++;
								// not recovered: Unmanaged memory load: [v478 @ X12_v6+20]
								_ = 0;
								array = _0024KlejpE;
								bool flag13 = _0024KlejpE == null;
								object obj19 = !flag13;
								num = _2;
								num11 = _2;
								obj14 = obj7;
								num3 = num4;
								obj9 = obj10;
								obj11 = _1.Length;
								if (obj19 != null)
								{
									continue;
								}
								goto IL_038c;
							}
						}
						// not recovered: Unmanaged memory load: [3CD6200]
						object obj20 = 0;
						object obj21 = obj20;
						// not recovered: Unmanaged memory load: [v363 @ X8_v9+98]
						object obj22 = 0;
						if ((bool)(UnityEngine.Object)obj22)
						{
							int[] array2 = _0024KlejpE;
							bool flag14 = _0024KlejpE == null;
							num8 = num12;
							if (!flag14)
							{
								bool flag15 = obj22 == null;
								num8 = num12;
								if (!flag15)
								{
									num = obj14 + array2.Length;
									((GameModes)obj22)._0024RgafhA(_1, num, num3);
									goto IL_044e;
								}
							}
							goto IL_038c;
						}
						goto IL_044e;
						IL_0678:
						bool flag16 = _1.Length < num11;
						object obj23 = !flag16;
						object obj24 = _1.Length - num11;
						bool flag17 = obj24 == null;
						object obj25 = ~obj23;
						object obj26 = obj25 | flag17;
						if (obj26 != null)
						{
							break;
						}
						object obj27 = _2 + 1;
						bool flag18 = (nint)obj27 < _1.Length;
						object obj28 = !flag18;
						if (obj28 != null)
						{
							break;
						}
						object obj29 = (object)_1 + obj27;
						// not recovered: Unmanaged memory load: [v548 @ X8_v15+20]
						int _5 = (int)(-1);
						_0024mtDWfz(((int*)num3)->m_value, _5, num12);
						return;
						IL_044e:
						num2 = Time.time;
						bool flag19 = _1.Length < _2;
						object obj30 = !flag19;
						object obj31 = _1.Length - _2;
						bool flag20 = obj31 == null;
						object obj32 = ~obj30;
						object obj33 = obj32 | flag20;
						if (obj33 != null)
						{
							break;
						}
						object obj34 = _1 + _2;
						num3 = obj34 + 32;
						bool flag21 = ((int*)num3)->m_value < 1;
						obj6 = !flag21;
						num7 = (float)((int*)num3)->m_value - 1f;
						flag5 = num7 == 0f;
						float num13;
						if (((int*)num3)->m_value == 1)
						{
							if ((bool)(UnityEngine.Object)obj22)
							{
								bool flag22 = obj22 == null;
								num8 = num12;
								if (flag22)
								{
									goto IL_038c;
								}
								num13 = ((GameModes)obj22)._0024ihPMkp(matchTime);
							}
							else
							{
								num13 = matchTime;
							}
						}
						else
						{
							num13 = voteTime + modeTime;
						}
						float num14 = num2 + num13;
						float num15 = num14 + 5f;
						if (!(num12 > num15))
						{
							if (num12 < 0f)
							{
								bool flag23 = _1.Length < _2;
								object obj35 = !flag23;
								object obj36 = _1.Length - _2;
								bool flag24 = obj36 == null;
								object obj37 = ~obj35;
								object obj38 = obj37 | flag24;
								if (obj38 != null)
								{
									break;
								}
								if (((int*)num3)->m_value == 1)
								{
									goto IL_05cb;
								}
							}
							goto IL_0678;
						}
						goto IL_05cb;
						IL_05cb:
						num12 = num15;
						goto IL_0678;
					}
				}
			}
			throw new IndexOutOfRangeException();
		}
		goto IL_038c;
		IL_038c:
		num12 = (float)num8;
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000F39")]
	[Address(RVA = "0x19F0C98", Offset = "0x19ECC98", Length = "0x26C")]
	private int _0024ZlFhWa(byte[] _1, int _2)
	{
		bool flag = _0024MCorJX < 0f;
		object obj = !flag;
		bool flag2 = _0024MCorJX < 0f;
		object obj2 = _0024MCorJX ^ _0024MCorJX;
		object obj3 = _0024MCorJX & obj2;
		bool flag3 = (nint)obj3 < 0;
		object obj5;
		object obj7 = default;
		if (_0024MCorJX < 0f)
		{
			object obj4 = _0024MCorJX;
			float num = _0024MCorJX;
			obj5 = 65535;
			object obj6 = 66646016;
		}
		else
		{
			float time = Time.time;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			bool flag4 = time < 65534f;
			obj = !flag4;
			float num = time - 65534f;
			flag2 = num < 0f;
			object obj4 = time ^ 0xFFFE;
			obj2 = time ^ num;
			obj3 = obj4 & obj2;
			flag3 = (nint)obj3 < 0;
			bool flag5 = flag2 == flag3;
			bool flag6 = !flag5;
			obj7 = !flag6;
			float num2 = ((obj7 != null) ? 65534f : time);
			object obj8 = ~num2;
			obj5 = num2 & obj8;
			object obj6 = 66646016;
		}
		bool flag7 = _1 == null;
		int num3 = _2;
		if (flag7)
		{
			goto IL_057d;
		}
		bool flag8 = _1.Length < _2;
		object obj9 = !flag8;
		object obj10 = _1.Length - _2;
		bool flag9 = obj10 == null;
		object obj11 = ~obj9;
		if (((obj11 | flag9) ? 1 : 0) == 0)
		{
			object obj12 = _1 + _2;
			_ = _0024bqQNyy;
			object obj13 = _2 + 1;
			bool flag10 = (nint)obj13 < _1.Length;
			object obj14 = !flag10;
			if (obj14 == null)
			{
				object obj15 = (object)_1 + obj13;
				object obj16 = _0024tHepou + 1;
				object obj17 = _2 + 2;
				bool flag11 = (nint)obj17 < _1.Length;
				object obj18 = !flag11;
				if (obj18 == null)
				{
					object obj19 = (object)_1 + obj17;
					object obj20 = _2 + 3;
					object obj21 = _1.Length;
					bool flag12 = (nint)obj20 < _1.Length;
					obj = !flag12;
					float num = (float)obj20 - (float)_1.Length;
					flag2 = num < 0f;
					object obj4 = obj20 ^ _1.Length;
					obj2 = obj20 ^ num;
					obj3 = obj4 & obj2;
					flag3 = (nint)obj3 < 0;
					if (obj == null)
					{
						object obj22 = obj5 >> 8;
						object obj23 = (object)_1 + obj20;
						int[] array = _0024KlejpE;
						bool flag13 = _0024KlejpE == null;
						num3 = _2;
						if (!flag13)
						{
							int num4 = _2 + 4;
							obj21 = _1 + num4;
							object obj25 = default;
							object obj24 = obj25;
							object obj27 = default;
							object obj26 = obj27;
							object obj28 = obj7;
							object obj29 = 0;
							object obj6;
							while (true)
							{
								bool flag14 = (nint)obj29 < array.Length;
								obj = !flag14;
								num = (float)obj29 - (float)array.Length;
								flag2 = num < 0f;
								obj4 = obj29 ^ array.Length;
								obj2 = obj29 ^ num;
								obj3 = obj4 & obj2;
								flag3 = (nint)obj3 < 0;
								bool flag6 = (nint)obj29 >= array.Length;
								obj25 = obj24;
								obj27 = obj26;
								obj7 = obj28;
								num3 = num4;
								obj6 = obj29;
								if (flag6)
								{
									break;
								}
								obj27 = _1.Length;
								obj25 = num4 + obj29;
								bool flag15 = (nint)obj25 < _1.Length;
								obj = !flag15;
								num = (float)obj25 - (float)_1.Length;
								flag2 = num < 0f;
								obj4 = obj25 ^ _1.Length;
								obj2 = obj25 ^ num;
								obj3 = obj4 & obj2;
								flag3 = (nint)obj3 < 0;
								flag6 = (nint)obj25 >= _1.Length;
								obj7 = obj28;
								num3 = num4;
								obj6 = obj29;
								if (flag6)
								{
									break;
								}
								bool flag16 = (nint)obj29 < array.Length;
								object obj30 = !flag16;
								if (obj30 == null)
								{
									object obj31 = num4 + obj29;
									bool flag17 = (nint)obj31 < _1.Length;
									object obj32 = !flag17;
									if (obj32 == null)
									{
										object obj33 = (object)array + obj29;
										object obj34 = obj21 + obj29;
										obj6 = obj29 + 1;
										// not recovered: Unmanaged memory load: [v435 @ X9_v16+20]
										object obj35 = 0;
										// not recovered: Unmanaged memory load: [v435 @ X9_v16+20]
										bool flag18 = (nint)0 < (nint)255;
										obj = !flag18;
										// not recovered: Unmanaged memory load: [v435 @ X9_v16+20]
										num = 0f - 255f;
										flag2 = num < 0f;
										// not recovered: Unmanaged memory load: [v435 @ X9_v16+20]
										obj4 = (nint)0 ^ (nint)0xFF;
										// not recovered: Unmanaged memory load: [v435 @ X9_v16+20]
										obj2 = 0 ^ num;
										obj3 = obj4 & obj2;
										flag3 = (nint)obj3 < 0;
										bool flag19 = flag2 == flag3;
										flag6 = !flag19;
										obj7 = !flag6;
										if (obj7 != null)
										{
											obj35 = 255;
										}
										array = _0024KlejpE;
										bool flag20 = _0024KlejpE == null;
										object obj36 = !flag20;
										num3 = num4;
										obj24 = obj25;
										obj26 = obj27;
										obj28 = obj7;
										obj29 = obj6;
										if (obj36 != null)
										{
											continue;
										}
										goto IL_057d;
									}
								}
								goto IL_05db;
							}
							int num5 = obj6 + num3;
							// not recovered: Unmanaged memory load: [3CD6200]
							object obj37 = 0;
							object obj38 = obj37;
							// not recovered: Unmanaged memory load: [v336 @ X8_v7+98]
							object obj39 = 0;
							if (!(UnityEngine.Object)obj39)
							{
								return num5;
							}
							object obj40 = obj37;
							// not recovered: Unmanaged memory load: [v431 @ X8_v11+98]
							object obj41 = 0;
							if (obj41 != null)
							{
								return ((GameModes)obj41)._0024FhUNUQ(_1, num5);
							}
						}
						goto IL_057d;
					}
				}
			}
		}
		goto IL_05db;
		IL_05db:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
		IL_057d:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000F3A")]
	[Address(RVA = "0x19F1C00", Offset = "0x19EDC00", Length = "0x124")]
	private string _0024qJtnpq()
	{
		float time = Time.time;
		double num = _0024WAIhLi;
		if (!(time < _0024WAIhLi))
		{
			float num2 = time;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num3 = num2 + 0f;
			_0024WAIhLi = num3;
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X8_v7+98]
			object obj3 = 0;
			if (obj3 == null)
			{
				return (string)(object)new NullReferenceException();
			}
			string text = ((RoomManager)obj3)._0024kDMGGA();
			if (string.IsNullOrEmpty(text))
			{
				num3 = time - _0024nYAQTu;
				bool flag = !((double)num3 > 5.0);
				num = 5.0;
				if (!flag)
				{
					object obj4 = this + 336;
					_0024aZOHwU = null;
					// not recovered: Method not found @1833880
					num = 5.0;
				}
			}
			else
			{
				if (text != _0024aZOHwU)
				{
					_0024GUTsKi = time;
				}
				object obj5 = this + 336;
				_0024aZOHwU = text;
				// not recovered: Method not found @1833880
				_0024nYAQTu = time;
			}
			string text2;
			if (_0024itAQbM(_0024aZOHwU))
			{
				text2 = _0024aZOHwU;
			}
			else
			{
				string text3 = _0024bDNVTf();
				text2 = text3;
			}
			object obj6 = this + 328;
			_0024VELNFm = text2;
			// not recovered: Method not found @1833880
		}
		return _0024VELNFm;
	}

	[Token(Token = "0x6000F3C")]
	[Address(RVA = "0x19F2AE8", Offset = "0x19EEAE8", Length = "0x118")]
	private bool _0024itAQbM(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		bool result = false;
		if (obj == null)
		{
			string text = ((MapVote)null)._0024PxpxDo();
			if (_1 == text)
			{
				float time = Time.time;
				float num = time - _0024NkrkDA;
				bool flag3 = num < 0f;
				bool flag4 = !flag3;
				result = flag4;
			}
			else
			{
				if (!_0024HyMXIl._0024SRKSon(_1))
				{
					if (_0024nxLVGA != null)
					{
						bool flag5 = ((Dictionary<System.__Canon, float>)(object)_0024nxLVGA).TryGetValue((System.__Canon)(object)_1, out float _);
						bool flag6 = !flag5;
						object obj2 = !flag6;
						if (obj2 != null)
						{
							float time2 = Time.time;
							float num2 = time2 - _0024GUTsKi;
							float num3 = num2 - leaderPatience;
							bool flag7 = num3 < 0f;
							result = flag7;
							goto IL_0167;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				result = false;
			}
		}
		goto IL_0167;
		IL_0167:
		return result;
	}

	[Token(Token = "0x6000F3D")]
	[Address(RVA = "0x19F2C00", Offset = "0x19EEC00", Length = "0x44C")]
	private unsafe string _0024bDNVTf()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = time - _0024NkrkDA;
		bool flag = time < _0024NkrkDA;
		bool flag2 = num == 0f;
		string text = null;
		if (!flag)
		{
			string text2 = ((MapVote)null)._0024PxpxDo();
			text = text2;
		}
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v107 @ X0_v8+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag6 = default;
		string text3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			bool flag3 = obj3 == null;
			text3 = null;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v112 @ X20_v4 (UnityEngine.Object)+50]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v112 @ X20_v4 (UnityEngine.Object)+50]
				bool flag4 = (nint)0 == 0;
				text3 = null;
				if (!flag4)
				{
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v331 @ X8_v22+126]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v331 @ X8_v22+126]
					if ((nint)0 == 0)
					{
						goto IL_0199;
					}
					// not recovered: Unmanaged memory load: [v331 @ X8_v22+90]
					object obj9 = (nint)0 + (nint)8;
					bool flag5 = flag6;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v379 @ X10_v37-8]
						num = 0f - (float)obj7;
						flag = num < 0f;
						// not recovered: Unmanaged memory load: [v379 @ X10_v37-8]
						if (0 == (nint)obj7)
						{
							break;
						}
						obj8--;
						num = (float)obj8 - 1f;
						flag = num < 0f;
						flag2 = num == 0f;
						obj7 = obj9 + 16;
						flag6 = (nint)obj8 != 1;
						flag5 = flag6;
						obj9 = obj7;
						if (flag6)
						{
							continue;
						}
						goto IL_0199;
					}
					object obj10 = obj6 + obj9;
					object obj11 = obj10 + 304;
					flag6 = flag5;
					obj7 = obj9;
					goto IL_09b9;
				}
			}
			goto IL_06ef;
		}
		goto IL_08be;
		IL_06cb:
		NullReferenceException ex = new NullReferenceException();
		object obj13 = default;
		object obj12 = (object)(&obj13);
		OutOfMemoryException ex2 = null;
		object obj14 = 0;
		goto IL_06ef;
		IL_0bbf:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_06bd:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_06cb;
		IL_0be2:
		bool flag7 = ex2 == null;
		object obj15 = !flag7;
		if (obj15 == null)
		{
			bool flag8 = obj14 == null;
			object obj16 = !flag8;
			OutOfMemoryException ex4 = ex2;
			if (obj16 == null)
			{
				goto IL_08be;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex6 = default;
		NullReferenceException ex5 = ex6;
		goto IL_0bbf;
		IL_06ef:
		NullReferenceException ex7 = new NullReferenceException();
		if ((nint)text3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			bool flag9 = (nint)text3 != 1;
			ex5 = ex7;
			if (flag9)
			{
				goto IL_0bbf;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj17 = default;
			ex2 = (OutOfMemoryException)obj17;
		}
		goto IL_078d;
		IL_0c2e:
		// not recovered: Unmanaged memory load: [v773 @ X0_v26+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v773 @ X0_v26] (should have been resolved before IL gen)
		goto IL_0be2;
		IL_0856:
		// not recovered: Method not found @186D9C8
		object obj18 = 0;
		goto IL_0c2e;
		IL_08be:
		return text;
		IL_06af:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_06bd;
		IL_0199:
		// not recovered: Method not found @186D9C8
		obj18 = 0;
		goto IL_09b9;
		IL_09b9:
		// not recovered: Unmanaged memory load: [v426 @ X0_v40+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v426 @ X0_v40] (should have been resolved before IL gen)
		object obj19 = default;
		if (obj19 == null)
		{
			goto IL_06af;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj21 = 0;
		float num2 = time;
		object obj22 = 0;
		object obj23 = obj18;
		object obj24 = obj19;
		string text4 = text;
		UnityEngine.Object obj30 = default;
		object obj36 = default;
		while (true)
		{
			object obj25 = obj24;
			// not recovered: Unmanaged memory load: [v547 @ X8_v30+126]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [v547 @ X8_v30+126]
			if ((nint)0 == 0)
			{
				goto IL_02d4;
			}
			// not recovered: Unmanaged memory load: [v547 @ X8_v30+90]
			object obj27 = (nint)0 + (nint)8;
			bool flag10 = flag6;
			object obj7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v690 @ X10_v32-8]
				num = 0f - (float)obj20;
				flag = num < 0f;
				// not recovered: Unmanaged memory load: [v690 @ X10_v32-8]
				if (0 == (nint)obj20)
				{
					break;
				}
				obj26--;
				num = (float)obj26 - 1f;
				flag = num < 0f;
				flag2 = num == 0f;
				obj7 = obj27 + 16;
				flag6 = (nint)obj26 != 1;
				flag10 = flag6;
				obj27 = obj7;
				if (flag6)
				{
					continue;
				}
				goto IL_02d4;
			}
			object obj28 = obj25 + obj27;
			object obj29 = obj28 + 304;
			obj18 = obj23;
			flag6 = flag10;
			obj7 = obj27;
			goto IL_0a42;
			IL_0afe:
			// not recovered: Indirect call: [v834 @ X0_v53] (should have been resolved before IL gen)
			bool flag11 = obj30;
			bool flag12 = !flag11;
			text3 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj30 == null;
				time = num2;
				text3 = null;
				text = text4;
				if (flag13)
				{
					goto IL_06cb;
				}
				// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
				text3 = (string)0;
				// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
				num2 = ((PlayerNetwork)obj3)._0024sSclBt((string)0);
				num = num2 - 5f;
				flag = (double)num2 < 5.0;
				flag2 = num == 0f;
				obj18 = 0;
				if (flag)
				{
					bool flag14 = obj22 == null;
					object obj31 = !flag14;
					if (obj31 == null)
					{
						obj22 = 1;
					}
					// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
					bool flag15 = _0024HyMXIl._0024SRKSon((string)0);
					bool flag16 = !flag15;
					object obj32 = !flag16;
					obj18 = 0;
					text3 = null;
					if (obj32 == null)
					{
						bool flag17 = text4 == null;
						obj23 = 0;
						string text5 = null;
						if (!flag17)
						{
							// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
							int num3 = string.CompareOrdinal((string)0, text4);
							int num4 = (int)(num3 & 0x80000000L);
							bool flag18 = num4 == 0;
							obj18 = 0;
							text3 = text4;
							obj23 = 0;
							text5 = text4;
							if (flag18)
							{
								goto IL_052a;
							}
						}
						// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
						text = (string)0;
						bool flag19 = obj19 == null;
						object obj33 = !flag19;
						time = num2;
						obj18 = obj23;
						text3 = text5;
						obj24 = obj19;
						// not recovered: Unmanaged memory load: [v838 @ X0_v55 (UnityEngine.Object)+20]
						text4 = (string)0;
						if (obj33 != null)
						{
							continue;
						}
						goto IL_06af;
					}
				}
			}
			goto IL_052a;
			IL_052a:
			bool flag20 = obj19 == null;
			object obj34 = !flag20;
			obj23 = obj18;
			obj24 = obj19;
			if (obj34 != null)
			{
				continue;
			}
			time = num2;
			text = text4;
			goto IL_06af;
			IL_0433:
			// not recovered: Method not found @186D9C8
			obj18 = 0;
			goto IL_0afe;
			IL_02d4:
			// not recovered: Method not found @186D9C8
			obj18 = 0;
			goto IL_0a42;
			IL_0a42:
			// not recovered: Unmanaged memory load: [v743 @ X0_v50+8]
			text3 = (string)0;
			// not recovered: Indirect call: [v743 @ X0_v50] (should have been resolved before IL gen)
			object obj35 = obj36 & 1;
			bool flag21 = obj35 == null;
			obj12 = (object)(&obj13);
			ex2 = null;
			obj14 = 0;
			time = num2;
			text = text4;
			if (flag21)
			{
				break;
			}
			bool flag22 = obj19 == null;
			time = num2;
			text = text4;
			if (flag22)
			{
				goto IL_06bd;
			}
			object obj37 = obj19;
			// not recovered: Unmanaged memory load: [v776 @ X8_v33+126]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v776 @ X8_v33+126]
			if ((nint)0 == 0)
			{
				goto IL_0433;
			}
			// not recovered: Unmanaged memory load: [v776 @ X8_v33+90]
			object obj39 = (nint)0 + (nint)8;
			bool flag23 = flag6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v812 @ X10_v27-8]
				num = 0f - (float)obj21;
				flag = num < 0f;
				// not recovered: Unmanaged memory load: [v812 @ X10_v27-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj38--;
				num = (float)obj38 - 1f;
				flag = num < 0f;
				flag2 = num == 0f;
				obj7 = obj39 + 16;
				flag6 = (nint)obj38 != 1;
				flag23 = flag6;
				obj39 = obj7;
				if (flag6)
				{
					continue;
				}
				goto IL_0433;
			}
			object obj40 = obj37 + obj39;
			object obj41 = obj40 + 304;
			flag6 = flag23;
			obj7 = obj39;
			goto IL_0afe;
		}
		goto IL_078d;
		IL_078d:
		object obj42 = obj12;
		if (obj12 == null)
		{
			goto IL_0be2;
		}
		object obj43 = obj42;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj44 = 0;
		// not recovered: Unmanaged memory load: [v661 @ X8_v15+126]
		object obj45 = 0;
		// not recovered: Unmanaged memory load: [v661 @ X8_v15+126]
		if ((nint)0 == 0)
		{
			goto IL_0856;
		}
		// not recovered: Unmanaged memory load: [v661 @ X8_v15+90]
		object obj46 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v750 @ X10_v12-8]
			if (0 == (nint)obj44)
			{
				break;
			}
			obj45--;
			obj46 += 16;
			if ((nint)obj45 != 1)
			{
				continue;
			}
			goto IL_0856;
		}
		object obj47 = obj43 + obj46;
		object obj48 = obj47 + 304;
		goto IL_0c2e;
	}

	[Token(Token = "0x6000F3E")]
	[Address(RVA = "0x19F304C", Offset = "0x19EF04C", Length = "0x48")]
	private void _0024DIsCus()
	{
		float time = Time.time;
		object obj = this + 376;
		_0024WAIhLi = 0f;
		_0024RRAluS = 0f;
		float num = time + 4f;
		_0024mzfyiQ = null;
		_0024NkrkDA = num;
		// not recovered: Method not found @1833880
		_0024tLFzXc = false;
		_0024qJnxvT = -1f;
	}

	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0x19F3094", Offset = "0x19EF094", Length = "0x54")]
	private void OnApplicationPause(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		if (obj == null && _0024KuFVaG())
		{
			float time = Time.time;
			object obj2 = this + 376;
			_0024WAIhLi = 0f;
			_0024RRAluS = 0f;
			float num = time + 4f;
			_0024mzfyiQ = null;
			_0024NkrkDA = num;
			// not recovered: Method not found @1833880
			_0024tLFzXc = false;
			_0024qJnxvT = -1f;
		}
	}

	[Token(Token = "0x6000F40")]
	[Address(RVA = "0x19F16AC", Offset = "0x19ED6AC", Length = "0x3CC")]
	private unsafe int _0024TmjqgA()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag5 = default;
		string text;
		if (flag && ((MapVote)flag)._0024KuFVaG())
		{
			bool flag2 = obj3 == null;
			text = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v82 @ X20_v5 (UnityEngine.Object)+50]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v82 @ X20_v5 (UnityEngine.Object)+50]
				bool flag3 = (nint)0 == 0;
				text = null;
				if (!flag3)
				{
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v297 @ X8_v24+126]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v297 @ X8_v24+126]
					if ((nint)0 == 0)
					{
						goto IL_01bc;
					}
					// not recovered: Unmanaged memory load: [v297 @ X8_v24+90]
					object obj9 = (nint)0 + (nint)8;
					bool flag4 = flag5;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v449 @ X10_v37-8]
						float num = 0f - (float)obj7;
						bool flag6 = num < 0f;
						// not recovered: Unmanaged memory load: [v449 @ X10_v37-8]
						if (0 == (nint)obj7)
						{
							break;
						}
						obj8--;
						num = (float)obj8 - 1f;
						flag6 = num < 0f;
						bool flag7 = num == 0f;
						obj7 = obj9 + 16;
						flag5 = (nint)obj8 != 1;
						flag4 = flag5;
						obj9 = obj7;
						if (flag5)
						{
							continue;
						}
						goto IL_01bc;
					}
					object obj10 = obj6 + obj9;
					object obj11 = obj10 + 304;
					flag5 = flag4;
					obj7 = obj9;
					goto IL_0878;
				}
			}
			goto IL_0603;
		}
		int num2 = 1;
		goto IL_07e0;
		IL_06af:
		object obj13 = default;
		object obj12 = obj13;
		if (obj13 == null)
		{
			goto IL_0a6a;
		}
		object obj14 = obj12;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v629 @ X8_v18+126]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v629 @ X8_v18+126]
		if ((nint)0 == 0)
		{
			goto IL_0778;
		}
		// not recovered: Unmanaged memory load: [v629 @ X8_v18+90]
		object obj17 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v704 @ X10_v13-8]
			if (0 == (nint)obj15)
			{
				break;
			}
			obj16--;
			obj17 += 16;
			if ((nint)obj16 != 1)
			{
				continue;
			}
			goto IL_0778;
		}
		object obj18 = obj14 + obj17;
		object obj19 = obj18 + 304;
		goto IL_0ab6;
		IL_0611:
		num2 = 1;
		goto IL_0a39;
		IL_0a6a:
		OutOfMemoryException ex = default;
		bool flag8 = ex == null;
		object obj20 = !flag8;
		object obj21 = default;
		if (obj20 == null)
		{
			bool flag9 = obj21 == null;
			object obj22 = !flag9;
			OutOfMemoryException ex2 = ex;
			if (obj22 == null)
			{
				goto IL_07e0;
			}
		}
		else
		{
			OutOfMemoryException ex2 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		goto IL_0a47;
		IL_0603:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0611;
		IL_0ab6:
		// not recovered: Unmanaged memory load: [v762 @ X0_v34+8]
		text = (string)0;
		// not recovered: Indirect call: [v762 @ X0_v34] (should have been resolved before IL gen)
		goto IL_0a6a;
		IL_0778:
		// not recovered: Method not found @186D9C8
		object obj23 = 0;
		goto IL_0ab6;
		IL_07e0:
		return num2;
		IL_054b:
		object obj24 = default;
		obj13 = (object)(&obj24);
		ex = null;
		obj21 = 0;
		goto IL_0a39;
		IL_0a39:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = 1;
		}
		else
		{
			bool flag10 = (nint)text != 1;
			ex3 = ex6;
			if (flag10)
			{
				goto IL_0a47;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj25 = default;
			ex = (OutOfMemoryException)obj25;
		}
		goto IL_06af;
		IL_01bc:
		// not recovered: Method not found @186D9C8
		obj23 = 0;
		goto IL_0878;
		IL_0878:
		// not recovered: Unmanaged memory load: [v463 @ X0_v43+8]
		text = (string)0;
		// not recovered: Indirect call: [v463 @ X0_v43] (should have been resolved before IL gen)
		object obj26 = default;
		bool flag11 = obj26 == null;
		obj13 = (object)(&obj24);
		ex = null;
		obj21 = 0;
		if (flag11)
		{
			goto IL_0611;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj28 = 0;
		object obj29 = obj26;
		num2 = 1;
		UnityEngine.Object obj35 = default;
		object obj39 = default;
		while (true)
		{
			object obj30 = obj29;
			// not recovered: Unmanaged memory load: [v512 @ X8_v29+126]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v512 @ X8_v29+126]
			if ((nint)0 == 0)
			{
				goto IL_02ed;
			}
			// not recovered: Unmanaged memory load: [v512 @ X8_v29+90]
			object obj32 = (nint)0 + (nint)8;
			bool flag12 = flag5;
			object obj7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v573 @ X10_v32-8]
				float num = 0f - (float)obj27;
				bool flag6 = num < 0f;
				// not recovered: Unmanaged memory load: [v573 @ X10_v32-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				obj31--;
				num = (float)obj31 - 1f;
				flag6 = num < 0f;
				bool flag7 = num == 0f;
				obj7 = obj32 + 16;
				flag5 = (nint)obj31 != 1;
				flag12 = flag5;
				obj32 = obj7;
				if (flag5)
				{
					continue;
				}
				goto IL_02ed;
			}
			object obj33 = obj30 + obj32;
			object obj34 = obj33 + 304;
			flag5 = flag12;
			obj7 = obj32;
			goto IL_0917;
			IL_05df:
			NullReferenceException ex7 = new NullReferenceException();
			obj13 = (object)(&obj24);
			ex = null;
			obj21 = 0;
			goto IL_0603;
			IL_0434:
			// not recovered: Method not found @186D9C8
			obj23 = 0;
			goto IL_09c3;
			IL_09c3:
			// not recovered: Indirect call: [v790 @ X0_v53] (should have been resolved before IL gen)
			bool flag13 = obj35;
			bool flag14 = !flag13;
			text = null;
			if (!flag14)
			{
				bool flag15 = (object)obj35 == null;
				text = null;
				if (flag15)
				{
					goto IL_05df;
				}
				// not recovered: Unmanaged memory load: [v794 @ X0_v55 (UnityEngine.Object)+20]
				text = (string)0;
				// not recovered: Unmanaged memory load: [v794 @ X0_v55 (UnityEngine.Object)+20]
				float num3 = ((PlayerNetwork)obj3)._0024sSclBt((string)0);
				float num = num3 - 8f;
				bool flag6 = (double)num3 < 8.0;
				bool flag7 = num == 0f;
				obj23 = 0;
				if (flag6)
				{
					num2++;
					bool flag16 = obj26 == null;
					object obj36 = !flag16;
					obj29 = obj26;
					obj23 = 0;
					if (obj36 != null)
					{
						continue;
					}
					goto IL_05ad;
				}
			}
			bool flag17 = obj26 == null;
			object obj37 = !flag17;
			obj29 = obj26;
			if (obj37 != null)
			{
				continue;
			}
			goto IL_054b;
			IL_02ed:
			// not recovered: Method not found @186D9C8
			obj23 = 0;
			goto IL_0917;
			IL_0917:
			// not recovered: Unmanaged memory load: [v624 @ X0_v47+8]
			text = (string)0;
			// not recovered: Indirect call: [v624 @ X0_v47] (should have been resolved before IL gen)
			object obj38 = obj39 & 1;
			bool flag18 = obj38 == null;
			obj13 = (object)(&obj24);
			ex = null;
			obj21 = 0;
			if (flag18)
			{
				break;
			}
			if (obj26 != null)
			{
				object obj40 = obj26;
				// not recovered: Unmanaged memory load: [v688 @ X8_v33+126]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v688 @ X8_v33+126]
				if ((nint)0 == 0)
				{
					goto IL_0434;
				}
				// not recovered: Unmanaged memory load: [v688 @ X8_v33+90]
				object obj42 = (nint)0 + (nint)8;
				bool flag19 = flag5;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v776 @ X10_v27-8]
					float num = 0f - (float)obj28;
					bool flag6 = num < 0f;
					// not recovered: Unmanaged memory load: [v776 @ X10_v27-8]
					if (0 == (nint)obj28)
					{
						break;
					}
					obj41--;
					num = (float)obj41 - 1f;
					flag6 = num < 0f;
					bool flag7 = num == 0f;
					obj7 = obj42 + 16;
					flag5 = (nint)obj41 != 1;
					flag19 = flag5;
					obj42 = obj7;
					if (flag5)
					{
						continue;
					}
					goto IL_0434;
				}
				object obj43 = obj40 + obj42;
				object obj44 = obj43 + 304;
				flag5 = flag19;
				obj7 = obj42;
				goto IL_09c3;
			}
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_05df;
		}
		goto IL_06af;
		IL_05ad:
		obj13 = (object)(&obj24);
		ex = null;
		obj21 = 0;
		obj23 = 0;
		goto IL_0a39;
		IL_0a47:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
	}

	[Token(Token = "0x6000F41")]
	[Address(RVA = "0x19F30E8", Offset = "0x19EF0E8", Length = "0x3EC")]
	private unsafe bool _0024rktQeL(string _1)
	{
		string text = _0024PxpxDo();
		bool result;
		object obj3;
		bool flag5 = default;
		string text2;
		object obj5;
		if (_1 == text)
		{
			result = true;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v230 @ X0_v11+98]
			obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			bool flag = (UnityEngine.Object)obj3;
			if (flag && ((MapVote)flag)._0024KuFVaG())
			{
				bool flag2 = obj3 == null;
				obj5 = 0;
				text2 = null;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v147 @ X20_v6 (UnityEngine.Object)+50]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v147 @ X20_v6 (UnityEngine.Object)+50]
					bool flag3 = (nint)0 == 0;
					obj5 = 0;
					text2 = null;
					if (!flag3)
					{
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [3CD5130]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v299 @ X8_v25+126]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [v299 @ X8_v25+126]
						if ((nint)0 == 0)
						{
							goto IL_01cf;
						}
						// not recovered: Unmanaged memory load: [v299 @ X8_v25+90]
						object obj10 = (nint)0 + (nint)8;
						bool flag4 = flag5;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v355 @ X10_v38-8]
							object obj11 = 0 - obj8;
							// not recovered: Unmanaged memory load: [v355 @ X10_v38-8]
							if (0 == (nint)obj8)
							{
								break;
							}
							obj9--;
							obj11 = obj9 - 1;
							bool flag6 = obj11 == null;
							obj8 = obj10 + 16;
							flag5 = (nint)obj9 != 1;
							flag4 = flag5;
							obj10 = obj8;
							if (flag5)
							{
								continue;
							}
							goto IL_01cf;
						}
						object obj12 = obj7 + obj10;
						object obj13 = obj12 + 304;
						flag5 = flag4;
						obj8 = obj10;
						obj5 = 0;
						goto IL_081f;
					}
				}
				goto IL_05ad;
			}
			result = false;
		}
		goto IL_0765;
		IL_09e7:
		// not recovered: Unmanaged memory load: [v734 @ X0_v29+8]
		text2 = (string)0;
		// not recovered: Indirect call: [v734 @ X0_v29] (should have been resolved before IL gen)
		goto IL_0a23;
		IL_09a0:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0512:
		float num = ((PlayerNetwork)obj3)._0024sSclBt(_1);
		float num2 = num - 8f;
		bool flag7 = num2 < 0f;
		object obj15 = default;
		object obj14 = (object)(&obj15);
		OutOfMemoryException ex = null;
		object obj16 = 0;
		obj5 = 0;
		text2 = _1;
		result = flag7;
		goto IL_097b;
		IL_06fd:
		// not recovered: Method not found @186D9C8
		obj5 = 0;
		goto IL_09e7;
		IL_097b:
		object obj17 = obj14;
		if (obj14 != null)
		{
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v636 @ X8_v17+126]
			object obj20 = 0;
			// not recovered: Unmanaged memory load: [v636 @ X8_v17+126]
			if ((nint)0 == 0)
			{
				goto IL_06fd;
			}
			// not recovered: Unmanaged memory load: [v636 @ X8_v17+90]
			object obj21 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v714 @ X10_v12-8]
				if (0 == (nint)obj19)
				{
					break;
				}
				obj20--;
				obj21 += 16;
				if ((nint)obj20 != 1)
				{
					continue;
				}
				goto IL_06fd;
			}
			object obj22 = obj18 + obj21;
			object obj23 = obj22 + 304;
			goto IL_09e7;
		}
		goto IL_0a23;
		IL_05ad:
		NullReferenceException ex2 = new NullReferenceException();
		NullReferenceException ex3;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj16 = 1;
		}
		else
		{
			bool flag8 = (nint)text2 != 1;
			ex3 = ex2;
			if (flag8)
			{
				goto IL_09a0;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj24 = default;
			ex = (OutOfMemoryException)obj24;
		}
		goto IL_064b;
		IL_0765:
		return result;
		IL_0a23:
		bool flag9 = ex == null;
		object obj25 = !flag9;
		if (obj25 == null)
		{
			bool flag10 = obj16 == null;
			object obj26 = !flag10;
			OutOfMemoryException ex4 = ex;
			if (obj26 == null)
			{
				goto IL_0765;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex3 = ex5;
		goto IL_09a0;
		IL_064b:
		result = false;
		goto IL_097b;
		IL_081f:
		// not recovered: Indirect call: [v394 @ X0_v44] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj28 = 0;
		object obj30 = default;
		object obj29 = obj30;
		UnityEngine.Object obj36 = default;
		object obj40 = default;
		while (true)
		{
			object obj31 = obj29;
			// not recovered: Unmanaged memory load: [v479 @ X8_v32+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v479 @ X8_v32+126]
			if ((nint)0 == 0)
			{
				goto IL_02ee;
			}
			// not recovered: Unmanaged memory load: [v479 @ X8_v32+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag11 = flag5;
			object obj8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v625 @ X10_v33-8]
				object obj11 = 0 - obj27;
				// not recovered: Unmanaged memory load: [v625 @ X10_v33-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				obj32--;
				obj11 = obj32 - 1;
				bool flag6 = obj11 == null;
				obj8 = obj33 + 16;
				flag5 = (nint)obj32 != 1;
				flag11 = flag5;
				obj33 = obj8;
				if (flag5)
				{
					continue;
				}
				goto IL_02ee;
			}
			object obj34 = obj31 + obj33;
			object obj35 = obj34 + 304;
			flag5 = flag11;
			obj8 = obj33;
			goto IL_086f;
			IL_0589:
			NullReferenceException ex6 = new NullReferenceException();
			obj14 = (object)(&obj15);
			ex = null;
			obj16 = 0;
			goto IL_05ad;
			IL_0423:
			// not recovered: Method not found @186D9C8
			obj5 = 0;
			goto IL_090a;
			IL_090a:
			// not recovered: Indirect call: [v796 @ X0_v58] (should have been resolved before IL gen)
			if ((bool)obj36)
			{
				bool flag12 = (object)obj36 == null;
				text2 = null;
				if (flag12)
				{
					goto IL_0589;
				}
				// not recovered: Unmanaged memory load: [v800 @ X0_v60 (UnityEngine.Object)+20]
				bool flag13 = (string)0 == _1;
				bool flag14 = !flag13;
				object obj37 = !flag14;
				obj5 = 0;
				if (obj37 != null)
				{
					goto IL_0512;
				}
			}
			bool flag15 = obj30 == null;
			object obj38 = !flag15;
			obj29 = obj30;
			if (obj38 == null)
			{
				throw new NullReferenceException();
			}
			continue;
			IL_02ee:
			// not recovered: Method not found @186D9C8
			obj5 = 0;
			goto IL_086f;
			IL_086f:
			// not recovered: Unmanaged memory load: [v666 @ X0_v52+8]
			text2 = (string)0;
			// not recovered: Indirect call: [v666 @ X0_v52] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			bool flag16 = obj39 == null;
			obj14 = (object)(&obj15);
			ex = null;
			obj16 = 0;
			if (flag16)
			{
				break;
			}
			if (obj30 != null)
			{
				object obj41 = obj30;
				// not recovered: Unmanaged memory load: [v725 @ X8_v36+126]
				object obj42 = 0;
				// not recovered: Unmanaged memory load: [v725 @ X8_v36+126]
				if ((nint)0 == 0)
				{
					goto IL_0423;
				}
				// not recovered: Unmanaged memory load: [v725 @ X8_v36+90]
				object obj43 = (nint)0 + (nint)8;
				bool flag17 = flag5;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v782 @ X10_v28-8]
					object obj11 = 0 - obj28;
					// not recovered: Unmanaged memory load: [v782 @ X10_v28-8]
					if (0 == (nint)obj28)
					{
						break;
					}
					obj42--;
					obj11 = obj42 - 1;
					bool flag6 = obj11 == null;
					obj8 = obj43 + 16;
					flag5 = (nint)obj42 != 1;
					flag17 = flag5;
					obj43 = obj8;
					if (flag5)
					{
						continue;
					}
					goto IL_0423;
				}
				object obj44 = obj41 + obj43;
				object obj45 = obj44 + 304;
				flag5 = flag17;
				obj8 = obj43;
				goto IL_090a;
			}
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0589;
		}
		goto IL_064b;
		IL_01cf:
		// not recovered: Method not found @186D9C8
		obj5 = 0;
		goto IL_081f;
	}

	[Token(Token = "0x6000F42")]
	[Address(RVA = "0x19F34D4", Offset = "0x19EF4D4", Length = "0x218")]
	private unsafe void _0024YWzDMx()
	{
		int[] array = _0024KlejpE;
		Map[] array2 = maps;
		object obj;
		object obj2;
		object obj3;
		object obj4;
		object obj5;
		object obj6;
		bool flag2;
		int[] array3;
		bool flag4 = default;
		object obj11 = default;
		object obj10 = default;
		object obj9 = default;
		object obj8 = default;
		object obj7 = default;
		object obj12 = default;
		nint num;
		if (_0024KlejpE != null)
		{
			if (maps != null)
			{
				obj = array2.Length;
				bool flag = array.Length < array2.Length;
				obj2 = !flag;
				obj3 = array.Length - array2.Length;
				obj4 = array.Length ^ array2.Length;
				obj5 = array.Length ^ obj3;
				obj6 = obj4 & obj5;
				flag2 = array.Length != array2.Length;
				if (flag2)
				{
					goto IL_011f;
				}
				IntPtr intPtr = default;
				num = intPtr;
				array3 = _0024KlejpE;
				goto IL_01d0;
			}
		}
		else
		{
			bool flag3 = maps == null;
			flag2 = flag4;
			obj6 = obj7;
			obj5 = obj8;
			obj4 = obj9;
			obj3 = obj10;
			obj2 = obj11;
			obj = obj12;
			if (!flag3)
			{
				goto IL_011f;
			}
		}
		goto IL_02a3;
		IL_02a3:
		throw new NullReferenceException();
		IL_011f:
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj13 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		IntPtr intPtr2 = default;
		_0024KlejpE = (int[])(nint)intPtr2;
		object obj14 = this + 288;
		// not recovered: Method not found @1833880
		array3 = _0024KlejpE;
		bool flag5 = _0024KlejpE == null;
		num = intPtr2;
		flag4 = flag2;
		obj7 = obj6;
		obj8 = obj5;
		obj9 = obj4;
		obj10 = obj3;
		obj11 = obj2;
		obj12 = obj;
		array = _0024KlejpE;
		if (!flag5)
		{
			goto IL_01d0;
		}
		goto IL_02a3;
		IL_01d0:
		Map[] array4 = null;
		string text2 = default;
		Dictionary<System.__Canon, int>.Enumerator enumerator = default;
		object obj18 = default;
		Dictionary<System.__Canon, int>.Enumerator enumerator4 = default;
		object obj20 = default;
		IndexOutOfRangeException ex2 = default;
		OutOfMemoryException ex7 = default;
		object obj26 = default;
		while (true)
		{
			bool flag6 = (nint)array4 < array3.Length;
			obj11 = !flag6;
			obj10 = array4 - array3.Length;
			obj9 = array4 ^ array3.Length;
			obj8 = (object)array4 ^ obj10;
			obj7 = obj9 & obj8;
			flag4 = (nint)array4 >= array3.Length;
			array2 = array4;
			obj12 = obj;
			string text;
			Dictionary<System.__Canon, int>.Enumerator enumerator2;
			if (!flag4)
			{
				bool flag7 = (nint)array4 < array3.Length;
				obj11 = !flag7;
				obj10 = array4 - array3.Length;
				obj9 = array4 ^ array3.Length;
				obj8 = (object)array4 ^ obj10;
				obj7 = obj9 & obj8;
				if (obj11 == null)
				{
					object obj15 = (object)array3 + (object)array4;
					array2 = (Map[])(array4 + 1);
					_ = 0;
					bool flag8 = _0024KlejpE == null;
					object obj16 = !flag8;
					obj12 = obj;
					array4 = array2;
					array3 = _0024KlejpE;
					if (obj16 == null)
					{
						break;
					}
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				text = text2;
				enumerator = (Dictionary<System.__Canon, int>.Enumerator)0;
				enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
				goto IL_0576;
			}
			if (_0024kKOncL == null)
			{
				break;
			}
			Dictionary<System.__Canon, int>.Enumerator enumerator3 = ((Dictionary<System.__Canon, int>)(object)_0024kKOncL).GetEnumerator();
			array4 = (Map[])(&enumerator);
			string text3;
			while (true)
			{
				bool flag9 = enumerator.MoveNext();
				if (!flag9)
				{
					break;
				}
				object obj17 = obj18 & 0x80000000L;
				bool flag10 = obj17 == null;
				object obj19 = !flag10;
				if (obj19 != null)
				{
					continue;
				}
				int[] array5 = _0024KlejpE;
				bool flag11 = _0024KlejpE == null;
				text = null;
				enumerator = enumerator4;
				obj20 = 0;
				text3 = text2;
				enumerator2 = enumerator4;
				ex2 = (IndexOutOfRangeException)(&enumerator);
				num = unchecked((nint)null);
				if (flag11)
				{
					goto IL_0576;
				}
				if ((nint)obj18 >= array5.Length || !((MapVote)flag9)._0024rktQeL(text2))
				{
					continue;
				}
				int[] array6 = _0024KlejpE;
				bool flag12 = _0024KlejpE == null;
				text = null;
				enumerator = enumerator4;
				obj20 = 0;
				text3 = text2;
				enumerator2 = enumerator4;
				ex2 = (IndexOutOfRangeException)(&enumerator);
				num = (nint)text2;
				if (flag12)
				{
					goto IL_0584;
				}
				array4 = (Map[])array6.Length;
				bool flag13 = (nint)obj18 < array6.Length;
				object obj21 = !flag13;
				text = null;
				enumerator = enumerator4;
				obj20 = 0;
				text3 = text2;
				enumerator2 = enumerator4;
				ex2 = (IndexOutOfRangeException)(&enumerator);
				num = (nint)text2;
				if (obj21 == null)
				{
					object obj22 = obj18 & 0xFFFFFFFFL;
					object obj23 = (object)_0024KlejpE + obj22;
					// not recovered: Unmanaged memory load: [v232 @ X8_v20+20]
					array4 = (Map[])((nint)0 + (nint)1);
					continue;
				}
				goto IL_0592;
			}
			// not recovered: Method not found @27AFA94
			text = null;
			enumerator = enumerator4;
			obj20 = 0;
			text3 = text2;
			enumerator2 = enumerator4;
			ex2 = (IndexOutOfRangeException)(&enumerator);
			num = unchecked((nint)null);
			IndexOutOfRangeException ex3 = (IndexOutOfRangeException)(&enumerator);
			goto IL_0522;
			IL_0576:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0584;
			IL_0592:
			ex3 = new IndexOutOfRangeException();
			goto IL_05a0;
			IL_0788:
			// not recovered: Method not found @15D4A28
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0584:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0592;
			IL_0522:
			bool flag14 = text == null;
			object obj24 = !flag14;
			if (obj24 == null)
			{
				return;
			}
			goto IL_05a0;
			IL_05a0:
			// not recovered: Method not found @186C100
			object obj25;
			OutOfMemoryException ex6;
			if (num == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				text = (string)1;
				obj25 = obj20;
			}
			else
			{
				bool flag15 = num != 1;
				ex6 = ex7;
				if (flag15)
				{
					goto IL_0788;
				}
				// not recovered: Method not found @3AE3D70
				obj25 = obj26;
				// not recovered: Method not found @3AE3D80
				obj20 = obj26;
			}
			// not recovered: Method not found @27AFA94
			bool flag16 = obj25 == null;
			num = unchecked((nint)null);
			ex3 = ex2;
			if (flag16)
			{
				goto IL_0522;
			}
			OutOfMemoryException ex8 = new OutOfMemoryException();
			num = unchecked((nint)null);
			ex6 = ex8;
			goto IL_0788;
		}
		goto IL_02a3;
	}

	[Token(Token = "0x6000F43")]
	[Address(RVA = "0x19F36EC", Offset = "0x19EF6EC", Length = "0x1CC")]
	private int _0024yZMotH()
	{
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj = 0;
		List<int> list = new List<int>();
		int[] array = _0024KlejpE;
		bool flag = _0024KlejpE == null;
		int num = 66646016;
		if (flag)
		{
			goto IL_0502;
		}
		// not recovered: Unmanaged memory load: [3CD57B0]
		obj = 0;
		int num3 = default;
		int num2 = num3;
		Map[] array3 = default;
		Map[] array2 = array3;
		object obj2 = 4294967295L;
		int[] array4 = _0024KlejpE;
		int num4 = 0;
		while (true)
		{
			object obj3 = array4.Length;
			bool flag2 = num4 < array4.Length;
			object obj4 = !flag2;
			bool flag3 = num4 >= array4.Length;
			num3 = num2;
			array3 = array2;
			array = array4;
			num = num4;
			if (flag3)
			{
				break;
			}
			array3 = maps;
			bool flag4 = maps == null;
			num3 = num2;
			array = array4;
			num = num4;
			if (!flag4)
			{
				bool flag5 = num4 < array3.Length;
				obj4 = !flag5;
				if (obj4 != null)
				{
					goto IL_058d;
				}
				object obj5 = maps + num4;
				// not recovered: Unmanaged memory load: [v231 @ X11_v6+20]
				array3 = (Map[])0;
				// not recovered: Unmanaged memory load: [v231 @ X11_v6+20]
				bool flag6 = (nint)0 == 0;
				num3 = num4;
				array = array4;
				num = num4;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [v156 @ X11_v1 (Map[])+3C]
					array3 = (Map[])0;
					// not recovered: Unmanaged memory load: [v156 @ X11_v1 (Map[])+3C]
					bool flag7 = (nint)0 == 0;
					object obj6 = !flag7;
					num3 = num4;
					if (obj6 != null)
					{
						goto IL_049e;
					}
					bool flag8 = num4 < array4.Length;
					object obj7 = !flag8;
					if (obj7 != null)
					{
						goto IL_058d;
					}
					object obj8 = array4 + num4;
					// not recovered: Unmanaged memory load: [v329 @ X10_v7+20]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [v329 @ X10_v7+20]
					bool flag9 = 0 < (nint)obj2;
					obj4 = !flag9;
					// not recovered: Unmanaged memory load: [v329 @ X10_v7+20]
					if (0 <= (nint)obj2)
					{
						goto IL_05d7;
					}
					bool flag10 = list == null;
					num3 = num4;
					array = array4;
					num = num4;
					if (!flag10)
					{
						// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj9 = (nint)0 + (nint)1;
						_ = 0;
						array = _0024KlejpE;
						bool flag11 = _0024KlejpE == null;
						num3 = num4;
						num = num4;
						if (!flag11)
						{
							// not recovered: Unmanaged memory load: [v329 @ X10_v7+20]
							obj2 = 0;
							array4 = _0024KlejpE;
							goto IL_05d7;
						}
					}
				}
			}
			goto IL_0502;
			IL_05d7:
			obj3 = array4.Length;
			bool flag12 = num4 < array4.Length;
			object obj10 = !flag12;
			if (obj10 == null)
			{
				object obj11 = array4 + num4;
				// not recovered: Unmanaged memory load: [v337 @ X8_v11+20]
				array = (int[])0;
				// not recovered: Unmanaged memory load: [v337 @ X8_v11+20]
				bool flag13 = 0 < (nint)obj2;
				obj4 = !flag13;
				// not recovered: Unmanaged memory load: [v337 @ X8_v11+20]
				flag3 = 0 != (nint)obj2;
				num3 = num4;
				if (flag3)
				{
					goto IL_049e;
				}
				bool flag14 = list == null;
				num3 = num4;
				num = num4;
				if (!flag14)
				{
					// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
					array = (int[])0;
					num3 = (int)obj;
					// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]
					obj3 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
					bool flag15 = (nint)0 == 0;
					num = num4;
					if (!flag15)
					{
						// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
						obj3 = 0;
						array3 = (Map[])array.Length;
						// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
						bool flag16 = (nint)0 < (nint)array.Length;
						obj4 = !flag16;
						if (obj4 == null)
						{
							// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj12 = (nint)0 + (nint)1;
							num3 = array.Length;
							// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
							bool flag17 = (nint)0 < (nint)array.Length;
							obj4 = !flag17;
							if (obj4 != null)
							{
								goto IL_058d;
							}
							// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj13 = num5 + 0;
						}
						else
						{
							list.AddWithResize(num4);
						}
						goto IL_049e;
					}
				}
				goto IL_0502;
			}
			goto IL_058d;
			IL_049e:
			array = _0024KlejpE;
			num = num4 + 1;
			bool flag18 = _0024KlejpE == null;
			object obj14 = !flag18;
			num2 = num3;
			array2 = array3;
			array4 = _0024KlejpE;
			num4 = num;
			if (obj14 != null)
			{
				continue;
			}
			goto IL_0502;
			IL_058d:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (int)ex;
		}
		goto IL_0510;
		IL_0510:
		if (list != null)
		{
			// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
				int index = UnityEngine.Random.Range(0, 0);
				return list[index];
			}
			return 0;
		}
		goto IL_0502;
		IL_0502:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0510;
	}

	[Token(Token = "0x6000F44")]
	[Address(RVA = "0x19F38B8", Offset = "0x19EF8B8", Length = "0x93C")]
	private void Update()
	{
		Map[] array = maps;
		if (maps == null || array.Length == 0)
		{
			return;
		}
		_0024RngQpQ();
		_0024JTXddx();
		_0024mMZunV();
		TeamBalance._0024pwiuZU();
		object obj = 66646016;
		object obj18;
		if (_0024bqQNyy == 0 || Traitors._0024rBVOZE)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v265 @ X0_v160+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v294 @ X8_v93+10]
			object obj5 = 0 & 0x80000000L;
			bool flag = obj5 == null;
			object obj6 = !flag;
			if (obj6 == null)
			{
				bool flag2 = TrainingGrounds._0024TuhcKq;
				// not recovered: Unmanaged memory load: [3CD5540]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [3CD54E0]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v364 @ X0_v166+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v368 @ X9_v26+14]
				bool flag3 = (nint)0 == 0;
				object obj11 = (flag2 ? 1 : 0) ^ 1;
				object obj12 = !flag3;
				object obj13 = obj9;
				object obj14 = obj12 | obj11;
				// not recovered: Unmanaged memory load: [v403 @ X0_v170+98]
				object obj15 = 0;
				object obj16 = obj14 & 1;
				bool flag4 = !flag2;
				object obj17 = !flag4;
				if (obj17 == null)
				{
					obj18 = 1;
					goto IL_0c2a;
				}
				goto IL_1066;
			}
		}
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj19 = 0;
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v310 @ X0_v137+98]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v243 @ X22_v3+6F0]
		bool flag5 = (nint)0 == 0;
		object obj23 = !flag5;
		if (obj23 == null)
		{
			int num32 = 1;
		}
		object obj24 = obj21;
		// not recovered: Unmanaged memory load: [v360 @ X0_v141+98]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v314 @ X9_v24+14]
		int num33 = 0;
		goto IL_1066;
		IL_0d6d:
		int _;
		float _3;
		int _2;
		_0024mtDWfz(_, _2, _3);
		_0024HSScGz(_1: true);
		goto IL_085c;
		IL_0c2a:
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v496 @ X0_v14+98]
		object obj28 = 0;
		object obj29 = obj18 & 1;
		bool flag6 = _0024bqQNyy == 0;
		object obj30 = !flag6;
		double num = default;
		if (obj30 == null)
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj31 = 0;
			object obj32 = obj31;
			// not recovered: Unmanaged memory load: [v561 @ X9_v21+98]
			object obj33 = 0;
			if ((bool)(UnityEngine.Object)obj33)
			{
				float time = Time.time;
				num = _0024lAuNDB;
				if (!(time < _0024lAuNDB))
				{
					float time2 = Time.time;
					float num2 = time2 + 1f;
					_0024lAuNDB = num2;
					object obj34 = obj31;
					// not recovered: Unmanaged memory load: [v628 @ X8_v65+98]
					object obj35 = 0;
					((Armory)obj35)._0024ynkkdR(lobbyArea);
					_2 = 0;
					num = 1.0;
				}
			}
		}
		_0024wDcDzG();
		_0024RzcIJQ();
		_0024JexSWA();
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj36 = 0;
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [v583 @ X8_v22+98]
		object obj38 = 0;
		if (_0024bqQNyy != 0)
		{
		}
		bool flag7 = (UnityEngine.Object)obj38;
		bool flag8 = !flag7;
		MapVote mapVote = (MapVote)flag7;
		if (!flag8)
		{
			_2 = _0024bqQNyy;
			((GameModes)obj38)._0024jSfytL(_0024tLFzXc, _0024bqQNyy, _0024tHepou);
			mapVote = (MapVote)obj38;
		}
		if (~(_0024tLFzXc ? 1u : 0u) == 0)
		{
			_0024YWzDMx();
			bool flag9 = (UnityEngine.Object)obj38;
			bool flag10 = !flag9;
			MapVote mapVote2 = (MapVote)flag9;
			if (!flag10)
			{
				// not recovered: Unmanaged memory load: [3CD71F0]
				object obj39 = 0;
				object obj40 = default;
				Func<System.__Canon, bool> _4 = new Func<System.__Canon, bool>(this, (IntPtr)obj40);
				// not recovered: Unmanaged memory load: [3CD71F8]
				obj40 = 0;
				((GameModes)obj38)._0024iesTdb((Func<string, bool>)_4);
				_2 = 0;
				mapVote2 = (MapVote)obj38;
			}
			int num3 = mapVote2._0024TmjqgA();
			bool flag11 = num3 <= _0024DOWDCx;
			int num4 = num3;
			if (!flag11)
			{
				float time3 = Time.time;
				float num5 = time3;
				// not recovered: Unmanaged memory load: [A1DDC8]
				float num6 = num5 + 0f;
				if (_0024rpryjo < num6)
				{
					num6 = _0024rpryjo;
				}
				_0024rpryjo = num6;
				num4 = 0;
			}
			_0024DOWDCx = num3;
			if (_0024bqQNyy != 0)
			{
				if (_0024MCorJX > 0f)
				{
					float time4 = Time.time;
					if (!(time4 < _0024MCorJX))
					{
						if ((bool)(UnityEngine.Object)obj38)
						{
							int _5 = ((GameModes)obj38)._0024lnRWvQ();
							((GameModes)obj38)._0024AhDRrh(_5);
						}
						_2 = -1;
						_3 = -1f;
						_ = 0;
						goto IL_0d6d;
					}
				}
			}
			else
			{
				int num7 = (int)(_0024tHepou & 0x80000000L);
				bool flag12 = num7 == 0;
				object obj41 = !flag12;
				if (obj41 == null)
				{
					if ((bool)(UnityEngine.Object)obj38)
					{
						int num8 = ((GameModes)obj38)._0024IVYkWz;
						int num9 = ((MapVote)num8)._0024TmjqgA();
						if (num8 >= num9)
						{
							float time5 = Time.time;
							float num10 = time5 + allVotedTime;
							if (_0024MCorJX < num10)
							{
								num10 = _0024MCorJX;
							}
							_0024MCorJX = num10;
						}
					}
					float time6 = Time.time;
					if (!(time6 < _0024MCorJX))
					{
						if ((bool)(UnityEngine.Object)obj38)
						{
							int _6 = ((GameModes)obj38)._0024ybevpS(_0024tHepou);
							((GameModes)obj38)._0024hxiOuc(_6);
						}
						float time7 = Time.time;
						float num11 = ((!(UnityEngine.Object)obj38) ? matchTime : ((GameModes)obj38)._0024ihPMkp(matchTime));
						_3 = time7 + num11;
						_2 = _0024tHepou;
						_ = 1;
						goto IL_0d6d;
					}
				}
				else
				{
					int[] array2 = _0024KlejpE;
					object obj46;
					if (array2.Length >= 1)
					{
						object obj42 = ~array2.Length;
						object obj43 = array2.Length & obj42;
						object obj44 = array2.Length & 0xFFFFFFFFL;
						object obj45 = array2 + 32;
						obj46 = 0;
						do
						{
							if (obj44 != null)
							{
								obj45 += 4;
								obj44--;
								obj46 = obj45 + obj46;
								continue;
							}
							IndexOutOfRangeException ex = new IndexOutOfRangeException();
							throw new NullReferenceException();
						}
						while ((nint)obj43 != 1);
					}
					else
					{
						obj46 = 0;
					}
					if (obj46 != null)
					{
						bool flag13 = !(_0024MCorJX < 0f);
						MapVote mapVote3 = (MapVote)num4;
						if (!flag13)
						{
							float time8 = Time.time;
							float num12 = time8 + voteTime;
							_0024MCorJX = num12;
							mapVote3 = null;
						}
						int num13 = mapVote3._0024TmjqgA();
						float num14 = _0024MCorJX;
						if ((nint)obj46 >= num13)
						{
							float time9 = Time.time;
							float num15 = time9 + allVotedTime;
							if (!(_0024MCorJX < num15))
							{
								num14 = num15;
							}
							_0024MCorJX = num14;
						}
						if (num14 > 0f)
						{
							float time10 = Time.time;
							if (!(time10 < _0024MCorJX))
							{
								int num16 = _0024yZMotH();
								float time11 = Time.time;
								_3 = time11 + modeTime;
								_2 = num16;
								_ = 0;
								goto IL_0d6d;
							}
						}
					}
					else
					{
						_0024MCorJX = -1f;
					}
				}
			}
			goto IL_085c;
		}
		int num17 = _0024bqQNyy;
		if (_0024bqQNyy == 1)
		{
			if (mapVote._0024KuFVaG() && ~(_0024FICTKE ? 1u : 0u) == 0 && _0024MCorJX > 0f)
			{
				float time12 = Time.time;
				double num18 = _0024MCorJX;
				// not recovered: Unmanaged memory load: [A1D994]
				num = num18 + 0.0;
				if ((double)time12 > num)
				{
					float time13 = Time.time;
					float num19 = time13 + 6f;
					_0024fHmMBs = num19;
					_0024mtDWfz(0, -1, -1f);
					num = 6.0;
				}
			}
			goto IL_0914;
		}
		goto IL_0d90;
		IL_085c:
		float time14 = Time.time;
		num = _0024rpryjo;
		if (!(time14 < _0024rpryjo))
		{
			bool flag14 = _0024kVySEe < 0;
			bool flag15 = _0024kVySEe == 0;
			int num20 = _0024kVySEe ^ _0024kVySEe;
			int num21 = _0024kVySEe & num20;
			bool flag16 = num21 < 0;
			bool flag17 = flag14 == flag16;
			object obj47 = !flag15;
			bool _7 = (byte)((flag17 & obj47) ? 1 : 0) != 0;
			_0024HSScGz(_7);
		}
		goto IL_0914;
		IL_0914:
		num17 = _0024bqQNyy;
		goto IL_0d90;
		IL_1066:
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj48 = 0;
		object obj49 = obj48;
		// not recovered: Unmanaged memory load: [v442 @ X0_v124+98]
		object obj50 = 0;
		// not recovered: Unmanaged memory load: [v444 @ X8_v74+14]
		if ((nint)0 != 0)
		{
			bool flag18 = _0024RcjOSv._0024RNniif;
			obj18 = (flag18 ? 1 : 0) ^ 1;
		}
		else
		{
			obj18 = 0;
		}
		goto IL_0c2a;
		IL_0d90:
		bool flag19 = num17 == 0;
		object obj51 = !flag19;
		float num22 = 0f;
		if (obj51 == null)
		{
			if (_0024tHepou >= 0)
			{
				num22 = 1f;
				num = 1.0;
			}
			else
			{
				num22 = 0f;
				num = 1.0;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj52 = 0;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		object obj53 = obj52;
		// not recovered: Unmanaged memory load: [v818 @ X9_v10+98]
		object obj54 = 0;
		double num23 = num - (double)num22;
		bool flag20 = num23 < 0.0;
		bool flag21 = num23 == 0.0;
		object obj55 = num ^ (double)num22;
		object obj56 = num ^ num23;
		object obj57 = obj55 & obj56;
		bool flag22 = (nint)obj57 < 0;
		bool flag23 = flag20 == flag22;
		object obj58 = !flag21;
		object obj59 = flag23 & obj58;
		object obj60 = ~obj59;
		if (obj60 != null)
		{
			num = num22;
		}
		double num24 = num;
		// not recovered: Unmanaged memory load: [A1DE9C]
		double num25 = num24 * 0.0;
		double num26 = num25;
		// not recovered: Unmanaged memory load: [v114 @ X9_v11+4]
		double num27 = num26 - 0.0;
		bool flag24 = num27 < 0.0;
		bool flag25 = num27 == 0.0;
		double num28 = num25;
		// not recovered: Unmanaged memory load: [v114 @ X9_v11+4]
		object obj61 = num28 ^ 0;
		object obj62 = num25 ^ num27;
		object obj63 = obj61 & obj62;
		bool flag26 = (nint)obj63 < 0;
		bool flag27 = flag24 == flag26;
		object obj64 = !flag25;
		object obj65 = flag27 & obj64;
		object obj66 = ~obj65;
		if (obj66 != null)
		{
			// not recovered: Unmanaged memory load: [v114 @ X9_v11+4]
			num25 = 0.0;
		}
		if (!((double)_0024BFtLtT < num25))
		{
			bool flag28 = num17 == 0;
			object obj67 = !flag28;
			if (obj67 == null)
			{
				int num29 = (int)(_0024tHepou & 0x80000000L);
				bool flag29 = num29 == 0;
				object obj68 = !flag29;
				if (obj68 == null)
				{
					_0024MhBRPw();
				}
			}
			_0024nHgUnV(num22);
		}
		float time15 = Time.time;
		if (!(time15 < _0024wdmfnY))
		{
			float time16 = Time.time;
			float num30 = time16;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num31 = num30 + 0f;
			_0024wdmfnY = num31;
			_0024qsHfye();
		}
	}

	[Token(Token = "0x6000F45")]
	[Address(RVA = "0x19EFEA4", Offset = "0x19EBEA4", Length = "0x14C")]
	private static Vector3[] _0024hvfkkL(Transform[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		if (_1 != null)
		{
			object obj2 = _1.Length;
		}
		else
		{
			object obj2 = 0;
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		Vector3[] array = default;
		if (array != null)
		{
			if (array.Length < 1)
			{
				goto IL_01d1;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj3 = 0;
			object obj4 = array + 40;
			object obj5 = _1 + 32;
			object obj6 = 0;
			object obj7 = 0;
			while (_1 != null)
			{
				bool flag = (nint)obj6 < _1.Length;
				object obj8 = !flag;
				if (obj8 == null)
				{
					bool flag2 = obj7 == null;
					object obj9 = !flag2;
					if (obj9 == null)
					{
						obj7 = 1;
					}
					// not recovered: Unmanaged memory load: [v87 @ X27_v4+v91 @ X22_v5*8]
					if ((bool)(UnityEngine.Object)0)
					{
						bool flag3 = (nint)obj6 < _1.Length;
						object obj10 = !flag3;
						if (obj10 != null)
						{
							goto IL_01d6;
						}
						// not recovered: Unmanaged memory load: [v87 @ X27_v4+v91 @ X22_v5*8]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v87 @ X27_v4+v91 @ X22_v5*8]
						Vector3 localScale = ((Transform)0).localScale;
					}
					else
					{
						object obj11 = obj3;
						// not recovered: Unmanaged memory load: [v282 @ X8_v15+98]
						object obj12 = 0;
					}
					bool flag4 = (nint)obj6 < array.Length;
					object obj13 = !flag4;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [v283 @ X8_v16+C]
						_ = 0;
						// not recovered: Unmanaged memory load: [v283 @ X8_v16+10]
						_ = 0;
						obj6++;
						// not recovered: Unmanaged memory load: [v283 @ X8_v16+14]
						obj4 = 0;
						obj4 += 12;
						if ((nint)obj6 < array.Length)
						{
							continue;
						}
						goto IL_01d1;
					}
				}
				goto IL_01d6;
				IL_01d6:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
			}
		}
		return (Vector3[])(object)new NullReferenceException();
		IL_01d1:
		return array;
	}

	[Token(Token = "0x6000F46")]
	[Address(RVA = "0x19F48E8", Offset = "0x19F08E8", Length = "0x280")]
	private void _0024MhBRPw()
	{
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = this + 508;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v80 @ X8_v12+98]
		object obj7 = 0;
		object obj8 = obj4 - obj7;
		// not recovered: Unmanaged memory load: [this @ X0 (MapVote)+204]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v13+8]
		object obj9 = num - 0;
		object obj10 = obj8 * obj8;
		object obj11 = obj9 * obj9;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		object obj12 = obj11 + obj10;
		// not recovered: Unmanaged memory load: [A1D78C]
		if ((nint)obj12 < 0)
		{
			return;
		}
		Vector3[] array = _0024PqxNer;
		int num2 = 0;
		object obj13 = 0;
		object obj14;
		object obj26 = default;
		object obj35 = default;
		do
		{
			if (num2 < array.Length)
			{
				bool flag = ((GameModes)obj3)._0024zRzbjN(num2, _0024tHepou);
				array = _0024PqxNer;
				num2++;
				obj13 += flag;
				bool flag2 = _0024PqxNer == null;
				obj14 = !flag2;
				continue;
			}
			object obj15 = obj13 - 2;
			bool flag3 = (nint)obj15 < 0;
			bool flag4 = obj15 == null;
			object obj16 = obj13 ^ 2;
			object obj17 = obj13 ^ obj15;
			object obj18 = obj16 & obj17;
			bool flag5 = (nint)obj18 < 0;
			// not recovered: Unmanaged memory load: [A1C9E0]
			double num3 = 0.0;
			bool flag6 = flag3 == flag5;
			object obj19 = !flag4;
			object obj20 = flag6 & obj19;
			object obj21 = ~obj20;
			if (obj21 == null)
			{
				// not recovered: Unmanaged memory load: [A1D7C0]
				double num4 = 0.0;
			}
			else
			{
				double num4 = 1.0;
			}
			object obj22 = obj13 - 1;
			bool flag7 = flag3 == flag5;
			object obj23 = !flag4;
			object obj24 = flag7 & obj23;
			object obj25 = ~obj24;
			double num5;
			if (obj25 == null)
			{
				// not recovered: Unmanaged memory load: [A1D9B0]
				num5 = 0.0;
			}
			else
			{
				num5 = 1.0;
			}
			double num6 = num3 * (double)obj26;
			object obj27 = 0;
			int num7 = 0;
			object obj28 = 0;
			object obj38;
			do
			{
				if (num7 >= array.Length)
				{
					return;
				}
				Transform[] array2 = modeCards;
				bool flag8 = num7 < array2.Length;
				object obj29 = !flag8;
				if (obj29 == null)
				{
					object obj30 = array2 + num7;
					// not recovered: Unmanaged memory load: [v358 @ X8_v22+20]
					if (!(UnityEngine.Object)0 || !((GameModes)obj3)._0024zRzbjN(num7, _0024tHepou))
					{
						goto IL_04fa;
					}
					Transform[] array3 = modeCards;
					bool flag9 = num7 < array3.Length;
					object obj31 = !flag9;
					if (obj31 == null)
					{
						object obj32 = array3 + num7;
						object obj33 = obj28 - obj22;
						double num8 = num5 * (double)obj33;
						object obj34 = obj4 * obj35;
						double num9 = num8;
						// not recovered: Unmanaged memory load: [this @ X0 (MapVote)+204]
						double num10 = num9 * 0.0;
						Vector3 position = _0024nQQeuE + obj34;
						// not recovered: Unmanaged memory load: [this @ X0 (MapVote)+1F8]
						num3 = 0.0 + num10;
						// not recovered: Unmanaged memory load: [v360 @ X8_v26+20]
						((Transform)0).position = position;
						Vector3[] array4 = _0024PqxNer;
						bool flag10 = num7 < array4.Length;
						object obj36 = !flag10;
						if (obj36 == null)
						{
							object obj37 = (object)array4 + obj27;
							obj28++;
							goto IL_04fa;
						}
					}
				}
				throw new IndexOutOfRangeException();
				IL_04fa:
				array = _0024PqxNer;
				num7++;
				obj27 += 12;
				bool flag11 = _0024PqxNer == null;
				obj38 = !flag11;
			}
			while (obj38 != null);
			break;
		}
		while (obj14 != null);
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000F47")]
	[Address(RVA = "0x19EFFF0", Offset = "0x19EBFF0", Length = "0x1F8")]
	private void _0024nHgUnV(float _1)
	{
		Vector3[] array = _0024NRrXYv;
		_0024BFtLtT = _1;
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			if ((nint)obj < array.Length)
			{
				Transform[] array2 = mapCards;
				bool flag = (nint)obj < array2.Length;
				object obj3 = !flag;
				if (obj3 != null)
				{
					break;
				}
				bool flag2 = (nint)obj < array.Length;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					break;
				}
				object obj5 = (object)array2 + obj;
				float num = _1 - 0.5f;
				bool _2 = num < 0f;
				object obj6 = (object)array + obj2;
				// not recovered: Unmanaged memory load: [v106 @ X9_v11+20]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v376 @ X8_v24+20]
				_0024ANKSqy((Transform)num2, (Vector3)0, _2);
				array = _0024NRrXYv;
				obj++;
				obj2 += 12;
				bool flag3 = _0024NRrXYv == null;
				object obj7 = !flag3;
				if (obj7 != null)
				{
					continue;
				}
				goto IL_031e;
			}
			Vector3[] array3 = _0024PqxNer;
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj8 = 0;
			object obj9 = 0;
			object obj10 = 0;
			int num3 = 0;
			while (true)
			{
				if (num3 >= array3.Length)
				{
					return;
				}
				object obj11 = obj8;
				// not recovered: Unmanaged memory load: [v384 @ X8_v12+98]
				object obj12 = 0;
				bool flag4 = obj9 == null;
				object obj13 = !flag4;
				if (obj13 == null)
				{
					obj9 = 1;
				}
				bool flag5;
				if (!(UnityEngine.Object)obj12)
				{
					flag5 = true;
				}
				else
				{
					object obj14 = obj8;
					// not recovered: Unmanaged memory load: [v409 @ X8_v21+98]
					object obj15 = 0;
					flag5 = ((GameModes)obj15)._0024zRzbjN(num3, _0024tHepou);
				}
				Transform[] array4 = modeCards;
				bool flag6 = num3 < array4.Length;
				object obj16 = !flag6;
				if (obj16 != null)
				{
					break;
				}
				Vector3[] array5 = _0024PqxNer;
				bool flag7 = num3 < array5.Length;
				object obj17 = !flag7;
				if (obj17 != null)
				{
					break;
				}
				object obj18 = array4 + num3;
				float num4 = _1 - 0.5f;
				bool flag8 = num4 < 0f;
				object obj19 = (double)_1 ^ 0.5;
				object obj20 = _1 ^ num4;
				object obj21 = obj19 & obj20;
				bool flag9 = (nint)obj21 < 0;
				object obj22 = (object)array5 + obj10;
				bool flag10 = flag8 == flag9;
				bool _3 = flag10 & flag5;
				// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v420 @ X9_v9+20]
				_0024ANKSqy((Transform)num5, (Vector3)0, _3);
				array3 = _0024PqxNer;
				num3++;
				obj10 += 12;
				bool flag11 = _0024PqxNer == null;
				object obj23 = !flag11;
				if (obj23 != null)
				{
					continue;
				}
				goto IL_031e;
			}
			break;
			IL_031e:
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F48")]
	[Address(RVA = "0x19F5868", Offset = "0x19F1868", Length = "0x100")]
	private static void _0024ANKSqy(Transform _1, Vector3 _2, bool _3)
	{
		if ((bool)_1)
		{
			GameObject gameObject = _1.gameObject;
			bool activeSelf = gameObject.activeSelf;
			if (activeSelf != _3)
			{
				GameObject gameObject2 = _1.gameObject;
				gameObject2.SetActive(_3);
			}
			_1.localScale = _2;
		}
	}

	[Token(Token = "0x6000F49")]
	[Address(RVA = "0x19F5968", Offset = "0x19F1968", Length = "0x3C")]
	public void _0024JCzyqZ()
	{
		// not recovered: Method not found @26BF84C
		_0024CDRCzP = -1;
		_0024mtDWfz(0, -1, -1f);
	}

	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0x19F41F4", Offset = "0x19F01F4", Length = "0x8")]
	private bool _0024aCMcfs()
	{
		return TrainingGrounds._0024TuhcKq;
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0x19F44FC", Offset = "0x19F04FC", Length = "0x1A8")]
	private void _0024RzcIJQ()
	{
		if ((_0024bqQNyy != 0 && !Traitors._0024rBVOZE) || !lobbyArea)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v12+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v138 @ X8_v12+10]
		object obj4 = 0 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		if (obj5 != null)
		{
			return;
		}
		bool flag2 = TeleportFade._0024ZMneaX;
		bool flag3 = !flag2;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			return;
		}
		bool flag4 = TrainingGrounds._0024TuhcKq;
		bool flag5 = !flag4;
		object obj7 = !flag5;
		if (obj7 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v161 @ X8_v18+98]
		object obj10 = 0;
		// not recovered: Method not found @1939EC8
		if (!(UnityEngine.Object)obj10)
		{
			return;
		}
		UnityEngine.Object obj11 = default;
		if ((bool)obj11)
		{
			// not recovered: Unmanaged memory load: [v168 @ X0_v21 (UnityEngine.Object)+E0]
			bool flag6 = (nint)0 == 0;
			object obj12 = !flag6;
			if (obj12 != null)
			{
				return;
			}
		}
		if (!_0024QpFSdb((Player)obj10))
		{
			_0024CyNfqD();
		}
	}

	[Token(Token = "0x6000F4C")]
	[Address(RVA = "0x19F59A4", Offset = "0x19F19A4", Length = "0x78")]
	private bool _0024QpFSdb(Player _1)
	{
		if ((object)_1 != null && (object)_1.headCollider != null)
		{
			Transform transform = _1.headCollider.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				if ((object)lobbyArea != null)
				{
					Vector3 position2 = default;
					Vector3 vector = lobbyArea.InverseTransformPoint(position2);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					object obj = default;
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
					object obj2 = !flag;
					double num = (double)obj - 0.5;
					bool flag2 = num == 0.0;
					object obj3 = !flag2;
					object obj4 = obj2 & obj3;
					bool result = false;
					if (obj4 == null)
					{
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						object obj5 = default;
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
						object obj6 = !flag3;
						double num2 = (double)obj5 - 0.5;
						bool flag4 = num2 == 0.0;
						object obj7 = !flag4;
						object obj8 = obj6 & obj7;
						result = false;
						if (obj8 == null)
						{
							// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
							bool flag5 = 0.5 < 0.5;
							object obj9 = !flag5;
							double num3 = 0.5 - 0.5;
							bool flag6 = num3 == 0.0;
							object obj10 = ~obj9;
							bool flag7 = (byte)((obj10 | flag6) ? 1 : 0) != 0;
							result = flag7;
						}
					}
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000F4D")]
	[Address(RVA = "0x19F46A4", Offset = "0x19F06A4", Length = "0x244")]
	private void _0024JexSWA()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v61 @ X8_v7+98]
		object obj4 = 0;
		object obj5 = obj;
		int num = _0024bqQNyy;
		if (_0024bqQNyy == 1)
		{
			// not recovered: Unmanaged memory load: [v86 @ X0_v7+98]
			object obj6 = 0;
			UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
			bool flag = Traitors._0024rBVOZE;
			bool flag2 = !flag;
			object obj8 = !flag2;
			if (obj8 == null && (bool)lobbyArea)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj9 = 0;
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v178 @ X0_v21+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v25+10]
				object obj12 = 0 & 0x80000000L;
				bool flag3 = obj12 == null;
				object obj13 = !flag3;
				if (obj13 == null)
				{
					bool flag4 = TeleportFade._0024ZMneaX;
					bool flag5 = !flag4;
					object obj14 = !flag5;
					if (obj14 == null)
					{
						bool flag6 = TrainingGrounds._0024TuhcKq;
						bool flag7 = !flag6;
						object obj15 = !flag7;
						if (obj15 == null && (bool)(UnityEngine.Object)obj4)
						{
							if ((bool)(UnityEngine.Object)obj6)
							{
								// not recovered: Unmanaged memory load: [v101 @ X21_v6 (UnityEngine.Object)+E0]
								bool flag8 = (nint)0 == 0;
								object obj16 = !flag8;
								if (obj16 != null)
								{
									goto IL_0260;
								}
							}
							bool flag9 = (byte)(~(_0024WqITfF ? 1u : 0u)) != 0;
							object obj17 = !flag9;
							if (obj17 != null || _0024QpFSdb((Player)obj4))
							{
								float deltaTime = Time.deltaTime;
								float num2 = _0024ubdjVh + deltaTime;
								bool flag10 = (double)num2 < 0.25;
								_0024ubdjVh = num2;
								if (!flag10)
								{
									_0024ubdjVh = 0f;
									_0024WqITfF = false;
									if (_0024QpFSdb((Player)obj4))
									{
										_0024CyNfqD();
									}
								}
								return;
							}
						}
					}
				}
			}
			goto IL_0260;
		}
		goto IL_02a1;
		IL_02a1:
		_0024ubdjVh = 0f;
		bool flag11 = num == 0;
		object obj18 = !flag11;
		if (obj18 == null)
		{
			_0024WqITfF = false;
		}
		return;
		IL_0260:
		num = _0024bqQNyy;
		goto IL_02a1;
	}

	[Token(Token = "0x6000F4E")]
	[Address(RVA = "0x19F41FC", Offset = "0x19F01FC", Length = "0x300")]
	private void _0024wDcDzG()
	{
		bool flag = _0024bqQNyy == 0;
		object obj = !flag;
		if (obj != null || (int)(_0024tHepou & 0x80000000L) == 0)
		{
			return;
		}
		bool flag2 = TrainingGrounds._0024TuhcKq;
		bool flag3 = !flag2;
		object obj2 = !flag3;
		if (obj2 != null || _0024BFtLtT > 0f || pads == null)
		{
			return;
		}
		float num = Time.time;
		if (num < _0024pTlmac)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v280 @ X8_v11+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		if (!(UnityEngine.Object)obj5)
		{
			return;
		}
		if (obj5 != null)
		{
			Transform[] array = _0024xAnOKg;
			if (_0024xAnOKg != null)
			{
				// not recovered: Unmanaged memory load: [v74 @ X21_v3 (UnityEngine.Object)+30]
				int num2 = 0;
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				if (array.Length < 1)
				{
					return;
				}
				object obj7 = array.Length & 0xFFFFFFFFL;
				int num3 = 0;
				while (true)
				{
					bool flag4 = num3 < (nint)obj7;
					object obj8 = !flag4;
					if (obj8 != null)
					{
						break;
					}
					object obj9 = _0024xAnOKg + num3;
					object obj10 = obj9 + 32;
					if ((bool)(UnityEngine.Object)obj10)
					{
						Transform[] array2 = pads;
						if (pads == null)
						{
							goto IL_0656;
						}
						num2 = 0;
						Vector3 vector = (Vector3)num;
						while (true)
						{
							bool flag5 = num2 >= array2.Length;
							num = (float)vector;
							if (flag5)
							{
								break;
							}
							Map[] array3 = maps;
							if (maps != null)
							{
								bool flag6 = num2 >= array3.Length;
								num = (float)vector;
								if (flag6)
								{
									break;
								}
								bool flag7 = num2 < array2.Length;
								object obj11 = !flag7;
								if (obj11 != null)
								{
									goto end_IL_06f6;
								}
								object obj12 = array2 + num2;
								// not recovered: Unmanaged memory load: [v492 @ X8_v22+20]
								if (!(UnityEngine.Object)0)
								{
									goto IL_0572;
								}
								Map[] array4 = maps;
								if (maps != null)
								{
									bool flag8 = num2 < array4.Length;
									object obj13 = !flag8;
									if (obj13 != null)
									{
										goto end_IL_06f6;
									}
									object obj14 = maps + num2;
									// not recovered: Unmanaged memory load: [v532 @ X8_v26+20]
									object obj15 = 0;
									// not recovered: Unmanaged memory load: [v532 @ X8_v26+20]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v407 @ X8_v27+3C]
										bool flag9 = (nint)0 == 0;
										object obj16 = !flag9;
										if (obj16 != null)
										{
											goto IL_0572;
										}
										Transform[] array5 = pads;
										if (pads != null)
										{
											bool flag10 = num2 < array5.Length;
											object obj17 = !flag10;
											if (obj17 != null)
											{
												goto end_IL_06f6;
											}
											bool flag11 = num3 < array.Length;
											object obj18 = !flag11;
											if (obj18 != null)
											{
												goto end_IL_06f6;
											}
											object obj19 = pads + num2;
											Vector3 vector2 = GorillaBodyRig._0024MDzDwd(num3, (Transform)obj10);
											// not recovered: Unmanaged memory load: [v409 @ X8_v30+20]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v409 @ X8_v30+20]
												Vector3 vector3 = ((Transform)0).InverseTransformPoint(vector);
												// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
												double num4 = (double)padSize * 0.5;
												if (vector <= (object)num4)
												{
													// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
													// not recovered: Unmanaged memory load: [this @ X0 (MapVote)+4C]
													vector = (Vector3)(0 * 0.5);
													if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024pTlmac) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector))
													{
														// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
														// not recovered: Unmanaged memory load: [this @ X0 (MapVote)+50]
														vector = (Vector3)(0 * 0.5);
														if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024pTlmac) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector))
														{
															float time = Time.time;
															float num5 = time + padCooldown;
															bool flag12 = _0024CDRCzP == num2;
															_0024pTlmac = num5;
															if (!flag12)
															{
																_0024OCgxMQ(num2);
																_0024RcOtJH(num3);
																GameMenu._0024DpbNTp();
															}
															return;
														}
													}
												}
												goto IL_0572;
											}
										}
									}
								}
							}
							goto IL_0656;
							IL_0572:
							array2 = pads;
							num2++;
							bool flag13 = pads == null;
							object obj20 = !flag13;
							if (obj20 != null)
							{
								continue;
							}
							goto IL_0656;
						}
					}
					obj7 = array.Length;
					num3++;
					if (num3 >= array.Length)
					{
						return;
					}
					continue;
					end_IL_06f6:
					break;
				}
				goto IL_0664;
			}
		}
		goto IL_0656;
		IL_0656:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0664;
		IL_0664:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F4F")]
	[Address(RVA = "0x19F5E78", Offset = "0x19F1E78", Length = "0x58")]
	private void _0024RcOtJH(int _1)
	{
		bool flag = _1 == 0;
		object obj = !flag;
		object obj2 = ~obj;
		XRNode node = ((obj2 != null) ? XRNode.LeftHand : XRNode.RightHand);
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
		InputDevice inputDevice = default;
		if (inputDevice.isValid)
		{
			// not recovered: Unmanaged memory load: [A1DCDC]
			bool flag2 = inputDevice.SendHapticImpulse(0u, 0.5f, 0f);
		}
	}

	[Token(Token = "0x6000F50")]
	[Address(RVA = "0x19F5D00", Offset = "0x19F1D00", Length = "0x178")]
	private void _0024OCgxMQ(int _1)
	{
		_0024CDRCzP = _1;
		_0024wdmfnY = 0f;
		string key = _0024PxpxDo();
		if (_0024kKOncL != null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			((Dictionary<System.__Canon, int>)(object)_0024kKOncL)[(System.__Canon)(object)key] = _1;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v171 @ X0_v12+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			if (!flag || !((MapVote)flag)._0024KuFVaG())
			{
				return;
			}
			if (_0024EDhKVv != null)
			{
				byte[] array = default;
				array[0] = 20;
				if (_0024EDhKVv != null)
				{
					object obj4 = _1 + 1;
					byte[] array2 = default;
					array2[1] = (byte)(int)obj4;
					if (obj3 != null)
					{
						((PlayerNetwork)obj3)._0024JyIUcS(_0024EDhKVv, 2, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F51")]
	[Address(RVA = "0x19EF200", Offset = "0x19EB200", Length = "0x1CC")]
	private void _0024HSScGz(bool _1)
	{
		float time = Time.time;
		if ((object)this != null)
		{
			bool flag = _0024kVySEe < 0;
			bool flag2 = _0024kVySEe == 0;
			int num = _0024kVySEe ^ _0024kVySEe;
			int num2 = _0024kVySEe & num;
			bool flag3 = num2 < 0;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			bool flag4 = flag == flag3;
			object obj2 = !flag2;
			object obj3 = flag4 & obj2;
			object obj4 = ~obj3;
			double num3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [A1DB10]
				num3 = 0.0;
			}
			else
			{
				num3 = 1.0;
			}
			int num4 = _0024kVySEe - 1;
			float num5 = time + (float)num3;
			_0024rpryjo = num5;
			if (num4 >= 1)
			{
				_0024kVySEe = num4;
			}
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v272 @ X0_v11+98]
			object obj6 = 0;
			bool flag5 = (UnityEngine.Object)obj6;
			if (!flag5 || !((MapVote)flag5)._0024KuFVaG())
			{
				return;
			}
			bool flag6 = _0024avArnZ();
			bool flag7 = !flag6;
			object obj7 = !flag7;
			if (obj7 != null || _0024SnRXZg > 0f)
			{
				return;
			}
			if (_0024EDhKVv != null)
			{
				byte[] array = default;
				array[0] = 21;
				int num6 = _0024ZlFhWa(_0024EDhKVv, 1);
				byte[] array2 = _0024EDhKVv;
				ushort num7 = (ushort)(_0024eXJUYO + 1);
				_0024eXJUYO = num7;
				if (_0024EDhKVv != null)
				{
					bool flag8 = num6 < array2.Length;
					object obj8 = !flag8;
					if (obj8 != null)
					{
						goto IL_0320;
					}
					object obj9 = _0024EDhKVv + num6;
					byte[] array3 = _0024EDhKVv;
					if (_0024EDhKVv != null)
					{
						object obj10 = num6 + 1;
						bool flag9 = (nint)obj10 < array3.Length;
						object obj11 = !flag9;
						if (obj11 != null)
						{
							goto IL_0320;
						}
						object obj12 = (object)_0024EDhKVv + obj10;
						int num8 = _0024eXJUYO >> 8;
						if (obj6 != null)
						{
							int _2 = num6 + 2;
							((PlayerNetwork)obj6)._0024JyIUcS(_0024EDhKVv, _2, _1);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0320;
		IL_0320:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F52")]
	[Address(RVA = "0x19F12AC", Offset = "0x19ED2AC", Length = "0xE0")]
	private static bool _0024avArnZ()
	{
		if (TrainingGrounds._0024TuhcKq)
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v70 @ X8_v7+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v144 @ X8_v11+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v132 @ X8_v13+69]
					return (nint)0 == 0;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}
		return false;
	}

	[Token(Token = "0x6000F53")]
	[Address(RVA = "0x19F5ED0", Offset = "0x19F1ED0", Length = "0xD9C")]
	public void _0024VDiVqQ(string _1, byte[] _2, int _3)
	{
		if (_0024avArnZ())
		{
			return;
		}
		if (_2 != null)
		{
			object obj = _2[0] - 20;
			bool flag = (nint)obj < 43;
			object obj2 = !flag;
			object obj3 = obj - 43;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			object obj5 = obj2 & obj4;
			if (obj5 != null)
			{
				return;
			}
			object obj6 = 10874880 + 764;
			// not recovered: Unmanaged memory load: [v108 @ X10_v2+v84 @ X9_v2*2]
			object obj7 = (nint)27221868 + (nint)0;
			// not recovered: Indirect jump: v105 @ X11_v2 (should have been resolved before IL gen)
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F54")]
	[Address(RVA = "0x19F6C6C", Offset = "0x19F2C6C", Length = "0xB4")]
	private bool _0024cIbxMy(string _1)
	{
		if (_0024KuFVaG())
		{
			float time = Time.time;
			if (time < _0024NkrkDA)
			{
				if (_0024mzfyiQ != null)
				{
					return _0024mzfyiQ == _1;
				}
			}
			else
			{
				string text = _0024qJtnpq();
				if (text != _1)
				{
					float time2 = Time.time;
					float num = time2;
					// not recovered: Unmanaged memory load: [A1DAC0]
					float num2 = num + 0f;
					if (_0024WAIhLi < num2)
					{
						num2 = _0024WAIhLi;
					}
					_0024WAIhLi = num2;
					return false;
				}
				_0024tLFzXc = false;
			}
			return true;
		}
		return false;
	}

	[Token(Token = "0x6000F55")]
	[Address(RVA = "0x19F6D20", Offset = "0x19F2D20", Length = "0xFC")]
	private bool _0024cHUrPk(string _1, byte[] _2, int _3)
	{
		if (_2 != null)
		{
			object obj = _3 - 2;
			bool flag = (nint)obj < _2.Length;
			object obj2 = !flag;
			if (obj2 == null)
			{
				object obj3 = _3 - 1;
				bool flag2 = (nint)obj3 < _2.Length;
				object obj4 = !flag2;
				if (obj4 == null)
				{
					object obj5 = _2 + 32;
					// not recovered: Unmanaged memory load: [v82 @ X10_v3+v13 @ X8_v2]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v82 @ X10_v3+v72 @ X9_v3]
					ushort num2 = (ushort)(num | 0);
					if (_1 == _0024mzfyiQ)
					{
						float time = Time.time;
						object obj6 = _0024jWBtsT - num2;
						object obj7 = obj6 & 0xFFFF;
						bool flag3 = (nint)obj7 < 19;
						object obj8 = !flag3;
						object obj9 = obj7 - 19;
						bool flag4 = obj9 == null;
						object obj10 = !flag4;
						object obj11 = obj8 & obj10;
						if (obj11 == null)
						{
							time -= _0024XyEUcF;
							if ((double)time < 8.0)
							{
								return true;
							}
						}
					}
					if (_1 != _0024mzfyiQ)
					{
						float time = ((_0024mzfyiQ == null) ? (-1f) : Time.time);
						_0024qJnxvT = time;
					}
					object obj12 = this + 376;
					_0024mzfyiQ = _1;
					// not recovered: Method not found @1833880
					_0024jWBtsT = num2;
					float time2 = Time.time;
					_0024XyEUcF = time2;
					return false;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000F56")]
	[Address(RVA = "0x19F6E1C", Offset = "0x19F2E1C", Length = "0x98")]
	private bool _0024hFPFbW(byte[] _1)
	{
		if (_0024qJnxvT < 0f)
		{
			return false;
		}
		if (_1 != null)
		{
			bool flag = _1.Length < 1;
			object obj = !flag;
			object obj2 = _1.Length - 1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				if (_0024bqQNyy == _1[1])
				{
					if (_1.Length == 2)
					{
						goto IL_018f;
					}
					object obj5 = _1[2] - 1;
					if ((nint)obj5 == _0024tHepou)
					{
						goto IL_0168;
					}
				}
				float time = Time.time;
				float num = time - _0024qJnxvT;
				if (!((double)num < 2.5))
				{
					goto IL_0168;
				}
				return true;
			}
			goto IL_018f;
		}
		goto IL_019d;
		IL_018f:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_019d;
		IL_019d:
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_0168:
		_0024qJnxvT = -1f;
		return false;
	}

	[Token(Token = "0x6000F57")]
	[Address(RVA = "0x19F6EB4", Offset = "0x19F2EB4", Length = "0x130")]
	public bool _0024NUSUFs(out Vector3 _1, out float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X8_v5+98]
		object obj3 = 0;
		_1.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
		_1.z = 0f;
		_2.m_value = 0f;
		Transform[] array = lobbySpawns;
		if (lobbySpawns != null && array.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, array.Length);
			bool flag = num < array.Length;
			object obj4 = !flag;
			if (obj4 == null)
			{
				object obj5 = lobbySpawns + num;
				// not recovered: Unmanaged memory load: [v90 @ X8_v11+20]
				if (!(UnityEngine.Object)0)
				{
					goto IL_01a0;
				}
				Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				// not recovered: Unmanaged memory load: [v90 @ X8_v11+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
					float num2 = 0f * lobbySpread;
					float num3 = (float)obj3 * lobbySpread;
					// not recovered: Unmanaged memory load: [v90 @ X8_v11+20]
					Vector3 position = ((Transform)0).position;
					float x = num3 + (float)obj3;
					float z = num2 + lobbySpread;
					_1.z = z;
					_1.x = x;
					// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
					_1.y = 0f;
					// not recovered: Unmanaged memory load: [v90 @ X8_v11+20]
					Vector3 eulerAngles = ((Transform)0).eulerAngles;
					// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
					_2.m_value = 0f;
					return true;
				}
			}
			else
			{
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			return (byte)(int)ex2 != 0;
		}
		goto IL_01a0;
		IL_01a0:
		return false;
	}

	[Token(Token = "0x6000F58")]
	[Address(RVA = "0x19EF4B8", Offset = "0x19EB4B8", Length = "0x33C")]
	private void _0024mtDWfz(int _1, int _2, float _3)
	{
		object obj3;
		object obj4;
		if (_0024bqQNyy == _1)
		{
			object obj = _0024tHepou - _2;
			bool flag = obj == null;
			object obj2 = !flag;
			bool flag2 = _1 == 0;
			obj3 = obj2;
			obj4 = obj2;
			if (!flag2)
			{
				goto IL_005b;
			}
		}
		else
		{
			bool flag3 = _1 == 0;
			object obj5 = !flag3;
			obj3 = 1;
			obj4 = 1;
			if (obj5 != null)
			{
				goto IL_005b;
			}
		}
		bool flag4 = _0024bqQNyy == 0;
		bool flag5 = !flag4;
		object obj6 = 1;
		bool flag6 = flag5;
		goto IL_03c3;
		IL_03c3:
		_0024bqQNyy = _1;
		_0024tHepou = _2;
		_0024MCorJX = _3;
		if (obj4 == null)
		{
			return;
		}
		_0024wdmfnY = 0f;
		if (~(_0024tLFzXc ? 1u : 0u) == 0)
		{
			_0024kVySEe = 5;
		}
		bool flag7 = _1 == 0;
		object obj7 = !flag7;
		if (obj7 == null)
		{
			// not recovered: Method not found @26BF84C
			_0024CDRCzP = -1;
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v398 @ X8_v12+98]
			object obj10 = 0;
			if (obj6 != null)
			{
			}
			if ((bool)(UnityEngine.Object)obj10)
			{
				object obj11 = obj8;
				// not recovered: Unmanaged memory load: [v450 @ X8_v17+98]
				object obj12 = 0;
				((GameModes)obj12)._0024TdJmZy();
			}
		}
		if (flag6)
		{
			_0024rdYIDz();
			_0024jgVvhp = true;
			_0024CyNfqD();
		}
		return;
		IL_005b:
		if (_1 == 1)
		{
			if (_0024bqQNyy != 1)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj13 = 0;
				object obj14 = obj13;
				// not recovered: Unmanaged memory load: [v213 @ X0_v49+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v357 @ X8_v47+10]
				object obj16 = 0 & 0x80000000L;
				bool flag8 = obj16 == null;
				object obj17 = !flag8;
				if (obj17 == null)
				{
					PlayerStats._0024nwsfXn();
				}
			}
			bool flag9 = _0024bqQNyy == 1;
			obj6 = 1;
			obj4 = obj3;
			flag6 = true;
			if (!flag9)
			{
				_0024Shxmwv = true;
				float time = Time.time;
				// not recovered: Unmanaged memory load: [3CD6200]
				object obj18 = 0;
				object obj19 = obj18;
				// not recovered: Unmanaged memory load: [v369 @ X9_v8+98]
				object obj20 = 0;
				float num;
				if (!(UnityEngine.Object)obj20)
				{
					num = matchTime;
				}
				else
				{
					object obj21 = obj18;
					// not recovered: Unmanaged memory load: [v421 @ X8_v39+98]
					object obj22 = 0;
					float num2 = ((GameModes)obj22)._0024ihPMkp(matchTime);
					num = num2;
				}
				float num3 = _3 - time;
				double num4 = (double)num + -10.0;
				float num5 = num3 - (float)num4;
				bool flag10 = num5 < 0f;
				bool flag11 = num5 == 0f;
				object obj23 = (double)num3 ^ num4;
				object obj24 = num3 ^ num5;
				object obj25 = obj23 & obj24;
				bool flag12 = (nint)obj25 < 0;
				bool flag13 = flag10 == flag12;
				object obj26 = !flag11;
				bool _4 = (byte)((flag13 & obj26) ? 1 : 0) != 0;
				TeamBalance._0024bCnyMw(_2, _4);
				obj6 = 0;
				obj4 = obj3;
				flag6 = true;
			}
		}
		else
		{
			obj6 = 1;
			obj4 = obj3;
			flag6 = true;
		}
		goto IL_03c3;
	}

	[Token(Token = "0x6000F59")]
	[Address(RVA = "0x19F01E8", Offset = "0x19EC1E8", Length = "0x234")]
	private void _0024rdYIDz()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		MapVote mapVote;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v136 @ X8_v11+18]
			if ((nint)0 < (nint)2)
			{
				return;
			}
			if (_0024bqQNyy == 1)
			{
				int num = (int)(_0024tHepou & 0x80000000L);
				bool flag = num == 0;
				object obj6 = !flag;
				if (obj6 == null)
				{
					Map[] array = maps;
					if (maps != null)
					{
						if (_0024tHepou >= array.Length)
						{
							goto IL_039a;
						}
						object obj7 = maps + _0024tHepou;
						// not recovered: Unmanaged memory load: [v203 @ X9_v13+20]
						mapVote = (MapVote)0;
						// not recovered: Unmanaged memory load: [v203 @ X9_v13+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v136 @ X8_v11+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v136 @ X8_v11+20]
								object obj8 = (nint)0 + (nint)32;
								obj8 = ((MonoBehaviour)mapVote).m_CancellationTokenSource;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v251 @ X8_v17+28]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v251 @ X8_v17+28]
										object obj10 = (nint)0 + (nint)32;
										obj10 = mapVote.maps;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
										object obj11 = 0;
										// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v252 @ X8_v18+20]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v252 @ X8_v18+20]
												object obj12 = (nint)0 + (nint)40;
												obj12 = mapVote.lobbySpawns;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
												object obj13 = 0;
												// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v253 @ X8_v19+28]
													if ((nint)0 != 0)
													{
														Transform transform = mapVote.lobbyArea;
														// not recovered: Unmanaged memory load: [v253 @ X8_v19+28]
														object obj14 = (nint)0 + (nint)40;
														obj14 = mapVote.lobbyArea;
														goto IL_05a0;
													}
												}
											}
										}
									}
								}
							}
						}
					}
					goto IL_0578;
				}
			}
			goto IL_039a;
		}
		goto IL_0578;
		IL_0578:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_039a:
		// not recovered: Unmanaged memory load: [v136 @ X8_v11+20]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v136 @ X8_v11+20]
			object obj15 = (nint)0 + (nint)32;
			obj15 = lobbySpawns;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v254 @ X8_v14+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v254 @ X8_v14+28]
					object obj17 = (nint)0 + (nint)32;
					obj17 = lobbySpawns;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v255 @ X8_v15+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v255 @ X8_v15+20]
							object obj19 = (nint)0 + (nint)40;
							obj19 = 0;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
							object obj20 = 0;
							// not recovered: Unmanaged memory load: [v69 @ X19_v3 (UnityEngine.Object)+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v256 @ X8_v16+28]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v256 @ X8_v16+28]
									object obj14 = (nint)0 + (nint)40;
									obj14 = 0;
									Transform transform = null;
									mapVote = this;
									goto IL_05a0;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0578;
		IL_05a0:
		// not recovered: Method not found @1833880
		object obj21 = mapVote + 56;
	}

	[Token(Token = "0x6000F5A")]
	[Address(RVA = "0x19F5A1C", Offset = "0x19F1A1C", Length = "0x2E4")]
	public unsafe void _0024CyNfqD()
	{
		// not recovered: Unmanaged memory load: [3CD72A8]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj3 = 0;
		object obj4 = obj2 + 16;
		obj4 = this;
		// not recovered: Method not found @1833880
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v169 @ X0_v13+98]
		object obj6 = 0;
		object obj7 = obj2 + 24;
		obj7 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v191 @ X8_v13+98]
		object obj10 = 0;
		object obj11 = obj2 + 48;
		obj11 = obj10;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v194 @ X22_v5-18]
		if (!(UnityEngine.Object)0 || !(UnityEngine.Object)obj11)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v71 @ X0_v30+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v21+10]
		object obj15 = 0 & 0x80000000L;
		bool flag = obj15 == null;
		object obj16 = !flag;
		if (obj16 != null)
		{
			return;
		}
		object obj17 = obj7;
		// not recovered: Unmanaged memory load: [v77 @ X8_v23+E0]
		bool flag2 = (nint)0 == 0;
		object obj18 = !flag2;
		if (obj18 != null)
		{
			return;
		}
		bool flag3 = TrainingGrounds._0024TuhcKq;
		bool flag4 = !flag3;
		object obj19 = !flag4;
		if (obj19 != null)
		{
			return;
		}
		if (TeleportFade._0024ZMneaX)
		{
			_0024WqITfF = true;
			return;
		}
		_0024WqITfF = false;
		if ((bool)fadeMaterial)
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj20 = 0;
			object obj21 = default;
			Action _ = new Action(obj2, (IntPtr)obj21);
			// not recovered: Unmanaged memory load: [3CD72B0]
			obj21 = 0;
			Material _2 = fadeMaterial;
			// not recovered: Unmanaged memory load: [A1DC98]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DF3C]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DF48]
			IEnumerator routine = TeleportFade._0024XAUKMp(_2, num, num2, 0f, _);
			Coroutine coroutine = StartCoroutine(routine);
		}
		else
		{
			_0024fpBKjZ();
			((WarNet)obj7)._0024myXIPy(out *(Vector3*)(obj2 + 32), out *(float*)(obj2 + 44));
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Object)+30]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Object)+20]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Object)+2C]
			TeleportFade._0024TMDkee((Player)num3, (Vector3)num4, 0f);
		}
	}

	[Token(Token = "0x6000F5B")]
	[Address(RVA = "0x19F705C", Offset = "0x19F305C", Length = "0xC")]
	public void _0024vAlZEt()
	{
		_0024Shxmwv = true;
		_0024CyNfqD();
	}

	[Token(Token = "0x6000F5C")]
	[Address(RVA = "0x19F6FEC", Offset = "0x19F2FEC", Length = "0x70")]
	private void _0024fpBKjZ()
	{
		if (~(_0024Shxmwv ? 1u : 0u) == 0 && _0024bqQNyy == 1)
		{
			TeamBalance._0024iBGtKe();
		}
		_0024Shxmwv = false;
	}

	[Token(Token = "0x6000F5D")]
	[Address(RVA = "0x19F7068", Offset = "0x19F3068", Length = "0x2D8")]
	public string _0024IlSeGu(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		string text3;
		if (obj == null && _0024hAJoxj(_1, out var _2, out var _3))
		{
			if (_3 != null)
			{
				object obj2 = _3.Length & 0xFFFFFFFEL;
				if (obj2 == null)
				{
					goto IL_0497;
				}
				if (_3[1] == 0 || _3[0] != 1)
				{
					goto IL_0474;
				}
				Map[] array = maps;
				if (maps != null)
				{
					if (_3[1] > array.Length)
					{
						goto IL_0474;
					}
					int[] array2 = _0024KlejpE;
					if (_0024KlejpE != null)
					{
						object obj3 = _3[1] - 1;
						bool flag3 = (nint)obj3 < array.Length;
						object obj4 = !flag3;
						if (obj4 != null)
						{
							goto IL_0497;
						}
						object obj5 = (object)maps + obj3;
						// not recovered: Unmanaged memory load: [v396 @ X8_v15+20]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v396 @ X8_v15+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CD6200]
							object obj7 = 0;
							object obj8 = obj7;
							// not recovered: Unmanaged memory load: [v408 @ X9_v9+98]
							object obj9 = 0;
							if (!(UnityEngine.Object)obj9)
							{
								goto IL_0381;
							}
							if (_3 != null)
							{
								object obj10 = array2.Length + 4;
								if ((nint)obj10 >= _3.Length)
								{
									goto IL_0381;
								}
								// not recovered: Unmanaged memory load: [3F8F6EE]
								bool flag4 = (nint)0 == 0;
								object obj11 = !flag4;
								byte[] array3 = _3;
								if (obj11 == null)
								{
									_ = 1;
									bool flag5 = _3 == null;
									array3 = _3;
									if (flag5)
									{
										goto IL_0489;
									}
								}
								bool flag6 = (nint)obj10 < array3.Length;
								object obj12 = !flag6;
								if (obj12 != null)
								{
									goto IL_0497;
								}
								object obj13 = obj7;
								// not recovered: Unmanaged memory load: [v452 @ X9_v22+98]
								object obj14 = 0;
								if (obj14 != null)
								{
									object obj15 = (object)array3 + obj10;
									// not recovered: Unmanaged memory load: [v456 @ X8_v35+20]
									string text = ((GameModes)obj14)._0024ByBBgR(0);
									// not recovered: Unmanaged memory load: [3CD4BD8]
									object obj16 = 0;
									string text2 = (string)obj16 + text;
									text3 = text2;
									goto IL_0507;
								}
							}
						}
					}
				}
			}
			goto IL_0489;
		}
		// not recovered: Unmanaged memory load: [3CD72D8]
		object result = 0;
		goto IL_053d;
		IL_0489:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0497;
		IL_0474:
		// not recovered: Unmanaged memory load: [3CD72C8]
		result = 0;
		goto IL_053d;
		IL_0381:
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj17 = 0;
		text3 = (string)obj17;
		goto IL_0507;
		IL_0497:
		return (string)(object)new IndexOutOfRangeException();
		IL_0507:
		// not recovered: Unmanaged memory load: [v305 @ X8_v16+10]
		string text4 = (string)0 + text3;
		if (_2 != 0)
		{
			long num = _0024upFznL();
			object obj18 = _2 - num;
			if ((nint)obj18 > 60)
			{
				// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
				long num2 = default;
				string text5 = num2.ToString();
				// not recovered: Unmanaged memory load: [3CD4BD8]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [3CD72D0]
				object obj20 = 0;
				return text4 + (string)obj19 + text5 + (string)obj20;
			}
			if ((nint)obj18 > 0)
			{
				// not recovered: Unmanaged memory load: [3CD72C0]
				object obj21 = 0;
				return text4 + (string)obj21;
			}
		}
		goto IL_0474;
		IL_053d:
		return (string)result;
	}

	[Token(Token = "0x6000F5E")]
	[Address(RVA = "0x19F7340", Offset = "0x19F3340", Length = "0x2EC")]
	public string _0024DMCVaP()
	{
		if (TrainingGrounds._0024TuhcKq)
		{
			// not recovered: Unmanaged memory load: [3CD4A00]
			return (string)0;
		}
		string text5;
		string text6;
		string text7;
		string text8;
		if (_0024bqQNyy != 0)
		{
			if (_0024bqQNyy == 1)
			{
				int num = (int)(_0024tHepou & 0x80000000L);
				bool flag = num == 0;
				object obj = !flag;
				if (obj == null)
				{
					Map[] array = maps;
					if (maps != null)
					{
						if (_0024tHepou >= array.Length)
						{
							goto IL_0398;
						}
						object obj2 = maps + _0024tHepou;
						// not recovered: Unmanaged memory load: [v325 @ X8_v21+20]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [v325 @ X8_v21+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CD6200]
							object obj4 = 0;
							object obj5 = obj4;
							// not recovered: Unmanaged memory load: [v343 @ X9_v14+98]
							object obj6 = 0;
							string text;
							if (!(UnityEngine.Object)obj6)
							{
								// not recovered: Unmanaged memory load: [3CD4A78]
								object obj7 = 0;
								text = (string)obj7;
							}
							else
							{
								object obj8 = obj4;
								// not recovered: Unmanaged memory load: [v445 @ X8_v34+98]
								object obj9 = 0;
								GameModes gameModes = (GameModes)obj9;
								if (obj9 == null)
								{
									goto IL_0496;
								}
								string text2 = ((GameModes)obj9)._0024ByBBgR(gameModes._0024TxPTxp);
								// not recovered: Unmanaged memory load: [3CD4BD8]
								object obj10 = 0;
								string text3 = (string)obj10 + text2;
								text = text3;
								bool flag2 = (byte)(int)text3 != 0;
							}
							bool flag3 = _0024MCorJX < 0f;
							float num2 = -1f;
							if (!flag3)
							{
								float time = Time.time;
								num2 = _0024MCorJX - time;
								if (num2 < 0f)
								{
									num2 = 0f;
									bool flag2 = false;
								}
								else
								{
									bool flag2 = false;
								}
							}
							string text4 = _0024tGzwAa(num2);
							// not recovered: Unmanaged memory load: [3CD4BD8]
							object obj11 = 0;
							text5 = (string)obj11;
							text6 = text4;
							text7 = text;
							// not recovered: Unmanaged memory load: [v313 @ X8_v22+10]
							text8 = (string)0;
							goto IL_05f7;
						}
					}
					goto IL_0496;
				}
			}
		}
		else
		{
			int num3 = _0024tHepou;
			int num4 = (int)(_0024tHepou & 0x80000000L);
			bool flag4 = num4 == 0;
			object obj12 = !flag4;
			if (obj12 == null)
			{
				Map[] array2 = maps;
				if (maps != null)
				{
					int num5 = array2.Length - 1;
					object obj13 = _0024tHepou - num5;
					bool flag5 = (nint)obj13 < 0;
					int num6 = _0024tHepou ^ num5;
					int num7 = _0024tHepou ^ obj13;
					int num8 = num6 & num7;
					bool flag6 = num8 < 0;
					bool flag7 = flag5 == flag6;
					object obj14 = !flag7;
					object obj15 = ~obj14;
					if (obj15 != null)
					{
						num3 = num5;
					}
					bool flag8 = num3 < array2.Length;
					object obj16 = !flag8;
					if (obj16 != null)
					{
						goto IL_04a4;
					}
					object obj17 = maps + num3;
					// not recovered: Unmanaged memory load: [v333 @ X8_v15+20]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v333 @ X8_v15+20]
					if ((nint)0 != 0)
					{
						bool flag9 = _0024MCorJX < 0f;
						float num9 = -1f;
						if (!flag9)
						{
							float time2 = Time.time;
							num9 = _0024MCorJX - time2;
							if (num9 < 0f)
							{
								num9 = 0f;
								bool flag10 = false;
							}
							else
							{
								bool flag10 = false;
							}
						}
						string text9 = _0024tGzwAa(num9);
						// not recovered: Unmanaged memory load: [3CD72E0]
						object obj19 = 0;
						// not recovered: Unmanaged memory load: [3CD4BD8]
						object obj20 = 0;
						text5 = (string)obj20;
						text6 = text9;
						// not recovered: Unmanaged memory load: [v314 @ X8_v16+10]
						text7 = (string)0;
						text8 = (string)obj19;
						goto IL_05f7;
					}
				}
				goto IL_0496;
			}
		}
		goto IL_0398;
		IL_05f7:
		return text8 + text7 + text5 + text6;
		IL_04a4:
		return (string)(object)new IndexOutOfRangeException();
		IL_0398:
		if (_0024MCorJX < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD72E8]
			return (string)0;
		}
		float time3 = Time.time;
		float num10 = _0024MCorJX - time3;
		if (num10 < 0f)
		{
			num10 = 0f;
		}
		string text10 = _0024tGzwAa(num10);
		// not recovered: Unmanaged memory load: [3CD72E0]
		object obj21 = 0;
		return (string)obj21 + text10;
		IL_0496:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04a4;
	}

	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0x19F762C", Offset = "0x19F362C", Length = "0x12C")]
	private static string _0024tGzwAa(float _1)
	{
		if (_1 < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD62F8]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD5FC8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5F98]
		object obj2 = 0;
		// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		int num = default;
		string text = num.ToString();
		string text2 = num.ToString((string)obj);
		return text + (string)obj2 + text2;
	}

	[Token(Token = "0x6000F60")]
	[Address(RVA = "0x19F7758", Offset = "0x19F3758", Length = "0xBC")]
	private void _0024ZMXQXR(TextMeshPro _1, string _2)
	{
		if ((bool)_1)
		{
			nint num = (nint)_1;
			// not recovered: Indirect call: [v65 @ X8_v5 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text = default;
			if (text != _2)
			{
				nint num2 = (nint)_1;
				// not recovered: Unmanaged memory load: [v90 @ X8_v6 (Il2CppClass<TMPro.TextMeshPro>)+538]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v90 @ X8_v6 (Il2CppClass<TMPro.TextMeshPro>)+530]
				object obj2 = 0;
				// not recovered: Indirect jump: v78 @ X3_v1 (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x6000F61")]
	[Address(RVA = "0x19F4B68", Offset = "0x19F0B68", Length = "0xD00")]
	private unsafe void _0024qsHfye()
	{
		if (maps == null)
		{
			return;
		}
		bool flag = timerText;
		TextMeshPro[] array = padLabels;
		bool flag2 = padLabels == null;
		TextMeshPro textMeshPro = null;
		bool flag4;
		bool flag5 = default;
		string text2 = default;
		string text3;
		string text4 = default;
		TextMeshPro textMeshPro2;
		string text5;
		string text6 = default;
		object obj5;
		object obj6 = default;
		int num;
		int num2 = default;
		TextMeshPro textMeshPro4;
		TextMeshPro textMeshPro5 = default;
		object obj7;
		TextMeshPro textMeshPro6;
		bool flag7 = default;
		object obj8 = default;
		int num3;
		MapVote mapVote;
		string text;
		int num4;
		object obj4;
		TextMeshPro textMeshPro3 = default;
		bool flag10;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD6258]
			bool flag3 = false;
			// not recovered: Unmanaged memory load: [3CD6260]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD7208]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD6268]
			obj4 = 0;
			flag4 = flag5;
			text = text2;
			text3 = text4;
			textMeshPro2 = textMeshPro3;
			text5 = text6;
			obj5 = obj6;
			num = num2;
			textMeshPro4 = textMeshPro5;
			obj7 = 0;
			textMeshPro6 = null;
			bool flag6 = flag;
			string[] array5 = default;
			object obj44;
			do
			{
				flag7 = (byte)array.Length != 0;
				bool flag8 = (nint)obj7 >= array.Length;
				flag5 = flag4;
				text2 = text;
				text4 = text3;
				textMeshPro3 = textMeshPro2;
				text6 = text5;
				obj6 = obj5;
				num2 = num;
				textMeshPro5 = textMeshPro4;
				obj8 = obj7;
				textMeshPro = textMeshPro6;
				if (flag8)
				{
					break;
				}
				Map[] array2 = maps;
				bool flag9 = maps == null;
				num3 = 0;
				num4 = 0;
				mapVote = this;
				flag10 = flag;
				if (flag9)
				{
					goto IL_10f3;
				}
				textMeshPro5 = (TextMeshPro)array2.Length;
				bool flag11 = (nint)obj7 >= array2.Length;
				flag5 = flag4;
				text2 = text;
				text4 = text3;
				textMeshPro3 = textMeshPro2;
				text6 = text5;
				obj6 = obj5;
				num2 = num;
				obj8 = obj7;
				textMeshPro = textMeshPro6;
				if (flag11)
				{
					break;
				}
				int[] array3 = _0024KlejpE;
				bool flag12 = _0024KlejpE == null;
				num = (int)_0024KlejpE;
				if (!flag12)
				{
					obj5 = array3.Length;
					if ((nint)obj7 < array3.Length)
					{
						bool flag13 = (nint)obj7 < array3.Length;
						object obj9 = !flag13;
						if (obj9 != null)
						{
							goto IL_24f0;
						}
						object obj10 = (object)_0024KlejpE + obj7;
						// not recovered: Unmanaged memory load: [v1264 @ X12_v15+20]
						num = 0;
					}
					else
					{
						num = 0;
					}
				}
				bool flag14 = (nint)obj7 < (flag7 ? 1 : 0);
				object obj11 = !flag14;
				string[] array4;
				MapVote mapVote2;
				int num5;
				if (flag)
				{
					if (obj11 == null)
					{
						bool flag15 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<TextMeshPro, UIntPtr>(ref textMeshPro5);
						object obj12 = !flag15;
						if (obj12 == null)
						{
							object obj13 = (object)maps + obj7;
							// not recovered: Unmanaged memory load: [v1338 @ X9_v72+20]
							flag7 = false;
							// not recovered: Unmanaged memory load: [v1338 @ X9_v72+20]
							bool flag16 = (byte)(~(nuint)0u) != 0;
							num5 = num;
							num3 = 0;
							num4 = 0;
							textMeshPro4 = textMeshPro5;
							mapVote = this;
							flag10 = flag;
							if (flag16)
							{
								goto IL_10f3;
							}
							object obj14 = (object)array + obj7;
							// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
							text6 = (string)0;
							// not recovered: Unmanaged memory load: [v1356 @ X8_v160+20]
							textMeshPro = (TextMeshPro)0;
							array4 = (string[])(object)text3;
							mapVote2 = (MapVote)flag6;
							goto IL_254c;
						}
					}
				}
				else if (obj11 == null)
				{
					object obj15 = (object)array + obj7;
					// not recovered: Unmanaged memory load: [v1266 @ X8_v142+20]
					textMeshPro2 = (TextMeshPro)0;
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj16 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					bool flag17 = array5 == null;
					num5 = num;
					num3 = 0;
					num4 = 0;
					textMeshPro4 = textMeshPro5;
					textMeshPro6 = (TextMeshPro)7;
					mapVote = this;
					flag10 = flag;
					if (!flag17)
					{
						// not recovered: Unmanaged memory load: [3CD6240]
						object obj17 = 0;
						textMeshPro6 = (TextMeshPro)obj17;
						object obj18 = array5 + 32;
						obj18 = obj17;
						// not recovered: Method not found @1833880
						Map[] array6 = maps;
						bool flag18 = maps == null;
						num5 = num;
						num3 = 0;
						num4 = 0;
						text3 = (string)(object)array5;
						textMeshPro4 = textMeshPro5;
						mapVote = this;
						flag10 = flag;
						if (!flag18)
						{
							flag7 = (byte)array6.Length != 0;
							bool flag19 = (nint)obj7 < array6.Length;
							object obj19 = !flag19;
							if (obj19 == null)
							{
								object obj20 = (object)maps + obj7;
								// not recovered: Unmanaged memory load: [v1615 @ X8_v149+20]
								object obj21 = 0;
								// not recovered: Unmanaged memory load: [v1615 @ X8_v149+20]
								bool flag20 = (nint)0 == 0;
								num5 = num;
								num3 = 0;
								num4 = 0;
								text3 = (string)(object)array5;
								textMeshPro4 = textMeshPro5;
								mapVote = this;
								flag10 = flag;
								if (flag20)
								{
									goto IL_10f3;
								}
								flag7 = (byte)array5.Length != 0;
								object obj22 = array5 + 40;
								// not recovered: Unmanaged memory load: [v957 @ X8_v150+10]
								obj22 = 0;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v1068 @ X23_v25-10]
								bool flag21 = (nint)0 < (nint)2;
								object obj23 = !flag21;
								// not recovered: Unmanaged memory load: [v1068 @ X23_v25-10]
								object obj24 = -2;
								bool flag22 = obj24 == null;
								object obj25 = ~obj23;
								object obj26 = obj25 | flag22;
								if (obj26 == null)
								{
									object obj27 = array5 + 48;
									obj27 = ((bool*)(flag3 ? 1 : 0))->m_value;
									// not recovered: Method not found @1833880
									string text7 = num5.ToString();
									object obj28 = array5 + 56;
									obj28 = text7;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v1070 @ X23_v29-20]
									bool flag23 = (nint)0 < (nint)4;
									object obj29 = !flag23;
									// not recovered: Unmanaged memory load: [v1070 @ X23_v29-20]
									object obj30 = -4;
									bool flag24 = obj30 == null;
									object obj31 = ~obj29;
									object obj32 = obj31 | flag24;
									if (obj32 == null)
									{
										object obj33 = array5 + 64;
										obj33 = obj;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v1071 @ X23_v31-28]
										bool flag25 = (nint)0 < (nint)5;
										object obj34 = !flag25;
										// not recovered: Unmanaged memory load: [v1071 @ X23_v31-28]
										object obj35 = -5;
										bool flag26 = obj35 == null;
										object obj36 = ~obj34;
										object obj37 = obj36 | flag26;
										if (obj37 == null)
										{
											flag4 = (nint)obj7 != _0024CDRCzP;
											object obj38 = (flag4 ? obj3 : obj2);
											text = (string)(array5 + 72);
											text = (string)obj38;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v1836 @ X23_v10 (System.String)-30]
											bool flag27 = (nint)0 < (nint)6;
											object obj39 = !flag27;
											// not recovered: Unmanaged memory load: [v1836 @ X23_v10 (System.String)-30]
											object obj40 = -6;
											bool flag28 = obj40 == null;
											object obj41 = ~obj39;
											object obj42 = obj41 | flag28;
											if (obj42 == null)
											{
												object obj43 = array5 + 80;
												obj43 = obj4;
												// not recovered: Method not found @1833880
												string text8 = string.Concat(array5);
												array4 = array5;
												text6 = text8;
												textMeshPro = textMeshPro2;
												mapVote2 = (MapVote)(object)text8;
												goto IL_254c;
											}
										}
									}
								}
							}
							goto IL_24f0;
						}
					}
					goto IL_10f3;
				}
				goto IL_24f0;
				IL_254c:
				mapVote2._0024ZMXQXR(textMeshPro, text6);
				array = padLabels;
				obj8 = obj7 + 1;
				bool flag29 = padLabels == null;
				obj44 = !flag29;
				num5 = num;
				flag5 = flag4;
				text2 = text;
				text4 = (string)(object)array4;
				textMeshPro3 = textMeshPro2;
				obj6 = obj5;
				num2 = num;
				num5 = num;
				text3 = (string)(object)array4;
				text5 = text6;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				textMeshPro6 = textMeshPro;
				flag6 = (byte)(int)mapVote2 != 0;
			}
			while (obj44 != null);
		}
		TextMeshPro[] array7 = voteTexts;
		bool flag30 = voteTexts == null;
		num4 = 0;
		flag10 = flag;
		bool flag34 = default;
		string text10 = default;
		if (!flag30)
		{
			// not recovered: Unmanaged memory load: [3CD7228]
			flag10 = false;
			// not recovered: Unmanaged memory load: [3CD4A78]
			text2 = (string)0;
			// not recovered: Unmanaged memory load: [3CD6248]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD6260]
			obj8 = 0;
			string text9 = text10;
			num4 = 0;
			flag4 = flag5;
			text3 = text4;
			textMeshPro2 = textMeshPro3;
			text5 = text6;
			textMeshPro4 = textMeshPro5;
			bool flag31 = false;
			textMeshPro6 = textMeshPro;
			while (true)
			{
				flag7 = (byte)array7.Length != 0;
				bool flag32 = (flag31 ? 1 : 0) >= array7.Length;
				text10 = text9;
				flag5 = flag4;
				text4 = text3;
				textMeshPro3 = textMeshPro2;
				text6 = text5;
				textMeshPro5 = textMeshPro4;
				bool flag3 = flag31;
				textMeshPro = textMeshPro6;
				if (flag32)
				{
					break;
				}
				Map[] array8 = maps;
				bool flag33 = maps == null;
				num3 = 0;
				text10 = text9;
				flag34 = flag;
				text = text2;
				obj5 = obj6;
				num = num2;
				obj7 = obj8;
				flag3 = flag31;
				mapVote = this;
				if (flag33)
				{
					goto IL_10f3;
				}
				bool flag35 = (flag31 ? 1 : 0) >= array8.Length;
				text10 = text9;
				flag5 = flag4;
				text4 = text3;
				textMeshPro3 = textMeshPro2;
				text6 = text5;
				textMeshPro5 = textMeshPro4;
				flag3 = flag31;
				textMeshPro = textMeshPro6;
				if (flag35)
				{
					break;
				}
				int[] array9 = _0024KlejpE;
				if (_0024KlejpE != null)
				{
					textMeshPro4 = (TextMeshPro)array9.Length;
					if ((flag31 ? 1 : 0) < array9.Length)
					{
						bool flag36 = (flag31 ? 1 : 0) < array9.Length;
						object obj45 = !flag36;
						if (obj45 != null)
						{
							goto IL_24f0;
						}
					}
				}
				bool flag37 = (flag31 ? 1 : 0) < (flag7 ? 1 : 0);
				object obj46 = !flag37;
				if (obj46 == null)
				{
					object obj47 = array7 + flag31;
					// not recovered: Unmanaged memory load: [v1271 @ X8_v133+20]
					textMeshPro3 = (TextMeshPro)0;
					flag7 = (((flag31 ? 1 : 0) != _0024CDRCzP) ? ((byte)(int)text2 != 0) : flag10);
					text4 = (string)((bool*)(flag7 ? 1 : 0))->m_value;
					string text11 = num4.ToString();
					flag5 = num4 != 1;
					object obj48 = (flag5 ? obj8 : obj4);
					string text12 = text4 + text11 + (string)obj48;
					((MapVote)(object)text12)._0024ZMXQXR(textMeshPro3, text12);
					array7 = voteTexts;
					flag3 = (byte)((flag31 ? 1u : 0u) + 1u) != 0;
					bool flag38 = voteTexts == null;
					object obj49 = !flag38;
					text10 = null;
					text6 = text12;
					textMeshPro5 = textMeshPro4;
					textMeshPro = textMeshPro3;
					text9 = null;
					flag4 = flag5;
					text3 = text4;
					textMeshPro2 = textMeshPro3;
					text5 = text12;
					flag31 = flag3;
					textMeshPro6 = textMeshPro3;
					if (obj49 == null)
					{
						break;
					}
					continue;
				}
				goto IL_24f0;
			}
		}
		Renderer[] array10 = padLights;
		bool flag39 = padLights == null;
		num3 = 0;
		flag34 = flag;
		mapVote = this;
		Color color2 = default;
		float num8 = default;
		if (!flag39)
		{
			TextMeshPro textMeshPro7 = (TextMeshPro)(this + 136);
			bool flag40 = (byte)(this + 140) != 0;
			bool flag41 = (byte)(this + 144) != 0;
			object obj50 = this + 148;
			int num6 = this + 152;
			textMeshPro3 = (TextMeshPro)(this + 168);
			text4 = (string)(this + 172);
			text2 = (string)(this + 176);
			// not recovered: Unmanaged memory load: [3CD4C28]
			obj8 = 0;
			obj4 = this + 180;
			flag10 = (byte)(this + 156) != 0;
			bool flag3 = (byte)(this + 160) != 0;
			object obj = this + 164;
			Color color = color2;
			float num7 = num8;
			bool flag43 = default;
			bool flag42 = flag43;
			object obj52 = default;
			object obj51 = obj52;
			string text13 = (string)flag41;
			object obj53 = 4;
			while (true)
			{
				flag7 = (byte)array10.Length != 0;
				object obj3 = obj53 - 4;
				bool flag44 = (nint)obj3 >= array10.Length;
				num3 = 0;
				color2 = color;
				num8 = num7;
				flag43 = flag42;
				obj52 = obj51;
				flag34 = flag;
				object obj2 = obj53;
				mapVote = this;
				if (flag44)
				{
					break;
				}
				bool flag45 = (nint)obj3 < array10.Length;
				object obj54 = !flag45;
				if (obj54 == null)
				{
					// not recovered: Unmanaged memory load: [v698 @ X8_v120 (UnityEngine.Renderer[])+v684 @ X28_v8*8]
					bool flag46 = (UnityEngine.Object)0;
					bool flag47 = !flag46;
					textMeshPro6 = null;
					if (flag47)
					{
						goto IL_1023;
					}
					Renderer[] array11 = padLights;
					bool flag48 = padLights == null;
					num3 = 0;
					color2 = color;
					num8 = num7;
					flag43 = flag42;
					obj52 = obj51;
					flag34 = flag;
					flag4 = flag5;
					text = text2;
					text3 = text4;
					textMeshPro2 = textMeshPro3;
					text5 = text6;
					obj5 = obj6;
					num = num2;
					textMeshPro4 = textMeshPro5;
					obj7 = obj8;
					obj2 = obj53;
					textMeshPro6 = null;
					mapVote = this;
					if (!flag48)
					{
						flag7 = (byte)array11.Length != 0;
						bool flag49 = (nint)obj3 < array11.Length;
						object obj55 = !flag49;
						if (obj55 != null)
						{
							goto IL_24f0;
						}
						// not recovered: Unmanaged memory load: [v958 @ X8_v123 (UnityEngine.Renderer[])+v684 @ X28_v8*8]
						bool flag50 = (nint)0 == 0;
						num3 = 0;
						color2 = color;
						num8 = num7;
						flag43 = flag42;
						obj52 = obj51;
						flag34 = flag;
						flag4 = flag5;
						text = text2;
						text3 = text4;
						textMeshPro2 = textMeshPro3;
						text5 = text6;
						obj5 = obj6;
						num = num2;
						textMeshPro4 = textMeshPro5;
						obj7 = obj8;
						obj2 = obj53;
						textMeshPro6 = null;
						mapVote = this;
						if (!flag50)
						{
							// not recovered: Unmanaged memory load: [v958 @ X8_v123 (UnityEngine.Renderer[])+v684 @ X28_v8*8]
							((Renderer)0).GetPropertyBlock(_0024jcOuBs);
							num = _0024bqQNyy;
							bool flag51 = _0024bqQNyy == 0;
							object obj56 = !flag51;
							flag7 = (byte)(int)text2 != 0;
							textMeshPro4 = textMeshPro3;
							text13 = text4;
							object obj57 = obj4;
							if (obj56 == null)
							{
								bool flag52 = (((nint)obj3 != _0024CDRCzP) ? flag40 : flag10);
								textMeshPro4 = (((nint)obj3 != _0024CDRCzP) ? textMeshPro7 : ((TextMeshPro)num6));
								obj57 = (((nint)obj3 != _0024CDRCzP) ? obj50 : obj);
								flag5 = (nint)obj3 != _0024CDRCzP;
								if (!flag5)
								{
									flag7 = flag3;
									num = num6;
									text13 = (string)flag52;
								}
								else
								{
									flag7 = flag41;
									num = num6;
									text13 = (string)flag52;
								}
							}
							bool flag53 = _0024jcOuBs == null;
							num3 = 0;
							color2 = color;
							num8 = num7;
							flag43 = flag42;
							obj52 = obj51;
							flag34 = flag;
							flag4 = flag5;
							text = text2;
							text3 = text4;
							textMeshPro2 = textMeshPro3;
							text5 = null;
							obj5 = obj6;
							obj7 = obj8;
							obj2 = obj53;
							textMeshPro6 = (TextMeshPro)(object)_0024jcOuBs;
							mapVote = this;
							if (!flag53)
							{
								obj52 = obj57;
								flag43 = ((bool*)(flag7 ? 1 : 0))->m_value;
								color2 = (Color)textMeshPro4;
								_0024jcOuBs.SetColor((string)obj8, (Color)textMeshPro4);
								Renderer[] array12 = padLights;
								bool flag54 = padLights == null;
								num3 = 0;
								num8 = (float)text13;
								flag34 = flag;
								flag4 = flag5;
								text = text2;
								text3 = text4;
								textMeshPro2 = textMeshPro3;
								text5 = null;
								obj5 = obj6;
								obj7 = obj8;
								obj2 = obj53;
								textMeshPro6 = (TextMeshPro)obj8;
								mapVote = this;
								if (!flag54)
								{
									flag7 = (byte)array12.Length != 0;
									bool flag55 = (nint)obj3 < array12.Length;
									object obj58 = !flag55;
									if (obj58 != null)
									{
										goto IL_24f0;
									}
									// not recovered: Unmanaged memory load: [v959 @ X8_v126 (UnityEngine.Renderer[])+v684 @ X28_v8*8]
									bool flag56 = (nint)0 == 0;
									num3 = 0;
									num8 = (float)text13;
									flag34 = flag;
									flag4 = flag5;
									text = text2;
									text3 = text4;
									textMeshPro2 = textMeshPro3;
									text5 = null;
									obj5 = obj6;
									obj7 = obj8;
									obj2 = obj53;
									textMeshPro6 = (TextMeshPro)obj8;
									mapVote = this;
									if (!flag56)
									{
										// not recovered: Unmanaged memory load: [v959 @ X8_v126 (UnityEngine.Renderer[])+v684 @ X28_v8*8]
										((Renderer)0).SetPropertyBlock(_0024jcOuBs);
										color = (Color)textMeshPro4;
										num7 = (float)text13;
										flag42 = ((bool*)(flag7 ? 1 : 0))->m_value;
										obj51 = obj57;
										text6 = null;
										num2 = num;
										textMeshPro5 = textMeshPro4;
										textMeshPro6 = (TextMeshPro)(object)_0024jcOuBs;
										goto IL_1023;
									}
								}
							}
						}
					}
					goto IL_10f3;
				}
				goto IL_24f0;
				IL_1023:
				array10 = padLights;
				obj2 = obj53 + 1;
				bool flag57 = padLights == null;
				object obj59 = !flag57;
				num3 = 0;
				color2 = color;
				num8 = num7;
				flag43 = flag42;
				obj52 = obj51;
				flag34 = flag;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = text6;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				mapVote = this;
				obj53 = obj2;
				textMeshPro = textMeshPro6;
				if (obj59 != null)
				{
					continue;
				}
				goto IL_10f3;
			}
		}
		goto IL_1151;
		IL_2e52:
		TextMeshPro _;
		string _2;
		MapVote mapVote3;
		mapVote3._0024ZMXQXR(_, _2);
		float num9 = mapVote._0024MCorJX;
		TextMeshPro _3 = mapVote.timerText;
		float num10;
		MapVote mapVote4;
		string text14;
		if (mapVote._0024MCorJX < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD7238]
			object _4 = 0;
			mapVote3._0024ZMXQXR(mapVote.timerText, (string)_4);
			num10 = (float)color2;
			mapVote4 = mapVote;
			text14 = (string)(object)mapVote3;
			flag10 = (byte)(int)mapVote.infoText != 0;
			goto IL_2eb8;
		}
		MapVote mapVote5 = mapVote;
		mapVote4 = null;
		goto IL_2caa;
		IL_2bcb:
		text10 = (string)obj8;
		string text16;
		string text15 = text4 + text16 + (string)flag10 + (string)obj8;
		text2 = text16;
		_ = textMeshPro2;
		mapVote3 = (MapVote)(object)text15;
		goto IL_2ea3;
		IL_229e:
		text2 = text;
		_ = (TextMeshPro)flag10;
		goto IL_2ea3;
		IL_2caa:
		bool flag58 = num9 < 0f;
		num10 = -1f;
		if (!flag58)
		{
			float time = Time.time;
			num10 = num9 - time;
			flag5 = !(num10 < 0f);
			if (!flag5)
			{
				num10 = 0f;
				num8 = 0f;
				mapVote3 = null;
			}
			else
			{
				num8 = 0f;
				mapVote3 = null;
			}
		}
		text14 = _0024tGzwAa(num10);
		((MapVote)(object)text14)._0024ZMXQXR(_3, text14);
		flag10 = (byte)(int)mapVote.infoText != 0;
		object obj60;
		object obj61;
		MapVote mapVote6;
		if (obj60 != null)
		{
			bool flag59 = Traitors._0024RNniif;
			bool flag60 = !flag59;
			// not recovered: Unmanaged memory load: [3CD72A0]
			obj61 = 0;
			object obj62 = !flag60;
			flag5 = (byte)(int)(~obj62) != 0;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CD7248]
				obj61 = 0;
			}
			color2 = (Color)num10;
			mapVote6 = (MapVote)flag59;
			goto IL_2f8a;
		}
		mapVote4 = mapVote5;
		goto IL_2eb8;
		IL_2f8a:
		mapVote = (MapVote)obj61;
		int num11 = mapVote6._0024TmjqgA();
		string text17 = num3.ToString();
		// not recovered: Unmanaged memory load: [3CD7258]
		object obj63 = 0;
		// not recovered: Unmanaged memory load: [3CD7290]
		flag7 = false;
		text10 = (string)((bool*)(flag7 ? 1 : 0))->m_value;
		string text18 = (string)obj61 + (string)obj63 + text17 + (string)((bool*)(flag7 ? 1 : 0))->m_value;
		bool flag61 = (object)mapVote4 == null;
		num3 = num11;
		flag4 = flag5;
		text = text2;
		text3 = (string)(object)mapVote5;
		textMeshPro2 = (TextMeshPro)(object)mapVote4;
		text5 = text17;
		obj5 = obj6;
		num = num2;
		textMeshPro4 = textMeshPro5;
		obj7 = obj8;
		obj4 = obj60;
		textMeshPro6 = (TextMeshPro)obj63;
		if (!flag61)
		{
			((MapVote)(object)text18)._0024ZMXQXR((TextMeshPro)flag10, text18);
			return;
		}
		goto IL_10f3;
		IL_2eb8:
		// not recovered: Unmanaged memory load: [3CD7218]
		obj61 = 0;
		bool flag62 = mapVote._0024bqQNyy == 0;
		object obj64 = !flag62;
		color2 = (Color)num10;
		mapVote6 = (MapVote)(object)text14;
		if (obj64 == null)
		{
			flag5 = mapVote._0024tHepou < 0;
			if (!flag5)
			{
				color2 = (Color)num10;
				mapVote6 = (MapVote)(object)text14;
				// not recovered: Unmanaged memory load: [3CD7250]
				obj61 = 0;
			}
			else
			{
				color2 = (Color)num10;
				mapVote6 = (MapVote)(object)text14;
			}
		}
		goto IL_2f8a;
		IL_24f0:
		throw new IndexOutOfRangeException();
		IL_10f3:
		NullReferenceException ex = new NullReferenceException();
		flag5 = flag4;
		text2 = text;
		text4 = text3;
		textMeshPro3 = textMeshPro2;
		text6 = text5;
		obj6 = obj5;
		num2 = num;
		textMeshPro5 = textMeshPro4;
		obj8 = obj7;
		textMeshPro = textMeshPro6;
		goto IL_1151;
		IL_1151:
		bool flag69;
		if (mapVote._0024bqQNyy == 1)
		{
			int num12 = (int)(mapVote._0024tHepou & 0x80000000L);
			bool flag63 = num12 == 0;
			object obj65 = !flag63;
			if (obj65 == null)
			{
				flag7 = (byte)(int)mapVote.maps != 0;
				bool flag64 = (byte)(int)(~mapVote.maps) != 0;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = text6;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				textMeshPro6 = textMeshPro;
				if (flag64)
				{
					goto IL_10f3;
				}
				// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+18]
				flag7 = false;
				int num13 = mapVote._0024tHepou;
				// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+18]
				object obj66 = (nint)num13 - (nint)0;
				bool flag65 = (nint)obj66 < 0;
				int num14 = mapVote._0024tHepou;
				// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+18]
				int num15 = (int)((nint)num14 ^ (nint)0);
				int num16 = mapVote._0024tHepou ^ obj66;
				int num17 = num15 & num16;
				bool flag66 = num17 < 0;
				bool flag67 = flag65 == flag66;
				object obj67 = !flag67;
				bool flag68 = !flag34;
				object obj68 = !flag68;
				obj4 = obj67;
				// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+18]
				flag69 = false;
				obj60 = obj67;
				if (obj68 == null)
				{
					goto IL_1310;
				}
				goto IL_2a23;
			}
		}
		bool flag70 = !flag34;
		obj4 = 0;
		flag69 = flag7;
		obj60 = 0;
		if (flag70)
		{
			goto IL_1310;
		}
		goto IL_2a23;
		IL_2a23:
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj69 = 0;
		object obj70 = obj69;
		// not recovered: Unmanaged memory load: [v1213 @ X8_v17+98]
		object obj71 = 0;
		flag10 = (byte)(int)obj71 != 0;
		if (obj60 != null)
		{
			Map[] array13 = mapVote.maps;
			bool flag71 = mapVote.maps == null;
			flag4 = flag5;
			text = text2;
			text3 = text4;
			textMeshPro2 = textMeshPro3;
			text5 = text6;
			flag7 = flag69;
			obj5 = obj6;
			num = num2;
			textMeshPro4 = textMeshPro5;
			obj7 = obj8;
			obj4 = obj60;
			textMeshPro6 = textMeshPro;
			if (!flag71)
			{
				flag7 = (byte)mapVote._0024tHepou != 0;
				bool flag72 = mapVote._0024tHepou < array13.Length;
				object obj72 = !flag72;
				if (obj72 != null)
				{
					goto IL_24f0;
				}
				object obj73 = mapVote.maps + mapVote._0024tHepou;
				// not recovered: Unmanaged memory load: [v1343 @ X8_v80+20]
				object obj74 = 0;
				// not recovered: Unmanaged memory load: [v1343 @ X8_v80+20]
				bool flag73 = (nint)0 == 0;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = text6;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				obj4 = obj60;
				textMeshPro6 = textMeshPro;
				if (!flag73)
				{
					textMeshPro2 = mapVote.board;
					// not recovered: Unmanaged memory load: [v965 @ X8_v81+10]
					text3 = (string)0;
					string text22;
					if ((bool)(UnityEngine.Object)obj71)
					{
						bool flag74 = (byte)(int)(~obj71) != 0;
						flag4 = flag5;
						text = text2;
						text5 = text6;
						obj5 = obj6;
						num = num2;
						textMeshPro4 = textMeshPro5;
						obj7 = obj8;
						obj4 = obj60;
						textMeshPro6 = null;
						if (flag74)
						{
							goto IL_10f3;
						}
						// not recovered: Unmanaged memory load: [v1856 @ X20_v18 (System.Boolean)+84]
						string text19 = ((GameModes)obj71)._0024rmuYvm(0);
						bool flag75 = mapVote._0024MCorJX < 0f;
						float num18 = -1f;
						if (!flag75)
						{
							float time2 = Time.time;
							num18 = mapVote._0024MCorJX - time2;
							flag5 = !(num18 < 0f);
							if (!flag5)
							{
								num18 = 0f;
								num8 = 0f;
							}
							else
							{
								num8 = 0f;
							}
						}
						string text20 = ((GameModes)flag10)._0024KwZDrl(num18);
						// not recovered: Unmanaged memory load: [3CD4BD8]
						object obj75 = 0;
						// not recovered: Unmanaged memory load: [3CD4B90]
						object obj76 = 0;
						string text21 = (string)obj75 + text19 + (string)obj76 + text20;
						text10 = text20;
						text2 = text19;
						text22 = text21;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD7230]
						object obj77 = 0;
						text22 = (string)obj77;
					}
					string text23 = text3 + text22;
					((MapVote)(object)text23)._0024ZMXQXR(textMeshPro2, text23);
					_3 = mapVote.timerText;
					num9 = mapVote._0024MCorJX;
					mapVote5 = null;
					mapVote4 = mapVote;
					mapVote3 = (MapVote)(object)text23;
					goto IL_2caa;
				}
			}
			goto IL_10f3;
		}
		if (mapVote._0024bqQNyy == 0)
		{
			flag69 = (byte)mapVote._0024tHepou != 0;
			object obj78 = mapVote._0024tHepou & 0x80000000L;
			bool flag76 = obj78 == null;
			object obj79 = !flag76;
			if (obj79 == null)
			{
				Map[] array14 = mapVote.maps;
				bool flag77 = mapVote.maps == null;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = text6;
				flag7 = (byte)mapVote._0024tHepou != 0;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				obj4 = obj60;
				textMeshPro6 = textMeshPro;
				if (!flag77)
				{
					textMeshPro4 = (TextMeshPro)(array14.Length - 1);
					object obj80 = mapVote._0024tHepou - textMeshPro4;
					bool flag78 = (nint)obj80 < 0;
					object obj81 = mapVote._0024tHepou ^ textMeshPro4;
					object obj82 = mapVote._0024tHepou ^ obj80;
					object obj83 = obj81 & obj82;
					bool flag79 = (nint)obj83 < 0;
					bool flag80 = flag78 == flag79;
					object obj84 = !flag80;
					flag4 = (byte)(int)(~obj84) != 0;
					if (flag4)
					{
						flag69 = (byte)(int)textMeshPro4 != 0;
					}
					bool flag81 = (flag69 ? 1 : 0) < array14.Length;
					object obj85 = !flag81;
					if (obj85 != null)
					{
						goto IL_24f0;
					}
					object obj86 = mapVote.maps + flag69;
					// not recovered: Unmanaged memory load: [v1611 @ X8_v40+20]
					object obj87 = 0;
					// not recovered: Unmanaged memory load: [v1611 @ X8_v40+20]
					bool flag82 = (nint)0 == 0;
					text = text2;
					text3 = text4;
					textMeshPro2 = textMeshPro3;
					text5 = text6;
					flag7 = flag69;
					obj5 = obj6;
					num = num2;
					obj7 = obj8;
					obj4 = obj60;
					textMeshPro6 = textMeshPro;
					if (!flag82)
					{
						// not recovered: Unmanaged memory load: [3CD6240]
						object obj88 = 0;
						// not recovered: Unmanaged memory load: [3CD7270]
						object obj89 = 0;
						flag10 = (byte)(int)mapVote.board != 0;
						// not recovered: Unmanaged memory load: [v969 @ X8_v41+10]
						string text24 = (string)obj88 + (string)0 + (string)obj89;
						text10 = null;
						flag5 = flag4;
						text = text2;
						textMeshPro5 = textMeshPro4;
						mapVote3 = (MapVote)(object)text24;
						goto IL_229e;
					}
				}
				goto IL_10f3;
			}
		}
		bool flag83 = (UnityEngine.Object)flag10;
		if (flag83)
		{
			bool flag84 = !flag10;
			flag4 = flag5;
			text = text2;
			text3 = text4;
			textMeshPro2 = textMeshPro3;
			text5 = text6;
			flag7 = flag69;
			obj5 = obj6;
			num = num2;
			textMeshPro4 = textMeshPro5;
			obj7 = obj8;
			obj4 = obj60;
			textMeshPro6 = null;
			if (flag84)
			{
				goto IL_10f3;
			}
			flag83 = ((GameModes)flag10)._0024rBVOZE;
			if (flag83)
			{
				textMeshPro2 = mapVote.board;
				text16 = ((GameModes)flag10)._0024lQxBLT();
				// not recovered: Unmanaged memory load: [3CD7278]
				object obj90 = 0;
				// not recovered: Unmanaged memory load: [v1856 @ X20_v18 (System.Boolean)+84]
				flag7 = false;
				// not recovered: Unmanaged memory load: [3CD6240]
				object obj91 = 0;
				flag10 = (byte)(int)obj90 != 0;
				text4 = (string)obj91;
				// not recovered: Unmanaged memory load: [v1856 @ X20_v18 (System.Boolean)+84]
				if ((nint)0 != 2)
				{
					// not recovered: Unmanaged memory load: [3CD7280]
					obj8 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD6238]
					object obj = 0;
					object obj92 = obj;
					// not recovered: Unmanaged memory load: [v1789 @ X8_v69+98]
					object obj93 = 0;
					bool flag85 = (UnityEngine.Object)obj93;
					// not recovered: Unmanaged memory load: [3CD7280]
					obj8 = 0;
					bool flag86 = !flag85;
					bool flag3 = false;
					if (!flag86)
					{
						object obj94 = obj;
						// not recovered: Unmanaged memory load: [v2036 @ X8_v73+98]
						object obj95 = 0;
						object obj96 = obj95;
						bool flag87 = obj95 == null;
						flag4 = flag5;
						text = text16;
						text3 = (string)obj91;
						text5 = text6;
						obj5 = obj6;
						num = num2;
						textMeshPro4 = textMeshPro5;
						obj7 = obj8;
						obj4 = obj60;
						flag3 = false;
						textMeshPro6 = null;
						if (!flag87)
						{
							// not recovered: Unmanaged memory load: [v967 @ X8_v75+100]
							flag7 = false;
							// not recovered: Unmanaged memory load: [v967 @ X8_v75+100]
							bool flag88 = (byte)(~(nuint)0u) != 0;
							flag4 = flag5;
							text = text16;
							text3 = (string)obj91;
							text5 = text6;
							obj5 = obj6;
							num = num2;
							textMeshPro4 = textMeshPro5;
							obj7 = obj8;
							obj4 = obj60;
							flag3 = false;
							textMeshPro6 = null;
							if (!flag88)
							{
								object obj97 = obj95 + 256;
								// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
								bool flag89 = (nint)0 < (nint)0;
								// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
								bool flag90 = (nint)0 == 0;
								// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
								nint num19 = 0;
								// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
								object obj98 = num19 ^ 0;
								// not recovered: Unmanaged memory load: [v388 @ X9_v69 (System.Boolean)+10]
								object obj99 = 0 & obj98;
								bool flag91 = (nint)obj99 < 0;
								bool flag92 = flag89 == flag91;
								object obj100 = !flag90;
								object obj101 = flag92 & obj100;
								flag5 = (byte)(int)(~obj101) != 0;
								if (!flag5)
								{
									obj8 = obj97;
								}
								flag3 = false;
								goto IL_2bcb;
							}
						}
						goto IL_10f3;
					}
				}
				goto IL_2bcb;
			}
		}
		color2 = (Color)mapVote._0024MCorJX;
		flag10 = (byte)(int)mapVote.board != 0;
		if (!(mapVote._0024MCorJX < 0f))
		{
			// not recovered: Unmanaged memory load: [3CD7288]
			object obj102 = 0;
			_2 = (string)obj102;
			mapVote5 = (MapVote)(object)text4;
			_ = mapVote.board;
			mapVote3 = (MapVote)flag83;
			goto IL_2e52;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		text = (string)0;
		nint num20 = (nint)text;
		// not recovered: Unmanaged memory load: [v1447 @ X8_v46 (Il2CppClass<System.String>)+98]
		object obj103 = 0;
		bool flag93 = (UnityEngine.Object)obj103;
		// not recovered: Unmanaged memory load: [3CD7298]
		object obj104 = 0;
		object obj105;
		if (!flag93)
		{
			// not recovered: Unmanaged memory load: [3CD7220]
			obj105 = 0;
		}
		else
		{
			nint num21 = (nint)text;
			// not recovered: Unmanaged memory load: [v1695 @ X8_v55 (Il2CppClass<System.String>)+98]
			object obj106 = 0;
			bool flag94 = obj106 == null;
			flag4 = flag5;
			text3 = (string)66646016;
			textMeshPro2 = (TextMeshPro)obj104;
			text5 = text6;
			flag7 = flag69;
			obj5 = obj6;
			num = num2;
			textMeshPro4 = textMeshPro5;
			obj7 = obj8;
			obj4 = obj60;
			textMeshPro6 = null;
			if (flag94)
			{
				goto IL_10f3;
			}
			bool flag95 = ((RoomManager)obj106)._0024vnTxuA;
			bool flag96 = !flag95;
			// not recovered: Unmanaged memory load: [3CD7200]
			obj105 = 0;
			object obj107 = !flag96;
			flag5 = (byte)(int)(~obj107) != 0;
			if (flag5)
			{
				// not recovered: Unmanaged memory load: [3CD7220]
				obj105 = 0;
			}
		}
		string text25 = (string)obj104 + (string)obj105;
		text4 = (string)66646016;
		mapVote3 = (MapVote)(object)text25;
		goto IL_229e;
		IL_1310:
		string text27;
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj108 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag98 = default;
			bool flag97 = !flag98;
			flag4 = flag5;
			text = text2;
			text3 = text4;
			textMeshPro2 = textMeshPro3;
			text5 = text6;
			obj5 = obj6;
			num = num2;
			textMeshPro4 = textMeshPro5;
			obj7 = obj8;
			textMeshPro6 = (TextMeshPro)5;
			if (!flag97)
			{
				// not recovered: Unmanaged memory load: [3CD7268]
				object obj109 = 0;
				textMeshPro6 = (TextMeshPro)obj109;
				object obj110 = (flag98 ? 1 : 0) + 32;
				obj110 = obj109;
				// not recovered: Method not found @1833880
				Map[] array15 = mapVote.maps;
				bool flag99 = mapVote.maps == null;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = text6;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				flag10 = flag98;
				if (!flag99)
				{
					flag7 = (byte)mapVote._0024tHepou != 0;
					bool flag100 = mapVote._0024tHepou < array15.Length;
					object obj111 = !flag100;
					if (obj111 == null)
					{
						object obj112 = mapVote.maps + mapVote._0024tHepou;
						// not recovered: Unmanaged memory load: [v1510 @ X8_v105+20]
						object obj113 = 0;
						// not recovered: Unmanaged memory load: [v1510 @ X8_v105+20]
						bool flag101 = (nint)0 == 0;
						flag4 = flag5;
						text = text2;
						text3 = text4;
						textMeshPro2 = textMeshPro3;
						text5 = text6;
						obj5 = obj6;
						num = num2;
						textMeshPro4 = textMeshPro5;
						obj7 = obj8;
						flag10 = flag98;
						if (flag101)
						{
							goto IL_10f3;
						}
						// not recovered: Unmanaged memory load: [v923 @ X0_v95 (System.Boolean)+18]
						flag7 = false;
						object obj114 = (flag98 ? 1 : 0) + 40;
						// not recovered: Unmanaged memory load: [v963 @ X8_v106+10]
						obj114 = 0;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v1073 @ X21_v21-10]
						bool flag102 = (nint)0 < (nint)2;
						object obj115 = !flag102;
						// not recovered: Unmanaged memory load: [v1073 @ X21_v21-10]
						object obj116 = -2;
						bool flag103 = obj116 == null;
						object obj117 = ~obj115;
						object obj118 = obj117 | flag103;
						if (obj118 == null)
						{
							// not recovered: Unmanaged memory load: [3CD7240]
							object obj119 = 0;
							object obj120 = (flag98 ? 1 : 0) + 48;
							obj120 = obj119;
							// not recovered: Method not found @1833880
							num9 = mapVote._0024MCorJX;
							bool flag104 = mapVote._0024MCorJX < 0f;
							float num22 = -1f;
							if (!flag104)
							{
								float time3 = Time.time;
								num22 = mapVote._0024MCorJX - time3;
								flag5 = !(num22 < 0f);
								if (!flag5)
								{
									num22 = 0f;
									num8 = 0f;
								}
								else
								{
									num8 = 0f;
								}
							}
							string text26 = _0024tGzwAa(num22);
							textMeshPro3 = (TextMeshPro)((flag98 ? 1 : 0) + 56);
							textMeshPro3 = (TextMeshPro)(object)text26;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v1300 @ X21_v19 (TMPro.TextMeshPro)-20]
							bool flag105 = (nint)0 < (nint)4;
							object obj121 = !flag105;
							// not recovered: Unmanaged memory load: [v1300 @ X21_v19 (TMPro.TextMeshPro)-20]
							object obj122 = -4;
							bool flag106 = obj122 == null;
							object obj123 = ~obj121;
							object obj124 = obj123 | flag106;
							if (obj124 == null)
							{
								// not recovered: Unmanaged memory load: [3CD6268]
								object obj125 = 0;
								object obj126 = (flag98 ? 1 : 0) + 64;
								obj126 = obj125;
								// not recovered: Method not found @1833880
								text27 = string.Concat((string[])flag98);
								color2 = (Color)num22;
								goto IL_1ebb;
							}
						}
					}
					goto IL_24f0;
				}
			}
			goto IL_10f3;
		}
		num9 = mapVote._0024MCorJX;
		if (mapVote._0024MCorJX < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD7260]
			object obj127 = 0;
			flag10 = (byte)(int)obj127 != 0;
			goto IL_2b2d;
		}
		float time4 = Time.time;
		float num23 = mapVote._0024MCorJX - time4;
		flag5 = !(num23 < 0f);
		if (!flag5)
		{
			num23 = 0f;
		}
		string text28 = _0024tGzwAa(num23);
		// not recovered: Unmanaged memory load: [3CD7210]
		object obj128 = 0;
		// not recovered: Unmanaged memory load: [3CD6268]
		flag7 = false;
		text27 = (string)obj128 + text28 + (string)((bool*)(flag7 ? 1 : 0))->m_value;
		color2 = (Color)num23;
		num8 = 0f;
		text10 = null;
		goto IL_1ebb;
		IL_2ea3:
		mapVote5 = (MapVote)(object)text4;
		_2 = (string)(object)mapVote3;
		goto IL_2e52;
		IL_2b2d:
		if ((string)flag10 != mapVote._0024qkqfQB)
		{
			object obj129 = mapVote + 416;
			mapVote._0024qkqfQB = (string)flag10;
			// not recovered: Method not found @1833880
			if ((bool)mapVote.board)
			{
				TextMeshPro textMeshPro8 = mapVote.board;
				bool flag107 = (object)mapVote.board == null;
				flag4 = flag5;
				text = text2;
				text3 = text4;
				textMeshPro2 = textMeshPro3;
				text5 = null;
				obj5 = obj6;
				num = num2;
				textMeshPro4 = textMeshPro5;
				obj7 = obj8;
				textMeshPro6 = null;
				if (!flag107)
				{
					nint num24 = (nint)textMeshPro8;
					// not recovered: Indirect call: [v224 @ X8_v92 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
					return;
				}
				goto IL_10f3;
			}
			return;
		}
		return;
		IL_1ebb:
		flag10 = (byte)(int)text27 != 0;
		goto IL_2b2d;
	}

	[Token(Token = "0x6000F62")]
	[Address(RVA = "0x19F7814", Offset = "0x19F3814", Length = "0x270")]
	public MapVote()
	{
		// not recovered: Unmanaged memory load: [3CD72F0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6328]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1D080]
		padSize = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1F630]
		padIdle = (Color)0;
		// not recovered: Unmanaged memory load: [A1E100]
		padPicked = (Color)0;
		lobbySpread = 2f;
		// not recovered: Unmanaged memory load: [A21030]
		padLocked = (Color)0;
		_ = 1060320051;
		// not recovered: Unmanaged memory load: [A1C440]
		voteTime = 0f;
		allVotedTime = 2.5f;
		// not recovered: Unmanaged memory load: [A20520]
		matchTime = 0f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 240;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 248;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		object obj9 = this + 276;
		_0024CJNlhI = -1f;
		obj9 = -281470681743361L;
		_0024CDRCzP = -1;
		_0024tLFzXc = true;
		_0024FICTKE = true;
		// not recovered: Unmanaged memory load: [A1CE10]
		_0024QFEJjM = 0f;
		leaderPatience = 6f;
		Dictionary<System.__Canon, float> dictionary2 = new Dictionary<System.__Canon, float>();
		object obj10 = this + 360;
		_0024nxLVGA = (Dictionary<string, float>)(object)dictionary2;
		// not recovered: Method not found @1833880
		object obj11 = this + 388;
		obj11 = -4647714812178595840L;
		Dictionary<System.__Canon, int> dictionary3 = new Dictionary<System.__Canon, int>();
		object obj12 = this + 424;
		_0024kKOncL = (Dictionary<string, int>)(object)dictionary3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		_0024EDhKVv = array;
		object obj13 = this + 432;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		Transform[] array2 = default;
		_0024xAnOKg = array2;
		object obj14 = this + 456;
		// not recovered: Method not found @1833880
		longestFollow = 200f;
		base._002Ector();
	}
}
