using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000159")]
public class Armory : MonoBehaviour
{
	[Token(Token = "0x200015A")]
	private class _0024yDFFzA
	{
		[Token(Token = "0x4000D09")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024ZKerVS;

		[Token(Token = "0x4000D0A")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024vEqwvt;

		[Token(Token = "0x4000D0B")]
		[FieldOffset(Offset = "0x20")]
		public int _0024fEDQdV;

		[Token(Token = "0x4000D0C")]
		[FieldOffset(Offset = "0x24")]
		public int _0024CgEJyb;

		[Token(Token = "0x4000D0D")]
		[FieldOffset(Offset = "0x28")]
		public int _0024XNXyFh;

		[Token(Token = "0x4000D0E")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024IXHmQQ;

		[Token(Token = "0x4000D0F")]
		[FieldOffset(Offset = "0x30")]
		public float _0024PVPalW = -1f;

		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x194E14C", Offset = "0x194A14C", Length = "0x10")]
		public _0024yDFFzA()
		{
		}
	}

	[Token(Token = "0x200015B")]
	private class _0024hsSbaN
	{
		[Token(Token = "0x4000D10")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024ifJmtq;

		[Token(Token = "0x4000D11")]
		[FieldOffset(Offset = "0x18")]
		public float _0024ArXFOF;

		[Token(Token = "0x4000D12")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024hEvoxI = -1f;

		[Token(Token = "0x4000D13")]
		[FieldOffset(Offset = "0x20")]
		public Renderer[] _0024jJPGqZ;

		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x194EA64", Offset = "0x194AA64", Length = "0x10")]
		public _0024hsSbaN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000CF3")]
	private static Armory _0024ZfbvOQ;

	[Token(Token = "0x4000CF4")]
	public const int _0024QwwFbW = 162;

	[Token(Token = "0x4000CF5")]
	[FieldOffset(Offset = "0x20")]
	public Gun[] guns;

	[Token(Token = "0x4000CF6")]
	[FieldOffset(Offset = "0x28")]
	public GunMag[] mags;

	[Token(Token = "0x4000CF7")]
	[FieldOffset(Offset = "0x30")]
	public Transform[] slots;

	[Token(Token = "0x4000CF8")]
	[FieldOffset(Offset = "0x38")]
	public int[] slotTypes;

	[Token(Token = "0x4000CF9")]
	[FieldOffset(Offset = "0x40")]
	public float returnDelay;

	[Token(Token = "0x4000CFA")]
	[FieldOffset(Offset = "0x44")]
	public float returnDistance;

	[Token(Token = "0x4000CFB")]
	[FieldOffset(Offset = "0x48")]
	public bool spawnOnStart;

	[Token(Token = "0x4000CFC")]
	[FieldOffset(Offset = "0x4C")]
	public float respawnDelay;

	[Token(Token = "0x4000CFD")]
	[FieldOffset(Offset = "0x50")]
	public float droppedLifetime;

	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x54")]
	public float fadeTime;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x58")]
	public int maxDropped;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip dropClip;

	[Token(Token = "0x4000D01")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024yDFFzA> _0024ZDMcSa;

	[Token(Token = "0x4000D02")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<Gun> _0024ZTGBem;

	[Token(Token = "0x4000D03")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024hsSbaN> _0024Evhrbn;

	[Token(Token = "0x4000D04")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<int, Gun> _0024LXjTeY;

	[Token(Token = "0x4000D05")]
	[FieldOffset(Offset = "0x88")]
	private readonly Dictionary<int, _0024yDFFzA> _0024OEZkBs;

	[Token(Token = "0x4000D06")]
	[FieldOffset(Offset = "0x90")]
	private MaterialPropertyBlock _0024AYpCYe;

	[CompilerGenerated]
	[Token(Token = "0x4000D07")]
	[FieldOffset(Offset = "0x98")]
	private bool _0024LKGmyG;

	[Token(Token = "0x4000D08")]
	[FieldOffset(Offset = "0x99")]
	private bool _0024TzCOhm;

	[Token(Token = "0x17000156")]
	public static Armory _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0x194D8CC", Offset = "0x19498CC", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Armory)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A5D")]
		[Address(RVA = "0x194D914", Offset = "0x1949914", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000157")]
	public IReadOnlyList<Gun> _0024TuhcKq
	{
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x194D96C", Offset = "0x194996C", Length = "0x8")]
		get
		{
			return _0024ZTGBem;
		}
	}

	[Token(Token = "0x17000158")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x194D974", Offset = "0x1949974", Length = "0x8")]
		get
		{
			return _0024LKGmyG;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x194D97C", Offset = "0x194997C", Length = "0x8")]
		private set
		{
			_0024LKGmyG = value;
		}
	}

	[Token(Token = "0x6000A61")]
	[Address(RVA = "0x194D984", Offset = "0x1949984", Length = "0x314")]
	public unsafe void _0024DGxZtE(bool _1)
	{
		object obj = !_1;
		bool flag = (byte)(1 & obj) != 0;
		_0024TzCOhm = flag;
		bool flag2 = _0024ZDMcSa == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		bool flag4 = default;
		bool flag3 = flag4;
		bool flag5 = _1;
		UnityEngine.Object obj2 = (UnityEngine.Object)66646016;
		List<System.__Canon>.Enumerator enumerator4;
		object obj5 = default;
		NullReferenceException ex = default;
		List<System.__Canon>.Enumerator enumerator7 = default;
		float num;
		NullReferenceException ex3;
		if (!flag2)
		{
			List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)_0024ZDMcSa).GetEnumerator();
			object obj3 = 0;
			obj2 = (UnityEngine.Object)66646016;
			List<System.__Canon>.Enumerator enumerator5 = default;
			while (true)
			{
				if (enumerator2.MoveNext())
				{
					if (flag4)
					{
						// not recovered: Unmanaged memory load: [v109 @ stack_-88 (System.Boolean)+10]
						obj2 = (UnityEngine.Object)0;
						bool flag6 = obj3 == null;
						object obj4 = !flag6;
						if (obj4 == null)
						{
							obj3 = 1;
						}
						if (!obj2)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v109 @ stack_-88 (System.Boolean)+10]
						bool flag7 = (nint)0 == 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						obj5 = 0;
						flag3 = false;
						enumerator4 = enumerator5;
						flag5 = false;
						ex = (NullReferenceException)(&enumerator2);
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v109 @ stack_-88 (System.Boolean)+10]
							bool flag8 = ((Gun)0)._0024RDPaOs;
							bool flag9 = !flag8;
							object obj6 = !flag9;
							if (obj6 == null)
							{
								// not recovered: Unmanaged memory load: [v109 @ stack_-88 (System.Boolean)+10]
								_0024VuaIjd((Gun)0);
							}
							continue;
						}
						goto IL_0452;
					}
					NullReferenceException ex2 = new NullReferenceException();
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj5 = 0;
					flag3 = false;
					enumerator4 = enumerator5;
					flag5 = false;
					ex = (NullReferenceException)(&enumerator2);
				}
				else
				{
					// not recovered: Method not found @277284C
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj5 = 0;
					enumerator2 = enumerator5;
					flag3 = false;
					num = (float)enumerator5;
					flag5 = false;
					ex = (NullReferenceException)(&enumerator2);
					ex3 = (NullReferenceException)(&enumerator2);
					bool flag10 = !_1;
					object obj7 = !flag10;
					if (obj7 != null)
					{
						return;
					}
					num = Time.time;
					bool flag11 = _0024Evhrbn == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj5 = 0;
					enumerator2 = enumerator5;
					flag3 = false;
					flag5 = false;
					ex = (NullReferenceException)(&enumerator2);
					if (flag11)
					{
						break;
					}
					List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)_0024Evhrbn).GetEnumerator();
					enumerator4 = enumerator7;
					if (!enumerator.MoveNext())
					{
						goto IL_038f;
					}
					bool flag12 = false;
					enumerator = enumerator7;
					obj5 = 0;
					flag3 = false;
					flag5 = false;
					ex = (NullReferenceException)(&enumerator);
				}
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_0452;
				IL_0452:
				NullReferenceException ex5 = new NullReferenceException();
				float num2 = (float)enumerator4;
				NullReferenceException ex6 = new NullReferenceException();
				num = num2;
				break;
			}
		}
		ex3 = new NullReferenceException();
		goto IL_048c;
		IL_038f:
		// not recovered: Method not found @277284C
		enumerator = enumerator7;
		obj5 = 0;
		flag3 = false;
		num = (float)enumerator4;
		flag5 = false;
		ex = (NullReferenceException)(&enumerator);
		ex3 = (NullReferenceException)(&enumerator);
		goto IL_03db;
		IL_06d1:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_03db:
		bool flag13 = !flag3;
		object obj8 = !flag13;
		if (obj8 == null)
		{
			return;
		}
		goto IL_048c;
		IL_048c:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex7;
		if ((flag5 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			flag3 = true;
			obj9 = obj5;
		}
		else
		{
			bool flag14 = !flag5;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag14)
			{
				goto IL_06d1;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj5 = obj10;
		}
		// not recovered: Method not found @277284C
		bool flag15 = obj9 == null;
		flag5 = false;
		ex3 = ex;
		if (flag15)
		{
			goto IL_03db;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		flag5 = false;
		ex7 = ex9;
		goto IL_06d1;
	}

	[Token(Token = "0x6000A62")]
	[Address(RVA = "0x194DC98", Offset = "0x1949C98", Length = "0x100")]
	private void _0024VuaIjd(Gun _1)
	{
		_1._0024lMBnxl(_0024TzCOhm);
		Collider[] array = _1._0024QjUwZA;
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
			// not recovered: Unmanaged memory load: [v50 @ X24_v4+v52 @ X22_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				bool flag3 = !_0024TzCOhm;
				// not recovered: Unmanaged memory load: [v50 @ X24_v4+v52 @ X22_v5*8]
				((Collider)0).enabled = flag3;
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

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0x194DD98", Offset = "0x1949D98", Length = "0xB0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD52E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		_ = dropClip;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v64 @ X9_v1+98]
		object obj7 = 0;
		obj7 = this;
		object obj8 = obj5;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0x194DE48", Offset = "0x1949E48", Length = "0x10")]
	private void Start()
	{
		if (~(spawnOnStart ? 1u : 0u) == 0)
		{
			_0024wjSFIF();
		}
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0x194DE58", Offset = "0x1949E58", Length = "0x284")]
	public void _0024wjSFIF()
	{
		if (~(_0024LKGmyG ? 1u : 0u) == 0)
		{
			return;
		}
		Gun[] array = guns;
		if (guns == null || array.Length == 0)
		{
			return;
		}
		Transform[] array2 = slots;
		_0024LKGmyG = true;
		if (slots != null)
		{
			// not recovered: Unmanaged memory load: [3CD52F0]
			object obj = 0;
			object obj2 = 4;
			object obj3 = 0;
			int num = 0;
			object obj19;
			do
			{
				int num2 = obj2 - 4;
				if (num2 >= array2.Length)
				{
					return;
				}
				int num3 = _0024sbKbcR(num2);
				int num4 = (int)(num3 & 0x80000000L);
				bool flag = num4 == 0;
				object obj4 = !flag;
				if (obj4 != null)
				{
					goto IL_04f1;
				}
				Gun[] array3 = guns;
				if (guns == null)
				{
					break;
				}
				bool flag2 = num3 < array3.Length;
				object obj5 = !flag2;
				if (obj5 == null)
				{
					object obj6 = guns + num3;
					bool flag3 = obj3 == null;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						obj3 = 1;
					}
					// not recovered: Unmanaged memory load: [v392 @ X8_v14+20]
					if (!(UnityEngine.Object)0)
					{
						goto IL_04f1;
					}
					Transform[] array4 = slots;
					if (slots == null)
					{
						break;
					}
					bool flag4 = num2 < array4.Length;
					object obj8 = !flag4;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [v346 @ X8_v16 (UnityEngine.Transform[])+v103 @ X29_v4*8]
						if (!(UnityEngine.Object)0)
						{
							goto IL_04f1;
						}
						// not recovered: Unmanaged memory load: [3CD5300]
						object obj9 = 0;
						object obj10 = new object();
						_ = 3212836864L;
						Transform[] array5 = slots;
						if (slots == null)
						{
							break;
						}
						bool flag5 = num2 < array5.Length;
						object obj11 = !flag5;
						if (obj11 == null)
						{
							object obj12 = obj10 + 24;
							// not recovered: Unmanaged memory load: [v347 @ X8_v19 (UnityEngine.Transform[])+v103 @ X29_v4*8]
							obj12 = 0;
							// not recovered: Method not found @1833880
							float time = Time.time;
							Transform[] array6 = slots;
							if (slots == null)
							{
								break;
							}
							bool flag6 = num2 < array6.Length;
							object obj13 = !flag6;
							if (obj13 == null)
							{
								// not recovered: Unmanaged memory load: [v348 @ X8_v20 (UnityEngine.Transform[])+v103 @ X29_v4*8]
								Gun gun = _0024fluIAw(num3, (Transform)0, num);
								object obj14 = obj10 + 16;
								obj14 = gun;
								// not recovered: Method not found @1833880
								List<System.__Canon> list = (List<System.__Canon>)(object)_0024ZDMcSa;
								if (_0024ZDMcSa == null)
								{
									break;
								}
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								if (list._items == null)
								{
									break;
								}
								bool flag7 = list._size < items.Length;
								object obj15 = !flag7;
								if (obj15 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag8 = list._size < items.Length;
									object obj16 = !flag8;
									if (obj16 != null)
									{
										goto IL_054f;
									}
									object obj17 = list._items + list._size;
									object obj18 = obj17 + 32;
									obj18 = obj10;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024ZDMcSa).AddWithResize((System.__Canon)obj10);
								}
								if (_0024OEZkBs == null)
								{
									break;
								}
								((Dictionary<int, System.__Canon>)(object)_0024OEZkBs)[num2] = (System.__Canon)obj10;
								goto IL_04f1;
							}
						}
					}
				}
				goto IL_054f;
				IL_04f1:
				array2 = slots;
				obj2++;
				num += 256;
				bool flag9 = slots == null;
				obj19 = !flag9;
			}
			while (obj19 != null);
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_054f;
		IL_054f:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0x194E0DC", Offset = "0x194A0DC", Length = "0x70")]
	public int _0024sbKbcR(int _1)
	{
		Gun[] array = guns;
		if (guns == null || array.Length == 0)
		{
			return -1;
		}
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			int[] array2 = slotTypes;
			if (slotTypes != null && array2.Length > _1)
			{
				Transform[] array3 = slots;
				if (slots != null && array3.Length > _1)
				{
					object obj2 = slotTypes + _1;
					int num2 = array.Length - 1;
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					object obj3 = -num2;
					bool flag2 = (nint)obj3 < 0;
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					int num3 = (int)((nint)0 ^ (nint)num2);
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					int num4 = 0 ^ obj3;
					int num5 = num3 & num4;
					bool flag3 = num5 < 0;
					bool flag4 = flag2 == flag3;
					object obj4 = !flag4;
					object obj5 = ~obj4;
					if (obj5 == null)
					{
						// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
						num2 = 0;
					}
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					bool flag5 = (nint)0 < (nint)0;
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					int num7 = (int)(num6 ^ 0);
					// not recovered: Unmanaged memory load: [v97 @ X9_v4+20]
					int num8 = (int)((nint)0 & (nint)num7);
					bool flag6 = num8 < 0;
					bool flag7 = flag5 == flag6;
					object obj6 = !flag7;
					object obj7 = ~obj6;
					if (obj7 == null)
					{
						return 0;
					}
					return num2;
				}
			}
		}
		int num9 = _1 / array.Length;
		object obj8 = num9 * array.Length;
		return _1 - obj8;
	}

	[Token(Token = "0x6000A67")]
	[Address(RVA = "0x194E15C", Offset = "0x194A15C", Length = "0xC")]
	private static int _0024kFLhKS(int _1, int _2)
	{
		// not recovered: Not implemented instruction: "Instruction BFI not yet implemented."
		return _2;
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0x194E168", Offset = "0x194A168", Length = "0x224")]
	private Gun _0024fluIAw(int _1, Transform _2, int _3)
	{
		Gun[] array = guns;
		if (guns != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_0370;
			}
			if ((object)_2 != null)
			{
				// not recovered: Unmanaged memory load: [3CD5310]
				object obj5 = 0;
				object obj6 = guns + _1;
				Vector3 position = _2.position;
				Quaternion rotation = _2.rotation;
				// not recovered: Method not found @1F3AF14
				Gun[] array2 = guns;
				if (guns != null)
				{
					bool flag3 = array2.Length < _1;
					object obj7 = !flag3;
					object obj8 = array2.Length - _1;
					bool flag4 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag4;
					if (obj10 != null)
					{
						goto IL_0370;
					}
					object obj11 = guns + _1;
					// not recovered: Unmanaged memory load: [v169 @ X8_v9+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v169 @ X8_v9+20]
						string text = ((UnityEngine.Object)0).name;
						UnityEngine.Object obj12 = default;
						if ((object)obj12 != null)
						{
							obj12.name = text;
							((Armory)obj12)._0024SBITTe((Gun)obj12, _2);
							List<System.__Canon> list = (List<System.__Canon>)(object)_0024ZTGBem;
							if (_0024ZTGBem != null)
							{
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag5 = list._size < items.Length;
									object obj13 = !flag5;
									if (obj13 == null)
									{
										int size = list._size + 1;
										list._size = size;
										bool flag6 = list._size < items.Length;
										object obj14 = !flag6;
										if (obj14 != null)
										{
											goto IL_0370;
										}
										object obj15 = list._items + list._size;
										object obj16 = obj15 + 32;
										obj16 = obj12;
										// not recovered: Method not found @1833880
									}
									else
									{
										((List<System.__Canon>)(object)_0024ZTGBem).AddWithResize((System.__Canon)(object)obj12);
									}
									_0024dupwuD((Gun)obj12, _3);
									if (~(_0024TzCOhm ? 1u : 0u) == 0)
									{
										_0024VuaIjd((Gun)obj12);
									}
									return (Gun)obj12;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0370;
		IL_0370:
		return (Gun)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0x194E4F8", Offset = "0x194A4F8", Length = "0x110")]
	private void _0024dupwuD(Gun _1, int _2)
	{
		int num = (int)(_1._0024QSylLy & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null && ((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).TryGetValue(_1._0024QSylLy, out System.__Canon value) && (UnityEngine.Object)(object)value == _1)
		{
			bool flag2 = ((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).Remove(_1._0024QSylLy);
		}
		_1._0024QSylLy = _2;
		((Dictionary<int, System.__Canon>)(object)_0024LXjTeY)[_2] = (System.__Canon)(object)_1;
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0x194E608", Offset = "0x194A608", Length = "0xDC")]
	public Gun _0024EQNKxJ(int _1)
	{
		if (_0024LXjTeY != null)
		{
			if (((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).TryGetValue(_1, out System.__Canon value) && (bool)(UnityEngine.Object)(object)value)
			{
				return (Gun)(object)value;
			}
			if (_0024LXjTeY != null)
			{
				bool flag = ((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).Remove(_1);
				return null;
			}
		}
		return (Gun)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0x194E6E4", Offset = "0x194A6E4", Length = "0x380")]
	public Gun _0024sCLTGK(int _1, Vector3 _2, Quaternion _3)
	{
		Gun gun = _0024EQNKxJ(_1);
		bool flag = gun;
		bool flag2 = !flag;
		object obj = !flag2;
		Gun result = gun;
		int num;
		System.__Canon value;
		System.__Canon _Canon;
		if (obj == null)
		{
			Gun[] array = guns;
			if (guns == null || array.Length == 0)
			{
				goto IL_0621;
			}
			if (_0024OEZkBs != null)
			{
				num = _1 >> 8;
				// not recovered: Unmanaged memory load: [3CD5330]
				object obj2 = 0;
				bool flag3 = ((Dictionary<int, System.__Canon>)(object)_0024OEZkBs).TryGetValue(num, out value);
				bool flag4 = !flag3;
				_Canon = value;
				if (flag4)
				{
					goto IL_01d6;
				}
				if (value != null)
				{
					// not recovered: Unmanaged memory load: [v172 @ stack_-68_v6 (System.__Canon)+10]
					bool flag5 = (UnityEngine.Object)0;
					bool flag6 = !flag5;
					_Canon = value;
					if (flag6)
					{
						goto IL_01d6;
					}
					if (value != null)
					{
						// not recovered: Unmanaged memory load: [v172 @ stack_-68_v6 (System.__Canon)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v172 @ stack_-68_v6 (System.__Canon)+10]
							bool flag7 = ((Gun)0)._0024RDPaOs;
							bool flag8 = !flag7;
							_Canon = value;
							if (!flag8)
							{
								goto IL_01d6;
							}
							if (value != null)
							{
								_Canon = value;
								goto IL_01f3;
							}
						}
					}
				}
			}
			goto IL_06b0;
		}
		goto IL_06df;
		IL_028f:
		Gun[] array2 = guns;
		int num2;
		if (guns != null)
		{
			if (num2 >= array2.Length)
			{
				goto IL_0621;
			}
			object obj3 = guns + num2;
			// not recovered: Unmanaged memory load: [v205 @ X8_v15+20]
			bool flag9 = (UnityEngine.Object)0;
			bool flag10 = !flag9;
			result = null;
			if (flag10)
			{
				goto IL_06df;
			}
			Gun[] array3 = guns;
			if (guns != null)
			{
				bool flag11 = num2 < array3.Length;
				object obj4 = !flag11;
				if (obj4 != null)
				{
					goto IL_06be;
				}
				object obj5 = guns + num2;
				// not recovered: Unmanaged memory load: [3CD5310]
				object obj6 = 0;
				// not recovered: Method not found @1F3AF14
				Gun[] array4 = guns;
				if (guns != null)
				{
					bool flag12 = num2 < array4.Length;
					object obj7 = !flag12;
					if (obj7 != null)
					{
						goto IL_06be;
					}
					object obj8 = guns + num2;
					// not recovered: Unmanaged memory load: [v404 @ X8_v19+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v404 @ X8_v19+20]
						string text = ((UnityEngine.Object)0).name;
						Gun gun2 = default;
						if ((object)gun2 != null)
						{
							gun2.name = text;
							gun2.typeIndex = num2;
							if ((bool)gun2._0024iVIMjA)
							{
								if ((object)gun2._0024iVIMjA == null)
								{
									goto IL_06b0;
								}
								gun2._0024iVIMjA.isKinematic = true;
							}
							if (_0024ZTGBem != null)
							{
								// not recovered: Unmanaged memory load: [3CD5308]
								object obj9 = 0;
								// not recovered: Method not found @15D4C9C
								_0024dupwuD(gun2, _1);
								// not recovered: Unmanaged memory load: [3CD5340]
								object obj10 = 0;
								object obj11 = new object();
								_ = 3212836864L;
								object obj12 = obj11 + 16;
								obj12 = gun2;
								// not recovered: Method not found @1833880
								float time = Time.time;
								if (_0024Evhrbn != null)
								{
									// not recovered: Unmanaged memory load: [3CD5338]
									object obj13 = 0;
									// not recovered: Method not found @15D4C9C
									bool flag13 = value == null;
									result = gun2;
									if (!flag13)
									{
										result = gun2;
										object obj14 = _1 + 1;
										object obj15 = obj14 & 0xFF;
										result = gun2;
									}
									goto IL_06df;
								}
							}
						}
					}
				}
			}
		}
		goto IL_06b0;
		IL_06df:
		return result;
		IL_06be:
		return (Gun)(object)new IndexOutOfRangeException();
		IL_0621:
		result = null;
		goto IL_06df;
		IL_01d6:
		if (_Canon != null)
		{
			goto IL_01f3;
		}
		int num3 = _0024sbKbcR(num);
		int num4 = (int)(num3 & 0x80000000L);
		bool flag14 = num4 == 0;
		object obj16 = !flag14;
		num2 = num3;
		if (obj16 == null)
		{
			goto IL_028f;
		}
		goto IL_0621;
		IL_06b0:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06be;
		IL_01f3:
		// not recovered: Unmanaged memory load: [v250 @ X8_v28 (System.__Canon)+28]
		num2 = 0;
		// not recovered: Unmanaged memory load: [v250 @ X8_v28 (System.__Canon)+28]
		if (0 == 0)
		{
			goto IL_028f;
		}
		goto IL_0621;
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0x194E38C", Offset = "0x194A38C", Length = "0x16C")]
	private void _0024SBITTe(Gun _1, Transform _2)
	{
		Transform transform = _1.transform;
		Vector3 position = _2.position;
		Quaternion rotation = _2.rotation;
		Vector3 vector = default;
		transform.SetPositionAndRotation(vector, (Quaternion)vector);
		if ((bool)_1._0024iVIMjA)
		{
			bool isKinematic = _1._0024iVIMjA.isKinematic;
			bool flag = !isKinematic;
			object obj = !flag;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v177 @ X8_v7+98]
				object obj4 = 0;
				_1._0024iVIMjA.linearVelocity = (Vector3)obj4;
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v178 @ X8_v9+98]
				object obj6 = 0;
				_1._0024iVIMjA.angularVelocity = (Vector3)obj6;
			}
			_1._0024iVIMjA.isKinematic = true;
		}
		_1._0024xMeABE();
	}

	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0x194EA74", Offset = "0x194AA74", Length = "0x398")]
	private void Update()
	{
		float time = Time.time;
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024ZDMcSa;
		if (_0024ZDMcSa != null)
		{
			// not recovered: Unmanaged memory load: [3CD5340]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD5338]
			object obj2 = 0;
			float num = time;
			nint num3 = default;
			nint num2 = num3;
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [A1DEAC]
			object obj4 = 0;
			int num4 = 0;
			float num7 = default;
			float num9 = default;
			object obj19;
			do
			{
				bool flag = num4 >= list._size;
				num3 = num2;
				float _ = time;
				float num8;
				float num13;
				float num14;
				if (!flag)
				{
					System.__Canon _Canon = list[num4];
					bool flag2 = _Canon == null;
					num3 = num4;
					_ = time;
					if (flag2)
					{
						break;
					}
					object obj5 = _Canon + 16;
					bool flag3 = obj3 == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						obj3 = 1;
					}
					if ((bool)(UnityEngine.Object)obj5)
					{
						bool flag4 = obj5 == null;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag4)
						{
							break;
						}
						Transform transform = ((Component)obj5).transform;
						bool flag5 = (object)transform == null;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag5)
						{
							break;
						}
						Vector3 position = transform.position;
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
						bool flag6 = (nint)0 == 0;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag6)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
						Vector3 position2 = ((Transform)0).position;
						float num5 = num - num;
						float num6 = num7 - num7;
						num8 = num9 - num9;
						float num10 = num5 * num5;
						float num11 = num6 * num6;
						float num12 = num10 + num11;
						num13 = num8 * num8;
						num14 = num13 + num12;
						bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
						num3 = unchecked((nint)null);
						if (flag7)
						{
							goto IL_08f8;
						}
						bool flag8 = obj5 == null;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag8)
						{
							break;
						}
						Transform transform2 = ((Component)obj5).transform;
						bool flag9 = (object)transform2 == null;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag9)
						{
							break;
						}
						Vector3 position3 = transform2.position;
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
						bool flag10 = (nint)0 == 0;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag10)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
						Vector3 position4 = ((Transform)0).position;
						bool flag11 = obj5 == null;
						num3 = unchecked((nint)null);
						_ = time;
						if (flag11)
						{
							break;
						}
						bool flag12 = ((Gun)obj5)._0024RDPaOs;
						bool flag13 = !flag12;
						object obj7 = !flag13;
						num9 = num8;
						num7 = num13;
						float num15 = num14;
						if (obj7 == null)
						{
							float num16 = num14 - num14;
							float num17 = num13 - num13;
							num9 = num8 - num8;
							float num18 = num16 * num16;
							float num19 = num17 * num17;
							float num20 = num18 + num19;
							float num21 = num9 * num9;
							num15 = num21 + num20;
							num7 = returnDistance * returnDistance;
							if (!(num15 > num7))
							{
								num7 = returnDelay;
								float num22 = time;
								// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+2C]
								num = num22 - 0f;
								bool flag14 = !(num > returnDelay);
								num3 = unchecked((nint)null);
								// not recovered: Unmanaged memory load: [A1DEAC]
								obj4 = 0;
								if (!flag14)
								{
									bool flag15 = flag12;
									// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+10]
									nint num23 = 0;
									// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
									((Armory)flag15)._0024SBITTe((Gun)num23, (Transform)0);
									// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+10]
									num3 = 0;
									// not recovered: Unmanaged memory load: [A1DEAC]
									obj4 = 0;
								}
								goto IL_091a;
							}
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024Evhrbn;
						object obj8 = new object();
						long num27 = 3212836864L;
						num3 = (nint)obj5;
						object obj9 = obj8 + 16;
						obj9 = obj5;
						// not recovered: Method not found @1833880
						bool flag16 = _0024Evhrbn == null;
						_ = time;
						if (flag16)
						{
							break;
						}
						System.__Canon[] items = list2._items;
						object obj10 = obj2;
						int version = list2._version + 1;
						list2._version = version;
						bool flag17 = list2._items == null;
						_ = time;
						if (flag17)
						{
							break;
						}
						bool flag18 = list2._size < items.Length;
						object obj11 = !flag18;
						if (obj11 == null)
						{
							int size = list2._size + 1;
							list2._size = size;
							obj10 = items.Length;
							bool flag19 = list2._size < items.Length;
							object obj12 = !flag19;
							if (obj12 != null)
							{
								goto IL_0895;
							}
							object obj13 = list2._items + list2._size;
							object obj14 = obj13 + 32;
							obj14 = obj8;
							// not recovered: Method not found @1833880
							object obj15 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v483 @ X9_v5+38]
							object obj16 = 0;
							// not recovered: Unmanaged memory load: [v628 @ X8_v18+58]
							object obj15 = 0;
							((List<System.__Canon>)(object)_0024Evhrbn).AddWithResize((System.__Canon)obj8);
						}
						int num28 = 0;
						// not recovered: Method not found @1833880
						num = time + respawnDelay;
						num3 = unchecked((nint)null);
						// not recovered: Unmanaged memory load: [A1DEAC]
						obj4 = 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+30]
						num = 0f;
						// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+30]
						if ((nint)0 < (nint)0)
						{
							num = time + respawnDelay;
						}
						bool flag20 = time < num;
						num3 = unchecked((nint)null);
						if (!flag20)
						{
							Gun[] array = guns;
							bool flag21 = guns == null;
							num3 = unchecked((nint)null);
							_ = time;
							if (flag21)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+28]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+28]
							bool flag22 = (nint)0 < (nint)array.Length;
							object obj17 = !flag22;
							if (obj17 != null)
							{
								goto IL_0895;
							}
							Gun[] array2 = guns;
							// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+28]
							object obj18 = array2 + 0;
							// not recovered: Unmanaged memory load: [v549 @ X8_v13+20]
							bool flag23 = (UnityEngine.Object)0;
							bool flag24 = !flag23;
							num3 = unchecked((nint)null);
							if (!flag24)
							{
								// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+20]
								obj10 = 0;
								// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+24]
								int num24 = (int)((nint)0 + (nint)1);
								int num25 = num24 & 0xFF;
								// not recovered: Not implemented instruction: "Instruction BFI not yet implemented."
								// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+28]
								nint num26 = 0;
								// not recovered: Unmanaged memory load: [v263 @ X0_v9 (System.__Canon)+18]
								Gun gun = _0024fluIAw((int)num26, (Transform)0, num24);
								// not recovered: Method not found @1833880
								long num29 = 3212836864L;
								num8 = num9;
								num13 = num7;
								num14 = num;
								num3 = (nint)gun;
								goto IL_08f8;
							}
						}
					}
					goto IL_091a;
				}
				_0024mfgVva(_);
				return;
				IL_0895:
				throw new IndexOutOfRangeException();
				IL_08f8:
				num9 = num8;
				num7 = num13;
				num = num14;
				goto IL_091a;
				IL_091a:
				list = (List<System.__Canon>)(object)_0024ZDMcSa;
				num4++;
				bool flag25 = _0024ZDMcSa == null;
				obj19 = !flag25;
				_ = time;
				num2 = num3;
			}
			while (obj19 != null);
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0x194EE0C", Offset = "0x194AE0C", Length = "0x36C")]
	private void _0024mfgVva(float _1)
	{
		List<_0024hsSbaN> list = _0024Evhrbn;
		int num = list._size;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		object obj2;
		object obj3;
		float num2;
		if (list._size >= 1)
		{
			num2 = _1;
			obj2 = 0;
			obj3 = 0;
			do
			{
				num--;
				System.__Canon _2 = ((List<System.__Canon>)(object)_0024Evhrbn)[num];
				bool flag = obj2 == null;
				object obj4 = !flag;
				if (obj4 == null)
				{
					object obj5 = obj;
					// not recovered: Unmanaged memory load: [v490 @ X0_v56+DC]
					list = (List<_0024hsSbaN>)0;
					obj2 = 1;
				}
				// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+10]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+10]
					bool flag2 = ((Gun)0)._0024RDPaOs;
					bool flag3 = !flag2;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+10]
						Component component = (Component)0;
						// not recovered: Unmanaged memory load: [v253 @ X0_v52 (UnityEngine.Component)+218]
						if ((nint)0 == 0)
						{
							// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+1C]
							num2 = 0f;
							// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+1C]
							if ((nint)0 >= (nint)0)
							{
								continue;
							}
							float num3 = droppedLifetime;
							obj3++;
							float num4 = _1;
							// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+18]
							num2 = num4 - 0f;
							if (!(num2 > droppedLifetime))
							{
								Transform transform = component.transform;
								Vector3 position = transform.position;
								if (!((double)droppedLifetime < -30.0))
								{
								}
							}
							continue;
						}
					}
					// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+1C]
					num2 = 0f;
					// not recovered: Unmanaged memory load: [v251 @ X0_v41 (System.__Canon)+1C]
					if ((nint)0 >= (nint)0)
					{
						_0024niwDsg((_0024hsSbaN)(object)_2, 1f);
						num2 = 1f;
					}
					_ = 3212836864L;
				}
				else
				{
					((List<System.__Canon>)(object)_0024Evhrbn).RemoveAt(num);
				}
			}
			while (num > 0);
		}
		else
		{
			num2 = _1;
			obj2 = 0;
			obj3 = 0;
		}
		if ((nint)obj3 > maxDropped)
		{
			float num5 = num2;
			object obj7 = obj2;
			int num6 = 0;
			bool flag8;
			do
			{
				List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024Evhrbn;
				bool flag4 = num6 >= list2._size;
				num2 = num5;
				obj2 = obj7;
				if (flag4)
				{
					break;
				}
				System.__Canon _Canon = list2[num6];
				bool flag5 = obj7 == null;
				object obj8 = !flag5;
				if (obj8 == null)
				{
					obj7 = 1;
				}
				// not recovered: Unmanaged memory load: [v257 @ X0_v29 (System.__Canon)+10]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v257 @ X0_v29 (System.__Canon)+10]
					bool flag6 = ((Gun)0)._0024RDPaOs;
					bool flag7 = !flag6;
					object obj9 = !flag7;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [v257 @ X0_v29 (System.__Canon)+1C]
						num5 = 0f;
						// not recovered: Unmanaged memory load: [v257 @ X0_v29 (System.__Canon)+1C]
						if ((nint)0 < (nint)0)
						{
							obj3--;
						}
					}
				}
				num6++;
				flag8 = (nint)obj3 > maxDropped;
				num2 = num5;
				obj2 = obj7;
			}
			while (flag8);
		}
		List<_0024hsSbaN> list3 = _0024Evhrbn;
		int num7 = list3._size;
		if (list3._size < 1)
		{
			return;
		}
		do
		{
			num7--;
			System.__Canon _3 = ((List<System.__Canon>)(object)_0024Evhrbn)[num7];
			bool flag9 = obj2 == null;
			object obj10 = !flag9;
			if (obj10 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+10]
			if (!(UnityEngine.Object)0)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+1C]
			num2 = 0f;
			// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+1C]
			if ((nint)0 < (nint)0)
			{
				continue;
			}
			float num3 = fadeTime;
			float num8 = _1;
			// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+1C]
			float num9 = num8 - 0f;
			float num10 = fadeTime;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (num10 < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DBB4]
				num3 = 0f;
			}
			float num11 = num9 / num3;
			num2 = 1f - num11;
			_0024niwDsg((_0024hsSbaN)(object)_3, num2);
			if (!((double)num11 < 1.0))
			{
				List<Gun> list4 = _0024ZTGBem;
				// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+10]
				bool flag10 = ((List<System.__Canon>)(object)list4).Remove((System.__Canon)0);
				// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+10]
				Component component2 = (Component)0;
				// not recovered: Unmanaged memory load: [v685 @ X0_v18 (UnityEngine.Component)+204]
				int num12 = 0;
				bool flag11 = num12 == 0;
				object obj11 = !flag11;
				if (obj11 == null)
				{
					Dictionary<int, Gun> dictionary = _0024LXjTeY;
					// not recovered: Unmanaged memory load: [v685 @ X0_v18 (UnityEngine.Component)+204]
					bool flag12 = ((Dictionary<int, System.__Canon>)(object)dictionary).Remove(0);
					// not recovered: Unmanaged memory load: [v261 @ X0_v9 (System.__Canon)+10]
					component2 = (Component)0;
				}
				GameObject obj12 = component2.gameObject;
				UnityEngine.Object.Destroy(obj12);
				((List<System.__Canon>)(object)_0024Evhrbn).RemoveAt(num7);
			}
		}
		while (num7 > 0);
	}

	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0x194F348", Offset = "0x194B348", Length = "0x234")]
	public unsafe void _0024ynkkdR(Transform _1)
	{
		if (!_1)
		{
			return;
		}
		float time = Time.time;
		bool flag = _0024Evhrbn == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Armory armory2 = default;
		Armory armory = armory2;
		object obj = 0;
		object obj12 = default;
		NullReferenceException ex6 = default;
		NullReferenceException ex7;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024Evhrbn).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator4 = default;
			List<System.__Canon>.Enumerator enumerator3 = enumerator4;
			while (enumerator.MoveNext())
			{
				float num;
				if ((object)armory2 != null)
				{
					if (!(UnityEngine.Object)(nint)((UnityEngine.Object)armory2).m_CachedPtr)
					{
						continue;
					}
					bool flag2 = ((UnityEngine.Object)armory2).m_CachedPtr == (IntPtr)0;
					obj = 0;
					if (!flag2)
					{
						bool flag3 = ((Gun)(nint)((UnityEngine.Object)armory2).m_CachedPtr)._0024RDPaOs;
						bool flag4 = !flag3;
						object obj2 = !flag4;
						if (obj2 != null)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
						bool flag5 = (nint)0 >= (nint)0;
						// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
						enumerator3 = (List<System.__Canon>.Enumerator)0;
						if (flag5)
						{
							continue;
						}
						bool flag6 = ((UnityEngine.Object)armory2).m_CachedPtr == (IntPtr)0;
						// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
						enumerator3 = (List<System.__Canon>.Enumerator)0;
						obj = 0;
						if (flag6)
						{
							goto IL_04ca;
						}
						Transform transform = ((Component)(nint)((UnityEngine.Object)armory2).m_CachedPtr).transform;
						bool flag7 = (object)transform == null;
						// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
						num = 0f;
						obj = 0;
						if (!flag7)
						{
							Vector3 position = transform.position;
							bool flag8 = (object)_1 == null;
							// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
							enumerator3 = (List<System.__Canon>.Enumerator)0;
							obj = 0;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								Vector3 vector = _1.InverseTransformPoint((Vector3)0);
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								bool flag9 = 0.0 < 0.5;
								object obj3 = !flag9;
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								double num2 = 0.0 - 0.5;
								bool flag10 = num2 == 0.0;
								object obj4 = !flag10;
								object obj5 = obj3 & obj4;
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								enumerator3 = (List<System.__Canon>.Enumerator)0;
								if (obj5 != null)
								{
									continue;
								}
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								bool flag11 = 0.0 < 0.5;
								object obj6 = !flag11;
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								double num3 = 0.0 - 0.5;
								bool flag12 = num3 == 0.0;
								object obj7 = !flag12;
								object obj8 = obj6 & obj7;
								// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
								enumerator3 = (List<System.__Canon>.Enumerator)0;
								if (obj8 == null)
								{
									// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
									// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
									bool flag13 = 0.0 < 0.5;
									object obj9 = !flag13;
									// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
									double num4 = 0.0 - 0.5;
									bool flag14 = num4 == 0.0;
									object obj10 = !flag14;
									object obj11 = obj9 & obj10;
									// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
									enumerator3 = (List<System.__Canon>.Enumerator)0;
									if (obj11 == null)
									{
										// not recovered: Unmanaged memory load: [v97 @ stack_-68 (Armory)+1C]
										enumerator3 = (List<System.__Canon>.Enumerator)0;
									}
								}
								continue;
							}
							goto IL_04bc;
						}
						goto IL_04e0;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					obj = 0;
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_04bc;
				IL_04bc:
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_04ca;
				IL_04ca:
				NullReferenceException ex4 = new NullReferenceException();
				num = (float)enumerator3;
				goto IL_04e0;
				IL_04e0:
				NullReferenceException ex5 = new NullReferenceException();
				obj12 = 0;
				enumerator = enumerator4;
				armory = null;
				ex6 = (NullReferenceException)(&enumerator);
				time = num;
				goto IL_0516;
			}
			// not recovered: Method not found @277284C
			obj12 = 0;
			enumerator = enumerator4;
			armory = null;
			ex6 = (NullReferenceException)(&enumerator);
			time = (float)enumerator3;
			obj = 0;
			ex7 = (NullReferenceException)(&enumerator);
			goto IL_046e;
		}
		goto IL_0516;
		IL_0524:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex8;
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			armory = (Armory)1;
			obj13 = obj12;
		}
		else
		{
			bool flag15 = (nint)obj != 1;
			OutOfMemoryException ex9 = default;
			ex8 = ex9;
			if (flag15)
			{
				goto IL_065f;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj12 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag16 = obj13 == null;
		obj = 0;
		ex7 = ex6;
		if (flag16)
		{
			goto IL_046e;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		obj = 0;
		ex8 = ex10;
		goto IL_065f;
		IL_0516:
		ex7 = new NullReferenceException();
		goto IL_0524;
		IL_065f:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_046e:
		bool flag17 = (object)armory == null;
		object obj15 = !flag17;
		if (obj15 == null)
		{
			return;
		}
		goto IL_0524;
	}

	[Token(Token = "0x6000A70")]
	[Address(RVA = "0x194F178", Offset = "0x194B178", Length = "0x1D0")]
	private void _0024niwDsg(_0024hsSbaN _1, float _2)
	{
		if (_1 != null)
		{
			object obj = _1 + 32;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				if ((object)_1._0024ifJmtq == null)
				{
					goto IL_02df;
				}
				// not recovered: Unmanaged memory load: [3CD5350]
				object obj3 = 0;
				nint num = (nint)obj3;
				// not recovered: Method not found @1E46280
				object obj4 = default;
				obj = obj4;
				// not recovered: Method not found @1833880
			}
			object obj5 = this + 144;
			bool flag2 = obj5 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4988]
				object obj7 = 0;
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				obj5 = materialPropertyBlock;
				// not recovered: Method not found @1833880
			}
			bool flag3 = _2 < 0f;
			double num2 = 0.0;
			if (!flag3)
			{
				bool flag4 = !((double)_2 > 1.0);
				num2 = _2;
				if (!flag4)
				{
					num2 = 1.0;
				}
			}
			object obj8 = obj;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [v137 @ X21_v5+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4868]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v137 @ X21_v5+18]
				object obj10 = 0 & 0xFFFFFFFFL;
				object obj11 = obj + 32;
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
					object obj14 = !flag5;
					if (obj14 != null)
					{
						break;
					}
					bool flag6 = obj13 == null;
					object obj15 = !flag6;
					if (obj15 == null)
					{
						obj13 = 1;
					}
					// not recovered: Unmanaged memory load: [v63 @ X25_v5+v65 @ X22_v6*8]
					if (!(UnityEngine.Object)0)
					{
						goto IL_029c;
					}
					// not recovered: Unmanaged memory load: [v63 @ X25_v5+v65 @ X22_v6*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v63 @ X25_v5+v65 @ X22_v6*8]
						((Renderer)0).GetPropertyBlock((MaterialPropertyBlock)obj5);
						if (obj5 != null)
						{
							((MaterialPropertyBlock)obj5).SetFloat((string)obj9, (float)num2);
							// not recovered: Unmanaged memory load: [v63 @ X25_v5+v65 @ X22_v6*8]
							((Renderer)0).SetPropertyBlock((MaterialPropertyBlock)obj5);
							nint num = unchecked((nint)null);
							goto IL_029c;
						}
					}
					goto IL_02df;
					IL_029c:
					// not recovered: Unmanaged memory load: [v137 @ X21_v5+18]
					obj10 = 0;
					obj12++;
					object obj16 = obj12;
					// not recovered: Unmanaged memory load: [v137 @ X21_v5+18]
					if ((nint)obj16 >= 0)
					{
						return;
					}
				}
				goto IL_02ed;
			}
		}
		goto IL_02df;
		IL_02df:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02ed;
		IL_02ed:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A71")]
	[Address(RVA = "0x194F57C", Offset = "0x194B57C", Length = "0x310")]
	public Gun _0024HzxQsj(int _1, Vector3 _2, Quaternion _3)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		Gun result = null;
		int num4;
		if (obj == null)
		{
			Gun[] array = guns;
			bool flag2 = guns == null;
			result = null;
			if (!flag2)
			{
				if (array.Length <= _1)
				{
					goto IL_054a;
				}
				object obj2 = guns + _1;
				// not recovered: Unmanaged memory load: [v188 @ X8_v6+20]
				bool flag3 = (UnityEngine.Object)0;
				bool flag4 = !flag3;
				result = null;
				if (!flag4)
				{
					Gun[] array2 = guns;
					if (guns != null)
					{
						object obj3 = array2.Length + 161;
						object obj4 = obj3 / array2.Length;
						object obj5 = obj4 * array2.Length;
						object obj6 = _1 + obj5;
						object obj7 = 255 - obj6;
						object obj8 = obj7 / array2.Length;
						object obj9 = obj8 & 0x80000000L;
						bool flag5 = obj9 == null;
						object obj10 = !flag5;
						if (obj10 != null)
						{
							goto IL_054a;
						}
						object obj11 = 40;
						while (true)
						{
							int maxExclusive = obj8 + 1;
							int num2 = UnityEngine.Random.Range(0, maxExclusive);
							int num3 = UnityEngine.Random.Range(0, 256);
							if (_0024LXjTeY == null)
							{
								break;
							}
							object obj12 = num2 * array2.Length;
							object obj13 = obj6 + obj12;
							num4 = num3 | obj13;
							if (!((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).ContainsKey(num4))
							{
								goto IL_01f5;
							}
							obj11--;
							if ((nint)obj11 != 1)
							{
								continue;
							}
							goto IL_054a;
						}
					}
					goto IL_0554;
				}
			}
		}
		goto IL_05af;
		IL_0554:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0562;
		IL_0562:
		return (Gun)(object)new IndexOutOfRangeException();
		IL_05af:
		return result;
		IL_01f5:
		int num5 = (int)(num4 & 0x80000000L);
		bool flag6 = num5 == 0;
		object obj14 = !flag6;
		if (obj14 != null)
		{
			goto IL_054a;
		}
		Gun[] array3 = guns;
		if (guns != null)
		{
			bool flag7 = array3.Length < _1;
			object obj15 = !flag7;
			object obj16 = array3.Length - _1;
			bool flag8 = obj16 == null;
			object obj17 = ~obj15;
			object obj18 = obj17 | flag8;
			if (obj18 != null)
			{
				goto IL_0562;
			}
			object obj19 = guns + _1;
			// not recovered: Unmanaged memory load: [3CD5310]
			object obj20 = 0;
			// not recovered: Method not found @1F3AF14
			Gun[] array4 = guns;
			if (guns != null)
			{
				bool flag9 = array4.Length < _1;
				object obj21 = !flag9;
				object obj22 = array4.Length - _1;
				bool flag10 = obj22 == null;
				object obj23 = ~obj21;
				object obj24 = obj23 | flag10;
				if (obj24 != null)
				{
					goto IL_0562;
				}
				object obj25 = guns + _1;
				// not recovered: Unmanaged memory load: [v418 @ X8_v19+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v418 @ X8_v19+20]
					string text = ((UnityEngine.Object)0).name;
					UnityEngine.Object obj26 = default;
					if ((object)obj26 != null)
					{
						obj26.name = text;
						// not recovered: Unmanaged memory load: [v399 @ X0_v21 (UnityEngine.Object)+2B0]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v399 @ X0_v21 (UnityEngine.Object)+2B0]
							if ((nint)0 == 0)
							{
								goto IL_0554;
							}
							// not recovered: Unmanaged memory load: [v399 @ X0_v21 (UnityEngine.Object)+2B0]
							((Rigidbody)0).isKinematic = true;
						}
						((Gun)obj26)._0024xMeABE();
						if (_0024ZTGBem != null)
						{
							// not recovered: Unmanaged memory load: [3CD5308]
							object obj27 = 0;
							// not recovered: Method not found @15D4C9C
							_0024dupwuD((Gun)obj26, num4);
							// not recovered: Unmanaged memory load: [3CD5340]
							object obj28 = 0;
							object obj29 = new object();
							_ = 3212836864L;
							object obj30 = obj29 + 16;
							obj30 = obj26;
							// not recovered: Method not found @1833880
							float time = Time.time;
							if (_0024Evhrbn != null)
							{
								// not recovered: Unmanaged memory load: [3CD5338]
								object obj31 = 0;
								// not recovered: Method not found @15D4C9C
								result = (Gun)obj26;
								goto IL_05af;
							}
						}
					}
				}
			}
		}
		goto IL_0554;
		IL_054a:
		result = null;
		goto IL_05af;
	}

	[Token(Token = "0x6000A72")]
	[Address(RVA = "0x194F88C", Offset = "0x194B88C", Length = "0x124")]
	public void _0024xtDVgV(Gun _1)
	{
		if ((bool)_1)
		{
			bool flag = ((List<System.__Canon>)(object)_0024ZTGBem).Remove((System.__Canon)(object)_1);
			int num = (int)(_1._0024QSylLy & 0x80000000L);
			bool flag2 = num == 0;
			object obj = !flag2;
			if (obj == null && ((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).TryGetValue(_1._0024QSylLy, out System.__Canon value) && (UnityEngine.Object)(object)value == _1)
			{
				bool flag3 = ((Dictionary<int, System.__Canon>)(object)_0024LXjTeY).Remove(_1._0024QSylLy);
			}
			GameObject obj2 = _1.gameObject;
			UnityEngine.Object.Destroy(obj2);
		}
	}

	[Token(Token = "0x6000A73")]
	[Address(RVA = "0x194F9B0", Offset = "0x194B9B0", Length = "0xF8")]
	public int _0024FSEhaq(string _1)
	{
		Gun[] array = guns;
		int num;
		if (guns != null)
		{
			object obj = 0;
			num = 0;
			while (num < array.Length)
			{
				bool flag = num < array.Length;
				object obj2 = !flag;
				if (obj2 == null)
				{
					object obj3 = array + num;
					bool flag2 = obj == null;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						obj = 1;
					}
					// not recovered: Unmanaged memory load: [v227 @ X8_v8+20]
					if ((bool)(UnityEngine.Object)0)
					{
						Gun[] array2 = guns;
						bool flag3 = num < array2.Length;
						object obj5 = !flag3;
						if (obj5 != null)
						{
							goto IL_0188;
						}
						object obj6 = array2 + num;
						// not recovered: Unmanaged memory load: [v254 @ X8_v14+20]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v171 @ X8_v15+28]
						bool flag4 = (string)0 == _1;
						bool flag5 = !flag4;
						object obj8 = !flag5;
						if (obj8 != null)
						{
							goto IL_01f1;
						}
					}
					array = guns;
					num++;
					bool flag6 = guns == null;
					object obj9 = !flag6;
					if (obj9 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				goto IL_0188;
				IL_0188:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (int)ex;
			}
		}
		num = -1;
		goto IL_01f1;
		IL_01f1:
		return num;
	}

	[Token(Token = "0x6000A74")]
	[Address(RVA = "0x194FAA8", Offset = "0x194BAA8", Length = "0x14C")]
	public GunMag _0024MekUZw(int _1, Vector3 _2, Quaternion _3, int _4)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		GunMag gunMag = null;
		if (obj == null)
		{
			GunMag[] array = mags;
			bool flag2 = mags == null;
			gunMag = null;
			if (!flag2)
			{
				if (array.Length > _1)
				{
					object obj2 = mags + _1;
					// not recovered: Unmanaged memory load: [v210 @ X8_v5+20]
					bool flag3 = (UnityEngine.Object)0;
					bool flag4 = !flag3;
					gunMag = null;
					if (!flag4)
					{
						GunMag[] array2 = mags;
						if (mags != null)
						{
							bool flag5 = array2.Length < _1;
							object obj3 = !flag5;
							object obj4 = array2.Length - _1;
							bool flag6 = obj4 == null;
							object obj5 = ~obj3;
							object obj6 = obj5 | flag6;
							if (obj6 != null)
							{
								goto IL_01a2;
							}
							object obj7 = mags + _1;
							// not recovered: Unmanaged memory load: [3CD5360]
							object obj8 = 0;
							// not recovered: Method not found @1F3AF14
							if ((object)gunMag != null)
							{
								gunMag.typeIndex = _1;
								gunMag.rounds = _4;
								goto IL_01ef;
							}
						}
						NullReferenceException ex = new NullReferenceException();
						goto IL_01a2;
					}
				}
				else
				{
					gunMag = null;
				}
			}
		}
		goto IL_01ef;
		IL_01a2:
		return (GunMag)(object)new IndexOutOfRangeException();
		IL_01ef:
		return gunMag;
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x194FBF4", Offset = "0x194BBF4", Length = "0x22C")]
	public unsafe GunMag _0024iMDzoc(Gun _1, Vector3 _2, Quaternion _3)
	{
		bool flag = _1;
		Armory armory;
		int typeIndex;
		int _4;
		Vector3 _5;
		AmmoKind _6;
		if (flag)
		{
			if ((object)_1 == null)
			{
				return (GunMag)(object)new NullReferenceException();
			}
			if (~(_1.drone ? 1u : 0u) != 0)
			{
				bool flag2 = (byte)(~(_1.rocket ? 1u : 0u)) != 0;
				armory = (Armory)flag;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD52E8]
					object obj = 0;
					armory = (Armory)obj;
					bool flag3 = armory._0024LKGmyG;
					if ((((bool*)(flag3 ? 1 : 0))->m_value ? 1 : 0) < (true ? 1 : 0))
					{
						goto IL_0068;
					}
				}
				if (_1.feed > GunFeed.Tube)
				{
					if (_1.feed != GunFeed.Cylinder)
					{
						if (_1.feed != GunFeed.Internal)
						{
							if (_1.feed != GunFeed.Break)
							{
								goto IL_0068;
							}
							goto IL_018a;
						}
						typeIndex = _1.typeIndex;
						_4 = _1.capacity;
						_5 = (Vector3)4422895122715548582L;
						_6 = AmmoKind.Clip;
					}
					else
					{
						typeIndex = _1.typeIndex;
						_4 = _1.capacity;
						_5 = (Vector3)4400989612698465468L;
						_6 = AmmoKind.Speedloader;
					}
					goto IL_0290;
				}
				if (_1.feed == GunFeed.Magazine)
				{
					return _0024MekUZw(_1.typeIndex, _2, _3, _1.capacity);
				}
				if (_1.feed == GunFeed.Tube)
				{
					goto IL_018a;
				}
			}
		}
		goto IL_0068;
		IL_018a:
		typeIndex = _1.typeIndex;
		_4 = 1;
		_5 = (Vector3)4369572502446528266L;
		_6 = AmmoKind.Shell;
		goto IL_0290;
		IL_0068:
		return null;
		IL_0290:
		return armory._0024YSVofW(_6, typeIndex, _4, _2, _3, _5);
	}

	[Token(Token = "0x6000A76")]
	[Address(RVA = "0x194FE20", Offset = "0x194BE20", Length = "0x2A0")]
	private unsafe GunMag _0024YSVofW(AmmoKind _1, int _2, int _3, Vector3 _4, Quaternion _5, Vector3 _6)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		object obj2 = default;
		string text = ((Enum)(&obj2)).ToString();
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD5380]
				object obj3 = 0;
				transform.SetPositionAndRotation(_4, _5);
				Transform _7 = gameObject.transform;
				GameObject gameObject2 = GunFX._0024TEmVSq(_1, _7);
				// not recovered: Method not found @1E8AC94
				Rigidbody rigidbody = default;
				if ((object)rigidbody != null)
				{
					// not recovered: Unmanaged memory load: [3CD5370]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					rigidbody.mass = 0f;
					rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
					rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
					rigidbody.isKinematic = true;
					// not recovered: Method not found @1E8AC94
					BoxCollider boxCollider = default;
					if ((object)boxCollider != null)
					{
						// not recovered: Unmanaged memory load: [3CD5378]
						object obj5 = 0;
						boxCollider.size = _6;
						boxCollider.center = (Vector3)0;
						// not recovered: Method not found @1E8AC94
						GunMag gunMag = default;
						if ((object)gunMag != null)
						{
							gunMag.typeIndex = _2;
							gunMag.kind = _1;
							gunMag.rounds = _3;
							gunMag.holdOffset = 0.02f;
							gunMag.grip = (Vector3)0;
							// not recovered: Unmanaged memory load: [A1D350]
							object obj7 = default;
							object obj6 = obj7 * 0;
							gunMag.despawnAfter = 12f;
							return gunMag;
						}
					}
				}
			}
		}
		return (GunMag)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000A77")]
	[Address(RVA = "0x19500C0", Offset = "0x194C0C0", Length = "0x2AC")]
	public GameObject _0024sjBZFZ(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		UnityEngine.Object obj15 = default;
		if (obj == null)
		{
			Gun[] array = guns;
			if (guns != null && array.Length > _1)
			{
				object obj2 = guns + _1;
				// not recovered: Unmanaged memory load: [v86 @ X8_v5+20]
				if ((bool)(UnityEngine.Object)0)
				{
					Gun[] array2 = guns;
					if (guns != null)
					{
						bool flag2 = array2.Length < _1;
						object obj3 = !flag2;
						object obj4 = array2.Length - _1;
						bool flag3 = obj4 == null;
						object obj5 = ~obj3;
						object obj6 = obj5 | flag3;
						if (obj6 != null)
						{
							goto IL_0547;
						}
						object obj7 = guns + _1;
						// not recovered: Unmanaged memory load: [3CD53A8]
						object obj8 = 0;
						// not recovered: Method not found @1F3ACEC
						Gun[] array3 = guns;
						if (guns != null)
						{
							bool flag4 = array3.Length < _1;
							object obj9 = !flag4;
							object obj10 = array3.Length - _1;
							bool flag5 = obj10 == null;
							object obj11 = ~obj9;
							object obj12 = obj11 | flag5;
							if (obj12 != null)
							{
								goto IL_0547;
							}
							object obj13 = guns + _1;
							// not recovered: Unmanaged memory load: [v265 @ X8_v11+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v265 @ X8_v11+20]
								string text = ((UnityEngine.Object)0).name;
								// not recovered: Unmanaged memory load: [3CD53B0]
								object obj14 = 0;
								string text2 = text + (string)obj14;
								if ((object)obj15 != null)
								{
									obj15.name = text2;
									// not recovered: Unmanaged memory load: [3CD5398]
									object obj16 = 0;
									// not recovered: Method not found @1E46280
									object obj17 = default;
									if (obj17 != null)
									{
										// not recovered: Unmanaged memory load: [v251 @ X0_v19+18]
										if ((nint)0 < (nint)1)
										{
											goto IL_034d;
										}
										// not recovered: Unmanaged memory load: [v251 @ X0_v19+18]
										object obj18 = 0 & 0xFFFFFFFFL;
										object obj19 = obj17 + 32;
										object obj20 = 0;
										while (true)
										{
											bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
											object obj21 = !flag6;
											if (obj21 != null)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v283 @ X22_v8+v300 @ X21_v16*8]
											UnityEngine.Object.Destroy((UnityEngine.Object)0);
											// not recovered: Unmanaged memory load: [v251 @ X0_v19+18]
											obj18 = 0;
											obj20++;
											object obj22 = obj20;
											// not recovered: Unmanaged memory load: [v251 @ X0_v19+18]
											if ((nint)obj22 < 0)
											{
												continue;
											}
											goto IL_034d;
										}
										goto IL_0547;
									}
								}
							}
						}
					}
					goto IL_0539;
				}
			}
		}
		return null;
		IL_0525:
		return ((Component)obj15).gameObject;
		IL_0539:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0547;
		IL_034d:
		// not recovered: Unmanaged memory load: [3CD5388]
		object obj23 = 0;
		// not recovered: Method not found @1E45870
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj24 = 0;
		// not recovered: Method not found @1E45870
		UnityEngine.Object obj25 = default;
		if ((bool)obj25)
		{
			UnityEngine.Object.Destroy(obj25);
		}
		UnityEngine.Object obj26 = default;
		if ((bool)obj26)
		{
			UnityEngine.Object.Destroy(obj26);
		}
		// not recovered: Unmanaged memory load: [3CD53A0]
		object obj27 = 0;
		// not recovered: Method not found @1E46280
		object obj28 = default;
		if (obj28 == null)
		{
			goto IL_0539;
		}
		// not recovered: Unmanaged memory load: [v252 @ X0_v32+18]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v252 @ X0_v32+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0525;
		}
		object obj30 = obj28 + 32;
		object obj31 = 0;
		while (true)
		{
			bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
			object obj32 = !flag7;
			if (obj32 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v196 @ X22_v7+v278 @ X21_v13*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v196 @ X22_v7+v278 @ X21_v13*8]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					gameObject.layer = 2;
					// not recovered: Unmanaged memory load: [v252 @ X0_v32+18]
					obj29 = 0;
					obj31++;
					object obj33 = obj31;
					// not recovered: Unmanaged memory load: [v252 @ X0_v32+18]
					if ((nint)obj33 < 0)
					{
						continue;
					}
					goto IL_0525;
				}
			}
			goto IL_0539;
		}
		goto IL_0547;
		IL_0547:
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x195036C", Offset = "0x194C36C", Length = "0x1FC")]
	public Armory()
	{
		// not recovered: Unmanaged memory load: [3CD53B8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD53C8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD53D8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD53E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD53F8]
		object obj5 = 0;
		spawnOnStart = true;
		// not recovered: Unmanaged memory load: [A1C8C0]
		returnDelay = 0f;
		// not recovered: Unmanaged memory load: [A1CB18]
		respawnDelay = 0f;
		fadeTime = 1.5f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 104;
		obj6 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj7 = this + 112;
		obj7 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj8 = this + 120;
		obj8 = list3;
		// not recovered: Method not found @1833880
		Dictionary<int, System.__Canon> dictionary = new Dictionary<int, System.__Canon>();
		object obj9 = this + 128;
		obj9 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<int, System.__Canon> dictionary2 = new Dictionary<int, System.__Canon>();
		object obj10 = this + 136;
		obj10 = dictionary2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
