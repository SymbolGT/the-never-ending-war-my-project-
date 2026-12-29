using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
			// not recovered: Unmanaged memory load: [3CDB938]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj2 = 0;
			object obj3 = this + 16;
			obj3 = obj;
			// not recovered: Method not found @1833880
			object obj4 = this + 24;
			obj4 = obj2;
			// not recovered: Method not found @1833880
			reach = 0.32f;
			base._002Ector();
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
			return _0024ybOVDY;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x1B20798", Offset = "0x1B1C798", Length = "0x8")]
		set
		{
			_0024ybOVDY = value;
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
			return _0024IfvPZG;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099D")]
		[Address(RVA = "0x1B207A8", Offset = "0x1B1C7A8", Length = "0x8")]
		protected set
		{
			_0024IfvPZG = value;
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
			return _0024tZgcUi;
		}
		[CompilerGenerated]
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x1B207B8", Offset = "0x1B1C7B8", Length = "0x8")]
		private set
		{
			_0024tZgcUi = value;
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
			return _0024wBnZet;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A1")]
		[Address(RVA = "0x1B207C8", Offset = "0x1B1C7C8", Length = "0x8")]
		private set
		{
			_0024wBnZet = value;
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
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x1B207DC", Offset = "0x1B1C7DC", Length = "0xC")]
		protected set
		{
			_0024ihHDYM = value;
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
			return _0024ibBCrg;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x1B207F0", Offset = "0x1B1C7F0", Length = "0x8")]
		set
		{
			object obj = this + 232;
			obj = value;
			// not recovered: Method not found @1833880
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
			if ((object)this != null)
			{
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v36 @ X8_v4+18]
					object obj5 = default;
					object obj4 = 0 * obj5;
					Vector3 position = (Vector3)(hull + obj4);
					return transform.TransformPoint(position);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x60009A6")]
	[Address(RVA = "0x1B17DC8", Offset = "0x1B13DC8", Length = "0x2D8")]
	protected virtual void Awake()
	{
		_0024IfvPZG = maxHealth;
		bool flag = engineSpot;
		bool flag2 = !flag;
		Component component = this;
		if (!flag2)
		{
			component = engineSpot;
		}
		GameObject gameObject = component.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		object obj2 = this + 240;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((AudioSource)obj2).clip = engineClip;
		_0024qGHxNH.loop = true;
		((AudioSource)obj2).playOnAwake = false;
		((AudioSource)obj2).spatialBlend = 1f;
		((AudioSource)obj2).rolloffMode = AudioRolloffMode.Linear;
		((AudioSource)obj2).minDistance = engineNear;
		_0024qGHxNH.maxDistance = engineRange;
		_0024qGHxNH.dopplerLevel = 0f;
		((AudioSource)obj2).volume = 0f;
		// not recovered: Unmanaged memory load: [3CD5948]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB870]
		object obj5 = 0;
		// not recovered: Method not found @1E8B618
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v205 @ X8_v11+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CDB858]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v207 @ X8_v12+8]
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v207 @ X8_v12+8]
		bool flag3 = (nint)0 == 0;
		object obj10 = !flag3;
		if (obj10 == null)
		{
			// not recovered: Unmanaged memory load: [3CDB860]
			object obj11 = 0;
			object obj12 = default;
			Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj7, (IntPtr)obj12);
			// not recovered: Unmanaged memory load: [3CDB868]
			obj12 = 0;
			object obj13 = obj5;
			// not recovered: Unmanaged memory load: [v237 @ X8_v16+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v237 @ X8_v16+98]
			object obj15 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			predicate = predicate2;
		}
		// not recovered: Method not found @201FB48
		Renderer[] array = default;
		_0024BDlHkH = array;
		object obj16 = this + 296;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj17 = this + 304;
		_0024SfUziu = materialPropertyBlock;
		// not recovered: Method not found @1833880
		Transform transform = base.transform;
		Vector3 position = transform.position;
		_0024QCYOQQ = (Vector3)0;
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0x1B207F8", Offset = "0x1B1C7F8", Length = "0x250")]
	public void _0024nYntJP()
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)home != null)
			{
				Vector3 position = home.position;
				if ((object)home != null)
				{
					Quaternion rotation = home.rotation;
					if ((object)transform != null)
					{
						Vector3 vector = default;
						transform.SetPositionAndRotation(vector, (Quaternion)vector);
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj = 0;
						object obj2 = obj;
						_0024IfvPZG = maxHealth;
						// not recovered: Unmanaged memory load: [v278 @ X8_v8+98]
						object obj3 = 0;
						object obj4 = this + 232;
						obj4 = 0;
						// not recovered: Unmanaged memory load: [v279 @ X8_v9+8]
						_ = 0;
						_ = 0;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v174 @ X20_v6+18]
						object obj5 = 0;
						_ = 0;
						_ = 0;
						// not recovered: Unmanaged memory load: [v174 @ X20_v6+18]
						if ((nint)0 != 0)
						{
							object obj6 = this + 272;
							// not recovered: Unmanaged memory load: [v168 @ X8_v10+1C]
							object obj7 = (nint)0 + (nint)1;
							_ = 0;
							_0024JmeRbj = null;
							// not recovered: Method not found @1833880
							Transform transform2 = base.transform;
							if ((object)transform2 != null)
							{
								Vector3 position2 = transform2.position;
								_0024QCYOQQ = (Vector3)obj3;
								// not recovered: Unmanaged memory load: [v279 @ X8_v9+8]
								_ = 0;
								_0024PLMAiI(1f);
								if ((object)looks != null)
								{
									looks.SetActive(value: true);
									_0024bmFZlz(_1: true);
									Seat[] array = seats;
									if (seats != null)
									{
										object obj8 = array.Length;
										if (array.Length < 1)
										{
											goto IL_0362;
										}
										object obj9 = 0;
										object obj10 = 0;
										while (true)
										{
											bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
											object obj11 = !flag;
											if (obj11 != null)
											{
												break;
											}
											object obj12 = (object)seats + obj9;
											// not recovered: Unmanaged memory load: [v169 @ X8_v16+20]
											object obj13 = 0;
											// not recovered: Unmanaged memory load: [v169 @ X8_v16+20]
											if ((nint)0 != 0)
											{
												bool flag2 = obj10 == null;
												object obj14 = !flag2;
												if (obj14 == null)
												{
													obj10 = 1;
												}
												// not recovered: Unmanaged memory load: [v55 @ X25_v6+48]
												if ((bool)(UnityEngine.Object)0)
												{
													// not recovered: Unmanaged memory load: [v55 @ X25_v6+48]
													object obj15 = 0;
													// not recovered: Unmanaged memory load: [v55 @ X25_v6+48]
													if ((nint)0 == 0)
													{
														goto IL_03aa;
													}
													object obj16 = obj15;
													// not recovered: Indirect call: [v354 @ X8_v20+1E0] (should have been resolved before IL gen)
												}
												obj8 = array.Length;
												obj9++;
												if ((nint)obj9 < array.Length)
												{
													continue;
												}
												goto IL_0362;
											}
											goto IL_03aa;
										}
										goto IL_03b8;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_03aa;
		IL_0362:
		if ((object)_0024qGHxNH != null)
		{
			_0024qGHxNH.Stop();
			nint num = (nint)this;
			// not recovered: Indirect call: [v331 @ X8_v13 (Il2CppClass<Vehicle>)+190] (should have been resolved before IL gen)
			nint num2 = (nint)this;
			// not recovered: Indirect jump: [v262 @ X8_v14 (Il2CppClass<Vehicle>)+180] (should have been resolved before IL gen)
		}
		goto IL_03aa;
		IL_03b8:
		throw new IndexOutOfRangeException();
		IL_03aa:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03b8;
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
		if ((object)this != null)
		{
			return transform;
		}
		return (Transform)(object)new NullReferenceException();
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
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v3 @ X8_v3+98]
		object obj3 = 0;
		System.Runtime.CompilerServices.Unsafe.As<Vector3, int>(ref _2).m_value = (int)obj3;
		// not recovered: Unmanaged memory load: [v4 @ X8_v4+8]
		_ = 0;
		return false;
	}

	[Token(Token = "0x60009C3")]
	[Address(RVA = "0x1B20CE8", Offset = "0x1B1CCE8", Length = "0x28")]
	public virtual bool _0024PImDKY(int _1, int _2, out Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v3 @ X8_v3+98]
		object obj3 = 0;
		System.Runtime.CompilerServices.Unsafe.As<Vector3, int>(ref _3).m_value = (int)obj3;
		// not recovered: Unmanaged memory load: [v4 @ X8_v4+8]
		_ = 0;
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
		return true;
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
		return true;
	}

	[Token(Token = "0x60009CF")]
	[Address(RVA = "0x1B20D64", Offset = "0x1B1CD64", Length = "0x1C")]
	public virtual Vector3 _0024dCpMkJ(int _1)
	{
		return (Vector3)this;
	}

	[Token(Token = "0x60009D0")]
	[Address(RVA = "0x1B20D80", Offset = "0x1B1CD80", Length = "0x4")]
	public virtual void _0024dCORgi(float _1, string _2)
	{
		_0024zmtAXF(_1, _2);
	}

	[Token(Token = "0x60009D2")]
	[Address(RVA = "0x1B20B78", Offset = "0x1B1CB78", Length = "0xD8")]
	public void _0024bmFZlz(bool _1)
	{
		Collider[] array = shell;
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			bool flag2 = obj4 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [v65 @ X24_v4+v67 @ X22_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v65 @ X24_v4+v67 @ X22_v5*8]
				((Collider)0).enabled = _1;
			}
			obj = array.Length;
			obj3++;
			if ((nint)obj3 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60009D3")]
	[Address(RVA = "0x1B20DE4", Offset = "0x1B1CDE4", Length = "0xF0")]
	public void _0024xsCeyd(bool _1)
	{
		Collider[] array = shell;
		if (shell == null)
		{
			goto IL_0169;
		}
		bool flag = !_1;
		object obj = !flag;
		object obj2 = ~obj;
		int layer = ((obj2 == null) ? 2 : 0);
		if (array.Length < 1)
		{
			return;
		}
		object obj3 = array.Length & 0xFFFFFFFFL;
		object obj4 = shell + 32;
		object obj5 = 0;
		object obj6 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
			object obj7 = !flag2;
			if (obj7 != null)
			{
				break;
			}
			bool flag3 = obj6 == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
				obj6 = 1;
			}
			// not recovered: Unmanaged memory load: [v74 @ X24_v5+v76 @ X22_v6*8]
			if (!(UnityEngine.Object)0)
			{
				goto IL_0132;
			}
			// not recovered: Unmanaged memory load: [v74 @ X24_v5+v76 @ X22_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v74 @ X24_v5+v76 @ X22_v6*8]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					gameObject.layer = layer;
					goto IL_0132;
				}
			}
			goto IL_0169;
			IL_0132:
			obj3 = array.Length;
			obj5++;
			if ((nint)obj5 >= array.Length)
			{
				return;
			}
		}
		goto IL_0177;
		IL_0177:
		throw new IndexOutOfRangeException();
		IL_0169:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0177;
	}

	[Token(Token = "0x60009D4")]
	[Address(RVA = "0x1B1B1AC", Offset = "0x1B171AC", Length = "0x64")]
	public void _0024zmtAXF(float _1, string _2)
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
		bool flag3 = (byte)(~(_0024tZgcUi ? 1u : 0u)) != 0;
		object obj4 = !flag3;
		if (obj4 == null)
		{
			bool flag4 = string.IsNullOrEmpty(_2);
			bool flag5 = !flag4;
			object obj5 = !flag5;
			if (obj5 == null)
			{
				object obj6 = this + 232;
				obj6 = _2;
				// not recovered: Method not found @1833880
			}
			float num = _0024IfvPZG - _1;
			_0024IfvPZG = num;
		}
	}

	[Token(Token = "0x60009D5")]
	[Address(RVA = "0x1B20ED4", Offset = "0x1B1CED4", Length = "0x394")]
	public void _0024VajFhv(string _1)
	{
		bool flag = (byte)(~(_0024tZgcUi ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		_0024tZgcUi = true;
		float time = Time.time;
		_0024wBnZet = time;
		_0024alOvTi = 0f;
		_0024IfvPZG = 0f;
		Seat[] array;
		if ((object)_0024qGHxNH != null)
		{
			_0024qGHxNH.Stop();
			array = seats;
			if (seats != null)
			{
				if (array.Length >= 1)
				{
					object obj2 = 0;
					object obj3 = 0;
					object obj4 = array.Length;
					while (true)
					{
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
						object obj5 = !flag2;
						if (obj5 != null)
						{
							break;
						}
						object obj6 = (object)seats + obj2;
						// not recovered: Unmanaged memory load: [v380 @ X8_v31+20]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v380 @ X8_v31+20]
						if ((nint)0 == 0)
						{
							goto IL_04a8;
						}
						bool flag3 = obj3 == null;
						object obj8 = !flag3;
						if (obj8 == null)
						{
							obj3 = 1;
						}
						// not recovered: Unmanaged memory load: [v304 @ X27_v8+48]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v304 @ X27_v8+48]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [v304 @ X27_v8+48]
							if ((nint)0 == 0)
							{
								goto IL_04a8;
							}
							object obj10 = obj9;
							// not recovered: Indirect call: [v541 @ X8_v35+1E0] (should have been resolved before IL gen)
						}
						obj4 = array.Length;
						obj2++;
						if ((nint)obj2 < array.Length)
						{
							continue;
						}
						goto IL_0549;
					}
					goto IL_04b6;
				}
				goto IL_0549;
			}
		}
		goto IL_04a8;
		IL_0549:
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v463 @ X8_v11+98]
		object obj13 = 0;
		if (array.Length <= 0)
		{
		}
		if (!(UnityEngine.Object)obj13)
		{
			goto IL_02c4;
		}
		if ((object)this != null)
		{
			object obj14 = obj11;
			// not recovered: Unmanaged memory load: [v544 @ X8_v21+98]
			object obj15 = 0;
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.TransformPoint((Vector3)hull);
				if (obj15 != null)
				{
					((Grenades)obj15)._0024vzitZb((Vector3)hull, _1, blastSize, -1);
					bool flag4 = chainBlasts < 1;
					object obj16 = 0;
					nint num = unchecked((nint)4294967295L);
					if (!flag4)
					{
						IEnumerator routine = _0024aHQlUP();
						Coroutine coroutine = StartCoroutine(routine);
						obj16 = 0;
						num = unchecked((nint)null);
					}
					goto IL_02c4;
				}
			}
		}
		goto IL_04a8;
		IL_02c4:
		// not recovered: Unmanaged memory load: [A1D9F8]
		_0024PLMAiI(0f);
		bool flag5 = wreckTime < 0f;
		object obj17 = !flag5;
		bool flag6 = wreckTime == 0f;
		object obj18 = !flag6;
		object obj19 = obj17 & obj18;
		if (obj19 == null)
		{
			if ((object)looks == null)
			{
				goto IL_04a8;
			}
			looks.SetActive(value: false);
			_0024bmFZlz(_1: false);
			nint num = unchecked((nint)null);
		}
		if (!bits)
		{
			return;
		}
		Transform transform2 = base.transform;
		if ((object)transform2 != null)
		{
			Vector3 position = transform2.position;
			Transform transform3 = base.transform;
			if ((object)transform3 != null)
			{
				Quaternion rotation = transform3.rotation;
				// not recovered: Unmanaged memory load: [3CDB920]
				object obj20 = 0;
				// not recovered: Method not found @1F3AF14
				Transform transform4 = base.transform;
				if ((object)transform4 != null)
				{
					Vector3 vector2 = transform4.TransformPoint((Vector3)hull);
					nint num2 = (nint)this;
					// not recovered: Indirect call: [v255 @ X8_v18 (Il2CppClass<Vehicle>)+250] (should have been resolved before IL gen)
					Wreckage wreckage = default;
					if ((object)wreckage != null)
					{
						string _2 = default;
						wreckage._0024YSNPPe((Vector3)hull, _0024ihHDYM, _2);
						return;
					}
				}
			}
		}
		goto IL_04a8;
		IL_04b6:
		throw new IndexOutOfRangeException();
		IL_04a8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04b6;
	}

	[IteratorStateMachine(typeof(_0024uB))]
	[Token(Token = "0x60009D6")]
	[Address(RVA = "0x1B21268", Offset = "0x1B1D268", Length = "0x6C")]
	private IEnumerator _0024aHQlUP()
	{
		// not recovered: Unmanaged memory load: [3CDB928]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60009D7")]
	[Address(RVA = "0x1B20A48", Offset = "0x1B1CA48", Length = "0x130")]
	private void _0024PLMAiI(float _1)
	{
		Renderer[] array = _0024BDlHkH;
		if (_0024BDlHkH == null)
		{
			goto IL_016d;
		}
		if (array.Length < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		object obj2 = array.Length & 0xFFFFFFFFL;
		object obj3 = _0024BDlHkH + 32;
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			bool flag2 = obj5 == null;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				obj5 = 1;
			}
			// not recovered: Unmanaged memory load: [v81 @ X25_v5+v83 @ X22_v6*8]
			if (!(UnityEngine.Object)0)
			{
				goto IL_0136;
			}
			// not recovered: Unmanaged memory load: [v81 @ X25_v5+v83 @ X22_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v81 @ X25_v5+v83 @ X22_v6*8]
				((Renderer)0).GetPropertyBlock(_0024SfUziu);
				if (_0024SfUziu != null)
				{
					_0024SfUziu.SetColor((string)obj, (Color)_1);
					// not recovered: Unmanaged memory load: [v81 @ X25_v5+v83 @ X22_v6*8]
					((Renderer)0).SetPropertyBlock(_0024SfUziu);
					goto IL_0136;
				}
			}
			goto IL_016d;
			IL_0136:
			obj2 = array.Length;
			obj4++;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
		}
		goto IL_017b;
		IL_016d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_017b;
		IL_017b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60009D8")]
	[Address(RVA = "0x1B212FC", Offset = "0x1B1D2FC", Length = "0x320")]
	public unsafe void _0024ozfznm(string _1, float _2, Vector3 _3, Quaternion _4, Vector3 _5, float _6, float _7, float _8, float _9, bool _10)
	{
		if (_10)
		{
			bool flag = (byte)(~(_0024tZgcUi ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				_0024VajFhv(null);
			}
			return;
		}
		bool flag2 = (byte)(~(_0024tZgcUi ? 1u : 0u)) != 0;
		double num = (double)_3;
		float num2 = _7;
		if (!flag2)
		{
			float time = Time.time;
			num2 = time - _0024wBnZet;
			if ((double)num2 < 4.0)
			{
				return;
			}
			_0024nYntJP();
			num = 4.0;
		}
		float num3 = default;
		_0024IfvPZG = num3;
		bool flag3 = _1 != _0024JmeRbj;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		object obj3 = 0;
		if (obj2 != null)
		{
			goto IL_01b6;
		}
		List<_0024JXDrMa> list = _0024teaOyG;
		if (_0024teaOyG == null)
		{
			goto IL_05a2;
		}
		// not recovered: Unmanaged memory load: [v328 @ X0_v24 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
		int index = (int)(-1);
		// not recovered: Unmanaged memory load: [v328 @ X0_v24 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
		double num4 = default;
		if ((nint)0 >= (nint)1)
		{
			_0024JXDrMa obj4 = _0024teaOyG[index];
			num2 = (float)num4 + -2f;
			bool flag5 = !(num2 > _2);
			obj3 = 0;
			num = num4;
			if (!flag5)
			{
				goto IL_01b6;
			}
		}
		goto IL_05d4;
		IL_05b0:
		throw new IndexOutOfRangeException();
		IL_05a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05b0;
		IL_05d4:
		List<_0024JXDrMa> list2 = _0024teaOyG;
		if (_0024teaOyG != null)
		{
			// not recovered: Unmanaged memory load: [v520 @ X0_v8 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			int index2 = (int)(-1);
			// not recovered: Unmanaged memory load: [v520 @ X0_v8 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			if ((nint)0 >= (nint)1)
			{
				_0024JXDrMa obj5 = _0024teaOyG[index2];
				if (!(num4 < (double)_2))
				{
					return;
				}
				list2 = _0024teaOyG;
				if (_0024teaOyG == null)
				{
					goto IL_05a2;
				}
			}
			// not recovered: Unmanaged memory load: [v520 @ X0_v8 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			List<_0024JXDrMa> list4;
			if ((nint)0 > (nint)0)
			{
				// not recovered: Unmanaged memory load: [v520 @ X0_v8 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
				int index3 = (int)(-1);
				_0024JXDrMa obj6 = list2[index3];
				List<_0024JXDrMa> list3 = _0024teaOyG;
				object obj8 = default;
				object obj7 = obj8 - _3;
				object obj10 = default;
				object obj11 = default;
				object obj9 = obj10 - obj11;
				object obj13 = default;
				object obj14 = default;
				object obj12 = obj13 - obj14;
				object obj15 = obj7 * obj7;
				object obj16 = obj9 * obj9;
				object obj17 = obj15 + obj16;
				object obj18 = obj12 * obj12;
				object obj19 = obj17 + obj18;
				bool flag6 = (nint)obj19 <= 1130430464;
				list4 = _0024teaOyG;
				if (!flag6)
				{
					if (_0024teaOyG == null)
					{
						goto IL_05a2;
					}
					// not recovered: Unmanaged memory load: [v454 @ X0_v12 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+1C]
					object obj20 = (nint)0 + (nint)1;
					_ = 0;
					list4 = _0024teaOyG;
				}
				_0024ihHDYM = _5;
				bool flag7 = list4 == null;
				object obj21 = !flag7;
				if (obj21 == null)
				{
					goto IL_05a2;
				}
			}
			else
			{
				_0024ihHDYM = _5;
				list4 = list2;
			}
			// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+10]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+1C]
			object obj23 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v466 @ X8_v10+18]
				bool flag8 = num5 < 0;
				object obj24 = !flag8;
				if (obj24 == null)
				{
					// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					object obj25 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v466 @ X8_v10+18]
					bool flag9 = num6 < 0;
					object obj26 = !flag9;
					if (obj26 != null)
					{
						goto IL_05b0;
					}
					// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					object obj27 = (nint)0 * (nint)44;
					// not recovered: Unmanaged memory load: [v456 @ X0_v9 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+10]
					object obj28 = 0 + obj27;
				}
				else
				{
					list4.AddWithResize((_0024JXDrMa)(&num4));
				}
				List<_0024JXDrMa> list5 = _0024teaOyG;
				if (_0024teaOyG != null)
				{
					// not recovered: Unmanaged memory load: [v205 @ X0_v10 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					if ((nint)0 >= (nint)25)
					{
						_0024teaOyG.RemoveAt(0);
					}
					return;
				}
			}
		}
		goto IL_05a2;
		IL_01b6:
		List<_0024JXDrMa> list6 = _0024teaOyG;
		if (_0024teaOyG == null)
		{
			goto IL_05a2;
		}
		object obj29 = this + 272;
		// not recovered: Unmanaged memory load: [v363 @ X8_v24 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+1C]
		object obj30 = (nint)0 + (nint)1;
		_ = 0;
		_0024JmeRbj = _1;
		// not recovered: Method not found @1833880
		float num7 = _2;
		// not recovered: Unmanaged memory load: [A1DB68]
		float num8 = num7 + 0f;
		_0024nWEqkP = num8;
		goto IL_05d4;
	}

	[Token(Token = "0x60009D9")]
	[Address(RVA = "0x1B2161C", Offset = "0x1B1D61C", Length = "0xC")]
	public void _0024TBOPSW(out float _1, out float _2, out float _3)
	{
		nint num = (nint)this;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<Vehicle>)+1C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<Vehicle>)+1C8]
		object obj2 = 0;
		// not recovered: Indirect jump: v2 @ X5_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60009DA")]
	[Address(RVA = "0x1B21628", Offset = "0x1B1D628", Length = "0x324")]
	private void _0024NBXgcl(float _1)
	{
		List<_0024JXDrMa> list = _0024teaOyG;
		bool flag = _0024teaOyG == null;
		float num = _1;
		IntPtr intPtr = default;
		int num2 = (int)(nint)intPtr;
		float num5;
		object obj2 = default;
		object obj3 = default;
		bool flag3 = default;
		bool flag4 = default;
		object obj4 = default;
		object obj5 = default;
		object obj6 = default;
		bool flag5 = default;
		object obj7 = default;
		bool flag6 = default;
		List<_0024JXDrMa> list2;
		float num12;
		object obj8 = default;
		object obj9 = default;
		float num14 = default;
		object obj10 = default;
		object obj11 = default;
		float num15 = default;
		float num16 = default;
		float num17 = default;
		float num18 = default;
		Quaternion quaternion = default;
		Vector3 vector = default;
		object obj12 = default;
		object obj13 = default;
		float num19 = default;
		float num21 = default;
		double num22 = default;
		float num23 = default;
		float num24 = default;
		float num25 = default;
		object obj14;
		float num26;
		bool flag11;
		bool flag12;
		object obj15;
		object obj16;
		object obj17;
		bool flag13;
		bool flag14;
		object obj18;
		float num27;
		object obj19;
		float num28;
		float num29;
		Quaternion quaternion3;
		Vector3 vector3;
		object obj20;
		float num30;
		object obj21;
		object obj22;
		double num31;
		float num32;
		float num33;
		NullReferenceException ex;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v22 @ X0_v1 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v22 @ X0_v1 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			num2 = (int)(-1);
			_0024JXDrMa obj = _0024teaOyG[num2];
			float num4 = default;
			float num3 = num4;
			// not recovered: Unmanaged memory load: [A1DB68]
			num5 = num3 + 0f;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.5);
			obj3 = !flag2;
			double num6 = (double)obj2 - 1.5;
			flag3 = num6 < 0.0;
			flag4 = num6 == 0.0;
			obj4 = obj2 ^ 1.5;
			obj5 = obj2 ^ num6;
			obj6 = obj4 & obj5;
			flag5 = (nint)obj6 < 0;
			obj7 = !flag4;
			flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.5);
			if (!flag6)
			{
				float num7 = num5 - _0024nWEqkP;
				float num8 = num7 + num7;
				bool flag7 = (double)num8 < -0.25;
				obj3 = !flag7;
				num6 = (double)num8 - -0.25;
				flag3 = (double)num8 < -0.25;
				flag4 = num6 == 0.0;
				obj4 = (double)num8 ^ -0.25;
				obj5 = (double)num8 ^ num6;
				obj6 = obj4 & obj5;
				flag5 = (nint)obj6 < 0;
				double num9 = -0.25;
				if (!flag3)
				{
					bool flag8 = (double)num8 < 0.25;
					obj3 = !flag8;
					num6 = (double)num8 - 0.25;
					flag3 = num6 < 0.0;
					flag4 = num6 == 0.0;
					obj4 = (double)num8 ^ 0.25;
					obj5 = (double)num8 ^ num6;
					obj6 = obj4 & obj5;
					flag5 = (nint)obj6 < 0;
					flag6 = !((double)num8 > 0.25);
					num9 = num8;
					if (!flag6)
					{
						num9 = 0.25;
					}
				}
				double num10 = num9 + 1.0;
				double num11 = num10 * (double)_1;
				num5 = _0024nWEqkP + (float)num11;
			}
			list2 = _0024teaOyG;
			_0024nWEqkP = num5;
			bool flag9 = _0024teaOyG == null;
			float num13 = default;
			num12 = num13;
			obj8 = obj9;
			num14 = num13;
			obj10 = obj11;
			num15 = num16;
			num17 = num18;
			Quaternion quaternion2 = default;
			quaternion = quaternion2;
			Vector3 vector2 = default;
			vector = vector2;
			obj12 = obj13;
			float num20 = default;
			num19 = num20;
			obj2 = obj11;
			num21 = (float)num6;
			num22 = 1.5;
			num = num5;
			num23 = num13;
			num24 = num4;
			num25 = _1;
			if (!flag9)
			{
				while (true)
				{
					// not recovered: Unmanaged memory load: [v377 @ X0_v3 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					bool flag10 = (nint)0 < (nint)3;
					obj14 = !flag10;
					// not recovered: Unmanaged memory load: [v377 @ X0_v3 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					num26 = 0f - 3f;
					flag11 = num26 < 0f;
					flag12 = num26 == 0f;
					// not recovered: Unmanaged memory load: [v377 @ X0_v3 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					obj15 = (nint)0 ^ (nint)3;
					// not recovered: Unmanaged memory load: [v377 @ X0_v3 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					obj16 = 0 ^ num26;
					obj17 = obj15 & obj16;
					flag13 = (nint)obj17 < 0;
					// not recovered: Unmanaged memory load: [v377 @ X0_v3 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
					flag14 = (nint)0 < (nint)3;
					obj18 = obj9;
					num27 = num13;
					obj19 = obj11;
					num28 = num16;
					num29 = num18;
					quaternion3 = quaternion2;
					vector3 = vector2;
					obj20 = obj13;
					num30 = num20;
					obj21 = obj11;
					obj22 = obj7;
					num31 = 1.5;
					num32 = num4;
					num33 = _1;
					if (flag14)
					{
						break;
					}
					_0024JXDrMa obj23 = list2[1];
					num23 = _0024nWEqkP;
					bool flag15 = num4 < _0024nWEqkP;
					obj3 = !flag15;
					num21 = num4 - _0024nWEqkP;
					flag3 = num21 < 0f;
					flag4 = num21 == 0f;
					obj4 = num4 ^ _0024nWEqkP;
					obj5 = num4 ^ num21;
					obj6 = obj4 & obj5;
					flag5 = (nint)obj6 < 0;
					object obj24 = !flag4;
					flag6 = (byte)(obj3 & obj24) != 0;
					obj8 = obj9;
					num14 = num13;
					obj10 = obj11;
					num15 = num16;
					num17 = num18;
					quaternion = quaternion2;
					vector = vector2;
					obj12 = obj13;
					num19 = num20;
					obj2 = obj11;
					num22 = 1.5;
					num = num4;
					num24 = num4;
					num25 = _1;
					num2 = 1;
					ex = (NullReferenceException)(object)_0024teaOyG;
					if (!flag6)
					{
						bool flag16 = _0024teaOyG == null;
						obj8 = obj9;
						num14 = num13;
						obj10 = obj11;
						num15 = num16;
						num17 = num18;
						quaternion = quaternion2;
						vector = vector2;
						obj12 = obj13;
						num19 = num20;
						obj2 = obj11;
						num22 = 1.5;
						num = num4;
						num24 = num4;
						num25 = _1;
						num2 = 1;
						if (!flag16)
						{
							_0024teaOyG.RemoveAt(0);
							list2 = _0024teaOyG;
							bool flag17 = _0024teaOyG == null;
							object obj25 = !flag17;
							num5 = num4;
							num12 = _0024nWEqkP;
							obj8 = obj9;
							num14 = num13;
							obj10 = obj11;
							num15 = num16;
							num17 = num18;
							quaternion = quaternion2;
							vector = vector2;
							obj12 = obj13;
							num19 = num20;
							obj2 = obj11;
							num22 = 1.5;
							num = num4;
							num24 = num4;
							num25 = _1;
							num2 = 0;
							if (obj25 != null)
							{
								continue;
							}
						}
						goto IL_06f7;
					}
					goto IL_0705;
				}
				goto IL_07f2;
			}
		}
		goto IL_06f7;
		IL_06f7:
		ex = new NullReferenceException();
		goto IL_0705;
		IL_0705:
		bool flag18 = ex == null;
		obj18 = obj8;
		num27 = num14;
		obj19 = obj10;
		num28 = num15;
		num29 = num17;
		quaternion3 = quaternion;
		vector3 = vector;
		obj20 = obj12;
		num30 = num19;
		obj21 = obj2;
		obj22 = obj7;
		flag14 = flag6;
		flag13 = flag5;
		obj17 = obj6;
		obj16 = obj5;
		obj15 = obj4;
		flag12 = flag4;
		flag11 = flag3;
		num26 = num21;
		obj14 = obj3;
		num31 = num22;
		num5 = num;
		num12 = num23;
		num32 = num24;
		num33 = num25;
		list2 = (List<_0024JXDrMa>)(object)ex;
		if (flag18)
		{
			goto IL_06f7;
		}
		goto IL_07f2;
		IL_07f2:
		_0024JXDrMa obj26 = list2[0];
		List<_0024JXDrMa> list3 = _0024teaOyG;
		bool flag19 = _0024teaOyG == null;
		obj8 = obj18;
		num14 = num27;
		obj10 = obj19;
		num15 = num28;
		num17 = num29;
		quaternion = quaternion3;
		vector = vector3;
		obj12 = obj20;
		num19 = num30;
		obj2 = obj21;
		obj7 = obj22;
		flag6 = flag14;
		flag5 = flag13;
		obj6 = obj17;
		obj5 = obj16;
		obj4 = obj15;
		flag4 = flag12;
		flag3 = flag11;
		num21 = num26;
		obj3 = obj14;
		num22 = num31;
		num = num5;
		num23 = num12;
		num24 = num32;
		num25 = num33;
		num2 = 0;
		if (!flag19)
		{
			// not recovered: Unmanaged memory load: [v218 @ X0_v5 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			bool flag20 = (nint)0 < (nint)2;
			float num34 = num18;
			float num35 = num16;
			object obj27 = obj13;
			object obj28 = obj9;
			Quaternion quaternion5 = default;
			Quaternion quaternion4 = quaternion5;
			object obj29 = obj11;
			object obj30 = 0;
			Quaternion a = quaternion5;
			if (!flag20)
			{
				_0024JXDrMa obj31 = _0024teaOyG[1];
				num34 = num18;
				num35 = num16;
				obj27 = obj13;
				obj28 = obj9;
				Quaternion quaternion6 = default;
				quaternion4 = quaternion6;
				obj29 = obj11;
				obj30 = 0;
				a = quaternion6;
			}
			object obj37 = default;
			if (_0024nWEqkP < num32)
			{
				object obj32 = quaternion4 - quaternion5;
				float num36 = _0024nWEqkP - (float)quaternion5;
				object obj33 = obj32;
				// not recovered: Unmanaged memory load: [A1DFD4]
				if ((nint)obj33 < 0)
				{
					// not recovered: Unmanaged memory load: [A1DFD4]
					obj32 = 0;
				}
				float num37 = num36 / (float)obj32;
				bool flag21 = num37 < 0f;
				float num38 = 0f;
				if (!flag21)
				{
					bool flag22 = (double)num37 > 1.0;
					num38 = 1f;
					if (!flag22)
					{
						num38 = num37;
					}
				}
				object obj34 = obj28 - obj9;
				object obj35 = obj29 - obj11;
				object obj36 = obj34 * obj37;
				float num39 = (float)obj35 * num38;
				Vector3 vector4 = (Vector3)(obj9 + obj36);
				Quaternion b = default;
				Quaternion quaternion7 = Quaternion.Internal_Slerp(in a, in b, num38);
				_0024iydBtf(vector4, (Quaternion)num38, num33);
				float num40 = num34 - num18;
				nint num41 = (nint)this;
				float num42 = num38 - 1f;
				bool flag23 = num42 < 0f;
				bool flag24 = num42 == 0f;
				object obj38 = (double)num38 ^ 1.0;
				object obj39 = num38 ^ num42;
				object obj40 = obj38 & obj39;
				bool flag25 = (nint)obj40 < 0;
				// not recovered: Unmanaged memory load: [v587 @ X8_v10 (Il2CppClass<Vehicle>)+1D0]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v587 @ X8_v10 (Il2CppClass<Vehicle>)+1D8]
				object obj42 = 0;
				bool flag26 = flag23 == flag25;
				object obj43 = !flag24;
				object obj44 = flag26 & obj43;
				object obj45 = ~obj44;
				if (obj45 == null)
				{
					num38 = 1f;
				}
				float num43 = num35 - num16;
				object obj46 = obj27 - obj13;
				float num44 = num40 * num38;
				float num45 = num43 * num38;
				Quaternion quaternion8 = (Quaternion)(obj46 * num38);
				float num46 = num18 + num44;
				float num47 = num16 + num45;
				object obj47 = obj13 + quaternion8;
				float num48 = num39;
				float num49 = num37;
				Vector3 vector5 = vector4;
				float num50 = num33;
				obj30 = 0;
			}
			else
			{
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				object obj48 = _0024ihHDYM * obj37;
				Vector3 _2 = (Vector3)(obj18 + obj48);
				_0024iydBtf(_2, quaternion3, num33);
				nint num51 = (nint)this;
				// not recovered: Unmanaged memory load: [v542 @ X8_v8 (Il2CppClass<Vehicle>)+1D0]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v542 @ X8_v8 (Il2CppClass<Vehicle>)+1D8]
				object obj42 = 0;
				float num48 = num30;
				float num49 = num27;
				Vector3 vector5 = vector3;
				float num50 = num33;
				object obj47 = obj20;
				Quaternion quaternion8 = quaternion3;
				float num46 = num29;
				float num47 = num28;
			}
			// not recovered: Indirect call: v238 @ X9_v2 (should have been resolved before IL gen)
			return;
		}
		goto IL_06f7;
	}

	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x1B2194C", Offset = "0x1B1D94C", Length = "0x1B0")]
	private void _0024iydBtf(Vector3 _1, Quaternion _2, float _3)
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		object obj = _1 - _1;
		object obj3 = default;
		object obj2 = obj3 - obj3;
		object obj5 = default;
		object obj4 = obj5 - obj5;
		object obj6 = obj * obj;
		object obj7 = obj2 * obj2;
		object obj8 = obj6 + obj7;
		object obj9 = obj4 * obj4;
		object obj10 = obj9 + obj8;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)25.0);
		Vector3 position2 = _1;
		Quaternion rotation = _2;
		if (!flag)
		{
			float num = _3 * -24f;
			// not recovered: Method not found @3AE3DA0
			Transform transform2 = base.transform;
			double num2 = 1.0 - (double)num;
			Vector3 position3 = transform2.position;
			bool flag2 = num2 < 0.0;
			double num3 = 0.0;
			if (!flag2)
			{
				bool flag3 = !(num2 > 1.0);
				num3 = num2;
				if (!flag3)
				{
					num3 = 1.0;
				}
			}
			Transform transform3 = base.transform;
			double num4 = (double)_1 - 1.0;
			double num5 = num4 * num3;
			position2 = (Vector3)(1.0 + num5);
			Quaternion rotation2 = transform3.rotation;
			Quaternion a = default;
			Quaternion b = default;
			Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, (float)num2);
			rotation = (Quaternion)num2;
		}
		Transform transform4 = base.transform;
		transform4.SetPositionAndRotation(position2, rotation);
	}

	[Token(Token = "0x60009DC")]
	[Address(RVA = "0x1B21AFC", Offset = "0x1B1DAFC", Length = "0x460")]
	public void _0024WnHxMn(float _1, bool _2, bool _3, bool _4)
	{
		if (~(_0024tZgcUi ? 1u : 0u) == 0)
		{
			float num = wreckTime;
			if (wreckTime > 0f)
			{
				if (looks.activeSelf)
				{
					float time = Time.time;
					float num2 = time - _0024wBnZet;
					num = wreckTime;
					if (num2 > wreckTime)
					{
						looks.SetActive(value: false);
						_0024bmFZlz(_1: false);
						goto IL_0607;
					}
				}
				else
				{
					num = wreckTime;
				}
			}
			if (num > 0f && looks.activeSelf)
			{
				_0024gUcrKj(_1);
			}
			goto IL_0607;
		}
		int num3;
		float num4;
		if (_4)
		{
			bool flag = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
			object obj = !flag;
			bool flag2 = _3;
			num3 = (_2 ? 1 : 0);
			num4 = _1;
			if (obj != null)
			{
				goto IL_032a;
			}
			float num5 = _0024qGHxNH.volume;
			float num6 = engineVolume;
			// not recovered: Unmanaged memory load: [A1DC98]
			float num7 = num6 * 0f;
			float num8 = num5 - num7;
			bool flag3 = num8 < 0f;
			bool flag4 = num8 == 0f;
			object obj2 = num5 ^ num7;
			object obj3 = num5 ^ num8;
			object obj4 = obj2 & obj3;
			bool flag5 = (nint)obj4 < 0;
			bool flag6 = flag3 == flag5;
			object obj5 = !flag4;
			object obj6 = flag6 & obj5;
			object obj7 = ~obj6;
			if (obj7 != null)
			{
				num5 = num7;
			}
			_0024qGHxNH.volume = num5;
			bool flag7 = startClip;
			bool flag8 = !flag7;
			flag2 = _3;
			if (!flag8)
			{
				_0024qGHxNH.PlayOneShot(startClip, 1f);
				flag2 = false;
			}
			// not recovered: Unmanaged memory load: [A1DF48]
			num4 = 0f;
			num3 = 5;
		}
		else
		{
			bool flag9 = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
			bool flag2 = _3;
			num3 = (_2 ? 1 : 0);
			num4 = _1;
			if (flag9)
			{
				goto IL_032a;
			}
			bool flag10 = stopClip;
			bool flag11 = !flag10;
			flag2 = _3;
			if (!flag11)
			{
				AudioSource audioSource = _0024qGHxNH;
				AudioClip clip = stopClip;
				// not recovered: Unmanaged memory load: [A1D960]
				audioSource.PlayOneShot(clip, 0f);
				flag2 = false;
			}
			num3 = 2;
			num4 = 0.5f;
		}
		_0024uaUlGp(num3, num4);
		goto IL_032a;
		IL_032a:
		_0024oyPBkb = _4;
		if (_2)
		{
			List<_0024JXDrMa> list = _0024teaOyG;
			// not recovered: Unmanaged memory load: [v218 @ X8_v22 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+18]
			if ((nint)0 >= (nint)1)
			{
				object obj8 = this + 272;
				// not recovered: Unmanaged memory load: [v218 @ X8_v22 (System.Collections.Generic.List`1<Vehicle+$JXDrMa>)+1C]
				object obj9 = (nint)0 + (nint)1;
				_ = 0;
				_0024JmeRbj = null;
				// not recovered: Method not found @1833880
				nint num9 = (nint)this;
				// not recovered: Indirect call: [v512 @ X8_v25 (Il2CppClass<Vehicle>)+190] (should have been resolved before IL gen)
			}
			nint num10 = (nint)this;
			// not recovered: Unmanaged memory load: [v487 @ X8_v24 (Il2CppClass<Vehicle>)+1A8]
			bool flag2 = false;
			// not recovered: Indirect call: [v487 @ X8_v24 (Il2CppClass<Vehicle>)+1A0] (should have been resolved before IL gen)
		}
		else
		{
			_0024NBXgcl(_1);
		}
		nint num11 = (nint)this;
		// not recovered: Indirect call: [v219 @ X8_v11 (Il2CppClass<Vehicle>)+1B0] (should have been resolved before IL gen)
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num12 = (nint)this;
		_0024QCYOQQ = (Vector3)_1;
		// not recovered: Unmanaged memory load: [A1DC98]
		_ = 0;
		// not recovered: Indirect call: [v542 @ X8_v12 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
		object obj11 = default;
		object obj10 = obj11 & 1;
		bool flag12 = obj10 == null;
		object obj12 = !flag12;
		if (obj12 == null)
		{
			float num13 = maxHealth;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num14 = num13 * 0f;
			if (!(_0024IfvPZG < num14))
			{
				return;
			}
		}
		float time2 = Time.time;
		if (!(time2 < _0024OfgqXx))
		{
			float time3 = Time.time;
			nint num15 = (nint)this;
			// not recovered: Indirect call: [v576 @ X8_v14 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
			object obj14 = default;
			object obj13 = obj14 & 1;
			bool flag13 = obj13 == null;
			// not recovered: Unmanaged memory load: [A1DD3C]
			object obj15 = 0;
			nint num16 = (nint)this;
			object obj16 = !flag13;
			object obj17 = ~obj16;
			if (obj17 == null)
			{
				// not recovered: Unmanaged memory load: [A1DCDC]
				obj15 = 0;
			}
			float num17 = (_0024OfgqXx = time3 + (float)obj15);
			// not recovered: Indirect call: [v591 @ X8_v16 (Il2CppClass<Vehicle>)+410] (should have been resolved before IL gen)
			nint num18 = (nint)this;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj18 = 0;
			object obj19 = obj18;
			// not recovered: Unmanaged memory load: [v611 @ X9_v11+98]
			object obj20 = 0;
			// not recovered: Indirect call: [v603 @ X8_v17 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
			nint num19 = (nint)this;
			object obj22 = default;
			object obj21 = obj22 & 1;
			bool flag14 = obj21 == null;
			object obj23 = !flag14;
			object obj24 = ~obj23;
			int _5 = ((obj24 != null) ? 2 : (2 + 1));
			// not recovered: Indirect call: [v617 @ X8_v18 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
			object obj26 = default;
			object obj25 = obj26 & 1;
			bool flag15 = obj25 == null;
			object obj27 = !flag15;
			object obj28 = ~obj27;
			double num20;
			if (obj28 == null)
			{
				// not recovered: Unmanaged memory load: [A1D790]
				num20 = 0.0;
			}
			else
			{
				num20 = 0.5;
			}
			// not recovered: Unmanaged memory load: [v612 @ X9_v12+18]
			GunFX._0024WUTaxL((Vector3)num17, (Vector3)0, _5, (float)num20);
		}
		return;
		IL_0607:
		if (_2)
		{
			float time4 = Time.time;
			float num21 = time4 - _0024wBnZet;
			if (num21 > respawnTime)
			{
				_0024nYntJP();
			}
		}
	}

	[Token(Token = "0x60009DD")]
	[Address(RVA = "0x1B21F5C", Offset = "0x1B1DF5C", Length = "0x204")]
	private void _0024gUcrKj(float _1)
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v216 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v217 @ X8_v5+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v217 @ X8_v5+24]
		if (_0024EntUVk((Vector3)num, (Vector3)0, 200f, out var _))
		{
			// not recovered: Unmanaged memory load: [A1DE4C]
			object obj5 = default;
			object obj4 = obj5 + 0;
			object obj6 = default;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				// not recovered: Unmanaged memory load: [A1DBBC]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [A1D730]
				object obj7 = num2 * 0;
				float num3 = (_0024alOvTi = (float)obj7 + _0024alOvTi);
				Transform transform2 = base.transform;
				float num4 = num3 * _1;
				float num5 = (float)obj6 - num4;
				float num6 = (float)obj5 - num5;
				bool flag = num6 < 0f;
				bool flag2 = num6 == 0f;
				object obj8 = obj5 ^ num5;
				object obj9 = obj5 ^ num6;
				object obj10 = obj8 & obj9;
				bool flag3 = (nint)obj10 < 0;
				bool flag4 = flag == flag3;
				object obj11 = !flag2;
				object obj12 = flag4 & obj11;
				object obj13 = ~obj12;
				if (obj13 == null)
				{
				}
				transform2.position = (Vector3)0;
			}
		}
		float time = Time.time;
		if (!(time < _0024OfgqXx))
		{
			float time2 = Time.time;
			float num7 = time2;
			// not recovered: Unmanaged memory load: [A1DB10]
			float num8 = num7 + 0f;
			_0024OfgqXx = num8;
			Transform transform3 = base.transform;
			Vector3 vector = transform3.TransformPoint((Vector3)hull);
			object obj14 = obj;
			// not recovered: Unmanaged memory load: [v279 @ X8_v9+98]
			object obj15 = 0;
			Bounds _3 = hull;
			// not recovered: Unmanaged memory load: [v285 @ X8_v10+18]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [A1D790]
			GunFX._0024WUTaxL((Vector3)_3, (Vector3)num9, 2, 0f);
		}
	}

	[Token(Token = "0x60009DE")]
	[Address(RVA = "0x1B1B948", Offset = "0x1B17948", Length = "0x1C4")]
	protected void _0024uaUlGp(int _1, float _2)
	{
		if (pipes == null || !_0024mktgnT(40f))
		{
			return;
		}
		Transform[] array = pipes;
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			bool flag2 = obj5 == null;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				obj5 = 1;
			}
			// not recovered: Unmanaged memory load: [v123 @ X28_v4+v312 @ X23_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v123 @ X28_v4+v312 @ X23_v5*8]
				Vector3 position = ((Transform)0).position;
				// not recovered: Unmanaged memory load: [v123 @ X28_v4+v312 @ X23_v5*8]
				Vector3 forward = ((Transform)0).forward;
				bool flag3 = obj4 == null;
				object obj8 = !flag3;
				if (obj8 == null)
				{
					obj4 = 1;
				}
				Vector3 _3 = _0024ihHDYM;
				// not recovered: Unmanaged memory load: [this @ X0 (Vehicle)+E4]
				GunFX._0024jIwiED((Vector3)1109393408, (Vector3)1109393408, _3, _1, 0f);
			}
			obj = array.Length;
			obj3++;
			if ((nint)obj3 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60009DF")]
	[Address(RVA = "0x1B16F88", Offset = "0x1B12F88", Length = "0x100")]
	protected bool _0024mktgnT(float _1)
	{
		Camera main = Camera.main;
		if ((bool)main)
		{
			if ((object)main != null)
			{
				Transform transform = main.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					if ((object)this != null)
					{
						Transform transform2 = base.transform;
						if ((object)transform2 != null)
						{
							Vector3 position2 = transform2.position;
							float num = _1 - _1;
							object obj2 = default;
							object obj = obj2 - obj2;
							object obj4 = default;
							object obj3 = obj4 - obj4;
							float num2 = num * num;
							object obj5 = obj * obj;
							float num3 = num2 + (float)obj5;
							object obj6 = obj3 * obj3;
							float num4 = (float)obj6 + num3;
							float num5 = _1 * _1;
							float num6 = num4 - num5;
							return num6 < 0f;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x60009E0")]
	[Address(RVA = "0x1B1A1D8", Offset = "0x1B161D8", Length = "0x108")]
	protected bool _0024EntUVk(Vector3 _1, Vector3 _2, float _3, out RaycastHit _4)
	{
		// not recovered: Unmanaged memory load: [3CDB750]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X0_v3+98]
		object results = 0;
		int _5 = Physics.RaycastNonAlloc(_1, _2, (RaycastHit[])results, _3, 1, QueryTriggerInteraction.Ignore);
		return _0024GtdcWU(_5, out _4);
	}

	[Token(Token = "0x60009E1")]
	[Address(RVA = "0x1B1A344", Offset = "0x1B16344", Length = "0x18C")]
	protected unsafe bool _0024GtdcWU(int _1, out RaycastHit _2)
	{
		_ = 0;
		_2.m_UV = (Vector2)0;
		_2.m_Point = (Vector3)0;
		if (_1 >= 1)
		{
			// not recovered: Unmanaged memory load: [3CDB750]
			object obj = 0;
			object obj2 = 60;
			object obj3 = 0;
			object obj4 = 2139095039;
			object obj5 = 0;
			while (true)
			{
				object obj6 = obj;
				bool flag = obj3 == null;
				object obj7 = !flag;
				if (obj7 == null)
				{
					obj3 = 1;
				}
				// not recovered: Unmanaged memory load: [v172 @ X0_v20+98]
				object obj8 = 0;
				object obj9 = obj8;
				if (obj8 == null)
				{
					goto IL_02b9;
				}
				object obj10 = obj5;
				// not recovered: Unmanaged memory load: [v176 @ X8_v8+18]
				bool flag2 = (nint)obj10 < 0;
				object obj11 = !flag2;
				if (obj11 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v176 @ X8_v8+v102 @ X26_v4]
				if (0 < (nint)obj4)
				{
					// not recovered: Unmanaged memory load: [v176 @ X8_v8+v102 @ X26_v4]
					bool flag3 = (nint)0 < (nint)0;
					object obj12 = !flag3;
					// not recovered: Unmanaged memory load: [v176 @ X8_v8+v102 @ X26_v4]
					bool flag4 = (nint)0 == 0;
					object obj13 = ~obj12;
					object obj14 = obj13 | flag4;
					if (obj14 == null)
					{
						object obj15 = obj8 + obj2;
						RaycastHit raycastHit = (RaycastHit)(obj15 - 28);
						Collider collider = ((RaycastHit*)raycastHit)->collider;
						if ((object)collider != null)
						{
							Transform transform = collider.transform;
							if ((object)this != null)
							{
								Transform parent = base.transform;
								if ((object)transform != null)
								{
									bool flag5 = transform.IsChildOf(parent);
									bool flag6 = !flag5;
									object obj16 = !flag6;
									if (obj16 == null)
									{
										object obj17 = obj;
										// not recovered: Unmanaged memory load: [v323 @ X8_v14+98]
										object obj18 = 0;
										object obj19 = obj18;
										if (obj18 == null)
										{
											goto IL_02b9;
										}
										object obj20 = obj5;
										// not recovered: Unmanaged memory load: [v275 @ X8_v16+18]
										bool flag7 = (nint)obj20 < 0;
										object obj21 = !flag7;
										if (obj21 != null)
										{
											break;
										}
										object obj22 = obj18 + obj2;
										obj4 = obj22;
										// not recovered: Unmanaged memory load: [v315 @ X8_v17-C]
										_ = 0;
										// not recovered: Unmanaged memory load: [v315 @ X8_v17+4]
										_2.m_UV = (Vector2)0;
										// not recovered: Unmanaged memory load: [v315 @ X8_v17-1C]
										_2.m_Point = (Vector3)0;
									}
									goto IL_0357;
								}
							}
						}
						goto IL_02b9;
					}
				}
				goto IL_0357;
				IL_02b9:
				NullReferenceException ex = new NullReferenceException();
				break;
				IL_0357:
				obj5++;
				obj2 += 48;
				if (_1 == (nint)obj5)
				{
					object obj23 = obj4 - 2139095039;
					return (nint)obj23 < 0;
				}
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (byte)(int)ex2 != 0;
		}
		return false;
	}

	[Token(Token = "0x60009E2")]
	[Address(RVA = "0x1B1BB0C", Offset = "0x1B17B0C", Length = "0x1DC")]
	protected void _0024iuNxbH(float _1, float _2, float _3)
	{
		float pitch = _0024qGHxNH.pitch;
		float num = _3 * -5f;
		// not recovered: Method not found @3AE3DA0
		double num2 = 1.0 - (double)num;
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
		float num4 = _1 - pitch;
		float num5 = num4 * (float)num3;
		float pitch2 = pitch + num5;
		_0024qGHxNH.pitch = pitch2;
		float volume = _0024qGHxNH.volume;
		float num6 = engineVolume * _2;
		float num7 = _3;
		// not recovered: Unmanaged memory load: [A1D960]
		float num8 = num7 * 0f;
		float num9 = _3;
		// not recovered: Unmanaged memory load: [A1D960]
		float num10 = num9 * 0f;
		float num11 = 0f - num10;
		float num12 = num6 - volume;
		bool flag3 = num12 < 0f;
		object obj = num12 ^ num12;
		object obj2 = num12 & obj;
		bool flag4 = (nint)obj2 < 0;
		bool flag5 = flag3 == flag4;
		object obj3 = !flag5;
		object obj4 = ~obj3;
		float num13 = ((obj4 != null) ? num8 : num11);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float volume2 = volume + num13;
		bool flag6 = num11 < num8;
		object obj5 = !flag6;
		float num14 = num11 - num8;
		bool flag7 = num14 == 0f;
		object obj6 = !flag7;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		if (obj8 != null)
		{
			volume2 = num6;
		}
		_0024qGHxNH.volume = volume2;
		float volume3 = _0024qGHxNH.volume;
		// not recovered: Unmanaged memory load: [A1E020]
		if (volume3 > 0f)
		{
			bool isPlaying = _0024qGHxNH.isPlaying;
			bool flag8 = !isPlaying;
			object obj9 = !flag8;
			if (obj9 == null)
			{
				AudioClip clip = _0024qGHxNH.clip;
				if ((bool)clip)
				{
					_0024qGHxNH.Play();
				}
			}
		}
		else if (_0024qGHxNH.isPlaying && ~(_0024oyPBkb ? 1u : 0u) != 0)
		{
			_0024qGHxNH.Stop();
		}
	}

	[Token(Token = "0x60009E3")]
	[Address(RVA = "0x1B1CB7C", Offset = "0x1B18B7C", Length = "0xD4")]
	protected Vehicle()
	{
		// not recovered: Unmanaged memory load: [3CDB8A8]
		object obj = 0;
		blastSize = 1f;
		engineNear = 3f;
		// not recovered: Unmanaged memory load: [A1CB40]
		maxHealth = 0f;
		blastTaken = 4.5f;
		// not recovered: Unmanaged memory load: [A1CFA0]
		respawnTime = 0f;
		wreckTime = 10f;
		// not recovered: Unmanaged memory load: [A1C7B8]
		engineVolume = 0f;
		signPeriod = 14f;
		List<_0024JXDrMa> list = new List<_0024JXDrMa>();
		object obj2 = this + 256;
		_0024teaOyG = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60009E4")]
	[Address(RVA = "0x1B22160", Offset = "0x1B1E160", Length = "0x74")]
	static Vehicle()
	{
		// not recovered: Unmanaged memory load: [3CD55E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB750]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		object obj5 = default;
		obj4 = obj5;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
	}
}
