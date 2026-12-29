using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001AD")]
public class GunMag : MonoBehaviour
{
	[Token(Token = "0x4001260")]
	[FieldOffset(Offset = "0x20")]
	public int typeIndex;

	[Token(Token = "0x4001261")]
	[FieldOffset(Offset = "0x24")]
	public AmmoKind kind;

	[Token(Token = "0x4001262")]
	[FieldOffset(Offset = "0x28")]
	public int rounds;

	[Token(Token = "0x4001263")]
	[FieldOffset(Offset = "0x2C")]
	public float holdOffset = 0.06f;

	[Token(Token = "0x4001264")]
	[FieldOffset(Offset = "0x30")]
	public bool lengthwise;

	[Token(Token = "0x4001265")]
	[FieldOffset(Offset = "0x34")]
	public float despawnAfter = 25f;

	[Token(Token = "0x4001266")]
	[FieldOffset(Offset = "0x38")]
	public Mesh fullMesh;

	[Token(Token = "0x4001267")]
	[FieldOffset(Offset = "0x40")]
	public Mesh emptyMesh;

	[Token(Token = "0x4001268")]
	[FieldOffset(Offset = "0x48")]
	public GameObject topRounds;

	[Token(Token = "0x4001269")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 grip;

	[Token(Token = "0x400126A")]
	[FieldOffset(Offset = "0x5C")]
	public float halfWidth = 0.013f;

	[Token(Token = "0x400126B")]
	[FieldOffset(Offset = "0x60")]
	public GunShape shape;

	[CompilerGenerated]
	[Token(Token = "0x400126C")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024syNLyw;

	[CompilerGenerated]
	[Token(Token = "0x400126D")]
	[FieldOffset(Offset = "0x70")]
	private Rigidbody _0024MSXrjR;

	[Token(Token = "0x400126E")]
	[FieldOffset(Offset = "0x78")]
	private float _0024tdFoRS;

	[Token(Token = "0x400126F")]
	[FieldOffset(Offset = "0x80")]
	private MeshFilter _0024odXkkS;

	[Token(Token = "0x170001E7")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E66")]
		[Address(RVA = "0x19DF7E8", Offset = "0x19DB7E8", Length = "0x8")]
		get
		{
			return _0024syNLyw;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E67")]
		[Address(RVA = "0x19DF7F0", Offset = "0x19DB7F0", Length = "0x8")]
		private set
		{
			_0024syNLyw = value;
		}
	}

	[Token(Token = "0x170001E8")]
	public Rigidbody _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E68")]
		[Address(RVA = "0x19DF7F8", Offset = "0x19DB7F8", Length = "0x8")]
		get
		{
			return _0024MSXrjR;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E69")]
		[Address(RVA = "0x19DF800", Offset = "0x19DB800", Length = "0x8")]
		private set
		{
			object obj = this + 112;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0x19DF808", Offset = "0x19DB808", Length = "0x9C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5D98]
		object obj2 = 0;
		// not recovered: Method not found @1E45870
		object obj3 = this + 112;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		float time = Time.time;
		_0024tdFoRS = time;
		// not recovered: Method not found @1E45870
		object obj5 = this + 128;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0x19DF8A4", Offset = "0x19DB8A4", Length = "0xF0")]
	public void _0024PmJyKj()
	{
		_0024syNLyw = true;
		if ((bool)_0024MSXrjR)
		{
			if ((object)_0024MSXrjR == null)
			{
				goto IL_016b;
			}
			_0024MSXrjR.isKinematic = true;
		}
		// not recovered: Unmanaged memory load: [3CD63C0]
		object obj = 0;
		// not recovered: Method not found @1E46204
		object obj2 = default;
		if (obj2 == null)
		{
			goto IL_016b;
		}
		// not recovered: Unmanaged memory load: [v66 @ X0_v12+18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v12+18]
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
			// not recovered: Unmanaged memory load: [v110 @ X21_v6+v108 @ X20_v9*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v110 @ X21_v6+v108 @ X20_v9*8]
				((Collider)0).enabled = false;
				// not recovered: Unmanaged memory load: [v66 @ X0_v12+18]
				obj3 = 0;
				obj5++;
				object obj7 = obj5;
				// not recovered: Unmanaged memory load: [v66 @ X0_v12+18]
				if ((nint)obj7 >= 0)
				{
					return;
				}
				continue;
			}
			goto IL_016b;
		}
		goto IL_0179;
		IL_016b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0179;
		IL_0179:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0x19DF994", Offset = "0x19DB994", Length = "0x17C")]
	public void _0024hZESaB(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj = 0;
		_0024syNLyw = false;
		float time = Time.time;
		_0024tdFoRS = time;
		// not recovered: Method not found @1E46280
		object obj2 = default;
		if (obj2 == null)
		{
			goto IL_01c1;
		}
		// not recovered: Unmanaged memory load: [v57 @ X0_v4+18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v57 @ X0_v4+18]
		if ((nint)0 >= (nint)1)
		{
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
				// not recovered: Unmanaged memory load: [v79 @ X22_v6+v144 @ X21_v8*8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v79 @ X22_v6+v144 @ X21_v8*8]
					((Collider)0).enabled = true;
					// not recovered: Unmanaged memory load: [v57 @ X0_v4+18]
					obj3 = 0;
					obj5++;
					object obj7 = obj5;
					// not recovered: Unmanaged memory load: [v57 @ X0_v4+18]
					if ((nint)obj7 < 0)
					{
						continue;
					}
					goto IL_00e8;
				}
				goto IL_01c1;
			}
			goto IL_01cf;
		}
		goto IL_00e8;
		IL_01c1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01cf;
		IL_01cf:
		throw new IndexOutOfRangeException();
		IL_00e8:
		if (!_0024MSXrjR)
		{
			return;
		}
		if ((object)_0024MSXrjR != null)
		{
			_0024MSXrjR.isKinematic = false;
			if ((object)_0024MSXrjR != null)
			{
				_0024MSXrjR.linearVelocity = _1;
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				if ((object)_0024MSXrjR != null)
				{
					Vector3 angularVelocity = _1 * 4.0;
					_0024MSXrjR.angularVelocity = angularVelocity;
					return;
				}
			}
		}
		goto IL_01c1;
	}

	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0x19DFB10", Offset = "0x19DBB10", Length = "0x160")]
	private void Update()
	{
		if ((bool)_0024odXkkS && (bool)fullMesh && (bool)emptyMesh)
		{
			bool flag = rounds < 0;
			bool flag2 = rounds == 0;
			int num = rounds ^ rounds;
			int num2 = rounds & num;
			bool flag3 = num2 < 0;
			bool flag4 = flag == flag3;
			object obj = !flag2;
			object obj2 = flag4 & obj;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				object obj4 = 56;
			}
			else
			{
				object obj4 = 64;
			}
			Mesh sharedMesh = _0024odXkkS.sharedMesh;
			// not recovered: Unmanaged memory load: [this @ X0 (GunMag)+v106 @ X8_v11]
			if (sharedMesh != (UnityEngine.Object)0)
			{
				MeshFilter meshFilter = _0024odXkkS;
				// not recovered: Unmanaged memory load: [this @ X0 (GunMag)+v106 @ X8_v11]
				meshFilter.sharedMesh = (Mesh)0;
			}
		}
		if ((bool)topRounds)
		{
			bool activeSelf = topRounds.activeSelf;
			object obj5 = rounds - 1;
			bool flag5 = (nint)obj5 < 0;
			int num3 = rounds ^ 1;
			int num4 = rounds ^ obj5;
			int num5 = num3 & num4;
			bool flag6 = num5 < 0;
			bool flag7 = flag5 == flag6;
			object obj6 = !flag7;
			object obj7 = activeSelf ^ obj6;
			object obj8 = obj7 & 1;
			bool flag8 = obj8 == null;
			object obj9 = !flag8;
			if (obj9 == null)
			{
				bool flag9 = rounds < 0;
				bool flag10 = rounds == 0;
				int num6 = rounds ^ rounds;
				int num7 = rounds & num6;
				bool flag11 = num7 < 0;
				bool flag12 = flag9 == flag11;
				object obj10 = !flag10;
				bool active = (byte)((flag12 & obj10) ? 1 : 0) != 0;
				topRounds.SetActive(active);
			}
		}
		bool flag13 = (byte)(~(_0024syNLyw ? 1u : 0u)) != 0;
		object obj11 = !flag13;
		if (obj11 == null)
		{
			float time = Time.time;
			float num8 = time - _0024tdFoRS;
			if (num8 > despawnAfter)
			{
				GameObject obj12 = gameObject;
				UnityEngine.Object.Destroy(obj12);
			}
		}
	}

	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0x19DFC70", Offset = "0x19DBC70", Length = "0x28")]
	public GunMag()
	{
	}
}
