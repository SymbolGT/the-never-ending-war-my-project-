using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[Token(Token = "0x20000BC")]
public class RemotePlayer : MonoBehaviour
{
	[Token(Token = "0x20000BD")]
	private struct _0024NZapJI
	{
		[Token(Token = "0x40006DC")]
		[FieldOffset(Offset = "0x0")]
		public float _0024DmrRaM;

		[Token(Token = "0x40006DD")]
		[FieldOffset(Offset = "0x4")]
		public Vector3 _0024ZGHSUh;

		[Token(Token = "0x40006DE")]
		[FieldOffset(Offset = "0x10")]
		public Quaternion _0024rXaUgL;

		[Token(Token = "0x40006DF")]
		[FieldOffset(Offset = "0x20")]
		public Vector3 _0024GfDVMU;

		[Token(Token = "0x40006E0")]
		[FieldOffset(Offset = "0x2C")]
		public Vector3 _0024cXcAKT;

		[Token(Token = "0x40006E1")]
		[FieldOffset(Offset = "0x38")]
		public Quaternion _0024xHDuUM;

		[Token(Token = "0x40006E2")]
		[FieldOffset(Offset = "0x48")]
		public Quaternion _0024XOtNck;

		[Token(Token = "0x40006E3")]
		[FieldOffset(Offset = "0x58")]
		public float _0024wWZBCl;

		[Token(Token = "0x40006E4")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024BJQTgK;

		[Token(Token = "0x40006E5")]
		[FieldOffset(Offset = "0x60")]
		public float _0024SxCbfA;

		[Token(Token = "0x40006E6")]
		[FieldOffset(Offset = "0x64")]
		public float _0024IzKbbz;

		[Token(Token = "0x40006E7")]
		[FieldOffset(Offset = "0x68")]
		public float _0024claHJu;

		[Token(Token = "0x40006E8")]
		[FieldOffset(Offset = "0x6C")]
		public byte _0024EtIUmn;
	}

	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x20")]
	public string Id;

	[Token(Token = "0x40006A0")]
	[FieldOffset(Offset = "0x28")]
	public string DisplayName;

	[Range(0f, 2f)]
	[Token(Token = "0x40006A1")]
	[FieldOffset(Offset = "0x30")]
	public float Volume;

	[Token(Token = "0x40006A2")]
	public const string _0024ZdolJX = "war_voicevol";

	[Token(Token = "0x40006A3")]
	private static float _0024FDBRfc;

	[Token(Token = "0x40006A4")]
	[FieldOffset(Offset = "0x38")]
	public Transform head;

	[Token(Token = "0x40006A5")]
	[FieldOffset(Offset = "0x40")]
	public Transform leftHand;

	[Token(Token = "0x40006A6")]
	[FieldOffset(Offset = "0x48")]
	public Transform rightHand;

	[Token(Token = "0x40006A7")]
	[FieldOffset(Offset = "0x50")]
	public Transform leftController;

	[Token(Token = "0x40006A8")]
	[FieldOffset(Offset = "0x58")]
	public Transform rightController;

	[Token(Token = "0x40006A9")]
	[FieldOffset(Offset = "0x60")]
	public GorillaBodyRig rig;

	[Token(Token = "0x40006AA")]
	[FieldOffset(Offset = "0x68")]
	public float minVoiceDistance;

	[Token(Token = "0x40006AB")]
	[FieldOffset(Offset = "0x6C")]
	public float maxVoiceDistance;

	[Token(Token = "0x40006AC")]
	[FieldOffset(Offset = "0x70")]
	public float voiceBoost;

	[Token(Token = "0x40006AD")]
	[FieldOffset(Offset = "0x74")]
	public float reverbSpeed;

	[Token(Token = "0x40006AE")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024NZapJI> _0024XBpzPW;

	[Token(Token = "0x40006AF")]
	[FieldOffset(Offset = "0x80")]
	private ushort _0024bFTHOB;

	[Token(Token = "0x40006B0")]
	[FieldOffset(Offset = "0x84")]
	private float _0024yQnsSt;

	[Token(Token = "0x40006B1")]
	[FieldOffset(Offset = "0x88")]
	private float _0024MrddMZ;

	[Token(Token = "0x40006B2")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024MkCfmv;

	[Token(Token = "0x40006B3")]
	[FieldOffset(Offset = "0x90")]
	private float _0024jUGtVo;

	[Token(Token = "0x40006B4")]
	[FieldOffset(Offset = "0x94")]
	private float _0024ticQTo;

	[Token(Token = "0x40006B5")]
	[FieldOffset(Offset = "0x98")]
	private float _0024JrBgCo;

	[Token(Token = "0x40006B6")]
	[FieldOffset(Offset = "0x9C")]
	private bool _0024QnkwQS;

	[Token(Token = "0x40006B7")]
	[FieldOffset(Offset = "0xA0")]
	private Vector3 _0024ZQMdPg;

	[Token(Token = "0x40006B8")]
	[FieldOffset(Offset = "0xAC")]
	private Vector3 _0024cOKDlY;

	[Token(Token = "0x40006B9")]
	[FieldOffset(Offset = "0xB8")]
	private bool _0024wvutya;

	[Token(Token = "0x40006BA")]
	[FieldOffset(Offset = "0xC0")]
	private AudioSource _0024PbQjsq;

	[CompilerGenerated]
	[Token(Token = "0x40006BB")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024uvolEK;

	[CompilerGenerated]
	[Token(Token = "0x40006BC")]
	[FieldOffset(Offset = "0xCC")]
	private bool _0024DVzPGb;

	[Token(Token = "0x40006BD")]
	[FieldOffset(Offset = "0xD0")]
	private AudioReverbFilter _0024QdOnAW;

	[Token(Token = "0x40006BE")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024wYEiea;

	[Token(Token = "0x40006BF")]
	[FieldOffset(Offset = "0xE0")]
	private readonly float[] _0024CVXoJB;

	[Token(Token = "0x40006C0")]
	[FieldOffset(Offset = "0xE8")]
	private VoiceSpeaker _0024vSiGVg;

	[Token(Token = "0x40006C1")]
	[FieldOffset(Offset = "0xF0")]
	private VoiceSpeaker _0024ynLMXz;

	[CompilerGenerated]
	[Token(Token = "0x40006C2")]
	[FieldOffset(Offset = "0xF8")]
	private byte _0024WfroyN;

	[CompilerGenerated]
	[Token(Token = "0x40006C3")]
	[FieldOffset(Offset = "0xFC")]
	private int _0024sbwwYW;

	[CompilerGenerated]
	[Token(Token = "0x40006C4")]
	[FieldOffset(Offset = "0x100")]
	private int _0024JArvWr;

	[CompilerGenerated]
	[Token(Token = "0x40006C5")]
	[FieldOffset(Offset = "0x104")]
	private int _0024hOZaRG;

	[CompilerGenerated]
	[Token(Token = "0x40006C6")]
	[FieldOffset(Offset = "0x108")]
	private int _0024HLwpaZ;

	[CompilerGenerated]
	[Token(Token = "0x40006C7")]
	[FieldOffset(Offset = "0x10C")]
	private int _0024cWMRXt;

	[CompilerGenerated]
	[Token(Token = "0x40006C8")]
	[FieldOffset(Offset = "0x110")]
	private int _0024kvODVT;

	[Token(Token = "0x40006C9")]
	[FieldOffset(Offset = "0x118")]
	private TextMeshPro _0024ttzEAt;

	[Token(Token = "0x40006CA")]
	[FieldOffset(Offset = "0x120")]
	private float _0024gsvfwg;

	[Token(Token = "0x40006CB")]
	[FieldOffset(Offset = "0x128")]
	private string _0024navGjn;

	[Token(Token = "0x40006CC")]
	[FieldOffset(Offset = "0x130")]
	private string _0024eFwuGP;

	[Token(Token = "0x40006CD")]
	private static Material _0024OGixUS;

	[Token(Token = "0x40006CE")]
	private static TMP_FontAsset _0024upEjhp;

	[Token(Token = "0x40006CF")]
	private static bool _0024TdekCz;

	[Token(Token = "0x40006D0")]
	public static float _0024rKwSap;

	[Token(Token = "0x40006D1")]
	public static float _0024oaMVOp;

	[Token(Token = "0x40006D2")]
	[FieldOffset(Offset = "0x138")]
	private float _0024KJGWkx;

	[Token(Token = "0x40006D3")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024wffNvM;

	[Token(Token = "0x40006D4")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024WnNQRG;

	[Token(Token = "0x40006D5")]
	[FieldOffset(Offset = "0x141")]
	private bool _0024DFQVPF;

	[Token(Token = "0x40006D6")]
	[FieldOffset(Offset = "0x148")]
	private Material _0024FXORTQ;

	[Token(Token = "0x40006D7")]
	[FieldOffset(Offset = "0x150")]
	private _0024wFnarq _0024uRaFPa;

	[Token(Token = "0x40006D8")]
	private const float _0024xdVGzt = 2f;

	[Token(Token = "0x40006D9")]
	[FieldOffset(Offset = "0x158")]
	private float _0024chLipt;

	[Token(Token = "0x40006DA")]
	[FieldOffset(Offset = "0x15C")]
	private float _0024Mzvdqy;

	[Token(Token = "0x40006DB")]
	[FieldOffset(Offset = "0x160")]
	private float _0024KjgAWu;

	[Token(Token = "0x170000BB")]
	public static float _0024ZMneaX
	{
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x1ABC114", Offset = "0x1AB8114", Length = "0x9C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4B60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			float result = (float)obj3;
			if ((nint)obj3 < 0)
			{
				// not recovered: Unmanaged memory load: [3CD9FC8]
				object key = 0;
				float num = PlayerPrefs.GetFloat((string)key, 1f);
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v72 @ X8_v8+98]
				object obj5 = 0;
				obj5 = num;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v74 @ X8_v10+98]
				object obj7 = 0;
				result = (float)obj7;
			}
			return result;
		}
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x1ABC1B0", Offset = "0x1AB81B0", Length = "0xD4")]
		set
		{
			bool flag = value < 0f;
			// not recovered: Unmanaged memory load: [3CD4B60]
			object obj = 0;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)value > 2.0);
				num = value;
				if (!flag2)
				{
					num = 2.0;
				}
			}
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD9FC8]
			object key = 0;
			// not recovered: Unmanaged memory load: [v94 @ X0_v3+98]
			object obj3 = 0;
			obj3 = num;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v98 @ X8_v5+98]
			object obj5 = 0;
			PlayerPrefs.SetFloat((string)key, (float)obj5);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x170000BC")]
	public float _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x1ABC284", Offset = "0x1AB8284", Length = "0x8")]
		get
		{
			return _0024uvolEK;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x1ABC28C", Offset = "0x1AB828C", Length = "0x8")]
		private set
		{
			_0024uvolEK = value;
		}
	}

	[Token(Token = "0x170000BD")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x1ABC294", Offset = "0x1AB8294", Length = "0x8")]
		get
		{
			return _0024DVzPGb;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x1ABC29C", Offset = "0x1AB829C", Length = "0x8")]
		private set
		{
			_0024DVzPGb = value;
		}
	}

	[Token(Token = "0x170000BE")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x1ABC2A4", Offset = "0x1AB82A4", Length = "0x8")]
		get
		{
			return _0024wvutya;
		}
	}

	[Token(Token = "0x170000BF")]
	public byte _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x1ABC2AC", Offset = "0x1AB82AC", Length = "0x8")]
		get
		{
			return _0024WfroyN;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x1ABC2B4", Offset = "0x1AB82B4", Length = "0x8")]
		private set
		{
			_0024WfroyN = value;
		}
	}

	[Token(Token = "0x170000C0")]
	public float _0024yOjqiO
	{
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x1ABC2BC", Offset = "0x1AB82BC", Length = "0x30")]
		get
		{
			if (~(_0024wvutya ? 1u : 0u) == 0)
			{
				float time = Time.time;
				return time - _0024yQnsSt;
			}
			return 0f;
		}
	}

	[Token(Token = "0x170000C1")]
	public int _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x1ABC2EC", Offset = "0x1AB82EC", Length = "0x8")]
		get
		{
			return _0024sbwwYW;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x1ABC2F4", Offset = "0x1AB82F4", Length = "0x8")]
		private set
		{
			_0024sbwwYW = value;
		}
	}

	[Token(Token = "0x170000C2")]
	public int _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x1ABC2FC", Offset = "0x1AB82FC", Length = "0x8")]
		get
		{
			return _0024JArvWr;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054A")]
		[Address(RVA = "0x1ABC304", Offset = "0x1AB8304", Length = "0x8")]
		private set
		{
			_0024JArvWr = value;
		}
	}

	[Token(Token = "0x170000C3")]
	public int _0024IVYkWz
	{
		[CompilerGenerated]
		[Token(Token = "0x600054B")]
		[Address(RVA = "0x1ABC30C", Offset = "0x1AB830C", Length = "0x8")]
		get
		{
			return _0024hOZaRG;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054C")]
		[Address(RVA = "0x1ABC314", Offset = "0x1AB8314", Length = "0x8")]
		private set
		{
			_0024hOZaRG = value;
		}
	}

	[Token(Token = "0x170000C4")]
	public int _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x1ABC31C", Offset = "0x1AB831C", Length = "0x8")]
		get
		{
			return _0024HLwpaZ;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x1ABC324", Offset = "0x1AB8324", Length = "0x8")]
		private set
		{
			_0024HLwpaZ = value;
		}
	}

	[Token(Token = "0x170000C5")]
	public int _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x1ABC32C", Offset = "0x1AB832C", Length = "0x8")]
		get
		{
			return _0024cWMRXt;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x1ABC334", Offset = "0x1AB8334", Length = "0x8")]
		set
		{
			_0024cWMRXt = value;
		}
	}

	[Token(Token = "0x170000C6")]
	public int _0024vnTxuA
	{
		[CompilerGenerated]
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x1ABC33C", Offset = "0x1AB833C", Length = "0x8")]
		get
		{
			return _0024kvODVT;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x1ABC344", Offset = "0x1AB8344", Length = "0x8")]
		set
		{
			_0024kvODVT = value;
		}
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1ABC34C", Offset = "0x1AB834C", Length = "0x34")]
	public void _0024jQurLz(byte _1)
	{
		int num = _1 >> 2;
		int num2 = num & 3;
		int num3 = _1 & 3;
		object obj = num2 - 2;
		bool flag = (nint)obj < 0;
		int num4 = num2 ^ 2;
		int num5 = num2 ^ obj;
		int num6 = num4 & num5;
		bool flag2 = num6 < 0;
		bool flag3 = flag == flag2;
		object obj2 = !flag3;
		object obj3 = ~obj2;
		if (obj3 != null)
		{
			num2 = 2;
		}
		object obj4 = num3 - 2;
		bool flag4 = (nint)obj4 < 0;
		int num7 = num3 ^ 2;
		int num8 = num3 ^ obj4;
		int num9 = num7 & num8;
		bool flag5 = num9 < 0;
		bool flag6 = flag4 == flag5;
		object obj5 = !flag6;
		object obj6 = ~obj5;
		int num10 = ((obj6 != null) ? 2 : num3);
		int num11 = _1 >> 4;
		int num12 = num11 & 3;
		int num13 = num2 - 1;
		int _2 = num10 - 1;
		_0024hOZaRG = num13;
		_0024HLwpaZ = num12;
		_0024PnFblu(_2);
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x1ABC380", Offset = "0x1AB8380", Length = "0x330")]
	private void _0024PnFblu(int _1)
	{
		if (_0024JArvWr == _1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		_0024JArvWr = _1;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v165 @ X0_v7+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		if (!flag2)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v206 @ X0_v62+98]
			object obj6 = 0;
			GameObject gameObject = ((Teams)obj6)._0024pGJhbq(_1);
			obj4 = gameObject;
		}
		if ((bool)obj4)
		{
			object obj7 = this + 96;
			bool active;
			if ((bool)(UnityEngine.Object)obj7)
			{
				GameObject gameObject2 = ((Component)obj7).gameObject;
				bool activeSelf = gameObject2.activeSelf;
				active = activeSelf;
			}
			else
			{
				active = false;
			}
			// not recovered: Unmanaged memory load: [3CD5098]
			object obj8 = 0;
			// not recovered: Method not found @1F3ACEC
			// not recovered: Unmanaged memory load: [3CD9DB8]
			object obj9 = 0;
			UnityEngine.Object obj10 = default;
			obj10.name = (string)obj9;
			// not recovered: Unmanaged memory load: [3CD5060]
			object obj11 = 0;
			// not recovered: Method not found @1E8AD04
			GorillaBodyRig gorillaBodyRig = default;
			rig = gorillaBodyRig;
			// not recovered: Method not found @1833880
			_0024bBQSCp();
			if ((bool)(UnityEngine.Object)obj7)
			{
				GameObject obj12 = ((Component)obj7).gameObject;
				UnityEngine.Object.Destroy(obj12);
			}
			_0024sbwwYW = -1;
			int num = (int)(_0024sbwwYW & 0x80000000L);
			bool flag3 = num == 0;
			object obj13 = !flag3;
			if (obj13 == null)
			{
				_0024oyTZaG(_0024sbwwYW);
			}
			GameObject gameObject3 = ((Component)obj7).gameObject;
			gameObject3.SetActive(active);
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v296 @ X0_v34+98]
			object obj16 = 0;
			if ((bool)(UnityEngine.Object)obj16)
			{
				object obj17 = obj14;
				// not recovered: Unmanaged memory load: [v314 @ X0_v39+98]
				object obj18 = 0;
				((WarNet)obj18)._0024epbLHW(this);
			}
		}
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x1ABC6B0", Offset = "0x1AB86B0", Length = "0x90")]
	private void _0024bBQSCp()
	{
		object obj = rig + 32;
		obj = head;
		// not recovered: Method not found @1833880
		object obj2 = rig + 40;
		obj2 = leftHand;
		// not recovered: Method not found @1833880
		object obj3 = rig + 48;
		obj3 = rightHand;
		// not recovered: Method not found @1833880
		object obj4 = rig + 56;
		obj4 = leftController;
		// not recovered: Method not found @1833880
		object obj5 = rig + 64;
		obj5 = rightController;
		// not recovered: Method not found @1833880
		GorillaBodyRig gorillaBodyRig = rig;
		gorillaBodyRig.useMicrophone = false;
		GorillaBodyRig gorillaBodyRig2 = rig;
		gorillaBodyRig2.readControllers = false;
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1ABC814", Offset = "0x1AB8814", Length = "0xD7C")]
	private void _0024LaiGmj()
	{
		// not recovered: Unmanaged memory load: [3CD4B60]
		object obj = 0;
		bool flag = _0024ttzEAt;
		object obj2;
		double num = default;
		double num2 = default;
		object obj24;
		float num3 = default;
		object obj23 = default;
		if (flag)
		{
			obj2 = 0;
		}
		else
		{
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v137 @ X0_v202+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v131+18]
			bool flag2 = (nint)0 == 0;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [3CD9FD0]
				object obj6 = 0;
				int num68 = 1;
				// not recovered: Method not found @1F3A75C
				UnityEngine.Object obj7 = default;
				if ((bool)obj7)
				{
					object obj8 = obj;
					// not recovered: Unmanaged memory load: [v772 @ X8_v146+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v153 @ X0_v232 (UnityEngine.Object)+38]
					int num69 = 0;
					// not recovered: Unmanaged memory load: [v772 @ X8_v146+98]
					object obj10 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					object obj11 = obj;
					// not recovered: Unmanaged memory load: [v785 @ X8_v148+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v153 @ X0_v232 (UnityEngine.Object)+30]
					int num70 = 0;
					// not recovered: Unmanaged memory load: [v785 @ X8_v148+98]
					object obj13 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
				}
			}
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj14 = 0;
			object obj15 = default;
			GameObject gameObject = new GameObject((string)obj15);
			// not recovered: Unmanaged memory load: [3CD9FE8]
			obj15 = 0;
			Transform transform = gameObject.transform;
			Transform parent = base.transform;
			transform.SetParent(parent, worldPositionStays: false);
			// not recovered: Unmanaged memory load: [3CD4970]
			object obj16 = 0;
			// not recovered: Method not found @1E8AC94
			TextMeshPro textMeshPro = default;
			_0024ttzEAt = textMeshPro;
			object obj17 = this + 280;
			// not recovered: Method not found @1833880
			object obj18 = obj;
			// not recovered: Unmanaged memory load: [v925 @ X8_v139+98]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v611 @ X8_v140+10]
			if ((bool)(UnityEngine.Object)0)
			{
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v968 @ X8_v144+98]
				object obj21 = 0;
				TextMeshPro textMeshPro2 = _0024ttzEAt;
				// not recovered: Unmanaged memory load: [v953 @ X8_v145+10]
				textMeshPro2.font = (TMP_FontAsset)0;
			}
			_0024ttzEAt.alignment = TextAlignmentOptions.Center;
			TextMeshPro textMeshPro3 = _0024ttzEAt;
			// not recovered: Unmanaged memory load: [A1D998]
			textMeshPro3.fontSize = 0f;
			RectTransform rectTransform = _0024ttzEAt.rectTransform;
			rectTransform.sizeDelta = (Vector2)2.0;
			_0024ttzEAt.outlineWidth = 0.25f;
			// not recovered: Method not found @19DBA14
			Color32 outlineColor = default;
			_0024ttzEAt.outlineColor = outlineColor;
			Material fontMaterial = _0024ttzEAt.fontMaterial;
			_0024FXORTQ = fontMaterial;
			object obj22 = this + 328;
			// not recovered: Method not found @1833880
			num = 1.0;
			num2 = 0.0;
			obj23 = 0;
			num3 = 0f;
			obj24 = 0;
			obj2 = 1;
		}
		bool flag4;
		if ((bool)rig)
		{
			GameObject gameObject2 = rig.gameObject;
			if (gameObject2.activeSelf && ~(_0024wvutya ? 1u : 0u) == 0)
			{
				bool flag3 = WarNet._0024GBSkKC(Id);
				flag4 = flag3;
				goto IL_15e3;
			}
		}
		flag4 = true;
		goto IL_15e3;
		IL_17f4:
		obj2 = 1;
		goto IL_17af;
		IL_176a:
		// not recovered: Unmanaged memory load: [v1625 @ X0_v138+98]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v1631 @ X8_v91+1C]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v1631 @ X8_v91+20]
		bool flag5 = num4 == 0;
		double num5 = 0.0;
		object obj27 = default;
		if (!flag5)
		{
			// not recovered: Unmanaged memory load: [v1631 @ X8_v91+1C]
			object obj26 = obj27 - 0;
			// not recovered: Unmanaged memory load: [v1631 @ X8_v91+20]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v1631 @ X8_v91+1C]
			object obj28 = num6 - 0;
			double num7 = (double)obj26 / (double)obj28;
			bool flag6 = num7 < 0.0;
			num5 = 0.0;
			if (!flag6)
			{
				bool flag7 = num7 > 1.0;
				num5 = 1.0;
				if (!flag7)
				{
					num5 = num7;
				}
			}
		}
		double num8 = num5 + num5;
		double num9 = num5 * 3.0;
		double num10 = num5 * num8;
		double num11 = num5 * num10;
		double num12 = num5 * num9;
		double num13 = num12 - num11;
		double num14 = num13 * 0.0;
		double num15 = 1.0 - num13;
		double num16 = num14 + num15;
		double num17 = 1.0;
		goto IL_17f4;
		IL_162f:
		bool flag8;
		TextMeshPro textMeshPro4;
		if (_0024DFQVPF != flag8)
		{
			textMeshPro4 = _0024ttzEAt;
			_0024DFQVPF = flag8;
			object obj32;
			if (flag8)
			{
				object obj29 = obj;
				if (flag)
				{
				}
				// not recovered: Unmanaged memory load: [v1356 @ X0_v168+98]
				object obj30 = 0;
				// not recovered: Unmanaged memory load: [v1332 @ X8_v111+8]
				if ((bool)(UnityEngine.Object)0)
				{
					object obj31 = obj;
					// not recovered: Unmanaged memory load: [v1432 @ X8_v112+98]
					obj32 = (nint)0 + (nint)8;
					obj2 = 1;
					goto IL_0734;
				}
				obj2 = 1;
			}
			obj32 = this + 328;
			goto IL_0734;
		}
		goto IL_1aa9;
		IL_17af:
		object obj33 = 1;
		goto IL_169f;
		IL_0daf:
		bool flag9 = _0024uRaFPa;
		bool flag10 = !flag9;
		object obj34 = !flag10;
		// not recovered: Unmanaged memory load: [v616 @ X8_v67+18]
		object obj35 = 0;
		object obj37 = default;
		object obj36 = obj37;
		double num19 = default;
		double num18 = num19;
		object obj38 = obj33;
		double num20 = num;
		double num21 = num2;
		object obj39 = obj2;
		bool flag12;
		bool flag11 = flag12;
		if (obj34 == null)
		{
			Transform _ = _0024ttzEAt.transform;
			object obj40 = obj;
			bool flag13 = obj2 == null;
			object obj41 = !flag13;
			if (obj41 == null)
			{
			}
			// not recovered: Unmanaged memory load: [v962 @ X8_v60+98]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v891 @ X8_v61+10]
			_0024wFnarq obj43 = _0024wFnarq._0024LdOlpb(_, (TMP_FontAsset)0);
			_0024uRaFPa = obj43;
			object obj44 = this + 336;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v616 @ X8_v67+18]
			obj35 = 0;
			obj36 = obj37;
			num18 = num19;
			obj38 = obj33;
			num20 = num;
			num21 = num2;
			obj39 = 1;
			flag11 = flag12;
		}
		goto IL_15f1;
		IL_0fd8:
		GameObject gameObject3 = _0024ttzEAt.gameObject;
		bool activeSelf = gameObject3.activeSelf;
		if (flag11 != activeSelf)
		{
			GameObject gameObject4 = _0024ttzEAt.gameObject;
			gameObject4.SetActive(flag11);
		}
		if (!flag11)
		{
			return;
		}
		float num22 = Time.time;
		double num23 = _0024gsvfwg;
		if (!(num22 < _0024gsvfwg))
		{
			float time = Time.time;
			num22 = (_0024gsvfwg = time + 1f);
			string text4;
			if (_0024CCyOOM._0024qIggyw(Id, DisplayName))
			{
				string text = _0024CCyOOM._0024qoUIpY(Id);
				// not recovered: Unmanaged memory load: [3CD9FE0]
				object obj45 = 0;
				// not recovered: Unmanaged memory load: [3CD6268]
				object obj46 = 0;
				string text2 = (string)obj46;
				string text3 = (string)obj45 + text + (string)obj46;
				obj24 = 0;
				text4 = text3;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj47 = 0;
				text4 = (string)obj47;
				string text2 = null;
			}
			object obj48 = this + 296;
			_0024navGjn = text4;
			// not recovered: Method not found @1833880
			num23 = 1.0;
		}
		object obj50;
		if (~(_0024wvutya ? 1u : 0u) == 0)
		{
			float time2 = Time.time;
			object obj49 = this + 296;
			// not recovered: Unmanaged memory load: [3CD9FD8]
			obj50 = 0;
			num22 = time2 - _0024yQnsSt;
			float num24 = num22 - 3f;
			bool flag14 = num24 < 0f;
			bool flag15 = num24 == 0f;
			object obj51 = (double)num22 ^ 3.0;
			object obj52 = num22 ^ num24;
			object obj53 = obj51 & obj52;
			bool flag16 = (nint)obj53 < 0;
			bool flag17 = flag14 == flag16;
			object obj54 = !flag15;
			object obj55 = flag17 & obj54;
			object obj56 = ~obj55;
			if (obj56 != null)
			{
				obj50 = obj49;
			}
			num23 = 3.0;
		}
		else
		{
			obj50 = this + 296;
		}
		string text5 = DisplayName + (string)obj50;
		bool flag18 = text5 != _0024eFwuGP;
		bool flag19 = !flag18;
		object obj57 = 0;
		if (!flag19)
		{
			object obj58 = this + 304;
			_0024eFwuGP = text5;
			// not recovered: Method not found @1833880
			TextMeshPro textMeshPro5 = _0024ttzEAt;
			nint num25 = (nint)textMeshPro5;
			// not recovered: Unmanaged memory load: [v1149 @ X8_v32 (Il2CppClass<TMPro.TextMeshPro>)+538]
			obj57 = 0;
			// not recovered: Indirect call: [v1149 @ X8_v32 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		double num26;
		double num27;
		double num28;
		if (Traitors._0024RNniif)
		{
			bool flag20 = Traitors._0024UybcHR(Id);
			bool flag21 = !flag20;
			num26 = 1.0;
			num27 = 1.0;
			num28 = 1.0;
			if (!flag21)
			{
				// not recovered: Unmanaged memory load: [3CD6238]
				object obj59 = 0;
				object obj60 = obj59;
				// not recovered: Unmanaged memory load: [v1264 @ X8_v28+98]
				object obj61 = 0;
				object obj62 = obj61;
				// not recovered: Unmanaged memory load: [v631 @ X8_v30+50]
				num27 = 0.0;
				// not recovered: Unmanaged memory load: [v631 @ X8_v30+54]
				num28 = 0.0;
				// not recovered: Unmanaged memory load: [v631 @ X8_v30+58]
				num26 = 0.0;
			}
		}
		else
		{
			int num29 = (int)(_0024JArvWr & 0x80000000L);
			bool flag22 = num29 == 0;
			object obj63 = !flag22;
			if (obj63 == null)
			{
				bool flag23 = obj38 == null;
				object obj64 = !flag23;
				if (obj64 == null)
				{
				}
				Color color = Teams._0024puazkm(_0024JArvWr);
				num26 = num21;
				num27 = num22;
				num28 = num23;
			}
			else
			{
				num26 = 1.0;
				num27 = 1.0;
				num28 = 1.0;
			}
		}
		TextMeshPro textMeshPro6 = _0024ttzEAt;
		nint num30 = (nint)textMeshPro6;
		// not recovered: Indirect call: [v1266 @ X8_v16 (Il2CppClass<TMPro.TextMeshPro>)+290] (should have been resolved before IL gen)
		double num31 = num23 - num28;
		float num32 = num22 - (float)num27;
		double num33 = num21 - num26;
		double num34 = num20 - (double)_0024KJGWkx;
		float num35 = num32 * num32;
		double num36 = num31 * num31;
		float num37 = num35 + (float)num36;
		double num38 = num33 * num33;
		double num39 = num38 + (double)num37;
		double num40 = num34 * num34;
		double num41 = num40 + num39;
		// not recovered: Unmanaged memory load: [A1D78C]
		if (!(num41 < 0.0))
		{
			TextMeshPro textMeshPro7 = _0024ttzEAt;
			nint num42 = (nint)textMeshPro7;
			// not recovered: Indirect call: [v1310 @ X8_v19 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
		}
		float alpha = _0024ttzEAt.alpha;
		if (alpha != _0024KJGWkx)
		{
			_0024ttzEAt.alpha = _0024KJGWkx;
		}
		return;
		IL_0734:
		nint num43 = (nint)textMeshPro4;
		// not recovered: Indirect call: [v1286 @ X9_v25 (Il2CppClass<TMPro.TextMeshPro>)+550] (should have been resolved before IL gen)
		goto IL_1aa9;
		IL_169f:
		float deltaTime = Time.deltaTime;
		double num44 = num16 - (double)_0024KJGWkx;
		float num45 = deltaTime * 3f;
		float num46 = deltaTime * 3f;
		float num47 = 0f - num46;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag24 = num44 < 0.0;
		object obj65 = num44 ^ num44;
		object obj66 = num44 & obj65;
		bool flag25 = (nint)obj66 < 0;
		bool flag26 = flag24 == flag25;
		object obj67 = !flag26;
		object obj68 = ~obj67;
		if (obj68 != null)
		{
			num47 = num45;
		}
		bool flag27 = 3.0 < (double)num45;
		object obj69 = !flag27;
		double num48 = 3.0 - (double)num45;
		bool flag28 = num48 == 0.0;
		float num49 = _0024KJGWkx + num47;
		object obj70 = !flag28;
		object obj71 = obj69 & obj70;
		object obj72 = ~obj71;
		double num50 = ((obj72 != null) ? num16 : ((double)num49));
		_0024KJGWkx = (float)num50;
		Transform transform2 = _0024ttzEAt.transform;
		object obj74;
		object obj73 = obj74;
		// not recovered: Unmanaged memory load: [v1577 @ X8_v77+98]
		object obj75 = 0;
		// not recovered: Unmanaged memory load: [v619 @ X8_v78+C]
		num = 0.0;
		double num51 = num17;
		// not recovered: Unmanaged memory load: [v619 @ X8_v78+14]
		double num52 = num51 * 0.0;
		double num53 = num17;
		// not recovered: Unmanaged memory load: [v619 @ X8_v78+C]
		Vector3 localScale = (Vector3)(num53 * 0);
		transform2.localScale = localScale;
		Transform transform3 = _0024ttzEAt.transform;
		Transform transform4 = _0024ttzEAt.transform;
		Vector3 position = transform4.position;
		object obj76 = obj74;
		double num54;
		num2 = num52 - num54;
		// not recovered: Unmanaged memory load: [v1725 @ X8_v80+98]
		object obj77 = 0;
		Vector3 forward = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
		// not recovered: Unmanaged memory load: [v621 @ X8_v81+18]
		transform3.rotation = (Quaternion)0;
		goto IL_0c87;
		IL_0fb1:
		Badge _2;
		object _3;
		_0024uRaFPa._0024rOiJUr(_2, _0024KJGWkx, (Material)_3);
		obj24 = 0;
		goto IL_0fd8;
		IL_15f1:
		Badge badge;
		if ((bool)_0024uRaFPa)
		{
			bool flag29 = !flag11;
			object obj78 = !flag29;
			object obj79 = ~obj78;
			_2 = ((obj79 == null) ? badge : Badge.None);
			if (~(_0024DFQVPF ? 1u : 0u) == 0)
			{
				object obj80 = obj;
				bool flag30 = obj39 == null;
				object obj81 = !flag30;
				if (obj81 == null)
				{
				}
				// not recovered: Unmanaged memory load: [v996 @ X0_v76+98]
				object obj82 = 0;
				// not recovered: Unmanaged memory load: [v979 @ X8_v53+8]
				if ((bool)(UnityEngine.Object)0)
				{
					object obj83 = obj;
					// not recovered: Unmanaged memory load: [v1015 @ X8_v54+98]
					_3 = (nint)0 + (nint)8;
					goto IL_0fb1;
				}
			}
			_3 = this + 328;
			goto IL_0fb1;
		}
		goto IL_0fd8;
		IL_0a95:
		object obj84 = obj;
		object obj85;
		obj37 = obj85;
		double num55;
		num19 = num55;
		goto IL_176a;
		IL_0c87:
		num3 = _0024KJGWkx;
		// not recovered: Unmanaged memory load: [A1DBB4]
		obj23 = 0;
		float num56 = _0024KJGWkx;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num57 = num56 - 0f;
		bool flag31 = num57 < 0f;
		bool flag32 = num57 == 0f;
		float num58 = _0024KJGWkx;
		// not recovered: Unmanaged memory load: [A1DBB4]
		object obj86 = num58 ^ 0;
		object obj87 = _0024KJGWkx ^ num57;
		object obj88 = obj86 & obj87;
		bool flag33 = (nint)obj88 < 0;
		bool flag34 = flag31 == flag33;
		object obj89 = !flag32;
		bool flag35 = (byte)((flag34 & obj89) ? 1 : 0) != 0;
		bool flag36 = badge == Badge.None;
		flag12 = flag35;
		// not recovered: Unmanaged memory load: [v616 @ X8_v67+18]
		obj35 = 0;
		obj36 = obj37;
		num18 = num19;
		obj38 = obj33;
		num20 = num;
		num21 = num2;
		obj39 = obj2;
		flag11 = flag35;
		if (!flag36)
		{
			goto IL_0daf;
		}
		goto IL_15f1;
		IL_15e3:
		Camera main = Camera.main;
		badge = _0024bBlagq._0024DxAjez(Id);
		if (flag4)
		{
			bool flag37 = badge == Badge.None;
			object obj90 = !flag37;
			obj33 = 0;
			flag12 = false;
			if (obj90 != null)
			{
				goto IL_0daf;
			}
			object obj91 = default;
			obj35 = obj91;
			obj36 = obj37;
			num18 = num19;
			obj38 = 0;
			num20 = num;
			num21 = num2;
			obj39 = obj2;
			flag11 = false;
			goto IL_15f1;
		}
		Vector3 start;
		object obj101;
		if ((bool)main)
		{
			Transform transform5 = _0024ttzEAt.transform;
			Vector3 position2 = head.position;
			// not recovered: Unmanaged memory load: [3CD4870]
			obj74 = 0;
			object obj92 = obj74;
			// not recovered: Unmanaged memory load: [v990 @ X8_v66+98]
			object obj93 = 0;
			// not recovered: Unmanaged memory load: [v616 @ X8_v67+20]
			nint num59 = 0;
			// not recovered: Unmanaged memory load: [A1D910]
			obj37 = num59 * 0;
			// not recovered: Unmanaged memory load: [v616 @ X8_v67+1C]
			double num60 = 0.0;
			// not recovered: Unmanaged memory load: [A1D910]
			num19 = num60 * 0.0;
			// not recovered: Unmanaged memory load: [v616 @ X8_v67+18]
			nint num61 = 0;
			// not recovered: Unmanaged memory load: [A1D910]
			object obj94 = num61 * 0;
			num54 = num2 + (double)obj37;
			double num62 = (double)obj23 + num19;
			start = (transform5.position = (Vector3)(num3 + obj94));
			Transform transform6 = main.transform;
			Vector3 position3 = transform6.position;
			Transform transform7 = _0024ttzEAt.transform;
			Vector3 position4 = transform7.position;
			bool flag38 = Traitors._0024RNniif;
			bool flag39 = !flag38;
			object obj95 = !flag39;
			if (obj95 == null)
			{
				int num63 = (int)(_0024JArvWr & 0x80000000L);
				bool flag40 = num63 == 0;
				object obj96 = !flag40;
				if (obj96 == null)
				{
					// not recovered: Unmanaged memory load: [3CD48A0]
					object obj97 = 0;
					object obj98 = obj97;
					// not recovered: Unmanaged memory load: [v1250 @ X0_v177+98]
					object obj99 = 0;
					int num64 = _0024JArvWr;
					// not recovered: Unmanaged memory load: [v1351 @ X8_v120+10]
					object obj100 = (nint)num64 - (nint)0;
					bool flag41 = obj100 == null;
					flag8 = flag41;
					obj33 = 1;
					obj101 = 0;
					goto IL_162f;
				}
			}
			flag8 = false;
			obj33 = 0;
			obj101 = 1;
			goto IL_162f;
		}
		obj33 = 0;
		goto IL_0c87;
		IL_1aa9:
		double num65 = num54 - num54;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		if (flag8)
		{
			num17 = (double)obj27 / 9.0;
			if (num17 < 1.0)
			{
				num17 = 1.0;
				num16 = 1.0;
			}
			else
			{
				bool flag42 = !(num17 > 9.0);
				num16 = 1.0;
				if (!flag42)
				{
					num17 = 9.0;
					num16 = 1.0;
				}
			}
		}
		else
		{
			if (!MapVote._0024TuhcKq)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj102 = 0;
				if (obj101 != null)
				{
				}
				object obj103 = obj102;
				// not recovered: Unmanaged memory load: [v1476 @ X0_v134+98]
				object obj104 = 0;
				// not recovered: Unmanaged memory load: [v1478 @ X8_v86+10]
				object obj105 = 0 & 0x80000000L;
				bool flag43 = obj105 == null;
				object obj106 = !flag43;
				if (obj106 == null)
				{
					float time3 = Time.time;
					if (time3 < _0024wffNvM)
					{
						if (~(_0024WnNQRG ? 1u : 0u) == 0)
						{
							obj84 = obj;
							bool flag44 = obj2 == null;
							object obj107 = !flag44;
							if (obj107 == null)
							{
								// not recovered: Unmanaged memory load: [v1625 @ X0_v138+DC]
								bool flag45 = (nint)0 == 0;
								object obj108 = !flag45;
								if (obj108 == null)
								{
									obj85 = obj37;
									num55 = num19;
									goto IL_0a95;
								}
							}
							goto IL_176a;
						}
					}
					else
					{
						float time4 = Time.time;
						object obj109 = obj;
						float num66 = time4;
						// not recovered: Unmanaged memory load: [A1DAC0]
						float num67 = num66 + 0f;
						_0024wffNvM = num67;
						bool flag46 = obj2 == null;
						object obj110 = !flag46;
						if (obj110 == null)
						{
						}
						// not recovered: Unmanaged memory load: [v1648 @ X0_v144+98]
						object obj111 = 0;
						// not recovered: Unmanaged memory load: [v617 @ X8_v96+20]
						if ((nint)obj27 >= 0)
						{
							_0024WnNQRG = false;
							num17 = 1.0;
							num16 = 0.0;
							goto IL_17f4;
						}
						Vector3 position5 = head.position;
						// not recovered: Unmanaged memory load: [v617 @ X8_v96+20]
						bool flag47 = Physics.Linecast(start, (Vector3)0, 1, QueryTriggerInteraction.Ignore);
						object obj112 = !flag47;
						bool flag48 = (byte)(1 & obj112) != 0;
						_0024WnNQRG = flag48;
						bool flag49 = !flag47;
						// not recovered: Unmanaged memory load: [A1DAC0]
						obj37 = 0;
						num19 = num65;
						obj2 = 1;
						// not recovered: Unmanaged memory load: [A1DAC0]
						obj85 = 0;
						num55 = num65;
						if (flag49)
						{
							goto IL_0a95;
						}
					}
					num17 = 1.0;
					num16 = 0.0;
				}
				else
				{
					num17 = 1.0;
					num16 = 1.0;
				}
				goto IL_17af;
			}
			num17 = 1.0;
			num16 = 1.0;
		}
		goto IL_169f;
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x1ABD590", Offset = "0x1AB9590", Length = "0x134")]
	public void _0024lypmdo(Vector3 _1)
	{
		if ((bool)_0024ttzEAt)
		{
			GameObject gameObject = _0024ttzEAt.gameObject;
			if (gameObject.activeSelf)
			{
				Transform transform = _0024ttzEAt.transform;
				Transform transform2 = _0024ttzEAt.transform;
				Vector3 position = transform2.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v162 @ X8_v9+98]
				object obj3 = 0;
				Vector3 forward = default;
				Vector3 upwards = default;
				Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
				// not recovered: Unmanaged memory load: [v96 @ X8_v10+18]
				transform.rotation = (Quaternion)0;
			}
		}
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1ABC740", Offset = "0x1AB8740", Length = "0xD4")]
	public void _0024oyTZaG(int _1)
	{
		if (_0024sbwwYW != _1 && (bool)rig)
		{
			_0024sbwwYW = _1;
			GameObject _2 = rig.gameObject;
			PlayerColor._0024mNhEMZ(_2, _1, 0);
		}
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1ABD6C4", Offset = "0x1AB96C4", Length = "0x464")]
	public void _0024HcMpaV(string _1, GorillaBodyRig _2)
	{
		// not recovered: Unmanaged memory load: [3CD50B8]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD50A8]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD50A0]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD50B0]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CD50C0]
		object _7 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD67D8]
		object obj2 = 0;
		object obj3 = this + 32;
		obj3 = _1;
		// not recovered: Method not found @1833880
		float time = Time.time;
		_0024uvolEK = time;
		object obj4 = this + 96;
		obj4 = _2;
		// not recovered: Method not found @1833880
		Transform transform = _0024ExMnrQ((string)_3);
		object obj5 = this + 56;
		obj5 = transform;
		// not recovered: Method not found @1833880
		Transform transform2 = _0024ExMnrQ((string)_4);
		object obj6 = this + 64;
		obj6 = transform2;
		// not recovered: Method not found @1833880
		Transform transform3 = _0024ExMnrQ((string)_5);
		object obj7 = this + 72;
		obj7 = transform3;
		// not recovered: Method not found @1833880
		Transform transform4 = _0024ExMnrQ((string)_6);
		object obj8 = this + 80;
		obj8 = transform4;
		// not recovered: Method not found @1833880
		Transform transform5 = _0024ExMnrQ((string)_7);
		object obj9 = this + 88;
		obj9 = transform5;
		// not recovered: Method not found @1833880
		_0024bBQSCp();
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform6 = gameObject.transform;
		transform6.SetParent((Transform)obj5, worldPositionStays: false);
		Transform transform7 = gameObject.transform;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD9FF0]
		object obj11 = 0;
		transform7.localPosition = (Vector3)0;
		// not recovered: Method not found @1E8AC94
		object obj12 = this + 192;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1E8AC94
		object obj14 = this + 232;
		object obj15 = default;
		obj14 = obj15;
		// not recovered: Method not found @1833880
		((AudioSource)obj12).spatialBlend = 1f;
		((AudioSource)obj12).rolloffMode = AudioRolloffMode.Linear;
		((AudioSource)obj12).minDistance = minVoiceDistance;
		_0024PbQjsq.maxDistance = maxVoiceDistance;
		_0024PbQjsq.dopplerLevel = 0f;
		((AudioSource)obj12).playOnAwake = false;
		// not recovered: Unmanaged memory load: [3CD5298]
		object obj16 = 0;
		((AudioSource)obj12).ignoreListenerVolume = true;
		// not recovered: Method not found @1E8AC94
		object obj17 = this + 208;
		object obj18 = default;
		obj17 = obj18;
		// not recovered: Method not found @1833880
		((AudioReverbFilter)obj17).reverbPreset = AudioReverbPreset.User;
		((AudioReverbFilter)obj17).dryLevel = 0f;
		object obj19 = obj17;
		// not recovered: Unmanaged memory load: [A1D9A4]
		((AudioReverbFilter)obj19).decayTime = 0f;
		object obj20 = obj17;
		// not recovered: Unmanaged memory load: [A1D790]
		((AudioReverbFilter)obj20).decayHFRatio = 0f;
		((AudioReverbFilter)obj17).reflectionsLevel = -400f;
		object obj21 = obj17;
		// not recovered: Unmanaged memory load: [A1DBD0]
		((AudioReverbFilter)obj21).reflectionsDelay = 0f;
		object obj22 = obj17;
		// not recovered: Unmanaged memory load: [A1DE4C]
		((AudioReverbFilter)obj22).reverbDelay = 0f;
		((AudioReverbFilter)obj17).diffusion = 100f;
		((AudioReverbFilter)obj17).density = 100f;
		_0024pJoZaU(0f);
		Acoustics._0024ZYTqWZ(_0024PbQjsq);
		GameObject gameObject2 = ((Component)obj4).gameObject;
		gameObject2.SetActive(value: false);
	}

	[Token(Token = "0x600055A")]
	[Address(RVA = "0x1ABDB28", Offset = "0x1AB9B28", Length = "0xA8")]
	private Transform _0024ExMnrQ(string _1)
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

	[Token(Token = "0x600055B")]
	[Address(RVA = "0x1ABDD9C", Offset = "0x1AB9D9C", Length = "0x374")]
	public unsafe void _0024ZCgvYP(ushort _1, byte _2, Vector3 _3, Quaternion _4, Vector3 _5, Vector3 _6, Quaternion _7, Quaternion _8, float _9, float _10, float _11, float _12, float _13)
	{
		int num = _1 - _0024bFTHOB;
		if (~(_0024wvutya ? 1u : 0u) == 0 && num <= 0)
		{
			float time = Time.time;
			float num2 = time - _0024yQnsSt;
			if ((double)num2 < 1.0)
			{
				return;
			}
		}
		else if (num > 0)
		{
			goto IL_0601;
		}
		List<_0024NZapJI> list = _0024XBpzPW;
		if (_0024XBpzPW == null)
		{
			goto IL_05c4;
		}
		// not recovered: Unmanaged memory load: [v140 @ X8_v29 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+1C]
		object obj = (nint)0 + (nint)1;
		_ = 0;
		goto IL_0601;
		IL_0601:
		_0024bFTHOB = _1;
		if (_0024WfroyN != _2)
		{
			_0024BMvQBT();
		}
		_0024WfroyN = _2;
		if (~(_0024wvutya ? 1u : 0u) == 0)
		{
			List<_0024NZapJI> list2 = _0024XBpzPW;
			if (_0024XBpzPW == null)
			{
				goto IL_05c4;
			}
			// not recovered: Unmanaged memory load: [v403 @ X8_v22 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
			if ((nint)0 >= (nint)1)
			{
				float time2 = Time.time;
				List<_0024NZapJI> list3 = _0024XBpzPW;
				if (_0024XBpzPW == null)
				{
					goto IL_05c4;
				}
				float num3 = time2 - _0024yQnsSt;
				// not recovered: Unmanaged memory load: [v387 @ X0_v16 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
				int index = (int)(-1);
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				float num4 = num3 * 25f;
				float num5 = num4 + 6f;
				_0024NZapJI obj2 = _0024XBpzPW[index];
				object obj4 = default;
				object obj5 = default;
				object obj3 = obj4 - obj5;
				object obj7 = default;
				object obj6 = _3 - obj7;
				object obj9 = default;
				object obj10 = default;
				object obj8 = obj9 - obj10;
				object obj11 = obj6 * obj6;
				object obj12 = obj8 * obj8;
				object obj13 = obj11 + obj12;
				object obj14 = obj3 * obj3;
				object obj15 = obj13 + obj14;
				float num6 = num5 * num5;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6))
				{
					_0024BMvQBT();
				}
			}
		}
		_0024qSVYzK(num);
		List<_0024NZapJI> list4 = _0024XBpzPW;
		if (_0024XBpzPW != null)
		{
			// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+10]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+1C]
			object obj17 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v332 @ X9_v3+18]
				bool flag = num7 < 0;
				object obj18 = !flag;
				if (obj18 == null)
				{
					// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
					object obj19 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
					nint num8 = 0;
					// not recovered: Unmanaged memory load: [v332 @ X9_v3+18]
					bool flag2 = num8 < 0;
					object obj20 = !flag2;
					if (obj20 != null)
					{
						goto IL_05d2;
					}
					// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
					object obj21 = (nint)0 * (nint)112;
					// not recovered: Unmanaged memory load: [v388 @ X0_v6 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+10]
					object obj22 = 0 + obj21;
					_ = _0024MrddMZ;
					_ = 0;
					_ = 0;
				}
				else
				{
					float num9 = default;
					_0024XBpzPW.AddWithResize((_0024NZapJI)(&num9));
					num9 = _0024MrddMZ;
				}
				List<_0024NZapJI> list5 = _0024XBpzPW;
				if (_0024XBpzPW != null)
				{
					// not recovered: Unmanaged memory load: [v389 @ X0_v7 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
					if ((nint)0 >= (nint)31)
					{
						_0024XBpzPW.RemoveAt(0);
					}
					bool flag3 = (byte)(~(_0024wvutya ? 1u : 0u)) != 0;
					object obj23 = !flag3;
					if (obj23 != null)
					{
						return;
					}
					_0024wvutya = true;
					if (_0024XBpzPW != null)
					{
						_0024NZapJI obj24 = _0024XBpzPW[0];
						// not recovered: Method not found @3AE3D60
						object obj25 = default;
						_0024IJKDQn((_0024NZapJI)(&obj25));
						if ((object)rig != null)
						{
							GameObject gameObject = rig.gameObject;
							if ((object)gameObject != null)
							{
								gameObject.SetActive(value: true);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_05c4;
		IL_05d2:
		throw new IndexOutOfRangeException();
		IL_05c4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05d2;
	}

	[Token(Token = "0x600055C")]
	[Address(RVA = "0x1ABE110", Offset = "0x1ABA110", Length = "0x44")]
	private void _0024BMvQBT()
	{
		List<_0024NZapJI> list = _0024XBpzPW;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+1C]
		object obj2 = (nint)0 + (nint)1;
		object obj3 = obj;
		_ = 0;
		// not recovered: Unmanaged memory load: [v7 @ X10_v3+98]
		object obj4 = 0;
		_0024QnkwQS = false;
		_0024ZQMdPg = (Vector3)obj4;
		// not recovered: Unmanaged memory load: [v8 @ X8_v2+8]
		_ = 0;
	}

	[Token(Token = "0x600055D")]
	[Address(RVA = "0x1ABE154", Offset = "0x1ABA154", Length = "0x118")]
	private void _0024qSVYzK(int _1)
	{
		float time = Time.time;
		object obj = _1 - 1;
		bool flag = (nint)obj < 59;
		object obj2 = !flag;
		object obj3 = obj - 59;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 == null && ~(_0024wvutya ? 1u : 0u) == 0)
		{
			_0024yQnsSt = time;
			float num = time - _0024yQnsSt;
			float num2 = num / (float)_1;
			bool flag3 = num2 < 0f;
			double num3 = 0.0;
			if (!flag3)
			{
				bool flag4 = !((double)num2 > 0.25);
				num3 = num2;
				if (!flag4)
				{
					num3 = 0.25;
				}
			}
			double num4 = num3 - (double)_0024MkCfmv;
			double num5 = num4;
			// not recovered: Unmanaged memory load: [A1DCDC]
			double num6 = num5 * 0.0;
			double num7 = (double)_0024MkCfmv + num6;
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			double num8 = num7 * (double)_1;
			float num9 = num - _0024jUGtVo;
			double num10 = (double)_0024MrddMZ + num8;
			float num11 = num9;
			// not recovered: Unmanaged memory load: [A1DCDC]
			float num12 = num11 * 0f;
			float num13 = time - (float)num10;
			float num14 = _0024jUGtVo + num12;
			_0024MkCfmv = (float)num7;
			_0024jUGtVo = num14;
			if (num13 > 0f)
			{
				// not recovered: Unmanaged memory load: [A1DE08]
				float num15 = 0f;
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				float num16 = _0024ticQTo;
				// not recovered: Unmanaged memory load: [A1DE08]
				float num17 = num16 - 0f;
				bool flag5 = num17 < 0f;
				bool flag6 = num17 == 0f;
				float num18 = _0024ticQTo;
				// not recovered: Unmanaged memory load: [A1DE08]
				object obj6 = num18 ^ 0;
				object obj7 = _0024ticQTo ^ num17;
				object obj8 = obj6 & obj7;
				bool flag7 = (nint)obj8 < 0;
				bool flag8 = flag5 == flag7;
				object obj9 = !flag6;
				object obj10 = flag8 & obj9;
				object obj11 = ~obj10;
				if (obj11 == null)
				{
					num15 = _0024ticQTo;
				}
				_0024ticQTo = num15;
			}
			float num19 = num13;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num20 = num19 * 0f;
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			double num21 = num10 + (double)num20;
			float num22 = num13;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num23 = num22 - 0f;
			bool flag9 = num23 < 0f;
			bool flag10 = num23 == 0f;
			// not recovered: Unmanaged memory load: [A1DE08]
			object obj12 = num13 ^ 0;
			object obj13 = num13 ^ num23;
			object obj14 = obj12 & obj13;
			bool flag11 = (nint)obj14 < 0;
			float num24 = _0024MrddMZ;
			// not recovered: Unmanaged memory load: [A1DFD4]
			float num25 = num24 + 0f;
			bool flag12 = flag9 == flag11;
			object obj15 = !flag10;
			object obj16 = flag12 & obj15;
			object obj17 = ~obj16;
			double num26 = ((obj17 != null) ? num21 : ((double)time));
			double num27 = (double)num25 - num26;
			bool flag13 = num27 < 0.0;
			bool flag14 = num27 == 0.0;
			object obj18 = (double)num25 ^ num26;
			object obj19 = (double)num25 ^ num27;
			object obj20 = obj18 & obj19;
			bool flag15 = (nint)obj20 < 0;
			bool flag16 = flag13 == flag15;
			object obj21 = !flag14;
			object obj22 = flag16 & obj21;
			object obj23 = ~obj22;
			if (obj23 == null)
			{
				num26 = num25;
			}
			_0024MrddMZ = (float)num26;
		}
		else
		{
			_0024yQnsSt = time;
			_0024MrddMZ = time;
		}
	}

	[Token(Token = "0x600055E")]
	[Address(RVA = "0x1ABE5D0", Offset = "0x1ABA5D0", Length = "0x7F4")]
	private unsafe _0024NZapJI _0024jhxczs(float _1)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		float num = _1;
		// not recovered: Unmanaged memory load: [A1D87C]
		float num2 = num * 0f;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @3AE3DA0
		float num3 = num2 * _0024ticQTo;
		float num4 = _0024jUGtVo;
		// not recovered: Unmanaged memory load: [A1D994]
		float num5 = num4 * 0f;
		float num6 = num3;
		// not recovered: Unmanaged memory load: [A1D790]
		float num7 = num6 * 0f;
		_0024ticQTo = num3;
		float num8 = num7 + num5;
		// not recovered: Unmanaged memory load: [A1DD50]
		float num9 = 0f;
		// not recovered: Unmanaged memory load: [A1DD50]
		if (!(num8 < 0f))
		{
			// not recovered: Unmanaged memory load: [A1DD88]
			bool flag = !(num8 > 0f);
			num9 = num8;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [A1DD88]
				num9 = 0f;
			}
		}
		// not recovered: Unmanaged memory load: [A1DD44]
		float num10 = 0f;
		float num11 = num9 - _0024JrBgCo;
		float num12 = _1;
		// not recovered: Unmanaged memory load: [A1DD44]
		float num13 = num12 * 0f;
		if (!(num11 < num13))
		{
			num10 = _1 * 0.5f;
			bool flag2 = !(num11 > num10);
			num13 = num11;
			if (!flag2)
			{
				num13 = num10;
			}
		}
		float num14 = _0024JrBgCo + num13;
		_0024JrBgCo = num14;
		float time = Time.time;
		List<_0024NZapJI> list = _0024XBpzPW;
		float num15 = default;
		Vector3 vector = default;
		Vector3 vector2 = default;
		object obj6 = default;
		float num17 = default;
		float num19 = default;
		Vector3 vector3 = default;
		Vector3 vector4 = default;
		object obj7 = default;
		float num21 = default;
		float num22 = default;
		NullReferenceException ex;
		float num23;
		_0024NZapJI result = default;
		object obj24 = default;
		float num75;
		float num77;
		object obj26;
		object obj27;
		float num20;
		float num18;
		float num16;
		if (_0024XBpzPW != null)
		{
			object obj3 = (object)(&num15);
			// not recovered: Unmanaged memory load: [v178 @ X0_v4 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
			int index = (int)(-1);
			_0024NZapJI obj4 = _0024XBpzPW[index];
			// not recovered: Unmanaged memory load: [v186 @ X21_v6+4]
			vector = (Vector3)0;
			// not recovered: Unmanaged memory load: [v178 @ X0_v4 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
			int index2 = (int)(-2);
			// not recovered: Unmanaged memory load: [v186 @ X21_v6+48]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v186 @ X21_v6+2C]
			vector2 = (Vector3)0;
			// not recovered: Unmanaged memory load: [v178 @ X0_v4 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
			bool flag3 = (nint)0 < (nint)2;
			// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
			obj6 = 0;
			num16 = num17;
			num18 = num19;
			vector3 = vector4;
			object obj8 = default;
			obj7 = obj8;
			num20 = num21;
			num22 = num15;
			ex = (NullReferenceException)obj4;
			if (flag3)
			{
				goto IL_03a4;
			}
			num23 = time - _0024JrBgCo;
			List<_0024NZapJI> list2 = _0024XBpzPW;
			if (num23 < num15)
			{
				bool flag4 = _0024XBpzPW == null;
				// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
				obj6 = 0;
				num16 = num17;
				num18 = num19;
				vector3 = vector4;
				obj7 = obj8;
				num20 = num21;
				num22 = num15;
				if (!flag4)
				{
					while (true)
					{
						// not recovered: Unmanaged memory load: [v550 @ X0_v38 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
						if ((nint)0 >= (nint)3)
						{
							_0024NZapJI obj9 = list2[1];
							bool flag5 = num15 < num23;
							object obj10 = !flag5;
							float num24 = num15 - num23;
							bool flag6 = num24 == 0f;
							object obj11 = !flag6;
							object obj12 = obj10 & obj11;
							if (obj12 == null)
							{
								bool flag7 = _0024XBpzPW == null;
								// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
								obj6 = 0;
								num16 = num17;
								num18 = num19;
								vector3 = vector4;
								obj7 = obj8;
								num20 = num21;
								num22 = num15;
								if (flag7)
								{
									break;
								}
								_0024XBpzPW.RemoveAt(0);
								list2 = _0024XBpzPW;
								bool flag8 = _0024XBpzPW == null;
								object obj13 = !flag8;
								obj5 = num15;
								// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
								obj6 = 0;
								num16 = num17;
								num18 = num19;
								vector3 = vector4;
								obj7 = obj8;
								num20 = num21;
								num22 = num15;
								if (obj13 == null)
								{
									break;
								}
								continue;
							}
							bool flag9 = _0024XBpzPW == null;
							// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
							obj6 = 0;
							num16 = num17;
							num18 = num19;
							vector3 = vector4;
							obj7 = obj8;
							num20 = num21;
							num22 = num15;
							obj5 = num15;
							list2 = _0024XBpzPW;
							if (flag9)
							{
								break;
							}
						}
						_0024NZapJI obj14 = list2[0];
						object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num15, 1));
						// not recovered: Method not found @3AE3D60
						bool flag10 = _0024XBpzPW == null;
						// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
						obj6 = 0;
						num16 = num17;
						num18 = num19;
						vector3 = vector4;
						obj7 = obj8;
						num20 = num21;
						num22 = num15;
						if (flag10)
						{
							break;
						}
						goto IL_0635;
					}
				}
			}
			else
			{
				bool flag11 = _0024XBpzPW == null;
				// not recovered: Unmanaged memory load: [v186 @ X21_v6+38]
				obj6 = 0;
				num16 = num17;
				num18 = num19;
				vector3 = vector4;
				obj7 = obj8;
				num20 = num21;
				num22 = num15;
				if (!flag11)
				{
					result = _0024XBpzPW[index2];
					float num25 = num15 - num15;
					object obj16 = 66646016;
					// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
					float num26 = num23;
					// not recovered: Unmanaged memory load: [A1DA28]
					float num27 = num26 / 0f;
					// not recovered: Unmanaged memory load: [A1DE44]
					float num28;
					if (num25 < 0f)
					{
						// not recovered: Unmanaged memory load: [A1DE44]
						num28 = 0f;
					}
					else
					{
						num28 = num25;
					}
					Vector3 vector5 = vector;
					// not recovered: Unmanaged memory load: [v186 @ X21_v6+4]
					object obj17 = vector5 - 0;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					float num29 = (float)obj17 / num25;
					float num30 = num21 - num21;
					float num31 = num30 / num28;
					float num32 = num27 + 1f;
					double num33 = num31;
					float num34 = num29 * num29;
					double num35 = (double)num31 * (double)num31;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					double num36 = num35 + (double)num34;
					float num37 = num23 * num32;
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj18 = 0;
					float num38;
					float num39;
					Vector3 vector6;
					bool flag12;
					float num42;
					if (num36 > 1125122048.0)
					{
						result = (_0024NZapJI)obj18;
						// not recovered: Unmanaged memory load: [returnVal1 @ X0_v5 (RemotePlayer+$NZapJI)+DC]
						if ((nint)0 != 0)
						{
							num38 = num28;
							num39 = num19;
							vector6 = vector4;
							flag12 = false;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v564 @ X22_v8+2A3]
							bool flag13 = (nint)0 == 0;
							num38 = num28;
							num39 = num19;
							vector6 = vector4;
							_0024NZapJI obj19 = default;
							result = obj19;
							flag12 = flag13;
						}
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						float num40 = num29 / num37;
						double num41 = num33 / 1125122048.0;
						num29 = num40 * 0f;
						num33 = num41 * 12.0;
						num42 = num25;
					}
					else
					{
						num38 = num28;
						num39 = num19;
						vector6 = vector4;
						num42 = num25;
						flag12 = false;
					}
					object obj20 = vector6 - vector4;
					float num43 = (float)obj20 / num42;
					float num44 = num39 - num19;
					double num45 = (double)num44 / (double)num38;
					if (flag12)
					{
						// not recovered: Unmanaged memory load: [3CD47E8]
						result = (_0024NZapJI)0;
						_ = 1;
						num38 = num28;
						num39 = num19;
						vector6 = vector4;
					}
					float num46 = num43 * num43;
					double num47 = num45 * num45;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					double num48 = num47 + (double)num46;
					object obj21;
					Vector3 vector7;
					bool flag14;
					double num51;
					if (num48 > 1128529920.0)
					{
						result = (_0024NZapJI)obj18;
						// not recovered: Unmanaged memory load: [returnVal1 @ X0_v5 (RemotePlayer+$NZapJI)+DC]
						if ((nint)0 != 0)
						{
							obj21 = 0;
							vector7 = vector2;
							flag14 = false;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v564 @ X22_v8+2A3]
							bool flag15 = (nint)0 == 0;
							num38 = num28;
							obj21 = 0;
							num39 = num19;
							vector7 = vector2;
							vector6 = vector4;
							num42 = num25;
							_0024NZapJI obj22 = default;
							result = obj22;
							flag14 = flag15;
						}
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						double num49 = (double)num43 / num47;
						double num50 = num45 / 1128529920.0;
						num51 = num49 * (double)obj21;
						num45 = num50 * 14.0;
					}
					else
					{
						obj21 = 0;
						vector7 = vector2;
						num51 = num43;
						flag14 = false;
					}
					Vector3 vector8 = vector7;
					// not recovered: Unmanaged memory load: [v186 @ X21_v6+2C]
					object obj23 = vector8 - 0;
					float num52 = (float)obj23 / num42;
					float num53 = num17 - num17;
					double num54 = (double)num53 / (double)num38;
					float num55 = num29 * (float)obj24;
					float num56 = num37 * (float)num33;
					double num57 = num51 * (double)obj24;
					float num58 = num37 * (float)num45;
					if (flag14)
					{
						// not recovered: Unmanaged memory load: [3CD47E8]
						result = (_0024NZapJI)0;
						_ = 1;
						num39 = num19;
						vector6 = vector4;
					}
					float num59 = num52 * num52;
					double num60 = num54 * num54;
					float num61 = num21 + num56;
					float num62 = num39 + num58;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					double num63 = num60 + (double)num59;
					float num64 = (float)vector + num55;
					double num65 = (double)vector6 + num57;
					bool flag16 = !(num63 > 1128529920.0);
					double num66 = num52;
					if (!flag16)
					{
						result = (_0024NZapJI)obj18;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						double num67 = (double)num52 / num60;
						double num68 = num54 / 1128529920.0;
						num66 = num67 * (double)obj21;
						num54 = num68 * 14.0;
					}
					_0024QnkwQS = true;
					object obj25 = default;
					double num69 = num66 * (double)obj25;
					float num70 = num37 * (float)num54;
					float num71 = num61;
					// not recovered: Unmanaged memory load: [v58 @ X0_v1 (RemotePlayer)+A8]
					num20 = num71 + 0f;
					float num72 = num62;
					// not recovered: Unmanaged memory load: [v58 @ X0_v1 (RemotePlayer)+A8]
					num18 = num72 + 0f;
					double num73 = (double)vector2 + num69;
					float num74 = num17 + num70;
					num75 = num64 + (float)_0024ZQMdPg;
					vector3 = num65 + _0024ZQMdPg;
					vector2 = num73 + _0024ZQMdPg;
					float num76 = num74;
					// not recovered: Unmanaged memory load: [v58 @ X0_v1 (RemotePlayer)+A8]
					num16 = num76 + 0f;
					num77 = num15;
					obj26 = (object)(&obj7);
					obj27 = (object)(&obj6);
					goto IL_0e62;
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_03a4;
		IL_0b77:
		_0024NZapJI obj28 = default;
		((_0024NZapJI*)(nint)obj28)->_0024DmrRaM = num22;
		((_0024NZapJI*)(nint)obj28)->_0024rXaUgL = (Quaternion)obj26;
		((_0024NZapJI*)(nint)obj28)->_0024ZGHSUh = vector;
		((_0024NZapJI*)(nint)obj28)->_0024GfDVMU = vector3;
		((_0024NZapJI*)(nint)obj28)->_0024cXcAKT = vector2;
		// not recovered: Unmanaged memory load: [v489 @ X8_v8+30]
		((_0024NZapJI*)(nint)obj28)->_0024claHJu = 0f;
		// not recovered: Unmanaged memory load: [v489 @ X8_v8+20]
		((_0024NZapJI*)(nint)obj28)->_0024wWZBCl = 0f;
		// not recovered: Unmanaged memory load: [v489 @ X8_v8+10]
		((_0024NZapJI*)(nint)obj28)->_0024XOtNck = (Quaternion)0;
		((_0024NZapJI*)(nint)obj28)->_0024xHDuUM = (Quaternion)obj27;
		return result;
		IL_0e62:
		_0024cOKDlY = (Vector3)num75;
		num22 = num77;
		vector = (Vector3)num75;
		goto IL_0b77;
		IL_03a4:
		obj26 = (object)(&obj7);
		result = (_0024NZapJI)ex;
		obj27 = (object)(&obj6);
		goto IL_0b77;
		IL_0635:
		_0024NZapJI obj29 = _0024XBpzPW[1];
		object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num15, 1));
		// not recovered: Method not found @3AE3D60
		float num78 = num15 - num15;
		float num79 = num78;
		// not recovered: Unmanaged memory load: [A1DF14]
		if (num79 < 0f)
		{
			// not recovered: Unmanaged memory load: [A1DF14]
			num78 = 0f;
		}
		float num80 = num23 - num15;
		float num81 = num80 / num78;
		bool flag17 = num81 < 0f;
		double num82 = 0.0;
		double num83 = num80;
		if (!flag17)
		{
			bool flag18 = !((double)num81 > 1.0);
			num82 = num81;
			num83 = 1.0;
			if (!flag18)
			{
				num82 = 1.0;
				num83 = 1.0;
			}
		}
		float num84 = default;
		object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num84, 1));
		// not recovered: Method not found @3AE3D60
		object obj33 = default;
		object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj33, 4));
		// not recovered: Method not found @3AE3D60
		_0024NZapJI obj34 = _0024KWpNKf((_0024NZapJI)(&num84), (_0024NZapJI)(&obj33), (float)num82);
		// not recovered: Unmanaged memory load: [v186 @ X21_v6+48]
		double num85 = 0.0;
		Vector3 vector10;
		float num86;
		if (~(_0024QnkwQS ? 1u : 0u) == 0)
		{
			_0024QnkwQS = false;
			Vector3 vector9 = _0024cOKDlY;
			// not recovered: Unmanaged memory load: [v186 @ X21_v6+4]
			vector10 = vector9 - 0;
			// not recovered: Unmanaged memory load: [v58 @ X0_v1 (RemotePlayer)+B4]
			num86 = 0f - num21;
			object obj35 = vector10 * vector10;
			_0024ZQMdPg = vector10;
			float num87 = num86 * num86;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num88 = (float)obj35 + num87;
			bool flag19 = !((double)num88 > 9.0);
			num85 = 9.0;
			if (!flag19)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj36 = 0;
				object obj37 = obj36;
				// not recovered: Unmanaged memory load: [v1122 @ X8_v65+98]
				object obj38 = 0;
				vector10 = (Vector3)obj38;
				// not recovered: Unmanaged memory load: [v1123 @ X8_v66+8]
				num86 = 0f;
				num85 = 9.0;
			}
		}
		else
		{
			vector10 = _0024ZQMdPg;
			// not recovered: Unmanaged memory load: [v58 @ X0_v1 (RemotePlayer)+A8]
			num86 = 0f;
		}
		float num89 = _1 * -10f;
		// not recovered: Method not found @3AE3DA0
		Vector3 vector11 = vector10 * obj24;
		float num90 = num89 * num86;
		// not recovered: Unmanaged memory load: [v186 @ X21_v6+4]
		float num91 = 0f + (float)vector11;
		vector3 = vector4 + vector11;
		// not recovered: Unmanaged memory load: [v186 @ X21_v6+2C]
		vector2 = 0 + vector11;
		num20 = num21 + num90;
		num18 = num19 + num90;
		num16 = num17 + num90;
		_0024ZQMdPg = vector11;
		num77 = num15;
		num75 = num91;
		object obj39 = default;
		obj26 = (object)(&obj39);
		object obj40 = default;
		obj27 = (object)(&obj40);
		goto IL_0e62;
	}

	[Token(Token = "0x600055F")]
	[Address(RVA = "0x1ABEDC4", Offset = "0x1ABADC4", Length = "0x64")]
	private void _0024FDmAeL(ref _0024NZapJI _1)
	{
		Vector3 vector = _1._0024ZGHSUh + _0024ZQMdPg;
		// not recovered: Unmanaged memory load: [_1 @ X1 ($NZapJI&)+C]
		nint num = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (RemotePlayer)+A8]
		object obj = num + 0;
		_1._0024ZGHSUh = vector;
		Vector3 vector2 = _1._0024GfDVMU + _0024ZQMdPg;
		// not recovered: Unmanaged memory load: [_1 @ X1 ($NZapJI&)+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (RemotePlayer)+A8]
		object obj2 = num2 + 0;
		_1._0024GfDVMU = vector2;
		Vector3 vector3 = _1._0024cXcAKT + _0024ZQMdPg;
		// not recovered: Unmanaged memory load: [_1 @ X1 ($NZapJI&)+34]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (RemotePlayer)+A8]
		object obj3 = num3 + 0;
		_1._0024cXcAKT = vector3;
	}

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x1ABF118", Offset = "0x1ABB118", Length = "0x3E4")]
	public void _0024JbJehw(byte[] _1, int _2, int _3)
	{
		if (_3 < 5)
		{
			return;
		}
		_0024DVzPGb = true;
		bool flag = _1.Length < _2;
		object obj = !flag;
		object obj2 = _1.Length - _2;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null)
		{
			object obj5 = _2 + 1;
			bool flag3 = (nint)obj5 < _1.Length;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				object obj7 = _2 + 2;
				bool flag4 = (nint)obj7 < _1.Length;
				object obj8 = !flag4;
				if (obj8 == null)
				{
					object obj9 = (object)_1 + obj7;
					object obj10 = _2 + 3;
					// not recovered: Unmanaged memory load: [v417 @ X10_v5+20]
					object obj11 = -88;
					bool flag5 = (nint)obj11 < 0;
					// not recovered: Unmanaged memory load: [v417 @ X10_v5+20]
					int num = (int)((nint)0 ^ (nint)0x58);
					// not recovered: Unmanaged memory load: [v417 @ X10_v5+20]
					int num2 = 0 ^ obj11;
					int num3 = num & num2;
					bool flag6 = num3 < 0;
					bool flag7 = flag5 == flag6;
					object obj12 = !flag7;
					object obj13 = ~obj12;
					int _4;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [v417 @ X10_v5+20]
						_4 = 0;
					}
					else
					{
						_4 = 88;
					}
					bool flag8 = (nint)obj10 < _1.Length;
					object obj14 = !flag8;
					if (obj14 == null)
					{
						object obj15 = _2 + 4;
						bool flag9 = (nint)obj15 < _1.Length;
						object obj16 = !flag9;
						if (obj16 == null)
						{
							object obj17 = _1 + 32;
							// not recovered: Unmanaged memory load: [3CD4B30]
							object obj18 = 0;
							object obj19 = _1 + 32;
							// not recovered: Unmanaged memory load: [v294 @ X8_v8+v221 @ X10_v6]
							int num4 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
							if ((nint)0 != 0)
							{
								// not recovered: Not implemented instruction: "Instruction BFI not yet implemented."
								// not recovered: Unmanaged memory load: [v294 @ X8_v8+v221 @ X10_v6]
								_ = 0;
								float[] array = _0024CVXoJB;
								// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
								if ((nint)0 != 1)
								{
									// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
									bool flag10 = (nint)0 < (nint)2;
									object obj20 = !flag10;
									// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
									object obj21 = -2;
									bool flag11 = obj21 == null;
									_ = array.Length;
									object obj22 = ~obj20;
									object obj23 = obj22 | flag11;
									if (obj23 == null)
									{
										int num5 = _3 << 1;
										// not recovered: Unmanaged memory load: [v251 @ X9_v5+v361 @ X8_v7]
										object obj24 = (nint)0 << 8;
										object obj25 = num5 - 10;
										// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
										if ((nint)0 >= (nint)2)
										{
											// not recovered: Unmanaged memory load: [v255 @ X0_v8+18]
											object obj26 = 0 & 0xFFFFFFFFL;
											object obj28 = default;
											object obj27 = obj28 + 36;
											object obj29 = obj26 - 1;
											// not recovered: Unmanaged memory load: [v294 @ X8_v8+v221 @ X10_v6]
											int num6 = 0;
											bool flag15;
											do
											{
												obj27 += 4;
												object obj30 = obj27 - num6;
												bool flag12 = (nint)obj30 < 0;
												int num7 = obj27 ^ num6;
												int num8 = obj27 ^ obj30;
												int num9 = num7 & num8;
												bool flag13 = num9 < 0;
												bool flag14 = flag12 == flag13;
												object obj31 = !flag14;
												object obj32 = ~obj31;
												if (obj32 == null)
												{
													num6 = (int)obj27;
												}
												obj29--;
												flag15 = (nint)obj29 != 1;
												num4 = num6;
											}
											while (flag15);
										}
										int _5 = _2 + 5;
										// not recovered: Unmanaged memory load: [v251 @ X9_v5+_2 @ X2 (System.Int32)]
										int _6 = obj24 | 0;
										int num10 = _0024XHkxNi._0024iKffBU(_1, _5, num4, _0024CVXoJB, _6, _4);
										_0024vSiGVg._0024DhcSRI(_0024CVXoJB, num4);
										float time = Time.time;
										_0024chLipt = time;
										bool isPlaying = _0024PbQjsq.isPlaying;
										bool flag16 = !isPlaying;
										object obj33 = !flag16;
										if (obj33 == null)
										{
											_0024PbQjsq.Play();
										}
										// not recovered: Unmanaged memory load: [v294 @ X8_v8+v216 @ X11_v5]
										object obj34 = 0 & 0x80000000L;
										if (obj34 != null && Radios._0024DFEktq(this))
										{
											object obj35 = this + 240;
											bool flag17 = (UnityEngine.Object)obj35;
											bool flag18 = !flag17;
											object obj36 = !flag18;
											if (obj36 == null)
											{
												// not recovered: Unmanaged memory load: [3CD4940]
												object obj37 = 0;
												object obj38 = default;
												GameObject gameObject = new GameObject((string)obj38);
												// not recovered: Unmanaged memory load: [3CDA008]
												obj38 = 0;
												Transform transform = gameObject.transform;
												Transform parent = base.transform;
												transform.SetParent(parent, worldPositionStays: false);
												// not recovered: Unmanaged memory load: [3CD9FF0]
												object obj39 = 0;
												// not recovered: Method not found @1E8AC94
												object obj40 = default;
												obj35 = obj40;
												// not recovered: Method not found @1833880
												object obj41 = obj35;
												// not recovered: Method not found @18338EC
												_ = 1;
												object obj42 = obj35;
												// not recovered: Unmanaged memory load: [v299 @ X8_v29+B8]
												((AudioSource)0).spatialBlend = 0f;
												object obj43 = obj35;
												// not recovered: Unmanaged memory load: [v300 @ X8_v30+B8]
												((AudioSource)0).bypassListenerEffects = true;
												object obj44 = obj35;
												// not recovered: Unmanaged memory load: [v301 @ X8_v31+B8]
												((AudioSource)0).ignoreListenerVolume = true;
											}
											((VoiceSpeaker)obj35)._0024DhcSRI(_0024CVXoJB, num4);
											float time2 = Time.time;
											VoiceSpeaker voiceSpeaker = _0024ynLMXz;
											_0024Mzvdqy = time2;
											if (!voiceSpeaker._0024TENVPB.isPlaying)
											{
												object obj45 = obj35;
												// not recovered: Unmanaged memory load: [v303 @ X8_v21+B8]
												((AudioSource)0).Play();
											}
										}
										return;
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

	[Token(Token = "0x6000561")]
	[Address(RVA = "0x1ABF4FC", Offset = "0x1ABB4FC", Length = "0x100")]
	private void _0024HIItED()
	{
		float time = Time.time;
		float num = time - _0024chLipt;
		if ((double)num > 2.0 && _0024PbQjsq.isPlaying)
		{
			_0024PbQjsq.Stop();
		}
		if (!_0024ynLMXz)
		{
			return;
		}
		float time2 = Time.time;
		float num2 = time2 - _0024Mzvdqy;
		if ((double)num2 > 2.0)
		{
			VoiceSpeaker voiceSpeaker = _0024ynLMXz;
			if (voiceSpeaker._0024TENVPB.isPlaying)
			{
				VoiceSpeaker voiceSpeaker2 = _0024ynLMXz;
				voiceSpeaker2._0024TENVPB.Stop();
			}
		}
	}

	[Token(Token = "0x6000562")]
	[Address(RVA = "0x1ABF5FC", Offset = "0x1ABB5FC", Length = "0x360")]
	private void _0024caVwFT()
	{
		float time = Time.time;
		if (time < _0024KjgAWu || !rig)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2;
		// not recovered: Unmanaged memory load: [A1DB10]
		float num2 = (_0024KjgAWu = num + 0f);
		Camera main = Camera.main;
		GorillaBodyRig gorillaBodyRig;
		int every;
		object obj5;
		if (!main || Drones._0024TuhcKq)
		{
			gorillaBodyRig = rig;
			every = 1;
		}
		else
		{
			Vector3 position = head.position;
			Transform transform = main.transform;
			Vector3 position2 = transform.position;
			float num3 = num2 - num2;
			float num4 = _0024KjgAWu - _0024KjgAWu;
			object obj2 = default;
			object obj = obj2 - obj2;
			float num5 = (float)obj * (float)obj;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if ((double)num2 > 6.0)
			{
				Transform transform2 = main.transform;
				Vector3 forward = transform2.forward;
				float num6 = num3 * 6f;
				float num7 = num4 * num5;
				float num8 = num6 + num7;
				object obj3 = obj * obj2;
				float num9 = (float)obj3 + num8;
				float num10 = num2;
				// not recovered: Unmanaged memory load: [A1DB10]
				num5 = num10 * 0f;
				float num11 = num9 - num5;
				bool flag = num11 < 0f;
				object obj4 = !flag;
				obj5 = obj4;
				double num12 = num9;
			}
			else
			{
				obj5 = 1;
				double num12 = 6.0;
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v387 @ X0_v31+98]
			object obj8 = 0;
			if ((bool)(UnityEngine.Object)obj8)
			{
				object obj9 = obj6;
				// not recovered: Unmanaged memory load: [v299 @ X0_v37+98]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v309 @ X8_v27+50]
				object obj12 = 0;
				object obj13 = obj12;
				// not recovered: Unmanaged memory load: [3CD4E90]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v468 @ X8_v28+126]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v468 @ X8_v28+126]
				if ((nint)0 == 0)
				{
					goto IL_02f1;
				}
				// not recovered: Unmanaged memory load: [v468 @ X8_v28+90]
				object obj16 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v503 @ X10_v14-8]
					if (0 == (nint)obj14)
					{
						break;
					}
					obj15--;
					obj16 += 16;
					if ((nint)obj15 != 1)
					{
						continue;
					}
					goto IL_02f1;
				}
				object obj17 = obj13 + obj16;
				object obj18 = obj17 + 304;
				goto IL_04cd;
			}
			gorillaBodyRig = rig;
			every = ((obj5 != null) ? 1 : 4);
		}
		goto IL_040c;
		IL_040c:
		gorillaBodyRig.every = every;
		return;
		IL_02f1:
		// not recovered: Method not found @186D9C8
		goto IL_04cd;
		IL_04cd:
		// not recovered: Indirect call: [v538 @ X0_v38] (should have been resolved before IL gen)
		object obj20 = default;
		object obj19 = obj20 - 24;
		bool flag2 = (nint)obj19 < 0;
		bool flag3 = obj19 == null;
		object obj21 = obj20 ^ 0x18;
		object obj22 = obj20 ^ obj19;
		object obj23 = obj21 & obj22;
		bool flag4 = (nint)obj23 < 0;
		gorillaBodyRig = rig;
		bool flag5 = flag2 == flag4;
		object obj24 = !flag5;
		object obj25 = obj24 | flag3;
		object obj26 = ~obj25;
		object obj27 = ((obj26 != null) ? obj5 : ((object)0));
		every = ((obj5 != null) ? 1 : 4);
		object obj28 = obj27 & 1;
		if (obj28 != null)
		{
			every = ((num2 > 1.1164713E+09f) ? 3 : ((!((double)num2 > 30.0)) ? 1 : 2));
		}
		goto IL_040c;
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x1ABF95C", Offset = "0x1ABB95C", Length = "0x18")]
	private void LateUpdate()
	{
		_0024LaiGmj();
		_0024caVwFT();
	}

	[Token(Token = "0x6000564")]
	[Address(RVA = "0x1ABF974", Offset = "0x1ABB974", Length = "0x364")]
	private unsafe void Update()
	{
		if (~(_0024wvutya ? 1u : 0u) != 0)
		{
			return;
		}
		List<_0024NZapJI> list = _0024XBpzPW;
		// not recovered: Unmanaged memory load: [v58 @ X8_v5 (System.Collections.Generic.List`1<RemotePlayer+$NZapJI>)+18]
		if ((nint)0 == 0 || !rig)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		_0024NZapJI obj = _0024jhxczs(deltaTime);
		// not recovered: Method not found @3AE3D60
		object obj2 = default;
		_0024IJKDQn((_0024NZapJI)(&obj2));
		_0024HIItED();
		float num = _0024ZMneaX;
		float num2 = Volume * num;
		// not recovered: Unmanaged memory load: [3CD4980]
		object obj3 = 0;
		float num3 = num2 * voiceBoost;
		float num4 = num3 - 1f;
		bool flag = num4 < 0f;
		bool flag2 = num4 == 0f;
		object obj4 = (double)num3 ^ 1.0;
		object obj5 = num3 ^ num4;
		object obj6 = obj4 & obj5;
		bool flag3 = (nint)obj6 < 0;
		bool flag4 = flag == flag3;
		object obj7 = !flag2;
		object obj8 = flag4 & obj7;
		object obj9 = ~obj8;
		float num5 = ((obj9 != null) ? num3 : 1f);
		object obj10 = obj3;
		// not recovered: Unmanaged memory load: [v234 @ X0_v22+98]
		object obj11 = 0;
		float num6 = num5;
		// not recovered: Unmanaged memory load: [v255 @ X8_v19+4]
		float volume = num6 * 0f;
		_0024PbQjsq.volume = volume;
		float num7 = ((!((double)num3 < 1.0)) ? num3 : 1f);
		_0024vSiGVg._0024TuhcKq = num7;
		if ((bool)_0024ynLMXz)
		{
			VoiceSpeaker voiceSpeaker = _0024ynLMXz;
			float num8 = _0024ZMneaX;
			float num9 = Volume * num8;
			float num10 = num9 - 1f;
			bool flag5 = num10 < 0f;
			bool flag6 = num10 == 0f;
			object obj12 = (double)num9 ^ 1.0;
			object obj13 = num9 ^ num10;
			object obj14 = obj12 & obj13;
			bool flag7 = (nint)obj14 < 0;
			bool flag8 = flag5 == flag7;
			object obj15 = !flag6;
			object obj16 = flag8 & obj15;
			object obj17 = ~obj16;
			float num11 = ((obj17 != null) ? num9 : 1f);
			object obj18 = obj3;
			// not recovered: Unmanaged memory load: [v242 @ X0_v48+98]
			object obj19 = 0;
			float num12 = num11;
			// not recovered: Unmanaged memory load: [v257 @ X8_v28+4]
			float volume2 = num12 * 0f;
			voiceSpeaker._0024TENVPB.volume = volume2;
			float num13 = _0024ZMneaX;
			num7 = Volume * num13;
			if ((double)num7 < 1.0)
			{
				num7 = 1f;
			}
			_0024ynLMXz._0024TuhcKq = num7;
		}
		Camera main = Camera.main;
		Transform transform;
		if ((bool)main)
		{
			Camera main2 = Camera.main;
			transform = main2.transform;
			bool flag9 = (object)transform == null;
			object obj20 = !flag9;
			if (obj20 == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			transform = head;
		}
		Vector3 position = transform.position;
		Vector3 position2 = head.position;
		float num14 = VoiceReverbZone._0024bKbWqv((Vector3)num7);
		float num15 = VoiceReverbZone._0024bKbWqv((Vector3)num7);
		float num16 = num14 - num15;
		bool flag10 = num16 < 0f;
		bool flag11 = num16 == 0f;
		object obj21 = num14 ^ num15;
		object obj22 = num14 ^ num16;
		object obj23 = obj21 & obj22;
		bool flag12 = (nint)obj23 < 0;
		bool flag13 = flag10 == flag12;
		object obj24 = !flag11;
		object obj25 = flag13 & obj24;
		object obj26 = ~obj25;
		float num17 = ((obj26 != null) ? num15 : num14);
		float deltaTime2 = Time.deltaTime;
		float num18 = num17 - _0024wYEiea;
		float num19 = deltaTime2 * reverbSpeed;
		float num20 = deltaTime2 * reverbSpeed;
		float num21 = 0f - num20;
		bool flag14 = num18 < 0f;
		object obj27 = num18 ^ num18;
		object obj28 = num18 & obj27;
		bool flag15 = (nint)obj28 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag16 = flag14 == flag15;
		object obj29 = !flag16;
		object obj30 = ~obj29;
		if (obj30 != null)
		{
			num21 = num19;
		}
		bool flag17 = num18 < num19;
		object obj31 = !flag17;
		float num22 = num18 - num19;
		bool flag18 = num22 == 0f;
		float num23 = _0024wYEiea + num21;
		object obj32 = !flag18;
		object obj33 = obj31 & obj32;
		object obj34 = ~obj33;
		if (obj34 != null)
		{
			num23 = num17;
		}
		_0024wYEiea = num23;
		_0024pJoZaU(num23);
	}

	[Token(Token = "0x6000565")]
	[Address(RVA = "0x1ABEE28", Offset = "0x1ABAE28", Length = "0x2F0")]
	private unsafe static _0024NZapJI _0024KWpNKf(_0024NZapJI _1, _0024NZapJI _2, float _3)
	{
		bool flag = _3 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_3 > 1.0);
			num = _3;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		Quaternion a = default;
		Quaternion b = default;
		Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, _3);
		object obj;
		object obj2 = default;
		float num2 = default;
		if (_3 < 0f)
		{
			// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+34]
			obj = 0;
			// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+34]
			obj2 = 0;
			num2 = 0f;
		}
		else
		{
			// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+34]
			obj = 0;
			float num3 = _3 - 1f;
			bool flag3 = num3 < 0f;
			bool flag4 = num3 == 0f;
			object obj3 = (double)_3 ^ 1.0;
			object obj4 = _3 ^ num3;
			object obj5 = obj3 & obj4;
			bool flag5 = (nint)obj5 < 0;
			bool flag6 = flag3 == flag5;
			object obj6 = !flag4;
			object obj7 = flag6 & obj6;
			object obj8 = ~obj7;
			float num4 = ((obj8 != null) ? _3 : 1f);
			if ((double)_3 > 1.0)
			{
				goto IL_0417;
			}
			// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+34]
			obj2 = 0;
			num2 = num4;
		}
		Quaternion quaternion2 = Quaternion.Internal_Slerp(in a, in b, _3);
		_0024NZapJI result = (_0024NZapJI)Quaternion.Internal_Slerp(in a, in b, _3);
		float num5 = default;
		float num7 = default;
		float num12 = default;
		float num13 = default;
		float num14 = default;
		double num15 = default;
		if (_3 < 0f)
		{
			num5 = _2._0024claHJu;
			float num6 = _2._0024BJQTgK - _1._0024BJQTgK;
			num7 = _1._0024claHJu;
			float num8 = _2._0024IzKbbz - _1._0024IzKbbz;
			float num9 = num6 * 0f;
			float num10 = _2._0024wWZBCl - _1._0024wWZBCl;
			float num11 = num8 * 0f;
			num12 = _1._0024BJQTgK + num9;
			num13 = num10 * 0f;
			num14 = _1._0024IzKbbz + num11;
			num15 = 0.0;
		}
		else
		{
			num5 = _2._0024claHJu;
			float num16 = _2._0024wWZBCl - _1._0024wWZBCl;
			float num17 = _2._0024BJQTgK - _1._0024BJQTgK;
			num7 = _1._0024claHJu;
			float num18 = _3 - 1f;
			bool flag7 = num18 < 0f;
			bool flag8 = num18 == 0f;
			object obj9 = (double)_3 ^ 1.0;
			object obj10 = _3 ^ num18;
			object obj11 = obj9 & obj10;
			bool flag9 = (nint)obj11 < 0;
			float num19 = _2._0024IzKbbz - _1._0024IzKbbz;
			bool flag10 = flag7 == flag9;
			object obj12 = !flag8;
			object obj13 = flag10 & obj12;
			object obj14 = ~obj13;
			float num20 = ((obj14 != null) ? _3 : 1f);
			object obj15 = default;
			float num21 = num17 * (float)obj15;
			float num22 = num20 * num19;
			num13 = num20 * num16;
			num12 = _1._0024BJQTgK + num21;
			num14 = _1._0024IzKbbz + num22;
			bool flag11 = (double)_3 > 1.0;
			num15 = 1.0;
			if (!flag11)
			{
				num15 = _3;
			}
		}
		goto IL_0417;
		IL_0417:
		float num23 = _1._0024wWZBCl + num13;
		object obj16 = obj2 - obj;
		// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+C]
		nint num24 = 0;
		// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+C]
		object obj17 = num24 - 0;
		object obj18 = _2._0024ZGHSUh - _1._0024ZGHSUh;
		_ = _2._0024rXaUgL;
		// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+C]
		_ = 0;
		_ = _1._0024rXaUgL;
		_0024NZapJI obj19 = default;
		((_0024NZapJI*)(nint)obj19)->_0024XOtNck = (Quaternion)_3;
		object obj20 = _2._0024GfDVMU - _1._0024GfDVMU;
		object obj22 = default;
		object obj21 = obj16 * obj22;
		double num25 = (double)obj17 * num;
		_ = _2._0024XOtNck;
		// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+24]
		_ = 0;
		object obj24 = default;
		object obj23 = obj18 * obj24;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+24]
		nint num26 = 0;
		// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+24]
		object obj25 = num26 - 0;
		float num27 = num5 - num7;
		((_0024NZapJI*)(nint)obj19)->_0024DmrRaM = 0f;
		float num28 = (float)obj20 * num2;
		_ = _2._0024xHDuUM;
		// not recovered: Unmanaged memory load: [_2 @ X1 (RemotePlayer+$NZapJI)+24]
		_ = 0;
		object obj26 = obj + obj21;
		// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+C]
		double num29 = 0.0 + num25;
		_ = _1._0024rXaUgL;
		((_0024NZapJI*)(nint)obj19)->_0024wWZBCl = num23;
		Vector3 vector = _1._0024ZGHSUh + obj23;
		double num30 = (double)obj25 * num;
		((_0024NZapJI*)(nint)obj19)->_0024BJQTgK = num12;
		double num31 = (double)num27 * num15;
		((_0024NZapJI*)(nint)obj19)->_0024EtIUmn = _2._0024EtIUmn;
		float num32 = (float)_1._0024GfDVMU + num28;
		_ = 0;
		((_0024NZapJI*)(nint)obj19)->_0024ZGHSUh = vector;
		// not recovered: Unmanaged memory load: [_1 @ X0 (RemotePlayer+$NZapJI)+24]
		double num33 = 0.0 + num30;
		((_0024NZapJI*)(nint)obj19)->_0024xHDuUM = (Quaternion)_3;
		double num34 = (double)num7 + num31;
		((_0024NZapJI*)(nint)obj19)->_0024rXaUgL = (Quaternion)_3;
		_ = 0;
		_ = _1._0024rXaUgL;
		((_0024NZapJI*)(nint)obj19)->_0024GfDVMU = (Vector3)num32;
		((_0024NZapJI*)(nint)obj19)->_0024IzKbbz = num14;
		((_0024NZapJI*)(nint)obj19)->_0024claHJu = (float)num34;
		return result;
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1ABE26C", Offset = "0x1ABA26C", Length = "0x364")]
	private unsafe void _0024IJKDQn(_0024NZapJI _1)
	{
		Transform transform = Vehicles._0024HPmrJd(_1._0024EtIUmn);
		if ((bool)transform)
		{
			Quaternion rotation = transform.rotation;
			Vector3 position = transform.position;
			Quaternion quaternion = default;
			Vector3 vector = quaternion * _1._0024ZGHSUh;
			Vector3 vector2 = (Vector3)(quaternion + quaternion);
			object obj2 = default;
			object obj = obj2 + obj2;
			object obj4 = default;
			object obj3 = obj4 + obj4;
			((_0024NZapJI*)(nint)_1)->_0024ZGHSUh = vector2;
			Vector3 vector3 = quaternion * _1._0024GfDVMU;
			Vector3 vector4 = (Vector3)(quaternion + quaternion);
			object obj5 = obj2 + obj2;
			object obj6 = obj4 + obj4;
			((_0024NZapJI*)(nint)_1)->_0024GfDVMU = vector4;
			Vector3 vector5 = quaternion * _1._0024cXcAKT;
			Vector3 vector6 = (Vector3)(quaternion + quaternion);
			object obj7 = obj2 + obj2;
			object obj8 = obj4 + obj4;
			object obj10 = default;
			object obj9 = _1._0024rXaUgL * obj10;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			((_0024NZapJI*)(nint)_1)->_0024cXcAKT = vector6;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj12 = default;
			object obj11 = _1._0024XOtNck * obj12;
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
			object obj13 = _1._0024xHDuUM * obj10;
			object obj15 = default;
			object obj14 = quaternion * obj15;
			object obj17 = default;
			object obj16 = quaternion * obj17;
			object obj19 = default;
			object obj18 = quaternion * obj19;
			object obj21 = default;
			object obj20 = obj21 * _1._0024rXaUgL;
			object obj22 = obj21 * _1._0024xHDuUM;
			object obj23 = obj9 + obj14;
			object obj24 = obj13 + obj16;
			object obj25 = obj21 * _1._0024XOtNck;
			object obj26 = obj11 + obj18;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
			object obj27 = obj23 + _1._0024XOtNck;
			object obj28 = obj24 + obj19;
			// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
			object obj29 = obj26 + obj21;
			// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
			// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
			Quaternion quaternion2 = (Quaternion)(obj27 - obj20);
			Quaternion quaternion3 = (Quaternion)(obj28 - obj22);
			Quaternion quaternion4 = (Quaternion)(obj29 - obj25);
			((_0024NZapJI*)(nint)_1)->_0024rXaUgL = quaternion2;
			((_0024NZapJI*)(nint)_1)->_0024xHDuUM = quaternion3;
			((_0024NZapJI*)(nint)_1)->_0024XOtNck = quaternion4;
		}
		head.SetPositionAndRotation(_1._0024ZGHSUh, _1._0024rXaUgL);
		leftHand.position = _1._0024GfDVMU;
		rightHand.position = _1._0024cXcAKT;
		leftController.SetPositionAndRotation(_1._0024GfDVMU, _1._0024xHDuUM);
		rightController.SetPositionAndRotation(_1._0024cXcAKT, _1._0024XOtNck);
		GorillaBodyRig gorillaBodyRig = rig;
		gorillaBodyRig.leftGripInput = _1._0024wWZBCl;
		GorillaBodyRig gorillaBodyRig2 = rig;
		gorillaBodyRig2.rightGripInput = _1._0024BJQTgK;
		GorillaBodyRig gorillaBodyRig3 = rig;
		gorillaBodyRig3.leftIndexInput = _1._0024SxCbfA;
		GorillaBodyRig gorillaBodyRig4 = rig;
		gorillaBodyRig4.rightIndexInput = _1._0024IzKbbz;
		GorillaBodyRig gorillaBodyRig5 = rig;
		gorillaBodyRig5.voiceLevel = _1._0024claHJu;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1ABDBD0", Offset = "0x1AB9BD0", Length = "0x1CC")]
	private void _0024pJoZaU(float _1)
	{
		if (!_0024QdOnAW)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5278]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v186 @ X0_v11+98]
		object obj3 = 0;
		Behaviour behaviour;
		bool flag;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (!_0024QdOnAW.enabled)
			{
				return;
			}
			behaviour = _0024QdOnAW;
			flag = false;
		}
		else
		{
			bool flag2 = _1 < 0f;
			double num = 0.0;
			if (!flag2)
			{
				bool flag3 = !((double)_1 > 1.0);
				num = _1;
				if (!flag3)
				{
					num = 1.0;
				}
			}
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			float num2 = _1;
			// not recovered: Unmanaged memory load: [A1DDF0]
			float num3 = num2 * 0f;
			float num4 = _1 - 1f;
			bool flag4 = num4 < 0f;
			bool flag5 = num4 == 0f;
			object obj4 = (double)_1 ^ 1.0;
			object obj5 = _1 ^ num4;
			object obj6 = obj4 & obj5;
			bool flag6 = (nint)obj6 < 0;
			float num5 = num3;
			// not recovered: Unmanaged memory load: [A1D734]
			float room = num5 + 0f;
			bool flag7 = flag4 == flag6;
			object obj7 = !flag5;
			object obj8 = flag7 & obj7;
			object obj9 = ~obj8;
			if (obj9 == null)
			{
				room = 3.2946913E+09f;
			}
			_0024QdOnAW.room = room;
			float num6 = _1 - 1f;
			bool flag8 = num6 < 0f;
			bool flag9 = num6 == 0f;
			object obj10 = (double)_1 ^ 1.0;
			object obj11 = _1 ^ num6;
			object obj12 = obj10 & obj11;
			bool flag10 = (nint)obj12 < 0;
			float num7 = _1;
			// not recovered: Unmanaged memory load: [A1DBF8]
			float num8 = num7 * 0f;
			float num9 = num8;
			// not recovered: Unmanaged memory load: [A1D734]
			float reverbLevel = num9 + 0f;
			bool flag11 = flag8 == flag10;
			object obj13 = !flag9;
			object obj14 = flag11 & obj13;
			object obj15 = ~obj14;
			if (obj15 == null)
			{
				reverbLevel = 3.2795525E+09f;
			}
			_0024QdOnAW.reverbLevel = reverbLevel;
			behaviour = _0024QdOnAW;
			double num10 = num;
			// not recovered: Unmanaged memory load: [A1DFD4]
			double num11 = num10 - 0.0;
			bool flag12 = num11 < 0.0;
			bool flag13 = num11 == 0.0;
			double num12 = num;
			// not recovered: Unmanaged memory load: [A1DFD4]
			object obj16 = num12 ^ 0;
			object obj17 = num ^ num11;
			object obj18 = obj16 & obj17;
			bool flag14 = (nint)obj18 < 0;
			bool flag15 = flag12 == flag14;
			object obj19 = !flag13;
			bool flag16 = (byte)((flag15 & obj19) ? 1 : 0) != 0;
			flag = flag16;
		}
		behaviour.enabled = flag;
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x1ABFCD8", Offset = "0x1ABBCD8", Length = "0xC4")]
	private void OnDestroy()
	{
		if ((bool)_0024PbQjsq)
		{
			_0024PbQjsq.Stop();
		}
		if ((bool)_0024FXORTQ)
		{
			UnityEngine.Object.Destroy(_0024FXORTQ);
		}
		if ((bool)rig)
		{
			GameObject obj = rig.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1ABFD9C", Offset = "0x1ABBD9C", Length = "0x140")]
	public RemotePlayer()
	{
		// not recovered: Unmanaged memory load: [3CD99D0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA010]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj4 = 0;
		object obj5 = this + 40;
		obj5 = obj;
		// not recovered: Method not found @1833880
		Volume = 1f;
		// not recovered: Unmanaged memory load: [A20AA0]
		minVoiceDistance = 0f;
		List<_0024NZapJI> list = new List<_0024NZapJI>();
		object obj6 = this + 120;
		obj6 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1E3F0]
		_0024MkCfmv = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 224;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		object obj9 = this + 296;
		_0024hOZaRG = -1;
		_0024navGjn = (string)obj4;
		_0024sbwwYW = -1;
		// not recovered: Method not found @1833880
		_0024chLipt = 0f;
		base._002Ector();
	}

	[Token(Token = "0x600056A")]
	[Address(RVA = "0x1ABFEDC", Offset = "0x1ABBEDC", Length = "0x68")]
	static RemotePlayer()
	{
		// not recovered: Unmanaged memory load: [3CD4B60]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 3212836864L;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v39 @ X8_v5+98]
		object obj5 = 0;
		_ = 1091567616;
		// not recovered: Unmanaged memory load: [v39 @ X8_v5+98]
		object obj6 = 0;
		_ = 1101004800;
	}
}
