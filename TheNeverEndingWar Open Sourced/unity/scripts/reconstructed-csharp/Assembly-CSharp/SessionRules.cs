using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Unity.IL2CPP.Metadata;
using UnityEngine;

[Token(Token = "0x20000E0")]
public class SessionRules : MonoBehaviour
{
	[Token(Token = "0x20000E1")]
	public enum Tab
	{
		[Token(Token = "0x4000801")]
		Players,
		[Token(Token = "0x4000802")]
		Reports,
		[Token(Token = "0x4000803")]
		Bans,
		[Token(Token = "0x4000804")]
		Mods,
		[Token(Token = "0x4000805")]
		Look
	}

	[Token(Token = "0x20000E2")]
	public class _0024HMoClb
	{
		[Token(Token = "0x4000806")]
		[FieldOffset(Offset = "0x10")]
		public ulong _0024PMhzxd;

		[Token(Token = "0x4000807")]
		[FieldOffset(Offset = "0x18")]
		public string _0024QTYMNT;

		[Token(Token = "0x4000808")]
		[FieldOffset(Offset = "0x20")]
		public string _0024yJzsMi;

		[Token(Token = "0x4000809")]
		[FieldOffset(Offset = "0x28")]
		public string _0024MyzbnF;

		[Token(Token = "0x400080A")]
		[FieldOffset(Offset = "0x30")]
		public string _0024aDkhel;

		[Token(Token = "0x400080B")]
		[FieldOffset(Offset = "0x38")]
		public string _0024mGvdiW;

		[Token(Token = "0x400080C")]
		[FieldOffset(Offset = "0x40")]
		public bool _0024GsHclK;

		[Token(Token = "0x400080D")]
		[FieldOffset(Offset = "0x41")]
		public bool _0024YnSYgH;

		[Token(Token = "0x400080E")]
		[FieldOffset(Offset = "0x44")]
		public Badge _0024sfPdmB;

		[Token(Token = "0x6000675")]
		[Address(RVA = "0x1AD7258", Offset = "0x1AD3258", Length = "0x68")]
		public _0024HMoClb()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 48;
			obj2 = obj;
			// not recovered: Method not found @1833880
			object obj3 = this + 56;
			obj3 = obj;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000E3")]
	private class Crew
	{
		[Token(Token = "0x400080F")]
		[FieldOffset(Offset = "0x10")]
		public List<string> ids;

		[Token(Token = "0x4000810")]
		[FieldOffset(Offset = "0x18")]
		public List<string> names;

		[Token(Token = "0x4000811")]
		[FieldOffset(Offset = "0x20")]
		public List<string> trials;

		[Token(Token = "0x4000812")]
		[FieldOffset(Offset = "0x28")]
		public List<string> givers;

		[Token(Token = "0x4000813")]
		[FieldOffset(Offset = "0x30")]
		public List<string> devs;

		[Token(Token = "0x4000814")]
		[FieldOffset(Offset = "0x38")]
		public List<int> kinds;

		[Token(Token = "0x6000676")]
		[Address(RVA = "0x1AD9830", Offset = "0x1AD5830", Length = "0x16C")]
		public Crew()
		{
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD5B00]
			object obj2 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj3 = this + 16;
			obj3 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj4 = this + 24;
			obj4 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj5 = this + 32;
			obj5 = list3;
			// not recovered: Method not found @1833880
			List<System.__Canon> list4 = new List<System.__Canon>();
			object obj6 = this + 40;
			obj6 = list4;
			// not recovered: Method not found @1833880
			List<System.__Canon> list5 = new List<System.__Canon>();
			object obj7 = this + 48;
			obj7 = list5;
			// not recovered: Method not found @1833880
			List<int> list6 = new List<int>();
			object obj8 = this + 56;
			obj8 = list6;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x20000E4")]
	private class _0024cjsOiz
	{
		[Token(Token = "0x4000815")]
		[FieldOffset(Offset = "0x10")]
		public string _0024DlIEAE;

		[Token(Token = "0x4000816")]
		[FieldOffset(Offset = "0x18")]
		public ulong _0024FdIAau;

		[Token(Token = "0x4000817")]
		[FieldOffset(Offset = "0x20")]
		public string _0024Cpotbt;

		[Token(Token = "0x4000818")]
		[FieldOffset(Offset = "0x28")]
		public int _0024aztUsb;

		[Token(Token = "0x4000819")]
		[FieldOffset(Offset = "0x2C")]
		public int _0024LszGDp;

		[Token(Token = "0x400081A")]
		[FieldOffset(Offset = "0x30")]
		public uint _0024yLraFo;

		[Token(Token = "0x400081B")]
		[FieldOffset(Offset = "0x34")]
		public bool _0024IaOupH;

		[Token(Token = "0x6000677")]
		[Address(RVA = "0x1AD94BC", Offset = "0x1AD54BC", Length = "0x8")]
		public _0024cjsOiz()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40007C7")]
	private static SessionRules _0024RLJUVz;

	[Token(Token = "0x40007C8")]
	public const byte _0024XHzwHJ = 40;

	[Token(Token = "0x40007C9")]
	public const int _0024CakPcz = 10;

	[Token(Token = "0x40007CA")]
	private const string _0024otejee = "";

	[Token(Token = "0x40007CB")]
	private const string _0024mNhEMZ = "";

	[Token(Token = "0x40007CC")]
	private const string _0024rrQcXg = "";

	[Token(Token = "0x40007CD")]
	private const int _0024wpptCW = 10;

	[Token(Token = "0x40007CE")]
	private const string _0024dGHHYs = "";

	[Token(Token = "0x40007CF")]
	private const string _0024eUJaqJ = "";

	[Token(Token = "0x40007D0")]
	private const string _0024yzwmjp = "";

	[Token(Token = "0x40007D1")]
	public const string _0024knTXUv = "";

	[Token(Token = "0x40007D2")]
	public const string _0024bCaRTc = "";

	[Token(Token = "0x40007D3")]
	[FieldOffset(Offset = "0x20")]
	private Crew _0024ESiAwg;

	[Token(Token = "0x40007D4")]
	[FieldOffset(Offset = "0x28")]
	private readonly HashSet<string> _0024iRpqIZ;

	[Token(Token = "0x40007D5")]
	[FieldOffset(Offset = "0x30")]
	private char _0024bBvrSn;

	[Token(Token = "0x40007D6")]
	[FieldOffset(Offset = "0x38")]
	private ulong _0024HmvSBE;

	[Token(Token = "0x40007D7")]
	[FieldOffset(Offset = "0x40")]
	private float _0024scyhXV;

	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x44")]
	private float _0024bPUIfp;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x48")]
	private float _0024Lpztiz;

	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024dnhbUj;

	[CompilerGenerated]
	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x50")]
	private bool _0024baHOvT;

	[CompilerGenerated]
	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x54")]
	private int _0024isYYhB;

	[CompilerGenerated]
	[Token(Token = "0x40007DD")]
	[FieldOffset(Offset = "0x58")]
	private string _0024QCzkNK;

	[CompilerGenerated]
	[Token(Token = "0x40007DE")]
	[FieldOffset(Offset = "0x60")]
	private Tab _0024VPdItf;

	[CompilerGenerated]
	[Token(Token = "0x40007DF")]
	[FieldOffset(Offset = "0x64")]
	private int _0024annIjO;

	[Token(Token = "0x40007E0")]
	[FieldOffset(Offset = "0x68")]
	public readonly List<_0024HMoClb> Listed;

	[Token(Token = "0x40007E1")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024HMoClb> _0024yUhhkf;

	[Token(Token = "0x40007E2")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024asCRaI._0024ByQdil> _0024UPDycz;

	[Token(Token = "0x40007E3")]
	[FieldOffset(Offset = "0x80")]
	private ulong _0024EiVgFn;

	[Token(Token = "0x40007E4")]
	[FieldOffset(Offset = "0x88")]
	private string _0024SJKeVH;

	[Token(Token = "0x40007E5")]
	[FieldOffset(Offset = "0x90")]
	private string _0024UGkRVt;

	[Token(Token = "0x40007E6")]
	[FieldOffset(Offset = "0x98")]
	private Task<bool> _0024AwnkRO;

	[Token(Token = "0x40007E7")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024qxMTzV;

	[Token(Token = "0x40007E8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024vWXqhk;

	[Token(Token = "0x40007E9")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024EtSKYp;

	[Token(Token = "0x40007EA")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024EmUQrk;

	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0xB0")]
	private string _0024SwSWaF;

	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0xB8")]
	private string _0024gaLOuf;

	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024WzAmNf;

	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0xC4")]
	private float _0024JrMUOP;

	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0xC8")]
	private string _0024OnqNup;

	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0xD0")]
	private ulong _0024QkndYG;

	[Token(Token = "0x40007F1")]
	private const string _0024ChooSc = "";

	[Token(Token = "0x40007F2")]
	[FieldOffset(Offset = "0xD8")]
	private int _0024QyvyRF;

	[Token(Token = "0x40007F3")]
	[FieldOffset(Offset = "0xE0")]
	public AudioClip alertClip;

	[Range(0f, 1f)]
	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0xE8")]
	public float alertVolume;

	[Token(Token = "0x40007F5")]
	[FieldOffset(Offset = "0xF0")]
	private readonly List<_0024lPEDlQ.Case> _0024qypdej;

	[Token(Token = "0x40007F6")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024yUYurn;

	[Token(Token = "0x40007F7")]
	[FieldOffset(Offset = "0xFC")]
	private float _0024GUtEga;

	[Token(Token = "0x40007F8")]
	[FieldOffset(Offset = "0x100")]
	private AudioSource _0024UYaZaH;

	[Token(Token = "0x40007F9")]
	private const int _0024VkOXao = 42;

	[CompilerGenerated]
	[Token(Token = "0x40007FA")]
	[FieldOffset(Offset = "0x108")]
	private bool _0024SehLLw;

	[CompilerGenerated]
	[Token(Token = "0x40007FB")]
	[FieldOffset(Offset = "0x109")]
	private bool _0024iFLoyJ;

	[CompilerGenerated]
	[Token(Token = "0x40007FC")]
	[FieldOffset(Offset = "0x110")]
	private string _0024TeAxne;

	[Token(Token = "0x40007FD")]
	[FieldOffset(Offset = "0x118")]
	private readonly List<_0024cjsOiz> _0024vgxdLO;

	[Token(Token = "0x40007FE")]
	[FieldOffset(Offset = "0x120")]
	private readonly Dictionary<ulong, _0024cjsOiz> _0024QyniRi;

	[Token(Token = "0x40007FF")]
	[FieldOffset(Offset = "0x128")]
	private int _0024Yvaqdv;

	[Token(Token = "0x170000D2")]
	public static SessionRules _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x1AD0B78", Offset = "0x1ACCB78", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (SessionRules)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x1AD0BC0", Offset = "0x1ACCBC0", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D3")]
	public static int _0024TuhcKq
	{
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x1AD0C18", Offset = "0x1ACCC18", Length = "0x64")]
		get
		{
			string text = _0024heeIMv._0024GSIWlx(364);
			if (text != null)
			{
				return text._stringLength;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x170000D4")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x1AD0C7C", Offset = "0x1ACCC7C", Length = "0x8")]
		get
		{
			return _0024baHOvT;
		}
		[CompilerGenerated]
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x1AD0C84", Offset = "0x1ACCC84", Length = "0x8")]
		private set
		{
			_0024baHOvT = value;
		}
	}

	[Token(Token = "0x170000D5")]
	public bool _0024rBVOZE
	{
		[MethodImpl((MethodImplOptions)8)]
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x1AD0C8C", Offset = "0x1ACCC8C", Length = "0x74")]
		get
		{
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				return false;
			}
			Badge _ = _0024bBlagq._0024ZMneaX;
			return _0024bBlagq._0024pBMqOa(_);
		}
	}

	[Token(Token = "0x170000D6")]
	public bool _0024RDPaOs
	{
		[MethodImpl((MethodImplOptions)8)]
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x1AD0D00", Offset = "0x1ACCD00", Length = "0x70")]
		get
		{
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				return false;
			}
			Badge badge = _0024bBlagq._0024ZMneaX;
			object obj = badge - 4;
			return obj == null;
		}
	}

	[Token(Token = "0x170000D7")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x1AD0D70", Offset = "0x1ACCD70", Length = "0x14")]
		get
		{
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				return true;
			}
			return _0024rBVOZE;
		}
	}

	[Token(Token = "0x170000D8")]
	public char _0024WGppCI
	{
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x1AD0D84", Offset = "0x1ACCD84", Length = "0x50")]
		get
		{
			if (_0024bBvrSn != '\0')
			{
				if (_0024HmvSBE == _0024EiVgFn)
				{
					float time = Time.time;
					if (time < _0024scyhXV)
					{
						return _0024bBvrSn;
					}
				}
				return '\0';
			}
			return '\0';
		}
	}

	[Token(Token = "0x170000D9")]
	public string _0024OrCBuW
	{
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x1AD0DD4", Offset = "0x1ACCDD4", Length = "0x70")]
		get
		{
			object result;
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				float time = Time.time;
				object obj = this + 136;
				// not recovered: Unmanaged memory load: [3CD4A78]
				result = 0;
				float num = time - _0024bPUIfp;
				bool flag = num < 0f;
				object obj2 = !flag;
				object obj3 = ~obj2;
				if (obj3 != null)
				{
					result = obj;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				result = 0;
			}
			return (string)result;
		}
	}

	[Token(Token = "0x170000DA")]
	public int _0024IVYkWz
	{
		[CompilerGenerated]
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x1AD0E44", Offset = "0x1ACCE44", Length = "0x8")]
		get
		{
			return _0024isYYhB;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x1AD0E4C", Offset = "0x1ACCE4C", Length = "0x8")]
		private set
		{
			_0024isYYhB = value;
		}
	}

	[Token(Token = "0x170000DB")]
	public string _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x1AD0E54", Offset = "0x1ACCE54", Length = "0x8")]
		get
		{
			return _0024QCzkNK;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x1AD0E5C", Offset = "0x1ACCE5C", Length = "0x8")]
		private set
		{
			object obj = this + 88;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000DC")]
	public Tab _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x1AD0E64", Offset = "0x1ACCE64", Length = "0x8")]
		get
		{
			return _0024VPdItf;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x1AD0E6C", Offset = "0x1ACCE6C", Length = "0x8")]
		private set
		{
			_0024VPdItf = value;
		}
	}

	[Token(Token = "0x170000DD")]
	public int _0024vnTxuA
	{
		[CompilerGenerated]
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x1AD0E74", Offset = "0x1ACCE74", Length = "0x8")]
		get
		{
			return _0024annIjO;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x1AD0E7C", Offset = "0x1ACCE7C", Length = "0x8")]
		private set
		{
			_0024annIjO = value;
		}
	}

	[Token(Token = "0x170000DE")]
	public int _0024lcpame
	{
		[Token(Token = "0x600061A")]
		[Address(RVA = "0x1AD0E84", Offset = "0x1ACCE84", Length = "0x44")]
		get
		{
			List<_0024HMoClb> list = _0024yUhhkf;
			if (_0024yUhhkf != null)
			{
				int num = _0024TuhcKq;
				int num2 = _0024TuhcKq;
				object obj = list._size + num;
				object obj2 = obj - 1;
				int num3 = obj2 / num2;
				object obj3 = num3 - 1;
				bool flag = (nint)obj3 < 0;
				bool flag2 = obj3 == null;
				int num4 = num3 ^ 1;
				int num5 = num3 ^ obj3;
				int num6 = num4 & num5;
				bool flag3 = num6 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				object obj5 = flag4 & obj4;
				object obj6 = ~obj5;
				if (obj6 == null)
				{
					return num3;
				}
				return 1;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x170000DF")]
	public int _0024FWzkhM
	{
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x1AD0EC8", Offset = "0x1ACCEC8", Length = "0x60")]
		get
		{
			List<_0024lPEDlQ.Case> list = _0024lPEDlQ._0024RNniif;
			if (list != null)
			{
				return list._size;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x170000E0")]
	public bool _0024rmOuMZ
	{
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x1AD0F28", Offset = "0x1ACCF28", Length = "0x28")]
		get
		{
			if (_0024OnqNup == null)
			{
				return false;
			}
			bool flag = _0024QkndYG != _0024EiVgFn || _0024EiVgFn == 0;
			return !flag;
		}
	}

	[Token(Token = "0x170000E1")]
	public int _0024nlBMfZ
	{
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x1AD0F50", Offset = "0x1ACCF50", Length = "0xA0")]
		get
		{
			if (_0024EiVgFn != 0)
			{
				// not recovered: Unmanaged memory load: [3CDA3F0]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CDA3F8]
				object obj2 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(this, (IntPtr)obj2);
				if (Listed != null)
				{
					return ((List<System.__Canon>)(object)Listed).FindIndex(match);
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			}
			return -1;
		}
	}

	[Token(Token = "0x170000E2")]
	public bool _0024dYERMN
	{
		[CompilerGenerated]
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x1AD0FF0", Offset = "0x1ACCFF0", Length = "0x8")]
		get
		{
			return _0024SehLLw;
		}
		[CompilerGenerated]
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x1AD0FF8", Offset = "0x1ACCFF8", Length = "0x8")]
		private set
		{
			_0024SehLLw = value;
		}
	}

	[Token(Token = "0x170000E3")]
	public bool _0024nYEpEC
	{
		[CompilerGenerated]
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x1AD1000", Offset = "0x1ACD000", Length = "0x8")]
		get
		{
			return _0024iFLoyJ;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x1AD1008", Offset = "0x1ACD008", Length = "0x8")]
		private set
		{
			_0024iFLoyJ = value;
		}
	}

	[Token(Token = "0x170000E4")]
	public string _0024COwAOF
	{
		[CompilerGenerated]
		[Token(Token = "0x6000622")]
		[Address(RVA = "0x1AD1010", Offset = "0x1ACD010", Length = "0x8")]
		get
		{
			return _0024TeAxne;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000623")]
		[Address(RVA = "0x1AD1018", Offset = "0x1ACD018", Length = "0x10")]
		private set
		{
			object obj = this + 272;
			_0024TeAxne = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000E5")]
	public string _0024JUAOow
	{
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x1AD1028", Offset = "0x1ACD028", Length = "0xE0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD7C90]
			object obj2 = 0;
			int _;
			int num;
			if (_0024YOiDJv._0024RNniif)
			{
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v52 @ X0_v20+DC]
				bool flag = (nint)0 == 0;
				object obj4 = !flag;
				_ = 453;
				if (obj4 == null)
				{
					num = 453;
					goto IL_00c1;
				}
			}
			else
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v134 @ X0_v13+98]
				object obj6 = 0;
				object obj7 = obj2;
				// not recovered: Unmanaged memory load: [v136 @ X8_v9+C]
				num = (((nint)0 != 0) ? 451 : (451 + 1));
				// not recovered: Unmanaged memory load: [v105 @ X0_v14+DC]
				bool flag2 = (nint)0 == 0;
				object obj8 = !flag2;
				_ = num;
				if (obj8 == null)
				{
					goto IL_00c1;
				}
			}
			goto IL_00ce;
			IL_00c1:
			_ = num;
			goto IL_00ce;
			IL_00ce:
			return _0024heeIMv._0024GSIWlx(_);
		}
	}

	[Token(Token = "0x170000E6")]
	private static int _0024BJlIFZ
	{
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x1AD1108", Offset = "0x1ACD108", Length = "0xF0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj4 = 0;
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v89 @ X0_v10+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v91 @ X8_v11+8]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v66 @ X9_v1+10]
			return (int)(num + 0);
		}
	}

	[Token(Token = "0x170000E7")]
	public bool _0024jOehAC
	{
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x1AD11F8", Offset = "0x1ACD1F8", Length = "0x7C")]
		get
		{
			int num = _0024QyvyRF;
			if ((int)(_0024QyvyRF & 0x80000000L) != 0)
			{
				string key = _0024heeIMv._0024GSIWlx(454);
				num = (_0024QyvyRF = PlayerPrefs.GetInt(key, 1));
			}
			object obj = num - 1;
			return obj == null;
		}
		[Token(Token = "0x6000627")]
		[Address(RVA = "0x1AD1274", Offset = "0x1ACD274", Length = "0x80")]
		set
		{
			_0024QyvyRF = (value ? 1 : 0);
			string key = _0024heeIMv._0024GSIWlx(454);
			PlayerPrefs.SetInt(key, _0024QyvyRF);
			PlayerPrefs.Save();
		}
	}

	[Token(Token = "0x170000E8")]
	public bool _0024PrXNTc
	{
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x1AD3CE8", Offset = "0x1ACFCE8", Length = "0x108")]
		get
		{
			if (_0024SwSWaF != null)
			{
				bool flag = string.IsNullOrEmpty(_0024gaLOuf);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj == null)
				{
					// not recovered: Unmanaged memory load: [3CD4C08]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v104 @ X9_v2+98]
					object obj4 = 0;
					if ((bool)(UnityEngine.Object)obj4)
					{
						object obj5 = obj2;
						// not recovered: Unmanaged memory load: [v121 @ X8_v12+98]
						object obj6 = 0;
						object obj7 = obj6;
						if (obj6 != null)
						{
							string text = _0024gaLOuf;
							// not recovered: Unmanaged memory load: [v86 @ X8_v14+50]
							return text != (string)0;
						}
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
				}
			}
			return false;
		}
	}

	[Token(Token = "0x170000E9")]
	public unsafe int _0024GIXhmU
	{
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x1ADA458", Offset = "0x1AD6458", Length = "0x278")]
		get
		{
			List<System.__Canon>.Enumerator enumerator;
			int num;
			int num2;
			string text = default;
			string text2;
			object obj4 = default;
			NullReferenceException ex = default;
			nint num7 = default;
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				Crew crew = _0024HLwpaZ();
				bool flag = crew == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num = 66646016;
				if (!flag)
				{
					bool flag2 = crew.ids == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num = 66646016;
					if (!flag2)
					{
						List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)crew.ids).GetEnumerator();
						num2 = 0;
						while (enumerator.MoveNext())
						{
							int num3 = _0024navGjn(text);
							object obj = num3 - 2;
							bool flag3 = (nint)obj < 0;
							int num4 = num3 ^ 2;
							int num5 = num3 ^ obj;
							int num6 = num4 & num5;
							bool flag4 = num6 < 0;
							bool flag5 = flag3 == flag4;
							object obj2 = !flag5;
							object obj3 = ~obj2;
							if (obj3 == null)
							{
								num2++;
							}
						}
						// not recovered: Method not found @277284C
						text2 = null;
						List<System.__Canon>.Enumerator enumerator3 = default;
						enumerator = enumerator3;
						obj4 = 0;
						List<System.__Canon>.Enumerator enumerator4 = enumerator3;
						num7 = unchecked((nint)null);
						ex = (NullReferenceException)(&enumerator);
						goto IL_04c2;
					}
				}
				goto IL_036d;
			}
			text2 = text;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num2 = 0;
			goto IL_04c2;
			IL_0533:
			// not recovered: Method not found @15D59B4
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			int result = default;
			return result;
			IL_04c2:
			if (!_0024rBVOZE)
			{
				goto IL_0368;
			}
			// not recovered: Unmanaged memory load: [3CD7CD0]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v237 @ X0_v6+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v140 @ X8_v6+70]
			bool flag6 = (nint)0 == 0;
			text = text2;
			num = num2;
			string text3;
			NullReferenceException ex2;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [3CDA4E8]
				object obj8 = 0;
				num7 = (nint)obj8;
				// not recovered: Unmanaged memory load: [v140 @ X8_v6+70]
				Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)0).Keys;
				bool flag7 = keys == null;
				text = text2;
				num = num2;
				if (!flag7)
				{
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator5 = keys.GetEnumerator();
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator6 = default;
					while (enumerator6.MoveNext())
					{
						int num8 = _0024navGjn(null);
						object obj9 = num8 - 2;
						bool flag8 = (nint)obj9 < 0;
						int num9 = num8 ^ 2;
						int num10 = num8 ^ obj9;
						int num11 = num9 & num10;
						bool flag9 = num11 < 0;
						bool flag10 = flag8 == flag9;
						object obj10 = !flag10;
						object obj3 = ~obj10;
						if (obj3 == null)
						{
							num2++;
						}
					}
					// not recovered: Method not found @27B03C4
					text3 = null;
					obj4 = 0;
					num7 = unchecked((nint)null);
					ex = (NullReferenceException)(&enumerator6);
					ex2 = (NullReferenceException)(&enumerator6);
					num = num2;
					goto IL_0338;
				}
			}
			goto IL_036d;
			IL_0338:
			bool flag11 = text3 == null;
			object obj11 = !flag11;
			num2 = num;
			if (obj11 == null)
			{
				goto IL_0368;
			}
			goto IL_0383;
			IL_036d:
			ex2 = new NullReferenceException();
			text3 = text;
			goto IL_0383;
			IL_0383:
			// not recovered: Method not found @186C100
			object obj12;
			OutOfMemoryException ex3;
			if (num7 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				text3 = (string)1;
				obj12 = obj4;
			}
			else
			{
				bool flag12 = num7 != 1;
				OutOfMemoryException ex4 = default;
				ex3 = ex4;
				if (flag12)
				{
					goto IL_0533;
				}
				// not recovered: Method not found @3AE3D70
				object obj13 = default;
				obj12 = obj13;
				// not recovered: Method not found @3AE3D80
				obj4 = obj13;
			}
			// not recovered: Method not found @27B03C4
			bool flag13 = obj12 == null;
			num7 = unchecked((nint)null);
			ex2 = ex;
			if (flag13)
			{
				goto IL_0338;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			ex3 = ex5;
			num7 = unchecked((nint)null);
			goto IL_0533;
			IL_0368:
			return num2;
		}
	}

	[Token(Token = "0x170000EA")]
	public bool _0024HjHnKL
	{
		[Token(Token = "0x6000645")]
		[Address(RVA = "0x1ADA6D0", Offset = "0x1AD66D0", Length = "0x14")]
		get
		{
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
				return true;
			}
			return _0024rBVOZE;
		}
	}

	[Token(Token = "0x170000EB")]
	public bool _0024OzKTqy
	{
		[Token(Token = "0x6000646")]
		[Address(RVA = "0x1ADA6E4", Offset = "0x1AD66E4", Length = "0x8")]
		get
		{
			return _0024oaMVOp(Badge.Mod);
		}
	}

	[Token(Token = "0x6000628")]
	[Address(RVA = "0x1AD12F4", Offset = "0x1ACD2F4", Length = "0x314")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD94E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		string key = _0024heeIMv._0024GSIWlx(455);
		int num = PlayerPrefs.GetInt(key, 0);
		if (num <= 1)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj5 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string text = _0024heeIMv._0024GSIWlx(456);
			// not recovered: Unmanaged memory load: [v105 @ X0_v41+18]
			if ((nint)0 != 0)
			{
				object obj7 = default;
				object obj6 = obj7 + 32;
				obj6 = text;
				// not recovered: Method not found @1833880
				string text2 = _0024heeIMv._0024GSIWlx(269);
				// not recovered: Unmanaged memory load: [v225 @ X21_v7-8]
				object obj8 = 0 & 0xFFFFFFFEL;
				if (obj8 != null)
				{
					object obj9 = obj7 + 40;
					obj9 = text2;
					// not recovered: Method not found @1833880
					string text3 = _0024heeIMv._0024GSIWlx(286);
					// not recovered: Unmanaged memory load: [v229 @ X21_v9-10]
					bool flag = (nint)0 < (nint)2;
					object obj10 = !flag;
					// not recovered: Unmanaged memory load: [v229 @ X21_v9-10]
					object obj11 = -2;
					bool flag2 = obj11 == null;
					object obj12 = ~obj10;
					object obj13 = obj12 | flag2;
					if (obj13 == null)
					{
						object obj14 = obj7 + 48;
						obj14 = text3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v328 @ X21_v11-18]
						if ((nint)0 < (nint)1)
						{
							goto IL_026f;
						}
						// not recovered: Unmanaged memory load: [v328 @ X21_v11-18]
						object obj15 = 0 & 0xFFFFFFFFL;
						object obj16 = obj7 + 32;
						object obj17 = 0;
						while (true)
						{
							bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
							object obj18 = !flag3;
							if (obj18 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v228 @ X22_v6+v230 @ X21_v14*8]
							PlayerPrefs.DeleteKey((string)0);
							// not recovered: Unmanaged memory load: [v105 @ X0_v41+18]
							obj15 = 0;
							obj17++;
							object obj19 = obj17;
							// not recovered: Unmanaged memory load: [v105 @ X0_v41+18]
							if ((nint)obj19 < 0)
							{
								continue;
							}
							goto IL_026f;
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			throw new NullReferenceException();
		}
		goto IL_0290;
		IL_026f:
		string key2 = _0024heeIMv._0024GSIWlx(455);
		PlayerPrefs.SetInt(key2, 2);
		goto IL_0290;
		IL_0290:
		// not recovered: Unmanaged memory load: [3CD4A78]
		object defaultValue = 0;
		string key3 = _0024heeIMv._0024GSIWlx(457);
		if (PlayerPrefs.HasKey(key3))
		{
			string key4 = _0024heeIMv._0024GSIWlx(456);
			PlayerPrefs.DeleteKey(key4);
			string key5 = _0024heeIMv._0024GSIWlx(457);
			PlayerPrefs.DeleteKey(key5);
		}
		string key6 = _0024heeIMv._0024GSIWlx(458);
		string text4 = PlayerPrefs.GetString(key6, (string)defaultValue);
		object obj20 = this + 144;
		obj20 = text4;
		// not recovered: Method not found @1833880
		object obj21 = obj20;
		// not recovered: Unmanaged memory load: [v207 @ X8_v11+10]
		if ((nint)0 == 10)
		{
			// not recovered: Unmanaged memory load: [3CD8A10]
			object obj22 = 0;
			object obj23 = default;
			Func<bool> func = new Func<bool>(this, (IntPtr)obj23);
			// not recovered: Unmanaged memory load: [3CDA408]
			obj23 = 0;
			// not recovered: Unmanaged memory load: [3CDA410]
			object obj24 = 0;
			// not recovered: Method not found @1FF09EC
			object obj25 = this + 152;
			object obj26 = default;
			obj25 = obj26;
			// not recovered: Method not found @1833880
		}
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CDA400]
		object obj27 = 0;
		// not recovered: Method not found @1E8AC94
	}

	[Token(Token = "0x6000629")]
	[Address(RVA = "0x1AD1608", Offset = "0x1ACD608", Length = "0xE0")]
	public static string _0024ticQTo()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_00db;
			}
			// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+90]
			if ((Handle)0 != null)
			{
				// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+90]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+90]
				if ((nint)0 == 0)
				{
					goto IL_00db;
				}
				object obj6 = obj5;
				// not recovered: Indirect jump: [v98 @ X8_v11+160] (should have been resolved before IL gen)
			}
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		return (string)0;
		IL_00db:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x1AD16E8", Offset = "0x1ACD6E8", Length = "0x490")]
	private void Update()
	{
		object obj = this + 152;
		bool flag = obj == null;
		bool flag2 = (byte)(int)obj != 0;
		if (!flag && ((Task)obj).IsCompleted)
		{
			bool isFaulted = ((Task)obj).IsFaulted;
			bool flag3 = !isFaulted;
			object obj2 = !flag3;
			if (obj2 == null && ((Task<bool>)obj).Result)
			{
				object obj3 = this + 136;
				obj3 = _0024UGkRVt;
				// not recovered: Method not found @1833880
				int num5 = 1;
			}
			obj = 0;
			// not recovered: Method not found @1833880
		}
		string _ = _0024ticQTo();
		_0024bBlagq._0024rBiAzq(_, _0024SJKeVH);
		_0024asCRaI._0024tcZfrI(_0024SJKeVH);
		_0024fEzwKg._0024YNpUEa();
		_0024RcjOSv._0024czhMSA();
		_0024lVcnGK._0024SxtuHV();
		bool flag4 = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
		nint num = 0;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [3CD7FB0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDA418]
			object obj5 = 0;
			_0024hOZaRG();
			_0024KjgAWu();
			Func<System.__Canon> _2 = new Func<System.__Canon>(this, (IntPtr)obj5);
			num = (nint)obj5;
			_0024PUFaqz._0024WVTKIC(_0024SJKeVH, (Func<string>)(object)_2);
			object obj6 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v335 @ X8_v16+98]
		object obj9 = 0;
		UnityEngine.Object obj10 = (UnityEngine.Object)obj9;
		float time = Time.time;
		if (!(time < _0024EtSKYp))
		{
			float time2 = Time.time;
			float num2 = time2 + 1f;
			_0024EtSKYp = num2;
			if ((bool)(UnityEngine.Object)obj9 && ((RoomManager)obj9)._0024WGppCI)
			{
				// not recovered: Unmanaged memory load: [v172 @ X20_v13 (UnityEngine.Object)+5C]
				bool flag5 = (nint)0 == 0;
				object obj11 = !flag5;
				if (obj11 == null)
				{
					bool flag6 = _0024SQNFQT._0024FWzkhM;
					bool flag7 = !flag6;
					object obj12 = !flag7;
					if (obj12 == null)
					{
						bool flag8 = _0024asCRaI._0024nSmJve(out var _3);
						bool flag9 = !flag8;
						object obj13 = !flag9;
						if (obj13 == null && !Shield._0024mjODaw(out _3))
						{
							goto IL_02f8;
						}
					}
					Smite._0024WbJoML();
				}
			}
		}
		goto IL_02f8;
		IL_02f8:
		bool flag10 = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
		object obj14 = !flag10;
		if (obj14 == null && !_0024rBVOZE)
		{
			return;
		}
		if (time < _0024EtSKYp)
		{
		}
		if ((bool)(UnityEngine.Object)obj9 && ((RoomManager)obj9)._0024yOjqiO)
		{
			float time3 = Time.time;
			if (!(time3 < _0024qxMTzV))
			{
				float time4 = Time.time;
				// not recovered: Unmanaged memory load: [3CD7950]
				object obj15 = 0;
				float num3 = time4 + 30f;
				_0024qxMTzV = num3;
				object obj16 = default;
				Action<int> _4 = new Action<int>(this, (IntPtr)obj16);
				// not recovered: Unmanaged memory load: [3CDA420]
				obj16 = 0;
				((RoomManager)obj9)._0024qOQtOr(_4);
				object obj6 = 0;
				num = 0;
			}
		}
		float time5 = Time.time;
		if (!(time5 < _0024vWXqhk))
		{
			_0024wvutya();
		}
		_0024JrBgCo();
		_0024XOtNck();
		string text = _0024fEzwKg._0024bIzplP();
		if (text != null)
		{
			object obj17 = this + 88;
			obj17 = text;
			// not recovered: Method not found @1833880
			float time6 = Time.time;
			float num4 = time6 + 6f;
		}
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x1AD3944", Offset = "0x1ACF944", Length = "0x258")]
	private void _0024JrBgCo()
	{
		// not recovered: Unmanaged memory load: [3CDA498]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		int num = _0024nlBMfZ;
		object obj4 = _0024VPdItf | Tab.Bans;
		if ((nint)obj4 == 3)
		{
			if ((int)(num & 0x80000000L) == 0)
			{
				goto IL_0113;
			}
			goto IL_01d8;
		}
		bool flag = _0024VPdItf != Tab.Look;
		object obj5 = 0;
		if (!flag)
		{
			int num2 = (int)(num & 0x80000000L);
			bool flag2 = num2 == 0;
			object obj6 = !flag2;
			obj5 = 0;
			if (obj6 == null)
			{
				goto IL_0113;
			}
		}
		goto IL_0306;
		IL_01d8:
		obj5 = 0;
		goto IL_0306;
		IL_0306:
		object obj7 = obj2 + 24;
		obj7 = obj5;
		// not recovered: Method not found @1833880
		object obj8 = this + 176;
		if ((string)obj7 != (string)obj8)
		{
			_0024SwSWaF = (string)obj7;
			// not recovered: Method not found @1833880
			object obj9 = this + 184;
			obj9 = 0;
			// not recovered: Method not found @1833880
			int num4 = 0;
		}
		if (obj7 == null)
		{
			return;
		}
		float time = Time.time;
		if (!(time < _0024JrMUOP))
		{
			float time2 = Time.time;
			float num3 = time2 + 12f;
			_0024JrMUOP = num3;
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v306 @ X8_v11+98]
			object obj12 = 0;
			if ((bool)(UnityEngine.Object)obj12)
			{
				// not recovered: Unmanaged memory load: [3CDA4A0]
				object obj13 = 0;
				object obj14 = default;
				Action<System.__Canon, int> _ = new Action<System.__Canon, int>(obj2, (IntPtr)obj14);
				// not recovered: Unmanaged memory load: [3CDA4A8]
				obj14 = 0;
				// not recovered: Unmanaged memory load: [v42 @ X0_v3 (System.Object)+18]
				((RoomManager)obj12)._0024WBvVNc((string)0, (Action<string, int>)_);
			}
		}
		return;
		IL_0113:
		System.__Canon _Canon = ((List<System.__Canon>)(object)Listed)[num];
		string text = _0024ticQTo();
		// not recovered: Unmanaged memory load: [v118 @ X0_v38 (System.__Canon)+18]
		bool flag3 = (string)0 != text;
		bool flag4 = !flag3;
		object obj15 = 0;
		obj5 = 0;
		if (!flag4)
		{
			System.__Canon _Canon2 = ((List<System.__Canon>)(object)Listed)[num];
			bool flag5 = _Canon2 == null;
			obj15 = 0;
			if (flag5)
			{
				goto IL_01d8;
			}
			// not recovered: Unmanaged memory load: [v245 @ X0_v43 (System.__Canon)+18]
			obj5 = 0;
			obj15 = 0;
		}
		goto IL_0306;
	}

	[Token(Token = "0x600062D")]
	[Address(RVA = "0x1AD3DF0", Offset = "0x1ACFDF0", Length = "0x208")]
	private unsafe string _0024ZQMdPg()
	{
		if (_0024SwSWaF != null)
		{
			string text = _0024gaLOuf;
			int _;
			if (_0024gaLOuf != null)
			{
				if (text._stringLength != 0)
				{
					if (_0024PrXNTc)
					{
						// not recovered: Unmanaged memory load: [3CD4B68]
						object obj = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						string text2 = _0024heeIMv._0024GSIWlx(462);
						string[] array = default;
						if (array != null)
						{
							if (array.Length != 0)
							{
								object obj2 = array + 32;
								obj2 = text2;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v194 @ X21_v6-8]
								object obj3 = 0 & 0xFFFFFFFEL;
								if (obj3 != null)
								{
									object obj4 = array + 40;
									obj4 = _0024gaLOuf;
									// not recovered: Method not found @1833880
									string text3 = _0024heeIMv._0024GSIWlx(463);
									// not recovered: Unmanaged memory load: [v214 @ X21_v8-10]
									bool flag = (nint)0 < (nint)2;
									object obj5 = !flag;
									// not recovered: Unmanaged memory load: [v214 @ X21_v8-10]
									object obj6 = -2;
									bool flag2 = obj6 == null;
									object obj7 = ~obj5;
									object obj8 = obj7 | flag2;
									if (obj8 == null)
									{
										object obj9 = array + 48;
										obj9 = text3;
										// not recovered: Method not found @1833880
										int num = this + 192;
										string text4 = ((int*)num)->ToString();
										// not recovered: Unmanaged memory load: [v215 @ X21_v10-18]
										object obj10 = 0 & 0xFFFFFFFCL;
										if (obj10 != null)
										{
											object obj11 = array + 56;
											obj11 = text4;
											// not recovered: Method not found @1833880
											string text5 = _0024heeIMv._0024GSIWlx(464);
											// not recovered: Unmanaged memory load: [v227 @ X19_v7-20]
											bool flag3 = (nint)0 < (nint)4;
											object obj12 = !flag3;
											// not recovered: Unmanaged memory load: [v227 @ X19_v7-20]
											object obj13 = -4;
											bool flag4 = obj13 == null;
											object obj14 = ~obj12;
											object obj15 = obj14 | flag4;
											if (obj15 == null)
											{
												object obj16 = array + 64;
												obj16 = text5;
												// not recovered: Method not found @1833880
												return string.Concat(array);
											}
										}
									}
								}
							}
							IndexOutOfRangeException ex = new IndexOutOfRangeException();
						}
						return (string)(object)new NullReferenceException();
					}
					_ = 461;
				}
				else
				{
					_ = 460;
				}
			}
			else
			{
				_ = 459;
			}
			return _0024heeIMv._0024GSIWlx(_);
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		return (string)0;
	}

	[Token(Token = "0x600062E")]
	[Address(RVA = "0x1AD3FF8", Offset = "0x1ACFFF8", Length = "0x1D8")]
	private void _0024cOKDlY(_0024HMoClb _1)
	{
		if (_1._0024QTYMNT == null)
		{
			goto IL_01bb;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X8_v14+98]
		object obj3 = 0;
		string text = _0024ticQTo();
		int _2;
		string text5;
		int _3;
		object obj4;
		if (_1._0024QTYMNT == text)
		{
			obj4 = 0;
			_2 = 466;
		}
		else
		{
			bool flag = _1._0024QTYMNT != _0024SwSWaF;
			bool flag2 = !flag;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				string text2 = _0024gaLOuf;
				if (_0024gaLOuf != null)
				{
					if (text2._stringLength == 0)
					{
						goto IL_01bb;
					}
					if (_0024PrXNTc)
					{
						string text3 = _0024heeIMv._0024GSIWlx(469);
						string text4 = text3 + _0024gaLOuf;
						object obj6 = this + 88;
						obj6 = text4;
						// not recovered: Method not found @1833880
						((RoomManager)obj3)._0024NJZMZt(_0024gaLOuf);
						return;
					}
					text5 = _1._0024yJzsMi;
					_3 = 468;
					goto IL_024c;
				}
			}
			obj4 = 0;
			_2 = 467;
		}
		string text6 = _0024heeIMv._0024GSIWlx(_2);
		goto IL_01f7;
		IL_01f7:
		object obj7 = this + 88;
		obj7 = text6;
		// not recovered: Method not found @1833880
		return;
		IL_01bb:
		text5 = _1._0024yJzsMi;
		_3 = 465;
		goto IL_024c;
		IL_024c:
		string text7 = _0024heeIMv._0024GSIWlx(_3);
		text6 = text5 + text7;
		obj4 = 0;
		goto IL_01f7;
	}

	[Token(Token = "0x600062F")]
	[Address(RVA = "0x1AD372C", Offset = "0x1ACF72C", Length = "0x218")]
	private void _0024wvutya()
	{
		float time = Time.time;
		List<_0024HMoClb> list = _0024yUhhkf;
		float num = time + 0.5f;
		_0024vWXqhk = num;
		bool flag = _0024yUhhkf == null;
		IntPtr intPtr = default;
		System.__Canon _Canon = (System.__Canon)(nint)intPtr;
		if (!flag)
		{
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			bool flag2 = list._size < 1;
			_Canon = (System.__Canon)(nint)intPtr;
			if (!flag2)
			{
				Array.Clear(list._items, 0, list._size);
				object obj = 0;
				_Canon = null;
			}
			if (_0024VPdItf <= Tab.Reports)
			{
				if (_0024VPdItf != Tab.Players)
				{
					if (_0024VPdItf != Tab.Reports)
					{
						goto IL_0143;
					}
					_0024DVzPGb();
				}
				else
				{
					_0024uvolEK();
				}
			}
			else if (_0024VPdItf != Tab.Bans)
			{
				if (_0024VPdItf != Tab.Look)
				{
					goto IL_0143;
				}
				_0024wYEiea();
			}
			else
			{
				_0024QdOnAW();
			}
			goto IL_0164;
		}
		goto IL_054d;
		IL_054d:
		throw new NullReferenceException();
		IL_0143:
		_0024kvODVT();
		goto IL_0164;
		IL_0164:
		int num2 = _0024lcpame;
		int num3 = num2 - 1;
		List<_0024HMoClb> listed = Listed;
		object obj2 = _0024annIjO - num3;
		bool flag3 = (nint)obj2 < 0;
		int num4 = _0024annIjO ^ num3;
		int num5 = _0024annIjO ^ obj2;
		int num6 = num4 & num5;
		bool flag4 = num6 < 0;
		bool flag5 = flag3 == flag4;
		object obj3 = !flag5;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
			num3 = _0024annIjO;
		}
		bool flag6 = _0024annIjO < 0;
		int num7 = _0024annIjO ^ _0024annIjO;
		int num8 = _0024annIjO & num7;
		bool flag7 = num8 < 0;
		bool flag8 = flag6 == flag7;
		object obj5 = !flag8;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num3 = 0;
		}
		_0024annIjO = num3;
		if (Listed != null)
		{
			int version2 = listed._version + 1;
			listed._size = 0;
			listed._version = version2;
			if (listed._size >= 1)
			{
				Array.Clear(listed._items, 0, listed._size);
				object obj = 0;
				_Canon = null;
			}
			int num9 = _0024TuhcKq;
			List<_0024HMoClb> list2 = _0024yUhhkf;
			if (_0024yUhhkf != null)
			{
				int num10 = num9 * _0024annIjO;
				System.__Canon _Canon2 = _Canon;
				while (true)
				{
					bool flag9 = num10 >= list2._size;
					_Canon = _Canon2;
					if (!flag9)
					{
						List<_0024HMoClb> listed2 = Listed;
						bool flag10 = Listed == null;
						_Canon = _Canon2;
						if (flag10)
						{
							break;
						}
						int num11 = _0024TuhcKq;
						bool flag11 = listed2._size >= num11;
						_Canon = _Canon2;
						if (!flag11)
						{
							bool flag12 = _0024yUhhkf == null;
							_Canon = _Canon2;
							if (flag12)
							{
								break;
							}
							List<System.__Canon> listed3 = (List<System.__Canon>)(object)Listed;
							System.__Canon _Canon3 = ((List<System.__Canon>)(object)_0024yUhhkf)[num10];
							bool flag13 = Listed == null;
							_Canon = (System.__Canon)num10;
							if (flag13)
							{
								break;
							}
							System.__Canon[] items = listed3._items;
							int version3 = listed3._version + 1;
							listed3._version = version3;
							bool flag14 = listed3._items == null;
							_Canon = (System.__Canon)num10;
							if (flag14)
							{
								break;
							}
							bool flag15 = listed3._size < items.Length;
							object obj7 = !flag15;
							if (obj7 == null)
							{
								int size = listed3._size + 1;
								listed3._size = size;
								bool flag16 = listed3._size < items.Length;
								object obj8 = !flag16;
								if (obj8 != null)
								{
									throw new IndexOutOfRangeException();
								}
								object obj9 = listed3._items + listed3._size;
								object obj10 = obj9 + 32;
								obj10 = _Canon3;
								// not recovered: Method not found @1833880
							}
							else
							{
								((List<System.__Canon>)(object)Listed).AddWithResize(_Canon3);
								num9 = (int)Listed;
							}
							list2 = _0024yUhhkf;
							num10++;
							bool flag17 = _0024yUhhkf == null;
							object obj11 = !flag17;
							_Canon = _Canon3;
							_Canon2 = _Canon3;
							if (obj11 == null)
							{
								break;
							}
							continue;
						}
					}
					if (_0024EiVgFn != 0)
					{
						int num12 = _0024nlBMfZ;
						if ((int)(num12 & 0x80000000L) != 0)
						{
							_0024EiVgFn = 0uL;
						}
					}
					return;
				}
			}
		}
		goto IL_054d;
	}

	[Token(Token = "0x6000630")]
	[Address(RVA = "0x1AD6FC8", Offset = "0x1AD2FC8", Length = "0x290")]
	private _0024HMoClb _0024PbQjsq(string _1, ulong _2, string _3, string _4)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CDA518]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X0_v6+98]
		object obj4 = 0;
		_0024HMoClb obj5 = new _0024HMoClb();
		if (obj5 != null)
		{
			object obj6 = obj5 + 24;
			obj6 = _1;
			// not recovered: Method not found @1833880
			object obj7 = obj5 + 32;
			obj7 = _3;
			// not recovered: Method not found @1833880
			Badge badge = _0024bBlagq._0024DxAjez(_1);
			ulong _5 = default;
			string text = ((badge != Badge.Owner) ? _0024CCyOOM._0024OlOFte(_5) : _0024CCyOOM._0024NTIZfM(_1));
			object obj8 = obj5 + 40;
			obj8 = text;
			// not recovered: Method not found @1833880
			object obj9 = obj5 + 48;
			obj9 = _4;
			// not recovered: Method not found @1833880
			bool flag = (UnityEngine.Object)obj4;
			bool flag2 = _1 == null;
			bool flag3 = false;
			if (!flag2)
			{
				bool flag4 = !flag;
				flag3 = false;
				if (!flag4)
				{
					if (obj4 == null)
					{
						goto IL_0300;
					}
					RemotePlayer remotePlayer = ((PlayerNetwork)obj4)._0024AynqvE(_1);
					flag3 = remotePlayer;
				}
			}
			obj5._0024GsHclK = flag3;
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024yUhhkf;
			if (_0024yUhhkf != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag5 = list._size < items.Length;
					object obj10 = !flag5;
					if (obj10 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag6 = list._size < items.Length;
						object obj11 = !flag6;
						if (obj11 != null)
						{
							goto IL_030e;
						}
						object obj12 = list._items + list._size;
						object obj13 = obj12 + 32;
						obj13 = obj5;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)_0024yUhhkf).AddWithResize((System.__Canon)(object)obj5);
					}
					return obj5;
				}
			}
		}
		goto IL_0300;
		IL_0300:
		NullReferenceException ex = new NullReferenceException();
		goto IL_030e;
		IL_030e:
		return (_0024HMoClb)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000631")]
	[Address(RVA = "0x1AD41D0", Offset = "0x1AD01D0", Length = "0x6E4")]
	private unsafe void _0024uvolEK()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v91 @ X0_v6+98]
		object obj3 = 0;
		bool flag4 = default;
		string text;
		if ((bool)(UnityEngine.Object)obj3)
		{
			bool flag = obj3 == null;
			text = null;
			if (!flag)
			{
				IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)obj3)._0024IVYkWz;
				bool flag2 = enumerable == null;
				text = null;
				if (!flag2)
				{
					nint num = (nint)enumerable;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v334 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v334 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0175;
					}
					// not recovered: Unmanaged memory load: [v334 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
					object obj6 = (nint)0 + (nint)8;
					bool flag3 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v472 @ X10_v40-8]
						object obj7 = 0 - obj4;
						// not recovered: Unmanaged memory load: [v472 @ X10_v40-8]
						if (0 == (nint)obj4)
						{
							break;
						}
						obj5--;
						obj7 = obj5 - 1;
						bool flag5 = obj7 == null;
						obj4 = obj6 + 16;
						flag4 = (nint)obj5 != 1;
						flag3 = flag4;
						obj6 = obj4;
						if (flag4)
						{
							continue;
						}
						goto IL_0175;
					}
					object obj8 = num + obj6;
					object obj9 = obj8 + 304;
					flag4 = flag3;
					obj4 = obj6;
					goto IL_0b03;
				}
			}
			goto IL_0a2a;
		}
		object obj10 = 0;
		string text2 = null;
		goto IL_0705;
		IL_0a6d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a7b;
		IL_0a38:
		NullReferenceException ex2 = new NullReferenceException();
		string text4 = default;
		string text3 = text4;
		string text6 = default;
		string text5 = text6;
		ulong num3 = default;
		ulong num2 = num3;
		goto IL_0a5e;
		IL_0a7b:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		OutOfMemoryException ex4 = ex3;
		goto IL_0d2c;
		IL_0a2a:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0a38;
		IL_0d2c:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0a5e:
		// not recovered: Method not found @186C100
		goto IL_0a6d;
		IL_0d3b:
		NullReferenceException ex6;
		bool flag6 = ex6 == null;
		object obj11 = !flag6;
		object obj12 = default;
		NullReferenceException ex7 = (NullReferenceException)(&obj12);
		text3 = text4;
		text5 = text6;
		num2 = num3;
		object obj13 = default;
		if (obj11 == null)
		{
			bool flag7 = obj13 == null;
			object obj14 = !flag7;
			ex7 = (NullReferenceException)(&obj12);
			text2 = text;
			ex7 = (NullReferenceException)(&obj12);
			text3 = text4;
			text5 = text6;
			num2 = num3;
			ex2 = ex6;
			if (obj14 == null)
			{
				goto IL_0705;
			}
			goto IL_0a5e;
		}
		goto IL_0a7b;
		IL_0705:
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj15 = 0;
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v328 @ X0_v28+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v227 @ X8_v16+68]
		bool flag8 = (nint)0 == 0;
		text = text2;
		if (flag8)
		{
			goto IL_0a2a;
		}
		// not recovered: Unmanaged memory load: [v227 @ X8_v16+68]
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
		object obj18 = 0;
		object obj19 = 0;
		List<System.__Canon>.Enumerator enumerator2 = default;
		List<System.__Canon>.Enumerator enumerator4 = default;
		List<System.__Canon>.Enumerator enumerator3;
		while (enumerator2.MoveNext())
		{
			if ((bool)(UnityEngine.Object)obj3)
			{
				if (obj13 != null)
				{
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+10]
						RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE((string)0);
						bool flag9 = remotePlayer;
						bool flag10 = !flag9;
						object obj20 = !flag10;
						num3 = 0uL;
						if (obj20 != null)
						{
							continue;
						}
						num3 = 0uL;
						goto IL_0868;
					}
				}
				else
				{
					NullReferenceException ex8 = new NullReferenceException();
				}
				NullReferenceException ex9 = new NullReferenceException();
				enumerator3 = enumerator4;
				ex7 = (NullReferenceException)(&enumerator2);
				text = null;
				goto IL_0a2a;
			}
			bool flag11 = obj13 == null;
			enumerator3 = enumerator4;
			ex7 = (NullReferenceException)(&enumerator2);
			text3 = text4;
			text5 = text6;
			num2 = num3;
			text = null;
			if (!flag11)
			{
				goto IL_0868;
			}
			goto IL_0a6d;
			IL_0868:
			bool flag12 = obj18 == null;
			object obj21 = !flag12;
			if (obj21 == null)
			{
				obj18 = 1;
			}
			// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+10]
			bool flag13 = _0024asCRaI._0024VcNCjz((string)0);
			bool flag14 = obj10 == null;
			object obj22 = !flag14;
			if (obj22 == null)
			{
				obj10 = 1;
			}
			// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+10]
			ulong num4 = _0024CCyOOM._0024qMpZIU((string)0);
			string text7;
			if (flag13)
			{
				bool flag15 = obj19 == null;
				object obj23 = !flag15;
				if (obj23 == null)
				{
					obj19 = 1;
				}
				text7 = _0024heeIMv._0024GSIWlx(471);
				text = null;
			}
			else
			{
				bool flag16 = obj19 == null;
				object obj24 = !flag16;
				if (obj24 == null)
				{
					obj19 = 1;
				}
				text7 = _0024heeIMv._0024GSIWlx(470);
				text = null;
			}
			bool flag17 = (object)this == null;
			enumerator3 = enumerator4;
			ex7 = (NullReferenceException)(&enumerator2);
			text6 = text7;
			if (!flag17)
			{
				// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+10]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+18]
				_0024HMoClb obj25 = _0024PbQjsq((string)num5, num4, (string)0, text7);
				// not recovered: Unmanaged memory load: [v155 @ stack_-88_v7+18]
				text4 = (string)0;
				text6 = text7;
				num3 = num4;
				continue;
			}
			goto IL_0a38;
		}
		// not recovered: Method not found @277284C
		enumerator3 = enumerator4;
		ex7 = (NullReferenceException)(&enumerator2);
		text3 = text4;
		text5 = text6;
		num2 = num3;
		text = null;
		ex2 = (NullReferenceException)(&enumerator2);
		goto IL_0a5e;
		IL_0175:
		// not recovered: Method not found @186D9C8
		num3 = 0uL;
		goto IL_0b03;
		IL_0b03:
		// not recovered: Unmanaged memory load: [v552 @ X0_v74+8]
		text = (string)0;
		// not recovered: Indirect call: [v552 @ X0_v74] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj27 = 0;
		object obj28 = 0;
		obj10 = 0;
		object obj29 = default;
		UnityEngine.Object obj35 = default;
		object obj40 = default;
		object obj52 = default;
		while (true)
		{
			object obj4;
			if (obj29 != null)
			{
				object obj30 = obj29;
				// not recovered: Unmanaged memory load: [v622 @ X8_v49+126]
				object obj31 = 0;
				// not recovered: Unmanaged memory load: [v622 @ X8_v49+126]
				if ((nint)0 == 0)
				{
					goto IL_02a0;
				}
				// not recovered: Unmanaged memory load: [v622 @ X8_v49+90]
				object obj32 = (nint)0 + (nint)8;
				bool flag18 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v778 @ X10_v35-8]
					object obj7 = 0 - obj26;
					// not recovered: Unmanaged memory load: [v778 @ X10_v35-8]
					if (0 == (nint)obj26)
					{
						break;
					}
					obj31--;
					obj7 = obj31 - 1;
					bool flag5 = obj7 == null;
					obj4 = obj32 + 16;
					flag4 = (nint)obj31 != 1;
					flag18 = flag4;
					obj32 = obj4;
					if (flag4)
					{
						continue;
					}
					goto IL_02a0;
				}
				object obj33 = obj30 + obj32;
				object obj34 = obj33 + 304;
				flag4 = flag18;
				obj4 = obj32;
				goto IL_0b95;
			}
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_04d0;
			IL_0da7:
			// not recovered: Unmanaged memory load: [v1085 @ X0_v81+8]
			text = (string)0;
			// not recovered: Indirect call: [v1085 @ X0_v81] (should have been resolved before IL gen)
			goto IL_0d3b;
			IL_03d5:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_0c28;
			IL_0c28:
			// not recovered: Indirect call: [v1076 @ X0_v101] (should have been resolved before IL gen)
			bool flag19 = obj35;
			bool flag20 = !flag19;
			text = null;
			if (flag20)
			{
				continue;
			}
			bool flag21 = (object)obj35 == null;
			text = null;
			if (!flag21)
			{
				bool flag22 = obj28 == null;
				object obj36 = !flag22;
				if (obj36 == null)
				{
					obj28 = 1;
				}
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+20]
				Badge _ = _0024bBlagq._0024YSajSS((string)0);
				bool flag23 = obj10 == null;
				object obj37 = !flag23;
				if (obj37 == null)
				{
					obj10 = 1;
				}
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+20]
				ulong num6 = _0024CCyOOM._0024qMpZIU((string)0);
				string text8 = _0024bBlagq._0024OpCBuu(_);
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+20]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+28]
				_0024HMoClb obj38 = _0024PbQjsq((string)num7, num6, (string)0, text8);
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+28]
				text4 = (string)0;
				text6 = text8;
				num3 = num6;
				// not recovered: Unmanaged memory load: [v1080 @ X0_v103 (UnityEngine.Object)+20]
				text = (string)0;
				continue;
			}
			goto IL_04de;
			IL_066d:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_0da7;
			IL_02a0:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_0b95;
			IL_0b95:
			// not recovered: Unmanaged memory load: [v853 @ X0_v98+8]
			text = (string)0;
			// not recovered: Indirect call: [v853 @ X0_v98] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			bool flag24 = obj39 == null;
			ex6 = null;
			obj13 = 0;
			if (flag24)
			{
				goto IL_059c;
			}
			if (obj29 == null)
			{
				goto IL_04d0;
			}
			object obj41 = obj29;
			// not recovered: Unmanaged memory load: [v913 @ X8_v52+126]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v913 @ X8_v52+126]
			if ((nint)0 == 0)
			{
				goto IL_03d5;
			}
			// not recovered: Unmanaged memory load: [v913 @ X8_v52+90]
			object obj43 = (nint)0 + (nint)8;
			bool flag25 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1037 @ X10_v30-8]
				object obj7 = 0 - obj27;
				// not recovered: Unmanaged memory load: [v1037 @ X10_v30-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				obj42--;
				obj7 = obj42 - 1;
				bool flag5 = obj7 == null;
				obj4 = obj43 + 16;
				flag4 = (nint)obj42 != 1;
				flag25 = flag4;
				obj43 = obj4;
				if (flag4)
				{
					continue;
				}
				goto IL_03d5;
			}
			object obj44 = obj41 + obj43;
			object obj45 = obj44 + 304;
			flag4 = flag25;
			obj4 = obj43;
			goto IL_0c28;
			IL_04d0:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_04de;
			IL_059c:
			NullReferenceException ex12 = (NullReferenceException)(&obj12);
			nint num8 = (nint)ex12;
			if (ex12 == null)
			{
				goto IL_0d3b;
			}
			object obj46 = num8;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj47 = 0;
			// not recovered: Unmanaged memory load: [v918 @ X8_v41+126]
			object obj48 = 0;
			// not recovered: Unmanaged memory load: [v918 @ X8_v41+126]
			if ((nint)0 == 0)
			{
				goto IL_066d;
			}
			// not recovered: Unmanaged memory load: [v918 @ X8_v41+90]
			object obj49 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1058 @ X10_v21-8]
				if (0 == (nint)obj47)
				{
					break;
				}
				obj48--;
				obj49 += 16;
				if ((nint)obj48 != 1)
				{
					continue;
				}
				goto IL_066d;
			}
			object obj50 = obj46 + obj49;
			object obj51 = obj50 + 304;
			goto IL_0da7;
			IL_04de:
			NullReferenceException ex13 = new NullReferenceException();
			if ((nint)text == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex6 = null;
				obj13 = 1;
				obj10 = 0;
			}
			else
			{
				bool flag26 = (nint)text != 1;
				ex7 = (NullReferenceException)(&obj12);
				ex4 = (OutOfMemoryException)(object)ex13;
				text3 = text4;
				text5 = text6;
				num2 = num3;
				if (flag26)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex6 = (NullReferenceException)obj52;
				obj13 = 0;
				obj10 = 0;
			}
			goto IL_059c;
		}
		goto IL_0d2c;
	}

	[Token(Token = "0x6000632")]
	[Address(RVA = "0x1AD48B4", Offset = "0x1AD08B4", Length = "0x938")]
	private unsafe void _0024DVzPGb()
	{
		// not recovered: Unmanaged memory load: [3CDA288]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA4C0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA4D0]
		string text = (string)0;
		_0024lPEDlQ._0024WdmTvR();
		List<_0024lPEDlQ.Case> list = _0024lPEDlQ._0024RNniif;
		List<System.__Canon> list2 = new List<System.__Canon>((IEnumerable<System.__Canon>)list);
		nint num = (nint)obj2;
		nint num2 = (nint)text;
		// not recovered: Unmanaged memory load: [v107 @ X0_v10 (Il2CppClass<System.String>)+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v109 @ X8_v8+8]
		Comparison<System.__Canon> comparison = (Comparison<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v109 @ X8_v8+8]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		IEnumerable<System.__Canon> enumerable = (IEnumerable<System.__Canon>)list;
		NullReferenceException ex;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CDA4B0]
			object obj5 = 0;
			obj2 = obj3;
			object obj6 = default;
			Comparison<System.__Canon> comparison2 = new Comparison<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CDA4C8]
			obj6 = 0;
			num = (nint)obj6;
			nint num3 = (nint)text;
			// not recovered: Unmanaged memory load: [v269 @ X8_v79 (Il2CppClass<System.String>)+98]
			ex = (NullReferenceException)0;
			// not recovered: Unmanaged memory load: [v269 @ X8_v79 (Il2CppClass<System.String>)+98]
			object obj7 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			string text2 = null;
			enumerable = (IEnumerable<System.__Canon>)(object)comparison2;
			comparison = comparison2;
		}
		bool flag2 = list2 == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		int num4 = 0;
		NullReferenceException ex3 = default;
		NullReferenceException ex2 = ex3;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		if (flag2)
		{
			goto IL_0b7f;
		}
		// not recovered: Unmanaged memory load: [3CDA4B8]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj9 = 0;
		num = (nint)obj8;
		list2.Sort(comparison);
		List<System.__Canon>.Enumerator enumerator3 = list2.GetEnumerator();
		num4 = 0;
		object obj10 = 0;
		object obj11 = 0;
		object obj12 = 0;
		Comparison<System.__Canon> comparison3 = default;
		object obj43 = default;
		List<System.__Canon>.Enumerator enumerator5 = default;
		NullReferenceException ex7 = default;
		List<System.__Canon>.Enumerator enumerator4;
		while (enumerator2.MoveNext())
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag3 = ex3 == null;
			string text3 = (string)7;
			if (flag3)
			{
				goto IL_0ad7;
			}
			// not recovered: Unmanaged memory load: [3CD8318]
			object obj13 = 0;
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v538 @ X8_v50+98]
			object obj15 = 0;
			obj2 = obj15;
			int num5 = ((_0024lPEDlQ.Case)(object)ex3).Reason;
			bool flag4 = obj15 == null;
			text3 = null;
			comparison = comparison3;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v917 @ X22_v25 (System.Object)+18]
				bool flag5 = (nint)num5 < (nint)0;
				object obj16 = !flag5;
				text3 = null;
				if (obj16 == null)
				{
					bool flag6 = comparison3 == null;
					text3 = null;
					if (flag6)
					{
						goto IL_0ac9;
					}
					bool flag7 = ((Delegate)comparison3).invoke_impl == (IntPtr)0;
					text3 = null;
					if (!flag7)
					{
						object obj17 = obj15 + num5;
						object obj18 = comparison3 + 32;
						// not recovered: Unmanaged memory load: [v861 @ X8_v56+20]
						obj18 = 0;
						// not recovered: Method not found @1833880
						bool flag8 = obj12 == null;
						object obj19 = !flag8;
						if (obj19 == null)
						{
							obj12 = 1;
						}
						string text4 = _0024heeIMv._0024GSIWlx(472);
						object obj20 = (nint)((Delegate)comparison3).invoke_impl & 0xFFFFFFFEL;
						bool flag9 = obj20 == null;
						text3 = text4;
						comparison = comparison3;
						if (flag9)
						{
							goto IL_0af3;
						}
						object obj21 = comparison3 + 40;
						obj21 = text4;
						// not recovered: Method not found @1833880
						if (((_0024lPEDlQ.Case)(object)ex3).Proven)
						{
							string text5 = _0024heeIMv._0024GSIWlx(474);
							text3 = text5;
						}
						else
						{
							string text6 = _0024heeIMv._0024GSIWlx(473);
							text3 = text6;
						}
						bool flag10 = (nint)((Delegate)comparison3).invoke_impl < 2;
						object obj22 = !flag10;
						object obj23 = (nint)((Delegate)comparison3).invoke_impl - 2;
						bool flag11 = obj23 == null;
						object obj24 = ~obj22;
						object obj25 = obj24 | flag11;
						if (obj25 == null)
						{
							object obj26 = comparison3 + 48;
							obj26 = text3;
							// not recovered: Method not found @1833880
							string text7 = _0024heeIMv._0024GSIWlx(464);
							object obj27 = (nint)((Delegate)comparison3).invoke_impl & 0xFFFFFFFCL;
							bool flag12 = obj27 == null;
							text3 = text7;
							comparison = comparison3;
							if (flag12)
							{
								goto IL_0b01;
							}
							object obj28 = comparison3 + 56;
							obj28 = text7;
							// not recovered: Method not found @1833880
							if (((_0024lPEDlQ.Case)(object)ex3).Solid)
							{
								string text8 = _0024heeIMv._0024GSIWlx(476);
								text3 = text8;
							}
							else
							{
								string text9 = _0024heeIMv._0024GSIWlx(475);
								text3 = text9;
							}
							bool flag13 = (nint)((Delegate)comparison3).invoke_impl < 5;
							object obj29 = !flag13;
							object obj30 = ~obj29;
							if (obj30 == null)
							{
								object obj31 = comparison3 + 64;
								obj31 = text3;
								// not recovered: Method not found @1833880
								if (((_0024lPEDlQ.Case)(object)ex3).People != 0)
								{
									int num6 = ((_0024lPEDlQ.Case)(object)ex3).People;
									string text10 = num4.ToString();
									int num7 = ((_0024lPEDlQ.Case)(object)ex3).People;
									string text12;
									if (num7 == 1)
									{
										string text11 = _0024heeIMv._0024GSIWlx(478);
										text12 = text11;
									}
									else
									{
										string text13 = _0024heeIMv._0024GSIWlx(477);
										text12 = text13;
									}
									string text14 = text10 + text12;
									num4 = num6;
									obj2 = text10;
									text3 = text14;
									num = 0;
								}
								else
								{
									string text15 = _0024heeIMv._0024GSIWlx(479);
									text3 = text15;
								}
								bool flag14 = (nint)((Delegate)comparison3).invoke_impl < 6;
								object obj32 = !flag14;
								object obj33 = ~obj32;
								if (obj33 == null)
								{
									object obj34 = comparison3 + 72;
									obj34 = text3;
									// not recovered: Method not found @1833880
									string text16 = _0024heeIMv._0024GSIWlx(310);
									bool flag15 = (nint)((Delegate)comparison3).invoke_impl < 6;
									object obj35 = !flag15;
									object obj36 = (nint)((Delegate)comparison3).invoke_impl - 6;
									bool flag16 = obj36 == null;
									object obj37 = ~obj35;
									object obj38 = obj37 | flag16;
									enumerable = (IEnumerable<System.__Canon>)(object)text16;
									comparison = comparison3;
									if (obj38 == null)
									{
										object obj39 = comparison3 + 80;
										obj39 = text16;
										// not recovered: Method not found @1833880
										string text17 = string.Concat((string[])(object)comparison3);
										obj2 = ((_0024lPEDlQ.Case)(object)ex3).target;
										bool flag17 = obj11 == null;
										object obj40 = !flag17;
										if (obj40 == null)
										{
											obj11 = 1;
										}
										ulong num8 = _0024CCyOOM._0024qMpZIU((string)obj2);
										string _ = ((_0024lPEDlQ.Case)(object)ex3).name;
										bool flag18 = obj10 == null;
										object obj41 = !flag18;
										if (obj41 == null)
										{
											obj10 = 1;
										}
										bool flag19 = _0024asCRaI._0024VcNCjz(((_0024lPEDlQ.Case)(object)ex3).target);
										bool flag20 = !flag19;
										text3 = null;
										comparison = (Comparison<System.__Canon>)(object)text17;
										if (!flag20)
										{
											string text18 = _0024heeIMv._0024GSIWlx(480);
											string text19 = text18 + text17;
											text3 = text17;
											num = 0;
											comparison = (Comparison<System.__Canon>)(object)text19;
										}
										bool flag21 = (object)this == null;
										text = (string)num8;
										if (flag21)
										{
											goto IL_0b0f;
										}
										_0024HMoClb obj42 = _0024PbQjsq((string)obj2, num8, _, (string)(object)comparison);
										string text20 = _0024heeIMv._0024GSIWlx(481);
										string text21 = _0024lPEDlQ._0024BJOAFD(((_0024lPEDlQ.Case)(object)ex3).last);
										string text22 = _0024heeIMv._0024GSIWlx(482);
										string text23;
										if (string.IsNullOrEmpty(((_0024lPEDlQ.Case)(object)ex3).version))
										{
											text23 = _0024heeIMv._0024GSIWlx(484);
										}
										else
										{
											string text24 = _0024heeIMv._0024GSIWlx(483);
											text23 = text24 + ((_0024lPEDlQ.Case)(object)ex3).version;
										}
										string text25 = text20 + text21 + text22 + text23;
										bool flag22 = obj42 == null;
										string text26 = null;
										text = text21;
										_ = text22;
										string text2 = text23;
										obj2 = text20;
										text3 = text25;
										num = (nint)text22;
										comparison = (Comparison<System.__Canon>)(object)obj42;
										if (!flag22)
										{
											comparison = (Comparison<System.__Canon>)(obj42 + 56);
											comparison = (Comparison<System.__Canon>)(object)text25;
											// not recovered: Method not found @1833880
											text26 = null;
											text = text21;
											_ = text22;
											text2 = text23;
											obj2 = text20;
											num = (nint)text22;
											continue;
										}
										goto IL_0b1d;
									}
									goto IL_0b33;
								}
							}
						}
						IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
					}
				}
				IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
				goto IL_0ac9;
			}
			goto IL_0ae5;
			IL_0b33:
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex2 = null;
			obj43 = 0;
			enumerator4 = enumerator5;
			ex7 = (NullReferenceException)(&enumerator2);
			ex = (NullReferenceException)(&enumerator2);
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0b7f;
			IL_0af3:
			IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
			goto IL_0b01;
			IL_0b0f:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0b1d;
			IL_0ae5:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0af3;
			IL_0ac9:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0ad7;
			IL_0b01:
			IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
			goto IL_0b0f;
			IL_0b1d:
			NullReferenceException ex14 = new NullReferenceException();
			enumerable = (IEnumerable<System.__Canon>)(object)text3;
			goto IL_0b33;
			IL_0ad7:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0ae5;
		}
		// not recovered: Method not found @277284C
		enumerator = (List<System.__Canon>.Enumerator)0;
		ex2 = null;
		obj43 = 0;
		enumerator2 = enumerator5;
		enumerator4 = enumerator5;
		ex7 = (NullReferenceException)(&enumerator2);
		ex = null;
		enumerable = null;
		NullReferenceException ex16 = (NullReferenceException)(&enumerator2);
		goto IL_0b8d;
		IL_0b7f:
		ex16 = new NullReferenceException();
		goto IL_0b8d;
		IL_0b8d:
		object obj45 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			NullReferenceException ex17 = new NullReferenceException();
			object obj44;
			NullReferenceException ex18;
			if ((nint)enumerable == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex2 = (NullReferenceException)1;
				obj44 = obj43;
			}
			else
			{
				bool flag23 = (nint)enumerable != 1;
				ex18 = ex17;
				if (flag23)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj44 = obj45;
				// not recovered: Method not found @3AE3D80
				obj43 = obj45;
			}
			// not recovered: Method not found @277284C
			bool flag24 = obj44 == null;
			enumerable = null;
			ex16 = ex7;
			if (flag24)
			{
				bool flag25 = ex2 == null;
				object obj46 = !flag25;
				if (obj46 == null)
				{
					return;
				}
				continue;
			}
			OutOfMemoryException ex19 = new OutOfMemoryException();
			enumerable = null;
			ex18 = (NullReferenceException)(object)ex19;
			break;
		}
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000633")]
	[Address(RVA = "0x1AD51EC", Offset = "0x1AD11EC", Length = "0x2B8")]
	private unsafe void _0024QdOnAW()
	{
		_0024asCRaI._0024EpqyIR(_0024UPDycz);
		bool flag = _0024UPDycz == null;
		List<_0024asCRaI._0024ByQdil> list2 = default;
		List<_0024asCRaI._0024ByQdil> list = list2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj = 0;
		ulong num = 66646016uL;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj8 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		List<System.__Canon>.Enumerator enumerator4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj2 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024UPDycz).GetEnumerator();
			object obj3 = 0;
			object obj4 = 0;
			num = 66646016uL;
			while (enumerator.MoveNext())
			{
				if (list2 != null)
				{
					bool flag2 = obj4 == null;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						obj4 = 1;
					}
					string _ = _0024fEzwKg._0024IMDIFZ((ulong)(long)list2._items);
					string text = _0024WfroyN(_);
					num = (ulong)(long)list2._items;
					string text5;
					if (text != null)
					{
						bool flag3 = obj3 == null;
						object obj6 = !flag3;
						if (obj6 == null)
						{
							obj3 = 1;
						}
						string text2 = _0024heeIMv._0024GSIWlx(486);
						string text3 = _0024heeIMv._0024GSIWlx(487);
						string text4 = text2 + text + text3;
						text5 = text4;
					}
					else
					{
						text5 = (string)obj2;
					}
					int _2 = _0024asCRaI._0024FphvHD((_0024asCRaI._0024ByQdil)(object)list2);
					string text6 = _0024GfDVMU(_2);
					string _3 = text5 + text6;
					_0024HMoClb obj7 = _0024PbQjsq(null, num, (string)list2._syncRoot, _3);
					continue;
				}
				goto IL_01d6;
			}
			// not recovered: Method not found @277284C
			list = null;
			enumerator = enumerator3;
			obj8 = 0;
			enumerator4 = enumerator3;
			ex = (NullReferenceException)(&enumerator);
			obj = 0;
			ex2 = (NullReferenceException)(&enumerator);
			goto IL_01ad;
		}
		goto IL_0214;
		IL_0214:
		ex2 = new NullReferenceException();
		goto IL_0222;
		IL_0222:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex3;
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			list = (List<_0024asCRaI._0024ByQdil>)1;
			obj9 = obj8;
		}
		else
		{
			bool flag4 = (nint)obj != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag4)
			{
				goto IL_040d;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj8 = obj10;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj9 == null;
		obj = 0;
		ex2 = ex;
		if (flag5)
		{
			goto IL_01ad;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj = 0;
		ex3 = ex5;
		goto IL_040d;
		IL_01ad:
		bool flag6 = list == null;
		object obj11 = !flag6;
		if (obj11 == null)
		{
			return;
		}
		goto IL_0222;
		IL_040d:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_01d6:
		NullReferenceException ex6 = new NullReferenceException();
		list = null;
		enumerator = enumerator3;
		obj8 = 0;
		enumerator4 = enumerator3;
		ex = (NullReferenceException)(&enumerator);
		obj = 0;
		goto IL_0214;
	}

	[Token(Token = "0x6000634")]
	[Address(RVA = "0x1AD54A4", Offset = "0x1AD14A4", Length = "0x8D0")]
	private unsafe void _0024wYEiea()
	{
		bool flag = (byte)(~(_0024SehLLw ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		int num = _0024BJlIFZ;
		bool flag2 = _0024Yvaqdv < num;
		object obj2 = !flag2;
		object obj3 = _0024Yvaqdv - num;
		if (_0024Yvaqdv != num)
		{
			_0024vSiGVg();
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj4 = 0;
		object obj5 = obj4;
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024vgxdLO;
		if (_0024vgxdLO == null)
		{
			goto IL_0ce8;
		}
		// not recovered: Unmanaged memory load: [v325 @ X0_v9+98]
		object obj6 = 0;
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024vgxdLO).GetEnumerator();
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj8 = 0;
		object obj9 = 0;
		object obj10 = 0;
		object obj11 = 0;
		object obj12 = 0;
		object obj13 = 0;
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj14;
		object obj15 = default;
		List<System.__Canon>.Enumerator enumerator4 = default;
		OutOfMemoryException ex = default;
		object obj16 = default;
		nint num2 = default;
		uint num3 = default;
		bool flag16 = default;
		List<System.__Canon>.Enumerator enumerator3;
		NullReferenceException ex2;
		string text2 = default;
		while (true)
		{
			bool flag3 = enumerator2.MoveNext();
			bool flag4 = !flag3;
			obj14 = 0;
			obj15 = 0;
			enumerator3 = enumerator4;
			ex = (OutOfMemoryException)(&enumerator2);
			if (flag4)
			{
				break;
			}
			_0024HMoClb obj26;
			string text5;
			string text10;
			if (obj16 != null)
			{
				object obj17 = obj16 + 16;
				bool flag5 = obj17 == null;
				object obj18 = !flag5;
				string text = text2;
				num2 = unchecked((nint)null);
				if (obj18 == null)
				{
					bool flag6 = 1 == 0;
					object obj19 = !flag6;
					if (obj19 == null)
					{
					}
					bool flag7 = (UnityEngine.Object)obj6;
					bool flag8 = !flag7;
					text = text2;
					num2 = unchecked((nint)null);
					if (!flag8)
					{
						goto IL_017f;
					}
				}
				// not recovered: Unmanaged memory load: [3CD92F8]
				object obj20 = 0;
				object obj21 = obj20;
				bool flag9 = obj12 == null;
				object obj22 = !flag9;
				if (obj22 == null)
				{
					obj12 = 1;
				}
				// not recovered: Unmanaged memory load: [v882 @ X0_v110+98]
				object obj23 = 0;
				bool flag10 = obj23 == null;
				text2 = text;
				ex2 = (NullReferenceException)num3;
				if (!flag10)
				{
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
					bool flag11 = ((Dictionary<ulong, System.__Canon>)obj23).TryGetValue(0uL, out System.__Canon value);
					bool flag12 = obj11 == null;
					object obj24 = !flag12;
					if (obj24 == null)
					{
						obj11 = 1;
					}
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
					_0024asCRaI._0024ByQdil obj25 = _0024asCRaI._0024ZjkLSd(0uL);
					string text3 = (string)obj17;
					if (obj25 != null)
					{
						if (obj17 != null)
						{
							bool flag13 = _0024asCRaI._0024VcNCjz((string)obj17);
							text3 = (string)obj17;
							ex2 = (NullReferenceException)flag13;
						}
						else
						{
							bool flag14 = obj25._0024VaSDRw < 200;
							obj2 = !flag14;
							obj3 = obj25._0024VaSDRw - 200;
							bool flag15 = obj3 == null;
							NullReferenceException ex3 = (NullReferenceException)(~obj2);
							flag16 = (byte)(int)ex3 != 0;
							ex2 = ex3;
						}
					}
					else
					{
						ex2 = null;
					}
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+20]
					string text4 = (string)0;
					// not recovered: Unmanaged memory load: [3CD4A78]
					object _ = 0;
					string _2 = text3;
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+20]
					obj26 = _0024PbQjsq(_2, (ulong)num4, (string)0, (string)_);
					bool flag17 = obj26 == null;
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
					text2 = (string)0;
					num2 = (nint)text3;
					if (flag17)
					{
						goto IL_0c53;
					}
					bool flag18 = (byte)(ex2 & 1) != 0;
					obj26._0024YnSYgH = flag18;
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+10]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
					text5 = _0024CVXoJB((string)num5, 0uL);
					if (flag18)
					{
						bool flag19 = obj10 == null;
						object obj27 = !flag19;
						if (obj27 == null)
						{
							obj10 = 1;
						}
						string text6 = _0024heeIMv._0024GSIWlx(490);
						int _3 = _0024asCRaI._0024FphvHD(obj25);
						string text7 = _0024GfDVMU(_3);
						string text8 = _0024heeIMv._0024GSIWlx(15);
						string text9 = text6 + text7 + text8;
						text4 = null;
						text10 = text9;
					}
					else if (~(obj26._0024GsHclK ? 1u : 0u) == 0)
					{
						bool flag20 = obj10 == null;
						object obj28 = !flag20;
						if (obj28 == null)
						{
							obj10 = 1;
						}
						string text11 = _0024heeIMv._0024GSIWlx(489);
						text10 = text11;
					}
					else
					{
						if (value != null)
						{
							// not recovered: Unmanaged memory load: [v556 @ stack_-88_v11 (System.__Canon)+20]
							if ((nint)0 != 0)
							{
								bool flag21 = obj10 == null;
								object obj29 = !flag21;
								if (obj29 == null)
								{
									obj10 = 1;
								}
								string text12 = _0024heeIMv._0024GSIWlx(488);
								text10 = text12;
								goto IL_1245;
							}
						}
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj30 = 0;
						text10 = (string)obj30;
					}
					goto IL_1245;
				}
			}
			else
			{
				NullReferenceException ex4 = new NullReferenceException();
				ex2 = (NullReferenceException)num3;
				num2 = unchecked((nint)null);
			}
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0c53;
			IL_0c53:
			throw new NullReferenceException();
			IL_1245:
			string text13 = text5 + text10;
			object obj31 = obj26 + 48;
			obj31 = text13;
			// not recovered: Method not found @1833880
			num3 = (uint)(obj16 + 48);
			bool flag22 = ((uint*)(int)num3)->m_value == 0;
			text2 = null;
			if (!flag22)
			{
				bool flag23 = obj10 == null;
				object obj32 = !flag23;
				if (obj32 == null)
				{
					obj10 = 1;
				}
				string text14 = _0024heeIMv._0024GSIWlx(491);
				int num6 = obj16 + 44;
				string text15 = ((int*)num6)->ToString(text14);
				string text16 = _0024heeIMv._0024GSIWlx(492);
				string text17 = ((uint*)num3)->ToString();
				string text18 = text15 + text16 + text17;
				object obj33 = obj26 + 56;
				obj33 = text18;
				// not recovered: Method not found @1833880
				string text4 = null;
				text2 = text17;
			}
		}
		goto IL_0d32;
		IL_0cfb:
		NullReferenceException ex6;
		ex2 = ex6;
		IntPtr intPtr = num2;
		// not recovered: Method not found @15D4AE8
		if (intPtr == (IntPtr)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
			goto IL_0d32;
		}
		bool flag24 = intPtr != (IntPtr)1;
		nint num7 = intPtr;
		if (flag24)
		{
			goto IL_13ae;
		}
		// not recovered: Method not found @3AE3D70
		object obj35 = default;
		object obj34 = obj35;
		// not recovered: Method not found @3AE3D80
		obj14 = obj16;
		goto IL_13d1;
		IL_136d:
		object obj36 = (object)(&obj9);
		num3 = (uint)(int)obj36;
		if (obj36 == null)
		{
			goto IL_10c4;
		}
		uint value2 = ((uint*)(int)num3)->m_value;
		// not recovered: Unmanaged memory load: [v1318 @ X8_v85 (System.UInt32)+126]
		list = (List<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj37 = 0;
		// not recovered: Unmanaged memory load: [v1318 @ X8_v85 (System.UInt32)+126]
		if ((nint)0 == 0)
		{
			goto IL_06dd;
		}
		// not recovered: Unmanaged memory load: [v1318 @ X8_v85 (System.UInt32)+90]
		object obj38 = (nint)0 + (nint)8;
		bool flag25 = flag16;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1420 @ X10_v26-8]
			if (0 == (nint)obj37)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1318 @ X8_v85 (System.UInt32)+126]
			list = (List<System.__Canon>)(-1);
			obj37 = obj38 + 16;
			flag16 = (nint)list != 1;
			flag25 = flag16;
			obj38 = obj37;
			if (flag16)
			{
				continue;
			}
			goto IL_06dd;
		}
		list = (List<System.__Canon>)obj38;
		object obj39 = value2 + obj38;
		object obj40 = obj39 + 304;
		flag16 = flag25;
		obj37 = obj38;
		goto IL_10f5;
		IL_0ebe:
		// not recovered: Unmanaged memory load: [v1090 @ X0_v125+8]
		num2 = 0;
		// not recovered: Indirect call: [v1090 @ X0_v125] (should have been resolved before IL gen)
		object obj41 = default;
		object obj47 = default;
		UnityEngine.Object obj53 = default;
		while (obj41 != null)
		{
			object obj42 = obj41;
			// not recovered: Unmanaged memory load: [v1127 @ X8_v79+126]
			list = (List<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v1127 @ X8_v79+126]
			if ((nint)0 == 0)
			{
				goto IL_03f7;
			}
			// not recovered: Unmanaged memory load: [v1127 @ X8_v79+90]
			object obj43 = (nint)0 + (nint)8;
			bool flag26 = flag16;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1186 @ X10_v37-8]
				bool flag27 = 0 < (nint)obj7;
				obj2 = !flag27;
				// not recovered: Unmanaged memory load: [v1186 @ X10_v37-8]
				obj3 = 0 - obj7;
				// not recovered: Unmanaged memory load: [v1186 @ X10_v37-8]
				if (0 == (nint)obj7)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1127 @ X8_v79+126]
				list = (List<System.__Canon>)(-1);
				bool flag28 = (nint)list < 1;
				obj2 = !flag28;
				obj3 = list - 1;
				bool flag15 = obj3 == null;
				obj37 = obj43 + 16;
				flag16 = (nint)list != 1;
				flag26 = flag16;
				obj43 = obj37;
				if (flag16)
				{
					continue;
				}
				goto IL_03f7;
			}
			list = (List<System.__Canon>)obj43;
			object obj44 = obj42 + obj43;
			object obj45 = obj44 + 304;
			flag16 = flag26;
			obj37 = obj43;
			goto IL_0f3d;
			IL_03f7:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_0f3d;
			IL_0f3d:
			// not recovered: Unmanaged memory load: [v1235 @ X0_v130+8]
			num2 = 0;
			// not recovered: Indirect call: [v1235 @ X0_v130] (should have been resolved before IL gen)
			object obj46 = obj47 & 1;
			if (obj46 != null)
			{
				if (obj41 == null)
				{
					goto IL_0bb5;
				}
				object obj48 = obj41;
				// not recovered: Unmanaged memory load: [v1279 @ X8_v89+126]
				object obj49 = 0;
				// not recovered: Unmanaged memory load: [v1279 @ X8_v89+126]
				if ((nint)0 == 0)
				{
					goto IL_0548;
				}
				// not recovered: Unmanaged memory load: [v1279 @ X8_v89+90]
				object obj50 = (nint)0 + (nint)8;
				bool flag29 = flag16;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1348 @ X10_v32-8]
					bool flag30 = 0 < (nint)obj8;
					obj2 = !flag30;
					// not recovered: Unmanaged memory load: [v1348 @ X10_v32-8]
					obj3 = 0 - obj8;
					// not recovered: Unmanaged memory load: [v1348 @ X10_v32-8]
					if (0 == (nint)obj8)
					{
						break;
					}
					obj49--;
					bool flag31 = (nint)obj49 < 1;
					obj2 = !flag31;
					obj3 = obj49 - 1;
					bool flag15 = obj3 == null;
					obj37 = obj50 + 16;
					flag16 = (nint)obj49 != 1;
					flag29 = flag16;
					obj50 = obj37;
					if (flag16)
					{
						continue;
					}
					goto IL_0548;
				}
				object obj51 = obj48 + obj50;
				object obj52 = obj51 + 304;
				flag16 = flag29;
				obj37 = obj50;
				goto IL_0fe2;
			}
			goto IL_136d;
			IL_0fe2:
			// not recovered: Indirect call: [v1412 @ X0_v142] (should have been resolved before IL gen)
			bool flag32 = obj53;
			bool flag33 = !flag32;
			num2 = unchecked((nint)null);
			if (flag33)
			{
				continue;
			}
			if ((object)obj53 != null)
			{
				bool flag34 = obj13 == null;
				object obj54 = !flag34;
				if (obj54 == null)
				{
					obj13 = 1;
				}
				// not recovered: Unmanaged memory load: [v1416 @ X0_v144 (UnityEngine.Object)+20]
				ulong num8 = _0024CCyOOM._0024qMpZIU((string)0);
				// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
				bool flag35 = (long)num8 < 0L;
				obj2 = !flag35;
				// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
				obj3 = num8 - 0;
				bool flag15 = obj3 == null;
				// not recovered: Unmanaged memory load: [v654 @ stack_-98_v4+18]
				flag16 = num8 != 0;
				num2 = unchecked((nint)null);
				if (!flag16)
				{
					// not recovered: Unmanaged memory load: [v1416 @ X0_v144 (UnityEngine.Object)+20]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v1416 @ X0_v144 (UnityEngine.Object)+20]
					object obj17 = 0;
					// not recovered: Method not found @1833880
				}
				continue;
			}
			goto IL_0bed;
			IL_0548:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_0fe2;
		}
		ex6 = new NullReferenceException();
		object obj55 = (object)(&obj9);
		obj16 = 0;
		obj15 = 0;
		enumerator3 = enumerator4;
		ex = (OutOfMemoryException)(&enumerator2);
		goto IL_0cfb;
		IL_0bed:
		ex6 = new NullReferenceException();
		obj55 = (object)(&obj9);
		obj16 = 0;
		obj15 = 0;
		enumerator3 = enumerator4;
		ex = (OutOfMemoryException)(&enumerator2);
		num2 = unchecked((nint)null);
		goto IL_0cfb;
		IL_02c3:
		// not recovered: Method not found @186D9C8
		text2 = null;
		goto IL_0ebe;
		IL_13ae:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_017f:
		bool flag36 = obj6 == null;
		num2 = unchecked((nint)null);
		if (!flag36)
		{
			IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)obj6)._0024IVYkWz;
			if (enumerable != null)
			{
				nint num9 = (nint)enumerable;
				// not recovered: Unmanaged memory load: [v992 @ X8_v74 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
				object obj56 = 0;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj37 = 0;
				// not recovered: Unmanaged memory load: [v992 @ X8_v74 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_02c3;
				}
				// not recovered: Unmanaged memory load: [v992 @ X8_v74 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
				object obj57 = (nint)0 + (nint)8;
				bool flag37 = flag16;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1055 @ X10_v42-8]
					bool flag38 = 0 < (nint)obj37;
					obj2 = !flag38;
					// not recovered: Unmanaged memory load: [v1055 @ X10_v42-8]
					obj3 = 0 - obj37;
					// not recovered: Unmanaged memory load: [v1055 @ X10_v42-8]
					if (0 == (nint)obj37)
					{
						break;
					}
					obj56--;
					bool flag39 = (nint)obj56 < 1;
					obj2 = !flag39;
					obj3 = obj56 - 1;
					bool flag15 = obj3 == null;
					obj37 = obj57 + 16;
					flag16 = (nint)obj56 != 1;
					flag37 = flag16;
					obj57 = obj37;
					if (flag16)
					{
						continue;
					}
					goto IL_02c3;
				}
				object obj58 = num9 + obj57;
				object obj59 = obj58 + 304;
				flag16 = flag37;
				obj37 = obj57;
				goto IL_0ebe;
			}
			NullReferenceException ex7 = new NullReferenceException();
			num2 = unchecked((nint)null);
		}
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0ca9;
		IL_0bb5:
		ex6 = new NullReferenceException();
		obj55 = (object)(&obj9);
		obj16 = 0;
		obj15 = 0;
		enumerator3 = enumerator4;
		ex = (OutOfMemoryException)(&enumerator2);
		goto IL_0cfb;
		IL_0d32:
		obj34 = obj15;
		goto IL_13d1;
		IL_0ce8:
		ex6 = new NullReferenceException();
		goto IL_0cfb;
		IL_0ca9:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		obj16 = 0;
		obj15 = 0;
		enumerator3 = enumerator4;
		ex = (OutOfMemoryException)(&enumerator2);
		goto IL_0ce8;
		IL_10c4:
		obj55 = (object)(&obj9);
		goto IL_0ca9;
		IL_10f5:
		// not recovered: Unmanaged memory load: [v1449 @ X0_v135+8]
		num2 = 0;
		// not recovered: Indirect call: [v1449 @ X0_v135] (should have been resolved before IL gen)
		goto IL_10c4;
		IL_13d1:
		// not recovered: Method not found @277284C
		bool flag40 = obj34 == null;
		object obj60 = !flag40;
		if (obj60 == null)
		{
			bool flag41 = obj14 == null;
			object obj61 = !flag41;
			OutOfMemoryException ex10 = ex;
			if (obj61 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex10 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex11 = default;
		ex2 = ex11;
		num7 = unchecked((nint)null);
		goto IL_13ae;
		IL_06dd:
		// not recovered: Method not found @186D9C8
		text2 = null;
		goto IL_10f5;
	}

	[Token(Token = "0x6000635")]
	[Address(RVA = "0x1AD8830", Offset = "0x1AD4830", Length = "0x248")]
	private string _0024CVXoJB(string _1, ulong _2)
	{
		// not recovered: Unmanaged memory load: [3CDA588]
		object obj = 0;
		object obj2 = new object();
		Badge _4;
		Badge badge2;
		if (obj2 != null)
		{
			Badge badge = _0024bBlagq._0024YSajSS(_1);
			if (badge != Badge.Owner)
			{
				// not recovered: Unmanaged memory load: [v51 @ X0_v3 (System.Object)+10]
				if (_0024GLSFKg._0024ywjVay(0uL, out var _3))
				{
					bool flag = _3 == Badge.None;
					object obj3 = !flag;
					_4 = _3;
					if (obj3 == null)
					{
						goto IL_024f;
					}
					goto IL_0299;
				}
			}
			// not recovered: Unmanaged memory load: [3CDA528]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDA590]
			object obj5 = 0;
			List<_0024PUFaqz._0024MTrUOC> list = _0024PUFaqz._0024RNniif;
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
			if (list != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)list).Find(match);
				bool flag2 = badge == Badge.None;
				object obj6 = !flag2;
				badge2 = badge;
				if (obj6 == null)
				{
					bool flag3 = _Canon == null;
					badge2 = badge;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v250 @ X0_v28 (System.__Canon)+20]
						badge2 = Badge.None;
					}
				}
				if (badge2 == Badge.None)
				{
					if (~(_0024baHOvT ? 1u : 0u) == 0 && _0024upEjhp(_1))
					{
						Badge badge3 = _0024Mzvdqy(_1);
						bool flag4 = badge3 == Badge.None;
						object obj7 = !flag4;
						badge2 = badge3;
						if (obj7 != null)
						{
							goto IL_0197;
						}
					}
					goto IL_024f;
				}
				goto IL_0197;
			}
		}
		return (string)(object)new NullReferenceException();
		IL_0299:
		string text = _0024bBlagq._0024OpCBuu(_4);
		string text2 = _0024heeIMv._0024GSIWlx(464);
		return text + text2;
		IL_0197:
		_4 = badge2;
		goto IL_0299;
		IL_024f:
		// not recovered: Unmanaged memory load: [3CD4A78]
		return (string)0;
	}

	[Token(Token = "0x6000636")]
	[Address(RVA = "0x1AD7620", Offset = "0x1AD3620", Length = "0x1210")]
	private unsafe void _0024vSiGVg()
	{
		int num = _0024BJlIFZ;
		List<_0024cjsOiz> list = _0024vgxdLO;
		_0024Yvaqdv = num;
		bool flag = _0024vgxdLO == null;
		object obj = 0;
		System.__Canon _Canon = null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator3 = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator4 = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator5 = (List<System.__Canon>.Enumerator)0;
		List<Leaderboard._0024YDBuXa>.Enumerator enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
		Dictionary<ulong, System.__Canon>.Enumerator enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
		UnityEngine.Object obj2 = (UnityEngine.Object)66646016;
		NullReferenceException ex2;
		NullReferenceException ex3 = default;
		nint num5;
		object obj13;
		string text;
		System.__Canon _Canon2;
		bool flag6;
		object obj12;
		object obj15 = default;
		object obj3;
		object obj4;
		bool flag3;
		bool flag4;
		int num2;
		int num3;
		int num4;
		bool flag5;
		NullReferenceException ex;
		if (!flag)
		{
			ex = (NullReferenceException)(list._version + 1);
			bool flag2 = list._size < 1;
			obj3 = !flag2;
			obj4 = list._size - 1;
			flag3 = (nint)obj4 < 0;
			flag4 = obj4 == null;
			num2 = list._size ^ 1;
			num3 = list._size ^ obj4;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			list._size = 0;
			list._version = (int)ex;
			flag6 = list._size < 1;
			if (!flag6)
			{
				Array.Clear(list._items, 0, list._size);
			}
			bool flag7 = _0024QyniRi == null;
			obj = 0;
			_Canon = null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			enumerator3 = (List<System.__Canon>.Enumerator)0;
			enumerator4 = (List<System.__Canon>.Enumerator)0;
			enumerator5 = (List<System.__Canon>.Enumerator)0;
			enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
			enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
			obj2 = (UnityEngine.Object)66646016;
			if (!flag7)
			{
				// not recovered: Unmanaged memory load: [3CD4B78]
				object obj5 = 0;
				// not recovered: Method not found @26BF84C
				string _ = _0024ticQTo();
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v470 @ X8_v100+DC]
				ex = (NullReferenceException)0;
				ulong key = _0024CCyOOM._0024qMpZIU(_);
				bool flag8 = _0024QyniRi == null;
				obj = 0;
				_Canon = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				enumerator3 = (List<System.__Canon>.Enumerator)0;
				enumerator4 = (List<System.__Canon>.Enumerator)0;
				enumerator5 = (List<System.__Canon>.Enumerator)0;
				enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
				enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
				obj2 = (UnityEngine.Object)(object)_0024QyniRi;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [3CDA560]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj8 = 0;
					text = (string)obj7;
					((Dictionary<ulong, System.__Canon>)(object)_0024QyniRi)[key] = null;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v615 @ X0_v149+98]
					ex = (NullReferenceException)0;
					// not recovered: Unmanaged memory load: [v471 @ X8_v107+DC]
					obj12 = 0;
					obj2 = (UnityEngine.Object)(object)ex;
					bool flag9 = (UnityEngine.Object)(object)ex;
					bool flag10 = !flag9;
					obj = 0;
					ex2 = ex3;
					num5 = 0;
					if (flag10)
					{
						goto IL_0e00;
					}
					bool flag11 = ex == null;
					obj = 0;
					_Canon = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					enumerator3 = (List<System.__Canon>.Enumerator)0;
					enumerator4 = (List<System.__Canon>.Enumerator)0;
					enumerator5 = (List<System.__Canon>.Enumerator)0;
					enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
					enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
					if (!flag11)
					{
						IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)(object)ex)._0024IVYkWz;
						bool flag12 = enumerable == null;
						obj = 0;
						_Canon = null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						enumerator3 = (List<System.__Canon>.Enumerator)0;
						enumerator4 = (List<System.__Canon>.Enumerator)0;
						enumerator5 = (List<System.__Canon>.Enumerator)0;
						enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
						enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
						if (!flag12)
						{
							nint num6 = (nint)enumerable;
							// not recovered: Unmanaged memory load: [3CD5130]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v1127 @ X8_v139 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
							ex = (NullReferenceException)0;
							// not recovered: Unmanaged memory load: [v1127 @ X8_v139 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
							if ((nint)0 == 0)
							{
								goto IL_0514;
							}
							// not recovered: Unmanaged memory load: [v1127 @ X8_v139 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
							object obj14 = (nint)0 + (nint)8;
							bool flag13 = flag6;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								obj15 = 0;
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								bool flag14 = 0 < (nint)obj13;
								obj3 = !flag14;
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								obj4 = 0 - obj13;
								flag3 = (nint)obj4 < 0;
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								flag4 = 0 == (nint)obj13;
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								num2 = 0 ^ obj13;
								// not recovered: Unmanaged memory load: [v1498 @ X10_v57-8]
								num3 = 0 ^ obj4;
								num4 = num2 & num3;
								flag5 = num4 < 0;
								if (flag4)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1127 @ X8_v139 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
								ex = (NullReferenceException)(-1);
								bool flag15 = (nint)ex < 1;
								obj3 = !flag15;
								obj4 = ex - 1;
								flag3 = (nint)obj4 < 0;
								flag4 = obj4 == null;
								num2 = ex ^ 1;
								num3 = (object)ex ^ obj4;
								num4 = num2 & num3;
								flag5 = num4 < 0;
								obj13 = obj14 + 16;
								flag6 = (nint)ex != 1;
								obj14 = obj13;
								flag13 = flag6;
								if (flag6)
								{
									continue;
								}
								goto IL_0514;
							}
							ex = (NullReferenceException)obj14;
							object obj16 = num6 + obj14;
							object obj17 = obj16 + 304;
							obj13 = obj14;
							flag6 = flag13;
							_Canon2 = null;
							goto IL_28f2;
						}
					}
				}
			}
		}
		goto IL_17e5;
		IL_273d:
		OutOfMemoryException ex4 = new OutOfMemoryException();
		NullReferenceException ex5 = (NullReferenceException)(object)ex4;
		string text2;
		text = text2;
		goto IL_2b6c;
		IL_2b6c:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_09c2:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_09d0;
		IL_09de:
		NullReferenceException ex7 = new NullReferenceException();
		string text3;
		bool flag16 = (nint)text3 < 2;
		obj3 = !flag16;
		obj4 = text3 - 2;
		flag3 = (nint)obj4 < 0;
		flag4 = obj4 == null;
		num2 = text3 ^ 2;
		num3 = (object)text3 ^ obj4;
		num4 = num2 & num3;
		flag5 = num4 < 0;
		flag6 = (nint)text3 != 2;
		NullReferenceException ex8;
		System.__Canon _Canon3;
		System.__Canon _Canon5;
		System.__Canon _Canon4 = default;
		List<System.__Canon>.Enumerator enumerator8;
		NullReferenceException ex9;
		if (!flag6)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex8 = null;
			ex2 = (NullReferenceException)1;
			_Canon3 = _Canon4;
			obj12 = obj13;
			text2 = text;
			_Canon5 = _Canon2;
		}
		else
		{
			bool flag17 = (nint)text3 < 1;
			obj3 = !flag17;
			obj4 = text3 - 1;
			flag3 = (nint)obj4 < 0;
			flag4 = obj4 == null;
			num2 = text3 ^ 1;
			num3 = (object)text3 ^ obj4;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			flag6 = (nint)text3 != 1;
			enumerator8 = (List<System.__Canon>.Enumerator)0;
			ex9 = (NullReferenceException)(&obj);
			ex5 = ex7;
			if (flag6)
			{
				goto IL_2b6c;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj18 = default;
			ex8 = (NullReferenceException)obj18;
			ex2 = null;
			_Canon3 = _Canon4;
			obj12 = obj13;
			text2 = text;
			_Canon5 = _Canon2;
		}
		goto IL_0bd1;
		IL_17e5:
		NullReferenceException ex10 = ex3;
		throw new NullReferenceException();
		IL_266e:
		// not recovered: Method not found @186C100
		NullReferenceException ex11 = new NullReferenceException();
		int num7 = (int)text3;
		NullReferenceException ex12 = new NullReferenceException();
		NullReferenceException ex13 = new NullReferenceException();
		NullReferenceException ex14 = new NullReferenceException();
		NullReferenceException ex15 = new NullReferenceException();
		NullReferenceException ex16 = new NullReferenceException();
		NullReferenceException ex17 = new NullReferenceException();
		NullReferenceException ex18 = new NullReferenceException();
		NullReferenceException ex19 = new NullReferenceException();
		NullReferenceException ex20 = new NullReferenceException();
		NullReferenceException ex21 = new NullReferenceException();
		IntPtr intPtr;
		_Canon2 = (System.__Canon)(nint)intPtr;
		NullReferenceException ex22 = new NullReferenceException();
		text3 = (string)num7;
		goto IL_273d;
		IL_0e00:
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj19 = 0;
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v823 @ X0_v155+98]
		object obj21 = 0;
		bool flag18 = obj21 == null;
		_Canon = null;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (List<System.__Canon>.Enumerator)0;
		enumerator3 = (List<System.__Canon>.Enumerator)0;
		enumerator4 = (List<System.__Canon>.Enumerator)0;
		enumerator5 = (List<System.__Canon>.Enumerator)0;
		enumerator6 = (List<Leaderboard._0024YDBuXa>.Enumerator)0;
		enumerator7 = (Dictionary<ulong, System.__Canon>.Enumerator)0;
		ex3 = ex2;
		if (flag18)
		{
			goto IL_17e5;
		}
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj22 = 0;
		Dictionary<ulong, System.__Canon>.Enumerator enumerator9 = ((Dictionary<ulong, System.__Canon>)obj21).GetEnumerator();
		object obj23 = default;
		List<System.__Canon>.Enumerator enumerator10 = default;
		while (true)
		{
			ulong num9;
			NullReferenceException ex30;
			if (enumerator7.MoveNext())
			{
				if (obj23 != null)
				{
					// not recovered: Unmanaged memory load: [v1613 @ stack_-68+18]
					text = (string)0;
					// not recovered: Unmanaged memory load: [v1613 @ stack_-68+10]
					nint num8 = 0;
					NullReferenceException ex23 = ex2;
					// not recovered: Unmanaged memory load: [v1613 @ stack_-68+18]
					_0024ynLMXz((string)num8, (ulong)(long)ex23, (string)0);
					num5 = (nint)ex2;
					continue;
				}
				NullReferenceException ex24 = new NullReferenceException();
				num9 = (ulong)(long)ex2;
				enumerator8 = enumerator10;
				ex9 = (NullReferenceException)(&enumerator7);
				text3 = null;
				NullReferenceException ex25 = new NullReferenceException();
				NullReferenceException ex26 = new NullReferenceException();
				text2 = text;
				intPtr = num5;
				NullReferenceException ex27 = new NullReferenceException();
				NullReferenceException ex28 = new NullReferenceException();
				NullReferenceException ex29 = new NullReferenceException();
				ex30 = new NullReferenceException();
				break;
			}
			// not recovered: Method not found @27AFA94
			num9 = (ulong)(long)ex2;
			enumerator8 = enumerator10;
			ex9 = (NullReferenceException)(&enumerator7);
			text2 = text;
			text3 = null;
			intPtr = num5;
			ex30 = (NullReferenceException)(&enumerator7);
			break;
		}
		goto IL_266e;
		IL_09d0:
		NullReferenceException ex31 = new NullReferenceException();
		goto IL_09de;
		IL_2b7b:
		bool flag19 = ex8 == null;
		object obj24 = !flag19;
		enumerator8 = (List<System.__Canon>.Enumerator)0;
		ex9 = (NullReferenceException)(&obj);
		_Canon2 = (System.__Canon)num5;
		object obj26 = default;
		if (obj24 == null)
		{
			bool flag20 = ex2 == null;
			object obj25 = !flag20;
			obj = obj26;
			ex9 = (NullReferenceException)(&obj);
			_Canon4 = _Canon3;
			text = text2;
			enumerator8 = (List<System.__Canon>.Enumerator)0;
			ex9 = (NullReferenceException)(&obj);
			intPtr = num5;
			NullReferenceException ex30 = ex8;
			if (obj25 == null)
			{
				goto IL_0e00;
			}
			goto IL_266e;
		}
		goto IL_273d;
		IL_2c6b:
		// not recovered: Unmanaged memory load: [v2624 @ X0_v222+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v2624 @ X0_v222] (should have been resolved before IL gen)
		goto IL_2b7b;
		IL_0d47:
		// not recovered: Method not found @186D9C8
		num5 = 0;
		goto IL_2c6b;
		IL_0bd1:
		NullReferenceException ex32 = (NullReferenceException)(&obj);
		nint num10 = (nint)ex32;
		bool flag21 = ex32 == null;
		num5 = (nint)_Canon5;
		if (flag21)
		{
			goto IL_2b7b;
		}
		object obj27 = num10;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj12 = 0;
		// not recovered: Unmanaged memory load: [v2342 @ X8_v147+126]
		ex = (NullReferenceException)0;
		// not recovered: Unmanaged memory load: [v2342 @ X8_v147+126]
		if ((nint)0 == 0)
		{
			goto IL_0d47;
		}
		// not recovered: Unmanaged memory load: [v2342 @ X8_v147+90]
		object obj28 = (nint)0 + (nint)8;
		bool flag22 = flag6;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v2587 @ X10_v36-8]
			bool flag23 = 0 < (nint)obj12;
			obj3 = !flag23;
			// not recovered: Unmanaged memory load: [v2587 @ X10_v36-8]
			obj4 = 0 - obj12;
			flag3 = (nint)obj4 < 0;
			// not recovered: Unmanaged memory load: [v2587 @ X10_v36-8]
			flag4 = 0 == (nint)obj12;
			// not recovered: Unmanaged memory load: [v2587 @ X10_v36-8]
			num2 = 0 ^ obj12;
			// not recovered: Unmanaged memory load: [v2587 @ X10_v36-8]
			num3 = 0 ^ obj4;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			if (flag4)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v2342 @ X8_v147+126]
			ex = (NullReferenceException)(-1);
			bool flag24 = (nint)ex < 1;
			obj3 = !flag24;
			obj4 = ex - 1;
			flag3 = (nint)obj4 < 0;
			flag4 = obj4 == null;
			num2 = ex ^ 1;
			num3 = (object)ex ^ obj4;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			obj12 = obj28 + 16;
			flag6 = (nint)ex != 1;
			obj28 = obj12;
			flag22 = flag6;
			if (flag6)
			{
				continue;
			}
			goto IL_0d47;
		}
		ex = (NullReferenceException)obj28;
		object obj29 = obj27 + obj28;
		object obj30 = obj29 + 304;
		flag6 = flag22;
		num5 = (nint)_Canon5;
		goto IL_2c6b;
		IL_0514:
		// not recovered: Method not found @186D9C8
		_Canon2 = null;
		goto IL_28f2;
		IL_28f2:
		// not recovered: Unmanaged memory load: [v1603 @ X0_v216+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v1603 @ X0_v216] (should have been resolved before IL gen)
		if (obj26 == null)
		{
			goto IL_09c2;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj22 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj31 = 0;
		object obj32 = obj15;
		_Canon3 = _Canon4;
		obj12 = obj13;
		object obj33 = obj26;
		text2 = text;
		_Canon5 = _Canon2;
		object obj39 = default;
		UnityEngine.Object obj44 = default;
		while (true)
		{
			object obj34 = obj33;
			// not recovered: Unmanaged memory load: [v1814 @ X8_v157+126]
			ex = (NullReferenceException)0;
			// not recovered: Unmanaged memory load: [v1814 @ X8_v157+126]
			if ((nint)0 == 0)
			{
				goto IL_06ae;
			}
			// not recovered: Unmanaged memory load: [v1814 @ X8_v157+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag25 = flag6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				obj32 = 0;
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				bool flag26 = 0 < (nint)obj22;
				obj3 = !flag26;
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				obj4 = 0 - obj22;
				flag3 = (nint)obj4 < 0;
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				flag4 = 0 == (nint)obj22;
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				num2 = 0 ^ obj22;
				// not recovered: Unmanaged memory load: [v2071 @ X10_v52-8]
				num3 = 0 ^ obj4;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				if (flag4)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1814 @ X8_v157+126]
				ex = (NullReferenceException)(-1);
				bool flag27 = (nint)ex < 1;
				obj3 = !flag27;
				obj4 = ex - 1;
				flag3 = (nint)obj4 < 0;
				flag4 = obj4 == null;
				num2 = ex ^ 1;
				num3 = (object)ex ^ obj4;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				obj12 = obj35 + 16;
				flag6 = (nint)ex != 1;
				obj35 = obj12;
				flag25 = flag6;
				if (flag6)
				{
					continue;
				}
				goto IL_06ae;
			}
			ex = (NullReferenceException)obj35;
			object obj36 = obj34 + obj35;
			object obj37 = obj36 + 304;
			obj12 = obj35;
			flag6 = flag25;
			goto IL_29e8;
			IL_29e8:
			// not recovered: Unmanaged memory load: [v2159 @ X0_v241+8]
			text3 = (string)0;
			// not recovered: Indirect call: [v2159 @ X0_v241] (should have been resolved before IL gen)
			object obj38 = obj39 & 1;
			bool flag28 = obj38 == null;
			ex8 = null;
			ex2 = null;
			if (flag28)
			{
				break;
			}
			bool flag29 = obj26 == null;
			obj15 = obj32;
			_Canon4 = _Canon3;
			obj13 = obj12;
			text = text2;
			_Canon2 = _Canon5;
			if (flag29)
			{
				goto IL_09d0;
			}
			object obj40 = obj26;
			// not recovered: Unmanaged memory load: [v2337 @ X8_v160+126]
			ex = (NullReferenceException)0;
			// not recovered: Unmanaged memory load: [v2337 @ X8_v160+126]
			if ((nint)0 == 0)
			{
				goto IL_0870;
			}
			// not recovered: Unmanaged memory load: [v2337 @ X8_v160+90]
			object obj41 = (nint)0 + (nint)8;
			bool flag30 = flag6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				obj32 = 0;
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				bool flag31 = 0 < (nint)obj31;
				obj3 = !flag31;
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				obj4 = 0 - obj31;
				flag3 = (nint)obj4 < 0;
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				flag4 = 0 == (nint)obj31;
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				num2 = 0 ^ obj31;
				// not recovered: Unmanaged memory load: [v2566 @ X10_v47-8]
				num3 = 0 ^ obj4;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				if (flag4)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2337 @ X8_v160+126]
				ex = (NullReferenceException)(-1);
				bool flag32 = (nint)ex < 1;
				obj3 = !flag32;
				obj4 = ex - 1;
				flag3 = (nint)obj4 < 0;
				flag4 = obj4 == null;
				num2 = ex ^ 1;
				num3 = (object)ex ^ obj4;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				obj12 = obj41 + 16;
				flag6 = (nint)ex != 1;
				obj41 = obj12;
				flag30 = flag6;
				if (flag6)
				{
					continue;
				}
				goto IL_0870;
			}
			ex = (NullReferenceException)obj41;
			object obj42 = obj40 + obj41;
			object obj43 = obj42 + 304;
			obj12 = obj41;
			flag6 = flag30;
			goto IL_2af6;
			IL_2af6:
			// not recovered: Indirect call: [v2615 @ X0_v244] (should have been resolved before IL gen)
			bool flag33 = obj44;
			bool flag34 = !flag33;
			text3 = null;
			if (!flag34)
			{
				bool flag35 = (object)obj44 == null;
				_Canon4 = _Canon3;
				obj13 = obj12;
				text = text2;
				text3 = null;
				_Canon2 = _Canon5;
				if (flag35)
				{
					goto IL_09de;
				}
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+20]
				ulong num11 = _0024CCyOOM._0024qMpZIU((string)0);
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+28]
				text2 = (string)0;
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+20]
				nint num12 = 0;
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+28]
				_0024ynLMXz((string)num12, num11, (string)0);
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+20]
				_Canon3 = (System.__Canon)0;
				// not recovered: Unmanaged memory load: [v2619 @ X0_v246 (UnityEngine.Object)+20]
				text3 = (string)0;
				_Canon5 = (System.__Canon)num11;
			}
			bool flag36 = obj26 == null;
			object obj45 = !flag36;
			_Canon4 = _Canon3;
			obj13 = obj12;
			text = text2;
			_Canon2 = _Canon5;
			obj33 = obj26;
			if (obj45 != null)
			{
				continue;
			}
			goto IL_09c2;
			IL_0870:
			// not recovered: Method not found @186D9C8
			_Canon5 = null;
			goto IL_2af6;
			IL_06ae:
			// not recovered: Method not found @186D9C8
			_Canon5 = null;
			goto IL_29e8;
		}
		goto IL_0bd1;
	}

	[Token(Token = "0x6000637")]
	[Address(RVA = "0x1AD8D34", Offset = "0x1AD4D34", Length = "0x390")]
	private unsafe void _0024ynLMXz(string _1, ulong _2, string _3)
	{
		string text = _0024JiuSZU._0024bENowp(_3);
		string oldValue = _0024heeIMv._0024GSIWlx(136);
		if (text == null)
		{
			goto IL_067f;
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		object newValue = 0;
		string text2 = text.Replace(oldValue, (string)newValue);
		bool flag = text2 == _0024TeAxne;
		object obj2;
		if (flag)
		{
			object obj = 0;
		}
		else
		{
			if (text2 == null)
			{
				goto IL_067f;
			}
			if (text2.StartsWith(_0024TeAxne, StringComparison.Ordinal))
			{
				object obj = 2;
			}
			else
			{
				object obj;
				if (!text2.Contains(_0024TeAxne))
				{
					string text3 = _0024TeAxne;
					if (_0024TeAxne == null)
					{
						goto IL_067f;
					}
					if (text3._stringLength == 8)
					{
						obj2 = 0;
						obj = 4294967295L;
						goto IL_06e1;
					}
					return;
				}
				obj = 3;
			}
		}
		obj2 = 1;
		goto IL_06e1;
		IL_01c4:
		string text4 = _0024TeAxne;
		ulong key;
		ulong num;
		if (_0024TeAxne != null)
		{
			bool flag2 = text4._stringLength != 8;
			key = num;
			if (flag2)
			{
				goto IL_02fb;
			}
			if (_2 != 0)
			{
			}
			string text5 = _0024CCyOOM._0024OlOFte(num);
			string oldValue2 = _0024heeIMv._0024GSIWlx(146);
			if (text5 != null)
			{
				string text6 = text5.Replace(oldValue2, (string)newValue);
				bool flag3 = text6 == _0024TeAxne;
				bool flag4 = !flag3;
				object obj3 = obj2 | flag3;
				object obj4 = !flag4;
				if (obj4 != null)
				{
					object obj = 1;
				}
				object obj5 = obj3 & 1;
				if (obj5 != null)
				{
					key = num;
					goto IL_0318;
				}
				return;
			}
		}
		goto IL_067f;
		IL_067f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_068d;
		IL_06e1:
		if (_2 != 0)
		{
			bool flag5 = !flag;
			num = _2;
			if (flag5)
			{
				goto IL_01c4;
			}
			key = _2;
		}
		else
		{
			ulong num2 = _0024CCyOOM._0024qMpZIU(_1);
			bool flag6 = !flag;
			object obj6 = !flag6;
			num = num2;
			key = num2;
			if (obj6 == null)
			{
				goto IL_01c4;
			}
		}
		goto IL_02fb;
		IL_0318:
		if (_0024QyniRi != null)
		{
			// not recovered: Unmanaged memory load: [3CDA5A0]
			object obj7 = 0;
			object obj8 = obj7;
			if (((Dictionary<ulong, System.__Canon>)(object)_0024QyniRi).TryGetValue(key, out System.__Canon value))
			{
				if (value != null)
				{
					object obj9 = value + 16;
					bool flag7 = obj9 == null;
					object obj10 = !flag7;
					if (obj10 == null)
					{
						obj9 = _1;
						System.__Canon _Canon = (System.__Canon)(&value);
						System.__Canon _Canon2 = (System.__Canon)(object)_1;
						goto IL_06d2;
					}
					return;
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CDA5B0]
			object obj11 = 0;
			object obj12 = new object();
			if (obj12 != null)
			{
				object obj13 = obj12 + 16;
				obj13 = _1;
				// not recovered: Method not found @1833880
				object obj14 = obj12 + 32;
				obj14 = _3;
				// not recovered: Method not found @1833880
				if (_0024QyniRi != null)
				{
					// not recovered: Unmanaged memory load: [3CDA560]
					object obj15 = 0;
					obj8 = obj15;
					((Dictionary<ulong, System.__Canon>)(object)_0024QyniRi)[key] = (System.__Canon)obj12;
					List<System.__Canon> list = (List<System.__Canon>)(object)_0024vgxdLO;
					if (_0024vgxdLO != null)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items != null)
						{
							bool flag8 = list._size < items.Length;
							object obj16 = !flag8;
							if (obj16 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag9 = list._size < items.Length;
								object obj17 = !flag9;
								if (obj17 != null)
								{
									goto IL_068d;
								}
								object obj18 = list._items + list._size;
								object obj9 = obj18 + 32;
								obj9 = obj12;
								System.__Canon _Canon = (System.__Canon)obj12;
								System.__Canon _Canon2 = (System.__Canon)obj12;
								goto IL_06d2;
							}
							((List<System.__Canon>)(object)_0024vgxdLO).AddWithResize((System.__Canon)obj12);
							return;
						}
					}
				}
			}
		}
		goto IL_067f;
		IL_06d2:
		// not recovered: Method not found @1833880
		return;
		IL_068d:
		throw new IndexOutOfRangeException();
		IL_02fb:
		if (obj2 != null)
		{
			goto IL_0318;
		}
	}

	[Token(Token = "0x6000638")]
	[Address(RVA = "0x1AD72C0", Offset = "0x1AD32C0", Length = "0x218")]
	private string _0024WfroyN(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA520]
		object obj = 0;
		object obj2 = new object();
		int _2;
		if (_1 != null)
		{
			string text = _0024ticQTo();
			if (_1 == text)
			{
				_2 = 493;
				goto IL_0293;
			}
			Crew crew = _0024HLwpaZ();
			if (crew != null && crew.ids != null)
			{
				int num = ((List<System.__Canon>)(object)crew.ids).IndexOf((System.__Canon)(object)_1);
				int num2 = (int)(num & 0x80000000L);
				bool flag = num2 == 0;
				object obj3 = !flag;
				if (obj3 == null)
				{
					Crew crew2 = _0024HLwpaZ();
					if (crew2 != null && crew2.names != null)
					{
						return (string)(object)((List<System.__Canon>)(object)crew2.names)[num];
					}
				}
				else
				{
					ulong num3 = _0024CCyOOM._0024qMpZIU(_1);
					if (obj2 != null)
					{
						List<_0024PUFaqz._0024MTrUOC> list = _0024PUFaqz._0024RNniif;
						// not recovered: Unmanaged memory load: [3CDA528]
						object obj4 = 0;
						object obj5 = default;
						Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
						// not recovered: Unmanaged memory load: [3CDA530]
						obj5 = 0;
						if (list != null)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)list).Find(match);
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v205 @ X0_v27 (System.__Canon)+18]
								return (string)0;
							}
							_2 = 494;
							goto IL_0293;
						}
					}
				}
			}
			return (string)(object)new NullReferenceException();
		}
		return null;
		IL_0293:
		return _0024heeIMv._0024GSIWlx(_2);
	}

	[Token(Token = "0x6000639")]
	[Address(RVA = "0x1AD94CC", Offset = "0x1AD54CC", Length = "0x2C8")]
	private Badge _0024sbwwYW(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CDA5C8]
		object obj = 0;
		object obj2 = new object();
		Badge badge;
		if (obj2 != null)
		{
			string _2 = _0024ticQTo();
			ulong num = _0024CCyOOM._0024qMpZIU(_2);
			if (num == _1)
			{
				if (~(_0024baHOvT ? 1u : 0u) != 0)
				{
					return _0024bBlagq._0024ZMneaX;
				}
				badge = Badge.Owner;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Object)+10]
				if (!_0024GLSFKg._0024ywjVay(0uL, out var _3))
				{
					List<_0024PUFaqz._0024MTrUOC> list = _0024PUFaqz._0024RNniif;
					// not recovered: Unmanaged memory load: [3CDA528]
					object obj3 = 0;
					object obj4 = default;
					Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
					// not recovered: Unmanaged memory load: [3CDA5D8]
					obj4 = 0;
					if (list != null)
					{
						System.__Canon _Canon = ((List<System.__Canon>)(object)list).Find(match);
						if (_Canon != null)
						{
							// not recovered: Unmanaged memory load: [v252 @ X0_v22 (System.__Canon)+20]
							badge = Badge.None;
						}
						else
						{
							badge = Badge.None;
						}
						if (~(_0024baHOvT ? 1u : 0u) != 0)
						{
							goto IL_02a1;
						}
						Crew crew = _0024HLwpaZ();
						if (crew != null)
						{
							// not recovered: Unmanaged memory load: [3CD9040]
							object obj5 = 0;
							object obj6 = default;
							Predicate<System.__Canon> match2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj6);
							// not recovered: Unmanaged memory load: [3CDA5D0]
							obj6 = 0;
							if (crew.ids != null)
							{
								System.__Canon _Canon2 = ((List<System.__Canon>)(object)crew.ids).Find(match2);
								if (_Canon2 != null)
								{
									Badge _4 = _0024Mzvdqy((string)(object)_Canon2);
									int num2 = _0024bBlagq._0024QIYDhP(_4);
									int num3 = _0024bBlagq._0024QIYDhP(badge);
									if (num2 > num3)
									{
										return _0024Mzvdqy((string)(object)_Canon2);
									}
								}
								goto IL_02a1;
							}
						}
					}
					goto IL_02a6;
				}
				badge = _3;
			}
			goto IL_02a1;
		}
		goto IL_02a6;
		IL_02a6:
		NullReferenceException ex = new NullReferenceException();
		return (Badge)ex;
		IL_02a1:
		return badge;
	}

	[Token(Token = "0x600063A")]
	[Address(RVA = "0x1AD979C", Offset = "0x1AD579C", Length = "0x94")]
	private bool _0024JArvWr(_0024fEzwKg._0024WpMnIc _1)
	{
		if (_1 != null)
		{
			Badge badge = _0024sbwwYW(_1._0024NFlFzU);
			object obj;
			if (badge != Badge.None)
			{
				bool flag = _0024bBlagq._0024KLHpAo(_1._0024BeEvpN, badge);
				obj = (flag ? 1 : 0) ^ 1;
			}
			else
			{
				obj = 0;
			}
			return (byte)(obj & 1) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600063B")]
	[Address(RVA = "0x1AD24BC", Offset = "0x1ACE4BC", Length = "0x2C0")]
	private void _0024hOZaRG()
	{
		Badge badge = _0024bBlagq._0024ZMneaX;
		if (badge != Badge.Owner)
		{
			return;
		}
		float time = Time.time;
		if (time < _0024EmUQrk)
		{
			return;
		}
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [3CD9368]
		object obj = 0;
		float num = time2 + 1f;
		_0024EmUQrk = num;
		object obj2 = default;
		Predicate<System.__Canon> _ = new Predicate<System.__Canon>(this, (IntPtr)obj2);
		// not recovered: Unmanaged memory load: [3CDA460]
		obj2 = 0;
		if (!_0024fEzwKg._0024tSsIWr((Predicate<_0024fEzwKg._0024WpMnIc>)_, out var _2))
		{
			return;
		}
		if (~(_2._0024GdsFEk ? 1u : 0u) == 0)
		{
			_0024asCRaI._0024ByQdil obj3 = _0024asCRaI._0024iFndCq(_2._0024NFlFzU);
			if (obj3 != null)
			{
				object obj4 = obj3._0024VaSDRw + 54;
				object obj5 = obj4 & 0xFF;
				bool flag = (nint)obj5 < 253;
				object obj6 = !flag;
				object obj7 = obj5 - 253;
				bool flag2 = obj7 == null;
				object obj8 = !flag2;
				object obj9 = obj6 & obj8;
				if (obj9 != null)
				{
					return;
				}
			}
			_0024asCRaI._0024ryRezW(_2._0024NFlFzU);
			int num2 = 0;
		}
		else
		{
			_0024asCRaI._0024ByQdil obj10 = _0024asCRaI._0024iFndCq(_2._0024NFlFzU);
			uint num3 = _0024asCRaI._0024rBVOZE;
			bool flag3 = (int)_2._0024fnLtHT < (int)num3;
			object obj11 = !flag3;
			object obj12 = _2._0024fnLtHT - num3;
			bool flag4 = obj12 == null;
			object obj13 = ~obj11;
			object obj14 = obj13 | flag4;
			if (obj14 != null)
			{
				return;
			}
			if (obj10 != null)
			{
				bool flag5 = (int)obj10._0024WpOthn < (int)_2._0024fnLtHT;
				object obj15 = !flag5;
				object obj16 = ~obj15;
				if (obj16 == null)
				{
					return;
				}
			}
			object obj17 = _2._0024fnLtHT + 1;
			int num2;
			_0024fEzwKg._0024WpMnIc obj18;
			if (obj17 != null)
			{
				uint num4 = _0024asCRaI._0024rBVOZE;
				num2 = (int)(_2._0024fnLtHT - num4);
				obj18 = _2;
			}
			else
			{
				num2 = 65535;
				obj18 = _2;
			}
			_0024asCRaI._0024dtIOJs(_2._0024NFlFzU, _2._0024iqoLve, num2, obj18._0024cTmIgK);
		}
		bool flag6 = _2._0024cTmIgK < 201;
		object obj19 = !flag6;
		object obj20 = _2._0024cTmIgK - 201;
		bool flag7 = obj20 == null;
		object obj21 = !flag7;
		object obj22 = obj19 & obj21;
		if (obj22 == null)
		{
			string text = _0024WfroyN(_2._0024pKReZN);
			bool flag8 = !_2._0024GdsFEk;
			object obj23 = !flag8;
			object obj24 = ~obj23;
			int _3 = ((obj24 != null) ? 495 : (495 + 1));
			string text2 = _0024heeIMv._0024GSIWlx(_3);
			string text3 = text + text2 + _2._0024iqoLve;
			object obj25 = this + 88;
			obj25 = text3;
			// not recovered: Method not found @1833880
			int num5 = 0;
		}
	}

	[Token(Token = "0x600063C")]
	[Address(RVA = "0x1AD90C4", Offset = "0x1AD50C4", Length = "0x3F8")]
	private unsafe Crew _0024HLwpaZ()
	{
		object obj = this + 32;
		Crew result = (Crew)obj;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			string key = _0024heeIMv._0024GSIWlx(497);
			string defaultValue = _0024heeIMv._0024GSIWlx(21);
			string json = PlayerPrefs.GetString(key, defaultValue);
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
			obj = _Canon;
			// not recovered: Method not found @1833880
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			object obj3 = 0;
			System.__Canon _Canon2 = _Canon;
			System.__Canon _Canon3 = default;
			object obj6 = default;
			List<System.__Canon>.Enumerator enumerator3 = default;
			object obj25 = default;
			object obj28 = default;
			object obj30 = default;
			object obj32 = default;
			Crew result2 = default;
			while (true)
			{
				object obj4 = obj;
				if (obj == null)
				{
					goto IL_0174;
				}
				// not recovered: Unmanaged memory load: [v401 @ X8_v17+10]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v401 @ X8_v17+10]
				bool flag2 = (nint)0 == 0;
				_Canon3 = _Canon3;
				object obj7;
				System.__Canon _Canon4;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v401 @ X8_v17+18]
					obj6 = 0;
					// not recovered: Unmanaged memory load: [v401 @ X8_v17+18]
					bool flag3 = (nint)0 == 0;
					_Canon3 = _Canon3;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v374 @ X10_v9+18]
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v295 @ X9_v23+18]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v374 @ X10_v9+18]
						bool flag4 = num == 0;
						// not recovered: Unmanaged memory load: [v374 @ X10_v9+18]
						obj7 = 0;
						_Canon4 = _Canon2;
						if (!flag4)
						{
							goto IL_0174;
						}
						goto IL_01ea;
					}
				}
				goto IL_0710;
				IL_01ea:
				// not recovered: Unmanaged memory load: [v401 @ X8_v17+38]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v401 @ X8_v17+38]
				bool flag5 = (nint)0 == 0;
				_Canon3 = _Canon3;
				obj6 = obj7;
				_Canon2 = _Canon4;
				bool flag15;
				NullReferenceException ex7;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v401 @ X8_v17+10]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v401 @ X8_v17+10]
					bool flag6 = (nint)0 == 0;
					_Canon3 = _Canon3;
					obj6 = obj7;
					_Canon2 = _Canon4;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v379 @ X9_v8+18]
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v379 @ X9_v8+18]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v402 @ X8_v18+18]
						if (num2 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v379 @ X9_v8+1C]
						object obj10 = (nint)0 + (nint)1;
						_ = 0;
						object obj11 = obj;
						bool flag7 = obj == null;
						_Canon3 = _Canon3;
						_Canon2 = _Canon4;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v403 @ X8_v23+10]
							bool flag8 = (nint)0 == 0;
							_Canon3 = _Canon3;
							_Canon2 = _Canon4;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v403 @ X8_v23+10]
								List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)0).GetEnumerator();
								// not recovered: Unmanaged memory load: [3CD4DB0]
								object obj12 = 0;
								// not recovered: Unmanaged memory load: [3CD57B0]
								object obj13 = 0;
								List<System.__Canon>.Enumerator enumerator4;
								while (enumerator.MoveNext())
								{
									object obj14 = obj;
									bool flag9 = obj == null;
									int num3 = 0;
									if (!flag9)
									{
										// not recovered: Unmanaged memory load: [v516 @ X8_v28+30]
										bool flag10 = (nint)0 == 0;
										num3 = 0;
										if (flag10)
										{
											goto IL_06b7;
										}
										// not recovered: Unmanaged memory load: [v516 @ X8_v28+38]
										List<int> list = (List<int>)0;
										obj3 = obj12;
										// not recovered: Unmanaged memory load: [v516 @ X8_v28+30]
										if (((List<System.__Canon>)0).Contains(_Canon3))
										{
											num3 = 5;
										}
										else
										{
											object obj15 = obj;
											bool flag11 = obj == null;
											num3 = (int)_Canon3;
											if (flag11)
											{
												goto IL_06d3;
											}
											// not recovered: Unmanaged memory load: [v583 @ X8_v39+20]
											bool flag12 = (nint)0 == 0;
											num3 = (int)_Canon3;
											if (flag12)
											{
												goto IL_06c5;
											}
											obj3 = obj12;
											// not recovered: Unmanaged memory load: [v583 @ X8_v39+20]
											bool flag13 = ((List<System.__Canon>)0).Contains(_Canon3);
											bool flag14 = !flag13;
											flag15 = !flag14;
											object obj16 = !flag15;
											num3 = ((obj16 != null) ? 3 : (3 + 1));
										}
										// not recovered: Unmanaged memory load: [v516 @ X8_v28+38]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+10]
											object obj17 = 0;
											object obj18 = obj13;
											// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+1C]
											obj6 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+10]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+18]
												obj6 = 0;
												// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+18]
												nint num4 = 0;
												// not recovered: Unmanaged memory load: [v621 @ X8_v36+18]
												bool flag16 = num4 < 0;
												object obj19 = !flag16;
												if (obj19 == null)
												{
													// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+18]
													object obj20 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+18]
													nint num5 = 0;
													// not recovered: Unmanaged memory load: [v621 @ X8_v36+18]
													bool flag17 = num5 < 0;
													object obj21 = !flag17;
													_Canon2 = (System.__Canon)num3;
													if (obj21 == null)
													{
														// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+10]
														nint num6 = 0;
														// not recovered: Unmanaged memory load: [v510 @ X20_v20 (System.Collections.Generic.List`1<System.Int32>)+18]
														object obj22 = num6 + 0;
														continue;
													}
													goto IL_06e9;
												}
												// not recovered: Unmanaged memory load: [v497 @ X9_v19+38]
												object obj23 = 0;
												// not recovered: Unmanaged memory load: [v509 @ X8_v37+58]
												obj3 = 0;
												// not recovered: Unmanaged memory load: [v516 @ X8_v28+38]
												((List<int>)0).AddWithResize(num3);
												continue;
											}
										}
										NullReferenceException ex = new NullReferenceException();
									}
									NullReferenceException ex2 = new NullReferenceException();
									goto IL_06b7;
									IL_06b7:
									NullReferenceException ex3 = new NullReferenceException();
									goto IL_06c5;
									IL_06c5:
									NullReferenceException ex4 = new NullReferenceException();
									goto IL_06d3;
									IL_06e9:
									IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
									_Canon3 = null;
									enumerator = enumerator3;
									enumerator4 = enumerator3;
									goto IL_0710;
									IL_06d3:
									NullReferenceException ex6 = new NullReferenceException();
									_Canon2 = (System.__Canon)num3;
									goto IL_06e9;
								}
								// not recovered: Method not found @277284C
								_Canon3 = null;
								enumerator = enumerator3;
								enumerator4 = enumerator3;
								_Canon2 = null;
								ex7 = (NullReferenceException)(&enumerator);
								goto IL_071e;
							}
						}
					}
				}
				goto IL_0710;
				IL_071e:
				// not recovered: Method not found @186C100
				flag15 = (nint)_Canon2 != 1;
				object obj24 = obj25;
				if (!flag15)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj26 = 0;
					object obj27 = obj28;
					// not recovered: Method not found @1834088
					object obj29 = obj30 & 1;
					if (obj29 != null)
					{
						// not recovered: Method not found @3AE3D80
						obj = 0;
						// not recovered: Method not found @1833880
						_Canon2 = null;
						continue;
					}
					// not recovered: Method not found @3AE3E10
					object obj31 = obj28;
					_Canon2 = (System.__Canon)(61775872 + 568);
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					obj3 = 0;
					obj24 = obj32;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return result2;
				IL_0710:
				ex7 = new NullReferenceException();
				goto IL_071e;
				IL_0174:
				// not recovered: Unmanaged memory load: [3CDA5B8]
				object obj33 = 0;
				Crew crew = new Crew();
				obj = crew;
				// not recovered: Method not found @1833880
				obj4 = obj;
				bool flag18 = obj == null;
				obj7 = obj6;
				_Canon4 = (System.__Canon)(object)crew;
				_Canon3 = _Canon3;
				_Canon2 = (System.__Canon)(object)crew;
				if (!flag18)
				{
					goto IL_01ea;
				}
				goto IL_0710;
			}
			result = (Crew)obj;
		}
		return result;
	}

	[Token(Token = "0x600063D")]
	[Address(RVA = "0x1AD999C", Offset = "0x1AD599C", Length = "0x108")]
	private string _0024cWMRXt()
	{
		_0024asCRaI._0024EpqyIR(_0024UPDycz);
		Crew crew = _0024HLwpaZ();
		if (crew != null)
		{
			Crew crew2 = _0024HLwpaZ();
			if (crew2 != null)
			{
				// not recovered: Unmanaged memory load: [3CDA5E0]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CDA5E8]
				object obj2 = 0;
				Func<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> _ = new Func<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(this, (IntPtr)obj2);
				return _0024PUFaqz._0024cCIbAE(crew.ids, crew2.names, (Func<string, Badge>)(object)_, _0024UPDycz);
			}
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600063E")]
	[Address(RVA = "0x1AD5D74", Offset = "0x1AD1D74", Length = "0x1254")]
	private unsafe void _0024kvODVT()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v97 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7CD0]
		Comparison<System.__Canon> comparison = (Comparison<System.__Canon>)0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Comparison<System.__Canon> comparison2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		List<System.__Canon>.Enumerator enumerator5;
		UnityEngine.Object obj5;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6;
		IntPtr intPtr = default;
		Crew crew;
		Badge badge2 = default;
		object obj7 = default;
		List<System.__Canon>.Enumerator enumerator9 = default;
		System.__Canon _Canon = default;
		object obj17;
		ulong num = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3;
		NullReferenceException ex2 = default;
		NullReferenceException ex3 = default;
		SessionRules sessionRules;
		object obj6;
		object obj8;
		ulong num3 = default;
		OutOfMemoryException ex5;
		List<System.__Canon>.Enumerator enumerator8;
		NullReferenceException ex6;
		string text;
		if (_0024rBVOZE)
		{
			List<_0024PUFaqz._0024MTrUOC> list = _0024PUFaqz._0024RNniif;
			bool flag = list == null;
			comparison2 = null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			Badge badge = Badge.None;
			enumerator3 = enumerator4;
			enumerator5 = (List<System.__Canon>.Enumerator)0;
			obj5 = (UnityEngine.Object)obj3;
			enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			text = (string)(nint)intPtr;
			sessionRules = this;
			crew = (Crew)66646016;
			if (!flag)
			{
				List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)list).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4D10]
				comparison = (Comparison<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CD4B78]
				obj5 = (UnityEngine.Object)0;
				comparison2 = null;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				badge = Badge.None;
				badge2 = Badge.None;
				obj6 = 0;
				NullReferenceException ex = null;
				obj7 = 0;
				obj8 = 0;
				enumerator8 = enumerator9;
				crew = (Crew)66646016;
				while (enumerator5.MoveNext())
				{
					bool flag2 = enumerator4 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					ex2 = null;
					enumerator5 = enumerator9;
					enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
					text = null;
					ex3 = (NullReferenceException)(&enumerator5);
					sessionRules = this;
					if (flag2)
					{
						goto IL_252d;
					}
					bool flag3 = badge2 == Badge.None;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						badge2 = Badge.Owner;
					}
					// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
					Crew crew2;
					if (_0024GLSFKg._0024ywjVay(0uL, out badge))
					{
						bool flag4 = obj6 == null;
						object obj10 = !flag4;
						crew = (Crew)badge;
						if (obj10 == null)
						{
							crew2 = (Crew)badge;
							goto IL_026a;
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+20]
						crew2 = (Crew)0;
						bool flag5 = obj6 == null;
						object obj11 = !flag5;
						// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+20]
						badge = Badge.None;
						// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+20]
						badge = Badge.None;
						// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+20]
						crew = (Crew)0;
						if (obj11 == null)
						{
							goto IL_026a;
						}
					}
					goto IL_27c9;
					IL_27c9:
					if (!_0024bBlagq._0024pBMqOa((Badge)crew))
					{
						continue;
					}
					goto IL_0280;
					IL_026a:
					obj6 = 1;
					crew = crew2;
					goto IL_27c9;
				}
				num = 14uL;
				// not recovered: Method not found @277284C
				OutOfMemoryException ex4 = new OutOfMemoryException();
				// not recovered: Method not found @15D4A28
				ex5 = ex4;
				text = null;
				goto IL_2767;
			}
		}
		else
		{
			Crew crew3 = _0024HLwpaZ();
			nint num2 = (nint)comparison;
			// not recovered: Unmanaged memory load: [v140 @ X8_v87 (Il2CppClass<System.Comparison`1<System.__Canon>>)+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v142 @ X8_v88+70]
			bool flag6 = (nint)0 == 0;
			comparison2 = null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			Badge badge = Badge.None;
			enumerator3 = enumerator4;
			enumerator5 = (List<System.__Canon>.Enumerator)0;
			obj5 = (UnityEngine.Object)obj3;
			enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			text = (string)(nint)intPtr;
			sessionRules = this;
			crew = crew3;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v142 @ X8_v88+70]
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator10 = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4DB0]
				_Canon = (System.__Canon)0;
				// not recovered: Unmanaged memory load: [3CD7CB0]
				obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD6E20]
				badge2 = Badge.None;
				obj7 = 0;
				comparison = null;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator11 = default;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator13 = default;
				string text2 = default;
				while (true)
				{
					bool flag7 = enumerator.MoveNext();
					bool flag8 = !flag7;
					Badge badge3 = (Badge)text2;
					Badge badge4 = (Badge)num;
					string text3 = (string)num3;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator12;
					if (!flag8)
					{
						bool flag9 = crew3 == null;
						comparison2 = null;
						enumerator = enumerator11;
						enumerator12 = enumerator4;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
						badge = Badge.None;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex2 = null;
						enumerator5 = (List<System.__Canon>.Enumerator)0;
						obj5 = obj4;
						enumerator6 = enumerator11;
						text = null;
						ex3 = (NullReferenceException)(&enumerator);
						sessionRules = this;
						crew = crew3;
						if (flag9)
						{
							break;
						}
						bool flag10 = crew3.ids == null;
						comparison2 = null;
						enumerator = enumerator11;
						enumerator12 = enumerator4;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
						badge = Badge.None;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex2 = null;
						enumerator5 = (List<System.__Canon>.Enumerator)0;
						obj5 = obj4;
						enumerator6 = enumerator11;
						text = null;
						ex3 = (NullReferenceException)(&enumerator);
						sessionRules = this;
						crew = crew3;
						if (flag10)
						{
							goto IL_251f;
						}
						num3 = (ulong)(long)_Canon;
						bool flag11 = ((List<System.__Canon>)(object)crew3.ids).Contains((System.__Canon)enumerator4);
						bool flag12 = !flag11;
						object obj13 = !flag12;
						if (obj13 != null)
						{
							continue;
						}
						bool flag13 = enumerator13 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
						comparison2 = null;
						enumerator = enumerator11;
						enumerator12 = enumerator4;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
						badge = Badge.None;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex2 = null;
						enumerator5 = (List<System.__Canon>.Enumerator)0;
						obj5 = obj4;
						enumerator6 = enumerator11;
						text = (string)enumerator4;
						ex3 = (NullReferenceException)(&enumerator);
						sessionRules = this;
						crew = crew3;
						if (flag13)
						{
							goto IL_2590;
						}
						// not recovered: Unmanaged memory load: [v1189 @ stack_-C8 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+24]
						badge4 = Badge.None;
						bool flag14 = comparison == null;
						object obj14 = !flag14;
						if (obj14 == null)
						{
							comparison = (Comparison<System.__Canon>)1;
						}
						bool flag15 = _0024asCRaI._0024ObYWNu((string)enumerator4, badge4);
						bool flag16 = !flag15;
						object obj15 = !flag16;
						num = (ulong)badge4;
						num3 = 0uL;
						if (obj15 != null)
						{
							continue;
						}
						bool flag17 = obj7 == null;
						object obj16 = !flag17;
						if (obj16 == null)
						{
							obj7 = 1;
						}
						Badge badge5 = _0024bBlagq._0024YSajSS((string)enumerator4);
						bool flag18 = badge5 == Badge.Owner;
						num = (ulong)badge4;
						num3 = 0uL;
						if (flag18)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v1189 @ stack_-C8 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
						text3 = (string)0;
						// not recovered: Unmanaged memory load: [v1189 @ stack_-C8 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+24]
						badge3 = Badge.None;
						// not recovered: Unmanaged memory load: [v1189 @ stack_-C8 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v1189 @ stack_-C8 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+24]
						_0024ZGHSUh((string)enumerator4, (string)num4, Badge.None);
					}
					// not recovered: Method not found @27AFA94
					comparison2 = null;
					enumerator = enumerator11;
					enumerator12 = enumerator4;
					text2 = (string)badge3;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					num = (ulong)badge4;
					num3 = (ulong)(long)text3;
					badge = Badge.None;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					ex2 = null;
					enumerator5 = (List<System.__Canon>.Enumerator)0;
					enumerator6 = enumerator11;
					text = null;
					ex3 = (NullReferenceException)(&enumerator);
					ex6 = (NullReferenceException)(&enumerator);
					obj17 = 20;
					sessionRules = this;
					crew = crew3;
					goto IL_33f0;
				}
				goto IL_2511;
			}
		}
		goto IL_2503;
		IL_2897:
		// not recovered: Unmanaged memory load: [v2897 @ X0_v267+8]
		text = (string)0;
		// not recovered: Indirect call: [v2897 @ X0_v267] (should have been resolved before IL gen)
		crew = null;
		Comparison<System.__Canon> comparison3 = default;
		bool flag20 = default;
		object obj26 = default;
		UnityEngine.Object obj31 = default;
		object obj20 = default;
		object obj18;
		object obj22 = default;
		while (comparison3 != null)
		{
			nint num5 = (nint)comparison3;
			// not recovered: Unmanaged memory load: [v3127 @ X8_v157 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
			obj18 = 0;
			// not recovered: Unmanaged memory load: [v3127 @ X8_v157 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_05ad;
			}
			// not recovered: Unmanaged memory load: [v3127 @ X8_v157 (Il2CppClass<System.Comparison`1<System.__Canon>>)+90]
			object obj19 = (nint)0 + (nint)8;
			bool flag19 = flag20;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v3206 @ X10_v90-8]
				obj20 = 0;
				// not recovered: Unmanaged memory load: [v3206 @ X10_v90-8]
				object obj21 = 0 - comparison;
				// not recovered: Unmanaged memory load: [v3206 @ X10_v90-8]
				if (0 == (nint)comparison)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v3127 @ X8_v157 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
				obj18 = -1;
				obj21 = obj18 - 1;
				bool flag21 = obj21 == null;
				obj22 = obj19 + 16;
				flag20 = (nint)obj18 != 1;
				flag19 = flag20;
				obj19 = obj22;
				if (flag20)
				{
					continue;
				}
				goto IL_05ad;
			}
			obj18 = obj19;
			object obj23 = num5 + obj19;
			object obj24 = obj23 + 304;
			flag20 = flag19;
			obj22 = obj19;
			goto IL_290b;
			IL_05ad:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_290b;
			IL_290b:
			// not recovered: Unmanaged memory load: [v3268 @ X0_v272+8]
			text = (string)0;
			// not recovered: Indirect call: [v3268 @ X0_v272] (should have been resolved before IL gen)
			object obj25 = obj26 & 1;
			if (obj25 != null)
			{
				if (comparison3 == null)
				{
					goto IL_0ec0;
				}
				nint num6 = (nint)comparison3;
				// not recovered: Unmanaged memory load: [v3456 @ X8_v167 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
				object obj27 = 0;
				// not recovered: Unmanaged memory load: [3CD5138]
				obj22 = 0;
				// not recovered: Unmanaged memory load: [v3456 @ X8_v167 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_06fa;
				}
				// not recovered: Unmanaged memory load: [v3456 @ X8_v167 (Il2CppClass<System.Comparison`1<System.__Canon>>)+90]
				object obj28 = (nint)0 + (nint)8;
				bool flag22 = flag20;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v3581 @ X10_v85-8]
					obj20 = 0;
					// not recovered: Unmanaged memory load: [v3581 @ X10_v85-8]
					object obj21 = 0 - obj22;
					// not recovered: Unmanaged memory load: [v3581 @ X10_v85-8]
					if (0 == (nint)obj22)
					{
						break;
					}
					obj27--;
					obj21 = obj27 - 1;
					bool flag21 = obj21 == null;
					obj22 = obj28 + 16;
					flag20 = (nint)obj27 != 1;
					flag22 = flag20;
					obj28 = obj22;
					if (flag20)
					{
						continue;
					}
					goto IL_06fa;
				}
				object obj29 = num6 + obj28;
				object obj30 = obj29 + 304;
				flag20 = flag22;
				obj22 = obj28;
				goto IL_29a0;
			}
			goto IL_2ce5;
			IL_29a0:
			// not recovered: Indirect call: [v3631 @ X0_v284] (should have been resolved before IL gen)
			bool flag23 = obj31;
			bool flag24 = !flag23;
			text = null;
			if (flag24)
			{
				continue;
			}
			if ((object)obj31 != null)
			{
				bool flag25 = obj7 == null;
				object obj32 = !flag25;
				if (obj32 == null)
				{
					obj7 = 1;
				}
				// not recovered: Unmanaged memory load: [v3635 @ X0_v286 (UnityEngine.Object)+20]
				ulong num7 = _0024CCyOOM._0024qMpZIU((string)0);
				// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
				object obj21 = num7 - 0;
				bool flag21 = obj21 == null;
				// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
				flag20 = num7 != 0;
				// not recovered: Unmanaged memory load: [v3635 @ X0_v286 (UnityEngine.Object)+20]
				num = 0uL;
				text = null;
				if (!flag20)
				{
					// not recovered: Unmanaged memory load: [v3635 @ X0_v286 (UnityEngine.Object)+20]
					crew = (Crew)0;
					// not recovered: Unmanaged memory load: [v3635 @ X0_v286 (UnityEngine.Object)+20]
					num = 0uL;
					text = null;
				}
				continue;
			}
			goto IL_0f1e;
			IL_06fa:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_29a0;
		}
		NullReferenceException ex7 = new NullReferenceException();
		comparison2 = comparison3;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		NullReferenceException ex8 = null;
		NullReferenceException ex9 = null;
		object obj33 = (object)(&comparison2);
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
		ex3 = (NullReferenceException)(&enumerator5);
		sessionRules = this;
		goto IL_33b2;
		IL_2f56:
		// not recovered: Unmanaged memory load: [v2557 @ X0_v47+8]
		text = (string)0;
		// not recovered: Indirect call: [v2557 @ X0_v47] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		num = 0uL;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj6 = 0;
		Comparison<System.__Canon> comparison4 = default;
		object obj40 = default;
		UnityEngine.Object obj45 = default;
		while (true)
		{
			bool flag26 = comparison4 == null;
			comparison2 = comparison4;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			obj5 = obj4;
			ex3 = (NullReferenceException)(&comparison2);
			comparison = comparison4;
			if (flag26)
			{
				break;
			}
			nint num8 = (nint)comparison4;
			// not recovered: Unmanaged memory load: [v2804 @ X8_v31 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [v2804 @ X8_v31 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_1b04;
			}
			// not recovered: Unmanaged memory load: [v2804 @ X8_v31 (Il2CppClass<System.Comparison`1<System.__Canon>>)+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag27 = flag20;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v3080 @ X10_v27-8]
				obj20 = 0;
				// not recovered: Unmanaged memory load: [v3080 @ X10_v27-8]
				object obj36 = 0 - ((ulong*)num)->m_value;
				// not recovered: Unmanaged memory load: [v3080 @ X10_v27-8]
				if (0 == ((ulong*)num)->m_value)
				{
					break;
				}
				obj34--;
				obj36 = obj34 - 1;
				bool flag28 = obj36 == null;
				obj22 = obj35 + 16;
				flag20 = (nint)obj34 != 1;
				flag27 = flag20;
				obj35 = obj22;
				if (flag20)
				{
					continue;
				}
				goto IL_1b04;
			}
			object obj37 = num8 + obj35;
			object obj38 = obj37 + 304;
			flag20 = flag27;
			obj22 = obj35;
			goto IL_30f7;
			IL_1b04:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_30f7;
			IL_30f7:
			// not recovered: Unmanaged memory load: [v3141 @ X0_v51+8]
			text = (string)0;
			// not recovered: Indirect call: [v3141 @ X0_v51] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			if (obj39 != null)
			{
				bool flag29 = comparison4 == null;
				comparison2 = comparison4;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				ex2 = null;
				obj5 = obj4;
				ex3 = (NullReferenceException)(&comparison2);
				comparison = comparison4;
				if (flag29)
				{
					goto IL_2557;
				}
				nint num9 = (nint)comparison4;
				// not recovered: Unmanaged memory load: [v3236 @ X8_v41 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v3236 @ X8_v41 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_1c67;
				}
				// not recovered: Unmanaged memory load: [v3236 @ X8_v41 (Il2CppClass<System.Comparison`1<System.__Canon>>)+90]
				object obj42 = (nint)0 + (nint)8;
				bool flag30 = flag20;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v3407 @ X10_v22-8]
					obj20 = 0;
					// not recovered: Unmanaged memory load: [v3407 @ X10_v22-8]
					object obj36 = 0 - obj6;
					// not recovered: Unmanaged memory load: [v3407 @ X10_v22-8]
					if (0 == (nint)obj6)
					{
						break;
					}
					obj41--;
					obj36 = obj41 - 1;
					bool flag28 = obj36 == null;
					obj22 = obj42 + 16;
					flag20 = (nint)obj41 != 1;
					flag30 = flag20;
					obj42 = obj22;
					if (flag20)
					{
						continue;
					}
					goto IL_1c67;
				}
				object obj43 = num9 + obj42;
				object obj44 = obj43 + 304;
				flag20 = flag30;
				obj22 = obj42;
				goto IL_318c;
			}
			goto IL_3385;
			IL_318c:
			// not recovered: Indirect call: [v3473 @ X0_v62] (should have been resolved before IL gen)
			bool flag31 = obj45;
			bool flag32 = !flag31;
			text = null;
			if (flag32)
			{
				continue;
			}
			bool flag33 = (object)obj45 == null;
			comparison2 = comparison4;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			obj5 = obj4;
			enumerator8 = (List<System.__Canon>.Enumerator)enumerator6;
			text = null;
			ex3 = (NullReferenceException)(&comparison2);
			comparison = (Comparison<System.__Canon>)(object)obj45;
			if (flag33)
			{
				goto IL_2626;
			}
			bool flag34 = obj7 == null;
			object obj46 = !flag34;
			if (obj46 == null)
			{
				obj7 = 1;
			}
			// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
			Badge _ = _0024bBlagq._0024YSajSS((string)0);
			bool flag35 = _0024bBlagq._0024pBMqOa(_);
			bool flag36 = !flag35;
			text = null;
			if (flag36)
			{
				continue;
			}
			bool flag37 = crew == null;
			comparison2 = comparison4;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			obj5 = obj4;
			enumerator8 = (List<System.__Canon>.Enumerator)enumerator6;
			text = null;
			ex3 = (NullReferenceException)(&comparison2);
			comparison = (Comparison<System.__Canon>)(object)obj45;
			if (flag37)
			{
				goto IL_2634;
			}
			bool flag38 = crew.ids == null;
			comparison2 = comparison4;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			obj5 = obj4;
			text = null;
			ex3 = (NullReferenceException)(&comparison2);
			comparison = (Comparison<System.__Canon>)(object)obj45;
			if (!flag38)
			{
				num3 = (ulong)(long)_Canon;
				List<string> ids = crew.ids;
				// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
				bool flag39 = ((List<System.__Canon>)(object)ids).Contains((System.__Canon)0);
				bool flag40 = !flag39;
				object obj47 = !flag40;
				// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
				text = (string)0;
				if (obj47 == null)
				{
					// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
					Badge badge6 = _0024bBlagq._0024YSajSS((string)0);
					SessionRules sessionRules2 = sessionRules;
					// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+28]
					sessionRules2._0024ZGHSUh((string)num10, (string)0, badge6);
					string text2 = (string)badge6;
					// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+28]
					num3 = 0uL;
					// not recovered: Unmanaged memory load: [v3477 @ X0_v64 (UnityEngine.Object)+20]
					text = (string)0;
				}
				continue;
			}
			goto IL_264a;
			IL_1c67:
			// not recovered: Method not found @186D9C8
			num3 = 0uL;
			goto IL_318c;
		}
		goto IL_2549;
		IL_150d:
		// not recovered: Method not found @186D9C8
		num3 = 0uL;
		goto IL_2f56;
		IL_34d2:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		ex5 = ex10;
		enumerator8 = (List<System.__Canon>.Enumerator)enumerator6;
		goto IL_33e1;
		IL_3254:
		ex3 = (NullReferenceException)(&comparison2);
		goto IL_34d2;
		IL_3285:
		// not recovered: Unmanaged memory load: [v3562 @ X0_v56+8]
		text = (string)0;
		// not recovered: Indirect call: [v3562 @ X0_v56] (should have been resolved before IL gen)
		goto IL_3254;
		IL_1f65:
		// not recovered: Method not found @186D9C8
		num3 = 0uL;
		goto IL_3285;
		IL_2581:
		// not recovered: Method not found @186C100
		goto IL_2590;
		IL_0ec0:
		ex7 = new NullReferenceException();
		comparison2 = comparison3;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex8 = null;
		ex9 = null;
		obj33 = (object)(&comparison2);
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
		ex3 = (NullReferenceException)(&enumerator5);
		sessionRules = this;
		goto IL_33b2;
		IL_25ac:
		NullReferenceException ex11 = new NullReferenceException();
		// not recovered: Method not found @186C100
		goto IL_25c9;
		IL_0878:
		// not recovered: Method not found @186D9C8
		num3 = 0uL;
		goto IL_2afc;
		IL_2a72:
		comparison2 = comparison3;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex8 = null;
		ex9 = null;
		obj33 = (object)(&comparison2);
		num = 6uL;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		ex3 = (NullReferenceException)(&enumerator5);
		sessionRules = this;
		comparison2 = comparison3;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex8 = null;
		ex9 = null;
		obj33 = (object)(&comparison2);
		num = 6uL;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		ex3 = (NullReferenceException)(&enumerator5);
		NullReferenceException ex12 = null;
		sessionRules = this;
		goto IL_2609;
		IL_3385:
		NullReferenceException ex13 = (NullReferenceException)(&comparison2);
		comparison = (Comparison<System.__Canon>)(object)ex13;
		if (ex13 == null)
		{
			goto IL_3254;
		}
		nint num11 = (nint)comparison;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj22 = 0;
		// not recovered: Unmanaged memory load: [v3306 @ X8_v37 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v3306 @ X8_v37 (Il2CppClass<System.Comparison`1<System.__Canon>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_1f65;
		}
		// not recovered: Unmanaged memory load: [v3306 @ X8_v37 (Il2CppClass<System.Comparison`1<System.__Canon>>)+90]
		object obj49 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v3489 @ X10_v16-8]
			if (0 == (nint)obj22)
			{
				break;
			}
			obj48--;
			obj22 = obj49 + 16;
			bool flag41 = (nint)obj48 != 1;
			obj49 = obj22;
			if (flag41)
			{
				continue;
			}
			goto IL_1f65;
		}
		object obj50 = num11 + obj49;
		object obj51 = obj50 + 304;
		obj22 = obj49;
		goto IL_3285;
		IL_2590:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_259e;
		IL_25fb:
		ex12 = new NullReferenceException();
		goto IL_2609;
		IL_0443:
		// not recovered: Method not found @186D9C8
		num3 = 0uL;
		goto IL_2897;
		IL_259e:
		OutOfMemoryException ex15 = new OutOfMemoryException();
		goto IL_25ac;
		IL_25ed:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_25fb;
		IL_2626:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_2634;
		IL_2767:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_2634:
		NullReferenceException ex18 = new NullReferenceException();
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
		goto IL_264a;
		IL_2557:
		NullReferenceException ex19 = new NullReferenceException();
		NullReferenceException ex20 = new NullReferenceException();
		ex6 = new NullReferenceException();
		goto IL_2581;
		IL_2549:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_2557;
		IL_2511:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_251f;
		IL_251f:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_252d;
		IL_252d:
		NullReferenceException ex24 = new NullReferenceException();
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_2549;
		IL_33f0:
		bool flag42 = enumerator3 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj52 = !flag42;
		obj5 = obj4;
		if (obj52 == null)
		{
			object obj36 = obj17 - 20;
			if ((nint)obj17 != 20)
			{
				bool flag43 = obj17 == null;
				object obj53 = !flag43;
				if (obj53 != null)
				{
					return;
				}
			}
			bool flag44 = obj4;
			bool flag45 = !flag44;
			text = null;
			if (!flag45)
			{
				bool flag46 = (object)obj4 == null;
				obj5 = obj4;
				text = null;
				if (!flag46)
				{
					IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)obj4)._0024IVYkWz;
					bool flag47 = enumerable == null;
					obj5 = obj4;
					text = null;
					if (!flag47)
					{
						nint num12 = (nint)enumerable;
						// not recovered: Unmanaged memory load: [3CD5130]
						obj22 = 0;
						// not recovered: Unmanaged memory load: [v2268 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
						object obj54 = 0;
						// not recovered: Unmanaged memory load: [v2268 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
						if ((nint)0 == 0)
						{
							goto IL_150d;
						}
						// not recovered: Unmanaged memory load: [v2268 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
						object obj55 = (nint)0 + (nint)8;
						bool flag48 = flag20;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v2446 @ X10_v32-8]
							obj20 = 0;
							// not recovered: Unmanaged memory load: [v2446 @ X10_v32-8]
							obj36 = 0 - obj22;
							// not recovered: Unmanaged memory load: [v2446 @ X10_v32-8]
							if (0 == (nint)obj22)
							{
								break;
							}
							obj54--;
							obj36 = obj54 - 1;
							bool flag28 = obj36 == null;
							obj22 = obj55 + 16;
							flag20 = (nint)obj54 != 1;
							flag48 = flag20;
							obj55 = obj22;
							if (flag20)
							{
								continue;
							}
							goto IL_150d;
						}
						object obj56 = num12 + obj55;
						object obj57 = obj56 + 304;
						flag20 = flag48;
						obj22 = obj55;
						goto IL_2f56;
					}
				}
			}
			else
			{
				bool flag49 = crew == null;
				obj5 = obj4;
				if (!flag49)
				{
					// not recovered: Unmanaged memory load: [3CD9040]
					object obj58 = 0;
					object obj59 = default;
					Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(sessionRules, (IntPtr)obj59);
					// not recovered: Unmanaged memory load: [3CDA4F8]
					obj59 = 0;
					bool flag50 = crew.ids == null;
					string text2 = null;
					num3 = (ulong)(long)obj59;
					obj5 = obj4;
					text = (string)(object)sessionRules;
					comparison = (Comparison<System.__Canon>)(object)crew.ids;
					if (!flag50)
					{
						System.__Canon _Canon2 = ((List<System.__Canon>)(object)crew.ids).Find(predicate);
						bool flag51 = _Canon2 == null;
						text2 = null;
						num3 = 0uL;
						text = (string)(object)predicate;
						if (!flag51)
						{
							sessionRules._0024ZGHSUh((string)(object)_Canon2, null);
							text2 = (string)3;
							num3 = 0uL;
							text = (string)(object)_Canon2;
						}
						List<System.__Canon> ids2 = (List<System.__Canon>)(object)crew.ids;
						bool flag52 = crew.ids == null;
						obj5 = obj4;
						comparison = (Comparison<System.__Canon>)(object)crew.ids;
						if (!flag52)
						{
							// not recovered: Unmanaged memory load: [3CD4B78]
							obj7 = 0;
							Badge badge8 = default;
							Badge badge7 = badge8;
							string text4 = text2;
							string text6 = default;
							string text5 = text6;
							System.__Canon _Canon3 = _Canon;
							ulong num13 = num;
							Badge badge9 = badge2;
							object obj60 = 0;
							int num14 = 0;
							object obj62 = default;
							object obj64;
							do
							{
								bool flag53 = num14 >= ids2._size;
								badge8 = badge7;
								text6 = text5;
								_Canon = _Canon3;
								num = num13;
								badge2 = badge9;
								obj6 = obj60;
								obj5 = obj4;
								if (flag53)
								{
									// not recovered: Unmanaged memory load: [3CDA4E0]
									object obj61 = 0;
									sessionRules = (SessionRules)(object)sessionRules._0024yUhhkf;
									Comparison<System.__Canon> comparison5 = new Comparison<System.__Canon>(null, (IntPtr)obj62);
									// not recovered: Unmanaged memory load: [3CDA500]
									obj62 = 0;
									bool flag54 = sessionRules._0024yUhhkf == null;
									text2 = null;
									num3 = (ulong)(long)obj62;
									text = null;
									comparison = comparison5;
									if (flag54)
									{
										break;
									}
									((List<System.__Canon>)(object)sessionRules._0024yUhhkf).Sort(comparison5);
									return;
								}
								System.__Canon _Canon4 = ids2[num14];
								bool flag55 = crew.ids == null;
								badge8 = badge7;
								text2 = text4;
								text6 = text5;
								_Canon = _Canon3;
								num = num13;
								num3 = 0uL;
								badge2 = badge9;
								obj6 = obj60;
								obj5 = obj4;
								text = (string)num14;
								comparison = (Comparison<System.__Canon>)num14;
								if (flag55)
								{
									break;
								}
								System.__Canon _Canon5 = ((List<System.__Canon>)(object)crew.ids)[num14];
								bool flag56 = obj60 == null;
								object obj63 = !flag56;
								if (obj63 == null)
								{
									obj60 = 1;
								}
								ulong num15 = _0024CCyOOM._0024qMpZIU((string)(object)_Canon5);
								bool flag57 = crew.names == null;
								badge8 = badge7;
								text2 = text4;
								text6 = text5;
								_Canon = _Canon3;
								num = (ulong)(long)_Canon5;
								num3 = 0uL;
								badge2 = badge9;
								obj6 = obj60;
								obj5 = obj4;
								text = null;
								comparison = (Comparison<System.__Canon>)num14;
								if (flag57)
								{
									break;
								}
								System.__Canon _Canon6 = ((List<System.__Canon>)(object)crew.names)[num14];
								bool flag58 = crew.ids == null;
								badge8 = badge7;
								text2 = text4;
								text6 = text5;
								_Canon = _Canon3;
								num = num15;
								num3 = 0uL;
								badge2 = badge9;
								obj6 = obj60;
								obj5 = obj4;
								text = (string)num14;
								comparison = (Comparison<System.__Canon>)num14;
								if (flag58)
								{
									break;
								}
								System.__Canon _Canon7 = ((List<System.__Canon>)(object)crew.ids)[num14];
								Badge badge10 = sessionRules._0024Mzvdqy((string)(object)_Canon7);
								bool flag59 = crew.ids == null;
								badge8 = badge7;
								text2 = text4;
								text6 = text5;
								_Canon = _Canon6;
								num = num15;
								num3 = 0uL;
								badge2 = badge9;
								obj6 = obj60;
								obj5 = obj4;
								text = (string)(object)_Canon7;
								comparison = (Comparison<System.__Canon>)num14;
								if (flag59)
								{
									break;
								}
								System.__Canon _2 = ((List<System.__Canon>)(object)crew.ids)[num14];
								string text7 = _0024eFwuGP((string)(object)_2);
								sessionRules._0024ttzEAt((string)(object)_Canon4, num15, (string)(object)_Canon6, badge10, text7);
								ids2 = (List<System.__Canon>)(object)crew.ids;
								comparison = (Comparison<System.__Canon>)(num14 + 1);
								bool flag60 = crew.ids == null;
								obj64 = !flag60;
								badge8 = badge10;
								text2 = (string)(object)_Canon6;
								text6 = text7;
								_Canon = _Canon6;
								num = num15;
								num3 = num15;
								badge2 = badge10;
								obj6 = obj60;
								obj5 = obj4;
								text = (string)(object)_Canon4;
								badge7 = badge10;
								text4 = (string)(object)_Canon6;
								text5 = text7;
								_Canon3 = _Canon6;
								num13 = num15;
								badge9 = badge10;
								num14 = (int)comparison;
							}
							while (obj64 != null);
						}
					}
				}
			}
			goto IL_2503;
		}
		goto IL_2581;
		IL_2503:
		NullReferenceException ex26 = new NullReferenceException();
		goto IL_2511;
		IL_0280:
		bool flag61 = 1 == 0;
		object obj65 = !flag61;
		if (obj65 == null)
		{
		}
		if ((bool)obj4)
		{
			bool flag62 = (object)obj4 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			enumerator5 = enumerator9;
			text = null;
			ex3 = (NullReferenceException)(&enumerator5);
			sessionRules = this;
			if (flag62)
			{
				goto IL_25ed;
			}
			IEnumerable<RemotePlayer> enumerable2 = ((PlayerNetwork)obj4)._0024IVYkWz;
			bool flag63 = enumerable2 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			enumerator5 = enumerator9;
			text = null;
			ex3 = (NullReferenceException)(&enumerator5);
			sessionRules = this;
			crew = (Crew)enumerable2;
			if (flag63)
			{
				goto IL_25fb;
			}
			nint num16 = (nint)enumerable2;
			// not recovered: Unmanaged memory load: [v2520 @ X8_v152 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
			object obj66 = 0;
			// not recovered: Unmanaged memory load: [3CD5130]
			obj22 = 0;
			// not recovered: Unmanaged memory load: [v2520 @ X8_v152 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0443;
			}
			// not recovered: Unmanaged memory load: [v2520 @ X8_v152 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
			object obj67 = (nint)0 + (nint)8;
			bool flag64 = flag20;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2775 @ X10_v95-8]
				obj20 = 0;
				// not recovered: Unmanaged memory load: [v2775 @ X10_v95-8]
				object obj21 = 0 - obj22;
				// not recovered: Unmanaged memory load: [v2775 @ X10_v95-8]
				if (0 == (nint)obj22)
				{
					break;
				}
				obj66--;
				obj21 = obj66 - 1;
				bool flag21 = obj21 == null;
				obj22 = obj67 + 16;
				flag20 = (nint)obj66 != 1;
				flag64 = flag20;
				obj67 = obj22;
				if (flag20)
				{
					continue;
				}
				goto IL_0443;
			}
			object obj68 = num16 + obj67;
			object obj69 = obj68 + 304;
			flag20 = flag64;
			obj22 = obj67;
			goto IL_2897;
		}
		object obj70 = obj20;
		NullReferenceException ex27 = ex8;
		string text8 = (string)(object)ex9;
		object obj71 = obj33;
		ulong num17 = num;
		ulong num18 = num3;
		object obj72 = obj22;
		object obj73 = obj7;
		Crew crew4 = null;
		// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
		obj5 = (UnityEngine.Object)0;
		string _3 = _0024ticQTo();
		bool flag65 = obj73 == null;
		object obj74 = !flag65;
		if (obj74 == null)
		{
			obj73 = 1;
		}
		ulong num19 = _0024CCyOOM._0024qMpZIU(_3);
		// not recovered: Unmanaged memory load: [3CD7CD0]
		object obj75 = 0;
		object obj76 = obj75;
		bool flag66 = obj8 == null;
		object obj77 = !flag66;
		if (obj77 == null)
		{
			obj8 = 1;
		}
		// not recovered: Unmanaged memory load: [v2790 @ X0_v259+98]
		object obj78 = 0;
		// not recovered: Unmanaged memory load: [v2161 @ X8_v128+70]
		bool flag67 = (nint)0 == 0;
		obj20 = obj70;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex8 = ex27;
		ex9 = (NullReferenceException)(object)text8;
		obj33 = obj71;
		_Canon = (System.__Canon)num19;
		num = num17;
		num3 = num18;
		obj22 = obj72;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		obj7 = obj73;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
		text = null;
		ex3 = (NullReferenceException)(&enumerator5);
		sessionRules = this;
		crew = crew4;
		if (!flag67)
		{
			// not recovered: Unmanaged memory load: [3CDA4E8]
			object obj79 = 0;
			text = (string)obj79;
			// not recovered: Unmanaged memory load: [v2161 @ X8_v128+70]
			Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)0).Keys;
			bool flag68 = keys == null;
			obj20 = obj70;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex8 = ex27;
			ex9 = (NullReferenceException)(object)text8;
			obj33 = obj71;
			_Canon = (System.__Canon)num19;
			num = num17;
			num3 = num18;
			obj22 = obj72;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex2 = null;
			enumerator5 = enumerator9;
			obj7 = obj73;
			enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
			ex3 = (NullReferenceException)(&enumerator5);
			sessionRules = this;
			crew = crew4;
			if (!flag68)
			{
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator14 = keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					bool flag69 = crew4 == null;
					object obj80 = !flag69;
					if (obj80 == null)
					{
						ulong num20 = _0024CCyOOM._0024qMpZIU(text8);
						// not recovered: Unmanaged memory load: [v352 @ stack_-110 (System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>+Enumerator<System.__Canon, System.__Canon>)+10]
						crew4 = (Crew)(object)((num20 != 0) ? null : text8);
					}
				}
				// not recovered: Method not found @27B03C4
				obj20 = obj70;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				ex8 = null;
				List<System.__Canon>.Enumerator enumerator15 = default;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)enumerator15;
				ex9 = null;
				obj33 = (object)(&enumerator2);
				_Canon = (System.__Canon)num19;
				num = 11uL;
				num3 = num18;
				obj22 = obj72;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				ex2 = null;
				enumerator5 = enumerator9;
				obj7 = obj73;
				enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator15;
				text = null;
				ex3 = (NullReferenceException)(&enumerator5);
				sessionRules = this;
				crew = crew4;
				goto IL_259e;
			}
			goto IL_25ac;
		}
		goto IL_25c9;
		IL_25c9:
		NullReferenceException ex28 = new NullReferenceException();
		enumerator8 = (List<System.__Canon>.Enumerator)enumerator6;
		NullReferenceException ex29 = new NullReferenceException();
		goto IL_25ed;
		IL_2609:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex30 = new OutOfMemoryException();
		goto IL_2626;
		IL_33b2:
		flag20 = (nint)text != 2;
		NullReferenceException ex31;
		if (!flag20)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex31 = ex2;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
		}
		else
		{
			flag20 = (nint)text != 1;
			ex5 = (OutOfMemoryException)(object)ex7;
			enumerator8 = (List<System.__Canon>.Enumerator)enumerator6;
			if (flag20)
			{
				goto IL_33e1;
			}
			// not recovered: Method not found @3AE3D70
			object obj81 = default;
			ex31 = (NullReferenceException)obj81;
			// not recovered: Method not found @3AE3D80
			ex2 = (NullReferenceException)obj81;
		}
		// not recovered: Method not found @27AFA94
		bool flag70 = ex31 == null;
		object obj82 = !flag70;
		if (obj82 == null)
		{
			obj4 = obj5;
			text = null;
			ex6 = ex3;
			obj17 = 0;
			goto IL_33f0;
		}
		text = null;
		goto IL_34d2;
		IL_33e1:
		// not recovered: Method not found @15D4A28
		goto IL_2767;
		IL_0f1e:
		ex7 = new NullReferenceException();
		comparison2 = comparison3;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex8 = null;
		ex9 = null;
		obj33 = (object)(&comparison2);
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		ex2 = null;
		enumerator5 = enumerator9;
		enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)enumerator8;
		text = null;
		ex3 = (NullReferenceException)(&enumerator5);
		sessionRules = this;
		goto IL_33b2;
		IL_2afc:
		// not recovered: Unmanaged memory load: [v3666 @ X0_v277+8]
		text = (string)0;
		// not recovered: Indirect call: [v3666 @ X0_v277] (should have been resolved before IL gen)
		goto IL_2a72;
		IL_264a:
		ex7 = new NullReferenceException();
		goto IL_33b2;
		IL_2ce5:
		object obj83 = (object)(&comparison2);
		object obj84 = obj83;
		if (obj83 == null)
		{
			goto IL_2a72;
		}
		object obj85 = obj84;
		// not recovered: Unmanaged memory load: [v3530 @ X8_v163+126]
		obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj22 = 0;
		// not recovered: Unmanaged memory load: [v3530 @ X8_v163+126]
		if ((nint)0 == 0)
		{
			goto IL_0878;
		}
		// not recovered: Unmanaged memory load: [v3530 @ X8_v163+90]
		object obj86 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v3647 @ X10_v77-8]
			obj20 = 0;
			// not recovered: Unmanaged memory load: [v3647 @ X10_v77-8]
			if (0 == (nint)obj22)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v3530 @ X8_v163+126]
			obj18 = -1;
			obj22 = obj86 + 16;
			bool flag71 = (nint)obj18 != 1;
			obj86 = obj22;
			if (flag71)
			{
				continue;
			}
			goto IL_0878;
		}
		obj18 = obj86;
		object obj87 = obj85 + obj86;
		object obj88 = obj87 + 304;
		obj22 = obj86;
		goto IL_2afc;
	}

	[Token(Token = "0x600063F")]
	[Address(RVA = "0x1AD9E20", Offset = "0x1AD5E20", Length = "0x10C")]
	private void _0024ttzEAt(string _1, ulong _2, string _3, Badge _4, string _5)
	{
		string text = _0024bBlagq._0024OpCBuu(_4);
		string text2 = _0024heeIMv._0024GSIWlx(472);
		string text3 = _0024heeIMv._0024GSIWlx(402);
		string _6 = text + text2 + _5 + text3;
		_0024HMoClb obj = _0024PbQjsq(_1, _2, _3, _6);
		obj._0024sfPdmB = _4;
	}

	[Token(Token = "0x6000640")]
	[Address(RVA = "0x1ADA394", Offset = "0x1AD6394", Length = "0xC4")]
	private static int _0024gsvfwg(_0024HMoClb _1, _0024HMoClb _2)
	{
		if (_1 != null)
		{
			int num = _0024navGjn(_1._0024QTYMNT);
			if (_2 != null)
			{
				int value = _0024navGjn(_2._0024QTYMNT);
				int num3 = default;
				int num2 = num3.CompareTo(value);
				bool flag = num2 == 0;
				object obj = !flag;
				if (obj == null)
				{
					int num4 = _0024bBlagq._0024QIYDhP(_2._0024sfPdmB);
					int value2 = _0024bBlagq._0024QIYDhP(_1._0024sfPdmB);
					num2 = num3.CompareTo(value2);
				}
				return num2;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6000641")]
	[Address(RVA = "0x1AD9F34", Offset = "0x1AD5F34", Length = "0x138")]
	private static int _0024navGjn(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v15+DC]
		if ((nint)0 != 0)
		{
			bool flag = _1 == null;
			object obj3 = !flag;
			if (obj3 != null)
			{
				goto IL_006c;
			}
		}
		else
		{
			obj2 = obj;
			if (_1 != null)
			{
				goto IL_006c;
			}
		}
		goto IL_011b;
		IL_011b:
		string text = _0024fEzwKg._0024fvhcyL(_1);
		if (text == null)
		{
			return 1 + 1;
		}
		return 1;
		IL_006c:
		// not recovered: Unmanaged memory load: [v66 @ X0_v15+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4)
		{
			if (obj4 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			}
			RemotePlayer remotePlayer = ((PlayerNetwork)obj4)._0024AynqvE(_1);
			if ((bool)remotePlayer)
			{
				return 0;
			}
		}
		goto IL_011b;
	}

	[Token(Token = "0x6000642")]
	[Address(RVA = "0x1AD9D28", Offset = "0x1AD5D28", Length = "0xF8")]
	private static string _0024eFwuGP(string _1)
	{
		int _2;
		switch (_0024navGjn(_1))
		{
		case 1:
		{
			string text = _0024heeIMv._0024GSIWlx(500);
			string text2 = _0024fEzwKg._0024fvhcyL(_1);
			string text3 = _0024heeIMv._0024GSIWlx(15);
			return text + text2 + text3;
		}
		case 0:
			_2 = 489;
			break;
		default:
			_2 = 499;
			break;
		}
		return _0024heeIMv._0024GSIWlx(_2);
	}

	[Token(Token = "0x6000644")]
	[Address(RVA = "0x1AD8BA8", Offset = "0x1AD4BA8", Length = "0x78")]
	public bool _0024upEjhp(string _1)
	{
		if (_1 != null)
		{
			Crew crew = _0024HLwpaZ();
			if (crew != null && crew.ids != null)
			{
				return ((List<System.__Canon>)(object)crew.ids).Contains((System.__Canon)(object)_1);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000647")]
	[Address(RVA = "0x1ADA6EC", Offset = "0x1AD66EC", Length = "0xD8")]
	public bool _0024oaMVOp(Badge _1)
	{
		if (~(_0024baHOvT ? 1u : 0u) != 0)
		{
			if (_0024rBVOZE)
			{
				int num = _0024bBlagq._0024QIYDhP(_1);
				Badge _2 = _0024bBlagq._0024ZMneaX;
				int num2 = _0024bBlagq._0024QIYDhP(_2);
				if (num < num2)
				{
					goto IL_0005;
				}
				if (_1 == Badge.Mod)
				{
					goto IL_00ca;
				}
			}
			else if (_1 == Badge.Mod)
			{
				goto IL_00ca;
			}
			return false;
		}
		goto IL_0005;
		IL_00ca:
		return _0024bBlagq._0024qpRVuG;
		IL_0005:
		return true;
	}

	[Token(Token = "0x6000648")]
	[Address(RVA = "0x1ADA7C4", Offset = "0x1AD67C4", Length = "0x78")]
	public bool _0024KJGWkx(string _1)
	{
		if (_1 != null)
		{
			Crew crew = _0024HLwpaZ();
			if (crew != null && crew.givers != null)
			{
				return ((List<System.__Canon>)(object)crew.givers).Contains((System.__Canon)(object)_1);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000649")]
	[Address(RVA = "0x1ADA83C", Offset = "0x1AD683C", Length = "0x70")]
	public bool _0024wffNvM(string _1)
	{
		if (_1 != null)
		{
			return _0024asCRaI._0024ObYWNu(_1, Badge.Creator);
		}
		return false;
	}

	[Token(Token = "0x600064A")]
	[Address(RVA = "0x1ADA8AC", Offset = "0x1AD68AC", Length = "0x1CC")]
	private void _0024WnNQRG(_0024HMoClb _1)
	{
		string text3;
		if (_1 != null)
		{
			if (_0024upEjhp(_1._0024QTYMNT))
			{
				bool flag = _0024DmrRaM(_1._0024QTYMNT);
				if (!flag)
				{
					string text;
					int _2;
					if (((SessionRules)flag)._0024wffNvM(_1._0024QTYMNT))
					{
						_0024asCRaI._0024DCFxMR(_1._0024QTYMNT, Badge.Creator);
						if (_0024iRpqIZ == null)
						{
							goto IL_01bb;
						}
						bool flag2 = ((HashSet<System.__Canon>)(object)_0024iRpqIZ).Remove((System.__Canon)(object)_1._0024QTYMNT);
						text = _1._0024yJzsMi;
						_2 = 502;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD7DF0]
						object obj = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						Badge[] array = default;
						if (array == null)
						{
							goto IL_01bb;
						}
						_ = 2;
						_0024asCRaI._0024AnEFNQ(_1._0024QTYMNT, _1._0024yJzsMi, array);
						text = _1._0024yJzsMi;
						_2 = 503;
					}
					string text2 = _0024heeIMv._0024GSIWlx(_2);
					text3 = text + text2;
					goto IL_019d;
				}
			}
			text3 = _0024heeIMv._0024GSIWlx(501);
			goto IL_019d;
		}
		goto IL_01bb;
		IL_01bb:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_019d:
		object obj2 = this + 88;
		obj2 = text3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600064B")]
	[Address(RVA = "0x1ADAAB8", Offset = "0x1AD6AB8", Length = "0x2A4")]
	private void _0024DFQVPF(_0024HMoClb _1)
	{
		Crew crew = _0024HLwpaZ();
		if (_1 == null)
		{
			goto IL_042d;
		}
		int _2;
		if (!_0024upEjhp(_1._0024QTYMNT) || _0024DmrRaM(_1._0024QTYMNT))
		{
			_2 = 504;
			goto IL_0491;
		}
		bool flag = _0024KJGWkx(_1._0024QTYMNT);
		string text;
		int _3;
		object obj6;
		nint num;
		if (!flag || ((SessionRules)flag)._0024wffNvM(_1._0024QTYMNT))
		{
			if (~(_1._0024GsHclK ? 1u : 0u) == 0)
			{
				bool flag2 = _0024bBlagq._0024WdpXRj(_1._0024QTYMNT, _0024SJKeVH, _3: true);
				if (flag2)
				{
					bool flag3 = ((SessionRules)flag2)._0024wffNvM(_1._0024QTYMNT);
					bool flag4 = !flag3;
					bool flag5 = true;
					if (!flag4)
					{
						_0024asCRaI._0024DCFxMR(_1._0024QTYMNT, Badge.Creator);
						flag5 = false;
					}
					bool flag6 = _0024KJGWkx(_1._0024QTYMNT);
					bool flag7 = !flag6;
					object obj = !flag7;
					if (obj == null)
					{
						if (crew != null)
						{
							List<System.__Canon> givers = (List<System.__Canon>)(object)crew.givers;
							if (crew.givers != null)
							{
								System.__Canon[] items = givers._items;
								int version = givers._version + 1;
								givers._version = version;
								if (givers._items != null)
								{
									bool flag8 = givers._size < items.Length;
									object obj2 = !flag8;
									if (obj2 == null)
									{
										int size = givers._size + 1;
										givers._size = size;
										bool flag9 = givers._size < items.Length;
										object obj3 = !flag9;
										if (obj3 != null)
										{
											goto IL_043b;
										}
										object obj4 = givers._items + givers._size;
										object obj5 = obj4 + 32;
										obj5 = _1._0024QTYMNT;
										// not recovered: Method not found @1833880
									}
									else
									{
										((List<System.__Canon>)(object)crew.givers).AddWithResize((System.__Canon)(object)_1._0024QTYMNT);
									}
									goto IL_03d2;
								}
							}
						}
						goto IL_042d;
					}
					goto IL_03d2;
				}
				obj6 = 0;
				num = 1;
				_2 = 199;
				goto IL_0491;
			}
			text = _1._0024yJzsMi;
			_3 = 356;
		}
		else
		{
			text = _1._0024yJzsMi;
			_3 = 505;
		}
		goto IL_0469;
		IL_03d2:
		string key = _0024heeIMv._0024GSIWlx(497);
		string value = JsonUtility.ToJson(crew);
		PlayerPrefs.SetString(key, value);
		PlayerPrefs.Save();
		text = _1._0024yJzsMi;
		obj6 = 0;
		_3 = 506;
		goto IL_0469;
		IL_0469:
		string text2 = _0024heeIMv._0024GSIWlx(_3);
		string text3 = text + text2;
		num = unchecked((nint)null);
		goto IL_0078;
		IL_042d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_043b;
		IL_0491:
		text3 = _0024heeIMv._0024GSIWlx(_2);
		goto IL_0078;
		IL_043b:
		throw new IndexOutOfRangeException();
		IL_0078:
		object obj7 = this + 88;
		obj7 = text3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600064C")]
	[Address(RVA = "0x1ADAD5C", Offset = "0x1AD6D5C", Length = "0x298")]
	private void _0024FXORTQ(_0024HMoClb _1, Badge _2)
	{
		Badge badge = _0024bBlagq._0024YSajSS(_1._0024QTYMNT);
		Badge badge2 = default;
		bool flag = badge != badge2;
		bool flag2 = (byte)badge != 0;
		object obj;
		if (flag || _0024GLSFKg._0024fPscMh(_1._0024QTYMNT))
		{
			obj = 1;
		}
		else
		{
			flag2 = _0024bBlagq._0024dAYoTi(_1._0024QTYMNT);
			obj = (flag2 ? 1 : 0) ^ 1;
		}
		string text2;
		if (_1._0024QTYMNT != null)
		{
			string text = _0024ticQTo();
			if (((SessionRules)(object)text)._0024wffNvM(text))
			{
				text2 = _0024heeIMv._0024GSIWlx(507);
				string text3 = (string)badge2;
			}
			else
			{
				object obj2 = obj & 1;
				bool flag3 = obj2 == null;
				object obj3 = !flag3;
				if (obj3 == null && _0024bBlagq._0024xGDoJR(_1._0024QTYMNT, badge2))
				{
					string text4 = _0024heeIMv._0024GSIWlx(508);
					string text5 = _0024bBlagq._0024MELCFn(badge2);
					string text6 = _0024heeIMv._0024GSIWlx(509);
					text2 = text4 + text5 + text6 + _1._0024yJzsMi;
					nint num = (nint)_1._0024yJzsMi;
					string text3 = text6;
				}
				else
				{
					if (badge != Badge.Owner)
					{
						int num2 = _0024bBlagq._0024QIYDhP(badge);
						Badge _3 = _0024bBlagq._0024ZMneaX;
						int num3 = _0024bBlagq._0024QIYDhP(_3);
						if (num2 < num3 || (badge == Badge.Mod && _0024oaMVOp(Badge.Mod)))
						{
							if (badge == badge2)
							{
							}
							_0024uRaFPa(_1, Badge.None);
							return;
						}
					}
					string text7 = _0024heeIMv._0024GSIWlx(358);
					string text8 = _0024bBlagq._0024pBjitE(badge);
					text2 = _1._0024yJzsMi + text7 + text8;
					nint num = unchecked((nint)null);
					string text3 = text8;
				}
			}
		}
		else
		{
			string text9 = _0024heeIMv._0024GSIWlx(356);
			text2 = _1._0024yJzsMi + text9;
			string text3 = null;
		}
		object obj4 = this + 88;
		obj4 = text2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600064D")]
	[Address(RVA = "0x1ADB094", Offset = "0x1AD7094", Length = "0x214")]
	private void _0024uRaFPa(_0024HMoClb _1, Badge _2)
	{
		// not recovered: Unmanaged memory load: [3CDA5F8]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = _1._0024QTYMNT;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 32;
		obj5 = _1._0024yJzsMi;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD7318]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CDA600]
		object obj7 = 0;
		if (_0024GLSFKg._0024fPscMh((string)obj4))
		{
			Badge badge = _0024GLSFKg._0024IUsfXr((string)obj4);
		}
		else
		{
			Badge badge = _0024bBlagq._0024YSajSS((string)obj4);
		}
		Action<System.__Canon> _3 = new Action<System.__Canon>(obj2, (IntPtr)obj7);
		// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+20]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+28]
		bool flag = _0024SQNFQT._0024QbrEcw((string)num, (string)num2, Badge.None, (Action<string>)_3);
		bool flag2 = !flag;
		object obj8 = !flag2;
		object obj9 = ~obj8;
		int _4 = ((obj9 != null) ? 199 : 510);
		string text = _0024heeIMv._0024GSIWlx(_4);
		object obj10 = this + 88;
		obj10 = text;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600064E")]
	[Address(RVA = "0x1ADB35C", Offset = "0x1AD735C", Length = "0x30C")]
	private void _0024xdVGzt(string _1, string _2, Badge _3, Badge _4, string _5)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		string text4 = default;
		bool flag;
		string text6;
		if (_3 != Badge.None)
		{
			string text = _0024heeIMv._0024GSIWlx(511);
			string text2 = _0024bBlagq._0024pBjitE(_3);
			string text3 = text4 + text + text2;
			flag = false;
			string text5 = null;
			text6 = text3;
		}
		else
		{
			string text7 = _0024heeIMv._0024GSIWlx(508);
			Badge badge = default;
			bool flag2 = badge == Badge.None;
			string text8 = ((badge == Badge.None) ? _0024heeIMv._0024GSIWlx(512) : _0024bBlagq._0024MELCFn(badge));
			string text9 = _0024heeIMv._0024GSIWlx(509);
			string text10 = text7 + text8 + text9 + text4;
			flag = flag2;
			string text5 = text4;
			text6 = text10;
		}
		string text12;
		if (_5 == (string)obj)
		{
			string oldValue = _0024heeIMv._0024GSIWlx(513);
			string text11 = (string)obj;
			text12 = text6.Replace(oldValue, (string)obj);
			string text5 = null;
		}
		else
		{
			text12 = _0024chLipt(_5, text4);
			string text11 = null;
		}
		object obj2 = this + 88;
		obj2 = text12;
		// not recovered: Method not found @1833880
		float time = Time.time;
		_ = 0;
		float num = time + 6f;
		bool flag3 = _5 != (string)obj;
		bool flag4 = !flag3;
		object obj3 = !flag4;
		if (obj3 != null)
		{
			return;
		}
		if (flag)
		{
		}
		bool flag5 = _0024bBlagq._0024pBMqOa(_3);
		// not recovered: Unmanaged memory load: [3CD7CD0]
		object obj4 = 0;
		object obj5 = obj4;
		if (flag5)
		{
			// not recovered: Unmanaged memory load: [v345 @ X0_v23+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v232 @ X8_v14+70]
			if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var _))
			{
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v345 @ X0_v23+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v233 @ X8_v11+70]
			bool flag6 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
		}
		if (~(_0024baHOvT ? 1u : 0u) == 0)
		{
			bool flag7 = _0024bBlagq._0024pBMqOa(_3);
			bool flag8 = !flag7;
			object obj8 = !flag8;
			object obj9 = ~obj8;
			if (obj9 == null)
			{
			}
			_0024ZGHSUh(_1, null, _3);
			_0024iFLoyJ = false;
		}
	}

	[Token(Token = "0x600064F")]
	[Address(RVA = "0x1ADB668", Offset = "0x1AD7668", Length = "0x328")]
	private static string _0024chLipt(string _1, string _2)
	{
		int _3;
		string text3;
		string text4;
		if (_1 != null)
		{
			if (_1._stringLength > 5)
			{
				if (_1._stringLength != 6)
				{
					if (_1._stringLength != 7)
					{
						if (_1._stringLength == 10)
						{
							string text = _0024heeIMv._0024GSIWlx(521);
							if (_1 == text)
							{
								_3 = 528;
								goto IL_0554;
							}
						}
					}
					else
					{
						char c = _1[0];
						int num = c & 0xFFFF;
						if (num != 114)
						{
							if (num == 117)
							{
								string text2 = _0024heeIMv._0024GSIWlx(276);
								if (_1 == text2)
								{
									text3 = _0024heeIMv._0024GSIWlx(526);
									text4 = _2;
									goto IL_0566;
								}
							}
						}
						else
						{
							string text5 = _0024heeIMv._0024GSIWlx(520);
							if (_1 == text5)
							{
								_3 = 525;
								goto IL_0554;
							}
						}
					}
				}
				else
				{
					char c2 = _1[0];
					int num2 = c2 & 0xFFFF;
					if (num2 != 98)
					{
						if (num2 != 101)
						{
							if (num2 == 104)
							{
								string text6 = _0024heeIMv._0024GSIWlx(517);
								if (_1 == text6)
								{
									_3 = 523;
									goto IL_0554;
								}
							}
						}
						else
						{
							string text7 = _0024heeIMv._0024GSIWlx(519);
							if (_1 == text7)
							{
								_3 = 527;
								goto IL_0554;
							}
						}
					}
					else
					{
						string text8 = _0024heeIMv._0024GSIWlx(518);
						if (_1 == text8)
						{
							_3 = 507;
							goto IL_0554;
						}
					}
				}
			}
			else if (_1._stringLength != 3)
			{
				if (_1._stringLength == 5)
				{
					char c3 = _1[0];
					int num3 = c3 & 0xFFFF;
					if (num3 != 103)
					{
						if (num3 == 111)
						{
							string text9 = _0024heeIMv._0024GSIWlx(515);
							if (_1 == text9)
							{
								string text10 = _0024heeIMv._0024GSIWlx(522);
								text4 = text10;
								text3 = _2;
								goto IL_0566;
							}
						}
					}
					else
					{
						string text11 = _0024heeIMv._0024GSIWlx(516);
						if (_1 == text11)
						{
							_3 = 524;
							goto IL_0554;
						}
					}
				}
			}
			else
			{
				string text12 = _0024heeIMv._0024GSIWlx(514);
				if (_1 == text12)
				{
					_3 = 466;
					goto IL_0554;
				}
			}
		}
		_3 = 529;
		goto IL_0554;
		IL_0554:
		return _0024heeIMv._0024GSIWlx(_3);
		IL_0566:
		return text3 + text4;
	}

	[Token(Token = "0x6000650")]
	[Address(RVA = "0x1AD8C20", Offset = "0x1AD4C20", Length = "0x114")]
	public Badge _0024Mzvdqy(string _1)
	{
		Badge badge = _0024GLSFKg._0024IUsfXr(_1);
		bool flag = _0024bBlagq._0024pBMqOa(badge);
		bool flag2 = !flag;
		object obj = !flag2;
		Badge result = badge;
		if (obj == null)
		{
			Crew crew = _0024HLwpaZ();
			if (crew != null && crew.ids != null)
			{
				int num = ((List<System.__Canon>)(object)crew.ids).IndexOf((System.__Canon)(object)_1);
				int num2 = (int)(num & 0x80000000L);
				bool flag3 = num2 == 0;
				object obj2 = !flag3;
				if (obj2 != null)
				{
					result = Badge.Mod;
					goto IL_0173;
				}
				Crew crew2 = _0024HLwpaZ();
				if (crew2 != null && crew2.kinds != null)
				{
					return (Badge)crew2.kinds[num];
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Badge)ex;
		}
		goto IL_0173;
		IL_0173:
		return result;
	}

	[Token(Token = "0x6000651")]
	[Address(RVA = "0x1AD277C", Offset = "0x1ACE77C", Length = "0x6D8")]
	private unsafe void _0024KjgAWu()
	{
		// not recovered: Unmanaged memory load: [3CDA468]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		object obj3 = new object();
		object obj4 = obj2;
		bool flag = obj3 == null;
		object obj5 = null;
		bool flag8 = default;
		object obj10;
		nint num3;
		double num4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v96 @ X0_v8+98]
			object obj6 = 0;
			object obj7 = obj3 + 16;
			obj7 = obj6;
			// not recovered: Method not found @1833880
			if (!(UnityEngine.Object)obj7)
			{
				return;
			}
			float time = Time.time;
			float num = time - _0024dnhbUj;
			bool flag2 = time < _0024dnhbUj;
			bool flag3 = num == 0f;
			if (flag2)
			{
				return;
			}
			float time2 = Time.time;
			// not recovered: Unmanaged memory load: [3CD9040]
			object obj8 = 0;
			float num2 = time2 + 4f;
			_0024dnhbUj = num2;
			object obj9 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CDA478]
			obj9 = 0;
			num3 = (nint)obj9;
			bool flag4 = _0024iRpqIZ == null;
			obj10 = 0;
			num4 = 4.0;
			obj5 = obj3;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CDA470]
				object obj11 = 0;
				num3 = (nint)obj11;
				int num5 = ((HashSet<System.__Canon>)(object)_0024iRpqIZ).RemoveWhere(predicate);
				bool flag5 = obj7 == null;
				obj10 = 0;
				num4 = 4.0;
				obj5 = predicate;
				if (!flag5)
				{
					IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)obj7)._0024IVYkWz;
					bool flag6 = enumerable == null;
					obj10 = 0;
					num4 = 4.0;
					obj5 = null;
					if (!flag6)
					{
						nint num6 = (nint)enumerable;
						// not recovered: Unmanaged memory load: [3CD5130]
						object obj12 = 0;
						// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
						if ((nint)0 == 0)
						{
							goto IL_0317;
						}
						// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
						object obj14 = (nint)0 + (nint)8;
						bool flag7 = flag8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v765 @ X10_v39-8]
							num = 0f - (float)obj12;
							flag2 = num < 0f;
							// not recovered: Unmanaged memory load: [v765 @ X10_v39-8]
							if (0 == (nint)obj12)
							{
								break;
							}
							obj13--;
							num = (float)obj13 - 1f;
							flag2 = num < 0f;
							flag3 = num == 0f;
							obj12 = obj14 + 16;
							flag8 = (nint)obj13 != 1;
							flag7 = flag8;
							obj14 = obj12;
							if (flag8)
							{
								continue;
							}
							goto IL_0317;
						}
						object obj15 = num6 + obj14;
						object obj16 = obj15 + 304;
						flag8 = flag7;
						obj12 = obj14;
						goto IL_0f04;
					}
				}
			}
		}
		goto IL_0c71;
		IL_0c9b:
		NullReferenceException ex = new NullReferenceException();
		object obj17 = default;
		OutOfMemoryException ex3 = default;
		NullReferenceException ex2;
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj17 = 1;
		}
		else
		{
			bool flag9 = (nint)obj5 != 1;
			ex2 = ex;
			if (flag9)
			{
				goto IL_1155;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj18 = default;
			ex3 = (OutOfMemoryException)obj18;
		}
		goto IL_0d39;
		IL_093b:
		bool flag10 = _0024iRpqIZ == null;
		object obj20 = default;
		object obj19 = (object)(&obj20);
		ex3 = null;
		obj17 = 0;
		bool flag11;
		num3 = (flag11 ? 1 : 0);
		obj10 = 0;
		num4 = 4.0;
		string text;
		obj5 = text;
		if (flag10)
		{
			goto IL_0c7f;
		}
		// not recovered: Unmanaged memory load: [3CD7D38]
		object obj21 = 0;
		num3 = (nint)obj21;
		HashSet<string> hashSet = _0024iRpqIZ;
		// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
		bool flag12 = ((HashSet<System.__Canon>)(object)hashSet).Add((System.__Canon)0);
		object obj23;
		object obj22 = obj23 & 1;
		bool flag13 = obj22 == null;
		object obj24 = !flag13;
		obj19 = (object)(&obj20);
		ex3 = null;
		obj17 = 0;
		obj10 = 0;
		num4 = 4.0;
		// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
		obj5 = 0;
		if (obj24 == null)
		{
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			bool flag14 = _0024KJGWkx((string)0);
			bool flag15 = !flag14;
			object obj25 = !flag15;
			obj19 = (object)(&obj20);
			ex3 = null;
			obj17 = 0;
			obj10 = 0;
			num4 = 4.0;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			obj5 = 0;
			if (obj25 == null)
			{
				Crew crew = _0024HLwpaZ();
				bool flag16 = crew == null;
				obj19 = (object)(&obj20);
				ex3 = null;
				obj17 = 0;
				obj10 = 0;
				num4 = 4.0;
				// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
				obj5 = 0;
				if (flag16)
				{
					goto IL_0c8d;
				}
				bool flag17 = crew.givers == null;
				obj19 = (object)(&obj20);
				ex3 = null;
				obj17 = 0;
				obj10 = 0;
				num4 = 4.0;
				// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
				obj5 = 0;
				if (flag17)
				{
					goto IL_0c9b;
				}
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj26 = 0;
				// not recovered: Method not found @15D4C9C
				string key = _0024heeIMv._0024GSIWlx(497);
				string text2 = JsonUtility.ToJson(crew);
				PlayerPrefs.SetString(key, text2);
				Saves._0024BwxHZw();
				obj19 = (object)(&obj20);
				ex3 = null;
				obj17 = 0;
				num3 = 0;
				obj10 = 0;
				num4 = 4.0;
				obj5 = text2;
			}
		}
		goto IL_0d39;
		IL_0c8d:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0c9b;
		IL_1178:
		bool flag18 = ex3 == null;
		object obj27 = !flag18;
		if (obj27 == null)
		{
			bool flag19 = obj17 == null;
			object obj28 = !flag19;
			OutOfMemoryException ex5 = ex3;
			if (obj28 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex5 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex6 = default;
		ex2 = ex6;
		goto IL_1155;
		IL_11c4:
		// not recovered: Unmanaged memory load: [v723 @ X0_v22+8]
		obj5 = 0;
		// not recovered: Indirect call: [v723 @ X0_v22] (should have been resolved before IL gen)
		goto IL_1178;
		IL_0e02:
		// not recovered: Method not found @186D9C8
		num3 = 0;
		goto IL_11c4;
		IL_0d39:
		object obj29 = obj19;
		if (obj19 == null)
		{
			goto IL_1178;
		}
		object obj30 = obj29;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [v640 @ X8_v14+126]
		object obj32 = 0;
		// not recovered: Unmanaged memory load: [v640 @ X8_v14+126]
		if ((nint)0 == 0)
		{
			goto IL_0e02;
		}
		// not recovered: Unmanaged memory load: [v640 @ X8_v14+90]
		object obj33 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v700 @ X10_v11-8]
			if (0 == (nint)obj31)
			{
				break;
			}
			obj32--;
			obj33 += 16;
			if ((nint)obj32 != 1)
			{
				continue;
			}
			goto IL_0e02;
		}
		object obj34 = obj30 + obj33;
		object obj35 = obj34 + 304;
		goto IL_11c4;
		IL_1155:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0c7f:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0c8d;
		IL_0c71:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0c7f;
		IL_0317:
		// not recovered: Method not found @186D9C8
		num3 = 0;
		goto IL_0f04;
		IL_0f04:
		// not recovered: Unmanaged memory load: [v800 @ X0_v56+8]
		System.__Canon _Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v800 @ X0_v56] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj36 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj37 = 0;
		// not recovered: Unmanaged memory load: [3CD7D98]
		object obj38 = 0;
		object obj39 = 0;
		obj10 = 0;
		object obj40 = default;
		UnityEngine.Object obj46 = default;
		object obj51 = default;
		while (true)
		{
			float num;
			bool flag2;
			bool flag3;
			object obj12;
			if (obj40 != null)
			{
				object obj41 = obj40;
				// not recovered: Unmanaged memory load: [v881 @ X8_v40+126]
				object obj42 = 0;
				// not recovered: Unmanaged memory load: [v881 @ X8_v40+126]
				if ((nint)0 == 0)
				{
					goto IL_0441;
				}
				// not recovered: Unmanaged memory load: [v881 @ X8_v40+90]
				object obj43 = (nint)0 + (nint)8;
				bool flag20 = flag8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v939 @ X10_v34-8]
					num = 0f - (float)obj36;
					flag2 = num < 0f;
					// not recovered: Unmanaged memory load: [v939 @ X10_v34-8]
					if (0 == (nint)obj36)
					{
						break;
					}
					obj42--;
					num = (float)obj42 - 1f;
					flag2 = num < 0f;
					flag3 = num == 0f;
					obj12 = obj43 + 16;
					flag8 = (nint)obj42 != 1;
					flag20 = flag8;
					obj43 = obj12;
					if (flag8)
					{
						continue;
					}
					goto IL_0441;
				}
				object obj44 = obj41 + obj43;
				object obj45 = obj44 + 304;
				flag8 = flag20;
				obj12 = obj43;
				goto IL_0fb7;
			}
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0c1c;
			IL_0c40:
			NullReferenceException ex10 = new NullReferenceException();
			obj19 = (object)(&obj20);
			ex3 = null;
			obj17 = 0;
			num4 = 4.0;
			goto IL_0c71;
			IL_110a:
			string _;
			bool flag21 = _0024bBlagq._0024WdpXRj(_, text, flag11);
			bool flag22 = !flag21;
			num3 = (flag11 ? 1 : 0);
			obj10 = 0;
			_Canon = (System.__Canon)(object)text;
			if (flag22)
			{
				continue;
			}
			goto IL_093b;
			IL_0598:
			// not recovered: Method not found @186D9C8
			num3 = 0;
			goto IL_1070;
			IL_1070:
			// not recovered: Indirect call: [v1046 @ X0_v70] (should have been resolved before IL gen)
			bool flag23 = obj46;
			bool flag24 = !flag23;
			_Canon = null;
			if (flag24)
			{
				continue;
			}
			bool flag25 = (object)obj46 == null;
			_Canon = null;
			if (flag25)
			{
				goto IL_0c2a;
			}
			bool flag26 = _0024iRpqIZ == null;
			obj5 = null;
			if (flag26)
			{
				goto IL_0c40;
			}
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			_Canon = (System.__Canon)0;
			num3 = (nint)obj38;
			HashSet<string> hashSet2 = _0024iRpqIZ;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			bool flag27 = ((HashSet<System.__Canon>)(object)hashSet2).Contains((System.__Canon)0);
			bool flag28 = !flag27;
			object obj47 = !flag28;
			if (obj47 != null)
			{
				continue;
			}
			bool flag29 = flag27;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			bool flag30 = ((SessionRules)flag29)._0024wffNvM((string)0);
			bool flag31 = !flag30;
			object obj48 = !flag31;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			_Canon = (System.__Canon)0;
			if (obj48 != null)
			{
				continue;
			}
			bool flag32 = obj39 == null;
			object obj49 = !flag32;
			if (obj49 == null)
			{
				obj39 = 1;
			}
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			Badge badge = _0024bBlagq._0024YSajSS((string)0);
			bool flag33 = _0024bBlagq._0024lEwBPI(badge);
			bool flag34 = !flag33;
			_Canon = null;
			if (!flag34)
			{
				// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
				bool flag35 = _0024upEjhp((string)0);
				bool flag36 = !flag35;
				// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
				_Canon = (System.__Canon)0;
				if (!flag36)
				{
					// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
					Badge badge2 = _0024Mzvdqy((string)0);
					num = (float)badge2 - (float)badge;
					flag2 = num < 0f;
					flag3 = badge2 == badge;
					// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
					_Canon = (System.__Canon)0;
					if (flag3)
					{
						// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
						_ = (string)0;
						text = _0024SJKeVH;
						obj23 = 0;
						flag11 = true;
						goto IL_110a;
					}
				}
			}
			num = (float)badge - 3f;
			flag2 = num < 0f;
			flag3 = num == 0f;
			flag8 = badge != Badge.Mod;
			if (flag8)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			bool flag37 = _0024upEjhp((string)0);
			bool flag38 = !flag37;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			_Canon = (System.__Canon)0;
			if (flag38)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			Badge badge3 = _0024Mzvdqy((string)0);
			num = (float)badge3 - 3f;
			flag2 = num < 0f;
			flag3 = num == 0f;
			flag8 = badge3 != Badge.Mod;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			_Canon = (System.__Canon)0;
			if (flag8)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			_ = (string)0;
			text = _0024SJKeVH;
			// not recovered: Unmanaged memory load: [v1050 @ X0_v72 (UnityEngine.Object)+20]
			flag11 = _0024KJGWkx((string)0);
			obj23 = 1;
			goto IL_110a;
			IL_0441:
			// not recovered: Method not found @186D9C8
			num3 = 0;
			goto IL_0fb7;
			IL_0fb7:
			// not recovered: Unmanaged memory load: [v981 @ X0_v67+8]
			obj5 = 0;
			// not recovered: Indirect call: [v981 @ X0_v67] (should have been resolved before IL gen)
			object obj50 = obj51 & 1;
			bool flag39 = obj50 == null;
			obj19 = (object)(&obj20);
			ex3 = null;
			obj17 = 0;
			num4 = 4.0;
			if (flag39)
			{
				break;
			}
			bool flag40 = obj40 == null;
			// not recovered: Unmanaged memory load: [v981 @ X0_v67+8]
			_Canon = (System.__Canon)0;
			if (flag40)
			{
				goto IL_0c1c;
			}
			object obj52 = obj40;
			// not recovered: Unmanaged memory load: [v988 @ X8_v43+126]
			object obj53 = 0;
			// not recovered: Unmanaged memory load: [v988 @ X8_v43+126]
			if ((nint)0 == 0)
			{
				goto IL_0598;
			}
			// not recovered: Unmanaged memory load: [v988 @ X8_v43+90]
			object obj54 = (nint)0 + (nint)8;
			bool flag41 = flag8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1024 @ X10_v29-8]
				num = 0f - (float)obj37;
				flag2 = num < 0f;
				// not recovered: Unmanaged memory load: [v1024 @ X10_v29-8]
				if (0 == (nint)obj37)
				{
					break;
				}
				obj53--;
				num = (float)obj53 - 1f;
				flag2 = num < 0f;
				flag3 = num == 0f;
				obj12 = obj54 + 16;
				flag8 = (nint)obj53 != 1;
				flag41 = flag8;
				obj54 = obj12;
				if (flag8)
				{
					continue;
				}
				goto IL_0598;
			}
			object obj55 = obj52 + obj54;
			object obj56 = obj55 + 304;
			flag8 = flag41;
			obj12 = obj54;
			goto IL_1070;
			IL_0c1c:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0c2a;
			IL_0c2a:
			NullReferenceException ex12 = new NullReferenceException();
			obj5 = _Canon;
			goto IL_0c40;
		}
		goto IL_0d39;
	}

	[Token(Token = "0x6000652")]
	[Address(RVA = "0x1ADAA78", Offset = "0x1AD6A78", Length = "0x40")]
	public bool _0024DmrRaM(string _1)
	{
		if (_0024upEjhp(_1))
		{
			Badge badge = _0024Mzvdqy(_1);
			object obj = badge - 4;
			return obj == null;
		}
		return false;
	}

	[Token(Token = "0x6000653")]
	[Address(RVA = "0x1ADA06C", Offset = "0x1AD606C", Length = "0x328")]
	private void _0024ZGHSUh(string _1, string _2, Badge _3 = Badge.Mod)
	{
		Crew crew = _0024HLwpaZ();
		bool flag = _0024KJGWkx(_1);
		_0024rXaUgL(_1);
		object obj;
		List<System.__Canon> list;
		if (_2 != null)
		{
			if (crew != null)
			{
				List<System.__Canon> ids = (List<System.__Canon>)(object)crew.ids;
				if (crew.ids != null)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					obj = 0;
					System.__Canon[] items = ids._items;
					object obj2 = obj;
					int version = ids._version + 1;
					ids._version = version;
					if (ids._items != null)
					{
						bool flag2 = ids._size < items.Length;
						object obj3 = !flag2;
						if (obj3 == null)
						{
							int size = ids._size + 1;
							ids._size = size;
							bool flag3 = ids._size < items.Length;
							object obj4 = !flag3;
							if (obj4 != null)
							{
								goto IL_08b0;
							}
							object obj5 = ids._items + ids._size;
							object obj6 = obj5 + 32;
							obj6 = _1;
							// not recovered: Method not found @1833880
							string text = _2;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v206 @ X9_v4+38]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v333 @ X8_v25+58]
							string text = (string)0;
							((List<System.__Canon>)(object)crew.ids).AddWithResize((System.__Canon)(object)_1);
						}
						List<System.__Canon> names = (List<System.__Canon>)(object)crew.names;
						if (crew.names != null)
						{
							System.__Canon[] items2 = names._items;
							object obj8 = obj;
							int version2 = names._version + 1;
							names._version = version2;
							if (names._items != null)
							{
								bool flag4 = names._size < items2.Length;
								object obj9 = !flag4;
								if (obj9 == null)
								{
									int size2 = names._size + 1;
									names._size = size2;
									bool flag5 = names._size < items2.Length;
									object obj10 = !flag5;
									if (obj10 != null)
									{
										goto IL_08b0;
									}
									object obj11 = names._items + names._size;
									object obj12 = obj11 + 32;
									obj12 = _2;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v208 @ X9_v6+38]
									object obj13 = 0;
									// not recovered: Unmanaged memory load: [v385 @ X8_v24+58]
									string text = (string)0;
									((List<System.__Canon>)(object)crew.names).AddWithResize((System.__Canon)(object)_2);
								}
								if (_3 != Badge.Trial)
								{
									if (_3 != Badge.Dev)
									{
										goto IL_052d;
									}
									list = (List<System.__Canon>)(object)crew.devs;
									bool flag6 = crew.devs == null;
									object obj14 = !flag6;
									if (obj14 != null)
									{
										goto IL_03ec;
									}
								}
								else
								{
									list = (List<System.__Canon>)(object)crew.trials;
									if (crew.trials != null)
									{
										goto IL_03ec;
									}
								}
							}
						}
					}
				}
			}
			goto IL_08a2;
		}
		goto IL_086a;
		IL_03ec:
		System.__Canon[] items3 = list._items;
		object obj15 = obj;
		int version3 = list._version + 1;
		list._version = version3;
		if (list._items != null)
		{
			bool flag7 = list._size < items3.Length;
			object obj16 = !flag7;
			if (obj16 == null)
			{
				int size3 = list._size + 1;
				list._size = size3;
				bool flag8 = list._size < items3.Length;
				object obj17 = !flag8;
				if (obj17 != null)
				{
					goto IL_08b0;
				}
				object obj18 = list._items + list._size;
				object obj19 = obj18 + 32;
				obj19 = _1;
				// not recovered: Method not found @1833880
			}
			else
			{
				// not recovered: Unmanaged memory load: [v210 @ X9_v18+38]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v418 @ X8_v23+58]
				string text = (string)0;
				list.AddWithResize((System.__Canon)(object)_1);
			}
			goto IL_052d;
		}
		goto IL_08a2;
		IL_052d:
		List<int> kinds = crew.kinds;
		if (crew.kinds != null)
		{
			// not recovered: Unmanaged memory load: [3CD57B0]
			object obj21 = 0;
			// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+10]
			object obj22 = 0;
			object obj23 = obj21;
			// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj24 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v249 @ X8_v14+18]
				bool flag9 = num < 0;
				object obj25 = !flag9;
				if (obj25 == null)
				{
					// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+18]
					object obj26 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+18]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v249 @ X8_v14+18]
					bool flag10 = num2 < 0;
					object obj27 = !flag10;
					if (obj27 != null)
					{
						goto IL_08b0;
					}
					// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+10]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v127 @ X0_v26 (System.Collections.Generic.List`1<System.Int32>)+18]
					object obj28 = num3 + 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v212 @ X9_v11+38]
					object obj29 = 0;
					// not recovered: Unmanaged memory load: [v438 @ X8_v20+58]
					string text = (string)0;
					crew.kinds.AddWithResize((int)_3);
				}
				object obj30 = _3 - 4;
				bool flag11 = obj30 == null;
				object obj31 = !flag;
				object obj32 = flag11 | obj31;
				object obj33 = obj32 & 1;
				bool flag12 = obj33 == null;
				object obj34 = !flag12;
				if (obj34 != null)
				{
					goto IL_086a;
				}
				List<System.__Canon> givers = (List<System.__Canon>)(object)crew.givers;
				if (crew.givers != null)
				{
					System.__Canon[] items4 = givers._items;
					int version4 = givers._version + 1;
					givers._version = version4;
					if (givers._items != null)
					{
						bool flag13 = givers._size < items4.Length;
						object obj35 = !flag13;
						if (obj35 == null)
						{
							int size4 = givers._size + 1;
							givers._size = size4;
							bool flag14 = givers._size < items4.Length;
							object obj36 = !flag14;
							if (obj36 != null)
							{
								goto IL_08b0;
							}
							object obj37 = givers._items + givers._size;
							object obj38 = obj37 + 32;
							obj38 = _1;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)crew.givers).AddWithResize((System.__Canon)(object)_1);
						}
						goto IL_086a;
					}
				}
			}
		}
		goto IL_08a2;
		IL_08a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08b0;
		IL_08b0:
		throw new IndexOutOfRangeException();
		IL_086a:
		string key = _0024heeIMv._0024GSIWlx(497);
		string value = JsonUtility.ToJson(crew);
		PlayerPrefs.SetString(key, value);
		PlayerPrefs.Save();
	}

	[Token(Token = "0x6000654")]
	[Address(RVA = "0x1ADB998", Offset = "0x1AD7998", Length = "0x130")]
	private void _0024rXaUgL(string _1)
	{
		Crew crew = _0024ESiAwg;
		bool flag = ((List<System.__Canon>)(object)crew.trials).Remove((System.__Canon)(object)_1);
		Crew crew2 = _0024ESiAwg;
		bool flag2 = ((List<System.__Canon>)(object)crew2.devs).Remove((System.__Canon)(object)_1);
		Crew crew3 = _0024ESiAwg;
		bool flag3 = ((List<System.__Canon>)(object)crew3.givers).Remove((System.__Canon)(object)_1);
		Crew crew4 = _0024ESiAwg;
		int num = ((List<System.__Canon>)(object)crew4.ids).IndexOf((System.__Canon)(object)_1);
		int num2 = (int)(num & 0x80000000L);
		bool flag4 = num2 == 0;
		object obj = !flag4;
		if (obj == null)
		{
			Crew crew5 = _0024ESiAwg;
			((List<System.__Canon>)(object)crew5.ids).RemoveAt(num);
			Crew crew6 = _0024ESiAwg;
			((List<System.__Canon>)(object)crew6.names).RemoveAt(num);
			Crew crew7 = _0024ESiAwg;
			crew7.kinds.RemoveAt(num);
		}
	}

	[Token(Token = "0x6000655")]
	[Address(RVA = "0x1AD74D8", Offset = "0x1AD34D8", Length = "0x148")]
	private static string _0024GfDVMU(int _1)
	{
		if (_1 > 65534)
		{
			return _0024heeIMv._0024GSIWlx(533);
		}
		int num = default;
		int _2;
		string text2;
		if (_1 > 1439)
		{
			string text = num.ToString();
			_2 = 532;
			text2 = text;
		}
		else if (_1 > 59)
		{
			string text3 = num.ToString();
			_2 = 531;
			text2 = text3;
		}
		else
		{
			int num2 = default;
			string text4 = num2.ToString();
			_2 = 530;
			text2 = text4;
		}
		string text5 = _0024heeIMv._0024GSIWlx(_2);
		return text2 + text5;
	}

	[Token(Token = "0x6000656")]
	[Address(RVA = "0x1ADBAC8", Offset = "0x1AD7AC8", Length = "0xC10")]
	public string _0024cXcAKT()
	{
		int num = _0024nlBMfZ;
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		if (obj != null)
		{
			goto IL_0066;
		}
		string[] array = default;
		_0024lPEDlQ.Case obj28;
		object obj29;
		object obj31;
		string text14;
		string text20;
		string text21;
		bool flag23;
		string[] array2 = default;
		if (Listed != null)
		{
			System.__Canon _Canon = ((List<System.__Canon>)(object)Listed)[num];
			float time = Time.time;
			if (time < _0024Lpztiz)
			{
				goto IL_0066;
			}
			char c = _0024WGppCI;
			int num3 = c & 0xFFFF;
			if (num3 == 47)
			{
				string text = _0024heeIMv._0024GSIWlx(534);
				if (_Canon != null)
				{
					string text2 = _0024heeIMv._0024GSIWlx(535);
					// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+20]
					return text + (string)0 + text2;
				}
			}
			else
			{
				char c2 = _0024WGppCI;
				int num4 = default;
				if ((c2 & 0xFFFF) != 0)
				{
					string text3 = _0024heeIMv._0024GSIWlx(536);
					char c3 = _0024WGppCI;
					object obj2 = c3 - 53;
					object obj3 = obj2 & 0xFFFF;
					bool flag2 = (nint)obj3 < 4;
					object obj4 = !flag2;
					string text7;
					if (obj4 == null)
					{
						string text4 = _0024heeIMv._0024GSIWlx(539);
						char c4 = _0024WGppCI;
						object obj5 = c4 - 53;
						object obj6 = obj5 & 0xFFFF;
						bool flag3 = (nint)obj6 < 3;
						object obj7 = !flag3;
						object obj8 = obj6 - 3;
						bool flag4 = obj8 == null;
						object obj9 = !flag4;
						object obj10 = obj7 & obj9;
						if (obj10 == null)
						{
						}
						string text5 = num4.ToString();
						string text6 = _0024heeIMv._0024GSIWlx(540);
						text7 = text4 + text5 + text6;
					}
					else
					{
						char c5 = _0024WGppCI;
						int num5 = c5 & 0xFFFF;
						int _ = ((num5 != 75) ? 537 : 538);
						text7 = _0024heeIMv._0024GSIWlx(_);
					}
					if (_Canon != null)
					{
						string text8 = text7;
						// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+20]
						return text3 + text8 + (string)0;
					}
				}
				else if (_0024OnqNup != null && _0024QkndYG == _0024EiVgFn && _0024EiVgFn != 0)
				{
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj11 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					string text9 = _0024heeIMv._0024GSIWlx(541);
					if (array != null)
					{
						if (array.Length != 0)
						{
							object obj12 = array + 32;
							obj12 = text9;
							// not recovered: Method not found @1833880
							if (_Canon == null)
							{
								goto IL_13ae;
							}
							object obj13 = array.Length & 0xFFFFFFFEL;
							if (obj13 != null)
							{
								object obj14 = array + 40;
								// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+20]
								obj14 = 0;
								// not recovered: Method not found @1833880
								string text10 = _0024heeIMv._0024GSIWlx(542);
								// not recovered: Unmanaged memory load: [v594 @ X20_v23-10]
								bool flag5 = (nint)0 < (nint)2;
								object obj15 = !flag5;
								// not recovered: Unmanaged memory load: [v594 @ X20_v23-10]
								object obj16 = -2;
								bool flag6 = obj16 == null;
								object obj17 = ~obj15;
								object obj18 = obj17 | flag6;
								if (obj18 == null)
								{
									object obj19 = array + 48;
									obj19 = text10;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v595 @ X20_v25-18]
									object obj20 = 0 & 0xFFFFFFFCL;
									if (obj20 != null)
									{
										object obj21 = array + 56;
										obj21 = _0024OnqNup;
										// not recovered: Method not found @1833880
										string text11 = _0024heeIMv._0024GSIWlx(543);
										// not recovered: Unmanaged memory load: [v592 @ X19_v13-20]
										bool flag7 = (nint)0 < (nint)4;
										object obj22 = !flag7;
										// not recovered: Unmanaged memory load: [v592 @ X19_v13-20]
										object obj23 = -4;
										bool flag8 = obj23 == null;
										object obj24 = ~obj22;
										object obj25 = obj24 | flag8;
										if (obj25 == null)
										{
											object obj26 = array + 64;
											obj26 = text11;
											// not recovered: Method not found @1833880
											goto IL_1443;
										}
									}
								}
							}
						}
						goto IL_13bc;
					}
				}
				else if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
					string text12 = (string)0;
					// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
					bool flag11;
					_0024lPEDlQ.Case obj30;
					string text13;
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD8318]
						object obj27 = 0;
						// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
						obj28 = _0024lPEDlQ._0024lrDfyk((string)0);
						bool flag9 = obj28 == null;
						obj29 = this + 96;
						text13 = (string)obj29;
						bool flag10 = (nint)obj29 != 1;
						flag11 = flag9;
						obj30 = obj28;
						if (!flag10)
						{
							bool flag12 = obj28 == null;
							flag11 = flag9;
							obj30 = obj28;
							if (!flag12)
							{
								int[] counts = obj28.counts;
								if (obj28.counts != null)
								{
									// not recovered: Unmanaged memory load: [3CD4A78]
									obj31 = 0;
									text14 = (string)obj31;
									num4 = 0;
									object obj32 = 0;
									object obj33 = 0;
									while ((nint)obj32 < counts.Length)
									{
										bool flag13 = (nint)obj32 < counts.Length;
										object obj34 = !flag13;
										if (obj34 == null)
										{
											object obj35 = (object)counts + obj32;
											// not recovered: Unmanaged memory load: [v921 @ X9_v10+20]
											if ((nint)0 >= (nint)1)
											{
												object obj36 = obj27;
												// not recovered: Unmanaged memory load: [v937 @ X8_v78+98]
												object obj37 = 0;
												object obj38 = obj37;
												if (obj37 == null)
												{
													goto IL_13ae;
												}
												object obj39 = obj32;
												// not recovered: Unmanaged memory load: [v393 @ X8_v80+18]
												bool flag14 = (nint)obj39 < 0;
												object obj40 = !flag14;
												if (obj40 != null)
												{
													goto IL_13bc;
												}
												object obj41 = obj37 + obj32;
												// not recovered: Unmanaged memory load: [v1011 @ X8_v81+20]
												text12 = (string)0;
												int num6 = obj28.People;
												if (num6 >= 2)
												{
													bool flag15 = obj33 == null;
													object obj42 = !flag15;
													if (obj42 == null)
													{
														obj33 = 1;
													}
													string text15 = _0024heeIMv._0024GSIWlx(136);
													int[] counts2 = obj28.counts;
													if (obj28.counts == null)
													{
														goto IL_13ae;
													}
													bool flag16 = (nint)obj32 < counts2.Length;
													object obj43 = !flag16;
													if (obj43 != null)
													{
														goto IL_13bc;
													}
													object obj44 = (object)obj28.counts + obj32;
													int num7 = obj28.People;
													// not recovered: Unmanaged memory load: [v1339 @ X8_v87+20]
													object obj45 = -num7;
													bool flag17 = (nint)obj45 < 0;
													// not recovered: Unmanaged memory load: [v1339 @ X8_v87+20]
													int num8 = (int)((nint)0 ^ (nint)num7);
													// not recovered: Unmanaged memory load: [v1339 @ X8_v87+20]
													int num9 = 0 ^ obj45;
													int num10 = num8 & num9;
													bool flag18 = num10 < 0;
													bool flag19 = flag17 == flag18;
													object obj46 = !flag19;
													object obj47 = ~obj46;
													int num11;
													if (obj47 == null)
													{
														// not recovered: Unmanaged memory load: [v1339 @ X8_v87+20]
														num11 = 0;
													}
													else
													{
														num11 = num7;
													}
													string text16 = num4.ToString();
													string text17 = text15 + text16;
													num4 = num11;
													text13 = text17;
												}
												else
												{
													text13 = (string)obj31;
													bool flag20 = obj33 == null;
													object obj48 = !flag20;
													if (obj48 == null)
													{
														obj33 = 1;
													}
												}
												string text18 = _0024heeIMv._0024GSIWlx(464);
												string text19 = text14 + text12 + text13 + text18;
												counts = obj28.counts;
												text14 = text19;
											}
											obj32++;
											bool flag21 = counts == null;
											object obj49 = !flag21;
											if (obj49 != null)
											{
												continue;
											}
											goto IL_13ae;
										}
										goto IL_13bc;
									}
									text20 = _0024lPEDlQ._0024BJOAFD(obj28.last);
									List<string> rooms = obj28.rooms;
									if (obj28.rooms != null)
									{
										bool flag22 = obj33 == null;
										if (rooms._size <= 0)
										{
											text21 = (string)obj31;
											flag23 = flag22;
											goto IL_15d2;
										}
										bool flag24 = obj33 == null;
										object obj50 = !flag24;
										if (obj50 == null)
										{
										}
										string text22 = _0024heeIMv._0024GSIWlx(464);
										if (obj28.rooms != null)
										{
											string text23 = num4.ToString();
											List<string> rooms2 = obj28.rooms;
											if (obj28.rooms != null)
											{
												int _2 = ((rooms2._size != 1) ? 544 : (544 + 1));
												string text24 = _0024heeIMv._0024GSIWlx(_2);
												string text25 = text22 + text23 + text24;
												flag23 = false;
												text21 = text25;
												goto IL_15d2;
											}
										}
									}
								}
								goto IL_13ae;
							}
						}
					}
					else
					{
						obj29 = this + 96;
						text13 = (string)obj29;
						flag11 = true;
						obj30 = null;
					}
					if ((nint)text13 == 1)
					{
						// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
						_0024WicZmy.Entry entry = _0024WicZmy._0024HPnMWg((string)0);
						if (entry != null)
						{
							// not recovered: Unmanaged memory load: [3CD4B68]
							object obj51 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							string text26 = _0024rLwSEC._0024vEzfFe(entry.bad);
							if (array != null)
							{
								// not recovered: Method not found @15D4AC4
								string text27 = _0024heeIMv._0024GSIWlx(464);
								// not recovered: Method not found @15D4AC4
								bool flag25 = text12 == null;
								object obj52 = !flag25;
								if (obj52 == null)
								{
								}
								string text28 = _0024lPEDlQ._0024BJOAFD(entry.time);
								// not recovered: Method not found @15D4AC4
								string about = entry.about;
								if (entry.about != null)
								{
									if (about._stringLength > 0)
									{
										string text29 = _0024heeIMv._0024GSIWlx(139);
										string text30 = text29 + entry.about;
										string text31 = text30;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD4A78]
										object obj53 = 0;
										string text31 = (string)obj53;
									}
									// not recovered: Method not found @15D4AC4
									string text32 = _0024heeIMv._0024GSIWlx(549);
									// not recovered: Method not found @15D4AC4
									goto IL_1443;
								}
							}
							goto IL_13ae;
						}
						text13 = (string)obj29;
					}
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj54 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					if ((nint)text13 == 4)
					{
						if (array != null)
						{
							// not recovered: Method not found @15D4AC4
							string text33 = _0024heeIMv._0024GSIWlx(464);
							// not recovered: Method not found @15D4AC4
							if (flag11)
							{
								string text34 = _0024heeIMv._0024GSIWlx(551);
							}
							else
							{
								string text35 = _0024heeIMv._0024GSIWlx(550);
								string text38;
								if (obj30.People != 0)
								{
									int num12 = obj30.People;
									string text36 = num4.ToString();
									int num13 = obj30.People;
									int _3 = ((num13 != 1) ? 477 : (477 + 1));
									string text37 = _0024heeIMv._0024GSIWlx(_3);
									text38 = text36 + text37;
								}
								else
								{
									text38 = _0024heeIMv._0024GSIWlx(479);
								}
								string text39 = _0024heeIMv._0024GSIWlx(15);
								string text34 = text35 + text38 + text39;
								string text40 = null;
							}
							// not recovered: Method not found @15D4AC4
							string text41 = _0024heeIMv._0024GSIWlx(139);
							// not recovered: Method not found @15D4AC4
							// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
							if ((nint)0 != 0)
							{
								string text42 = _0024ZQMdPg();
							}
							else
							{
								string text42 = _0024heeIMv._0024GSIWlx(552);
							}
							// not recovered: Method not found @15D4AC4
							array2 = array;
							goto IL_1681;
						}
					}
					else if (array != null)
					{
						// not recovered: Method not found @15D4AC4
						string text43 = _0024heeIMv._0024GSIWlx(464);
						// not recovered: Method not found @15D4AC4
						// not recovered: Method not found @15D4AC4
						// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
						string text49;
						if (_0024upEjhp((string)0))
						{
							// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
							bool flag26 = _0024DmrRaM((string)0);
							if (!flag26)
							{
								bool flag27 = flag26;
								// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
								string text44;
								if (((SessionRules)flag27)._0024wffNvM((string)0))
								{
									text44 = _0024heeIMv._0024GSIWlx(555);
								}
								else
								{
									string text45 = _0024heeIMv._0024GSIWlx(553);
									// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
									string text47;
									if (_0024KJGWkx((string)0))
									{
										string text46 = _0024heeIMv._0024GSIWlx(554);
										text47 = text46;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD4A78]
										object obj55 = 0;
										text47 = (string)obj55;
									}
									string text48 = _0024heeIMv._0024GSIWlx(15);
									text44 = text45 + text47 + text48;
									string text40 = null;
								}
								text49 = text44;
								goto IL_161e;
							}
						}
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj56 = 0;
						text49 = (string)obj56;
						goto IL_161e;
					}
				}
			}
		}
		goto IL_13ae;
		IL_1681:
		return string.Concat(array2);
		IL_13ae:
		NullReferenceException ex = new NullReferenceException();
		goto IL_13bc;
		IL_1443:
		return string.Concat(array);
		IL_13bc:
		return (string)(object)new IndexOutOfRangeException();
		IL_15d2:
		string text50 = text14 + text20 + text21;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj57 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		if (array2 != null)
		{
			// not recovered: Method not found @15D4AC4
			bool flag28 = obj28.Solid;
			bool flag29 = !flag28;
			object obj58 = !flag29;
			if (obj58 != null || obj28.Proven)
			{
				// not recovered: Method not found @15D4AC4
				if (!flag23)
				{
				}
			}
			else
			{
				if (flag23)
				{
				}
				string text51 = _0024heeIMv._0024GSIWlx(546);
				// not recovered: Method not found @15D4AC4
			}
			string text52 = _0024heeIMv._0024GSIWlx(139);
			// not recovered: Method not found @15D4AC4
			string text53 = _0024ZQMdPg();
			// not recovered: Method not found @15D4AC4
			string text54 = _0024heeIMv._0024GSIWlx(547);
			// not recovered: Method not found @15D4AC4
			List<string> list = obj28.from;
			if (obj28.from != null)
			{
				if (list._size > 0)
				{
					string separator = _0024heeIMv._0024GSIWlx(66);
					string text55 = string.Join(separator, obj28.from);
					List<string> checks = obj28.checks;
					if (obj28.checks == null)
					{
						goto IL_13ae;
					}
					string text57;
					if (checks._size > 0)
					{
						string text56 = _0024heeIMv._0024GSIWlx(548);
						text57 = text56;
					}
					else
					{
						text57 = (string)obj31;
					}
					string text58 = text55 + text57;
				}
				else
				{
					string text58 = _0024heeIMv._0024GSIWlx(479);
				}
				// not recovered: Method not found @15D4AC4
				goto IL_1681;
			}
		}
		goto IL_13ae;
		IL_16c0:
		// not recovered: Method not found @15D4AC4
		goto IL_1443;
		IL_161e:
		// not recovered: Method not found @15D4AC4
		string text63;
		if ((nint)obj29 == 3)
		{
			// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
			if ((nint)0 != 0)
			{
				string text59 = _0024ticQTo();
				// not recovered: Unmanaged memory load: [v111 @ X0_v12 (System.__Canon)+18]
				if ((string)0 != text59)
				{
					string text60 = _0024heeIMv._0024GSIWlx(139);
					string text61 = _0024ZQMdPg();
					string text62 = text60 + text61;
					text63 = text62;
					goto IL_16c0;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj59 = 0;
		text63 = (string)obj59;
		goto IL_16c0;
		IL_0066:
		return _0024QCzkNK;
	}

	[Token(Token = "0x6000657")]
	[Address(RVA = "0x1ADC704", Offset = "0x1AD8704", Length = "0x1C8")]
	public void _0024xHDuUM(_0024lPEDlQ.Case _1, bool _2)
	{
		float time = Time.time;
		float num = time + 1f;
		float num2 = _0024vWXqhk - num;
		bool flag = num2 < 0f;
		bool flag2 = num2 == 0f;
		object obj = _0024vWXqhk ^ num;
		object obj2 = _0024vWXqhk ^ num2;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num = _0024vWXqhk;
		}
		_0024vWXqhk = num;
		if (!_2)
		{
			return;
		}
		string text = _0024heeIMv._0024GSIWlx(556);
		if (_1 != null)
		{
			string text2 = text + _1.name;
			object obj7 = this + 88;
			obj7 = text2;
			// not recovered: Method not found @1833880
			if (!_0024jOehAC)
			{
				return;
			}
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024qypdej;
			if (_0024qypdej != null)
			{
				bool flag5 = list._size == 0;
				object obj8 = !flag5;
				double num3 = 1.0;
				if (obj8 == null)
				{
					float time2 = Time.time;
					list = (List<System.__Canon>)(object)_0024qypdej;
					num3 = (double)_0024yUYurn + 12.0;
					num = time2 + 1f;
					double num4 = num3 - (double)num;
					bool flag6 = num4 < 0.0;
					bool flag7 = num4 == 0.0;
					object obj9 = num3 ^ (double)num;
					object obj10 = num3 ^ num4;
					object obj11 = obj9 & obj10;
					bool flag8 = (nint)obj11 < 0;
					bool flag9 = flag6 == flag8;
					object obj12 = !flag7;
					object obj13 = flag9 & obj12;
					object obj14 = ~obj13;
					if (obj14 == null)
					{
						num = (float)num3;
					}
					_0024yUYurn = num;
					if (list == null)
					{
						goto IL_0370;
					}
				}
				// not recovered: Unmanaged memory load: [3CDA618]
				object obj15 = 0;
				if (list.Contains((System.__Canon)(object)_1))
				{
					return;
				}
				List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024qypdej;
				if (_0024qypdej != null)
				{
					System.__Canon[] items = list2._items;
					int version = list2._version + 1;
					list2._version = version;
					if (list2._items != null)
					{
						bool flag10 = list2._size < items.Length;
						object obj16 = !flag10;
						if (obj16 == null)
						{
							int size = list2._size + 1;
							list2._size = size;
							bool flag11 = list2._size < items.Length;
							object obj17 = !flag11;
							if (obj17 == null)
							{
								object obj18 = list2._items + list2._size;
								object obj19 = obj18 + 32;
								obj19 = _1;
								// not recovered: Method not found @1833880
								return;
							}
							goto IL_037e;
						}
						((List<System.__Canon>)(object)_0024qypdej).AddWithResize((System.__Canon)(object)_1);
						return;
					}
				}
			}
		}
		goto IL_0370;
		IL_037e:
		throw new IndexOutOfRangeException();
		IL_0370:
		NullReferenceException ex = new NullReferenceException();
		goto IL_037e;
	}

	[Token(Token = "0x6000658")]
	[Address(RVA = "0x1AD3B9C", Offset = "0x1ACFB9C", Length = "0x144")]
	private void _0024XOtNck()
	{
		if (_0024GUtEga > 0f)
		{
			float time = Time.time;
			if (!(time < _0024GUtEga))
			{
				_0024GUtEga = 0f;
				_0024wWZBCl(1.5f);
			}
		}
		List<_0024lPEDlQ.Case> list = _0024qypdej;
		if (list._size == 0)
		{
			return;
		}
		float time2 = Time.time;
		if (!(time2 < _0024yUYurn))
		{
			string _ = _0024BJQTgK(_0024qypdej);
			List<_0024lPEDlQ.Case> list2 = _0024qypdej;
			object obj = list2._size - 1;
			bool flag = (nint)obj < 0;
			bool flag2 = obj == null;
			int num = list2._size ^ 1;
			int num2 = list2._size ^ obj;
			int num3 = num & num2;
			bool flag3 = num3 < 0;
			bool flag4 = flag == flag3;
			object obj2 = !flag2;
			object obj3 = flag4 & obj2;
			object obj4 = ~obj3;
			float _2 = ((obj4 != null) ? 6f : 7f);
			ScreenNote._0024EBsKtf(_, _2);
			List<_0024lPEDlQ.Case> list3 = _0024qypdej;
			int version = list3._version + 1;
			list3._size = 0;
			list3._version = version;
			if (list3._size >= 1)
			{
				Array.Clear(list3._items, 0, list3._size);
			}
			// not recovered: Unmanaged memory load: [A1DC98]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [A1DCDC]
			GunHands._0024HuNPDX(0, num4, 0f);
			// not recovered: Unmanaged memory load: [A1D994]
			_0024wWZBCl(0f);
			float time3 = Time.time;
			float num5 = time3;
			// not recovered: Unmanaged memory load: [A1DD3C]
			float num6 = num5 + 0f;
			_0024GUtEga = num6;
		}
	}

	[Token(Token = "0x6000659")]
	[Address(RVA = "0x1ADC8CC", Offset = "0x1AD88CC", Length = "0x120")]
	private void _0024wWZBCl(float _1)
	{
		if ((bool)alertClip)
		{
			bool flag = _0024UYaZaH;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				GameObject gameObject = base.gameObject;
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj2 = 0;
				// not recovered: Method not found @1E8AC94
				AudioSource audioSource = default;
				_0024UYaZaH = audioSource;
				object obj3 = this + 256;
				// not recovered: Method not found @1833880
				_0024UYaZaH.spatialBlend = 0f;
				_0024UYaZaH.playOnAwake = false;
			}
			_0024UYaZaH.pitch = _1;
			_0024UYaZaH.PlayOneShot(alertClip, alertVolume);
		}
	}

	[Token(Token = "0x600065A")]
	[Address(RVA = "0x1ADC9EC", Offset = "0x1AD89EC", Length = "0x428")]
	public static string _0024BJQTgK(List<_0024lPEDlQ.Case> _1)
	{
		int num = default;
		int size;
		string result;
		string text15;
		if (_1 != null)
		{
			string text;
			if (_1._size == 1)
			{
				text = _0024heeIMv._0024GSIWlx(558);
				num = 0;
			}
			else
			{
				string text2 = num.ToString();
				string text3 = _0024heeIMv._0024GSIWlx(557);
				text = text2 + text3;
				num = _1._size;
			}
			size = _1._size;
			bool flag = _1._size < 1;
			result = text;
			if (flag)
			{
				goto IL_08b5;
			}
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD8318]
			object obj2 = 0;
			object obj3 = 4294967295L;
			object obj4 = 0;
			object obj5 = 0;
			string text4 = text;
			string[] array = default;
			while (true)
			{
				int index = size + obj3;
				System.__Canon _Canon = ((List<System.__Canon>)(object)_1)[index];
				// not recovered: Unknown call target operand: "SzArrayNew"
				if (array == null)
				{
					break;
				}
				if (array.Length != 0)
				{
					object obj6 = array + 32;
					obj6 = text4;
					// not recovered: Method not found @1833880
					string text5 = _0024heeIMv._0024GSIWlx(559);
					// not recovered: Unmanaged memory load: [v77 @ X23_v7-8]
					object obj7 = 0 & 0xFFFFFFFEL;
					if (obj7 != null)
					{
						object obj8 = array + 40;
						obj8 = text5;
						// not recovered: Method not found @1833880
						if (_Canon == null)
						{
							break;
						}
						bool flag2 = array.Length < 2;
						object obj9 = !flag2;
						object obj10 = array.Length - 2;
						bool flag3 = obj10 == null;
						object obj11 = ~obj9;
						object obj12 = obj11 | flag3;
						if (obj12 == null)
						{
							object obj13 = array + 48;
							// not recovered: Unmanaged memory load: [v381 @ X0_v9 (System.__Canon)+18]
							obj13 = 0;
							// not recovered: Method not found @1833880
							string text6 = _0024heeIMv._0024GSIWlx(464);
							// not recovered: Unmanaged memory load: [v389 @ X22_v8-18]
							object obj14 = 0 & 0xFFFFFFFCL;
							if (obj14 != null)
							{
								object obj15 = array + 56;
								obj15 = text6;
								// not recovered: Method not found @1833880
								object obj16 = obj2;
								bool flag4 = obj4 == null;
								object obj17 = !flag4;
								if (obj17 == null)
								{
									obj4 = 1;
								}
								// not recovered: Unmanaged memory load: [v484 @ X0_v80+98]
								object obj18 = 0;
								object obj19 = obj18;
								int num2 = ((_0024lPEDlQ.Case)(object)_Canon).Reason;
								if (obj18 == null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v98 @ X22_v9+18]
								bool flag5 = (nint)num2 < (nint)0;
								object obj20 = !flag5;
								if (obj20 == null)
								{
									bool flag6 = array.Length < 4;
									object obj21 = !flag6;
									object obj22 = array.Length - 4;
									bool flag7 = obj22 == null;
									object obj23 = ~obj21;
									object obj24 = obj23 | flag7;
									if (obj24 == null)
									{
										object obj25 = obj18 + num2;
										object obj26 = array + 64;
										// not recovered: Unmanaged memory load: [v493 @ X8_v19+20]
										obj26 = 0;
										// not recovered: Method not found @1833880
										string text7 = _0024heeIMv._0024GSIWlx(464);
										// not recovered: Unmanaged memory load: [v390 @ X22_v11-28]
										bool flag8 = (nint)0 < (nint)5;
										object obj27 = !flag8;
										// not recovered: Unmanaged memory load: [v390 @ X22_v11-28]
										object obj28 = -5;
										bool flag9 = obj28 == null;
										object obj29 = ~obj27;
										object obj30 = obj29 | flag9;
										if (obj30 == null)
										{
											object obj31 = array + 72;
											obj31 = text7;
											// not recovered: Method not found @1833880
											string text10;
											if (((_0024lPEDlQ.Case)(object)_Canon).People != 0)
											{
												int num3 = ((_0024lPEDlQ.Case)(object)_Canon).People;
												string text8 = num.ToString();
												int num4 = ((_0024lPEDlQ.Case)(object)_Canon).People;
												int _2 = ((num4 != 1) ? 477 : (477 + 1));
												string text9 = _0024heeIMv._0024GSIWlx(_2);
												text10 = text8 + text9;
												object obj32 = 0;
												num = num3;
											}
											else
											{
												text10 = _0024heeIMv._0024GSIWlx(479);
												object obj32 = 0;
											}
											bool flag10 = array.Length < 6;
											object obj33 = !flag10;
											object obj34 = array.Length - 6;
											bool flag11 = obj34 == null;
											object obj35 = ~obj33;
											object obj36 = obj35 | flag11;
											if (obj36 == null)
											{
												object obj37 = array + 80;
												obj37 = text10;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v381 @ X0_v9 (System.__Canon)+30]
												object obj38 = 0;
												// not recovered: Unmanaged memory load: [v381 @ X0_v9 (System.__Canon)+30]
												if ((nint)0 == 0)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [v192 @ X8_v23+10]
												string text13;
												if ((nint)0 > (nint)0)
												{
													string text11 = _0024heeIMv._0024GSIWlx(560);
													// not recovered: Unmanaged memory load: [v381 @ X0_v9 (System.__Canon)+30]
													string text12 = text11 + (string)0;
													object obj32 = 0;
													text13 = text12;
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CD4A78]
													object obj39 = 0;
													text13 = (string)obj39;
												}
												object obj40 = array.Length & 0xFFFFFFF8L;
												if (obj40 != null)
												{
													object obj41 = array + 88;
													obj41 = text13;
													// not recovered: Method not found @1833880
													string text14 = _0024heeIMv._0024GSIWlx(402);
													// not recovered: Unmanaged memory load: [v327 @ X21_v8-40]
													bool flag12 = (nint)0 < (nint)8;
													object obj42 = !flag12;
													// not recovered: Unmanaged memory load: [v327 @ X21_v8-40]
													object obj43 = -8;
													bool flag13 = obj43 == null;
													object obj44 = ~obj42;
													object obj45 = obj44 | flag13;
													if (obj45 == null)
													{
														object obj46 = array + 96;
														obj46 = text14;
														// not recovered: Method not found @1833880
														text15 = string.Concat(array);
														size = _1._size;
														obj5++;
														obj3--;
														object obj47 = _1._size - 3;
														bool flag14 = (nint)obj47 < 0;
														int num5 = _1._size ^ 3;
														int num6 = _1._size ^ obj47;
														int num7 = num5 & num6;
														bool flag15 = num7 < 0;
														bool flag16 = flag14 == flag15;
														object obj48 = !flag16;
														object obj49 = ~obj48;
														int num8 = ((obj49 != null) ? 3 : _1._size);
														bool flag17 = (nint)obj5 < num8;
														text4 = text15;
														if (flag17)
														{
															continue;
														}
														goto IL_07fe;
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
				break;
			}
		}
		return (string)(object)new NullReferenceException();
		IL_07fe:
		bool flag18 = size < 4;
		result = text15;
		if (!flag18)
		{
			string text16 = _0024heeIMv._0024GSIWlx(561);
			string text17 = num.ToString();
			string text18 = _0024heeIMv._0024GSIWlx(562);
			string text19 = text15 + text16 + text17 + text18;
			result = text19;
		}
		goto IL_08b5;
		IL_08b5:
		return result;
	}

	[Token(Token = "0x600065B")]
	[Address(RVA = "0x1ADCE14", Offset = "0x1AD8E14", Length = "0x8C")]
	public void _0024SxCbfA(Tab _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = _1 - 4;
		bool flag = obj2 == null;
		object obj3 = this + 272;
		_0024VPdItf = _1;
		_0024iFLoyJ = false;
		_0024SehLLw = flag;
		_0024TeAxne = (string)obj;
		// not recovered: Method not found @1833880
		_0024annIjO = 0;
		_0024EiVgFn = 0uL;
		object obj4 = this + 88;
		obj4 = obj;
		// not recovered: Method not found @1833880
		_0024wvutya();
	}

	[Token(Token = "0x600065C")]
	[Address(RVA = "0x1ADCEA0", Offset = "0x1AD8EA0", Length = "0x54")]
	public void _0024IzKbbz(int _1)
	{
		int num = _0024lcpame;
		int num2 = _0024lcpame;
		object obj = _1 + num;
		_0024EiVgFn = 0uL;
		object obj2 = _0024annIjO + obj;
		int num3 = obj2 / num2;
		object obj3 = num3 * num2;
		int num4 = obj2 - obj3;
		_0024annIjO = num4;
		_0024wvutya();
	}

	[Token(Token = "0x600065D")]
	[Address(RVA = "0x1ADCEF4", Offset = "0x1AD8EF4", Length = "0xE8")]
	public bool _0024claHJu(string _1)
	{
		bool flag = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			if (_1 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (_1._stringLength == 10 && _0024bBlagq._0024qaucWm(_1))
			{
				object obj2 = this + 136;
				obj2 = _1;
				// not recovered: Method not found @1833880
				_ = 1;
				string key = _0024heeIMv._0024GSIWlx(458);
				PlayerPrefs.SetString(key, _1);
				PlayerPrefs.Save();
				return true;
			}
		}
		return false;
	}

	[Token(Token = "0x600065E")]
	[Address(RVA = "0x1ADCFDC", Offset = "0x1AD8FDC", Length = "0x28C")]
	public unsafe static bool _0024EtIUmn(out int _1, out string _2)
	{
		bool flag = _0024SQNFQT._0024wTyKFh(out _1, out _2);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj2 = 0;
			ref string reference = ref *(string*)obj2;
			// not recovered: Method not found @1833880
			bool flag3 = _0024asCRaI._0024nSmJve(out var _3);
			bool flag4 = !flag3;
			object obj3 = !flag4;
			if (obj3 == null && !Shield._0024mjODaw(out _3))
			{
				_1.m_value = 0;
				string key = _0024heeIMv._0024GSIWlx(456);
				string defaultValue = _0024heeIMv._0024GSIWlx(70);
				string s = PlayerPrefs.GetString(key, defaultValue);
				if (long.TryParse(s, out var result))
				{
					DateTime utcNow = DateTime.UtcNow;
					DateTime dateTime = default;
					long ticks = dateTime.Ticks;
					object obj4 = result - ticks;
					if ((long)obj4 > ticks)
					{
						// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
						// not recovered: Unmanaged memory load: [A1D448]
						double val = default;
						double num = Math.Min(0.0, val);
						_1.m_value = (int)num;
						return true;
					}
				}
				return false;
			}
			int value = _0024asCRaI._0024FphvHD(_3);
			_1.m_value = value;
			if (_3 == null)
			{
				goto IL_030b;
			}
			if (_3._0024VaSDRw != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8318]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v125 @ X0_v23+98]
				object obj7 = 0;
				object obj8 = obj7;
				if (obj7 == null)
				{
					goto IL_030b;
				}
				// not recovered: Unmanaged memory load: [v135 @ X8_v14+18]
				if ((nint)0 > (nint)(int)_3._0024VaSDRw)
				{
					if (_3 == null)
					{
						goto IL_030b;
					}
					byte b = _3._0024VaSDRw;
					// not recovered: Unmanaged memory load: [v135 @ X8_v14+18]
					bool flag5 = (nint)(int)b < (nint)0;
					object obj9 = !flag5;
					if (obj9 != null)
					{
						goto IL_0319;
					}
					object obj10 = obj7 + _3._0024VaSDRw;
					// not recovered: Unmanaged memory load: [v133 @ X8_v15+20]
					reference = ref *(string*)null;
					// not recovered: Method not found @1833880
				}
			}
		}
		return true;
		IL_030b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0319;
		IL_0319:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x600065F")]
	[Address(RVA = "0x1ADC6D8", Offset = "0x1AD86D8", Length = "0x2C")]
	private static int _0024apjmZm(char _1)
	{
		object obj = _1 - 53;
		object obj2 = obj & 0xFFFF;
		bool flag = (nint)obj2 < 3;
		object obj3 = !flag;
		object obj4 = obj2 - 3;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		if (obj6 == null)
		{
			object obj7 = obj & 0xFFFF;
			object obj8 = 10620928 + 864;
			// not recovered: Unmanaged memory load: [v16 @ X9_v3+v14 @ X8_v2*4]
			return 0;
		}
		return 0;
	}

	[Token(Token = "0x6000660")]
	[Address(RVA = "0x1ADD268", Offset = "0x1AD9268", Length = "0x1F0")]
	public void _0024CbhqUi()
	{
		if (~(_0024SehLLw ? 1u : 0u) == 0)
		{
			string text = _0024TeAxne;
			if (text._stringLength > 1)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj = 0;
				object obj2 = this + 88;
				obj2 = obj;
				// not recovered: Method not found @1833880
				int num3 = 0;
				long num4 = 4294967295L;
				Leaderboard._0024EOmVto();
				_0024YOiDJv._0024noLiGP(_0024TeAxne);
				_0024wvutya();
			}
			else
			{
				string text2 = _0024heeIMv._0024GSIWlx(563);
				object obj3 = this + 88;
				obj3 = text2;
				// not recovered: Method not found @1833880
			}
			return;
		}
		object obj4 = this + 200;
		if (obj4 != null && _0024QkndYG == _0024EiVgFn)
		{
			bool flag = _0024EiVgFn == 0;
			object obj5 = !flag;
			if (obj5 != null)
			{
				goto IL_016c;
			}
		}
		bool flag2 = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
		object obj6 = !flag2;
		if (obj6 != null || _0024rBVOZE)
		{
			_0024SxCbfA(Tab.Look);
		}
		goto IL_016c;
		IL_016c:
		if (obj4 != null && _0024QkndYG == _0024EiVgFn && _0024EiVgFn != 0 && ~(_0024baHOvT ? 1u : 0u) == 0)
		{
			bool flag3 = int.TryParse((string)obj4, out var result);
			_0024OnqNup = null;
			// not recovered: Method not found @1833880
			int num = _0024nlBMfZ;
			int num2 = (int)(num & 0x80000000L);
			bool flag4 = num2 == 0;
			object obj7 = !flag4;
			if (obj7 == null)
			{
				System.__Canon _ = ((List<System.__Canon>)(object)Listed)[num];
				_0024EiVgFn = 0uL;
				_0024CXIQWA((_0024HMoClb)(object)_, result);
			}
		}
	}

	[Token(Token = "0x6000661")]
	[Address(RVA = "0x1ADD600", Offset = "0x1AD9600", Length = "0x98")]
	public void _0024QqiWAD()
	{
		if (~(_0024SehLLw ? 1u : 0u) == 0)
		{
			string text = _0024TeAxne;
			if (text._stringLength != 0)
			{
				_0024wibmLs('<');
			}
			else
			{
				_0024SxCbfA(Tab.Players);
			}
			return;
		}
		object obj = this + 200;
		string text2 = (string)obj;
		if (obj != null && _0024QkndYG == _0024EiVgFn && _0024EiVgFn != 0)
		{
			int length = text2._stringLength - 1;
			string text4;
			if (text2._stringLength >= 1)
			{
				string text3 = ((string)obj).Substring(0, length);
				text4 = text3;
			}
			else
			{
				text4 = null;
			}
			obj = text4;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000662")]
	[Address(RVA = "0x1ADD458", Offset = "0x1AD9458", Length = "0x1A8")]
	private void _0024CXIQWA(_0024HMoClb _1, int _2)
	{
		string text6;
		if (~(_1._0024GsHclK ? 1u : 0u) == 0)
		{
			int num = default;
			if (num > 0)
			{
				string text4;
				if (_0024qUcwsR._0024UPgDUx(_1._0024QTYMNT, num))
				{
					string text = _0024heeIMv._0024GSIWlx(565);
					int num2 = default;
					string text2 = num2.ToString();
					string text3 = _0024heeIMv._0024GSIWlx(540);
					text4 = text + text2 + text3 + _1._0024yJzsMi;
					string text5 = text3;
				}
				else
				{
					text4 = _0024heeIMv._0024GSIWlx(199);
					string text5 = null;
				}
				object obj = this + 88;
				obj = text4;
				// not recovered: Method not found @1833880
				return;
			}
			text6 = _0024heeIMv._0024GSIWlx(564);
		}
		else
		{
			string text7 = _0024heeIMv._0024GSIWlx(356);
			text6 = _1._0024yJzsMi + text7;
		}
		object obj2 = this + 88;
		obj2 = text6;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000663")]
	[Address(RVA = "0x1ADD7B4", Offset = "0x1AD97B4", Length = "0x1F0")]
	public void _0024LAGNLi(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		string text;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v113 @ X0_v33+98]
			object obj5 = 0;
			RemotePlayer remotePlayer = ((PlayerNetwork)obj5)._0024AynqvE(_1);
			if ((bool)remotePlayer)
			{
				text = remotePlayer.DisplayName;
				goto IL_014f;
			}
		}
		else
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj6 = !flag2;
			if (obj6 != null)
			{
				throw new NullReferenceException();
			}
		}
		string text2 = _0024heeIMv._0024GSIWlx(566);
		text = text2;
		goto IL_014f;
		IL_014f:
		string text3 = _0024heeIMv._0024GSIWlx(567);
		int num = default;
		string text4 = num.ToString();
		string text5 = _0024heeIMv._0024GSIWlx(568);
		string text6 = text + text3 + text4 + text5;
		object obj7 = this + 88;
		obj7 = text6;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000664")]
	[Address(RVA = "0x1ADD698", Offset = "0x1AD9698", Length = "0x11C")]
	public void _0024wibmLs(char _1)
	{
		switch (_1 & 0xFFFF)
		{
		case 62:
			_0024CbhqUi();
			break;
		case 60:
		{
			string text4 = _0024TeAxne;
			string text6;
			if (text4._stringLength > 0)
			{
				int length = text4._stringLength - 1;
				string text5 = text4.Substring(0, length);
				text6 = text5;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj2 = 0;
				text6 = (string)obj2;
			}
			object obj3 = this + 272;
			_0024TeAxne = text6;
			// not recovered: Method not found @1833880
			break;
		}
		default:
		{
			string text = _0024TeAxne;
			if (text._stringLength <= 11)
			{
				char c = default;
				string text2 = c.ToString();
				string text3 = text + text2;
				_0024TeAxne = text3;
				object obj = this + 272;
				// not recovered: Method not found @1833880
			}
			break;
		}
		}
	}

	[Token(Token = "0x6000665")]
	[Address(RVA = "0x1ADD9A4", Offset = "0x1AD99A4", Length = "0x10")]
	public void _0024gVJNpU(char _1)
	{
		if (~(_0024SehLLw ? 1u : 0u) == 0)
		{
			_0024wibmLs(_1);
		}
		else
		{
			_0024WwTiYo(_1);
		}
	}

	[Token(Token = "0x6000666")]
	[Address(RVA = "0x1ADD9B4", Offset = "0x1AD99B4", Length = "0xADC")]
	public void _0024WwTiYo(char _1)
	{
		object obj = this + 200;
		if (obj != null && _0024QkndYG == _0024EiVgFn && _0024EiVgFn != 0 && char.IsDigit(_1))
		{
			string text = (string)obj;
			if (text._stringLength <= 4)
			{
				char c = default;
				string text2 = c.ToString();
				string text3 = text + text2;
				obj = text3;
				// not recovered: Method not found @1833880
			}
			return;
		}
		obj = 0;
		// not recovered: Method not found @1833880
		string text4 = _0024heeIMv._0024GSIWlx(364);
		int num = text4.IndexOf(_1);
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj2 = !flag;
		ulong num3;
		if (obj2 == null)
		{
			List<System.__Canon> listed = (List<System.__Canon>)(object)Listed;
			if (num < listed._size)
			{
				System.__Canon _Canon = listed[num];
				// not recovered: Unmanaged memory load: [v194 @ X0_v40 (System.__Canon)+10]
				if (0 != _0024EiVgFn)
				{
					goto IL_029f;
				}
			}
			num3 = 0uL;
			goto IL_04c2;
		}
		bool flag2 = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
		object obj3 = 0;
		if (flag2)
		{
			if (!_0024rBVOZE)
			{
				return;
			}
			bool flag3 = _0024RDPaOs;
			bool flag4 = !flag3;
			object obj4 = !flag4;
			object obj5 = ~obj4;
			int _2 = ((obj5 != null) ? 569 : (569 + 1));
			string text5 = _0024heeIMv._0024GSIWlx(_2);
			num = text5.IndexOf(_1);
			int num4 = (int)(num & 0x80000000L);
			bool flag5 = num4 == 0;
			obj3 = 0;
			if (!flag5)
			{
				string text6 = _0024heeIMv._0024GSIWlx(422);
				int num5 = text6.IndexOf(_1);
				if (num5 < 2)
				{
					return;
				}
				string text7 = _0024heeIMv._0024GSIWlx(422);
				int _3 = text7.IndexOf(_1);
				bool flag6 = _0024oaMVOp((Badge)_3);
				bool flag7 = !flag6;
				object obj6 = !flag7;
				obj3 = 0;
				if (obj6 == null)
				{
					return;
				}
			}
		}
		int num6 = _1 & 0xFFFF;
		object obj7 = num6 - 33;
		bool flag8 = (nint)obj7 < 61;
		object obj8 = !flag8;
		object obj9 = obj7 - 61;
		bool flag9 = obj9 == null;
		object obj10 = !flag9;
		object obj11 = obj8 & obj10;
		if (obj11 == null)
		{
			object obj12 = 10874880 + 2072;
			// not recovered: Unmanaged memory load: [v314 @ X9_v6+v326 @ X8_v11*2]
			object obj13 = (nint)28171168 + (nint)0;
			// not recovered: Indirect jump: v261 @ X10_v2 (should have been resolved before IL gen)
			goto IL_029f;
		}
		if (num6 == 126)
		{
			string text8 = _0024lVcnGK._0024VUhRpj();
			object obj14 = this + 88;
			obj14 = text8;
			// not recovered: Method not found @1833880
		}
		return;
		IL_029f:
		System.__Canon _Canon2 = ((List<System.__Canon>)(object)Listed)[num];
		// not recovered: Unmanaged memory load: [v196 @ X0_v42 (System.__Canon)+10]
		num3 = 0uL;
		goto IL_04c2;
		IL_04c2:
		_0024EiVgFn = num3;
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x1ADEDB0", Offset = "0x1ADADB0", Length = "0xFC")]
	private void _0024LHJmhz(_0024HMoClb _1)
	{
		string text;
		string text2;
		if (~(_1._0024GsHclK ? 1u : 0u) == 0)
		{
			_0024sKEztr(_1._0024QTYMNT, 2);
			Smite._0024pXhzsS(_1._0024QTYMNT);
			text = _0024heeIMv._0024GSIWlx(582);
			text2 = _1._0024yJzsMi;
		}
		else
		{
			string text3 = _0024heeIMv._0024GSIWlx(356);
			text2 = text3;
			text = _1._0024yJzsMi;
		}
		string text4 = text + text2;
		object obj = this + 88;
		obj = text4;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000668")]
	[Address(RVA = "0x1ADEEAC", Offset = "0x1ADAEAC", Length = "0x2F0")]
	private void _0024OVAUEN(_0024HMoClb _1, int _2, bool _3)
	{
		bool flag = _1._0024QTYMNT == null;
		int _4 = (int)_1._0024QTYMNT;
		if (!flag)
		{
			_0024lPEDlQ.Case obj = _0024lPEDlQ._0024lrDfyk(_1._0024QTYMNT);
			if (obj != null)
			{
				int num = obj.Reason;
				_4 = num;
			}
			else
			{
				_4 = 0;
			}
		}
		if (~(_0024baHOvT ? 1u : 0u) == 0)
		{
			_0024asCRaI._0024dtIOJs(_1._0024PMhzxd, _1._0024yJzsMi, _2, _4);
		}
		else
		{
			_0024fEzwKg._0024ViTbTy(_1._0024PMhzxd, _1._0024yJzsMi, _2, _4);
		}
		if (~(_0024baHOvT ? 1u : 0u) == 0 && ~(_1._0024GsHclK ? 1u : 0u) == 0)
		{
			_0024bBlagq._0024lUeiTJ(_1._0024QTYMNT);
		}
		if (_1._0024QTYMNT != null)
		{
			bool flag2 = (byte)(~(_0024baHOvT ? 1u : 0u)) != 0;
			object obj2 = !flag2;
			if (obj2 == null)
			{
			}
			_0024asCRaI._0024vvgFqO(_1._0024QTYMNT, _2);
		}
		if (_3)
		{
			if (~(_0024baHOvT ? 1u : 0u) == 0)
			{
			}
			_0024fEzwKg._0024gfPIEI(_1._0024PMhzxd, _1._0024yJzsMi, _2, _4, _5: false);
		}
		if (~(_1._0024GsHclK ? 1u : 0u) == 0)
		{
			Smite._0024pXhzsS(_1._0024QTYMNT);
		}
		string text = _0024heeIMv._0024GSIWlx(583);
		string text2 = _0024heeIMv._0024GSIWlx(464);
		string text3;
		if (_2 > 65534)
		{
			text3 = _0024heeIMv._0024GSIWlx(533);
		}
		else
		{
			string text4 = _0024GfDVMU(_2);
			string oldValue = _0024heeIMv._0024GSIWlx(584);
			// not recovered: Unmanaged memory load: [3CD4A78]
			object newValue = 0;
			text3 = text4.Replace(oldValue, (string)newValue);
		}
		string text5 = text + _1._0024yJzsMi + text2 + text3;
		object obj3 = this + 88;
		obj3 = text5;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000669")]
	[Address(RVA = "0x1ADE5B4", Offset = "0x1ADA5B4", Length = "0x204")]
	private void _0024mDTZTS(_0024HMoClb _1)
	{
		Badge badge = _0024bBlagq._0024YSajSS(_1._0024QTYMNT);
		int _2;
		if (_0024upEjhp(_1._0024QTYMNT))
		{
			_2 = 585;
			goto IL_029e;
		}
		if (_0024GLSFKg._0024fPscMh(_1._0024QTYMNT))
		{
			object obj = badge - 2;
			bool flag = obj == null;
			object obj2 = !flag;
			Badge _3 = (Badge)(obj2 << 1);
			_0024uRaFPa(_1, _3);
			return;
		}
		string text;
		string text2;
		string text3;
		int _5;
		nint num;
		if (~(_1._0024GsHclK ? 1u : 0u) == 0)
		{
			object obj3;
			if (_0024bBlagq._0024ueTJMh(_1._0024QTYMNT, Badge.Creator, _0024SJKeVH))
			{
				int _4 = ((badge != Badge.Creator) ? 586 : (586 + 1));
				text = _0024heeIMv._0024GSIWlx(_4);
				text2 = _1._0024yJzsMi;
				obj3 = 0;
				goto IL_0261;
			}
			Badge badge2 = _0024bBlagq._0024YSajSS(_1._0024QTYMNT);
			if (badge2 != Badge.Owner)
			{
				obj3 = 0;
				num = (nint)_0024SJKeVH;
				_2 = 199;
				goto IL_029e;
			}
			text3 = _1._0024yJzsMi;
			obj3 = 0;
			_5 = 522;
		}
		else
		{
			text3 = _1._0024yJzsMi;
			_5 = 356;
		}
		string text4 = _0024heeIMv._0024GSIWlx(_5);
		text2 = text4;
		text = text3;
		goto IL_0261;
		IL_0261:
		string text5 = text + text2;
		num = unchecked((nint)null);
		goto IL_0218;
		IL_029e:
		text5 = _0024heeIMv._0024GSIWlx(_2);
		goto IL_0218;
		IL_0218:
		object obj4 = this + 88;
		obj4 = text5;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600066A")]
	[Address(RVA = "0x1ADE7B8", Offset = "0x1ADA7B8", Length = "0x4F8")]
	private void _0024YXfenn(_0024HMoClb _1, Badge _2)
	{
		string text4;
		string text6;
		int _4;
		string text5;
		if (_1 != null)
		{
			string _3 = _1._0024QTYMNT;
			if (_1._0024QTYMNT == null)
			{
				return;
			}
			Badge badge = default;
			if (badge != Badge.CoOwner)
			{
				bool flag = _0024GLSFKg._0024fPscMh(_1._0024QTYMNT);
				_3 = _1._0024QTYMNT;
				if (!flag)
				{
					Badge badge3;
					if (_0024upEjhp(_1._0024QTYMNT))
					{
						Badge badge2 = _0024Mzvdqy(_1._0024QTYMNT);
						badge3 = badge2;
					}
					else
					{
						badge3 = Badge.None;
					}
					if (badge3 == badge)
					{
						_0024bBlagq._0024mevzyS(_1._0024QTYMNT);
						_0024qhOLel(_1, badge, Badge.None);
						if (_0024KJGWkx(_1._0024QTYMNT))
						{
							// not recovered: Unmanaged memory load: [3CD7DF0]
							object obj = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							Badge[] array = default;
							if (array == null)
							{
								goto IL_05c0;
							}
							_ = 2;
							_0024asCRaI._0024AnEFNQ(_1._0024QTYMNT, _1._0024yJzsMi, array);
						}
						// not recovered: Unmanaged memory load: [3CD7CD0]
						object obj2 = 0;
						object obj3 = obj2;
						// not recovered: Unmanaged memory load: [v450 @ X0_v88+98]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [v134 @ X8_v38+70]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v134 @ X8_v38+70]
							bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1._0024QTYMNT);
							_0024ZGHSUh(_1._0024QTYMNT, null);
							string text = _0024heeIMv._0024GSIWlx(588);
							string text2 = _0024bBlagq._0024pBjitE(badge);
							string text3 = _0024heeIMv._0024GSIWlx(589);
							text4 = _1._0024yJzsMi + text + text2 + text3;
							nint num = (nint)text3;
							text5 = text2;
							goto IL_052e;
						}
					}
					else
					{
						if (~(_1._0024GsHclK ? 1u : 0u) != 0)
						{
							text6 = _1._0024yJzsMi;
							_4 = 356;
							goto IL_068b;
						}
						Badge badge4 = _0024bBlagq._0024YSajSS(_1._0024QTYMNT);
						if (badge4 != badge)
						{
							text5 = _0024SJKeVH;
							bool flag3 = _0024bBlagq._0024ueTJMh(_1._0024QTYMNT, badge, _0024SJKeVH);
							bool flag4 = !flag3;
							nint num = unchecked((nint)null);
							if (flag4)
							{
								Badge badge5 = _0024bBlagq._0024YSajSS(_1._0024QTYMNT);
								if (badge5 == Badge.Owner)
								{
									text6 = _1._0024yJzsMi;
									num = unchecked((nint)null);
									_4 = 522;
									goto IL_068b;
								}
								text4 = _0024heeIMv._0024GSIWlx(199);
								num = unchecked((nint)null);
								goto IL_052e;
							}
						}
						int num2 = _0024bBlagq._0024QIYDhP(badge3);
						int num3 = _0024bBlagq._0024QIYDhP(badge);
						if (num2 > num3)
						{
							_0024qhOLel(_1, badge3, badge);
						}
						_0024asCRaI._0024DCFxMR(_1._0024QTYMNT, badge);
						if (_0024iRpqIZ != null)
						{
							bool flag5 = ((HashSet<System.__Canon>)(object)_0024iRpqIZ).Remove((System.__Canon)(object)_1._0024QTYMNT);
							if (_0024bBlagq._0024lEwBPI(badge))
							{
								_0024asCRaI._0024DCFxMR(_1._0024QTYMNT, Badge.Mod);
								_0024asCRaI._0024DCFxMR(_1._0024QTYMNT, Badge.Creator);
							}
							// not recovered: Unmanaged memory load: [3CD7CD0]
							object obj5 = 0;
							object obj6 = obj5;
							// not recovered: Unmanaged memory load: [v537 @ X0_v47+98]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v135 @ X8_v23+70]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v135 @ X8_v23+70]
								bool flag6 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1._0024QTYMNT);
								_0024ZGHSUh(_1._0024QTYMNT, _1._0024yJzsMi, badge);
								_0024iFLoyJ = false;
								string text7 = _0024heeIMv._0024GSIWlx(511);
								string text8 = _0024bBlagq._0024pBjitE(badge);
								text4 = _1._0024yJzsMi + text7 + text8;
								nint num = unchecked((nint)null);
								text5 = text8;
								goto IL_052e;
							}
						}
					}
					goto IL_05c0;
				}
			}
			Badge badge6 = _0024GLSFKg._0024IUsfXr(_3);
			if ((object)this != null)
			{
				if (badge6 == badge)
				{
				}
				_0024uRaFPa(_1, Badge.None);
				return;
			}
		}
		goto IL_05c0;
		IL_068b:
		string text9 = _0024heeIMv._0024GSIWlx(_4);
		text4 = text6 + text9;
		text5 = null;
		goto IL_052e;
		IL_052e:
		object obj8 = this + 88;
		obj8 = text4;
		// not recovered: Method not found @1833880
		return;
		IL_05c0:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600066B")]
	[Address(RVA = "0x1ADF37C", Offset = "0x1ADB37C", Length = "0x15C")]
	private static void _0024qhOLel(_0024HMoClb _1, Badge _2, Badge _3)
	{
		// not recovered: Unmanaged memory load: [3CDA638]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD6E20]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA648]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA650]
		object obj5 = 0;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v90 @ X0_v6+98]
		object obj7 = 0;
		Predicate<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> match = new Predicate<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(obj2, (IntPtr)obj5);
		// not recovered: Unmanaged memory load: [v92 @ X8_v4+D8]
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum[] _4 = Array.FindAll((Unity.IL2CPP.Metadata.__Il2CppInt32Enum[])0, match);
		_0024asCRaI._0024AnEFNQ(_1._0024QTYMNT, _1._0024yJzsMi, (Badge[])(object)_4);
	}

	[Token(Token = "0x600066C")]
	[Address(RVA = "0x1ADF19C", Offset = "0x1ADB19C", Length = "0x1E0")]
	private void _0024sKEztr(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		_0024bBlagq._0024lUeiTJ(_1);
		Encoding uTF = Encoding.UTF8;
		if (uTF != null)
		{
			nint num = (nint)uTF;
			// not recovered: Indirect call: [v187 @ X8_v13 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			Array array = default;
			if (array != null)
			{
				// not recovered: Unmanaged memory load: [3CD48C8]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v191 @ X0_v19 (System.Array)+18]
				object obj5 = (nint)0 + (nint)4;
				// not recovered: Unknown call target operand: "SzArrayNew"
				Array array2 = default;
				if (array2 != null)
				{
					_ = 40;
					// not recovered: Unmanaged memory load: [v218 @ X0_v21 (System.Array)+18]
					bool flag = (nint)0 < (nint)2;
					object obj6 = !flag;
					// not recovered: Unmanaged memory load: [v218 @ X0_v21 (System.Array)+18]
					object obj7 = -2;
					bool flag2 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag2;
					if (obj9 != null)
					{
						goto IL_020b;
					}
					int num2 = _2 >> 8;
					// not recovered: Unmanaged memory load: [v191 @ X0_v19 (System.Array)+18]
					_ = 0;
					// not recovered: Unmanaged memory load: [v191 @ X0_v19 (System.Array)+18]
					Array.Copy(array, 0, array2, 4, 0);
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v218 @ X0_v21 (System.Array)+18]
						((PlayerNetwork)obj3)._0024QVlDOa(_1, (byte[])array2, 0, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_020b;
		IL_020b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600066D")]
	[Address(RVA = "0x1ADF4E0", Offset = "0x1ADB4E0", Length = "0x304")]
	public unsafe static void _0024sQwhxj(string _1, byte[] _2, int _3)
	{
		Badge badge = _0024bBlagq._0024YSajSS(_1);
		if (_3 < 4 || (badge != Badge.Owner && !_0024bBlagq._0024pBMqOa(badge)))
		{
			return;
		}
		bool flag = _2.Length < 1;
		object obj = !flag;
		object obj2 = _2.Length - 1;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		DateTime dateTime;
		if (obj4 == null && _2.Length != 2)
		{
			bool flag3 = _2.Length < 3;
			object obj5 = !flag3;
			object obj6 = _2.Length - 3;
			bool flag4 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag4;
			if (obj8 == null)
			{
				object obj9 = _2[3] + 4;
				bool flag5 = (nint)obj9 < _3;
				object obj10 = !flag5;
				object obj11 = obj9 - _3;
				bool flag6 = obj11 == null;
				object obj12 = !flag6;
				object obj13 = obj10 & obj12;
				if (obj13 != null)
				{
					return;
				}
				byte b = _2[1];
				Encoding uTF = Encoding.UTF8;
				nint num = (nint)uTF;
				// not recovered: Indirect call: [v287 @ X8_v8 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CD4C08]
				object obj14 = 0;
				object obj15 = obj14;
				// not recovered: Unmanaged memory load: [v305 @ X8_v13+98]
				object obj16 = 0;
				UnityEngine.Object obj17 = (UnityEngine.Object)obj16;
				if (!(UnityEngine.Object)obj16)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v171 @ X21_v6 (UnityEngine.Object)+90]
				bool flag7 = (Handle)0 == null;
				bool flag8 = !flag7;
				object obj18 = !flag8;
				if (obj18 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v171 @ X21_v6 (UnityEngine.Object)+90]
				object obj19 = 0;
				object obj20 = obj19;
				// not recovered: Indirect call: [v169 @ X8_v15+160] (should have been resolved before IL gen)
				string text = default;
				string text2 = default;
				bool flag9 = text != text2;
				bool flag10 = !flag9;
				object obj21 = !flag10;
				if (obj21 != null)
				{
					return;
				}
				Badge _4 = _0024bBlagq._0024ZMneaX;
				if (!_0024bBlagq._0024KLHpAo(badge, _4))
				{
					return;
				}
				if (badge == Badge.Owner)
				{
					if (_2[1] == 65535)
					{
						// not recovered: Unmanaged memory load: [3CD7768]
						object obj22 = 0;
						object obj23 = obj22;
						// not recovered: Unmanaged memory load: [v398 @ X0_v54+98]
						dateTime = (DateTime)((nint)0 + (nint)24);
						goto IL_0579;
					}
				}
				else
				{
					object obj24 = _2[1] - 10;
					bool flag11 = (nint)obj24 < 0;
					int num2 = _2[1] ^ 0xA;
					int num3 = _2[1] ^ obj24;
					int num4 = num2 & num3;
					bool flag12 = num4 < 0;
					bool flag13 = flag11 == flag12;
					object obj25 = !flag13;
					object obj26 = ~obj25;
					byte b2 = (byte)((obj26 != null) ? 10 : _2[1]);
					bool flag14 = b == 0;
					object obj27 = !flag14;
					object obj28 = ~obj27;
					b = (byte)((obj28 != null) ? 1 : b2);
				}
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime3 = default;
				DateTime dateTime2 = dateTime3.AddMinutes((int)b);
				dateTime = (DateTime)(&dateTime3);
				goto IL_0579;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0579:
		long ticks = ((DateTime*)dateTime)->Ticks;
		string key = _0024heeIMv._0024GSIWlx(456);
		long num5 = default;
		string value = num5.ToString();
		PlayerPrefs.SetString(key, value);
		string key2 = _0024heeIMv._0024GSIWlx(457);
		PlayerPrefs.DeleteKey(key2);
		PlayerPrefs.Save();
		Smite._0024WbJoML();
	}

	[Token(Token = "0x600066E")]
	[Address(RVA = "0x1ADF7E4", Offset = "0x1ADB7E4", Length = "0x290")]
	public SessionRules()
	{
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA658]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7ED0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA288]
		object obj5 = 0;
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj6 = this + 40;
		obj6 = hashSet;
		// not recovered: Method not found @1833880
		_0024isYYhB = -1;
		object obj7 = this + 88;
		obj7 = obj2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = this + 104;
		obj8 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj9 = this + 112;
		obj9 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj10 = this + 120;
		obj10 = list3;
		// not recovered: Method not found @1833880
		_0024QyvyRF = -1;
		alertVolume = 0.55f;
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj11 = this + 240;
		obj11 = list4;
		// not recovered: Method not found @1833880
		object obj12 = this + 272;
		_0024TeAxne = (string)obj2;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CDA680]
		object obj13 = 0;
		List<System.__Canon> list5 = new List<System.__Canon>();
		object obj14 = this + 280;
		_0024vgxdLO = (List<_0024cjsOiz>)(object)list5;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CDA670]
		object obj15 = 0;
		Dictionary<ulong, System.__Canon> dictionary = new Dictionary<ulong, System.__Canon>();
		object obj16 = this + 288;
		_0024QyniRi = (Dictionary<ulong, _0024cjsOiz>)(object)dictionary;
		// not recovered: Method not found @1833880
		_0024Yvaqdv = -1;
		base._002Ector();
	}
}
