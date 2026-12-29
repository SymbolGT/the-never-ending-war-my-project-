using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

[DefaultExecutionOrder(900)]
[Token(Token = "0x2000184")]
public class Drones : MonoBehaviour
{
	[Token(Token = "0x2000185")]
	private class _0024vxQHJN
	{
		[Token(Token = "0x4000F34")]
		[FieldOffset(Offset = "0x10")]
		public string _0024CgXiEr;

		[Token(Token = "0x4000F35")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024ZiSyfS;

		[Token(Token = "0x4000F36")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] _0024WHKvic;

		[Token(Token = "0x4000F37")]
		[FieldOffset(Offset = "0x28")]
		public Collider _0024setoaH;

		[Token(Token = "0x4000F38")]
		[FieldOffset(Offset = "0x30")]
		public AudioSource _0024RdEWjC;

		[Token(Token = "0x4000F39")]
		[FieldOffset(Offset = "0x38")]
		public Vector3 _0024ECpsTR;

		[Token(Token = "0x4000F3A")]
		[FieldOffset(Offset = "0x44")]
		public Vector3 _0024SkeXRG;

		[Token(Token = "0x4000F3B")]
		[FieldOffset(Offset = "0x50")]
		public Vector3 _0024rCyEqt;

		[Token(Token = "0x4000F3C")]
		[FieldOffset(Offset = "0x5C")]
		public Vector3 _0024oIPYkI;

		[Token(Token = "0x4000F3D")]
		[FieldOffset(Offset = "0x68")]
		public float _0024EqAWph;

		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x1998380", Offset = "0x1994380", Length = "0x8")]
		public _0024vxQHJN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000F0E")]
	private static Drones _0024oocDMo;

	[Token(Token = "0x4000F0F")]
	public const byte _0024CqOZAc = 33;

	[Token(Token = "0x4000F10")]
	[FieldOffset(Offset = "0x20")]
	public GameObject craftPrefab;

	[Token(Token = "0x4000F11")]
	[FieldOffset(Offset = "0x28")]
	public Material[] looks;

	[Token(Token = "0x4000F12")]
	[FieldOffset(Offset = "0x30")]
	public Material frameMaterial;

	[Token(Token = "0x4000F13")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip motor;

	[Token(Token = "0x4000F14")]
	[FieldOffset(Offset = "0x40")]
	public float speed;

	[Token(Token = "0x4000F15")]
	[FieldOffset(Offset = "0x44")]
	public float reverse;

	[Token(Token = "0x4000F16")]
	[FieldOffset(Offset = "0x48")]
	public float response;

	[Token(Token = "0x4000F17")]
	[FieldOffset(Offset = "0x4C")]
	public float radius;

	[Token(Token = "0x4000F18")]
	[FieldOffset(Offset = "0x50")]
	public float touch;

	[Token(Token = "0x4000F19")]
	[FieldOffset(Offset = "0x54")]
	public float crashSpeed;

	[Token(Token = "0x4000F1A")]
	[FieldOffset(Offset = "0x58")]
	public float reach;

	[Token(Token = "0x4000F1B")]
	[FieldOffset(Offset = "0x5C")]
	public float refill;

	[Token(Token = "0x4000F1C")]
	[FieldOffset(Offset = "0x60")]
	public float trainingRefill;

	[Token(Token = "0x4000F1D")]
	[FieldOffset(Offset = "0x64")]
	public float throwSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F1E")]
	[FieldOffset(Offset = "0x68")]
	public float motorVolume;

	[Token(Token = "0x4000F1F")]
	[FieldOffset(Offset = "0x6C")]
	public float sight;

	[Token(Token = "0x4000F20")]
	[FieldOffset(Offset = "0x70")]
	public float sendRate;

	[Token(Token = "0x4000F21")]
	[FieldOffset(Offset = "0x74")]
	public float spin;

	[Token(Token = "0x4000F22")]
	[FieldOffset(Offset = "0x78")]
	public Color frameColor;

	[Token(Token = "0x4000F23")]
	[FieldOffset(Offset = "0x88")]
	private readonly Dictionary<string, _0024vxQHJN> _0024JDQCSH;

	[Token(Token = "0x4000F24")]
	[FieldOffset(Offset = "0x90")]
	private readonly List<string> _0024BFXnKl;

	[Token(Token = "0x4000F25")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<string, float> _0024tzpUKc;

	[Token(Token = "0x4000F26")]
	[FieldOffset(Offset = "0xA0")]
	private readonly List<Transform> _0024AdYpAH;

	[Token(Token = "0x4000F27")]
	[FieldOffset(Offset = "0xA8")]
	private readonly List<LineRenderer> _0024lXMXvH;

	[Token(Token = "0x4000F28")]
	[FieldOffset(Offset = "0xB0")]
	private readonly byte[] _0024Bfbvcd;

	[Token(Token = "0x4000F29")]
	[FieldOffset(Offset = "0xB8")]
	private _0024vxQHJN _0024qrMAwO;

	[Token(Token = "0x4000F2A")]
	[FieldOffset(Offset = "0xC0")]
	private Camera _0024HehspS;

	[Token(Token = "0x4000F2B")]
	[FieldOffset(Offset = "0xC8")]
	private Camera _0024fIRNkO;

	[Token(Token = "0x4000F2C")]
	[FieldOffset(Offset = "0xD0")]
	private DroneFeed _0024tqyxod;

	[Token(Token = "0x4000F2D")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024qIXNks;

	[Token(Token = "0x4000F2E")]
	[FieldOffset(Offset = "0xDC")]
	private float _0024DVDwFC;

	[Token(Token = "0x4000F2F")]
	[FieldOffset(Offset = "0xE0")]
	private float _0024cTRcXz;

	[Token(Token = "0x4000F30")]
	[FieldOffset(Offset = "0xE4")]
	private float _0024oSIviq;

	[Token(Token = "0x4000F31")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024ffiXtA;

	[Token(Token = "0x4000F32")]
	[FieldOffset(Offset = "0xF0")]
	private AudioSource _0024CVkeJJ;

	[Token(Token = "0x4000F33")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024eeSHRw;

	[Token(Token = "0x1700017D")]
	public static Drones _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x1994B24", Offset = "0x1990B24", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Drones)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x1994B6C", Offset = "0x1990B6C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700017E")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x1994BC4", Offset = "0x1990BC4", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v10+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+B8]
					bool flag = (nint)0 == 0;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x1700017F")]
	public static string _0024RNniif
	{
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x1994C98", Offset = "0x1990C98", Length = "0x250")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X8_v5+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v97 @ X8_v17+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 == null)
				{
					return (string)(object)new NullReferenceException();
				}
				float time = Time.time;
				bool flag = _0024TuhcKq;
				bool flag2 = !flag;
				object obj7 = !flag2;
				if (obj7 != null)
				{
					goto IL_015b;
				}
				// not recovered: Unmanaged memory load: [v99 @ X8_v19+DC]
				float num = 0f - time;
				if (num > 0f)
				{
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					int num2 = default;
					string text = num2.ToString();
					// not recovered: Unmanaged memory load: [3CD5FC8]
					object obj8 = 0;
					string text2 = num2.ToString((string)obj8);
					// not recovered: Unmanaged memory load: [3CD6038]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD5F98]
					object obj10 = 0;
					return (string)obj9 + text + (string)obj10 + text2;
				}
			}
			else if (_0024TuhcKq)
			{
				goto IL_015b;
			}
			// not recovered: Unmanaged memory load: [3CD6030]
			object result = 0;
			goto IL_01e4;
			IL_015b:
			// not recovered: Unmanaged memory load: [3CD6028]
			result = 0;
			goto IL_01e4;
			IL_01e4:
			return (string)result;
		}
	}

	[Token(Token = "0x17000180")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x1994EE8", Offset = "0x1990EE8", Length = "0xF0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3 || _0024TuhcKq)
			{
				return false;
			}
			float time = Time.time;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v143 @ X8_v10+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				float num = time;
				// not recovered: Unmanaged memory load: [v107 @ X8_v12+DC]
				float num2 = num - 0f;
				bool flag = num2 < 0f;
				// not recovered: Unmanaged memory load: [v107 @ X8_v12+DC]
				object obj7 = time ^ 0;
				object obj8 = time ^ num2;
				object obj9 = obj7 & obj8;
				bool flag2 = (nint)obj9 < 0;
				return flag == flag2;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x6000C01")]
	[Address(RVA = "0x1994FD8", Offset = "0x1990FD8", Length = "0x78")]
	public static Vector3 _0024ToTwhx(Transform _1)
	{
		bool flag = _0024TuhcKq;
		if (!flag)
		{
			if ((object)_1 != null)
			{
				return _1.position;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD6020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X8_v7+98]
			object obj3 = 0;
			object obj4 = obj3;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v9+B8]
				if ((nint)0 != 0)
				{
					return (Vector3)flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000C02")]
	[Address(RVA = "0x1995050", Offset = "0x1991050", Length = "0xA4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6040]
		object obj5 = 0;
		// not recovered: Method not found @1E45870
		object obj6 = this + 208;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000C03")]
	[Address(RVA = "0x19950F4", Offset = "0x19910F4", Length = "0xA4")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD6048]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6050]
		object obj2 = 0;
		UnityAction value = new UnityAction(this, (IntPtr)obj2);
		Application.onBeforeRender += value;
	}

	[Token(Token = "0x6000C04")]
	[Address(RVA = "0x1995198", Offset = "0x1991198", Length = "0x10C")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD6048]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6050]
		object obj2 = 0;
		UnityAction value = new UnityAction(this, (IntPtr)obj2);
		Application.onBeforeRender -= value;
		if (_0024qrMAwO != null)
		{
			_0024UWUIcN();
		}
		if ((bool)_0024tqyxod)
		{
			_0024tqyxod._0024sZunbj();
		}
	}

	[Token(Token = "0x6000C05")]
	[Address(RVA = "0x19954C8", Offset = "0x19914C8", Length = "0xE0")]
	private static string _0024iSIomO()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				return ((PlayerNetwork)obj3)._0024RNniif;
			}
			return (string)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6000C06")]
	[Address(RVA = "0x19955A8", Offset = "0x19915A8", Length = "0x1EC")]
	private static bool _0024gAHjbU()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		object obj16;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			// not recovered: Unmanaged memory load: [v73 @ X19_v3 (UnityEngine.Object)+E0]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v88 @ X0_v18+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v150 @ X8_v16+10]
				object obj8 = 0 & 0x80000000L;
				bool flag = obj8 == null;
				object obj9 = !flag;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CD54E0]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v89 @ X0_v23+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v175 @ X8_v22+8]
					bool flag2 = (nint)0 == 0;
					object obj13 = !flag2;
					if (obj13 == null)
					{
						bool flag3 = Traitors._0024RNniif;
						bool flag4 = !flag3;
						object obj14 = !flag4;
						if (obj14 == null)
						{
							bool flag5 = TeleportFade._0024ZMneaX;
							bool flag6 = !flag5;
							object obj15 = !flag6;
							if (obj15 == null)
							{
								bool flag7 = SpawnShield._0024TuhcKq;
								obj16 = (flag7 ? 1 : 0) ^ 1;
								goto IL_0185;
							}
						}
					}
				}
			}
		}
		obj16 = 0;
		goto IL_0185;
		IL_0185:
		return (byte)(obj16 & 1) != 0;
	}

	[Token(Token = "0x6000C07")]
	[Address(RVA = "0x1995794", Offset = "0x1991794", Length = "0x1B8")]
	public static bool _0024qJELVR(Gun _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD6020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1)
		{
			if ((object)_1 == null)
			{
				goto IL_01d0;
			}
			if (~(_1.drone ? 1u : 0u) == 0)
			{
				if (obj3 == null)
				{
					goto IL_01d0;
				}
				object obj5 = _2 * _2;
				object obj7 = default;
				object obj6 = obj7 * obj7;
				object obj8 = obj5 + obj6;
				object obj10 = default;
				object obj9 = obj10 * obj10;
				Vector3 vector = (Vector3)(obj9 + obj8);
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+64]
				if (vector >= (object)0)
				{
					// not recovered: Unmanaged memory load: [3CD48C0]
					object obj11 = 0;
					object obj12 = obj11;
					// not recovered: Unmanaged memory load: [v219 @ X8_v21+98]
					object obj13 = 0;
					bool flag = obj13 == null;
					object obj14 = !flag;
					if (obj14 == null && _0024rBVOZE && _0024gAHjbU())
					{
						Transform transform = _1.transform;
						if ((object)transform != null)
						{
							Vector3 position = transform.position;
							return ((Drones)obj3)._0024XRKiGD(vector, _2);
						}
						goto IL_01d0;
					}
				}
			}
		}
		return false;
		IL_01d0:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000C08")]
	[Address(RVA = "0x1995EFC", Offset = "0x1991EFC", Length = "0x160")]
	private static float _0024GeOpnp(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v67 @ X8_v8+118]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X8_v8+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v69 @ X8_v11+18]
				bool flag = (nint)0 < (nint)_1;
				object obj6 = !flag;
				// not recovered: Unmanaged memory load: [v69 @ X8_v11+18]
				object obj7 = -_1;
				bool flag2 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag2;
				if (obj9 != null)
				{
					goto IL_02b9;
				}
				// not recovered: Unmanaged memory load: [v67 @ X8_v8+118]
				object obj10 = (nint)0 + (nint)_1;
				// not recovered: Unmanaged memory load: [v104 @ X8_v12+20]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v104 @ X8_v12+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v106 @ X20_v5+38]
					bool flag3 = (UnityEngine.Object)0;
					bool flag4 = !flag3;
					object obj12 = !flag4;
					double num = 0.0;
					if (obj12 == null)
					{
						// not recovered: Unmanaged memory load: [v106 @ X20_v5+68]
						bool flag5 = (UnityEngine.Object)0;
						bool flag6 = !flag5;
						object obj13 = !flag6;
						num = 0.0;
						if (obj13 == null)
						{
							// not recovered: Unmanaged memory load: [v106 @ X20_v5+70]
							bool flag7 = (UnityEngine.Object)0;
							bool flag8 = !flag7;
							object obj14 = !flag8;
							num = 0.0;
							if (obj14 == null)
							{
								// not recovered: Unmanaged memory load: [v106 @ X20_v5+88]
								bool flag9 = (nint)0 == 0;
								object obj15 = !flag9;
								num = 0.0;
								if (obj15 == null)
								{
									// not recovered: Unmanaged memory load: [v106 @ X20_v5+30]
									nint num2 = 0;
									// not recovered: Unmanaged memory load: [A1DBC0]
									object obj16 = num2 + 0;
									double num3 = (double)obj16;
									// not recovered: Unmanaged memory load: [A1D7A0]
									double num4 = num3 / 0.0;
									bool flag10 = num4 < 0.0;
									num = 0.0;
									if (!flag10)
									{
										bool flag11 = !(num4 > 1.0);
										num = num4;
										if (!flag11)
										{
											num = 1.0;
										}
									}
								}
							}
						}
					}
					return (float)num;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02b9;
		IL_02b9:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C09")]
	[Address(RVA = "0x199605C", Offset = "0x199205C", Length = "0x354")]
	private void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num = default;
		_0024CULyLB(num);
		if (_0024qrMAwO != null)
		{
			if (!_0024gAHjbU())
			{
				goto IL_00d4;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v102 @ X0_v26+98]
			object obj3 = 0;
			object obj4 = obj3;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v379 @ X8_v19+118]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v379 @ X8_v19+118]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v380 @ X8_v20+28]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v380 @ X8_v20+28]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v381 @ X8_v21+37]
						if ((nint)0 != 0)
						{
							goto IL_00d4;
						}
						float num2 = _0024GeOpnp(1);
						float num3 = _0024GeOpnp(0);
						float num4 = num3 * reverse;
						float num5 = num2 - num4;
						_0024XEOENN(num5, num);
						if (_0024qrMAwO == null)
						{
							return;
						}
						_0024aypSyc();
						_0024vxQHJN obj7 = _0024qrMAwO;
						if (_0024qrMAwO != null && (object)_0024fIRNkO != null)
						{
							Transform transform = _0024fIRNkO.transform;
							if ((object)transform != null)
							{
								Vector3 forward = transform.forward;
								_0024vxQHJN obj8 = _0024qrMAwO;
								if (_0024qrMAwO != null && (object)_0024fIRNkO != null)
								{
									Transform transform2 = _0024fIRNkO.transform;
									if ((object)transform2 != null)
									{
										Vector3 position = transform2.position;
										if ((object)_0024tqyxod != null)
										{
											float num6 = (float)obj8._0024ECpsTR - num5;
											// not recovered: Unmanaged memory load: [v383 @ X8_v25 (Drones+$vxQHJN)+3C]
											float num7 = 0f - num;
											// not recovered: Unmanaged memory load: [v383 @ X8_v25 (Drones+$vxQHJN)+40]
											object obj10 = default;
											object obj9 = 0 - obj10;
											float num8 = num6 * num6;
											float num9 = num7 * num7;
											object obj11 = obj9 * obj9;
											float num10 = num8 + num9;
											float num11 = (float)obj11 + num10;
											// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
											float _ = num11 / reach;
											_0024tqyxod._0024tWsJkc(obj7._0024ECpsTR, (Vector3)num5, num5, _);
											_0024dPwKnt();
											float time = Time.time;
											if (!(time < _0024cTRcXz))
											{
												_0024FvceXU();
											}
											_0024DaTuBy();
											_0024pRHyLd();
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0490;
		}
		if ((bool)_0024tqyxod)
		{
			DroneFeed droneFeed = _0024tqyxod;
			if ((object)_0024tqyxod == null)
			{
				goto IL_0490;
			}
			if (~(droneFeed._0024GBlPyj ? 1u : 0u) == 0)
			{
				float time2 = Time.time;
				if (time2 < _0024qIXNks)
				{
					bool flag = _0024gAHjbU();
					bool flag2 = !flag;
					object obj12 = !flag2;
					if (obj12 != null)
					{
						goto IL_01db;
					}
				}
				if ((object)_0024tqyxod == null)
				{
					goto IL_0490;
				}
				_0024tqyxod._0024sZunbj();
			}
		}
		goto IL_01db;
		IL_00d4:
		_0024iJIUzs();
		return;
		IL_01db:
		_0024LMmINR();
		return;
		IL_0490:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C0A")]
	[Address(RVA = "0x199594C", Offset = "0x199194C", Length = "0x5B0")]
	private bool _0024XRKiGD(Vector3 _1, Vector3 _2)
	{
		Camera main = Camera.main;
		object obj = this + 200;
		obj = main;
		// not recovered: Method not found @1833880
		if (!(UnityEngine.Object)obj || !_0024tqyxod)
		{
			goto IL_00a0;
		}
		DroneFeed droneFeed = _0024tqyxod;
		if ((object)_0024tqyxod != null)
		{
			if (~(droneFeed._0024GBlPyj ? 1u : 0u) == 0)
			{
				goto IL_00a0;
			}
			if (obj != null)
			{
				Transform transform = ((Component)obj).transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					Vector3 position2 = transform.position;
					float num2 = default;
					float num = num2 - num2;
					float num4 = default;
					float num3 = num4 - num4;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					Vector3 vector;
					if ((nint)0 > (nint)0)
					{
						vector = _1 / 0;
						float num5 = num / 0f;
						float num6 = num3 / 0f;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj2 = 0;
						object obj3 = obj2;
						// not recovered: Unmanaged memory load: [v466 @ X8_v52+98]
						object obj4 = 0;
						vector = (Vector3)obj4;
						// not recovered: Unmanaged memory load: [v467 @ X8_v53+4]
						float num5 = 0f;
						// not recovered: Unmanaged memory load: [v467 @ X8_v53+8]
						float num6 = 0f;
					}
					bool flag = Physics.SphereCast((Vector3)0, radius, vector, out var _, 0f, 1, QueryTriggerInteraction.Ignore);
					bool flag2 = !flag;
					float num7 = radius;
					Vector3 vector2 = vector;
					Vector3 vector3 = (Vector3)0;
					Vector3 vector4 = _1;
					float num8 = num2;
					float num9 = num4;
					if (!flag2)
					{
						Vector3 position3 = transform.position;
						// not recovered: Unmanaged memory load: [A1DF8C]
						object obj5;
						float num10;
						float num11;
						if ((nint)0 > (nint)0)
						{
							obj5 = _1 / 0;
							num10 = num / 0f;
							num11 = num3 / 0f;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj6 = 0;
							object obj7 = obj6;
							// not recovered: Unmanaged memory load: [v573 @ X8_v46+98]
							object obj8 = 0;
							obj5 = obj8;
							// not recovered: Unmanaged memory load: [v574 @ X8_v47+4]
							num10 = 0f;
							// not recovered: Unmanaged memory load: [v574 @ X8_v47+8]
							num11 = 0f;
						}
						object obj9 = default;
						float num12 = (float)obj9;
						// not recovered: Unmanaged memory load: [A1D968]
						num7 = num12 + 0f;
						if (num7 < 0f)
						{
							num7 = 0f;
						}
						vector3 = (Vector3)(obj5 * num7);
						float num13 = num10 * num7;
						float num14 = num11 * num7;
						num8 = num2 + num13;
						num9 = num4 + num14;
						vector2 = (Vector3)0;
						vector4 = vector3;
					}
					// not recovered: Unmanaged memory load: [3CD6058]
					object obj10 = 0;
					object obj11 = new object();
					string text = _0024iSIomO();
					if (obj11 != null)
					{
						object obj12 = obj11 + 16;
						obj12 = text;
						// not recovered: Method not found @1833880
						Vector3 forward = transform.forward;
						object obj13 = _2 * _2;
						double num16 = default;
						double num15 = num16 * num16;
						double num17 = (double)obj13 + num15;
						double num19 = default;
						double num18 = num19 * num19;
						double num20 = num18 + num17;
						bool flag3 = !(num20 > 1117913088.0);
						double num21 = num16;
						Vector3 vector5 = _2;
						Color color = (Color)1117913088;
						double num22 = num19;
						if (!flag3)
						{
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							num18 = (double)_2 / num18;
							color = (Color)(num19 / 1117913088);
							vector5 = (Vector3)(num18 * 0);
							num22 = (double)color * 9.0;
							num21 = 9.0;
						}
						object obj14 = this + 184;
						obj14 = obj11;
						// not recovered: Method not found @1833880
						_ = 0;
						// not recovered: Unmanaged memory load: [v404 @ X20_v10+8]
						bool flag4 = (UnityEngine.Object)0;
						bool flag5 = !flag4;
						object obj15 = !flag5;
						if (obj15 == null)
						{
							_0024iLuuaj();
						}
						if ((object)_0024fIRNkO != null)
						{
							CameraClearFlags clearFlags = _0024fIRNkO.clearFlags;
							if ((object)_0024HehspS != null)
							{
								_0024HehspS.clearFlags = clearFlags;
								if ((object)_0024fIRNkO != null)
								{
									Color backgroundColor = _0024fIRNkO.backgroundColor;
									if ((object)_0024HehspS != null)
									{
										_0024HehspS.backgroundColor = color;
										if ((object)_0024fIRNkO != null)
										{
											float depth = _0024fIRNkO.depth;
											if ((object)_0024HehspS != null)
											{
												float depth2 = depth + -1f;
												_0024HehspS.depth = depth2;
												if ((object)_0024HehspS != null)
												{
													Camera camera = _0024HehspS;
													// not recovered: Unmanaged memory load: [A1DE44]
													camera.nearClipPlane = 0f;
													if ((object)_0024fIRNkO != null)
													{
														float farClipPlane = _0024fIRNkO.farClipPlane;
														if ((object)_0024HehspS != null)
														{
															_0024HehspS.farClipPlane = farClipPlane;
															if ((object)_0024tqyxod != null)
															{
																_0024tqyxod._0024Ddqhbp(_0024fIRNkO, _0024HehspS, craftPrefab);
																if ((object)_0024HehspS != null)
																{
																	GameObject gameObject = _0024HehspS.gameObject;
																	if ((object)gameObject != null)
																	{
																		gameObject.SetActive(value: true);
																		if ((bool)_0024CVkeJJ)
																		{
																			if ((object)_0024CVkeJJ == null)
																			{
																				goto IL_06ae;
																			}
																			bool isPlaying = _0024CVkeJJ.isPlaying;
																			bool flag6 = !isPlaying;
																			object obj16 = !flag6;
																			if (obj16 == null)
																			{
																				if ((object)_0024CVkeJJ == null)
																				{
																					goto IL_06ae;
																				}
																				_0024CVkeJJ.Play();
																			}
																		}
																		_0024aypSyc();
																		// not recovered: Unmanaged memory load: [3CD48B8]
																		object obj17 = 0;
																		object obj18 = obj17;
																		// not recovered: Unmanaged memory load: [v677 @ X8_v32+98]
																		object obj19 = 0;
																		UnityEngine.Object obj20 = (UnityEngine.Object)obj19;
																		if ((bool)(UnityEngine.Object)obj19)
																		{
																			if (obj19 == null)
																			{
																				goto IL_06ae;
																			}
																			_ = 1;
																		}
																		_0024eeSHRw = true;
																		return true;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_06ae;
		IL_00a0:
		return false;
		IL_06ae:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000C0B")]
	[Address(RVA = "0x1997388", Offset = "0x1993388", Length = "0x178")]
	private void _0024dPwKnt()
	{
		if (!_0024CVkeJJ)
		{
			return;
		}
		float pitch = _0024CVkeJJ.pitch;
		_0024vxQHJN obj = _0024qrMAwO;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float deltaTime = Time.deltaTime;
		float num = deltaTime * -6f;
		// not recovered: Method not found @3AE3DA0
		// not recovered: Unmanaged memory load: [v80 @ X21_v4 (Drones+$vxQHJN)+4C]
		float num2 = 0f / speed;
		double num3 = (double)num2 * 0.5;
		double num4 = 1.0 - (double)num;
		double num5 = num3;
		// not recovered: Unmanaged memory load: [A1D790]
		double num6 = num5 + 0.0;
		bool flag = num4 < 0.0;
		double num7 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num4 > 1.0);
			num7 = num4;
			if (!flag2)
			{
				num7 = 1.0;
			}
		}
		double num8 = num6 - (double)pitch;
		double num9 = num8 * num7;
		float pitch2 = pitch + (float)num9;
		_0024CVkeJJ.pitch = pitch2;
	}

	[Token(Token = "0x6000C0C")]
	[Address(RVA = "0x1998388", Offset = "0x1994388", Length = "0x1D4")]
	private void _0024iLuuaj()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6068]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD6070]
		object obj3 = 0;
		transform.SetParent(parent, worldPositionStays: false);
		gameObject.SetActive(value: false);
		// not recovered: Method not found @1E8AC94
		object obj4 = this + 192;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		((Camera)obj4).stereoTargetEye = StereoTargetEyeMask.None;
		if ((bool)motor)
		{
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj6 = 0;
			// not recovered: Method not found @1E8AC94
			object obj7 = this + 240;
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @1833880
			((AudioSource)obj7).clip = motor;
			_0024CVkeJJ.loop = true;
			((AudioSource)obj7).volume = motorVolume;
			_0024CVkeJJ.spatialBlend = 0f;
		}
	}

	[BeforeRenderOrder(20000)]
	[Token(Token = "0x6000C0D")]
	[Address(RVA = "0x199726C", Offset = "0x199326C", Length = "0x11C")]
	private void _0024aypSyc()
	{
		if (_0024qrMAwO != null && (bool)_0024HehspS && (bool)_0024fIRNkO)
		{
			Transform transform = _0024HehspS.transform;
			_0024vxQHJN obj = _0024qrMAwO;
			Transform transform2 = _0024fIRNkO.transform;
			Quaternion rotation = transform2.rotation;
			Quaternion rotation2 = default;
			transform.SetPositionAndRotation(obj._0024ECpsTR, rotation2);
		}
	}

	[Token(Token = "0x6000C0E")]
	[Address(RVA = "0x1996D10", Offset = "0x1992D10", Length = "0x55C")]
	private void _0024XEOENN(float _1, float _2)
	{
		Transform transform = _0024fIRNkO.transform;
		Vector3 forward = transform.forward;
		_0024vxQHJN obj = _0024qrMAwO;
		obj._0024rCyEqt = (Vector3)0;
		_0024vxQHJN obj2 = _0024qrMAwO;
		float num = speed * _1;
		object obj4 = default;
		object obj3 = 0 * obj4;
		object obj5 = default;
		float num2 = (float)obj5 * num;
		float num3 = response * _2;
		object obj6 = 0f - num3;
		// not recovered: Method not found @3AE3DA0
		double num4 = 1.0 - (double)obj6;
		bool flag = num4 < 0.0;
		double num5 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num4 > 1.0);
			num5 = num4;
			if (!flag2)
			{
				num5 = 1.0;
			}
		}
		object obj7 = obj3 - obj2._0024SkeXRG;
		float num6 = num2;
		// not recovered: Unmanaged memory load: [v292 @ X20_v3 (Drones+$vxQHJN)+4C]
		float num7 = num6 - 0f;
		object obj9 = default;
		object obj8 = obj7 * obj9;
		float num8 = num7 * (float)num5;
		Vector3 vector = obj2._0024SkeXRG + obj8;
		// not recovered: Unmanaged memory load: [v292 @ X20_v3 (Drones+$vxQHJN)+4C]
		float num9 = 0f + num8;
		obj2._0024SkeXRG = vector;
		_0024vxQHJN obj10 = _0024qrMAwO;
		Transform transform2 = _0024fIRNkO.transform;
		Vector3 position = transform2.position;
		float num10 = (float)obj10._0024ECpsTR - num9;
		// not recovered: Unmanaged memory load: [v285 @ X8_v5 (Drones+$vxQHJN)+3C]
		object obj11 = 0 - vector;
		// not recovered: Unmanaged memory load: [v285 @ X8_v5 (Drones+$vxQHJN)+40]
		float num11 = 0f - num7;
		_0024vxQHJN obj12 = _0024qrMAwO;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj13 = 0;
		float num12 = num10 * num10;
		object obj14 = obj11 * obj11;
		float num13 = num12 + (float)obj14;
		float num14 = num11 * num11;
		float num15 = num14 + num13;
		float num16 = reach * reach;
		if (num15 > num16)
		{
			float num17 = (float)obj12._0024SkeXRG;
			// not recovered: Unmanaged memory load: [v120 @ X23_v4 (Drones+$vxQHJN)+48]
			float num18 = 0f;
			// not recovered: Unmanaged memory load: [v120 @ X23_v4 (Drones+$vxQHJN)+4C]
			float num19 = 0f;
			float num20 = num10 * (float)obj12._0024SkeXRG;
			float num21 = (float)obj11;
			// not recovered: Unmanaged memory load: [v120 @ X23_v4 (Drones+$vxQHJN)+48]
			float num22 = num21 * 0f;
			float num23 = num20 + num22;
			float num24 = num11;
			// not recovered: Unmanaged memory load: [v120 @ X23_v4 (Drones+$vxQHJN)+4C]
			float num25 = num24 * 0f;
			float num26 = num25 + num23;
			if (num26 > 0f)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num27 = reach;
				// not recovered: Unmanaged memory load: [A1DF8C]
				float num28;
				float num29;
				float num30;
				if (num27 > 0f)
				{
					num28 = num10 / reach;
					num29 = (float)obj11 / reach;
					num30 = num11 / reach;
				}
				else
				{
					object obj15 = obj13;
					// not recovered: Unmanaged memory load: [v598 @ X8_v32+98]
					object obj16 = 0;
					num28 = (float)obj16;
					// not recovered: Unmanaged memory load: [v599 @ X8_v33+4]
					num29 = 0f;
					// not recovered: Unmanaged memory load: [v599 @ X8_v33+8]
					num30 = 0f;
				}
				float num31 = num28 * num28;
				float num32 = num29 * num29;
				// not recovered: Unmanaged memory load: [3CD4860]
				object obj17 = 0;
				object obj18 = obj17;
				float num33 = num31 + num32;
				float num34 = num30 * num30;
				// not recovered: Unmanaged memory load: [v619 @ X8_v30+98]
				object obj19 = 0;
				float num35 = num34 + num33;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num35) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
				{
					float num36 = num17 * num28;
					float num37 = num18 * num29;
					float num38 = num19 * num30;
					float num39 = num36 + num37;
					float num40 = num38 + num39;
					float num41 = num40 / num35;
					float num42 = num28 * num41;
					float num43 = num29 * num41;
					float num44 = num30 * num41;
					num17 -= num42;
					num18 -= num43;
					num19 -= num44;
				}
				obj12._0024SkeXRG = (Vector3)num17;
				obj12 = _0024qrMAwO;
			}
		}
		object obj20 = obj13;
		// not recovered: Unmanaged memory load: [v497 @ X8_v8+98]
		object obj21 = 0;
		object obj22 = obj21;
		// not recovered: Unmanaged memory load: [v499 @ X8_v9+8]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v120 @ X23_v4 (Drones+$vxQHJN)+4C]
		float num45 = 0f * _2;
		object obj24 = obj12._0024SkeXRG * obj9;
		float num46 = num45 * num45;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		int _3;
		if (num46 > 0f)
		{
			_0024vxQHJN obj25 = _0024qrMAwO;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num47 = num45 / num46;
			object obj26 = obj24;
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 vector2 = (Vector3)(obj26 / 0);
			float num48 = num46;
			// not recovered: Unmanaged memory load: [A1DE4C]
			float maxDistance = num48 + 0f;
			QueryTriggerInteraction queryTriggerInteraction;
			if (Physics.SphereCast(obj25._0024ECpsTR, radius, vector2, out var hitInfo, maxDistance, 1, QueryTriggerInteraction.Ignore))
			{
				Collider collider = hitInfo.collider;
				bool flag3 = _0024DzaKYe(collider);
				_0024vxQHJN obj27 = _0024qrMAwO;
				object obj30 = default;
				object obj37 = default;
				if (flag3)
				{
					bool flag4 = obj27 == null;
					object obj28 = !flag4;
					if (obj28 == null)
					{
						throw new NullReferenceException();
					}
				}
				else
				{
					object obj29 = obj27._0024SkeXRG * obj30;
					// not recovered: Unmanaged memory load: [v287 @ X8_v20 (Drones+$vxQHJN)+48]
					object obj31 = (nint)0 * (nint)0;
					object obj32 = obj29 + obj31;
					object obj34 = default;
					object obj33 = obj34 + obj32;
					object obj35 = 0 - obj33;
					float num49 = crashSpeed;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num49) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj35))
					{
						// not recovered: Unmanaged memory load: [A1D968]
						object obj36 = obj37 + 0;
						if ((nint)obj36 < 0)
						{
							obj36 = 0;
						}
						object obj38 = vector2 * obj9;
						float num50 = num47 * (float)obj36;
						Vector3 vector3 = obj27._0024ECpsTR + obj38;
						// not recovered: Unmanaged memory load: [v287 @ X8_v20 (Drones+$vxQHJN)+40]
						float num51 = 0f + num50;
						obj27._0024ECpsTR = vector3;
						Collider collider2 = hitInfo.collider;
						int num52 = Vehicles._0024BcaPPG(collider2);
						queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
						_3 = num52;
						goto IL_0a8a;
					}
				}
				// not recovered: Unmanaged memory load: [3CD4860]
				object obj39 = 0;
				object obj40 = obj30 * obj30;
				object obj42 = default;
				object obj41 = obj42 * obj42;
				object obj43 = obj39;
				// not recovered: Unmanaged memory load: [v764 @ X9_v12+98]
				object obj44 = 0;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				object obj45 = obj41 + obj40;
				Vector3 vector4 = obj27._0024SkeXRG;
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj45) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44);
				// not recovered: Unmanaged memory load: [v287 @ X8_v20 (Drones+$vxQHJN)+4C]
				object obj46 = 0;
				object obj52 = default;
				if (!flag5)
				{
					object obj47 = obj27._0024SkeXRG * obj30;
					// not recovered: Unmanaged memory load: [v287 @ X8_v20 (Drones+$vxQHJN)+4C]
					object obj48 = 0 * obj42;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					object obj49 = obj48 + obj47;
					object obj50 = obj49 / obj45;
					object obj51 = obj30 * obj52;
					object obj53 = obj42 * obj50;
					vector4 -= obj51;
					obj46 -= obj53;
				}
				obj27._0024SkeXRG = vector4;
				// not recovered: Unmanaged memory load: [A1DAD4]
				object obj54 = obj37 + 0;
				if ((nint)obj54 < 0)
				{
					obj54 = 0;
				}
				obj24 = vector2 * obj52;
				num45 = num47 * (float)obj54;
				if (flag3)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					obj22 = obj30 * obj46;
					// not recovered: Unmanaged memory load: [A1DE4C]
					obj23 = obj42 * 0;
					queryTriggerInteraction = QueryTriggerInteraction.Ignore;
					goto IL_0991;
				}
			}
			queryTriggerInteraction = QueryTriggerInteraction.Ignore;
		}
		goto IL_0991;
		IL_0a8a:
		_0024JagUXk(_3);
		return;
		IL_0991:
		_0024vxQHJN obj55 = _0024qrMAwO;
		object obj56 = obj24 + obj22;
		float num53 = num45 + (float)obj23;
		Vector3 vector5 = obj56 + obj55._0024ECpsTR;
		float num54 = num53;
		// not recovered: Unmanaged memory load: [v290 @ X8_v14 (Drones+$vxQHJN)+40]
		float num55 = num54 + 0f;
		obj55._0024ECpsTR = vector5;
		_0024vxQHJN obj57 = _0024qrMAwO;
		if (_0024JwFlQA(obj55._0024ECpsTR, obj57._0024ECpsTR, out var _4))
		{
			_3 = _4;
			goto IL_0a8a;
		}
	}

	[Token(Token = "0x6000C0F")]
	[Address(RVA = "0x199855C", Offset = "0x199455C", Length = "0xE8")]
	private static bool _0024DzaKYe(Collider _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD6078]
			object obj = 0;
			nint num = (nint)_1;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v41 @ X9_v3 (Il2CppClass<UnityEngine.Collider>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v7+128]
			bool flag = num2 < 0;
			object obj3 = !flag;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v41 @ X9_v3 (Il2CppClass<UnityEngine.Collider>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v42 @ X8_v7+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v93 @ X9_v5-8]
				if (0 == (nint)obj2)
				{
					string text = _1.name;
					if (text != null)
					{
						// not recovered: Unmanaged memory load: [3CD6088]
						object value = 0;
						if (text.StartsWith((string)value))
						{
							return true;
						}
						string text2 = _1.name;
						// not recovered: Unmanaged memory load: [3CD6080]
						object obj6 = 0;
						return text2 == (string)obj6;
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
			}
		}
		return false;
	}

	[Token(Token = "0x6000C10")]
	[Address(RVA = "0x1998EA4", Offset = "0x1994EA4", Length = "0xC4")]
	private static bool _0024KLnDxQ(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		object obj = _2 - _1;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		float num = _4 - (float)obj7;
		object obj8 = _3 - _1;
		object obj10 = default;
		object obj9 = obj10 - obj4;
		object obj11 = obj * obj8;
		object obj12 = obj2 * obj9;
		object obj13 = obj11 + obj12;
		float num2 = (float)obj5 * num;
		float num3 = num2 + (float)obj13;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		float num4 = num3 / num2;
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
		double num6 = (double)obj * num5;
		double num7 = (double)obj2 * num5;
		double num8 = (double)obj5 * num5;
		double num9 = (double)_1 + num6;
		double num10 = (double)obj4 + num7;
		double num11 = (double)obj7 + num8;
		double num12 = num9 - (double)_3;
		double num13 = num10 - (double)obj10;
		double num14 = num11 - (double)_4;
		double num15 = num12 * num12;
		double num16 = num13 * num13;
		double num17 = num15 + num16;
		double num18 = num14 * num14;
		double num19 = num18 + num17;
		object obj15 = default;
		object obj14 = obj15 * obj15;
		double num20 = num19 - (double)obj14;
		return num20 < 0.0;
	}

	[Token(Token = "0x6000C11")]
	[Address(RVA = "0x199880C", Offset = "0x199480C", Length = "0x698")]
	private unsafe bool _0024JwFlQA(Vector3 _1, Vector3 _2, out int _3)
	{
		// not recovered: Unmanaged memory load: [3CD5520]
		bool flag = false;
		_3.m_value = -1;
		bool value = ((bool*)(flag ? 1 : 0))->m_value;
		// not recovered: Unmanaged memory load: [v83 @ X0_v3 (System.Boolean)+98]
		object obj = 0;
		bool flag2 = obj == null;
		object obj3 = default;
		object obj2 = obj3;
		object obj5 = default;
		object obj4 = obj5;
		object obj7 = default;
		object obj6 = obj7;
		object obj9 = default;
		object obj8 = obj9;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		Vector3 vector3 = _1;
		ref int reference = ref _3;
		UnityEngine.Object obj14 = default;
		object obj19 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj10 = 0;
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)obj).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj11 = 0;
			object obj12 = 0;
			List<System.__Canon>.Enumerator enumerator2 = enumerator3;
			UnityEngine.Object obj13 = obj14;
			List<System.__Canon>.Enumerator enumerator4 = default;
			while (true)
			{
				bool flag3 = enumerator4.MoveNext();
				object obj18;
				if (flag3)
				{
					bool flag4 = obj12 == null;
					object obj15 = !flag4;
					if (obj15 == null)
					{
						object obj16 = obj10;
						// not recovered: Unmanaged memory load: [v413 @ X0_v106+DC]
						obj13 = (UnityEngine.Object)0;
						obj12 = 1;
					}
					if (!obj14)
					{
						continue;
					}
					if ((object)obj14 != null)
					{
						GorillaBodyRig gorillaBodyRig = ((TestDummy)obj14)._0024TuhcKq;
						if (!gorillaBodyRig)
						{
							continue;
						}
						Transform transform = ((Component)obj14).transform;
						bool flag5 = (object)transform == null;
						reference = ref *(int*)null;
						if (!flag5)
						{
							Vector3 position = transform.position;
							object obj17 = obj11;
							// not recovered: Unmanaged memory load: [v1075 @ X8_v59+98]
							obj13 = (UnityEngine.Object)0;
							// not recovered: Unmanaged memory load: [v577 @ stack_-B0_v2 (UnityEngine.Object)+2C]
							double num = 0.0 + -0.25;
							// not recovered: Unmanaged memory load: [v279 @ X8_v58 (UnityEngine.Object)+18]
							double num2 = 0.0 * num;
							// not recovered: Unmanaged memory load: [v279 @ X8_v58 (UnityEngine.Object)+20]
							double num3 = 0.0 * num;
							double num4 = (double)enumerator2 + num2;
							double num5 = (double)obj3 + num3;
							bool flag6 = _0024KLnDxQ(_1, vector2, (Vector3)num4, (float)num5);
							bool flag7 = !flag6;
							enumerator2 = (List<System.__Canon>.Enumerator)_1;
							if (flag7)
							{
								continue;
							}
							obj2 = obj3;
							obj4 = obj5;
							obj6 = obj7;
							obj8 = obj9;
							vector = vector2;
							vector3 = _1;
							obj18 = 4;
							goto IL_0e25;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
						reference = ref *(int*)null;
					}
					NullReferenceException ex2 = new NullReferenceException();
					obj2 = obj3;
					obj4 = obj5;
					obj6 = obj7;
					obj8 = obj9;
					vector = vector2;
					obj14 = null;
					obj19 = 0;
					enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator4);
					NullReferenceException ex3 = new NullReferenceException();
					NullReferenceException ex4 = new NullReferenceException();
					vector3 = (Vector3)enumerator2;
					NullReferenceException ex5 = new NullReferenceException();
					flag = flag3;
					break;
				}
				obj2 = obj3;
				obj4 = obj5;
				obj6 = obj7;
				obj8 = obj9;
				vector = vector2;
				vector3 = (Vector3)enumerator2;
				obj18 = 5;
				goto IL_0e25;
				IL_0e25:
				// not recovered: Method not found @277284C
				reference = ref *(int*)null;
				enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator4);
				object obj20 = (object)(&enumerator4);
				goto IL_0d65;
			}
		}
		NullReferenceException ex6 = new NullReferenceException();
		NullReferenceException ex7;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = (UnityEngine.Object)1;
		}
		else
		{
			bool flag8 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
			ex7 = ex6;
			if (flag8)
			{
				goto IL_1085;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj21 = default;
			obj19 = obj21;
		}
		object obj22 = 0;
		object obj23 = enumerator3;
		if (enumerator3 != (List<System.__Canon>.Enumerator)(object)0)
		{
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v695 @ X8_v11+126]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [v695 @ X8_v11+126]
			if ((nint)0 == 0)
			{
				goto IL_0cbd;
			}
			// not recovered: Unmanaged memory load: [v695 @ X8_v11+90]
			object obj27 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v969 @ X10_v10-8]
				if (0 == (nint)obj25)
				{
					break;
				}
				obj26--;
				obj27 += 16;
				if ((nint)obj26 != 1)
				{
					continue;
				}
				goto IL_0cbd;
			}
			object obj28 = obj24 + obj27;
			object obj29 = obj28 + 304;
			goto IL_10b8;
		}
		goto IL_117c;
		IL_117c:
		bool flag9 = obj19 == null;
		object obj30 = !flag9;
		if (obj30 == null)
		{
			bool flag10 = (object)obj14 == null;
			object obj31 = !flag10;
			object obj20 = obj19;
			if (obj31 == null)
			{
				object obj32 = obj22 & 1;
				bool flag11 = obj32 == null;
				object obj33 = !flag11;
				if (obj33 == null)
				{
					flag = false;
				}
				return flag;
			}
			goto IL_0d65;
		}
		goto IL_0d74;
		IL_1085:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_10b8:
		// not recovered: Unmanaged memory load: [v1057 @ X0_v14+8]
		reference = ref *(int*)null;
		// not recovered: Indirect call: [v1057 @ X0_v14] (should have been resolved before IL gen)
		goto IL_117c;
		IL_0d74:
		OutOfMemoryException ex8 = new OutOfMemoryException();
		ex7 = (NullReferenceException)(object)ex8;
		goto IL_1085;
		IL_0d65:
		// not recovered: Method not found @186C100
		goto IL_0d74;
		IL_0cbd:
		// not recovered: Method not found @186D9C8
		nint num6 = unchecked((nint)null);
		goto IL_10b8;
	}

	[Token(Token = "0x6000C12")]
	[Address(RVA = "0x1998F68", Offset = "0x1994F68", Length = "0x114")]
	private static bool _0024iNGopb(RemotePlayer _1)
	{
		bool result;
		if ((bool)_1)
		{
			if ((object)_1 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			result = _1._0024wvutya;
			if (~(_1._0024wvutya ? 1u : 0u) != 0)
			{
				goto IL_0197;
			}
			if ((bool)_1.head)
			{
				int num = (int)(_1._0024JArvWr & 0x80000000L);
				bool flag = num == 0;
				object obj = !flag;
				if (obj == null)
				{
					bool flag2 = WarNet._0024GBSkKC(_1.Id);
					bool flag3 = !flag2;
					object obj2 = !flag3;
					if (obj2 == null && !Teams._0024pbHbyH(_1.Id))
					{
						bool flag4 = Teams._0024sHvKvU(_1);
						result = (byte)((flag4 ? 1u : 0u) ^ 1u) != 0;
						goto IL_0197;
					}
				}
			}
		}
		result = false;
		goto IL_0197;
		IL_0197:
		return result;
	}

	[Token(Token = "0x6000C13")]
	[Address(RVA = "0x1997690", Offset = "0x1993690", Length = "0x5B8")]
	private unsafe void _0024DaTuBy()
	{
		float time = Time.time;
		if (time < _0024oSIviq)
		{
			return;
		}
		float time2 = Time.time;
		List<Transform> list = _0024AdYpAH;
		float num = time2;
		// not recovered: Unmanaged memory load: [A1D9F8]
		float num2 = num + 0f;
		_0024oSIviq = num2;
		bool flag = _0024AdYpAH == null;
		object obj = 0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		bool flag2;
		object obj6;
		UnityEngine.Object obj8 = default;
		UnityEngine.Object obj9;
		object obj10 = default;
		UnityEngine.Object obj11;
		object obj13;
		object obj5;
		List<System.__Canon>.Enumerator enumerator3 = default;
		int num3 = default;
		nint num4 = default;
		if (!flag)
		{
			num3 = list._size;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			flag2 = list._size < 1;
			if (!flag2)
			{
				Array.Clear(list._items, 0, list._size);
				num4 = unchecked((nint)null);
			}
			// not recovered: Unmanaged memory load: [3CD5520]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v341 @ X0_v91+98]
			object obj4 = 0;
			bool flag3 = obj4 == null;
			obj = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag3)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)obj4).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD47C0]
				obj5 = 0;
				obj6 = 0;
				while (enumerator.MoveNext())
				{
					bool flag4 = obj6 == null;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						obj6 = 1;
					}
					if (!obj8)
					{
						continue;
					}
					bool flag5 = (object)obj8 == null;
					obj = 0;
					obj9 = null;
					enumerator = enumerator3;
					obj10 = 0;
					enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
					num4 = unchecked((nint)null);
					num2 = (nint)(&enumerator);
					if (flag5)
					{
						goto IL_0915;
					}
					GorillaBodyRig gorillaBodyRig = ((TestDummy)obj8)._0024TuhcKq;
					if (!gorillaBodyRig)
					{
						continue;
					}
					GorillaBodyRig gorillaBodyRig2 = ((TestDummy)obj8)._0024TuhcKq;
					bool flag6 = (object)gorillaBodyRig2 == null;
					obj = 0;
					obj9 = null;
					enumerator = (List<System.__Canon>.Enumerator)(&enumerator);
					obj10 = 0;
					enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
					num4 = unchecked((nint)null);
					num2 = (nint)(&enumerator);
					if (flag6)
					{
						goto IL_0931;
					}
					if (!gorillaBodyRig2.head)
					{
						continue;
					}
					GorillaBodyRig gorillaBodyRig3 = ((TestDummy)obj8)._0024TuhcKq;
					bool flag7 = (object)gorillaBodyRig3 == null;
					obj = 0;
					obj9 = null;
					enumerator = (List<System.__Canon>.Enumerator)(&enumerator);
					obj10 = 0;
					enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
					num4 = unchecked((nint)null);
					num2 = (nint)(&enumerator);
					if (!flag7)
					{
						_0024KMLQpC(gorillaBodyRig3.head);
						continue;
					}
					goto IL_094d;
				}
				// not recovered: Method not found @277284C
				obj = 0;
				obj11 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
				num4 = unchecked((nint)null);
				num2 = (nint)(&enumerator);
				object obj12 = (object)(&enumerator);
				obj13 = 5;
				goto IL_0f21;
			}
		}
		goto IL_0963;
		IL_0963:
		NullReferenceException ex = new NullReferenceException();
		flag2 = num4 != 2;
		object obj14;
		NullReferenceException ex2;
		if (!flag2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = (UnityEngine.Object)1;
			obj14 = obj10;
		}
		else
		{
			flag2 = num4 != 1;
			ex2 = ex;
			if (flag2)
			{
				goto IL_0f12;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj10 = obj15;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj14 == null;
		object obj16 = !flag8;
		if (obj16 == null)
		{
			obj11 = obj8;
			obj6 = 0;
			num4 = unchecked((nint)null);
			object obj12 = enumerator3;
			obj13 = 0;
			goto IL_0f21;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		num4 = unchecked((nint)null);
		ex2 = (NullReferenceException)(object)ex3;
		goto IL_0f12;
		IL_0ce6:
		// not recovered: Unmanaged memory load: [v848 @ X0_v20+8]
		Transform transform = (Transform)0;
		// not recovered: Indirect call: [v848 @ X0_v20] (should have been resolved before IL gen)
		object obj17 = default;
		if (obj17 == null)
		{
			goto IL_08e1;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj18 = 0;
		object obj20 = default;
		object obj19 = obj20;
		object obj22;
		object obj21 = obj22;
		int num5 = num3;
		object obj23 = obj17;
		object obj31 = default;
		RemotePlayer remotePlayer = default;
		while (true)
		{
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v881 @ X8_v21+126]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v881 @ X8_v21+126]
			if ((nint)0 == 0)
			{
				goto IL_0662;
			}
			// not recovered: Unmanaged memory load: [v881 @ X8_v21+90]
			object obj26 = (nint)0 + (nint)8;
			bool flag9 = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v915 @ X10_v29-8]
				obj19 = 0;
				// not recovered: Unmanaged memory load: [v915 @ X10_v29-8]
				object obj27 = 0 - obj5;
				// not recovered: Unmanaged memory load: [v915 @ X10_v29-8]
				if (0 == (nint)obj5)
				{
					break;
				}
				obj25--;
				obj27 = obj25 - 1;
				bool flag10 = obj27 == null;
				obj21 = obj26 + 16;
				flag2 = (nint)obj25 != 1;
				obj26 = obj21;
				flag9 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_0662;
			}
			object obj28 = obj24 + obj26;
			object obj29 = obj28 + 304;
			obj21 = obj26;
			flag2 = flag9;
			goto IL_0d6d;
			IL_0d6d:
			// not recovered: Unmanaged memory load: [v939 @ X0_v26+8]
			num4 = 0;
			// not recovered: Indirect call: [v939 @ X0_v26] (should have been resolved before IL gen)
			object obj30 = obj31 & 1;
			if (obj30 == null)
			{
				break;
			}
			bool flag11 = obj17 == null;
			obj20 = obj19;
			obj = obj17;
			obj22 = obj21;
			obj9 = null;
			obj10 = 0;
			enumerator3 = (List<System.__Canon>.Enumerator)(&obj);
			num3 = num5;
			if (flag11)
			{
				goto IL_0923;
			}
			object obj32 = obj17;
			// not recovered: Unmanaged memory load: [v946 @ X8_v31+126]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [v946 @ X8_v31+126]
			if ((nint)0 == 0)
			{
				goto IL_07cd;
			}
			// not recovered: Unmanaged memory load: [v946 @ X8_v31+90]
			object obj34 = (nint)0 + (nint)8;
			bool flag12 = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1035 @ X10_v24-8]
				obj19 = 0;
				// not recovered: Unmanaged memory load: [v1035 @ X10_v24-8]
				object obj27 = 0 - obj18;
				// not recovered: Unmanaged memory load: [v1035 @ X10_v24-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj33--;
				obj27 = obj33 - 1;
				bool flag10 = obj27 == null;
				obj21 = obj34 + 16;
				flag2 = (nint)obj33 != 1;
				obj34 = obj21;
				flag12 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_07cd;
			}
			object obj35 = obj32 + obj34;
			object obj36 = obj35 + 304;
			obj21 = obj34;
			flag2 = flag12;
			goto IL_0e02;
			IL_0e02:
			// not recovered: Unmanaged memory load: [v1080 @ X0_v37+8]
			transform = (Transform)0;
			// not recovered: Indirect call: [v1080 @ X0_v37] (should have been resolved before IL gen)
			if (_0024iNGopb(remotePlayer))
			{
				bool flag13 = (object)remotePlayer == null;
				obj20 = obj19;
				obj = obj17;
				obj22 = obj21;
				obj9 = null;
				obj10 = 0;
				enumerator3 = (List<System.__Canon>.Enumerator)(&obj);
				// not recovered: Unmanaged memory load: [v1080 @ X0_v37+8]
				num4 = 0;
				num3 = num5;
				if (flag13)
				{
					goto IL_093f;
				}
				transform = remotePlayer.head;
				_0024KMLQpC(remotePlayer.head);
			}
			bool flag14 = obj17 == null;
			object obj37 = !flag14;
			obj20 = obj19;
			obj22 = obj21;
			num3 = num5;
			obj23 = obj17;
			if (obj37 != null)
			{
				continue;
			}
			goto IL_08e1;
			IL_07cd:
			// not recovered: Method not found @186D9C8
			num5 = 0;
			goto IL_0e02;
			IL_0662:
			// not recovered: Method not found @186D9C8
			num5 = 0;
			goto IL_0d6d;
		}
		object obj38 = (object)(&obj);
		object obj39 = obj38;
		if (obj38 == null)
		{
			goto IL_0eba;
		}
		object obj40 = obj39;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj41 = 0;
		// not recovered: Unmanaged memory load: [v951 @ X8_v27+126]
		object obj42 = 0;
		// not recovered: Unmanaged memory load: [v951 @ X8_v27+126]
		if ((nint)0 == 0)
		{
			goto IL_0a42;
		}
		// not recovered: Unmanaged memory load: [v951 @ X8_v27+90]
		object obj43 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1056 @ X10_v18-8]
			if (0 == (nint)obj41)
			{
				break;
			}
			obj42--;
			obj43 += 16;
			if ((nint)obj42 != 1)
			{
				continue;
			}
			goto IL_0a42;
		}
		object obj44 = obj40 + obj43;
		object obj45 = obj44 + 304;
		goto IL_0ef3;
		IL_0f21:
		bool flag15 = (object)obj11 == null;
		object obj46 = !flag15;
		if (obj46 == null)
		{
			object obj27 = obj13 - 5;
			if ((nint)obj13 != 5)
			{
				bool flag16 = obj13 == null;
				object obj47 = !flag16;
				if (obj47 != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj48 = 0;
			object obj49 = obj48;
			// not recovered: Unmanaged memory load: [v754 @ X0_v16+98]
			object obj50 = 0;
			UnityEngine.Object obj51 = (UnityEngine.Object)obj50;
			bool flag17 = obj6 == null;
			object obj52 = !flag17;
			if (obj52 == null)
			{
			}
			if (!(UnityEngine.Object)obj50)
			{
				return;
			}
			bool flag18 = obj50 == null;
			obj8 = obj11;
			num4 = unchecked((nint)null);
			if (!flag18)
			{
				// not recovered: Unmanaged memory load: [v163 @ X20_v10 (UnityEngine.Object)+50]
				object obj53 = 0;
				// not recovered: Unmanaged memory load: [v163 @ X20_v10 (UnityEngine.Object)+50]
				bool flag19 = (nint)0 == 0;
				obj8 = obj11;
				num4 = unchecked((nint)null);
				if (!flag19)
				{
					object obj54 = obj53;
					// not recovered: Unmanaged memory load: [3CD5130]
					obj22 = 0;
					// not recovered: Unmanaged memory load: [v776 @ X8_v15+126]
					object obj55 = 0;
					// not recovered: Unmanaged memory load: [v776 @ X8_v15+126]
					if ((nint)0 == 0)
					{
						goto IL_0542;
					}
					// not recovered: Unmanaged memory load: [v776 @ X8_v15+90]
					object obj56 = (nint)0 + (nint)8;
					bool flag20 = flag2;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v811 @ X10_v34-8]
						obj20 = 0;
						// not recovered: Unmanaged memory load: [v811 @ X10_v34-8]
						obj27 = 0 - obj22;
						// not recovered: Unmanaged memory load: [v811 @ X10_v34-8]
						if (0 == (nint)obj22)
						{
							break;
						}
						obj55--;
						obj27 = obj55 - 1;
						bool flag10 = obj27 == null;
						obj22 = obj56 + 16;
						flag2 = (nint)obj55 != 1;
						obj56 = obj22;
						flag20 = flag2;
						if (flag2)
						{
							continue;
						}
						goto IL_0542;
					}
					object obj57 = obj54 + obj56;
					object obj58 = obj57 + 304;
					obj22 = obj56;
					flag2 = flag20;
					goto IL_0ce6;
				}
			}
			goto IL_0963;
		}
		// not recovered: Method not found @186C100
		goto IL_0aa8;
		IL_0542:
		// not recovered: Method not found @186D9C8
		num3 = 0;
		goto IL_0ce6;
		IL_0aa8:
		OutOfMemoryException ex4 = new OutOfMemoryException();
		// not recovered: Method not found @15D4AE8
		ex2 = (NullReferenceException)(object)ex4;
		goto IL_0bb4;
		IL_0923:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0931;
		IL_0f12:
		// not recovered: Method not found @15D4A5C
		goto IL_0bb4;
		IL_0eba:
		enumerator3 = (List<System.__Canon>.Enumerator)(&obj);
		num3 = num5;
		goto IL_0aa8;
		IL_0ef3:
		// not recovered: Unmanaged memory load: [v1088 @ X0_v31+8]
		num4 = 0;
		// not recovered: Indirect call: [v1088 @ X0_v31] (should have been resolved before IL gen)
		goto IL_0eba;
		IL_0a42:
		// not recovered: Method not found @186D9C8
		num5 = 0;
		goto IL_0ef3;
		IL_0915:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0923;
		IL_093f:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_094d;
		IL_0bb4:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0931:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_093f;
		IL_08e1:
		NullReferenceException ex9 = new NullReferenceException();
		obj = obj17;
		obj9 = null;
		obj10 = 0;
		enumerator3 = (List<System.__Canon>.Enumerator)(&obj);
		num4 = (nint)transform;
		goto IL_0915;
		IL_094d:
		NullReferenceException ex10 = new NullReferenceException();
		obj8 = obj9;
		goto IL_0963;
	}

	[Token(Token = "0x6000C14")]
	[Address(RVA = "0x199907C", Offset = "0x199507C", Length = "0x21C")]
	private void _0024KMLQpC(Transform _1)
	{
		if ((object)_1 != null)
		{
			Vector3 position = _1.position;
			_0024vxQHJN obj = _0024qrMAwO;
			if (_0024qrMAwO != null)
			{
				// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+40]
				object obj3 = default;
				object obj2 = obj3 - 0;
				object obj5 = default;
				object obj4 = obj5 - obj._0024ECpsTR;
				// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+3C]
				object obj7 = default;
				object obj6 = obj7 - 0;
				object obj8 = obj4 * obj4;
				object obj9 = obj6 * obj6;
				object obj10 = obj8 + obj9;
				object obj11 = obj2 * obj2;
				Vector3 vector = (Vector3)(obj10 + obj11);
				float num = sight * sight;
				if (vector > (object)num)
				{
					return;
				}
				Vector3 position2 = _1.position;
				bool flag = Physics.Linecast(obj._0024ECpsTR, vector, 1, QueryTriggerInteraction.Ignore);
				bool flag2 = !flag;
				object obj12 = 0;
				float num2 = sight;
				float num3 = num;
				Vector3 vector2 = vector;
				// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+3C]
				object obj13 = 0;
				Vector3 vector3 = obj._0024ECpsTR;
				// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+40]
				object obj14 = 0;
				if (!flag2)
				{
					_0024vxQHJN obj15 = _0024qrMAwO;
					if (_0024qrMAwO == null)
					{
						goto IL_0441;
					}
					Vector3 position3 = _1.position;
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj16 = 0;
					object obj17 = obj16;
					// not recovered: Unmanaged memory load: [v339 @ X8_v15+98]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v235 @ X8_v16+2C]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [A1DF18]
					object obj19 = num4 * 0;
					// not recovered: Unmanaged memory load: [v235 @ X8_v16+24]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [A1DF18]
					object obj20 = num5 * 0;
					// not recovered: Unmanaged memory load: [v235 @ X8_v16+28]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [A1DF18]
					object obj21 = num6 * 0;
					vector2 = obj._0024ECpsTR + obj20;
					// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+3C]
					num3 = 0f + (float)obj21;
					// not recovered: Unmanaged memory load: [v140 @ X8_v5 (Drones+$vxQHJN)+40]
					num2 = 0f + (float)obj19;
					bool flag3 = Physics.Linecast(obj15._0024ECpsTR, vector2, 1, QueryTriggerInteraction.Ignore);
					bool flag4 = !flag3;
					object obj22 = !flag4;
					obj12 = 0;
					// not recovered: Unmanaged memory load: [v141 @ X8_v12 (Drones+$vxQHJN)+3C]
					obj13 = 0;
					vector3 = obj15._0024ECpsTR;
					// not recovered: Unmanaged memory load: [v141 @ X8_v12 (Drones+$vxQHJN)+40]
					obj14 = 0;
					if (obj22 != null)
					{
						return;
					}
				}
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024AdYpAH;
				if (_0024AdYpAH != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag5 = list._size < items.Length;
						object obj23 = !flag5;
						if (obj23 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag6 = list._size < items.Length;
							object obj24 = !flag6;
							if (obj24 == null)
							{
								object obj25 = list._items + list._size;
								object obj26 = obj25 + 32;
								obj26 = _1;
								// not recovered: Method not found @1833880
								return;
							}
							goto IL_044f;
						}
						((List<System.__Canon>)(object)_0024AdYpAH).AddWithResize((System.__Canon)(object)_1);
						return;
					}
				}
			}
		}
		goto IL_0441;
		IL_0441:
		NullReferenceException ex = new NullReferenceException();
		goto IL_044f;
		IL_044f:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x1997C48", Offset = "0x1993C48", Length = "0x738")]
	private unsafe void _0024pRHyLd()
	{
		if ((object)_0024fIRNkO != null)
		{
			Transform transform = _0024fIRNkO.transform;
			if ((object)transform != null)
			{
				Quaternion rotation = transform.rotation;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v499 @ X8_v12+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v500 @ X8_v13+3C]
				Quaternion quaternion = default;
				Vector3 vector = quaternion * (Vector3)0;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v620 @ X8_v14+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v284 @ X8_v15+18]
				Vector3 vector2 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v284 @ X8_v15+18]
				Vector3 vector3 = quaternion * (Vector3)0;
				bool flag = _0024AdYpAH == null;
				double num2 = default;
				double num = num2;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [3CD6060]
					object obj6 = 0;
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024AdYpAH).GetEnumerator();
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					List<System.__Canon> list = (List<System.__Canon>)10604544;
					int num3 = 0;
					object obj7 = 0;
					int num4 = 10604544;
					double num6 = default;
					double num5 = num6;
					// not recovered: Unmanaged memory load: [A1DBD0]
					Color color = (Color)0;
					num = 2139095039.0;
					double num7 = num6;
					List<System.__Canon>.Enumerator enumerator2 = default;
					UnityEngine.Object obj9 = default;
					double num11 = default;
					double num15 = default;
					int num32;
					object obj21;
					object obj24 = default;
					while (true)
					{
						List<System.__Canon> list2;
						object obj17;
						object obj18;
						int num9;
						IndexOutOfRangeException ex3;
						int num8;
						if (enumerator2.MoveNext())
						{
							bool flag2 = obj7 == null;
							object obj8 = !flag2;
							if (obj8 == null)
							{
								obj7 = 1;
							}
							if (!obj9)
							{
								continue;
							}
							System.__Canon _Canon = null;
							object obj16;
							while (true)
							{
								list2 = (List<System.__Canon>)(object)_0024lXMXvH;
								if (_0024lXMXvH != null)
								{
									if (list2._size > num3)
									{
										break;
									}
									LineRenderer lineRenderer = _0024PDJidM();
									System.__Canon[] items = list2._items;
									object obj10 = obj6;
									num4 = list2._version + 1;
									list2._version = num4;
									bool flag3 = list2._items == null;
									_Canon = (System.__Canon)(object)lineRenderer;
									if (!flag3)
									{
										num4 = list2._size;
										bool flag4 = list2._size < items.Length;
										object obj11 = !flag4;
										if (obj11 == null)
										{
											int size = list2._size + 1;
											list2._size = size;
											bool flag5 = list2._size < items.Length;
											object obj12 = !flag5;
											_Canon = (System.__Canon)(object)lineRenderer;
											if (obj12 == null)
											{
												object obj13 = list2._items + list2._size;
												object obj14 = obj13 + 32;
												obj14 = lineRenderer;
												// not recovered: Method not found @1833880
												_Canon = (System.__Canon)(object)lineRenderer;
												continue;
											}
											goto IL_098f;
										}
										// not recovered: Unmanaged memory load: [v945 @ X9_v19+38]
										object obj15 = 0;
										// not recovered: Unmanaged memory load: [v955 @ X8_v52+58]
										obj16 = 0;
										list2.AddWithResize((System.__Canon)(object)lineRenderer);
										_Canon = (System.__Canon)(object)lineRenderer;
										continue;
									}
								}
								else
								{
									NullReferenceException ex = new NullReferenceException();
								}
								NullReferenceException ex2 = new NullReferenceException();
								goto IL_098f;
								IL_098f:
								ex3 = new IndexOutOfRangeException();
								list = list2;
								obj17 = 0;
								obj18 = 0;
								num8 = (int)_Canon;
								goto IL_09bf;
							}
							num9 = num3 + 1;
							System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024lXMXvH)[num3];
							bool flag6 = (object)obj9 == null;
							obj16 = 0;
							obj17 = 0;
							obj18 = 0;
							num8 = num3;
							if (flag6)
							{
								goto IL_09de;
							}
							Vector3 position = ((Transform)obj9).position;
							bool flag7 = _0024qrMAwO == null;
							double num10 = num11;
							obj16 = 0;
							list2 = list;
							obj17 = 0;
							obj18 = 0;
							num8 = 0;
							if (!flag7)
							{
								object obj19 = obj;
								// not recovered: Unmanaged memory load: [3F8F298]
								num4 = 0;
								// not recovered: Unmanaged memory load: [v1160 @ X9_v17+98]
								object obj20 = 0;
								// not recovered: Unmanaged memory load: [v762 @ X9_v18+24]
								num7 = 0.0;
								// not recovered: Unmanaged memory load: [v762 @ X9_v18+24]
								double num12 = 0.0 * num11;
								double num13 = (double)color + num12;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								double num14 = num15;
								// not recovered: Unmanaged memory load: [A1DF98]
								double num16 = num14 * 0.0;
								double num17 = num15;
								// not recovered: Unmanaged memory load: [A1DE1C]
								double num18 = num17 * 0.0;
								if (!(num < num15))
								{
									num = num15;
								}
								// not recovered: Unmanaged memory load: [A1DD94]
								if (num16 < 0.0)
								{
									// not recovered: Unmanaged memory load: [A1DD94]
									num10 = 0.0;
								}
								else
								{
									num10 = num16;
								}
								// not recovered: Unmanaged memory load: [A1DBD0]
								bool flag8 = num18 < 0.0;
								// not recovered: Unmanaged memory load: [A1DD94]
								float num19 = 0f;
								// not recovered: Unmanaged memory load: [A1DBD0]
								float num20 = 0f;
								if (!flag8)
								{
									// not recovered: Unmanaged memory load: [A1DD3C]
									num19 = 0f;
									// not recovered: Unmanaged memory load: [A1DD3C]
									bool flag9 = !(num18 > 0.0);
									num20 = (float)num18;
									if (!flag9)
									{
										// not recovered: Unmanaged memory load: [A1DD3C]
										num20 = 0f;
									}
								}
								bool flag10 = _Canon2 == null;
								num15 = num5;
								obj16 = 0;
								list2 = list;
								obj17 = 0;
								obj18 = 0;
								num5 = num19;
								double num21 = num18;
								color = (Color)num20;
								num8 = 0;
								if (!flag10)
								{
									((LineRenderer)(object)_Canon2).widthMultiplier = num20;
									double num22 = num10;
									// not recovered: Unmanaged memory load: [A1D710]
									double num23 = num22 * 0.0;
									num7 = (double)quaternion * num23;
									double num24 = num13 - num7;
									double num25 = (double)quaternion * num10;
									Vector3 position2 = (Vector3)(num24 - num25);
									((LineRenderer)(object)_Canon2).SetPosition(0, position2);
									Vector3 position3 = (Vector3)(num25 + num24);
									((LineRenderer)(object)_Canon2).SetPosition(1, position3);
									double num26 = num13 + num7;
									Vector3 position4 = (Vector3)(num25 + num26);
									((LineRenderer)(object)_Canon2).SetPosition(2, position4);
									Vector3 position5 = (Vector3)(num26 - num25);
									((LineRenderer)(object)_Canon2).SetPosition(3, position5);
									double num27 = (double)num19 / (double)sight;
									bool flag11 = num27 < 0.0;
									double num28 = 0.0;
									if (!flag11)
									{
										bool flag12 = !(num27 > 1.0);
										num28 = num27;
										if (!flag12)
										{
											num28 = 1.0;
										}
									}
									double num29 = num28;
									// not recovered: Unmanaged memory load: [v884 @ X23_v11 (System.Collections.Generic.List`1<System.__Canon>)+BE0]
									double num30 = num29 * 0.0;
									double num31 = num30 + 1.0;
									// not recovered: Unmanaged memory load: [this @ X0 (Drones)+84]
									num15 = 0.0 * num31;
									((LineRenderer)(object)_Canon2).startColor = frameColor;
									((LineRenderer)(object)_Canon2).endColor = frameColor;
									((Renderer)(object)_Canon2).enabled = true;
									obj16 = 0;
									num3 = num9;
									// not recovered: Unmanaged memory load: [this @ X0 (Drones)+80]
									num5 = 0.0;
									// not recovered: Unmanaged memory load: [this @ X0 (Drones)+7C]
									num21 = 0.0;
									color = frameColor;
									vector2 = (Vector3)quaternion;
									continue;
								}
								goto IL_09ec;
							}
							goto IL_09fa;
						}
						// not recovered: Method not found @277284C
						num32 = num3;
						obj17 = 0;
						obj18 = 0;
						num8 = 0;
						ex3 = (IndexOutOfRangeException)(&enumerator2);
						obj21 = 6;
						goto IL_0d97;
						IL_0d97:
						bool flag13 = obj17 == null;
						object obj22 = !flag13;
						if (obj22 == null)
						{
							break;
						}
						goto IL_09bf;
						IL_09bf:
						// not recovered: Method not found @186C100
						list2 = list;
						num9 = num3;
						goto IL_09de;
						IL_09de:
						NullReferenceException ex4 = new NullReferenceException();
						goto IL_09ec;
						IL_0d74:
						// not recovered: Method not found @15D4A5C
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						return;
						IL_09ec:
						NullReferenceException ex5 = new NullReferenceException();
						goto IL_09fa;
						IL_09fa:
						NullReferenceException ex6 = new NullReferenceException();
						object obj23;
						NullReferenceException ex7;
						if (num8 == 2)
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							obj17 = 1;
							obj23 = obj18;
						}
						else
						{
							bool flag14 = num8 != 1;
							ex7 = ex6;
							if (flag14)
							{
								goto IL_0d74;
							}
							// not recovered: Method not found @3AE3D70
							obj23 = obj24;
							// not recovered: Method not found @3AE3D80
							obj18 = obj24;
						}
						// not recovered: Method not found @277284C
						bool flag15 = obj23 == null;
						object obj25 = !flag15;
						if (obj25 == null)
						{
							num32 = num9;
							list = list2;
							num3 = num9;
							num8 = 0;
							ex3 = (IndexOutOfRangeException)(&enumerator2);
							obj21 = 0;
							goto IL_0d97;
						}
						OutOfMemoryException ex8 = new OutOfMemoryException();
						num8 = 0;
						ex7 = (NullReferenceException)(object)ex8;
						goto IL_0d74;
					}
					if ((nint)obj21 != 6)
					{
						bool flag16 = obj21 == null;
						object obj26 = !flag16;
						if (obj26 != null)
						{
							return;
						}
					}
					List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024lXMXvH;
					if (_0024lXMXvH != null)
					{
						object obj27;
						do
						{
							if (num32 < list3._size)
							{
								System.__Canon _Canon3 = list3[num32];
								if (_Canon3 == null)
								{
									break;
								}
								((Renderer)(object)_Canon3).enabled = false;
								list3 = (List<System.__Canon>)(object)_0024lXMXvH;
								num32++;
								bool flag17 = _0024lXMXvH == null;
								obj27 = !flag17;
								continue;
							}
							if (num > 14.0)
							{
								return;
							}
							float time = Time.time;
							if (time < _0024ffiXtA)
							{
								return;
							}
							float time2 = Time.time;
							double num33 = num / 14.0;
							bool flag18 = num33 < 0.0;
							double num34 = 0.0;
							if (!flag18)
							{
								bool flag19 = !(num33 > 1.0);
								num34 = num33;
								if (!flag19)
								{
									num34 = 1.0;
								}
							}
							double num35 = num34;
							// not recovered: Unmanaged memory load: [A1DAD8]
							double num36 = num35 * 0.0;
							double num37 = num36;
							// not recovered: Unmanaged memory load: [A1DFE0]
							double num38 = num37 + 0.0;
							float num39 = time2 + (float)num38;
							_0024ffiXtA = num39;
							// not recovered: Unmanaged memory load: [A1DE44]
							GunHands._0024HuNPDX(0, 0.25f, 0f);
							// not recovered: Unmanaged memory load: [A1DE44]
							GunHands._0024HuNPDX(1, 0.25f, 0f);
							return;
						}
						while (obj27 != null);
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000C16")]
	[Address(RVA = "0x1999298", Offset = "0x1995298", Length = "0x16C")]
	private LineRenderer _0024PDJidM()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6090]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD6098]
					object obj3 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					LineRenderer lineRenderer = default;
					if ((object)lineRenderer != null)
					{
						lineRenderer.positionCount = 4;
						lineRenderer.loop = true;
						lineRenderer.useWorldSpace = true;
						lineRenderer.numCornerVertices = 0;
						lineRenderer.alignment = LineAlignment.View;
						lineRenderer.sharedMaterial = frameMaterial;
						lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
						lineRenderer.receiveShadows = false;
						return lineRenderer;
					}
				}
			}
		}
		return (LineRenderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000C17")]
	[Address(RVA = "0x1998644", Offset = "0x1994644", Length = "0x1C8")]
	private void _0024JagUXk(int _1 = -1)
	{
		_0024vxQHJN obj = _0024qrMAwO;
		_0024UWUIcN();
		_0024tqyxod._0024Irktnf();
		float time = Time.time;
		float num = time;
		// not recovered: Unmanaged memory load: [A1DF18]
		float num2 = num + 0f;
		_0024qIXNks = num2;
		_0024tdGbxF();
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v148 @ X8_v8+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4)
		{
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v190 @ X8_v17+98]
			object obj6 = 0;
			string _2 = _0024iSIomO();
			((Grenades)obj6)._0024vzitZb(obj._0024ECpsTR, _2, 1f, _1);
		}
		// not recovered: Unmanaged memory load: [A1D960]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1DAC0]
		GunHands._0024HuNPDX(0, num3, 0f);
		// not recovered: Unmanaged memory load: [A1D960]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [A1DAC0]
		GunHands._0024HuNPDX(1, num4, 0f);
		_0024SeNvVP(1, obj._0024ECpsTR, _1);
	}

	[Token(Token = "0x6000C18")]
	[Address(RVA = "0x1996CAC", Offset = "0x1992CAC", Length = "0x64")]
	private void _0024iJIUzs()
	{
		_0024vxQHJN obj = _0024qrMAwO;
		_0024UWUIcN();
		_0024tqyxod._0024sZunbj();
		_0024tdGbxF();
		_0024SeNvVP(3, obj._0024ECpsTR, -1);
	}

	[Token(Token = "0x6000C19")]
	[Address(RVA = "0x1999404", Offset = "0x1995404", Length = "0x50")]
	private void _0024tdGbxF()
	{
		float time = Time.time;
		bool flag = TrainingGrounds._0024TuhcKq;
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 96;
		}
		else
		{
			object obj3 = 92;
		}
		float num = time;
		// not recovered: Unmanaged memory load: [this @ X0 (Drones)+v40 @ X8_v2]
		float num2 = num + 0f;
		_0024DVDwFC = num2;
	}

	[Token(Token = "0x6000C1A")]
	[Address(RVA = "0x19952A4", Offset = "0x19912A4", Length = "0x224")]
	private unsafe void _0024UWUIcN()
	{
		object obj = this + 184;
		obj = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v42 @ X20_v3+38]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		int num = 0;
		UnityEngine.Object obj2;
		UnityEngine.Object obj3 = default;
		List<System.__Canon>.Enumerator enumerator;
		if (!flag2)
		{
			bool flag3 = (object)_0024CVkeJJ == null;
			obj2 = obj3;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num = 0;
			if (flag3)
			{
				goto IL_0378;
			}
			_0024CVkeJJ.Stop();
			num = 0;
		}
		List<Transform> list = _0024AdYpAH;
		bool flag4 = _0024AdYpAH == null;
		obj2 = obj3;
		enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		object obj5;
		NullReferenceException ex2;
		List<System.__Canon>.Enumerator enumerator4;
		if (!flag4)
		{
			int size = list._size;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				num = 0;
			}
			bool flag5 = _0024lXMXvH == null;
			obj2 = obj3;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag5)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024lXMXvH).GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (!obj3)
					{
						continue;
					}
					if ((object)obj3 != null)
					{
						((Renderer)obj3).enabled = false;
						size = 0;
						continue;
					}
					goto IL_033b;
				}
				// not recovered: Method not found @277284C
				obj2 = null;
				enumerator = enumerator3;
				obj4 = 0;
				enumerator4 = enumerator3;
				ex = (NullReferenceException)(&enumerator);
				num = 0;
				ex2 = (NullReferenceException)(&enumerator);
				obj5 = 5;
				goto IL_051b;
			}
		}
		goto IL_0378;
		IL_0386:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = (UnityEngine.Object)1;
			obj6 = obj4;
		}
		else
		{
			bool flag6 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag6)
			{
				goto IL_04f8;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj6 == null;
		object obj8 = !flag7;
		if (obj8 == null)
		{
			num = 0;
			ex2 = ex;
			obj5 = 0;
			goto IL_051b;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = 0;
		ex3 = ex5;
		goto IL_04f8;
		IL_04f8:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0378:
		ex2 = new NullReferenceException();
		goto IL_0386;
		IL_051b:
		bool flag8 = (object)obj2 == null;
		object obj9 = !flag8;
		if (obj9 == null)
		{
			if ((nint)obj5 != 5)
			{
				bool flag9 = obj5 == null;
				object obj10 = !flag9;
				if (obj10 != null)
				{
					return;
				}
			}
			if (!_0024HehspS)
			{
				goto IL_032f;
			}
			bool flag10 = (object)_0024HehspS == null;
			num = 0;
			if (!flag10)
			{
				GameObject gameObject = _0024HehspS.gameObject;
				bool flag11 = (object)gameObject == null;
				num = 0;
				if (!flag11)
				{
					gameObject.SetActive(value: false);
					goto IL_032f;
				}
			}
			goto IL_0378;
		}
		goto IL_0386;
		IL_033b:
		NullReferenceException ex6 = new NullReferenceException();
		obj2 = null;
		enumerator = enumerator3;
		obj4 = 0;
		enumerator4 = enumerator3;
		ex = (NullReferenceException)(&enumerator);
		num = 0;
		goto IL_0378;
		IL_032f:
		_0024LMmINR();
	}

	[Token(Token = "0x6000C1B")]
	[Address(RVA = "0x1996B48", Offset = "0x1992B48", Length = "0x164")]
	private void _0024LMmINR()
	{
		if (~(_0024eeSHRw ? 1u : 0u) != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v9+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v128 @ X0_v12+98]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj6)
		{
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v76 @ X0_v20+98]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v151 @ X8_v22+E0]
			bool flag = (nint)0 == 0;
			object obj10 = !flag;
			if (obj10 != null)
			{
				return;
			}
		}
		_0024eeSHRw = false;
		_ = 0;
	}

	[Token(Token = "0x6000C1C")]
	[Address(RVA = "0x1997500", Offset = "0x1993500", Length = "0x190")]
	private void _0024FvceXU()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		double num = ((!((double)sendRate < 1.0)) ? ((double)sendRate) : 1.0);
		double num2 = 1.0 / num;
		float num3 = time + (float)num2;
		_0024cTRcXz = num3;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X0_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024Bfbvcd != null)
		{
			byte[] array = default;
			array[0] = 33;
			if (_0024Bfbvcd != null)
			{
				byte[] array2 = default;
				array2[1] = 0;
				_0024vxQHJN obj4 = _0024qrMAwO;
				if (_0024qrMAwO != null)
				{
					int _ = default;
					_0024kbONog(ref _, obj4._0024ECpsTR);
					_0024vxQHJN obj5 = _0024qrMAwO;
					if (_0024qrMAwO != null)
					{
						_0024kbONog(ref _, obj5._0024rCyEqt);
						if (obj3 != null)
						{
							((PlayerNetwork)obj3)._0024JyIUcS(_0024Bfbvcd, _, false);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C1D")]
	[Address(RVA = "0x1999454", Offset = "0x1995454", Length = "0x19C")]
	private void _0024SeNvVP(byte _1, Vector3 _2, int _3 = -1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024Bfbvcd != null)
		{
			byte[] array = default;
			array[0] = 33;
			if (_0024Bfbvcd != null)
			{
				byte[] array2 = default;
				array2[1] = _1;
				int _4 = default;
				_0024kbONog(ref _4, _2);
				byte[] array3 = _0024Bfbvcd;
				if (_0024Bfbvcd != null)
				{
					bool flag = _4 < array3.Length;
					object obj4 = !flag;
					if (obj4 != null)
					{
						goto IL_017c;
					}
					object obj5 = _3 + 1;
					object obj6 = _0024Bfbvcd + _4;
					if (obj3 != null)
					{
						int _5 = _4 + 1;
						((PlayerNetwork)obj3)._0024JyIUcS(_0024Bfbvcd, _5, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_017c;
		IL_017c:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C1E")]
	[Address(RVA = "0x199972C", Offset = "0x199572C", Length = "0x32C")]
	public unsafe static bool _0024JKlNCh(Collider _1)
	{
		// not recovered: Unmanaged memory load: [3CD6020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3 || !_1)
		{
			goto IL_04e1;
		}
		bool flag = (object)_1 == null;
		string text2 = default;
		string text = text2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		object obj5 = 0;
		bool flag5;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
		byte[] array;
		if (!flag)
		{
			GameObject gameObject = _1.gameObject;
			bool flag2 = (object)gameObject == null;
			text = text2;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj5 = 0;
			if (!flag2)
			{
				int layer = gameObject.layer;
				if (layer != 10)
				{
					goto IL_04e1;
				}
				bool flag3 = obj3 == null;
				text = text2;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj5 = 0;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+88]
					bool flag4 = (nint)0 == 0;
					text = text2;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj5 = 0;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+88]
						Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
						object obj6 = default;
						while (true)
						{
							flag5 = enumerator3.MoveNext();
							if (!flag5)
							{
								break;
							}
							if (obj6 != null)
							{
								// not recovered: Unmanaged memory load: [v533 @ stack_-48+28]
								bool flag6 = (UnityEngine.Object)0 != _1;
								bool flag7 = !flag6;
								object obj7 = !flag7;
								array = null;
								if (obj7 != null)
								{
									continue;
								}
								goto IL_01f4;
							}
							goto IL_04ef;
						}
						goto IL_0478;
					}
				}
			}
		}
		goto IL_052c;
		IL_0564:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0572;
		IL_06d3:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_053a:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0548;
		IL_0572:
		NullReferenceException ex3 = new NullReferenceException();
		object obj8;
		object obj9 = default;
		NullReferenceException ex4;
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text = (string)1;
			obj8 = obj9;
		}
		else
		{
			bool flag8 = (nint)obj5 != 1;
			ex4 = ex3;
			if (flag8)
			{
				goto IL_06d3;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj8 = obj10;
			// not recovered: Method not found @3AE3D80
		}
		// not recovered: Method not found @27AFA94
		bool flag9 = obj8 == null;
		object obj11 = !flag9;
		bool result2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		object obj12;
		object obj13;
		if (obj11 == null)
		{
			result2 = false;
			obj12 = 0;
			obj13 = enumerator4;
			goto IL_04b5;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj5 = 0;
		ex4 = (NullReferenceException)(object)ex5;
		goto IL_06d3;
		IL_0548:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		goto IL_0556;
		IL_0478:
		// not recovered: Method not found @27AFA94
		result2 = flag5;
		text = null;
		string text3 = text2;
		enumerator = enumerator4;
		obj12 = 0;
		obj13 = (object)(&enumerator3);
		goto IL_04b5;
		IL_0556:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0564;
		IL_04b5:
		if (text != null)
		{
			// not recovered: Method not found @186C100
			goto IL_04e1;
		}
		goto IL_06ce;
		IL_06ce:
		return result2;
		IL_04ef:
		NullReferenceException ex8 = new NullReferenceException();
		text = null;
		obj9 = 0;
		text3 = text2;
		enumerator = enumerator4;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
		obj5 = 0;
		goto IL_052c;
		IL_052c:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_053a;
		IL_04e1:
		result2 = false;
		goto IL_06ce;
		IL_01f4:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj14 = 0;
		object obj15 = obj14;
		// not recovered: Unmanaged memory load: [v603 @ X0_v59+98]
		object obj16 = 0;
		bool flag10 = (UnityEngine.Object)obj16;
		bool flag11 = !flag10;
		array = null;
		if (!flag11)
		{
			bool flag12 = Teams._0024pbHbyH(text2);
			bool flag13 = !flag12;
			object obj17 = !flag13;
			array = null;
			if (obj17 == null)
			{
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				bool flag14 = (nint)0 == 0;
				array = null;
				text = null;
				obj9 = 0;
				text3 = text2;
				enumerator = enumerator4;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
				obj5 = 0;
				if (flag14)
				{
					goto IL_053a;
				}
				// not recovered: Unmanaged memory load: [v350 @ X8_v35+18]
				bool flag15 = (nint)0 == 0;
				array = null;
				text = null;
				obj9 = 0;
				text3 = text2;
				enumerator = enumerator4;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
				obj5 = 0;
				if (flag15)
				{
					goto IL_0548;
				}
				_ = 33;
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				bool flag16 = (nint)0 == 0;
				array = null;
				text = null;
				obj9 = 0;
				text3 = text2;
				enumerator = enumerator4;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
				obj5 = 0;
				if (flag16)
				{
					goto IL_0556;
				}
				// not recovered: Unmanaged memory load: [v413 @ X8_v36+18]
				object obj20 = 0 & 0xFFFFFFFEL;
				bool flag17 = obj20 == null;
				array = null;
				text = null;
				obj9 = 0;
				text3 = text2;
				enumerator = enumerator4;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
				obj5 = 0;
				if (flag17)
				{
					goto IL_0564;
				}
				_ = 2;
				bool flag18 = obj16 == null;
				array = null;
				text = null;
				obj9 = 0;
				text3 = text2;
				enumerator = enumerator4;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator3);
				obj5 = 0;
				if (flag18)
				{
					goto IL_0572;
				}
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				array = (byte[])0;
				// not recovered: Unmanaged memory load: [v66 @ X19_v4 (UnityEngine.Object)+B0]
				((PlayerNetwork)obj16)._0024QVlDOa(text2, (byte[])0, 2, true);
			}
		}
		goto IL_0478;
	}

	[Token(Token = "0x6000C1F")]
	[Address(RVA = "0x1999A58", Offset = "0x1995A58", Length = "0x3AC")]
	public void _0024FlOPdp(string _1, byte[] _2, int _3)
	{
		if (_3 < 2)
		{
			return;
		}
		if (_2 != null)
		{
			if (_2[1] == 2)
			{
				if (_0024qrMAwO != null)
				{
					bool flag = Teams._0024pbHbyH(_1);
					bool flag2 = !flag;
					object obj = !flag2;
					if (obj == null)
					{
						_0024JagUXk(-1);
					}
				}
				return;
			}
			bool flag3 = _3 < 14;
			object obj2 = !flag3;
			object obj3 = ~obj2;
			if (obj3 != null)
			{
				return;
			}
			bool flag4 = Traitors._0024RNniif;
			bool flag5 = !flag4;
			object obj4 = !flag5;
			if (obj4 != null)
			{
				return;
			}
			int _4 = default;
			Vector3 vector = _0024qYKfFe(_2, ref _4);
			float num = default;
			if (_2[1] != 0)
			{
				if (_0024JDQCSH != null)
				{
					object obj17;
					if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
					{
						if (value == null)
						{
							goto IL_04cf;
						}
						// not recovered: Unmanaged memory load: [v104 @ stack_-60_v5 (System.__Canon)+64]
						object obj6 = default;
						object obj5 = 0 - obj6;
						// not recovered: Unmanaged memory load: [v104 @ stack_-60_v5 (System.__Canon)+5C]
						object obj7 = 0 - num;
						// not recovered: Unmanaged memory load: [v104 @ stack_-60_v5 (System.__Canon)+60]
						object obj9 = default;
						object obj8 = 0 - obj9;
						object obj10 = obj7 * obj7;
						object obj11 = obj8 * obj8;
						object obj12 = obj10 + obj11;
						object obj13 = obj5 * obj5;
						object obj14 = obj12 + obj13;
						object obj15 = obj14 - 1153957888;
						bool flag6 = (nint)obj15 < 0;
						object obj16 = !flag6;
						obj17 = obj16;
					}
					else
					{
						obj17 = 1;
					}
					float time = Time.time;
					if (_0024tzpUKc != null)
					{
						((Dictionary<System.__Canon, float>)(object)_0024tzpUKc)[(System.__Canon)(object)_1] = time;
						_0024IxGExq(_1);
						object obj18 = ((_2[1] != 1) ? ((object)1) : obj17);
						object obj19 = obj18 & 1;
						bool flag7 = obj19 == null;
						object obj20 = !flag7;
						if (obj20 != null || !_0024uJNaVh._0024XivJNt(_1))
						{
							return;
						}
						// not recovered: Unmanaged memory load: [3CD5418]
						object obj21 = 0;
						object obj22 = obj21;
						// not recovered: Unmanaged memory load: [v503 @ X9_v4+98]
						object obj23 = 0;
						if (!(UnityEngine.Object)obj23)
						{
							return;
						}
						object obj24 = obj21;
						// not recovered: Unmanaged memory load: [v519 @ X8_v31+98]
						object obj25 = 0;
						int _5;
						if (2 < _3)
						{
							bool flag8 = 2 < _2.Length;
							object obj26 = !flag8;
							if (obj26 != null)
							{
								goto IL_04dd;
							}
							object obj27 = _2 + 2;
							// not recovered: Unmanaged memory load: [v532 @ X8_v34+20]
							_5 = (int)(-1);
						}
						else
						{
							_5 = -1;
						}
						if (obj25 != null)
						{
							((Grenades)obj25)._0024vzitZb((Vector3)num, _1, 1f, _5);
							return;
						}
					}
				}
			}
			else
			{
				bool flag9 = _3 < 26;
				object obj28 = !flag9;
				object obj29 = ~obj28;
				if (obj29 != null)
				{
					return;
				}
				if (_0024tzpUKc != null)
				{
					bool flag10 = ((Dictionary<System.__Canon, float>)(object)_0024tzpUKc).TryGetValue((System.__Canon)(object)_1, out float value2);
					bool flag11 = !flag10;
					float num2 = num;
					if (!flag11)
					{
						float time2 = Time.time;
						num2 = time2 - value2;
						if ((double)num2 < 1.5)
						{
							return;
						}
					}
					Vector3 vector2 = _0024qYKfFe(_2, ref _4);
					_0024TBLdot(_1, (Vector3)num, (Vector3)num2);
					return;
				}
			}
		}
		goto IL_04cf;
		IL_04cf:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04dd;
		IL_04dd:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C20")]
	[Address(RVA = "0x1999E7C", Offset = "0x1995E7C", Length = "0x2A8")]
	private void _0024TBLdot(string _1, Vector3 _2, Vector3 _3)
	{
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
		bool flag2 = !flag;
		object obj = !flag2;
		_0024vxQHJN obj2 = (_0024vxQHJN)(object)value;
		if (obj == null)
		{
			_0024vxQHJN obj3 = _0024CZjpjO(_1);
			obj3._0024ECpsTR = _2;
			obj3._0024oIPYkI = _2;
			float time = Time.time;
			obj3._0024EqAWph = time;
			((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj3;
			obj2 = obj3;
		}
		float time2 = Time.time;
		object obj4 = _2 - obj2._0024oIPYkI;
		// not recovered: Unmanaged memory load: [v124 @ stack_-38_v4 (Drones+$vxQHJN)+60]
		object obj6 = default;
		object obj5 = obj6 - 0;
		object obj7 = obj4 * obj4;
		object obj8 = obj5 * obj5;
		object obj9 = obj7 + obj8;
		object obj11 = default;
		object obj10 = obj9 + obj11;
		float num;
		if ((nint)obj10 > 1108344832)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v228 @ X8_v32+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v229 @ X8_v33+4]
			num = 0f;
			obj2._0024ECpsTR = _2;
			obj2._0024SkeXRG = (Vector3)obj14;
		}
		else
		{
			float num2 = time2 - obj2._0024EqAWph;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
			float num3 = (float)obj4 / num2;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num4 = (float)obj5 / num2;
			float num5 = num3 - (float)obj2._0024SkeXRG;
			float num6 = num5;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num7 = num6 * 0f;
			float num8 = (float)obj2._0024SkeXRG + num7;
			float num9 = num4;
			// not recovered: Unmanaged memory load: [v124 @ stack_-38_v4 (Drones+$vxQHJN)+48]
			float num10 = num9 - 0f;
			obj2._0024SkeXRG = (Vector3)num8;
			float num11 = num10 * 1.1083448E+09f;
			// not recovered: Unmanaged memory load: [v124 @ stack_-38_v4 (Drones+$vxQHJN)+48]
			num = 0f + num11;
		}
		obj2._0024oIPYkI = _2;
		object obj15 = _3 * _3;
		object obj17 = default;
		object obj16 = obj17 * obj17;
		object obj18 = obj15 + obj16;
		object obj20 = default;
		object obj19 = obj20 * obj20;
		object obj21 = obj19 + obj18;
		// not recovered: Unmanaged memory load: [A1DBB4]
		Vector3 vector;
		if ((nint)obj21 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			float num12 = num;
			// not recovered: Unmanaged memory load: [A1DF8C]
			if (num12 > 0f)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num13 = (float)obj20 / num;
				vector = _3 / obj17;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj22 = 0;
				object obj23 = obj22;
				// not recovered: Unmanaged memory load: [v328 @ X8_v23+98]
				object obj24 = 0;
				vector = (Vector3)obj24;
				// not recovered: Unmanaged memory load: [v317 @ X8_v24+8]
				float num13 = 0f;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj25 = 0;
			object obj26 = obj25;
			// not recovered: Unmanaged memory load: [v281 @ X8_v13+98]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v282 @ X8_v14+48]
			vector = (Vector3)0;
			// not recovered: Unmanaged memory load: [v282 @ X8_v14+50]
			float num13 = 0f;
		}
		obj2._0024rCyEqt = vector;
		float time3 = Time.time;
		obj2._0024EqAWph = time3;
	}

	[Token(Token = "0x6000C21")]
	[Address(RVA = "0x199A24C", Offset = "0x199624C", Length = "0x540")]
	private _0024vxQHJN _0024CZjpjO(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD5098]
		object obj = 0;
		// not recovered: Method not found @1F3ACEC
		UnityEngine.Object obj2 = default;
		if ((object)obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD60C8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD5EF0]
			object obj4 = 0;
			obj2.name = (string)obj3;
			// not recovered: Method not found @1E8B59C
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v246 @ X0_v11+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v246 @ X0_v11+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_017d;
				}
				object obj7 = obj5 + 32;
				object obj8 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v117 @ X24_v12+v125 @ X23_v8*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v117 @ X24_v12+v125 @ X23_v8*8]
						GameObject gameObject = ((Component)0).gameObject;
						if ((object)gameObject != null)
						{
							gameObject.layer = 10;
							// not recovered: Unmanaged memory load: [v246 @ X0_v11+18]
							obj6 = 0;
							obj8++;
							object obj10 = obj8;
							// not recovered: Unmanaged memory load: [v246 @ X0_v11+18]
							if ((nint)obj10 < 0)
							{
								continue;
							}
							goto IL_017d;
						}
					}
					goto IL_0982;
				}
				goto IL_0990;
			}
		}
		goto IL_0982;
		IL_044d:
		// not recovered: Unmanaged memory load: [3CD6058]
		object obj11 = 0;
		object obj12 = new object();
		SphereCollider sphereCollider = default;
		List<System.__Canon> list;
		if (obj12 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5088]
			object obj13 = 0;
			object obj14 = obj12 + 16;
			obj14 = _1;
			// not recovered: Method not found @1833880
			Transform transform = ((GameObject)obj2).transform;
			object obj15 = obj12 + 24;
			obj15 = transform;
			// not recovered: Method not found @1833880
			object obj16 = obj12 + 40;
			obj16 = sphereCollider;
			// not recovered: Method not found @1833880
			list = new List<System.__Canon>();
			// not recovered: Method not found @1E8B59C
			object obj17 = default;
			if (obj17 != null)
			{
				// not recovered: Unmanaged memory load: [v255 @ X0_v38+18]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v255 @ X0_v38+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_0808;
				}
				// not recovered: Unmanaged memory load: [3CD5F08]
				object value = 0;
				// not recovered: Unmanaged memory load: [3CD5070]
				object obj19 = 0;
				object obj20 = 0;
				while (true)
				{
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
					object obj21 = !flag2;
					if (obj21 != null)
					{
						break;
					}
					object obj22 = obj17 + obj20;
					// not recovered: Unmanaged memory load: [v284 @ X8_v31+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v284 @ X8_v31+20]
						string text = ((UnityEngine.Object)0).name;
						if (text != null)
						{
							bool flag3 = text.StartsWith((string)value);
							bool flag4 = !flag3;
							object obj23 = 0;
							if (flag4)
							{
								goto IL_07c6;
							}
							if (list != null)
							{
								System.__Canon[] items = list._items;
								object obj24 = obj19;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag5 = list._size < items.Length;
									object obj25 = !flag5;
									if (obj25 == null)
									{
										int size = list._size + 1;
										list._size = size;
										obj24 = items.Length;
										bool flag6 = list._size < items.Length;
										object obj26 = !flag6;
										if (obj26 != null)
										{
											break;
										}
										object obj27 = list._items + list._size;
										object obj28 = obj27 + 32;
										// not recovered: Unmanaged memory load: [v284 @ X8_v31+20]
										obj28 = 0;
										// not recovered: Method not found @1833880
										obj23 = 0;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v577 @ X9_v6+38]
										object obj29 = 0;
										// not recovered: Unmanaged memory load: [v653 @ X8_v35+58]
										obj23 = 0;
										// not recovered: Unmanaged memory load: [v284 @ X8_v31+20]
										list.AddWithResize((System.__Canon)0);
									}
									goto IL_07c6;
								}
							}
						}
					}
					goto IL_0982;
					IL_07c6:
					// not recovered: Unmanaged memory load: [v255 @ X0_v38+18]
					obj18 = 0;
					obj20++;
					object obj30 = obj20;
					// not recovered: Unmanaged memory load: [v255 @ X0_v38+18]
					if ((nint)obj30 < 0)
					{
						continue;
					}
					goto IL_0808;
				}
				goto IL_0990;
			}
		}
		goto IL_0982;
		IL_0982:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0990;
		IL_017d:
		// not recovered: Unmanaged memory load: [3CD5380]
		object obj31 = 0;
		// not recovered: Method not found @1E8AC94
		Rigidbody rigidbody = default;
		if ((object)rigidbody != null)
		{
			// not recovered: Unmanaged memory load: [3CD58C0]
			object obj32 = 0;
			rigidbody.isKinematic = true;
			// not recovered: Method not found @1E8AC94
			if ((object)sphereCollider != null)
			{
				// not recovered: Unmanaged memory load: [A1DEA0]
				sphereCollider.radius = 0f;
				int num = Teams._0024ZLvRZY(_1);
				Material[] array = looks;
				bool flag7 = looks == null;
				object obj23 = 0;
				if (!flag7)
				{
					int num2 = (int)(num & 0x80000000L);
					bool flag8 = num2 == 0;
					object obj33 = !flag8;
					obj23 = 0;
					if (obj33 == null)
					{
						bool flag9 = num >= array.Length;
						obj23 = 0;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [3CD60C0]
							object obj34 = 0;
							// not recovered: Method not found @1E8B59C
							object obj35 = default;
							if (obj35 == null)
							{
								goto IL_0982;
							}
							// not recovered: Unmanaged memory load: [v251 @ X0_v75+18]
							object obj36 = 0;
							// not recovered: Unmanaged memory load: [v251 @ X0_v75+18]
							bool flag10 = (nint)0 < (nint)1;
							obj23 = 0;
							if (!flag10)
							{
								object obj37 = obj35 + 32;
								object obj38 = 0;
								while (true)
								{
									bool flag11 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj38) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj36);
									object obj39 = !flag11;
									if (obj39 != null)
									{
										break;
									}
									Material[] array2 = looks;
									if (looks != null)
									{
										object obj24 = array2.Length;
										bool flag12 = num < array2.Length;
										object obj40 = !flag12;
										if (obj40 != null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v101 @ X28_v5+v109 @ X26_v11*8]
										if ((nint)0 != 0)
										{
											object obj41 = looks + num;
											// not recovered: Unmanaged memory load: [v101 @ X28_v5+v109 @ X26_v11*8]
											nint num3 = 0;
											// not recovered: Unmanaged memory load: [v557 @ X8_v42+20]
											((Renderer)num3).sharedMaterial = (Material)0;
											// not recovered: Unmanaged memory load: [v251 @ X0_v75+18]
											obj36 = 0;
											obj38++;
											object obj42 = obj38;
											// not recovered: Unmanaged memory load: [v251 @ X0_v75+18]
											bool flag13 = (nint)obj42 < 0;
											obj23 = 0;
											if (flag13)
											{
												continue;
											}
											goto IL_044d;
										}
									}
									goto IL_0982;
								}
								goto IL_0990;
							}
						}
					}
				}
				goto IL_044d;
			}
		}
		goto IL_0982;
		IL_0808:
		if (list != null)
		{
			System.__Canon[] array3 = list.ToArray();
			object obj43 = obj12 + 32;
			obj43 = array3;
			// not recovered: Method not found @1833880
			if ((bool)motor)
			{
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj44 = 0;
				// not recovered: Method not found @1E8AC94
				AudioSource audioSource = default;
				if ((object)audioSource == null)
				{
					goto IL_0982;
				}
				audioSource.clip = motor;
				audioSource.loop = true;
				audioSource.spatialBlend = 1f;
				audioSource.minDistance = 1.5f;
				audioSource.maxDistance = 45f;
				audioSource.rolloffMode = AudioRolloffMode.Linear;
				// not recovered: Unmanaged memory load: [A1D960]
				audioSource.volume = 0f;
				audioSource.Play();
				Acoustics._0024ZYTqWZ(audioSource);
				object obj45 = obj12 + 48;
				obj45 = audioSource;
				// not recovered: Method not found @1833880
			}
			return (_0024vxQHJN)obj12;
		}
		goto IL_0982;
		IL_0990:
		return (_0024vxQHJN)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C22")]
	[Address(RVA = "0x19963B0", Offset = "0x19923B0", Length = "0x798")]
	private unsafe void _0024CULyLB(float _1)
	{
		bool flag = _0024JDQCSH == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Quaternion quaternion = (Quaternion)0;
		float num = _1;
		object obj31 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4;
		NullReferenceException ex = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = default;
		object obj51;
		nint num2 = default;
		NullReferenceException ex9;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if (obj == null)
			{
				return;
			}
			List<string> list = _0024BFXnKl;
			bool flag2 = _0024BFXnKl == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			quaternion = (Quaternion)0;
			num2 = unchecked((nint)null);
			num = _1;
			if (!flag2)
			{
				int size = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag3 = list._size < 1;
				num2 = unchecked((nint)null);
				if (!flag3)
				{
					Array.Clear(list._items, 0, list._size);
					num2 = unchecked((nint)null);
				}
				bool flag4 = _0024JDQCSH == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				quaternion = (Quaternion)0;
				num = _1;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj2 = 0;
					float num3 = spin * _1;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH).GetEnumerator();
					float num4 = _1 * -16f;
					// not recovered: Method not found @3AE3DA0
					double num5 = 1.0 - (double)num4;
					float num6 = _1 * -9f;
					// not recovered: Method not found @3AE3DA0
					double num7 = num5 - 1.0;
					bool flag5 = num7 < 0.0;
					bool flag6 = num7 == 0.0;
					object obj3 = num5 ^ 1.0;
					object obj4 = num5 ^ num7;
					object obj5 = obj3 & obj4;
					bool flag7 = (nint)obj5 < 0;
					num = 1f - num6;
					float num8 = 0f - num3;
					bool flag8 = flag5 == flag7;
					object obj6 = !flag6;
					object obj7 = flag8 & obj6;
					object obj8 = ~obj7;
					double num9 = ((obj8 != null) ? num5 : 1.0);
					double num10 = ((!(num5 < 0.0)) ? num9 : 0.0);
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD4860]
					object obj10 = 0;
					object obj11 = 0;
					double num11 = 1.0;
					double num12 = 0.0;
					// not recovered: Unmanaged memory load: [A1DAC0]
					quaternion = (Quaternion)0;
					object obj12 = default;
					object obj16 = default;
					object obj20 = default;
					object obj29 = default;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
					Vector3 forward2 = default;
					Vector3 upwards = default;
					Vector3 euler = default;
					Quaternion rotation = default;
					while (enumerator.MoveNext())
					{
						float num13 = Time.time;
						bool flag9 = obj12 == null;
						num2 = unchecked((nint)null);
						Quaternion quaternion3;
						double num46;
						float num55;
						Vector3 vector4;
						Space space;
						float num56;
						float num57;
						Quaternion quaternion4;
						Quaternion quaternion5;
						Quaternion quaternion6;
						double num40;
						Vector3 vector2;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+68]
							num12 = 0.0;
							double num14 = num13;
							// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+68]
							num11 = num14 - 0.0;
							double num15 = num11 - 2.5;
							bool flag10 = num15 == 0.0;
							obj6 = !flag10;
							bool flag11 = num11 > 2.5;
							num2 = unchecked((nint)null);
							if (!flag11)
							{
								bool flag12 = obj11 == null;
								object obj13 = !flag12;
								if (obj13 == null)
								{
									obj11 = 1;
								}
								// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
								bool flag13 = (UnityEngine.Object)0;
								bool flag14 = !flag13;
								num2 = unchecked((nint)null);
								if (!flag14)
								{
									object obj14 = obj9;
									// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+44]
									object obj15 = 0 * obj16;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+50]
									Quaternion quaternion2 = (Quaternion)0;
									double num16 = num12;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+4C]
									double num17 = num16 * 0.0;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+5C]
									object obj17 = 0 + obj15;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+64]
									double num18 = 0.0 + num17;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
									object obj18 = obj17 - 0;
									double num19 = num18;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+40]
									double num20 = num19 - 0.0;
									object obj19 = obj18 * obj20;
									double num21 = num20 * num10;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
									object obj21 = 0 + obj19;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+40]
									double num22 = 0.0 + num21;
									// not recovered: Unmanaged memory load: [v1416 @ X8_v30+98]
									object obj22 = 0;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+18]
									quaternion3 = (Quaternion)0;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+20]
									Vector3 vector = (Vector3)0;
									object obj23 = obj10;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+18]
									nint num23 = 0;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+18]
									object obj24 = num23 * 0;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+20]
									nint num24 = 0;
									// not recovered: Unmanaged memory load: [v1435 @ X8_v31+20]
									object obj25 = num24 * 0;
									// not recovered: Unmanaged memory load: [v1436 @ X8_v32+98]
									object obj26 = 0;
									// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
									object obj27 = obj25 + obj24;
									bool flag15 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+54]
									double num25 = 0.0;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+58]
									double num26 = 0.0;
									if (!flag15)
									{
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+50]
										nint num27 = 0;
										// not recovered: Unmanaged memory load: [v1435 @ X8_v31+18]
										object obj28 = num27 * 0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+54]
										double num28 = 0.0 * (double)obj29;
										double num29 = (double)obj28 + num28;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+58]
										double num30 = 0.0;
										// not recovered: Unmanaged memory load: [v1435 @ X8_v31+20]
										double num31 = num30 * 0.0;
										double num32 = num31 + num29;
										double num33 = num32 / (double)obj27;
										double num34 = num33;
										// not recovered: Unmanaged memory load: [v1435 @ X8_v31+18]
										double num35 = num34 * 0.0;
										quaternion4 = (Quaternion)(num33 * obj29);
										// not recovered: Unmanaged memory load: [v1435 @ X8_v31+20]
										double num36 = 0.0 * num33;
										quaternion2 = (Quaternion)(quaternion2 - num35);
										num25 -= (double)quaternion4;
										num26 -= num36;
									}
									object obj30 = quaternion2 * quaternion2;
									double num37 = num25 * num25;
									double num38 = (double)obj30 + num37;
									double num39 = num26 * num26;
									num40 = num38 + num39;
									double num41 = num40;
									// not recovered: Unmanaged memory load: [A1DFD4]
									if (num41 < 0.0)
									{
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
										bool flag16 = (nint)0 == 0;
										quaternion5 = (Quaternion)num39;
										quaternion6 = quaternion3;
										vector2 = vector;
										obj31 = 0;
										enumerator = enumerator3;
										enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										num9 = num26;
										num12 = num25;
										ex = (NullReferenceException)(&enumerator);
										quaternion = quaternion2;
										num2 = unchecked((nint)null);
										if (flag16)
										{
											goto IL_0e6d;
										}
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
										Vector3 forward = ((Transform)0).forward;
										object obj32 = obj9;
										// not recovered: Unmanaged memory load: [v1496 @ X8_v42+98]
										object obj33 = 0;
										// not recovered: Unmanaged memory load: [v1483 @ X8_v43+18]
										quaternion3 = (Quaternion)0;
										// not recovered: Unmanaged memory load: [v1483 @ X8_v43+20]
										vector = (Vector3)0;
									}
									Quaternion quaternion7 = Quaternion.Internal_LookRotation(in forward2, in upwards);
									Quaternion quaternion8 = Quaternion.Internal_Inverse(in rotation);
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+44]
									vector2 = (Vector3)0;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+48]
									num40 = 0.0;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+4C]
									quaternion5 = (Quaternion)0;
									Quaternion quaternion9 = quaternion2;
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+44]
									Vector3 vector3 = quaternion9 * (Vector3)0;
									double num42 = num26;
									// not recovered: Unmanaged memory load: [A1D7A4]
									double num43 = num42 * 0.0;
									bool flag17 = num43 < 194.0;
									double num44 = 194.0;
									if (!flag17)
									{
										bool flag18 = !(num43 > 66.0);
										num44 = num43;
										if (!flag18)
										{
											num44 = 66.0;
										}
									}
									Quaternion quaternion10 = quaternion2;
									// not recovered: Unmanaged memory load: [A1DF1C]
									object obj34 = quaternion10 * 0;
									bool flag19 = (nint)obj34 < 194;
									object obj35 = 194;
									if (!flag19)
									{
										bool flag20 = (nint)obj34 <= 66;
										obj35 = obj34;
										if (!flag20)
										{
											obj35 = 66;
										}
									}
									double num45 = num44;
									// not recovered: Unmanaged memory load: [A1DFD0]
									num46 = num45 * 0.0;
									float num47 = (float)obj35;
									// not recovered: Unmanaged memory load: [A1DFD0]
									num13 = num47 * 0f;
									Quaternion quaternion11 = Quaternion.Internal_FromEulerRad(in euler);
									// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
									bool flag21 = (nint)0 == 0;
									Quaternion b = quaternion3;
									rotation = (Quaternion)num46;
									quaternion6 = quaternion3;
									// not recovered: Unmanaged memory load: [A1DFD0]
									num9 = 0.0;
									num12 = num46;
									size = 0;
									num2 = unchecked((nint)null);
									if (!flag21)
									{
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
										num11 = 0.0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
										Quaternion rotation2 = ((Transform)0).rotation;
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
										float num48 = (float)quaternion3 * num13;
										// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
										object obj36 = quaternion2 * vector2;
										// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
										// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
										float num49 = num48 + (float)obj36;
										double num50 = (double)quaternion2 * num26;
										// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
										float num51 = num49 + (float)num50;
										// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
										float num52 = num48 * (float)quaternion2;
										float num53 = num51 - num52;
										Quaternion quaternion12 = Quaternion.Internal_Slerp(in rotation, in b, num);
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+18]
										nint num54 = 0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
										((Transform)num54).SetPositionAndRotation((Vector3)0, (Quaternion)num);
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+20]
										object obj37 = 0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+20]
										bool flag22 = (nint)0 == 0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+40]
										num55 = 0f;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+3C]
										num12 = 0.0;
										// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
										vector4 = (Vector3)0;
										size = 0;
										space = Space.World;
										if (!flag22)
										{
											// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+40]
											num9 = 0.0;
											// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+3C]
											num12 = 0.0;
											// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+38]
											quaternion = (Quaternion)0;
											size = 0;
											space = Space.World;
											object obj38 = 0;
											while (true)
											{
												object obj39 = obj38;
												// not recovered: Unmanaged memory load: [v1110 @ X8_v39+18]
												bool flag23 = (nint)obj39 >= 0;
												b = (Quaternion)num53;
												rotation = (Quaternion)num13;
												quaternion4 = quaternion3;
												quaternion5 = quaternion3;
												quaternion6 = (Quaternion)num;
												// not recovered: Unmanaged memory load: [A1DFD0]
												num40 = 0.0;
												vector2 = (Vector3)num46;
												if (flag23)
												{
													break;
												}
												object obj40 = obj38;
												// not recovered: Unmanaged memory load: [v1110 @ X8_v39+18]
												bool flag24 = (nint)obj40 < 0;
												object obj41 = !flag24;
												num55 = (float)num9;
												vector4 = (Vector3)quaternion;
												if (obj41 != null)
												{
													goto IL_0d85;
												}
												object obj42 = obj37 + obj38;
												// not recovered: Unmanaged memory load: [v1685 @ X8_v40+20]
												bool flag25 = (nint)0 == 0;
												num56 = (float)quaternion;
												num2 = (nint)space;
												if (!flag25)
												{
													object obj43 = obj38 & 1;
													num57 = ((obj43 != null) ? num8 : num3);
													// not recovered: Unmanaged memory load: [v1685 @ X8_v40+20]
													((Transform)0).Rotate(0f, num57, 0f, Space.Self);
													// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+20]
													obj37 = 0;
													obj38++;
													// not recovered: Unmanaged memory load: [v1123 @ stack_-D8+20]
													bool flag26 = (nint)0 == 0;
													object obj44 = !flag26;
													num9 = 0.0;
													num12 = num57;
													quaternion = (Quaternion)0;
													size = 0;
													space = Space.Self;
													if (obj44 != null)
													{
														continue;
													}
													goto IL_0aaf;
												}
												goto IL_0dab;
											}
											continue;
										}
										goto IL_0d77;
									}
									goto IL_0e1b;
								}
							}
							List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024BFXnKl;
							if (_0024BFXnKl != null)
							{
								System.__Canon[] items = list2._items;
								object obj45 = obj2;
								int version2 = list2._version + 1;
								list2._version = version2;
								if (list2._items != null)
								{
									version2 = list2._size;
									bool flag27 = list2._size < items.Length;
									object obj46 = !flag27;
									if (obj46 == null)
									{
										int size2 = list2._size + 1;
										list2._size = size2;
										bool flag28 = list2._size < items.Length;
										object obj47 = !flag28;
										if (obj47 == null)
										{
											object obj48 = list2._items + list2._size;
											object obj49 = obj48 + 32;
											obj49 = enumerator5;
											// not recovered: Method not found @1833880
											quaternion = (Quaternion)num13;
											continue;
										}
										goto IL_0e0d;
									}
									// not recovered: Unmanaged memory load: [v1095 @ X9_v14+38]
									object obj50 = 0;
									// not recovered: Unmanaged memory load: [v1112 @ X8_v28+58]
									size = 0;
									((List<System.__Canon>)(object)_0024BFXnKl).AddWithResize((System.__Canon)enumerator5);
									quaternion = (Quaternion)num13;
									continue;
								}
							}
							goto IL_0df1;
						}
						goto IL_0dff;
						IL_0dff:
						NullReferenceException ex2 = new NullReferenceException();
						goto IL_0e0d;
						IL_0e1b:
						NullReferenceException ex3 = new NullReferenceException();
						obj31 = 0;
						enumerator = enumerator3;
						enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex = (NullReferenceException)(&enumerator);
						quaternion = (Quaternion)num13;
						goto IL_0e57;
						IL_0d77:
						NullReferenceException ex4 = new NullReferenceException();
						goto IL_0d85;
						IL_0aaf:
						num55 = 0f;
						num12 = num57;
						vector4 = (Vector3)0;
						size = 0;
						space = Space.Self;
						goto IL_0d77;
						IL_0d85:
						IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
						num9 = num55;
						num56 = (float)vector4;
						num2 = (nint)space;
						goto IL_0dab;
						IL_0df1:
						NullReferenceException ex6 = new NullReferenceException();
						goto IL_0dff;
						IL_0dab:
						NullReferenceException ex7 = new NullReferenceException();
						quaternion4 = quaternion3;
						quaternion5 = quaternion3;
						quaternion6 = (Quaternion)num;
						// not recovered: Unmanaged memory load: [A1DFD0]
						num40 = 0.0;
						vector2 = (Vector3)num46;
						num13 = num56;
						goto IL_0df1;
						IL_0e0d:
						IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
						goto IL_0e1b;
					}
					// not recovered: Method not found @27AFA94
					obj31 = 0;
					enumerator = enumerator3;
					enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					ex = (NullReferenceException)(&enumerator);
					num2 = unchecked((nint)null);
					ex9 = (NullReferenceException)(&enumerator);
					obj51 = 12;
					goto IL_1330;
				}
			}
		}
		goto IL_0e57;
		IL_0e6d:
		ex9 = new NullReferenceException();
		goto IL_0e7b;
		IL_0e57:
		NullReferenceException ex10 = new NullReferenceException();
		enumerator4 = enumerator5;
		goto IL_0e6d;
		IL_0e7b:
		// not recovered: Method not found @186C100
		object obj52;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj52 = obj31;
		}
		else
		{
			if (num2 != 1)
			{
				goto IL_0f82;
			}
			// not recovered: Method not found @3AE3D70
			object obj53 = default;
			obj52 = obj53;
			// not recovered: Method not found @3AE3D80
			obj31 = obj53;
		}
		// not recovered: Method not found @27AFA94
		bool flag29 = obj52 == null;
		object obj54 = !flag29;
		if (obj54 == null)
		{
			num2 = unchecked((nint)null);
			ex9 = ex;
			obj51 = 0;
			goto IL_1330;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		goto IL_0f82;
		IL_0f82:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1330:
		bool flag30 = enumerator4 == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj55 = !flag30;
		if (obj55 == null)
		{
			if ((nint)obj51 != 12)
			{
				bool flag31 = obj51 == null;
				object obj56 = !flag31;
				if (obj56 != null)
				{
					return;
				}
			}
			bool flag32 = _0024BFXnKl == null;
			enumerator5 = enumerator4;
			if (flag32)
			{
				goto IL_0e57;
			}
			List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)_0024BFXnKl).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator7 = default;
			while (enumerator7.MoveNext())
			{
				_0024IxGExq(null);
			}
			// not recovered: Method not found @277284C
			obj31 = 0;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex = (NullReferenceException)(&enumerator7);
			num2 = unchecked((nint)null);
			ex9 = (NullReferenceException)(&enumerator7);
		}
		goto IL_0e7b;
	}

	[Token(Token = "0x6000C23")]
	[Address(RVA = "0x199A124", Offset = "0x1996124", Length = "0x128")]
	private void _0024IxGExq(string _1)
	{
		if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH).TryGetValue((System.__Canon)(object)_1, out System.__Canon _))
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024JDQCSH).Remove((System.__Canon)(object)_1);
			// not recovered: Unmanaged memory load: [v46 @ stack_-28_v3 (System.__Canon)+30]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v46 @ stack_-28_v3 (System.__Canon)+30]
				((AudioSource)0).Stop();
			}
			// not recovered: Unmanaged memory load: [v46 @ stack_-28_v3 (System.__Canon)+18]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v46 @ stack_-28_v3 (System.__Canon)+18]
				GameObject obj = ((Component)0).gameObject;
				UnityEngine.Object.Destroy(obj);
			}
		}
	}

	[Token(Token = "0x6000C24")]
	[Address(RVA = "0x19995F0", Offset = "0x19955F0", Length = "0x13C")]
	private void _0024kbONog(ref int _1, Vector3 _2)
	{
		object obj = 0;
		Vector3 vector2 = default;
		Vector3 vector3 = default;
		while (true)
		{
			bool flag = obj == null;
			Vector3 vector = _2;
			Vector3 vector4;
			if (!flag)
			{
				bool flag2 = (nint)obj == 2;
				vector = vector2;
				if (!flag2)
				{
					bool flag3 = (nint)obj != 1;
					vector = vector3;
					vector4 = vector3;
					if (flag3)
					{
						break;
					}
				}
			}
			byte[] array = _0024Bfbvcd;
			int value = _1.m_value + 1;
			_1.m_value = value;
			if (_0024Bfbvcd == null)
			{
				goto IL_02fc;
			}
			bool flag4 = _1.m_value < array.Length;
			object obj2 = !flag4;
			if (obj2 == null)
			{
				object obj3 = _0024Bfbvcd + _1.m_value;
				byte[] array2 = _0024Bfbvcd;
				int value2 = _1.m_value + 1;
				_1.m_value = value2;
				if (_0024Bfbvcd == null)
				{
					goto IL_02fc;
				}
				bool flag5 = _1.m_value < array2.Length;
				object obj4 = !flag5;
				if (obj4 == null)
				{
					object obj5 = vector >> 8;
					object obj6 = _0024Bfbvcd + _1.m_value;
					byte[] array3 = _0024Bfbvcd;
					int value3 = _1.m_value + 1;
					_1.m_value = value3;
					if (_0024Bfbvcd == null)
					{
						goto IL_02fc;
					}
					bool flag6 = _1.m_value < array3.Length;
					object obj7 = !flag6;
					if (obj7 == null)
					{
						object obj8 = vector >> 16;
						object obj9 = _0024Bfbvcd + _1.m_value;
						byte[] array4 = _0024Bfbvcd;
						int value4 = _1.m_value + 1;
						_1.m_value = value4;
						if (_0024Bfbvcd == null)
						{
							goto IL_02fc;
						}
						bool flag7 = _1.m_value < array4.Length;
						object obj10 = !flag7;
						if (obj10 == null)
						{
							object obj11 = vector >> 24;
							obj++;
							object obj12 = _0024Bfbvcd + _1.m_value;
							if ((nint)obj == 3)
							{
								return;
							}
							continue;
						}
					}
				}
			}
			goto IL_030a;
			IL_02fc:
			NullReferenceException ex = new NullReferenceException();
			goto IL_030a;
			IL_030a:
			vector4 = vector;
			throw new IndexOutOfRangeException();
		}
		// not recovered: Method not found @18338E0
		string message = default;
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000C25")]
	[Address(RVA = "0x1999E04", Offset = "0x1995E04", Length = "0x78")]
	private static Vector3 _0024qYKfFe(byte[] _1, ref int _2)
	{
		float num = BitConverter.ToSingle(_1, _2.m_value);
		int startIndex = _2.m_value + 4;
		float num2 = BitConverter.ToSingle(_1, startIndex);
		int startIndex2 = _2.m_value + 8;
		float num3 = BitConverter.ToSingle(_1, startIndex2);
		int value = _2.m_value + 12;
		_2.m_value = value;
		return (Vector3)_1;
	}

	[Token(Token = "0x6000C26")]
	[Address(RVA = "0x199A78C", Offset = "0x199678C", Length = "0x234")]
	public Drones()
	{
		// not recovered: Unmanaged memory load: [3CD60D0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD5088]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD60E0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1F020]
		speed = 0f;
		// not recovered: Unmanaged memory load: [A20FF0]
		touch = 0f;
		// not recovered: Unmanaged memory load: [A1F030]
		trainingRefill = 0f;
		// not recovered: Unmanaged memory load: [A204F0]
		sendRate = 0f;
		// not recovered: Unmanaged memory load: [A1CEA0]
		_ = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 136;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj7 = this + 144;
		obj7 = list;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary2 = new Dictionary<System.__Canon, float>();
		object obj8 = this + 152;
		obj8 = dictionary2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj9 = this + 160;
		obj9 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj10 = this + 168;
		obj10 = list3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj11 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj12 = this + 176;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
