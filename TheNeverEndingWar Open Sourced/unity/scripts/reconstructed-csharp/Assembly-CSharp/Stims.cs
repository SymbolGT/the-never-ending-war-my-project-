using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001FE")]
public class Stims : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x400153A")]
	private static Stims _0024KaUoaK;

	[Token(Token = "0x400153B")]
	[FieldOffset(Offset = "0x20")]
	public GameObject stimPrefab;

	[Token(Token = "0x400153C")]
	[FieldOffset(Offset = "0x28")]
	public int perLife;

	[Token(Token = "0x400153D")]
	[FieldOffset(Offset = "0x2C")]
	public float healAmount;

	[Token(Token = "0x400153E")]
	[FieldOffset(Offset = "0x30")]
	public float healTime;

	[Token(Token = "0x400153F")]
	[FieldOffset(Offset = "0x34")]
	public float behindChest;

	[Token(Token = "0x4001540")]
	[FieldOffset(Offset = "0x38")]
	public float reachAbove;

	[Token(Token = "0x4001541")]
	[FieldOffset(Offset = "0x3C")]
	public float reachBelow;

	[Token(Token = "0x4001542")]
	[FieldOffset(Offset = "0x40")]
	public float reachSide;

	[Token(Token = "0x4001543")]
	[FieldOffset(Offset = "0x44")]
	public float gripTilt;

	[Token(Token = "0x4001544")]
	[FieldOffset(Offset = "0x48")]
	public float capOut;

	[Token(Token = "0x4001545")]
	[FieldOffset(Offset = "0x4C")]
	public float hintAfterHit;

	[Token(Token = "0x4001546")]
	[FieldOffset(Offset = "0x50")]
	public float hintBelow;

	[CompilerGenerated]
	[Token(Token = "0x4001547")]
	[FieldOffset(Offset = "0x54")]
	private int _0024nOGqsf;

	[Token(Token = "0x4001548")]
	[FieldOffset(Offset = "0x58")]
	private Transform _0024CgaJsy;

	[Token(Token = "0x4001549")]
	[FieldOffset(Offset = "0x60")]
	private int _0024mUvTld;

	[Token(Token = "0x400154A")]
	[FieldOffset(Offset = "0x64")]
	private int _0024iGeuPm;

	[Token(Token = "0x400154B")]
	[FieldOffset(Offset = "0x68")]
	private Transform _0024TSFdgg;

	[Token(Token = "0x400154C")]
	[FieldOffset(Offset = "0x70")]
	private float _0024hlYPEu;

	[Token(Token = "0x400154D")]
	[FieldOffset(Offset = "0x78")]
	private Transform _0024YqguyL;

	[Token(Token = "0x400154E")]
	[FieldOffset(Offset = "0x80")]
	private float _0024DhrMhD;

	[Token(Token = "0x400154F")]
	[FieldOffset(Offset = "0x88")]
	private AudioSource _0024snCyJE;

	[Token(Token = "0x4001550")]
	[FieldOffset(Offset = "0x90")]
	private AudioClip _0024Fuqqho;

	[Token(Token = "0x4001551")]
	[FieldOffset(Offset = "0x98")]
	private AudioClip _0024EmfTKe;

	[Token(Token = "0x4001552")]
	[FieldOffset(Offset = "0xA0")]
	public Vector3 shoulderOffset;

	[Token(Token = "0x4001553")]
	[FieldOffset(Offset = "0xAC")]
	public float shoulderRadius;

	[Token(Token = "0x17000237")]
	public static Stims _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60010A7")]
		[Address(RVA = "0x1A129EC", Offset = "0x1A0E9EC", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6B10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Stims)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010A8")]
		[Address(RVA = "0x1A12A34", Offset = "0x1A0EA34", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6B10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000238")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60010A9")]
		[Address(RVA = "0x1A12A8C", Offset = "0x1A0EA8C", Length = "0x8")]
		get
		{
			return _0024nOGqsf;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010AA")]
		[Address(RVA = "0x1A12A94", Offset = "0x1A0EA94", Length = "0x8")]
		private set
		{
			_0024nOGqsf = value;
		}
	}

	[Token(Token = "0x17000239")]
	public bool _0024RNniif
	{
		[Token(Token = "0x60010AB")]
		[Address(RVA = "0x1A12A9C", Offset = "0x1A0EA9C", Length = "0x10")]
		get
		{
			bool flag = _0024hlYPEu < 0f;
			bool flag2 = _0024hlYPEu == 0f;
			object obj = _0024hlYPEu ^ _0024hlYPEu;
			object obj2 = _0024hlYPEu & obj;
			bool flag3 = (nint)obj2 < 0;
			bool flag4 = flag == flag3;
			object obj3 = !flag2;
			return (byte)((flag4 & obj3) ? 1 : 0) != 0;
		}
	}

	[Token(Token = "0x60010AC")]
	[Address(RVA = "0x1A12AAC", Offset = "0x1A0EAAC", Length = "0x64")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6B10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		_0024nOGqsf = perLife;
	}

	[Token(Token = "0x60010AD")]
	[Address(RVA = "0x1A12B10", Offset = "0x1A0EB10", Length = "0x1A0")]
	private void Start()
	{
		Camera main = Camera.main;
		bool flag = main;
		bool flag2 = !flag;
		Transform transform = null;
		if (!flag2)
		{
			Camera main2 = Camera.main;
			Transform transform2 = main2.transform;
			transform = transform2;
		}
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7870]
		object obj2 = 0;
		object obj3 = this + 88;
		obj3 = transform;
		// not recovered: Method not found @1833880
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform3 = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj4 = 0;
		transform3.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj5 = this + 136;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		((AudioSource)obj5).playOnAwake = false;
		((AudioSource)obj5).spatialBlend = 0f;
		AudioClip audioClip = _0024FIkWzh();
		object obj7 = this + 144;
		obj7 = audioClip;
		// not recovered: Method not found @1833880
		AudioClip audioClip2 = _0024XkOzto();
		object obj8 = this + 152;
		obj8 = audioClip2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60010AE")]
	[Address(RVA = "0x1A13088", Offset = "0x1A0F088", Length = "0x234")]
	public Vector3 _0024ZUmCfN()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Vector3 vector2 = default;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_0024CgaJsy)
		{
			if ((object)_0024CgaJsy != null)
			{
				Vector3 position = _0024CgaJsy.position;
				if ((object)_0024CgaJsy != null)
				{
					Quaternion rotation = _0024CgaJsy.rotation;
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v75 @ X20_v3 (UnityEngine.Object)+104]
						Vector3 vector = (Quaternion)vector2 * (Vector3)0;
						Vector3 euler = default;
						Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
						return (Quaternion)vector2 * shoulderOffset;
					}
				}
			}
		}
		else if ((object)_0024CgaJsy != null)
		{
			Vector3 forward = _0024CgaJsy.forward;
			Vector3 vector3 = _0024mgeJrf(vector2);
			if ((object)_0024CgaJsy != null)
			{
				return _0024CgaJsy.position;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x60010AF")]
	[Address(RVA = "0x1A132BC", Offset = "0x1A0F2BC", Length = "0xE8")]
	private static Vector3 _0024mgeJrf(Vector3 _1)
	{
		object obj = _1 * _1;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		object obj4 = obj + obj2;
		// not recovered: Unmanaged memory load: [A1DF14]
		Vector3 result;
		if ((nint)obj4 <= 0)
		{
			IntPtr intPtr = default;
			result = (Vector3)(nint)intPtr;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj5 = 0;
			result = (Vector3)obj5;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF14]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DF8C]
			if (num > 0)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			}
		}
		return result;
	}

	[Token(Token = "0x60010B0")]
	[Address(RVA = "0x1A133A4", Offset = "0x1A0F3A4", Length = "0x1AC")]
	private bool _0024jwYtwk(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		Vector3 vector = default;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			bool flag = ((GunHands)obj3)._0024DVDwFC(vector);
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null || ((GunHands)obj3)._0024qIXNks(vector))
			{
				return false;
			}
		}
		Vector3 vector2 = _0024ZUmCfN();
		object obj5 = vector - vector;
		object obj7 = default;
		object obj6 = obj7 - obj7;
		object obj9 = default;
		object obj8 = obj9 - obj9;
		object obj10 = obj5 * obj5;
		object obj11 = obj6 * obj6;
		object obj12 = obj10 + obj11;
		object obj13 = obj8 * obj8;
		object obj14 = obj13 + obj12;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num = (float)obj14 - shoulderRadius;
		return num < 0f;
	}

	[Token(Token = "0x60010B1")]
	[Address(RVA = "0x1A13550", Offset = "0x1A0F550", Length = "0x3B0")]
	private void LateUpdate()
	{
		object obj = this + 88;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				if ((object)main2 == null)
				{
					goto IL_0631;
				}
				Transform transform = main2.transform;
				obj = transform;
				// not recovered: Method not found @1833880
			}
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v111 @ X0_v15+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		object obj8 = obj5;
		// not recovered: Unmanaged memory load: [v284 @ X0_v19+98]
		object obj9 = 0;
		UnityEngine.Object obj10 = (UnityEngine.Object)obj9;
		_0024CVjtLD();
		if (!_0024CgaJsy || !(UnityEngine.Object)obj6 || !(UnityEngine.Object)obj9)
		{
			return;
		}
		if (obj9 != null)
		{
			// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v232 @ X8_v16+20]
				if ((nint)0 == 0)
				{
					return;
				}
				if (obj6 != null)
				{
					// not recovered: Unmanaged memory load: [v116 @ X21_v7 (UnityEngine.Object)+128]
					if ((nint)0 != _0024mUvTld)
					{
						// not recovered: Unmanaged memory load: [v116 @ X21_v7 (UnityEngine.Object)+128]
						_0024mUvTld = 0;
						_0024hlYPEu = 0f;
						_0024nOGqsf = perLife;
						_0024sLYDZg();
					}
					// not recovered: Unmanaged memory load: [v116 @ X21_v7 (UnityEngine.Object)+E0]
					if ((nint)0 != 0)
					{
						_0024hlYPEu = 0f;
						goto IL_0723;
					}
					float num = _0024hlYPEu;
					bool flag3 = !(_0024hlYPEu > 0f);
					GunHands._0024ZSYPRu obj12 = null;
					if (!flag3)
					{
						float deltaTime = Time.deltaTime;
						float num2 = healAmount / healTime;
						float num3 = num2 * deltaTime;
						if (!(_0024hlYPEu < num3))
						{
							num = num3;
						}
						((WarNet)obj6)._0024jhWPQB(num);
						float num4 = _0024hlYPEu - num;
						_0024hlYPEu = num4;
						obj12 = null;
					}
					int num5 = (int)(_0024iGeuPm & 0x80000000L);
					bool flag4 = num5 == 0;
					object obj13 = !flag4;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
						if ((nint)0 != 0)
						{
							int num6 = _0024iGeuPm;
							// not recovered: Unmanaged memory load: [v206 @ X9_v13+18]
							bool flag5 = (nint)num6 < (nint)0;
							object obj15 = !flag5;
							if (obj15 != null)
							{
								goto IL_063f;
							}
							// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
							object obj16 = (nint)0 + (nint)_0024iGeuPm;
							// not recovered: Unmanaged memory load: [v235 @ X8_v30+20]
							GunHands._0024ZSYPRu obj17 = (GunHands._0024ZSYPRu)0;
							// not recovered: Unmanaged memory load: [v235 @ X8_v30+20]
							_0024AQqGDM((GunHands._0024ZSYPRu)0);
							// not recovered: Unmanaged memory load: [v235 @ X8_v30+20]
							if ((nint)0 != 0)
							{
								if (~(obj17._0024mlgUtU ? 1u : 0u) == 0)
								{
									// not recovered: Unmanaged memory load: [v235 @ X8_v30+20]
									_0024aBBJfJ((GunHands._0024ZSYPRu)0);
									return;
								}
								if (~(obj17._0024xpHPVU ? 1u : 0u) == 0)
								{
									return;
								}
								goto IL_0723;
							}
						}
					}
					else
					{
						if (_0024nOGqsf < 1)
						{
							return;
						}
						// not recovered: Method not found @19B713C
						object obj19 = default;
						object obj18 = obj19 & 0x80000000L;
						bool flag6 = obj18 == null;
						object obj20 = !flag6;
						if (obj20 != null)
						{
							return;
						}
						// not recovered: Method not found @19B718C
						bool flag8 = default;
						bool flag7 = !flag8;
						object obj21 = !flag7;
						if (obj21 != null)
						{
							return;
						}
						object obj22 = 1;
						int num7 = 0;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
							object obj23 = 0;
							// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
							if ((nint)0 == 0)
							{
								break;
							}
							int num8 = num7;
							// not recovered: Unmanaged memory load: [v236 @ X8_v27+18]
							bool flag9 = (nint)num8 < (nint)0;
							object obj24 = !flag9;
							if (obj24 == null)
							{
								// not recovered: Unmanaged memory load: [v239 @ X20_v10 (UnityEngine.Object)+118]
								object obj25 = (nint)0 + (nint)num7;
								// not recovered: Unmanaged memory load: [v237 @ X8_v28+20]
								GunHands._0024ZSYPRu obj26 = (GunHands._0024ZSYPRu)0;
								// not recovered: Unmanaged memory load: [v237 @ X8_v28+20]
								if ((nint)0 == 0)
								{
									break;
								}
								if (~(obj26._0024MKQlql ? 1u : 0u) == 0)
								{
									// not recovered: Unmanaged memory load: [v237 @ X8_v28+20]
									flag8 = ((GunHands._0024ZSYPRu)0)._0024ZMneaX;
									bool flag10 = !flag8;
									obj12 = null;
									if (!flag10)
									{
										// not recovered: Unmanaged memory load: [v211 @ X22_v8 (GunHands+$ZSYPRu)+108]
										float num2 = 0f;
										// not recovered: Unmanaged memory load: [v211 @ X22_v8 (GunHands+$ZSYPRu)+10C]
										object obj27 = 0;
										flag8 = _0024jwYtwk(obj26._0024qEJIHU);
										bool flag11 = !flag8;
										object obj28 = !flag11;
										obj12 = null;
										if (obj28 != null)
										{
											_0024KtSKNm(num7);
											return;
										}
									}
								}
								object obj29 = obj22 & 1;
								bool flag12 = obj29 == null;
								object obj30 = !flag12;
								obj22 = 0;
								num7 = 1;
								if (obj30 == null)
								{
									return;
								}
								continue;
							}
							goto IL_063f;
						}
					}
				}
			}
		}
		goto IL_0631;
		IL_0723:
		_0024sLYDZg();
		return;
		IL_063f:
		throw new IndexOutOfRangeException();
		IL_0631:
		NullReferenceException ex = new NullReferenceException();
		goto IL_063f;
	}

	[Token(Token = "0x60010B2")]
	[Address(RVA = "0x1A13AD0", Offset = "0x1A0FAD0", Length = "0x1E4")]
	private void _0024KtSKNm(int _1)
	{
		_0024iGeuPm = _1;
		if (!stimPrefab)
		{
			goto IL_01b9;
		}
		// not recovered: Unmanaged memory load: [3CD5098]
		object obj = 0;
		// not recovered: Method not found @1F3ACEC
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			object obj2 = this + 104;
			obj2 = transform;
			// not recovered: Method not found @1833880
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [3CD51F0]
				object obj3 = 0;
				// not recovered: Method not found @1E46204
				object obj4 = default;
				if (obj4 != null)
				{
					// not recovered: Unmanaged memory load: [v114 @ X0_v31+18]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v114 @ X0_v31+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_01b9;
					}
					object obj6 = obj4 + 32;
					object obj7 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
						object obj8 = !flag;
						if (obj8 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v72 @ X23_v5+v195 @ X22_v8*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v72 @ X23_v5+v195 @ X22_v8*8]
							((Renderer)0).shadowCastingMode = ShadowCastingMode.Off;
							// not recovered: Unmanaged memory load: [v114 @ X0_v31+18]
							obj5 = 0;
							obj7++;
							object obj9 = obj7;
							// not recovered: Unmanaged memory load: [v114 @ X0_v31+18]
							if ((nint)obj9 < 0)
							{
								continue;
							}
							goto IL_01b9;
						}
						goto IL_02fb;
					}
					goto IL_0309;
				}
			}
		}
		goto IL_02fb;
		IL_02fb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0309;
		IL_0309:
		throw new IndexOutOfRangeException();
		IL_01b9:
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v179 @ X0_v15+98]
		object obj12 = 0;
		object obj13 = obj12;
		if (obj12 != null)
		{
			// not recovered: Unmanaged memory load: [v189 @ X8_v12+118]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v189 @ X8_v12+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v190 @ X8_v13+18]
				bool flag2 = (nint)0 < (nint)_1;
				object obj15 = !flag2;
				// not recovered: Unmanaged memory load: [v190 @ X8_v13+18]
				object obj16 = -_1;
				bool flag3 = obj16 == null;
				object obj17 = ~obj15;
				object obj18 = obj17 | flag3;
				if (obj18 != null)
				{
					goto IL_0309;
				}
				// not recovered: Unmanaged memory load: [v189 @ X8_v12+118]
				object obj19 = (nint)0 + (nint)_1;
				// not recovered: Unmanaged memory load: [v191 @ X8_v14+20]
				_0024AQqGDM((GunHands._0024ZSYPRu)0);
				if ((object)_0024snCyJE != null)
				{
					AudioSource audioSource = _0024snCyJE;
					AudioClip clip = _0024EmfTKe;
					// not recovered: Unmanaged memory load: [A1D960]
					audioSource.PlayOneShot(clip, 0f);
					// not recovered: Unmanaged memory load: [A1DC98]
					nint num = 0;
					// not recovered: Unmanaged memory load: [A1D99C]
					GunHands._0024HuNPDX(_1, num, 0f);
					return;
				}
			}
		}
		goto IL_02fb;
	}

	[Token(Token = "0x60010B3")]
	[Address(RVA = "0x1A13CB4", Offset = "0x1A0FCB4", Length = "0x47C")]
	private void _0024AQqGDM(GunHands._0024ZSYPRu _1)
	{
		if (!_0024TSFdgg)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v304 @ X0_v11+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = _1._0024MFsFaP;
		bool flag2 = !flag;
		object obj5 = !flag2;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			object obj7 = 32;
		}
		else
		{
			object obj7 = 24;
		}
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+v351 @ X8_v12]
		UnityEngine.Object obj8 = (UnityEngine.Object)0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+v351 @ X8_v12]
		if ((bool)(UnityEngine.Object)0)
		{
			bool flag3 = (object)obj8 == null;
			object obj9 = !flag3;
			if (obj9 == null)
			{
				goto IL_0385;
			}
		}
		else
		{
			obj8 = _0024CgaJsy;
		}
		Quaternion rotation = ((Transform)obj8).rotation;
		object obj10;
		object obj11;
		Vector3 vector;
		object obj12 = default;
		object obj13;
		object obj14 = default;
		object obj15 = default;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v310 @ X21_v9 (UnityEngine.Object)+44]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			obj11 = 0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [v310 @ X21_v9 (UnityEngine.Object)+3C]
			vector = (Vector3)(0 * obj12);
			// not recovered: Unmanaged memory load: [v310 @ X21_v9 (UnityEngine.Object)+44]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			obj13 = num * 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1D028]
			vector = (Vector3)0;
			obj13 = 0;
			obj11 = obj14;
			obj10 = obj15;
		}
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		object obj16 = obj14 * obj13;
		object obj17 = obj12 * obj11;
		object obj18 = obj14 * vector;
		object obj20 = default;
		object obj19 = obj20 * obj11;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj21 = 0;
		object obj22 = obj14 * obj10;
		object obj23 = obj15 * obj11;
		object obj24 = obj14 * obj11;
		object obj25 = obj12 * obj13;
		object obj26 = obj21;
		object obj27 = obj16 + obj17;
		object obj28 = obj20 * obj10;
		object obj29 = obj18 + obj19;
		object obj30 = obj15 * obj13;
		object obj31 = obj20 * obj13;
		object obj32 = obj22 + obj23;
		object obj33 = obj12 * vector;
		// not recovered: Unmanaged memory load: [v409 @ X8_v14+98]
		object obj34 = 0;
		object obj35 = obj24 - obj25;
		object obj36 = obj20 * vector;
		object obj37 = obj15 * vector;
		object obj38 = obj28 + obj27;
		object obj39 = obj12 * obj10;
		object obj40 = obj15 * obj10;
		object obj41 = obj30 + obj29;
		object obj42 = obj33 + obj32;
		object obj43 = obj35 - obj36;
		Quaternion quaternion2 = (Quaternion)(obj38 - obj37);
		object obj44 = obj41 - obj39;
		object obj45 = obj42 - obj31;
		object obj46 = obj43 - obj40;
		// not recovered: Unmanaged memory load: [v417 @ X8_v15+48]
		Vector3 vector2 = quaternion2 * (Vector3)0;
		float num2 = gripTilt;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Vector3 vector3 = (Vector3)(num2 * 0);
		Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
		object obj47 = obj46 * vector3;
		object obj48 = quaternion2 * obj46;
		object obj49 = obj21;
		// not recovered: Unmanaged memory load: [v449 @ X8_v16+98]
		object obj50 = 0;
		object obj51 = obj47 + obj48;
		object obj52 = obj44 * obj45;
		// not recovered: Unmanaged memory load: [A1DFD0]
		object obj53 = obj45 * 0;
		object obj54 = obj52 + obj51;
		Quaternion quaternion4 = (Quaternion)(obj54 - obj53);
		// not recovered: Unmanaged memory load: [v352 @ X8_v17+24]
		Vector3 vector4 = quaternion4 * (Vector3)0;
		Quaternion quaternion5 = (Quaternion)(0 - quaternion4);
		Vector3 upwards = default;
		Quaternion quaternion6 = Quaternion.Internal_LookRotation(in euler, in upwards);
		_0024TSFdgg.rotation = quaternion5;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj55 = 0;
		object obj56 = obj55;
		// not recovered: Unmanaged memory load: [v496 @ X0_v37+98]
		object obj57 = 0;
		if ((bool)(UnityEngine.Object)obj57)
		{
			object obj58 = obj55;
			// not recovered: Unmanaged memory load: [v341 @ X0_v47+98]
			object obj59 = 0;
			object obj60 = obj59;
			// not recovered: Unmanaged memory load: [v353 @ X8_v29+40]
			if ((bool)(UnityEngine.Object)0)
			{
				bool _2 = _1._0024hlTGix == 0;
				// not recovered: Unmanaged memory load: [v353 @ X8_v29+40]
				Vector3 vector5 = ((GorillaBodyRig)0)._0024AursQd(_2);
				goto IL_0352;
			}
		}
		else
		{
			bool flag4 = (UnityEngine.Object)null;
			bool flag5 = !flag4;
			object obj61 = !flag5;
			if (obj61 != null)
			{
				goto IL_0385;
			}
		}
		quaternion5 = (Quaternion)_1._0024qEJIHU;
		goto IL_0352;
		IL_0352:
		float num3 = (float)quaternion4 * capOut;
		Vector3 position = (Vector3)(quaternion5 - num3);
		_0024TSFdgg.position = position;
		return;
		IL_0385:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60010B4")]
	[Address(RVA = "0x1A14130", Offset = "0x1A10130", Length = "0x138")]
	private void _0024aBBJfJ(GunHands._0024ZSYPRu _1)
	{
		int num = _0024nOGqsf - 1;
		_0024nOGqsf = num;
		PlayerStats._0024VGfnOF();
		float num2 = _0024hlYPEu + healAmount;
		_0024hlYPEu = num2;
		AudioSource audioSource = _0024snCyJE;
		AudioClip clip = _0024Fuqqho;
		// not recovered: Unmanaged memory load: [A1D790]
		audioSource.PlayOneShot(clip, 0f);
		int _2 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1D960]
		GunHands._0024HuNPDX(_2, 0f, 0.25f);
		object obj = this + 120;
		if ((bool)(UnityEngine.Object)obj)
		{
			GameObject obj2 = ((Component)obj).gameObject;
			UnityEngine.Object.Destroy(obj2);
		}
		object obj3 = this + 104;
		// not recovered: Method not found @1833880
		_ = 0;
		obj3 = 0;
		// not recovered: Method not found @1833880
		_ = 4294967295L;
	}

	[Token(Token = "0x60010B5")]
	[Address(RVA = "0x1A13A34", Offset = "0x1A0FA34", Length = "0x9C")]
	private void _0024sLYDZg()
	{
		object obj = this + 104;
		if ((bool)(UnityEngine.Object)obj)
		{
			GameObject obj2 = ((Component)obj).gameObject;
			UnityEngine.Object.Destroy(obj2);
		}
		_0024TSFdgg = null;
		// not recovered: Method not found @1833880
		_0024iGeuPm = -1;
	}

	[Token(Token = "0x60010B6")]
	[Address(RVA = "0x1A13900", Offset = "0x1A0F900", Length = "0x134")]
	private void _0024CVjtLD()
	{
		object obj = this + 120;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		float num = _0024DhrMhD + deltaTime;
		float num2 = num;
		// not recovered: Unmanaged memory load: [A1D740]
		float num3 = num2 + 0f;
		_0024DhrMhD = num;
		float num4 = num3 * 4f;
		bool flag = num4 < 0f;
		double num5 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)num4 > 1.0);
			num5 = num4;
			if (!flag2)
			{
				num5 = 1.0;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		double num6 = 1.0 - num5;
		// not recovered: Unmanaged memory load: [v199 @ X8_v9+98]
		object obj4 = 0;
		double num7 = num6;
		// not recovered: Unmanaged memory load: [v101 @ X8_v10+14]
		double num8 = num7 * 0.0;
		double num9 = num6;
		// not recovered: Unmanaged memory load: [v101 @ X8_v10+10]
		double num10 = num9 * 0.0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v10+C]
		Vector3 localScale = (Vector3)(num6 * 0);
		((Transform)obj).localScale = localScale;
		bool flag3 = num6 < 0.0;
		object obj5 = !flag3;
		bool flag4 = num6 == 0.0;
		object obj6 = ~obj5;
		object obj7 = obj6 | flag4;
		if (obj7 != null)
		{
			GameObject obj8 = ((Component)obj).gameObject;
			UnityEngine.Object.Destroy(obj8);
			obj = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60010B7")]
	[Address(RVA = "0x1A14268", Offset = "0x1A10268", Length = "0x2D8")]
	public unsafe bool _0024hynEJu(out string _1, out Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		ref string reference = ref *(string*)null;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj4 = 0;
		float num = (float)obj4;
		// not recovered: Unmanaged memory load: [v57 @ X8_v6+8]
		float y = 0f;
		_2.x = (float)obj4;
		// not recovered: Unmanaged memory load: [v57 @ X8_v6+8]
		_2.z = 0f;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v92 @ X0_v8+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		if ((bool)_0024CgaJsy && (bool)(UnityEngine.Object)obj6)
		{
			if (obj6 == null)
			{
				goto IL_035b;
			}
			// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+E0]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v183 @ X0_v23+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v314 @ X8_v20+10]
				object obj11 = 0 & 0x80000000L;
				bool flag = obj11 == null;
				object obj12 = !flag;
				if (obj12 == null)
				{
					int num2 = (int)(_0024iGeuPm & 0x80000000L);
					bool flag2 = num2 == 0;
					object obj13 = !flag2;
					if (obj13 == null && (bool)_0024TSFdgg)
					{
						// not recovered: Unmanaged memory load: [3CD7890]
						object obj14 = 0;
						reference = ref *(string*)obj14;
						// not recovered: Method not found @1833880
						if ((object)_0024TSFdgg != null)
						{
							Vector3 position = _0024TSFdgg.position;
							goto IL_0197;
						}
						goto IL_035b;
					}
					if (_0024nOGqsf >= 1 && !(_0024hlYPEu > 0f))
					{
						// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+D0]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+38]
						if (num3 < 0)
						{
							float time = Time.time;
							float num4 = time;
							// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+D4]
							num = num4 - 0f;
							y = hintAfterHit;
							if (!(num < hintAfterHit))
							{
								// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+38]
								num = 0f * hintBelow;
								// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+D0]
								y = 0f;
								// not recovered: Unmanaged memory load: [v98 @ X22_v3 (UnityEngine.Object)+D0]
								if (!(0f < num))
								{
									goto IL_00b2;
								}
							}
							int num5 = default;
							string text = num5.ToString();
							int num6 = this + 40;
							string text2 = ((int*)num6)->ToString();
							// not recovered: Unmanaged memory load: [3CD7888]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [3CD4BC8]
							object obj16 = 0;
							string text3 = (string)obj15 + text + (string)obj16 + text2;
							reference = ref *(string*)text3;
							// not recovered: Method not found @1833880
							Vector3 vector = _0024ZUmCfN();
							goto IL_0197;
						}
					}
				}
			}
		}
		goto IL_00b2;
		IL_035b:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00b2:
		return false;
		IL_0197:
		_2.x = num;
		_2.y = y;
		float z = default;
		_2.z = z;
		return true;
	}

	[Token(Token = "0x60010B8")]
	[Address(RVA = "0x1A12CB0", Offset = "0x1A0ECB0", Length = "0x238")]
	private static AudioClip _0024FIkWzh()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		System.Random random = new System.Random(11);
		if (random != null)
		{
			// not recovered: Unmanaged memory load: [3CD7878]
			object obj3 = 0;
			object obj4 = 0;
			double num = 0.0;
			float[] array = default;
			while (true)
			{
				nint num2 = (nint)random;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [A1DAA8]
				object obj6 = obj5 / 0;
				// not recovered: Indirect call: [v207 @ X8_v11 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				double num3 = (double)obj6;
				// not recovered: Unmanaged memory load: [A1DC64]
				double num4 = num3 / 0.0;
				double num5 = num4 - 1.0;
				bool flag = num5 < 0.0;
				bool flag2 = num5 == 0.0;
				object obj7 = num4 ^ 1.0;
				object obj8 = num4 ^ num5;
				object obj9 = obj7 & obj8;
				bool flag3 = (nint)obj9 < 0;
				bool flag4 = flag == flag3;
				object obj10 = !flag2;
				object obj11 = flag4 & obj10;
				object obj12 = ~obj11;
				double num6 = ((obj12 != null) ? num4 : 1.0);
				double num7 = (double)obj6 * -4.5;
				// not recovered: Method not found @3AE3DA0
				// not recovered: Unmanaged memory load: [A1DBD0]
				bool flag5 = (nint)obj6 >= 0;
				object obj13 = 0;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [A1DFA4]
					object obj14 = obj6 * 0;
					// not recovered: Method not found @3AE3DE0
					object obj15 = obj6 * 3284664320L;
					// not recovered: Method not found @3AE3DA0
					obj13 = obj14 * obj15;
				}
				if (array == null)
				{
					break;
				}
				bool flag6 = (nint)obj4 < array.Length;
				object obj16 = !flag6;
				if (obj16 == null)
				{
					object obj17 = obj4 + obj4;
					object obj18 = obj13;
					// not recovered: Unmanaged memory load: [A1D90C]
					object obj19 = obj18 * 0;
					object obj20 = (object)array + obj4;
					obj4++;
					double num8 = (double)obj17 + -1.0;
					double num9 = num8 - num;
					double num10 = num9;
					// not recovered: Unmanaged memory load: [A1DC98]
					double num11 = num10 * 0.0;
					num += num11;
					double num12 = num7 * num6;
					double num13 = num8 - num;
					double num14 = num12 * num13;
					double num15 = num14;
					// not recovered: Unmanaged memory load: [A1DEB8]
					double num16 = num15 * 0.0;
					double num17 = num16 + (double)obj19;
					if ((nint)obj4 == 33075)
					{
						AudioClip audioClip = AudioClip.Create((string)obj3, 33075, 1, 44100, stream: false);
						if ((object)audioClip == null)
						{
							break;
						}
						bool flag7 = audioClip.SetData(array, 0);
						return audioClip;
					}
					continue;
				}
				goto IL_0268;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0268;
		IL_0268:
		return (AudioClip)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010B9")]
	[Address(RVA = "0x1A12EE8", Offset = "0x1A0EEE8", Length = "0x1A0")]
	private static AudioClip _0024XkOzto()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		System.Random random = new System.Random(5);
		if (random != null)
		{
			// not recovered: Unmanaged memory load: [3CD7880]
			object obj3 = 0;
			object obj4 = 0;
			float[] array = default;
			double num3 = default;
			while (true)
			{
				nint num = (nint)random;
				// not recovered: Indirect call: [v171 @ X8_v9 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				if (array == null)
				{
					break;
				}
				bool flag = (nint)obj4 < array.Length;
				object obj5 = !flag;
				if (obj5 == null)
				{
					double num2 = num3 + num3;
					object obj6 = obj4;
					// not recovered: Unmanaged memory load: [A1DAA8]
					object obj7 = obj6 / 0;
					double num4 = num2 + -1.0;
					double num5 = num4;
					// not recovered: Unmanaged memory load: [A1DF3C]
					double num6 = num5 * 0.0;
					// not recovered: Unmanaged memory load: [A1DEDC]
					object obj8 = obj7 * 0;
					// not recovered: Method not found @3AE3DE0
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj9 = obj8 * 0;
					double num7 = (double)obj9 + num6;
					object obj10 = obj7 * 3258187776L;
					// not recovered: Method not found @3AE3DA0
					num3 = (double)obj10 * num7;
					object obj11 = (object)array + obj4;
					obj4++;
					if ((nint)obj4 == 5512)
					{
						AudioClip audioClip = AudioClip.Create((string)obj3, 5512, 1, 44100, stream: false);
						if ((object)audioClip == null)
						{
							break;
						}
						bool flag2 = audioClip.SetData(array, 0);
						return audioClip;
					}
					continue;
				}
				goto IL_01f2;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01f2;
		IL_01f2:
		return (AudioClip)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010BA")]
	[Address(RVA = "0x1A14540", Offset = "0x1A10540", Length = "0x48")]
	public Stims()
	{
		// not recovered: Unmanaged memory load: [A218E0]
		healAmount = 0f;
		// not recovered: Unmanaged memory load: [A1E790]
		reachBelow = 0f;
		// not recovered: Unmanaged memory load: [A1C7A0]
		hintAfterHit = 0f;
		_0024mUvTld = -1;
		perLife = 3;
		// not recovered: Unmanaged memory load: [A1F490]
		shoulderOffset = (Vector3)0;
		base._002Ector();
	}
}
