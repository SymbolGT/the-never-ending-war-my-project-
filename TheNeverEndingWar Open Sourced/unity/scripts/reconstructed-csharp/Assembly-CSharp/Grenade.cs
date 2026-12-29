using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000194")]
public class Grenade : MonoBehaviour
{
	[Token(Token = "0x4000FE0")]
	[FieldOffset(Offset = "0x20")]
	public Transform pin;

	[Token(Token = "0x4000FE1")]
	[FieldOffset(Offset = "0x28")]
	public Transform spoon;

	[CompilerGenerated]
	[Token(Token = "0x4000FE2")]
	[FieldOffset(Offset = "0x30")]
	private bool _0024ZQzLCc;

	[CompilerGenerated]
	[Token(Token = "0x4000FE3")]
	[FieldOffset(Offset = "0x31")]
	private bool _0024vwdDFB;

	[CompilerGenerated]
	[Token(Token = "0x4000FE4")]
	[FieldOffset(Offset = "0x34")]
	private float _0024CHgiDf;

	[CompilerGenerated]
	[Token(Token = "0x4000FE5")]
	[FieldOffset(Offset = "0x38")]
	private string _0024XbAEnF;

	[CompilerGenerated]
	[Token(Token = "0x4000FE6")]
	[FieldOffset(Offset = "0x40")]
	private int _0024lyJEQS;

	[CompilerGenerated]
	[Token(Token = "0x4000FE7")]
	[FieldOffset(Offset = "0x44")]
	private bool _0024GpYhQV;

	[CompilerGenerated]
	[Token(Token = "0x4000FE8")]
	[FieldOffset(Offset = "0x48")]
	private Rigidbody _0024Voekgc;

	[Token(Token = "0x4000FE9")]
	[FieldOffset(Offset = "0x50")]
	private float _0024QVbQzN;

	[Token(Token = "0x4000FEA")]
	[FieldOffset(Offset = "0x58")]
	private Transform _0024dkGRVP;

	[Token(Token = "0x4000FEB")]
	[FieldOffset(Offset = "0x60")]
	private Vector3 _0024bySkzQ;

	[Token(Token = "0x17000196")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CA9")]
		[Address(RVA = "0x19A8D1C", Offset = "0x19A4D1C", Length = "0x8")]
		get
		{
			return _0024ZQzLCc;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CAA")]
		[Address(RVA = "0x19A8D24", Offset = "0x19A4D24", Length = "0x8")]
		private set
		{
			_0024ZQzLCc = value;
		}
	}

	[Token(Token = "0x17000197")]
	public bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CAB")]
		[Address(RVA = "0x19A8D2C", Offset = "0x19A4D2C", Length = "0x8")]
		get
		{
			return _0024vwdDFB;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CAC")]
		[Address(RVA = "0x19A8D34", Offset = "0x19A4D34", Length = "0x8")]
		private set
		{
			_0024vwdDFB = value;
		}
	}

	[Token(Token = "0x17000198")]
	public float _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CAD")]
		[Address(RVA = "0x19A8D3C", Offset = "0x19A4D3C", Length = "0x8")]
		get
		{
			return _0024CHgiDf;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CAE")]
		[Address(RVA = "0x19A8D44", Offset = "0x19A4D44", Length = "0x8")]
		private set
		{
			_0024CHgiDf = value;
		}
	}

	[Token(Token = "0x17000199")]
	public string _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CAF")]
		[Address(RVA = "0x19A8D4C", Offset = "0x19A4D4C", Length = "0x8")]
		get
		{
			return _0024XbAEnF;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB0")]
		[Address(RVA = "0x19A8D54", Offset = "0x19A4D54", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700019A")]
	public int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CB1")]
		[Address(RVA = "0x19A8D5C", Offset = "0x19A4D5C", Length = "0x8")]
		get
		{
			return _0024lyJEQS;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB2")]
		[Address(RVA = "0x19A8D64", Offset = "0x19A4D64", Length = "0x8")]
		set
		{
			_0024lyJEQS = value;
		}
	}

	[Token(Token = "0x1700019B")]
	public bool _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CB3")]
		[Address(RVA = "0x19A8D6C", Offset = "0x19A4D6C", Length = "0x8")]
		get
		{
			return _0024GpYhQV;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB4")]
		[Address(RVA = "0x19A8D74", Offset = "0x19A4D74", Length = "0x8")]
		set
		{
			_0024GpYhQV = value;
		}
	}

	[Token(Token = "0x1700019C")]
	public Rigidbody _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CB5")]
		[Address(RVA = "0x19A8D7C", Offset = "0x19A4D7C", Length = "0x8")]
		get
		{
			return _0024Voekgc;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x19A8D84", Offset = "0x19A4D84", Length = "0x8")]
		private set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700019D")]
	public Vector3 _0024OrCBuW
	{
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x19A8EB4", Offset = "0x19A4EB4", Length = "0xEC")]
		get
		{
			if ((bool)_0024dkGRVP)
			{
				if ((object)_0024dkGRVP != null)
				{
					// not recovered: Unmanaged memory load: [3CD4968]
					object obj = 0;
					// not recovered: Method not found @1E45870
					UnityEngine.Object obj2 = default;
					if (!obj2)
					{
						goto IL_0102;
					}
					if ((object)obj2 != null)
					{
						return (Vector3)((Renderer)obj2).bounds;
					}
				}
			}
			else
			{
				bool flag = (UnityEngine.Object)null;
				bool flag2 = !flag;
				object obj3 = !flag2;
				if (obj3 == null)
				{
					goto IL_0102;
				}
			}
			goto IL_0140;
			IL_0102:
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				return transform.position;
			}
			goto IL_0140;
			IL_0140:
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x1700019E")]
	public float _0024IVYkWz
	{
		[Token(Token = "0x6000CBE")]
		[Address(RVA = "0x19A979C", Offset = "0x19A579C", Length = "0x30")]
		get
		{
			float time = Time.time;
			float num = time - _0024QVbQzN;
			return _0024CHgiDf - num;
		}
	}

	[Token(Token = "0x6000CB7")]
	[Address(RVA = "0x19A8D8C", Offset = "0x19A4D8C", Length = "0x128")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 72;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		float time = Time.time;
		// not recovered: Unmanaged memory load: [v74 @ X20_v4-28]
		if ((bool)(UnityEngine.Object)0)
		{
			Vector3 localPosition = pin.localPosition;
			_0024bySkzQ = (Vector3)time;
			// not recovered: Unmanaged memory load: [3CD5108]
			object obj4 = 0;
			// not recovered: Method not found @1E45A58
			UnityEngine.Object obj5 = default;
			Transform transform2;
			if ((bool)obj5)
			{
				Transform transform = ((Component)obj5).transform;
				transform2 = transform;
			}
			else
			{
				transform2 = pin;
			}
			object obj6 = this + 88;
			obj6 = transform2;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000CB9")]
	[Address(RVA = "0x19A8FA0", Offset = "0x19A4FA0", Length = "0xD8")]
	public void _0024JtrjvR(Vector3 _1)
	{
		if ((bool)pin)
		{
			pin.localPosition = _0024bySkzQ;
			Vector3 position = pin.position;
			Vector3 position2 = _1 + _0024bySkzQ;
			pin.position = position2;
		}
	}

	[Token(Token = "0x6000CBA")]
	[Address(RVA = "0x19A9078", Offset = "0x19A5078", Length = "0x9C")]
	public Transform _0024zGZDxA()
	{
		object obj = this + 32;
		_ = 1;
		obj = 0;
		// not recovered: Method not found @1833880
		if ((bool)(UnityEngine.Object)obj)
		{
			if (obj == null)
			{
				return (Transform)(object)new NullReferenceException();
			}
			((Transform)obj).SetParent((Transform)null, true);
		}
		return (Transform)obj;
	}

	[Token(Token = "0x6000CBB")]
	[Address(RVA = "0x19A9114", Offset = "0x19A5114", Length = "0xE8")]
	public void _0024jFwhUY()
	{
		if (!_0024Voekgc)
		{
			return;
		}
		if ((object)_0024Voekgc != null)
		{
			_0024Voekgc.isKinematic = true;
			// not recovered: Unmanaged memory load: [3CD63C0]
			object obj = 0;
			// not recovered: Method not found @1E46204
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v99 @ X0_v13+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v99 @ X0_v13+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj4 = obj2 + 32;
				object obj5 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj6 = !flag;
					if (obj6 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v111 @ X21_v6+v146 @ X20_v9*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v111 @ X21_v6+v146 @ X20_v9*8]
						((Collider)0).enabled = false;
						// not recovered: Unmanaged memory load: [v99 @ X0_v13+18]
						obj3 = 0;
						obj5++;
						object obj7 = obj5;
						// not recovered: Unmanaged memory load: [v99 @ X0_v13+18]
						if ((nint)obj7 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_016b;
				}
				goto IL_0179;
			}
		}
		goto IL_016b;
		IL_016b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0179;
		IL_0179:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CBC")]
	[Address(RVA = "0x19A91FC", Offset = "0x19A51FC", Length = "0x12C")]
	public void _0024QJlLSZ()
	{
		if (~(_0024ZQzLCc ? 1u : 0u) != 0)
		{
			object obj = this + 32;
			_ = 1;
			if ((bool)(UnityEngine.Object)obj)
			{
				Transform transform = base.transform;
				Vector3 right = transform.right;
				Transform transform2 = base.transform;
				object obj3 = default;
				object obj2 = obj3;
				// not recovered: Unmanaged memory load: [A1D90C]
				object obj4 = obj2 * 0;
				object obj6 = default;
				object obj5 = obj6;
				// not recovered: Unmanaged memory load: [A1D90C]
				object obj7 = obj5 * 0;
				Vector3 vector2 = default;
				Vector3 vector = vector2;
				// not recovered: Unmanaged memory load: [A1D90C]
				object obj8 = vector * 0;
				Vector3 up = transform2.up;
				// not recovered: Unmanaged memory load: [A1D90C]
				nint num = 0;
				// not recovered: Unmanaged memory load: [A1DF3C]
				object obj9 = num * 0;
				object obj10 = obj6;
				// not recovered: Unmanaged memory load: [A1DF3C]
				object obj11 = obj10 * 0;
				object obj12 = obj3;
				// not recovered: Unmanaged memory load: [A1DF3C]
				object obj13 = obj12 * 0;
				vector2 = (Vector3)(obj8 + obj9);
				obj6 = obj7 + obj11;
				obj3 = obj4 + obj13;
				_0024JyNecR(pin, vector2, 4f);
			}
			obj = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000CBD")]
	[Address(RVA = "0x19A94FC", Offset = "0x19A54FC", Length = "0x2A0")]
	public void _0024zfiBVV(Vector3 _1, Vector3 _2, float _3)
	{
		_0024CHgiDf = _3;
		_0024vwdDFB = _0024ZQzLCc;
		float num = (_0024QVbQzN = Time.time);
		bool flag = (byte)(~(_0024vwdDFB ? 1u : 0u)) != 0;
		Vector3 angularVelocity = _2;
		if (!flag)
		{
			object obj = this + 40;
			bool flag2 = (UnityEngine.Object)obj;
			bool flag3 = !flag2;
			angularVelocity = _2;
			if (!flag3)
			{
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					Vector3 up = transform.up;
					Transform transform2 = base.transform;
					if ((object)transform2 != null)
					{
						// not recovered: Unmanaged memory load: [A1D90C]
						object obj3 = default;
						object obj2 = obj3 * 0;
						double num2 = (double)obj3 * 1.5;
						// not recovered: Unmanaged memory load: [A1D90C]
						object obj5 = default;
						object obj4 = obj5 * 0;
						double num3 = (double)obj5 * 1.5;
						// not recovered: Unmanaged memory load: [A1D90C]
						object obj6 = _1 * 0;
						float num4 = num * 1.5f;
						double num5 = (double)obj2 + num2;
						double num6 = (double)obj4 + num3;
						float num7 = (float)obj6 + num4;
						Vector3 right = transform2.right;
						float num8 = num4;
						// not recovered: Unmanaged memory load: [A1D960]
						float num9 = num8 * 0f;
						// not recovered: Unmanaged memory load: [A1D960]
						object obj7 = obj6 * 0;
						// not recovered: Unmanaged memory load: [A1D960]
						object obj8 = obj2 * 0;
						Vector3 _4 = (Vector3)(num7 + num9);
						double num10 = num6 + (double)obj7;
						double num11 = num5 + (double)obj8;
						_0024JyNecR(spoon, _4, 6f);
						obj = 0;
						// not recovered: Method not found @1833880
						angularVelocity = _2;
						goto IL_0414;
					}
				}
				goto IL_03b5;
			}
		}
		goto IL_0414;
		IL_0414:
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj9 = 0;
		// not recovered: Method not found @1E46280
		object obj10 = default;
		if (obj10 == null)
		{
			goto IL_03b5;
		}
		// not recovered: Unmanaged memory load: [v126 @ X0_v5+18]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v126 @ X0_v5+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_02d3;
		}
		object obj12 = obj10 + 32;
		object obj13 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
			object obj14 = !flag4;
			if (obj14 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v150 @ X24_v4+v208 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v150 @ X24_v4+v208 @ X21_v6*8]
				((Collider)0).enabled = true;
				// not recovered: Unmanaged memory load: [v126 @ X0_v5+18]
				obj11 = 0;
				obj13++;
				object obj15 = obj13;
				// not recovered: Unmanaged memory load: [v126 @ X0_v5+18]
				if ((nint)obj15 < 0)
				{
					continue;
				}
				goto IL_02d3;
			}
			goto IL_03b5;
		}
		goto IL_03c3;
		IL_03b5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03c3;
		IL_03c3:
		throw new IndexOutOfRangeException();
		IL_02d3:
		bool flag5 = (byte)(~(_0024vwdDFB ? 1u : 0u)) != 0;
		object obj16 = !flag5;
		if (obj16 == null)
		{
		}
		if (!_0024Voekgc)
		{
			return;
		}
		if ((object)_0024Voekgc != null)
		{
			_0024Voekgc.isKinematic = false;
			if ((object)_0024Voekgc != null)
			{
				_0024Voekgc.linearVelocity = _1;
				if ((object)_0024Voekgc != null)
				{
					_0024Voekgc.angularVelocity = angularVelocity;
					return;
				}
			}
		}
		goto IL_03b5;
	}

	[Token(Token = "0x6000CBF")]
	[Address(RVA = "0x19A9328", Offset = "0x19A5328", Length = "0x1D4")]
	public static void _0024JyNecR(Transform _1, Vector3 _2, float _3)
	{
		_1.SetParent(null, worldPositionStays: true);
		GameObject gameObject = _1.gameObject;
		// not recovered: Unmanaged memory load: [3CD5380]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		// not recovered: Unmanaged memory load: [A1DE4C]
		Rigidbody rigidbody = default;
		rigidbody.mass = 0f;
		rigidbody.linearVelocity = _2;
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Vector3 vector = (rigidbody.angularVelocity = _2 * 12.0);
		GameObject gameObject2 = _1.gameObject;
		// not recovered: Unmanaged memory load: [3CD5370]
		object obj2 = 0;
		// not recovered: Method not found @1E8AC94
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v193 @ X8_v11+98]
		object obj5 = 0;
		Vector3 lossyScale = _1.lossyScale;
		Vector3 vector3 = vector;
		// not recovered: Unmanaged memory load: [A1DF14]
		if (vector3 < (object)0)
		{
			// not recovered: Unmanaged memory load: [A1DF14]
			vector = (Vector3)0;
		}
		// not recovered: Unmanaged memory load: [A1DBD0]
		object obj6 = 0 / vector;
		// not recovered: Unmanaged memory load: [v116 @ X8_v12+C]
		Vector3 size = (Vector3)(0 * obj6);
		BoxCollider boxCollider = default;
		boxCollider.size = size;
		GameObject gameObject3 = _1.gameObject;
		gameObject3.layer = 2;
		GameObject obj7 = _1.gameObject;
		UnityEngine.Object.Destroy(obj7, _3);
	}

	[Token(Token = "0x6000CC0")]
	[Address(RVA = "0x19A97CC", Offset = "0x19A57CC", Length = "0x8")]
	public Grenade()
	{
	}
}
