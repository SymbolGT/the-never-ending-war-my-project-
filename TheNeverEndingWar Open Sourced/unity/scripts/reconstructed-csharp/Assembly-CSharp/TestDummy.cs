using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000208")]
public class TestDummy : MonoBehaviour
{
	[Token(Token = "0x400158E")]
	public static readonly List<TestDummy> _0024tHoAnm;

	[Token(Token = "0x400158F")]
	[FieldOffset(Offset = "0x20")]
	public int team = 1;

	[Token(Token = "0x4001590")]
	[FieldOffset(Offset = "0x24")]
	public float maxHealth;

	[Token(Token = "0x4001591")]
	[FieldOffset(Offset = "0x28")]
	public float respawnTime;

	[Token(Token = "0x4001592")]
	[FieldOffset(Offset = "0x2C")]
	public float headHeight;

	[Token(Token = "0x4001593")]
	[FieldOffset(Offset = "0x30")]
	public float sway;

	[Token(Token = "0x4001594")]
	[FieldOffset(Offset = "0x38")]
	private GorillaBodyRig _0024OrkpEP;

	[Token(Token = "0x4001595")]
	[FieldOffset(Offset = "0x40")]
	private Transform _0024OZlIvG;

	[Token(Token = "0x4001596")]
	[FieldOffset(Offset = "0x48")]
	private Renderer[] _0024AgZjYx;

	[Token(Token = "0x4001597")]
	[FieldOffset(Offset = "0x50")]
	private float _0024urOzFH;

	[Token(Token = "0x4001598")]
	[FieldOffset(Offset = "0x54")]
	private float _0024uEOrVA = -1f;

	[Token(Token = "0x4001599")]
	[FieldOffset(Offset = "0x58")]
	private float _0024wXemSg;

	[Token(Token = "0x400159A")]
	[FieldOffset(Offset = "0x5C")]
	private float _0024SyayEq;

	[Token(Token = "0x400159B")]
	[FieldOffset(Offset = "0x60")]
	private float _0024yFHwmz;

	[Token(Token = "0x400159C")]
	[FieldOffset(Offset = "0x64")]
	private int _0024fVeRbV;

	[Token(Token = "0x17000244")]
	public bool _0024ZMneaX
	{
		[Token(Token = "0x6001104")]
		[Address(RVA = "0x1A1BCBC", Offset = "0x1A17CBC", Length = "0x10")]
		get
		{
			bool flag = _0024uEOrVA < 0f;
			bool flag2 = _0024uEOrVA == 0f;
			object obj = _0024uEOrVA ^ _0024uEOrVA;
			object obj2 = _0024uEOrVA & obj;
			bool flag3 = (nint)obj2 < 0;
			bool flag4 = flag == flag3;
			object obj3 = !flag2;
			return (byte)((flag4 & obj3) ? 1 : 0) != 0;
		}
	}

	[Token(Token = "0x17000245")]
	public GorillaBodyRig _0024TuhcKq
	{
		[Token(Token = "0x6001105")]
		[Address(RVA = "0x1A1BCCC", Offset = "0x1A17CCC", Length = "0x1C")]
		get
		{
			if (_0024uEOrVA > 0f)
			{
				return null;
			}
			return _0024OrkpEP;
		}
	}

	[Token(Token = "0x6001106")]
	[Address(RVA = "0x1A1BCE8", Offset = "0x1A17CE8", Length = "0xDC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		List<System.__Canon> list = (List<System.__Canon>)obj3;
		if (obj3 != null)
		{
			System.__Canon[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._items != null)
			{
				bool flag = list._size < items.Length;
				object obj4 = !flag;
				if (obj4 == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag2 = list._size < items.Length;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						object obj6 = list._items + list._size;
						object obj7 = obj6 + 32;
						obj7 = this;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0131;
				}
				((List<System.__Canon>)obj3).AddWithResize((System.__Canon)(object)this);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0131;
		IL_0131:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001107")]
	[Address(RVA = "0x1A1BDC4", Offset = "0x1A17DC4", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
	}

	[Token(Token = "0x6001108")]
	[Address(RVA = "0x1A1BE44", Offset = "0x1A17E44", Length = "0x37C")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD50B8]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CD50A8]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD50A0]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		float value = UnityEngine.Random.value;
		_0024urOzFH = maxHealth;
		float num = value * 10f;
		_0024wXemSg = num;
		Transform transform = _0024vrBHiy((string)_, (Vector3)0);
		object obj2 = this + 64;
		obj2 = transform;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1DE54]
		Transform transform2 = _0024vrBHiy((string)_2, (Vector3)0);
		float num2 = headHeight;
		// not recovered: Unmanaged memory load: [A1DED8]
		float num3 = num2 + 0f;
		// not recovered: Unmanaged memory load: [A1DE08]
		Transform transform3 = _0024vrBHiy((string)_3, (Vector3)0);
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v142 @ X0_v14+98]
		object obj4 = 0;
		bool flag = (UnityEngine.Object)obj4;
		bool flag2 = !flag;
		UnityEngine.Object obj5 = null;
		if (!flag2)
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v188 @ X0_v53+98]
			object obj7 = 0;
			GameObject gameObject = ((Teams)obj7)._0024pGJhbq(team);
			obj5 = gameObject;
		}
		if ((bool)obj5)
		{
			Transform transform4 = base.transform;
			// not recovered: Unmanaged memory load: [3CD5EF8]
			object obj8 = 0;
			// not recovered: Method not found @1F3AE00
			// not recovered: Unmanaged memory load: [3CD7988]
			object obj9 = 0;
			UnityEngine.Object obj10 = default;
			obj10.name = (string)obj9;
			// not recovered: Unmanaged memory load: [3CD5060]
			object obj11 = 0;
			// not recovered: Method not found @1E8AD04
			object obj12 = this + 56;
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @1833880
			object obj14 = obj12 + 32;
			obj14 = obj2;
			// not recovered: Method not found @1833880
			object obj15 = obj12 + 40;
			obj15 = transform2;
			// not recovered: Method not found @1833880
			object obj16 = obj12 + 48;
			obj16 = transform3;
			// not recovered: Method not found @1833880
			object obj17 = obj12 + 56;
			obj17 = transform2;
			// not recovered: Method not found @1833880
			object obj18 = obj12 + 64;
			obj18 = transform3;
			// not recovered: Method not found @1833880
			object obj19 = obj12;
			int num4 = 0;
			object obj20 = obj12;
			int num5 = 0;
			((GameObject)obj10).SetActive(true);
			// not recovered: Unmanaged memory load: [3CD5948]
			object obj21 = 0;
			// not recovered: Method not found @1E8B618
			object obj22 = this + 72;
			object obj23 = default;
			obj22 = obj23;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001109")]
	[Address(RVA = "0x1A1C1C0", Offset = "0x1A181C0", Length = "0x100")]
	private Transform _0024vrBHiy(string _1, Vector3 _2)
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
					transform.localPosition = _2;
					// not recovered: Unmanaged memory load: [3CD4D50]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v115 @ X8_v5+98]
					object obj4 = 0;
					transform.localRotation = (Quaternion)obj4;
					return transform;
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x600110A")]
	[Address(RVA = "0x1A1C2C0", Offset = "0x1A182C0", Length = "0x15C")]
	public void _0024szNFds(float _1, Vector3 _2, bool _3, bool _4 = false, bool _5 = false)
	{
		if (!(_0024uEOrVA > 0f) && !((_0024urOzFH -= _1) > 0f))
		{
			if ((bool)_0024OrkpEP)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v173 @ X8_v10+98]
				object obj3 = 0;
				bool _6 = default;
				WarCorpse warCorpse = WarCorpse._0024MjhpUv(_0024OrkpEP, (Vector3)obj3, _2, _3, _6, null, 0, _5, 0);
			}
			_0024cKJnRO(_1: false);
			float time = Time.time;
			float num = time + respawnTime;
			_0024uEOrVA = num;
		}
	}

	[Token(Token = "0x600110B")]
	[Address(RVA = "0x1A1C534", Offset = "0x1A18534", Length = "0x124")]
	private void _0024SMYvNF()
	{
		float time = Time.time;
		float num = time + 0.5f;
		_0024SyayEq = num;
		int num2 = Stump._0024REtIPr(_0024OrkpEP, 0);
		int num3 = Stump._0024REtIPr(_0024OrkpEP, 1);
		bool flag = num2 < 0;
		bool flag2 = num2 == 0;
		int num4 = num2 ^ num2;
		int num5 = num2 & num4;
		bool flag3 = num5 < 0;
		bool flag4 = flag == flag3;
		object obj = !flag2;
		int num6 = ((flag4 & obj) ? 1 : 0);
		bool flag5 = num3 < 0;
		bool flag6 = num3 == 0;
		int num7 = num3 ^ num3;
		int num8 = num3 & num7;
		bool flag7 = num8 < 0;
		bool flag8 = flag5 == flag7;
		object obj2 = !flag6;
		object obj3 = flag8 & obj2;
		object obj4 = ~obj3;
		int num9 = ((obj4 != null) ? num6 : (num6 + 1));
		float _;
		if (num9 == _0024fVeRbV)
		{
			_ = _0024yFHwmz;
		}
		else
		{
			_0024fVeRbV = num9;
			_ = (_0024yFHwmz = Time.time);
		}
		float num10 = Blades._0024UxWygq(_0024OrkpEP, _, 0.5f);
		if (num10 > 0f)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v134 @ X8_v9+98]
			object obj7 = 0;
			_0024szNFds(num10, (Vector3)obj7, _3: false);
		}
	}

	[Token(Token = "0x600110C")]
	[Address(RVA = "0x1A1C41C", Offset = "0x1A1841C", Length = "0x118")]
	private void _0024cKJnRO(bool _1)
	{
		if (!_0024OrkpEP)
		{
			return;
		}
		bool flag = !_1;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD5350]
			object obj2 = 0;
			// not recovered: Method not found @1E46280
			object obj3 = this + 72;
			object obj4 = default;
			obj3 = obj4;
			// not recovered: Method not found @1833880
		}
		Renderer[] array = _0024AgZjYx;
		if (_0024AgZjYx == null || array.Length < 1)
		{
			return;
		}
		object obj5 = array.Length & 0xFFFFFFFFL;
		object obj6 = (_1 ? 1 : 0) ^ 1;
		object obj7 = _0024AgZjYx + 32;
		object obj8 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
			object obj9 = !flag2;
			if (obj9 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v62 @ X23_v4+v197 @ X21_v8*8]
			if ((bool)(UnityEngine.Object)0)
			{
				bool forceRenderingOff = (byte)(obj6 & 1) != 0;
				// not recovered: Unmanaged memory load: [v62 @ X23_v4+v197 @ X21_v8*8]
				((Renderer)0).forceRenderingOff = forceRenderingOff;
			}
			obj5 = array.Length;
			obj8++;
			if ((nint)obj8 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600110D")]
	[Address(RVA = "0x1A1C658", Offset = "0x1A18658", Length = "0x200")]
	private void Update()
	{
		float num = _0024uEOrVA;
		if (_0024uEOrVA > 0f)
		{
			float time = Time.time;
			num = _0024uEOrVA;
			if (!(time < _0024uEOrVA))
			{
				_0024uEOrVA = -1f;
				_0024urOzFH = maxHealth;
				_0024fVeRbV = 0;
				Stump._0024rMgyQk(_0024OrkpEP);
				_0024cKJnRO(_1: true);
				num = _0024uEOrVA;
			}
		}
		object obj;
		UnityEngine.Object obj2;
		if (num > 0f)
		{
			obj = this + 64;
			obj2 = (UnityEngine.Object)obj;
		}
		else
		{
			if ((bool)_0024OrkpEP)
			{
				float time2 = Time.time;
				if (!(time2 < _0024SyayEq))
				{
					_0024SMYvNF();
				}
			}
			obj = this + 64;
			obj2 = (UnityEngine.Object)obj;
		}
		if ((bool)obj2)
		{
			float time3 = Time.time;
			float num2 = time3 + _0024wXemSg;
			float num3 = num2;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num4 = num3 * 0f;
			// not recovered: Method not found @3AE3DE0
			float num5 = num2;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num6 = num5 * 0f;
			// not recovered: Method not found @3AE3DE0
			Vector3 localPosition = (Vector3)(sway * num6);
			((Transform)obj).localPosition = localPosition;
			// not recovered: Unmanaged memory load: [A1CEB8]
			object obj4 = default;
			object obj3 = 0 * obj4;
			// not recovered: Method not found @3AE3DE0
			// not recovered: Method not found @3AE3DE0
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [A1C5E0]
			object obj5 = obj3 * 0;
			Quaternion localRotation = (Quaternion)(obj5 * 0);
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			_0024OZlIvG.localRotation = localRotation;
		}
	}

	[Token(Token = "0x600110E")]
	[Address(RVA = "0x1A1C858", Offset = "0x1A18858", Length = "0x24")]
	public TestDummy()
	{
		// not recovered: Unmanaged memory load: [A1EB00]
		maxHealth = 0f;
		base._002Ector();
	}

	[Token(Token = "0x600110F")]
	[Address(RVA = "0x1A1C87C", Offset = "0x1A1887C", Length = "0x98")]
	static TestDummy()
	{
		// not recovered: Unmanaged memory load: [3CD7990]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj2 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = list;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
