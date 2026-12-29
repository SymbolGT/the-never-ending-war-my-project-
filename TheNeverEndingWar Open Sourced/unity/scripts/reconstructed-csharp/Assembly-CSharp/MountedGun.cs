using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000145")]
public class MountedGun : MonoBehaviour
{
	[Token(Token = "0x4000B3C")]
	[FieldOffset(Offset = "0x20")]
	public string title;

	[Token(Token = "0x4000B3D")]
	[FieldOffset(Offset = "0x28")]
	public Transform swivel;

	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x30")]
	public Transform cradle;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x38")]
	public Transform muzzle;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x40")]
	public Transform eject;

	[Token(Token = "0x4000B41")]
	[FieldOffset(Offset = "0x48")]
	public Transform leftHandle;

	[Token(Token = "0x4000B42")]
	[FieldOffset(Offset = "0x50")]
	public Transform rightHandle;

	[Token(Token = "0x4000B43")]
	[FieldOffset(Offset = "0x58")]
	public Transform bolt;

	[Token(Token = "0x4000B44")]
	[FieldOffset(Offset = "0x60")]
	public float boltTravel;

	[Token(Token = "0x4000B45")]
	[FieldOffset(Offset = "0x64")]
	public Vector2 yawLimit;

	[Token(Token = "0x4000B46")]
	[FieldOffset(Offset = "0x6C")]
	public Vector2 pitchLimit;

	[Token(Token = "0x4000B47")]
	[FieldOffset(Offset = "0x74")]
	public float fireRate;

	[Token(Token = "0x4000B48")]
	[FieldOffset(Offset = "0x78")]
	public float damage;

	[Token(Token = "0x4000B49")]
	[FieldOffset(Offset = "0x7C")]
	public float armorDamage;

	[Token(Token = "0x4000B4A")]
	[FieldOffset(Offset = "0x80")]
	public float spread;

	[Token(Token = "0x4000B4B")]
	[FieldOffset(Offset = "0x84")]
	public float range;

	[Token(Token = "0x4000B4C")]
	[FieldOffset(Offset = "0x88")]
	public float assist;

	[Token(Token = "0x4000B4D")]
	[FieldOffset(Offset = "0x8C")]
	public float kick;

	[Token(Token = "0x4000B4E")]
	[FieldOffset(Offset = "0x90")]
	public float flashSize;

	[Token(Token = "0x4000B4F")]
	[FieldOffset(Offset = "0x94")]
	public float casingSize;

	[Token(Token = "0x4000B50")]
	[FieldOffset(Offset = "0x98")]
	public int soundKind;

	[Token(Token = "0x4000B51")]
	[FieldOffset(Offset = "0xA0")]
	public AudioClip shotClip;

	[Token(Token = "0x4000B52")]
	[FieldOffset(Offset = "0xA8")]
	public float shotPitch;

	[Range(0f, 2f)]
	[Token(Token = "0x4000B53")]
	[FieldOffset(Offset = "0xAC")]
	public float volume;

	[Token(Token = "0x4000B54")]
	[FieldOffset(Offset = "0xB0")]
	public float heatPerShot;

	[Token(Token = "0x4000B55")]
	[FieldOffset(Offset = "0xB4")]
	public float coolRate;

	[Token(Token = "0x4000B56")]
	[FieldOffset(Offset = "0xB8")]
	public float follow;

	[CompilerGenerated]
	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024tBdniA;

	[CompilerGenerated]
	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024kdnyfC;

	[CompilerGenerated]
	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024hnxZor;

	[CompilerGenerated]
	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024ayYGKe;

	[CompilerGenerated]
	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0xCC")]
	private bool _0024rUBKVh;

	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0xD0")]
	private Quaternion _0024sMUJLK;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0xE0")]
	private Quaternion _0024oMtmrm;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0xF0")]
	private Vector3 _0024bPkPBR;

	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0xFC")]
	private Vector3 _0024zsZEQD;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0x108")]
	private float _0024yVCIWk;

	[Token(Token = "0x4000B61")]
	[FieldOffset(Offset = "0x10C")]
	private float _0024SdJKhc;

	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x110")]
	private float _0024oODdZt;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x114")]
	private float _0024NEjUMo;

	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x118")]
	private float _0024MsZSbm;

	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x120")]
	private AudioSource[] _0024sUTZbr;

	[Token(Token = "0x4000B66")]
	[FieldOffset(Offset = "0x128")]
	private int _0024bNdGcU;

	[Token(Token = "0x17000128")]
	public float _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0x1B122B4", Offset = "0x1B0E2B4", Length = "0x8")]
		get
		{
			return _0024tBdniA;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008FC")]
		[Address(RVA = "0x1B122BC", Offset = "0x1B0E2BC", Length = "0x8")]
		protected set
		{
			_0024tBdniA = value;
		}
	}

	[Token(Token = "0x17000129")]
	public float _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FD")]
		[Address(RVA = "0x1B122C4", Offset = "0x1B0E2C4", Length = "0x8")]
		get
		{
			return _0024kdnyfC;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008FE")]
		[Address(RVA = "0x1B122CC", Offset = "0x1B0E2CC", Length = "0x8")]
		protected set
		{
			_0024kdnyfC = value;
		}
	}

	[Token(Token = "0x1700012A")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x1B122D4", Offset = "0x1B0E2D4", Length = "0x8")]
		get
		{
			return _0024hnxZor;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000900")]
		[Address(RVA = "0x1B122DC", Offset = "0x1B0E2DC", Length = "0x8")]
		private set
		{
			_0024hnxZor = value;
		}
	}

	[Token(Token = "0x1700012B")]
	public float _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000901")]
		[Address(RVA = "0x1B122E4", Offset = "0x1B0E2E4", Length = "0x8")]
		get
		{
			return _0024ayYGKe;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000902")]
		[Address(RVA = "0x1B122EC", Offset = "0x1B0E2EC", Length = "0x8")]
		private set
		{
			_0024ayYGKe = value;
		}
	}

	[Token(Token = "0x1700012C")]
	public bool _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000903")]
		[Address(RVA = "0x1B122F4", Offset = "0x1B0E2F4", Length = "0x8")]
		get
		{
			return _0024rUBKVh;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x1B122FC", Offset = "0x1B0E2FC", Length = "0x8")]
		private set
		{
			_0024rUBKVh = value;
		}
	}

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x1B12304", Offset = "0x1B0E304", Length = "0x1F8")]
	protected virtual void Awake()
	{
		Quaternion localRotation = swivel.localRotation;
		Quaternion quaternion = default;
		_0024sMUJLK = quaternion;
		Quaternion localRotation2 = cradle.localRotation;
		_0024oMtmrm = quaternion;
		Vector3 localPosition = cradle.localPosition;
		_0024bPkPBR = (Vector3)quaternion;
		if ((bool)bolt)
		{
			Vector3 localPosition2 = bolt.localPosition;
			_0024zsZEQD = (Vector3)quaternion;
		}
		// not recovered: Unmanaged memory load: [3CD4EF8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		AudioSource[] array = default;
		_0024sUTZbr = array;
		object obj2 = this + 288;
		// not recovered: Method not found @1833880
		AudioSource[] array2 = _0024sUTZbr;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj3 = 0;
		object obj4 = 32;
		object obj5 = 0;
		AudioSource audioSource = default;
		while (true)
		{
			if ((nint)obj5 < array2.Length)
			{
				GameObject gameObject = muzzle.gameObject;
				// not recovered: Method not found @1E8AC94
				audioSource.spatialBlend = 1f;
				audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
				audioSource.minDistance = 3.5f;
				audioSource.maxDistance = 260f;
				audioSource.dopplerLevel = 0f;
				audioSource.playOnAwake = false;
				AudioSource[] array3 = _0024sUTZbr;
				bool flag = (nint)obj5 < array3.Length;
				object obj6 = !flag;
				if (obj6 != null)
				{
					break;
				}
				object obj7 = (object)array3 + obj5;
				object obj8 = (object)array3 + obj4;
				// not recovered: Method not found @1833880
				array2 = _0024sUTZbr;
				obj5++;
				obj4 += 8;
				bool flag2 = _0024sUTZbr == null;
				object obj9 = !flag2;
				if (obj9 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x1B124FC", Offset = "0x1B0E4FC", Length = "0x160")]
	public Transform _0024eTsRbP(Vector3 _1, float _2)
	{
		object obj = this + 72;
		if (obj != null)
		{
			Vector3 position = ((Transform)obj).position;
			object obj2 = this + 80;
			if (obj2 != null)
			{
				object obj3 = _1 - _1;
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
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj13 = _1 - obj10;
				object obj14 = obj5 - obj11;
				object obj15 = obj7 - obj6;
				object obj16 = obj13 * obj13;
				object obj17 = obj14 * obj14;
				object obj18 = obj16 + obj17;
				object obj19 = obj15 * obj15;
				object obj20 = obj19 + obj18;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj21 = ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20)) ? obj20 : obj12);
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_2))
				{
					return null;
				}
				return (Transform)((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20)) ? obj2 : obj);
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x1B1265C", Offset = "0x1B0E65C", Length = "0x4")]
	public virtual Transform _0024lGBLTs(int _1, Vector3 _2, float _3)
	{
		return _0024eTsRbP(_2, _3);
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x1B12660", Offset = "0x1B0E660", Length = "0x4")]
	public virtual void _0024pQqBOp(int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000909")]
	[Address(RVA = "0x1B12664", Offset = "0x1B0E664", Length = "0x4")]
	public virtual void _0024tKhKjt(int _1)
	{
	}

	[Token(Token = "0x600090A")]
	[Address(RVA = "0x1B12668", Offset = "0x1B0E668", Length = "0x8")]
	public virtual bool _0024YgXHUV(int _1)
	{
		return true;
	}

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x1B12670", Offset = "0x1B0E670", Length = "0x18")]
	public virtual Transform _0024ZtotNj(int _1)
	{
		if (_1 == 0)
		{
			object obj = 72;
		}
		else
		{
			object obj = 80;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+v15 @ X8_v2]
		return (Transform)0;
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x1B12688", Offset = "0x1B0E688", Length = "0x180")]
	public void _0024bFEnkE(Vector3 _1)
	{
		Transform parent = swivel.parent;
		Vector3 position = cradle.position;
		object obj2 = default;
		object obj = obj2 - obj2;
		object obj4 = default;
		object obj3 = obj4 - obj4;
		Vector3 vector = _1 - _1;
		Vector3 vector2 = parent.InverseTransformDirection(vector);
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		Vector3 vector3 = _0024sMUJLK * vector;
		object obj5 = _0024sMUJLK * _0024sMUJLK;
		object obj6 = obj3 * obj3;
		object obj7 = obj * obj;
		object obj8 = obj5 + obj6;
		object obj9 = obj7 + obj8;
		// not recovered: Unmanaged memory load: [A1D9A0]
		if ((nint)obj9 < 0)
		{
			return;
		}
		// not recovered: Method not found @3AE3E50
		Quaternion quaternion2 = _0024sMUJLK;
		// not recovered: Unmanaged memory load: [A1DB54]
		Vector2 vector4 = (Vector2)(quaternion2 * 0);
		Vector2 vector5 = yawLimit;
		if (vector4 >= yawLimit)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+68]
			vector5 = (Vector2)0;
			// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+68]
			object obj10 = vector4 - 0;
			bool flag = (nint)obj10 < 0;
			bool flag2 = obj10 == null;
			// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+68]
			object obj11 = vector4 ^ 0;
			object obj12 = vector4 ^ obj10;
			object obj13 = obj11 & obj12;
			bool flag3 = (nint)obj13 < 0;
			bool flag4 = flag == flag3;
			object obj14 = !flag4;
			object obj15 = obj14 | flag2;
			object obj16 = ~obj15;
			if (obj16 == null)
			{
				vector5 = vector4;
			}
		}
		_0024yVCIWk = (float)vector5;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj17 = 0;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Method not found @3AE3E50
		// not recovered: Unmanaged memory load: [A1DB54]
		Vector2 vector6 = (Vector2)(obj3 * 0);
		Vector2 vector7 = pitchLimit;
		if (vector6 >= pitchLimit)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+70]
			bool flag5 = vector6 <= (object)0;
			vector7 = vector6;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (MountedGun)+70]
				vector7 = (Vector2)0;
			}
		}
		_0024SdJKhc = (float)vector7;
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x1B12808", Offset = "0x1B0E808", Length = "0x10")]
	public virtual void _0024bAqgeZ(float _1, float _2, bool _3)
	{
		_0024yVCIWk = _1;
		_0024SdJKhc = _2;
		_0024hnxZor = _3;
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x1B12818", Offset = "0x1B0E818", Length = "0x8")]
	public virtual void _0024KGZJAL()
	{
		_0024hnxZor = false;
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x1B12820", Offset = "0x1B0E820", Length = "0x3C")]
	public virtual void _0024FGQeVw(Vector3 _1, int _2, Vector3 _3)
	{
		if (_2 >= 1)
		{
			if (_2 == 1)
			{
			}
			if (_2 == 1)
			{
			}
			if (_2 == 1)
			{
			}
			Vector3 _4 = _1 + 128;
			_0024bFEnkE(_4);
		}
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x1B1285C", Offset = "0x1B0E85C", Length = "0x588")]
	public virtual void _0024sKuidP(float _1, bool _2, bool _3, Vector3 _4)
	{
		float num = follow * _1;
		object obj = 0f - num;
		// not recovered: Method not found @3AE3DA0
		float num2 = _0024yVCIWk - _0024tBdniA;
		double num3 = 1.0 - (double)obj;
		float num4 = num2 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num5 = num4 * 1.13587E+09f;
		float num6 = num2 - num5;
		bool flag = num6 < 0f;
		float num7 = 0f;
		if (!flag)
		{
			bool flag2 = num6 > 1.13587E+09f;
			float num8 = 1.13587E+09f;
			if (!flag2)
			{
				bool flag3 = !(num6 > 1.1274813E+09f);
				num8 = num6;
				num7 = num6;
				if (flag3)
				{
					goto IL_08e3;
				}
			}
			num7 = num8 + 3.2833536E+09f;
		}
		goto IL_08e3;
		IL_08e3:
		bool flag4 = num3 < 0.0;
		double num9 = 0.0;
		if (!flag4)
		{
			bool flag5 = !(num3 > 1.0);
			num9 = num3;
			if (!flag5)
			{
				num9 = 1.0;
			}
		}
		double num10 = (double)num7 * num9;
		double num11 = (double)_0024tBdniA + num10;
		_0024tBdniA = (float)num11;
		if (yawLimit > (object)3274899456L)
		{
			bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num11) < System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref yawLimit);
			double num12 = (double)yawLimit;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+68]
				num12 = 0.0;
				double num13 = num11;
				// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+68]
				double num14 = num13 - 0.0;
				bool flag7 = num14 < 0.0;
				bool flag8 = num14 == 0.0;
				double num15 = num11;
				// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+68]
				object obj2 = num15 ^ 0;
				object obj3 = num11 ^ num14;
				object obj4 = obj2 & obj3;
				bool flag9 = (nint)obj4 < 0;
				bool flag10 = flag7 == flag9;
				object obj5 = !flag10;
				object obj6 = obj5 | flag8;
				object obj7 = ~obj6;
				if (obj7 == null)
				{
					num12 = num11;
				}
			}
			_0024tBdniA = (float)num12;
			num11 = num12;
		}
		bool flag11 = num3 < 0.0;
		double num16 = 0.0;
		if (!flag11)
		{
			bool flag12 = !(num3 > 1.0);
			num16 = num3;
			if (!flag12)
			{
				num16 = 1.0;
			}
		}
		object obj8 = this + 276;
		float num17 = _0024SdJKhc - _0024kdnyfC;
		float num18 = kick * _1;
		double num19 = (double)num17 * num16;
		double num20 = num11;
		// not recovered: Unmanaged memory load: [A1DFD0]
		double num21 = num20 * 0.0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		double num22 = (double)_0024kdnyfC + num19;
		float num23 = num18;
		// not recovered: Unmanaged memory load: [A1C7B0]
		float num24 = num23 * 0f;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		_0024kdnyfC = (float)num22;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FCMGE not yet implemented."
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [A1C7B0]
		object obj10 = obj9 + 0;
		object obj11 = ~num24;
		object obj12 = obj10 & obj11;
		obj8 = obj12;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+DC]
		double num25 = 0.0 * num19;
		object obj13 = _0024sMUJLK * obj12;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+DC]
		double num26 = 0.0 * num22;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D8]
		double num27 = 0.0 * num19;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+DC]
		object obj14 = 0 * obj12;
		double num28 = (double)_0024sMUJLK * num19;
		double num29 = num25 - (double)obj13;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D4]
		double num30 = 0.0 * num21;
		double num31 = num26 + num27;
		double num32 = (double)_0024sMUJLK * num21;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D8]
		double num33 = 0.0 * num21;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D4]
		object obj15 = 0 * obj12;
		double num34 = (double)obj14 + num28;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D4]
		double num35 = 0.0 * num22;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+D8]
		double num36 = 0.0 * num22;
		double num37 = num29 - num30;
		double num38 = num32 + num31;
		double num39 = num35 + num34;
		double num40 = num37 - num36;
		double num41 = num38 - (double)obj15;
		Quaternion localRotation = (Quaternion)(num39 - num33);
		swivel.localRotation = localRotation;
		float num42 = _0024kdnyfC;
		// not recovered: Unmanaged memory load: [A1DCA0]
		float num43 = num42 * 0f;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+EC]
		float num44 = 0f * num43;
		double num45 = (double)_0024oMtmrm * num40;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+E8]
		nint num46 = 0;
		// not recovered: Unmanaged memory load: [A1DCA0]
		object obj16 = num46 * 0;
		double num47 = (double)num44 + num45;
		// not recovered: Unmanaged memory load: [v59 @ X0_v1 (MountedGun)+E4]
		double num48 = 0.0 * num41;
		double num49 = num48 + num47;
		Quaternion quaternion3 = (Quaternion)(num49 - obj16);
		cradle.localRotation = quaternion3;
		Quaternion localRotation2 = cradle.localRotation;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v537 @ X8_v9+98]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v538 @ X8_v10+54]
		Vector3 vector = quaternion3 * (Vector3)0;
		float num50 = (float)quaternion3 * _0024NEjUMo;
		Vector3 localPosition = _0024bPkPBR + num50;
		cradle.localPosition = localPosition;
		if ((bool)bolt)
		{
			object obj20 = obj17;
			// not recovered: Unmanaged memory load: [v586 @ X8_v31+98]
			object obj21 = 0;
			// not recovered: Unmanaged memory load: [v567 @ X8_v32+54]
			object obj23 = default;
			object obj22 = 0 * obj23;
			Vector3 localPosition2 = _0024zsZEQD + obj22;
			bolt.localPosition = localPosition2;
		}
		bool flag13 = _0024rUBKVh;
		float num51 = coolRate * _1;
		float num52 = coolRate * _1;
		float num53 = 0f - num52;
		float num54 = 0f - _0024ayYGKe;
		bool flag14 = num54 < 0f;
		object obj24 = num54 ^ num54;
		object obj25 = num54 & obj24;
		bool flag15 = (nint)obj25 < 0;
		bool flag16 = flag14 == flag15;
		object obj26 = !flag16;
		object obj27 = ~obj26;
		float num55 = ((obj27 != null) ? num51 : num53);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num56 = _0024ayYGKe + num55;
		bool flag17 = num53 < num51;
		object obj28 = !flag17;
		float num57 = num53 - num51;
		bool flag18 = num57 == 0f;
		object obj29 = !flag18;
		object obj30 = obj28 & obj29;
		object obj31 = ~obj30;
		float num58 = (_0024ayYGKe = ((obj31 != null) ? 0f : num56));
		if (flag13 && (double)num58 < 0.25)
		{
			_0024rUBKVh = false;
			flag13 = false;
		}
		if (_2)
		{
			bool flag19 = !flag13;
			object obj32 = !flag19;
			bool flag20 = false;
			if (obj32 == null)
			{
				bool flag21 = !_3;
				flag20 = false;
				if (!flag21)
				{
					if (SpawnShield._0024TuhcKq)
					{
						flag20 = false;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD5540]
						object obj33 = 0;
						object obj34 = obj33;
						// not recovered: Unmanaged memory load: [v665 @ X0_v35+98]
						object obj35 = 0;
						// not recovered: Unmanaged memory load: [v766 @ X8_v26+14]
						bool flag22 = (nint)0 == 0;
						flag20 = flag22;
					}
				}
			}
			_0024hnxZor = flag20;
			if (!flag20)
			{
				return;
			}
		}
		else
		{
			bool flag23 = (byte)(~(_0024hnxZor ? 1u : 0u)) != 0;
			object obj36 = !flag23;
			if (obj36 == null)
			{
				return;
			}
		}
		float time = Time.time;
		if (!(time < _0024oODdZt))
		{
			float num59 = Time.time;
			float num60 = 1.1146363E+09f / fireRate;
			float num61 = _0024oODdZt + num60;
			float num62 = num61 - num59;
			bool flag24 = num62 < 0f;
			bool flag25 = num62 == 0f;
			object obj37 = num61 ^ num59;
			object obj38 = num61 ^ num62;
			object obj39 = obj37 & obj38;
			bool flag26 = (nint)obj39 < 0;
			bool flag27 = flag24 == flag26;
			object obj40 = !flag25;
			object obj41 = flag27 & obj40;
			object obj42 = ~obj41;
			if (obj42 == null)
			{
				num59 = num61;
			}
			_0024oODdZt = num59;
			_0024dywovg(_2, _4);
		}
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x1B12DE4", Offset = "0x1B0EDE4", Length = "0x5E0")]
	private void _0024dywovg(bool _1, Vector3 _2)
	{
		_0024MsZSbm = 1f;
		float num = _0024ayYGKe + heatPerShot;
		_0024NEjUMo = kick;
		_0024ayYGKe = num;
		if (!((double)num < 1.0))
		{
			_0024rUBKVh = true;
		}
		float num5;
		if ((object)muzzle != null)
		{
			Vector3 position = muzzle.position;
			if ((object)muzzle != null)
			{
				Vector3 forward = muzzle.forward;
				Vector3 vector = Gun._0024kTVAxs((Vector3)num, spread);
				AudioSource[] array = _0024sUTZbr;
				if (_0024sUTZbr != null)
				{
					object obj = _0024bNdGcU + 1;
					object obj2 = obj / array.Length;
					object obj3 = obj2 * array.Length;
					int num2 = (_0024bNdGcU = obj - obj3);
					bool flag = num2 < array.Length;
					object obj4 = !flag;
					if (obj4 != null)
					{
						goto IL_07ec;
					}
					object obj5 = _0024sUTZbr + num2;
					// not recovered: Unmanaged memory load: [A1DEBC]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DF60]
					float num4 = UnityEngine.Random.Range(num3, 0f);
					// not recovered: Unmanaged memory load: [v459 @ X8_v9+20]
					if ((nint)0 != 0)
					{
						float pitch = shotPitch * num4;
						// not recovered: Unmanaged memory load: [v459 @ X8_v9+20]
						((AudioSource)0).pitch = pitch;
						AudioSource[] array2 = _0024sUTZbr;
						if (_0024sUTZbr != null)
						{
							bool flag2 = _0024bNdGcU < array2.Length;
							object obj6 = !flag2;
							if (obj6 != null)
							{
								goto IL_07ec;
							}
							object obj7 = _0024sUTZbr + _0024bNdGcU;
							AudioClip clip;
							if ((bool)shotClip)
							{
								clip = shotClip;
							}
							else
							{
								AudioClip audioClip = _0024JmxsHp._0024XtHoSF(soundKind);
								clip = audioClip;
							}
							// not recovered: Unmanaged memory load: [v463 @ X8_v12+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v463 @ X8_v12+20]
								((AudioSource)0).PlayOneShot(clip, volume);
								GunFX._0024qxmdLu(muzzle, flashSize);
								bool flag3 = eject;
								bool flag4 = !flag3;
								num5 = kick;
								if (flag4)
								{
									goto IL_0440;
								}
								if ((object)eject != null)
								{
									Vector3 position2 = eject.position;
									if ((object)eject != null)
									{
										Quaternion rotation = eject.rotation;
										if ((object)eject != null)
										{
											Vector3 right = eject.right;
											// not recovered: Unmanaged memory load: [3CD4870]
											object obj8 = 0;
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											object obj9 = obj8;
											float num6 = kick;
											// not recovered: Unmanaged memory load: [A1DCE0]
											float num7 = num6 * 0f;
											// not recovered: Unmanaged memory load: [v702 @ X8_v32+98]
											object obj10 = 0;
											float num8 = flashSize * spread;
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											object obj11 = default;
											float num9 = (float)obj11 + num7;
											// not recovered: Unmanaged memory load: [v543 @ X8_v33+20]
											nint num10 = 0;
											// not recovered: Unmanaged memory load: [A1D960]
											object obj12 = num10 * 0;
											float num11 = (float)_2 + num8;
											// not recovered: Unmanaged memory load: [v543 @ X8_v33+18]
											object obj14 = default;
											object obj13 = 0 * obj14;
											float num12 = num11 + (float)obj13;
											float _3 = num9 + (float)obj12;
											GunFX._0024avmMYy((Vector3)flashSize, (Quaternion)flashSize, (Vector3)num12, _3, 0);
											num5 = kick;
											goto IL_0440;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_07de;
		IL_0715:
		UnityEngine.Object obj15 = default;
		Surface _4 = (obj15 ? GunFX._0024OAQeyG((Collider)obj15) : Surface.None);
		goto IL_08da;
		IL_07de:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07ec;
		IL_07a4:
		_4 = Surface.Flesh;
		goto IL_08da;
		IL_0440:
		WarNet._0024MNrMsc obj16 = WarNet._0024eLFBOr((Vector3)num, (Vector3)num, range, assist);
		string text = default;
		bool flag5 = text == null;
		object obj17 = !flag5;
		object obj18 = 0;
		UnityEngine.Object obj22 = default;
		if (obj17 == null)
		{
			object obj20 = default;
			object obj19 = obj20 & 1;
			bool flag6 = obj19 == null;
			object obj21 = !flag6;
			obj18 = 0;
			if (obj21 == null)
			{
				bool flag7 = obj22;
				obj18 = (flag7 ? 1 : 0) ^ 1;
			}
		}
		if (!_1)
		{
			goto IL_06ea;
		}
		// not recovered: Unmanaged memory load: [A1DCE0]
		Vector3 vector2 = (Vector3)(num * 0);
		float _5 = default;
		Minefield._0024FeUxZd((Vector3)num, (Vector3)num, _5);
		object obj24 = default;
		Vector3 _9 = default;
		if (text != null)
		{
			if (!WarNet._0024Xscigk(text))
			{
				goto IL_06ea;
			}
			object obj23 = obj24 & 1;
			float _6;
			if (obj23 != null)
			{
				// not recovered: Unmanaged memory load: [A1D754]
				_6 = 0f;
			}
			else
			{
				_6 = damage;
			}
			bool _7 = (byte)(obj24 & 1) != 0;
			WarNet._0024QUmAQT(text, _6, vector2, _7, _5: true);
			GorillaBodyRig _8 = WarNet._0024DgHuOq(text);
			Wounds._0024qRwTSV(_8, _9, (Vector3)num);
			object obj25 = obj18 & 1;
			bool flag8 = obj25 == null;
			object obj26 = !flag8;
			if (obj26 != null)
			{
				goto IL_0715;
			}
		}
		else
		{
			if (!obj22)
			{
				if ((bool)obj15)
				{
					bool flag9 = Drones._0024JKlNCh((Collider)obj15);
					bool flag10 = !flag9;
					object obj27 = !flag10;
					if (obj27 == null)
					{
						bool flag11 = Vehicles._0024NgUpLa((Collider)obj15, armorDamage);
					}
				}
				goto IL_06ea;
			}
			if ((object)obj22 == null)
			{
				goto IL_07de;
			}
			GorillaBodyRig _10 = ((TestDummy)obj22)._0024TuhcKq;
			Wounds._0024qRwTSV(_10, _9, (Vector3)num);
			bool _11 = (byte)(obj24 & 1) != 0;
			((TestDummy)obj22)._0024szNFds(damage, vector2, _11, true, false);
			object obj28 = obj18 & 1;
			bool flag12 = obj28 == null;
			object obj29 = !flag12;
			if (obj29 != null)
			{
				goto IL_0715;
			}
		}
		goto IL_07a4;
		IL_06ea:
		object obj30 = obj18 & 1;
		if (obj30 != null)
		{
			goto IL_0715;
		}
		goto IL_07a4;
		IL_07ec:
		throw new IndexOutOfRangeException();
		IL_08da:
		float _12 = 0f - num5;
		object obj31 = obj18 & 1;
		bool flag13 = obj31 == null;
		Vector3 vector3 = (Vector3)(0f - num);
		object obj32 = !flag13;
		object obj33 = ~obj32;
		if (obj33 == null)
		{
			float num13 = default;
			_12 = num13;
		}
		object obj34 = !_1;
		bool _13 = (byte)(1 & obj34) != 0;
		object obj35 = !flag13;
		object obj36 = ~obj35;
		if (obj36 == null)
		{
		}
		object obj37 = !flag13;
		object obj38 = ~obj37;
		Vector3 vector4 = default;
		Vector3 _14 = ((obj38 != null) ? vector3 : vector4);
		GunFX._0024hXsFGV((Vector3)num, _9, _14, _4, _5: true, _13, _7: true, _12);
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x1B1351C", Offset = "0x1B0F51C", Length = "0xAC")]
	public MountedGun()
	{
		// not recovered: Unmanaged memory load: [3CDB770]
		object obj = 0;
		object obj2 = this + 32;
		obj2 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1E7E0]
		yawLimit = (Vector2)0;
		boltTravel = 0.05f;
		// not recovered: Unmanaged memory load: [A21380]
		fireRate = 0f;
		// not recovered: Unmanaged memory load: [A1E130]
		range = 0f;
		casingSize = 1.4f;
		follow = 16f;
		// not recovered: Unmanaged memory load: [A1EC60]
		shotPitch = 0f;
		base._002Ector();
	}
}
