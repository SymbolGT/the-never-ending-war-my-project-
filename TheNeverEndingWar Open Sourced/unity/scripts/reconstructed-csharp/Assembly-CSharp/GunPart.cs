using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001AE")]
public class GunPart : MonoBehaviour
{
	[Token(Token = "0x4001270")]
	public static readonly List<GunPart> _0024HCUGyN;

	[Token(Token = "0x4001271")]
	[FieldOffset(Offset = "0x20")]
	public bool sight;

	[Token(Token = "0x4001272")]
	[FieldOffset(Offset = "0x28")]
	public string called;

	[Token(Token = "0x4001273")]
	[FieldOffset(Offset = "0x30")]
	public Vector3 middle;

	[Token(Token = "0x4001274")]
	[FieldOffset(Offset = "0x3C")]
	public Vector3 beside;

	[Token(Token = "0x4001275")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 lampAt;

	[Token(Token = "0x4001276")]
	[FieldOffset(Offset = "0x54")]
	public float life;

	[Token(Token = "0x4001277")]
	[FieldOffset(Offset = "0x58")]
	public Gun on;

	[Token(Token = "0x4001278")]
	[FieldOffset(Offset = "0x60")]
	public float turn;

	[Token(Token = "0x4001279")]
	[FieldOffset(Offset = "0x64")]
	public float most;

	[Token(Token = "0x400127A")]
	[FieldOffset(Offset = "0x68")]
	public bool wasTight;

	[Token(Token = "0x400127B")]
	[FieldOffset(Offset = "0x69")]
	public bool away;

	[Token(Token = "0x400127C")]
	[FieldOffset(Offset = "0x6C")]
	public Quaternion last;

	[Token(Token = "0x400127D")]
	[FieldOffset(Offset = "0x7C")]
	public float snapAt;

	[Token(Token = "0x400127E")]
	[FieldOffset(Offset = "0x80")]
	private Rigidbody _0024dECRsB;

	[Token(Token = "0x400127F")]
	[FieldOffset(Offset = "0x88")]
	private Collider _0024fLuOSx;

	[Token(Token = "0x4001280")]
	[FieldOffset(Offset = "0x90")]
	private Renderer[] _0024XQabfF;

	[Token(Token = "0x4001281")]
	[FieldOffset(Offset = "0x98")]
	private float _0024QufWsN;

	[Token(Token = "0x170001E9")]
	public Vector3 _0024ZMneaX
	{
		[Token(Token = "0x6000E6F")]
		[Address(RVA = "0x19DFC98", Offset = "0x19DBC98", Length = "0x30")]
		get
		{
			if ((object)this != null)
			{
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					return transform.TransformPoint(middle);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x6000E70")]
	[Address(RVA = "0x19DFCC8", Offset = "0x19DBCC8", Length = "0xC0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4880]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD51F0]
		object obj3 = 0;
		// not recovered: Method not found @1E45870
		object obj4 = this + 128;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1E45870
		object obj6 = this + 136;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1E46204
		object obj8 = this + 144;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E71")]
	[Address(RVA = "0x19DFD88", Offset = "0x19DBD88", Length = "0x80")]
	private void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD6C88]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
	}

	[Token(Token = "0x6000E72")]
	[Address(RVA = "0x19DFE08", Offset = "0x19DBE08", Length = "0x98")]
	public Transform _0024vWSjHf(Gun _1)
	{
		bool flag = _1;
		bool flag2 = !flag;
		Transform result = null;
		if (!flag2)
		{
			object obj;
			if (~(sight ? 1u : 0u) == 0)
			{
				if ((object)_1 == null)
				{
					goto IL_00ad;
				}
				obj = _1 + 312;
			}
			else
			{
				if ((object)_1 == null)
				{
					goto IL_00ad;
				}
				obj = _1 + 272;
			}
			result = (Transform)obj;
		}
		return result;
		IL_00ad:
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000E73")]
	[Address(RVA = "0x19DFEA0", Offset = "0x19DBEA0", Length = "0x78")]
	public bool _0024YIxMYG(Gun _1)
	{
		Transform transform = _0024vWSjHf(_1);
		return transform;
	}

	[Token(Token = "0x6000E74")]
	[Address(RVA = "0x19DFF18", Offset = "0x19DBF18", Length = "0x9C")]
	public bool _0024vuPtSO(Gun _1)
	{
		if ((bool)_1)
		{
			bool flag;
			if (~(sight ? 1u : 0u) == 0)
			{
				if ((object)_1 == null)
				{
					goto IL_00b4;
				}
				flag = _1._0024LvIKCD;
			}
			else
			{
				if ((object)_1 == null)
				{
					goto IL_00b4;
				}
				flag = _1._0024VCytiI;
			}
			bool flag2 = !flag;
			return !flag2;
		}
		return false;
		IL_00b4:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000E75")]
	[Address(RVA = "0x19DFFB4", Offset = "0x19DBFB4", Length = "0x84")]
	public Vector3 _0024bIXFxl(Gun _1)
	{
		Transform transform = _0024vWSjHf(_1);
		if ((object)transform != null)
		{
			Vector3 position = transform.position;
			if ((object)_1 != null)
			{
				Transform transform2 = _1.transform;
				if ((object)transform2 != null)
				{
					Quaternion rotation = transform2.rotation;
					Quaternion quaternion = default;
					return quaternion * middle;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000E76")]
	[Address(RVA = "0x19E0038", Offset = "0x19DC038", Length = "0x70")]
	public void _0024XfiWCW(bool _1)
	{
		Renderer[] array = _0024XQabfF;
		if (_0024XQabfF == null)
		{
			goto IL_00e1;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			return;
		}
		object obj2 = _0024XQabfF + 32;
		object obj3 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v34 @ X22_v5+v36 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v34 @ X22_v5+v36 @ X21_v6*8]
				((Renderer)0).enabled = _1;
				obj = array.Length;
				obj3++;
				if ((nint)obj3 >= array.Length)
				{
					return;
				}
				continue;
			}
			goto IL_00e1;
		}
		goto IL_00ef;
		IL_00e1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_00ef;
		IL_00ef:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E77")]
	[Address(RVA = "0x19E00A8", Offset = "0x19DC0A8", Length = "0xA8")]
	public void _0024EXsvYd()
	{
		// not recovered: Unmanaged memory load: [3CD6C88]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		bool flag = ((List<System.__Canon>)obj3).Remove((System.__Canon)(object)this);
		_0024dECRsB.isKinematic = true;
		_0024fLuOSx.enabled = false;
	}

	[Token(Token = "0x6000E78")]
	[Address(RVA = "0x19E0150", Offset = "0x19DC150", Length = "0x170")]
	public void _0024YlPWiv(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD6C88]
		object obj = 0;
		float time = Time.time;
		object obj2 = obj;
		_0024QufWsN = time;
		// not recovered: Unmanaged memory load: [v57 @ X0_v4+98]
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
					if (obj5 != null)
					{
						goto IL_0214;
					}
					object obj6 = list._items + list._size;
					object obj7 = obj6 + 32;
					obj7 = this;
					// not recovered: Method not found @1833880
				}
				else
				{
					((List<System.__Canon>)obj3).AddWithResize((System.__Canon)(object)this);
				}
				if ((object)_0024fLuOSx != null)
				{
					_0024fLuOSx.enabled = true;
					if ((object)_0024dECRsB != null)
					{
						_0024dECRsB.isKinematic = false;
						if ((object)_0024dECRsB != null)
						{
							_0024dECRsB.linearVelocity = _1;
							Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
							if ((object)_0024dECRsB != null)
							{
								Vector3 angularVelocity = _1 * 5.0;
								_0024dECRsB.angularVelocity = angularVelocity;
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0214;
		IL_0214:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x19E02C0", Offset = "0x19DC2C0", Length = "0xAC")]
	private void Update()
	{
		bool isKinematic = _0024dECRsB.isKinematic;
		bool flag = !isKinematic;
		object obj = !flag;
		if (obj == null)
		{
			float time = Time.time;
			float num = time - _0024QufWsN;
			if (num > life)
			{
				GameObject obj2 = gameObject;
				UnityEngine.Object.Destroy(obj2);
			}
		}
	}

	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0x19E036C", Offset = "0x19DC36C", Length = "0x98")]
	public GunPart()
	{
		// not recovered: Unmanaged memory load: [3CD6CA0]
		object obj = 0;
		object obj2 = this + 40;
		obj2 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [A1EAF0]
		middle = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1F220]
		_ = 0;
		object obj4 = obj3;
		away = true;
		// not recovered: Unmanaged memory load: [A1C560]
		_ = 0;
		// not recovered: Unmanaged memory load: [v53 @ X9_v4+98]
		last = (Quaternion)(object)0;
		base._002Ector();
	}

	[Token(Token = "0x6000E7B")]
	[Address(RVA = "0x19E0404", Offset = "0x19DC404", Length = "0x98")]
	static GunPart()
	{
		// not recovered: Unmanaged memory load: [3CD6CA8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6C88]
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
