using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(650)]
[Token(Token = "0x200015F")]
public class Blades : MonoBehaviour
{
	[Token(Token = "0x2000160")]
	private enum Mode
	{
		[Token(Token = "0x4000D7D")]
		None,
		[Token(Token = "0x4000D7E")]
		Hip,
		[Token(Token = "0x4000D7F")]
		Held,
		[Token(Token = "0x4000D80")]
		Stuck,
		[Token(Token = "0x4000D81")]
		Loose
	}

	[Token(Token = "0x2000161")]
	private enum Say
	{
		[Token(Token = "0x4000D83")]
		Slash,
		[Token(Token = "0x4000D84")]
		Stab,
		[Token(Token = "0x4000D85")]
		Body,
		[Token(Token = "0x4000D86")]
		Status,
		[Token(Token = "0x4000D87")]
		Take,
		[Token(Token = "0x4000D88")]
		Rip,
		[Token(Token = "0x4000D89")]
		Back,
		[Token(Token = "0x4000D8A")]
		Drop
	}

	[Token(Token = "0x2000162")]
	private class _0024NUARFb
	{
		[Token(Token = "0x4000D8B")]
		[FieldOffset(Offset = "0x10")]
		public string _0024FhUNUQ;

		[Token(Token = "0x4000D8C")]
		[FieldOffset(Offset = "0x18")]
		public Mode _0024RgafhA;

		[Token(Token = "0x4000D8D")]
		[FieldOffset(Offset = "0x20")]
		public string _0024XKlEqu;

		[Token(Token = "0x4000D8E")]
		[FieldOffset(Offset = "0x28")]
		public int _0024bqKxRD;

		[Token(Token = "0x4000D8F")]
		[FieldOffset(Offset = "0x30")]
		public GorillaBodyRig _0024GjEKxJ;

		[Token(Token = "0x4000D90")]
		[FieldOffset(Offset = "0x38")]
		public string _0024KwZDrl;

		[Token(Token = "0x4000D91")]
		[FieldOffset(Offset = "0x40")]
		public int _0024YYSJTw;

		[Token(Token = "0x4000D92")]
		[FieldOffset(Offset = "0x48")]
		public Transform _0024lQxBLT;

		[Token(Token = "0x4000D93")]
		[FieldOffset(Offset = "0x50")]
		public Vector3 _0024OOKYvw;

		[Token(Token = "0x4000D94")]
		[FieldOffset(Offset = "0x5C")]
		public Quaternion _0024pmVsbq;

		[Token(Token = "0x4000D95")]
		[FieldOffset(Offset = "0x70")]
		public GameObject _0024CnccRu;

		[Token(Token = "0x4000D96")]
		[FieldOffset(Offset = "0x78")]
		public Renderer _0024cVJMhK;

		[Token(Token = "0x4000D97")]
		[FieldOffset(Offset = "0x80")]
		public float _0024lnwWgp;

		[Token(Token = "0x4000D98")]
		[FieldOffset(Offset = "0x84")]
		public float _0024pOzHNt;

		[Token(Token = "0x4000D99")]
		[FieldOffset(Offset = "0x88")]
		public Vector3 _0024VKxBZd;

		[Token(Token = "0x4000D9A")]
		[FieldOffset(Offset = "0x94")]
		public Vector3 _0024WXMFSz;

		[Token(Token = "0x4000D9B")]
		[FieldOffset(Offset = "0xA0")]
		public bool _0024AkayYn;

		[Token(Token = "0x4000D9C")]
		[FieldOffset(Offset = "0xA4")]
		public float _0024lZzdRm;

		[Token(Token = "0x4000D9D")]
		[FieldOffset(Offset = "0xA8")]
		public float _0024XZEard;

		[Token(Token = "0x4000D9E")]
		[FieldOffset(Offset = "0xAC")]
		public float _0024wQudbj;

		[Token(Token = "0x4000D9F")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024zcJxEh;

		[Token(Token = "0x4000DA0")]
		[FieldOffset(Offset = "0xB8")]
		public string _0024JupPAd;

		[Token(Token = "0x4000DA1")]
		[FieldOffset(Offset = "0xC0")]
		public bool _0024dxNxKD;

		[Token(Token = "0x4000DA2")]
		[FieldOffset(Offset = "0xC8")]
		public Rigidbody _0024YipiAY;

		[Token(Token = "0x4000DA3")]
		[FieldOffset(Offset = "0xD0")]
		public BoxCollider _0024IjONfG;

		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x198CB50", Offset = "0x1988B50", Length = "0x8")]
		public _0024NUARFb()
		{
		}
	}

	[Token(Token = "0x2000163")]
	private class _0024brVulo
	{
		[Token(Token = "0x4000DA4")]
		[FieldOffset(Offset = "0x10")]
		public GorillaBodyRig _0024lvJxQF;

		[Token(Token = "0x4000DA5")]
		[FieldOffset(Offset = "0x18")]
		public int _0024ImAkVG;

		[Token(Token = "0x4000DA6")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 _0024nHOhZE;

		[Token(Token = "0x4000DA7")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 _0024sRzGFs;

		[Token(Token = "0x4000DA8")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 _0024rgbDsG;

		[Token(Token = "0x4000DA9")]
		[FieldOffset(Offset = "0x40")]
		public float _0024SsrgZs;

		[Token(Token = "0x4000DAA")]
		[FieldOffset(Offset = "0x48")]
		public WarCorpse _0024gENWee;

		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x198CB58", Offset = "0x1988B58", Length = "0x8")]
		public _0024brVulo()
		{
		}
	}

	[Token(Token = "0x2000164")]
	private class _0024GLSEum
	{
		[Token(Token = "0x4000DAB")]
		[FieldOffset(Offset = "0x10")]
		public readonly int[] _0024YwbQAO;

		[Token(Token = "0x4000DAC")]
		[FieldOffset(Offset = "0x18")]
		public readonly Vector3[] _0024MQXyVF;

		[Token(Token = "0x4000DAD")]
		[FieldOffset(Offset = "0x20")]
		public readonly Vector3[] _0024eukTki;

		[Token(Token = "0x4000DAE")]
		[FieldOffset(Offset = "0x28")]
		public float _0024eaBKOx;

		[Token(Token = "0x4000DAF")]
		[FieldOffset(Offset = "0x30")]
		public string _0024FvuQGC;

		[Token(Token = "0x4000DB0")]
		[FieldOffset(Offset = "0x38")]
		public bool _0024VnEnFb;

		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x198CB60", Offset = "0x1988B60", Length = "0xB8")]
		public _0024GLSEum()
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4930]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj3 = this + 16;
			object obj4 = default;
			obj3 = obj4;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj5 = this + 24;
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj7 = this + 32;
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000165")]
	private sealed class _0024RGZnap
	{
		[Token(Token = "0x4000DB1")]
		[FieldOffset(Offset = "0x10")]
		public GorillaBodyRig _0024CMhHmm;

		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x198CC18", Offset = "0x1988C18", Length = "0x8")]
		public _0024RGZnap()
		{
		}

		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0x198CC20", Offset = "0x1988C20", Length = "0x70")]
		internal bool _0024OymCfk(_0024brVulo _1)
		{
			if (_1 != null)
			{
				return _1._0024lvJxQF == _0024CMhHmm;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000166")]
	private sealed class _0024Xozsxy
	{
		[Token(Token = "0x4000DB2")]
		[FieldOffset(Offset = "0x10")]
		public float _0024SYLdbq;

		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0x198CC90", Offset = "0x1988C90", Length = "0x8")]
		public _0024Xozsxy()
		{
		}

		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0x198CC98", Offset = "0x1988C98", Length = "0x2C")]
		internal bool _0024IhRPBK(_0024brVulo _1)
		{
			if (_1 != null)
			{
				float num = _0024SYLdbq - _1._0024SsrgZs;
				float num2 = num;
				// not recovered: Unmanaged memory load: [A1D994]
				float num3 = num2 - 0f;
				bool flag = num3 < 0f;
				bool flag2 = num3 == 0f;
				// not recovered: Unmanaged memory load: [A1D994]
				object obj = num ^ 0;
				object obj2 = num ^ num3;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				return (byte)((flag4 & obj4) ? 1 : 0) != 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000D42")]
	private static Blades _0024rLRQRV;

	[Token(Token = "0x4000D43")]
	public const byte _0024HUJJix = 47;

	[Token(Token = "0x4000D44")]
	public const int _0024QEnoBN = 250;

	[Token(Token = "0x4000D45")]
	[FieldOffset(Offset = "0x20")]
	public GameObject model;

	[Token(Token = "0x4000D46")]
	[FieldOffset(Offset = "0x28")]
	public GunShape shape;

	[Token(Token = "0x4000D47")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip[] swingSounds;

	[Token(Token = "0x4000D48")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip[] hitSounds;

	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] sliceSounds;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] stabSounds;

	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip[] ripSounds;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 hip;

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x64")]
	public Vector3 hipTurn;

	[Token(Token = "0x4000D4E")]
	[FieldOffset(Offset = "0x70")]
	public Vector3 holdTurn;

	[Token(Token = "0x4000D4F")]
	[FieldOffset(Offset = "0x7C")]
	public float hipReach;

	[Token(Token = "0x4000D50")]
	[FieldOffset(Offset = "0x80")]
	public float gripReach;

	[Token(Token = "0x4000D51")]
	[FieldOffset(Offset = "0x84")]
	public float bladeStart;

	[Token(Token = "0x4000D52")]
	[FieldOffset(Offset = "0x88")]
	public float bladeEnd;

	[Token(Token = "0x4000D53")]
	[FieldOffset(Offset = "0x8C")]
	public float slashSpeed;

	[Token(Token = "0x4000D54")]
	[FieldOffset(Offset = "0x90")]
	public float cutSpeed;

	[Token(Token = "0x4000D55")]
	[FieldOffset(Offset = "0x94")]
	public float fullSpeed;

	[Token(Token = "0x4000D56")]
	[FieldOffset(Offset = "0x98")]
	public float stabSpeed;

	[Token(Token = "0x4000D57")]
	[FieldOffset(Offset = "0x9C")]
	public float slashLow;

	[Token(Token = "0x4000D58")]
	[FieldOffset(Offset = "0xA0")]
	public float slashHigh;

	[Token(Token = "0x4000D59")]
	[FieldOffset(Offset = "0xA4")]
	public float stabDamage;

	[Token(Token = "0x4000D5A")]
	[FieldOffset(Offset = "0xA8")]
	public float ripDamage;

	[Token(Token = "0x4000D5B")]
	[FieldOffset(Offset = "0xAC")]
	public float selfRipDamage;

	[Token(Token = "0x4000D5C")]
	[FieldOffset(Offset = "0xB0")]
	public float stuckBleed;

	[Token(Token = "0x4000D5D")]
	[FieldOffset(Offset = "0xB4")]
	public float armBleed;

	[Token(Token = "0x4000D5E")]
	[FieldOffset(Offset = "0xB8")]
	public float armBleedTime;

	[Token(Token = "0x4000D5F")]
	[FieldOffset(Offset = "0xBC")]
	public float bothArmsBleed;

	[Token(Token = "0x4000D60")]
	[FieldOffset(Offset = "0xC0")]
	public float swingSpeed;

	[Token(Token = "0x4000D61")]
	[FieldOffset(Offset = "0xC4")]
	public float severDamage;

	[Token(Token = "0x4000D62")]
	[FieldOffset(Offset = "0xC8")]
	public float stabDepth;

	[Token(Token = "0x4000D63")]
	[FieldOffset(Offset = "0xCC")]
	public float reach;

	[Token(Token = "0x4000D64")]
	[FieldOffset(Offset = "0xD0")]
	public float floorReach;

	[Token(Token = "0x4000D65")]
	[FieldOffset(Offset = "0xD4")]
	public float pullReach;

	[Token(Token = "0x4000D66")]
	[FieldOffset(Offset = "0xD8")]
	public float comeBack;

	[Token(Token = "0x4000D67")]
	[FieldOffset(Offset = "0xE0")]
	private readonly Dictionary<string, _0024NUARFb> _0024LzQUwC;

	[Token(Token = "0x4000D68")]
	[FieldOffset(Offset = "0xE8")]
	private readonly Dictionary<string, _0024GLSEum> _0024LYkqkj;

	[Token(Token = "0x4000D69")]
	[FieldOffset(Offset = "0xF0")]
	private readonly List<_0024brVulo> _0024WJOzDE;

	[Token(Token = "0x4000D6A")]
	[FieldOffset(Offset = "0xF8")]
	private readonly List<_0024brVulo> _0024tBdmgA;

	[Token(Token = "0x4000D6B")]
	[FieldOffset(Offset = "0x100")]
	private readonly Dictionary<UnityEngine.Object, float> _0024TyWGSE;

	[Token(Token = "0x4000D6C")]
	[FieldOffset(Offset = "0x108")]
	private readonly List<string> _0024bIcsRO;

	[Token(Token = "0x4000D6D")]
	[FieldOffset(Offset = "0x110")]
	private readonly byte[] _0024rmuYvm;

	[Token(Token = "0x4000D6E")]
	private static readonly RaycastHit[] _0024hPjZeE;

	[Token(Token = "0x4000D6F")]
	[FieldOffset(Offset = "0x118")]
	private MaterialPropertyBlock _0024YeKBhk;

	[Token(Token = "0x4000D70")]
	[FieldOffset(Offset = "0x120")]
	private float _0024ByBBgR;

	[Token(Token = "0x4000D71")]
	[FieldOffset(Offset = "0x124")]
	private float _0024fVCjSD;

	[Token(Token = "0x4000D72")]
	[FieldOffset(Offset = "0x128")]
	private float _0024iesTdb;

	[Token(Token = "0x4000D73")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024zRzbjN;

	[Token(Token = "0x4000D74")]
	[FieldOffset(Offset = "0x130")]
	private int _0024ybevpS;

	[Token(Token = "0x4000D75")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024hxiOuc;

	[Token(Token = "0x4000D76")]
	[FieldOffset(Offset = "0x135")]
	private bool _0024ihPMkp;

	[Token(Token = "0x4000D77")]
	[FieldOffset(Offset = "0x138")]
	private GorillaBodyRig _0024TdJmZy;

	[CompilerGenerated]
	[Token(Token = "0x4000D78")]
	private static bool _0024AhDRrh;

	[Token(Token = "0x4000D79")]
	private static int _0024lnRWvQ;

	[Token(Token = "0x4000D7A")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024VeyRBt;

	[Token(Token = "0x4000D7B")]
	[FieldOffset(Offset = "0x144")]
	private int _0024jSfytL;

	[Token(Token = "0x1700015C")]
	public static Blades _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x1953B84", Offset = "0x194FB84", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Blades)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x1953BDC", Offset = "0x194FBDC", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700015D")]
	private static string _0024TuhcKq
	{
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x1953C44", Offset = "0x194FC44", Length = "0xFC")]
		get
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
				text = ((PlayerNetwork)obj3)._0024RNniif;
			}
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj4 = 0;
			if (text == null)
			{
				text = (string)obj4;
			}
			return text;
		}
	}

	[Token(Token = "0x1700015E")]
	private static GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x1953D40", Offset = "0x194FD40", Length = "0x10C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			GorillaBodyRig result = null;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v113 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 == null)
				{
					return (GorillaBodyRig)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v89 @ X8_v14+28]
				result = (GorillaBodyRig)0;
			}
			return result;
		}
	}

	[Token(Token = "0x1700015F")]
	public static bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x1954680", Offset = "0x1950680", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x19546D8", Offset = "0x19506D8", Length = "0x60")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000160")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x1954738", Offset = "0x1950738", Length = "0x1D8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X8_v7+10]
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

	[Token(Token = "0x17000161")]
	private bool _0024yOjqiO
	{
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x1954910", Offset = "0x1950910", Length = "0xB8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v7+10]
			object obj4 = 0 & 0x80000000L;
			bool flag = obj4 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				if (Traitors._0024RNniif)
				{
					bool flag2 = !_0024hxiOuc;
					return !flag2;
				}
				return true;
			}
			return false;
		}
	}

	[Token(Token = "0x17000162")]
	private static bool _0024WGppCI
	{
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x19563F0", Offset = "0x19523F0", Length = "0x9C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+14]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+14]
			object obj5 = 0 & 0x80000000L;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD5500]
				object key = 0;
				int num = PlayerPrefs.GetInt((string)key, 1);
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v77 @ X8_v10+14]
				obj4 = 0;
			}
			object obj9 = obj4 - 1;
			return obj9 == null;
		}
		[Token(Token = "0x6000AB0")]
		[Address(RVA = "0x19560C4", Offset = "0x19520C4", Length = "0xCC")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj = 0;
			bool flag = _0024WGppCI;
			if (flag != value)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v62 @ X9_v2+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CD5500]
				object key = 0;
				// not recovered: Unmanaged memory load: [v62 @ X9_v2+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X9_v3+14]
				PlayerPrefs.SetInt((string)key, 0);
				Saves._0024BwxHZw();
			}
		}
	}

	[Token(Token = "0x6000A9F")]
	[Address(RVA = "0x1953E4C", Offset = "0x194FE4C", Length = "0xD0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 280;
		_0024YeKBhk = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000AA0")]
	[Address(RVA = "0x1953F1C", Offset = "0x194FF1C", Length = "0xA0")]
	private static GorillaBodyRig _0024BdHIiW(string _1)
	{
		string text = _0024TuhcKq;
		if (_1 == text)
		{
			return _0024RNniif;
		}
		return WarNet._0024DgHuOq(_1);
	}

	[Token(Token = "0x6000AA1")]
	[Address(RVA = "0x1953FBC", Offset = "0x194FFBC", Length = "0x3F0")]
	private unsafe static string _0024YlChJQ(uint _1)
	{
		string _2 = _0024TuhcKq;
		uint num = Traitors._0024uQCQau(_2);
		object obj = num - _1;
		bool flag = obj == null;
		bool flag2 = num != _1;
		if (!flag2)
		{
			return _0024TuhcKq;
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v192 @ X0_v10+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		bool flag3 = (UnityEngine.Object)obj4;
		bool flag4 = !flag3;
		string result = null;
		object obj6;
		if (!flag4)
		{
			bool flag5 = obj4 == null;
			obj6 = 0;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [v197 @ X21_v5 (UnityEngine.Object)+50]
				UnityEngine.Object obj7 = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [v197 @ X21_v5 (UnityEngine.Object)+50]
				bool flag6 = (nint)0 == 0;
				obj6 = 0;
				if (!flag6)
				{
					nint num2 = (nint)obj7;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v292 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+126]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v292 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+126]
					if ((nint)0 == 0)
					{
						goto IL_01fe;
					}
					// not recovered: Unmanaged memory load: [v292 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+90]
					object obj10 = (nint)0 + (nint)8;
					bool flag7 = flag2;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v339 @ X10_v38-8]
						obj = 0 - obj8;
						// not recovered: Unmanaged memory load: [v339 @ X10_v38-8]
						if (0 == (nint)obj8)
						{
							break;
						}
						obj9--;
						obj = obj9 - 1;
						flag = obj == null;
						obj8 = obj10 + 16;
						flag2 = (nint)obj9 != 1;
						obj10 = obj8;
						flag7 = flag2;
						if (flag2)
						{
							continue;
						}
						goto IL_01fe;
					}
					object obj11 = num2 + obj10;
					object obj12 = obj11 + 304;
					obj8 = obj10;
					flag2 = flag7;
					goto IL_0803;
				}
			}
			goto IL_05c8;
		}
		goto IL_077c;
		IL_09b5:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_05c8:
		NullReferenceException ex = new NullReferenceException();
		object obj13 = default;
		OutOfMemoryException ex3 = default;
		NullReferenceException ex2;
		if ((nint)obj6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
		}
		else
		{
			bool flag8 = (nint)obj6 != 1;
			ex2 = ex;
			if (flag8)
			{
				goto IL_09b5;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex3 = (OutOfMemoryException)obj14;
		}
		goto IL_0666;
		IL_056b:
		// not recovered: Unmanaged memory load: [v505 @ X20_v14 (UnityEngine.Object)+20]
		result = (string)0;
		object obj16 = default;
		object obj15 = (object)(&obj16);
		ex3 = null;
		obj13 = 0;
		goto IL_0990;
		IL_0666:
		result = null;
		goto IL_0990;
		IL_0560:
		throw new NullReferenceException();
		IL_0a38:
		bool flag9 = ex3 == null;
		object obj17 = !flag9;
		if (obj17 == null)
		{
			bool flag10 = obj13 == null;
			object obj18 = !flag10;
			OutOfMemoryException ex4 = ex3;
			if (obj18 == null)
			{
				goto IL_077c;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex2 = ex5;
		goto IL_09b5;
		IL_0990:
		object obj19 = obj15;
		if (obj15 != null)
		{
			object obj20 = obj19;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj21 = 0;
			// not recovered: Unmanaged memory load: [v623 @ X8_v16+126]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v623 @ X8_v16+126]
			if ((nint)0 == 0)
			{
				goto IL_0714;
			}
			// not recovered: Unmanaged memory load: [v623 @ X8_v16+90]
			object obj23 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v692 @ X10_v12-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj22--;
				obj23 += 16;
				if ((nint)obj22 != 1)
				{
					continue;
				}
				goto IL_0714;
			}
			object obj24 = obj20 + obj23;
			object obj25 = obj24 + 304;
			goto IL_09fc;
		}
		goto IL_0a38;
		IL_077c:
		return result;
		IL_01fe:
		// not recovered: Method not found @186D9C8
		object obj26 = 0;
		goto IL_0803;
		IL_0803:
		// not recovered: Unmanaged memory load: [v387 @ X0_v43+8]
		obj6 = 0;
		// not recovered: Indirect call: [v387 @ X0_v43] (should have been resolved before IL gen)
		UnityEngine.Object obj27 = default;
		if ((object)obj27 == null)
		{
			goto IL_0560;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj29 = 0;
		object obj30 = obj26;
		UnityEngine.Object obj31 = obj27;
		UnityEngine.Object obj36 = default;
		object obj40 = default;
		while (true)
		{
			nint num3 = (nint)obj31;
			// not recovered: Unmanaged memory load: [v472 @ X8_v31 (Il2CppClass<UnityEngine.Object>)+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v472 @ X8_v31 (Il2CppClass<UnityEngine.Object>)+126]
			if ((nint)0 == 0)
			{
				goto IL_030e;
			}
			// not recovered: Unmanaged memory load: [v472 @ X8_v31 (Il2CppClass<UnityEngine.Object>)+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag11 = flag2;
			object obj8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v603 @ X10_v33-8]
				obj = 0 - obj28;
				// not recovered: Unmanaged memory load: [v603 @ X10_v33-8]
				if (0 == (nint)obj28)
				{
					break;
				}
				obj32--;
				obj = obj32 - 1;
				flag = obj == null;
				obj8 = obj33 + 16;
				flag2 = (nint)obj32 != 1;
				obj33 = obj8;
				flag11 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_030e;
			}
			object obj34 = num3 + obj33;
			object obj35 = obj34 + 304;
			obj26 = obj30;
			obj8 = obj33;
			flag2 = flag11;
			goto IL_087b;
			IL_044b:
			// not recovered: Method not found @186D9C8
			obj26 = 0;
			goto IL_0916;
			IL_05a4:
			NullReferenceException ex6 = new NullReferenceException();
			obj15 = (object)(&obj16);
			ex3 = null;
			obj13 = 0;
			goto IL_05c8;
			IL_0916:
			// not recovered: Indirect call: [v789 @ X0_v56] (should have been resolved before IL gen)
			bool flag12 = obj36;
			bool flag13 = !flag12;
			object obj37 = 0;
			UnityEngine.Object obj7;
			if (!flag13)
			{
				bool flag14 = (object)obj36 == null;
				obj6 = 0;
				if (flag14)
				{
					goto IL_05a4;
				}
				// not recovered: Unmanaged memory load: [v793 @ X0_v58 (UnityEngine.Object)+20]
				uint num4 = Traitors._0024uQCQau((string)0);
				obj = num4 - _1;
				flag = num4 == _1;
				obj37 = 0;
				obj6 = 0;
				obj7 = obj36;
				if (flag)
				{
					goto IL_056b;
				}
			}
			bool flag15 = (object)obj27 == null;
			object obj38 = !flag15;
			obj6 = obj37;
			obj7 = obj27;
			obj30 = obj26;
			obj31 = obj27;
			if (obj38 != null)
			{
				continue;
			}
			goto IL_0560;
			IL_030e:
			// not recovered: Method not found @186D9C8
			obj26 = 0;
			goto IL_087b;
			IL_087b:
			// not recovered: Unmanaged memory load: [v653 @ X0_v50+8]
			obj6 = 0;
			// not recovered: Indirect call: [v653 @ X0_v50] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			bool flag16 = obj39 == null;
			obj15 = (object)(&obj16);
			ex3 = null;
			obj13 = 0;
			if (flag16)
			{
				break;
			}
			if ((object)obj27 != null)
			{
				nint num5 = (nint)obj27;
				// not recovered: Unmanaged memory load: [v712 @ X8_v35 (Il2CppClass<UnityEngine.Object>)+126]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v712 @ X8_v35 (Il2CppClass<UnityEngine.Object>)+126]
				if ((nint)0 == 0)
				{
					goto IL_044b;
				}
				// not recovered: Unmanaged memory load: [v712 @ X8_v35 (Il2CppClass<UnityEngine.Object>)+90]
				object obj42 = (nint)0 + (nint)8;
				bool flag17 = flag2;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v766 @ X10_v28-8]
					obj = 0 - obj29;
					// not recovered: Unmanaged memory load: [v766 @ X10_v28-8]
					if (0 == (nint)obj29)
					{
						break;
					}
					obj41--;
					obj = obj41 - 1;
					flag = obj == null;
					obj8 = obj42 + 16;
					flag2 = (nint)obj41 != 1;
					obj42 = obj8;
					flag17 = flag2;
					if (flag2)
					{
						continue;
					}
					goto IL_044b;
				}
				object obj43 = num5 + obj42;
				object obj44 = obj43 + 304;
				obj8 = obj42;
				flag2 = flag17;
				goto IL_0916;
			}
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_05a4;
		}
		goto IL_0666;
		IL_09fc:
		// not recovered: Unmanaged memory load: [v721 @ X0_v28+8]
		obj6 = 0;
		// not recovered: Indirect call: [v721 @ X0_v28] (should have been resolved before IL gen)
		goto IL_0a38;
		IL_0714:
		// not recovered: Method not found @186D9C8
		obj26 = 0;
		goto IL_09fc;
	}

	[Token(Token = "0x6000AA2")]
	[Address(RVA = "0x19543AC", Offset = "0x19503AC", Length = "0xE0")]
	private _0024NUARFb _0024MUlESL(string _1)
	{
		_0024NUARFb obj4 = default;
		if (_0024LzQUwC != null)
		{
			// not recovered: Unmanaged memory load: [3CD54A8]
			object obj = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				goto IL_00e8;
			}
			// not recovered: Unmanaged memory load: [3CD54B8]
			object obj3 = 0;
			obj4 = new _0024NUARFb();
			if (obj4 != null)
			{
				object obj5 = obj4 + 16;
				obj5 = _1;
				// not recovered: Method not found @1833880
				if (_0024LzQUwC != null)
				{
					((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj4;
					goto IL_00e8;
				}
			}
		}
		return (_0024NUARFb)(object)new NullReferenceException();
		IL_00e8:
		return obj4;
	}

	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0x195448C", Offset = "0x195048C", Length = "0xCC")]
	private _0024GLSEum _0024trfycI(string _1)
	{
		if (_0024LYkqkj != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LYkqkj).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj = !flag2;
			_0024GLSEum obj3 = default;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD54D0]
				object obj2 = 0;
				obj3 = new _0024GLSEum();
				if (_0024LYkqkj == null)
				{
					goto IL_00a1;
				}
				((Dictionary<System.__Canon, System.__Canon>)(object)_0024LYkqkj)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj3;
			}
			return obj3;
		}
		goto IL_00a1;
		IL_00a1:
		return (_0024GLSEum)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0x1954558", Offset = "0x1950558", Length = "0x128")]
	public GameObject _0024gBGSlK()
	{
		// not recovered: Unmanaged memory load: [3CD5098]
		object obj = 0;
		// not recovered: Method not found @1F3ACEC
		UnityEngine.Object obj2 = default;
		if ((object)obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD54D8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD5068]
			object obj4 = 0;
			obj2.name = (string)obj3;
			// not recovered: Method not found @1E8B618
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_017d;
				}
				object obj7 = obj5 + 32;
				object obj8 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v70 @ X22_v5+v119 @ X21_v7*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v70 @ X22_v5+v119 @ X21_v7*8]
						GameObject gameObject = ((Component)0).gameObject;
						if ((object)gameObject != null)
						{
							gameObject.layer = 2;
							// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
							obj6 = 0;
							obj8++;
							object obj10 = obj8;
							// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
							if ((nint)obj10 < 0)
							{
								continue;
							}
							goto IL_017d;
						}
					}
					goto IL_0182;
				}
				goto IL_0190;
			}
		}
		goto IL_0182;
		IL_0182:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0190;
		IL_017d:
		return (GameObject)obj2;
		IL_0190:
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AA9")]
	[Address(RVA = "0x19549C8", Offset = "0x19509C8", Length = "0x14C")]
	public static void _0024eRvvQr(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			_ = 1;
			string _2 = _0024TuhcKq;
			_0024NUARFb obj4 = ((Blades)obj3)._0024MUlESL(_2);
			((Blades)(object)obj4)._0024iNCiJz(obj4);
			((Blades)obj3)._0024psTQqb(true, 0);
			bool flag = _1 < 0;
			bool flag2 = _1 == 0;
			int num = _1 ^ _1;
			int num2 = _1 & num;
			bool flag3 = num2 < 0;
			bool flag4 = flag == flag3;
			object obj5 = !flag2;
			int _3 = ((flag4 & obj5) ? 1 : 0);
			// not recovered: Unmanaged memory load: [A1DF3C]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [A1D99C]
			GunHands._0024HuNPDX(_3, num3, 0f);
		}
	}

	[Token(Token = "0x6000AAA")]
	[Address(RVA = "0x1954B14", Offset = "0x1950B14", Length = "0x64")]
	private void _0024iNCiJz(_0024NUARFb _1)
	{
		_1._0024RgafhA = Mode.Hip;
		object obj = _1 + 32;
		obj = 0;
		// not recovered: Method not found @1833880
		object obj2 = _1 + 56;
		obj2 = 0;
		// not recovered: Method not found @1833880
		object obj3 = _1 + 48;
		obj3 = 0;
		// not recovered: Method not found @1833880
		object obj4 = _1 + 72;
		obj4 = 0;
		// not recovered: Method not found @1833880
		_ = 0;
	}

	[Token(Token = "0x6000AAB")]
	[Address(RVA = "0x1954FC0", Offset = "0x1950FC0", Length = "0x150")]
	public static bool _0024kZiQZQ(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return false;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v144 @ X0_v14+98]
		object obj5 = 0;
		string _2 = _0024TuhcKq;
		if (obj5 != null)
		{
			_0024GLSEum obj6 = ((Blades)obj5)._0024trfycI(_2);
			if (obj6 != null)
			{
				int[] array = obj6._0024YwbQAO;
				if (obj6._0024YwbQAO != null)
				{
					bool flag = array.Length < _1;
					object obj7 = !flag;
					object obj8 = array.Length - _1;
					bool flag2 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag2;
					if (obj10 == null)
					{
						object obj11 = obj6._0024YwbQAO + _1;
						// not recovered: Unmanaged memory load: [v204 @ X8_v16+20]
						bool flag3 = (nint)0 < (nint)0;
						// not recovered: Unmanaged memory load: [v204 @ X8_v16+20]
						bool flag4 = (nint)0 == 0;
						// not recovered: Unmanaged memory load: [v204 @ X8_v16+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v204 @ X8_v16+20]
						object obj12 = num ^ 0;
						// not recovered: Unmanaged memory load: [v204 @ X8_v16+20]
						object obj13 = 0 & obj12;
						bool flag5 = (nint)obj13 < 0;
						bool flag6 = flag3 == flag5;
						object obj14 = !flag4;
						return (byte)((flag6 & obj14) ? 1 : 0) != 0;
					}
					goto IL_01d3;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01d3;
		IL_01d3:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000AAC")]
	[Address(RVA = "0x1955110", Offset = "0x1951110", Length = "0xE4")]
	private static Vector3 _0024wygwer(Transform _1, float _2, Vector3 _3)
	{
		Vector3 vector = GunHands._0024HBTQUV(_1);
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(_2 * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		return quaternion * _3;
	}

	[Token(Token = "0x6000AAD")]
	[Address(RVA = "0x19551F4", Offset = "0x19511F4", Length = "0x750")]
	public unsafe static bool _0024yqzeca(GunHands._0024ZSYPRu _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		_0024NUARFb obj = (_0024NUARFb)0;
		nint num = (nint)obj;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X0_v6 (Il2CppClass<Blades+$NUARFb>)+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v122 @ X0_v10+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		_0024NUARFb obj8;
		object obj16 = default;
		NullReferenceException ex = default;
		object obj19;
		NullReferenceException ex4;
		string text;
		if ((bool)(UnityEngine.Object)obj3)
		{
			bool flag = obj3 == null;
			_0024NUARFb obj9 = default;
			obj8 = obj9;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			float num2 = _2;
			text = null;
			if (flag)
			{
				goto IL_0d33;
			}
			// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+20]
			if ((bool)(UnityEngine.Object)0)
			{
				if ((bool)(UnityEngine.Object)obj6)
				{
					bool flag2 = obj6 == null;
					obj8 = obj9;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					num2 = _2;
					text = null;
					if (flag2)
					{
						goto IL_0d33;
					}
					// not recovered: Unmanaged memory load: [v265 @ X21_v7 (UnityEngine.Object)+E0]
					bool flag3 = (nint)0 == 0;
					object obj10 = !flag3;
					if (obj10 != null)
					{
						goto IL_0152;
					}
				}
				nint num3 = (nint)obj;
				// not recovered: Unmanaged memory load: [v237 @ X0_v111 (Il2CppClass<Blades+$NUARFb>)+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v719 @ X8_v48+10]
				if ((nint)0 == 0)
				{
					// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+E0]
					bool flag4 = (nint)0 == 0;
					obj8 = obj9;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					num2 = _2;
					text = null;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CD54E8]
						object obj12 = 0;
						text = (string)obj12;
						// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+E0]
						Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
						bool flag5 = values == null;
						obj8 = obj9;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
						num2 = _2;
						if (!flag5)
						{
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
							double num4 = 1.0;
							_0024NUARFb obj13 = null;
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
							while (true)
							{
								num2 = (float)num4;
								double num9;
								while (enumerator.MoveNext())
								{
									float num6;
									object obj18;
									object obj17;
									float _3;
									float num7;
									if (obj9 != null)
									{
										if (!obj9._0024CnccRu)
										{
											continue;
										}
										bool flag6 = (object)obj9._0024CnccRu == null;
										text = null;
										if (!flag6)
										{
											if (!obj9._0024CnccRu.activeInHierarchy)
											{
												continue;
											}
											bool flag7 = obj9._0024RgafhA == Mode.Loose;
											text = null;
											if (flag7)
											{
												goto IL_0501;
											}
											if (obj9._0024RgafhA != Mode.Stuck)
											{
												continue;
											}
											string text2 = _0024TuhcKq;
											object obj15;
											string text3;
											object obj14;
											if (obj9._0024KwZDrl == text2)
											{
												GorillaBodyRig gorillaBodyRig = _0024RNniif;
												bool flag8 = obj9._0024GjEKxJ == gorillaBodyRig;
												bool flag9 = obj9._0024RgafhA == Mode.Loose;
												obj14 = 0;
												text = (string)(object)gorillaBodyRig;
												if (flag9)
												{
													goto IL_0501;
												}
												bool flag10 = !flag8;
												obj15 = 0;
												text3 = (string)(object)gorillaBodyRig;
												if (!flag10)
												{
													bool flag11 = _1 == null;
													obj14 = 0;
													obj8 = null;
													obj16 = 0;
													enumerator = enumerator3;
													ex = (NullReferenceException)(&enumerator);
													text = (string)(object)gorillaBodyRig;
													obj = obj13;
													if (flag11)
													{
														goto IL_0d6c;
													}
													// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
													obj17 = 0;
													// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+88]
													float num5 = 0f;
													// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+C8]
													_3 = num5 - 0f;
													Vector3 _4 = _1._0024qEJIHU;
													// not recovered: Unmanaged memory load: [A1D87C]
													num6 = _0024kMJhRQ(obj9, _4, 0f, _3);
													// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+D4]
													obj18 = 0;
													// not recovered: Unmanaged memory load: [A1D87C]
													num7 = 0f;
													obj14 = 0;
													goto IL_0ef3;
												}
											}
											else
											{
												bool flag12 = obj9._0024RgafhA != Mode.Loose;
												obj14 = 0;
												text = text2;
												obj15 = 0;
												text3 = text2;
												if (!flag12)
												{
													goto IL_0501;
												}
											}
											bool flag13 = _1 == null;
											obj14 = obj15;
											obj8 = null;
											obj16 = 0;
											enumerator = enumerator3;
											ex = (NullReferenceException)(&enumerator);
											text = text3;
											obj = obj13;
											if (flag13)
											{
												goto IL_0d5e;
											}
											// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
											obj17 = 0;
											Vector3 _5 = _1._0024qEJIHU;
											// not recovered: Unmanaged memory load: [A1DA08]
											nint num8 = 0;
											// not recovered: Unmanaged memory load: [A1DA08]
											num6 = _0024kMJhRQ(obj9, _5, num8, 0f);
											// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+80]
											obj18 = 0;
											// not recovered: Unmanaged memory load: [A1DA08]
											num7 = 0f;
											// not recovered: Unmanaged memory load: [A1DA08]
											_3 = 0f;
											obj14 = obj15;
											goto IL_0ef3;
										}
									}
									else
									{
										NullReferenceException ex2 = new NullReferenceException();
										text = null;
									}
									NullReferenceException ex3 = new NullReferenceException();
									obj8 = null;
									obj16 = 0;
									enumerator = enumerator3;
									ex = (NullReferenceException)(&enumerator);
									obj = obj13;
									goto IL_0d33;
									IL_0ef3:
									num9 = (double)num6 / (double)obj18;
									bool flag14 = !(num9 < num4);
									num2 = (float)num9;
									if (!flag14)
									{
										goto IL_05b8;
									}
									continue;
									IL_0501:
									bool flag15 = _1 == null;
									obj8 = null;
									obj16 = 0;
									enumerator = enumerator3;
									ex = (NullReferenceException)(&enumerator);
									obj = obj13;
									if (flag15)
									{
										goto IL_0d41;
									}
									// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
									obj17 = 0;
									// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+88]
									_3 = 0f;
									Vector3 _6 = _1._0024qEJIHU;
									// not recovered: Unmanaged memory load: [A1D87C]
									nint num10 = 0;
									// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+88]
									num6 = _0024kMJhRQ(obj9, _6, num10, 0f);
									// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+D0]
									obj18 = 0;
									// not recovered: Unmanaged memory load: [A1D87C]
									num7 = 0f;
									goto IL_0ef3;
								}
								break;
								IL_05b8:
								num4 = num9;
								obj13 = obj9;
							}
							// not recovered: Method not found @27B0764
							obj8 = null;
							obj16 = 0;
							enumerator = enumerator3;
							obj19 = 13;
							ex = (NullReferenceException)(&enumerator);
							text = null;
							ex4 = (NullReferenceException)(&enumerator);
							obj = obj13;
							goto IL_0fdc;
						}
					}
					goto IL_0d33;
				}
			}
		}
		goto IL_0152;
		IL_0d4f:
		// not recovered: Method not found @186C100
		goto IL_0d5e;
		IL_0f36:
		_0024NUARFb obj20;
		return (byte)(obj20 & 1) != 0;
		IL_0d33:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0d41;
		IL_0fb9:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0d5e:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0d6c;
		IL_0152:
		obj20 = null;
		goto IL_0f36;
		IL_0d41:
		ex4 = new NullReferenceException();
		goto IL_0d4f;
		IL_0d6c:
		NullReferenceException ex7 = new NullReferenceException();
		object obj21;
		NullReferenceException ex8;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = (_0024NUARFb)1;
			obj21 = obj16;
		}
		else
		{
			bool flag16 = (nint)text != 1;
			ex8 = ex7;
			if (flag16)
			{
				goto IL_0fb9;
			}
			// not recovered: Method not found @3AE3D70
			object obj22 = default;
			obj21 = obj22;
			// not recovered: Method not found @3AE3D80
			obj16 = obj22;
		}
		// not recovered: Method not found @27B0764
		bool flag17 = obj21 == null;
		object obj23 = !flag17;
		if (obj23 == null)
		{
			obj19 = 0;
			text = null;
			ex4 = ex;
			goto IL_0fdc;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		text = null;
		ex8 = (NullReferenceException)(object)ex9;
		goto IL_0fb9;
		IL_0cdd:
		obj20 = (_0024NUARFb)1;
		goto IL_0f36;
		IL_0cb8:
		((Blades)obj3)._0024iyqmxv(Say.Take, obj._0024FhUNUQ, (byte)_1._0024hlTGix);
		goto IL_0cdd;
		IL_0fdc:
		bool flag18 = obj8 == null;
		object obj24 = !flag18;
		if (obj24 == null)
		{
			if ((nint)obj19 != 13)
			{
				bool flag19 = obj19 == null;
				object obj25 = !flag19;
				obj20 = obj8;
				if (obj25 != null)
				{
					goto IL_0f36;
				}
			}
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD54F8]
				object _7 = 0;
				AudioClip audioClip = _0024JmxsHp._0024syCyPo((string)_7);
				bool flag20 = _1 == null;
				text = null;
				if (!flag20)
				{
					// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+108]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [A1D960]
					float num7 = 0f;
					Vector3 _8 = _1._0024qEJIHU;
					// not recovered: Unmanaged memory load: [A1D960]
					((Blades)(object)audioClip)._0024uAINSi(audioClip, _8, 0f);
					if (obj._0024RgafhA == Mode.Loose)
					{
						((Blades)obj3)._0024zHJyyW(obj, _1);
						string text4 = _0024TuhcKq;
						bool flag21 = obj._0024FhUNUQ != text4;
						bool flag22 = !flag21;
						object obj26 = !flag22;
						if (obj26 != null)
						{
							goto IL_0cb8;
						}
					}
					else
					{
						string text5 = _0024TuhcKq;
						object obj27;
						if (obj._0024KwZDrl == text5)
						{
							GorillaBodyRig gorillaBodyRig2 = _0024RNniif;
							bool flag23 = obj._0024GjEKxJ == gorillaBodyRig2;
							obj27 = (flag23 ? 1 : 0) ^ 1;
						}
						else
						{
							obj27 = 1;
						}
						string text6 = _0024TuhcKq;
						bool flag24 = obj._0024FhUNUQ == text6;
						object obj28 = obj27 & 1;
						if (obj28 != null)
						{
							if (!obj._0024GjEKxJ || string.IsNullOrEmpty(obj._0024KwZDrl))
							{
								((Blades)obj3)._0024Zybrvz(obj, 1f);
							}
							else
							{
								((Blades)obj3)._0024blHoAi(obj);
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DD40]
							float num2 = 0f;
							_0024NUARFb _9 = obj;
							// not recovered: Unmanaged memory load: [A1DD40]
							((Blades)obj3)._0024Zybrvz(_9, 0f);
							_0024WGppCI = false;
							if ((bool)obj7)
							{
								string text7 = _0024TuhcKq;
								bool flag25 = obj._0024FhUNUQ == text7;
								bool flag26 = !flag25;
								object obj29 = !flag26;
								text = null;
								if (obj29 == null)
								{
									text = obj._0024FhUNUQ;
								}
								bool flag27 = (object)obj7 == null;
								object obj14 = 0;
								if (flag27)
								{
									goto IL_0d33;
								}
								UnityEngine.Object obj30 = obj7;
								string _10 = text;
								// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+AC]
								((WarNet)obj30)._0024OFuLbj(_10, 0f);
							}
						}
						((Blades)obj3)._0024zHJyyW(obj, _1);
						bool flag28 = !flag24;
						object obj31 = !flag28;
						if (obj31 == null)
						{
							goto IL_0cb8;
						}
					}
					goto IL_0cdd;
				}
			}
			else
			{
				string text8 = _0024TuhcKq;
				_0024NUARFb obj32 = ((Blades)obj3)._0024MUlESL(text8);
				bool flag29 = obj32 == null;
				text = text8;
				if (!flag29)
				{
					if (obj32._0024RgafhA == Mode.Hip && ((Blades)obj3)._0024yOjqiO)
					{
						bool flag30 = Vehicles._0024RDPaOs;
						bool flag31 = !flag30;
						object obj33 = !flag31;
						if (obj33 == null)
						{
							Camera main = Camera.main;
							if ((bool)main)
							{
								bool flag32 = _1 == null;
								obj7 = (UnityEngine.Object)(object)obj32;
								text = null;
								if (!flag32)
								{
									Camera main2 = Camera.main;
									bool flag33 = (object)main2 == null;
									obj7 = (UnityEngine.Object)(object)obj32;
									text = null;
									if (!flag33)
									{
										Transform _11 = main2.transform;
										// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+58]
										Vector3 vector = _0024wygwer(_11, _2, (Vector3)0);
										// not recovered: Method not found @1963D4C
										Vector3 vector2 = _1._0024qEJIHU;
										// not recovered: Unmanaged memory load: [v94 @ X20_v3 (UnityEngine.Object)+7C]
										if (vector2 > (object)0)
										{
											goto IL_0152;
										}
										((Blades)obj3)._0024zHJyyW(obj32, _1);
										// not recovered: Unmanaged memory load: [3CD54F8]
										object _12 = 0;
										AudioClip audioClip2 = _0024JmxsHp._0024syCyPo((string)_12);
										Vector3 _13 = _1._0024qEJIHU;
										// not recovered: Unmanaged memory load: [A1D960]
										((Blades)(object)audioClip2)._0024uAINSi(audioClip2, _13, 0f);
										goto IL_0cdd;
									}
								}
								goto IL_0d33;
							}
						}
					}
					goto IL_0152;
				}
			}
			goto IL_0d33;
		}
		goto IL_0d4f;
	}

	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0x1955944", Offset = "0x1951944", Length = "0x160")]
	private static float _0024kMJhRQ(_0024NUARFb _1, Vector3 _2, float _3, float _4)
	{
		Transform transform = _1._0024CnccRu.transform;
		Vector3 position = transform.position;
		object obj = _2 - _2;
		object obj3 = default;
		object obj2 = obj3 - obj3;
		object obj5 = default;
		object obj4 = obj5 - obj5;
		Vector3 forward = transform.forward;
		object obj6 = obj * _2;
		object obj7 = obj2 * obj3;
		object obj8 = obj6 + obj7;
		object obj9 = obj4 * obj5;
		float num = (float)obj9 + (float)obj8;
		bool flag = num < _3;
		float num2 = _3;
		if (!flag)
		{
			bool flag2 = !(num > _4);
			num2 = num;
			if (!flag2)
			{
				num2 = _4;
			}
		}
		Vector3 position2 = transform.position;
		Vector3 forward2 = transform.forward;
		float num3 = num2 * (float)obj9;
		float num4 = num2 * num;
		float num5 = num2 * (float)obj5;
		float num6 = (float)obj9 + num3;
		float num7 = num + num4;
		float num8 = (float)obj5 + num5;
		float num9 = (float)_2 - num7;
		float num10 = (float)obj3 - num6;
		float num11 = (float)obj5 - num8;
		float num12 = num9 * num9;
		float num13 = num10 * num10;
		float num14 = num12 + num13;
		float num15 = num11 * num11;
		float result = num15 + num14;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		return result;
	}

	[Token(Token = "0x6000AB1")]
	[Address(RVA = "0x195648C", Offset = "0x195248C", Length = "0x2F8")]
	public unsafe static bool _0024TJWXmT(out Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v46 @ X8_v5+98]
		object obj4 = 0;
		_1.x = (float)obj4;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
		_1.z = 0f;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj6 = 0;
		if (!(UnityEngine.Object)obj6 || !_0024WGppCI)
		{
			goto IL_036e;
		}
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v257 @ X0_v16+98]
		object obj8 = 0;
		object obj9 = obj8;
		bool flag = obj8 == null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)obj4;
		object obj10 = 0;
		bool flag4;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		object obj12 = default;
		object obj14;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v260 @ X8_v18+E0]
			bool flag2 = (nint)0 == 0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)obj4;
			obj10 = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD54E8]
				object obj11 = 0;
				obj10 = obj11;
				// not recovered: Unmanaged memory load: [v260 @ X8_v18+E0]
				Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
				bool flag3 = values == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)obj4;
				if (!flag3)
				{
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
					while (true)
					{
						flag4 = enumerator3.MoveNext();
						if (!flag4)
						{
							break;
						}
						if (obj12 != null)
						{
							// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+18]
							if ((nint)0 != 3)
							{
								continue;
							}
							string text = _0024TuhcKq;
							// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+38]
							bool flag5 = (string)0 != text;
							bool flag6 = !flag5;
							object obj13 = !flag6;
							obj14 = 0;
							if (obj13 != null)
							{
								continue;
							}
							GorillaBodyRig gorillaBodyRig = _0024RNniif;
							// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+30]
							bool flag7 = (UnityEngine.Object)0 != gorillaBodyRig;
							bool flag8 = !flag7;
							object obj15 = !flag8;
							obj14 = 0;
							if (obj15 != null)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+70]
							bool flag9 = (UnityEngine.Object)0;
							bool flag10 = !flag9;
							obj14 = 0;
							if (flag10)
							{
								continue;
							}
							goto IL_0239;
						}
						goto IL_037c;
					}
					goto IL_055a;
				}
			}
		}
		goto IL_03b5;
		IL_05c2:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0342:
		if (obj12 != null)
		{
			// not recovered: Method not found @186C100
			goto IL_036e;
		}
		goto IL_05bd;
		IL_055a:
		// not recovered: Method not found @27B0764
		obj12 = 0;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = default;
		enumerator = enumerator4;
		object obj16 = 0;
		object obj17 = (object)(&enumerator3);
		bool result2 = flag4;
		goto IL_0342;
		IL_0239:
		// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+70]
		bool flag11 = (nint)0 == 0;
		obj14 = 0;
		obj12 = 0;
		object obj18 = 0;
		enumerator = enumerator4;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
		obj10 = 0;
		if (flag11)
		{
			goto IL_03c3;
		}
		// not recovered: Unmanaged memory load: [v125 @ stack_-58_v9+70]
		Transform transform = ((GameObject)0).transform;
		bool flag12 = (object)transform == null;
		obj14 = 0;
		obj12 = 0;
		obj18 = 0;
		enumerator = enumerator4;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
		obj10 = 0;
		if (flag12)
		{
			goto IL_03d1;
		}
		Vector3 position = transform.position;
		_1.x = (float)enumerator4;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+8]
		_1.y = 0f;
		float z = default;
		_1.z = z;
		obj14 = 0;
		goto IL_055a;
		IL_03c3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03d1;
		IL_03d1:
		NullReferenceException ex2 = new NullReferenceException();
		object obj19;
		NullReferenceException ex3;
		if ((nint)obj10 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj12 = 1;
			obj19 = obj18;
		}
		else
		{
			bool flag13 = (nint)obj10 != 1;
			ex3 = ex2;
			if (flag13)
			{
				goto IL_05c2;
			}
			// not recovered: Method not found @3AE3D70
			object obj20 = default;
			obj19 = obj20;
			// not recovered: Method not found @3AE3D80
		}
		// not recovered: Method not found @27B0764
		bool flag14 = obj19 == null;
		object obj21 = !flag14;
		if (obj21 == null)
		{
			obj16 = 0;
			obj17 = enumerator4;
			result2 = false;
			goto IL_0342;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		obj10 = 0;
		ex3 = (NullReferenceException)(object)ex4;
		goto IL_05c2;
		IL_05bd:
		return result2;
		IL_037c:
		NullReferenceException ex5 = new NullReferenceException();
		obj12 = 0;
		obj18 = 0;
		enumerator = enumerator4;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
		obj10 = 0;
		goto IL_03b5;
		IL_03b5:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_03c3;
		IL_036e:
		result2 = false;
		goto IL_05bd;
	}

	[Token(Token = "0x6000AB2")]
	[Address(RVA = "0x1955AA4", Offset = "0x1951AA4", Length = "0x158")]
	private void _0024zHJyyW(_0024NUARFb _1, GunHands._0024ZSYPRu _2)
	{
		_1._0024wQudbj = (_1._0024XZEard = Time.time);
		_1._0024RgafhA = Mode.Held;
		string text = _0024TuhcKq;
		object obj = _1 + 32;
		obj = text;
		// not recovered: Method not found @1833880
		_1._0024bqKxRD = _2._0024hlTGix;
		object obj2 = _1 + 56;
		obj2 = 0;
		// not recovered: Method not found @1833880
		object obj3 = _1 + 48;
		obj3 = 0;
		// not recovered: Method not found @1833880
		object obj4 = _1 + 72;
		obj4 = 0;
		// not recovered: Method not found @1833880
		_ = 0;
		_2._0024hSIqcX = true;
		int _3 = _2._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		GunHands._0024HuNPDX(_3, num, 0f);
		string text2 = _0024TuhcKq;
		if (_1._0024FhUNUQ == text2)
		{
			_0024psTQqb(_1: true);
		}
	}

	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0x1956784", Offset = "0x1952784", Length = "0x638")]
	public unsafe static void _0024Zbilyy(GunHands._0024ZSYPRu _1)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		UnityEngine.Object obj = (UnityEngine.Object)0;
		nint num = (nint)obj;
		bool flag = _1 == null;
		Camera camera2 = default;
		Camera camera = camera2;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		_0024NUARFb obj2 = (_0024NUARFb)66646016;
		_0024NUARFb obj5;
		bool flag5;
		bool flag16;
		nint num4 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v100 @ X0_v6 (Il2CppClass<UnityEngine.Object>)+98]
			int num2 = 0;
			obj = (UnityEngine.Object)((int*)num2)->m_value;
			_1._0024hSIqcX = false;
			if (!(UnityEngine.Object)((int*)num2)->m_value)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48B0]
			obj2 = (_0024NUARFb)0;
			nint num3 = (nint)obj2;
			// not recovered: Unmanaged memory load: [v657 @ X0_v41 (Il2CppClass<Blades+$NUARFb>)+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			Camera main = Camera.main;
			string _2 = _0024TuhcKq;
			bool flag2 = ((int*)num2)->m_value == 0;
			camera = camera2;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			num4 = unchecked((nint)null);
			if (!flag2)
			{
				obj5 = ((Blades)((int*)num2)->m_value)._0024MUlESL(_2);
				if (_0024RDPaOs)
				{
					if ((bool)obj4)
					{
						bool flag3 = (object)obj4 == null;
						camera = camera2;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
						num4 = unchecked((nint)null);
						if (flag3)
						{
							goto IL_0916;
						}
						// not recovered: Unmanaged memory load: [v183 @ X23_v10 (UnityEngine.Object)+E0]
						bool flag4 = (nint)0 == 0;
						flag5 = flag4;
					}
					else
					{
						flag5 = true;
					}
				}
				else
				{
					flag5 = false;
				}
				bool flag6 = main;
				bool flag7 = !flag6;
				num4 = unchecked((nint)null);
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [3CD54E0]
					obj4 = (UnityEngine.Object)0;
					nint num5 = 66646016;
					nint num6 = (nint)obj4;
					// not recovered: Unmanaged memory load: [v799 @ X0_v80 (Il2CppClass<UnityEngine.Object>)+98]
					object obj6 = 0;
					bool flag8 = (UnityEngine.Object)obj6;
					bool flag9 = !flag8;
					num4 = unchecked((nint)null);
					if (!flag9)
					{
						bool flag10 = _0024kZiQZQ(_1._0024hlTGix);
						bool flag11 = !flag10;
						num4 = unchecked((nint)null);
						if (flag11)
						{
							bool flag12 = (object)main == null;
							camera = camera2;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
							num4 = unchecked((nint)null);
							if (!flag12)
							{
								Transform _3 = main.transform;
								// not recovered: Unmanaged memory load: [v181 @ X24_v12 (Il2CppClass<UnityEngine.Object>)+38D]
								bool flag13 = (nint)0 == 0;
								object obj7 = !flag13;
								if (obj7 == null)
								{
									_ = 1;
								}
								nint num7 = (nint)obj4;
								// not recovered: Unmanaged memory load: [v252 @ X0_v89 (Il2CppClass<UnityEngine.Object>)+98]
								object obj8 = 0;
								object obj9 = obj8;
								bool flag14 = obj8 == null;
								camera = camera2;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
								num4 = unchecked((nint)null);
								if (!flag14)
								{
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+60]
									float num8 = 0f;
									// not recovered: Unmanaged memory load: [v267 @ X8_v58+1D8]
									nint num9 = 0;
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+58]
									Vector3 vector = _0024wygwer(_3, num9, (Vector3)0);
									float num10 = (float)_1._0024qEJIHU;
									// not recovered: Unmanaged memory load: [v267 @ X8_v58+1D8]
									float num11 = num10 - 0f;
									// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+108]
									nint num12 = 0;
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+58]
									object obj10 = num12 - 0;
									// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
									nint num13 = 0;
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+5C]
									object obj11 = num13 - 0;
									float num14 = num11 * num11;
									object obj12 = obj10 * obj10;
									float num15 = num14 + (float)obj12;
									object obj13 = obj11 * obj11;
									// not recovered: Unmanaged memory load: [A1D99C]
									object obj14 = 0;
									float num16 = (float)obj13 + num15;
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+7C]
									nint num17 = 0;
									// not recovered: Unmanaged memory load: [A1D99C]
									object obj15 = num17 + 0;
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									float num18 = num16 - (float)obj15;
									bool flag15 = num18 < 0f;
									// not recovered: Unmanaged memory load: [v267 @ X8_v58+1D8]
									float num19 = 0f;
									// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+58]
									float num20 = 0f;
									Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num16;
									flag16 = flag15;
									num4 = unchecked((nint)null);
									goto IL_0b77;
								}
							}
							goto IL_0916;
						}
					}
				}
				flag16 = false;
				goto IL_0b77;
			}
		}
		goto IL_0916;
		IL_0bae:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_06d6:
		bool flag17 = (object)camera == null;
		object obj16 = !flag17;
		if (obj16 == null)
		{
			return;
		}
		goto IL_0924;
		IL_0941:
		NullReferenceException ex = new NullReferenceException();
		object obj17;
		object obj18 = default;
		NullReferenceException ex2;
		if (num4 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			camera = (Camera)1;
			obj17 = obj18;
		}
		else
		{
			bool flag18 = num4 != 1;
			ex2 = ex;
			if (flag18)
			{
				goto IL_0bae;
			}
			// not recovered: Method not found @3AE3D70
			object obj19 = default;
			obj17 = obj19;
			// not recovered: Method not found @3AE3D80
			obj18 = obj19;
		}
		// not recovered: Method not found @27B0764
		bool flag19 = obj17 == null;
		num4 = unchecked((nint)null);
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		if (flag19)
		{
			goto IL_06d6;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num4 = unchecked((nint)null);
		ex2 = (NullReferenceException)(object)ex5;
		goto IL_0bae;
		IL_08e5:
		NullReferenceException ex6 = new NullReferenceException();
		camera = null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		enumerator = enumerator3;
		obj18 = 0;
		ex4 = (NullReferenceException)(&enumerator);
		num4 = unchecked((nint)null);
		goto IL_0916;
		IL_0933:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0941;
		IL_0916:
		ex3 = new NullReferenceException();
		goto IL_0924;
		IL_0924:
		// not recovered: Method not found @186C100
		goto IL_0933;
		IL_0b77:
		// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+E0]
		bool flag20 = (nint)0 == 0;
		camera = camera2;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		if (!flag20)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj20 = 0;
			num4 = (nint)obj20;
			// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+E0]
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
			bool flag21 = values == null;
			camera = camera2;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			if (!flag21)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = values.GetEnumerator();
				// not recovered: Unmanaged memory load: [A1D90C]
				float num20 = 0f;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj21 = flag5 | flag16;
				// not recovered: Unmanaged memory load: [A1D998]
				float num19 = 0f;
				// not recovered: Unmanaged memory load: [3CD54F8]
				object _4 = 0;
				object obj22 = obj21 ^ 1;
				object obj23 = 0;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = enumerator3;
				int num2 = 10604544;
				object obj29 = default;
				while (enumerator.MoveNext())
				{
					bool flag22;
					string text2;
					if ((object)camera2 != null)
					{
						UnityEngine.Object obj4 = (UnityEngine.Object)(camera2 + 32);
						string text = _0024TuhcKq;
						flag22 = (string)(object)obj4 != text;
						bool flag23 = !flag22;
						object obj24 = !flag23;
						text2 = null;
						if (obj24 != null)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v152 @ stack_-B8 (UnityEngine.Camera)+28]
						bool flag24 = (nint)0 != _1._0024hlTGix;
						text2 = null;
						if (flag24)
						{
							continue;
						}
						if (camera2.m_NonSerializedVersion != 2)
						{
							bool flag25 = camera2.m_NonSerializedVersion != 3;
							text2 = null;
							if (!flag25)
							{
								obj4 = (UnityEngine.Object)0;
								// not recovered: Method not found @1833880
								text2 = null;
							}
							continue;
						}
						bool flag26 = (object)camera2 == obj5;
						object obj25 = (((object)camera2 != obj5) ? ((object)1) : obj22);
						object obj26 = obj25 & 1;
						bool flag27 = obj26 == null;
						object obj27 = !flag27;
						object obj15;
						float num8;
						object obj14;
						if (obj27 == null)
						{
							((Blades)flag22)._0024iNCiJz(obj5);
							((Blades)obj)._0024psTQqb(true, 0);
							bool flag28 = !flag16;
							text2 = null;
							if (!flag28)
							{
								bool flag29 = obj23 == null;
								object obj28 = !flag29;
								if (obj28 == null)
								{
									obj23 = 1;
								}
								AudioClip audioClip = _0024JmxsHp._0024syCyPo((string)_4);
								// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+108]
								obj15 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+10C]
								obj14 = 0;
								((Blades)(object)audioClip)._0024uAINSi(audioClip, _1._0024qEJIHU, num20);
								num8 = num20;
								text2 = null;
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)_1._0024qEJIHU;
							}
							continue;
						}
						if (!flag26)
						{
							if (flag5)
							{
								goto IL_04bb;
							}
							if (flag16)
							{
								bool flag30 = obj5 == null;
								text2 = null;
								camera = null;
								enumerator = enumerator3;
								obj18 = 0;
								ex4 = (NullReferenceException)(&enumerator);
								num4 = (nint)text;
								if (flag30)
								{
									goto IL_0941;
								}
								if (obj5._0024RgafhA == Mode.Loose)
								{
									goto IL_04bb;
								}
							}
						}
						// not recovered: Unmanaged memory load: [_1 @ X0 (GunHands+$ZSYPRu)+120]
						nint num21 = 0;
						// not recovered: Unmanaged memory load: [v367 @ X20_v9 (UnityEngine.Object)+5C]
						obj15 = num21 * 0;
						Vector3 vector2 = _1._0024XMoqKF * num19;
						((Blades)obj)._0024UtvyeN((_0024NUARFb)(object)camera2, vector2, _1._0024SMYvNF);
						num8 = (float)_1._0024SMYvNF;
						obj14 = obj29;
						text2 = null;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)vector2;
						continue;
					}
					goto IL_08e5;
					IL_04bb:
					((Blades)flag22)._0024iNCiJz((_0024NUARFb)(object)camera2);
					text2 = (string)(nint)((UnityEngine.Object)camera2).m_CachedPtr;
					((Blades)obj)._0024iyqmxv(Say.Back, (string)(nint)((UnityEngine.Object)camera2).m_CachedPtr, (byte)0);
					bool flag31 = obj5 == null;
					byte b = 0;
					camera = null;
					enumerator = enumerator3;
					obj18 = 0;
					ex4 = (NullReferenceException)(&enumerator);
					num4 = 6;
					if (!flag31)
					{
						bool flag32 = obj5._0024RgafhA != Mode.Loose;
						b = 0;
						if (!flag32)
						{
							((Blades)obj)._0024iNCiJz(obj5);
							((Blades)obj)._0024psTQqb(true, 0);
							b = 0;
							text2 = null;
						}
						continue;
					}
					goto IL_0933;
				}
				// not recovered: Method not found @27B0764
				camera = null;
				enumerator = enumerator3;
				obj18 = 0;
				ex4 = (NullReferenceException)(&enumerator);
				num4 = unchecked((nint)null);
				ex3 = (NullReferenceException)(&enumerator);
				goto IL_06d6;
			}
		}
		goto IL_0916;
	}

	[Token(Token = "0x6000AB4")]
	[Address(RVA = "0x1956DBC", Offset = "0x1952DBC", Length = "0x400")]
	private void _0024UtvyeN(_0024NUARFb _1, Vector3 _2, Vector3 _3)
	{
		bool flag = _1._0024CnccRu;
		bool flag2 = !flag;
		Blades blades = (Blades)flag;
		if (!flag2)
		{
			bool activeSelf = _1._0024CnccRu.activeSelf;
			bool flag3 = !activeSelf;
			blades = (Blades)activeSelf;
			if (!flag3)
			{
				Transform transform = _1._0024CnccRu.transform;
				Vector3 position = transform.position;
				Quaternion rotation = transform.rotation;
				object obj = 66646016;
				Vector3 vector = _2;
				double num2 = default;
				double num = num2;
				Vector3 vector2 = _3;
				object obj2 = _2 * _2;
				object obj4 = default;
				object obj3 = obj4 * obj4;
				object obj5 = obj2 + obj3;
				double num3 = num2 * num2;
				double num4 = num3 + (double)obj5;
				if (num4 > 1125122048.0)
				{
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v379 @ X0_v43+DC]
					bool flag4;
					if ((nint)0 != 0)
					{
						flag4 = false;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v313 @ X21_v9+2A3]
						bool flag5 = (nint)0 == 0;
						flag4 = flag5;
						vector2 = _3;
					}
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					object obj8 = vector / 1125122048;
					vector = (Vector3)(obj8 * 12.0);
					double num5 = num / 1125122048.0;
					num = num5 * 12.0;
					if (flag4)
					{
						_ = 1;
						vector2 = _3;
					}
				}
				object obj9 = vector2 * vector2;
				object obj11 = default;
				object obj10 = obj11 * obj11;
				object obj12 = obj9 + obj10;
				object obj14 = default;
				object obj13 = obj14 * obj14;
				object obj15 = obj13 + obj12;
				bool flag6 = (nint)obj15 <= 1134690304;
				Vector3 _4 = (Vector3)num;
				if (!flag6)
				{
					_4 = (Vector3)num;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				}
				_0024thYexg(_1, _2, (Quaternion)_2, vector, _4);
				string text = _0024TuhcKq;
				object obj16 = _1 + 184;
				obj16 = text;
				// not recovered: Method not found @1833880
				_0024FdBiBh(_1, _2: false);
				string text2 = _0024TuhcKq;
				if (_1._0024FhUNUQ == text2)
				{
					goto IL_0262;
				}
				return;
			}
		}
		blades._0024iNCiJz(_1);
		string text3 = _0024TuhcKq;
		bool flag7 = _1._0024FhUNUQ == text3;
		bool flag8 = !flag7;
		object obj17 = !flag8;
		if (obj17 == null)
		{
			_0024iyqmxv(Say.Back, _1._0024FhUNUQ, 0);
			return;
		}
		goto IL_0262;
		IL_0262:
		_0024psTQqb(_1: true);
	}

	[Token(Token = "0x6000AB5")]
	[Address(RVA = "0x19571BC", Offset = "0x19531BC", Length = "0x178")]
	private void _0024thYexg(_0024NUARFb _1, Vector3 _2, Quaternion _3, Vector3 _4, Vector3 _5)
	{
		_0024iNCiJz(_1);
		_1._0024RgafhA = Mode.Loose;
		float time = Time.time;
		_1._0024dxNxKD = false;
		_1._0024XZEard = time;
		_1._0024zcJxEh = time;
		GameObject gameObject = _0024bCgbwM(_1, _2: true);
		object obj = _1 + 112;
		obj = gameObject;
		// not recovered: Method not found @1833880
		_0024PklyRD(_1, _2: true);
		Transform transform = ((GameObject)obj).transform;
		transform.SetPositionAndRotation(_2, _3);
		_1._0024YipiAY.position = _2;
		_1._0024YipiAY.rotation = _3;
		_1._0024YipiAY.linearVelocity = _4;
		Vector3 angularVelocity = default;
		_1._0024YipiAY.angularVelocity = angularVelocity;
	}

	[Token(Token = "0x6000AB6")]
	[Address(RVA = "0x19577B4", Offset = "0x19537B4", Length = "0x2C8")]
	private void _0024PklyRD(_0024NUARFb _1, bool _2)
	{
		if (!_1._0024CnccRu)
		{
			return;
		}
		object obj = _1 + 200;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			if (!_2)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD5370]
			object obj3 = 0;
			// not recovered: Method not found @1E8AC94
			object obj4 = _1 + 208;
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @1833880
			((BoxCollider)obj4).center = (Vector3)0;
			float num = bladeEnd;
			// not recovered: Unmanaged memory load: [A1DCD0]
			float num2 = num + 0f;
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [A1DE44]
			((BoxCollider)obj6).size = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v256 @ X8_v21+98]
			object obj9 = 0;
			bool flag3 = (UnityEngine.Object)obj9;
			bool flag4 = !flag3;
			bool flag5 = _2;
			if (!flag4)
			{
				object obj10 = obj7;
				// not recovered: Unmanaged memory load: [v275 @ X8_v31+98]
				object obj11 = 0;
				((VestArmor)obj11)._0024CAjAhz((Collider)obj4);
				flag5 = false;
			}
			// not recovered: Unmanaged memory load: [3CD5380]
			object obj12 = 0;
			// not recovered: Method not found @1E8AC94
			object obj13 = default;
			obj = obj13;
			// not recovered: Method not found @1833880
			object obj14 = obj;
			// not recovered: Unmanaged memory load: [A1DD40]
			((Rigidbody)obj14).mass = 0f;
			((Rigidbody)obj).maxAngularVelocity = 20f;
			((Rigidbody)obj).collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			// not recovered: Unmanaged memory load: [3CD5518]
			object obj15 = 0;
			// not recovered: Method not found @1E8AC94
		}
		bool flag6 = _1._0024IjONfG.enabled;
		object obj16 = flag6 ^ _2;
		object obj17 = obj16 & 1;
		bool flag7 = obj17 == null;
		object obj18 = !flag7;
		if (obj18 == null)
		{
			bool isKinematic = ((Rigidbody)obj).isKinematic;
			object obj19 = isKinematic ^ _2;
			object obj20 = obj19 & 1;
			if (obj20 != null)
			{
				return;
			}
		}
		_1._0024IjONfG.enabled = _2;
		((Rigidbody)obj).interpolation = (_2 ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None);
		object obj21 = !_2;
		bool isKinematic2 = (byte)(1 & obj21) != 0;
		((Rigidbody)obj).isKinematic = isKinematic2;
	}

	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0x1957A7C", Offset = "0x1953A7C", Length = "0x2A4")]
	private void _0024OANsOn(_0024NUARFb _1, float _2)
	{
		GameObject gameObject = _0024bCgbwM(_1, _2: true);
		float num = _2 - _1._0024zcJxEh;
		string text = _0024TuhcKq;
		object obj3 = default;
		if (_1._0024JupPAd == text)
		{
			// not recovered: Unmanaged memory load: [A1D90C]
			if (num > 0f)
			{
				bool flag = (byte)(~(_1._0024dxNxKD ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null)
				{
					bool flag2 = (double)num > 4.0;
					object obj2 = obj3;
					if (!flag2)
					{
						Vector3 linearVelocity = _1._0024YipiAY.linearVelocity;
						double num2 = 4.0 * 4.0;
						object obj4 = obj3 * obj3;
						double num3 = num2 + (double)obj4;
						object obj6 = default;
						object obj5 = obj6 * obj6;
						double num4 = (double)obj5 + num3;
						// not recovered: Unmanaged memory load: [A1DBB4]
						obj2 = 0;
						// not recovered: Unmanaged memory load: [A1DBB4]
						bool flag3 = !(num4 < 0.0);
						// not recovered: Unmanaged memory load: [A1DBB4]
						obj3 = 0;
						if (flag3)
						{
							goto IL_020a;
						}
					}
					_1._0024dxNxKD = true;
					_0024FdBiBh(_1, _2: true);
					string text2 = _0024TuhcKq;
					bool flag4 = _1._0024FhUNUQ == text2;
					bool flag5 = !flag4;
					obj3 = obj2;
					if (!flag5)
					{
						_0024psTQqb(_1: true);
						obj3 = obj2;
					}
				}
			}
		}
		goto IL_020a;
		IL_020a:
		string text3 = _0024TuhcKq;
		bool flag6 = _1._0024FhUNUQ != text3;
		bool flag7 = !flag6;
		object obj7 = !flag7;
		if (obj7 != null)
		{
			return;
		}
		bool flag8 = Traitors._0024RNniif;
		bool flag9 = !flag8;
		object obj8 = !flag9;
		if (obj8 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v366 @ X0_v22+98]
		object obj11 = 0;
		bool flag10 = (UnityEngine.Object)obj11;
		if (flag10)
		{
			flag10 = (byte)(int)obj9 != 0;
			// not recovered: Unmanaged memory load: [v383 @ X0_v26 (System.Boolean)+98]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v150 @ X8_v23+E0]
			bool flag11 = (nint)0 == 0;
			object obj14 = !flag11;
			if (obj14 != null)
			{
				return;
			}
		}
		bool flag12 = !(num < comeBack);
		Blades blades = (Blades)flag10;
		if (!flag12)
		{
			Transform transform = _1._0024CnccRu.transform;
			Vector3 position = transform.position;
			bool flag13 = (long)obj3 > 3270508544L;
			blades = (Blades)position;
			if (flag13)
			{
				return;
			}
		}
		blades._0024iNCiJz(_1);
		_0024psTQqb(_1: true);
	}

	[Token(Token = "0x6000AB8")]
	[Address(RVA = "0x1957D20", Offset = "0x1953D20", Length = "0x1E0")]
	private unsafe void _0024qeCgDI(_0024NUARFb _1)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		if (!flag)
		{
			((Blades)flag)._0024iNCiJz(_1);
			return;
		}
		Blades blades = (Blades)obj;
		float num = blades.stabSpeed;
		float value = ((float*)(nint)num)->m_value;
		if (((float*)(nint)num)->m_value != 0f && _1 != null)
		{
			// not recovered: Unmanaged memory load: [v112 @ X8_v12 (System.Single)+118]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v112 @ X8_v12 (System.Single)+118]
			if ((nint)0 != 0)
			{
				int num2 = _1._0024bqKxRD;
				// not recovered: Unmanaged memory load: [v228 @ X8_v15+18]
				bool flag2 = (nint)num2 < (nint)0;
				object obj5 = !flag2;
				if (obj5 != null)
				{
					goto IL_0222;
				}
				// not recovered: Unmanaged memory load: [v112 @ X8_v12 (System.Single)+118]
				object obj6 = (nint)0 + (nint)_1._0024bqKxRD;
				// not recovered: Unmanaged memory load: [v235 @ X8_v16+20]
				GunHands._0024ZSYPRu obj7 = (GunHands._0024ZSYPRu)0;
				blades._0024iNCiJz(_1);
				// not recovered: Unmanaged memory load: [v235 @ X8_v16+20]
				if ((nint)0 == 0 || ~(obj7._0024hSIqcX ? 1u : 0u) != 0)
				{
					return;
				}
				string _2 = _0024TuhcKq;
				_0024NUARFb obj8 = _0024MUlESL(_2);
				if (obj8 != null)
				{
					object obj9 = (long)obj8._0024RgafhA & 0xFFFFFFFEL;
					if ((nint)obj9 == 2)
					{
						obj7._0024hSIqcX = false;
						return;
					}
					if (Traitors._0024RNniif)
					{
						_0024hxiOuc = true;
					}
					// not recovered: Unmanaged memory load: [v235 @ X8_v16+20]
					_0024zHJyyW(obj8, (GunHands._0024ZSYPRu)0);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0222;
		IL_0222:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0x1956190", Offset = "0x1952190", Length = "0x260")]
	private void _0024blHoAi(_0024NUARFb _1)
	{
		_0024Zybrvz(_1, 2f);
		TestDummy testDummy = _0024zbRmXe(_1._0024GjEKxJ);
		Vector3 vector = default;
		double num;
		if ((bool)testDummy)
		{
			Transform transform = _1._0024CnccRu.transform;
			Vector3 forward = transform.forward;
			vector = (Vector3)(0.0 - 2.0);
			testDummy._0024szNFds(ripDamage, vector, _3: false);
			num = ripDamage;
		}
		else
		{
			bool flag = string.IsNullOrEmpty(_1._0024KwZDrl);
			bool flag2 = !flag;
			object obj = !flag2;
			num = 2.0;
			if (obj == null)
			{
				_0024iyqmxv(Say.Rip, _1._0024KwZDrl, 0);
				num = 2.0;
			}
		}
		Transform transform2 = _1._0024CnccRu.transform;
		Vector3 position = transform2.position;
		Transform transform3 = _1._0024CnccRu.transform;
		Vector3 forward2 = transform3.forward;
		Transform transform4 = _1._0024CnccRu.transform;
		Vector3 up = transform4.up;
		Transform transform5 = _1._0024CnccRu.transform;
		float num2 = bladeEnd - stabDepth;
		float num3 = (float)vector * num2;
		double num4 = num * (double)num2;
		double num5 = num + num4;
		Vector3 forward3 = transform5.forward;
		Vector3 _2 = (Vector3)(0.0 - num4);
		float _3 = 0f - num3;
		Wounds._0024CYwoNA(_1._0024GjEKxJ, _1._0024lQxBLT, (Vector3)num5, (Vector3)num, _2, _3, 0.09f);
	}

	[Token(Token = "0x6000ABA")]
	[Address(RVA = "0x1955E84", Offset = "0x1951E84", Length = "0x240")]
	private void _0024Zybrvz(_0024NUARFb _1, float _2)
	{
		if ((bool)_1._0024CnccRu)
		{
			Transform transform = _1._0024CnccRu.transform;
			Vector3 position = transform.position;
			Transform transform2 = _1._0024CnccRu.transform;
			Vector3 forward = transform2.forward;
			float num = bladeEnd - stabDepth;
			float num2 = _2 * num;
			float num3 = _2 + num2;
			if (WarCorpse._0024RDPaOs)
			{
				Transform transform3 = _1._0024CnccRu.transform;
				Vector3 forward2 = transform3.forward;
				Vector3 _3 = (Vector3)(0f - _2);
				GunFX._0024qtYPYC((Vector3)num3, _3, _2);
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				float num4 = _2;
				// not recovered: Unmanaged memory load: [A1D90C]
				float _4 = num4 * 0f;
				// not recovered: Unmanaged memory load: [v246 @ X8_v20+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v217 @ X8_v21+24]
				GunFX._0024qtYPYC((Vector3)num3, (Vector3)0, _4);
			}
			_1._0024lnwWgp = 1f;
			AudioClip audioClip = _0024dAPdDV(ripSounds);
			// not recovered: Unmanaged memory load: [A1D790]
			((Blades)(object)audioClip)._0024uAINSi(audioClip, (Vector3)num3, 0f);
		}
	}

	[Token(Token = "0x6000ABB")]
	[Address(RVA = "0x195810C", Offset = "0x195410C", Length = "0x46C")]
	public unsafe static float _0024UxWygq(GorillaBodyRig _1, float _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		float num = 0f;
		object obj5;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator;
		float num3;
		float num4 = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		object obj15 = default;
		NullReferenceException ex = default;
		object obj22;
		object obj7;
		NullReferenceException ex2;
		if (!flag2)
		{
			bool flag3 = _1;
			bool flag4 = !flag3;
			num = 0f;
			if (!flag4)
			{
				bool flag5 = obj3 == null;
				float num2 = _3;
				object obj6 = default;
				obj5 = obj6;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				num3 = _2;
				num = 0f;
				obj7 = 0;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+E0]
					bool flag6 = (nint)0 == 0;
					num2 = _3;
					obj5 = obj6;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					num3 = _2;
					num = 0f;
					obj7 = 0;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CD54E8]
						object obj8 = 0;
						obj7 = obj8;
						// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+E0]
						Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
						bool flag7 = values == null;
						num2 = _3;
						obj5 = obj6;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
						num3 = _2;
						num = 0f;
						if (!flag7)
						{
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [A1D9F8]
							num = 0f;
							num2 = _3;
							num4 = 0f;
							object obj10 = 0;
							num3 = (float)enumerator3;
							object obj11 = 0;
							object obj21 = default;
							while (enumerator.MoveNext())
							{
								if (obj6 == null)
								{
									goto IL_0764;
								}
								// not recovered: Unmanaged memory load: [v215 @ stack_-B8+18]
								if ((nint)0 != 3)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v215 @ stack_-B8+30]
								bool flag8 = (UnityEngine.Object)0 != _1;
								bool flag9 = !flag8;
								object obj12 = !flag9;
								object obj13 = 0;
								if (obj12 != null)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+B0]
								num3 = 0f;
								float num5 = num4;
								// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+B0]
								num4 = num5 + 0f;
								// not recovered: Unmanaged memory load: [v215 @ stack_-B8+70]
								bool flag10 = (UnityEngine.Object)0;
								bool flag11 = !flag10;
								obj13 = 0;
								if (flag11)
								{
									continue;
								}
								bool flag12 = obj11 == null;
								object obj14 = !flag12;
								if (obj14 == null)
								{
									obj11 = 1;
								}
								bool flag13 = WarCorpse._0024RDPaOs;
								bool flag14 = !flag13;
								obj13 = 0;
								if (flag14)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v215 @ stack_-B8+70]
								bool flag15 = (nint)0 == 0;
								obj13 = 0;
								obj5 = 0;
								enumerator = enumerator3;
								obj15 = 0;
								ex = (NullReferenceException)(&enumerator);
								obj7 = 0;
								if (!flag15)
								{
									// not recovered: Unmanaged memory load: [v215 @ stack_-B8+70]
									Transform transform = ((GameObject)0).transform;
									bool flag16 = (object)transform == null;
									obj13 = 0;
									obj5 = 0;
									enumerator = enumerator3;
									obj15 = 0;
									ex = (NullReferenceException)(&enumerator);
									obj7 = 0;
									if (!flag16)
									{
										Vector3 position = transform.position;
										// not recovered: Unmanaged memory load: [v215 @ stack_-B8+70]
										bool flag17 = (nint)0 == 0;
										obj13 = 0;
										obj5 = 0;
										enumerator = enumerator3;
										obj15 = 0;
										ex = (NullReferenceException)(&enumerator);
										obj7 = 0;
										if (!flag17)
										{
											// not recovered: Unmanaged memory load: [v215 @ stack_-B8+70]
											Transform transform2 = ((GameObject)0).transform;
											bool flag18 = (object)transform2 == null;
											obj13 = 0;
											obj5 = 0;
											enumerator = enumerator3;
											obj15 = 0;
											ex = (NullReferenceException)(&enumerator);
											obj7 = 0;
											if (!flag18)
											{
												Vector3 forward = transform2.forward;
												object obj16 = obj9;
												// not recovered: Unmanaged memory load: [v943 @ X8_v37+98]
												object obj17 = 0;
												bool flag19 = obj10 == null;
												object obj18 = !flag19;
												if (obj18 == null)
												{
													obj10 = 1;
												}
												// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+88]
												nint num6 = 0;
												// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+C8]
												object obj19 = num6 - 0;
												float num7 = num3 * (float)obj19;
												float num8 = num2 * (float)obj19;
												object obj20 = obj21 * obj19;
												Vector3 vector = (Vector3)(num3 + num7);
												num2 += num8;
												obj21 += obj20;
												// not recovered: Unmanaged memory load: [v946 @ X8_v38+24]
												GunFX._0024qtYPYC(vector, (Vector3)0, num);
												obj13 = 0;
												num3 = (float)vector;
												continue;
											}
											goto IL_07ba;
										}
										goto IL_07c8;
									}
									goto IL_07d6;
								}
								goto IL_07e4;
							}
							// not recovered: Method not found @27B0764
							obj5 = 0;
							enumerator = enumerator3;
							obj15 = 0;
							ex = (NullReferenceException)(&enumerator);
							obj7 = 0;
							ex2 = (NullReferenceException)(&enumerator);
							obj22 = 6;
							goto IL_0a84;
						}
					}
				}
				goto IL_079d;
			}
		}
		goto IL_091e;
		IL_07e4:
		NullReferenceException ex3 = new NullReferenceException();
		object obj23;
		NullReferenceException ex4;
		if ((nint)obj7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
			obj23 = obj15;
		}
		else
		{
			bool flag20 = (nint)obj7 != 1;
			ex4 = ex3;
			if (flag20)
			{
				goto IL_0a61;
			}
			// not recovered: Method not found @3AE3D70
			object obj24 = default;
			obj23 = obj24;
			// not recovered: Method not found @3AE3D80
			obj15 = obj24;
		}
		// not recovered: Method not found @27B0764
		bool flag21 = obj23 == null;
		object obj25 = !flag21;
		if (obj25 == null)
		{
			obj7 = 0;
			ex2 = ex;
			obj22 = 0;
			goto IL_0a84;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj7 = 0;
		ex4 = (NullReferenceException)(object)ex5;
		goto IL_0a61;
		IL_091e:
		return num;
		IL_0a39:
		num = num4 * _3;
		goto IL_091e;
		IL_07d6:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_07e4;
		IL_07ba:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_07c8;
		IL_0a84:
		bool flag22 = obj5 == null;
		object obj26 = !flag22;
		if (obj26 != null)
		{
			goto IL_07ab;
		}
		if ((nint)obj22 != 6)
		{
			bool flag23 = obj22 == null;
			object obj27 = !flag23;
			if (obj27 != null)
			{
				goto IL_091e;
			}
		}
		int num9 = Stump._0024REtIPr(_1, 0);
		int num10 = Stump._0024REtIPr(_1, 1);
		bool flag24 = num9 < 0;
		bool flag25 = num9 == 0;
		int num11 = num9 ^ num9;
		int num12 = num9 & num11;
		bool flag26 = num12 < 0;
		bool flag27 = flag24 == flag26;
		object obj28 = !flag25;
		object obj29 = flag27 & obj28;
		bool flag28 = num10 < 0;
		bool flag29 = num10 == 0;
		int num13 = num10 ^ num10;
		int num14 = num10 & num13;
		bool flag30 = num14 < 0;
		bool flag31 = flag28 == flag30;
		object obj30 = !flag29;
		object obj31 = flag31 & obj30;
		object obj32 = ~obj31;
		object obj33 = ((obj32 != null) ? obj29 : ((object)(obj29 + 1)));
		object obj34;
		if ((nint)obj33 != 1)
		{
			if ((nint)obj33 != 2)
			{
				goto IL_0a39;
			}
			obj34 = obj3 + 188;
		}
		else
		{
			float time = Time.time;
			float num15 = time - _2;
			// not recovered: Unmanaged memory load: [v107 @ X20_v3 (UnityEngine.Object)+B8]
			if (!(num15 < 0f))
			{
				goto IL_0a39;
			}
			obj34 = obj3 + 180;
		}
		num4 += (float)obj34;
		goto IL_0a39;
		IL_07ab:
		// not recovered: Method not found @186C100
		goto IL_07ba;
		IL_07c8:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_07d6;
		IL_0764:
		NullReferenceException ex9 = new NullReferenceException();
		obj5 = 0;
		enumerator = enumerator3;
		obj15 = 0;
		ex = (NullReferenceException)(&enumerator);
		obj7 = 0;
		goto IL_079d;
		IL_079d:
		ex2 = new NullReferenceException();
		goto IL_07ab;
		IL_0a61:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return num3;
	}

	[Token(Token = "0x6000ABC")]
	[Address(RVA = "0x1957F00", Offset = "0x1953F00", Length = "0x1C4")]
	private unsafe static TestDummy _0024zbRmXe(GorillaBodyRig _1)
	{
		bool flag = _1;
		bool flag2 = !flag;
		TestDummy result = null;
		if (flag2)
		{
			goto IL_0143;
		}
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v126 @ X0_v9+98]
		object obj3 = 0;
		bool flag3 = obj3 == null;
		UnityEngine.Object obj5 = default;
		UnityEngine.Object obj4 = obj5;
		object obj6 = 0;
		UnityEngine.Object obj8;
		object obj9 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag3)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)obj3).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			List<System.__Canon>.Enumerator enumerator3 = default;
			List<System.__Canon>.Enumerator enumerator4;
			while (true)
			{
				if (enumerator2.MoveNext())
				{
					if (!obj5)
					{
						continue;
					}
					if ((object)obj5 == null)
					{
						break;
					}
					GorillaBodyRig gorillaBodyRig = ((TestDummy)obj5)._0024TuhcKq;
					bool flag4 = gorillaBodyRig == _1;
					bool flag5 = !flag4;
					object obj7 = 0;
					if (flag5)
					{
						continue;
					}
					obj7 = 0;
					obj8 = obj5;
				}
				else
				{
					obj8 = null;
				}
				// not recovered: Method not found @277284C
				obj4 = null;
				enumerator2 = enumerator3;
				obj9 = 0;
				enumerator4 = enumerator3;
				ex = (NullReferenceException)(&enumerator2);
				obj6 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_0113;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj4 = null;
			enumerator2 = enumerator3;
			obj9 = 0;
			enumerator4 = enumerator3;
			ex = (NullReferenceException)(&enumerator2);
			obj6 = 0;
		}
		ex2 = new NullReferenceException();
		goto IL_0194;
		IL_0143:
		return result;
		IL_0113:
		bool flag6 = (object)obj4 == null;
		object obj10 = !flag6;
		result = (TestDummy)obj8;
		if (obj10 == null)
		{
			goto IL_0143;
		}
		goto IL_0194;
		IL_035d:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		TestDummy result2 = default;
		return result2;
		IL_0194:
		// not recovered: Method not found @186C100
		object obj11;
		OutOfMemoryException ex4;
		if ((nint)obj6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = (UnityEngine.Object)1;
			obj11 = obj9;
		}
		else
		{
			bool flag7 = (nint)obj6 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag7)
			{
				goto IL_035d;
			}
			// not recovered: Method not found @3AE3D70
			object obj12 = default;
			obj11 = obj12;
			// not recovered: Method not found @3AE3D80
			obj9 = obj12;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj11 == null;
		obj6 = 0;
		ex2 = ex;
		obj8 = null;
		if (flag8)
		{
			goto IL_0113;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj6 = 0;
		ex4 = ex6;
		goto IL_035d;
	}

	[Token(Token = "0x6000ABD")]
	[Address(RVA = "0x1958578", Offset = "0x1954578", Length = "0x84")]
	private AudioClip _0024RuBzdh()
	{
		AudioClip[] array = hitSounds;
		int num;
		AudioClip[] array2;
		if (hitSounds != null && array.Length != 0)
		{
			num = UnityEngine.Random.Range(0, array.Length);
			array2 = hitSounds;
			if (num == _0024jSfytL)
			{
				if (hitSounds != null)
				{
					object obj = num + 1;
					object obj2 = obj / array2.Length;
					object obj3 = obj2 * array2.Length;
					num = (_0024jSfytL = obj - obj3);
					goto IL_0121;
				}
			}
			else
			{
				_0024jSfytL = num;
				if (hitSounds != null)
				{
					goto IL_0121;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			goto IL_017c;
		}
		return null;
		IL_0121:
		bool flag = num < array2.Length;
		object obj4 = !flag;
		if (obj4 == null)
		{
			object obj5 = hitSounds + num;
			// not recovered: Unmanaged memory load: [v62 @ X8_v4+20]
			return (AudioClip)0;
		}
		goto IL_017c;
		IL_017c:
		return (AudioClip)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000ABE")]
	[Address(RVA = "0x19580C4", Offset = "0x19540C4", Length = "0x48")]
	private static AudioClip _0024dAPdDV(AudioClip[] _1)
	{
		bool flag = _1 == null;
		AudioClip result = (AudioClip)(object)_1;
		if (!flag)
		{
			if (_1.Length != 0)
			{
				int num = UnityEngine.Random.Range(0, _1.Length);
				bool flag2 = num < _1.Length;
				object obj = !flag2;
				if (obj != null)
				{
					return (AudioClip)(object)new IndexOutOfRangeException();
				}
				object obj2 = _1 + num;
				// not recovered: Unmanaged memory load: [v35 @ X8_v3+20]
				result = (AudioClip)0;
			}
			else
			{
				result = null;
			}
		}
		return result;
	}

	[Token(Token = "0x6000ABF")]
	[Address(RVA = "0x1955BFC", Offset = "0x1951BFC", Length = "0x108")]
	private void _0024uAINSi(AudioClip _1, Vector3 _2, float _3)
	{
		if ((bool)_1)
		{
			// not recovered: Unmanaged memory load: [A1DD4C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DE10]
			float _4 = UnityEngine.Random.Range(num, 0f);
			// not recovered: Unmanaged memory load: [A1D994]
			GunFX._0024kVGREa(_1, _2, _3, _4, 0f, 22f);
		}
	}

	[Token(Token = "0x6000AC0")]
	[Address(RVA = "0x19585FC", Offset = "0x19545FC", Length = "0x2A4")]
	private unsafe void LateUpdate()
	{
		if (!model)
		{
			return;
		}
		float time = Time.time;
		float deltaTime = Time.deltaTime;
		_0024fCOrDN();
		_0024wnHGgE(time);
		bool flag = _0024LzQUwC == null;
		_0024NUARFb obj2 = default;
		_0024NUARFb obj = obj2;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		float num = time;
		_0024NUARFb obj3 = null;
		float num2 = default;
		object obj5 = default;
		NullReferenceException ex = default;
		object obj6;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj4 = 0;
			obj3 = (_0024NUARFb)obj4;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag2 = values == null;
			obj = obj2;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			num = time;
			if (!flag2)
			{
				// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (obj2 != null)
					{
						if (obj2._0024RgafhA != Mode.Loose)
						{
							_0024PklyRD(obj2, _2: false);
						}
						continue;
					}
					goto IL_0280;
				}
				// not recovered: Method not found @27B0764
				obj = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num2;
				obj5 = 0;
				ex = (NullReferenceException)(&enumerator);
				num = num2;
				obj3 = null;
				ex2 = (NullReferenceException)(&enumerator);
				obj6 = 5;
				goto IL_0446;
			}
		}
		goto IL_02bc;
		IL_0446:
		bool flag3 = obj == null;
		object obj7 = !flag3;
		if (obj7 == null)
		{
			if ((nint)obj6 != 5)
			{
				bool flag4 = obj6 == null;
				object obj8 = !flag4;
				if (obj8 != null)
				{
					return;
				}
			}
			_0024YFuqXG(deltaTime, time);
			_0024EhZFTf(deltaTime, time);
			_0024YMOqgv(deltaTime);
			_0024RDPpyf(time);
			if (!(time < _0024ByBBgR))
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj9 = 0;
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v136 @ X0_v21+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v409 @ X8_v10+10]
				object obj12 = 0 & 0x80000000L;
				bool flag5 = obj12 == null;
				object obj13 = !flag5;
				if (obj13 == null)
				{
					_0024psTQqb(_1: false);
				}
			}
			return;
		}
		goto IL_02ca;
		IL_0280:
		NullReferenceException ex3 = new NullReferenceException();
		obj = null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num2;
		obj5 = 0;
		ex = (NullReferenceException)(&enumerator);
		num = num2;
		obj3 = obj2;
		goto IL_02bc;
		IL_02bc:
		ex2 = new NullReferenceException();
		goto IL_02ca;
		IL_02ca:
		// not recovered: Method not found @186C100
		object obj14;
		OutOfMemoryException ex4;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = (_0024NUARFb)1;
			obj14 = obj5;
		}
		else
		{
			bool flag6 = (nint)obj3 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag6)
			{
				goto IL_0423;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj5 = obj15;
		}
		// not recovered: Method not found @27B0764
		bool flag7 = obj14 == null;
		object obj16 = !flag7;
		if (obj16 == null)
		{
			obj3 = null;
			ex2 = ex;
			obj6 = 0;
			goto IL_0446;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj3 = null;
		ex4 = ex6;
		goto IL_0423;
		IL_0423:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000AC1")]
	[Address(RVA = "0x19588A0", Offset = "0x19548A0", Length = "0x28C")]
	private unsafe void _0024fCOrDN()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v59 @ X0_v3+DC]
		bool flag = false;
		// not recovered: Unmanaged memory load: [v60 @ X8_v5+98]
		object obj5 = 0;
		int num;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator;
		string text;
		if (!(UnityEngine.Object)obj5)
		{
			num = 0;
		}
		else
		{
			object obj6 = obj2;
			// not recovered: Unmanaged memory load: [v85 @ X8_v29+98]
			object obj7 = 0;
			object obj8 = obj7;
			bool flag2 = obj7 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			text = null;
			if (flag2)
			{
				goto IL_02dd;
			}
			// not recovered: Unmanaged memory load: [v87 @ X8_v31+110]
			num = 0;
		}
		bool flag3 = Traitors._0024RNniif;
		bool flag5;
		if (num == _0024ybevpS)
		{
			flag = _0024ihPMkp;
			bool flag4 = _0024ihPMkp == flag3;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			flag5 = _0024ihPMkp;
			if (flag4)
			{
				goto IL_01ee;
			}
		}
		_0024ybevpS = num;
		_0024ihPMkp = flag3;
		_0024hxiOuc = false;
		((Blades)flag3)._0024PqXfBD();
		bool flag6 = _0024LzQUwC == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		text = null;
		_0024NUARFb obj10 = default;
		_0024NUARFb obj11;
		object obj12 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag6)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj9 = 0;
			text = (string)obj9;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag7 = values == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			if (!flag7)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
				while (true)
				{
					bool flag8 = enumerator.MoveNext();
					if (!flag8)
					{
						break;
					}
					((Blades)flag8)._0024iNCiJz(obj10);
				}
				// not recovered: Method not found @27B0764
				obj11 = null;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
				enumerator = enumerator3;
				obj12 = 0;
				ex = (NullReferenceException)(&enumerator);
				flag = (byte)(&enumerator) != 0;
				text = null;
				ex2 = (NullReferenceException)(&enumerator);
				goto IL_019d;
			}
		}
		goto IL_02dd;
		IL_01ee:
		string text2 = _0024TuhcKq;
		_0024NUARFb obj13 = _0024MUlESL(text2);
		bool flag9 = _0024yOjqiO;
		if (flag9)
		{
			bool flag10 = obj13 == null;
			flag = flag5;
			text = text2;
			if (!flag10)
			{
				bool flag11 = obj13._0024RgafhA == Mode.None;
				object obj14 = !flag11;
				if (obj14 == null)
				{
					((Blades)flag9)._0024iNCiJz(obj13);
				}
				return;
			}
		}
		else
		{
			bool flag12 = obj13 == null;
			flag = flag5;
			text = text2;
			if (!flag12)
			{
				obj13._0024RgafhA = Mode.None;
				return;
			}
		}
		goto IL_02dd;
		IL_02dd:
		ex2 = new NullReferenceException();
		goto IL_02eb;
		IL_02eb:
		// not recovered: Method not found @186C100
		object obj15;
		OutOfMemoryException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj10 = (_0024NUARFb)1;
			obj15 = obj12;
		}
		else
		{
			bool flag13 = (nint)text != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag13)
			{
				goto IL_04ad;
			}
			// not recovered: Method not found @3AE3D70
			object obj16 = default;
			obj15 = obj16;
			// not recovered: Method not found @3AE3D80
			obj12 = obj16;
		}
		// not recovered: Method not found @27B0764
		bool flag14 = obj15 == null;
		obj11 = obj10;
		text = null;
		ex2 = ex;
		if (flag14)
		{
			goto IL_019d;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text = null;
		ex3 = ex5;
		goto IL_04ad;
		IL_04ad:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_019d:
		bool flag15 = obj11 == null;
		object obj17 = !flag15;
		obj10 = obj11;
		if (obj17 == null)
		{
			_0024LVRkuk();
			obj10 = obj11;
			flag5 = flag;
			goto IL_01ee;
		}
		goto IL_02eb;
	}

	[Token(Token = "0x6000AC2")]
	[Address(RVA = "0x195AE6C", Offset = "0x1956E6C", Length = "0x110")]
	private void _0024PqXfBD()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v66 @ X19_v3 (UnityEngine.Object)+118]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v126 @ X8_v10+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v126 @ X8_v10+18]
		object obj6 = 0 & 0xFFFFFFFFL;
		object obj7 = obj5 + 32;
		object obj8 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj9 = !flag;
			if (obj9 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v120 @ X10_v5+v133 @ X9_v5*8]
			if ((nint)0 != 0)
			{
				_ = 0;
			}
			// not recovered: Unmanaged memory load: [v126 @ X8_v10+18]
			obj6 = 0;
			obj8++;
			object obj10 = obj8;
			// not recovered: Unmanaged memory load: [v126 @ X8_v10+18]
			if ((nint)obj10 >= 0)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000AC3")]
	[Address(RVA = "0x1958B2C", Offset = "0x1954B2C", Length = "0x858")]
	private unsafe void _0024wnHGgE(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		_0024NUARFb obj3 = (_0024NUARFb)0;
		// not recovered: Unmanaged memory load: [v105 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		bool flag = obj4 == null;
		_0024NUARFb obj7 = default;
		_0024NUARFb obj6 = obj7;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		float num = _1;
		string text = null;
		_0024NUARFb obj8;
		float num4 = default;
		float num6 = default;
		_0024NUARFb obj21;
		Blades blades;
		int num8;
		int num2 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v110 @ X20_v3 (UnityEngine.Object)+128]
			if ((nint)0 == _0024zRzbjN)
			{
				obj3 = (_0024NUARFb)(this + 312);
				obj8 = obj7;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				num = _1;
				UnityEngine.Object obj9 = _0024TdJmZy;
				GorillaBodyRig gorillaBodyRig = _0024RNniif;
				bool flag2 = obj9 != gorillaBodyRig;
				bool flag3 = !flag2;
				num2 = 0;
				text = (string)(object)gorillaBodyRig;
				if (!flag3)
				{
					GorillaBodyRig gorillaBodyRig2 = _0024RNniif;
					_0024TdJmZy = gorillaBodyRig2;
					// not recovered: Method not found @1833880
					string _2 = _0024TuhcKq;
					_0024GLSEum obj10 = _0024trfycI(_2);
					bool flag4 = _0024TdJmZy;
					bool flag5 = !flag4;
					num2 = 0;
					text = null;
					if (!flag5)
					{
						bool flag6 = obj10 == null;
						obj6 = obj8;
						num2 = 0;
						text = null;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj11 = 0;
							float num3 = num4;
							float num5 = num6;
							object obj13 = default;
							object obj12 = obj13;
							byte b = default;
							bool flag7 = b != 0;
							int num7 = 0;
							object obj14 = 1;
							string text2 = null;
							while (true)
							{
								int[] array = obj10._0024YwbQAO;
								bool flag8 = obj10._0024YwbQAO == null;
								num4 = num3;
								num6 = num5;
								obj13 = obj12;
								b = (flag7 ? ((byte)1) : ((byte)0));
								obj6 = obj8;
								num2 = num7;
								text = text2;
								if (flag8)
								{
									break;
								}
								bool flag9 = num7 < array.Length;
								object obj15 = !flag9;
								num4 = num3;
								num6 = num5;
								obj13 = obj14;
								b = (flag7 ? ((byte)1) : ((byte)0));
								obj6 = obj8;
								num2 = num7;
								text = text2;
								if (obj15 == null)
								{
									object obj16 = obj10._0024YwbQAO + num7;
									// not recovered: Unmanaged memory load: [v1339 @ X8_v50+20]
									if ((nint)0 >= (nint)1)
									{
										object obj17 = obj11;
										// not recovered: Unmanaged memory load: [v1348 @ X8_v53+98]
										object obj18 = 0;
										// not recovered: Unmanaged memory load: [v1352 @ X8_v54+4]
										num5 = 0f;
										// not recovered: Unmanaged memory load: [v1352 @ X8_v54+8]
										num3 = 0f;
										_0024bUHiBi((GorillaBodyRig)(object)obj3, obj10, num7, (Vector3)obj18, _5: false);
										flag7 = false;
										num = (float)obj18;
										text2 = (string)(object)obj10;
									}
									object obj19 = obj14 & 1;
									bool flag10 = obj19 == null;
									object obj20 = !flag10;
									num4 = num3;
									num6 = num5;
									obj13 = obj14;
									b = (flag7 ? ((byte)1) : ((byte)0));
									num2 = 1;
									text = text2;
									obj12 = obj14;
									num7 = 1;
									obj14 = 0;
									if (obj20 != null)
									{
										continue;
									}
									goto IL_07be;
								}
								goto IL_0f4f;
							}
						}
						goto IL_0f41;
					}
				}
				goto IL_07be;
			}
			// not recovered: Unmanaged memory load: [v110 @ X20_v3 (UnityEngine.Object)+128]
			_0024zRzbjN = 0;
			string text3 = _0024TuhcKq;
			obj21 = _0024MUlESL(text3);
			bool flag11 = obj21 == null;
			obj6 = obj7;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			num = _1;
			text = text3;
			if (!flag11)
			{
				Mode mode = obj21._0024RgafhA;
				bool flag12 = obj21._0024RgafhA != Mode.Held;
				text = text3;
				bool flag13 = (byte)(int)obj21 != 0;
				if (!flag12)
				{
					string text4 = _0024TuhcKq;
					flag13 = obj21._0024XKlEqu == text4;
					bool flag14 = !flag13;
					object obj22 = !flag14;
					num2 = 0;
					blades = (Blades)flag13;
					if (obj22 != null)
					{
						goto IL_0214;
					}
					mode = obj21._0024RgafhA;
					num2 = 0;
					text = text4;
				}
				object obj23 = mode - 2;
				bool flag15 = (nint)obj23 < 2;
				object obj24 = !flag15;
				object obj25 = obj23 - 2;
				bool flag16 = obj25 == null;
				object obj26 = !flag16;
				object obj27 = obj24 & obj26;
				blades = (Blades)flag13;
				num8 = num2;
				if (obj27 == null)
				{
					goto IL_0214;
				}
				goto IL_0236;
			}
		}
		goto IL_0f41;
		IL_0f7a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0f88;
		IL_0fac:
		NullReferenceException ex2 = new NullReferenceException();
		object obj28;
		object obj29 = default;
		NullReferenceException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = (_0024NUARFb)1;
			obj28 = obj29;
		}
		else
		{
			bool flag17 = (nint)text != 1;
			ex3 = ex2;
			if (flag17)
			{
				goto IL_13e3;
			}
			// not recovered: Method not found @3AE3D70
			object obj30 = default;
			obj28 = obj30;
			// not recovered: Method not found @3AE3D80
			obj29 = obj30;
		}
		// not recovered: Method not found @27B0764
		bool flag18 = obj28 == null;
		object obj31 = !flag18;
		Blades blades2 = default;
		NullReferenceException ex4;
		object obj32;
		NullReferenceException ex5;
		if (obj31 == null)
		{
			blades2 = (Blades)(object)ex4;
			text = null;
			ex5 = ex4;
			obj32 = 0;
			goto IL_13f2;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex3 = (NullReferenceException)(object)ex6;
		text = null;
		goto IL_13e3;
		IL_0f96:
		NullReferenceException ex7 = new NullReferenceException();
		ex4 = (NullReferenceException)(object)blades2;
		goto IL_0fac;
		IL_07be:
		// not recovered: Unmanaged memory load: [v110 @ X20_v3 (UnityEngine.Object)+E0]
		bool flag19 = (nint)0 == 0;
		object obj33 = !flag19;
		if (obj33 != null || _0024fVCjSD > _1)
		{
			return;
		}
		num = _1 + 0.5f;
		_0024fVCjSD = num;
		bool flag20 = _0024LzQUwC == null;
		obj6 = obj8;
		float num9 = default;
		if (!flag20)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj34 = 0;
			text = (string)obj34;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag21 = values == null;
			obj6 = obj8;
			if (!flag21)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj35 = 0;
				num9 = 0f;
				object obj13 = 0;
				object obj11 = 0;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
				num = (float)enumerator3;
				obj3 = null;
				while (enumerator.MoveNext())
				{
					bool flag22 = obj8 == null;
					obj6 = null;
					enumerator = enumerator3;
					obj29 = 0;
					blades2 = (Blades)(&enumerator);
					text = null;
					if (flag22)
					{
						goto IL_0f5d;
					}
					if (obj8._0024RgafhA != Mode.Stuck)
					{
						continue;
					}
					string text5 = _0024TuhcKq;
					bool flag23 = obj8._0024KwZDrl != text5;
					bool flag24 = !flag23;
					object obj36 = !flag24;
					num2 = 0;
					if (obj36 != null)
					{
						continue;
					}
					GorillaBodyRig gorillaBodyRig3 = _0024RNniif;
					bool flag25 = obj8._0024GjEKxJ != gorillaBodyRig3;
					bool flag26 = !flag25;
					object obj37 = !flag26;
					num2 = 0;
					if (obj37 != null)
					{
						continue;
					}
					obj3 = (_0024NUARFb)(object)obj8._0024FhUNUQ;
					num = stuckBleed * 0.5f;
					num9 += num;
					bool flag27 = obj8._0024CnccRu;
					bool flag28 = !flag27;
					num2 = 0;
					if (flag28)
					{
						continue;
					}
					bool flag29 = obj11 == null;
					object obj38 = !flag29;
					if (obj38 == null)
					{
						obj11 = 1;
					}
					bool flag30 = WarCorpse._0024RDPaOs;
					bool flag31 = !flag30;
					num2 = 0;
					if (flag31)
					{
						continue;
					}
					bool flag32 = (object)obj8._0024CnccRu == null;
					obj6 = null;
					enumerator = enumerator3;
					obj29 = 0;
					blades2 = (Blades)(&enumerator);
					num2 = 0;
					text = null;
					if (flag32)
					{
						goto IL_0f88;
					}
					Transform transform = obj8._0024CnccRu.transform;
					bool flag33 = (object)transform == null;
					obj6 = null;
					enumerator = enumerator3;
					obj29 = 0;
					blades2 = (Blades)(&enumerator);
					num2 = 0;
					text = null;
					if (flag33)
					{
						goto IL_0f96;
					}
					Vector3 position = transform.position;
					bool flag34 = (object)obj8._0024CnccRu == null;
					obj6 = null;
					enumerator = enumerator3;
					obj29 = 0;
					ex4 = (NullReferenceException)(&enumerator);
					num2 = 0;
					text = null;
					if (!flag34)
					{
						Transform transform2 = obj8._0024CnccRu.transform;
						bool flag35 = (object)transform2 == null;
						obj6 = null;
						enumerator = enumerator3;
						obj29 = 0;
						blades2 = (Blades)(&enumerator);
						num2 = 0;
						text = null;
						if (!flag35)
						{
							Vector3 forward = transform2.forward;
							object obj39 = obj35;
							// not recovered: Unmanaged memory load: [v1504 @ X8_v42+98]
							object obj40 = 0;
							bool flag36 = obj13 == null;
							object obj41 = !flag36;
							if (obj41 == null)
							{
								obj13 = 1;
							}
							float num10 = bladeEnd - stabDepth;
							float num11 = num * num10;
							float num12 = num6 * num10;
							float num13 = num4 * num10;
							Vector3 vector = (Vector3)(num + num11);
							float num14 = num6 + num12;
							float num15 = num4 + num13;
							// not recovered: Unmanaged memory load: [v1507 @ X8_v43+24]
							nint num16 = 0;
							// not recovered: Unmanaged memory load: [A1D9F8]
							GunFX._0024qtYPYC(vector, (Vector3)num16, 0f);
							num4 = num15;
							num6 = num14;
							num = (float)vector;
							num2 = 0;
							continue;
						}
						goto IL_0f7a;
					}
					goto IL_0fac;
				}
				// not recovered: Method not found @27B0764
				obj6 = null;
				enumerator = enumerator3;
				obj29 = 0;
				blades2 = (Blades)(&enumerator);
				text = null;
				ex5 = (NullReferenceException)(&enumerator);
				obj32 = 19;
				goto IL_13f2;
			}
		}
		goto IL_0f41;
		IL_13e3:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0f6b:
		// not recovered: Method not found @186C100
		goto IL_0f7a;
		IL_13bb:
		_0024GLSEum obj42;
		string text6 = obj42._0024FvuQGC;
		goto IL_136a;
		IL_0214:
		blades._0024iNCiJz(obj21);
		num8 = num2;
		text = (string)(object)obj21;
		goto IL_0236;
		IL_0236:
		bool flag37 = _0024LzQUwC == null;
		obj6 = obj7;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		num = _1;
		num2 = num8;
		obj3 = obj21;
		float num17 = default;
		if (!flag37)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj43 = 0;
			text = (string)obj43;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag38 = values2 == null;
			obj6 = obj7;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			num = _1;
			num2 = num8;
			obj3 = obj21;
			if (!flag38)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = values2.GetEnumerator();
				obj3 = obj21;
				while (enumerator.MoveNext())
				{
					if (obj7 != null)
					{
						string text7 = _0024TuhcKq;
						bool flag39 = obj7._0024FhUNUQ != text7;
						bool flag40 = !flag39;
						num8 = 0;
						obj3 = obj7;
						if (flag40)
						{
							continue;
						}
						string text8 = _0024TuhcKq;
						bool flag41 = obj7._0024XKlEqu == text8;
						bool flag42 = !flag41;
						Blades blades3 = (Blades)flag41;
						if (flag42)
						{
							string text9 = _0024TuhcKq;
							bool flag43 = obj7._0024KwZDrl == text9;
							bool flag44 = !flag43;
							num8 = 0;
							obj3 = obj7;
							if (flag44)
							{
								continue;
							}
							GorillaBodyRig gorillaBodyRig4 = _0024RNniif;
							bool flag45 = obj7._0024GjEKxJ == gorillaBodyRig4;
							bool flag46 = !flag45;
							num8 = 0;
							obj3 = obj7;
							if (flag46)
							{
								continue;
							}
							blades3 = (Blades)flag45;
						}
						blades3._0024iNCiJz(obj7);
						_0024iyqmxv(Say.Back, obj7._0024FhUNUQ, 0);
						byte b = 0;
						num8 = (int)obj7._0024FhUNUQ;
						obj3 = obj7;
						continue;
					}
					goto IL_0ef8;
				}
				// not recovered: Method not found @27B0764
				obj6 = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num17;
				obj29 = 0;
				num = num17;
				blades2 = (Blades)(&enumerator);
				num2 = num8;
				text = null;
				ex5 = (NullReferenceException)(&enumerator);
				goto IL_0f6b;
			}
		}
		goto IL_0f41;
		IL_0f5d:
		ex5 = new NullReferenceException();
		goto IL_0f6b;
		IL_0f88:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0f96;
		IL_13f2:
		bool flag47 = obj6 == null;
		object obj44 = !flag47;
		if (obj44 == null)
		{
			if ((nint)obj32 != 19)
			{
				bool flag48 = obj32 == null;
				object obj45 = !flag48;
				if (obj45 != null)
				{
					return;
				}
			}
			string text10 = _0024TuhcKq;
			obj42 = _0024trfycI(text10);
			bool flag49 = obj42 == null;
			text = text10;
			if (!flag49)
			{
				int[] array2 = obj42._0024YwbQAO;
				bool flag50 = obj42._0024YwbQAO == null;
				text = text10;
				if (!flag50)
				{
					bool flag51 = array2.Length == 1;
					text = text10;
					if (!flag51)
					{
						bool flag52 = array2.Length == 0;
						text = text10;
						if (!flag52)
						{
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							int num18 = array2[0] & 1;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							object obj46 = num18 - array2[0];
							object obj47;
							if ((nint)obj46 != 1)
							{
								bool flag53 = (nint)obj46 != 2;
								text6 = (string)(object)obj3;
								if (flag53)
								{
									goto IL_136a;
								}
								obj47 = this + 188;
							}
							else
							{
								float num19 = _1 - obj42._0024eaBKOx;
								if (!(num19 < armBleedTime))
								{
									goto IL_13bb;
								}
								obj47 = this + 180;
							}
							double num20 = (double)obj47 * 0.5;
							double num21 = (double)num9 + num20;
							num9 = (float)num21;
							goto IL_13bb;
						}
					}
					goto IL_0f4f;
				}
			}
			goto IL_0f41;
		}
		goto IL_0f6b;
		IL_136a:
		if (num9 > 0f)
		{
			string text11 = _0024TuhcKq;
			bool flag54 = text6 == text11;
			bool flag55 = !flag54;
			object obj48 = !flag55;
			object obj49 = ~obj48;
			string _3 = ((obj49 != null) ? text6 : null);
			((WarNet)obj4)._0024OFuLbj(_3, num9);
		}
		return;
		IL_0f4f:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		goto IL_0f5d;
		IL_0ef8:
		NullReferenceException ex10 = new NullReferenceException();
		obj6 = null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num17;
		obj29 = 0;
		num = num17;
		blades2 = (Blades)(&enumerator);
		num2 = num8;
		text = null;
		obj3 = obj7;
		goto IL_0f41;
		IL_0f41:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0f4f;
	}

	[Token(Token = "0x6000AC4")]
	[Address(RVA = "0x195AF7C", Offset = "0x1956F7C", Length = "0x8C")]
	private void _0024LVRkuk()
	{
		string _ = _0024TuhcKq;
		_0024GLSEum obj = _0024trfycI(_);
		if (obj != null && obj._0024YwbQAO != null)
		{
			int[] array = default;
			array[0] = 0;
			GorillaBodyRig _2 = _0024RNniif;
			Stump._0024rMgyQk(_2);
			return;
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AC5")]
	[Address(RVA = "0x195B21C", Offset = "0x195721C", Length = "0x2C")]
	private Transform _0024WWPMoD(GorillaBodyRig _1, int _2)
	{
		if (_2 != 0)
		{
			if ((object)_1 != null)
			{
				return (Transform)(_1 + 120);
			}
		}
		else if ((object)_1 != null)
		{
			return (Transform)(_1 + 96);
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000AC6")]
	[Address(RVA = "0x1957568", Offset = "0x1953568", Length = "0x24C")]
	private GameObject _0024bCgbwM(_0024NUARFb _1, bool _2)
	{
		object obj;
		GameObject result;
		if (_2)
		{
			if (_1 != null)
			{
				obj = _1 + 112;
				bool flag = (UnityEngine.Object)obj;
				bool flag2 = !flag;
				object obj2 = !flag2;
				if (obj2 == null)
				{
					GameObject gameObject = _0024gBGSlK();
					obj = gameObject;
					// not recovered: Method not found @1833880
					if (obj == null)
					{
						goto IL_0472;
					}
					// not recovered: Unmanaged memory load: [3CD5508]
					object obj3 = 0;
					// not recovered: Method not found @1E8AEEC
					object obj4 = _1 + 120;
					object obj5 = default;
					obj4 = obj5;
					// not recovered: Method not found @1833880
				}
				if (obj != null)
				{
					bool activeSelf = ((GameObject)obj).activeSelf;
					bool flag3 = !activeSelf;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						if (obj == null)
						{
							goto IL_0472;
						}
						((GameObject)obj).SetActive(true);
					}
					if (!(_1._0024lnwWgp > 0f) && !(_1._0024lZzdRm > 0f))
					{
						goto IL_037a;
					}
					float deltaTime = Time.deltaTime;
					float num = deltaTime / 1.1107041E+09f;
					double num2 = 0.0 - (double)_1._0024lnwWgp;
					bool flag4 = num2 < 0.0;
					object obj7 = num2 ^ num2;
					object obj8 = num2 & obj7;
					bool flag5 = (nint)obj8 < 0;
					float num3 = 0f - num;
					bool flag6 = flag4 == flag5;
					object obj9 = !flag6;
					object obj10 = ~obj9;
					float num4 = ((obj10 != null) ? num : num3);
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					float num5 = _1._0024lnwWgp + num4;
					bool flag7 = num3 < num;
					object obj11 = !flag7;
					float num6 = num3 - num;
					bool flag8 = num6 == 0f;
					object obj12 = !flag8;
					object obj13 = obj11 & obj12;
					object obj14 = ~obj13;
					_1._0024lZzdRm = (_1._0024lnwWgp = ((obj14 != null) ? 0f : num5));
					if ((object)_1._0024cVJMhK != null)
					{
						_1._0024cVJMhK.GetPropertyBlock(_0024YeKBhk);
						float num7 = _1._0024lnwWgp;
						// not recovered: Unmanaged memory load: [A1DCE0]
						float num8 = num7 * 0f;
						bool flag9 = num8 < 0f;
						double num9 = 0.0;
						if (!flag9)
						{
							bool flag10 = !((double)num8 > 1.0);
							num9 = num8;
							if (!flag10)
							{
								num9 = 1.0;
							}
						}
						if (_0024YeKBhk != null)
						{
							// not recovered: Unmanaged memory load: [3CD5510]
							object obj15 = 0;
							_0024YeKBhk.SetFloat((string)obj15, (float)num9);
							if ((object)_1._0024cVJMhK != null)
							{
								_1._0024cVJMhK.SetPropertyBlock(_0024YeKBhk);
								goto IL_037a;
							}
						}
					}
				}
			}
		}
		else if (_1 != null)
		{
			bool flag11 = _1._0024CnccRu;
			bool flag12 = !flag11;
			result = null;
			if (!flag12)
			{
				if ((object)_1._0024CnccRu == null)
				{
					goto IL_0472;
				}
				bool activeSelf2 = _1._0024CnccRu.activeSelf;
				bool flag13 = !activeSelf2;
				result = null;
				if (!flag13)
				{
					if ((object)_1._0024CnccRu == null)
					{
						goto IL_0472;
					}
					_1._0024CnccRu.SetActive(value: false);
					result = null;
				}
			}
			goto IL_057d;
		}
		goto IL_0472;
		IL_037a:
		result = (GameObject)obj;
		goto IL_057d;
		IL_057d:
		return result;
		IL_0472:
		return (GameObject)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000AC7")]
	[Address(RVA = "0x195B248", Offset = "0x1957248", Length = "0x254")]
	private void _0024MQsgpe(_0024NUARFb _1, Transform _2, float _3, bool _4)
	{
		GameObject gameObject2;
		if (_4)
		{
			bool _5 = _2;
			GameObject gameObject = _0024bCgbwM(_1, _5);
			gameObject2 = gameObject;
		}
		else
		{
			GameObject gameObject3 = _0024bCgbwM(_1, _2: false);
			gameObject2 = gameObject3;
		}
		if ((bool)gameObject2)
		{
			Transform transform = gameObject2.transform;
			Vector3 vector = _0024wygwer(_2, _3, hip);
			float num = _3;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num2 = num * 0f;
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num3 = (float)hipTurn * num2;
			// not recovered: Unmanaged memory load: [this @ X0 (Blades)+6C]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj = num4 * 0;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [this @ X0 (Blades)+60]
			float num5 = 0f * num3;
			float num6 = num2;
			// not recovered: Unmanaged memory load: [this @ X0 (Blades)+60]
			float num7 = num6 * 0f;
			// not recovered: Unmanaged memory load: [this @ X0 (Blades)+5C]
			object obj2 = 0 * obj;
			float num8 = num5 + num7;
			Vector3 vector2 = hip;
			// not recovered: Unmanaged memory load: [this @ X0 (Blades)+6C]
			object obj3 = vector2 * 0;
			float num9 = (float)obj3 + num8;
			Quaternion rotation = (Quaternion)(num9 - obj2);
			transform.SetPositionAndRotation((Vector3)_3, rotation);
		}
	}

	[Token(Token = "0x6000AC8")]
	[Address(RVA = "0x195B49C", Offset = "0x195749C", Length = "0x1D0")]
	private bool _0024iXTgrA(_0024NUARFb _1)
	{
		bool flag;
		if (_1 != null)
		{
			flag = _1._0024lQxBLT;
			if (!flag)
			{
				goto IL_0271;
			}
			if ((object)_1._0024lQxBLT != null)
			{
				GameObject gameObject = _1._0024lQxBLT.gameObject;
				if ((object)gameObject != null)
				{
					bool activeInHierarchy = gameObject.activeInHierarchy;
					GameObject gameObject2 = _0024bCgbwM(_1, activeInHierarchy);
					if (!gameObject2)
					{
						goto IL_0271;
					}
					if ((object)gameObject2 != null)
					{
						Transform transform = gameObject2.transform;
						if ((object)_1._0024lQxBLT != null)
						{
							Vector3 position = _1._0024lQxBLT.position;
							if ((object)_1._0024lQxBLT != null)
							{
								Quaternion rotation = _1._0024lQxBLT.rotation;
								Quaternion quaternion = default;
								Vector3 vector = quaternion * _1._0024OOKYvw;
								if ((object)_1._0024lQxBLT != null)
								{
									Quaternion rotation2 = _1._0024lQxBLT.rotation;
									if ((object)transform != null)
									{
										object obj2 = default;
										object obj = obj2 * _1._0024pmVsbq;
										// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+68]
										object obj3 = quaternion * 0;
										object obj4 = obj3 + obj;
										// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+64]
										object obj6 = default;
										object obj5 = obj6 * 0;
										Vector3 position2 = (Vector3)(quaternion + quaternion);
										// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+60]
										object obj8 = default;
										object obj7 = obj8 * 0;
										object obj9 = obj4 + obj5;
										Quaternion rotation3 = (Quaternion)(obj9 - obj7);
										transform.SetPositionAndRotation(position2, rotation3);
										goto IL_0271;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0271:
		return flag;
	}

	[Token(Token = "0x6000AC9")]
	[Address(RVA = "0x195B66C", Offset = "0x195766C", Length = "0x4C0")]
	private void _0024AFHhvX(_0024NUARFb _1, GorillaBodyRig _2, Transform _3, int _4, bool _5)
	{
		GameObject gameObject = _0024bCgbwM(_1, _2: true);
		object obj;
		object obj2;
		if (_4 != 0)
		{
			obj = _2 + 276;
			obj2 = _2 + 284;
		}
		else
		{
			obj = _2 + 264;
			obj2 = _2 + 272;
		}
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v390 @ X0_v8+98]
		object obj5 = 0;
		object obj8;
		object obj9;
		if ((bool)(UnityEngine.Object)obj5)
		{
			object obj6 = obj3;
			// not recovered: Unmanaged memory load: [v236 @ X0_v34+98]
			object obj7 = 0;
			obj8 = obj7 + 60;
			obj9 = obj7 + 68;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v408 @ X8_v15+98]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [v408 @ X8_v15+98]
			obj9 = (nint)0 + (nint)8;
		}
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		Quaternion rotation = _3.rotation;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj12 = obj2;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj13 = obj12 * 0;
		object obj14 = default;
		Vector3 vector = (Vector3)(obj * obj14);
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		object obj15 = obj9;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj16 = obj15 * 0;
		Vector3 vector2 = (Vector3)(obj8 * obj14);
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		object obj17 = holdTurn * obj14;
		// not recovered: Unmanaged memory load: [this @ X0 (Blades)+78]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj18 = num * 0;
		Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
		object obj20 = default;
		object obj19 = obj20 * obj20;
		object obj21 = obj20 * vector;
		object obj23 = default;
		object obj22 = obj20 * obj23;
		object obj24 = obj20 * obj13;
		object obj25 = obj8 * vector;
		object obj26 = obj8 * obj20;
		object obj27 = obj23 * obj20;
		object obj29 = default;
		object obj28 = obj29 * obj20;
		bool _6 = _4 == 0;
		object obj30 = obj23 * obj13;
		object obj31 = obj19 - obj25;
		object obj32 = obj29 * obj13;
		object obj33 = obj21 + obj26;
		object obj34 = obj29 * obj23;
		object obj35 = obj22 + obj27;
		object obj36 = obj8 * obj13;
		object obj37 = obj24 + obj28;
		object obj38 = obj23 * vector;
		object obj39 = obj23 * obj23;
		object obj40 = obj31 - obj32;
		object obj41 = obj34 + obj33;
		object obj42 = obj29 * vector;
		object obj43 = obj36 + obj35;
		object obj44 = obj8 * obj23;
		object obj45 = obj38 + obj37;
		object obj46 = obj40 - obj39;
		object obj47 = obj41 - obj30;
		object obj48 = obj43 - obj42;
		object obj49 = obj45 - obj44;
		object obj50 = obj46 * obj20;
		object obj51 = obj46 * vector2;
		object obj52 = obj47 * vector2;
		object obj53 = obj47 * obj20;
		object obj54 = obj46 * obj23;
		object obj55 = obj48 * obj20;
		object obj56 = obj46 * obj16;
		object obj57 = obj49 * obj20;
		object obj58 = obj49 * obj16;
		object obj59 = obj49 * obj23;
		object obj60 = obj50 - obj52;
		object obj61 = obj51 + obj53;
		object obj62 = obj47 * obj16;
		object obj63 = obj54 + obj55;
		object obj64 = obj48 * vector2;
		object obj65 = obj48 * obj23;
		object obj66 = obj56 + obj57;
		object obj67 = obj48 * obj16;
		object obj68 = obj49 * vector2;
		object obj69 = obj47 * obj23;
		object obj70 = obj60 - obj58;
		object obj71 = obj59 + obj61;
		object obj72 = obj62 + obj63;
		object obj73 = obj64 + obj66;
		object obj74 = obj70 - obj65;
		object obj75 = obj71 - obj67;
		object obj76 = obj72 - obj68;
		object obj77 = obj73 - obj69;
		object obj78 = obj74 * obj17;
		object obj79 = obj75 * obj20;
		object obj80 = obj77 * obj23;
		object obj81 = obj77 * obj17;
		object obj82 = obj76 * obj18;
		object obj83 = obj78 + obj79;
		object obj84 = obj80 + obj83;
		Quaternion quaternion4 = (Quaternion)(obj84 - obj82);
		Transform transform = gameObject.transform;
		Vector3 vector3 = _2._0024AursQd(_6);
		Vector3 vector4 = quaternion4 * (Vector3)0;
		Vector3 position = (Vector3)(obj81 + quaternion4);
		transform.SetPositionAndRotation(position, quaternion4);
		if (_5)
		{
			bool _7 = _4 == 0;
			Transform _8 = gameObject.transform;
			_2._0024yAOwPW(_7, _8, shape, 1f, 1f);
		}
	}

	[Token(Token = "0x6000ACA")]
	[Address(RVA = "0x1959384", Offset = "0x1955384", Length = "0x5D4")]
	private unsafe void _0024YFuqXG(float _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v110 @ X0_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj3;
		GorillaBodyRig gorillaBodyRig = _0024RNniif;
		Camera main = Camera.main;
		object obj6 = obj4;
		// not recovered: Unmanaged memory load: [v138 @ X0_v14+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		bool flag = _0024RDPaOs;
		bool flag2 = _0024LzQUwC == null;
		bool flag4 = default;
		bool flag3 = flag4;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		bool flag5 = false;
		float num2;
		float num3 = default;
		object obj11 = default;
		object obj22 = default;
		float num8;
		NullReferenceException ex = default;
		float num9 = default;
		object obj23;
		NullReferenceException ex8;
		nint num = default;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj9 = 0;
			num = (nint)obj9;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag6 = values == null;
			flag3 = flag4;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			flag5 = flag;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [3CD47C0]
				object obj10 = 0;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
				flag5 = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				num2 = num3;
				obj11 = 0;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = default;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = enumerator4;
				bool flag7 = flag4;
				while (enumerator.MoveNext())
				{
					float num5;
					if (flag4)
					{
						string text = ((_0024NUARFb)flag4)._0024FhUNUQ;
						string text2 = _0024TuhcKq;
						object obj12;
						object obj13;
						bool flag9;
						bool flag13;
						if (((_0024NUARFb)flag4)._0024FhUNUQ == text2)
						{
							bool flag8 = ((_0024NUARFb)flag4)._0024RgafhA < Mode.Hip;
							obj12 = !flag8;
							obj13 = ((_0024NUARFb)flag4)._0024RgafhA - 1;
							flag9 = obj13 == null;
							bool flag10 = ((_0024NUARFb)flag4)._0024RgafhA != Mode.Hip;
							flag7 = (byte)((_0024NUARFb)flag4)._0024RgafhA != 0;
							if (!flag10)
							{
								bool flag11 = obj11 == null;
								object obj14 = !flag11;
								flag7 = (byte)((_0024NUARFb)flag4)._0024RgafhA != 0;
								if (obj14 == null)
								{
									object obj15 = obj10;
									// not recovered: Unmanaged memory load: [v821 @ X0_v104+DC]
									flag7 = false;
									obj11 = 1;
								}
								Transform transform2;
								if ((bool)main)
								{
									bool flag12 = (object)main == null;
									flag13 = false;
									num = unchecked((nint)null);
									if (flag12)
									{
										goto IL_0b52;
									}
									Transform transform = main.transform;
									transform2 = transform;
								}
								else
								{
									transform2 = null;
								}
								bool flag14 = (UnityEngine.Object)obj3;
								bool flag15 = !flag14;
								float num4 = 0f;
								if (!flag15)
								{
									bool flag16 = obj3 == null;
									flag13 = false;
									text = (string)(object)transform2;
									enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
									num = unchecked((nint)null);
									if (flag16)
									{
										goto IL_0b44;
									}
									// not recovered: Unmanaged memory load: [v103 @ X21_v5 (UnityEngine.Object)+1D8]
									num4 = 0f;
								}
								_0024MQsgpe((_0024NUARFb)flag4, transform2, num4, flag5);
								GorillaBodyRig gorillaBodyRig2 = (GorillaBodyRig)flag5;
								enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num4;
							}
						}
						string text3 = _0024TuhcKq;
						if (((_0024NUARFb)flag4)._0024FhUNUQ == text3)
						{
							bool flag17 = ((_0024NUARFb)flag4)._0024RgafhA == Mode.None;
							object obj16 = !flag17;
							flag7 = (byte)((_0024NUARFb)flag4)._0024RgafhA != 0;
							if (obj16 == null)
							{
								GameObject gameObject = _0024bCgbwM((_0024NUARFb)flag4, _2: false);
								flag7 = (byte)((_0024NUARFb)flag4)._0024RgafhA != 0;
							}
						}
						text = (string)((flag4 ? 1 : 0) + 32);
						string text4 = _0024TuhcKq;
						bool flag18 = text != text4;
						bool flag19 = !flag18;
						object obj17 = !flag19;
						flag13 = false;
						if (obj17 != null)
						{
							continue;
						}
						bool flag20 = obj11 == null;
						object obj18 = !flag20;
						if (obj18 == null)
						{
							object obj19 = obj10;
							// not recovered: Unmanaged memory load: [v868 @ X0_v90+DC]
							flag7 = false;
							obj11 = 1;
						}
						bool flag21 = (UnityEngine.Object)obj3;
						bool flag22 = !flag21;
						flag13 = false;
						if (flag22)
						{
							continue;
						}
						bool flag23 = gorillaBodyRig;
						bool flag24 = !flag23;
						flag13 = false;
						if (flag24)
						{
							continue;
						}
						bool flag25 = obj3 == null;
						flag13 = false;
						num5 = (float)enumerator3;
						num = unchecked((nint)null);
						if (flag25)
						{
							goto IL_0b68;
						}
						// not recovered: Unmanaged memory load: [v103 @ X21_v5 (UnityEngine.Object)+118]
						object obj20 = 0;
						// not recovered: Unmanaged memory load: [v103 @ X21_v5 (UnityEngine.Object)+118]
						bool flag26 = (nint)0 == 0;
						flag13 = false;
						num = unchecked((nint)null);
						if (flag26)
						{
							goto IL_0b36;
						}
						int num6 = ((_0024NUARFb)flag4)._0024bqKxRD;
						// not recovered: Unmanaged memory load: [v614 @ X8_v38+18]
						bool flag27 = (nint)num6 < (nint)0;
						obj12 = !flag27;
						int num7 = ((_0024NUARFb)flag4)._0024bqKxRD;
						// not recovered: Unmanaged memory load: [v614 @ X8_v38+18]
						obj13 = (nint)num7 - (nint)0;
						flag9 = obj13 == null;
						flag13 = false;
						num = unchecked((nint)null);
						if (obj12 == null)
						{
							// not recovered: Unmanaged memory load: [v103 @ X21_v5 (UnityEngine.Object)+118]
							flag7 = (byte)((nuint)0u + (nuint)((_0024NUARFb)flag4)._0024bqKxRD) != 0;
							// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
							GunHands._0024ZSYPRu obj21 = (GunHands._0024ZSYPRu)0;
							// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
							bool flag28 = (nint)0 == 0;
							flag13 = false;
							if (flag28)
							{
								continue;
							}
							bool flag29 = ((_0024NUARFb)flag4)._0024RgafhA < Mode.Held;
							obj12 = !flag29;
							obj13 = ((_0024NUARFb)flag4)._0024RgafhA - 2;
							flag9 = obj13 == null;
							bool flag10 = ((_0024NUARFb)flag4)._0024RgafhA != Mode.Held;
							Blades blades = (Blades)flag23;
							if (!flag10)
							{
								bool flag30 = (UnityEngine.Object)obj7;
								bool flag31 = !flag30;
								blades = (Blades)flag30;
								if (!flag31)
								{
									bool flag32 = obj7 == null;
									flag13 = false;
									flag3 = false;
									enumerator = enumerator4;
									obj22 = 0;
									num8 = (float)enumerator3;
									ex = (NullReferenceException)(&enumerator);
									num = unchecked((nint)null);
									if (flag32)
									{
										goto IL_0bd5;
									}
									// not recovered: Unmanaged memory load: [v141 @ X19_v5 (UnityEngine.Object)+E0]
									flag7 = false;
									// not recovered: Unmanaged memory load: [v141 @ X19_v5 (UnityEngine.Object)+E0]
									bool flag33 = (byte)(~(nuint)0u) != 0;
									blades = (Blades)flag30;
									if (!flag33)
									{
										// not recovered: Unmanaged memory load: [v347 @ X27_v13 (GunHands+$ZSYPRu)+120]
										num2 = 0f;
										obj21._0024hSIqcX = false;
										_0024UtvyeN((_0024NUARFb)flag4, obj21._0024XMoqKF, obj21._0024SMYvNF);
										flag13 = false;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)obj21._0024XMoqKF;
										continue;
									}
								}
							}
							flag7 = (byte)((_0024NUARFb)flag4)._0024RgafhA != 0;
							if (~(obj21._0024hSIqcX ? 1u : 0u) == 0)
							{
								bool flag34 = ((_0024NUARFb)flag4)._0024RgafhA < Mode.Stuck;
								obj12 = !flag34;
								obj13 = ((_0024NUARFb)flag4)._0024RgafhA - 3;
								if (((_0024NUARFb)flag4)._0024RgafhA != Mode.Stuck)
								{
									bool flag35 = ((_0024NUARFb)flag4)._0024RgafhA < Mode.Held;
									obj12 = !flag35;
									obj13 = ((_0024NUARFb)flag4)._0024RgafhA - 2;
									flag9 = obj13 == null;
									flag10 = ((_0024NUARFb)flag4)._0024RgafhA != Mode.Held;
									flag13 = false;
									if (!flag10)
									{
										if (flag)
										{
											GameObject gameObject2 = _0024bCgbwM((_0024NUARFb)flag4, _2: false);
											((_0024NUARFb)flag4)._0024AkayYn = false;
											flag13 = false;
											flag7 = flag;
											continue;
										}
										_0024AFHhvX((_0024NUARFb)flag4, gorillaBodyRig, obj21._0024MFsFaP, ((_0024NUARFb)flag4)._0024bqKxRD, _5: true);
										bool flag36 = flag4;
										// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
										_0024MQvUQP((_0024NUARFb)flag36, (GunHands._0024ZSYPRu)0, num9, num3);
										GorillaBodyRig gorillaBodyRig2 = (GorillaBodyRig)(object)obj21._0024MFsFaP;
										num2 = num3;
										// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
										flag13 = false;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)num9;
										flag7 = flag;
									}
								}
								else
								{
									bool flag37 = flag4;
									// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
									_0024RACJsp((_0024NUARFb)flag37, (GunHands._0024ZSYPRu)0, gorillaBodyRig);
									GorillaBodyRig gorillaBodyRig2 = gorillaBodyRig;
									// not recovered: Unmanaged memory load: [v509 @ X8_v37 (System.Boolean)+20]
									flag13 = false;
								}
							}
							else
							{
								bool flag38 = ((_0024NUARFb)flag4)._0024RgafhA < Mode.Stuck;
								obj12 = !flag38;
								obj13 = ((_0024NUARFb)flag4)._0024RgafhA - 3;
								flag9 = obj13 == null;
								if (((_0024NUARFb)flag4)._0024RgafhA == Mode.Stuck)
								{
									text = (string)0;
									// not recovered: Method not found @1833880
									flag13 = false;
								}
								else
								{
									blades._0024iNCiJz((_0024NUARFb)flag4);
									flag13 = false;
								}
							}
							continue;
						}
					}
					else
					{
						NullReferenceException ex2 = new NullReferenceException();
						num = unchecked((nint)null);
					}
					IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
					goto IL_0b36;
					IL_0b68:
					NullReferenceException ex4 = new NullReferenceException();
					num3 = num2;
					flag3 = false;
					enumerator = enumerator4;
					obj22 = 0;
					num9 = num5;
					ex = (NullReferenceException)(&enumerator);
					goto IL_0ba8;
					IL_0b36:
					NullReferenceException ex5 = new NullReferenceException();
					goto IL_0b44;
					IL_0b44:
					NullReferenceException ex6 = new NullReferenceException();
					goto IL_0b52;
					IL_0b52:
					NullReferenceException ex7 = new NullReferenceException();
					num5 = (float)enumerator3;
					goto IL_0b68;
				}
				// not recovered: Method not found @27B0764
				flag3 = false;
				enumerator = enumerator4;
				obj22 = 0;
				num9 = (float)enumerator3;
				ex = (NullReferenceException)(&enumerator);
				num = unchecked((nint)null);
				ex8 = (NullReferenceException)(&enumerator);
				obj23 = 15;
				goto IL_0e22;
			}
		}
		goto IL_0ba8;
		IL_0e22:
		bool flag39 = !flag3;
		object obj24 = !flag39;
		num3 = num2;
		if (obj24 == null)
		{
			if ((nint)obj23 != 15)
			{
				bool flag40 = obj23 == null;
				object obj25 = !flag40;
				if (obj25 != null)
				{
					return;
				}
			}
			bool flag41 = obj11 == null;
			object obj26 = !flag41;
			if (obj26 == null)
			{
			}
			bool flag42 = (UnityEngine.Object)obj7;
			if (!flag42)
			{
				return;
			}
			bool flag43 = obj7 == null;
			num3 = num2;
			num = unchecked((nint)null);
			if (!flag43)
			{
				// not recovered: Unmanaged memory load: [v141 @ X19_v5 (UnityEngine.Object)+E0]
				if ((nint)0 != 0)
				{
					((Blades)flag42)._0024PqXfBD();
				}
				return;
			}
			goto IL_0ba8;
		}
		goto IL_0bb6;
		IL_0ba8:
		ex8 = new NullReferenceException();
		goto IL_0bb6;
		IL_0dff:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0bb6:
		// not recovered: Method not found @186C100
		num2 = num3;
		num8 = num9;
		goto IL_0bd5;
		IL_0bd5:
		NullReferenceException ex9 = new NullReferenceException();
		object obj27;
		NullReferenceException ex10;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			flag3 = true;
			obj27 = obj22;
		}
		else
		{
			bool flag44 = num != 1;
			ex10 = ex9;
			if (flag44)
			{
				goto IL_0dff;
			}
			// not recovered: Method not found @3AE3D70
			object obj28 = default;
			obj27 = obj28;
			// not recovered: Method not found @3AE3D80
			obj22 = obj28;
		}
		// not recovered: Method not found @27B0764
		bool flag45 = obj27 == null;
		object obj29 = !flag45;
		if (obj29 == null)
		{
			num9 = num8;
			num = unchecked((nint)null);
			ex8 = ex;
			obj23 = 0;
			goto IL_0e22;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex10 = (NullReferenceException)(object)ex11;
		goto IL_0dff;
	}

	[Token(Token = "0x6000ACB")]
	[Address(RVA = "0x195C140", Offset = "0x1958140", Length = "0x3EC")]
	private void _0024RACJsp(_0024NUARFb _1, GunHands._0024ZSYPRu _2, GorillaBodyRig _3)
	{
		if (_0024iXTgrA(_1))
		{
			Transform transform = _1._0024CnccRu.transform;
			Vector3 position = transform.position;
			Vector3 forward = transform.forward;
			Vector3 forward2 = transform.forward;
			// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D99C]
			object obj = num * 0;
			// not recovered: Unmanaged memory load: [A1D99C]
			object obj3 = default;
			object obj2 = obj3 * 0;
			bool _4 = _2._0024hlTGix == 0;
			// not recovered: Unmanaged memory load: [A1D99C]
			object obj5 = default;
			object obj4 = obj5 * 0;
			// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
			object obj6 = 0 - obj;
			object obj7 = obj3 - obj2;
			object obj8 = obj5 - obj4;
			object obj9 = _2._0024qEJIHU - obj6;
			// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+108]
			object obj10 = 0 - obj7;
			// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
			object obj11 = 0 - obj8;
			object obj12 = obj3 * obj10;
			object obj13 = 0 - obj12;
			// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
			object obj14 = 0 * obj9;
			object obj15 = obj13 - obj14;
			object obj16 = obj5 * obj11;
			object obj17 = obj15 - obj16;
			_3._0024yAOwPW(_4, transform, shape, 1f, 1f);
			double num2 = (double)obj17 + (double)obj17;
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
			int _5 = _2._0024hlTGix;
			double num4 = num3;
			// not recovered: Unmanaged memory load: [A1DE4C]
			GunHands._0024HuNPDX(_5, (float)num4, 0f);
			Vector3 forward3 = transform.forward;
			// not recovered: Unmanaged memory load: [A1DD3C]
			if ((nint)obj17 > 0)
			{
				goto IL_0318;
			}
			// not recovered: Unmanaged memory load: [A1DFE0]
			if ((nint)obj17 > 0)
			{
				// not recovered: Unmanaged memory load: [A1DE4C]
				float num5 = 0f;
				// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+120]
				float num6 = num5 * 0f;
				object obj18 = 0f - num6;
				float num7 = (float)_2._0024XMoqKF * (float)num3;
				float num8 = (float)obj18 - num7;
				// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+124]
				object obj19 = 0 * obj5;
				float num9 = num8 - (float)obj19;
				// not recovered: Unmanaged memory load: [A1DE3C]
				if (num9 > 0f)
				{
					goto IL_0318;
				}
			}
			object obj20 = obj9 * obj9;
			object obj21 = obj10 * obj10;
			object obj22 = obj20 + obj21;
			object obj23 = obj11 * obj11;
			object obj24 = obj23 + obj22;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DB70]
			if ((nint)obj24 < 0)
			{
				return;
			}
			object obj25 = _1 + 32;
			obj25 = 0;
			// not recovered: Method not found @1833880
		}
		else
		{
			object obj26 = _1 + 32;
			obj26 = 0;
			// not recovered: Method not found @1833880
		}
		_2._0024hSIqcX = false;
		return;
		IL_04f6:
		string text = _0024TuhcKq;
		string text2;
		object obj27;
		if (text2 != text)
		{
			_0024iyqmxv(Say.Take, (string)obj27, (byte)_2._0024hlTGix);
		}
		return;
		IL_0318:
		object obj28;
		if (!_1._0024GjEKxJ || string.IsNullOrEmpty(_1._0024KwZDrl))
		{
			TestDummy testDummy = _0024zbRmXe(_1._0024GjEKxJ);
			if (!testDummy)
			{
				_0024Zybrvz(_1, 1f);
				_0024zHJyyW(_1, _2);
				obj27 = _1 + 16;
				text2 = (string)obj27;
				goto IL_04f6;
			}
			obj28 = 0;
		}
		else
		{
			obj28 = 1;
		}
		_0024blHoAi(_1);
		_0024zHJyyW(_1, _2);
		obj27 = _1 + 16;
		text2 = (string)obj27;
		if (obj28 == null)
		{
		}
		goto IL_04f6;
	}

	[Token(Token = "0x6000ACC")]
	[Address(RVA = "0x1959958", Offset = "0x1955958", Length = "0xCA0")]
	private unsafe void _0024EhZFTf(float _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		List<string> list = _0024bIcsRO;
		bool flag = _0024bIcsRO == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		UnityEngine.Object obj3 = (UnityEngine.Object)66646016;
		object obj5 = default;
		float num3;
		float num4 = default;
		object obj9 = default;
		float num5;
		object obj15 = default;
		NullReferenceException ex = default;
		System.__Canon _Canon;
		float num6;
		float num10 = default;
		object obj45;
		object obj46;
		nint num18;
		nint num2 = default;
		NullReferenceException ex4;
		if (!flag)
		{
			int size = list._size;
			// not recovered: Unmanaged memory load: [v104 @ X0_v6+98]
			int num = 0;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				bool flag2 = false;
				num2 = unchecked((nint)null);
			}
			bool flag3 = _0024LzQUwC == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj3 = (UnityEngine.Object)66646016;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD54A0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD54E0]
				obj3 = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [3CD5538]
				obj5 = 0;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).GetEnumerator();
				object obj6 = 0;
				object obj7 = 0;
				object obj8 = 0;
				num3 = num4;
				obj9 = 0;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = default;
				enumerator3 = enumerator5;
				_0024NUARFb obj10 = default;
				object obj42 = default;
				while (enumerator2.MoveNext())
				{
					string text3;
					string text4;
					if (obj10 != null)
					{
						Mode mode = obj10._0024RgafhA;
						if (obj10._0024RgafhA == Mode.Stuck)
						{
							bool flag4 = obj8 == null;
							object obj11 = !flag4;
							if (obj11 == null)
							{
								bool flag5 = (byte)(int)obj4 != 0;
								obj8 = 1;
							}
							string text = _0024TuhcKq;
							if (obj10._0024XKlEqu != text)
							{
								bool flag6 = _0024iXTgrA(obj10);
								bool flag7 = !flag6;
								object obj12 = !flag7;
								if (obj12 == null)
								{
									string text2 = _0024TuhcKq;
									bool flag8 = obj10._0024FhUNUQ == text2;
									if (flag8)
									{
										((Blades)flag8)._0024iNCiJz(obj10);
										_0024psTQqb(_1: true);
									}
								}
							}
							mode = obj10._0024RgafhA;
						}
						text3 = (string)(obj10 + 16);
						text4 = text3;
						if (mode == Mode.Held)
						{
							bool flag9 = obj8 == null;
							object obj13 = !flag9;
							if (obj13 == null)
							{
								obj8 = 1;
							}
							string text5 = _0024TuhcKq;
							if (text4 == text5)
							{
								text4 = obj10._0024XKlEqu;
								string text6 = _0024TuhcKq;
								if (obj10._0024XKlEqu != text6)
								{
									bool flag10 = obj9 == null;
									object obj14 = !flag10;
									if (obj14 == null)
									{
										obj9 = 1;
									}
									bool flag11 = (UnityEngine.Object)((int*)num)->m_value;
									bool flag12 = !flag11;
									Blades blades = (Blades)flag11;
									if (!flag12)
									{
										bool flag13 = ((int*)num)->m_value == 0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										num5 = 0f;
										obj15 = 0;
										enumerator2 = enumerator5;
										ex = (NullReferenceException)(&enumerator2);
										num2 = unchecked((nint)null);
										size = 0;
										if (flag13)
										{
											goto IL_16af;
										}
										RemotePlayer remotePlayer = ((PlayerNetwork)((int*)num)->m_value)._0024AynqvE(obj10._0024XKlEqu);
										bool flag14 = remotePlayer;
										bool flag15 = !flag14;
										object obj16 = !flag15;
										blades = (Blades)flag14;
										if (obj16 != null)
										{
											goto IL_0454;
										}
									}
									blades._0024iNCiJz(obj10);
									_0024psTQqb(_1: true);
								}
							}
							goto IL_0454;
						}
						bool flag16 = obj8 == null;
						object obj17 = !flag16;
						if (obj17 == null)
						{
							obj8 = 1;
						}
						goto IL_18ff;
					}
					NullReferenceException ex2 = new NullReferenceException();
					_Canon = null;
					goto IL_1589;
					IL_0454:
					text4 = text3;
					goto IL_18ff;
					IL_18ff:
					string text7 = _0024TuhcKq;
					bool flag17 = text4 == text7;
					bool flag18 = !flag17;
					size = 0;
					if (flag18)
					{
						bool flag19 = obj9 == null;
						object obj18 = !flag19;
						if (obj18 == null)
						{
							obj9 = 1;
						}
						if ((bool)(UnityEngine.Object)((int*)num)->m_value)
						{
							bool flag20 = ((int*)num)->m_value == 0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num6 = 0f;
							obj15 = 0;
							enumerator2 = enumerator5;
							ex = (NullReferenceException)(&enumerator2);
							_Canon = null;
							size = 0;
							if (flag20)
							{
								goto IL_1617;
							}
							RemotePlayer remotePlayer2 = ((PlayerNetwork)((int*)num)->m_value)._0024AynqvE(text3);
							flag17 = remotePlayer2;
							bool flag21 = !flag17;
							object obj19 = !flag21;
							size = 0;
							bool flag22 = flag17;
							if (obj19 != null)
							{
								goto IL_049c;
							}
						}
						text4 = obj10._0024XKlEqu;
						string text8 = _0024TuhcKq;
						if (obj10._0024XKlEqu == text8 && obj10._0024RgafhA == Mode.Held)
						{
							_0024qeCgDI(obj10);
							num2 = (nint)obj10;
							size = 0;
						}
						else
						{
							text4 = obj10._0024XKlEqu;
							string text9 = _0024TuhcKq;
							bool flag23 = obj10._0024XKlEqu == text9;
							bool flag24 = !flag23;
							num2 = (nint)text9;
							size = 0;
							if (!flag24)
							{
								bool flag25 = 1 == 0;
								object obj20 = !flag25;
								if (obj20 == null)
								{
								}
								nint num7 = (nint)obj3;
								// not recovered: Unmanaged memory load: [v2243 @ X0_v125 (Il2CppClass<UnityEngine.Object>)+98]
								object obj21 = 0;
								bool flag26 = (UnityEngine.Object)obj21;
								bool flag27 = !flag26;
								num2 = unchecked((nint)null);
								size = 0;
								if (!flag27)
								{
									nint num8 = (nint)obj3;
									// not recovered: Unmanaged memory load: [v399 @ X0_v130 (Il2CppClass<UnityEngine.Object>)+98]
									object obj22 = 0;
									object obj23 = obj22;
									bool flag28 = obj22 == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num5 = 0f;
									obj15 = 0;
									enumerator2 = enumerator5;
									ex = (NullReferenceException)(&enumerator2);
									num2 = unchecked((nint)null);
									size = 0;
									if (flag28)
									{
										goto IL_1693;
									}
									// not recovered: Unmanaged memory load: [v540 @ X8_v70+118]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [v540 @ X8_v70+118]
									bool flag29 = (nint)0 == 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num5 = 0f;
									obj15 = 0;
									enumerator2 = enumerator5;
									ex = (NullReferenceException)(&enumerator2);
									num2 = unchecked((nint)null);
									size = 0;
									if (flag29)
									{
										goto IL_1677;
									}
									// not recovered: Unmanaged memory load: [v403 @ X8_v71+18]
									num = 0;
									int num9 = obj10._0024bqKxRD;
									// not recovered: Unmanaged memory load: [v403 @ X8_v71+18]
									bool flag30 = (nint)num9 < (nint)0;
									object obj25 = !flag30;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num5 = 0f;
									obj15 = 0;
									enumerator2 = enumerator5;
									ex = (NullReferenceException)(&enumerator2);
									num2 = unchecked((nint)null);
									size = 0;
									if (obj25 != null)
									{
										goto IL_1685;
									}
									// not recovered: Unmanaged memory load: [v540 @ X8_v70+118]
									object obj26 = (nint)0 + (nint)obj10._0024bqKxRD;
									// not recovered: Unmanaged memory load: [v2322 @ X8_v72+20]
									object obj27 = 0;
									// not recovered: Unmanaged memory load: [v2322 @ X8_v72+20]
									bool flag31 = (nint)0 == 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num5 = 0f;
									obj15 = 0;
									enumerator2 = enumerator5;
									ex = (NullReferenceException)(&enumerator2);
									num2 = unchecked((nint)null);
									size = 0;
									if (flag31)
									{
										goto IL_16a1;
									}
									_ = 0;
									num2 = unchecked((nint)null);
									size = 0;
								}
							}
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024bIcsRO;
						bool flag32 = _0024bIcsRO == null;
						_Canon = (System.__Canon)num2;
						if (!flag32)
						{
							System.__Canon[] items = list2._items;
							// not recovered: Unmanaged memory load: [3CD4DA8]
							object obj28 = 0;
							num = list2._version + 1;
							version = (int)obj28;
							list2._version = num;
							bool flag33 = list2._items == null;
							_Canon = (System.__Canon)num2;
							if (!flag33)
							{
								num = list2._size;
								bool flag34 = list2._size < items.Length;
								object obj29 = !flag34;
								if (obj29 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									version = items.Length;
									bool flag35 = list2._size < items.Length;
									object obj30 = !flag35;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num6 = 0f;
									obj15 = 0;
									enumerator2 = enumerator5;
									ex = (NullReferenceException)(&enumerator2);
									if (obj30 == null)
									{
										object obj31 = list2._items + list2._size;
										object obj32 = obj31 + 32;
										obj32 = num4;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_162d;
								}
								// not recovered: Unmanaged memory load: [v685 @ X9_v42 (System.Int32)+38]
								object obj33 = 0;
								// not recovered: Unmanaged memory load: [v723 @ X8_v56+58]
								size = 0;
								((List<System.__Canon>)(object)_0024bIcsRO).AddWithResize((System.__Canon)num4);
								continue;
							}
						}
						goto IL_1589;
					}
					goto IL_049c;
					IL_049c:
					if (obj10._0024RgafhA == Mode.Loose)
					{
						_0024OANsOn(obj10, num10);
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num10;
						continue;
					}
					text4 = (string)(obj10 + 32);
					string text10 = _0024TuhcKq;
					bool flag36 = text4 == text10;
					bool flag37 = !flag36;
					object obj34 = !flag37;
					size = 0;
					if (obj34 != null)
					{
						continue;
					}
					string text11 = _0024TuhcKq;
					if (text3 == text11)
					{
						bool flag38 = obj10._0024RgafhA != Mode.Held;
						size = 0;
						if (flag38)
						{
							continue;
						}
					}
					else if (obj10._0024RgafhA != Mode.Held)
					{
						text4 = text3;
					}
					bool flag39 = ((int*)num)->m_value == 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num6 = 0f;
					obj15 = 0;
					enumerator2 = enumerator5;
					ex = (NullReferenceException)(&enumerator2);
					num2 = (nint)text11;
					size = 0;
					if (!flag39)
					{
						RemotePlayer remotePlayer3 = ((PlayerNetwork)((int*)num)->m_value)._0024AynqvE(text4);
						if (obj10._0024RgafhA == Mode.Stuck)
						{
							bool flag40 = obj9 == null;
							object obj35 = !flag40;
							if (obj35 == null)
							{
								obj9 = 1;
							}
							bool flag41 = obj10._0024lQxBLT;
							bool flag42 = !flag41;
							object obj36 = !flag42;
							size = 0;
							if (obj36 == null)
							{
								GameObject gameObject = _0024bCgbwM(obj10, _2: false);
								size = 0;
							}
							continue;
						}
						bool flag43 = obj9 == null;
						object obj37 = !flag43;
						if (obj37 == null)
						{
							obj9 = 1;
						}
						if ((bool)remotePlayer3)
						{
							bool flag44 = (object)remotePlayer3 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num5 = 0f;
							obj15 = 0;
							enumerator2 = enumerator5;
							ex = (NullReferenceException)(&enumerator2);
							num2 = unchecked((nint)null);
							size = 0;
							if (flag44)
							{
								goto IL_16cc;
							}
							if ((bool)remotePlayer3.rig)
							{
								bool flag45 = (object)remotePlayer3.rig == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								num5 = 0f;
								obj15 = 0;
								enumerator2 = enumerator5;
								ex = (NullReferenceException)(&enumerator2);
								num2 = unchecked((nint)null);
								size = 0;
								if (flag45)
								{
									goto IL_16e8;
								}
								GameObject gameObject2 = remotePlayer3.rig.gameObject;
								bool flag46 = (object)gameObject2 == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								num5 = 0f;
								obj15 = 0;
								enumerator2 = enumerator5;
								ex = (NullReferenceException)(&enumerator2);
								num2 = unchecked((nint)null);
								size = 0;
								if (flag46)
								{
									goto IL_16da;
								}
								if (gameObject2.activeSelf && (bool)remotePlayer3.head)
								{
									text4 = remotePlayer3.Id;
									bool flag47 = obj7 == null;
									object obj38 = !flag47;
									if (obj38 == null)
									{
										obj7 = 1;
									}
									bool flag48 = WarNet._0024GBSkKC(text4);
									bool flag49 = obj10._0024RgafhA == Mode.None;
									version = ((flag49 | flag48) ? 1 : 0);
									if ((version & 1) == 0)
									{
										if (obj10._0024RgafhA == Mode.Hip)
										{
											float num11 = WarNet._0024CfxVuj(remotePlayer3.Id);
											object obj40;
											if (WarNet._0024NVRHPy(remotePlayer3.Id))
											{
												bool flag50 = obj6 == null;
												object obj39 = !flag50;
												if (obj39 == null)
												{
													obj6 = 1;
												}
												if (_0024RcjOSv._0024RKJSJK(remotePlayer3.Id))
												{
													bool flag51 = MapVote._0024TuhcKq;
													obj40 = (flag51 ? 1 : 0) ^ 1;
												}
												else
												{
													obj40 = 0;
												}
											}
											else
											{
												obj40 = 1;
											}
											bool flag2 = (byte)(obj40 & 1) != 0;
											_0024MQsgpe(obj10, remotePlayer3.head, num11, flag2);
											text4 = (string)(object)remotePlayer3.head;
											enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
											size = (int)remotePlayer3.head;
											continue;
										}
										if (obj10._0024bqKxRD == 0)
										{
											int num12 = 80;
										}
										else
										{
											int num12 = 88;
										}
										Camera main = Camera.main;
										// not recovered: Unmanaged memory load: [v2204 @ X0_v157 (RemotePlayer)+v2360 @ X8_v93 (System.Int32)]
										bool flag52 = (UnityEngine.Object)0;
										bool flag53 = !flag52;
										size = 0;
										if (!flag53)
										{
											bool _3;
											if ((bool)main)
											{
												bool flag54 = (object)main == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												text4 = (string)(object)main;
												num5 = 0f;
												obj15 = 0;
												enumerator2 = enumerator5;
												ex = (NullReferenceException)(&enumerator2);
												num2 = unchecked((nint)null);
												size = 0;
												if (flag54)
												{
													goto IL_1712;
												}
												Transform transform = main.transform;
												bool flag55 = (object)transform == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												text4 = (string)(object)main;
												num5 = 0f;
												obj15 = 0;
												enumerator2 = enumerator5;
												ex = (NullReferenceException)(&enumerator2);
												num2 = unchecked((nint)null);
												size = 0;
												if (flag55)
												{
													goto IL_1704;
												}
												Vector3 position = transform.position;
												bool flag56 = (object)remotePlayer3.head == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												text4 = (string)(object)main;
												num5 = 0f;
												obj15 = 0;
												enumerator2 = enumerator5;
												ex = (NullReferenceException)(&enumerator2);
												num2 = unchecked((nint)null);
												size = 0;
												if (flag56)
												{
													goto IL_16f6;
												}
												Vector3 position2 = remotePlayer3.head.position;
												object obj41 = enumerator3 - enumerator3;
												float num13 = num3 - num3;
												obj42 -= obj42;
												object obj43 = obj41 * obj41;
												float num14 = num13 * num13;
												float num15 = (float)obj43 + num14;
												object obj44 = obj42 * obj42;
												float num16 = (float)obj44 + num15;
												float num17 = num16 - 1.1179131E+09f;
												bool flag57 = num17 < 0f;
												_3 = flag57;
											}
											else
											{
												_3 = true;
												obj42 = obj42;
											}
											GorillaBodyRig rig = remotePlayer3.rig;
											// not recovered: Unmanaged memory load: [v2204 @ X0_v157 (RemotePlayer)+v2360 @ X8_v93 (System.Int32)]
											_0024AFHhvX(obj10, rig, (Transform)0, obj10._0024bqKxRD, _3);
											// not recovered: Unmanaged memory load: [v2204 @ X0_v157 (RemotePlayer)+v2360 @ X8_v93 (System.Int32)]
											bool flag2 = false;
											size = (int)remotePlayer3.rig;
										}
										_0024vyBVrE(obj10, _1, num10);
										text4 = (string)(object)main;
										num3 = num10;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)_1;
										version = 80;
										continue;
									}
								}
							}
						}
						GameObject gameObject3 = _0024bCgbwM(obj10, _2: false);
						size = 0;
						continue;
					}
					goto IL_163b;
					IL_1589:
					NullReferenceException ex3 = new NullReferenceException();
					enumerator = (List<System.__Canon>.Enumerator)0;
					num6 = 0f;
					obj15 = 0;
					enumerator2 = enumerator5;
					ex = (NullReferenceException)(&enumerator2);
					goto IL_15c3;
				}
				// not recovered: Method not found @27AFA94
				// not recovered: Unmanaged memory load: [3CD5530]
				obj45 = 0;
				// not recovered: Unmanaged memory load: [3CD5528]
				obj46 = 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num5 = 0f;
				obj15 = 0;
				enumerator2 = enumerator5;
				ex = (NullReferenceException)(&enumerator2);
				num2 = unchecked((nint)null);
				ex4 = (NullReferenceException)(&enumerator2);
				num18 = 0;
				goto IL_1d15;
			}
		}
		goto IL_1659;
		IL_1677:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1685;
		IL_163b:
		NullReferenceException ex6 = new NullReferenceException();
		num4 = num6;
		num10 = num3;
		goto IL_1659;
		IL_1659:
		NullReferenceException ex7 = new NullReferenceException();
		num5 = num4;
		num3 = num10;
		goto IL_1677;
		IL_162d:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_163b;
		IL_1617:
		NullReferenceException ex9 = new NullReferenceException();
		num2 = (nint)_Canon;
		goto IL_162d;
		IL_1609:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_1617;
		IL_1cf2:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_15d1:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_15df;
		IL_15df:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_15ed;
		IL_1712:
		NullReferenceException ex13 = new NullReferenceException();
		// not recovered: Unmanaged memory load: [3CD5530]
		obj45 = 0;
		// not recovered: Unmanaged memory load: [3CD5528]
		obj46 = 0;
		object obj47;
		NullReferenceException ex14;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num5 = 1f;
			obj47 = obj15;
		}
		else
		{
			bool flag58 = num2 != 1;
			ex14 = ex13;
			if (flag58)
			{
				goto IL_1cf2;
			}
			// not recovered: Method not found @3AE3D70
			object obj48 = default;
			obj47 = obj48;
			// not recovered: Method not found @3AE3D80
			obj15 = obj48;
		}
		// not recovered: Method not found @27AFA94
		bool flag59 = obj47 == null;
		object obj49 = !flag59;
		if (obj49 == null)
		{
			num2 = unchecked((nint)null);
			ex4 = ex;
			num18 = unchecked((nint)null);
			goto IL_1d15;
		}
		OutOfMemoryException ex15 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex14 = (NullReferenceException)(object)ex15;
		goto IL_1cf2;
		IL_1d15:
		bool flag60 = num5 == 0f;
		object obj50 = !flag60;
		if (obj50 == null)
		{
			if (num18 != 29)
			{
				bool flag61 = num18 == 0;
				object obj51 = !flag61;
				if (obj51 != null)
				{
					return;
				}
			}
			bool flag62 = _0024bIcsRO == null;
			num4 = num5;
			num10 = num3;
			if (flag62)
			{
				goto IL_1659;
			}
			List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)_0024bIcsRO).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7 = default;
			while (enumerator.MoveNext())
			{
				bool flag63 = _0024LzQUwC == null;
				enumerator = (List<System.__Canon>.Enumerator)enumerator7;
				num6 = 0f;
				obj15 = 0;
				enumerator3 = enumerator7;
				ex = (NullReferenceException)(&enumerator);
				_Canon = null;
				if (flag63)
				{
					goto IL_15df;
				}
				int size = (int)obj5;
				System.__Canon _Canon2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC)[(System.__Canon)num5];
				bool flag64 = _Canon2 == null;
				enumerator = (List<System.__Canon>.Enumerator)enumerator7;
				num6 = 0f;
				obj15 = 0;
				enumerator3 = enumerator7;
				ex = (NullReferenceException)(&enumerator);
				_Canon = (System.__Canon)num5;
				if (!flag64)
				{
					// not recovered: Unmanaged memory load: [v1678 @ X0_v16 (System.__Canon)+70]
					obj3 = (UnityEngine.Object)0;
					bool flag65 = obj9 == null;
					object obj52 = !flag65;
					if (obj52 == null)
					{
						obj9 = 1;
					}
					bool flag66 = obj3;
					bool flag67 = !flag66;
					_Canon = null;
					if (!flag67)
					{
						bool flag68 = _0024LzQUwC == null;
						enumerator = (List<System.__Canon>.Enumerator)enumerator7;
						num6 = 0f;
						obj15 = 0;
						enumerator3 = enumerator7;
						ex = (NullReferenceException)(&enumerator);
						_Canon = null;
						if (flag68)
						{
							goto IL_15fb;
						}
						size = (int)obj5;
						System.__Canon _Canon3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC)[(System.__Canon)num5];
						bool flag69 = _Canon3 == null;
						enumerator = (List<System.__Canon>.Enumerator)enumerator7;
						num6 = 0f;
						obj15 = 0;
						enumerator3 = enumerator7;
						ex = (NullReferenceException)(&enumerator);
						_Canon = (System.__Canon)num5;
						if (flag69)
						{
							goto IL_1609;
						}
						// not recovered: Unmanaged memory load: [v1931 @ X0_v26 (System.__Canon)+70]
						UnityEngine.Object.Destroy((UnityEngine.Object)0);
						_Canon = null;
					}
					bool flag70 = _0024LzQUwC == null;
					enumerator = (List<System.__Canon>.Enumerator)enumerator7;
					num6 = 0f;
					obj15 = 0;
					enumerator3 = enumerator7;
					ex = (NullReferenceException)(&enumerator);
					if (!flag70)
					{
						size = (int)obj45;
						bool flag71 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Remove((System.__Canon)num5);
						bool flag72 = _0024LYkqkj == null;
						enumerator = (List<System.__Canon>.Enumerator)enumerator7;
						num6 = 0f;
						obj15 = 0;
						enumerator3 = enumerator7;
						ex = (NullReferenceException)(&enumerator);
						_Canon = (System.__Canon)num5;
						if (!flag72)
						{
							size = (int)obj46;
							bool flag73 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LYkqkj).Remove((System.__Canon)num5);
							continue;
						}
						goto IL_15c3;
					}
					goto IL_15d1;
				}
				goto IL_15ed;
			}
			// not recovered: Method not found @277284C
			enumerator = (List<System.__Canon>.Enumerator)enumerator7;
			num5 = 0f;
			obj15 = 0;
			enumerator3 = enumerator7;
			ex = (NullReferenceException)(&enumerator);
			num2 = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator);
		}
		goto IL_16bd;
		IL_1704:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_1712;
		IL_16f6:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_1704;
		IL_15c3:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_15d1;
		IL_16e8:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_16f6;
		IL_16da:
		NullReferenceException ex20 = new NullReferenceException();
		goto IL_16e8;
		IL_16cc:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_16da;
		IL_15fb:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_1609;
		IL_15ed:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_15fb;
		IL_16bd:
		// not recovered: Method not found @186C100
		goto IL_16cc;
		IL_16af:
		ex4 = new NullReferenceException();
		goto IL_16bd;
		IL_16a1:
		NullReferenceException ex24 = new NullReferenceException();
		goto IL_16af;
		IL_1693:
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_16a1;
		IL_1685:
		IndexOutOfRangeException ex26 = new IndexOutOfRangeException();
		goto IL_1693;
	}

	[Token(Token = "0x6000ACD")]
	[Address(RVA = "0x195C52C", Offset = "0x195852C", Length = "0x1C8")]
	private void _0024vyBVrE(_0024NUARFb _1, float _2, float _3)
	{
		Transform transform = _1._0024CnccRu.transform;
		Vector3 vector = transform.TransformPoint(0f, 0f, bladeEnd);
		bool flag = (byte)(~(_1._0024AkayYn ? 1u : 0u)) != 0;
		float num = 0f;
		float num2 = _3;
		if (!flag)
		{
			float num3 = 0f - (float)_1._0024WXMFSz;
			float num4 = 0f;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+98]
			float num5 = num4 - 0f;
			float num6 = bladeEnd;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+9C]
			float num7 = num6 - 0f;
			float num8 = num3 * num3;
			float num9 = num5 * num5;
			float num10 = num7 * num7;
			float num11 = num8 + num9;
			float num12 = num11 + num10;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			num = num12 / _2;
			num2 = _3;
		}
		_1._0024WXMFSz = (Vector3)0;
		_ = 0;
		_ = bladeEnd;
		_1._0024AkayYn = true;
		if (!(num > 1.1093934E+09f) && !(num < swingSpeed) && !(_1._0024pOzHNt > num2))
		{
			float num13 = num2;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num14 = num13 + 0f;
			_1._0024pOzHNt = num14;
			AudioClip audioClip = _0024dAPdDV(swingSounds);
			// not recovered: Unmanaged memory load: [A1D90C]
			((Blades)(object)audioClip)._0024uAINSi(audioClip, (Vector3)0, 0f);
		}
	}

	[Token(Token = "0x6000ACE")]
	[Address(RVA = "0x195C6F4", Offset = "0x19586F4", Length = "0x27C")]
	private static float _0024PRQVSc(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, out float _5, out Vector3 _6)
	{
		Vector3 vector = default;
		object obj = _2 - vector;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		object obj9 = default;
		object obj8 = obj9 - _3;
		object obj11 = default;
		object obj12 = default;
		object obj10 = obj11 - obj12;
		object obj14 = default;
		object obj13 = obj14 - _4;
		object obj15 = obj * obj;
		object obj16 = obj2 * obj2;
		object obj17 = obj5 * obj5;
		object obj18 = vector - _3;
		object obj19 = obj4 - obj12;
		object obj20 = obj8 * obj8;
		object obj21 = obj10 * obj10;
		object obj22 = obj15 + obj16;
		object obj23 = obj20 + obj21;
		object obj24 = obj13 * obj13;
		object obj25 = obj24 + obj23;
		object obj26 = obj17 + obj22;
		object obj27 = obj7 - _4;
		// not recovered: Unmanaged memory load: [A1D704]
		double num;
		double num2;
		double num7;
		double num9;
		if ((nint)obj25 < 0)
		{
			// not recovered: Unmanaged memory load: [A1D704]
			bool flag = (nint)obj26 < 0;
			num = 0.0;
			if (flag)
			{
				goto IL_038d;
			}
			object obj28 = obj * obj18;
			object obj29 = obj2 * obj19;
			object obj30 = obj5 * obj27;
			object obj31 = obj28 + obj29;
			object obj32 = obj30 + obj31;
			object obj33 = 0 - obj32;
			num2 = (double)obj33 / (double)obj26;
			num = 0.0;
		}
		else
		{
			object obj34 = obj * obj8;
			object obj35 = obj2 * obj10;
			object obj36 = obj19 * obj10;
			object obj37 = obj2 * obj19;
			object obj38 = obj26 * obj25;
			object obj39 = obj27 * obj13;
			object obj40 = obj5 * obj27;
			object obj41 = obj34 + obj35;
			object obj42 = obj5 * obj13;
			object obj43 = obj42 + obj41;
			object obj44 = obj18 * obj8;
			object obj45 = obj * obj18;
			object obj46 = obj43 * obj43;
			object obj47 = obj44 + obj36;
			object obj48 = obj45 + obj37;
			object obj49 = obj38 - obj46;
			object obj50 = obj39 + obj47;
			object obj51 = obj40 + obj48;
			// not recovered: Unmanaged memory load: [A1D704]
			bool flag2 = (nint)obj49 <= 0;
			double num3 = 0.0;
			if (!flag2)
			{
				object obj52 = obj43 * obj50;
				object obj53 = obj51 * obj25;
				object obj54 = obj52 - obj53;
				double num4 = (double)obj54 / (double)obj49;
				bool flag3 = num4 < 0.0;
				num3 = 0.0;
				if (!flag3)
				{
					bool flag4 = !(num4 > 1.0);
					num3 = num4;
					if (!flag4)
					{
						num3 = 1.0;
					}
				}
			}
			double num5 = (double)obj43 * num3;
			_5.m_value = (float)num3;
			double num6 = (double)obj50 + num5;
			num7 = num6 / (double)obj25;
			if (!(num7 < 0.0))
			{
				if (!(num7 > 1.0))
				{
					goto IL_0523;
				}
				object obj55 = obj43 - obj51;
				double num8 = (double)obj55 / (double)obj26;
				bool flag5 = num8 < 0.0;
				num9 = 0.0;
				num = 1.0;
				if (!flag5)
				{
					bool flag6 = !(num8 > 1.0);
					num9 = num8;
					num = 1.0;
					if (!flag6)
					{
						num9 = 1.0;
						num = 1.0;
					}
				}
				goto IL_05a9;
			}
			object obj56 = 0 - obj51;
			num2 = (double)obj56 / (double)obj26;
			num = 0.0;
		}
		if (!(num2 < 0.0))
		{
			bool flag7 = num2 > 1.0;
			num9 = 1.0;
			if (!flag7)
			{
				num9 = num2;
			}
			goto IL_05a9;
		}
		goto IL_038d;
		IL_0523:
		double num10 = (double)obj8 * num7;
		double num11 = (double)obj10 * num7;
		double num12 = (double)obj13 * num7;
		double num13 = (double)_3 + num10;
		double num14 = (double)obj12 + num11;
		double num15 = (double)_4 + num12;
		_6.x = (float)num13;
		_6.y = (float)num14;
		_6.z = (float)num15;
		float num16 = (float)obj2 * _5.m_value;
		float num17 = (float)obj * _5.m_value;
		float num18 = (float)obj5 * _5.m_value;
		float num19 = (float)obj4 + num16;
		float num20 = (float)vector + num17;
		float num21 = (float)obj7 + num18;
		float num22 = num20 - (float)num13;
		float num23 = num19 - (float)num14;
		float num24 = num21 - (float)num15;
		float num25 = num22 * num22;
		float num26 = num23 * num23;
		float num27 = num25 + num26;
		float num28 = num24 * num24;
		float result = num28 + num27;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		return result;
		IL_038d:
		num9 = 0.0;
		goto IL_05a9;
		IL_05a9:
		_5.m_value = (float)num9;
		num7 = num;
		goto IL_0523;
	}

	[Token(Token = "0x6000ACF")]
	[Address(RVA = "0x195C970", Offset = "0x1958970", Length = "0x490")]
	private static bool _0024oSFSZA(GorillaBodyRig _1, Vector3 _2, Vector3 _3, out int _4, out Vector3 _5, out float _6, out Vector3 _7)
	{
		_4.m_value = -1;
		_5.x = (float)_2;
		float num = default;
		_5.y = num;
		float num2 = default;
		_5.z = num2;
		_7.x = (float)_2;
		_7.y = num;
		_7.z = num2;
		_6.m_value = 0f;
		if (!_1)
		{
			goto IL_01c9;
		}
		if ((object)_1 != null)
		{
			if (!_1.headBone)
			{
				goto IL_01c9;
			}
			if ((object)_1.headBone != null)
			{
				Transform parent = _1.headBone.parent;
				if (!parent)
				{
					goto IL_01c9;
				}
				if ((object)_1.headBone != null)
				{
					Vector3 position = _1.headBone.position;
					if ((object)_1.headBone != null)
					{
						Transform parent2 = _1.headBone.parent;
						if ((object)parent2 != null)
						{
							Vector3 position2 = parent2.position;
							float num3 = num2 - num2;
							object obj = _2 - _2;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [A1DF8C]
							float num4;
							float num5;
							if (num > 0f)
							{
								num4 = (float)obj / num;
								num5 = num3 / num;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj2 = 0;
								object obj3 = obj2;
								// not recovered: Unmanaged memory load: [v415 @ X8_v31+98]
								object obj4 = 0;
								num4 = (float)obj4;
								// not recovered: Unmanaged memory load: [v416 @ X8_v32+8]
								num5 = 0f;
							}
							float num6;
							Vector3 _8;
							if ((bool)_1.head)
							{
								if ((object)_1.head == null)
								{
									goto IL_051f;
								}
								Vector3 position3 = _1.head.position;
								// not recovered: Unmanaged memory load: [A1DF8C]
								num6 = 0f;
								_8 = (Vector3)num2;
							}
							else
							{
								float num7 = num * num4;
								float num8 = num * num5;
								float num9 = num7;
								// not recovered: Unmanaged memory load: [A1DF18]
								float num10 = num9 * 0f;
								float num11 = num8;
								// not recovered: Unmanaged memory load: [A1DF18]
								float num12 = num11 * 0f;
								num6 = (float)_2 + num10;
								_8 = (Vector3)(num2 + num12);
							}
							float _9 = default;
							_0024fddsvE(_2, _3, (Vector3)num6, _8, num6, 1, ref _9, ref _4, ref _5, ref _6, ref _7);
							float num13 = num * num4;
							float num14 = num * num5;
							float num15 = num13;
							// not recovered: Unmanaged memory load: [A1DAC0]
							float num16 = num15 * 0f;
							float num17 = num14;
							// not recovered: Unmanaged memory load: [A1DAC0]
							float num18 = num17 * 0f;
							float num19 = num13;
							// not recovered: Unmanaged memory load: [A1DB10]
							float num20 = num19 * 0f;
							Vector3 _10 = _2 - num16;
							Vector3 _11 = (Vector3)(num2 - num18);
							float _12 = (float)_2 - num20;
							_0024fddsvE(_2, _3, _10, _11, _12, 0, ref _9, ref _4, ref _5, ref _6, ref _7);
							int num21 = Stump._0024REtIPr(_1, 0);
							bool flag = num21 == 0;
							object obj5 = !flag;
							if (obj5 == null)
							{
								_0024PPFnpZ(_2, _3, _1.leftUpper, _1.leftLower, _1.leftHand, 2, ref _9, ref _4, ref _5, ref _6, ref _7);
							}
							int num22 = Stump._0024REtIPr(_1, 1);
							bool flag2 = num22 == 0;
							object obj6 = !flag2;
							if (obj6 == null)
							{
								_0024PPFnpZ(_2, _3, _1.rightUpper, _1.rightLower, _1.rightHand, 5, ref _9, ref _4, ref _5, ref _6, ref _7);
							}
							int num23 = ~_4.m_value;
							return (byte)(num23 >> 31) != 0;
						}
					}
				}
			}
		}
		goto IL_051f;
		IL_01c9:
		return false;
		IL_051f:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000AD0")]
	[Address(RVA = "0x195CFE4", Offset = "0x1958FE4", Length = "0x2A4")]
	private static void _0024PPFnpZ(Vector3 _1, Vector3 _2, Transform _3, Transform _4, Transform _5, int _6, ref float _7, ref int _8, ref Vector3 _9, ref float _10, ref Vector3 _11)
	{
		if ((bool)_3 && (bool)_4 && (bool)_5)
		{
			Vector3 position = _3.position;
			Vector3 position2 = _4.position;
			Vector3 vector = default;
			Vector3 _12 = default;
			_0024fddsvE(vector, _2, vector, _12, (float)vector, _6, ref _7, ref _8, ref _9, ref _10, ref _11);
			Vector3 position3 = _4.position;
			Vector3 position4 = _5.position;
			int _13 = _6 + 1;
			_0024fddsvE(vector, _2, vector, _12, (float)vector, _13, ref _7, ref _8, ref _9, ref _10, ref _11);
			Vector3 position5 = _5.position;
			Vector3 position6 = _5.position;
			int _14 = _6 + 2;
			_0024fddsvE(vector, _2, vector, _12, (float)vector, _14, ref _7, ref _8, ref _9, ref _10, ref _11);
		}
	}

	[Token(Token = "0x6000AD1")]
	[Address(RVA = "0x195CE00", Offset = "0x1958E00", Length = "0x1E4")]
	private static void _0024fddsvE(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, float _5, int _6, ref float _7, ref int _8, ref Vector3 _9, ref float _10, ref Vector3 _11)
	{
		float num = _0024PRQVSc(_1, _2, _3, _4, out var _12, out var _13);
		float num3 = default;
		float num2 = num3;
		// not recovered: Unmanaged memory load: [A1DBD0]
		float num4 = num2 + 0f;
		float num5 = num / num4;
		double num6 = 1.0 - (double)num5;
		bool flag = num6 < (double)_7.m_value;
		object obj = !flag;
		double num7 = num6 - (double)_7.m_value;
		bool flag2 = num7 == 0.0;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		if (obj3 != null)
		{
			return;
		}
		_7.m_value = (float)num6;
		_8.m_value = _6;
		bool flag3 = _12 < 0f;
		_10.m_value = _12;
		_11.x = (float)_13;
		_11.z = 0f;
		double num8 = 0.0;
		if (!flag3)
		{
			bool flag4 = !((double)_12 > 1.0);
			num8 = _12;
			if (!flag4)
			{
				num8 = 1.0;
			}
		}
		object obj5 = default;
		object obj6 = default;
		object obj4 = obj5 - obj6;
		object obj7 = _2 - _1;
		double num9 = (double)obj4 * num8;
		object obj9 = default;
		object obj8 = obj7 * obj9;
		float num10 = (float)_1 + (float)obj8;
		double num11 = (double)obj6 + num9;
		float num12 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (num12 > 0f)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num13 = num10 - (float)_13;
			double num14 = num11 / (double)num;
			if (!(num < num3))
			{
				num = num3;
			}
			float num15 = num13 / (float)_1;
			object obj10 = default;
			float num16 = num15 * (float)obj10;
			float num17 = num * (float)num14;
			num10 = (float)_13 + num16;
			num11 = num17;
		}
		_9.x = num10;
		_9.z = (float)num11;
	}

	[Token(Token = "0x6000AD2")]
	[Address(RVA = "0x195BB2C", Offset = "0x1957B2C", Length = "0x614")]
	private void _0024MQvUQP(_0024NUARFb _1, GunHands._0024ZSYPRu _2, float _3, float _4)
	{
		Transform transform = _1._0024CnccRu.transform;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v316 @ X8_v6+98]
		object obj3 = 0;
		object obj6;
		float num;
		float num2;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v342 @ X8_v59+98]
			object obj5 = 0;
			Transform transform2 = ((Component)obj5).transform;
			Vector3 position = transform2.position;
			object obj7 = default;
			obj6 = obj7;
			num = _4;
			num2 = _3;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v331 @ X8_v55+98]
			object obj10 = 0;
			num2 = (float)obj10;
			// not recovered: Unmanaged memory load: [v332 @ X8_v56+4]
			num = 0f;
			// not recovered: Unmanaged memory load: [v332 @ X8_v56+8]
			obj6 = 0;
		}
		Vector3 vector = transform.TransformPoint(0f, 0f, bladeStart);
		Vector3 vector2 = transform.TransformPoint(0f, 0f, bladeEnd);
		float num3 = 0f - num2;
		float num4 = 0f - num;
		float num5 = bladeStart - (float)obj6;
		float num6 = 0f - num2;
		float num7 = 0f - num;
		float num8 = bladeEnd - (float)obj6;
		if (~(_1._0024AkayYn ? 1u : 0u) == 0)
		{
			_1._0024VKxBZd = (Vector3)num3;
			float num9 = num2 + (float)_1._0024WXMFSz;
			float num10 = num;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+98]
			float num11 = num10 + 0f;
			object obj11 = obj6;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+9C]
			object obj12 = obj11 + 0;
			float num12 = 0f - num9;
			float num13 = 0f - num11;
			float num14 = bladeEnd - (float)obj12;
			_1._0024WXMFSz = (Vector3)num6;
			float _5 = num12 / _3;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (_3 > 1.1107041E+09f)
			{
				return;
			}
			double num15 = (double)swingSpeed * 0.5;
			if ((double)_3 < num15)
			{
				_0024VeyRBt = false;
			}
			if (_3 > swingSpeed)
			{
				bool flag = (byte)(~(_0024VeyRBt ? 1u : 0u)) != 0;
				object obj13 = !flag;
				if (obj13 == null)
				{
					bool flag2 = _0024iesTdb < _4;
					object obj14 = !flag2;
					float num16 = _0024iesTdb - _4;
					bool flag3 = num16 == 0f;
					object obj15 = ~obj14;
					object obj16 = obj15 | flag3;
					if (obj16 != null)
					{
						_0024VeyRBt = true;
						float num17 = _4 + 0.25f;
						_0024iesTdb = num17;
						AudioClip audioClip = _0024dAPdDV(swingSounds);
						// not recovered: Unmanaged memory load: [A1DF18]
						float _6 = 0f;
						float num18 = swingSpeed + swingSpeed;
						if (swingSpeed != num18)
						{
							float num19 = _3 - swingSpeed;
							float num20 = num18 - swingSpeed;
							float num21 = num19 / num20;
							if (!(num21 < 0f))
							{
								if ((double)num21 > 1.0)
								{
									// not recovered: Unmanaged memory load: [A1D790]
									_6 = 0f;
								}
								else
								{
									float num22 = num21;
									// not recovered: Unmanaged memory load: [A1DF18]
									float num23 = num22 * 0f;
									float num24 = num23;
									// not recovered: Unmanaged memory load: [A1DF18]
									_6 = num24 + 0f;
								}
							}
						}
						((Blades)(object)audioClip)._0024uAINSi(audioClip, (Vector3)0, _6);
					}
				}
			}
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj17 = 0;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v531 @ X0_v23+98]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v688 @ X8_v22+10]
			bool flag4 = (nint)0 == 0;
			object obj20 = !flag4;
			if (obj20 != null)
			{
				return;
			}
			bool flag5 = SpawnShield._0024TuhcKq;
			bool flag6 = !flag5;
			object obj21 = !flag6;
			if (obj21 != null)
			{
				return;
			}
			bool flag7 = Drones._0024TuhcKq;
			bool flag8 = !flag7;
			object obj22 = !flag8;
			if (obj22 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48C0]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v762 @ X8_v31+98]
			object obj25 = 0;
			bool flag9 = obj25 == null;
			object obj26 = !flag9;
			if (obj26 != null)
			{
				return;
			}
			float num25 = num2 + (float)_1._0024VKxBZd;
			float num26 = 0f - num25;
			float num27 = num26 / _3;
			object obj27 = obj6;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Blades+$NUARFb)+90]
			object obj28 = obj27 + 0;
			float num28 = bladeStart - (float)obj28;
			float num29 = num28 / _3;
			// not recovered: Method not found @194AC94
			float num30 = _3;
			// not recovered: Unmanaged memory load: [A1DBBC]
			float num31 = num30 / 0f;
			// not recovered: Method not found @194AC38
			object obj30 = default;
			object obj29 = obj30 - 8;
			bool flag10 = (nint)obj29 < 0;
			object obj31 = obj30 ^ 8;
			object obj32 = obj30 ^ obj29;
			object obj33 = obj31 & obj32;
			bool flag11 = (nint)obj33 < 0;
			bool flag12 = flag10 == flag11;
			object obj34 = !flag12;
			object obj35 = ~obj34;
			object obj36 = ((obj35 != null) ? ((object)8) : obj30);
			object obj37 = obj36 - 1;
			bool flag13 = (nint)obj37 < 0;
			bool flag14 = obj37 == null;
			object obj38 = obj36 ^ 1;
			object obj39 = obj36 ^ obj37;
			object obj40 = obj38 & obj39;
			bool flag15 = (nint)obj40 < 0;
			bool flag16 = flag13 == flag15;
			object obj41 = !flag14;
			object obj42 = flag16 & obj41;
			object obj43 = ~obj42;
			object obj44 = ((obj43 != null) ? ((object)1) : obj36);
			object obj45 = 1;
			bool flag24;
			do
			{
				double num32 = (double)obj45 / (double)obj44;
				bool flag17 = num32 < 0.0;
				double num33 = 0.0;
				double num34 = 0.0;
				if (!flag17)
				{
					double num35 = num32 - 1.0;
					bool flag18 = num35 < 0.0;
					bool flag19 = num35 == 0.0;
					object obj46 = num32 ^ 1.0;
					object obj47 = num32 ^ num35;
					object obj48 = obj46 & obj47;
					bool flag20 = (nint)obj48 < 0;
					bool flag21 = flag18 == flag20;
					obj41 = !flag19;
					object obj49 = flag21 & obj41;
					obj43 = ~obj49;
					num34 = ((obj43 != null) ? num32 : 1.0);
					num33 = ((!(num32 > 1.0)) ? num32 : 1.0);
				}
				float num36 = num26 * (float)num34;
				float num37 = num12 * (float)num33;
				Vector3 _7 = (Vector3)(num25 + num36);
				Vector3 _8 = (Vector3)(num9 + num37);
				bool flag22 = _0024UprrbH(_1, _2, transform, _7, _8, (Vector3)num27, (Vector3)num29, _5);
				bool flag23 = !flag22;
				object obj50 = !flag23;
				if (obj50 == null)
				{
					object obj51 = obj45 + 1;
					flag24 = obj44 != obj45;
					obj45 = obj51;
					continue;
				}
				break;
			}
			while (flag24);
		}
		else
		{
			_1._0024VKxBZd = (Vector3)num3;
			_1._0024AkayYn = true;
			_1._0024WXMFSz = (Vector3)num6;
		}
	}

	[Token(Token = "0x6000AD3")]
	[Address(RVA = "0x195E488", Offset = "0x195A488", Length = "0x1B4")]
	private static bool _0024LMBgMN(byte _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		if (Vehicles._0024EMaUkU(_1, _2, _3, _4))
		{
			byte _5 = _1;
			// not recovered: Unmanaged memory load: [A1DCDC]
			if (_0024ntroUS(_5, _2, _4, 0f))
			{
				return true;
			}
			if (_0024ntroUS(_1, _2, _3, 0f))
			{
				byte _6 = _1;
				// not recovered: Unmanaged memory load: [A1DCDC]
				return _0024ntroUS(_6, _3, _4, 0f);
			}
		}
		return false;
	}

	[Token(Token = "0x6000AD4")]
	[Address(RVA = "0x195E63C", Offset = "0x195A63C", Length = "0x220")]
	private unsafe static bool _0024ntroUS(byte _1, Vector3 _2, Vector3 _3, float _4)
	{
		object obj = _3 - _2;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num = _4;
		// not recovered: Unmanaged memory load: [A1DFD4]
		float num2 = num + 0f;
		object obj2 = default;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2);
		object obj3 = !flag;
		float num3 = (float)obj2 - num2;
		bool flag2 = num3 == 0f;
		object obj4 = ~obj3;
		object obj5 = obj4 | flag2;
		bool result;
		if (obj5 == null)
		{
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = true;
			Vector3 direction = (Vector3)(obj / obj2);
			// not recovered: Unmanaged memory load: [3CD54A0]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v286 @ X0_v13+98]
			object obj8 = 0;
			float maxDistance = (float)obj2 - _4;
			// not recovered: Unmanaged memory load: [v199 @ X8_v14+8]
			int num4 = Physics.RaycastNonAlloc(_2, direction, (RaycastHit[])0, maxDistance, 1, QueryTriggerInteraction.Ignore);
			Physics.queriesHitBackfaces = queriesHitBackfaces;
			bool flag3 = num4 < 1;
			result = true;
			if (!flag3)
			{
				object obj9 = num4 - 1;
				object obj10 = 32;
				object obj11 = 0;
				while (true)
				{
					object obj12 = obj6;
					// not recovered: Unmanaged memory load: [v308 @ X8_v17+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v309 @ X8_v18+8]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v309 @ X8_v18+8]
					if ((nint)0 != 0)
					{
						object obj15 = obj11;
						// not recovered: Unmanaged memory load: [v200 @ X8_v19+18]
						bool flag4 = (nint)obj15 < 0;
						object obj16 = !flag4;
						if (obj16 == null)
						{
							// not recovered: Unmanaged memory load: [v309 @ X8_v18+8]
							RaycastHit raycastHit = (RaycastHit)(0 + obj10);
							Collider collider = ((RaycastHit*)raycastHit)->collider;
							bool flag5 = Vehicles._0024akxNvh(_1, collider);
							bool flag6 = !flag5;
							result = flag5;
							if (flag6)
							{
								break;
							}
							object obj17 = obj11 + 1;
							obj10 += 48;
							bool flag7 = obj9 != obj11;
							obj11 = obj17;
							if (!flag7)
							{
								result = flag5;
								break;
							}
							continue;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
					return (byte)(int)ex2 != 0;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	[Token(Token = "0x6000AD5")]
	[Address(RVA = "0x195D288", Offset = "0x1959288", Length = "0x1200")]
	private unsafe bool _0024UprrbH(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Transform _3, Vector3 _4, Vector3 _5, Vector3 _6, Vector3 _7, float _8)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v105 @ X0_v3+DC]
		Quaternion quaternion = (Quaternion)0;
		// not recovered: Unmanaged memory load: [v106 @ X8_v5+98]
		object obj5 = 0;
		Quaternion quaternion2;
		double num = default;
		Vector3 vector;
		Vector3 vector2 = default;
		Vector3 vector3;
		if (!(UnityEngine.Object)obj5)
		{
			quaternion2 = (Quaternion)num;
			vector = vector2;
			vector3 = _4;
			goto IL_34e5;
		}
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v143 @ X8_v160+98]
		object obj7 = 0;
		object obj8 = obj7;
		bool flag = obj7 == null;
		object obj9 = 0;
		float _9 = 0f;
		Vector3 _10 = (Vector3)0;
		Vector3 _11 = (Vector3)0;
		Rigidbody rigidbody = null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3 vector4 = vector2;
		Vector3 vector5 = _4;
		GunHands._0024ZSYPRu obj10 = _2;
		UnityEngine.Object obj11 = null;
		Vector3 vector6 = _4;
		Vector3 vector7 = vector2;
		double num2 = num;
		Vector3 vector9 = default;
		Vector3 vector8 = vector9;
		Vector3 vector11 = default;
		Vector3 vector10 = vector11;
		double num4 = default;
		double num3 = num4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v145 @ X8_v162+20]
			bool flag2 = (nint)0 == 0;
			obj9 = 0;
			_9 = 0f;
			_10 = (Vector3)0;
			_11 = (Vector3)0;
			rigidbody = null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			vector4 = vector2;
			vector5 = _4;
			obj10 = _2;
			obj11 = null;
			vector6 = _4;
			vector7 = vector2;
			num2 = num;
			vector8 = vector9;
			vector10 = vector11;
			num3 = num4;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v145 @ X8_v162+20]
				Transform transform = ((Component)0).transform;
				bool flag3 = (object)transform == null;
				obj9 = 0;
				_9 = 0f;
				_10 = (Vector3)0;
				_11 = (Vector3)0;
				rigidbody = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				vector4 = vector2;
				vector5 = _4;
				obj10 = _2;
				obj11 = null;
				vector6 = _4;
				vector7 = vector2;
				num2 = num;
				vector8 = vector9;
				vector10 = vector11;
				num3 = num4;
				if (!flag3)
				{
					Vector3 position = transform.position;
					quaternion2 = (Quaternion)num;
					vector = vector2;
					vector3 = _4;
					goto IL_34e5;
				}
			}
		}
		goto IL_3242;
		IL_32a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_32b0;
		IL_15b7:
		throw new NullReferenceException();
		IL_3242:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_3250;
		IL_1866:
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v1334 @ X0_v139+98]
		object obj14 = 0;
		bool flag4 = obj14 == null;
		Vector3 vector13;
		Vector3 vector12 = vector13;
		Vector3 vector15;
		Vector3 vector14 = vector15;
		Vector3 vector17;
		Vector3 vector16 = vector17;
		Vector3 vector18;
		vector6 = vector18;
		Vector3 vector19;
		vector7 = vector19;
		double num5;
		num2 = num5;
		if (flag4)
		{
			goto IL_3242;
		}
		// not recovered: Unmanaged memory load: [3CD4B80]
		object obj15 = 0;
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)obj14).GetEnumerator();
		List<System.__Canon>.Enumerator enumerator3 = default;
		vector5 = (Vector3)enumerator3;
		int _13;
		Transform transform2 = default;
		Vector3 vector20;
		nint num6 = default;
		object obj16;
		NullReferenceException ex3;
		Quaternion quaternion3;
		while (enumerator.MoveNext())
		{
			if (!(UnityEngine.Object)vector15)
			{
				continue;
			}
			bool flag5 = vector15 == (Vector3)(object)0;
			vector12 = vector13;
			vector14 = (Vector3)0;
			enumerator = enumerator3;
			ex3 = null;
			quaternion3 = (Quaternion)(&enumerator);
			quaternion = (Quaternion)(&enumerator);
			vector16 = vector17;
			obj11 = null;
			vector6 = vector18;
			vector7 = vector19;
			num2 = num5;
			if (!flag5)
			{
				GorillaBodyRig gorillaBodyRig = ((TestDummy)vector15)._0024TuhcKq;
				if (!gorillaBodyRig)
				{
					continue;
				}
				GorillaBodyRig _12 = ((TestDummy)vector15)._0024TuhcKq;
				bool flag6 = obj16 == null;
				object obj17 = !flag6;
				if (obj17 == null)
				{
					obj16 = 1;
				}
				bool flag7 = _0024oSFSZA(_12, vector18, vector8, out _13, out _11, out _9, out _10);
				bool flag8 = !flag7;
				transform2 = (Transform)(&_9);
				num6 = (nint)(&_10);
				num4 = num3;
				vector11 = vector10;
				vector9 = vector8;
				num = num5;
				vector4 = vector19;
				vector5 = vector18;
				obj10 = (GunHands._0024ZSYPRu)(&_11);
				if (flag8)
				{
					continue;
				}
				bool flag9 = _0024LMBgMN(0, vector3, vector18, _10);
				bool flag10 = !flag9;
				transform2 = (Transform)(&_9);
				num6 = (nint)(&_10);
				num4 = num5;
				vector11 = vector19;
				vector9 = vector18;
				num = (double)quaternion2;
				vector4 = vector;
				vector5 = vector3;
				obj10 = (GunHands._0024ZSYPRu)(&_11);
				if (flag10)
				{
					continue;
				}
				bool flag11 = _0024BvXaNb((UnityEngine.Object)vector15, (float)vector20);
				bool flag12 = !flag11;
				transform2 = (Transform)(&_9);
				num6 = (nint)(&_10);
				num4 = num5;
				vector11 = vector19;
				vector9 = vector18;
				num = (double)quaternion2;
				vector4 = vector;
				vector5 = vector20;
				obj10 = (GunHands._0024ZSYPRu)(&_11);
				if (flag12)
				{
					continue;
				}
				goto IL_1ac7;
			}
			goto IL_3250;
		}
		object obj18 = 13;
		goto IL_3c90;
		IL_3250:
		NullReferenceException ex4 = new NullReferenceException();
		Transform transform3 = transform2;
		double num7 = num4;
		Vector3 vector21 = vector11;
		Vector3 vector22 = vector9;
		double num8 = num;
		goto IL_3286;
		IL_34e5:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj19 = 0;
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v829 @ X0_v25+98]
		object obj21 = 0;
		UnityEngine.Object obj22 = (UnityEngine.Object)obj21;
		Vector3 vector23 = default;
		Vector3 vector25 = default;
		double num11 = default;
		Vector3 vector27 = default;
		Vector3 vector24;
		float num9;
		Vector3 vector26;
		double num10;
		Vector3 vector28;
		object obj29;
		double num12 = default;
		bool flag18 = default;
		bool flag19 = default;
		int num13 = default;
		int num14 = default;
		int num15 = default;
		bool flag17 = default;
		if ((bool)(UnityEngine.Object)obj21)
		{
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v1417 @ X0_v33+98]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v1419 @ X8_v29+14]
			bool flag13 = (nint)0 == 0;
			object obj26 = !flag13;
			if (obj26 != null || !Teams._0024UkJxAf())
			{
				bool flag14 = obj21 == null;
				vector12 = vector23;
				obj9 = 0;
				_9 = 0f;
				_10 = (Vector3)0;
				vector24 = vector25;
				num9 = _8;
				vector26 = _6;
				num10 = num11;
				vector20 = vector27;
				vector28 = _7;
				_11 = (Vector3)0;
				rigidbody = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				vector4 = _7;
				vector5 = vector27;
				obj10 = _2;
				vector16 = (Vector3)num4;
				obj11 = null;
				vector6 = _4;
				vector7 = vector2;
				num2 = num;
				vector8 = vector9;
				vector10 = vector11;
				num3 = num4;
				if (!flag14)
				{
					// not recovered: Unmanaged memory load: [v480 @ X23_v10 (UnityEngine.Object)+50]
					object obj27 = 0;
					// not recovered: Unmanaged memory load: [v480 @ X23_v10 (UnityEngine.Object)+50]
					bool flag15 = (nint)0 == 0;
					vector12 = vector23;
					obj9 = 0;
					_9 = 0f;
					_10 = (Vector3)0;
					vector24 = vector25;
					num9 = _8;
					vector26 = _6;
					num10 = num11;
					vector20 = vector27;
					vector28 = _7;
					_11 = (Vector3)0;
					rigidbody = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					vector4 = _7;
					vector5 = vector27;
					obj10 = _2;
					vector16 = (Vector3)num4;
					obj11 = null;
					vector6 = _4;
					vector7 = vector2;
					num2 = num;
					vector8 = vector9;
					vector10 = vector11;
					num3 = num4;
					if (!flag15)
					{
						object obj28 = obj27;
						// not recovered: Unmanaged memory load: [3CD5130]
						obj29 = 0;
						// not recovered: Unmanaged memory load: [v1770 @ X8_v32+126]
						quaternion = (Quaternion)0;
						// not recovered: Unmanaged memory load: [v1770 @ X8_v32+126]
						if ((nint)0 == 0)
						{
							goto IL_05f4;
						}
						// not recovered: Unmanaged memory load: [v1770 @ X8_v32+90]
						object obj30 = (nint)0 + (nint)8;
						bool flag16 = flag17;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v2021 @ X10_v32-8]
							num12 = 0.0 - (double)obj29;
							flag18 = num12 < 0.0;
							// not recovered: Unmanaged memory load: [v2021 @ X10_v32-8]
							flag19 = 0 == (nint)obj29;
							// not recovered: Unmanaged memory load: [v2021 @ X10_v32-8]
							num13 = 0 ^ obj29;
							// not recovered: Unmanaged memory load: [v2021 @ X10_v32-8]
							num14 = 0 ^ num12;
							num15 = num13 & num14;
							if (flag19)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v1770 @ X8_v32+126]
							quaternion = (Quaternion)(-1);
							num12 = (double)quaternion - 1.0;
							flag18 = num12 < 0.0;
							flag19 = num12 == 0.0;
							num13 = quaternion ^ 1;
							num14 = quaternion ^ num12;
							num15 = num13 & num14;
							obj29 = obj30 + 16;
							flag17 = quaternion != (Quaternion)(object)1;
							flag16 = flag17;
							obj30 = obj29;
							if (flag17)
							{
								continue;
							}
							goto IL_05f4;
						}
						quaternion = (Quaternion)obj30;
						object obj31 = obj28 + obj30;
						object obj32 = obj31 + 304;
						obj10 = _2;
						flag17 = flag16;
						obj29 = obj30;
						goto IL_359a;
					}
				}
				goto IL_3242;
			}
		}
		vector13 = vector23;
		obj9 = 0;
		_9 = 0f;
		_10 = (Vector3)0;
		vector24 = vector25;
		num9 = _8;
		vector26 = _6;
		num10 = num11;
		vector20 = vector27;
		vector28 = _7;
		_11 = (Vector3)0;
		rigidbody = null;
		vector15 = vector14;
		enumerator = (List<System.__Canon>.Enumerator)0;
		vector4 = _7;
		vector5 = vector27;
		obj10 = _2;
		obj16 = 0;
		bool flag20 = false;
		vector17 = (Vector3)num4;
		obj11 = null;
		Transform transform4 = transform2;
		vector18 = _4;
		vector19 = vector2;
		num5 = num;
		vector8 = vector9;
		vector10 = vector11;
		num3 = num4;
		goto IL_1866;
		IL_3fdc:
		float x = quaternion3.x;
		if (quaternion3.x == 0f)
		{
			goto IL_3aae;
		}
		float value = ((float*)(nint)x)->m_value;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj29 = 0;
		// not recovered: Unmanaged memory load: [v2060 @ X8_v13 (System.Single)+126]
		quaternion = (Quaternion)0;
		// not recovered: Unmanaged memory load: [v2060 @ X8_v13 (System.Single)+126]
		if ((nint)0 == 0)
		{
			goto IL_16fd;
		}
		// not recovered: Unmanaged memory load: [v2060 @ X8_v13 (System.Single)+90]
		object obj33 = (nint)0 + (nint)8;
		bool flag21 = flag17;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v2147 @ X10_v10-8]
			num12 = 0.0 - (double)obj29;
			flag18 = num12 < 0.0;
			// not recovered: Unmanaged memory load: [v2147 @ X10_v10-8]
			flag19 = 0 == (nint)obj29;
			// not recovered: Unmanaged memory load: [v2147 @ X10_v10-8]
			num13 = 0 ^ obj29;
			// not recovered: Unmanaged memory load: [v2147 @ X10_v10-8]
			num14 = 0 ^ num12;
			num15 = num13 & num14;
			if (flag19)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v2060 @ X8_v13 (System.Single)+126]
			quaternion = (Quaternion)(-1);
			num12 = (double)quaternion - 1.0;
			flag18 = num12 < 0.0;
			flag19 = num12 == 0.0;
			num13 = quaternion ^ 1;
			num14 = quaternion ^ num12;
			num15 = num13 & num14;
			obj29 = obj33 + 16;
			flag17 = quaternion != (Quaternion)(object)1;
			flag21 = flag17;
			obj33 = obj29;
			if (flag17)
			{
				continue;
			}
			goto IL_16fd;
		}
		quaternion = (Quaternion)obj33;
		float num16 = value + (float)obj33;
		float num17 = num16 + 304f;
		flag17 = flag21;
		obj29 = obj33;
		goto IL_3b5b;
		IL_4096:
		Transform transform5 = default;
		transform4 = transform5;
		goto IL_3fdc;
		IL_32b0:
		// not recovered: Method not found @186C100
		goto IL_32bf;
		IL_3286:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_3294;
		IL_2e95:
		// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+20]
		string text = (string)0;
		Transform _14 = transform2;
		// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+20]
		bool flag22 = _0024mYpkig(_1, _2, _14, (GorillaBodyRig)num18, (string)0, null, _13, _11, _9, _6, (Vector3)_8);
		bool flag23 = !flag22;
		Vector3 vector29 = default;
		vector4 = vector29;
		vector5 = _11;
		obj10 = _2;
		obj11 = (UnityEngine.Object)(object)_1;
		object obj34 = default;
		object obj35;
		object obj36;
		UnityEngine.Object obj38 = default;
		TestDummy testDummy;
		float num19;
		Vector3 vector30;
		int num20;
		double num21;
		if (!flag23)
		{
			bool flag24 = _0024TyWGSE == null;
			vector12 = vector23;
			transform5 = transform2;
			obj9 = obj34;
			vector24 = vector25;
			num9 = _8;
			vector26 = _6;
			num10 = num11;
			vector20 = vector27;
			vector28 = _7;
			rigidbody = null;
			testDummy = null;
			transform3 = transform2;
			num19 = _8;
			vector30 = _7;
			num20 = _13;
			// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
			num6 = 0;
			vector14 = (Vector3)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex3 = null;
			quaternion3 = (Quaternion)(&obj9);
			num7 = (double)vector23;
			vector21 = _6;
			vector22 = (Vector3)_9;
			num8 = 0.0;
			vector4 = vector29;
			vector5 = _11;
			num21 = 4.0;
			obj10 = _2;
			obj29 = obj35;
			obj16 = obj36;
			vector16 = (Vector3)num4;
			obj11 = (UnityEngine.Object)(object)_1;
			vector6 = _4;
			vector7 = vector2;
			num2 = num;
			vector8 = vector9;
			vector10 = vector11;
			if (flag24)
			{
				goto IL_3305;
			}
			// not recovered: Unmanaged memory load: [3CD5568]
			object obj37 = 0;
			float num22 = (float)vector27;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num23 = num22 + 0f;
			obj10 = (GunHands._0024ZSYPRu)obj37;
			((Dictionary<System.__Canon, float>)(object)_0024TyWGSE)[(System.__Canon)(object)obj38] = num23;
			vector4 = vector27;
			vector5 = (Vector3)num23;
			obj11 = obj38;
		}
		vector12 = vector23;
		transform5 = transform2;
		obj9 = obj34;
		vector24 = vector25;
		num9 = _8;
		vector26 = _6;
		num10 = num11;
		vector20 = vector27;
		vector28 = _7;
		rigidbody = null;
		testDummy = null;
		transform3 = transform2;
		num19 = _8;
		vector30 = _7;
		num20 = _13;
		// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
		num6 = 0;
		vector14 = (Vector3)0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		ex3 = null;
		quaternion3 = (Quaternion)(&obj9);
		num7 = (double)vector23;
		vector21 = _6;
		vector22 = (Vector3)_9;
		num8 = 0.0;
		num21 = 4.0;
		bool flag25;
		flag17 = flag25;
		int num24;
		num15 = num24;
		int num25;
		num14 = num25;
		int num26;
		num13 = num26;
		bool flag26;
		flag19 = flag26;
		bool flag27;
		flag18 = flag27;
		double num27;
		num12 = num27;
		obj29 = obj35;
		obj16 = obj36;
		flag20 = true;
		vector16 = (Vector3)num4;
		transform4 = transform2;
		vector6 = _4;
		vector7 = vector2;
		num2 = num;
		vector8 = vector9;
		object obj39 = 9;
		vector10 = vector11;
		num3 = num4;
		goto IL_3fdc;
		IL_3294:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_32a2;
		IL_1ac7:
		GorillaBodyRig gorillaBodyRig2 = ((TestDummy)vector15)._0024TuhcKq;
		bool flag28 = _0024mYpkig(_1, _2, transform4, gorillaBodyRig2, null, (TestDummy)vector15, _13, _11, _9, vector26, (Vector3)num9);
		bool flag29 = !flag28;
		vector4 = vector29;
		vector5 = _11;
		obj10 = _2;
		if (!flag29)
		{
			bool flag30 = _0024TyWGSE == null;
			vector12 = vector13;
			testDummy = (TestDummy)vector15;
			transform3 = transform4;
			num19 = num9;
			vector30 = vector28;
			text = null;
			num20 = _13;
			num6 = (nint)gorillaBodyRig2;
			vector14 = (Vector3)0;
			enumerator = enumerator3;
			ex3 = null;
			quaternion3 = (Quaternion)(&enumerator);
			num7 = (double)vector13;
			vector21 = vector26;
			vector22 = (Vector3)_9;
			num8 = 0.0;
			vector4 = vector29;
			vector5 = _11;
			obj10 = _2;
			quaternion = (Quaternion)(&enumerator);
			vector16 = vector17;
			obj11 = (UnityEngine.Object)(object)_1;
			vector6 = vector18;
			vector7 = vector19;
			num2 = num5;
			if (flag30)
			{
				goto IL_32f7;
			}
			// not recovered: Unmanaged memory load: [3CD5568]
			object obj40 = 0;
			float num28 = (float)vector20;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num29 = num28 + 0f;
			obj10 = (GunHands._0024ZSYPRu)obj40;
			((Dictionary<System.__Canon, float>)(object)_0024TyWGSE)[(System.__Canon)vector15] = num29;
			vector4 = vector20;
			vector5 = (Vector3)num29;
		}
		testDummy = (TestDummy)vector15;
		transform2 = transform4;
		num19 = num9;
		vector30 = vector28;
		text = null;
		num20 = _13;
		num6 = (nint)gorillaBodyRig2;
		num4 = (double)vector13;
		vector11 = vector26;
		vector9 = (Vector3)_9;
		num = 0.0;
		flag20 = true;
		obj18 = 9;
		goto IL_3c90;
		IL_32db:
		obj16 = 0;
		goto IL_15b7;
		IL_32cd:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_32db;
		IL_05f4:
		// not recovered: Method not found @186D9C8
		obj10 = null;
		goto IL_359a;
		IL_359a:
		// not recovered: Unmanaged memory load: [v2090 @ X0_v35+8]
		obj11 = (UnityEngine.Object)0;
		// not recovered: Indirect call: [v2090 @ X0_v35] (should have been resolved before IL gen)
		bool flag31 = obj34 == null;
		vector12 = vector23;
		transform5 = transform2;
		obj9 = obj34;
		_9 = 0f;
		_10 = (Vector3)0;
		vector24 = vector25;
		num9 = _8;
		vector26 = _6;
		num10 = num11;
		vector20 = vector27;
		vector28 = _7;
		_11 = (Vector3)0;
		rigidbody = null;
		transform3 = transform2;
		vector14 = (Vector3)0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		ex3 = null;
		quaternion3 = (Quaternion)(&obj9);
		num7 = num4;
		vector21 = vector11;
		vector22 = vector9;
		num8 = num;
		vector4 = _7;
		vector5 = vector27;
		vector16 = (Vector3)num4;
		vector6 = _4;
		vector7 = vector2;
		num2 = num;
		vector8 = vector9;
		vector10 = vector11;
		num3 = num4;
		if (flag31)
		{
			goto IL_32db;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		GorillaBodyRig gorillaBodyRig3 = (GorillaBodyRig)0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj15 = 0;
		_9 = 0f;
		_10 = (Vector3)0;
		_11 = (Vector3)0;
		Transform transform6 = transform2;
		nint num30 = num6;
		double num31 = num4;
		Vector3 vector31 = vector11;
		Vector3 vector32 = vector9;
		double num32 = num;
		Vector3 vector33 = _7;
		Vector3 vector34 = vector27;
		GunHands._0024ZSYPRu obj41 = obj10;
		flag25 = flag17;
		num24 = num15;
		num25 = num14;
		num26 = num13;
		flag26 = flag19;
		flag27 = flag18;
		num27 = num12;
		obj35 = obj29;
		obj36 = 0;
		GorillaBodyRig gorillaBodyRig4 = (GorillaBodyRig)66646016;
		object obj42 = obj34;
		object obj43 = 0;
		object obj49 = default;
		while (true)
		{
			object obj44 = obj42;
			// not recovered: Unmanaged memory load: [v2258 @ X8_v37+126]
			quaternion = (Quaternion)0;
			// not recovered: Unmanaged memory load: [v2258 @ X8_v37+126]
			if ((nint)0 == 0)
			{
				goto IL_0806;
			}
			// not recovered: Unmanaged memory load: [v2258 @ X8_v37+90]
			object obj45 = (nint)0 + (nint)8;
			bool flag32 = flag25;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2626 @ X10_v27-8]
				num27 = 0.0 - (double)gorillaBodyRig3;
				flag27 = num27 < 0.0;
				// not recovered: Unmanaged memory load: [v2626 @ X10_v27-8]
				flag26 = 0 == (nint)gorillaBodyRig3;
				// not recovered: Unmanaged memory load: [v2626 @ X10_v27-8]
				num26 = 0 ^ gorillaBodyRig3;
				// not recovered: Unmanaged memory load: [v2626 @ X10_v27-8]
				num25 = 0 ^ num27;
				num24 = num26 & num25;
				if (flag26)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2258 @ X8_v37+126]
				quaternion = (Quaternion)(-1);
				num27 = (double)quaternion - 1.0;
				flag27 = num27 < 0.0;
				flag26 = num27 == 0.0;
				num26 = quaternion ^ 1;
				num25 = quaternion ^ num27;
				num24 = num26 & num25;
				obj35 = obj45 + 16;
				flag25 = quaternion != (Quaternion)(object)1;
				flag32 = flag25;
				obj45 = obj35;
				if (flag25)
				{
					continue;
				}
				goto IL_0806;
			}
			quaternion = (Quaternion)obj45;
			object obj46 = obj44 + obj45;
			object obj47 = obj46 + 304;
			obj10 = obj41;
			flag25 = flag32;
			obj35 = obj45;
			goto IL_374f;
			IL_374f:
			// not recovered: Unmanaged memory load: [v2653 @ X0_v39+8]
			obj11 = (UnityEngine.Object)0;
			// not recovered: Indirect call: [v2653 @ X0_v39] (should have been resolved before IL gen)
			object obj48 = obj49 & 1;
			bool flag33 = obj48 == null;
			vector12 = vector23;
			transform5 = transform2;
			obj9 = obj34;
			vector24 = vector25;
			num9 = _8;
			vector26 = _6;
			num10 = num11;
			vector20 = vector27;
			vector28 = _7;
			rigidbody = null;
			transform3 = transform6;
			num6 = num30;
			vector14 = (Vector3)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex3 = null;
			quaternion3 = (Quaternion)(&obj9);
			num7 = num31;
			vector21 = vector31;
			vector22 = vector32;
			num8 = num32;
			vector4 = vector33;
			vector5 = vector34;
			num21 = 4.0;
			flag17 = flag25;
			num15 = num24;
			num14 = num25;
			num13 = num26;
			flag19 = flag26;
			flag18 = flag27;
			num12 = num27;
			obj29 = obj35;
			obj16 = obj36;
			vector16 = (Vector3)num4;
			vector6 = _4;
			vector7 = vector2;
			num2 = num;
			vector8 = vector9;
			vector10 = vector11;
			num3 = num4;
			if (flag33)
			{
				break;
			}
			bool flag34 = obj34 == null;
			vector12 = vector23;
			transform5 = transform2;
			obj9 = obj34;
			vector24 = vector25;
			num9 = _8;
			vector26 = _6;
			num10 = num11;
			vector20 = vector27;
			vector28 = _7;
			rigidbody = null;
			transform3 = transform6;
			num6 = num30;
			vector14 = (Vector3)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex3 = null;
			quaternion3 = (Quaternion)(&obj9);
			num7 = num31;
			vector21 = vector31;
			vector22 = vector32;
			num8 = num32;
			vector4 = vector33;
			vector5 = vector34;
			num21 = 4.0;
			flag17 = flag25;
			num15 = num24;
			num14 = num25;
			num13 = num26;
			flag19 = flag26;
			flag18 = flag27;
			num12 = num27;
			obj29 = obj35;
			vector16 = (Vector3)num4;
			vector6 = _4;
			vector7 = vector2;
			num2 = num;
			vector8 = vector9;
			vector10 = vector11;
			num3 = num4;
			if (flag34)
			{
				goto IL_3286;
			}
			object obj50 = obj34;
			// not recovered: Unmanaged memory load: [v2722 @ X8_v40+126]
			quaternion = (Quaternion)0;
			// not recovered: Unmanaged memory load: [v2722 @ X8_v40+126]
			if ((nint)0 == 0)
			{
				goto IL_0ab8;
			}
			// not recovered: Unmanaged memory load: [v2722 @ X8_v40+90]
			object obj51 = (nint)0 + (nint)8;
			bool flag35 = flag25;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2782 @ X10_v22-8]
				num27 = 0.0 - (double)obj15;
				flag27 = num27 < 0.0;
				// not recovered: Unmanaged memory load: [v2782 @ X10_v22-8]
				flag26 = 0 == (nint)obj15;
				// not recovered: Unmanaged memory load: [v2782 @ X10_v22-8]
				num26 = 0 ^ obj15;
				// not recovered: Unmanaged memory load: [v2782 @ X10_v22-8]
				num25 = 0 ^ num27;
				num24 = num26 & num25;
				if (flag26)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2722 @ X8_v40+126]
				quaternion = (Quaternion)(-1);
				num27 = (double)quaternion - 1.0;
				flag27 = num27 < 0.0;
				flag26 = num27 == 0.0;
				num26 = quaternion ^ 1;
				num25 = quaternion ^ num27;
				num24 = num26 & num25;
				obj35 = obj51 + 16;
				flag25 = quaternion != (Quaternion)(object)1;
				flag35 = flag25;
				obj51 = obj35;
				if (flag25)
				{
					continue;
				}
				goto IL_0ab8;
			}
			quaternion = (Quaternion)obj51;
			object obj52 = obj50 + obj51;
			object obj53 = obj52 + 304;
			flag25 = flag35;
			obj35 = obj51;
			goto IL_3954;
			IL_3954:
			// not recovered: Indirect call: [v2822 @ X0_v42] (should have been resolved before IL gen)
			bool flag36 = obj38;
			bool flag37 = !flag36;
			obj11 = null;
			if (!flag37)
			{
				bool flag38 = (object)obj38 == null;
				vector12 = vector23;
				transform5 = transform2;
				obj9 = obj34;
				vector24 = vector25;
				num9 = _8;
				vector26 = _6;
				num10 = num11;
				vector20 = vector27;
				vector28 = _7;
				rigidbody = null;
				transform3 = transform6;
				num6 = num30;
				vector14 = (Vector3)0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				ex3 = null;
				quaternion3 = (Quaternion)(&obj9);
				num7 = num31;
				vector21 = vector31;
				vector22 = vector32;
				num8 = num32;
				vector4 = vector33;
				vector5 = vector34;
				num21 = 4.0;
				flag17 = flag25;
				num15 = num24;
				num14 = num25;
				num13 = num26;
				flag19 = flag26;
				flag18 = flag27;
				num12 = num27;
				obj29 = obj35;
				vector16 = (Vector3)num4;
				obj11 = null;
				vector6 = _4;
				vector7 = vector2;
				num2 = num;
				vector8 = vector9;
				vector10 = vector11;
				num3 = num4;
				if (flag38)
				{
					goto IL_3294;
				}
				// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+38]
				bool flag39 = (UnityEngine.Object)0;
				bool flag40 = !flag39;
				obj11 = null;
				if (!flag40)
				{
					// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+38]
					bool flag41 = (nint)0 == 0;
					vector12 = vector23;
					transform5 = transform2;
					obj9 = obj34;
					vector24 = vector25;
					num9 = _8;
					vector26 = _6;
					num10 = num11;
					vector20 = vector27;
					vector28 = _7;
					rigidbody = null;
					transform3 = transform6;
					num6 = num30;
					vector14 = (Vector3)0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex3 = null;
					quaternion3 = (Quaternion)(&obj9);
					num7 = num31;
					vector21 = vector31;
					vector22 = vector32;
					num8 = num32;
					vector4 = vector33;
					vector5 = vector34;
					num21 = 4.0;
					flag17 = flag25;
					num15 = num24;
					num14 = num25;
					num13 = num26;
					flag19 = flag26;
					flag18 = flag27;
					num12 = num27;
					obj29 = obj35;
					vector16 = (Vector3)num4;
					obj11 = null;
					vector6 = _4;
					vector7 = vector2;
					num2 = num;
					vector8 = vector9;
					vector10 = vector11;
					num3 = num4;
					if (flag41)
					{
						goto IL_32a2;
					}
					// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+38]
					Vector3 position2 = ((Transform)0).position;
					object obj54 = vector34 - _4;
					object obj55 = vector33 - vector2;
					num32 -= num;
					object obj56 = obj54 * obj54;
					object obj57 = obj55 * obj55;
					object obj58 = obj56 + obj57;
					vector33 = (Vector3)(num32 * num32);
					vector34 = vector33 + obj58;
					num27 = (double)vector34 - 4.0;
					flag27 = num27 < 0.0;
					flag26 = num27 == 0.0;
					num26 = vector34 ^ 4.0;
					num25 = vector34 ^ num27;
					num24 = num26 & num25;
					flag25 = vector34 > (object)4.0;
					obj11 = null;
					if (!flag25)
					{
						// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
						bool flag42 = (UnityEngine.Object)0;
						bool flag43 = !flag42;
						obj11 = null;
						if (!flag43)
						{
							// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
							bool flag44 = (nint)0 == 0;
							vector12 = vector23;
							transform5 = transform2;
							obj9 = obj34;
							vector24 = vector25;
							num9 = _8;
							vector26 = _6;
							num10 = num11;
							vector20 = vector27;
							vector28 = _7;
							rigidbody = null;
							transform3 = transform6;
							num6 = num30;
							vector14 = (Vector3)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							ex3 = null;
							quaternion3 = (Quaternion)(&obj9);
							num7 = num31;
							vector21 = vector31;
							vector22 = vector32;
							num8 = num32;
							vector4 = vector33;
							vector5 = vector34;
							num21 = 4.0;
							flag17 = flag25;
							num15 = num24;
							num14 = num25;
							num13 = num26;
							flag19 = flag26;
							flag18 = flag27;
							num12 = num27;
							obj29 = obj35;
							vector16 = (Vector3)num4;
							obj11 = null;
							vector6 = _4;
							vector7 = vector2;
							num2 = num;
							vector8 = vector9;
							vector10 = vector11;
							num3 = num4;
							if (flag44)
							{
								goto IL_32bf;
							}
							// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
							GameObject gameObject = ((Component)0).gameObject;
							bool flag45 = (object)gameObject == null;
							vector12 = vector23;
							transform5 = transform2;
							obj9 = obj34;
							vector24 = vector25;
							num9 = _8;
							vector26 = _6;
							num10 = num11;
							vector20 = vector27;
							vector28 = _7;
							rigidbody = null;
							transform3 = transform6;
							num6 = num30;
							vector14 = (Vector3)0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							ex3 = null;
							quaternion3 = (Quaternion)(&obj9);
							num7 = num31;
							vector21 = vector31;
							vector22 = vector32;
							num8 = num32;
							vector4 = vector33;
							vector5 = vector34;
							num21 = 4.0;
							flag17 = flag25;
							num15 = num24;
							num14 = num25;
							num13 = num26;
							flag19 = flag26;
							flag18 = flag27;
							num12 = num27;
							obj29 = obj35;
							vector16 = (Vector3)num4;
							obj11 = null;
							vector6 = _4;
							vector7 = vector2;
							num2 = num;
							vector8 = vector9;
							vector10 = vector11;
							num3 = num4;
							if (flag45)
							{
								goto IL_32cd;
							}
							bool activeSelf = gameObject.activeSelf;
							bool flag46 = !activeSelf;
							obj11 = null;
							if (!flag46)
							{
								bool flag47 = obj43 == null;
								object obj59 = !flag47;
								if (obj59 == null)
								{
									obj43 = 1;
								}
								// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+20]
								bool flag48 = WarNet._0024GBSkKC((string)0);
								bool flag49 = !flag48;
								object obj60 = !flag49;
								// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+20]
								gorillaBodyRig4 = (GorillaBodyRig)0;
								obj11 = null;
								if (obj60 == null)
								{
									// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+60]
									gorillaBodyRig4 = (GorillaBodyRig)0;
									bool flag50 = obj36 == null;
									object obj61 = !flag50;
									if (obj61 == null)
									{
										obj36 = 1;
									}
									bool flag51 = _0024oSFSZA(gorillaBodyRig4, _4, vector9, out _13, out _11, out _9, out _10);
									bool flag52 = !flag51;
									transform6 = (Transform)(&_9);
									num30 = (nint)(&_10);
									num31 = num4;
									vector31 = vector11;
									vector32 = vector9;
									num32 = num;
									vector33 = vector2;
									vector34 = _4;
									obj10 = (GunHands._0024ZSYPRu)(&_11);
									obj11 = (UnityEngine.Object)(&_13);
									if (!flag52)
									{
										// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+F8]
										bool flag53 = _0024LMBgMN(0, vector3, _4, _10);
										bool flag54 = !flag53;
										transform6 = (Transform)(&_9);
										num30 = (nint)(&_10);
										num31 = num;
										vector31 = vector2;
										vector32 = _4;
										num32 = (double)quaternion2;
										vector33 = vector;
										vector34 = vector3;
										obj10 = (GunHands._0024ZSYPRu)(&_11);
										obj11 = (UnityEngine.Object)(&_13);
										if (!flag54)
										{
											bool flag55 = _0024BvXaNb(obj38, (float)vector27);
											bool flag56 = !flag55;
											transform6 = (Transform)(&_9);
											num30 = (nint)(&_10);
											num31 = num;
											vector31 = vector2;
											vector32 = _4;
											num32 = (double)quaternion2;
											vector33 = vector;
											vector34 = vector27;
											obj10 = (GunHands._0024ZSYPRu)(&_11);
											obj11 = obj38;
											if (!flag56)
											{
												// not recovered: Unmanaged memory load: [v2826 @ X0_v44 (UnityEngine.Object)+20]
												bool flag57 = WarNet._0024Xscigk((string)0, _2: true);
												bool flag58 = !flag57;
												object obj62 = !flag58;
												transform6 = (Transform)(&_9);
												num30 = (nint)(&_10);
												num31 = num;
												vector31 = vector2;
												vector32 = _4;
												num32 = (double)quaternion2;
												vector33 = vector;
												vector34 = vector27;
												obj10 = null;
												obj11 = (UnityEngine.Object)1;
												if (obj62 != null)
												{
													goto IL_2e95;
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
			bool flag59 = obj34 == null;
			object obj63 = !flag59;
			vector12 = vector23;
			transform5 = transform2;
			obj9 = obj34;
			vector24 = vector25;
			num9 = _8;
			vector26 = _6;
			num10 = num11;
			vector20 = vector27;
			vector28 = _7;
			rigidbody = null;
			transform3 = transform6;
			num6 = num30;
			vector14 = (Vector3)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex3 = null;
			quaternion3 = (Quaternion)(&obj9);
			num7 = num31;
			vector21 = vector31;
			vector22 = vector32;
			num8 = num32;
			vector4 = vector33;
			vector5 = vector34;
			num21 = 4.0;
			flag17 = flag25;
			num15 = num24;
			num14 = num25;
			num13 = num26;
			flag19 = flag26;
			flag18 = flag27;
			num12 = num27;
			obj29 = obj35;
			obj16 = obj36;
			vector16 = (Vector3)num4;
			vector6 = _4;
			vector7 = vector2;
			num2 = num;
			vector8 = vector9;
			vector10 = vector11;
			num3 = num4;
			obj41 = obj10;
			obj42 = obj34;
			if (obj63 != null)
			{
				continue;
			}
			goto IL_15b7;
			IL_0ab8:
			// not recovered: Method not found @186D9C8
			obj10 = null;
			goto IL_3954;
			IL_0806:
			// not recovered: Method not found @186D9C8
			obj10 = null;
			goto IL_374f;
		}
		flag20 = false;
		obj39 = 4;
		goto IL_4096;
		IL_3305:
		NullReferenceException ex8 = new NullReferenceException();
		num12 = (double)obj11 - 2.0;
		flag18 = num12 < 0.0;
		flag19 = num12 == 0.0;
		num13 = obj11 ^ 2;
		num14 = ((obj11 ^ num12) ? 1 : 0);
		num15 = num13 & num14;
		flag17 = (nint)obj11 != 2;
		if (!flag17)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			vector14 = (Vector3)1;
		}
		else
		{
			num12 = (double)obj11 - 1.0;
			flag18 = num12 < 0.0;
			flag19 = num12 == 0.0;
			num13 = obj11 ^ 1;
			num14 = ((obj11 ^ num12) ? 1 : 0);
			num15 = num13 & num14;
			flag17 = (nint)obj11 != 1;
			if (flag17)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj64 = default;
			ex3 = (NullReferenceException)obj64;
		}
		flag20 = false;
		obj39 = 0;
		num3 = (double)vector16;
		goto IL_4096;
		IL_32f7:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_3305;
		IL_3c90:
		// not recovered: Method not found @277284C
		vector12 = vector13;
		transform3 = transform2;
		vector14 = (Vector3)0;
		enumerator = enumerator3;
		ex3 = null;
		quaternion3 = (Quaternion)(&enumerator);
		num7 = num4;
		vector21 = vector11;
		vector22 = vector9;
		num8 = num;
		quaternion = (Quaternion)(&enumerator);
		vector16 = vector17;
		obj11 = null;
		ex = (NullReferenceException)(&enumerator);
		vector6 = vector18;
		vector7 = vector19;
		num2 = num5;
		goto IL_32b0;
		IL_3aae:
		bool flag60 = ex3 == null;
		object obj65 = !flag60;
		if (obj65 == null)
		{
			bool flag61 = vector14 == (Vector3)(object)0;
			object obj66 = !flag61;
			ex = ex3;
			if (obj66 == null)
			{
				object obj67 = obj39 | 4;
				num12 = (double)obj67 - 4.0;
				flag18 = num12 < 0.0;
				flag19 = num12 == 0.0;
				num13 = obj67 ^ 4;
				num14 = obj67 ^ num12;
				num15 = num13 & num14;
				flag17 = (nint)obj67 != 4;
				vector13 = vector12;
				transform2 = transform3;
				vector15 = vector14;
				num4 = num7;
				vector11 = vector21;
				vector9 = vector22;
				num = num8;
				vector17 = vector16;
				vector18 = vector6;
				vector19 = vector7;
				num5 = num2;
				bool result2 = flag20;
				if (!flag17)
				{
					goto IL_1866;
				}
				return result2;
			}
			goto IL_32b0;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		goto IL_32f7;
		IL_3b5b:
		// not recovered: Unmanaged memory load: [v2273 @ X0_v12 (System.Single)+8]
		obj11 = (UnityEngine.Object)0;
		// not recovered: Indirect call: v2273.m_value (System.Single) (should have been resolved before IL gen)
		goto IL_3aae;
		IL_32bf:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_32cd;
		IL_16fd:
		// not recovered: Method not found @186D9C8
		obj10 = null;
		goto IL_3b5b;
	}

	[Token(Token = "0x6000AD6")]
	[Address(RVA = "0x195E85C", Offset = "0x195A85C", Length = "0xC8")]
	private bool _0024BvXaNb(UnityEngine.Object _1, float _2)
	{
		if (_0024TyWGSE != null)
		{
			if (((Dictionary<System.__Canon, float>)(object)_0024TyWGSE).TryGetValue((System.__Canon)(object)_1, out float value))
			{
				bool flag = value < _2;
				object obj = !flag;
				float num = value - _2;
				bool flag2 = num == 0f;
				object obj2 = ~obj;
				object obj3 = obj2 | flag2;
				if (obj3 == null)
				{
					if (_0024TyWGSE != null)
					{
						float num2 = _2;
						// not recovered: Unmanaged memory load: [A1D9F8]
						float num3 = num2 + 0f;
						float num4 = value - num3;
						bool flag3 = num4 < 0f;
						bool flag4 = num4 == 0f;
						object obj4 = value ^ num3;
						object obj5 = value ^ num4;
						object obj6 = obj4 & obj5;
						bool flag5 = (nint)obj6 < 0;
						bool flag6 = flag3 == flag5;
						object obj7 = !flag4;
						object obj8 = flag6 & obj7;
						object obj9 = ~obj8;
						float value2 = ((obj9 != null) ? num3 : value);
						((Dictionary<System.__Canon, float>)(object)_0024TyWGSE)[(System.__Canon)(object)_1] = value2;
						return false;
					}
					goto IL_0197;
				}
			}
			return true;
		}
		goto IL_0197;
		IL_0197:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000AD7")]
	[Address(RVA = "0x195F434", Offset = "0x195B434", Length = "0x164")]
	private void _0024LlKCGB(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Vector3 _3, Vector3 _4)
	{
		_1._0024lnwWgp = 1f;
		object obj = _4 * _4;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		object obj4 = obj + obj2;
		object obj6 = default;
		object obj5 = obj6 * obj6;
		object obj7 = obj5 + obj4;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DCDC]
		object obj8 = obj7 * 0;
		double num = (double)obj8;
		// not recovered: Unmanaged memory load: [A1DF3C]
		double num2 = num + 0.0;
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
		int _5 = _2._0024hlTGix;
		double num4 = num3;
		// not recovered: Unmanaged memory load: [A1DD50]
		GunHands._0024HuNPDX(_5, (float)num4, 0f);
		AudioClip audioClip = _0024RuBzdh();
		((Blades)(object)audioClip)._0024uAINSi(audioClip, _3, 1f);
	}

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x195E924", Offset = "0x195A924", Length = "0xB10")]
	private bool _0024mYpkig(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Transform _3, GorillaBodyRig _4, string _5, TestDummy _6, int _7, Vector3 _8, float _9, Vector3 _10, Vector3 _11)
	{
		bool flag = _9 < 0f;
		double num = 0.0;
		double num2 = (double)_8;
		if (!flag)
		{
			bool flag2 = !((double)_9 > 1.0);
			num = _9;
			num2 = 1.0;
			if (!flag2)
			{
				num = 1.0;
				num2 = 1.0;
			}
		}
		if ((object)_3 != null)
		{
			Vector3 forward = _3.forward;
			Vector3 forward2 = _3.forward;
			Transform transform = WarCorpse._0024sUTZbr(_4, _7);
			if (!transform)
			{
				goto IL_04bf;
			}
			if ((object)transform != null)
			{
				object obj2 = default;
				object obj3 = default;
				object obj = obj2 - obj3;
				object obj4 = _11 - _10;
				IntPtr intPtr = default;
				object obj6 = default;
				object obj5 = (nint)intPtr - obj6;
				double num3 = (double)obj * num;
				double num4 = (double)obj4 * num;
				double num5 = (double)obj5 * num;
				double num6 = (double)obj3 + num3;
				double num7 = (double)_10 + num4;
				double num8 = (double)obj6 + num5;
				double num9 = num7 * num2;
				object obj7 = default;
				double num10 = num6 * (double)obj7;
				object obj8 = default;
				double num11 = num8 * (double)obj8;
				double num12 = num9 + num10;
				double num13 = num11 + num12;
				double num14 = num2 * num13;
				double num15 = (double)obj7 * num13;
				double num16 = (double)obj8 * num13;
				double num17 = num7 - num14;
				double num18 = num6 - num15;
				double num19 = num8 - num16;
				Quaternion rotation = transform.rotation;
				Quaternion rotation2 = default;
				Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
				object obj9 = 66646016;
				// not recovered: Unmanaged memory load: [A1DF48]
				if (_9 > 0f && num13 > (double)stabSpeed)
				{
					double num20 = num17 * num17;
					double num21 = num18 * num18;
					double num22 = num20 + num21;
					double num23 = num19 * num19;
					double num24 = num23 + num22;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					double num25 = num24;
					// not recovered: Unmanaged memory load: [A1D994]
					double num26 = num25 * 0.0;
					if (num13 > num26 && !_0024jxXsCa(null, _4))
					{
						double num27;
						if (_7 == 0)
						{
							num27 = 1.0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DF48]
							num27 = 0.0;
						}
						double num28;
						if (_7 == 1)
						{
							// not recovered: Unmanaged memory load: [A1DB74]
							num28 = 0.0;
						}
						else
						{
							num28 = num27;
						}
						Vector3 forward3 = _3.forward;
						float num29 = bladeEnd - stabDepth;
						float num30 = stabDamage * num29;
						float num31 = (float)_8 - num30;
						Vector3 position = transform.position;
						Vector3 vector = (Vector3)(num31 - obj7);
						Vector3 vector2 = (Quaternion)num19 * vector;
						Quaternion rotation3 = _3.rotation;
						double num32 = num6 * num19;
						double num33 = num19 * num6;
						double num34 = num6 * num16;
						double num35 = num16 * num6;
						double num36 = num32 + num33;
						double num37 = num15 * num16;
						double num38 = num15 * num19;
						double num39 = num34 + num35;
						double num40 = num19 * num15;
						double num41 = num16 * num15;
						double num42 = num37 + num36;
						double num43 = num40 + num39;
						double num44 = num42 - num41;
						double num45 = num43 - num38;
						_0024LlKCGB(_1, _2, _8, (Vector3)num7);
						double num46 = num28 * (double)stabDamage;
						AudioClip audioClip = _0024dAPdDV(stabSounds);
						((Blades)(object)audioClip)._0024uAINSi(audioClip, _8, 1f);
						((Blades)(object)audioClip)._0024DDRkMy(_1, _4, _5, _7, (Vector3)num19, (Quaternion)num44);
						Vector3 forward4 = _3.forward;
						((Blades)forward4)._0024UmnGns(_4, (Transform)(object)_4, _8, (Vector3)num19);
						if ((bool)_6)
						{
							Vector3 forward5 = _3.forward;
							if ((object)_6 != null)
							{
								Vector3 _12 = _8 * 1.5;
								_6._0024szNFds((float)num46, _12, _3: false);
								bool flag3 = _1 == null;
								object obj10 = !flag3;
								if (obj10 != null)
								{
									goto IL_0b05;
								}
							}
						}
						else if (_1 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj11 = 0;
							object obj12 = obj11;
							// not recovered: Unmanaged memory load: [v1377 @ X8_v47+98]
							object obj13 = 0;
							// not recovered: Unmanaged memory load: [v1378 @ X8_v48+48]
							Vector3 vector3 = (Quaternion)num44 * (Vector3)0;
							object obj14 = obj11;
							// not recovered: Unmanaged memory load: [v1426 @ X8_v49+98]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v1432 @ X8_v50+18]
							Vector3 vector4 = (Quaternion)num44 * (Vector3)0;
							_0024MftCyl(Say.Stab, _5, _1._0024FhUNUQ, _7, (float)num46, (Vector3)num19, (Vector3)num44, (Vector3)num44, (float)num45);
							goto IL_0b05;
						}
						goto IL_0b64;
					}
				}
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (num19 < (double)slashSpeed)
				{
					goto IL_04bf;
				}
				double num47 = num18 / num19;
				double num48 = num17 / num19;
				double num49 = num19 / num19;
				Vector3 up = _3.up;
				double num50 = num48 * num17;
				double num51 = num47 * num19;
				double num52 = num50 + num51;
				double num53 = num49 * num16;
				double num54 = num53 + num52;
				bool flag4 = slashSpeed == fullSpeed;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				double num55 = 0.0;
				if (!flag4)
				{
					double num56 = num19 - (double)slashSpeed;
					float num57 = fullSpeed - slashSpeed;
					double num58 = num56 / (double)num57;
					bool flag5 = num58 < 0.0;
					num55 = 0.0;
					if (!flag5)
					{
						bool flag6 = num58 > 1.0;
						num55 = 1.0;
						if (!flag6)
						{
							num55 = num58;
						}
					}
				}
				double num59 = num54;
				// not recovered: Unmanaged memory load: [A1DE54]
				double num60 = num59 + 0.0;
				double num61 = num60;
				// not recovered: Unmanaged memory load: [A1DC60]
				double num62 = num61 / 0.0;
				double num63;
				if (num62 < 0.0)
				{
					// not recovered: Unmanaged memory load: [A1DE08]
					num63 = 0.0;
				}
				else
				{
					bool flag7 = num62 > 1.0;
					num63 = 1.0;
					if (!flag7)
					{
						double num64 = num62;
						// not recovered: Unmanaged memory load: [A1DF48]
						double num65 = num64 * 0.0;
						double num66 = num65;
						// not recovered: Unmanaged memory load: [A1DE08]
						num63 = num66 + 0.0;
					}
				}
				double num67;
				if (_7 == 0)
				{
					num67 = 1.0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [A1DBC4]
					num67 = 0.0;
				}
				if (_7 == 1)
				{
					// not recovered: Unmanaged memory load: [A1DCE0]
					num67 = 0.0;
				}
				Vector3 forward6 = _3.forward;
				double num68 = num19;
				// not recovered: Unmanaged memory load: [A1DCE0]
				double num69 = num68 * 0.0;
				double num70 = num18 * (double)fullSpeed;
				double num71 = num18 * (double)slashHigh;
				double num72 = num17;
				// not recovered: Unmanaged memory load: [A1DCE0]
				double num73 = num72 * 0.0;
				// not recovered: Unmanaged memory load: [v255 @ X29_v5+2A2]
				bool flag8 = (nint)0 == 0;
				object obj16 = !flag8;
				if (obj16 == null)
				{
					_ = 1;
				}
				double num74 = num69 - num70;
				double num75 = num71 - num73;
				float num76 = slashHigh - slashLow;
				double num77 = num75 * num75;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				double num78 = (double)num76 * num55;
				// not recovered: Unmanaged memory load: [A1DF8C]
				double num79;
				if (num77 > 0.0)
				{
					num79 = num74 / num77;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj17 = 0;
					object obj18 = obj17;
					// not recovered: Unmanaged memory load: [v1232 @ X8_v34+98]
					object obj19 = 0;
					num79 = (double)obj19;
				}
				double num80 = (double)slashLow + num78;
				Vector3 position2 = transform.position;
				Vector3 vector5 = _8 - num80;
				Vector3 vector6 = (Quaternion)num19 * vector5;
				Vector3 vector7 = (Quaternion)num19 * (Vector3)num79;
				Vector3 vector8 = (Quaternion)num19 * (Vector3)num48;
				_0024LlKCGB(_1, _2, _8, (Vector3)num7);
				double num81 = num17;
				// not recovered: Unmanaged memory load: [A1DF3C]
				double num82 = num81 * 0.0;
				double num83 = num18;
				// not recovered: Unmanaged memory load: [A1DF3C]
				double num84 = num83 * 0.0;
				double num85 = num19;
				// not recovered: Unmanaged memory load: [A1DF3C]
				double num86 = num85 * 0.0;
				double num87 = num82 * num82;
				double num88 = num84 * num84;
				double num89 = num87 + num88;
				double num90 = num86 * num86;
				double num91 = num90 + num89;
				double num92 = num80 * num63;
				Quaternion quaternion2;
				Vector3 _13;
				if (num91 > 16.0)
				{
					quaternion2 = (Quaternion)num19;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					double num93 = num82 / 16.0;
					num82 = num93 * 4.0;
					_13 = (Vector3)num19;
				}
				else
				{
					_13 = (Vector3)num19;
					quaternion2 = (Quaternion)num19;
				}
				double num94 = num67 * num92;
				_0024oHddeu(_4, _7, (Vector3)quaternion2, _13, (Vector3)num19, (float)num16, (Vector3)num92);
				if (!_6)
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object _14 = 0;
					_0024MftCyl(Say.Slash, _5, (string)_14, _7, (float)num94, (Vector3)quaternion2, (Vector3)num19, (Vector3)num19, (float)num16);
					goto IL_077f;
				}
				if (!(num92 < (double)severDamage))
				{
					int num95 = Stump._0024PrIfcx(_7);
					int num96 = (int)(num95 & 0x80000000L);
					bool flag9 = num96 == 0;
					object obj20 = !flag9;
					if (obj20 == null)
					{
						bool flag10 = Stump._0024mRSvQd(_4, _7, _8, (Vector3)num79, (Vector3)num82, _6: true);
					}
				}
				if ((object)_6 != null)
				{
					Vector3 _15 = (Vector3)(num82 * 0.5);
					_6._0024szNFds((float)num94, _15, _3: false, _4: false, _5: true);
					return true;
				}
			}
		}
		goto IL_0b64;
		IL_04bf:
		return false;
		IL_077f:
		return true;
		IL_0b05:
		string text = _0024TuhcKq;
		if (_1._0024FhUNUQ == text)
		{
			_0024psTQqb(_1: true);
			return true;
		}
		goto IL_077f;
		IL_0b64:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000AD9")]
	[Address(RVA = "0x195F7D8", Offset = "0x195B7D8", Length = "0x1B0")]
	private unsafe bool _0024jxXsCa(string _1, GorillaBodyRig _2)
	{
		bool flag = _0024LzQUwC == null;
		object obj2 = default;
		object obj = obj2;
		UnityEngine.Object obj3 = (UnityEngine.Object)66646016;
		GorillaBodyRig gorillaBodyRig;
		GorillaBodyRig gorillaBodyRig2 = default;
		object obj5 = default;
		NullReferenceException ex = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
		GorillaBodyRig gorillaBodyRig3;
		object obj6;
		NullReferenceException ex2;
		UnityEngine.Object obj7;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		object obj9 = default;
		NullReferenceException ex3 = default;
		bool result;
		NullReferenceException ex4;
		string text = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD54E8]
			object obj4 = 0;
			text = (string)obj4;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
			bool flag2 = values == null;
			obj = obj2;
			obj3 = (UnityEngine.Object)66646016;
			if (!flag2)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				gorillaBodyRig = gorillaBodyRig2;
				obj5 = 0;
				ex = (NullReferenceException)(&enumerator2);
				obj3 = (UnityEngine.Object)66646016;
				bool flag3;
				while (true)
				{
					flag3 = enumerator2.MoveNext();
					bool flag4 = !flag3;
					gorillaBodyRig3 = gorillaBodyRig;
					obj6 = obj5;
					ex2 = ex;
					obj7 = obj3;
					if (flag4)
					{
						break;
					}
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [v81 @ stack_-58+18]
						ex = (NullReferenceException)0;
						// not recovered: Unmanaged memory load: [v81 @ stack_-58+18]
						if ((nint)0 == 3)
						{
							// not recovered: Unmanaged memory load: [v81 @ stack_-58+30]
							obj7 = (UnityEngine.Object)0;
							bool flag5 = obj5 == null;
							object obj8 = !flag5;
							if (obj8 == null)
							{
								obj5 = 1;
							}
							bool flag6 = obj7 == gorillaBodyRig2;
							bool flag7 = !flag6;
							gorillaBodyRig3 = null;
							obj6 = obj5;
							ex2 = ex;
							gorillaBodyRig = null;
							obj3 = obj7;
							if (!flag7)
							{
								break;
							}
						}
						continue;
					}
					goto IL_01ca;
				}
				// not recovered: Method not found @27B0764
				obj = 0;
				enumerator2 = enumerator3;
				obj9 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator2);
				text = null;
				ex4 = (NullReferenceException)(&enumerator2);
				result = flag3;
				goto IL_017d;
			}
		}
		goto IL_020f;
		IL_020f:
		ex4 = new NullReferenceException();
		goto IL_021d;
		IL_017d:
		bool flag8 = obj == null;
		object obj10 = !flag8;
		gorillaBodyRig2 = gorillaBodyRig3;
		obj5 = obj6;
		ex = ex2;
		obj3 = obj7;
		if (obj10 == null)
		{
			return result;
		}
		goto IL_021d;
		IL_0428:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_021d:
		// not recovered: Method not found @186C100
		object obj11;
		OutOfMemoryException ex5;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj11 = obj9;
		}
		else
		{
			bool flag9 = (nint)text != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag9)
			{
				goto IL_0428;
			}
			// not recovered: Method not found @3AE3D70
			object obj12 = default;
			obj11 = obj12;
			// not recovered: Method not found @3AE3D80
			obj9 = obj12;
		}
		// not recovered: Method not found @27B0764
		bool flag10 = obj11 == null;
		object obj13 = !flag10;
		if (obj13 == null)
		{
			gorillaBodyRig3 = gorillaBodyRig2;
			obj6 = obj5;
			ex2 = ex;
			text = null;
			ex4 = ex3;
			result = false;
			obj7 = obj3;
			goto IL_017d;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		text = null;
		ex5 = ex7;
		goto IL_0428;
		IL_01ca:
		NullReferenceException ex8 = new NullReferenceException();
		gorillaBodyRig2 = gorillaBodyRig;
		obj = 0;
		enumerator2 = enumerator3;
		obj9 = 0;
		enumerator4 = enumerator3;
		ex3 = (NullReferenceException)(&enumerator2);
		text = null;
		goto IL_020f;
	}

	[Token(Token = "0x6000ADA")]
	[Address(RVA = "0x195F988", Offset = "0x195B988", Length = "0x11C")]
	private void _0024DDRkMy(_0024NUARFb _1, GorillaBodyRig _2, string _3, int _4, Vector3 _5, Quaternion _6)
	{
		_1._0024RgafhA = Mode.Stuck;
		object obj = _1 + 48;
		obj = _2;
		// not recovered: Method not found @1833880
		object obj2 = _1 + 56;
		obj2 = _3;
		// not recovered: Method not found @1833880
		Transform transform = WarCorpse._0024sUTZbr(_2, _4);
		object obj3 = _1 + 72;
		obj3 = transform;
		// not recovered: Method not found @1833880
		_ = 1065353216;
		_ = 0;
	}

	[Token(Token = "0x6000ADB")]
	[Address(RVA = "0x195FAA4", Offset = "0x195BAA4", Length = "0x11C")]
	private void _0024UmnGns(GorillaBodyRig _1, Transform _2, Vector3 _3, Vector3 _4)
	{
		if (WarCorpse._0024RDPaOs)
		{
			Wounds._0024qRwTSV(_1, _3, _4);
			Vector3 _5 = 0 - _4;
			// not recovered: Unmanaged memory load: [A1D998]
			GunFX._0024qtYPYC(_3, _5, 0f);
		}
	}

	[Token(Token = "0x6000ADC")]
	[Address(RVA = "0x195FFF4", Offset = "0x195BFF4", Length = "0xB00")]
	private unsafe void _0024oHddeu(GorillaBodyRig _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5, float _6, Vector3 _7)
	{
		// not recovered: Unmanaged memory load: [3CD5578]
		object obj = 0;
		_0024RGZnap obj2 = new _0024RGZnap();
		bool flag = obj2 == null;
		_0024RGZnap obj4 = default;
		_0024RGZnap obj3 = obj4;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3 vector = _4;
		Vector3 vector2 = _3;
		Vector3 vector4 = default;
		Vector3 vector3 = vector4;
		Vector3 vector6 = default;
		Vector3 vector5 = vector6;
		Vector3 vector8 = default;
		Vector3 vector7 = vector8;
		Vector3 vector10 = default;
		Vector3 vector9 = vector10;
		int num = _2;
		object obj5 = null;
		GorillaBodyRig gorillaBodyRig = _1;
		Transform transform;
		Vector3 vector14 = default;
		Vector3 vector15 = default;
		Vector3 vector16 = default;
		Vector3 vector17 = default;
		Vector3 vector18 = default;
		Vector3 vector19 = default;
		Vector3 vector20 = default;
		Vector3 vector21 = default;
		Vector3 vector22 = default;
		Vector3 vector23 = default;
		Vector3 vector24 = default;
		Vector3 vector25 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj22 = default;
		NullReferenceException ex = default;
		object obj30;
		nint num2;
		float num3;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B80]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD47C0]
			List<System.__Canon> list = (List<System.__Canon>)0;
			obj = obj2 + 16;
			obj = _1;
			// not recovered: Method not found @1833880
			transform = WarCorpse._0024sUTZbr((GorillaBodyRig)obj, _2);
			if (!transform)
			{
				return;
			}
			bool flag2 = (object)transform == null;
			obj3 = obj4;
			enumerator = (List<System.__Canon>.Enumerator)0;
			vector = _4;
			vector2 = _3;
			vector3 = vector4;
			vector5 = vector6;
			vector7 = vector8;
			vector9 = vector10;
			num = 0;
			obj5 = null;
			gorillaBodyRig = (GorillaBodyRig)(object)transform;
			if (!flag2)
			{
				Vector3 position = transform.position;
				Quaternion rotation = transform.rotation;
				Vector3 vector11 = (Quaternion)_3 * _3;
				Quaternion rotation2 = transform.rotation;
				Vector3 vector12 = (Quaternion)_3 * _4;
				Quaternion rotation3 = transform.rotation;
				Vector3 vector13 = (Quaternion)_3 * _5;
				// not recovered: Unmanaged memory load: [3CD5550]
				object obj7 = 0;
				object obj8 = default;
				Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CD5588]
				obj8 = 0;
				bool flag3 = _0024WJOzDE == null;
				obj3 = obj4;
				enumerator = (List<System.__Canon>.Enumerator)0;
				vector = _4;
				vector2 = _3;
				vector3 = vector4;
				vector5 = vector6;
				Predicate<System.__Canon> predicate2 = predicate;
				num2 = unchecked((nint)null);
				vector14 = vector4;
				vector15 = vector6;
				vector16 = _3;
				vector17 = vector4;
				vector18 = _3;
				vector19 = vector6;
				vector20 = vector4;
				vector21 = vector6;
				vector22 = _3;
				num3 = _6;
				vector7 = vector23;
				vector9 = _5;
				vector24 = vector6;
				vector25 = vector23;
				num = (int)obj8;
				list = (List<System.__Canon>)(object)_0024WJOzDE;
				obj5 = obj2;
				gorillaBodyRig = (GorillaBodyRig)(object)transform;
				if (!flag3)
				{
					int num4 = ((List<System.__Canon>)(object)_0024WJOzDE).RemoveAll(predicate);
					// not recovered: Unmanaged memory load: [3CD5590]
					object obj9 = 0;
					list = (List<System.__Canon>)(object)_0024WJOzDE;
					_0024brVulo obj10 = new _0024brVulo();
					bool flag4 = obj10 == null;
					obj3 = obj4;
					enumerator = (List<System.__Canon>.Enumerator)0;
					vector = _4;
					vector2 = _3;
					vector3 = vector4;
					vector5 = vector6;
					predicate2 = predicate;
					num2 = unchecked((nint)null);
					vector14 = vector4;
					vector15 = vector6;
					vector16 = _3;
					vector17 = vector4;
					vector18 = _3;
					vector19 = vector6;
					vector20 = vector4;
					vector21 = vector6;
					vector22 = _3;
					num3 = _6;
					vector7 = vector23;
					vector9 = _5;
					vector24 = vector6;
					vector25 = _3;
					num = 0;
					obj5 = null;
					gorillaBodyRig = (GorillaBodyRig)(object)transform;
					if (!flag4)
					{
						obj5 = obj;
						predicate2 = (Predicate<System.__Canon>)(obj10 + 16);
						predicate2 = (Predicate<System.__Canon>)obj;
						// not recovered: Method not found @1833880
						float num5 = default;
						((Delegate)predicate2).method = (IntPtr)num5;
						((Delegate)predicate2).method_ptr = (IntPtr)vector6;
						((Delegate)predicate2).invoke_impl = (IntPtr)_4;
						((Delegate)predicate2).m_target = vector8;
						float time = Time.time;
						((Delegate)predicate2).delegate_trampoline = (IntPtr)time;
						bool flag5 = _0024WJOzDE == null;
						obj3 = obj4;
						enumerator = (List<System.__Canon>.Enumerator)0;
						vector = vector10;
						vector2 = (Vector3)time;
						vector3 = vector4;
						vector5 = _4;
						num2 = unchecked((nint)null);
						vector14 = vector4;
						vector15 = vector6;
						vector16 = _3;
						vector17 = vector4;
						vector18 = _3;
						vector19 = vector6;
						vector20 = vector4;
						vector21 = vector6;
						vector22 = _3;
						num3 = _6;
						vector7 = vector23;
						vector9 = _5;
						vector24 = vector6;
						vector25 = _3;
						num = 0;
						gorillaBodyRig = (GorillaBodyRig)(object)transform;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CD5580]
							object obj11 = 0;
							System.__Canon[] items = list._items;
							object obj12 = obj11;
							int version = list._version + 1;
							list._version = version;
							bool flag6 = list._items == null;
							obj3 = obj4;
							enumerator = (List<System.__Canon>.Enumerator)0;
							vector = vector10;
							vector2 = (Vector3)time;
							vector3 = vector4;
							vector5 = _4;
							num2 = unchecked((nint)null);
							vector14 = vector4;
							vector15 = vector6;
							vector16 = _3;
							vector17 = vector4;
							vector18 = _3;
							vector19 = vector6;
							vector20 = vector4;
							vector21 = vector6;
							vector22 = _3;
							num3 = _6;
							vector7 = vector23;
							vector9 = _5;
							vector24 = vector6;
							vector25 = _3;
							num = 0;
							gorillaBodyRig = (GorillaBodyRig)(object)transform;
							if (!flag6)
							{
								version = list._size;
								bool flag7 = list._size < items.Length;
								object obj13 = !flag7;
								if (obj13 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag8 = list._size < items.Length;
									object obj14 = !flag8;
									obj3 = obj4;
									enumerator = (List<System.__Canon>.Enumerator)0;
									vector = vector10;
									vector2 = (Vector3)time;
									vector3 = vector4;
									vector5 = _4;
									num2 = unchecked((nint)null);
									vector14 = vector4;
									vector15 = vector6;
									vector16 = _3;
									vector17 = vector4;
									vector18 = _3;
									vector19 = vector6;
									vector20 = vector4;
									vector21 = vector6;
									vector22 = _3;
									num3 = _6;
									vector7 = vector23;
									vector9 = _5;
									vector24 = vector6;
									vector25 = _3;
									num = 0;
									gorillaBodyRig = (GorillaBodyRig)(object)transform;
									if (obj14 != null)
									{
										goto IL_1b85;
									}
									object obj15 = list._items + list._size;
									object obj16 = obj15 + 32;
									obj16 = obj10;
									// not recovered: Method not found @1833880
									num = 0;
									obj5 = obj10;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v317 @ X9_v14+38]
									object obj17 = 0;
									// not recovered: Unmanaged memory load: [v1340 @ X8_v72+58]
									num = 0;
									((List<System.__Canon>)(object)_0024WJOzDE).AddWithResize((System.__Canon)(object)obj10);
									obj5 = obj10;
								}
								object obj18 = obj6;
								// not recovered: Unmanaged memory load: [v1391 @ X8_v62+98]
								object obj19 = 0;
								// not recovered: Unmanaged memory load: [v381 @ X8_v63+100]
								bool flag9 = (nint)0 == 0;
								obj3 = obj4;
								enumerator = (List<System.__Canon>.Enumerator)0;
								vector = vector10;
								vector2 = (Vector3)time;
								vector3 = vector4;
								vector5 = _4;
								num2 = unchecked((nint)null);
								vector14 = vector4;
								vector15 = vector6;
								vector16 = _3;
								vector17 = vector4;
								vector18 = _3;
								vector19 = vector6;
								vector20 = vector4;
								vector21 = vector6;
								vector22 = _3;
								num3 = _6;
								vector7 = vector23;
								vector9 = _5;
								vector24 = vector6;
								vector25 = _3;
								gorillaBodyRig = (GorillaBodyRig)(object)transform;
								if (!flag9)
								{
									vector22 = _3 + _3;
									vector20 = vector4 + vector4;
									vector21 = vector6 + vector6;
									// not recovered: Unmanaged memory load: [v381 @ X8_v63+100]
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)0).GetEnumerator();
									// not recovered: Unmanaged memory load: [A1D790]
									vector25 = (Vector3)0;
									vector = vector10;
									vector2 = (Vector3)enumerator3;
									vector5 = vector6;
									while (enumerator.MoveNext())
									{
										if (!(UnityEngine.Object)(object)obj4)
										{
											continue;
										}
										if (obj4 == null)
										{
											goto IL_1aa8;
										}
										// not recovered: Unmanaged memory load: [v137 @ stack_-C8 (Blades+$RGZnap)+238]
										if ((nint)0 == 0)
										{
											continue;
										}
										float num6 = ((WarCorpse)(object)obj4)._0024lcpame;
										bool flag10 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector25);
										vector2 = (Vector3)num6;
										if (flag10)
										{
											continue;
										}
										// not recovered: Unmanaged memory load: [v137 @ stack_-C8 (Blades+$RGZnap)+240]
										bool flag11 = (UnityEngine.Object)0 == (UnityEngine.Object)obj;
										bool flag12 = !flag11;
										vector2 = (Vector3)num6;
										num = 0;
										if (flag12)
										{
											continue;
										}
										bool flag13 = ((WarCorpse)(object)obj4)._0024FWzkhM;
										bool flag14 = !flag13;
										object obj20 = !flag14;
										vector2 = (Vector3)num6;
										num = 0;
										if (obj20 != null)
										{
											continue;
										}
										List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024tBdmgA;
										_0024brVulo obj21 = new _0024brVulo();
										bool flag15 = obj21 == null;
										obj3 = null;
										enumerator = enumerator3;
										obj22 = 0;
										ex = (NullReferenceException)(&enumerator);
										vector2 = (Vector3)num6;
										vector3 = vector4;
										num2 = unchecked((nint)null);
										vector14 = vector4;
										vector15 = vector6;
										vector16 = _3;
										vector17 = vector4;
										vector18 = _3;
										vector19 = vector6;
										num3 = _6;
										vector7 = vector23;
										vector9 = _5;
										vector24 = _7;
										num = 0;
										obj5 = null;
										gorillaBodyRig = (GorillaBodyRig)(object)transform;
										if (!flag15)
										{
											object obj23 = obj21 + 72;
											obj23 = obj4;
											// not recovered: Method not found @1833880
											((List<System.__Canon>)(object)obj21)._size = _2;
											((List<System.__Canon>)(object)obj21)._version = (int)_3;
											((List<System.__Canon>)(object)obj21)._syncRoot = vector6;
											float time2 = Time.time;
											bool flag16 = _0024tBdmgA == null;
											obj3 = null;
											enumerator = enumerator3;
											obj22 = 0;
											ex = (NullReferenceException)(&enumerator);
											vector = vector10;
											vector2 = (Vector3)time2;
											vector3 = vector4;
											vector5 = _4;
											num2 = unchecked((nint)null);
											vector14 = vector4;
											vector15 = vector6;
											vector16 = _3;
											vector17 = vector4;
											vector18 = _3;
											vector19 = vector6;
											num3 = _6;
											vector7 = vector23;
											vector9 = _5;
											vector24 = _7;
											num = 0;
											obj5 = obj4;
											gorillaBodyRig = (GorillaBodyRig)(object)transform;
											if (!flag16)
											{
												System.__Canon[] items2 = list2._items;
												object obj24 = obj11;
												version = list2._version + 1;
												list2._version = version;
												bool flag17 = list2._items == null;
												obj3 = null;
												enumerator = enumerator3;
												obj22 = 0;
												ex = (NullReferenceException)(&enumerator);
												vector = vector10;
												vector2 = (Vector3)time2;
												vector3 = vector4;
												vector5 = _4;
												num2 = unchecked((nint)null);
												vector14 = vector4;
												vector15 = vector6;
												vector16 = _3;
												vector17 = vector4;
												vector18 = _3;
												vector19 = vector6;
												num3 = _6;
												vector7 = vector23;
												vector9 = _5;
												vector24 = _7;
												num = 0;
												obj5 = obj4;
												gorillaBodyRig = (GorillaBodyRig)(object)transform;
												if (!flag17)
												{
													version = list2._size;
													bool flag18 = list2._size < items2.Length;
													object obj25 = !flag18;
													if (obj25 == null)
													{
														int size2 = list2._size + 1;
														list2._size = size2;
														bool flag19 = list2._size < items2.Length;
														object obj26 = !flag19;
														obj3 = null;
														enumerator = enumerator3;
														obj22 = 0;
														ex = (NullReferenceException)(&enumerator);
														vector = vector10;
														vector2 = (Vector3)time2;
														vector3 = vector4;
														vector5 = _4;
														num2 = unchecked((nint)null);
														vector14 = vector4;
														vector15 = vector6;
														vector16 = _3;
														vector17 = vector4;
														vector18 = _3;
														vector19 = vector6;
														num3 = _6;
														vector7 = vector23;
														vector9 = _5;
														vector24 = _7;
														num = 0;
														obj5 = obj4;
														gorillaBodyRig = (GorillaBodyRig)(object)transform;
														if (obj26 == null)
														{
															object obj27 = list2._items + list2._size;
															object obj28 = obj27 + 32;
															obj28 = obj21;
															// not recovered: Method not found @1833880
															vector = vector10;
															vector2 = (Vector3)time2;
															vector5 = _4;
															num = 0;
															continue;
														}
														goto IL_1b77;
													}
													// not recovered: Unmanaged memory load: [v465 @ X9_v18+38]
													object obj29 = 0;
													// not recovered: Unmanaged memory load: [v1487 @ X8_v71+58]
													num = 0;
													((List<System.__Canon>)(object)_0024tBdmgA).AddWithResize((System.__Canon)(object)obj21);
													vector = vector10;
													vector2 = (Vector3)time2;
													vector5 = _4;
													continue;
												}
											}
											goto IL_1b4c;
										}
										goto IL_1b5a;
									}
									// not recovered: Method not found @277284C
									obj3 = null;
									enumerator = enumerator3;
									obj22 = 0;
									ex = (NullReferenceException)(&enumerator);
									vector3 = vector4;
									num2 = unchecked((nint)null);
									vector14 = vector4;
									vector15 = vector6;
									vector16 = _3;
									vector17 = vector4;
									vector18 = _3;
									vector19 = vector6;
									num3 = _6;
									vector7 = vector23;
									vector9 = _5;
									vector24 = _7;
									obj5 = null;
									ex2 = (NullReferenceException)(&enumerator);
									gorillaBodyRig = (GorillaBodyRig)(object)transform;
									obj30 = 5;
									goto IL_2171;
								}
							}
						}
					}
				}
			}
		}
		goto IL_1b3e;
		IL_1d49:
		Vector3 vector26 = vector17;
		Vector3 vector27 = vector18;
		Vector3 vector28 = vector19;
		goto IL_1d66;
		IL_1b3e:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_1b4c;
		IL_1b77:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		goto IL_1b85;
		IL_2171:
		bool flag20 = obj3 == null;
		object obj31 = !flag20;
		object obj34;
		double num12;
		double num13;
		Vector3 vector31;
		if (obj31 == null)
		{
			if ((nint)obj30 != 5)
			{
				bool flag21 = obj30 == null;
				object obj32 = !flag21;
				if (obj32 != null)
				{
					return;
				}
			}
			if (!WarCorpse._0024RDPaOs)
			{
				return;
			}
			object obj33 = vector24 / 1114636288;
			float _8 = (float)obj33 + (float)vector25;
			GunFX._0024qtYPYC(vector22, vector16, _8);
			// not recovered: Unmanaged memory load: [3CD4870]
			obj34 = 0;
			object obj35 = obj34;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [v1193 @ X8_v8+98]
			object obj36 = 0;
			object obj37 = vector16 * vector15;
			// not recovered: Unmanaged memory load: [v1195 @ X8_v9+18]
			object obj38 = 0 * vector20;
			Vector3 vector29 = vector14;
			// not recovered: Unmanaged memory load: [A1DF3C]
			object obj39 = vector29 * 0;
			// not recovered: Unmanaged memory load: [v1195 @ X8_v9+20]
			nint num7 = 0;
			// not recovered: Unmanaged memory load: [A1DE08]
			object obj40 = num7 * 0;
			// not recovered: Unmanaged memory load: [A1D90C]
			num3 = 0f;
			vector = (Vector3)(obj38 + obj37);
			vector7 = (Vector3)(obj40 - obj39);
			Vector3 _9 = vector22;
			Vector3 _10 = vector;
			// not recovered: Unmanaged memory load: [A1D90C]
			GunFX._0024qtYPYC(_9, _10, 0f);
			Vector3 position2 = ((Transform)(object)gorillaBodyRig).position;
			Vector3 vector30 = default;
			if (_2 != 1)
			{
				bool flag22 = _2 == 0;
				object obj41 = !flag22;
				if (obj41 == null)
				{
					object obj42 = obj;
					bool flag23 = obj == null;
					int version = 10604544;
					vector2 = vector22;
					vector3 = vector20;
					vector5 = vector21;
					vector9 = vector30;
					vector25 = vector22;
					obj5 = null;
					if (!flag23)
					{
						// not recovered: Unmanaged memory load: [v382 @ X8_v42+48]
						bool flag24 = (nint)0 == 0;
						version = 10604544;
						vector2 = vector22;
						vector3 = vector20;
						vector5 = vector21;
						vector9 = vector30;
						vector25 = vector22;
						obj5 = null;
						if (!flag24)
						{
							// not recovered: Unmanaged memory load: [v382 @ X8_v42+48]
							Vector3 position3 = ((Transform)0).position;
							Vector3 position4 = ((Transform)(object)gorillaBodyRig).position;
							object obj43 = vector22 - vector22;
							object obj44 = vector21 - vector21;
							object obj45 = vector20 - vector20;
							double num8 = (double)obj43 * 0.5;
							double num9 = (double)obj44 * 0.5;
							double num10 = (double)obj45 * 0.5;
							double num11 = (double)vector22 + num8;
							num12 = (double)vector21 + num9;
							num13 = (double)vector20 + num10;
							vector31 = (Vector3)num11;
							goto IL_1d49;
						}
					}
				}
				else
				{
					bool flag25 = _2 < 2;
					vector26 = vector17;
					vector27 = vector18;
					vector28 = vector19;
					num13 = (double)vector20;
					num12 = (double)vector21;
					vector31 = vector22;
					if (flag25)
					{
						goto IL_1d66;
					}
					object obj46 = _2 - 7;
					bool flag26 = obj46 == null;
					object obj47 = !flag26;
					object obj48 = ~obj47;
					int num14 = ((obj48 != null) ? _2 : (_2 + 1));
					int num15 = ((_2 != 4) ? num14 : _2);
					Transform transform2 = WarCorpse._0024sUTZbr((GorillaBodyRig)obj, num15);
					bool flag27 = (object)transform2 == null;
					int version = 10604544;
					vector2 = vector22;
					vector3 = vector20;
					vector5 = vector21;
					vector9 = vector30;
					vector25 = vector22;
					num = 0;
					obj5 = num15;
					if (!flag27)
					{
						Vector3 position5 = transform2.position;
						Vector3 position6 = ((Transform)(object)gorillaBodyRig).position;
						object obj49 = vector22 - vector22;
						object obj50 = vector21 - vector21;
						object obj51 = vector20 - vector20;
						object obj52 = obj49 * obj49;
						object obj53 = obj50 * obj50;
						Vector3 vector32 = (Vector3)(obj52 + obj53);
						double num16 = (double)obj51 * (double)obj51;
						double num17 = num16 + (double)vector32;
						Vector3 position7 = ((Transform)(object)gorillaBodyRig).position;
						// not recovered: Unmanaged memory load: [A1DF14]
						bool flag28 = !(num17 > 0.0);
						num13 = (double)vector20;
						num12 = num16;
						vector31 = vector32;
						if (!flag28)
						{
							Vector3 position8 = ((Transform)(object)gorillaBodyRig).position;
							Vector3 vector33 = vector22;
							// not recovered: Unmanaged memory load: [A1DF14]
							object obj54 = vector33 - 0;
							double num18 = (double)vector21 - num16;
							object obj55 = vector20 - vector20;
							object obj56 = obj49 * obj54;
							double num19 = (double)obj50 * num18;
							double num20 = (double)obj56 + num19;
							object obj57 = obj51 * obj55;
							double num21 = (double)obj57 + num20;
							double num22 = num21 / num17;
							bool flag29 = num22 < 0.0;
							double num23 = 0.0;
							if (!flag29)
							{
								bool flag30 = !(num22 > 1.0);
								num23 = num22;
								if (!flag30)
								{
									num23 = 1.0;
								}
							}
							double num24 = (double)obj49 * num23;
							double num25 = (double)obj50 * num23;
							double num26 = (double)obj51 * num23;
							vector31 = vector32 + num24;
							num12 = num16 + num25;
							num13 = (double)vector20 + num26;
						}
						goto IL_1d49;
					}
				}
			}
			else
			{
				object obj58 = obj;
				bool flag31 = obj == null;
				int version = 10604544;
				vector2 = vector22;
				vector3 = vector20;
				vector5 = vector21;
				vector9 = vector30;
				vector25 = vector22;
				obj5 = null;
				if (!flag31)
				{
					// not recovered: Unmanaged memory load: [v383 @ X8_v36+20]
					bool flag32 = (UnityEngine.Object)0;
					bool flag33 = !flag32;
					vector26 = vector17;
					vector27 = vector18;
					vector28 = vector19;
					num13 = (double)vector20;
					num12 = (double)vector21;
					vector31 = vector22;
					if (flag33)
					{
						goto IL_1d66;
					}
					object obj59 = obj;
					bool flag34 = obj == null;
					version = 10604544;
					vector2 = vector22;
					vector3 = vector20;
					vector5 = vector21;
					vector9 = vector30;
					vector25 = vector22;
					obj5 = null;
					if (!flag34)
					{
						// not recovered: Unmanaged memory load: [v384 @ X8_v37+20]
						bool flag35 = (nint)0 == 0;
						version = 10604544;
						vector2 = vector22;
						vector3 = vector20;
						vector5 = vector21;
						vector9 = vector30;
						vector25 = vector22;
						obj5 = null;
						if (!flag35)
						{
							// not recovered: Unmanaged memory load: [v384 @ X8_v37+20]
							Vector3 position9 = ((Transform)0).position;
							num13 = (double)vector20;
							num12 = (double)vector21;
							vector31 = vector22;
							goto IL_1d49;
						}
					}
				}
			}
			goto IL_1b3e;
		}
		goto IL_1b68;
		IL_1b85:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		object obj60;
		IndexOutOfRangeException ex6;
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = (_0024RGZnap)1;
			obj60 = obj22;
		}
		else
		{
			bool flag36 = (nint)obj5 != 1;
			ex6 = ex5;
			if (flag36)
			{
				goto IL_214e;
			}
			// not recovered: Method not found @3AE3D70
			object obj61 = default;
			obj60 = obj61;
			// not recovered: Method not found @3AE3D80
			obj22 = obj61;
		}
		// not recovered: Method not found @277284C
		bool flag37 = obj60 == null;
		object obj62 = !flag37;
		if (obj62 == null)
		{
			obj5 = null;
			ex2 = ex;
			obj30 = 0;
			goto IL_2171;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		obj5 = null;
		ex6 = (IndexOutOfRangeException)(object)ex7;
		goto IL_214e;
		IL_1aa8:
		NullReferenceException ex8 = new NullReferenceException();
		obj3 = null;
		enumerator = enumerator3;
		obj22 = 0;
		ex = (NullReferenceException)(&enumerator);
		vector3 = vector4;
		num2 = unchecked((nint)null);
		vector14 = vector4;
		vector15 = vector6;
		vector16 = _3;
		vector17 = vector4;
		vector18 = _3;
		vector19 = vector6;
		num3 = _6;
		vector7 = vector23;
		vector9 = _5;
		vector24 = _7;
		obj5 = null;
		gorillaBodyRig = (GorillaBodyRig)(object)transform;
		goto IL_1b3e;
		IL_1d66:
		object obj63 = vector27 * vector27;
		object obj64 = vector28 * vector28;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj65 = 0;
		double num27 = (double)vector22 - (double)vector31;
		double num28 = (double)vector21 - num12;
		double num29 = (double)vector20 - num13;
		object obj66 = obj65;
		double num30 = (double)(0 - vector14);
		object obj67 = obj63 + obj64;
		object obj68 = vector26 * vector26;
		// not recovered: Unmanaged memory load: [v1317 @ X8_v14+98]
		object obj69 = 0;
		object obj70 = obj68 + obj67;
		double num31 = (double)(0 - vector16);
		double num32 = (double)(0 - vector15);
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj70) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj69))
		{
			double num33 = (double)vector27 * num27;
			double num34 = (double)vector28 * num28;
			double num35 = (double)vector26 * num29;
			double num36 = num33 + num34;
			double num37 = num35 + num36;
			double num38 = num37 / (double)obj70;
			double num39 = (double)vector27 * num38;
			double num40 = (double)vector28 * num38;
			double num41 = (double)vector26 * num38;
			num27 -= num39;
			num28 -= num40;
			num29 -= num41;
		}
		double num42 = num27 * num27;
		double num43 = num28 * num28;
		double num44 = num42 + num43;
		double num45 = num29 * num29;
		double num46 = num44 + num45;
		// not recovered: Unmanaged memory load: [A1DF8C]
		if (!(num46 < 0.0))
		{
			num32 = num28;
		}
		// not recovered: Unmanaged memory load: [A1DF8C]
		double num47 = ((!(num46 < 0.0)) ? num29 : num30);
		// not recovered: Unmanaged memory load: [A1DF8C]
		double num48 = ((!(num46 < 0.0)) ? num27 : num31);
		double num49 = (double)vector28 * num47;
		double num50 = (double)vector26 * num32;
		double num51 = (double)vector26 * num48;
		double num52 = (double)vector27 * num47;
		double num53 = (double)vector27 * num32;
		double num54 = (double)vector28 * num48;
		double num55 = num49 - num50;
		double num56 = num51 - num52;
		double num57 = num53 - num54;
		double num58 = num55 * num55;
		double num59 = num56 * num56;
		double num60 = num58 + num59;
		double num61 = num57 * num57;
		double num62 = num61 + num60;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		Vector3 _11;
		if (num62 > 0.0)
		{
			double num63 = num55 / num62;
			_11 = (Vector3)num63;
		}
		else
		{
			object obj71 = obj34;
			// not recovered: Unmanaged memory load: [v1593 @ X8_v32+98]
			object obj72 = 0;
			_11 = (Vector3)obj72;
		}
		double num64 = num47 * num47;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		float _12;
		Vector3 _13;
		if (num64 > 0.0)
		{
			double num65 = num48 / num64;
			double num66 = num47 / num64;
			_12 = (float)num66;
			_13 = (Vector3)num65;
		}
		else
		{
			object obj73 = obj34;
			// not recovered: Unmanaged memory load: [v1672 @ X8_v29+98]
			object obj74 = 0;
			_13 = (Vector3)obj74;
			// not recovered: Unmanaged memory load: [v1673 @ X8_v30+8]
			_12 = 0f;
		}
		double num67 = (double)vector24 / 1116471296.0;
		bool flag38 = num67 < 0.0;
		double num68 = 0.0;
		if (!flag38)
		{
			bool flag39 = !(num67 > 1.0);
			num68 = num67;
			if (!flag39)
			{
				num68 = 1.0;
			}
		}
		object obj75 = _2 - 1;
		bool flag40 = (nint)obj75 < 0;
		bool flag41 = obj75 == null;
		int num69 = _2 ^ 1;
		int num70 = _2 ^ obj75;
		int num71 = num69 & num70;
		bool flag42 = num71 < 0;
		double num72 = (double)vector24 + -20.0;
		double num73 = num72 / 1110704128.0;
		double num74 = num68;
		// not recovered: Unmanaged memory load: [A1D9F8]
		double num75 = num74 * 0.0;
		double num76 = num75;
		// not recovered: Unmanaged memory load: [A1D9F8]
		double num77 = num76 + 0.0;
		bool flag43 = flag40 == flag42;
		object obj76 = !flag41;
		object obj77 = flag43 & obj76;
		object obj78 = ~obj77;
		double num78;
		if (obj78 == null)
		{
			// not recovered: Unmanaged memory load: [A1DF48]
			num78 = 0.0;
		}
		else
		{
			num78 = 1.0;
		}
		if (num73 < 0.0 || !(num73 > 1.0))
		{
			double num79 = num78 * num77;
			Wounds._0024CYwoNA((GorillaBodyRig)obj, (Transform)(object)gorillaBodyRig, vector22, _11, _13, _12, (float)num79);
		}
		return;
		IL_1b5a:
		ex2 = new NullReferenceException();
		goto IL_1b68;
		IL_1b68:
		// not recovered: Method not found @186C100
		goto IL_1b77;
		IL_1b4c:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_1b5a;
		IL_214e:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000ADD")]
	[Address(RVA = "0x1960AF4", Offset = "0x195CAF4", Length = "0x4F8")]
	public unsafe static void _0024ZaTMzr(GorillaBodyRig _1, WarCorpse _2)
	{
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v90 @ X0_v6+98]
		IndexOutOfRangeException ex = (IndexOutOfRangeException)0;
		// not recovered: Unmanaged memory load: [v92 @ X8_v7+DC]
		int num = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)(object)ex;
		if (!(UnityEngine.Object)(object)ex || !_2)
		{
			return;
		}
		bool flag = ex == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		IndexOutOfRangeException ex3 = default;
		IndexOutOfRangeException ex2 = ex3;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		WarCorpse warCorpse = null;
		object obj9 = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = default;
		IndexOutOfRangeException ex4 = default;
		float num3;
		IndexOutOfRangeException ex9;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v95 @ X21_v3 (UnityEngine.Object)+E0]
			bool flag2 = (nint)0 == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex2 = ex3;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			warCorpse = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD54E8]
				object obj6 = 0;
				warCorpse = (WarCorpse)obj6;
				// not recovered: Unmanaged memory load: [v95 @ X21_v3 (UnityEngine.Object)+E0]
				Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
				bool flag3 = values == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				ex2 = ex3;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				if (!flag3)
				{
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = values.GetEnumerator();
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator5 = default;
					while (enumerator2.MoveNext())
					{
						if (ex3 != null)
						{
							if ((nint)((Exception)ex3)._message != 3)
							{
								continue;
							}
							List<System.__Canon> list = (List<System.__Canon>)(ex3 + 48);
							bool flag4 = (UnityEngine.Object)(object)list != _1;
							bool flag5 = !flag4;
							object obj7 = !flag5;
							nint num2 = unchecked((nint)null);
							if (obj7 != null)
							{
								continue;
							}
							list = (List<System.__Canon>)0;
							// not recovered: Method not found @1833880
							object obj8 = ex3 + 56;
							obj8 = 0;
							// not recovered: Method not found @1833880
							bool flag6 = (object)_2 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num2 = unchecked((nint)null);
							ex2 = null;
							obj9 = 0;
							ex = (IndexOutOfRangeException)(&enumerator2);
							enumerator4 = enumerator5;
							ex4 = (IndexOutOfRangeException)(&enumerator2);
							warCorpse = null;
							if (!flag6)
							{
								Transform transform = _2._0024MsZSbm((int)((Exception)ex3)._stackTraceString);
								object obj10 = ex3 + 72;
								obj10 = transform;
								// not recovered: Method not found @1833880
								num2 = unchecked((nint)null);
								continue;
							}
						}
						else
						{
							NullReferenceException ex5 = new NullReferenceException();
							enumerator = (List<System.__Canon>.Enumerator)0;
							ex2 = null;
							obj9 = 0;
							ex = (IndexOutOfRangeException)(&enumerator2);
							enumerator4 = enumerator5;
							ex4 = (IndexOutOfRangeException)(&enumerator2);
							warCorpse = null;
							NullReferenceException ex6 = new NullReferenceException();
						}
						NullReferenceException ex7 = new NullReferenceException();
						NullReferenceException ex8 = new NullReferenceException();
						goto IL_08e6;
					}
					// not recovered: Method not found @27B0764
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex2 = null;
					enumerator2 = enumerator5;
					obj9 = 0;
					ex = null;
					num3 = (float)enumerator5;
					ex4 = (IndexOutOfRangeException)(&enumerator2);
					warCorpse = null;
					ex9 = (IndexOutOfRangeException)(&enumerator2);
					goto IL_0918;
				}
			}
		}
		goto IL_08e6;
		IL_08e6:
		NullReferenceException ex10 = new NullReferenceException();
		num3 = (float)enumerator4;
		NullReferenceException ex11 = new NullReferenceException();
		ex9 = new IndexOutOfRangeException();
		goto IL_0918;
		IL_0918:
		OutOfMemoryException ex13 = default;
		object obj12 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			object obj11;
			OutOfMemoryException ex12;
			if ((nint)warCorpse == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex2 = (IndexOutOfRangeException)1;
				obj11 = obj9;
			}
			else
			{
				bool flag7 = (nint)warCorpse != 1;
				ex12 = ex13;
				if (flag7)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj11 = obj12;
				// not recovered: Method not found @3AE3D80
				obj9 = obj12;
			}
			// not recovered: Method not found @277284C
			bool flag8 = obj11 == null;
			warCorpse = null;
			ex9 = ex4;
			if (flag8)
			{
				bool flag9 = ex2 == null;
				object obj13 = !flag9;
				if (obj13 == null)
				{
					return;
				}
				continue;
			}
			OutOfMemoryException ex14 = new OutOfMemoryException();
			warCorpse = null;
			ex12 = ex14;
			break;
		}
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000ADE")]
	[Address(RVA = "0x195AB5C", Offset = "0x1956B5C", Length = "0x310")]
	private void _0024RDPpyf(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD5548]
		object obj = 0;
		_0024Xozsxy obj2 = new _0024Xozsxy();
		obj2._0024SYLdbq = _1;
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024WJOzDE;
		if (list._size >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD5550]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD5558]
			object obj4 = 0;
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
			int num = list.RemoveAll(match);
		}
		List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024tBdmgA;
		if (list2._size == 0)
		{
			return;
		}
		System.__Canon _Canon = list2[0];
		((List<System.__Canon>)(object)_0024tBdmgA).RemoveAt(0);
		// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+48]
		UnityEngine.Object obj6;
		Transform transform2;
		if ((bool)(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+48]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+18]
			Transform transform = ((WarCorpse)num2)._0024MsZSbm(0);
			if ((bool)transform)
			{
				// not recovered: Unmanaged memory load: [3CD5390]
				object obj5 = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj7 = default;
				obj6 = obj7;
				transform2 = transform;
			}
			else
			{
				obj6 = null;
				transform2 = transform;
			}
		}
		else
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			obj6 = null;
			transform2 = null;
			if (!flag2)
			{
				throw new NullReferenceException();
			}
		}
		if (!obj6)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+48]
		bool flag3 = ((WarCorpse)0)._0024FWzkhM;
		bool flag4 = !flag3;
		object obj8 = !flag4;
		if (obj8 == null)
		{
			Vector3 position = transform2.position;
			Quaternion rotation = transform2.rotation;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+1C]
			Vector3 vector = (Quaternion)_1 * (Vector3)0;
			float num3 = _1 + _1;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+48]
			int _2 = ((WarCorpse)0)._0024wMKmqv((Rigidbody)obj6);
			Quaternion rotation2 = transform2.rotation;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+28]
			Vector3 vector2 = (Quaternion)_1 * (Vector3)0;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+48]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+34]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v129 @ X0_v9 (System.__Canon)+3C]
			if (((WarCorpse)num4)._0024RMaZfh(_2, (Vector3)num3, (Vector3)_1, (Vector3)num5))
			{
				AudioClip audioClip = _0024dAPdDV(sliceSounds);
				((Blades)(object)audioClip)._0024uAINSi(audioClip, (Vector3)num3, 1f);
			}
		}
	}

	[Token(Token = "0x6000ADF")]
	[Address(RVA = "0x195A5F8", Offset = "0x19565F8", Length = "0x564")]
	private unsafe void _0024YMOqgv(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v95 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		bool flag = obj3 == null;
		System.__Canon _Canon = null;
		bool flag4 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v100 @ X20_v3 (UnityEngine.Object)+50]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v100 @ X20_v3 (UnityEngine.Object)+50]
			bool flag2 = (nint)0 == 0;
			_Canon = null;
			if (!flag2)
			{
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v397 @ X8_v22+126]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v397 @ X8_v22+126]
				if ((nint)0 == 0)
				{
					goto IL_0180;
				}
				// not recovered: Unmanaged memory load: [v397 @ X8_v22+90]
				object obj9 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v453 @ X10_v42-8]
					object obj10 = 0 - obj7;
					// not recovered: Unmanaged memory load: [v453 @ X10_v42-8]
					if (0 == (nint)obj7)
					{
						break;
					}
					obj8--;
					obj10 = obj8 - 1;
					bool flag5 = obj10 == null;
					obj7 = obj9 + 16;
					flag4 = (nint)obj8 != 1;
					flag3 = flag4;
					obj9 = obj7;
					if (flag4)
					{
						continue;
					}
					goto IL_0180;
				}
				object obj11 = obj6 + obj9;
				object obj12 = obj11 + 304;
				flag4 = flag3;
				obj7 = obj9;
				goto IL_0b3a;
			}
		}
		goto IL_08eb;
		IL_088f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_089d;
		IL_0881:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_088f;
		IL_0873:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0881;
		IL_0865:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0873;
		IL_0989:
		object obj14 = default;
		object obj13 = obj14;
		if (obj14 == null)
		{
			goto IL_0db9;
		}
		object obj15 = obj13;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v787 @ X8_v15+126]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v787 @ X8_v15+126]
		if ((nint)0 == 0)
		{
			goto IL_0a52;
		}
		// not recovered: Unmanaged memory load: [v787 @ X8_v15+90]
		object obj18 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v966 @ X10_v12-8]
			if (0 == (nint)obj16)
			{
				break;
			}
			obj17--;
			obj18 += 16;
			if ((nint)obj17 != 1)
			{
				continue;
			}
			goto IL_0a52;
		}
		object obj19 = obj15 + obj18;
		object obj20 = obj19 + 304;
		goto IL_0e05;
		IL_0a52:
		// not recovered: Method not found @186D9C8
		int num = 0;
		goto IL_0e05;
		IL_0db9:
		OutOfMemoryException ex5 = default;
		bool flag6 = ex5 == null;
		object obj21 = !flag6;
		object obj22 = default;
		if (obj21 == null)
		{
			bool flag7 = obj22 == null;
			object obj23 = !flag7;
			OutOfMemoryException ex6 = ex5;
			if (obj23 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex6 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		NullReferenceException ex7 = ex8;
		goto IL_0d96;
		IL_0180:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_0b3a;
		IL_0b3a:
		// not recovered: Unmanaged memory load: [v492 @ X0_v37+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v492 @ X0_v37] (should have been resolved before IL gen)
		object obj24 = default;
		if (obj24 == null)
		{
			goto IL_0865;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD54C0]
		object obj27 = 0;
		System.__Canon value = null;
		object obj28 = 0;
		object obj29 = 0;
		object obj30 = obj24;
		UnityEngine.Object obj36 = default;
		object obj54 = default;
		object obj55 = default;
		while (true)
		{
			object obj31 = obj30;
			// not recovered: Unmanaged memory load: [v626 @ X8_v35+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v626 @ X8_v35+126]
			if ((nint)0 == 0)
			{
				goto IL_02af;
			}
			// not recovered: Unmanaged memory load: [v626 @ X8_v35+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag8 = flag4;
			object obj7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v824 @ X10_v37-8]
				object obj10 = 0 - obj25;
				// not recovered: Unmanaged memory load: [v824 @ X10_v37-8]
				if (0 == (nint)obj25)
				{
					break;
				}
				obj32--;
				obj10 = obj32 - 1;
				bool flag5 = obj10 == null;
				obj7 = obj33 + 16;
				flag4 = (nint)obj32 != 1;
				flag8 = flag4;
				obj33 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_02af;
			}
			object obj34 = obj31 + obj33;
			object obj35 = obj34 + 304;
			flag4 = flag8;
			obj7 = obj33;
			goto IL_0bb2;
			IL_0c4e:
			// not recovered: Indirect call: [v1154 @ X0_v60] (should have been resolved before IL gen)
			bool flag9 = obj36;
			bool flag10 = !flag9;
			_Canon = null;
			if (!flag10)
			{
				bool flag11 = (object)obj36 == null;
				_Canon = null;
				if (flag11)
				{
					goto IL_0881;
				}
				// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+60]
				bool flag12 = (UnityEngine.Object)0;
				bool flag13 = !flag12;
				_Canon = null;
				if (!flag13)
				{
					bool flag14 = _0024LYkqkj == null;
					_Canon = null;
					if (flag14)
					{
						goto IL_088f;
					}
					// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+20]
					_Canon = (System.__Canon)0;
					bool flag15 = (byte)(int)obj27 != 0;
					Dictionary<string, _0024GLSEum> dictionary = _0024LYkqkj;
					// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+20]
					bool flag16 = ((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)0, out value);
					bool flag17 = !flag16;
					num = (int)(&value);
					if (!flag17)
					{
						bool flag18 = value == null;
						num = (int)(&value);
						if (flag18)
						{
							goto IL_089d;
						}
						// not recovered: Unmanaged memory load: [v604 @ stack_-88_v14 (System.__Canon)+38]
						bool flag19 = (nint)0 == 0;
						object obj37 = !flag19;
						num = (int)(&value);
						if (obj37 != null)
						{
							object obj38 = 1;
							int num2 = 0;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+60]
								int num3 = Stump._0024REtIPr((GorillaBodyRig)0, num2);
								bool flag20 = value == null;
								num = 0;
								_Canon = (System.__Canon)num2;
								if (flag20)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v604 @ stack_-88_v14 (System.__Canon)+10]
								object obj39 = 0;
								// not recovered: Unmanaged memory load: [v604 @ stack_-88_v14 (System.__Canon)+10]
								bool flag21 = (nint)0 == 0;
								num = 0;
								_Canon = (System.__Canon)num2;
								if (!flag21)
								{
									int num4 = num2;
									// not recovered: Unmanaged memory load: [v1036 @ X8_v46+18]
									bool flag22 = (nint)num4 < (nint)0;
									object obj40 = !flag22;
									num = 0;
									_Canon = (System.__Canon)num2;
									if (obj40 == null)
									{
										// not recovered: Unmanaged memory load: [v604 @ stack_-88_v14 (System.__Canon)+10]
										object obj41 = (nint)0 + (nint)num2;
										// not recovered: Unmanaged memory load: [v1207 @ X8_v47+20]
										object obj10 = -1;
										bool flag5 = obj10 == null;
										// not recovered: Unmanaged memory load: [v1207 @ X8_v47+20]
										flag4 = (nint)0 < (nint)1;
										if (!flag4)
										{
											bool flag23 = num3 == 0;
											object obj42 = !flag23;
											if (obj42 == null)
											{
												// not recovered: Unmanaged memory load: [3CD4870]
												object obj43 = 0;
												object obj44 = obj43;
												// not recovered: Unmanaged memory load: [v1228 @ X8_v57+98]
												object obj45 = 0;
												bool flag24 = obj28 == null;
												object obj46 = !flag24;
												if (obj46 == null)
												{
													obj28 = 1;
												}
												// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+60]
												_0024bUHiBi((GorillaBodyRig)0, (_0024GLSEum)(object)value, num2, (Vector3)obj45, _5: false);
												flag15 = false;
												num = num2;
												_Canon = value;
												goto IL_0817;
											}
										}
										// not recovered: Unmanaged memory load: [v1207 @ X8_v47+20]
										bool flag25 = (nint)0 == 0;
										object obj47 = !flag25;
										num = 0;
										_Canon = (System.__Canon)num2;
										if (obj47 == null)
										{
											obj10 = num3 - 1;
											flag5 = obj10 == null;
											flag4 = num3 < 1;
											num = 0;
											_Canon = (System.__Canon)num2;
											if (!flag4)
											{
												bool flag26 = obj29 == null;
												object obj48 = !flag26;
												if (obj48 == null)
												{
													obj29 = 1;
												}
												// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+20]
												bool flag27 = WarNet._0024GBSkKC((string)0);
												bool flag28 = !flag27;
												object obj49 = !flag28;
												num = 0;
												_Canon = null;
												if (obj49 == null)
												{
													// not recovered: Unmanaged memory load: [v1158 @ X0_v62 (UnityEngine.Object)+60]
													Stump._0024rMgyQk((GorillaBodyRig)0);
													num = 0;
													_Canon = null;
												}
											}
										}
										goto IL_0817;
									}
									goto IL_08ab;
								}
								goto IL_08b9;
								IL_0817:
								object obj50 = obj38 & 1;
								bool flag29 = obj50 == null;
								object obj51 = !flag29;
								obj38 = 0;
								num2 = 1;
								if (obj51 != null)
								{
									continue;
								}
								goto IL_0562;
							}
							goto IL_08c7;
						}
					}
				}
			}
			goto IL_0562;
			IL_0562:
			bool flag30 = obj24 == null;
			object obj52 = !flag30;
			obj30 = obj24;
			if (obj52 != null)
			{
				continue;
			}
			goto IL_0865;
			IL_03e4:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_0c4e;
			IL_02af:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_0bb2;
			IL_0bb2:
			// not recovered: Unmanaged memory load: [v908 @ X0_v57+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v908 @ X0_v57] (should have been resolved before IL gen)
			object obj53 = obj54 & 1;
			bool flag31 = obj53 == null;
			obj14 = (object)(&obj55);
			ex5 = null;
			obj22 = 0;
			if (flag31)
			{
				break;
			}
			if (obj24 == null)
			{
				goto IL_0873;
			}
			object obj56 = obj24;
			// not recovered: Unmanaged memory load: [v1048 @ X8_v38+126]
			object obj57 = 0;
			// not recovered: Unmanaged memory load: [v1048 @ X8_v38+126]
			if ((nint)0 == 0)
			{
				goto IL_03e4;
			}
			// not recovered: Unmanaged memory load: [v1048 @ X8_v38+90]
			object obj58 = (nint)0 + (nint)8;
			bool flag32 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1140 @ X10_v32-8]
				object obj10 = 0 - obj26;
				// not recovered: Unmanaged memory load: [v1140 @ X10_v32-8]
				if (0 == (nint)obj26)
				{
					break;
				}
				obj57--;
				obj10 = obj57 - 1;
				bool flag5 = obj10 == null;
				obj7 = obj58 + 16;
				flag4 = (nint)obj57 != 1;
				flag32 = flag4;
				obj58 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_03e4;
			}
			object obj59 = obj56 + obj58;
			object obj60 = obj59 + 304;
			flag4 = flag32;
			obj7 = obj58;
			goto IL_0c4e;
		}
		goto IL_0989;
		IL_0e05:
		// not recovered: Unmanaged memory load: [v1045 @ X0_v23+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v1045 @ X0_v23] (should have been resolved before IL gen)
		goto IL_0db9;
		IL_0d96:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_08c7:
		NullReferenceException ex9 = new NullReferenceException();
		obj14 = (object)(&obj55);
		ex5 = null;
		obj22 = 0;
		goto IL_08eb;
		IL_08b9:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_08c7;
		IL_08ab:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_08b9;
		IL_08eb:
		NullReferenceException ex12 = new NullReferenceException();
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj22 = 1;
		}
		else
		{
			bool flag33 = (nint)_Canon != 1;
			ex7 = ex12;
			if (flag33)
			{
				goto IL_0d96;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj61 = default;
			ex5 = (OutOfMemoryException)obj61;
		}
		goto IL_0989;
		IL_089d:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_08ab;
	}

	[Token(Token = "0x6000AE0")]
	[Address(RVA = "0x195B008", Offset = "0x1957008", Length = "0x214")]
	private static void _0024bUHiBi(GorillaBodyRig _1, _0024GLSEum _2, int _3, Vector3 _4, bool _5)
	{
		if (_2 != null)
		{
			int[] array = _2._0024YwbQAO;
			if (_2._0024YwbQAO != null)
			{
				bool flag = array.Length < _3;
				object obj = !flag;
				object obj2 = array.Length - _3;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_03b0;
				}
				object obj5 = _2._0024YwbQAO + _3;
				// not recovered: Unmanaged memory load: [v216 @ X8_v6+20]
				Transform transform = WarCorpse._0024sUTZbr(_1, 0);
				if (!transform)
				{
					return;
				}
				int[] array2 = _2._0024YwbQAO;
				if (_2._0024YwbQAO != null)
				{
					bool flag3 = array2.Length < _3;
					object obj6 = !flag3;
					object obj7 = array2.Length - _3;
					bool flag4 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag4;
					if (obj9 != null)
					{
						goto IL_03b0;
					}
					if ((object)transform != null)
					{
						object obj10 = _2._0024YwbQAO + _3;
						Vector3 position = transform.position;
						Quaternion rotation = transform.rotation;
						Vector3[] array3 = _2._0024MQXyVF;
						if (_2._0024MQXyVF != null)
						{
							bool flag5 = array3.Length < _3;
							object obj11 = !flag5;
							object obj12 = array3.Length - _3;
							bool flag6 = obj12 == null;
							object obj13 = ~obj11;
							object obj14 = obj13 | flag6;
							if (obj14 == null)
							{
								object obj15 = _3 * 12;
								object obj16 = (object)_2._0024MQXyVF + obj15;
								// not recovered: Unmanaged memory load: [v363 @ X8_v12+20]
								Vector3 vector = (Quaternion)_4 * (Vector3)0;
								Quaternion rotation2 = transform.rotation;
								Vector3[] array4 = _2._0024eukTki;
								if (_2._0024eukTki == null)
								{
									goto IL_03a2;
								}
								bool flag7 = array4.Length < _3;
								object obj17 = !flag7;
								object obj18 = array4.Length - _3;
								bool flag8 = obj18 == null;
								object obj19 = ~obj17;
								object obj20 = obj19 | flag8;
								if (obj20 == null)
								{
									Vector3 _6 = _4 + _4;
									object obj21 = _3 * 12;
									object obj22 = (object)_2._0024eukTki + obj21;
									// not recovered: Unmanaged memory load: [v348 @ X8_v14+20]
									Vector3 vector2 = (Quaternion)_4 * (Vector3)0;
									// not recovered: Unmanaged memory load: [v354 @ X8_v10+20]
									bool flag9 = Stump._0024mRSvQd(_1, 0, _6, _4, _4, _5);
									return;
								}
							}
							goto IL_03b0;
						}
					}
				}
			}
		}
		goto IL_03a2;
		IL_03b0:
		throw new IndexOutOfRangeException();
		IL_03a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03b0;
	}

	[Token(Token = "0x6000AE1")]
	[Address(RVA = "0x1960FEC", Offset = "0x195CFEC", Length = "0x2C0")]
	private void _0024JdBILv(string _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		int num = Stump._0024PrIfcx(_2);
		string _6 = _0024TuhcKq;
		_0024GLSEum obj = _0024trfycI(_6);
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj2 = !flag;
		if (obj2 != null)
		{
			return;
		}
		if (obj != null)
		{
			int[] array = obj._0024YwbQAO;
			if (obj._0024YwbQAO != null)
			{
				bool flag2 = num < array.Length;
				object obj3 = !flag2;
				if (obj3 == null)
				{
					object obj4 = obj._0024YwbQAO + num;
					object obj5 = obj4 + 32;
					if ((nint)obj5 > 0)
					{
						return;
					}
					obj5 = _2;
					Vector3[] array2 = obj._0024MQXyVF;
					if (obj._0024MQXyVF == null)
					{
						goto IL_031f;
					}
					bool flag3 = num < array2.Length;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						object obj7 = num * 12;
						object obj8 = (object)obj._0024MQXyVF + obj7;
						Vector3[] array3 = obj._0024eukTki;
						if (obj._0024eukTki == null)
						{
							goto IL_031f;
						}
						bool flag4 = num < array3.Length;
						object obj9 = !flag4;
						if (obj9 == null)
						{
							object obj10 = num * 12;
							object obj11 = (object)obj._0024eukTki + obj10;
							object obj12 = obj + 48;
							obj12 = _1;
							// not recovered: Method not found @1833880
							float time = Time.time;
							// not recovered: Unmanaged memory load: [3CD54E0]
							object obj13 = 0;
							object obj14 = obj13;
							// not recovered: Unmanaged memory load: [v334 @ X0_v19+98]
							object obj15 = 0;
							if ((bool)(UnityEngine.Object)obj15)
							{
								object obj16 = obj13;
								// not recovered: Unmanaged memory load: [v373 @ X0_v29+98]
								object obj17 = 0;
								if (obj17 == null)
								{
									goto IL_031f;
								}
								((GunHands)obj17)._0024ryxRmB(num);
							}
							GorillaBodyRig _7 = _0024RNniif;
							_0024bUHiBi(_7, obj, num, _5, _5: true);
							// not recovered: Unmanaged memory load: [A1DF3C]
							GunHands._0024HuNPDX(num, 1f, 0f);
							int _8 = num + 1;
							_0024psTQqb(_1: true, _8);
							return;
						}
					}
				}
				goto IL_032d;
			}
		}
		goto IL_031f;
		IL_031f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_032d;
		IL_032d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AE2")]
	[Address(RVA = "0x19612AC", Offset = "0x195D2AC", Length = "0x100")]
	private void _0024ZBndzp(Say _1, string _2, ref int _3)
	{
		byte[] array = _0024rmuYvm;
		int value = _3.m_value + 1;
		_3.m_value = value;
		if (_0024rmuYvm != null)
		{
			bool flag = _3.m_value < array.Length;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_01b8;
			}
			object obj2 = _0024rmuYvm + _3.m_value;
			_ = 47;
			byte[] array2 = _0024rmuYvm;
			int value2 = _3.m_value + 1;
			_3.m_value = value2;
			if (_0024rmuYvm != null)
			{
				bool flag2 = _3.m_value < array2.Length;
				object obj3 = !flag2;
				if (obj3 != null)
				{
					goto IL_01b8;
				}
				object obj4 = _0024rmuYvm + _3.m_value;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj5 = 0;
				string _4 = (string)((_2 != null) ? _2 : obj5);
				uint num = Traitors._0024uQCQau(_4);
				object obj6 = 0;
				while (true)
				{
					byte[] array3 = _0024rmuYvm;
					int value3 = _3.m_value + 1;
					_3.m_value = value3;
					if (_0024rmuYvm == null)
					{
						break;
					}
					bool flag3 = _3.m_value < array3.Length;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						int num2 = (int)num >> (int)obj6;
						obj6 += 8;
						object obj8 = _0024rmuYvm + _3.m_value;
						if ((nint)obj6 == 32)
						{
							return;
						}
						continue;
					}
					goto IL_01b8;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b8;
		IL_01b8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AE3")]
	[Address(RVA = "0x1955D04", Offset = "0x1951D04", Length = "0x180")]
	private void _0024iyqmxv(Say _1, string _2, byte _3)
	{
		int _4 = default;
		_0024ZBndzp(_1, _2, ref _4);
		byte[] array = _0024rmuYvm;
		if (_0024rmuYvm != null)
		{
			bool flag = 0 < array.Length;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_00b3;
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj2 = 0;
			array[0] = _3;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v188 @ X0_v11+98]
			object obj4 = 0;
			if (!(UnityEngine.Object)obj4)
			{
				return;
			}
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v211 @ X0_v17+98]
			object obj6 = 0;
			if (obj6 != null)
			{
				((PlayerNetwork)obj6)._0024JyIUcS(_0024rmuYvm, 1, true);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_00b3;
		IL_00b3:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AE4")]
	[Address(RVA = "0x1957334", Offset = "0x1953334", Length = "0x234")]
	private void _0024FdBiBh(_0024NUARFb _1, bool _2)
	{
		if (_1 != null)
		{
			int _3 = default;
			_0024ZBndzp(Say.Drop, _1._0024FhUNUQ, ref _3);
			byte[] array = _0024rmuYvm;
			if (_0024rmuYvm != null)
			{
				bool flag = _3 < array.Length;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_0257;
				}
				object obj2 = _0024rmuYvm + _3;
				if ((object)_1._0024CnccRu != null)
				{
					Transform transform = _1._0024CnccRu.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						Vector3 vector = default;
						_0024JWTwIA(ref _3, vector);
						Vector3 forward = transform.forward;
						_0024rIASwa(ref _3, vector);
						Vector3 up = transform.up;
						_0024rIASwa(ref _3, vector);
						if ((object)_1._0024YipiAY != null)
						{
							Vector3 linearVelocity = _1._0024YipiAY.linearVelocity;
							Vector3 vector2 = vector * 0.25;
							_0024HIkhOs(ref _3, vector2);
							if ((object)_1._0024YipiAY != null)
							{
								// not recovered: Unmanaged memory load: [3CD4C58]
								object obj3 = 0;
								Vector3 angularVelocity = _1._0024YipiAY.angularVelocity;
								Vector3 _4 = vector2 / 20.0;
								_0024rIASwa(ref _3, _4);
								object obj4 = obj3;
								// not recovered: Unmanaged memory load: [v248 @ X0_v27+98]
								object obj5 = 0;
								if (!(UnityEngine.Object)obj5)
								{
									return;
								}
								object obj6 = obj3;
								// not recovered: Unmanaged memory load: [v271 @ X0_v33+98]
								object obj7 = 0;
								if (obj7 != null)
								{
									((PlayerNetwork)obj7)._0024JyIUcS(_0024rmuYvm, _3, true);
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0257;
		IL_0257:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AE5")]
	[Address(RVA = "0x19613AC", Offset = "0x195D3AC", Length = "0xCC")]
	private void _0024JWTwIA(ref int _1, Vector3 _2)
	{
		object obj = 0;
		Vector3 vector2 = default;
		Vector3 vector3 = default;
		while (true)
		{
			bool flag = obj == null;
			Vector3 vector = _2;
			if (!flag)
			{
				bool flag2 = (nint)obj == 2;
				vector = vector2;
				if (!flag2)
				{
					bool flag3 = (nint)obj != 1;
					vector = vector3;
					Vector3 vector4 = vector3;
					if (flag3)
					{
						break;
					}
				}
			}
			object obj2 = 0;
			do
			{
				byte[] array = _0024rmuYvm;
				int value = _1.m_value + 1;
				_1.m_value = value;
				bool flag4 = _1.m_value < array.Length;
				object obj3 = !flag4;
				if (obj3 == null)
				{
					object obj4 = vector >> (int)obj2;
					obj2 += 8;
					object obj5 = array + _1.m_value;
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				Vector3 vector4 = vector;
				throw new NullReferenceException();
			}
			while ((nint)obj2 != 32);
			obj++;
			if ((nint)obj == 3)
			{
				return;
			}
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000AE6")]
	[Address(RVA = "0x196185C", Offset = "0x195D85C", Length = "0x1A4")]
	private unsafe static Vector3 _0024HDbIhl(byte[] _1, ref int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		int startIndex = _2.m_value;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v19 @ X8_v3+98]
		object obj3 = 0;
		float num = (float)obj3;
		// not recovered: Unmanaged memory load: [v20 @ X8_v4+4]
		float num2 = 0f;
		// not recovered: Unmanaged memory load: [v20 @ X8_v4+8]
		float num3 = 0f;
		object obj4 = 0;
		string text = default;
		string text3 = default;
		while (true)
		{
			float num4 = BitConverter.ToSingle(_1, startIndex);
			if ((nint)obj4 != 2)
			{
				if ((nint)obj4 != 1)
				{
					bool flag = obj4 == null;
					object obj5 = !flag;
					if (obj5 != null)
					{
						goto IL_01de;
					}
					num = num4;
				}
				else
				{
					num2 = num4;
				}
			}
			else
			{
				num3 = num4;
			}
			object obj6 = num4 & 0x7FFFFFFF;
			bool flag2 = (nint)obj6 < 2139095040;
			object obj7 = !flag2;
			object obj8 = obj6 - 2139095040;
			bool flag3 = obj8 == null;
			object obj9 = !flag3;
			object obj10 = obj7 & obj9;
			object obj11;
			object obj12;
			string text2;
			if (obj10 == null)
			{
				object obj13;
				if (obj4 != null)
				{
					if ((nint)obj4 != 2)
					{
						if ((nint)obj4 != 1)
						{
							// not recovered: Method not found @18338E0
							IndexOutOfRangeException ex = new IndexOutOfRangeException(text);
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [3CD5430]
							obj11 = 0;
							obj12 = 0;
							text2 = text;
							break;
						}
						obj13 = (object)(&num2);
					}
					else
					{
						obj13 = (object)(&num3);
					}
				}
				else
				{
					obj13 = (object)(&num);
				}
				object obj14 = obj13 & 0x7FFFFFFF;
				if ((nint)obj14 != 2139095040)
				{
					goto IL_0341;
				}
			}
			object obj15;
			if (obj4 != null)
			{
				if ((nint)obj4 != 2)
				{
					if ((nint)obj4 != 1)
					{
						goto IL_01de;
					}
					obj15 = (object)(&num2);
				}
				else
				{
					obj15 = (object)(&num3);
				}
			}
			else
			{
				obj15 = (object)(&num);
			}
			obj15 = 0;
			goto IL_0341;
			IL_01de:
			// not recovered: Method not found @18338E0
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException(text3);
			// not recovered: Method not found @18338E0
			// not recovered: Unmanaged memory load: [3CD5598]
			obj11 = 0;
			obj12 = 0;
			text2 = text3;
			break;
			IL_0341:
			obj4++;
			startIndex = (_2.m_value += 4);
			if ((nint)obj4 == 3)
			{
				return (Vector3)_1;
			}
		}
		// not recovered: Method not found @18338E0
		ArgumentNullException ex3 = new ArgumentNullException();
		return (Vector3)ex3;
	}

	[Token(Token = "0x6000AE7")]
	[Address(RVA = "0x195FBC0", Offset = "0x195BBC0", Length = "0x434")]
	private void _0024MftCyl(Say _1, string _2, string _3, int _4, float _5, Vector3 _6, Vector3 _7, Vector3 _8, float _9)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		int _10 = default;
		_0024ZBndzp(_1, _2, ref _10);
		uint num = Traitors._0024uQCQau(_3);
		object obj2 = 0;
		object obj3 = 0;
		float num5 = default;
		object obj34 = default;
		double num13 = default;
		while (true)
		{
			byte[] array = _0024rmuYvm;
			byte[] array3;
			double num3;
			float num4;
			double num6;
			if (_0024rmuYvm != null)
			{
				bool flag = (nint)obj2 < array.Length;
				object obj4 = !flag;
				if (obj4 != null)
				{
					break;
				}
				int num2 = (int)num >> (int)obj3;
				object obj5 = (object)_0024rmuYvm + obj2;
				obj3 += 8;
				obj2++;
				if ((nint)obj3 != 32)
				{
					continue;
				}
				byte[] array2 = _0024rmuYvm;
				if (_0024rmuYvm != null)
				{
					bool flag2 = (nint)obj2 < array2.Length;
					object obj6 = !flag2;
					if (obj6 != null)
					{
						break;
					}
					object obj7 = (object)_0024rmuYvm + obj2;
					array3 = _0024rmuYvm;
					// not recovered: Method not found @3AE3D50
					if (_5 < 0f)
					{
						if ((double)_5 == -0.5)
						{
							num3 = -1.0;
							num4 = num5;
							goto IL_0529;
						}
						num4 = _5 + -0.5f;
						// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
						num6 = -0.5;
					}
					else
					{
						if ((double)_5 == 0.5)
						{
							num3 = 1.0;
							num4 = num5;
							goto IL_0529;
						}
						num4 = _5 + 0.5f;
						// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
						num6 = 0.5;
					}
					goto IL_0573;
				}
			}
			goto IL_04a0;
			IL_0529:
			num6 = (double)num4 + num3;
			object obj8 = num4 & 1;
			bool flag3 = obj8 == null;
			object obj9 = !flag3;
			if (obj9 != null)
			{
				num4 = (float)num6;
			}
			goto IL_0573;
			IL_0668:
			double num8;
			double num7 = num8 - 255.0;
			bool flag4 = num7 < 0.0;
			object obj10 = num8 ^ 0xFF;
			object obj11 = num8 ^ num7;
			object obj12 = obj10 & obj11;
			bool flag5 = (nint)obj12 < 0;
			bool flag6 = flag4 == flag5;
			object obj13 = !flag6;
			object obj14 = ~obj13;
			double num9 = ((obj14 != null) ? 255.0 : num8);
			byte[] array4;
			if (_0024rmuYvm != null)
			{
				object obj15 = obj2 + 2;
				bool flag7 = (nint)obj15 < array4.Length;
				object obj16 = !flag7;
				if (obj16 != null)
				{
					break;
				}
				object obj17 = ~num9;
				object obj18 = num9 & obj17;
				object obj19 = (object)_0024rmuYvm + obj15;
				_0024HIkhOs(ref _10, _6);
				_0024rIASwa(ref _10, _7);
				_0024rIASwa(ref _10, _8);
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v621 @ X0_v26+98]
				object obj21 = 0;
				if (!(UnityEngine.Object)obj21)
				{
					return;
				}
				object obj22 = obj;
				// not recovered: Unmanaged memory load: [v644 @ X0_v32+98]
				object obj23 = 0;
				if (obj23 != null)
				{
					((PlayerNetwork)obj23)._0024JyIUcS(_0024rmuYvm, _10, true);
					return;
				}
			}
			goto IL_04a0;
			IL_0573:
			float num10 = num4 - 255f;
			bool flag8 = num10 < 0f;
			object obj24 = num4 ^ 0xFF;
			object obj25 = num4 ^ num10;
			object obj26 = obj24 & obj25;
			bool flag9 = (nint)obj26 < 0;
			bool flag10 = flag8 == flag9;
			object obj27 = !flag10;
			object obj28 = ~obj27;
			float num11 = ((obj28 != null) ? 255f : num4);
			if (_0024rmuYvm == null)
			{
				goto IL_04a0;
			}
			object obj29 = obj2 + 1;
			bool flag11 = (nint)obj29 < array3.Length;
			object obj30 = !flag11;
			if (obj30 != null)
			{
				break;
			}
			object obj31 = ~num11;
			object obj32 = num11 & obj31;
			object obj33 = (object)_0024rmuYvm + obj29;
			array4 = _0024rmuYvm;
			// not recovered: Method not found @3AE3D50
			double num12;
			if ((nint)obj34 < 0)
			{
				if (obj34 == (object)(-0.5))
				{
					num12 = -1.0;
					num8 = num13;
					goto IL_061e;
				}
				num8 = (double)obj34 + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			}
			else
			{
				if (obj34 == (object)0.5)
				{
					num12 = 1.0;
					num8 = num13;
					goto IL_061e;
				}
				num8 = (double)obj34 + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			}
			goto IL_0668;
			IL_061e:
			double num14 = num8 + num12;
			object obj35 = num8 & 1;
			bool flag12 = obj35 == null;
			object obj36 = !flag12;
			if (obj36 != null)
			{
				num8 = num14;
			}
			goto IL_0668;
			IL_04a0:
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AE8")]
	[Address(RVA = "0x1961A00", Offset = "0x195DA00", Length = "0x2DC")]
	public static bool _0024lBYxAw(WarCorpse _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				Rigidbody rigidbody = _1._0024QgHjTa(_2);
				if ((bool)rigidbody)
				{
					if ((object)rigidbody == null)
					{
						goto IL_0234;
					}
					Quaternion rotation = rigidbody.rotation;
					Quaternion rotation2 = default;
					Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
					Vector3 position = rigidbody.position;
					Vector3 vector = _3 - _5;
					Vector3 vector2 = (Quaternion)_5 * vector;
					Quaternion rotation3 = rigidbody.rotation;
					Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation2);
					Vector3 vector3 = (Quaternion)_5 * _4;
					float _6 = default;
					if (_1._0024RMaZfh(_2, _3, _4, _5, _6))
					{
						// not recovered: Unmanaged memory load: [3CD54A0]
						object obj = 0;
						object obj2 = obj;
						// not recovered: Unmanaged memory load: [v404 @ X0_v36+98]
						object obj3 = 0;
						if ((bool)(UnityEngine.Object)obj3)
						{
							bool flag = string.IsNullOrEmpty(_1._0024ZCdTio);
							bool flag2 = !flag;
							object obj4 = !flag2;
							if (obj4 == null)
							{
								object obj5 = obj;
								// not recovered: Unmanaged memory load: [v443 @ X0_v45+98]
								object obj6 = 0;
								if (obj6 == null)
								{
									goto IL_0234;
								}
								((Blades)obj6)._0024DUGIEp(_1, _2, _5, _5, _5);
							}
						}
						return true;
					}
				}
				goto IL_0226;
			}
		}
		else
		{
			bool flag3 = (UnityEngine.Object)null;
			bool flag4 = !flag3;
			object obj7 = !flag4;
			if (obj7 == null)
			{
				goto IL_0226;
			}
		}
		goto IL_0234;
		IL_0226:
		return false;
		IL_0234:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000AE9")]
	[Address(RVA = "0x195F598", Offset = "0x195B598", Length = "0x240")]
	private void _0024DUGIEp(WarCorpse _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		if ((object)_1 != null)
		{
			int _6 = default;
			_0024ZBndzp(Say.Body, _1._0024ZCdTio, ref _6);
			byte[] array = _0024rmuYvm;
			if (_0024rmuYvm != null)
			{
				bool flag = _6 < array.Length;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_01b1;
				}
				object obj2 = _0024rmuYvm + _6;
				_ = _1._0024CXHeCc;
				byte[] array2 = _0024rmuYvm;
				if (_0024rmuYvm != null)
				{
					object obj3 = _6 + 1;
					bool flag2 = (nint)obj3 < array2.Length;
					object obj4 = !flag2;
					if (obj4 != null)
					{
						goto IL_01b1;
					}
					object obj5 = (object)_0024rmuYvm + obj3;
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj6 = 0;
					_0024HIkhOs(ref _6, _3);
					_0024rIASwa(ref _6, _4);
					// not recovered: Unmanaged memory load: [A1DB10]
					Vector3 _7 = _5 * 0;
					_0024rIASwa(ref _6, _7);
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v286 @ X0_v14+98]
					object obj8 = 0;
					if (!(UnityEngine.Object)obj8)
					{
						return;
					}
					object obj9 = obj6;
					// not recovered: Unmanaged memory load: [v309 @ X0_v20+98]
					object obj10 = 0;
					if (obj10 != null)
					{
						((PlayerNetwork)obj10)._0024JyIUcS(_0024rmuYvm, _6, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b1;
		IL_01b1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000AEA")]
	[Address(RVA = "0x1954B78", Offset = "0x1950B78", Length = "0x448")]
	private void _0024psTQqb(bool _1, int _2 = 0)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = (_0024ByBBgR = time + 3f);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v97 @ X0_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		string _3 = _0024TuhcKq;
		_0024NUARFb obj4 = _0024MUlESL(_3);
		string _4 = _0024TuhcKq;
		_0024GLSEum obj5 = _0024trfycI(_4);
		int _6 = default;
		Quaternion quaternion;
		object obj18;
		if (obj4 != null)
		{
			object obj6 = obj4 + 56;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj7 = 0;
			object obj8 = obj4 + 32;
			if (obj4._0024RgafhA == Mode.Stuck)
			{
				obj7 = obj6;
			}
			object _5 = ((obj4._0024RgafhA != Mode.Held) ? obj7 : obj8);
			_0024ZBndzp(Say.Status, (string)_5, ref _6);
			Mode mode = obj4._0024RgafhA;
			byte[] array = _0024rmuYvm;
			object obj11;
			if (obj4._0024RgafhA == Mode.Stuck)
			{
				bool flag = obj4._0024GjEKxJ;
				bool flag2 = !flag;
				object obj9 = !flag2;
				object obj10 = ~obj9;
				obj11 = ((obj10 != null) ? ((object)0) : ((object)64));
				mode = Mode.Stuck;
			}
			else
			{
				obj11 = 0;
			}
			if (_0024rmuYvm != null)
			{
				bool flag3 = _6 < array.Length;
				object obj12 = !flag3;
				if (obj12 != null)
				{
					goto IL_06d7;
				}
				int num2 = _2 << 4;
				object obj13 = obj11 | mode;
				object obj14 = _0024rmuYvm + _6;
				int num3 = num2 | obj4._0024bqKxRD;
				int num4 = obj13 | num3;
				byte[] array2 = _0024rmuYvm;
				if (_0024rmuYvm != null)
				{
					object obj15 = _6 + 1;
					bool flag4 = (nint)obj15 < array2.Length;
					object obj16 = !flag4;
					if (obj16 != null)
					{
						goto IL_06d7;
					}
					object obj17 = (object)_0024rmuYvm + obj15;
					_ = obj4._0024YYSJTw;
					if (obj4._0024RgafhA != Mode.Loose || !obj4._0024CnccRu)
					{
						quaternion = obj4._0024pmVsbq;
						obj18 = 1;
						goto IL_0799;
					}
					if ((object)obj4._0024CnccRu != null)
					{
						Transform transform = obj4._0024CnccRu.transform;
						if ((object)transform != null)
						{
							Quaternion rotation = transform.rotation;
							quaternion = (Quaternion)num;
							obj18 = 0;
							goto IL_0799;
						}
					}
				}
			}
		}
		goto IL_06c9;
		IL_0799:
		_0024HIkhOs(ref _6, obj4._0024OOKYvw);
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj19 = 0;
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v554 @ X8_v22+98]
		object obj21 = 0;
		Quaternion quaternion2 = quaternion;
		// not recovered: Unmanaged memory load: [v555 @ X8_v23+48]
		Vector3 vector = quaternion2 * (Vector3)0;
		_0024rIASwa(ref _6, (Vector3)quaternion);
		object obj22 = obj19;
		// not recovered: Unmanaged memory load: [v563 @ X8_v24+98]
		object obj23 = 0;
		Quaternion quaternion3 = quaternion;
		// not recovered: Unmanaged memory load: [v568 @ X8_v25+18]
		Vector3 vector2 = quaternion3 * (Vector3)0;
		_0024rIASwa(ref _6, (Vector3)quaternion);
		object obj24 = 0;
		object obj25 = 1;
		while (true)
		{
			byte[] array3 = _0024rmuYvm;
			if (obj5 == null)
			{
				break;
			}
			int[] array4 = obj5._0024YwbQAO;
			if (obj5._0024YwbQAO == null)
			{
				break;
			}
			bool flag5 = (nint)obj24 < array4.Length;
			object obj26 = !flag5;
			if (obj26 == null)
			{
				if (_0024rmuYvm == null)
				{
					break;
				}
				bool flag6 = _6 < array3.Length;
				object obj27 = !flag6;
				if (obj27 == null)
				{
					object obj28 = (object)obj5._0024YwbQAO + obj24;
					object obj29 = _0024rmuYvm + _6;
					// not recovered: Unmanaged memory load: [v584 @ X10_v13+20]
					_ = 0;
					Vector3[] array5 = obj5._0024MQXyVF;
					if (obj5._0024MQXyVF == null)
					{
						break;
					}
					bool flag7 = (nint)obj24 < array5.Length;
					object obj30 = !flag7;
					if (obj30 == null)
					{
						object obj31 = obj24 * 12;
						object obj32 = (object)obj5._0024MQXyVF + obj31;
						// not recovered: Unmanaged memory load: [v588 @ X8_v30+20]
						_0024HIkhOs(ref _6, (Vector3)0);
						Vector3[] array6 = obj5._0024eukTki;
						if (obj5._0024eukTki == null)
						{
							break;
						}
						bool flag8 = (nint)obj24 < array6.Length;
						object obj33 = !flag8;
						if (obj33 == null)
						{
							object obj34 = obj24 * 12;
							object obj35 = (object)obj5._0024eukTki + obj34;
							// not recovered: Unmanaged memory load: [v258 @ X8_v32+20]
							_0024rIASwa(ref _6, (Vector3)0);
							object obj36 = obj25 & 1;
							bool flag9 = obj36 == null;
							object obj37 = !flag9;
							obj24 = 1;
							obj25 = 0;
							if (obj37 != null)
							{
								continue;
							}
							object obj38 = obj18 & 1;
							bool flag10 = obj38 == null;
							object obj39 = !flag10;
							if (obj39 == null)
							{
								if ((object)obj4._0024CnccRu == null)
								{
									break;
								}
								Transform transform2 = obj4._0024CnccRu.transform;
								if ((object)transform2 == null)
								{
									break;
								}
								Vector3 position = transform2.position;
								// not recovered: Unmanaged memory load: [v258 @ X8_v32+20]
								_0024JWTwIA(ref _6, (Vector3)0);
							}
							if (obj3 == null)
							{
								break;
							}
							((PlayerNetwork)obj3)._0024JyIUcS(_0024rmuYvm, _6, _1);
							return;
						}
					}
				}
			}
			goto IL_06d7;
		}
		goto IL_06c9;
		IL_06d7:
		throw new IndexOutOfRangeException();
		IL_06c9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06d7;
	}

	[Token(Token = "0x6000AEB")]
	[Address(RVA = "0x1961660", Offset = "0x195D660", Length = "0x1FC")]
	private void _0024HIkhOs(ref int _1, Vector3 _2)
	{
		Vector3 vector = default;
		double num = (double)vector;
		Vector3 vector2 = _2;
		object obj = 0;
		Vector3 vector4 = default;
		Vector3 vector6 = default;
		while (true)
		{
			bool flag = obj == null;
			Vector3 vector3 = _2;
			if (!flag)
			{
				bool flag2 = (nint)obj == 2;
				vector3 = vector4;
				if (!flag2)
				{
					bool flag3 = (nint)obj != 1;
					vector3 = vector;
					if (flag3)
					{
						break;
					}
				}
			}
			Vector3 vector5 = vector3;
			// not recovered: Unmanaged memory load: [A1DF90]
			object obj2 = vector5 * 0;
			// not recovered: Method not found @3AE3D50
			double num2;
			if ((nint)obj2 < 0)
			{
				if (obj2 == (object)(-0.5))
				{
					num2 = -1.0;
					vector2 = vector6;
					goto IL_0339;
				}
				double num3 = (double)obj2 + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				vector2 = (Vector3)num3;
			}
			else
			{
				if (obj2 == (object)0.5)
				{
					num2 = 1.0;
					vector2 = vector6;
					goto IL_0339;
				}
				double num4 = (double)obj2 + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				vector2 = (Vector3)num4;
			}
			goto IL_0383;
			IL_02e7:
			throw new IndexOutOfRangeException();
			IL_0339:
			num = (double)vector2 + num2;
			object obj3 = vector2 & 1;
			bool flag4 = obj3 == null;
			object obj4 = !flag4;
			if (obj4 != null)
			{
				vector2 = (Vector3)num;
			}
			goto IL_0383;
			IL_02d9:
			NullReferenceException ex = new NullReferenceException();
			goto IL_02e7;
			IL_0383:
			byte[] array = _0024rmuYvm;
			int value = _1.m_value + 1;
			_1.m_value = value;
			object obj5 = vector2 - 32000;
			bool flag5 = (nint)obj5 < 0;
			object obj6 = vector2 ^ 0x7D00;
			object obj7 = vector2 ^ obj5;
			object obj8 = obj6 & obj7;
			bool flag6 = (nint)obj8 < 0;
			bool flag7 = flag5 == flag6;
			object obj9 = !flag7;
			object obj10 = ~obj9;
			Vector3 vector7 = ((obj10 != null) ? ((Vector3)32000) : vector2);
			object obj11 = vector7 - 4294935296L;
			bool flag8 = (nint)obj11 < 0;
			bool flag9 = obj11 == null;
			object obj12 = vector7 ^ 0xFFFF8300L;
			object obj13 = vector7 ^ obj11;
			object obj14 = obj12 & obj13;
			bool flag10 = (nint)obj14 < 0;
			bool flag11 = flag8 == flag10;
			object obj15 = !flag9;
			object obj16 = flag11 & obj15;
			object obj17 = ~obj16;
			if (obj17 != null)
			{
				vector7 = (Vector3)4294935296L;
			}
			if (_0024rmuYvm == null)
			{
				goto IL_02d9;
			}
			bool flag12 = _1.m_value < array.Length;
			object obj18 = !flag12;
			if (obj18 == null)
			{
				object obj19 = _0024rmuYvm + _1.m_value;
				byte[] array2 = _0024rmuYvm;
				int value2 = _1.m_value + 1;
				_1.m_value = value2;
				if (_0024rmuYvm == null)
				{
					goto IL_02d9;
				}
				bool flag13 = _1.m_value < array2.Length;
				object obj20 = !flag13;
				if (obj20 == null)
				{
					object obj21 = vector7 >> 8;
					obj++;
					object obj22 = _0024rmuYvm + _1.m_value;
					if ((nint)obj == 3)
					{
						return;
					}
					continue;
				}
			}
			goto IL_02e7;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x1961478", Offset = "0x195D478", Length = "0x1E8")]
	private void _0024rIASwa(ref int _1, Vector3 _2)
	{
		Vector3 vector = default;
		double num = (double)vector;
		Vector3 vector2 = _2;
		object obj = 0;
		Vector3 vector4 = default;
		Vector3 vector5 = default;
		while (true)
		{
			byte[] array = _0024rmuYvm;
			int value = _1.m_value + 1;
			_1.m_value = value;
			bool flag = obj == null;
			Vector3 vector3 = _2;
			if (!flag)
			{
				bool flag2 = (nint)obj == 2;
				vector3 = vector4;
				if (!flag2)
				{
					bool flag3 = (nint)obj != 1;
					vector3 = vector;
					if (flag3)
					{
						break;
					}
				}
			}
			object obj2 = vector3 * 1123942400;
			// not recovered: Method not found @3AE3D50
			Vector3 vector6;
			if ((nint)obj2 < 0)
			{
				if (obj2 == (object)(-0.5))
				{
					num = (double)vector5 + -1.0;
					vector2 = vector5;
					vector6 = vector5;
					goto IL_02b2;
				}
				double num2 = (double)obj2 + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				vector2 = (Vector3)num2;
			}
			else
			{
				if (obj2 == (object)0.5)
				{
					num = (double)vector5 + 1.0;
					vector2 = vector5;
					vector6 = vector5;
					goto IL_02b2;
				}
				double num3 = (double)obj2 + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				vector2 = (Vector3)num3;
			}
			goto IL_02ed;
			IL_02b2:
			object obj3 = vector6 & 1;
			bool flag4 = obj3 == null;
			object obj4 = !flag4;
			if (obj4 != null)
			{
				vector2 = (Vector3)num;
			}
			goto IL_02ed;
			IL_02ed:
			object obj5 = vector2 - 127;
			bool flag5 = (nint)obj5 < 0;
			object obj6 = vector2 ^ 0x7F;
			object obj7 = vector2 ^ obj5;
			object obj8 = obj6 & obj7;
			bool flag6 = (nint)obj8 < 0;
			bool flag7 = flag5 == flag6;
			object obj9 = !flag7;
			object obj10 = ~obj9;
			Vector3 vector7 = ((obj10 != null) ? ((Vector3)127) : vector2);
			object obj11 = vector7 + 127;
			bool flag8 = (nint)obj11 < 0;
			bool flag9 = obj11 == null;
			bool flag10 = !flag8;
			object obj12 = !flag9;
			object obj13 = flag10 & obj12;
			object obj14 = ~obj13;
			if (obj14 != null)
			{
				vector7 = (Vector3)4294967169L;
			}
			if (_0024rmuYvm != null)
			{
				bool flag11 = _1.m_value < array.Length;
				object obj15 = !flag11;
				if (obj15 == null)
				{
					obj++;
					object obj16 = _0024rmuYvm + _1.m_value;
					if ((nint)obj == 3)
					{
						return;
					}
					continue;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			throw new IndexOutOfRangeException();
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000AED")]
	[Address(RVA = "0x1961CDC", Offset = "0x195DCDC", Length = "0x10C")]
	private unsafe static Vector3 _0024Qtxvzo(byte[] _1, ref int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v6 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v7 @ X8_v4+4]
		object obj5 = 0;
		int num;
		object obj16 = default;
		Vector3 result;
		if (_1 != null)
		{
			num = _2.m_value;
			object obj6 = _1.Length;
			bool flag = _2.m_value < _1.Length;
			object obj7 = !flag;
			if (obj7 == null)
			{
				object obj9 = default;
				object obj8 = obj9;
				object obj10 = 0;
				object obj11 = obj3;
				// not recovered: Unmanaged memory load: [v7 @ X8_v4+4]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v7 @ X8_v4+4]
				object obj13 = 0;
				int num2 = _2.m_value;
				object obj21;
				do
				{
					object obj14 = num2 + 1;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj15 = !flag2;
					obj9 = obj8;
					obj16 = obj10;
					obj5 = obj13;
					// not recovered: Unmanaged memory load: [A1DF90]
					obj4 = 0;
					num = num2;
					if (obj15 != null)
					{
						break;
					}
					object obj17 = _1 + 32;
					// not recovered: Unmanaged memory load: [v223 @ X10_v6+v160 @ X8_v10 (System.Int32)]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v223 @ X10_v6+v105 @ X11_v5]
					object obj18 = num3 | 0;
					// not recovered: Unmanaged memory load: [A1DF90]
					obj9 = obj18 / 0;
					object obj19;
					if (obj10 != null)
					{
						bool flag3 = (nint)obj10 != 1;
						result = (Vector3)_1;
						obj16 = obj10;
						obj5 = obj18;
						// not recovered: Unmanaged memory load: [A1DF90]
						obj4 = 0;
						num = num2;
						if (flag3)
						{
							goto IL_01ca;
						}
						obj19 = (object)(&obj12);
					}
					else
					{
						obj19 = (object)(&obj11);
					}
					num = num2 + 2;
					obj16 = obj10 + 1;
					obj19 = obj9;
					_2.m_value = num;
					obj6 = _1.Length;
					bool flag4 = num < _1.Length;
					object obj20 = !flag4;
					obj21 = ~obj20;
					obj5 = obj18;
					// not recovered: Unmanaged memory load: [A1DF90]
					obj4 = 0;
					obj8 = obj9;
					obj10 = obj16;
					obj13 = obj18;
					num2 = num;
				}
				while (obj21 != null);
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			result = (Vector3)ex;
			goto IL_01ca;
		}
		goto IL_024e;
		IL_024e:
		NullReferenceException ex2 = new NullReferenceException();
		return (Vector3)ex2;
		IL_01ca:
		if ((nint)obj16 == 2)
		{
			int value = num + 2;
			_2.m_value = value;
			return result;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ArgumentNullException ex4 = new ArgumentNullException();
		goto IL_024e;
	}

	[Token(Token = "0x6000AEE")]
	[Address(RVA = "0x1961DE8", Offset = "0x195DDE8", Length = "0xF4")]
	private unsafe static Vector3 _0024ihvvkz(byte[] _1, ref int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v6 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v7 @ X9_v1+4]
		object obj5 = 0;
		int num = ++_2.m_value;
		if (_1 == null)
		{
			goto IL_0166;
		}
		object obj7 = default;
		object obj6 = obj7;
		object obj8 = obj3;
		// not recovered: Unmanaged memory load: [v7 @ X9_v1+4]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v7 @ X9_v1+4]
		object obj10 = 0;
		object obj11 = obj3;
		int num2 = 0;
		Vector3 result;
		while (true)
		{
			object obj12 = _2.m_value + num2;
			bool flag = (nint)obj12 < _1.Length;
			object obj13 = !flag;
			if (obj13 == null)
			{
				object obj14 = (object)_1 + obj12;
				// not recovered: Unmanaged memory load: [v151 @ X11_v6+20]
				obj7 = (nint)0 / (nint)1123942400;
				object obj15;
				if (num2 != 0)
				{
					bool flag2 = num2 != 1;
					result = (Vector3)_1;
					obj5 = 1123942400;
					// not recovered: Unmanaged memory load: [v151 @ X11_v6+20]
					obj4 = 0;
					num = num2;
					if (flag2)
					{
						break;
					}
					obj15 = (object)(&obj9);
				}
				else
				{
					obj15 = (object)(&obj8);
				}
				object obj16 = _2.m_value + num2;
				obj15 = obj7;
				num = num2 + 1;
				int value = obj16 + 2;
				_2.m_value = value;
				bool flag3 = _1 == null;
				object obj17 = !flag3;
				obj5 = 1123942400;
				// not recovered: Unmanaged memory load: [v151 @ X11_v6+20]
				obj4 = 0;
				obj6 = obj7;
				obj10 = 1123942400;
				// not recovered: Unmanaged memory load: [v151 @ X11_v6+20]
				obj11 = 0;
				num2 = num;
				if (obj17 != null)
				{
					continue;
				}
				goto IL_0166;
			}
			obj7 = obj6;
			obj5 = obj10;
			obj4 = obj11;
			throw new IndexOutOfRangeException();
		}
		goto IL_017c;
		IL_017c:
		if (num == 2)
		{
			return result;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (Vector3)ex2;
		IL_0166:
		NullReferenceException ex3 = new NullReferenceException();
		result = (Vector3)ex3;
		goto IL_017c;
	}

	[Token(Token = "0x6000AEF")]
	[Address(RVA = "0x1961EDC", Offset = "0x195DEDC", Length = "0x74")]
	private static Quaternion _0024vvcmcT(Vector3 _1, Vector3 _2)
	{
		object obj = _1 * _1;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		object obj5 = default;
		object obj4 = obj5 * obj5;
		object obj6 = obj + obj2;
		object obj7 = obj4 + obj6;
		// not recovered: Unmanaged memory load: [A1DBB4]
		IntPtr intPtr = default;
		if ((nint)obj7 < 0)
		{
			return (Quaternion)(nint)intPtr;
		}
		Vector3 forward = default;
		Vector3 upwards = default;
		return Quaternion.Internal_LookRotation(in forward, in upwards);
	}

	[Token(Token = "0x6000AF0")]
	[Address(RVA = "0x1961F50", Offset = "0x195DF50", Length = "0x174")]
	private static bool _0024vmZfIK(string _1, Vector3 _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE(_1);
				if (!remotePlayer)
				{
					goto IL_01f6;
				}
				if ((object)remotePlayer != null)
				{
					if (!remotePlayer.head)
					{
						goto IL_01f6;
					}
					if ((object)remotePlayer.head != null)
					{
						Vector3 position = remotePlayer.head.position;
						object obj4 = _2 - _2;
						object obj6 = default;
						object obj5 = obj6 - obj6;
						object obj8 = default;
						object obj7 = obj8 - obj8;
						object obj9 = obj4 * obj4;
						object obj10 = obj5 * obj5;
						object obj11 = obj9 + obj10;
						object obj12 = obj7 * obj7;
						object obj13 = obj12 + obj11;
						float num = _3 * _3;
						float num2 = (float)obj13 - num;
						return num2 < 0f;
					}
				}
			}
		}
		else
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj14 = !flag2;
			if (obj14 == null)
			{
				goto IL_01f6;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01f6:
		return false;
	}

	[Token(Token = "0x6000AF1")]
	[Address(RVA = "0x19620C4", Offset = "0x195E0C4", Length = "0xB10")]
	public unsafe void _0024PjPqfv(string _1, byte[] _2, int _3)
	{
		if (_3 < 7)
		{
			return;
		}
		bool flag = _2 == null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		byte[] array = _2;
		string text2 = default;
		string text = text2;
		int _4 = 6;
		byte[] array2 = _2;
		int num = _3;
		string text3 = (string)66646016;
		string text4;
		_0024NUARFb obj20 = default;
		_0024NUARFb obj21;
		Vector3 vector2 = default;
		_0024NUARFb obj22;
		double num8 = default;
		bool flag34;
		double num12;
		double num13 = default;
		double num14;
		Vector3 vector3;
		if (!flag)
		{
			bool flag2 = _2.Length < 2;
			object obj = !flag2;
			object obj2 = _2.Length - 2;
			bool flag3 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag3;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			array = _2;
			text = text2;
			_4 = 6;
			array2 = _2;
			num = _3;
			text3 = (string)66646016;
			if (obj4 == null)
			{
				bool flag4 = _2.Length == 3;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				array = _2;
				text = text2;
				_4 = 6;
				array2 = _2;
				num = _3;
				text3 = (string)66646016;
				if (!flag4)
				{
					bool flag5 = _2.Length < 4;
					object obj5 = !flag5;
					object obj6 = _2.Length - 4;
					bool flag6 = obj6 == null;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag6;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					array = _2;
					text = text2;
					_4 = 6;
					array2 = _2;
					num = _3;
					text3 = (string)66646016;
					if (obj8 == null)
					{
						bool flag7 = _2.Length == 5;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
						array = _2;
						text = text2;
						_4 = 6;
						array2 = _2;
						num = _3;
						text3 = (string)66646016;
						if (!flag7)
						{
							int num2 = _2[2] | _2[3];
							int num3 = num2 | _2[4];
							uint _5 = (uint)(num3 | _2[5]);
							text4 = _0024YlChJQ(_5);
							object obj9 = _2.Length;
							bool flag8 = _2.Length < 1;
							object obj10 = !flag8;
							object obj11 = _2.Length - 1;
							bool flag9 = obj11 == null;
							object obj12 = ~obj10;
							object obj13 = obj12 | flag9;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
							array = _2;
							text = text2;
							_4 = 6;
							array2 = _2;
							num = _3;
							text3 = (string)_2[2];
							if (obj13 == null)
							{
								if (_2[1] > 3)
								{
									if (_2[1] <= 5)
									{
										if (_2[1] != 4)
										{
											if (_2[1] != 5)
											{
												return;
											}
											string text5 = _0024TuhcKq;
											bool flag10 = text4 != text5;
											bool flag11 = !flag10;
											object obj14 = !flag11;
											if (obj14 != null)
											{
												return;
											}
											// not recovered: Unmanaged memory load: [3CD48B0]
											object obj15 = 0;
											object obj16 = obj15;
											// not recovered: Unmanaged memory load: [3CD47C0]
											object obj17 = 0;
											// not recovered: Unmanaged memory load: [v1500 @ X0_v111+98]
											obj9 = 0;
											object obj18 = obj17;
											// not recovered: Unmanaged memory load: [v539 @ X8_v59+DC]
											int num4 = 0;
											if (!(UnityEngine.Object)obj9)
											{
												return;
											}
											bool flag12 = _0024LzQUwC == null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											array = null;
											text = null;
											_4 = 6;
											array2 = _2;
											num = _3;
											text3 = text4;
											if (!flag12)
											{
												// not recovered: Unmanaged memory load: [3CD54E8]
												object obj19 = 0;
												text = (string)obj19;
												Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024LzQUwC).Values;
												bool flag13 = values == null;
												enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
												array = null;
												_4 = 6;
												array2 = _2;
												num = _3;
												text3 = text4;
												if (!flag13)
												{
													Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
													array = null;
													WarNet warNet = default;
													Vector3 vector = default;
													while (true)
													{
														bool flag14 = enumerator.MoveNext();
														bool flag15 = !flag14;
														float num5 = (float)vector;
														string text6 = null;
														if (!flag15)
														{
															bool flag16 = obj20 == null;
															obj21 = null;
															enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)vector;
															vector2 = vector;
															vector = (Vector3)(&enumerator);
															text = null;
															obj9 = (object)(&enumerator);
															_4 = 6;
															array2 = _2;
															num = _3;
															text3 = text4;
															if (flag16)
															{
																break;
															}
															if (obj20._0024RgafhA != Mode.Stuck)
															{
																continue;
															}
															string text7 = _0024TuhcKq;
															bool flag17 = obj20._0024KwZDrl == text7;
															bool flag18 = !flag17;
															array = null;
															if (flag18)
															{
																continue;
															}
															GorillaBodyRig gorillaBodyRig = _0024RNniif;
															bool flag19 = obj20._0024GjEKxJ == gorillaBodyRig;
															bool flag20 = !flag19;
															array = null;
															if (flag20)
															{
																continue;
															}
															bool flag21 = obj20._0024CnccRu;
															bool flag22 = !flag21;
															array = null;
															if (flag22)
															{
																continue;
															}
															bool flag23 = (object)obj20._0024CnccRu == null;
															obj21 = null;
															enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)vector;
															vector2 = vector;
															vector = (Vector3)(&enumerator);
															array = null;
															text = null;
															obj9 = (object)(&enumerator);
															_4 = 6;
															array2 = _2;
															num = _3;
															text3 = text4;
															if (flag23)
															{
																goto IL_1a67;
															}
															Transform transform = obj20._0024CnccRu.transform;
															bool flag24 = (object)transform == null;
															obj21 = null;
															enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)vector;
															vector2 = vector;
															vector = (Vector3)(&enumerator);
															array = null;
															text = null;
															obj9 = (object)(&enumerator);
															_4 = 6;
															array2 = _2;
															num = _3;
															text3 = text4;
															if (flag24)
															{
																goto IL_1a75;
															}
															Vector3 position = transform.position;
															float num6 = reach;
															bool flag25 = _0024vmZfIK(text2, vector, reach);
															bool flag26 = !flag25;
															array = null;
															if (flag26)
															{
																continue;
															}
															_0024Zybrvz(obj20, 2f);
															// not recovered: Method not found @1939EC8
															bool flag27 = (object)warNet == null;
															obj21 = null;
															enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)vector;
															vector2 = (Vector3)2.0;
															vector = (Vector3)(&enumerator);
															array = null;
															text = (string)(object)obj20;
															obj9 = (object)(&enumerator);
															_4 = 6;
															array2 = _2;
															num = _3;
															text3 = text4;
															if (flag27)
															{
																goto IL_1a83;
															}
															text6 = obj20._0024FhUNUQ;
															num5 = ripDamage;
															warNet._0024OFuLbj(obj20._0024FhUNUQ, ripDamage);
															array = null;
														}
														// not recovered: Method not found @15D4D00
														return;
													}
													goto IL_1a59;
												}
											}
										}
										else
										{
											if (text4 == null)
											{
												return;
											}
											obj22 = _0024MUlESL(text4);
											bool flag28 = obj22 == null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											array = _2;
											text = text4;
											_4 = 6;
											array2 = _2;
											num = _3;
											text3 = text4;
											if (!flag28)
											{
												bool flag29 = obj22._0024RgafhA != Mode.Held;
												int num7 = (int)obj22;
												if (!flag29)
												{
													// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+20]
													bool flag30 = (string)0 != text2;
													bool flag31 = !flag30;
													num7 = (flag30 ? 1 : 0);
													if (!flag31)
													{
														float time = Time.time;
														// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+AC]
														vector2 = (Vector3)(time - 0);
														bool flag32 = vector2 >= (object)0.5;
														num8 = 0.5;
														num7 = 0;
														if (!flag32)
														{
															// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+20]
															num7 = string.CompareOrdinal((string)0, text2);
															int num9 = (int)(num7 & 0x80000000L);
															bool flag33 = num9 == 0;
															object obj23 = !flag33;
															num8 = 0.5;
															if (obj23 != null)
															{
																return;
															}
														}
													}
												}
												object obj24 = obj22 + 32;
												string text8 = _0024TuhcKq;
												flag34 = (string)obj24 == text8;
												if (flag34)
												{
													// not recovered: Method not found @1963E98
													// not recovered: Unmanaged memory load: [3CD47C0]
													object obj25 = 0;
													object obj26 = obj25;
													// not recovered: Unmanaged memory load: [v768 @ X8_v49+DC]
													obj9 = 0;
													string text9 = default;
													flag34 = (UnityEngine.Object)(object)text9;
													if (flag34)
													{
														// not recovered: Method not found @1963E98
														bool flag35 = !flag34;
														enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
														array = null;
														text = null;
														_4 = 6;
														array2 = _2;
														num = (int)obj22;
														text3 = text4;
														if (!flag35)
														{
															// not recovered: Unmanaged memory load: [v1523 @ X0_v81 (System.Boolean)+118]
															object obj27 = 0;
															// not recovered: Unmanaged memory load: [v1523 @ X0_v81 (System.Boolean)+118]
															bool flag36 = (nint)0 == 0;
															enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
															array = null;
															text = null;
															_4 = 6;
															array2 = _2;
															num = (int)obj22;
															text3 = text4;
															if (!flag36)
															{
																// not recovered: Unmanaged memory load: [v769 @ X8_v50+18]
																int num4 = 0;
																// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+28]
																nint num10 = 0;
																// not recovered: Unmanaged memory load: [v769 @ X8_v50+18]
																bool flag37 = num10 < 0;
																object obj28 = !flag37;
																enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
																array = null;
																text = null;
																_4 = 6;
																array2 = _2;
																num = (int)obj22;
																text3 = text4;
																if (obj28 != null)
																{
																	goto IL_1a35;
																}
																// not recovered: Unmanaged memory load: [v1523 @ X0_v81 (System.Boolean)+118]
																nint num11 = 0;
																// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+28]
																object obj29 = num11 + 0;
																// not recovered: Unmanaged memory load: [v1673 @ X8_v51+20]
																object obj30 = 0;
																// not recovered: Unmanaged memory load: [v1673 @ X8_v51+20]
																bool flag38 = (nint)0 == 0;
																enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
																array = null;
																text = null;
																_4 = 6;
																array2 = _2;
																num = (int)obj22;
																text3 = text4;
																if (!flag38)
																{
																	_ = 0;
																	goto IL_1bd5;
																}
															}
														}
														goto IL_1a43;
													}
												}
												goto IL_1bd5;
											}
										}
									}
									else
									{
										if (_2[1] != 6)
										{
											bool flag39 = _2[1] != 7;
											num12 = num13;
											num14 = num8;
											obj21 = obj20;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											vector3 = vector2;
											array = _2;
											_4 = 6;
											array2 = _2;
											num = _3;
											text3 = text4;
											if (!flag39)
											{
												goto IL_0a5e;
											}
											return;
										}
										if (text4 == null)
										{
											return;
										}
										_0024NUARFb obj31 = _0024MUlESL(text4);
										bool flag40 = obj31 == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
										array = _2;
										text = text4;
										_4 = 6;
										array2 = _2;
										num = _3;
										text3 = text4;
										if (!flag40)
										{
											string text10 = _0024TuhcKq;
											bool flag41 = obj31._0024XKlEqu == text10;
											bool flag42 = !flag41;
											object obj32 = !flag42;
											if (obj32 == null)
											{
												((Blades)flag41)._0024iNCiJz(obj31);
												float time2 = Time.time;
												obj31._0024XZEard = time2;
												goto IL_1c05;
											}
											return;
										}
									}
									goto IL_1a43;
								}
								bool flag43 = _2[1] < 2;
								object obj33 = !flag43;
								bool flag44 = _2[1] == 2;
								object obj34 = ~obj33;
								if (obj34 != null)
								{
									bool flag45 = _3 < 25;
									object obj35 = !flag45;
									object obj36 = ~obj35;
									if (obj36 == null && text4 != null)
									{
										object obj37 = _2[1] - 1;
										bool _6 = obj37 == null;
										_0024KBkuDd(text2, text4, _6, _2, 6);
									}
									return;
								}
								if (!flag44)
								{
									if (_2[1] == 3)
									{
										bool flag46 = _3 < 40;
										object obj38 = !flag46;
										object obj39 = ~obj38;
										if (obj39 == null)
										{
											_0024DauPIA(text2, text4, _2, 6, _3);
										}
									}
									return;
								}
								bool flag47 = _3 < 20;
								object obj40 = !flag47;
								object obj41 = ~obj40;
								if (obj41 != null || text4 == null)
								{
									return;
								}
								bool flag48 = (nint)obj9 < 6;
								object obj42 = !flag48;
								object obj43 = obj9 - 6;
								bool flag49 = obj43 == null;
								object obj44 = ~obj42;
								object obj45 = obj44 | flag49;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
								array = _2;
								text = text2;
								_4 = 6;
								array2 = _2;
								num = _3;
								text3 = text4;
								if (obj45 == null)
								{
									bool flag50 = (nint)obj9 == 7;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
									array = _2;
									text = text2;
									_4 = 8;
									array2 = _2;
									num = _3;
									text3 = text4;
									if (!flag50)
									{
										num = _2[7];
										Vector3 vector4 = _0024Qtxvzo(_2, ref _4);
										Vector3 vector5 = _0024ihvvkz(_2, ref _4);
										Vector3 vector6 = _0024ihvvkz(_2, ref _4);
										WarCorpse warCorpse = WarCorpse._0024alOvTi(text4, _2[6]);
										// not recovered: Unmanaged memory load: [3CD47C0]
										object obj46 = 0;
										object obj47 = obj46;
										// not recovered: Unmanaged memory load: [v537 @ X8_v74+DC]
										obj9 = 0;
										if ((bool)warCorpse)
										{
											bool flag51 = (object)warCorpse == null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											array = null;
											text = null;
											array2 = _2;
											text3 = (string)(object)warCorpse;
											if (!flag51)
											{
												Rigidbody rigidbody = warCorpse._0024QgHjTa(_2[7]);
												if (!rigidbody)
												{
													return;
												}
												bool flag52 = (object)rigidbody == null;
												enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
												array = null;
												text = null;
												array2 = (byte[])(object)rigidbody;
												text3 = (string)(object)warCorpse;
												if (!flag52)
												{
													Vector3 position2 = rigidbody.position;
													if (_0024vmZfIK(text2, vector2, 6f))
													{
														double num15 = (double)vector2 * 5.0;
														Quaternion quaternion = (Quaternion)(num13 * 5.0);
														Vector3 position3 = rigidbody.position;
														Quaternion rotation = rigidbody.rotation;
														Vector3 vector7 = quaternion * vector2;
														Quaternion rotation2 = rigidbody.rotation;
														Vector3 vector8 = quaternion * vector2;
														Vector3 _7 = (Vector3)(quaternion + quaternion);
														if (warCorpse._0024RMaZfh(_2[7], _7, (Vector3)quaternion, (Vector3)num15, (float)quaternion))
														{
															AudioClip audioClip = _0024RuBzdh();
															((Blades)(object)audioClip)._0024uAINSi(audioClip, _7, 1f);
														}
													}
													return;
												}
											}
										}
										else
										{
											bool flag53 = (UnityEngine.Object)null;
											bool flag54 = !flag53;
											object obj48 = !flag54;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
											array = null;
											text = null;
											array2 = _2;
											text3 = (string)(object)warCorpse;
											if (obj48 == null)
											{
												return;
											}
										}
										goto IL_1a43;
									}
								}
							}
						}
					}
				}
			}
			goto IL_1a35;
		}
		goto IL_1a43;
		IL_1bd5:
		// not recovered: Unmanaged memory load: [v747 @ X0_v76 (Blades+$NUARFb)+18]
		bool flag55 = (nint)0 != 3;
		Blades blades = (Blades)flag34;
		if (!flag55)
		{
			// not recovered: Unmanaged memory load: [A1D994]
			_0024Zybrvz(obj22, 0f);
			// not recovered: Unmanaged memory load: [A1D994]
			vector2 = (Vector3)0;
			blades = this;
		}
		blades._0024iNCiJz(obj22);
		_ = 2;
		// not recovered: Method not found @1833880
		bool flag56 = _2.Length < 6;
		object obj49 = !flag56;
		object obj50 = _2.Length - 6;
		bool flag57 = obj50 == null;
		object obj51 = ~obj49;
		object obj52 = obj51 | flag57;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		array = null;
		text = text2;
		_4 = 6;
		array2 = _2;
		num = (int)obj22;
		text3 = text4;
		if (obj52 != null)
		{
			goto IL_1a35;
		}
		int num16 = _2[6] & 1;
		float time3 = Time.time;
		goto IL_1c05;
		IL_1a75:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1a83;
		IL_1a35:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_1a43;
		IL_1a43:
		NullReferenceException ex3 = new NullReferenceException();
		obj21 = obj20;
		goto IL_1a59;
		IL_1a67:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1a75;
		IL_0a5e:
		if (num < 34 || text3 == null)
		{
			return;
		}
		_0024NUARFb obj53 = _0024MUlESL(text3);
		bool flag58 = obj53 == null;
		num13 = num12;
		num8 = num14;
		obj20 = obj21;
		vector2 = vector3;
		text = text3;
		if (!flag58)
		{
			string text11 = _0024TuhcKq;
			bool flag59 = obj53._0024XKlEqu == text11;
			bool flag60 = !flag59;
			object obj54 = !flag60;
			if (obj54 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v746 @ X0_v31 (Blades+$NUARFb)+20]
			bool flag61 = (string)0 != text2;
			bool flag62 = !flag61;
			array = null;
			if (!flag62)
			{
				bool flag63 = text3 != text2;
				bool flag64 = !flag63;
				array = null;
				if (!flag64)
				{
					// not recovered: Unmanaged memory load: [v746 @ X0_v31 (Blades+$NUARFb)+18]
					bool flag65 = (nint)0 != 4;
					array = null;
					if (flag65)
					{
						return;
					}
				}
			}
			int num4 = _4 + 1;
			bool flag66 = _4 < array2.Length;
			object obj55 = !flag66;
			num13 = num12;
			num8 = num14;
			obj20 = obj21;
			vector2 = vector3;
			text = text2;
			_4 = num4;
			num = (int)obj53;
			if (obj55 != null)
			{
				goto IL_1a35;
			}
			object obj56 = array2 + num4;
			Vector3 vector9 = _0024HDbIhl(array2, ref _4);
			Vector3 vector10 = _0024ihvvkz(array2, ref _4);
			Vector3 vector11 = _0024ihvvkz(array2, ref _4);
			Vector3 vector12 = _0024Qtxvzo(array2, ref _4);
			Vector3 vector13 = _0024ihvvkz(array2, ref _4);
			// not recovered: Unmanaged memory load: [v1619 @ X8_v17+20]
			if ((nint)0 == 1)
			{
				// not recovered: Unmanaged memory load: [v746 @ X0_v31 (Blades+$NUARFb)+18]
				if ((nint)0 != 4)
				{
					return;
				}
			}
			if (!_0024vmZfIK(text2, vector3, 40f))
			{
				return;
			}
			Quaternion quaternion2 = _0024vvcmcT(vector3, vector3);
			// not recovered: Unmanaged memory load: [v1619 @ X8_v17+20]
			double num17;
			double num18;
			if ((nint)0 == 1)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj57 = 0;
				object obj58 = obj57;
				// not recovered: Unmanaged memory load: [v1722 @ X8_v23+98]
				object obj59 = 0;
				num17 = (double)obj59;
				// not recovered: Unmanaged memory load: [v1723 @ X8_v24+4]
				vector2 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v1723 @ X8_v24+8]
				num8 = 0.0;
				num13 = (double)obj59;
				// not recovered: Unmanaged memory load: [v1723 @ X8_v24+4]
				num18 = 0.0;
			}
			else
			{
				num17 = (double)vector3 * 4.0;
				double num19 = num14 * 4.0;
				num8 = num12 * 4.0;
				num13 = (double)vector3 * 20.0;
				num18 = num14 * 20.0;
				vector2 = (Vector3)num19;
			}
			bool flag67 = (object)this == null;
			float num6 = (float)num18;
			obj20 = obj21;
			text = (string)(&_4);
			num = (int)obj53;
			if (!flag67)
			{
				_0024thYexg(obj53, vector3, (Quaternion)vector3, (Vector3)num17, (Vector3)num8);
				// not recovered: Unmanaged memory load: [v1619 @ X8_v17+20]
				bool flag68 = (nint)0 != 1;
				Vector3 vector14 = vector3;
				if (!flag68)
				{
					// not recovered: Unmanaged memory load: [v746 @ X0_v31 (Blades+$NUARFb)+B0]
					_ = 0;
					// not recovered: Unmanaged memory load: [v746 @ X0_v31 (Blades+$NUARFb)+B0]
					vector14 = (Vector3)0;
				}
				object obj60 = obj53 + 184;
				obj60 = text2;
				// not recovered: Method not found @1833880
				string text12 = _0024TuhcKq;
				if (text3 == text12)
				{
					_0024psTQqb(_1: true);
				}
				return;
			}
		}
		goto IL_1a43;
		IL_1c05:
		string text13 = _0024TuhcKq;
		if (text4 == text13)
		{
			_0024psTQqb(_1: true);
		}
		return;
		IL_1a83:
		NullReferenceException ex5 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = (_0024NUARFb)1;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4D00
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		// not recovered: Method not found @15D4D00
		num12 = num13;
		num14 = num8;
		vector3 = vector2;
		goto IL_0a5e;
		IL_1a59:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_1a67;
	}

	[Token(Token = "0x6000AF2")]
	[Address(RVA = "0x1962BD4", Offset = "0x195EBD4", Length = "0x700")]
	private void _0024KBkuDd(string _1, string _2, bool _3, byte[] _4, int _5)
	{
		bool flag = _4.Length < _5;
		object obj = !flag;
		object obj2 = _4.Length - _5;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null)
		{
			object obj5 = _5 + 1;
			bool flag3 = (nint)obj5 < _4.Length;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				object obj7 = _5 + 2;
				bool flag4 = (nint)obj7 < _4.Length;
				object obj8 = !flag4;
				if (obj8 == null)
				{
					object obj9 = _5 + 3;
					bool flag5 = (nint)obj9 < _4.Length;
					object obj10 = !flag5;
					if (obj10 == null)
					{
						object obj11 = _4 + _5;
						object obj12 = (object)_4 + obj5;
						object obj13 = (object)_4 + obj7;
						object obj14 = (object)_4 + obj9;
						// not recovered: Unmanaged memory load: [v261 @ X12_v3+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v578 @ X8_v6+20]
						object obj15 = num | 0;
						// not recovered: Unmanaged memory load: [v580 @ X9_v4+20]
						object obj16 = obj15 | 0;
						// not recovered: Unmanaged memory load: [v376 @ X10_v4+20]
						uint _6 = (uint)(obj16 | 0);
						string text = _0024YlChJQ(_6);
						object obj17 = _5 + 4;
						bool flag6 = (nint)obj17 < _4.Length;
						object obj18 = !flag6;
						if (obj18 == null)
						{
							object obj19 = (object)_4 + obj17;
							object obj20 = _5 + 5;
							// not recovered: Unmanaged memory load: [v589 @ X9_v6+20]
							object obj21 = -7;
							bool flag7 = (nint)obj21 < 0;
							// not recovered: Unmanaged memory load: [v589 @ X9_v6+20]
							int num2 = (int)((nint)0 ^ (nint)7);
							// not recovered: Unmanaged memory load: [v589 @ X9_v6+20]
							int num3 = 0 ^ obj21;
							int num4 = num2 & num3;
							bool flag8 = num4 < 0;
							bool flag9 = flag7 == flag8;
							object obj22 = !flag9;
							object obj23 = ~obj22;
							int num5;
							if (obj23 == null)
							{
								// not recovered: Unmanaged memory load: [v589 @ X9_v6+20]
								num5 = 0;
							}
							else
							{
								num5 = 7;
							}
							bool flag10 = (nint)obj20 < _4.Length;
							object obj24 = !flag10;
							if (obj24 == null)
							{
								object obj25 = _5 + 6;
								bool flag11 = (nint)obj25 < _4.Length;
								object obj26 = !flag11;
								if (obj26 == null)
								{
									object obj27 = (object)_4 + obj25;
									int _7 = default;
									Vector3 vector = _0024Qtxvzo(_4, ref _7);
									Vector3 vector2 = _0024ihvvkz(_4, ref _7);
									Vector3 vector3 = _0024ihvvkz(_4, ref _7);
									GorillaBodyRig gorillaBodyRig = _0024BdHIiW(_2);
									Transform transform = WarCorpse._0024sUTZbr(gorillaBodyRig, num5);
									if (!transform)
									{
										return;
									}
									string text2 = _0024TuhcKq;
									bool flag12 = _2 == text2;
									bool flag13 = !flag12;
									Quaternion quaternion2 = default;
									Quaternion quaternion = quaternion2;
									Transform _8 = null;
									bool flag14 = flag12;
									if (!flag13)
									{
										// not recovered: Unmanaged memory load: [3CD48B0]
										object obj28 = 0;
										object obj29 = obj28;
										// not recovered: Unmanaged memory load: [v728 @ X0_v95+98]
										object obj30 = 0;
										flag14 = ((WarNet)obj30)._0024kLueap(_1, reach);
										bool flag15 = !flag14;
										quaternion = (Quaternion)reach;
										_8 = null;
										if (flag15)
										{
											return;
										}
									}
									if (_3)
									{
										Quaternion quaternion3 = _0024vvcmcT((Vector3)quaternion2, (Vector3)quaternion2);
										Quaternion rotation = transform.rotation;
										Vector3 vector4 = quaternion2 * (Vector3)quaternion2;
										Vector3 position = transform.position;
										Quaternion rotation2 = transform.rotation;
										Vector3 vector5 = quaternion2 * (Vector3)quaternion2;
										object obj31 = quaternion2 + quaternion2;
										float num6 = bladeEnd - stabDepth;
										float num7 = (float)quaternion2 * num6;
										Vector3 vector6 = (Vector3)(obj31 + num7);
										((Blades)vector5)._0024UmnGns(gorillaBodyRig, _8, vector6, (Vector3)quaternion2);
										AudioClip audioClip = _0024RuBzdh();
										((Blades)(object)audioClip)._0024uAINSi(audioClip, vector6, 1f);
										if (text != null)
										{
											string text3 = _0024TuhcKq;
											if (text != text3)
											{
												_0024NUARFb obj32 = _0024MUlESL(text);
												((Blades)(object)obj32)._0024DDRkMy(obj32, gorillaBodyRig, _2, num5, (Vector3)quaternion2, quaternion2);
												object obj33 = obj32 + 32;
												obj33 = _1;
												// not recovered: Method not found @1833880
												float time = Time.time;
											}
										}
										if (flag12)
										{
											// not recovered: Unmanaged memory load: [3CD48B0]
											object obj34 = 0;
											object obj35 = obj34;
											// not recovered: Unmanaged memory load: [v862 @ X0_v76+98]
											object obj36 = 0;
											// not recovered: Unmanaged memory load: [A1D994]
											Vector3 _9 = (Vector3)(quaternion2 * 0);
											// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
											((WarNet)obj36)._0024iFPbzA(_1, 90f, _9, false);
										}
										return;
									}
									Quaternion rotation3 = transform.rotation;
									Vector3 vector7 = quaternion * (Vector3)quaternion2;
									// not recovered: Unmanaged memory load: [v605 @ X8_v10+20]
									double num8 = 0.0 / 1116471296.0;
									double num9 = num8 - 1.0;
									bool flag16 = num9 < 0.0;
									bool flag17 = num9 == 0.0;
									object obj37 = num8 ^ 1.0;
									object obj38 = num8 ^ num9;
									object obj39 = obj37 & obj38;
									bool flag18 = (nint)obj39 < 0;
									bool flag19 = flag16 == flag18;
									object obj40 = !flag17;
									object obj41 = flag19 & obj40;
									object obj42 = ~obj41;
									if (obj42 == null)
									{
										num8 = 1.0;
									}
									double num10 = num8 * 2.5;
									double num11 = num10 + 1.5;
									double num12 = num11 * (double)quaternion;
									int _10 = num5;
									// not recovered: Unmanaged memory load: [v605 @ X8_v10+20]
									float _11 = default;
									_0024oHddeu(gorillaBodyRig, _10, (Vector3)quaternion2, (Vector3)quaternion2, (Vector3)quaternion2, _11, (Vector3)0);
									AudioClip _12 = _0024RuBzdh();
									Vector3 position2 = transform.position;
									Quaternion rotation4 = transform.rotation;
									Vector3 vector8 = quaternion2 * (Vector3)quaternion2;
									Vector3 _13 = (Vector3)(quaternion2 + quaternion2);
									((Blades)vector8)._0024uAINSi(_12, _13, 1f);
									if (!flag12)
									{
										return;
									}
									// not recovered: Unmanaged memory load: [3CD48B0]
									object obj43 = 0;
									object obj44 = obj43;
									// not recovered: Unmanaged memory load: [v865 @ X0_v44+98]
									object obj45 = 0;
									Vector3 _14 = (Vector3)(num12 * 0.5);
									// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
									((WarNet)obj45)._0024iFPbzA(_1, 0.5f, _14, true);
									object obj46 = obj43;
									// not recovered: Unmanaged memory load: [v328 @ X0_v48+98]
									object obj47 = 0;
									object obj48 = obj47;
									// not recovered: Unmanaged memory load: [v349 @ X8_v24+E0]
									bool flag20 = (nint)0 == 0;
									object obj49 = !flag20;
									if (obj49 == null)
									{
										float num13 = severDamage;
										// not recovered: Unmanaged memory load: [v605 @ X8_v10+20]
										bool flag21 = num13 < 0f;
										object obj50 = !flag21;
										float num14 = severDamage;
										// not recovered: Unmanaged memory load: [v605 @ X8_v10+20]
										float num15 = num14 - 0f;
										bool flag22 = num15 == 0f;
										object obj51 = !flag22;
										object obj52 = obj50 & obj51;
										if (obj52 == null)
										{
											_0024JdBILv(_1, num5, (Vector3)quaternion2, (Vector3)quaternion2, (Vector3)num12);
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
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000AF3")]
	[Address(RVA = "0x19632D4", Offset = "0x195F2D4", Length = "0x750")]
	private unsafe void _0024DauPIA(string _1, string _2, byte[] _3, int _4, int _5)
	{
		int num = _5 - 12;
		bool flag = _3 == null;
		byte[] array = _3;
		string text = _1;
		int _7 = default;
		_0024NUARFb obj12;
		GorillaBodyRig gorillaBodyRig;
		float num6;
		double num7;
		object obj18;
		string text6;
		string text4 = default;
		double num11 = default;
		float num9 = default;
		if (!flag)
		{
			int num2 = default;
			bool flag2 = _3.Length < num2;
			object obj = !flag2;
			object obj2 = _3.Length - num2;
			bool flag3 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag3;
			array = _3;
			text = _1;
			if (obj4 == null)
			{
				object obj5 = _3 + num2;
				object obj6 = num2 + 1;
				bool flag4 = (nint)obj6 < _3.Length;
				object obj7 = !flag4;
				array = _3;
				text = _1;
				if (obj7 == null)
				{
					object obj8 = (object)_3 + obj6;
					// not recovered: Unmanaged memory load: [v548 @ X9_v6+20]
					object obj9 = -7;
					bool flag5 = (nint)obj9 < 0;
					// not recovered: Unmanaged memory load: [v548 @ X9_v6+20]
					int num3 = (int)((nint)0 ^ (nint)7);
					// not recovered: Unmanaged memory load: [v548 @ X9_v6+20]
					int num4 = 0 ^ obj9;
					int num5 = num3 & num4;
					bool flag6 = num5 < 0;
					bool flag7 = flag5 == flag6;
					object obj10 = !flag7;
					object obj11 = ~obj10;
					int _6;
					if (obj11 == null)
					{
						// not recovered: Unmanaged memory load: [v548 @ X9_v6+20]
						_6 = 0;
					}
					else
					{
						_6 = 7;
					}
					Vector3 vector = _0024Qtxvzo(_3, ref _7);
					Vector3 vector2 = _0024ihvvkz(_3, ref _7);
					Vector3 vector3 = _0024ihvvkz(_3, ref _7);
					obj12 = _0024MUlESL(_1);
					bool flag8 = obj12 == null;
					array = _3;
					text = _1;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [v416 @ X10_v5+20]
						Mode mode = (Mode)((nint)0 & (nint)7);
						object obj13 = obj12 + 32;
						string text2 = _0024TuhcKq;
						bool flag9 = (string)obj13 == text2;
						bool flag10 = !flag9;
						gorillaBodyRig = null;
						if (!flag10)
						{
							bool flag11 = obj12._0024RgafhA != Mode.Held;
							gorillaBodyRig = null;
							if (!flag11)
							{
								float time = Time.time;
								num6 = time - obj12._0024XZEard;
								bool flag12 = !((double)num6 > 1.5);
								num7 = 1.5;
								gorillaBodyRig = null;
								if (flag12)
								{
									goto IL_0822;
								}
								bool flag13 = mode != Mode.Held;
								GorillaBodyRig gorillaBodyRig2 = null;
								if (!flag13)
								{
									string text3 = _0024TuhcKq;
									bool flag14 = text4 != text3;
									bool flag15 = !flag14;
									gorillaBodyRig2 = null;
									num7 = 1.5;
									gorillaBodyRig = null;
									if (flag15)
									{
										goto IL_0822;
									}
								}
								_0024qeCgDI(obj12);
								gorillaBodyRig = gorillaBodyRig2;
							}
						}
						float time2 = Time.time;
						num6 = time2 - obj12._0024XZEard;
						// not recovered: Unmanaged memory load: [A1D90C]
						num7 = 0.0;
						float num8 = num6;
						// not recovered: Unmanaged memory load: [A1D90C]
						if (num8 > 0f)
						{
							if (mode != Mode.Held)
							{
								object obj17 = default;
								if (mode != Mode.Loose)
								{
									if (mode == Mode.Stuck)
									{
										bool flag16 = text4 == null;
										UnityEngine.Object obj14 = null;
										if (!flag16)
										{
											// not recovered: Unmanaged memory load: [v416 @ X10_v5+20]
											object obj15 = (nint)0 & (nint)0x40;
											bool flag17 = obj15 == null;
											obj14 = null;
											if (!flag17)
											{
												GorillaBodyRig gorillaBodyRig3 = _0024BdHIiW(text4);
												obj14 = gorillaBodyRig3;
											}
										}
										if (obj12._0024RgafhA == Mode.Stuck)
										{
											goto IL_0822;
										}
										bool flag18 = obj14;
										bool flag19 = !flag18;
										array = _3;
										if (!flag19)
										{
											Quaternion quaternion = _0024vvcmcT((Vector3)num9, (Vector3)num9);
											((Blades)quaternion)._0024DDRkMy(obj12, (GorillaBodyRig)obj14, text4, _6, (Vector3)num9, (Quaternion)num9);
											array = (byte[])(object)text4;
											Vector3 vector4 = (Vector3)num9;
											Vector3 vector5 = (Vector3)num9;
											object obj16 = obj17;
											double num10 = num11;
											Quaternion quaternion2 = (Quaternion)num9;
											num7 = num11;
											num6 = num9;
											gorillaBodyRig = (GorillaBodyRig)obj14;
										}
										obj18 = 1;
										text4 = (string)(object)gorillaBodyRig;
									}
									else
									{
										if (obj12._0024RgafhA == mode)
										{
											goto IL_0822;
										}
										((Blades)null)._0024iNCiJz(obj12);
										obj12._0024RgafhA = mode;
										obj18 = 0;
										array = _3;
										text4 = (string)(object)gorillaBodyRig;
									}
								}
								else
								{
									bool flag20 = num < 40;
									obj18 = 0;
									array = _3;
									text4 = (string)(object)gorillaBodyRig;
									if (!flag20)
									{
										bool flag21 = obj12._0024RgafhA == Mode.Loose;
										obj18 = 0;
										array = _3;
										text4 = (string)(object)gorillaBodyRig;
										if (!flag21)
										{
											int _8 = default;
											Vector3 vector6 = _0024HDbIhl(_3, ref _8);
											Quaternion quaternion3 = _0024vvcmcT((Vector3)num9, (Vector3)num9);
											// not recovered: Unmanaged memory load: [3CD4870]
											object obj19 = 0;
											object obj20 = obj19;
											// not recovered: Unmanaged memory load: [v1114 @ X8_v58+98]
											object obj21 = 0;
											float num12 = num6;
											float num13 = num9;
											// not recovered: Unmanaged memory load: [v939 @ X8_v59+8]
											_0024thYexg(obj12, (Vector3)num12, (Quaternion)num13, (Vector3)obj21, (Vector3)0);
											object obj22 = obj12 + 184;
											obj22 = _1;
											// not recovered: Method not found @1833880
											Vector3 vector4 = (Vector3)num9;
											Vector3 vector5 = (Vector3)num9;
											object obj16 = obj17;
											double num10 = num11;
											Quaternion quaternion2 = (Quaternion)num9;
											goto IL_0822;
										}
									}
								}
								goto IL_1025;
							}
							if (text4 != null)
							{
								string text5 = _0024TuhcKq;
								bool flag22 = text4 != text5;
								bool flag23 = !flag22;
								gorillaBodyRig = null;
								if (!flag23)
								{
									bool flag24 = obj12._0024RgafhA != Mode.Held;
									GorillaBodyRig gorillaBodyRig4 = null;
									Blades blades = (Blades)flag22;
									if (!flag24)
									{
										bool flag25 = (string)obj13 != text4;
										bool flag26 = !flag25;
										gorillaBodyRig4 = null;
										blades = (Blades)flag25;
										text6 = null;
										if (flag26)
										{
											goto IL_078a;
										}
									}
									blades._0024iNCiJz(obj12);
									text6 = (string)(object)gorillaBodyRig4;
									goto IL_078a;
								}
							}
						}
						goto IL_0822;
					}
					goto IL_0f97;
				}
			}
			goto IL_0f89;
		}
		goto IL_0f97;
		IL_078a:
		obj12._0024RgafhA = Mode.Held;
		obj12._0024XKlEqu = text4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v416 @ X10_v5+20]
		object obj23 = (nint)0 >> 3;
		int num14 = obj23 & 1;
		obj12._0024bqKxRD = num14;
		obj18 = 0;
		array = _3;
		text4 = text6;
		goto IL_1025;
		IL_1025:
		_0024GLSEum obj24 = _0024trfycI(_1);
		// not recovered: Unmanaged memory load: [v416 @ X10_v5+20]
		object obj25 = (nint)0 >> 4;
		object obj26 = obj25 & 3;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj27 = 0;
		text = _1;
		int num15 = 0;
		GorillaBodyRig gorillaBodyRig5;
		while (true)
		{
			bool flag27 = _7 < _3.Length;
			object obj28 = !flag27;
			num11 = num7;
			num9 = num6;
			if (obj28 != null)
			{
				break;
			}
			object obj29 = _3 + _7;
			// not recovered: Unmanaged memory load: [v391 @ X8_v14+20]
			object obj30 = -7;
			bool flag28 = (nint)obj30 < 0;
			// not recovered: Unmanaged memory load: [v391 @ X8_v14+20]
			int num16 = (int)((nint)0 ^ (nint)7);
			// not recovered: Unmanaged memory load: [v391 @ X8_v14+20]
			int num17 = 0 ^ obj30;
			int num18 = num16 & num17;
			bool flag29 = num18 < 0;
			bool flag30 = flag28 == flag29;
			object obj31 = !flag30;
			object obj32 = ~obj31;
			int _9;
			if (obj32 == null)
			{
				// not recovered: Unmanaged memory load: [v391 @ X8_v14+20]
				_9 = 0;
			}
			else
			{
				_9 = 7;
			}
			Vector3 vector7 = _0024Qtxvzo(_3, ref _7);
			Vector3 vector8 = _0024ihvvkz(_3, ref _7);
			// not recovered: Unmanaged memory load: [v391 @ X8_v14+20]
			bool flag31 = (nint)0 == 0;
			text = (string)(&_7);
			bool flag37;
			int[] array3;
			if (!flag31)
			{
				int num19 = Stump._0024PrIfcx(_9);
				bool flag32 = num15 != num19;
				text = null;
				if (!flag32)
				{
					bool flag33 = obj24 == null;
					num11 = num7;
					num9 = num6;
					text = null;
					if (!flag33)
					{
						int[] array2 = obj24._0024YwbQAO;
						bool flag34 = obj24._0024YwbQAO == null;
						num11 = num7;
						num9 = num6;
						text = null;
						if (!flag34)
						{
							bool flag35 = num15 < array2.Length;
							object obj33 = !flag35;
							num11 = num7;
							num9 = num6;
							text = null;
							if (obj33 != null)
							{
								break;
							}
							object obj34 = obj24._0024YwbQAO + num15;
							// not recovered: Unmanaged memory load: [v1188 @ X9_v18+20]
							bool flag36 = (nint)0 == 0;
							flag37 = flag36;
							text = null;
							array3 = obj24._0024YwbQAO;
							goto IL_10cf;
						}
					}
					goto IL_0f97;
				}
			}
			bool flag38 = obj24 == null;
			num11 = num7;
			num9 = num6;
			if (!flag38)
			{
				array3 = obj24._0024YwbQAO;
				bool flag39 = obj24._0024YwbQAO == null;
				num11 = num7;
				num9 = num6;
				if (!flag39)
				{
					flag37 = false;
					_9 = 0;
					goto IL_10cf;
				}
			}
			goto IL_0f97;
			IL_10cf:
			bool flag40 = num15 < array3.Length;
			object obj35 = !flag40;
			num11 = num7;
			num9 = num6;
			if (obj35 != null)
			{
				break;
			}
			object obj36 = array3 + num15;
			Vector3[] array4 = obj24._0024MQXyVF;
			bool flag41 = obj24._0024MQXyVF == null;
			num11 = num7;
			num9 = num6;
			if (!flag41)
			{
				bool flag42 = num15 < array4.Length;
				object obj37 = !flag42;
				num11 = num7;
				num9 = num6;
				if (obj37 != null)
				{
					break;
				}
				object obj38 = num15 * 12;
				object obj39 = (object)obj24._0024MQXyVF + obj38;
				Vector3[] array5 = obj24._0024eukTki;
				bool flag43 = obj24._0024eukTki == null;
				num11 = num7;
				num9 = num6;
				if (!flag43)
				{
					bool flag44 = num15 < array5.Length;
					object obj40 = !flag44;
					num11 = num7;
					num9 = num6;
					if (obj40 != null)
					{
						break;
					}
					object obj41 = num15 * 12;
					object obj42 = (object)obj24._0024eukTki + obj41;
					gorillaBodyRig5 = _0024BdHIiW(_1);
					int num20 = num15 + 1;
					object obj43 = num20 - obj26;
					bool flag45 = obj43 == null;
					object obj44 = !flag45;
					object obj45 = ~obj44;
					bool flag46 = obj45 != null && flag37;
					if (flag46)
					{
						bool flag47 = obj18 == null;
						object obj46 = !flag47;
						if (obj46 == null)
						{
							obj18 = 1;
						}
						bool flag48 = gorillaBodyRig5;
						bool flag49 = !flag48;
						text = null;
						if (!flag49)
						{
							bool flag50 = obj27 == null;
							object obj47 = !flag50;
							if (obj47 == null)
							{
								obj27 = 1;
							}
							bool flag51 = WarNet._0024GBSkKC(_1);
							bool flag52 = !flag51;
							object obj48 = !flag52;
							text = null;
							if (obj48 == null)
							{
								goto IL_0d06;
							}
						}
					}
					bool flag53 = num20 != 2;
					num15 = num20;
					if (flag53)
					{
						continue;
					}
					bool flag54 = obj24 == null;
					num11 = num7;
					num9 = num6;
					if (!flag54)
					{
						obj24._0024VnEnFb = true;
						return;
					}
				}
			}
			goto IL_0f97;
		}
		goto IL_0f89;
		IL_0ee1:
		NullReferenceException ex = new NullReferenceException();
		NullReferenceException ex2 = (NullReferenceException)(&enumerator);
		num11 = num7;
		List<System.__Canon>.Enumerator enumerator2 = default;
		num9 = (float)enumerator2;
		text = null;
		OutOfMemoryException ex3 = (OutOfMemoryException)(object)ex;
		goto IL_11f5;
		IL_0822:
		obj18 = 0;
		array = _3;
		text4 = (string)(object)gorillaBodyRig;
		goto IL_1025;
		IL_0d06:
		bool flag55 = _0024WJOzDE == null;
		num11 = num7;
		num9 = num6;
		text = null;
		if (flag55)
		{
			goto IL_0f97;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj49 = 0;
		object obj50 = obj49;
		// not recovered: Unmanaged memory load: [v1289 @ X8_v31+98]
		object obj51 = 0;
		// not recovered: Unmanaged memory load: [v1290 @ X8_v32+1C]
		double num21 = 0.0;
		// not recovered: Unmanaged memory load: [v1290 @ X8_v32+20]
		object obj52 = 0;
		// not recovered: Unmanaged memory load: [v1290 @ X8_v32+18]
		Vector3 vector9 = (Vector3)0;
		List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)_0024WJOzDE).GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (false)
			{
				// not recovered: Unmanaged memory load: [v112 @ stack_-C8_v7+10]
				bool flag56 = (UnityEngine.Object)0 == gorillaBodyRig5;
				bool flag57 = !flag56;
				text4 = null;
				if (!flag57)
				{
					// not recovered: Unmanaged memory load: [v112 @ stack_-C8_v7+34]
					vector9 = (Vector3)0;
					// not recovered: Unmanaged memory load: [v112 @ stack_-C8_v7+38]
					num21 = 0.0;
					// not recovered: Unmanaged memory load: [v112 @ stack_-C8_v7+3C]
					obj52 = 0;
					text4 = null;
				}
				continue;
			}
			goto IL_0ee1;
		}
		// not recovered: Method not found @277284C
		ex2 = (NullReferenceException)(&enumerator);
		num11 = num7;
		num9 = (float)enumerator2;
		text = null;
		NullReferenceException ex4 = (NullReferenceException)(&enumerator);
		goto IL_0fa5;
		IL_11f5:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0fa5:
		// not recovered: Method not found @186C100
		ex3 = new OutOfMemoryException();
		goto IL_11f5;
		IL_0f89:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_0f97;
		IL_0f97:
		ex4 = new NullReferenceException();
		goto IL_0fa5;
	}

	[Token(Token = "0x6000AF4")]
	[Address(RVA = "0x1963A24", Offset = "0x195FA24", Length = "0x2A0")]
	public Blades()
	{
		// not recovered: Unmanaged memory load: [3CD55A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD55B0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD55C0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD55D0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A20660]
		hip = (Vector3)0;
		// not recovered: Unmanaged memory load: [A21180]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FD60]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F1F0]
		bladeEnd = 0f;
		// not recovered: Unmanaged memory load: [A20A60]
		stabSpeed = 0f;
		// not recovered: Unmanaged memory load: [A20A70]
		ripDamage = 0f;
		// not recovered: Unmanaged memory load: [A1EE60]
		armBleedTime = 0f;
		// not recovered: Unmanaged memory load: [A1F200]
		stabDepth = 0f;
		comeBack = 40f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 224;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = this + 232;
		obj7 = dictionary2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = this + 240;
		obj8 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj9 = this + 248;
		obj9 = list2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary3 = new Dictionary<System.__Canon, float>();
		object obj10 = this + 256;
		_0024TyWGSE = (Dictionary<UnityEngine.Object, float>)(object)dictionary3;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj11 = this + 264;
		_0024bIcsRO = (List<string>)(object)list3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj12 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		_0024rmuYvm = array;
		object obj13 = this + 272;
		// not recovered: Method not found @1833880
		object obj14 = this + 300;
		_0024jSfytL = -1;
		obj14 = -1;
		base._002Ector();
	}

	[Token(Token = "0x6000AF5")]
	[Address(RVA = "0x1963CC4", Offset = "0x195FCC4", Length = "0x224")]
	static Blades()
	{
		// not recovered: Unmanaged memory load: [3CD55E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X8_v5+98]
		object obj7 = 0;
		_ = 4294967295L;
	}
}
