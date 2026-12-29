using System;
using System.Collections;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000007")]
public class FallBarrier : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000008")]
	public class Limits
	{
		[Token(Token = "0x400005A")]
		[FieldOffset(Offset = "0x10")]
		public int map;

		[Token(Token = "0x400005B")]
		[FieldOffset(Offset = "0x14")]
		public Bounds building;

		[Token(Token = "0x400005C")]
		[FieldOffset(Offset = "0x30")]
		public Bounds[] yards;

		[Token(Token = "0x600002A")]
		[Address(RVA = "0x192CE84", Offset = "0x1928E84", Length = "0x8")]
		public Limits()
		{
		}
	}

	[Token(Token = "0x2000009")]
	private class _0024BOStCz
	{
		[Token(Token = "0x400005D")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024eIKtbl;

		[Token(Token = "0x400005E")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024vKixrN;

		[Token(Token = "0x400005F")]
		[FieldOffset(Offset = "0x20")]
		public int _0024QjUwZA;

		[Token(Token = "0x4000060")]
		[FieldOffset(Offset = "0x24")]
		public int _0024dupaYR;

		[Token(Token = "0x4000061")]
		[FieldOffset(Offset = "0x28")]
		public int _0024wMcxoM;

		[Token(Token = "0x4000062")]
		[FieldOffset(Offset = "0x30")]
		public byte[] _0024lyNrIz;

		[Token(Token = "0x600002B")]
		[Address(RVA = "0x192BB5C", Offset = "0x1927B5C", Length = "0x84")]
		public bool _0024OzKTqy(int _1, int _2, int _3)
		{
			int num = _1 | _2;
			int num2 = num | _3;
			int num3 = (int)(num2 & 0x80000000L);
			bool flag = num3 == 0;
			object obj = !flag;
			if (obj == null && _0024QjUwZA > _1 && _0024wMcxoM > _3)
			{
				byte[] array = _0024lyNrIz;
				int num4 = _0024dupaYR - 1;
				object obj2 = _0024dupaYR - _2;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				int num5 = _0024dupaYR ^ _2;
				int num6 = _0024dupaYR ^ obj2;
				int num7 = num5 & num6;
				bool flag4 = num7 < 0;
				bool flag5 = flag2 == flag4;
				object obj3 = !flag3;
				object obj4 = flag5 & obj3;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
					num4 = _2;
				}
				if (_0024lyNrIz != null)
				{
					object obj6 = _0024dupaYR * _3;
					object obj7 = num4 + obj6;
					object obj8 = obj7 * _0024QjUwZA;
					object obj9 = _1 + obj8;
					object obj10 = obj9 >> 3;
					bool flag6 = (nint)obj10 < array.Length;
					object obj11 = !flag6;
					if (obj11 == null)
					{
						object obj12 = (object)_0024lyNrIz + obj10;
						object obj13 = obj9 & 7;
						// not recovered: Unmanaged memory load: [v163 @ X9_v5+20]
						object obj14 = (nint)0 >> (int)obj13;
						return (byte)(obj14 & 1) != 0;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
				return (byte)(int)ex2 != 0;
			}
			return false;
		}

		[Token(Token = "0x600002C")]
		[Address(RVA = "0x192B924", Offset = "0x1927924", Length = "0x8")]
		public _0024BOStCz()
		{
		}
	}

	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x20")]
	public float floorY;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x28")]
	public Transform[] homes;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x38")]
	public float fadeOutTime;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x3C")]
	public float blackHold;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x40")]
	public float fadeInTime;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x48")]
	public Bounds[] areas;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x50")]
	public TextAsset[] spaces;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x58")]
	public float strayTime;

	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x5C")]
	public float darkAfter;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x60")]
	public float darkSpeed;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x64")]
	public float trailEvery;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x68")]
	public Limits[] limits;

	[Token(Token = "0x400004E")]
	private const int m__0024jOehAC = 28;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x70")]
	private readonly Vector3[] m__0024PrXNTc;

	[Token(Token = "0x4000050")]
	[FieldOffset(Offset = "0x78")]
	private _0024BOStCz m__0024GIXhmU;

	[Token(Token = "0x4000051")]
	[FieldOffset(Offset = "0x80")]
	private int m__0024HjHnKL;

	[Token(Token = "0x4000052")]
	[FieldOffset(Offset = "0x84")]
	private int _0024OzKTqy;

	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x88")]
	private float _0024gDDQaJ;

	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024wEwgeZ;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x90")]
	private float _0024iIQJUn;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x94")]
	private float _0024TqTipR;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x98")]
	private GameObject _0024otMORp;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0xA0")]
	private Material _0024SGoONz;

	[CompilerGenerated]
	[Token(Token = "0x4000059")]
	private static bool _0024rIxLIx;

	[Token(Token = "0x17000003")]
	public static bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x192B658", Offset = "0x1927658", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			return (byte)(int)obj3 != 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x192B6A0", Offset = "0x19276A0", Length = "0x50")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD48C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
		}
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x192B6F0", Offset = "0x19276F0", Length = "0x234")]
	private void _0024rmOuMZ(int _1)
	{
		if (this.m__0024HjHnKL == _1)
		{
			return;
		}
		object obj = this + 120;
		obj = 0;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 0;
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj2 = !flag;
		if (obj2 != null)
		{
			return;
		}
		TextAsset[] array = spaces;
		if (spaces == null || array.Length <= _1)
		{
			return;
		}
		object obj3 = spaces + _1;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+20]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		TextAsset[] array2 = spaces;
		if (spaces != null)
		{
			bool flag2 = array2.Length < _1;
			object obj4 = !flag2;
			object obj5 = array2.Length - _1;
			bool flag3 = obj5 == null;
			object obj6 = ~obj4;
			object obj7 = obj6 | flag3;
			if (obj7 != null)
			{
				goto IL_0399;
			}
			object obj8 = spaces + _1;
			// not recovered: Unmanaged memory load: [v236 @ X8_v10+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v236 @ X8_v10+20]
				byte[] bytes = ((TextAsset)0).bytes;
				// not recovered: Unmanaged memory load: [3CD48D0]
				object obj9 = 0;
				object obj10 = new object();
				float num2 = BitConverter.ToSingle(bytes, 0);
				float num3 = BitConverter.ToSingle(bytes, 4);
				float num4 = BitConverter.ToSingle(bytes, 8);
				if (obj10 != null)
				{
					float num5 = BitConverter.ToSingle(bytes, 12);
					int num6 = BitConverter.ToInt32(bytes, 16);
					int num7 = BitConverter.ToInt32(bytes, 20);
					int num8 = BitConverter.ToInt32(bytes, 24);
					if (bytes != null)
					{
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj11 = 0;
						object obj12 = bytes.Length - 28;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj13 = obj10 + 48;
						object obj14 = default;
						obj13 = obj14;
						// not recovered: Method not found @1833880
						Array array3 = (Array)obj13;
						if (obj13 != null)
						{
							object dst = obj13;
							// not recovered: Unmanaged memory load: [v128 @ X2_v10 (System.Array)+18]
							Buffer.BlockCopy(bytes, 28, (Array)dst, 0, 0);
							obj = obj10;
							// not recovered: Method not found @1833880
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0399;
		IL_0399:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x192B92C", Offset = "0x192792C", Length = "0x230")]
	private bool _0024nlBMfZ(Vector3 _1, int _2)
	{
		_0024BOStCz obj = this.m__0024GIXhmU;
		bool result;
		if (this.m__0024GIXhmU != null)
		{
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v151 @ X0_v4+DC]
			int num;
			if ((nint)0 != 0)
			{
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num = (int)obj._0024eIKtbl;
			}
			else
			{
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num = (int)obj._0024eIKtbl;
			}
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v237 @ X0_v6+DC]
			int num2;
			if ((nint)0 != 0)
			{
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num2 = (int)obj._0024eIKtbl;
			}
			else
			{
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num2 = (int)obj._0024eIKtbl;
			}
			if (this.m__0024GIXhmU != null)
			{
				// not recovered: Unmanaged memory load: [v34 @ X8_v1 (FallBarrier+$BOStCz)+18]
				object obj6 = default;
				object obj5 = obj6 - 0;
				float num3 = (float)obj5 / obj._0024vKixrN;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				if (this.m__0024GIXhmU._0024OzKTqy(num, num2, (int)num3) && _0024dYERMN(num, num2, (int)num3, _1))
				{
					goto IL_015f;
				}
				object obj7 = -_2;
				bool flag = (nint)obj7 <= _2;
				result = false;
				if (!flag)
				{
					goto IL_01a3;
				}
				object obj8 = obj7;
				while (true)
				{
					object obj9 = obj7;
					while (true)
					{
						object obj10 = obj7;
						while (this.m__0024GIXhmU != null)
						{
							int _3 = obj8 + num;
							int _4 = obj9 + num2;
							int _5 = (int)(num3 + obj10);
							if (this.m__0024GIXhmU._0024OzKTqy(_3, _4, _5))
							{
								int _6 = obj8 + num;
								int _7 = obj9 + num2;
								int _8 = (int)(num3 + obj10);
								bool flag2 = _0024dYERMN(_6, _7, _8, _1);
								bool flag3 = !flag2;
								object obj11 = !flag3;
								if (obj11 != null)
								{
									goto IL_015f;
								}
							}
							obj10++;
							if ((nint)obj10 <= _2)
							{
								continue;
							}
							goto IL_02aa;
						}
						break;
						IL_02aa:
						obj9++;
						if ((nint)obj9 <= _2)
						{
							continue;
						}
						goto IL_02d7;
					}
					break;
					IL_02d7:
					obj8++;
					if ((nint)obj8 <= _2)
					{
						continue;
					}
					goto IL_0304;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0304:
		result = false;
		goto IL_01a3;
		IL_01a3:
		return result;
		IL_015f:
		result = true;
		goto IL_01a3;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x192BBE0", Offset = "0x1927BE0", Length = "0xFC")]
	private bool _0024dYERMN(int _1, int _2, int _3, Vector3 _4)
	{
		_0024BOStCz obj = this.m__0024GIXhmU;
		if (this.m__0024GIXhmU != null)
		{
			double num = (double)_1 + 0.5;
			double num2 = num * (double)obj._0024vKixrN;
			Vector3 start = obj._0024eIKtbl + num2;
			bool flag = Physics.Linecast(start, _4, 1, QueryTriggerInteraction.Ignore);
			object obj2 = !flag;
			return (byte)(1 & obj2) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x192BCDC", Offset = "0x1927CDC", Length = "0x54")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD48C0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v39 @ X8_v5+98]
		object obj3 = 0;
		obj3 = 0;
		_0024nYEpEC(0f);
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x192BD30", Offset = "0x1927D30", Length = "0x2A8")]
	private void _0024nYEpEC(float _1)
	{
		object obj = this + 152;
		if (!(UnityEngine.Object)obj)
		{
			bool flag = _1 < 0f;
			object obj2 = !flag;
			bool flag2 = _1 == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag2;
			if (obj4 != null || !fadeMaterial)
			{
				return;
			}
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			obj = gameObject;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj5 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj6 = default;
			UnityEngine.Object.Destroy(obj6);
			// not recovered: Unmanaged memory load: [3CD48F0]
			object obj7 = 0;
			((UnityEngine.Object)obj).name = (string)obj7;
			Transform transform = ((GameObject)obj).transform;
			Camera main2 = Camera.main;
			Transform parent = main2.transform;
			transform.SetParent(parent, worldPositionStays: false);
			Transform transform2 = ((GameObject)obj).transform;
			transform2.localPosition = (Vector3)0;
			Transform transform3 = ((GameObject)obj).transform;
			// not recovered: Unmanaged memory load: [A1D90C]
			transform3.localScale = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD4810]
			object obj8 = 0;
			Material material = new Material(fadeMaterial);
			object obj9 = this + 160;
			obj9 = material;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD48E8]
			object obj10 = 0;
			// not recovered: Method not found @1E8AD04
			Renderer renderer = default;
			renderer.sharedMaterial = (Material)obj9;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
		}
		_0024SGoONz.color = (Color)0;
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DFD4]
		float num2 = num - 0f;
		bool flag3 = num2 < 0f;
		bool flag4 = num2 == 0f;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj11 = _1 ^ 0;
		object obj12 = _1 ^ num2;
		object obj13 = obj11 & obj12;
		bool flag5 = (nint)obj13 < 0;
		bool flag6 = flag3 == flag5;
		object obj14 = !flag4;
		bool active = (byte)((flag6 & obj14) ? 1 : 0) != 0;
		((GameObject)obj).SetActive(active);
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x192BFD8", Offset = "0x1927FD8", Length = "0x100")]
	private void Update()
	{
		_0024COwAOF();
		float num = _0024wEwgeZ - darkAfter;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		object obj = _0024wEwgeZ ^ darkAfter;
		object obj2 = _0024wEwgeZ ^ num;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		// not recovered: Unmanaged memory load: [3CD48C0]
		object obj4 = 0;
		object obj5 = obj4;
		bool flag4 = flag == flag3;
		object obj6 = !flag2;
		object obj7 = flag4 & obj6;
		// not recovered: Unmanaged memory load: [v55 @ X8_v3+98]
		object obj8 = 0;
		obj8 = obj7;
		object obj9 = obj4;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+98]
		object obj10 = 0;
		double num2 = ((obj10 != null) ? 1.0 : 0.0);
		if ((double)_0024TqTipR != num2)
		{
			float deltaTime = Time.deltaTime;
			double num3 = num2 - (double)_0024TqTipR;
			float num4 = darkSpeed * deltaTime;
			float num5 = darkSpeed * deltaTime;
			float num6 = 0f - num5;
			bool flag5 = num3 < 0.0;
			object obj11 = num3 ^ num3;
			object obj12 = num3 & obj11;
			bool flag6 = (nint)obj12 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag7 = flag5 == flag6;
			object obj13 = !flag7;
			object obj14 = ~obj13;
			if (obj14 != null)
			{
				num6 = num4;
			}
			bool flag8 = num3 < (double)num4;
			object obj15 = !flag8;
			double num7 = num3 - (double)num4;
			bool flag9 = num7 == 0.0;
			float _ = _0024TqTipR + num6;
			object obj16 = !flag9;
			object obj17 = obj15 & obj16;
			object obj18 = ~obj17;
			if (obj18 != null)
			{
				_ = (float)num2;
			}
			_0024nYEpEC(_);
		}
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x192C0D8", Offset = "0x19280D8", Length = "0x40C")]
	private void _0024COwAOF()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj3;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v87 @ X8_v12+98]
		object obj8 = 0;
		UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
		object obj10 = obj4;
		// not recovered: Unmanaged memory load: [v114 @ X0_v8+98]
		object obj11 = 0;
		int _;
		if ((bool)(UnityEngine.Object)obj8)
		{
			// not recovered: Unmanaged memory load: [v90 @ X21_v2 (UnityEngine.Object)+110]
			if ((nint)0 == 1)
			{
				bool flag = Traitors._0024rBVOZE;
				bool flag2 = !flag;
				object obj12 = !flag2;
				if (obj12 == null)
				{
					// not recovered: Unmanaged memory load: [3CD48A0]
					object obj13 = 0;
					object obj14 = obj13;
					// not recovered: Unmanaged memory load: [v167 @ X0_v66+98]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v469 @ X8_v53+10]
					object obj16 = 0 & 0x80000000L;
					bool flag3 = obj16 == null;
					object obj17 = !flag3;
					if (obj17 == null && (!(UnityEngine.Object)obj11 || !TrainingGrounds._0024TuhcKq))
					{
						// not recovered: Unmanaged memory load: [v90 @ X21_v2 (UnityEngine.Object)+114]
						_ = 0;
						bool flag4 = (object)this == null;
						object obj18 = !flag4;
						if (obj18 == null)
						{
							throw new NullReferenceException();
						}
						goto IL_0109;
					}
				}
			}
		}
		_ = -1;
		goto IL_0109;
		IL_0109:
		_0024rmOuMZ(_);
		bool flag5 = TeleportFade._0024ZMneaX;
		bool flag6 = !flag5;
		object obj19 = !flag6;
		if (obj19 == null && (bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj20 = 0;
			object obj21 = obj20;
			// not recovered: Unmanaged memory load: [v479 @ X8_v28+98]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v480 @ X8_v29+A]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj23 = 0;
				object obj24 = obj23;
				// not recovered: Unmanaged memory load: [v508 @ X0_v32+98]
				object obj25 = 0;
				if ((bool)(UnityEngine.Object)obj25)
				{
					object obj26 = obj23;
					// not recovered: Unmanaged memory load: [v211 @ X0_v44+98]
					object obj27 = 0;
					object obj28 = obj27;
					// not recovered: Unmanaged memory load: [v223 @ X8_v42+E0]
					if ((nint)0 != 0)
					{
						_0024wEwgeZ = 0f;
						_0024OzKTqy = 0;
						return;
					}
				}
				// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+20]
				Transform transform = ((Component)0).transform;
				Vector3 position = transform.position;
				bool flag7 = this.m__0024GIXhmU == null;
				object obj30 = default;
				object obj29 = obj30;
				Vector3 vector = default;
				Vector3 _2 = vector;
				if (!flag7)
				{
					bool flag8 = _0024nlBMfZ(vector, 1);
					bool flag9 = !flag8;
					obj29 = obj30;
					_2 = vector;
					if (!flag9)
					{
						_0024wEwgeZ = 0f;
						_0024JUAOow((Player)obj3, vector);
						obj29 = obj30;
						_2 = vector;
					}
					else
					{
						float deltaTime = Time.deltaTime;
						if ((_0024wEwgeZ += deltaTime) > strayTime)
						{
							_0024BJlIFZ((Player)obj3);
							return;
						}
					}
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)floorY))
				{
					_0024GIXhmU((Player)obj3, _2);
				}
				return;
			}
		}
		_0024wEwgeZ = 0f;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x192C4EC", Offset = "0x19284EC", Length = "0x1A4")]
	private void _0024JUAOow(Player _1, Vector3 _2)
	{
		float time = Time.time;
		if (time < _0024gDDQaJ || !_0024nlBMfZ(_2, 0))
		{
			return;
		}
		bool flag = (byte)(~(_1.wasLeftHandTouching ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null && ~(_1.wasRightHandTouching ? 1u : 0u) != 0)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + trailEvery;
		_0024gDDQaJ = num;
		Transform transform = _1.transform;
		Vector3 position = transform.position;
		Vector3[] array = this.m__0024PrXNTc;
		if (_0024OzKTqy >= 1)
		{
			if (array.Length == 0)
			{
				goto IL_03d1;
			}
			// not recovered: Unmanaged memory load: [v306 @ X8_v7 (UnityEngine.Vector3[])+28]
			object obj3 = default;
			object obj2 = 0 - obj3;
			// not recovered: Unmanaged memory load: [v306 @ X8_v7 (UnityEngine.Vector3[])+20]
			object obj4 = 0 - _2;
			// not recovered: Unmanaged memory load: [v306 @ X8_v7 (UnityEngine.Vector3[])+24]
			float num2 = 0f - trailEvery;
			object obj5 = obj4 * obj4;
			float num3 = num2 * num2;
			float num4 = (float)obj5 + num3;
			object obj6 = obj2 * obj2;
			float num5 = num4 + (float)obj6;
			if ((double)num5 < 0.25)
			{
				return;
			}
		}
		object obj7 = array.Length - 1;
		if ((nint)obj7 < 1)
		{
			goto IL_0340;
		}
		object obj8 = obj7 * 12;
		object obj9 = obj8 + 40;
		while (true)
		{
			Vector3[] array2 = this.m__0024PrXNTc;
			object obj10 = obj7 - 1;
			bool flag2 = (nint)obj10 < array2.Length;
			object obj11 = !flag2;
			if (obj11 != null)
			{
				break;
			}
			bool flag3 = (nint)obj7 < array2.Length;
			object obj12 = !flag3;
			if (obj12 != null)
			{
				break;
			}
			object obj13 = (object)array2 + obj9;
			object obj14 = obj10 + 1;
			obj9 -= 12;
			bool flag4 = (nint)obj14 < 1;
			object obj15 = !flag4;
			object obj16 = obj14 - 1;
			bool flag5 = obj16 == null;
			// not recovered: Unmanaged memory load: [v338 @ X9_v12-14]
			_ = 0;
			// not recovered: Unmanaged memory load: [v338 @ X9_v12-C]
			obj13 = 0;
			object obj17 = !flag5;
			object obj18 = obj15 & obj17;
			obj7 = obj10;
			if (obj18 != null)
			{
				continue;
			}
			goto IL_0331;
		}
		goto IL_03d1;
		IL_03d1:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0331:
		array = this.m__0024PrXNTc;
		goto IL_0340;
		IL_0340:
		if (array.Length != 0)
		{
			_ = trailEvery;
			Vector3[] array3 = this.m__0024PrXNTc;
			int num6 = array3.Length;
			object obj19 = _0024OzKTqy + 1;
			if ((nint)obj19 < array3.Length)
			{
				num6 = _0024OzKTqy + 1;
			}
			_0024OzKTqy = num6;
			return;
		}
		goto IL_03d1;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x192C690", Offset = "0x1928690", Length = "0x2B0")]
	private void _0024BJlIFZ(Player _1)
	{
		// not recovered: Unmanaged memory load: [3CD4910]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			_0024wEwgeZ = 0f;
			float time = Time.time;
			float time2 = Time.time;
			float num = time - _0024iIQJUn;
			_0024iIQJUn = time2;
			if (!((double)num < 8.0))
			{
				int num2 = _0024OzKTqy;
				if (_0024OzKTqy >= 1)
				{
					Vector3[] array = this.m__0024PrXNTc;
					if (this.m__0024PrXNTc != null)
					{
						object obj4 = _0024OzKTqy - 3;
						bool flag = (nint)obj4 < 0;
						int num3 = _0024OzKTqy ^ 3;
						int num4 = _0024OzKTqy ^ obj4;
						int num5 = num3 & num4;
						bool flag2 = num5 < 0;
						bool flag3 = flag == flag2;
						object obj5 = !flag3;
						object obj6 = ~obj5;
						if (obj6 != null)
						{
							num2 = 3;
						}
						object obj7 = num2 - 1;
						bool flag4 = (nint)obj7 < array.Length;
						object obj8 = !flag4;
						if (obj8 != null)
						{
							goto IL_03ac;
						}
						Player player = (Player)obj3;
						if (obj3 != null && (object)player.headCollider != null)
						{
							object obj9 = obj7 * 12;
							object obj10 = (object)this.m__0024PrXNTc + obj9;
							Transform transform = player.headCollider.transform;
							if ((object)transform != null)
							{
								Vector3 eulerAngles = transform.eulerAngles;
								object _2 = obj3;
								// not recovered: Unmanaged memory load: [v164 @ X8_v16+20]
								_0024HjHnKL((Player)_2, (Vector3)0, num, this.m__0024HjHnKL);
								return;
							}
						}
					}
					goto IL_039e;
				}
			}
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj11 = 0;
			_0024OzKTqy = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v329 @ X0_v16+98]
			object obj13 = 0;
			if ((bool)(UnityEngine.Object)obj13)
			{
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj14 = 0;
				object obj15 = default;
				Action _3 = new Action(obj2, (IntPtr)obj15);
				// not recovered: Unmanaged memory load: [3CD4918]
				obj15 = 0;
				IEnumerator routine = TeleportFade._0024XAUKMp(fadeMaterial, fadeOutTime, blackHold, fadeInTime, _3);
				Coroutine coroutine = StartCoroutine(routine);
				return;
			}
			Player player2 = (Player)obj3;
			if (obj3 != null && (object)player2.headCollider != null)
			{
				Transform transform2 = player2.headCollider.transform;
				if ((object)transform2 != null)
				{
					Vector3 position = transform2.position;
					_0024GIXhmU((Player)obj3, (Vector3)time2);
					return;
				}
			}
		}
		goto IL_039e;
		IL_03ac:
		throw new IndexOutOfRangeException();
		IL_039e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03ac;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x192CC50", Offset = "0x1928C50", Length = "0xD0")]
	private static void _0024jOehAC(Player _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj3 = 0;
		((WarNet)obj3)._0024myXIPy(out Vector3 _2, out float _3);
		TeleportFade._0024TMDkee(_1, _2, _3);
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x192CD20", Offset = "0x1928D20", Length = "0xBC")]
	private static int _0024PrXNTc()
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			}
			// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+110]
			if ((nint)0 == 1 && !Traitors._0024rBVOZE)
			{
				// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+114]
				return 0;
			}
		}
		return -1;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x192C940", Offset = "0x1928940", Length = "0x1E0")]
	private void _0024GIXhmU(Player _1, Vector3 _2)
	{
		Transform[] array = homes;
		if (homes == null || array.Length == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		Vector3 vector = _2;
		object obj2 = 4;
		Vector3 vector2 = (Vector3)2139095039;
		object obj3 = 0;
		UnityEngine.Object obj4 = null;
		object obj14 = default;
		float num2 = default;
		UnityEngine.Object obj18 = default;
		while (true)
		{
			object obj5 = obj2 - 4;
			bool flag = (nint)obj5 < array.Length;
			object obj6 = !flag;
			UnityEngine.Object obj7;
			Transform[] array2;
			float num;
			Vector3 vector3;
			object obj9;
			Vector3 vector4;
			object obj10;
			Transform[] array3;
			UnityEngine.Object obj11;
			if ((nint)obj5 < array.Length)
			{
				bool flag2 = (nint)obj5 < array.Length;
				obj6 = !flag2;
				if (obj6 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v114 @ X8_v7 (UnityEngine.Transform[])+v99 @ X25_v5*8]
				obj7 = (UnityEngine.Object)0;
				bool flag3 = obj3 == null;
				object obj8 = !flag3;
				if (obj8 == null)
				{
					obj3 = 1;
				}
				bool flag4 = obj7;
				array2 = homes;
				if (!flag4)
				{
					goto IL_0307;
				}
				bool flag5 = homes == null;
				num = num2;
				vector3 = vector;
				obj9 = obj2;
				vector4 = vector2;
				obj10 = obj3;
				array3 = homes;
				obj11 = obj4;
				if (!flag5)
				{
					bool flag6 = (nint)obj5 < array2.Length;
					obj6 = !flag6;
					if (obj6 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v375 @ X8_v14 (UnityEngine.Transform[])+v99 @ X25_v5*8]
					bool flag7 = (nint)0 == 0;
					num = num2;
					vector3 = vector;
					obj9 = obj2;
					vector4 = vector2;
					obj10 = obj3;
					array3 = homes;
					obj11 = obj4;
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [v375 @ X8_v14 (UnityEngine.Transform[])+v99 @ X25_v5*8]
						Vector3 position = ((Transform)0).position;
						object obj12 = vector - _2;
						object obj13 = obj14 - obj14;
						array2 = homes;
						object obj15 = obj12 * obj12;
						num2 = (float)obj13 * (float)obj13;
						vector3 = (Vector3)(obj15 + num2);
						bool flag8 = vector3 < vector2;
						obj6 = !flag8;
						if (vector3 >= vector2)
						{
							goto IL_0307;
						}
						bool flag9 = homes == null;
						num = num2;
						obj9 = obj2;
						vector4 = vector2;
						obj10 = obj3;
						array3 = homes;
						obj11 = obj4;
						if (!flag9)
						{
							bool flag10 = (nint)obj5 < array2.Length;
							obj6 = !flag10;
							if (obj6 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v375 @ X8_v14 (UnityEngine.Transform[])+v99 @ X25_v5*8]
							obj4 = (UnityEngine.Object)0;
							array3 = homes;
							goto IL_04dc;
						}
					}
				}
			}
			else
			{
				bool flag11 = obj3 == null;
				object obj16 = !flag11;
				if (obj16 == null)
				{
					object obj17 = obj;
					// not recovered: Unmanaged memory load: [v329 @ X0_v14+DC]
					array = (Transform[])0;
				}
				if (!obj4)
				{
					return;
				}
				bool flag12 = (object)obj4 == null;
				num = num2;
				vector3 = vector;
				obj7 = obj18;
				obj9 = obj2;
				vector4 = vector2;
				obj10 = obj3;
				array3 = array;
				obj11 = obj4;
				if (!flag12)
				{
					Vector3 position2 = ((Transform)obj4).position;
					Vector3 eulerAngles = ((Transform)obj4).eulerAngles;
					int _3 = _0024PrXNTc();
					_0024HjHnKL(_1, vector, num2, _3);
					return;
				}
			}
			goto IL_031c;
			IL_031c:
			num2 = num;
			vector = vector3;
			obj18 = obj7;
			obj2 = obj9;
			vector2 = vector4;
			obj3 = obj10;
			array = array3;
			obj4 = obj11;
			throw new NullReferenceException();
			IL_04dc:
			obj9 = obj2 + 1;
			bool flag13 = array3 == null;
			object obj19 = !flag13;
			num = num2;
			vector4 = vector3;
			obj10 = obj3;
			obj11 = obj4;
			vector = vector3;
			obj18 = obj7;
			obj2 = obj9;
			vector2 = vector3;
			array = array3;
			if (obj19 != null)
			{
				continue;
			}
			goto IL_031c;
			IL_0307:
			vector3 = vector2;
			array3 = array2;
			goto IL_04dc;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x192CB28", Offset = "0x1928B28", Length = "0x128")]
	private void _0024HjHnKL(Player _1, Vector3 _2, float _3, int _4)
	{
		// not recovered: Unmanaged memory load: [3CD4920]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4928]
		object obj4 = 0;
		object obj5 = obj2 + 24;
		obj5 = _1;
		// not recovered: Method not found @1833880
		Action _5 = new Action(obj2, (IntPtr)obj4);
		IEnumerator routine = TeleportFade._0024XAUKMp(fadeMaterial, fadeOutTime, blackHold, fadeInTime, _5);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x192CDE4", Offset = "0x1928DE4", Length = "0xA0")]
	public FallBarrier()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		floorY = -15f;
		fadeInTime = 0.9f;
		// not recovered: Unmanaged memory load: [A1D060]
		fadeOutTime = 0f;
		// not recovered: Unmanaged memory load: [A1F460]
		strayTime = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 112;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		this.m__0024HjHnKL = -1;
		_0024iIQJUn = -99f;
		base._002Ector();
	}
}
