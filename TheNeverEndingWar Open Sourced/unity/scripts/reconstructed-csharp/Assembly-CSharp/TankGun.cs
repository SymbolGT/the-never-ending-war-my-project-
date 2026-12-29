using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000149")]
public class TankGun : MountedGun
{
	[Token(Token = "0x4000BE3")]
	[FieldOffset(Offset = "0x130")]
	public Transform breech;

	[Token(Token = "0x4000BE4")]
	[FieldOffset(Offset = "0x138")]
	public Transform turnLever;

	[Token(Token = "0x4000BE5")]
	[FieldOffset(Offset = "0x140")]
	public Transform raiseLever;

	[Token(Token = "0x4000BE6")]
	[FieldOffset(Offset = "0x148")]
	public float traverseRate;

	[Token(Token = "0x4000BE7")]
	[FieldOffset(Offset = "0x14C")]
	public float raiseRate;

	[Token(Token = "0x4000BE8")]
	[FieldOffset(Offset = "0x150")]
	public float handTravel;

	[Token(Token = "0x4000BE9")]
	[FieldOffset(Offset = "0x154")]
	public float rearClear;

	[Token(Token = "0x4000BEA")]
	[FieldOffset(Offset = "0x158")]
	public float rearArc;

	[Token(Token = "0x4000BEB")]
	[FieldOffset(Offset = "0x15C")]
	public float shellSpeed;

	[Token(Token = "0x4000BEC")]
	[FieldOffset(Offset = "0x160")]
	public AudioClip loadClip;

	[Token(Token = "0x4000BED")]
	[FieldOffset(Offset = "0x168")]
	public AudioClip openClip;

	[Token(Token = "0x4000BEE")]
	[FieldOffset(Offset = "0x170")]
	public AudioClip caseClip;

	[Token(Token = "0x4000BEF")]
	[FieldOffset(Offset = "0x178")]
	public AudioClip motorClip;

	[Token(Token = "0x4000BF0")]
	[FieldOffset(Offset = "0x180")]
	public Transform block;

	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x188")]
	public Vector3 blockOpen;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x198")]
	public Transform ramShell;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x1A0")]
	public Transform chamber;

	[Token(Token = "0x4000BF4")]
	[FieldOffset(Offset = "0x1A8")]
	public float ramTime;

	[Token(Token = "0x4000BF5")]
	[FieldOffset(Offset = "0x1AC")]
	public float seatDepth;

	[Token(Token = "0x4000BF6")]
	[FieldOffset(Offset = "0x1B0")]
	public float pushDepth;

	[Token(Token = "0x4000BF7")]
	[FieldOffset(Offset = "0x1B8")]
	public Transform lever;

	[Token(Token = "0x4000BF8")]
	[FieldOffset(Offset = "0x1C0")]
	public Transform leverGrip;

	[Token(Token = "0x4000BF9")]
	[FieldOffset(Offset = "0x1C8")]
	public Transform gunnerLever;

	[Token(Token = "0x4000BFA")]
	[FieldOffset(Offset = "0x1D0")]
	public Transform gunnerGrip;

	[Token(Token = "0x4000BFB")]
	[FieldOffset(Offset = "0x1D8")]
	public float leverSwing;

	[Token(Token = "0x4000BFC")]
	[FieldOffset(Offset = "0x1E0")]
	public AudioClip roundClip;

	[CompilerGenerated]
	[Token(Token = "0x4000BFD")]
	[FieldOffset(Offset = "0x1E8")]
	private bool _0024qoQPRs;

	[CompilerGenerated]
	[Token(Token = "0x4000BFE")]
	[FieldOffset(Offset = "0x1E9")]
	private bool _0024IxJWDj;

	[CompilerGenerated]
	[Token(Token = "0x4000BFF")]
	[FieldOffset(Offset = "0x1EA")]
	private bool _0024thUcsg;

	[CompilerGenerated]
	[Token(Token = "0x4000C00")]
	[FieldOffset(Offset = "0x1EB")]
	private bool _0024FsKruJ;

	[Token(Token = "0x4000C01")]
	[FieldOffset(Offset = "0x1EC")]
	private float _0024GVTkUN;

	[Token(Token = "0x4000C02")]
	[FieldOffset(Offset = "0x1F0")]
	private float _0024oOjgzw;

	[Token(Token = "0x4000C03")]
	[FieldOffset(Offset = "0x1F4")]
	private float _0024ClrCkx;

	[Token(Token = "0x4000C04")]
	[FieldOffset(Offset = "0x1F8")]
	private float _0024tGstRI;

	[Token(Token = "0x4000C05")]
	[FieldOffset(Offset = "0x1FC")]
	private float _0024fJFhLV;

	[Token(Token = "0x4000C06")]
	[FieldOffset(Offset = "0x200")]
	private float _0024XHsUHI;

	[Token(Token = "0x4000C07")]
	[FieldOffset(Offset = "0x204")]
	private bool _0024RENMhy;

	[Token(Token = "0x4000C08")]
	[FieldOffset(Offset = "0x208")]
	private float _0024Svtduj;

	[Token(Token = "0x4000C09")]
	[FieldOffset(Offset = "0x20C")]
	private float _0024zkvDUh;

	[Token(Token = "0x4000C0A")]
	[FieldOffset(Offset = "0x210")]
	private Quaternion _0024EgWKnL;

	[Token(Token = "0x4000C0B")]
	[FieldOffset(Offset = "0x220")]
	private AudioSource _0024syyHkv;

	[Token(Token = "0x4000C0C")]
	[FieldOffset(Offset = "0x228")]
	private float _0024aNJxkG;

	[Token(Token = "0x4000C0D")]
	[FieldOffset(Offset = "0x230")]
	private readonly int[] _0024NlszqV;

	[Token(Token = "0x4000C0E")]
	[FieldOffset(Offset = "0x238")]
	private readonly float[] _0024edIQoM;

	[Token(Token = "0x4000C0F")]
	[FieldOffset(Offset = "0x240")]
	private readonly bool[] _0024qDeAnj;

	[Token(Token = "0x4000C10")]
	[FieldOffset(Offset = "0x248")]
	private Vector2 _0024lCuvGk;

	[Token(Token = "0x4000C11")]
	[FieldOffset(Offset = "0x250")]
	private float _0024uIxfTj;

	[Token(Token = "0x4000C12")]
	[FieldOffset(Offset = "0x254")]
	private Quaternion _0024zeOwDK;

	[Token(Token = "0x4000C13")]
	[FieldOffset(Offset = "0x264")]
	private Quaternion _0024WCBFTU;

	[Token(Token = "0x4000C14")]
	[FieldOffset(Offset = "0x274")]
	private Vector3 _0024zfnLes;

	[Token(Token = "0x4000C15")]
	[FieldOffset(Offset = "0x280")]
	private Quaternion _0024fRtqva;

	[Token(Token = "0x4000C16")]
	[FieldOffset(Offset = "0x290")]
	private Quaternion _0024CYOLOL;

	[Token(Token = "0x4000C17")]
	[FieldOffset(Offset = "0x2A0")]
	private AudioSource _0024VVNSuW;

	[Token(Token = "0x4000C18")]
	[FieldOffset(Offset = "0x2A8")]
	private AudioSource _0024niVZBV;

	[Token(Token = "0x4000C19")]
	[FieldOffset(Offset = "0x2B0")]
	private Vector3 _0024MjhpUv;

	[Token(Token = "0x4000C1A")]
	[FieldOffset(Offset = "0x2BC")]
	private float _0024xLFfVg;

	[Token(Token = "0x4000C1B")]
	[FieldOffset(Offset = "0x2C0")]
	private float _0024TLdIjn;

	[Token(Token = "0x4000C1C")]
	[FieldOffset(Offset = "0x2C4")]
	private float _0024QoDvjy;

	[Token(Token = "0x4000C1D")]
	[FieldOffset(Offset = "0x2C8")]
	private float _0024EUIONA;

	[Token(Token = "0x4000C1E")]
	[FieldOffset(Offset = "0x2CC")]
	private float _0024ljeLul;

	[Token(Token = "0x4000C1F")]
	[FieldOffset(Offset = "0x2D0")]
	private Tank _0024TccMyN;

	[Token(Token = "0x17000132")]
	public new bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x1B1CCD8", Offset = "0x1B18CD8", Length = "0x8")]
		get
		{
			return _0024qoQPRs;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x1B1CCE0", Offset = "0x1B18CE0", Length = "0x8")]
		private set
		{
			_0024qoQPRs = value;
		}
	}

	[Token(Token = "0x17000133")]
	public new bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x1B1CCE8", Offset = "0x1B18CE8", Length = "0x8")]
		get
		{
			return _0024IxJWDj;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x1B1CCF0", Offset = "0x1B18CF0", Length = "0x8")]
		private set
		{
			_0024IxJWDj = value;
		}
	}

	[Token(Token = "0x17000134")]
	public new bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x1B1CCF8", Offset = "0x1B18CF8", Length = "0x8")]
		get
		{
			return _0024thUcsg;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x1B1CD00", Offset = "0x1B18D00", Length = "0x8")]
		private set
		{
			_0024thUcsg = value;
		}
	}

	[Token(Token = "0x17000135")]
	public new bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x1B1CD08", Offset = "0x1B18D08", Length = "0x8")]
		get
		{
			return _0024FsKruJ;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x1B1CD10", Offset = "0x1B18D10", Length = "0x8")]
		private set
		{
			_0024FsKruJ = value;
		}
	}

	[Token(Token = "0x17000136")]
	public new float _0024RDPaOs
	{
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x1B17734", Offset = "0x1B13734", Length = "0x20")]
		get
		{
			float time = Time.time;
			return time - _0024fJFhLV;
		}
	}

	[Token(Token = "0x17000137")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600096B")]
		[Address(RVA = "0x1B17588", Offset = "0x1B13588", Length = "0x3C")]
		get
		{
			if (~(_0024qoQPRs ? 1u : 0u) == 0)
			{
				return false;
			}
			float time = Time.time;
			float num = time - _0024uIxfTj;
			float num2 = num - 1.5f;
			return num2 < 0f;
		}
	}

	[Token(Token = "0x600096C")]
	[Address(RVA = "0x1B1CD18", Offset = "0x1B18D18", Length = "0x3FC")]
	protected override void Awake()
	{
		// not recovered: Unmanaged memory load: [3CDB8B8]
		object obj = 0;
		// not recovered: Method not found @1E45D68
		Tank tank = default;
		_0024TccMyN = tank;
		object obj2 = this + 720;
		// not recovered: Method not found @1833880
		Quaternion localRotation = swivel.localRotation;
		Quaternion quaternion = default;
		_0024zeOwDK = quaternion;
		Quaternion localRotation2 = cradle.localRotation;
		_0024WCBFTU = quaternion;
		Vector3 localPosition = cradle.localPosition;
		_0024zfnLes = (Vector3)quaternion;
		Quaternion localRotation3 = turnLever.localRotation;
		_0024fRtqva = quaternion;
		Quaternion localRotation4 = raiseLever.localRotation;
		_0024CYOLOL = quaternion;
		GameObject gameObject = muzzle.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj3 = 0;
		// not recovered: Method not found @1E8AC94
		object obj4 = this + 672;
		AudioSource audioSource = default;
		_0024VVNSuW = audioSource;
		// not recovered: Method not found @1833880
		_0024VVNSuW.spatialBlend = 1f;
		((AudioSource)obj4).rolloffMode = AudioRolloffMode.Logarithmic;
		((AudioSource)obj4).minDistance = 9f;
		((AudioSource)obj4).maxDistance = 500f;
		((AudioSource)obj4).dopplerLevel = 0f;
		((AudioSource)obj4).playOnAwake = false;
		if ((bool)block)
		{
			Vector3 localPosition2 = block.localPosition;
			_0024MjhpUv = (Vector3)0;
		}
		if ((bool)lever)
		{
			Quaternion localRotation5 = lever.localRotation;
			_0024EgWKnL = (Quaternion)0;
		}
		bool flag = ramShell;
		bool flag2 = !flag;
		object obj5 = 0;
		if (!flag2)
		{
			GameObject gameObject2 = ramShell.gameObject;
			gameObject2.SetActive(value: false);
			obj5 = 0;
		}
		GameObject gameObject3 = breech.gameObject;
		// not recovered: Method not found @1E8AC94
		object obj6 = this + 544;
		AudioSource audioSource2 = default;
		_0024syyHkv = audioSource2;
		// not recovered: Method not found @1833880
		_0024syyHkv.playOnAwake = false;
		((AudioSource)obj6).spatialBlend = 1f;
		((AudioSource)obj6).rolloffMode = AudioRolloffMode.Linear;
		((AudioSource)obj6).minDistance = 1f;
		((AudioSource)obj6).maxDistance = 25f;
		((AudioSource)obj6).dopplerLevel = 0f;
		GameObject gameObject4 = swivel.gameObject;
		// not recovered: Method not found @1E8AC94
		object obj7 = this + 680;
		AudioSource audioSource3 = default;
		_0024niVZBV = audioSource3;
		// not recovered: Method not found @1833880
		_0024niVZBV.clip = motorClip;
		_0024niVZBV.loop = true;
		((AudioSource)obj7).spatialBlend = 1f;
		((AudioSource)obj7).rolloffMode = AudioRolloffMode.Linear;
		((AudioSource)obj7).minDistance = 1f;
		((AudioSource)obj7).maxDistance = 14f;
		((AudioSource)obj7).dopplerLevel = 0f;
		((AudioSource)obj7).playOnAwake = false;
		((AudioSource)obj7).volume = 0f;
	}

	[Token(Token = "0x600096D")]
	[Address(RVA = "0x1B18BE8", Offset = "0x1B14BE8", Length = "0x78")]
	public void _0024kTfThc()
	{
		object obj = this + 500;
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj2 = 0;
		obj = 0;
		object obj3 = this + 492;
		_0024aNJxkG = 0f;
		object obj4 = obj2;
		obj3 = 0;
		_0024EUIONA = 0f;
		base._0024tBdniA = 0f;
		// not recovered: Unmanaged memory load: [v11 @ X8_v3+98]
		object obj5 = 0;
		_0024qoQPRs = true;
		object obj6 = this + 489;
		_0024RENMhy = false;
		_0024lCuvGk = (Vector2)obj5;
		obj6 = 0;
		_0024xLFfVg = 0f;
		// not recovered: Unmanaged memory load: [A1D170]
		_0024TLdIjn = 0f;
		_0024TwUiHl();
		_0024FsKruJ = false;
		_0024TuGryy();
	}

	[Token(Token = "0x600096E")]
	[Address(RVA = "0x1B1D814", Offset = "0x1B19814", Length = "0x8")]
	public void _0024DiCdsy(float _1)
	{
		_0024GVTkUN = _1;
	}

	[Token(Token = "0x600096F")]
	[Address(RVA = "0x1B1D81C", Offset = "0x1B1981C", Length = "0x44")]
	public override void _0024KGZJAL()
	{
		if ((object)this != null)
		{
			base._0024hnxZor = false;
			_0024FsKruJ = false;
			if (_0024NlszqV != null)
			{
				object obj = this + 500;
				int[] array = default;
				array[0] = -1;
				obj = 0;
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000970")]
	[Address(RVA = "0x1B1D860", Offset = "0x1B19860", Length = "0x14")]
	public override void _0024bAqgeZ(float _1, float _2, bool _3)
	{
		_0024GVTkUN = _1;
		_0024FsKruJ = true;
		_0024oOjgzw = _2;
	}

	[Token(Token = "0x6000971")]
	[Address(RVA = "0x1B1D874", Offset = "0x1B19874", Length = "0x1D8")]
	public override Transform _0024lGBLTs(int _1, Vector3 _2, float _3)
	{
		object obj = this + 72;
		Transform result;
		if (obj != null)
		{
			Vector3 position = ((Transform)obj).position;
			object obj2 = this + 80;
			if (obj2 != null)
			{
				object obj3 = _2 - _2;
				object obj5 = default;
				object obj4 = obj5 - obj5;
				object obj7 = default;
				object obj6 = obj7 - obj7;
				object obj8 = obj3 * obj3;
				object obj9 = obj4 * obj4;
				object obj10 = obj8 + obj9;
				object obj11 = obj6 * obj6;
				object obj12 = obj11 + obj10;
				Vector3 position2 = ((Transform)obj2).position;
				object obj13 = obj10 - _2;
				object obj14 = obj11 - obj5;
				int[] array = _0024NlszqV;
				object obj15 = obj6 - obj7;
				object obj16 = obj13 * obj13;
				object obj17 = obj14 * obj14;
				object obj18 = obj16 + obj17;
				object obj19 = obj15 * obj15;
				object obj20 = obj19 + obj18;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
				object obj21 = !flag;
				object obj22 = obj12 - obj20;
				bool flag2 = obj22 == null;
				object obj23 = !flag2;
				object obj24 = obj21 & obj23;
				if (_0024NlszqV != null)
				{
					object obj25 = 1 - _1;
					bool flag3 = (nint)obj25 < array.Length;
					object obj26 = !flag3;
					if (obj26 != null)
					{
						goto IL_048e;
					}
					object obj27 = (object)_0024NlszqV + obj25;
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
					object obj28 = !flag4;
					object obj29 = obj12 - obj20;
					bool flag5 = obj29 == null;
					object obj30 = ~obj28;
					object obj31 = obj30 | flag5;
					// not recovered: Unmanaged memory load: [v304 @ X9_v4+20]
					object obj32 = ((0 != (nint)obj24) ? obj24 : obj31);
					object obj33 = ((obj32 != null) ? obj2 : obj);
					result = (Transform)obj33;
					if (obj33 != null)
					{
						Vector3 position3 = ((Transform)obj33).position;
						object obj34 = obj20 - _2;
						object obj35 = obj19 - obj5;
						object obj36 = obj15 - obj7;
						object obj37 = obj34 * obj34;
						object obj38 = obj35 * obj35;
						object obj39 = obj37 + obj38;
						object obj40 = obj36 * obj36;
						object obj41 = obj40 + obj39;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj41) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_3))
						{
							result = null;
							goto IL_04e6;
						}
						int[] array2 = _0024NlszqV;
						if (_0024NlszqV != null)
						{
							bool flag6 = array2.Length < _1;
							object obj42 = !flag6;
							object obj43 = array2.Length - _1;
							bool flag7 = obj43 == null;
							object obj44 = ~obj42;
							object obj45 = obj44 | flag7;
							if (obj45 == null)
							{
								object obj46 = _0024NlszqV + _1;
								bool[] array3 = _0024qDeAnj;
								if (_0024qDeAnj == null)
								{
									goto IL_0480;
								}
								bool flag8 = array3.Length < _1;
								object obj47 = !flag8;
								object obj48 = array3.Length - _1;
								bool flag9 = obj48 == null;
								object obj49 = ~obj47;
								object obj50 = obj49 | flag9;
								if (obj50 == null)
								{
									object obj51 = _0024qDeAnj + _1;
									_ = 1;
									goto IL_04e6;
								}
							}
							goto IL_048e;
						}
					}
				}
			}
		}
		goto IL_0480;
		IL_048e:
		return (Transform)(object)new IndexOutOfRangeException();
		IL_04e6:
		return result;
		IL_0480:
		NullReferenceException ex = new NullReferenceException();
		goto IL_048e;
	}

	[Token(Token = "0x6000972")]
	[Address(RVA = "0x1B1DA4C", Offset = "0x1B19A4C", Length = "0x220")]
	public override void _0024pQqBOp(int _1, Vector3 _2)
	{
		int[] array = _0024NlszqV;
		bool flag = _0024NlszqV == null;
		int num = _1;
		bool[] array2;
		Vector3 vector5;
		Vector3 vector6;
		Vector3 vector3 = default;
		Vector3 vector2 = default;
		Vector3 vector4 = default;
		if (!flag)
		{
			bool flag2 = array.Length < _1;
			object obj = !flag2;
			object obj2 = array.Length - _1;
			bool flag3 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag3;
			num = _1;
			if (obj4 != null)
			{
				goto IL_05f4;
			}
			object obj5 = _0024NlszqV + _1;
			// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
			object obj6 = 0 & 0x80000000L;
			bool flag4 = obj6 == null;
			object obj7 = !flag4;
			if (obj7 != null)
			{
				return;
			}
			bool flag5 = (object)swivel == null;
			num = _1;
			if (!flag5)
			{
				Vector3 vector = swivel.InverseTransformPoint(vector2);
				// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
					if ((nint)0 != 2)
					{
						// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
						if ((nint)0 != 1)
						{
							// not recovered: Method not found @18338E0
							string text = default;
							IndexOutOfRangeException ex = new IndexOutOfRangeException(text);
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [3CD5430]
							object obj8 = 0;
							object obj9 = 0;
							string text2 = text;
							goto IL_0775;
						}
						vector2 = vector3;
					}
					else
					{
						vector2 = vector4;
					}
				}
				array2 = _0024qDeAnj;
				bool flag6 = _0024qDeAnj == null;
				num = 0;
				if (!flag6)
				{
					bool flag7 = array2.Length < _1;
					object obj10 = !flag7;
					object obj11 = array2.Length - _1;
					bool flag8 = obj11 == null;
					object obj12 = ~obj10;
					object obj13 = obj12 | flag8;
					num = 0;
					if (obj13 != null)
					{
						goto IL_05f4;
					}
					object obj14 = _0024qDeAnj + _1;
					// not recovered: Unmanaged memory load: [v340 @ X9_v8+20]
					bool flag9 = (nint)0 == 0;
					vector5 = vector4;
					vector6 = vector3;
					if (flag9)
					{
						goto IL_03b2;
					}
					float[] array3 = _0024edIQoM;
					// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
					object obj15;
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
						if ((nint)0 != 1)
						{
							// not recovered: Method not found @18338E0
							string text3 = default;
							IndexOutOfRangeException ex2 = new IndexOutOfRangeException(text3);
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [3CD8508]
							object obj8 = 0;
							object obj9 = 0;
							string text2 = text3;
							goto IL_0775;
						}
						obj15 = this + 588;
					}
					else
					{
						obj15 = this + 584;
					}
					bool flag10 = _0024edIQoM == null;
					num = 0;
					if (!flag10)
					{
						bool flag11 = array3.Length < _1;
						object obj16 = !flag11;
						object obj17 = array3.Length - _1;
						bool flag12 = obj17 == null;
						object obj18 = ~obj16;
						object obj19 = obj18 | flag12;
						num = 0;
						if (obj19 != null)
						{
							goto IL_05f4;
						}
						vector5 = (Vector3)handTravel;
						object obj20 = _0024edIQoM + _1;
						object obj21 = obj15 * handTravel;
						vector6 = vector2 - obj21;
						array2 = _0024qDeAnj;
						bool flag13 = _0024qDeAnj == null;
						vector4 = (Vector3)handTravel;
						vector3 = vector6;
						num = 0;
						if (!flag13)
						{
							goto IL_03b2;
						}
					}
				}
			}
		}
		goto IL_05e6;
		IL_03b2:
		bool flag14 = array2.Length < _1;
		object obj22 = !flag14;
		object obj23 = array2.Length - _1;
		bool flag15 = obj23 == null;
		object obj24 = ~obj22;
		object obj25 = obj24 | flag15;
		vector4 = vector5;
		vector3 = vector6;
		num = 0;
		if (obj25 == null)
		{
			object obj26 = array2 + _1;
			_ = 0;
			float[] array4 = _0024edIQoM;
			bool flag16 = _0024edIQoM == null;
			vector4 = vector5;
			vector3 = vector6;
			num = 0;
			if (flag16)
			{
				goto IL_05e6;
			}
			bool flag17 = array4.Length < _1;
			object obj27 = !flag17;
			object obj28 = array4.Length - _1;
			bool flag18 = obj28 == null;
			object obj29 = ~obj27;
			object obj30 = obj29 | flag18;
			vector4 = vector5;
			vector3 = vector6;
			num = 0;
			if (obj30 == null)
			{
				object obj31 = _0024edIQoM + _1;
				object obj32 = this + 584;
				Vector3 vector7 = vector2;
				// not recovered: Unmanaged memory load: [v395 @ X8_v12+20]
				object obj33 = vector7 - 0;
				vector3 = (Vector3)(obj33 / handTravel);
				bool flag19 = vector3 < (object)(-1.0);
				vector2 = (Vector3)(-1.0);
				if (!flag19)
				{
					bool flag20 = vector3 <= (object)1.0;
					vector2 = vector3;
					if (!flag20)
					{
						vector2 = (Vector3)1.0;
					}
				}
				// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v119 @ X8_v6+20]
					bool flag21 = (nint)0 != 1;
					vector4 = vector5;
					num = 0;
					if (flag21)
					{
						// not recovered: Method not found @18338E0
						string text4 = default;
						IndexOutOfRangeException ex3 = new IndexOutOfRangeException(text4);
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [3CDB8C0]
						object obj8 = 0;
						object obj9 = 0;
						string text2 = text4;
						goto IL_0775;
					}
					obj32 = this + 588;
				}
				obj32 = vector2;
				return;
			}
		}
		goto IL_05f4;
		IL_05f4:
		throw new IndexOutOfRangeException();
		IL_05e6:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_05f4;
		IL_0775:
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000973")]
	[Address(RVA = "0x1B1DC6C", Offset = "0x1B19C6C", Length = "0x34")]
	public override void _0024tKhKjt(int _1)
	{
		int[] array = _0024NlszqV;
		if (_0024NlszqV != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024NlszqV + _1;
				_ = 4294967295L;
				return;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000974")]
	[Address(RVA = "0x1B1DCA0", Offset = "0x1B19CA0", Length = "0x38")]
	public override bool _0024YgXHUV(int _1)
	{
		int[] array = _0024NlszqV;
		if (_0024NlszqV != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024NlszqV + _1;
				// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
				object obj6 = ~(nint)0;
				return (byte)(obj6 >> 31) != 0;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000975")]
	[Address(RVA = "0x1B1DCD8", Offset = "0x1B19CD8", Length = "0x5C")]
	public override Transform _0024ZtotNj(int _1)
	{
		int[] array = _0024NlszqV;
		if (_0024NlszqV != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024NlszqV + _1;
				// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
				object obj6 = 0 & 0x80000000L;
				bool flag3 = obj6 == null;
				object obj7 = !flag3;
				object result;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
					result = (((nint)0 == 0) ? ((object)(this + 72)) : ((object)(this + 80)));
				}
				else
				{
					result = this + 72;
					object obj8 = this + 80;
					if (_1 != 0)
					{
						result = obj8;
					}
				}
				return (Transform)result;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		return (Transform)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000976")]
	[Address(RVA = "0x1B1DD34", Offset = "0x1B19D34", Length = "0x4")]
	public override void _0024FGQeVw(Vector3 _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000977")]
	[Address(RVA = "0x1B1DD38", Offset = "0x1B19D38", Length = "0x5C")]
	private static float _0024kqStwL(float _1)
	{
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Unmanaged memory load: [A1D87C]
		object obj2 = default;
		object obj = obj2 + 0;
		double num = (double)obj;
		// not recovered: Unmanaged memory load: [A1D794]
		double num2 = num / 0.0;
		bool flag = num2 < 0.0;
		double num3 = 0.0;
		if (!flag)
		{
			bool flag2 = num2 > 1.0;
			num3 = 1.0;
			if (!flag2)
			{
				num3 = num2;
			}
		}
		double num4 = 0.0 - num3;
		bool flag3 = _1 < 0f;
		object obj3 = _1 ^ _1;
		object obj4 = _1 & obj3;
		bool flag4 = (nint)obj4 < 0;
		double num5 = num3 * 0.75;
		bool flag5 = flag3 == flag4;
		object obj5 = !flag5;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num3 = num4;
		}
		double num6 = num5 + 0.25;
		return (float)num3 * (float)num6;
	}

	[Token(Token = "0x6000978")]
	[Address(RVA = "0x1B1DD94", Offset = "0x1B19D94", Length = "0xB0")]
	public float _0024MtcwCs(float _1)
	{
		float num = _1 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num2 = num * 1.13587E+09f;
		float num3 = _1 - num2;
		if (!(num3 < 0f) && (num3 > 1.13587E+09f || num3 > 1.1274813E+09f))
		{
			num3 = 3.2833536E+09f;
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num4 = num3 - rearArc;
		float num5 = num4 + 66f;
		float num6 = num5 / 28f;
		float num7 = rearClear;
		bool flag = num6 < 0f;
		double num8 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)num6 > 1.0);
			num8 = num6;
			if (!flag2)
			{
				num8 = 1.0;
			}
		}
		float num9 = (float)pitchLimit - num7;
		bool flag3 = num9 < 0f;
		bool flag4 = num9 == 0f;
		object obj = pitchLimit ^ num7;
		object obj2 = pitchLimit ^ num9;
		object obj3 = obj & obj2;
		bool flag5 = (nint)obj3 < 0;
		bool flag6 = flag3 == flag5;
		object obj4 = !flag4;
		object obj5 = flag6 & obj4;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num7 = (float)pitchLimit;
		}
		float num10 = num7 - (float)pitchLimit;
		float num11 = num10 * (float)num8;
		return (float)pitchLimit + num11;
	}

	[Token(Token = "0x6000979")]
	[Address(RVA = "0x1B1DE44", Offset = "0x1B19E44", Length = "0x860")]
	public override void _0024sKuidP(float _1, bool _2, bool _3, Vector3 _4)
	{
		float num3;
		float num5;
		float num2;
		double num;
		bool flag = default;
		float num8 = default;
		float num7;
		Vector3 vector;
		if (flag)
		{
			int[] array = _0024NlszqV;
			_0024FsKruJ = true;
			bool flag2 = _0024NlszqV == null;
			num = _1;
			num2 = (float)_4;
			if (flag2)
			{
				goto IL_0c56;
			}
			object obj = this + 588;
			object obj2 = this + 584;
			num3 = _1 * 6f;
			float num4 = _1 * 6f;
			num2 = 0f - num4;
			object obj3 = 0;
			string message = default;
			while (true)
			{
				bool flag3 = array.Length == 0;
				num = num3;
				num5 = 0f;
				if (flag3)
				{
					break;
				}
				if ((nint)obj3 != array[0])
				{
					bool flag4 = array.Length == 1;
					num = num3;
					num5 = 0f;
					if (flag4)
					{
						break;
					}
					if ((nint)obj3 != array[1])
					{
						bool flag5 = obj3 == null;
						object obj4 = obj2;
						if (!flag5)
						{
							bool flag6 = (nint)obj3 != 1;
							num = num3;
							num5 = 0f;
							if (flag6)
							{
								// not recovered: Method not found @18338E0
								IndexOutOfRangeException ex = new IndexOutOfRangeException(message);
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @18338E0
								throw new ArgumentNullException();
							}
							obj4 = obj;
						}
						float num6 = 0f - (float)obj4;
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						bool flag7 = num6 < 0f;
						object obj5 = num6 ^ num6;
						object obj6 = num6 & obj5;
						bool flag8 = (nint)obj6 < 0;
						bool flag9 = flag7 == flag8;
						object obj7 = !flag9;
						object obj8 = ~obj7;
						num7 = ((obj8 != null) ? num3 : num2);
						bool flag10 = num8 < num3;
						object obj9 = !flag10;
						float num9 = num8 - num3;
						bool flag11 = num9 == 0f;
						float num10 = (float)obj4 + num7;
						object obj10 = !flag11;
						object obj11 = obj9 & obj10;
						object obj12 = ~obj11;
						if (obj12 != null)
						{
							num10 = 0f;
						}
						obj4 = num10;
						vector = (Vector3)num10;
					}
				}
				obj3++;
				if ((nint)obj3 != 2)
				{
					continue;
				}
				goto IL_01aa;
			}
			goto IL_0c64;
		}
		float num11 = follow * _1;
		object obj13 = 0f - num11;
		// not recovered: Method not found @3AE3DA0
		float num12 = _0024GVTkUN - base._0024tBdniA;
		double num13 = 1.0 - (double)obj13;
		float num14 = num12 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num15 = num14 * 1.13587E+09f;
		float num16 = num12 - num15;
		bool flag12 = num16 < 0f;
		float num17 = 0f;
		if (!flag12)
		{
			bool flag13 = num16 > 1.13587E+09f;
			float num18 = 1.13587E+09f;
			if (!flag13)
			{
				bool flag14 = !(num16 > 1.1274813E+09f);
				num18 = num16;
				num17 = num16;
				if (flag14)
				{
					goto IL_1426;
				}
			}
			num17 = num18 + 3.2833536E+09f;
		}
		goto IL_1426;
		IL_14cd:
		bool flag15 = num13 < 0.0;
		float num19;
		base._0024tBdniA = num19;
		double num20 = 0.0;
		if (!flag15)
		{
			bool flag16 = !(num13 > 1.0);
			num20 = num13;
			if (!flag16)
			{
				num20 = 1.0;
			}
		}
		float num21 = _0024oOjgzw - base._0024kdnyfC;
		double num22 = (double)num21 * num20;
		double num23 = (double)base._0024kdnyfC + num22;
		float num24 = _0024MtcwCs(num19);
		double num25 = num23 - (double)num24;
		bool flag17 = num25 < 0.0;
		bool flag18 = num25 == 0.0;
		object obj14 = num23 ^ (double)num24;
		object obj15 = num23 ^ num25;
		object obj16 = obj14 & obj15;
		bool flag19 = (nint)obj16 < 0;
		bool flag20 = flag17 == flag19;
		object obj17 = !flag18;
		object obj18 = flag20 & obj17;
		object obj19 = ~obj18;
		if (obj19 == null)
		{
			num24 = (float)num23;
		}
		base._0024kdnyfC = num24;
		float num30;
		if (_1 > 0f)
		{
			float num26 = num19 - _0024EUIONA;
			float num27 = num26 / 1.13587E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num28 = num27 * 1.13587E+09f;
			float num29 = num26 - num28;
			bool flag21 = num29 < 0f;
			num30 = 0f;
			if (!flag21)
			{
				bool flag22 = num29 > 1.13587E+09f;
				float num31 = 1.13587E+09f;
				if (!flag22)
				{
					bool flag23 = !(num29 > 1.1274813E+09f);
					num31 = num29;
					num30 = num29;
					if (flag23)
					{
						goto IL_160c;
					}
				}
				num30 = num31 + 3.2833536E+09f;
			}
			goto IL_160c;
		}
		goto IL_18bc;
		IL_13af:
		float num32;
		base._0024tBdniA = num32;
		float num33 = _0024MtcwCs(num32);
		double num35;
		double num34 = num35 * (double)_1;
		double num36 = num34 + (double)base._0024kdnyfC;
		if (!(num36 < (double)num33))
		{
			// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+70]
			bool flag24 = !(num36 > 0.0);
			num33 = (float)num36;
			if (!flag24)
			{
				// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+70]
				num33 = 0f;
			}
		}
		base._0024kdnyfC = num33;
		_0024GVTkUN = num32;
		_0024oOjgzw = num33;
		goto IL_18bc;
		IL_0c56:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0c64;
		IL_09e0:
		// not recovered: Unmanaged memory load: [A1DB10]
		GunHands._0024HuNPDX(0, 1f, 0f);
		// not recovered: Unmanaged memory load: [A1DB10]
		GunHands._0024HuNPDX(1, 1f, 0f);
		Tank tank = _0024TccMyN;
		bool flag25 = (object)_0024TccMyN == null;
		flag = false;
		num = 1.0;
		// not recovered: Unmanaged memory load: [A1DB10]
		num2 = 0f;
		bool flag27 = default;
		if (!flag25)
		{
			bool flag26 = flag27;
			bool flag28 = false;
			int num37 = 0;
			while (true)
			{
				Vehicle.Seat[] seats = tank.seats;
				bool flag29 = tank.seats == null;
				flag27 = flag26;
				flag = flag28;
				num = 1.0;
				// not recovered: Unmanaged memory load: [A1DB10]
				num2 = 0f;
				if (flag29)
				{
					break;
				}
				bool flag30 = num37 < seats.Length;
				object obj20 = !flag30;
				if (num37 >= seats.Length)
				{
					return;
				}
				flag27 = flag26;
				flag = flag28;
				num = 1.0;
				// not recovered: Unmanaged memory load: [A1DB10]
				num2 = 0f;
				if (obj20 == null)
				{
					object obj21 = tank.seats + num37;
					// not recovered: Unmanaged memory load: [v1564 @ X8_v30+20]
					object obj22 = 0;
					// not recovered: Unmanaged memory load: [v1564 @ X8_v30+20]
					bool flag31 = (nint)0 == 0;
					flag27 = flag26;
					flag = flag28;
					num = 1.0;
					// not recovered: Unmanaged memory load: [A1DB10]
					num2 = 0f;
					if (flag31)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v212 @ X8_v31+48]
					bool flag32 = (UnityEngine.Object)0 == this;
					bool flag33 = !flag32;
					flag27 = false;
					flag = (byte)(int)this != 0;
					if (!flag33)
					{
						Vehicles._0024lgsGxK(_0024TccMyN, num37, 0);
						flag27 = false;
						flag = (byte)num37 != 0;
					}
					tank = _0024TccMyN;
					num37++;
					bool flag34 = (object)_0024TccMyN == null;
					object obj23 = !flag34;
					num = 1.0;
					// not recovered: Unmanaged memory load: [A1DB10]
					num2 = 0f;
					flag26 = flag27;
					flag28 = flag;
					if (obj23 == null)
					{
						break;
					}
					continue;
				}
				goto IL_0c64;
			}
		}
		goto IL_0c56;
		IL_1426:
		bool flag35 = num13 < 0.0;
		double num38 = 0.0;
		if (!flag35)
		{
			bool flag36 = !(num13 > 1.0);
			num38 = num13;
			if (!flag36)
			{
				num38 = 1.0;
			}
		}
		double num39 = (double)num17 * num38;
		double num40 = (double)base._0024tBdniA + num39;
		double num41 = num40 / 1135869952.0;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		double num42 = num41 * 1135869952.0;
		double num43 = num40 - num42;
		bool flag37 = num43 < 0.0;
		num19 = 0f;
		if (!flag37)
		{
			bool flag38 = num43 > 1135869952.0;
			double num44 = 1135869952.0;
			if (!flag38)
			{
				bool flag39 = !(num43 > 1127481344.0);
				num44 = num43;
				num19 = (float)num43;
				if (flag39)
				{
					goto IL_14cd;
				}
			}
			double num45 = num44 + 3283353600.0;
			num19 = (float)num45;
		}
		goto IL_14cd;
		IL_0c64:
		throw new IndexOutOfRangeException();
		IL_01aa:
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num46 = num3;
		// not recovered: Unmanaged memory load: [A1D87C]
		float num47 = num46 + 0f;
		float num48 = num47;
		// not recovered: Unmanaged memory load: [A1D794]
		float num49 = num48 / 0f;
		bool flag40 = num49 < 0f;
		double num50 = 0.0;
		if (!flag40)
		{
			bool flag41 = (double)num49 > 1.0;
			num50 = 1.0;
			if (!flag41)
			{
				num50 = num49;
			}
		}
		double num51 = 0.0 - num50;
		bool flag42 = _0024lCuvGk < (object)0;
		object obj24 = _0024lCuvGk ^ _0024lCuvGk;
		object obj25 = _0024lCuvGk & obj24;
		bool flag43 = (nint)obj25 < 0;
		double num52 = num50 * 0.75;
		bool flag44 = flag42 == flag43;
		object obj26 = !flag44;
		object obj27 = ~obj26;
		if (obj27 == null)
		{
			num50 = num51;
		}
		double num53 = num52 + 0.25;
		double num54 = num50 * num53;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num55 = (double)traverseRate * num54;
		double num56 = (double)traverseRate * 3.0;
		double num57 = num51;
		// not recovered: Unmanaged memory load: [A1D87C]
		double num58 = num57 + 0.0;
		double num59 = num55 - (double)_0024ClrCkx;
		double num60 = num58;
		// not recovered: Unmanaged memory load: [A1D794]
		double num61 = num60 / 0.0;
		double num62 = num56 * (double)_1;
		double num63 = num56 * (double)_1;
		double num64 = 0.0 - num63;
		bool flag45 = num59 < 0.0;
		object obj28 = num59 ^ num59;
		object obj29 = num59 & obj28;
		bool flag46 = (nint)obj29 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag47 = flag45 == flag46;
		object obj30 = !flag47;
		object obj31 = ~obj30;
		if (obj31 != null)
		{
			num64 = num62;
		}
		bool flag48 = num59 < num62;
		object obj32 = !flag48;
		double num65 = num59 - num62;
		bool flag49 = num65 == 0.0;
		double num66 = (double)_0024ClrCkx + num64;
		object obj33 = !flag49;
		object obj34 = obj32 & obj33;
		object obj35 = ~obj34;
		if (obj35 != null)
		{
			num66 = num55;
		}
		double num67 = num61 - 1.0;
		bool flag50 = num67 < 0.0;
		bool flag51 = num67 == 0.0;
		object obj36 = num61 ^ 1.0;
		object obj37 = num61 ^ num67;
		object obj38 = obj36 & obj37;
		bool flag52 = (nint)obj38 < 0;
		bool flag53 = flag50 == flag52;
		object obj39 = !flag51;
		object obj40 = flag53 & obj39;
		object obj41 = ~obj40;
		double num68 = ((obj41 != null) ? num61 : 1.0);
		_0024ClrCkx = (float)num66;
		double num69 = ((!(num61 < 0.0)) ? num68 : 0.0);
		double num70 = num66 * (double)_1;
		// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+24C]
		bool flag54 = (nint)0 < (nint)0;
		// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+24C]
		nint num71 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+24C]
		object obj42 = num71 ^ 0;
		// not recovered: Unmanaged memory load: [v46 @ X0_v1 (TankGun)+24C]
		object obj43 = 0 & obj42;
		bool flag55 = (nint)obj43 < 0;
		double num72 = num69 * 0.75;
		double num73 = 0.0 - num69;
		double num74 = num70 + (double)base._0024tBdniA;
		double num75 = num72 + 0.25;
		bool flag56 = flag54 == flag55;
		object obj44 = !flag56;
		object obj45 = ~obj44;
		double num76 = ((obj45 != null) ? num69 : num73);
		double num77 = num74 / 1135869952.0;
		double num78 = num76 * num75;
		double num79 = (double)raiseRate * num78;
		double num80 = (double)raiseRate * 4.0;
		double num81 = num79 - (double)_0024tGstRI;
		double num82 = num80 * (double)_1;
		double num83 = num80 * (double)_1;
		double num84 = 0.0 - num83;
		bool flag57 = num81 < 0.0;
		object obj46 = num81 ^ num81;
		object obj47 = num81 & obj46;
		bool flag58 = (nint)obj47 < 0;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag59 = flag57 == flag58;
		object obj48 = !flag59;
		object obj49 = ~obj48;
		if (obj49 != null)
		{
			num84 = num82;
		}
		double num85 = num81 * 1135869952.0;
		bool flag60 = num77 < num82;
		object obj50 = !flag60;
		double num86 = num77 - num82;
		bool flag61 = num86 == 0.0;
		double num87 = (double)_0024tGstRI + num84;
		double num88 = num74 - num85;
		object obj51 = !flag61;
		object obj52 = obj50 & obj51;
		object obj53 = ~obj52;
		num35 = ((obj53 != null) ? num79 : num87);
		bool flag62 = num88 < 0.0;
		_0024tGstRI = (float)num35;
		num32 = 0f;
		if (!flag62)
		{
			bool flag63 = num88 > 1135869952.0;
			double num89 = 1135869952.0;
			if (!flag63)
			{
				bool flag64 = !(num88 > 1127481344.0);
				num89 = num88;
				num32 = (float)num88;
				if (flag64)
				{
					goto IL_13af;
				}
			}
			double num90 = num89 + 3283353600.0;
			num32 = (float)num90;
		}
		goto IL_13af;
		IL_18bc:
		num5 = _0024aNJxkG;
		float num91 = kick * _1;
		// not recovered: Unmanaged memory load: [A1DCE0]
		num7 = 0f;
		vector = (Vector3)(0 - _0024aNJxkG);
		float num92 = num91;
		// not recovered: Unmanaged memory load: [A1DCE0]
		num8 = num92 * 0f;
		float num93 = num91;
		// not recovered: Unmanaged memory load: [A1DCE0]
		float num94 = num93 * 0f;
		float num95 = 0f - num94;
		bool flag65 = vector < (object)0;
		object obj54 = vector ^ vector;
		object obj55 = vector & obj54;
		bool flag66 = (nint)obj55 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag67 = flag65 == flag66;
		object obj56 = !flag67;
		object obj57 = ~obj56;
		if (obj57 != null)
		{
			num95 = num8;
		}
		bool flag68 = vector < (object)num8;
		object obj58 = !flag68;
		float num96 = (float)vector - num8;
		bool flag69 = num96 == 0f;
		num2 = num5 + num95;
		object obj59 = !flag69;
		object obj60 = obj58 & obj59;
		object obj61 = ~obj60;
		float num97 = ((obj61 != null) ? 0f : num2);
		_0024aNJxkG = num97;
		_0024TuGryy();
		_0024ugcctD(_1);
		if (!flag || !flag27)
		{
			return;
		}
		bool flag70 = (byte)(~(_0024qoQPRs ? 1u : 0u)) != 0;
		object obj62 = !flag70;
		num = _1;
		if (obj62 == null)
		{
			float time = Time.time;
			float num98 = time - _0024fJFhLV;
			// not recovered: Unmanaged memory load: [A1D90C]
			num2 = 0f;
			// not recovered: Unmanaged memory load: [A1D90C]
			bool flag71 = !(num98 > 0f);
			num = num98;
			if (!flag71)
			{
				num = (_0024uIxfTj = Time.time);
			}
			if (~(_0024qoQPRs ? 1u : 0u) != 0)
			{
				return;
			}
		}
		bool flag72 = SpawnShield._0024TuhcKq;
		bool flag73 = !flag72;
		object obj63 = !flag73;
		if (obj63 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj64 = 0;
		object obj65 = obj64;
		// not recovered: Unmanaged memory load: [v1301 @ X0_v15+98]
		object obj66 = 0;
		// not recovered: Unmanaged memory load: [v1481 @ X8_v15+14]
		if ((nint)0 != 0)
		{
			return;
		}
		_0024biKqZR();
		Vector3 vector2 = _0024msmhhr();
		// not recovered: Unmanaged memory load: [3CD64D8]
		object obj67 = 0;
		object obj68 = obj67;
		// not recovered: Unmanaged memory load: [v1512 @ X9_v3+98]
		object obj69 = 0;
		if (!(UnityEngine.Object)obj69)
		{
			goto IL_09e0;
		}
		bool flag74 = (object)muzzle == null;
		flag = false;
		if (!flag74)
		{
			object obj70 = obj67;
			// not recovered: Unmanaged memory load: [v1558 @ X8_v35+98]
			object obj71 = 0;
			Vector3 forward = muzzle.forward;
			bool flag75 = obj71 == null;
			flag = false;
			if (!flag75)
			{
				num8 = num5 * shellSpeed;
				num7 = num2 * shellSpeed;
				vector = (Vector3)(num * (double)shellSpeed);
				((Rockets)obj71)._0024izVVWG((Vector3)num, vector);
				goto IL_09e0;
			}
		}
		goto IL_0c56;
		IL_16b1:
		double num99;
		_0024lCuvGk = (Vector2)num99;
		goto IL_18bc;
		IL_160c:
		float num100 = traverseRate * _1;
		float num101 = num30 / num100;
		bool flag76 = (double)num101 < -1.0;
		num99 = -1.0;
		if (!flag76)
		{
			bool flag77 = !((double)num101 > 1.0);
			num99 = num101;
			if (!flag77)
			{
				num99 = 1.0;
			}
		}
		float num102 = num24 - _0024ljeLul;
		float num103 = raiseRate * _1;
		float num104 = num102 / num103;
		double num105 = default;
		object obj72 = default;
		if ((double)num104 < -1.0 || !((double)num104 > 1.0))
		{
			num105 = num99 - (double)_0024lCuvGk;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			if (obj72 == null)
			{
				goto IL_16b1;
			}
		}
		float num106 = _1 * 4f;
		bool flag78 = num106 < 0f;
		float num107 = 4f;
		if (!flag78)
		{
			num107 = num106 * num106;
			bool flag79 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj72) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num107);
			object obj73 = !flag79;
			float num108 = (float)obj72 - num107;
			bool flag80 = num108 == 0f;
			object obj74 = ~obj73;
			object obj75 = obj74 | flag80;
			if (obj75 != null)
			{
				goto IL_16b1;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num109 = num105 / (double)num107;
		object obj76 = default;
		double num110 = num109 * (double)obj76;
		num99 = (double)_0024lCuvGk + num110;
		goto IL_16b1;
	}

	[Token(Token = "0x600097A")]
	[Address(RVA = "0x1B1E6A4", Offset = "0x1B1A6A4", Length = "0x434")]
	private void _0024ugcctD(float _1)
	{
		float num = _1 / ramTime;
		float num2 = _0024TLdIjn + num;
		float num3 = num2 - 1f;
		bool flag = num3 < 0f;
		bool flag2 = num3 == 0f;
		object obj = (double)num2 ^ 1.0;
		object obj2 = num2 ^ num3;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		float num4 = ((obj6 != null) ? num2 : 1f);
		_0024TLdIjn = num4;
		double num5;
		double num6;
		if (~(_0024qoQPRs ? 1u : 0u) == 0)
		{
			object obj7 = (_0024thUcsg ? 1 : 0) & 0xFF;
			bool flag5 = obj7 == null;
			object obj8 = !flag5;
			num5 = ((obj8 != null) ? 12.0 : 7.0);
			num6 = 0.0;
		}
		else
		{
			object obj9 = (_0024thUcsg ? 1 : 0) & 0xFF;
			if (obj9 != null)
			{
				num6 = _0024Svtduj;
				num5 = 12.0;
			}
			else
			{
				num6 = 1.0;
				num5 = 7.0;
			}
		}
		double num7 = num6 - (double)_0024xLFfVg;
		double num8 = num5 * (double)_1;
		double num9 = num5 * (double)_1;
		double num10 = 0.0 - num9;
		bool flag6 = num7 < 0.0;
		object obj10 = num7 ^ num7;
		object obj11 = num7 & obj10;
		bool flag7 = (nint)obj11 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag8 = flag6 == flag7;
		object obj12 = !flag8;
		object obj13 = ~obj12;
		if (obj13 != null)
		{
			num10 = num8;
		}
		bool flag9 = num7 < num8;
		object obj14 = !flag9;
		double num11 = num7 - num8;
		bool flag10 = num11 == 0.0;
		double num12 = (double)_0024xLFfVg + num10;
		object obj15 = !flag10;
		object obj16 = obj14 & obj15;
		object obj17 = ~obj16;
		if (obj17 != null)
		{
			num12 = num6;
		}
		_0024xLFfVg = (float)num12;
		_0024TwUiHl();
		object obj23;
		if (_0024QoDvjy > 0f)
		{
			float time = Time.time;
			if (!(time < _0024QoDvjy))
			{
				_0024QoDvjy = -1f;
				if ((bool)caseClip)
				{
					Vector3 position = breech.position;
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj18 = 0;
					object obj19 = obj18;
					// not recovered: Unmanaged memory load: [v520 @ X8_v30+98]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v521 @ X8_v31+24]
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj21 = num13 * 0;
					// not recovered: Unmanaged memory load: [v521 @ X8_v31+28]
					nint num14 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj22 = num14 * 0;
					Vector3 position2 = (Vector3)(time + obj21);
					AudioClip clip = caseClip;
					// not recovered: Unmanaged memory load: [A1DF48]
					AudioSource.PlayClipAtPoint(clip, position2, 0f);
				}
				obj23 = 0;
				goto IL_08e5;
			}
		}
		obj23 = 1;
		goto IL_08e5;
		IL_08e5:
		float num15;
		float num20;
		if (_1 > 0f)
		{
			num15 = base._0024tBdniA;
			float num16 = base._0024tBdniA - _0024EUIONA;
			float num17 = num16 / 1.13587E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num18 = num17 * 1.13587E+09f;
			float num19 = num16 - num18;
			bool flag11 = num19 < 0f;
			num20 = 0f;
			if (!flag11)
			{
				bool flag12 = num19 > 1.13587E+09f;
				float num21 = 1.13587E+09f;
				if (!flag12)
				{
					bool flag13 = !(num19 > 1.1274813E+09f);
					num21 = num19;
					num20 = num19;
					if (flag13)
					{
						goto IL_0906;
					}
				}
				num20 = num21 + 3.2833536E+09f;
			}
			goto IL_0906;
		}
		num15 = base._0024tBdniA;
		float num22 = base._0024kdnyfC;
		float num23 = 0f;
		goto IL_0b34;
		IL_0906:
		num22 = base._0024kdnyfC;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num24 = _0024ljeLul;
		// not recovered: Unmanaged memory load: [A1D90C]
		float num25 = num24 * 0f;
		float num26 = num20 + num25;
		num23 = num26 / _1;
		goto IL_0b34;
		IL_0b34:
		_0024EUIONA = num15;
		_0024ljeLul = num22;
		float num27 = num23 / traverseRate;
		bool flag14 = num27 < 0f;
		double num28 = 0.0;
		if (!flag14)
		{
			bool flag15 = !((double)num27 > 1.0);
			num28 = num27;
			if (!flag15)
			{
				num28 = 1.0;
			}
		}
		float num29 = _0024niVZBV.volume;
		double num30 = num28;
		// not recovered: Unmanaged memory load: [A1DB10]
		double num31 = num30 * 0.0;
		double num32 = num28;
		// not recovered: Unmanaged memory load: [A1DE44]
		double num33 = num32 - 0.0;
		bool flag16 = num33 < 0.0;
		bool flag17 = num33 == 0.0;
		double num34 = num28;
		// not recovered: Unmanaged memory load: [A1DE44]
		object obj24 = num34 ^ 0;
		object obj25 = num28 ^ num33;
		object obj26 = obj24 & obj25;
		bool flag18 = (nint)obj26 < 0;
		double num35 = num31;
		// not recovered: Unmanaged memory load: [A1D9F8]
		double num36 = num35 + 0.0;
		float num37 = _1 * 1.5f;
		float num38 = _1 * 1.5f;
		float num39 = 0f - num38;
		bool flag19 = flag16 == flag18;
		object obj27 = !flag17;
		object obj28 = flag19 & obj27;
		object obj29 = ~obj28;
		if (obj29 != null)
		{
			num36 = 0.0;
		}
		double num40 = num36 - (double)num29;
		bool flag20 = num40 < 0.0;
		object obj30 = num40 ^ num40;
		object obj31 = num40 & obj30;
		bool flag21 = (nint)obj31 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag22 = flag20 == flag21;
		object obj32 = !flag22;
		object obj33 = ~obj32;
		if (obj33 != null)
		{
			num39 = num37;
		}
		bool flag23 = num40 < (double)num37;
		object obj34 = !flag23;
		double num41 = num40 - (double)num37;
		bool flag24 = num41 == 0.0;
		float num42 = num29 + num39;
		object obj35 = !flag24;
		object obj36 = obj34 & obj35;
		object obj37 = ~obj36;
		if (obj37 != null)
		{
			num42 = (float)num36;
		}
		_0024niVZBV.volume = num42;
		float pitch = _0024niVZBV.pitch;
		bool flag25 = num28 < 0.0;
		double num43 = 0.0;
		if (!flag25)
		{
			bool flag26 = !(num28 > 1.0);
			num43 = num28;
			if (!flag26)
			{
				num43 = 1.0;
			}
		}
		double num44 = num43;
		// not recovered: Unmanaged memory load: [A1DC04]
		double num45 = num44 * 0.0;
		double num46 = num45;
		// not recovered: Unmanaged memory load: [A1DD88]
		double num47 = num46 + 0.0;
		float num48 = _1 * -8f;
		// not recovered: Method not found @3AE3DA0
		double num49 = 1.0 - (double)num48;
		bool flag27 = num49 < 0.0;
		double num50 = 0.0;
		if (!flag27)
		{
			bool flag28 = !(num49 > 1.0);
			num50 = num49;
			if (!flag28)
			{
				num50 = 1.0;
			}
		}
		double num51 = num47 - (double)pitch;
		double num52 = num51 * num50;
		float pitch2 = pitch + (float)num52;
		_0024niVZBV.pitch = pitch2;
		float num53 = _0024niVZBV.volume;
		// not recovered: Unmanaged memory load: [A1DE1C]
		if (num53 > 0f)
		{
			bool isPlaying = _0024niVZBV.isPlaying;
			bool flag29 = !isPlaying;
			object obj38 = !flag29;
			if (obj38 == null)
			{
				AudioClip clip2 = _0024niVZBV.clip;
				if (obj23 != null)
				{
				}
				if ((bool)clip2)
				{
					_0024niVZBV.Play();
				}
			}
		}
		else if (_0024niVZBV.isPlaying)
		{
			_0024niVZBV.Stop();
		}
	}

	[Token(Token = "0x600097B")]
	[Address(RVA = "0x1B1D114", Offset = "0x1B19114", Length = "0x358")]
	private void _0024TwUiHl()
	{
		float num2 = default;
		float num3 = default;
		Vector3 vector = default;
		if ((bool)block)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+190]
			float num = 0f * _0024xLFfVg;
			num2 = _0024xLFfVg * (float)blockOpen;
			// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+2B8]
			num3 = 0f + num;
			vector = _0024MjhpUv + num2;
			block.localPosition = vector;
		}
		bool flag = lever;
		bool flag2 = !flag;
		Quaternion quaternion = (Quaternion)vector;
		if (!flag2)
		{
			float num4 = leverSwing * _0024xLFfVg;
			float num5 = num4;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num6 = num5 * 0f;
			Vector3 euler = default;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+21C]
			float num7 = 0f * num6;
			float num8 = (float)_0024EgWKnL * num2;
			// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+218]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj = num9 * 0;
			float num10 = num7 + num8;
			// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+214]
			float num11 = 0f * num3;
			float num12 = num11 + num10;
			quaternion = (Quaternion)(num12 - obj);
			lever.localRotation = quaternion;
		}
		if ((bool)gunnerLever)
		{
			Quaternion localRotation = lever.localRotation;
			gunnerLever.localRotation = quaternion;
		}
		if (!ramShell)
		{
			return;
		}
		double num13;
		bool flag3;
		if (~(_0024RENMhy ? 1u : 0u) == 0)
		{
			if ((double)_0024TLdIjn < 1.0)
			{
				num13 = 1.0;
				flag3 = true;
			}
			else
			{
				num13 = _0024xLFfVg;
				double num14 = _0024xLFfVg;
				// not recovered: Unmanaged memory load: [A1DE44]
				double num15 = num14 - 0.0;
				bool flag4 = num15 < 0.0;
				bool flag5 = num15 == 0.0;
				float num16 = _0024xLFfVg;
				// not recovered: Unmanaged memory load: [A1DE44]
				object obj2 = num16 ^ 0;
				object obj3 = (double)_0024xLFfVg ^ num15;
				object obj4 = obj2 & obj3;
				bool flag6 = (nint)obj4 < 0;
				bool flag7 = flag4 == flag6;
				object obj5 = !flag5;
				bool flag8 = (byte)((flag7 & obj5) ? 1 : 0) != 0;
				flag3 = flag8;
			}
		}
		else
		{
			num13 = (double)quaternion;
			flag3 = false;
		}
		GameObject gameObject = ramShell.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (flag3 != activeSelf)
		{
			GameObject gameObject2 = ramShell.gameObject;
			gameObject2.SetActive(flag3);
		}
		if (flag3)
		{
			Vector3 position = breech.position;
			Vector3 forward = cradle.forward;
			Vector3 position2 = chamber.position;
			Vector3 forward2 = cradle.forward;
			double num17 = num13 * (double)_0024XHsUHI;
			double num18 = num13 * (double)seatDepth;
			float num19 = _0024TLdIjn * _0024TLdIjn;
			double num20 = num13 + num17;
			double num21 = num13 + num18;
			double num22 = (double)num19 - 1.0;
			bool flag9 = num22 < 0.0;
			bool flag10 = num22 == 0.0;
			object obj6 = (double)num19 ^ 1.0;
			object obj7 = (double)num19 ^ num22;
			object obj8 = obj6 & obj7;
			bool flag11 = (nint)obj8 < 0;
			bool flag12 = flag9 == flag11;
			object obj9 = !flag10;
			object obj10 = flag12 & obj9;
			object obj11 = ~obj10;
			double num23 = ((obj11 != null) ? ((double)num19) : 1.0);
			double num24 = num21 - num20;
			double num25 = num24 * num23;
			Vector3 position3 = (Vector3)(num20 + num25);
			ramShell.position = position3;
		}
	}

	[Token(Token = "0x600097C")]
	[Address(RVA = "0x1B1EE94", Offset = "0x1B1AE94", Length = "0x15C")]
	private float _0024BHarYW(Vector3 _1)
	{
		bool flag = (object)cradle == null;
		float num = (float)_1;
		float result;
		if (!flag)
		{
			Quaternion rotation = cradle.rotation;
			Quaternion rotation2 = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
			bool flag2 = (object)lever == null;
			num = (float)_1;
			if (!flag2)
			{
				Vector3 position = lever.position;
				Vector3 vector = _1 - _1;
				object obj2 = default;
				object obj = obj2 - obj2;
				object obj4 = default;
				object obj3 = obj4 - obj4;
				Vector3 vector2 = (Quaternion)_1 * vector;
				bool flag3 = (object)leverGrip == null;
				num = (float)_1;
				if (!flag3)
				{
					Vector3 position2 = leverGrip.position;
					bool flag4 = (object)lever == null;
					num = (float)_1;
					if (!flag4)
					{
						Vector3 vector3 = lever.InverseTransformPoint(_1);
						// not recovered: Method not found @3AE3E50
						// not recovered: Method not found @3AE3E50
						// not recovered: Unmanaged memory load: [A1DB54]
						object obj5 = obj4 * 0;
						// not recovered: Unmanaged memory load: [A1DB54]
						object obj6 = obj4 * 0;
						object obj7 = obj6 - obj5;
						float num2 = (float)obj7 / 1.13587E+09f;
						// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
						float num3 = num2 * 1.13587E+09f;
						float num4 = (float)obj7 - num3;
						bool flag5 = num4 < 0f;
						result = 0f;
						if (!flag5)
						{
							bool flag6 = num4 > 1.13587E+09f;
							float num5 = 1.13587E+09f;
							if (!flag6)
							{
								bool flag7 = !(num4 > 1.1274813E+09f);
								num5 = num4;
								result = num4;
								if (flag7)
								{
									goto IL_0257;
								}
							}
							result = num5 + 3.2833536E+09f;
						}
						goto IL_0257;
					}
				}
			}
		}
		throw new NullReferenceException();
		IL_0257:
		return result;
	}

	[Token(Token = "0x600097D")]
	[Address(RVA = "0x1B1C03C", Offset = "0x1B1803C", Length = "0x38")]
	public void _0024mViUIR(Vector3 _1)
	{
		_0024thUcsg = true;
		_0024Svtduj = _0024xLFfVg;
		float num = _0024BHarYW(_1);
		float num2 = leverSwing * _0024xLFfVg;
		float num3 = num - num2;
		_0024zkvDUh = num3;
	}

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x1B1C610", Offset = "0x1B18610", Length = "0xE8")]
	public bool _0024rKEeTt(Vector3 _1)
	{
		float num6;
		if (~(_0024thUcsg ? 1u : 0u) == 0)
		{
			float num = _0024BHarYW(_1);
			float num2 = num - _0024zkvDUh;
			float num3 = num2 / 1.13587E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num4 = num3 * 1.13587E+09f;
			float num5 = num2 - num4;
			bool flag = num5 < 0f;
			num6 = 0f;
			if (!flag)
			{
				bool flag2 = num5 > 1.13587E+09f;
				float num7 = 1.13587E+09f;
				if (!flag2)
				{
					bool flag3 = !(num5 > 1.1274813E+09f);
					num7 = num5;
					num6 = num5;
					if (flag3)
					{
						goto IL_0198;
					}
				}
				num6 = num7 + 3.2833536E+09f;
			}
			goto IL_0198;
		}
		return false;
		IL_0198:
		float num8 = num6 / leverSwing;
		if (num8 < 0f)
		{
			_0024Svtduj = 0f;
		}
		else
		{
			if ((double)num8 > 1.0)
			{
				_0024Svtduj = 1f;
				return false;
			}
			_0024Svtduj = num8;
			// not recovered: Unmanaged memory load: [A1D9F8]
			if (!(num8 < 0f))
			{
				return false;
			}
		}
		float num9 = _0024xLFfVg;
		// not recovered: Unmanaged memory load: [A1DB10]
		float num10 = num9 - 0f;
		return num10 < 0f;
	}

	[Token(Token = "0x600097F")]
	[Address(RVA = "0x1B1C868", Offset = "0x1B18868", Length = "0x8")]
	public void _0024MPcdBZ()
	{
		_0024thUcsg = false;
	}

	[Token(Token = "0x6000980")]
	[Address(RVA = "0x1B1D46C", Offset = "0x1B1946C", Length = "0x3A8")]
	private void _0024TuGryy()
	{
		float num = base._0024tBdniA;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num2 = num * 0f;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+260]
		object obj2 = default;
		object obj = 0 * obj2;
		float num3 = (float)_0024zeOwDK * num2;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+260]
		object obj4 = default;
		object obj3 = 0 * obj4;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+25C]
		object obj5 = 0 * obj2;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+260]
		object obj7 = default;
		object obj6 = 0 * obj7;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+258]
		object obj8 = 0 * obj2;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+260]
		float num4 = 0f * num2;
		object obj9 = _0024zeOwDK * obj2;
		float num5 = (float)obj - num3;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+258]
		object obj10 = 0 * obj7;
		object obj11 = _0024zeOwDK * obj4;
		object obj12 = obj3 + obj5;
		object obj13 = _0024zeOwDK * obj7;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+25C]
		object obj14 = 0 * obj7;
		object obj15 = obj6 + obj8;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+25C]
		float num6 = 0f * num2;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+258]
		float num7 = 0f * num2;
		float num8 = num4 + (float)obj9;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+258]
		object obj16 = 0 * obj4;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+25C]
		object obj17 = 0 * obj4;
		float num9 = num5 - (float)obj10;
		object obj18 = obj13 + obj12;
		float num10 = num6 + (float)obj15;
		float num11 = (float)obj16 + num8;
		float num12 = num9 - (float)obj17;
		float num13 = (float)obj18 - num7;
		float num14 = num10 - (float)obj11;
		Quaternion localRotation = (Quaternion)(num11 - obj14);
		swivel.localRotation = localRotation;
		float num15 = base._0024kdnyfC;
		// not recovered: Unmanaged memory load: [A1DCA0]
		Vector3 vector = (Vector3)(num15 * 0);
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+270]
		float num16 = 0f * num13;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+26C]
		float num17 = 0f * num12;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+270]
		float num18 = 0f * num14;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+268]
		float num19 = 0f * num12;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+270]
		object obj19 = 0 * vector;
		float num20 = (float)_0024WCBFTU * num12;
		float num21 = (float)_0024WCBFTU * num13;
		float num22 = num16 + num17;
		float num23 = (float)_0024WCBFTU * num14;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+26C]
		float num24 = 0f * num14;
		float num25 = num18 + num19;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+26C]
		object obj20 = 0 * vector;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+268]
		object obj21 = 0 * vector;
		float num26 = (float)obj19 + num20;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+268]
		float num27 = 0f * num13;
		float num28 = num23 + num22;
		float num29 = (float)obj20 + num25;
		float num30 = num27 + num26;
		float num31 = num28 - (float)obj21;
		float num32 = num29 - num21;
		Quaternion quaternion3 = (Quaternion)(num30 - num24);
		cradle.localRotation = quaternion3;
		Quaternion localRotation2 = cradle.localRotation;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj22 = 0;
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v274 @ X8_v6+98]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v190 @ X8_v7+54]
		Vector3 vector2 = quaternion3 * (Vector3)0;
		float num33 = (float)quaternion3 * _0024aNJxkG;
		float num34 = num32 * _0024aNJxkG;
		float num35 = num31 * _0024aNJxkG;
		Vector3 vector3 = _0024zfnLes + num33;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+278]
		float num36 = 0f + num34;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+27C]
		float num37 = 0f + num35;
		cradle.localPosition = vector3;
		Vector3 localPosition = leftHandle.localPosition;
		float num38 = _0024HlcEnV(vector3, (float)_0024lCuvGk);
		float num39 = num38;
		// not recovered: Unmanaged memory load: [A1DCA0]
		float num40 = num39 * 0f;
		Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+28C]
		float num41 = 0f * num37;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+288]
		float num42 = 0f * (float)_0024lCuvGk;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+28C]
		float num43 = 0f * num36;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+284]
		float num44 = 0f * (float)_0024lCuvGk;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+28C]
		float num45 = 0f * num40;
		float num46 = (float)_0024fRtqva * (float)_0024lCuvGk;
		float num47 = (float)_0024fRtqva * num37;
		float num48 = num41 + num42;
		float num49 = (float)_0024fRtqva * num36;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+288]
		float num50 = 0f * num36;
		float num51 = num43 + num44;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+288]
		float num52 = 0f * num40;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+284]
		float num53 = 0f * num40;
		float num54 = num45 + num46;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+284]
		float num55 = 0f * num37;
		float num56 = num49 + num48;
		float num57 = num52 + num51;
		float num58 = num55 + num54;
		float num59 = num56 - num53;
		float num60 = num57 - num47;
		Quaternion quaternion5 = (Quaternion)(num58 - num50);
		turnLever.localRotation = quaternion5;
		Vector3 localPosition2 = rightHandle.localPosition;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+24C]
		float num61 = _0024HlcEnV((Vector3)quaternion5, 0f);
		float num62 = num61;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num63 = num62 * 0f;
		Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+29C]
		float num64 = 0f * num63;
		float num65 = (float)_0024CYOLOL;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+24C]
		float num66 = num65 * 0f;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+298]
		float num67 = 0f * num60;
		float num68 = num64 + num66;
		// not recovered: Unmanaged memory load: [this @ X0 (TankGun)+294]
		float num69 = 0f * num59;
		float num70 = num69 + num68;
		Quaternion localRotation3 = (Quaternion)(num70 - num67);
		raiseLever.localRotation = localRotation3;
	}

	[Token(Token = "0x6000981")]
	[Address(RVA = "0x1B1EFF0", Offset = "0x1B1AFF0", Length = "0xC8")]
	private float _0024HlcEnV(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj = 0;
		object obj2 = _1 * _1;
		object obj4 = default;
		object obj3 = obj4 * obj4;
		object obj5 = default;
		float num = (float)obj5 * (float)obj5;
		object obj6 = obj2 + obj3;
		float num2 = handTravel * _2;
		float num3 = num + (float)obj6;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num4 = num2 / num3;
		// not recovered: Unmanaged memory load: [A1DE6C]
		float num5 = 0f;
		// not recovered: Unmanaged memory load: [A1DE6C]
		if (!(num4 < 0f))
		{
			// not recovered: Unmanaged memory load: [A1D790]
			num = 0f;
			// not recovered: Unmanaged memory load: [A1D790]
			bool flag = !(num4 > 0f);
			num5 = num4;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [A1D790]
				num5 = 0f;
			}
		}
		// not recovered: Method not found @3AE3EC0
		float num6 = num5;
		// not recovered: Unmanaged memory load: [A1DB54]
		return num6 * 0f;
	}

	[Token(Token = "0x6000982")]
	[Address(RVA = "0x1B1ED20", Offset = "0x1B1AD20", Length = "0x174")]
	private Vector3 _0024msmhhr()
	{
		Vector3 result;
		if ((object)cradle != null)
		{
			Vector3 position = cradle.position;
			if ((object)muzzle != null)
			{
				Vector3 position2 = muzzle.position;
				bool flag = Physics.Linecast((Vector3)0, (Vector3)0, out var hitInfo, 1, QueryTriggerInteraction.Ignore);
				bool flag2 = !flag;
				result = (Vector3)flag;
				if (flag2)
				{
					goto IL_01b0;
				}
				Collider collider = hitInfo.collider;
				if ((object)collider != null)
				{
					Transform transform = collider.transform;
					if ((object)swivel != null)
					{
						Transform parent = swivel.parent;
						if ((object)transform != null)
						{
							bool flag3 = transform.IsChildOf(parent);
							bool flag4 = !flag3;
							object obj = !flag4;
							result = (Vector3)flag3;
							if (obj == null)
							{
								if ((object)muzzle == null)
								{
									goto IL_0183;
								}
								result = muzzle.forward;
							}
							goto IL_01b0;
						}
					}
				}
			}
		}
		goto IL_0183;
		IL_01b0:
		return result;
		IL_0183:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000983")]
	[Address(RVA = "0x1B1EAD8", Offset = "0x1B1AAD8", Length = "0x248")]
	public void _0024biKqZR()
	{
		_0024qoQPRs = false;
		_0024RENMhy = false;
		_0024thUcsg = false;
		float time = Time.time;
		_0024fJFhLV = time;
		_0024aNJxkG = kick;
		object obj = _0024TccMyN + 628;
		float num = base._0024tBdniA;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num2 = num * 0f;
		// not recovered: Method not found @3AE3E00
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 * obj4;
		object obj5 = obj + obj2;
		obj = obj5;
		_0024TLdIjn = 1f;
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [A1DF18]
		Vector3 vector = (Vector3)(time2 + 0);
		_0024QoDvjy = (float)vector;
		if ((bool)openClip)
		{
			Vector3 position = breech.position;
			AudioClip clip = openClip;
			// not recovered: Unmanaged memory load: [A1D960]
			AudioSource.PlayClipAtPoint(clip, vector, 0f);
		}
		GunFX._0024qxmdLu(muzzle, flashSize);
		Vector3 position2 = muzzle.position;
		Vector3 forward = muzzle.forward;
		float num3 = flashSize;
		float num4 = flashSize;
		// not recovered: Unmanaged memory load: [A1D790]
		GunFX._0024WUTaxL((Vector3)num3, (Vector3)num4, 8, 0f);
		if ((bool)shotClip)
		{
			// not recovered: Unmanaged memory load: [A1DEBC]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [A1DF60]
			float num6 = UnityEngine.Random.Range(num5, 0f);
			float pitch = shotPitch * num6;
			_0024VVNSuW.pitch = pitch;
			_0024VVNSuW.PlayOneShot(shotClip, volume);
		}
	}

	[Token(Token = "0x6000984")]
	[Address(RVA = "0x1B1C870", Offset = "0x1B18870", Length = "0x70")]
	public void _0024yyjnpy(float _1)
	{
		bool flag = (byte)(~(_0024qoQPRs ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null && ~(_0024IxJWDj ? 1u : 0u) != 0)
		{
			_0024RENMhy = true;
			_0024IxJWDj = true;
			float time = Time.time;
			_0024fJFhLV = time;
			_0024TLdIjn = 0f;
			_0024XHsUHI = _1;
			AudioClip _2 = roundClip;
			// not recovered: Unmanaged memory load: [A1DCF0]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D790]
			_0024SoBBha(_2, num, 0f);
		}
	}

	[Token(Token = "0x6000985")]
	[Address(RVA = "0x1B1C6F8", Offset = "0x1B186F8", Length = "0x48")]
	public void _0024RtdQhz()
	{
		if (~(_0024qoQPRs ? 1u : 0u) != 0)
		{
			_0024thUcsg = false;
			_0024qoQPRs = true;
			float time = Time.time;
			_0024fJFhLV = time;
			_0024SoBBha(loadClip, 1f, 1f);
		}
	}

	[Token(Token = "0x6000986")]
	[Address(RVA = "0x1B165E0", Offset = "0x1B125E0", Length = "0x80")]
	public void _0024SyFQiE(bool _1, bool _2)
	{
		bool flag = !_0024qoQPRs;
		object obj = !flag;
		object obj2 = obj ^ _1;
		object obj3 = obj2 & 1;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			bool flag3 = !_0024IxJWDj;
			object obj5 = !flag3;
			if ((nint)obj5 == (_2 ? 1 : 0))
			{
				return;
			}
		}
		float time = Time.time;
		float num = time - _0024fJFhLV;
		if (!((double)num < 1.5))
		{
			_0024RENMhy = _2;
			_0024qoQPRs = _1;
			_0024IxJWDj = _2;
			_0024thUcsg = false;
			_0024TLdIjn = 1f;
		}
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0x1B1F0B8", Offset = "0x1B1B0B8", Length = "0xD0")]
	private void _0024SoBBha(AudioClip _1, float _2, float _3)
	{
		if ((bool)_1 && _0024syyHkv.isActiveAndEnabled)
		{
			_0024syyHkv.pitch = _2;
			_0024syyHkv.PlayOneShot(_1, _3);
		}
	}

	[Token(Token = "0x6000988")]
	[Address(RVA = "0x1B1F188", Offset = "0x1B1B188", Length = "0x148")]
	public TankGun()
	{
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj = 0;
		object obj2 = this + 328;
		// not recovered: Unmanaged memory load: [A216C0]
		obj2 = 0;
		// not recovered: Unmanaged memory load: [A1C4D8]
		rearArc = 0f;
		leverSwing = 90f;
		_0024qoQPRs = true;
		pushDepth = 0.36f;
		// not recovered: Unmanaged memory load: [A1D450]
		ramTime = 0f;
		_0024fJFhLV = -9f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int[] array = default;
		if (array.Length != 0)
		{
			bool flag = array.Length == 1;
			array[0] = -1;
			if (!flag)
			{
				object obj3 = this + 560;
				// not recovered: Unmanaged memory load: [3CD47E0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD5768]
				object obj5 = 0;
				array[1] = -1;
				_0024NlszqV = array;
				// not recovered: Method not found @1833880
				// not recovered: Unknown call target operand: "SzArrayNew"
				float[] array2 = default;
				_0024edIQoM = array2;
				object obj6 = this + 568;
				// not recovered: Method not found @1833880
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool[] array3 = default;
				_0024qDeAnj = array3;
				object obj7 = this + 576;
				// not recovered: Method not found @1833880
				_0024uIxfTj = -9f;
				// not recovered: Unmanaged memory load: [A1D170]
				_0024TLdIjn = 0f;
				base._002Ector();
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
