using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200014D")]
public abstract class Vehicle : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200014E")]
	public class Seat
	{
		[Token(Token = "0x4000C6C")]
		[FieldOffset(Offset = "0x10")]
		public string label;

		[Token(Token = "0x4000C6D")]
		[FieldOffset(Offset = "0x18")]
		public string title;

		[Token(Token = "0x4000C6E")]
		[FieldOffset(Offset = "0x20")]
		public Transform eye;

		[Token(Token = "0x4000C6F")]
		[FieldOffset(Offset = "0x28")]
		public Transform handle;

		[Token(Token = "0x4000C70")]
		[FieldOffset(Offset = "0x30")]
		public Transform exit;

		[Token(Token = "0x4000C71")]
		[FieldOffset(Offset = "0x38")]
		public Transform sign;

		[Token(Token = "0x4000C72")]
		[FieldOffset(Offset = "0x40")]
		public float reach;

		[Token(Token = "0x4000C73")]
		[FieldOffset(Offset = "0x48")]
		public MountedGun gun;

		[Token(Token = "0x60009E5")]
		[Address(RVA = "0x1B221D4", Offset = "0x1B1E1D4", Length = "0x90")]
		public Seat()
		{
		}
	}

	[Token(Token = "0x200014F")]
	private struct _0024JXDrMa
	{
		[Token(Token = "0x4000C74")]
		[FieldOffset(Offset = "0x0")]
		public float _0024wMKmqv;

		[Token(Token = "0x4000C75")]
		[FieldOffset(Offset = "0x4")]
		public Vector3 _0024QgHjTa;

		[Token(Token = "0x4000C76")]
		[FieldOffset(Offset = "0x10")]
		public Quaternion _0024GAlGkI;

		[Token(Token = "0x4000C77")]
		[FieldOffset(Offset = "0x20")]
		public float _0024LoNiiQ;

		[Token(Token = "0x4000C78")]
		[FieldOffset(Offset = "0x24")]
		public float _0024zAasMV;

		[Token(Token = "0x4000C79")]
		[FieldOffset(Offset = "0x28")]
		public float _0024ZHGDot;
	}

	[Token(Token = "0x2000152")]
	public class _0024uB
	{
	}

	[Token(Token = "0x4000C40")]
	[FieldOffset(Offset = "0x20")]
	public string title;

	[Token(Token = "0x4000C41")]
	[FieldOffset(Offset = "0x28")]
	public Seat[] seats;

	[Token(Token = "0x4000C42")]
	[FieldOffset(Offset = "0x30")]
	public Transform home;

	[Token(Token = "0x4000C43")]
	[FieldOffset(Offset = "0x38")]
	public Collider[] shell;

	[Token(Token = "0x4000C44")]
	[FieldOffset(Offset = "0x40")]
	public Transform engineSpot;

	[Token(Token = "0x4000C45")]
	[FieldOffset(Offset = "0x48")]
	public float blastSize;

	[Token(Token = "0x4000C46")]
	[FieldOffset(Offset = "0x4C")]
	public int chainBlasts;

	[Token(Token = "0x4000C47")]
	[FieldOffset(Offset = "0x50")]
	public float engineNear;

	[Token(Token = "0x4000C48")]
	[FieldOffset(Offset = "0x58")]
	public GameObject looks;

	[Token(Token = "0x4000C49")]
	[FieldOffset(Offset = "0x60")]
	public Bounds hull;

	[Token(Token = "0x4000C4A")]
	[FieldOffset(Offset = "0x78")]
	public float maxHealth;

	[Token(Token = "0x4000C4B")]
	[FieldOffset(Offset = "0x7C")]
	public float plating;

	[Token(Token = "0x4000C4C")]
	[FieldOffset(Offset = "0x80")]
	public float blastTaken;

	[Token(Token = "0x4000C4D")]
	[FieldOffset(Offset = "0x84")]
	public int warheads;

	[Token(Token = "0x4000C4E")]
	[FieldOffset(Offset = "0x88")]
	public float respawnTime;

	[Token(Token = "0x4000C4F")]
	[FieldOffset(Offset = "0x8C")]
	public float recallDelay;

	[Token(Token = "0x4000C50")]
	[FieldOffset(Offset = "0x90")]
	public Transform[] pipes;

	[Token(Token = "0x4000C51")]
	[FieldOffset(Offset = "0x98")]
	public AudioClip stopClip;

	[Token(Token = "0x4000C52")]
	[FieldOffset(Offset = "0xA0")]
	public float wreckTime;

	[Token(Token = "0x4000C53")]
	[FieldOffset(Offset = "0xA8")]
	public Wreckage bits;

	[Token(Token = "0x4000C54")]
	[FieldOffset(Offset = "0xB0")]
	public AudioClip engineClip;

	[Token(Token = "0x4000C55")]
	[FieldOffset(Offset = "0xB8")]
	public AudioClip startClip;

	[Token(Token = "0x4000C56")]
	[FieldOffset(Offset = "0xC0")]
	public float engineVolume;

	[Token(Token = "0x4000C57")]
	[FieldOffset(Offset = "0xC4")]
	public float engineRange;

	[Token(Token = "0x4000C58")]
	[FieldOffset(Offset = "0xC8")]
	public float signPeriod;

	[CompilerGenerated]
	[Token(Token = "0x4000C59")]
	[FieldOffset(Offset = "0xCC")]
	private int _0024ybOVDY;

	[CompilerGenerated]
	[Token(Token = "0x4000C5A")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024IfvPZG;

	[CompilerGenerated]
	[Token(Token = "0x4000C5B")]
	[FieldOffset(Offset = "0xD4")]
	private bool _0024tZgcUi;

	[CompilerGenerated]
	[Token(Token = "0x4000C5C")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024wBnZet;

	[CompilerGenerated]
	[Token(Token = "0x4000C5D")]
	[FieldOffset(Offset = "0xDC")]
	private Vector3 _0024ihHDYM;

	[CompilerGenerated]
	[Token(Token = "0x4000C5E")]
	[FieldOffset(Offset = "0xE8")]
	private string _0024ibBCrg;

	[Token(Token = "0x4000C5F")]
	[FieldOffset(Offset = "0xF0")]
	protected AudioSource _0024qGHxNH;

	[Token(Token = "0x4000C60")]
	[FieldOffset(Offset = "0xF8")]
	protected float _0024sjPBvN;

	[Token(Token = "0x4000C61")]
	[FieldOffset(Offset = "0xFC")]
	protected bool _0024oyPBkb;

	[Token(Token = "0x4000C62")]
	[FieldOffset(Offset = "0x100")]
	private readonly List<_0024JXDrMa> _0024teaOyG;

	[Token(Token = "0x4000C63")]
	[FieldOffset(Offset = "0x108")]
	private float _0024nWEqkP;

	[Token(Token = "0x4000C64")]
	[FieldOffset(Offset = "0x110")]
	private string _0024JmeRbj;

	[Token(Token = "0x4000C65")]
	[FieldOffset(Offset = "0x118")]
	private Vector3 _0024QCYOQQ;

	[Token(Token = "0x4000C66")]
	[FieldOffset(Offset = "0x128")]
	private Renderer[] _0024BDlHkH;

	[Token(Token = "0x4000C67")]
	[FieldOffset(Offset = "0x130")]
	private MaterialPropertyBlock _0024SfUziu;

	[Token(Token = "0x4000C68")]
	[FieldOffset(Offset = "0x138")]
	private float _0024OfgqXx;

	[Token(Token = "0x4000C69")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024alOvTi;

	[Token(Token = "0x4000C6A")]
	private const float _0024WmhpOk = 0.13f;

	[Token(Token = "0x4000C6B")]
	protected static readonly RaycastHit[] _0024UhlsFW;

	[Token(Token = "0x17000138")]
	public int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x1B20790", Offset = "0x1B1C790", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x1B20798", Offset = "0x1B1C798", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x17000139")]
	public float _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600099C")]
		[Address(RVA = "0x1B207A0", Offset = "0x1B1C7A0", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099D")]
		[Address(RVA = "0x1B207A8", Offset = "0x1B1C7A8", Length = "0x8")]
		protected set
		{
		}
	}

	[Token(Token = "0x1700013A")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x600099E")]
		[Address(RVA = "0x1B207B0", Offset = "0x1B1C7B0", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x1B207B8", Offset = "0x1B1C7B8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700013B")]
	public float _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x60009A0")]
		[Address(RVA = "0x1B207C0", Offset = "0x1B1C7C0", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A1")]
		[Address(RVA = "0x1B207C8", Offset = "0x1B1C7C8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700013C")]
	public Vector3 _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x1B207D0", Offset = "0x1B1C7D0", Length = "0xC")]
		get
		{
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x1B207DC", Offset = "0x1B1C7DC", Length = "0xC")]
		protected set
		{
		}
	}

	[Token(Token = "0x1700013D")]
	public string _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x1B207E8", Offset = "0x1B1C7E8", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x1B207F0", Offset = "0x1B1C7F0", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x1700013E")]
	public abstract string _0024WGppCI
	{
		[Token(Token = "0x60009B2")]
		get;
	}

	[Token(Token = "0x1700013F")]
	public virtual bool _0024OrCBuW
	{
		[Token(Token = "0x60009B4")]
		[Address(RVA = "0x1B20C50", Offset = "0x1B1CC50", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000140")]
	protected virtual string _0024IVYkWz
	{
		[Token(Token = "0x60009B5")]
		[Address(RVA = "0x1B20C58", Offset = "0x1B1CC58", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000141")]
	public virtual bool _0024qpRVuG
	{
		[Token(Token = "0x60009B6")]
		[Address(RVA = "0x1B20C60", Offset = "0x1B1CC60", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000142")]
	public virtual byte _0024eBNpgR
	{
		[Token(Token = "0x60009B7")]
		[Address(RVA = "0x1B20C68", Offset = "0x1B1CC68", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000143")]
	protected virtual Vector3 _0024vnTxuA
	{
		[Token(Token = "0x60009D1")]
		[Address(RVA = "0x1B20D84", Offset = "0x1B1CD84", Length = "0x60")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60009A6")]
	[Address(RVA = "0x1B17DC8", Offset = "0x1B13DC8", Length = "0x2D8")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0x1B207F8", Offset = "0x1B1C7F8", Length = "0x250")]
	public void _0024nYntJP()
	{
	}

	[Token(Token = "0x60009A8")]
	protected abstract void _0024HBjpFK();

	[Token(Token = "0x60009A9")]
	protected abstract void _0024PaBRSF();

	[Token(Token = "0x60009AA")]
	public abstract void _0024rNtmZz(float _1, bool _2);

	[Token(Token = "0x60009AB")]
	protected abstract void _0024nXmHnV(float _1);

	[Token(Token = "0x60009AC")]
	protected abstract void _0024ilLrlx(out float _1, out float _2, out float _3);

	[Token(Token = "0x60009AD")]
	protected abstract void _0024AGKSWI(float _1, float _2, float _3);

	[Token(Token = "0x60009AE")]
	public abstract bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3);

	[Token(Token = "0x60009AF")]
	public abstract void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3);

	[Token(Token = "0x60009B0")]
	public abstract void _0024UKjRdG(int _1);

	[Token(Token = "0x60009B1")]
	public abstract void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3);

	[Token(Token = "0x60009B3")]
	public abstract Vector3 _0024NXMiqO(Vector3 _1);

	[Token(Token = "0x60009B8")]
	[Address(RVA = "0x1B20C70", Offset = "0x1B1CC70", Length = "0x4")]
	public virtual void _0024RNbxMr(byte _1)
	{
	}

	[Token(Token = "0x60009B9")]
	[Address(RVA = "0x1B20C74", Offset = "0x1B1CC74", Length = "0x8")]
	public virtual bool _0024ffILEJ()
	{
		return false;
	}

	[Token(Token = "0x60009BA")]
	[Address(RVA = "0x1B20C7C", Offset = "0x1B1CC7C", Length = "0x14")]
	public virtual Transform _0024PLyezO(int _1)
	{
		return null;
	}

	[Token(Token = "0x60009BB")]
	[Address(RVA = "0x1B20C90", Offset = "0x1B1CC90", Length = "0x8")]
	public virtual bool _0024anyXqY(int _1)
	{
		return false;
	}

	[Token(Token = "0x60009BC")]
	[Address(RVA = "0x1B20C98", Offset = "0x1B1CC98", Length = "0x8")]
	public virtual string _0024PfCcnE(int _1, bool _2, float _3, bool _4)
	{
		return null;
	}

	[Token(Token = "0x60009BD")]
	[Address(RVA = "0x1B20CA0", Offset = "0x1B1CCA0", Length = "0x8")]
	public virtual string _0024RqQiAR(int _1)
	{
		return null;
	}

	[Token(Token = "0x60009BE")]
	[Address(RVA = "0x1B20CA8", Offset = "0x1B1CCA8", Length = "0x8")]
	public virtual bool _0024NsQqwM(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x60009BF")]
	[Address(RVA = "0x1B20CB0", Offset = "0x1B1CCB0", Length = "0x8")]
	public virtual bool _0024jlOQYp(int _1, int _2, Vector3 _3)
	{
		return false;
	}

	[Token(Token = "0x60009C0")]
	[Address(RVA = "0x1B20CB8", Offset = "0x1B1CCB8", Length = "0x4")]
	public virtual void _0024tHCxUZ(int _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x60009C1")]
	[Address(RVA = "0x1B20CBC", Offset = "0x1B1CCBC", Length = "0x4")]
	public virtual void _0024RVeAib(int _1)
	{
	}

	[Token(Token = "0x60009C2")]
	[Address(RVA = "0x1B20CC0", Offset = "0x1B1CCC0", Length = "0x28")]
	public virtual bool _0024ykaOax(int _1, out Vector3 _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x60009C3")]
	[Address(RVA = "0x1B20CE8", Offset = "0x1B1CCE8", Length = "0x28")]
	public virtual bool _0024PImDKY(int _1, int _2, out Vector3 _3)
	{
		_3 = default;
		return false;
	}

	[Token(Token = "0x60009C4")]
	[Address(RVA = "0x1B20D10", Offset = "0x1B1CD10", Length = "0x8")]
	public virtual bool _0024MSTufi(Collider _1)
	{
		return false;
	}

	[Token(Token = "0x60009C5")]
	[Address(RVA = "0x1B20D18", Offset = "0x1B1CD18", Length = "0x8")]
	public virtual bool _0024CGRKzA(int _1)
	{
		return false;
	}

	[Token(Token = "0x60009C6")]
	[Address(RVA = "0x1B20D20", Offset = "0x1B1CD20", Length = "0x8")]
	public virtual bool _0024PSvtlW(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x60009C7")]
	[Address(RVA = "0x1B20D28", Offset = "0x1B1CD28", Length = "0x8")]
	public virtual bool _0024RbCDYO(int _1)
	{
		return false;
	}

	[Token(Token = "0x60009C8")]
	[Address(RVA = "0x1B20D30", Offset = "0x1B1CD30", Length = "0x8")]
	public virtual bool _0024WTKJLb(int _1, Vector3 _2, Vector3 _3)
	{
		return false;
	}

	[Token(Token = "0x60009C9")]
	[Address(RVA = "0x1B20D38", Offset = "0x1B1CD38", Length = "0x8")]
	public virtual bool _0024WJZbWi(int _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		return false;
	}

	[Token(Token = "0x60009CA")]
	[Address(RVA = "0x1B20D40", Offset = "0x1B1CD40", Length = "0x4")]
	public virtual void _0024JjlHSc(Vector3 _1)
	{
	}

	[Token(Token = "0x60009CB")]
	[Address(RVA = "0x1B20D44", Offset = "0x1B1CD44", Length = "0x8")]
	public virtual bool _0024yiKBxh(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x60009CC")]
	[Address(RVA = "0x1B20D4C", Offset = "0x1B1CD4C", Length = "0x8")]
	public virtual string _0024jLxwhC(int _1, Vector3 _2)
	{
		return null;
	}

	[Token(Token = "0x60009CD")]
	[Address(RVA = "0x1B20D54", Offset = "0x1B1CD54", Length = "0x8")]
	public virtual string _0024NVDzTe(int _1)
	{
		return null;
	}

	[Token(Token = "0x60009CE")]
	[Address(RVA = "0x1B20D5C", Offset = "0x1B1CD5C", Length = "0x8")]
	public virtual bool _0024vIRzzz(int _1)
	{
		return false;
	}

	[Token(Token = "0x60009CF")]
	[Address(RVA = "0x1B20D64", Offset = "0x1B1CD64", Length = "0x1C")]
	public virtual Vector3 _0024dCpMkJ(int _1)
	{
		return default;
	}

	[Token(Token = "0x60009D0")]
	[Address(RVA = "0x1B20D80", Offset = "0x1B1CD80", Length = "0x4")]
	public virtual void _0024dCORgi(float _1, string _2)
	{
	}

	[Token(Token = "0x60009D2")]
	[Address(RVA = "0x1B20B78", Offset = "0x1B1CB78", Length = "0xD8")]
	public void _0024bmFZlz(bool _1)
	{
	}

	[Token(Token = "0x60009D3")]
	[Address(RVA = "0x1B20DE4", Offset = "0x1B1CDE4", Length = "0xF0")]
	public void _0024xsCeyd(bool _1)
	{
	}

	[Token(Token = "0x60009D4")]
	[Address(RVA = "0x1B1B1AC", Offset = "0x1B171AC", Length = "0x64")]
	public void _0024zmtAXF(float _1, string _2)
	{
	}

	[Token(Token = "0x60009D5")]
	[Address(RVA = "0x1B20ED4", Offset = "0x1B1CED4", Length = "0x394")]
	public void _0024VajFhv(string _1)
	{
	}

	[IteratorStateMachine(typeof(_0024uB))]
	[Token(Token = "0x60009D6")]
	[Address(RVA = "0x1B21268", Offset = "0x1B1D268", Length = "0x6C")]
	private IEnumerator _0024aHQlUP()
	{
		return null;
	}

	[Token(Token = "0x60009D7")]
	[Address(RVA = "0x1B20A48", Offset = "0x1B1CA48", Length = "0x130")]
	private void _0024PLMAiI(float _1)
	{
	}

	[Token(Token = "0x60009D8")]
	[Address(RVA = "0x1B212FC", Offset = "0x1B1D2FC", Length = "0x320")]
	public void _0024ozfznm(string _1, float _2, Vector3 _3, Quaternion _4, Vector3 _5, float _6, float _7, float _8, float _9, bool _10)
	{
	}

	[Token(Token = "0x60009D9")]
	[Address(RVA = "0x1B2161C", Offset = "0x1B1D61C", Length = "0xC")]
	public void _0024TBOPSW(out float _1, out float _2, out float _3)
	{
		_1 = default;
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x60009DA")]
	[Address(RVA = "0x1B21628", Offset = "0x1B1D628", Length = "0x324")]
	private void _0024NBXgcl(float _1)
	{
	}

	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x1B2194C", Offset = "0x1B1D94C", Length = "0x1B0")]
	private void _0024iydBtf(Vector3 _1, Quaternion _2, float _3)
	{
	}

	[Token(Token = "0x60009DC")]
	[Address(RVA = "0x1B21AFC", Offset = "0x1B1DAFC", Length = "0x460")]
	public void _0024WnHxMn(float _1, bool _2, bool _3, bool _4)
	{
	}

	[Token(Token = "0x60009DD")]
	[Address(RVA = "0x1B21F5C", Offset = "0x1B1DF5C", Length = "0x204")]
	private void _0024gUcrKj(float _1)
	{
	}

	[Token(Token = "0x60009DE")]
	[Address(RVA = "0x1B1B948", Offset = "0x1B17948", Length = "0x1C4")]
	protected void _0024uaUlGp(int _1, float _2)
	{
	}

	[Token(Token = "0x60009DF")]
	[Address(RVA = "0x1B16F88", Offset = "0x1B12F88", Length = "0x100")]
	protected bool _0024mktgnT(float _1)
	{
		return false;
	}

	[Token(Token = "0x60009E0")]
	[Address(RVA = "0x1B1A1D8", Offset = "0x1B161D8", Length = "0x108")]
	protected bool _0024EntUVk(Vector3 _1, Vector3 _2, float _3, out RaycastHit _4)
	{
		_4 = default;
		return false;
	}

	[Token(Token = "0x60009E1")]
	[Address(RVA = "0x1B1A344", Offset = "0x1B16344", Length = "0x18C")]
	protected bool _0024GtdcWU(int _1, out RaycastHit _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x60009E2")]
	[Address(RVA = "0x1B1BB0C", Offset = "0x1B17B0C", Length = "0x1DC")]
	protected void _0024iuNxbH(float _1, float _2, float _3)
	{
	}

	[Token(Token = "0x60009E3")]
	[Address(RVA = "0x1B1CB7C", Offset = "0x1B18B7C", Length = "0xD4")]
	protected Vehicle()
	{
	}
}
