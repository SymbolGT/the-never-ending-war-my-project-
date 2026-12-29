using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000142")]
public class Chopper : Vehicle
{
	[Token(Token = "0x4000ABE")]
	[FieldOffset(Offset = "0x140")]
	public Transform rotor;

	[Token(Token = "0x4000ABF")]
	[FieldOffset(Offset = "0x148")]
	public Transform tail;

	[Token(Token = "0x4000AC0")]
	[FieldOffset(Offset = "0x150")]
	public Transform stick;

	[Token(Token = "0x4000AC1")]
	[FieldOffset(Offset = "0x158")]
	public Vector3 gripLocal;

	[Token(Token = "0x4000AC2")]
	[FieldOffset(Offset = "0x164")]
	public float gripReach;

	[Token(Token = "0x4000AC3")]
	[FieldOffset(Offset = "0x168")]
	public float spoolTime;

	[Token(Token = "0x4000AC4")]
	[FieldOffset(Offset = "0x16C")]
	public float cruise;

	[Token(Token = "0x4000AC5")]
	[FieldOffset(Offset = "0x170")]
	public float slide;

	[Token(Token = "0x4000AC6")]
	[FieldOffset(Offset = "0x174")]
	public float climb;

	[Token(Token = "0x4000AC7")]
	[FieldOffset(Offset = "0x178")]
	public float sink;

	[Token(Token = "0x4000AC8")]
	[FieldOffset(Offset = "0x17C")]
	public float tiltForward;

	[Token(Token = "0x4000AC9")]
	[FieldOffset(Offset = "0x180")]
	public float tiltSide;

	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0x184")]
	public float turnRate;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0x188")]
	public float tiltTime;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0x18C")]
	public float handForward;

	[Token(Token = "0x4000ACD")]
	[FieldOffset(Offset = "0x190")]
	public float handSide;

	[Token(Token = "0x4000ACE")]
	[FieldOffset(Offset = "0x194")]
	public float dead;

	[Token(Token = "0x4000ACF")]
	[FieldOffset(Offset = "0x198")]
	public float ease;

	[Token(Token = "0x4000AD0")]
	[FieldOffset(Offset = "0x19C")]
	public float ceiling;

	[Token(Token = "0x4000AD1")]
	[FieldOffset(Offset = "0x1A0")]
	public float bodyRadius;

	[Token(Token = "0x4000AD2")]
	[FieldOffset(Offset = "0x1A4")]
	public float rotorSpeed;

	[Token(Token = "0x4000AD3")]
	[FieldOffset(Offset = "0x1A8")]
	public AudioClip loop;

	[Token(Token = "0x4000AD4")]
	[FieldOffset(Offset = "0x1B0")]
	public AudioClip alarmClip;

	[Token(Token = "0x4000AD5")]
	[FieldOffset(Offset = "0x1B8")]
	public float alarmGap;

	[Token(Token = "0x4000AD6")]
	[FieldOffset(Offset = "0x1BC")]
	public float alarmVolume;

	[Token(Token = "0x4000AD7")]
	[FieldOffset(Offset = "0x1C0")]
	public Transform alarmSpot;

	[Token(Token = "0x4000AD8")]
	[FieldOffset(Offset = "0x1C8")]
	public Collider[] tailParts;

	[Token(Token = "0x4000AD9")]
	[FieldOffset(Offset = "0x1D0")]
	public float tailHealth;

	[Token(Token = "0x4000ADA")]
	[FieldOffset(Offset = "0x1D4")]
	public float fallSpeed;

	[Token(Token = "0x4000ADB")]
	[FieldOffset(Offset = "0x1D8")]
	public float fallBuild;

	[Token(Token = "0x4000ADC")]
	[FieldOffset(Offset = "0x1DC")]
	public float fallLimit;

	[Token(Token = "0x4000ADD")]
	[FieldOffset(Offset = "0x1E0")]
	private Vector3 _0024UprrbH;

	[Token(Token = "0x4000ADE")]
	[FieldOffset(Offset = "0x1EC")]
	private float _0024BvXaNb;

	[Token(Token = "0x4000ADF")]
	[FieldOffset(Offset = "0x1F0")]
	private float _0024LlKCGB;

	[Token(Token = "0x4000AE0")]
	[FieldOffset(Offset = "0x1F4")]
	private float _0024mYpkig;

	[Token(Token = "0x4000AE1")]
	[FieldOffset(Offset = "0x1F8")]
	private float _0024jxXsCa;

	[Token(Token = "0x4000AE2")]
	[FieldOffset(Offset = "0x1FC")]
	private float _0024DDRkMy;

	[Token(Token = "0x4000AE3")]
	[FieldOffset(Offset = "0x200")]
	private float _0024UmnGns;

	[Token(Token = "0x4000AE4")]
	[FieldOffset(Offset = "0x204")]
	private float _0024oHddeu;

	[Token(Token = "0x4000AE5")]
	[FieldOffset(Offset = "0x208")]
	private int _0024ZaTMzr;

	[Token(Token = "0x4000AE6")]
	[FieldOffset(Offset = "0x20C")]
	private Quaternion _0024RDPpyf;

	[Token(Token = "0x4000AE7")]
	[FieldOffset(Offset = "0x21C")]
	private Quaternion _0024YMOqgv;

	[Token(Token = "0x4000AE8")]
	[FieldOffset(Offset = "0x22C")]
	private Quaternion _0024bUHiBi;

	[Token(Token = "0x4000AE9")]
	[FieldOffset(Offset = "0x23C")]
	private float _0024JdBILv;

	[Token(Token = "0x4000AEA")]
	[FieldOffset(Offset = "0x240")]
	private float _0024ZBndzp;

	[Token(Token = "0x4000AEB")]
	[FieldOffset(Offset = "0x244")]
	private float _0024iyqmxv;

	[Token(Token = "0x4000AEC")]
	[FieldOffset(Offset = "0x248")]
	private float _0024FdBiBh;

	[Token(Token = "0x4000AED")]
	[FieldOffset(Offset = "0x24C")]
	private float _0024JWTwIA;

	[Token(Token = "0x4000AEE")]
	[FieldOffset(Offset = "0x250")]
	private float _0024HDbIhl;

	[Token(Token = "0x4000AEF")]
	[FieldOffset(Offset = "0x254")]
	private float _0024MftCyl;

	[Token(Token = "0x4000AF0")]
	[FieldOffset(Offset = "0x258")]
	private float _0024lBYxAw;

	[Token(Token = "0x4000AF1")]
	[FieldOffset(Offset = "0x25C")]
	private float _0024DUGIEp;

	[Token(Token = "0x4000AF2")]
	[FieldOffset(Offset = "0x260")]
	private float _0024psTQqb;

	[Token(Token = "0x4000AF3")]
	[FieldOffset(Offset = "0x264")]
	private float _0024HIkhOs;

	[Token(Token = "0x4000AF4")]
	[FieldOffset(Offset = "0x268")]
	private float _0024rIASwa;

	[Token(Token = "0x4000AF5")]
	[FieldOffset(Offset = "0x26C")]
	private bool _0024Qtxvzo;

	[Token(Token = "0x4000AF6")]
	[FieldOffset(Offset = "0x26D")]
	private bool _0024ihvvkz;

	[Token(Token = "0x4000AF7")]
	[FieldOffset(Offset = "0x26E")]
	private bool _0024vvcmcT;

	[Token(Token = "0x4000AF8")]
	[FieldOffset(Offset = "0x270")]
	public float stallDrop;

	[Token(Token = "0x4000AF9")]
	[FieldOffset(Offset = "0x274")]
	public float stallFloor;

	[Token(Token = "0x4000AFA")]
	[FieldOffset(Offset = "0x278")]
	private bool _0024vmZfIK;

	[Token(Token = "0x4000AFB")]
	[FieldOffset(Offset = "0x279")]
	private bool _0024PjPqfv;

	[Token(Token = "0x4000AFC")]
	[FieldOffset(Offset = "0x27A")]
	private bool _0024KBkuDd;

	[Token(Token = "0x4000AFD")]
	[FieldOffset(Offset = "0x27C")]
	private float _0024DauPIA;

	[Token(Token = "0x4000AFE")]
	[FieldOffset(Offset = "0x280")]
	private float _0024OymCfk;

	[Token(Token = "0x4000AFF")]
	[FieldOffset(Offset = "0x284")]
	private float _0024IhRPBK;

	[Token(Token = "0x4000B00")]
	[FieldOffset(Offset = "0x288")]
	private float _0024PEWZZA;

	[Token(Token = "0x4000B01")]
	[FieldOffset(Offset = "0x28C")]
	private float _0024KYCbOI;

	[Token(Token = "0x4000B02")]
	[FieldOffset(Offset = "0x290")]
	private float _0024WvvKPn;

	[Token(Token = "0x4000B03")]
	[FieldOffset(Offset = "0x298")]
	private AudioSource _0024wZTDsJ;

	[Token(Token = "0x4000B04")]
	[FieldOffset(Offset = "0x2A0")]
	private float _0024RtApJG;

	[Token(Token = "0x4000B05")]
	[FieldOffset(Offset = "0x2A4")]
	private bool _0024vqUxIj;

	[Token(Token = "0x4000B06")]
	[FieldOffset(Offset = "0x2A5")]
	private bool _0024Oirtkd;

	[Token(Token = "0x4000B07")]
	[FieldOffset(Offset = "0x2A8")]
	private Quaternion _0024ibOZms;

	[Token(Token = "0x17000120")]
	public override bool _0024ZMneaX
	{
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x1B0BDD0", Offset = "0x1B07DD0", Length = "0x30")]
		get
		{
			if (~(_0024vvcmcT ? 1u : 0u) == 0)
			{
				bool flag = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null && ~(_0024PjPqfv ? 1u : 0u) != 0)
				{
					return !base._0024tZgcUi;
				}
			}
			return false;
		}
	}

	[Token(Token = "0x17000121")]
	public override bool _0024TuhcKq
	{
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0x1B0BE00", Offset = "0x1B07E00", Length = "0x44")]
		get
		{
			if ((object)this != null)
			{
				if (~(base._0024tZgcUi ? 1u : 0u) == 0)
				{
					return false;
				}
				bool flag = (byte)(~(_0024ihvvkz ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj != null || ~(_0024vmZfIK ? 1u : 0u) == 0)
				{
					return true;
				}
				bool flag2 = !_0024PjPqfv;
				return !flag2;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x17000122")]
	public override string _0024RNniif
	{
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0x1B0BE44", Offset = "0x1B07E44", Length = "0x50")]
		protected get
		{
			// not recovered: Unmanaged memory load: [3CDB738]
			object result = 0;
			if (!_0024Oirtkd)
			{
				return null;
			}
			return (string)result;
		}
	}

	[Token(Token = "0x17000123")]
	public override byte _0024rBVOZE
	{
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0x1B0BE94", Offset = "0x1B07E94", Length = "0x24")]
		get
		{
			object obj = (_0024vmZfIK ? 1u : 0u) << 2;
			object obj2 = obj | _0024PjPqfv;
			object obj3 = obj2 | _0024ihvvkz;
			return (byte)((obj3 | _0024vvcmcT) ? 1 : 0);
		}
	}

	[Token(Token = "0x17000124")]
	public override Vector3 _0024RDPaOs
	{
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x1B0BEB8", Offset = "0x1B07EB8", Length = "0x28")]
		protected get
		{
			if (~(_0024PjPqfv ? 1u : 0u) == 0)
			{
				if ((object)tail != null)
				{
					return tail.position;
				}
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			return base._0024vnTxuA;
		}
	}

	[Token(Token = "0x17000125")]
	public override string _0024yOjqiO
	{
		[Token(Token = "0x60008C7")]
		[Address(RVA = "0x1B0C0F4", Offset = "0x1B080F4", Length = "0x40")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB748]
			return (string)0;
		}
	}

	[Token(Token = "0x60008C3")]
	[Address(RVA = "0x1B0BEE0", Offset = "0x1B07EE0", Length = "0x24")]
	public override void _0024RNbxMr(byte _1)
	{
		int num = _1 >> 1;
		int num2 = num & 1;
		int num3 = _1 >> 2;
		int num4 = num3 & 1;
		int num5 = _1 >> 3;
		int num6 = num5 & 1;
		_0024PjPqfv = (byte)num2 != 0;
		int num7 = _1 >> 4;
		int num8 = num7 & 1;
		_0024vmZfIK = (byte)num4 != 0;
		_0024ihvvkz = (byte)num6 != 0;
		_0024vvcmcT = (byte)num8 != 0;
	}

	[Token(Token = "0x60008C4")]
	[Address(RVA = "0x1B0BF04", Offset = "0x1B07F04", Length = "0x60")]
	public override bool _0024MSTufi(Collider _1)
	{
		bool flag = tailParts == null;
		bool result = (byte)(int)tailParts != 0;
		if (!flag)
		{
			int num = Array.IndexOf((System.__Canon[])(object)tailParts, (System.__Canon)(object)_1);
			int num2 = ~num;
			int num3 = num2 >> 31;
			result = (byte)num3 != 0;
		}
		return result;
	}

	[Token(Token = "0x60008C5")]
	[Address(RVA = "0x1B0BF64", Offset = "0x1B07F64", Length = "0x14C")]
	public override void _0024dCORgi(float _1, string _2)
	{
		bool flag = _1 < 0f;
		object obj = !flag;
		bool flag2 = _1 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		if (obj3 != null)
		{
			return;
		}
		bool flag3 = (byte)(~(base._0024tZgcUi ? 1u : 0u)) != 0;
		object obj4 = !flag3;
		if (obj4 != null)
		{
			return;
		}
		bool flag4 = string.IsNullOrEmpty(_2);
		bool flag5 = !flag4;
		object obj5 = !flag5;
		if (obj5 == null)
		{
			object obj6 = this + 232;
			obj6 = _2;
			// not recovered: Method not found @1833880
		}
		bool flag6 = (byte)(~(_0024PjPqfv ? 1u : 0u)) != 0;
		object obj7 = !flag6;
		if (obj7 == null)
		{
			float num = (_0024DauPIA -= _1);
			if (!(num > 0f))
			{
				_0024PjPqfv = true;
				Vehicles._0024SUzLjj(this);
				Vector3 position = tail.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v214 @ X8_v10+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v216 @ X8_v11+18]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [A1D994]
				GunFX._0024WUTaxL((Vector3)num, (Vector3)num2, 10, 0f);
			}
		}
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x1B0C0B0", Offset = "0x1B080B0", Length = "0x44")]
	public override bool _0024ffILEJ()
	{
		bool flag = (byte)(~(_0024KBkuDd ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			float num = _0024WvvKPn;
			// not recovered: Unmanaged memory load: [A1DCE0]
			if (!(num < 0f) && !((double)_0024IhRPBK > 25.0))
			{
				_0024vmZfIK = true;
				return true;
			}
		}
		return false;
	}

	[Token(Token = "0x60008C8")]
	[Address(RVA = "0x1B0C134", Offset = "0x1B08134", Length = "0x28")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		if ((object)stick != null)
		{
			return stick.TransformPoint(gripLocal);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0x1B0C15C", Offset = "0x1B0815C", Length = "0x184")]
	protected override void Awake()
	{
		base.Awake();
		Quaternion localRotation = stick.localRotation;
		Quaternion quaternion = default;
		_0024bUHiBi = quaternion;
		bool flag = alarmSpot;
		bool flag2 = !flag;
		Component component = this;
		if (!flag2)
		{
			component = alarmSpot;
		}
		GameObject gameObject = component.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		object obj2 = this + 664;
		AudioSource audioSource = default;
		_0024wZTDsJ = audioSource;
		// not recovered: Method not found @1833880
		_0024wZTDsJ.clip = alarmClip;
		_0024wZTDsJ.playOnAwake = false;
		((AudioSource)obj2).spatialBlend = 1f;
		((AudioSource)obj2).rolloffMode = AudioRolloffMode.Linear;
		((AudioSource)obj2).minDistance = 6f;
		((AudioSource)obj2).maxDistance = 90f;
		((AudioSource)obj2).dopplerLevel = 0f;
		((AudioSource)obj2).volume = alarmVolume;
	}

	[Token(Token = "0x60008CA")]
	[Address(RVA = "0x1B0C2E0", Offset = "0x1B082E0", Length = "0x10C")]
	protected override void _0024PaBRSF()
	{
		Transform transform = base.transform;
		Vector3 eulerAngles = transform.eulerAngles;
		float num = default;
		_0024BvXaNb = num;
		object obj = default;
		float num2 = (float)obj / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num3 = num2 * 1.13587E+09f;
		float num4 = (float)obj - num3;
		bool flag = num4 < 0f;
		float num5 = 0f;
		if (!flag)
		{
			bool flag2 = num4 > 1.13587E+09f;
			float num6 = 1.13587E+09f;
			if (!flag2)
			{
				bool flag3 = !(num4 > 1.1274813E+09f);
				num6 = num4;
				num5 = num4;
				if (flag3)
				{
					goto IL_0164;
				}
			}
			num5 = num6 + 3.2833536E+09f;
		}
		goto IL_0164;
		IL_0164:
		_0024LlKCGB = num5;
		object obj3 = default;
		object obj2 = obj3 / 1135869952;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		object obj4 = obj2 * 1135869952;
		object obj5 = obj3 - obj4;
		bool flag4 = (nint)obj5 < 0;
		object obj6 = 0;
		if (!flag4)
		{
			bool flag5 = (nint)obj5 > 1135869952;
			object obj7 = 1135869952;
			if (!flag5)
			{
				bool flag6 = (nint)obj5 <= 1127481344;
				obj7 = obj5;
				obj6 = obj5;
				if (flag6)
				{
					goto IL_01c7;
				}
			}
			obj6 = obj7 + 3283353600L;
		}
		goto IL_01c7;
		IL_01c7:
		float num7 = 0 - obj6;
		object obj8 = this + 480;
		_0024rIASwa = 0f;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+E0]
		_ = 0;
		object obj9 = this + 596;
		_0024UprrbH = base._0024ihHDYM;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+E0]
		_0024HIkhOs = 0f;
		_0024mYpkig = num7;
		obj9 = 0;
	}

	[Token(Token = "0x60008CB")]
	[Address(RVA = "0x1B0C3EC", Offset = "0x1B083EC", Length = "0x68")]
	protected override void _0024HBjpFK()
	{
		object obj = this + 584;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v5 @ X8_v3+98]
		object obj4 = 0;
		obj = 0;
		_ = 0;
		_0024LlKCGB = 0f;
		_0024jxXsCa = 0f;
		// not recovered: Unmanaged memory load: [v6 @ X8_v4+8]
		_ = 0;
		_0024ZaTMzr = -1;
		_0024rIASwa = 0f;
		_0024Qtxvzo = true;
		_0024UprrbH = (Vector3)obj4;
		_0024vvcmcT = false;
		_0024KBkuDd = false;
		_0024vmZfIK = false;
		_0024DauPIA = tailHealth;
		_0024WvvKPn = 0f;
		_0024OymCfk = 0f;
	}

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x1B0C454", Offset = "0x1B08454", Length = "0x284")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		if ((int)(_0024ZaTMzr & 0x80000000L) != 0)
		{
			if ((object)stick != null)
			{
				Vector3 vector = stick.TransformPoint(gripLocal);
				object obj = _2 - gripLocal;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+15C]
				object obj3 = default;
				object obj2 = obj3 - 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+160]
				object obj5 = default;
				object obj4 = obj5 - 0;
				object obj6 = obj * obj;
				object obj7 = obj2 * obj2;
				object obj8 = obj6 + obj7;
				object obj9 = obj4 * obj4;
				Quaternion quaternion = (Quaternion)(obj9 + obj8);
				float num = gripReach;
				// not recovered: Unmanaged memory load: [A1DD40]
				float num2 = num * 0f;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (quaternion > (object)num2)
				{
					goto IL_0126;
				}
				_0024ZaTMzr = _1;
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					Quaternion rotation = transform.rotation;
					Quaternion rotation2 = default;
					Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation2);
					object obj11 = default;
					object obj10 = obj11 * quaternion;
					object obj13 = default;
					object obj12 = obj13 * _3;
					object obj14 = _3 * _3;
					float num3 = (float)obj11 * num2;
					object obj16 = default;
					object obj15 = obj16 * _3;
					// not recovered: Unmanaged memory load: [A1DD40]
					object obj17 = obj11 * 0;
					object obj18 = obj11 * _3;
					object obj19 = _3 * quaternion;
					object obj20 = obj14 + obj10;
					float num4 = (float)obj16 * num2;
					float num5 = (float)obj12 + num3;
					// not recovered: Unmanaged memory load: [A1DD40]
					object obj21 = _3 * 0;
					object obj22 = obj15 + obj17;
					object obj23 = obj13 * quaternion;
					object obj24 = obj18 - obj19;
					float num6 = (float)obj13 * num2;
					object obj25 = obj16 * quaternion;
					float num7 = (float)_3 * num2;
					float num8 = num4 + (float)obj20;
					// not recovered: Unmanaged memory load: [A1DD40]
					object obj26 = obj13 * 0;
					// not recovered: Unmanaged memory load: [A1DD40]
					object obj27 = obj16 * 0;
					float num9 = (float)obj21 + num5;
					object obj28 = obj23 + obj22;
					float num10 = (float)obj24 - num6;
					float num11 = num8 - (float)obj26;
					float num12 = num9 - (float)obj25;
					float num13 = (float)obj28 - num7;
					float num14 = num10 - (float)obj27;
					_0024RDPpyf = (Quaternion)num11;
					if ((object)stick != null)
					{
						Quaternion rotation3 = stick.rotation;
						Quaternion quaternion3 = Quaternion.Internal_Inverse(in rotation2);
						object obj29 = this + 540;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						float num15 = (float)_3 * num14;
						// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
						float num16 = num11 * num12;
						// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
						// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
						float num17 = num15 + num16;
						float num18 = num13 * num12;
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
						float num19 = num17 + num18;
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
						float num20 = num13 * num12;
						float num21 = num19 - num20;
						obj29 = num21;
						return true;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0126;
		IL_0126:
		return false;
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x1B0C6D8", Offset = "0x1B086D8", Length = "0x6C")]
	private static float _0024muBdLj(float _1, float _2, float _3)
	{
		float num = _1 / _2;
		bool flag = (double)num < -1.0;
		double num2 = -1.0;
		if (!flag)
		{
			bool flag2 = !((double)num > 1.0);
			num2 = num;
			if (!flag2)
			{
				num2 = 1.0;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num3 = num - _3;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		double num4 = 1.0 - (double)_3;
		float num5 = num3 / (float)num4;
		// not recovered: Method not found @3AE3E40
		float num6 = 0f - num5;
		bool flag3 = num2 < 0.0;
		object obj = num2 ^ num2;
		object obj2 = num2 & obj;
		bool flag4 = (nint)obj2 < 0;
		bool flag5 = flag3 == flag4;
		object obj3 = !flag5;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
			num5 = num6;
		}
		return num5;
	}

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x1B0C744", Offset = "0x1B08744", Length = "0x334")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
		if (_0024ZaTMzr != _1)
		{
			return;
		}
		Transform transform = base.transform;
		Quaternion rotation = transform.rotation;
		Quaternion rotation2 = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
		object obj2 = default;
		object obj = obj2 * _3;
		object obj4 = default;
		object obj5 = default;
		object obj3 = obj4 * obj5;
		object obj6 = this + 524;
		object obj7 = obj4 * _2;
		object obj8 = _3 * _3;
		object obj10 = default;
		object obj9 = obj10 * _3;
		object obj12 = default;
		object obj11 = obj4 * obj12;
		object obj13 = obj4 * _3;
		object obj14 = _3 * _2;
		object obj15 = obj + obj3;
		object obj16 = _3 * obj12;
		object obj17 = obj8 + obj7;
		object obj18 = obj10 * obj5;
		object obj19 = obj9 + obj11;
		object obj20 = obj2 * _2;
		object obj21 = obj10 * _2;
		object obj22 = obj13 - obj14;
		object obj23 = obj2 * obj5;
		object obj24 = _3 * obj5;
		object obj25 = obj16 + obj15;
		object obj26 = obj18 + obj17;
		object obj27 = obj2 * obj12;
		object obj28 = obj10 * obj12;
		object obj29 = obj20 + obj19;
		object obj30 = obj22 - obj23;
		object obj31 = obj25 - obj21;
		object obj32 = obj26 - obj27;
		object obj33 = obj29 - obj24;
		object obj34 = obj30 - obj28;
		Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation2);
		object obj35 = obj34 * obj6;
		object obj36 = obj32 * obj30;
		object obj37 = obj34 * obj24;
		object obj38 = obj31 * obj30;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj39 = 0;
		object obj40 = obj34 * obj28;
		object obj41 = obj33 * obj30;
		object obj42 = obj34 * obj30;
		object obj43 = obj32 * obj6;
		object obj44 = obj39;
		object obj45 = obj35 + obj36;
		object obj46 = obj31 * obj28;
		object obj47 = obj37 + obj38;
		object obj48 = obj33 * obj6;
		object obj49 = obj31 * obj6;
		object obj50 = obj40 + obj41;
		object obj51 = obj32 * obj24;
		// not recovered: Unmanaged memory load: [v254 @ X8_v4+98]
		object obj52 = 0;
		object obj53 = obj42 - obj43;
		object obj54 = obj31 * obj24;
		object obj55 = obj33 * obj24;
		object obj56 = obj46 + obj45;
		object obj57 = obj32 * obj28;
		object obj58 = obj33 * obj28;
		object obj59 = obj48 + obj47;
		object obj60 = obj51 + obj50;
		object obj61 = obj53 - obj54;
		Quaternion quaternion3 = (Quaternion)(obj56 - obj55);
		object obj62 = obj59 - obj57;
		object obj63 = obj60 - obj49;
		object obj64 = obj61 - obj58;
		// not recovered: Unmanaged memory load: [v260 @ X8_v5+18]
		Vector3 vector = quaternion3 * (Vector3)0;
		object obj65 = obj39;
		// not recovered: Unmanaged memory load: [v280 @ X8_v6+98]
		object obj66 = 0;
		// not recovered: Unmanaged memory load: [v284 @ X8_v7+48]
		Vector3 vector2 = quaternion3 * (Vector3)0;
		// not recovered: Method not found @3AE3E50
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj67 = obj63 * 0;
		float num = (float)obj67 / handForward;
		bool flag = (double)num < -1.0;
		double num2 = -1.0;
		if (!flag)
		{
			bool flag2 = !((double)num > 1.0);
			num2 = num;
			if (!flag2)
			{
				num2 = 1.0;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num3 = 1.0 - (double)dead;
		float num4 = num - dead;
		if (num4 < 0f)
		{
			num4 = 0f;
		}
		double num5 = (double)num4 / num3;
		// not recovered: Method not found @3AE3E40
		double num6 = 0.0 - num5;
		bool flag3 = num2 < 0.0;
		object obj68 = num2 ^ num2;
		object obj69 = num2 & obj68;
		bool flag4 = (nint)obj69 < 0;
		bool flag5 = flag3 == flag4;
		object obj70 = !flag5;
		object obj71 = ~obj70;
		if (obj71 == null)
		{
			num5 = num6;
		}
		_0024JWTwIA = (float)num5;
		// not recovered: Method not found @3AE3E50
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj72 = quaternion3 * 0;
		float num7 = (float)obj72 / handSide;
		bool flag6 = (double)num7 < -1.0;
		double num8 = -1.0;
		if (!flag6)
		{
			bool flag7 = !((double)num7 > 1.0);
			num8 = num7;
			if (!flag7)
			{
				num8 = 1.0;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num9 = num7 - dead;
		if (num9 < 0f)
		{
			num9 = 0f;
		}
		double num10 = (double)num9 / num3;
		// not recovered: Method not found @3AE3E40
		double num11 = 0.0 - num10;
		bool flag8 = num8 < 0.0;
		object obj73 = num8 ^ num8;
		object obj74 = num8 & obj73;
		bool flag9 = (nint)obj74 < 0;
		bool flag10 = flag8 == flag9;
		object obj75 = !flag10;
		object obj76 = ~obj75;
		if (obj76 == null)
		{
			num10 = num11;
		}
		_0024FdBiBh = (float)num10;
		// not recovered: Method not found @3AE3E50
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj77 = quaternion3 * 0;
		double num12 = (double)obj77 / 1110704128.0;
		bool flag11 = num12 < -1.0;
		double num13 = -1.0;
		if (!flag11)
		{
			bool flag12 = !(num12 > 1.0);
			num13 = num12;
			if (!flag12)
			{
				num13 = 1.0;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num14 = num12 + -0.25;
		if (num14 < 0.0)
		{
			num14 = 0.0;
		}
		double num15 = num14 / 0.75;
		// not recovered: Method not found @3AE3E40
		double num16 = 0.0 - num15;
		bool flag13 = num13 < 0.0;
		object obj78 = num13 ^ num13;
		object obj79 = num13 & obj78;
		bool flag14 = (nint)obj79 < 0;
		bool flag15 = flag13 == flag14;
		object obj80 = !flag15;
		object obj81 = ~obj80;
		if (obj81 == null)
		{
			num15 = num16;
		}
		_0024HDbIhl = (float)num15;
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x1B0CA78", Offset = "0x1B08A78", Length = "0x18")]
	public override void _0024UKjRdG(int _1)
	{
		if (_0024ZaTMzr == _1)
		{
			_0024ZaTMzr = -1;
		}
	}

	[Token(Token = "0x60008D0")]
	[Address(RVA = "0x1B0CA90", Offset = "0x1B08A90", Length = "0xD4")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		Vector3 vector = stick.TransformPoint(gripLocal);
		_2.x = (float)gripLocal;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+15C]
		_2.y = 0f;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+160]
		_2.z = 0f;
		Quaternion rotation = stick.rotation;
		object obj = this + 540;
		object obj3 = default;
		object obj2 = obj * obj3;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		object obj5 = default;
		object obj4 = obj5 * obj;
		float num = (float)gripLocal;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+160]
		float num2 = num * 0f;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		float num3 = (float)obj2 + num2;
		float num4 = (float)obj2 - num2;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		float num5 = num4 - (float)obj4;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		float num6 = num3;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+160]
		float num7 = num6 + 0f;
		// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
		float x = num7 - num5;
		_3.x = x;
	}

	[Token(Token = "0x60008D1")]
	[Address(RVA = "0x1B0CB64", Offset = "0x1B08B64", Length = "0xEC8")]
	public unsafe override void _0024rNtmZz(float _1, bool _2)
	{
		int num = _0024ZaTMzr;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		int num2 = (int)(_0024ZaTMzr & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		float num3;
		if (obj == null && _2)
		{
			num3 = _0024FdBiBh;
		}
		else
		{
			_0024HDbIhl = 0f;
			_0024FdBiBh = 0f;
			num3 = 0f;
		}
		double num4 = ((num < 0) ? 3.5 : 9.0);
		float num6 = default;
		double num5 = num4 * (double)num6;
		object obj2 = 0.0 - num5;
		// not recovered: Method not found @3AE3DA0
		float num7 = num3 - _0024jxXsCa;
		double num8 = 1.0 - (double)obj2;
		float num14;
		float num15;
		if (num8 < 0.0)
		{
			float num9 = _0024JWTwIA - _0024DDRkMy;
			float num10 = num7 * 0f;
			float num11 = num9 * 0f;
			float num12 = _0024jxXsCa + num10;
			float num13 = _0024DDRkMy + num11;
			num14 = _0024HDbIhl;
			_0024jxXsCa = num12;
			num15 = _0024UmnGns;
			_0024DDRkMy = num13;
			num8 = 0.0;
		}
		else
		{
			double num16 = num8 - 1.0;
			bool flag2 = num16 < 0.0;
			bool flag3 = num16 == 0.0;
			object obj3 = num8 ^ 1.0;
			object obj4 = num8 ^ num16;
			object obj5 = obj3 & obj4;
			bool flag4 = (nint)obj5 < 0;
			float num17 = _0024JWTwIA - _0024DDRkMy;
			bool flag5 = flag2 == flag4;
			object obj6 = !flag3;
			object obj7 = flag5 & obj6;
			object obj8 = ~obj7;
			double num18 = ((obj8 != null) ? num8 : 1.0);
			bool flag6 = flag2 == flag4;
			object obj9 = !flag3;
			object obj10 = flag6 & obj9;
			object obj11 = ~obj10;
			if (obj11 == null)
			{
				num8 = 1.0;
			}
			num14 = _0024HDbIhl;
			double num19 = num18 * (double)num7;
			double num20 = num18 * (double)num17;
			double num21 = (double)_0024jxXsCa + num19;
			double num22 = (double)_0024DDRkMy + num20;
			num15 = _0024UmnGns;
			_0024jxXsCa = (float)num21;
			_0024DDRkMy = (float)num22;
		}
		float num23 = num14 - num15;
		object obj12 = this + 512;
		float num24 = num23 * (float)num8;
		float num25 = num15 + num24;
		obj12 = num25;
		bool flag7 = !_2;
		float num26 = 0f;
		float num27 = 0f;
		if (!flag7)
		{
			int num28 = (int)(num & 0x80000000L);
			bool flag8 = num28 == 0;
			object obj13 = !flag8;
			if (obj13 == null)
			{
				float num29 = Vehicles._0024ZkpfdI(num);
				num27 = num29;
			}
			else
			{
				num27 = 0f;
				num = 1;
			}
			int _3 = 1 - num;
			num26 = Vehicles._0024ZkpfdI(_3);
		}
		bool flag9 = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
		object obj14 = !flag9;
		double num30 = 1.0;
		if (obj14 == null)
		{
			if (!_0024Qtxvzo)
			{
				// not recovered: Unmanaged memory load: [A1DEB8]
				num30 = 0.0;
			}
			else
			{
				num30 = 0.0;
			}
		}
		double num31 = num30 - (double)_0024sjPBvN;
		float num32 = num6 / spoolTime;
		bool flag10 = num31 < 0.0;
		object obj15 = num31 ^ num31;
		object obj16 = num31 & obj15;
		bool flag11 = (nint)obj16 < 0;
		float num33 = 0f - num32;
		bool flag12 = flag10 == flag11;
		object obj17 = !flag12;
		object obj18 = ~obj17;
		float num34 = ((obj18 != null) ? num32 : num33);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num35 = _0024sjPBvN + num34;
		bool flag13 = num33 < num32;
		object obj19 = !flag13;
		float num36 = num33 - num32;
		bool flag14 = num36 == 0f;
		object obj20 = !flag14;
		object obj21 = obj19 & obj20;
		object obj22 = ~obj21;
		if (obj22 == null)
		{
			num30 = num35;
		}
		double num37 = num30 + -0.75;
		_0024sjPBvN = (float)num30;
		double num38 = num37 * 4.0;
		bool flag15 = num38 < 0.0;
		double num39 = 0.0;
		if (!flag15)
		{
			bool flag16 = !(num38 > 1.0);
			num39 = num38;
			num30 = 1.0;
			if (!flag16)
			{
				num39 = 1.0;
				num30 = 1.0;
			}
		}
		Transform transform = base.transform;
		Vector3 position = transform.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj23 = 0;
		object obj24 = obj23;
		// not recovered: Unmanaged memory load: [v458 @ X8_v6+98]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v460 @ X8_v7+18]
		nint num40 = 0;
		// not recovered: Unmanaged memory load: [A1D994]
		object obj26 = num40 * 0;
		Vector3 _4 = (Vector3)(num38 + obj26);
		// not recovered: Unmanaged memory load: [v460 @ X8_v7+24]
		bool flag17 = _0024EntUVk(_4, (Vector3)0, 200f, out var _);
		double num41;
		float num42 = default;
		bool flag21;
		if (flag17)
		{
			num41 = num30 - (double)num42;
			_0024WvvKPn = (float)num41;
			double num43 = num41;
			// not recovered: Unmanaged memory load: [A1DCDC]
			if (num43 < 0.0)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
				nint num44 = 0;
				// not recovered: Unmanaged memory load: [A1DBBC]
				bool flag18 = num44 < 0;
				object obj27 = !flag18;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
				nint num45 = 0;
				// not recovered: Unmanaged memory load: [A1DBBC]
				object obj28 = num45 - 0;
				bool flag19 = obj28 == null;
				object obj29 = ~obj27;
				bool flag20 = (byte)((obj29 | flag19) ? 1 : 0) != 0;
				flag21 = flag20;
			}
			else
			{
				flag21 = false;
			}
		}
		else
		{
			_0024WvvKPn = 50f;
			num41 = 1112014848.0;
			flag21 = false;
		}
		_0024Qtxvzo = flag21;
		_0024zNHEwg(num6, (Vector3)num38, (float)num41);
		bool flag22 = (byte)(~(_0024PjPqfv ? 1u : 0u)) != 0;
		float num46 = num27;
		if (!flag22)
		{
			if (_0024Qtxvzo)
			{
				num39 = 0.0;
			}
			double num47 = (_0024Qtxvzo ? 0.0 : ((double)num27));
			num46 = (float)num47;
		}
		double num48 = num41;
		// not recovered: Unmanaged memory load: [A1D994]
		double num49 = num48 / 0.0;
		bool flag23 = num49 < 0.0;
		double num50 = 0.0;
		if (!flag23)
		{
			bool flag24 = !(num49 > 1.0);
			num50 = num49;
			if (!flag24)
			{
				num50 = 1.0;
			}
		}
		double num51 = num39 * num50;
		float num52 = _0024DDRkMy * tiltForward;
		float num53 = _0024jxXsCa * tiltSide;
		double num54 = num51 * (double)num52;
		double num55 = num51 * (double)num53;
		double num66;
		float num73;
		float target;
		if (~(_0024ihvvkz ? 1u : 0u) == 0)
		{
			float num56 = _0024IhRPBK / fallBuild;
			bool flag25 = num56 < 0f;
			double num57 = 0.0;
			if (!flag25)
			{
				bool flag26 = !((double)num56 > 1.0);
				num57 = num56;
				if (!flag26)
				{
					num57 = 1.0;
				}
			}
			double num58 = num57 + num57;
			double num59 = num57 * 3.0;
			double num60 = num57 * num58;
			double num61 = num57 * num60;
			double num62 = num57 * num59;
			double num63 = num62 - num61;
			double num64 = 1.0 - num63;
			double num65 = num64 * 0.0;
			num66 = num63 + num65;
			double num67 = (double)_0024KYCbOI * 30.0;
			double num68 = num67 - num55;
			double num69;
			double num70;
			if (num66 < 0.0)
			{
				num69 = num68 * 0.0;
				num70 = 0.0;
			}
			else
			{
				double num71 = num66 - 1.0;
				bool flag27 = num71 < 0.0;
				bool flag28 = num71 == 0.0;
				object obj30 = num66 ^ 1.0;
				object obj31 = num66 ^ num71;
				object obj32 = obj30 & obj31;
				bool flag29 = (nint)obj32 < 0;
				bool flag30 = flag27 == flag29;
				object obj33 = !flag28;
				object obj34 = flag30 & obj33;
				object obj35 = ~obj34;
				double num72 = ((obj35 != null) ? num66 : 1.0);
				num69 = num68 * num72;
				num70 = ((!(num66 > 1.0)) ? num66 : 1.0);
			}
			num55 += num69;
			// not recovered: Unmanaged memory load: [A1D998]
			num73 = 0f;
			double num74 = 13.0 - num54;
			double num75 = num74 * num70;
			target = (float)num54 + (float)num75;
		}
		else
		{
			num73 = tiltTime;
			num66 = 0.0;
			target = (float)num54;
		}
		float num76 = Mathf.SmoothDamp(_0024LlKCGB, target, ref *(float*)(this + 596), num73, 90f, num6);
		_0024LlKCGB = num76;
		float num77 = (_0024mYpkig = Mathf.SmoothDamp(_0024mYpkig, (float)num55, ref *(float*)(this + 600), num73, 90f, num6));
		float num78 = _0024BvXaNb;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num79 = num78 * 0f;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		object obj36 = obj23;
		// not recovered: Unmanaged memory load: [v911 @ X8_v16+98]
		object obj37 = 0;
		// not recovered: Unmanaged memory load: [v916 @ X8_v17+48]
		Vector3 vector = (Quaternion)num77 * (Vector3)0;
		float num80 = (float)_0024UprrbH * num77;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
		float num81 = 0f * num79;
		float num82 = num80 + num81;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
		float num83 = 0f * num73;
		float num84 = num83 + num82;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num85 = num84 * 0.125f;
		bool flag31 = num85 < 0f;
		double num86 = 0.0;
		if (!flag31)
		{
			bool flag32 = (double)num85 > 1.0;
			num86 = 1.0;
			if (!flag32)
			{
				num86 = num85;
			}
		}
		float num87 = _0024mYpkig / tiltSide;
		double num88 = num86;
		// not recovered: Unmanaged memory load: [A1DBC4]
		double num89 = num88 * 0.0;
		double num90 = num89;
		// not recovered: Unmanaged memory load: [A1DC98]
		double num91 = num90 + 0.0;
		double num92 = (double)num87 * num91;
		float num93 = _0024UmnGns * 1.1114906E+09f;
		double num94 = num51 * num92;
		double num95 = num51 * (double)num93;
		double num96 = (double)turnRate * num94;
		double num97 = num95 + num96;
		float smoothTime;
		float target2;
		if (~(_0024ihvvkz ? 1u : 0u) == 0)
		{
			double num98 = (_0024PjPqfv ? 1116471296.0 : 20.0);
			bool flag33 = num66 < 0.0;
			double num99 = (double)_0024KYCbOI * num98;
			double num100 = 0.0;
			if (!flag33)
			{
				bool flag34 = !(num66 > 1.0);
				num100 = num66;
				if (!flag34)
				{
					num100 = 1.0;
				}
			}
			double num101 = num99 - num97;
			double num102 = num101 * num100;
			// not recovered: Unmanaged memory load: [A1D960]
			smoothTime = 0f;
			target2 = (float)num97 + (float)num102;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DEA0]
			smoothTime = 0f;
			target2 = (float)num97;
		}
		float num103 = Mathf.SmoothDamp(_0024DUGIEp, target2, ref *(float*)(this + 608), smoothTime, 400f, num6);
		float num104 = num6 * num103;
		float num105 = num104 + _0024BvXaNb;
		_0024DUGIEp = num103;
		float num106 = num105;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num107 = num106 * 0f;
		_0024BvXaNb = num105;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		float num108 = _0024mYpkig / tiltSide;
		float num109 = _0024LlKCGB / tiltForward;
		Vector3 vector2 = (Vector3)(num108 * slide);
		double num110 = (double)num109 * (double)cruise;
		Vector3 vector3 = (Quaternion)num103 * vector2;
		float num111 = Vehicles._0024rBVOZE;
		double num112 = (double)ceiling + 6.0;
		double num113 = num112 + (double)num111;
		double num114 = num113 - num30;
		double num115 = num114 * 0.25;
		bool flag35 = num115 < 0.0;
		double num116 = 0.0;
		if (!flag35)
		{
			bool flag36 = !(num115 > 1.0);
			num116 = num115;
			if (!flag36)
			{
				num116 = 1.0;
			}
		}
		double num118;
		double num122;
		if (~(_0024oyPBkb ? 1u : 0u) == 0)
		{
			double num117 = num39;
			// not recovered: Unmanaged memory load: [A1DBBC]
			bool flag37 = num117 < 0.0;
			num118 = -4.0;
			if (!flag37)
			{
				float num119 = num46 * climb;
				float num120 = num26 * sink;
				double num121 = (double)num119 * num116;
				num122 = num121 - (double)num120;
				float num123 = num26;
				goto IL_1d6c;
			}
		}
		else
		{
			num118 = -3.0;
		}
		if (!_0024Qtxvzo)
		{
			num122 = num118;
			float num123 = num107;
		}
		else
		{
			num122 = 0.0;
			float num123 = num107;
		}
		goto IL_1d6c;
		IL_2281:
		float num125;
		double num124 = num38 + (double)num125;
		double num127;
		float num128;
		double num126 = num127 + (double)num128;
		float num129;
		if (flag17 && num129 < num42)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			bool flag38 = !(0.0 < -5.5);
			float num130 = num42;
			if (!flag38)
			{
				double num131 = -4.0;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
				double num132 = num131 - 0.0;
				float _6 = (float)num132 * 1.1107041E+09f;
				_0024ILJCtQ(_6);
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
				obj38 = 0;
				num130 = num42;
			}
			if ((nint)obj38 < 0)
			{
				obj38 = 0;
			}
			num129 = num130;
		}
		float _7 = default;
		Vector3 vector4 = Vehicles._0024akbuzd((Vector3)num124, ref _7);
		double num133 = num124 - num124;
		float num134 = num129 - num129;
		double num135 = num126 - num126;
		double num136 = num133 * num133;
		float num137 = num134 * num134;
		double num138 = num136 + (double)num137;
		double num139 = num135 * num135;
		double num140 = num139 + num138;
		// not recovered: Unmanaged memory load: [A1DF14]
		double num143;
		float num145;
		float num146;
		double num147;
		if (!(num140 > 0.0))
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			float num141 = 0f;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			float num142 = 0f;
			num143 = num124;
			float num144 = 1.1371807E+09f;
			num145 = num107;
			num146 = num105;
			num147 = (double)_0024UprrbH;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj39 = 0;
			vector4 = (Vector3)obj39;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			double num148;
			float num149;
			double num150;
			if (num126 > 0.0)
			{
				num148 = num133 / num126;
				num149 = num134 / (float)num126;
				num150 = num135 / num126;
			}
			else
			{
				object obj40 = obj23;
				// not recovered: Unmanaged memory load: [v1985 @ X8_v54+98]
				object obj41 = 0;
				num148 = (double)obj41;
				// not recovered: Unmanaged memory load: [v1986 @ X8_v55+4]
				num149 = 0f;
				// not recovered: Unmanaged memory load: [v1986 @ X8_v55+8]
				num150 = 0.0;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			num146 = 0f;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			num108 = 0f;
			double num151 = num148 * (double)_0024UprrbH;
			float num152 = num149;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			float num153 = num152 * 0f;
			double num154 = num151 + (double)num153;
			double num155 = num150;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			double num156 = num155 * 0.0;
			double num157 = num156 + num154;
			bool flag39 = num157 < 0.0;
			bool flag40 = num157 == 0.0;
			object obj42 = num157 ^ num157;
			object obj43 = num157 & obj42;
			bool flag41 = (nint)obj43 < 0;
			bool flag42 = flag39 == flag41;
			object obj44 = !flag40;
			object obj45 = flag42 & obj44;
			object obj46 = ~obj45;
			if (obj46 == null)
			{
				num157 = 0.0;
			}
			double num158 = num148 * num157;
			float num159 = num149 * (float)num157;
			num145 = (float)num150 * (float)num157;
			num147 = (double)_0024UprrbH - num158;
			float num141 = num146 - num159;
			float num142 = num108 - num145;
			_0024UprrbH = (Vector3)num147;
			num143 = num124;
			float num144 = 0f;
		}
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj47 = 0;
		base._0024ihHDYM = (Vector3)num147;
		object obj48 = obj47;
		double num160 = num41;
		// not recovered: Unmanaged memory load: [A1D90C]
		double num161 = num160 - 0.0;
		bool flag43 = num161 < 0.0;
		// not recovered: Unmanaged memory load: [v1901 @ X8_v39+98]
		object obj49 = 0;
		object obj50 = !flag43;
		object obj51 = !flag17;
		object obj52 = obj50 | obj51;
		object obj53 = obj52 & 1;
		bool flag44 = obj53 == null;
		object obj54 = !flag44;
		Vector3 toDirection = default;
		Quaternion b = (Quaternion)toDirection;
		Quaternion a = (Quaternion)0;
		object obj55 = 0;
		object obj56 = 0;
		Quaternion quaternion3 = (Quaternion)vector4;
		double num162 = num145;
		double num163 = num146;
		if (obj54 == null)
		{
			object obj57 = obj23;
			// not recovered: Unmanaged memory load: [v1928 @ X8_v44+98]
			object obj58 = 0;
			Quaternion quaternion4 = Quaternion.Internal_FromToRotation(in euler, in toDirection);
			double num164 = num41;
			// not recovered: Unmanaged memory load: [A1DA04]
			double num165 = num164 / 0.0;
			num163 = num165 + 1.0;
			Quaternion a2 = default;
			Quaternion b2 = default;
			quaternion3 = Quaternion.Internal_Slerp(in a2, in b2, (float)num163);
			// not recovered: Unmanaged memory load: [v1936 @ X8_v45+20]
			b = (Quaternion)0;
			a = (Quaternion)obj49;
			obj55 = 0;
			obj56 = (object)(&b2);
			num162 = 1.0;
			float num166 = default;
			float num141 = num166;
		}
		object obj59 = this + 680;
		float num167 = num6 * -3f;
		// not recovered: Method not found @3AE3DA0
		float num168 = 1f - num167;
		Quaternion quaternion5 = Quaternion.Internal_Slerp(in a, in b, num168);
		_0024ibOZms = (Quaternion)num168;
		_ = 1.0;
		// not recovered: Unmanaged memory load: [A1D90C]
		_ = 0;
		Transform transform2 = base.transform;
		float num169 = _0024BvXaNb;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num170 = num169 * 0f;
		Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
		float num171 = _0024LlKCGB;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num172 = num171 * 0f;
		float num173 = _0024mYpkig;
		// not recovered: Unmanaged memory load: [A1DCA0]
		float num174 = num173 * 0f;
		Quaternion quaternion7 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		object obj61 = default;
		object obj60 = 0 * obj61;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		object obj63 = default;
		object obj62 = obj63 * 0;
		Quaternion quaternion8 = _0024ibOZms;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		object obj64 = quaternion8 * 0;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		float num175 = 0f * num170;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		nint num176 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		object obj65 = num176 * 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		float num177 = 0f * num170;
		object obj66 = obj60 + obj64;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		Quaternion quaternion9 = _0024ibOZms;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+2B0]
		object obj67 = quaternion9 * 0;
		object obj68 = obj65 + obj62;
		float num178 = (float)obj66 + num175;
		object obj70 = default;
		object obj69 = obj60 * obj70;
		object obj71 = obj67 + obj68;
		float num179 = (float)obj71 - num177;
		float num180 = num178 - (float)obj69;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Unmanaged memory load: [A1D90C]
		object obj73 = default;
		object obj72 = 0 * obj73;
		float num181 = num174 * num179;
		object obj74 = default;
		float num182 = num172 * (float)obj74;
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		float num183 = num182 + (float)obj72;
		// not recovered: Unmanaged memory load: [A1DCA0]
		float num184 = 0f * num180;
		float num185 = num184 + num183;
		Quaternion rotation = (Quaternion)(num185 - num181);
		transform2.SetPositionAndRotation((Vector3)num143, rotation);
		return;
		IL_1f7d:
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num186 = _0024jxXsCa + _0024DDRkMy;
		// not recovered: Unmanaged memory load: [A1DD48]
		double num187 = 0.0;
		// not recovered: Unmanaged memory load: [A1DCDC]
		if (!(num186 < 0f))
		{
			num187 = 1.0;
		}
		double num188 = (double)ease * num187;
		object obj75 = 0.0 - num188;
		float num189 = num6 * (float)obj75;
		// not recovered: Method not found @3AE3DA0
		double num190 = 1.0 - (double)num189;
		float num192;
		float num191 = num192 - (float)_0024UprrbH;
		object obj76;
		if (num190 < 0.0)
		{
			float num193 = num191 * 0f;
			float num194 = (float)_0024UprrbH + num193;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			obj76 = 0;
			_0024UprrbH = (Vector3)num194;
			num190 = 0.0;
		}
		else
		{
			double num195 = num190 - 1.0;
			bool flag45 = num195 < 0.0;
			bool flag46 = num195 == 0.0;
			object obj77 = num190 ^ 1.0;
			object obj78 = num190 ^ num195;
			object obj79 = obj77 & obj78;
			bool flag47 = (nint)obj79 < 0;
			bool flag48 = flag45 == flag47;
			object obj80 = !flag46;
			object obj81 = flag48 & obj80;
			object obj82 = ~obj81;
			double num196 = ((obj82 != null) ? num190 : 1.0);
			float num197 = num191 * (float)num196;
			float num198 = (float)_0024UprrbH + num197;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			obj76 = 0;
			_0024UprrbH = (Vector3)num198;
			if (num190 > 1.0)
			{
				num190 = 1.0;
			}
		}
		float num200;
		float num199 = num200 - (float)obj76;
		object obj83 = 10600448 + 2432;
		bool flag49 = !_0024ihvvkz;
		ref float currentVelocity = ref *(float*)(this + 616);
		float num201 = num199 * (float)num190;
		float num202 = (float)obj76 + num201;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
		nint num203 = 0;
		double num204 = num122;
		// not recovered: Unmanaged memory load: [v1545 @ X9_v10+v1551 @ Z_v25 (System.Boolean)*4]
		float num205 = (_0024HIkhOs = Mathf.SmoothDamp(num203, (float)num204, ref currentVelocity, 0f, 30f, num6));
		float num207;
		float num209;
		if (~(_0024Qtxvzo ? 1u : 0u) == 0)
		{
			float num206 = num6 * -4f;
			// not recovered: Method not found @3AE3DA0
			num207 = num206 * (float)_0024UprrbH;
			float num208 = num206;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			num209 = num208 * 0f;
			_0024UprrbH = (Vector3)num207;
		}
		else
		{
			num207 = (float)_0024UprrbH;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			num209 = 0f;
		}
		num125 = num6 * num207;
		float num210 = num6 * num205;
		num128 = num6 * num209;
		Vector3 _8 = default;
		_0024rynaGn((Vector3)num38, (Quaternion)num103, ref _8);
		double num211 = num30 + (double)num210;
		float num212 = Vehicles._0024rBVOZE;
		float num213 = num212 + ceiling;
		float num214 = num213 + 7f;
		bool flag50 = !(num211 > (double)num214);
		num129 = (float)num211;
		if (!flag50)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			object obj84 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			bool flag51 = (nint)0 < (nint)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			bool flag52 = (nint)0 == 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			nint num215 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			object obj85 = num215 ^ 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E4]
			object obj86 = 0 & obj85;
			bool flag53 = (nint)obj86 < 0;
			bool flag54 = flag51 == flag53;
			object obj87 = !flag52;
			object obj88 = flag54 & obj87;
			object obj89 = ~obj88;
			if (obj89 == null)
			{
				obj84 = 0;
			}
			num129 = num214;
		}
		bool flag55 = !_0024ihvvkz;
		object obj90 = !flag17;
		object obj91 = flag55 | obj90;
		object obj92 = obj91 & 1;
		bool flag56 = obj92 == null;
		object obj93 = !flag56;
		if (obj93 == null)
		{
			float num216 = num129 - num42;
			// not recovered: Unmanaged memory load: [A1D9F8]
			if (num216 < 0f)
			{
				bool flag57 = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
				object obj94 = !flag57;
				if (obj94 == null)
				{
					float num217 = _0024PEWZZA - num42;
					if (!(num217 > fallLimit))
					{
						_0024ihvvkz = false;
						goto IL_2281;
					}
				}
				base._0024IfvPZG = 0f;
				_0024KBkuDd = true;
			}
		}
		goto IL_2281;
		IL_1d6c:
		if (~(_0024ihvvkz ? 1u : 0u) == 0)
		{
			float num218 = _0024IhRPBK / fallBuild;
			bool flag58 = num218 < 0f;
			double num219 = 0.0;
			if (!flag58)
			{
				bool flag59 = !((double)num218 > 1.0);
				num219 = num218;
				if (!flag59)
				{
					num219 = 1.0;
				}
			}
			double num220 = num219 + num219;
			double num221 = num219 * 3.0;
			double num222 = num219 * num220;
			double num223 = num219 * num222;
			double num224 = num219 * num221;
			double num225 = num224 - num223;
			double num226 = 1.0 - num225;
			double num227 = num226 * 0.0;
			double num228 = num225 + num227;
			bool flag60 = num228 < 0.0;
			double num229 = 0.0;
			if (!flag60)
			{
				bool flag61 = !(num228 > 1.0);
				num229 = num228;
				if (!flag61)
				{
					num229 = 1.0;
				}
			}
			double num230 = (double)fallSpeed + -2.0;
			double num231 = num230 * num229;
			double num232 = num231 + 2.0;
			num122 = 0.0 - num232;
			if (~(_0024PjPqfv ? 1u : 0u) == 0 && ~(_0024oyPBkb ? 1u : 0u) == 0)
			{
				bool flag62 = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
				object obj95 = !flag62;
				if (obj95 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				}
			}
			vector2 = (Vector3)((double)_0024KYCbOI * 4.5);
			Vector3 vector5 = (Quaternion)num103 * vector2;
			bool flag63 = num66 < 0.0;
			double num233 = 0.0;
			if (!flag63)
			{
				bool flag64 = !(num66 > 1.0);
				num233 = num66;
				if (!flag64)
				{
					num233 = 1.0;
				}
			}
			float num234 = num103 - num103;
			float num235 = num107 - num107;
			float num236 = num234 * (float)num233;
			float num237 = num235 * (float)num233;
			num192 = num103 + num236;
			num200 = num107 + num237;
			num110 = 2.5;
			object obj96 = 0;
			float num238 = 1.1371807E+09f;
			float num123 = num107;
		}
		else
		{
			bool flag65 = !(num122 < 0.0);
			num192 = num103;
			num200 = num107;
			Vector3 vector5 = (Vector3)0;
			object obj96 = 0;
			float num238 = 1.1371807E+09f;
			if (!flag65)
			{
				bool flag66 = !(num41 < 5.0);
				num192 = num103;
				num200 = num107;
				num127 = 4.0;
				vector5 = (Vector3)0;
				obj96 = 0;
				num238 = 1.1371807E+09f;
				if (!flag66)
				{
					bool flag67 = (byte)(~(_0024Qtxvzo ? 1u : 0u)) != 0;
					object obj97 = !flag67;
					num192 = num103;
					num200 = num107;
					num127 = 4.0;
					vector5 = (Vector3)0;
					obj96 = 0;
					num238 = 1.1371807E+09f;
					if (obj97 == null)
					{
						double num239 = num41;
						// not recovered: Unmanaged memory load: [A1DA04]
						double num240 = num239 * 0.0;
						double num241 = num240;
						// not recovered: Unmanaged memory load: [A1DC40]
						double num242 = num241 + 0.0;
						double num243 = num122 - num242;
						bool flag68 = num243 < 0.0;
						bool flag69 = num243 == 0.0;
						object obj98 = num122 ^ num242;
						object obj99 = num122 ^ num243;
						object obj100 = obj98 & obj99;
						bool flag70 = (nint)obj100 < 0;
						bool flag71 = flag68 == flag70;
						object obj101 = !flag69;
						object obj102 = flag71 & obj101;
						object obj103 = ~obj102;
						if (obj103 == null)
						{
							num192 = num103;
							num200 = num107;
							num127 = 4.0;
							vector5 = (Vector3)0;
							obj96 = 0;
							num238 = 1.1371807E+09f;
						}
						else
						{
							num122 = num242;
							num192 = num103;
							num200 = num107;
							num127 = 4.0;
							vector5 = (Vector3)0;
							obj96 = 0;
							num238 = 1.1371807E+09f;
						}
					}
				}
				goto IL_1f7d;
			}
		}
		num127 = 4.0;
		goto IL_1f7d;
	}

	[Token(Token = "0x60008D2")]
	[Address(RVA = "0x1B0DB98", Offset = "0x1B09B98", Length = "0x350")]
	private void _0024rynaGn(Vector3 _1, Quaternion _2, ref Vector3 _3)
	{
		float num = _3.x * _3.x;
		float num2 = _3.y * _3.y;
		float num3 = num + num2;
		object obj = default;
		float num4 = num3 + (float)obj;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DA0C]
		if (num4 < 0f)
		{
			return;
		}
		float num5 = _3.x / num4;
		// not recovered: Unmanaged memory load: [3CDB750]
		object obj2 = 0;
		float num6 = num4;
		// not recovered: Unmanaged memory load: [A1DAC0]
		float maxDistance = num6 + 0f;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		Vector3 vector2;
		object obj9;
		object obj11 = default;
		object obj13 = default;
		object obj14;
		while (true)
		{
			if ((nint)obj5 == 1)
			{
			}
			if (obj5 == null)
			{
			}
			Vector3 vector = _2 * (Vector3)0;
			bool flag = (nint)obj5 == 2;
			// not recovered: Unmanaged memory load: [A1DF48]
			float radius = 0f;
			if (!flag)
			{
				radius = bodyRadius;
			}
			object obj6 = obj2;
			bool flag2 = obj3 == null;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v433 @ X0_v22+98]
			object results = 0;
			bool flag3 = obj4 == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
				obj4 = 1;
			}
			Vector3 origin = _1 + _2;
			int _4 = Physics.SphereCastNonAlloc(origin, radius, (Vector3)num5, (RaycastHit[])results, maxDistance, 1, QueryTriggerInteraction.Ignore);
			if (_0024GtdcWU(_4, out var _))
			{
				vector2 = _0024UprrbH;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
				obj9 = 0;
				object obj10 = _0024UprrbH * obj11;
				// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
				object obj12 = 0 * obj13;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				obj14 = obj12 + obj10;
				if ((nint)obj14 < 0)
				{
					break;
				}
			}
			obj5++;
			if ((nint)obj5 == 3)
			{
				return;
			}
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)(-3.0)) && ~(_0024ihvvkz ? 1u : 0u) == 0)
		{
			base._0024IfvPZG = 0f;
			_0024KBkuDd = true;
			return;
		}
		object obj15 = 0 - obj14;
		bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)(-5.0));
		object obj16 = obj13;
		object obj17 = obj11;
		if (!flag4)
		{
			double num7 = -3.5 - (double)obj14;
			float _6 = (float)num7 * 1.1099177E+09f;
			_0024ILJCtQ(_6);
			// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+1E8]
			obj9 = 0;
			vector2 = _0024UprrbH;
			obj16 = obj13;
			obj17 = obj11;
		}
		object obj18 = obj16 * obj15;
		object obj20 = default;
		object obj19 = obj17 * obj20;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [A1DD48]
		object obj22 = obj18 * 0;
		object obj23 = obj19 * obj14;
		object obj24 = obj21;
		object obj25 = obj9 + obj22;
		Vector3 vector3 = vector2 + obj23;
		_0024UprrbH = vector3;
		// not recovered: Unmanaged memory load: [v513 @ X8_v26+98]
		object obj26 = 0;
		_3.x = (float)obj26;
		// not recovered: Unmanaged memory load: [v257 @ X8_v27+8]
		_3.z = 0f;
	}

	[Token(Token = "0x60008D3")]
	[Address(RVA = "0x1B0DA2C", Offset = "0x1B09A2C", Length = "0x16C")]
	private void _0024zNHEwg(float _1, Vector3 _2, float _3)
	{
		bool flag = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
		object obj = !flag;
		float num = 0f;
		if (obj == null)
		{
			num = _0024OymCfk + _1;
		}
		_0024OymCfk = num;
		float num2 = Vehicles._0024rBVOZE;
		float num3 = num2 + ceiling;
		float num5 = default;
		float num4 = num5 - num3;
		bool flag2 = num4 < 0f;
		bool flag3 = num4 == 0f;
		object obj2 = num5 ^ num3;
		object obj3 = num5 ^ num4;
		object obj4 = obj2 & obj3;
		bool flag4 = (nint)obj4 < 0;
		bool flag5 = flag2 == flag4;
		object obj5 = !flag3;
		object obj6 = flag5 & obj5;
		bool flag6;
		if (num5 > num3)
		{
			flag6 = true;
			goto IL_044b;
		}
		object obj7;
		if (~(_0024vvcmcT ? 1u : 0u) == 0)
		{
			float num6 = num3 - stallDrop;
			if (num5 < num6 || stallFloor > _3)
			{
				flag6 = false;
				goto IL_044b;
			}
			obj7 = 1;
		}
		else
		{
			obj7 = 0;
		}
		goto IL_0462;
		IL_0462:
		if (~(_0024ihvvkz ? 1u : 0u) == 0)
		{
			float num7 = _0024PEWZZA;
			float num8 = _0024PEWZZA - num5;
			bool flag7 = num8 < 0f;
			bool flag8 = num8 == 0f;
			object obj8 = _0024PEWZZA ^ num5;
			object obj9 = _0024PEWZZA ^ num8;
			object obj10 = obj8 & obj9;
			bool flag9 = (nint)obj10 < 0;
			float num9 = _0024IhRPBK + _1;
			bool flag10 = flag7 == flag9;
			object obj11 = !flag8;
			object obj12 = flag10 & obj11;
			object obj13 = ~obj12;
			if (obj13 != null)
			{
				num7 = num5;
			}
			_0024IhRPBK = num9;
			_0024PEWZZA = num7;
			if (~(_0024oyPBkb ? 1u : 0u) != 0)
			{
				return;
			}
			bool flag11 = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
			object obj14 = !flag11;
			if (obj14 == null)
			{
				if (_0024PjPqfv)
				{
					obj7 = 1;
				}
				object obj15 = obj7 & 1;
				bool flag12 = obj15 == null;
				object obj16 = !flag12;
				if (obj16 == null)
				{
					_0024ihvvkz = false;
				}
			}
			return;
		}
		// not recovered: Unmanaged memory load: [A1DCE0]
		if (_3 < 0f)
		{
			return;
		}
		bool flag13 = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
		object obj17 = !flag13;
		if (obj17 == null)
		{
			if (_0024PjPqfv)
			{
				obj7 = 1;
			}
			object obj18 = obj7 & 1;
			bool flag14 = obj18 == null;
			object obj19 = !flag14;
			if (obj19 == null && !((double)_0024OymCfk > 0.5))
			{
				return;
			}
		}
		_0024IhRPBK = 0f;
		_0024ihvvkz = true;
		bool flag15 = _0024mYpkig < 0f;
		_0024PEWZZA = num5;
		double num10 = -1.0;
		if (!flag15)
		{
			if (_0024mYpkig == 0f)
			{
				int num11 = base._0024ybOVDY & 1;
				bool flag16 = num11 == 0;
				object obj20 = !flag16;
				num10 = ((obj20 != null) ? 1.0 : (-1.0));
			}
			else
			{
				num10 = 1.0;
			}
		}
		_0024KYCbOI = (float)num10;
		return;
		IL_044b:
		_0024vvcmcT = flag6;
		obj7 = obj6;
		goto IL_0462;
	}

	[Token(Token = "0x60008D4")]
	[Address(RVA = "0x1B0DEE8", Offset = "0x1B09EE8", Length = "0x34")]
	private void _0024YJKXiw(float _1)
	{
		bool flag = (byte)(~(_0024vmZfIK ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			float num = _0024PEWZZA - _1;
			if (!(num > fallLimit))
			{
				_0024ihvvkz = false;
				return;
			}
		}
		base._0024IfvPZG = 0f;
		_0024KBkuDd = true;
	}

	[Token(Token = "0x60008D5")]
	[Address(RVA = "0x1B0DF8C", Offset = "0x1B09F8C", Length = "0x10")]
	private void _0024YVYOrH()
	{
		base._0024IfvPZG = 0f;
		_0024KBkuDd = true;
	}

	[Token(Token = "0x60008D6")]
	[Address(RVA = "0x1B0DF1C", Offset = "0x1B09F1C", Length = "0x70")]
	private void _0024ILJCtQ(float _1)
	{
		float time = Time.time;
		if (!(time < _0024JdBILv))
		{
			float time2 = Time.time;
			float num = time2;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num2 = num + 0f;
			_0024JdBILv = num2;
			_0024zmtAXF(_1, null);
			Vehicles._0024SUzLjj(this);
		}
	}

	[Token(Token = "0x60008D7")]
	[Address(RVA = "0x1B0DF9C", Offset = "0x1B09F9C", Length = "0x2CC")]
	private void _0024xJqROT()
	{
		float num = _0024sjPBvN;
		// not recovered: Unmanaged memory load: [A1DC98]
		if (num < 0f)
		{
			return;
		}
		float time = Time.time;
		if (!(time < _0024iyqmxv))
		{
			float time2 = Time.time;
			float num2 = time2;
			// not recovered: Unmanaged memory load: [A1D9F4]
			float num3 = num2 + 0f;
			_0024iyqmxv = num3;
			_0024uaUlGp(1, 0.75f);
		}
		float time3 = Time.time;
		if (time3 < _0024ZBndzp || !_0024mktgnT(70f))
		{
			return;
		}
		float time4 = Time.time;
		float num4 = time4;
		// not recovered: Unmanaged memory load: [A1DFE0]
		float num5 = (_0024ZBndzp = num4 + 0f);
		Transform transform = base.transform;
		Vector3 position = transform.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v303 @ X8_v8+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v199 @ X8_v9+18]
		Vector3 _ = (Vector3)(num5 + 0);
		// not recovered: Unmanaged memory load: [v199 @ X8_v9+28]
		double num6 = 0.0;
		// not recovered: Unmanaged memory load: [v199 @ X8_v9+2C]
		double num7 = 0.0;
		// not recovered: Unmanaged memory load: [v199 @ X8_v9+24]
		if (!_0024EntUVk(_, (Vector3)0, 11f, out var _2))
		{
			return;
		}
		object obj4 = default;
		double num8 = (double)obj4 / -11.0;
		double num9 = num8;
		// not recovered: Unmanaged memory load: [A1D994]
		double num10 = num9 + 0.0;
		bool flag = num10 < 0.0;
		double num11 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num10 > 1.0);
			num11 = num10;
			if (!flag2)
			{
				num11 = 1.0;
			}
		}
		double num12 = (double)_0024sjPBvN * num11;
		double num13 = num12 * 5.5;
		// not recovered: Unmanaged memory load: [A1DE08]
		float num14 = 0f;
		double num15 = num12;
		// not recovered: Unmanaged memory load: [A1DE08]
		double num16 = num15 * 0.0;
		double num17 = num13 * 0.0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num18 = 11.0;
		object obj5 = 1;
		object obj6 = 0;
		object obj10 = default;
		object obj13 = default;
		object obj15 = default;
		object obj16 = default;
		object obj18;
		do
		{
			// not recovered: Unmanaged memory load: [A1D708]
			float num19 = UnityEngine.Random.Range(0f, 0f);
			// not recovered: Method not found @3AE3E00
			float num20 = UnityEngine.Random.Range(3f, 5.5f);
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v393 @ X8_v18+98]
			object obj8 = 0;
			bool flag3 = obj6 == null;
			object obj9 = !flag3;
			if (obj9 == null)
			{
				obj6 = 1;
			}
			num7 = num13 * (double)obj10;
			// not recovered: Unmanaged memory load: [v394 @ X8_v19+20]
			nint num21 = 0;
			// not recovered: Unmanaged memory load: [A1DAC0]
			object obj11 = num21 * 0;
			object obj12 = 0 * obj13;
			float num22 = (float)obj10 * num20;
			object obj14 = _2 + obj12;
			float num23 = (float)obj15 + num22;
			// not recovered: Unmanaged memory load: [v394 @ X8_v19+18]
			double num24 = 0.0 * num17;
			Vector3 _3 = (Vector3)(obj14 + num24);
			num14 = num23 + (float)obj11;
			Vector3 vector = (Vector3)(num13 * obj16);
			// not recovered: Unmanaged memory load: [A1DCE0]
			GunFX._0024tzendN(_3, vector, 0f, (float)num16);
			object obj17 = obj5 & 1;
			bool flag4 = obj17 == null;
			obj18 = !flag4;
			num6 = num17;
			num10 = (double)vector;
			// not recovered: Unmanaged memory load: [A1DCE0]
			num18 = 0.0;
			obj5 = 0;
		}
		while (obj18 != null);
	}

	[Token(Token = "0x60008D8")]
	[Address(RVA = "0x1B0E268", Offset = "0x1B0A268", Length = "0x1C")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		_1.m_value = _0024jxXsCa;
		_2.m_value = _0024DDRkMy;
		_3.m_value = _0024sjPBvN;
	}

	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x1B0E284", Offset = "0x1B0A284", Length = "0x10")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
		_0024jxXsCa = _1;
		_0024DDRkMy = _2;
		_0024sjPBvN = _3;
	}

	[Token(Token = "0x60008DA")]
	[Address(RVA = "0x1B0E294", Offset = "0x1B0A294", Length = "0x2A8")]
	protected override void _0024nXmHnV(float _1)
	{
		float num = _0024DDRkMy * 16f;
		float num2 = _0024jxXsCa * -16f;
		float num3 = num;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num4 = num3 * 0f;
		float num5 = num2;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num6 = num5 * 0f;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+238]
		float num7 = 0f * num4;
		float num8 = (float)_0024bUHiBi * _0024jxXsCa;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+234]
		float num9 = 0f * num6;
		float num10 = num7 + num8;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+230]
		float num11 = 0f * _0024DDRkMy;
		float num12 = num11 + num10;
		Quaternion localRotation = (Quaternion)(num12 - num9);
		stick.localRotation = localRotation;
		float num13 = rotorSpeed * _0024sjPBvN;
		float num14 = _0024sjPBvN * num13;
		float num15 = num14 * _1;
		float num16 = _0024oHddeu + num15;
		float num17 = num16 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num18 = num17 * 1.13587E+09f;
		float num19 = num16 - num18;
		bool flag = num19 < 0f;
		Quaternion quaternion2 = (Quaternion)0;
		if (!flag)
		{
			bool flag2 = !(num19 > 1.13587E+09f);
			quaternion2 = (Quaternion)num19;
			if (!flag2)
			{
				quaternion2 = (Quaternion)1135869952;
			}
		}
		_0024oHddeu = (float)quaternion2;
		Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
		rotor.localRotation = quaternion2;
		double num20 = (double)_0024oHddeu * 3.0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion localRotation2 = (Quaternion)(num20 * 0);
		Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
		tail.localRotation = localRotation2;
		_0024QQgvGS();
		_0024PTWQea();
		_0024xJqROT();
		object obj = base._0024ihHDYM * base._0024ihHDYM;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+E0]
		nint num21 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Chopper)+E0]
		object obj2 = num21 * 0;
		object obj3 = obj + obj2;
		object obj5 = default;
		object obj4 = obj3 + obj5;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DE1C]
		object obj6 = obj4 * 0;
		bool flag3 = (nint)obj6 < 0;
		object obj7 = 0;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [A1D9F8]
			bool flag4 = (nint)obj6 <= 0;
			obj7 = obj6;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [A1D9F8]
				obj7 = 0;
			}
		}
		float num22 = _0024sjPBvN;
		// not recovered: Unmanaged memory load: [A1DEB8]
		float num23 = num22 * 0f;
		float num24 = num23;
		// not recovered: Unmanaged memory load: [A1DF18]
		float num25 = num24 + 0f;
		float _2 = num25 + (float)obj7;
		_0024iuNxbH(_2, _0024sjPBvN, _1);
	}

	[Token(Token = "0x60008DB")]
	[Address(RVA = "0x1B0E824", Offset = "0x1B0A824", Length = "0xF4")]
	private void _0024PTWQea()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v35 @ X8_v4 (Il2CppClass<Chopper>)+240] (should have been resolved before IL gen)
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj == null || !alarmClip)
		{
			return;
		}
		float time = Time.time;
		if (!(time < _0024RtApJG))
		{
			float time2 = Time.time;
			float num2 = time2 + alarmGap;
			bool flag = (byte)((_0024vqUxIj ? 1u : 0u) ^ 1u) != 0;
			_0024vqUxIj = flag;
			_0024RtApJG = num2;
			float pitch;
			if (!_0024vqUxIj)
			{
				pitch = 1f;
			}
			else
			{
				// not recovered: Unmanaged memory load: [A1D750]
				pitch = 0f;
			}
			_0024wZTDsJ.pitch = pitch;
			_0024wZTDsJ.Play();
		}
	}

	[Token(Token = "0x60008DC")]
	[Address(RVA = "0x1B0E53C", Offset = "0x1B0A53C", Length = "0x2E8")]
	private void _0024QQgvGS()
	{
		if (_0024Oirtkd != _0024PjPqfv)
		{
			_0024Oirtkd = _0024PjPqfv;
			GameObject gameObject = tail.gameObject;
			bool active = !_0024Oirtkd;
			gameObject.SetActive(active);
			if (~(_0024Oirtkd ? 1u : 0u) == 0)
			{
				GameObject gameObject2 = tail.gameObject;
				Vector3 position = tail.position;
				Quaternion rotation = tail.rotation;
				// not recovered: Unmanaged memory load: [3CD6440]
				object obj = 0;
				// not recovered: Method not found @1F3AF14
				GameObject gameObject3 = default;
				gameObject3.SetActive(value: true);
				gameObject3.layer = 2;
				// not recovered: Unmanaged memory load: [3CD5370]
				object obj2 = 0;
				// not recovered: Method not found @1E8AC94
				// not recovered: Unmanaged memory load: [3CD5380]
				object obj3 = 0;
				// not recovered: Method not found @1E8AC94
				Rigidbody rigidbody = default;
				rigidbody.mass = 30f;
				Transform transform = base.transform;
				Vector3 right = transform.right;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v287 @ X8_v20+98]
				object obj6 = 0;
				double num = 30.0 * 0.0;
				double num2 = (double)base._0024ihHDYM + num;
				// not recovered: Unmanaged memory load: [v193 @ X8_v21+18]
				object obj7 = (nint)0 * (nint)0;
				Vector3 linearVelocity = (Vector3)(num2 + obj7);
				rigidbody.linearVelocity = linearVelocity;
				rigidbody.maxAngularVelocity = 30f;
				Transform transform2 = base.transform;
				Vector3 right2 = transform2.right;
				Transform transform3 = base.transform;
				double num3 = 30.0 * 25.0;
				Vector3 up = transform3.up;
				double num4 = 25.0 * 3.0;
				Vector3 angularVelocity = (Vector3)(num3 + num4);
				rigidbody.angularVelocity = angularVelocity;
				UnityEngine.Object.Destroy(gameObject3, 12f);
			}
		}
	}

	[Token(Token = "0x60008DD")]
	[Address(RVA = "0x1B0E918", Offset = "0x1B0A918", Length = "0x104")]
	public Chopper()
	{
		object obj = this + 344;
		// not recovered: Unmanaged memory load: [A1EC40]
		obj = 0;
		// not recovered: Unmanaged memory load: [A1E5C0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EC50]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20200]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20AB0]
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [A1D098]
		alarmGap = 0f;
		// not recovered: Unmanaged memory load: [A20540]
		tailHealth = 0f;
		object obj3 = obj2;
		_0024ZaTMzr = -1;
		// not recovered: Unmanaged memory load: [v58 @ X8_v10+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v10+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1CD18]
		stallDrop = 0f;
		_0024Qtxvzo = true;
		_0024KYCbOI = 1f;
		// not recovered: Unmanaged memory load: [v58 @ X8_v10+98]
		object obj6 = 0;
		base._002Ector();
	}
}
