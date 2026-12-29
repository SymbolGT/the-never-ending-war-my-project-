using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000213")]
public class VestPickup : MonoBehaviour
{
	[Token(Token = "0x4001613")]
	[FieldOffset(Offset = "0x20")]
	public int variant;

	[Token(Token = "0x4001614")]
	[FieldOffset(Offset = "0x24")]
	public float armor;

	[Token(Token = "0x4001615")]
	[FieldOffset(Offset = "0x28")]
	public bool helmet;

	[Token(Token = "0x4001616")]
	[FieldOffset(Offset = "0x29")]
	public bool onStand;

	[Token(Token = "0x4001617")]
	[FieldOffset(Offset = "0x2C")]
	public float despawnAfter;

	[Token(Token = "0x4001618")]
	[FieldOffset(Offset = "0x30")]
	public float fadeTime;

	[CompilerGenerated]
	[Token(Token = "0x4001619")]
	[FieldOffset(Offset = "0x34")]
	private bool _0024nLdPcV;

	[Token(Token = "0x400161A")]
	[FieldOffset(Offset = "0x38")]
	public float settleSpeed;

	[Token(Token = "0x400161B")]
	[FieldOffset(Offset = "0x3C")]
	public float settleTime;

	[Token(Token = "0x400161C")]
	[FieldOffset(Offset = "0x40")]
	private Rigidbody _0024JOJKDS;

	[Token(Token = "0x400161D")]
	[FieldOffset(Offset = "0x48")]
	private BoxCollider _0024IraQTk;

	[Token(Token = "0x400161E")]
	[FieldOffset(Offset = "0x50")]
	private MaterialPropertyBlock _0024KLmzGV;

	[Token(Token = "0x400161F")]
	[FieldOffset(Offset = "0x58")]
	private float _0024NiHYeL = 1f;

	[Token(Token = "0x4001620")]
	[FieldOffset(Offset = "0x5C")]
	private float _0024ZUxOYE;

	[Token(Token = "0x4001621")]
	[FieldOffset(Offset = "0x60")]
	private bool _0024pTGTlc;

	[Token(Token = "0x4001622")]
	[FieldOffset(Offset = "0x64")]
	private float _0024VEksAa;

	[Token(Token = "0x4001623")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 _0024viEkEL;

	[Token(Token = "0x4001624")]
	[FieldOffset(Offset = "0x74")]
	private Vector3 _0024RnJSSj;

	[Token(Token = "0x4001625")]
	[FieldOffset(Offset = "0x80")]
	private Quaternion _0024VQrriR;

	[Token(Token = "0x4001626")]
	[FieldOffset(Offset = "0x90")]
	private Quaternion _0024xpkfBE;

	[Token(Token = "0x17000257")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600118F")]
		[Address(RVA = "0x1A28F18", Offset = "0x1A24F18", Length = "0x8")]
		get
		{
			return _0024nLdPcV;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001190")]
		[Address(RVA = "0x1A28F20", Offset = "0x1A24F20", Length = "0x8")]
		private set
		{
			_0024nLdPcV = value;
		}
	}

	[Token(Token = "0x6001191")]
	[Address(RVA = "0x1A28F28", Offset = "0x1A24F28", Length = "0xA0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD64C0]
		object obj2 = 0;
		// not recovered: Method not found @1E45870
		object obj3 = this + 64;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1E45870
		object obj5 = this + 72;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		float time = Time.time;
	}

	[Token(Token = "0x6001192")]
	[Address(RVA = "0x1A26FA0", Offset = "0x1A22FA0", Length = "0x124")]
	public void _0024VNvpob()
	{
		object obj = this + 64;
		_ = 0;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			Rigidbody rigidbody = default;
			_0024JOJKDS = rigidbody;
			// not recovered: Method not found @1833880
		}
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CD5398]
			object obj4 = 0;
			((Rigidbody)obj).isKinematic = true;
			// not recovered: Method not found @1E46280
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj7 = obj5 + 32;
				object obj8 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag3;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v120 @ X21_v8+v122 @ X20_v11*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v120 @ X21_v8+v122 @ X20_v11*8]
						((Collider)0).enabled = true;
						// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
						obj6 = 0;
						obj8++;
						object obj10 = obj8;
						// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
						if ((nint)obj10 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_01a3;
				}
				goto IL_01b1;
			}
		}
		goto IL_01a3;
		IL_01a3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b1;
		IL_01b1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001193")]
	[Address(RVA = "0x1A28FC8", Offset = "0x1A24FC8", Length = "0x128")]
	public void _0024oBrIbk()
	{
		object obj = this + 64;
		_ = 1;
		_ = 0;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			Rigidbody rigidbody = default;
			_0024JOJKDS = rigidbody;
			// not recovered: Method not found @1833880
		}
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CD63C0]
			object obj4 = 0;
			((Rigidbody)obj).isKinematic = true;
			// not recovered: Method not found @1E46204
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj7 = obj5 + 32;
				object obj8 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag3;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v120 @ X21_v8+v122 @ X20_v11*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v120 @ X21_v8+v122 @ X20_v11*8]
						((Collider)0).enabled = false;
						// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
						obj6 = 0;
						obj8++;
						object obj10 = obj8;
						// not recovered: Unmanaged memory load: [v110 @ X0_v13+18]
						if ((nint)obj10 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_01a3;
				}
				goto IL_01b1;
			}
		}
		goto IL_01a3;
		IL_01a3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b1;
		IL_01b1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001194")]
	[Address(RVA = "0x1A281C4", Offset = "0x1A241C4", Length = "0x198")]
	public void _0024tYomgm(Vector3 _1)
	{
		_0024nLdPcV = false;
		_0024pTGTlc = false;
		float time = Time.time;
		object obj = this + 64;
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj2 = 0;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj4 = 0;
			// not recovered: Method not found @1E45870
			Rigidbody rigidbody = default;
			_0024JOJKDS = rigidbody;
			// not recovered: Method not found @1833880
		}
		// not recovered: Method not found @1E46280
		object obj5 = default;
		if (obj5 == null)
		{
			goto IL_020d;
		}
		// not recovered: Unmanaged memory load: [v87 @ X0_v9+18]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X0_v9+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0172;
		}
		object obj7 = obj5 + 32;
		object obj8 = 0;
		while (true)
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj9 = !flag3;
			if (obj9 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v155 @ X22_v7+v172 @ X21_v9*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v155 @ X22_v7+v172 @ X21_v9*8]
				((Collider)0).enabled = true;
				// not recovered: Unmanaged memory load: [v87 @ X0_v9+18]
				obj6 = 0;
				obj8++;
				object obj10 = obj8;
				// not recovered: Unmanaged memory load: [v87 @ X0_v9+18]
				if ((nint)obj10 < 0)
				{
					continue;
				}
				goto IL_0172;
			}
			goto IL_020d;
		}
		goto IL_021b;
		IL_0172:
		if (obj != null)
		{
			((Rigidbody)obj).isKinematic = false;
			if (obj != null)
			{
				((Rigidbody)obj).linearVelocity = _1;
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				if (obj != null)
				{
					Vector3 angularVelocity = _1 + _1;
					((Rigidbody)obj).angularVelocity = angularVelocity;
					return;
				}
			}
		}
		goto IL_020d;
		IL_021b:
		throw new IndexOutOfRangeException();
		IL_020d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_021b;
	}

	[Token(Token = "0x6001195")]
	[Address(RVA = "0x1A290F0", Offset = "0x1A250F0", Length = "0x2F8")]
	private void Update()
	{
		bool flag = (byte)(~(onStand ? 1u : 0u)) != 0;
		object obj = !flag;
		float _;
		double num;
		if (obj != null || ~(_0024nLdPcV ? 1u : 0u) == 0)
		{
			bool flag2 = !((double)_0024NiHYeL < 1.0);
			_ = 1f;
			double num2 = default;
			num = num2;
			if (flag2)
			{
				goto IL_0075;
			}
		}
		else
		{
			float time = Time.time;
			float num3 = time - _0024ZUxOYE;
			float num4 = despawnAfter - num3;
			bool flag3 = num4 < 0f;
			object obj2 = !flag3;
			bool flag4 = num4 == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag4;
			if (obj4 != null)
			{
				GameObject obj5 = gameObject;
				UnityEngine.Object.Destroy(obj5);
				return;
			}
			if (!(num4 < fadeTime))
			{
				bool flag5 = !((double)_0024NiHYeL < 1.0);
				num = 1.0;
				if (flag5)
				{
					goto IL_0075;
				}
			}
			float num5 = num4 / fadeTime;
			bool flag6 = num5 < 0f;
			_ = 0f;
			if (!flag6)
			{
				bool flag7 = !((double)num5 > 1.0);
				_ = num5;
				if (!flag7)
				{
					_ = 1f;
				}
			}
		}
		_0024ZiZuwC(_);
		num = 1.0;
		goto IL_0075;
		IL_0075:
		bool flag8 = (byte)(~(_0024nLdPcV ? 1u : 0u)) != 0;
		object obj6 = !flag8;
		if (obj6 != null || !_0024JOJKDS)
		{
			return;
		}
		if (~(_0024pTGTlc ? 1u : 0u) == 0)
		{
			float time2 = Time.time;
			float num6 = time2 - _0024VEksAa;
			float num7 = num6 / settleTime;
			bool flag9 = num7 < 0f;
			double num8 = 0.0;
			if (!flag9)
			{
				bool flag10 = !((double)num7 > 1.0);
				num8 = num7;
				if (!flag10)
				{
					num8 = 1.0;
				}
			}
			double num9 = num8 + num8;
			double num10 = num8 * num8;
			double num11 = 3.0 - num9;
			double num12 = num10 * num11;
			if (num12 < 0.0 || num12 > 1.0)
			{
			}
			object obj7 = _0024RnJSSj - _0024viEkEL;
			object obj9 = default;
			object obj8 = obj7 * obj9;
			Vector3 position = _0024viEkEL + obj8;
			_0024JOJKDS.MovePosition(position);
			Quaternion a = default;
			Quaternion b = default;
			Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, (float)num12);
			_0024JOJKDS.MoveRotation((Quaternion)num12);
			if (!(num12 < 1.0))
			{
				_0024pTGTlc = false;
			}
			return;
		}
		bool isKinematic = _0024JOJKDS.isKinematic;
		bool flag11 = !isKinematic;
		object obj10 = !flag11;
		if (obj10 != null)
		{
			return;
		}
		float time3 = Time.time;
		float num13 = time3 - _0024ZUxOYE;
		// not recovered: Unmanaged memory load: [A1DF3C]
		if (!(num13 > 0f))
		{
			return;
		}
		Vector3 linearVelocity = _0024JOJKDS.linearVelocity;
		float num14 = num13 * num13;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [A1DF3C]
		object obj11 = num15 * 0;
		float num16 = num14 + (float)obj11;
		double num17 = num * num;
		double num18 = num17 + (double)num16;
		float num19 = settleSpeed * settleSpeed;
		if (num18 < (double)num19)
		{
			Vector3 angularVelocity = _0024JOJKDS.angularVelocity;
			double num20 = num18 * num18;
			float num21 = num19 * num19;
			double num22 = num20 + (double)num21;
			float num23 = settleSpeed * settleSpeed;
			double num24 = (double)num23 + num22;
			if (num24 < 4.0)
			{
				_0024RQhaET();
			}
		}
	}

	[Token(Token = "0x6001196")]
	[Address(RVA = "0x1A293E8", Offset = "0x1A253E8", Length = "0x140")]
	private void _0024ZiZuwC(float _1)
	{
		object obj = this + 80;
		// not recovered: Unmanaged memory load: [3CD51F0]
		object obj2 = 0;
		bool flag = obj == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4988]
			object obj4 = 0;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			obj = materialPropertyBlock;
			// not recovered: Method not found @1833880
		}
		// not recovered: Method not found @1E46204
		object obj5 = default;
		if (obj5 == null)
		{
			goto IL_0188;
		}
		// not recovered: Unmanaged memory load: [v69 @ X0_v4+18]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X0_v4+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		object obj7 = obj5 + 32;
		// not recovered: Unmanaged memory load: [3CD4868]
		object obj8 = 0;
		object obj9 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj10 = !flag2;
			if (obj10 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v94 @ X24_v5+v96 @ X22_v8*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v94 @ X24_v5+v96 @ X22_v8*8]
				((Renderer)0).GetPropertyBlock((MaterialPropertyBlock)obj);
				if (obj != null)
				{
					((MaterialPropertyBlock)obj).SetFloat((string)obj8, _1);
					// not recovered: Unmanaged memory load: [v94 @ X24_v5+v96 @ X22_v8*8]
					((Renderer)0).SetPropertyBlock((MaterialPropertyBlock)obj);
					// not recovered: Unmanaged memory load: [v69 @ X0_v4+18]
					obj6 = 0;
					obj9++;
					object obj11 = obj9;
					// not recovered: Unmanaged memory load: [v69 @ X0_v4+18]
					if ((nint)obj11 >= 0)
					{
						return;
					}
					continue;
				}
			}
			goto IL_0188;
		}
		goto IL_0196;
		IL_0188:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0196;
		IL_0196:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001197")]
	[Address(RVA = "0x1A29528", Offset = "0x1A25528", Length = "0x4E0")]
	private void _0024RQhaET()
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v333 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v334 @ X8_v5+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DE08]
		object obj4 = num * 0;
		// not recovered: Unmanaged memory load: [v334 @ X8_v5+20]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DE08]
		object obj5 = num2 * 0;
		object obj7 = default;
		object obj6 = obj7 + obj5;
		// not recovered: Unmanaged memory load: [v334 @ X8_v5+24]
		if (!Physics.Raycast((Vector3)obj4, (Vector3)0, out var _, 2f, 1, QueryTriggerInteraction.Ignore))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [A1DF48]
		if ((nint)0 < (nint)0)
		{
			return;
		}
		Transform transform2 = base.transform;
		Vector3 forward = transform2.forward;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v366 @ X8_v8+98]
		object obj10 = 0;
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v371 @ X9_v5+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
		object obj14 = num3 * 0;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
		object obj15 = num4 * 0;
		object obj16 = obj14 + obj15;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
		object obj17 = num5 * 0;
		object obj18 = obj17 + obj16;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
		object obj19 = obj6;
		object obj20 = obj6;
		// not recovered: Unmanaged memory load: [A1DF48]
		object obj21 = 0;
		RaycastHit raycastHit = (RaycastHit)0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
			object obj22 = (nint)0 * (nint)0;
			// not recovered: Unmanaged memory load: [A1DF48]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
			object obj23 = num6 * 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
			object obj24 = obj6 * 0;
			object obj25 = obj22 + obj23;
			object obj26 = obj24 + obj25;
			object obj27 = obj26 / obj18;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
			object obj28 = 0 * obj27;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
			object obj29 = 0 * obj27;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
			obj19 = 0 * obj27;
			raycastHit = (RaycastHit)(0 - obj28);
			// not recovered: Unmanaged memory load: [A1DF48]
			obj21 = 0 - obj29;
			obj20 = obj6 - obj19;
		}
		object obj30 = raycastHit * raycastHit;
		object obj31 = obj21 * obj21;
		object obj32 = obj30 + obj31;
		object obj33 = obj20 * obj20;
		object obj34 = obj32 + obj33;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if ((nint)obj34 < 0)
		{
			Transform transform3 = base.transform;
			Vector3 up = transform3.up;
			Transform transform4 = base.transform;
			Vector3 forward2 = transform4.forward;
			object obj35 = obj;
			bool flag2 = (nint)obj33 < 0;
			object obj36 = obj33 ^ obj33;
			object obj37 = obj33 & obj36;
			bool flag3 = (nint)obj37 < 0;
			object obj38 = obj9;
			// not recovered: Unmanaged memory load: [v525 @ X8_v33+98]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v537 @ X9_v9+98]
			object obj39 = 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+20]
			obj12 = 0;
			bool flag4 = flag2 == flag3;
			object obj40 = !flag4;
			object obj41 = ~obj40;
			double num7 = ((obj41 != null) ? 1.0 : (-1.0));
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
			object obj42 = num8 * 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
			object obj43 = num9 * 0;
			double num10 = (double)obj34 * num7;
			raycastHit = (RaycastHit)(0.0 - num10);
			double num11 = (double)obj33 * num7;
			obj21 = 0.0 - num11;
			double num12 = (double)obj19 * num7;
			obj20 = 0.0 - num12;
			object obj44 = obj42 + obj43;
			object obj45 = obj12 * obj12;
			object obj46 = obj45 + obj44;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj46) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj39))
			{
				// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
				object obj47 = 0 * raycastHit;
				object obj48 = obj21;
				// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
				object obj49 = obj48 * 0;
				object obj50 = obj20 * obj12;
				object obj51 = obj47 + obj49;
				object obj52 = obj50 + obj51;
				object obj53 = obj52 / obj46;
				// not recovered: Unmanaged memory load: [v458 @ X8_v10+18]
				object obj54 = 0 * obj53;
				// not recovered: Unmanaged memory load: [v458 @ X8_v10+1C]
				object obj55 = 0 * obj53;
				object obj56 = obj12 * obj53;
				raycastHit = (RaycastHit)(raycastHit - obj54);
				obj21 -= obj55;
				obj20 -= obj56;
			}
		}
		object obj57 = raycastHit * raycastHit;
		object obj58 = obj21 * obj21;
		object obj59 = obj57 + obj58;
		object obj60 = obj20 * obj20;
		object obj61 = obj59 + obj60;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if ((nint)obj61 < 0)
		{
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+48]
			raycastHit = (RaycastHit)0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+4C]
			obj21 = 0;
			// not recovered: Unmanaged memory load: [v458 @ X8_v10+50]
			obj20 = 0;
		}
		object obj62 = raycastHit * raycastHit;
		object obj63 = obj21 * obj21;
		object obj64 = obj62 + obj63;
		object obj65 = obj20 * obj20;
		object obj66 = obj64 + obj65;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		Quaternion quaternion;
		if ((nint)obj66 > 0)
		{
			object obj67 = obj;
			// not recovered: Unmanaged memory load: [v510 @ X8_v30+98]
			object obj68 = 0;
			quaternion = (Quaternion)(obj20 / obj66);
		}
		else
		{
			object obj69 = obj;
			// not recovered: Unmanaged memory load: [v514 @ X8_v28+98]
			object obj68 = 0;
			// not recovered: Unmanaged memory load: [v521 @ X8_v17+8]
			quaternion = (Quaternion)0;
		}
		Vector3 forward3 = default;
		Vector3 upwards = default;
		Quaternion quaternion2 = Quaternion.Internal_LookRotation(in forward3, in upwards);
		_0024xpkfBE = quaternion;
		// not recovered: Unmanaged memory load: [v521 @ X8_v17+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v521 @ X8_v17+20]
		_ = 0;
		double num15;
		if ((bool)_0024IraQTk)
		{
			Vector3 size = _0024IraQTk.size;
			Vector3 center = _0024IraQTk.center;
			// not recovered: Unmanaged memory load: [v521 @ X8_v17+18]
			double num13 = 0.0 * 0.5;
			double num14 = num13;
			// not recovered: Unmanaged memory load: [v521 @ X8_v17+18]
			num15 = num14 - 0.0;
			quaternion = (Quaternion)num13;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DB10]
			num15 = 0.0;
		}
		Transform transform5 = base.transform;
		Vector3 position2 = transform5.position;
		Transform transform6 = base.transform;
		Vector3 position3 = transform6.position;
		object obj70 = default;
		double num16 = num15 + (double)obj70;
		// not recovered: Unmanaged memory load: [v521 @ X8_v17+20]
		_ = 0;
		double num17 = num16;
		// not recovered: Unmanaged memory load: [A1DA8C]
		double num18 = num17 + 0.0;
		_0024RnJSSj = (Vector3)quaternion;
		Transform transform7 = base.transform;
		Vector3 position4 = transform7.position;
		_0024viEkEL = (Vector3)num18;
		// not recovered: Unmanaged memory load: [A1DA8C]
		_ = 0;
		// not recovered: Unmanaged memory load: [v521 @ X8_v17+20]
		_ = 0;
		Transform transform8 = base.transform;
		Quaternion rotation = transform8.rotation;
		_0024VQrriR = (Quaternion)num18;
		// not recovered: Unmanaged memory load: [A1DA8C]
		_ = 0;
		// not recovered: Unmanaged memory load: [v521 @ X8_v17+20]
		_ = 0;
		object obj71 = obj;
		// not recovered: Unmanaged memory load: [v587 @ X8_v23+98]
		object obj72 = 0;
		_0024JOJKDS.linearVelocity = (Vector3)obj72;
		object obj73 = obj;
		// not recovered: Unmanaged memory load: [v588 @ X8_v25+98]
		object obj74 = 0;
		_0024JOJKDS.angularVelocity = (Vector3)obj74;
		_0024JOJKDS.isKinematic = true;
		_0024pTGTlc = true;
		float time = Time.time;
		_0024VEksAa = time;
	}

	[Token(Token = "0x6001198")]
	[Address(RVA = "0x1A29A08", Offset = "0x1A25A08", Length = "0x28")]
	public VestPickup()
	{
		// not recovered: Unmanaged memory load: [A1D6A0]
		despawnAfter = 0f;
		// not recovered: Unmanaged memory load: [A1D1E8]
		settleSpeed = 0f;
		base._002Ector();
	}
}
