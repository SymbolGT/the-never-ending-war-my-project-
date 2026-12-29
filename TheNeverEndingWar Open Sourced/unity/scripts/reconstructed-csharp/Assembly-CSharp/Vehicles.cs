using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

[DefaultExecutionOrder(-200)]
[Token(Token = "0x2000153")]
public class Vehicles : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000C83")]
	private static Vehicles _0024RTIfHN;

	[Token(Token = "0x4000C84")]
	public const byte _0024yzrDZT = 35;

	[Token(Token = "0x4000C85")]
	public const byte _0024HfJwtd = 36;

	[Token(Token = "0x4000C86")]
	public const byte _0024DWNGTu = 37;

	[Token(Token = "0x4000C87")]
	public const byte _0024wpdlXc = 38;

	[Token(Token = "0x4000C88")]
	public const byte _0024WnhfdR = 55;

	[Token(Token = "0x4000C89")]
	[FieldOffset(Offset = "0x20")]
	public Vehicle[] all;

	[Token(Token = "0x4000C8A")]
	[FieldOffset(Offset = "0x28")]
	public int mapIndex;

	[Token(Token = "0x4000C8B")]
	[FieldOffset(Offset = "0x30")]
	public Transform center;

	[Token(Token = "0x4000C8C")]
	[FieldOffset(Offset = "0x38")]
	public Vector2 halfSize;

	[Token(Token = "0x4000C8D")]
	[FieldOffset(Offset = "0x40")]
	public float sendRate;

	[Token(Token = "0x4000C8E")]
	[FieldOffset(Offset = "0x44")]
	public float exitHold;

	[Token(Token = "0x4000C8F")]
	[FieldOffset(Offset = "0x48")]
	public Material ringMaterial;

	[Token(Token = "0x4000C90")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 ringSpot;

	[Token(Token = "0x4000C91")]
	[FieldOffset(Offset = "0x5C")]
	public float runOverSpeed;

	[Token(Token = "0x4000C92")]
	[FieldOffset(Offset = "0x60")]
	public float guideReach;

	[Token(Token = "0x4000C93")]
	[FieldOffset(Offset = "0x64")]
	public float nameReach;

	[Token(Token = "0x4000C94")]
	[FieldOffset(Offset = "0x68")]
	public Material dotMaterial;

	[Token(Token = "0x4000C95")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshPro sign;

	[Token(Token = "0x4000C96")]
	[FieldOffset(Offset = "0x78")]
	public Transform signPlate;

	[Token(Token = "0x4000C97")]
	[FieldOffset(Offset = "0x80")]
	public AudioClip thudClip;

	[Token(Token = "0x4000C98")]
	[FieldOffset(Offset = "0x88")]
	public AudioClip doorClip;

	[CompilerGenerated]
	[Token(Token = "0x4000C99")]
	[FieldOffset(Offset = "0x90")]
	private Vehicle _0024zCAgYy;

	[CompilerGenerated]
	[Token(Token = "0x4000C9A")]
	[FieldOffset(Offset = "0x98")]
	private int _0024vdeTze;

	[Token(Token = "0x4000C9B")]
	[FieldOffset(Offset = "0xA0")]
	private readonly byte[] _0024WpGVoB;

	[Token(Token = "0x4000C9C")]
	[FieldOffset(Offset = "0xA8")]
	private float[] _0024BkcXhz;

	[Token(Token = "0x4000C9D")]
	[FieldOffset(Offset = "0xB0")]
	private int[] _0024Quhqnc;

	[Token(Token = "0x4000C9E")]
	[FieldOffset(Offset = "0xB8")]
	private int _0024SOsSXV;

	[Token(Token = "0x4000C9F")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024euVQWv;

	[Token(Token = "0x4000CA0")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024QODFgq;

	[Token(Token = "0x4000CA1")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024WaPOCk;

	[Token(Token = "0x4000CA2")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024bwJvru;

	[Token(Token = "0x4000CA3")]
	[FieldOffset(Offset = "0xCC")]
	private float _0024zMDPUD;

	[Token(Token = "0x4000CA4")]
	[FieldOffset(Offset = "0xD0")]
	private Vector3 _0024ryFMQV;

	[Token(Token = "0x4000CA5")]
	[FieldOffset(Offset = "0xDC")]
	private Quaternion _0024Bgbbqo;

	[Token(Token = "0x4000CA6")]
	[FieldOffset(Offset = "0xF0")]
	private Rigidbody _0024eFLSjk;

	[Token(Token = "0x4000CA7")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024rYxwwf;

	[Token(Token = "0x4000CA8")]
	[FieldOffset(Offset = "0xFC")]
	private RigidbodyInterpolation _0024gTIvYz;

	[Token(Token = "0x4000CA9")]
	[FieldOffset(Offset = "0x100")]
	public float handleReach;

	[Token(Token = "0x4000CAA")]
	[FieldOffset(Offset = "0x108")]
	private string _0024fMqudZ;

	[Token(Token = "0x4000CAB")]
	[FieldOffset(Offset = "0x110")]
	private readonly Transform[] _0024Ddqhbp;

	[Token(Token = "0x4000CAC")]
	[FieldOffset(Offset = "0x118")]
	private int _0024tWsJkc;

	[Token(Token = "0x4000CAD")]
	[FieldOffset(Offset = "0x11C")]
	private float _0024Irktnf;

	[Token(Token = "0x4000CAE")]
	[FieldOffset(Offset = "0x120")]
	private AudioSource _0024sZunbj;

	[Token(Token = "0x4000CAF")]
	[FieldOffset(Offset = "0x128")]
	private byte _0024iLVZeN;

	[Token(Token = "0x4000CB0")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024uaMXXr;

	[Token(Token = "0x4000CB1")]
	private const string _0024kmurUg = "PRESS IN YOUR RIGHT STICK\n<size=75%>HOLD IT FOR 1 SECOND TO GET OUT</size>";

	[Token(Token = "0x4000CB2")]
	[FieldOffset(Offset = "0x130")]
	private Renderer _0024QnbVNa;

	[Token(Token = "0x4000CB3")]
	[FieldOffset(Offset = "0x138")]
	private MaterialPropertyBlock _0024lYbnUx;

	[Token(Token = "0x4000CB4")]
	[FieldOffset(Offset = "0x140")]
	private Vector3 _0024znzSio;

	[Token(Token = "0x4000CB5")]
	private const string _0024ECxwcY = "vehicle_hint_";

	[Token(Token = "0x4000CB6")]
	[FieldOffset(Offset = "0x150")]
	private readonly Dictionary<string, bool> _0024epmGSS;

	[Token(Token = "0x4000CB7")]
	[FieldOffset(Offset = "0x158")]
	private float _0024wEhRcH;

	[Token(Token = "0x17000146")]
	public static Vehicles _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60009EF")]
		[Address(RVA = "0x1B226E8", Offset = "0x1B1E6E8", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Vehicles)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F0")]
		[Address(RVA = "0x1B22730", Offset = "0x1B1E730", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000147")]
	public Vehicle _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60009F1")]
		[Address(RVA = "0x1B22788", Offset = "0x1B1E788", Length = "0x8")]
		get
		{
			return _0024zCAgYy;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F2")]
		[Address(RVA = "0x1B22790", Offset = "0x1B1E790", Length = "0x8")]
		private set
		{
			object obj = this + 144;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000148")]
	public int _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x1B22798", Offset = "0x1B1E798", Length = "0x8")]
		get
		{
			return _0024vdeTze;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0x1B227A0", Offset = "0x1B1E7A0", Length = "0x8")]
		private set
		{
			_0024vdeTze = value;
		}
	}

	[Token(Token = "0x17000149")]
	public static float _0024rBVOZE
	{
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0x1B227A8", Offset = "0x1B1E7A8", Length = "0x120")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			float result = 0f;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v95 @ X8_v10+98]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v82 @ X8_v12+30]
				bool flag3 = (UnityEngine.Object)0;
				bool flag4 = !flag3;
				result = 0f;
				if (!flag4)
				{
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v126 @ X8_v16+98]
					object obj8 = 0;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v81 @ X8_v18+30]
					Vector3 position = ((Transform)0).position;
					float num = default;
					result = num;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x1700014A")]
	public static bool _0024RDPaOs
	{
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0x1B16EB0", Offset = "0x1B12EB0", Length = "0xD8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v77 @ X8_v9+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v79 @ X8_v11+90]
					return (UnityEngine.Object)0;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x1700014B")]
	public static bool _0024yOjqiO
	{
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x1B22A54", Offset = "0x1B1EA54", Length = "0x74")]
		get
		{
			if (_0024RDPaOs)
			{
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v40 @ X8_v7+90]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v40 @ X8_v7+90]
					if ((nint)0 != 0)
					{
						object obj6 = obj5;
						// not recovered: Indirect jump: [v51 @ X9_v1+370] (should have been resolved before IL gen)
						goto IL_0072;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_0072;
			IL_0072:
			return false;
		}
	}

	[Token(Token = "0x1700014C")]
	public static bool _0024WGppCI
	{
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0x1B17174", Offset = "0x1B13174", Length = "0x74")]
		get
		{
			if (_0024RDPaOs)
			{
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v40 @ X8_v7+90]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v40 @ X8_v7+90]
					if ((nint)0 != 0)
					{
						object obj6 = obj5;
						// not recovered: Indirect jump: [v51 @ X9_v1+2B0] (should have been resolved before IL gen)
						goto IL_0072;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_0072;
			IL_0072:
			return false;
		}
	}

	[Token(Token = "0x1700014D")]
	private Transform _0024OrCBuW
	{
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x1B22AC8", Offset = "0x1B1EAC8", Length = "0x28")]
		get
		{
			Vehicle vehicle = _0024zCAgYy;
			if ((object)_0024zCAgYy != null)
			{
				nint num = (nint)vehicle;
				// not recovered: Indirect jump: [v4 @ X9_v1 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
			}
			return (Transform)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x1700014E")]
	public static byte _0024IVYkWz
	{
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x1B22AF0", Offset = "0x1B1EAF0", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			if ((bool)(UnityEngine.Object)obj3)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+90]
					if (!(UnityEngine.Object)0)
					{
						goto IL_00f1;
					}
					// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+90]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+90]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v75 @ X8_v11+CC]
						object obj6 = (nint)0 << 4;
						object obj7 = obj6 + 16;
						// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+98]
						return (byte)(obj7 | 0);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex;
			}
			goto IL_00f1;
			IL_00f1:
			return 0;
		}
	}

	[Token(Token = "0x1700014F")]
	public static byte _0024qpRVuG
	{
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x1B22BBC", Offset = "0x1B1EBBC", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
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
					return (byte)(int)ex;
				}
				// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+90]
				if ((bool)(UnityEngine.Object)0)
				{
					return _0024IVYkWz;
				}
				int frameCount = Time.frameCount;
				// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+12C]
				if ((nint)0 == frameCount)
				{
					// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+128]
					return 0;
				}
			}
			return 0;
		}
	}

	[Token(Token = "0x17000150")]
	private string _0024eBNpgR
	{
		[Token(Token = "0x6000A06")]
		[Address(RVA = "0x1B23C60", Offset = "0x1B1FC60", Length = "0x114")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				return null;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v115 @ X0_v13+98]
			object obj5 = 0;
			if (obj5 != null)
			{
				return ((PlayerNetwork)obj5)._0024RNniif;
			}
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000151")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x1B28450", Offset = "0x1B24450", Length = "0x80")]
		get
		{
			if ((bool)_0024zCAgYy)
			{
				float num = _0024zMDPUD;
				// not recovered: Unmanaged memory load: [A1DE4C]
				float num2 = num - 0f;
				bool flag = num2 < 0f;
				bool flag2 = num2 == 0f;
				float num3 = _0024zMDPUD;
				// not recovered: Unmanaged memory load: [A1DE4C]
				object obj = num3 ^ 0;
				object obj2 = _0024zMDPUD ^ num2;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				return (byte)((flag4 & obj4) ? 1 : 0) != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x17000152")]
	public bool _0024lcpame
	{
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x1B2AB78", Offset = "0x1B26B78", Length = "0x8")]
		get
		{
			return _0024WaPOCk;
		}
	}

	[Token(Token = "0x17000153")]
	private string _0024FWzkhM
	{
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x1B2B998", Offset = "0x1B27998", Length = "0x1D0")]
		get
		{
			Vehicle vehicle = _0024zCAgYy;
			object result;
			if ((object)_0024zCAgYy != null)
			{
				// not recovered: Unmanaged memory load: [3CDB7C0]
				object obj = 0;
				object obj2 = obj;
				nint num = (nint)vehicle;
				// not recovered: Unmanaged memory load: [v43 @ X8_v18 (Il2CppClass<Vehicle>)+128]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v43 @ X8_v18 (Il2CppClass<Vehicle>)+128]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v42 @ X10_v9+128]
				bool flag = num2 < 0;
				object obj4 = !flag;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v43 @ X8_v18 (Il2CppClass<Vehicle>)+A8]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v42 @ X10_v9+128]
					object obj6 = num3 + 0;
					// not recovered: Unmanaged memory load: [v62 @ X11_v9-8]
					if (0 == (nint)obj2)
					{
						// not recovered: Indirect call: [v43 @ X8_v18 (Il2CppClass<Vehicle>)+2D0] (should have been resolved before IL gen)
						string text = default;
						bool flag2 = text == null;
						object obj7 = !flag2;
						if (obj7 == null)
						{
							int num4 = default;
							string text2 = num4.ToString();
							// not recovered: Unmanaged memory load: [3CDB9D8]
							object obj8 = 0;
							return (string)obj8 + text2;
						}
						return text;
					}
				}
				bool flag3 = _0024vdeTze == 0;
				int num5 = (int)num;
				if (!flag3)
				{
					num5 = (int)vehicle.seats;
					if (vehicle.seats != null)
					{
						// not recovered: Unmanaged memory load: [v167 @ X8_v8 (System.Int32)+18]
						obj3 = 0;
						int num6 = _0024vdeTze;
						// not recovered: Unmanaged memory load: [v167 @ X8_v8 (System.Int32)+18]
						bool flag4 = (nint)num6 < (nint)0;
						object obj9 = !flag4;
						if (obj9 != null)
						{
							return (string)(object)new IndexOutOfRangeException();
						}
						object obj10 = vehicle.seats + _0024vdeTze;
						// not recovered: Unmanaged memory load: [v289 @ X8_v20+20]
						num5 = 0;
						// not recovered: Unmanaged memory load: [v289 @ X8_v20+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v167 @ X8_v8 (System.Int32)+48]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [3CDB9E8]
								result = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CDB9E0]
								result = 0;
							}
							goto IL_0387;
						}
					}
					goto IL_020b;
				}
				// not recovered: Unmanaged memory load: [3CDB9C8]
				object obj11 = 0;
				object obj12 = obj11;
				object obj13 = obj3;
				// not recovered: Unmanaged memory load: [v160 @ X10_v7+128]
				bool flag5 = (nint)obj13 < 0;
				object obj14 = !flag5;
				object obj15 = ~obj14;
				if (obj15 == null)
				{
					// not recovered: Unmanaged memory load: [v167 @ X8_v8 (System.Int32)+A8]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v160 @ X10_v7+128]
					object obj16 = num7 + 0;
					// not recovered: Unmanaged memory load: [v258 @ X8_v10-8]
					if (0 == (nint)obj12)
					{
						// not recovered: Unmanaged memory load: [3CD8EA8]
						result = 0;
						goto IL_0387;
					}
				}
			}
			else
			{
				int num5 = _0024vdeTze;
				if (_0024vdeTze != 0)
				{
					goto IL_020b;
				}
			}
			// not recovered: Unmanaged memory load: [3CDB9D0]
			result = 0;
			goto IL_0387;
			IL_020b:
			throw new NullReferenceException();
			IL_0387:
			return (string)result;
		}
	}

	[Token(Token = "0x60009F7")]
	[Address(RVA = "0x1B228C8", Offset = "0x1B1E8C8", Length = "0x18C")]
	public static bool _0024RicGkI(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v150 @ X8_v11+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 == null)
			{
				goto IL_026b;
			}
			// not recovered: Unmanaged memory load: [v138 @ X8_v13+20]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v138 @ X8_v13+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v127 @ X20_v7+18]
				if ((nint)0 >= (nint)1)
				{
					float num = _2 * _2;
					// not recovered: Unmanaged memory load: [v127 @ X20_v7+18]
					object obj8 = 0 & 0xFFFFFFFFL;
					// not recovered: Unmanaged memory load: [v138 @ X8_v13+20]
					object obj9 = (nint)0 + (nint)32;
					object obj11 = default;
					object obj10 = obj11;
					object obj13 = default;
					object obj12 = obj13;
					Vector3 vector = _1;
					object obj14 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
						object obj15 = !flag;
						if (obj15 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v87 @ X22_v6+v161 @ X21_v9*8]
						if (!(UnityEngine.Object)0)
						{
							goto IL_020d;
						}
						// not recovered: Unmanaged memory load: [v87 @ X22_v6+v161 @ X21_v9*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v87 @ X22_v6+v161 @ X21_v9*8]
							Transform transform = ((Component)0).transform;
							if ((object)transform != null)
							{
								Vector3 position = transform.position;
								object obj16 = vector - _1;
								object obj17 = obj12 - obj13;
								obj10 -= obj11;
								object obj18 = obj16 * obj16;
								object obj19 = obj17 * obj17;
								object obj20 = obj18 + obj19;
								obj12 = obj10 * obj10;
								vector = (Vector3)(obj12 + obj20);
								if (vector >= (object)num)
								{
									goto IL_020d;
								}
								return true;
							}
						}
						goto IL_026b;
						IL_020d:
						// not recovered: Unmanaged memory load: [v127 @ X20_v7+18]
						obj8 = 0;
						obj14++;
						object obj21 = obj14;
						// not recovered: Unmanaged memory load: [v127 @ X20_v7+18]
						if ((nint)obj21 < 0)
						{
							continue;
						}
						goto IL_024f;
					}
					goto IL_0279;
				}
			}
		}
		goto IL_024f;
		IL_026b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0279;
		IL_0279:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_024f:
		return false;
	}

	[Token(Token = "0x60009FD")]
	[Address(RVA = "0x1B22C90", Offset = "0x1B1EC90", Length = "0x124")]
	public static Transform _0024HPmrJd(byte _1)
	{
		int num = _1 & 0xFF;
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = num < 16;
		object obj5 = !flag2;
		object obj6 = ~obj5;
		if (obj6 != null || !flag)
		{
			goto IL_0244;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
			if ((nint)0 != 0)
			{
				int num2 = _1 >> 4;
				int num3 = num2 & 0xF;
				// not recovered: Unmanaged memory load: [v117 @ X8_v12+18]
				if ((nint)num3 <= (nint)0)
				{
					object obj8 = num3 - 1;
					// not recovered: Unmanaged memory load: [v117 @ X8_v12+18]
					bool flag3 = (nint)obj8 < 0;
					object obj9 = !flag3;
					if (obj9 != null)
					{
						goto IL_0254;
					}
					// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
					object obj10 = 0 + obj8;
					// not recovered: Unmanaged memory load: [v118 @ X8_v13+20]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v202 @ X8_v14+18]
							bool flag4 = (nint)obj8 < 0;
							object obj12 = !flag4;
							if (obj12 != null)
							{
								goto IL_0254;
							}
							// not recovered: Unmanaged memory load: [v55 @ X20_v4 (UnityEngine.Object)+20]
							object obj13 = 0 + obj8;
							// not recovered: Unmanaged memory load: [v203 @ X8_v15+20]
							object obj14 = 0;
							// not recovered: Unmanaged memory load: [v203 @ X8_v15+20]
							if ((nint)0 != 0)
							{
								object obj15 = obj14;
								int num4 = num & 0xF;
								// not recovered: Indirect jump: [v178 @ X8_v16+2A0] (should have been resolved before IL gen)
								goto IL_0244;
							}
						}
						goto IL_0246;
					}
				}
				goto IL_0244;
			}
		}
		goto IL_0246;
		IL_0246:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0254;
		IL_0254:
		return (Transform)(object)new IndexOutOfRangeException();
		IL_0244:
		return null;
	}

	[Token(Token = "0x60009FE")]
	[Address(RVA = "0x1B22DB4", Offset = "0x1B1EDB4", Length = "0x29C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		float num = (float)obj;
		// not recovered: Method not found @1833880
		Vehicle[] array = all;
		bool flag = all == null;
		Vehicles vehicles = this;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47E0]
			num = 0f;
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CDB948]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj8 = 0;
			object obj9 = 0;
			Vehicle[] array2 = all;
			object obj13;
			Vehicles vehicles2 = default;
			object obj16 = default;
			Vehicles vehicles3 = default;
			do
			{
				vehicles = (Vehicles)array2.Length;
				bool flag2 = (nint)obj9 < array2.Length;
				object obj10 = !flag2;
				bool flag3 = (nint)obj9 >= array2.Length;
				object obj11 = obj9;
				array = array2;
				if (!flag3)
				{
					bool flag4 = (nint)obj9 < array2.Length;
					obj10 = !flag4;
					if (obj10 == null)
					{
						object obj12 = (object)array2 + obj9;
						// not recovered: Unmanaged memory load: [v241 @ X9_v7+20]
						array = (Vehicle[])0;
						// not recovered: Unmanaged memory load: [v241 @ X9_v7+20]
						bool flag5 = (nint)0 == 0;
						obj11 = obj9;
						if (flag5)
						{
							break;
						}
						obj11 = obj9 + 1;
						array = all;
						bool flag6 = all == null;
						obj13 = !flag6;
						obj9 = obj11;
						array2 = all;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj14 = this + 168;
				obj14 = vehicles2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v200 @ X20_v5-88]
				num = 0f;
				// not recovered: Unmanaged memory load: [v200 @ X20_v5-88]
				bool flag7 = (nint)0 == 0;
				vehicles = vehicles2;
				if (flag7)
				{
					break;
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj15 = this + 176;
				obj15 = obj16;
				// not recovered: Method not found @1833880
				GameObject gameObject = new GameObject((string)obj6);
				bool flag8 = (object)gameObject == null;
				bool flag9 = false;
				vehicles = (Vehicles)obj6;
				if (flag8)
				{
					break;
				}
				// not recovered: Method not found @1E8AC94
				_0024sZunbj = (AudioSource)(object)vehicles3;
				object obj17 = this + 288;
				// not recovered: Method not found @1833880
				bool flag10 = (object)_0024sZunbj == null;
				flag9 = false;
				vehicles = vehicles3;
				if (flag10)
				{
					break;
				}
				Transform transform = _0024sZunbj.transform;
				Transform transform2 = base.transform;
				bool flag11 = (object)transform == null;
				flag9 = false;
				vehicles = null;
				if (flag11)
				{
					break;
				}
				transform.SetParent(transform2, worldPositionStays: false);
				bool flag12 = (object)_0024sZunbj == null;
				object obj18 = 0;
				flag9 = false;
				vehicles = (Vehicles)(object)transform2;
				if (flag12)
				{
					break;
				}
				_0024sZunbj.spatialBlend = 1f;
				bool flag13 = (object)_0024sZunbj == null;
				double num2 = 1.0;
				obj18 = 0;
				flag9 = false;
				vehicles = null;
				if (flag13)
				{
					break;
				}
				_0024sZunbj.rolloffMode = AudioRolloffMode.Linear;
				bool flag14 = (object)_0024sZunbj == null;
				num2 = 1.0;
				obj18 = 0;
				flag9 = false;
				vehicles = (Vehicles)1;
				if (flag14)
				{
					break;
				}
				_0024sZunbj.minDistance = 2f;
				bool flag15 = (object)_0024sZunbj == null;
				num2 = 2.0;
				obj18 = 0;
				flag9 = false;
				vehicles = null;
				if (flag15)
				{
					break;
				}
				_0024sZunbj.maxDistance = 60f;
				bool flag16 = (object)_0024sZunbj == null;
				num2 = 1114636288.0;
				obj18 = 0;
				flag9 = false;
				vehicles = null;
				num = 1.1146363E+09f;
				if (flag16)
				{
					break;
				}
				_0024sZunbj.playOnAwake = false;
				object obj19 = obj8;
				// not recovered: Unmanaged memory load: [v300 @ X0_v31+DC]
				num = 0f;
				if ((bool)sign)
				{
					bool flag17 = (object)sign == null;
					num2 = 1114636288.0;
					obj18 = 0;
					flag9 = false;
					vehicles = null;
					if (flag17)
					{
						break;
					}
					GameObject gameObject2 = sign.gameObject;
					bool flag18 = (object)gameObject2 == null;
					num2 = 1114636288.0;
					obj18 = 0;
					flag9 = false;
					vehicles = null;
					if (flag18)
					{
						break;
					}
					gameObject2.SetActive(value: false);
				}
				_0024jJGEpw();
				return;
			}
			while (obj13 != null);
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60009FF")]
	[Address(RVA = "0x1B23050", Offset = "0x1B1F050", Length = "0x230")]
	private void _0024jJGEpw()
	{
		if (!dotMaterial)
		{
			return;
		}
		Mesh sharedMesh = _0024PbNFSr(8, 5);
		Transform[] array = _0024Ddqhbp;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB950]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4948]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4950]
		object obj4 = 0;
		object obj5 = 32;
		object obj6 = 0;
		MeshFilter meshFilter = default;
		Renderer renderer = default;
		IndexOutOfRangeException ex = default;
		while (true)
		{
			if ((nint)obj6 >= array.Length)
			{
				return;
			}
			GameObject gameObject = new GameObject((string)obj2);
			Transform transform = gameObject.transform;
			Transform parent = base.transform;
			transform.SetParent(parent, worldPositionStays: false);
			// not recovered: Method not found @1E8AC94
			meshFilter.sharedMesh = sharedMesh;
			// not recovered: Method not found @1E8AC94
			renderer.sharedMaterial = dotMaterial;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			Transform[] array2 = _0024Ddqhbp;
			Transform transform2 = gameObject.transform;
			bool flag = (object)transform2 == null;
			object obj7 = 0;
			object obj8;
			if (!flag)
			{
				nint num = (nint)array2;
				// not recovered: Unmanaged memory load: [v295 @ X8_v14 (Il2CppClass<UnityEngine.Transform[]>)+40]
				obj7 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v295 @ X8_v14 (Il2CppClass<UnityEngine.Transform[]>)+40]
				obj8 = 0;
				if (flag2)
				{
					break;
				}
			}
			bool flag3 = (nint)obj6 < array2.Length;
			object obj9 = !flag3;
			if (obj9 == null)
			{
				object obj10 = (object)array2 + obj6;
				object obj11 = (object)array2 + obj5;
				// not recovered: Method not found @1833880
				gameObject.SetActive(value: false);
				array = _0024Ddqhbp;
				obj6++;
				obj5 += 8;
				bool flag4 = _0024Ddqhbp == null;
				object obj12 = !flag4;
				if (obj12 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			ex = new IndexOutOfRangeException();
			obj8 = obj7;
			break;
		}
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000A00")]
	[Address(RVA = "0x1B23280", Offset = "0x1B1F280", Length = "0x314")]
	private unsafe static Mesh _0024PbNFSr(int _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj2 = 0;
		object obj3 = _1 + 1;
		object obj4 = obj3 * _2;
		object obj5 = obj3 + obj4;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = _1 * _2;
		object obj7 = obj6 + obj6;
		object obj8 = obj7 << 1;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int num = (int)(_2 & 0x80000000L);
		bool flag = num == 0;
		object obj9 = !flag;
		if (obj9 != null)
		{
			goto IL_0450;
		}
		object obj10 = 0;
		object obj11 = 0;
		object obj12 = 10604544;
		Vector3[] array = default;
		object obj16 = default;
		object obj24 = default;
		object obj25 = default;
		object obj27 = default;
		int[] array2 = default;
		while (true)
		{
			int num2 = (int)(_1 & 0x80000000L);
			bool flag2 = num2 == 0;
			object obj13 = !flag2;
			object obj17;
			if (obj13 == null)
			{
				object obj14 = obj11;
				// not recovered: Unmanaged memory load: [A1DE50]
				object obj15 = obj14 * 0;
				int num3 = obj15 / _2;
				// not recovered: Method not found @3AE3E00
				if (array == null)
				{
					break;
				}
				double num4 = (double)obj16 * 0.5;
				obj17 = 0;
				while (true)
				{
					object obj18 = obj10 + obj17;
					bool flag3 = (nint)obj18 < array.Length;
					object obj19 = !flag3;
					if (obj19 != null)
					{
						break;
					}
					object obj20 = obj17;
					// not recovered: Unmanaged memory load: [A1D708]
					object obj21 = obj20 * 0;
					int num5 = obj21 / _1;
					// not recovered: Method not found @3AE3E00
					object obj22 = obj18 * 12;
					obj12 = (object)array + obj22;
					obj17++;
					object obj23 = obj24 * obj25;
					object obj26 = obj24 * obj27;
					double num6 = (double)obj23 * 0.5;
					double num7 = (double)obj26 * 0.5;
					if ((nint)obj17 <= _1)
					{
						continue;
					}
					goto IL_0175;
				}
				goto IL_04db;
			}
			goto IL_0595;
			IL_0175:
			obj10 += obj17;
			obj8 = (object)(&obj25);
			goto IL_0595;
			IL_0595:
			obj11++;
			if ((nint)obj11 <= _2)
			{
				continue;
			}
			if (_2 != 0)
			{
				object obj28 = 0;
				object obj29 = 1;
				object obj30 = 0;
				while (true)
				{
					if (_1 >= 1)
					{
						if (array2 == null)
						{
							break;
						}
						object obj31 = obj29;
						object obj32 = 0;
						while (true)
						{
							bool flag4 = (nint)obj28 < array2.Length;
							object obj33 = !flag4;
							if (obj33 != null)
							{
								break;
							}
							object obj34 = (object)array2 + obj28;
							object obj35 = obj31 - 1;
							object obj36 = obj28 + 1;
							bool flag5 = (nint)obj36 < array2.Length;
							object obj37 = !flag5;
							if (obj37 != null)
							{
								break;
							}
							object obj38 = (object)array2 + obj36;
							object obj39 = obj36 + 1;
							bool flag6 = (nint)obj39 < array2.Length;
							object obj40 = !flag6;
							if (obj40 != null)
							{
								break;
							}
							object obj41 = obj28 + 2;
							object obj42 = obj39 + 1;
							object obj43 = (object)array2 + obj41;
							object obj44 = _1 + obj31;
							bool flag7 = (nint)obj42 < array2.Length;
							object obj45 = !flag7;
							if (obj45 != null)
							{
								break;
							}
							object obj46 = obj28 + 3;
							object obj47 = obj42 + 1;
							object obj48 = (object)array2 + obj46;
							bool flag8 = (nint)obj47 < array2.Length;
							object obj49 = !flag8;
							if (obj49 != null)
							{
								break;
							}
							object obj50 = obj28 + 4;
							object obj51 = _1 + obj31;
							object obj52 = obj47 + 1;
							object obj53 = (object)array2 + obj50;
							object obj54 = obj51 + 1;
							bool flag9 = (nint)obj52 < array2.Length;
							object obj55 = !flag9;
							if (obj55 != null)
							{
								break;
							}
							object obj56 = obj28 + 5;
							obj32++;
							obj31++;
							object obj57 = (object)array2 + obj56;
							obj28 = obj52 + 1;
							if (_1 != (nint)obj32)
							{
								continue;
							}
							goto IL_0435;
						}
						goto IL_04db;
					}
					goto IL_05f8;
					IL_05f8:
					obj30++;
					obj29 += obj3;
					if ((nint)obj30 != _2)
					{
						continue;
					}
					goto IL_0450;
					IL_0435:
					object obj58 = obj28 + 6;
					obj28 = obj58;
					goto IL_05f8;
				}
				break;
			}
			goto IL_0450;
			IL_04db:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			break;
		}
		goto IL_04e9;
		IL_04e9:
		return (Mesh)(object)new NullReferenceException();
		IL_0450:
		// not recovered: Unmanaged memory load: [3CD4B38]
		object obj59 = 0;
		Mesh mesh = new Mesh();
		if ((object)mesh != null)
		{
			// not recovered: Unmanaged memory load: [3CDB950]
			object obj60 = 0;
			mesh.name = (string)obj60;
			mesh.vertices = array;
			mesh.triangles = array2;
			mesh.RecalculateBounds();
			return mesh;
		}
		goto IL_04e9;
	}

	[Token(Token = "0x6000A01")]
	[Address(RVA = "0x1B23594", Offset = "0x1B1F594", Length = "0x3FC")]
	private void _0024TYOrEK(Vector3 _1, Vector3 _2)
	{
		Transform[] array = _0024Ddqhbp;
		bool flag = _0024Ddqhbp == null;
		int num = 66646016;
		if (!flag)
		{
			int num2 = array.Length;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DFE8]
			object obj = default;
			int num3 = obj / 0;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			object obj2 = num3 - array.Length;
			bool flag2 = (nint)obj2 < 0;
			int num4 = num3 ^ array.Length;
			int num5 = num3 ^ obj2;
			int num6 = num4 & num5;
			bool flag3 = num6 < 0;
			bool flag4 = flag2 == flag3;
			object obj3 = !flag4;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				num2 = num3;
			}
			bool flag5 = num3 < 0;
			int num7 = num3 ^ num3;
			int num8 = num3 & num7;
			bool flag6 = num8 < 0;
			bool flag7 = flag5 == flag6;
			object obj5 = !flag7;
			object obj6 = ~obj5;
			num = ((obj6 != null) ? num2 : 0);
			object obj7 = num - 1;
			bool flag8 = (nint)obj7 < 0;
			bool flag9 = obj7 == null;
			int num9 = num ^ 1;
			int num10 = num ^ obj7;
			int num11 = num9 & num10;
			bool flag10 = num11 < 0;
			bool flag11 = flag8 == flag10;
			object obj8 = !flag9;
			object obj9 = flag11 & obj8;
			object obj10 = ~obj9;
			int num12 = ((obj10 != null) ? 1 : num);
			float time = Time.time;
			float num13 = time;
			// not recovered: Unmanaged memory load: [A1D790]
			float num14 = num13 * 0f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num15 = num14;
			// not recovered: Unmanaged memory load: [A1D790]
			float num16 = num15 - 0f;
			bool flag12 = num16 < 0f;
			float num17 = 0f;
			if (!flag12)
			{
				bool flag13 = !((double)num16 > 1.0);
				num17 = num16;
				if (!flag13)
				{
					num17 = 1f;
				}
			}
			Transform[] array2 = _0024Ddqhbp;
			// not recovered: Unmanaged memory load: [A1DD3C]
			object obj11 = obj * 0;
			// not recovered: Unmanaged memory load: [A1DDC8]
			object obj12 = obj11 - 0;
			bool flag14 = (nint)obj12 < 0;
			bool flag15 = obj12 == null;
			// not recovered: Unmanaged memory load: [A1DDC8]
			object obj13 = obj11 ^ 0;
			object obj14 = obj11 ^ obj12;
			object obj15 = obj13 & obj14;
			bool flag16 = (nint)obj15 < 0;
			bool flag17 = flag14 == flag16;
			object obj16 = !flag15;
			object obj17 = flag17 & obj16;
			if ((int)(~obj17) == 0)
			{
			}
			if (array2 != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj18 = 0;
				object obj19 = obj18;
				double num18 = 1.0 / (double)num12;
				// not recovered: Unmanaged memory load: [v545 @ X9_v6+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v547 @ X9_v7+18]
				object obj22 = default;
				object obj21 = 0 * obj22;
				object obj23 = _2 - _1;
				object obj24 = 0;
				object obj25 = 0;
				Vector3 vector = _1;
				Vector3 vector2 = _2;
				Vector3 vector4 = default;
				Vector3 vector3 = vector4;
				double num25 = default;
				object obj37 = default;
				object obj38;
				do
				{
					bool flag18 = (nint)obj25 < array2.Length;
					object obj26 = !flag18;
					double num24;
					double num26;
					if ((nint)obj25 < array2.Length)
					{
						if (obj26 == null)
						{
							object obj27 = (object)array2 + obj25;
							bool flag19 = obj24 == null;
							object obj28 = !flag19;
							if (obj28 == null)
							{
								obj24 = 1;
							}
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
							if (!(UnityEngine.Object)0)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
							GameObject gameObject = ((Component)0).gameObject;
							if ((object)gameObject == null)
							{
								break;
							}
							object obj29 = obj25 - num;
							bool flag20 = (nint)obj29 < 0;
							int num19 = obj25 ^ num;
							object obj30 = obj25 ^ obj29;
							int num20 = num19 & obj30;
							bool flag21 = num20 < 0;
							bool flag22 = flag20 == flag21;
							object obj31 = !flag22;
							bool activeSelf = gameObject.activeSelf;
							if ((nint)obj31 != (activeSelf ? 1 : 0))
							{
								// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
								GameObject gameObject2 = ((Component)0).gameObject;
								if ((object)gameObject2 == null)
								{
									break;
								}
								object obj32 = obj25 - num;
								bool flag23 = (nint)obj32 < 0;
								int num21 = obj25 ^ num;
								object obj33 = obj25 ^ obj32;
								int num22 = num21 & obj33;
								bool flag24 = num22 < 0;
								bool flag25 = flag23 == flag24;
								bool active = !flag25;
								gameObject2.SetActive(active);
							}
							if ((nint)obj25 >= num)
							{
								goto IL_050a;
							}
							float num23 = num17 + (float)obj25;
							num24 = num18 * (double)num23;
							if (num24 < 0.0 || !(num24 > 1.0))
							{
								num25 = 1.0 - num24;
								object obj34 = obj23 * obj22;
								object obj35 = _1 + obj34;
								object obj36 = obj21 * obj37;
								Vector3 position = (Vector3)(obj36 + obj35);
								// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
								((Transform)0).position = position;
								bool flag26 = num24 < 0.0;
								num26 = 0.0;
								if (flag26)
								{
									goto IL_0888;
								}
							}
							bool flag27 = !(num24 > 1.0);
							num26 = num24;
							if (!flag27)
							{
								num26 = 1.0;
							}
							goto IL_0888;
						}
						throw new IndexOutOfRangeException();
					}
					_0024tWsJkc = num;
					return;
					IL_050a:
					array2 = _0024Ddqhbp;
					obj25++;
					bool flag28 = _0024Ddqhbp == null;
					obj38 = !flag28;
					continue;
					IL_0888:
					object obj39 = obj18;
					// not recovered: Unmanaged memory load: [v758 @ X8_v25+98]
					object obj40 = 0;
					double num27 = ((!(num24 < num25)) ? num25 : num24);
					double num28 = num27 * 8.0;
					double num29 = num28 + 0.25;
					bool flag29 = num29 < 0.0;
					double num30 = 0.0;
					if (!flag29)
					{
						bool flag30 = !(num29 > 1.0);
						num30 = num29;
						if (!flag30)
						{
							num30 = 1.0;
						}
					}
					double num31 = num26;
					// not recovered: Unmanaged memory load: [A1D8B4]
					double num32 = num31 * 0.0;
					// not recovered: Unmanaged memory load: [A1DA40]
					vector2 = (Vector3)(num32 + 0);
					vector = vector2 * num30;
					// not recovered: Unmanaged memory load: [v669 @ X8_v26+C]
					vector3 = 0 * vector;
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
					((Transform)0).localScale = vector3;
					goto IL_050a;
				}
				while (obj38 != null);
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A02")]
	[Address(RVA = "0x1B23990", Offset = "0x1B1F990", Length = "0x108")]
	private void _0024FaNDBv()
	{
		if (_0024tWsJkc == 0)
		{
			return;
		}
		Transform[] array = _0024Ddqhbp;
		_0024tWsJkc = 0;
		if (_0024Ddqhbp == null)
		{
			goto IL_01cc;
		}
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = _0024Ddqhbp + 32;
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
			// not recovered: Unmanaged memory load: [v51 @ X24_v5+v121 @ X21_v6*8]
			if (!(UnityEngine.Object)0)
			{
				goto IL_0195;
			}
			// not recovered: Unmanaged memory load: [v51 @ X24_v5+v121 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v51 @ X24_v5+v121 @ X21_v6*8]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					if (gameObject.activeSelf)
					{
						// not recovered: Unmanaged memory load: [v51 @ X24_v5+v121 @ X21_v6*8]
						GameObject gameObject2 = ((Component)0).gameObject;
						if ((object)gameObject2 == null)
						{
							goto IL_01cc;
						}
						gameObject2.SetActive(value: false);
					}
					goto IL_0195;
				}
			}
			goto IL_01cc;
			IL_0195:
			obj = array.Length;
			obj3++;
			if ((nint)obj3 >= array.Length)
			{
				return;
			}
		}
		goto IL_01da;
		IL_01da:
		throw new IndexOutOfRangeException();
		IL_01cc:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01da;
	}

	[Token(Token = "0x6000A03")]
	[Address(RVA = "0x1B23A98", Offset = "0x1B1FA98", Length = "0x4")]
	private void Start()
	{
		_0024cVTbvV();
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0x1B23A9C", Offset = "0x1B1FA9C", Length = "0xF0")]
	private void _0024cVTbvV()
	{
		Vehicle[] array = all;
		_0024WaPOCk = false;
		if (all == null)
		{
			goto IL_017f;
		}
		object obj = array.Length;
		if (array.Length >= 1)
		{
			object obj2 = all + 32;
			object obj3 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj4 = !flag;
				if (obj4 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v61 @ X22_v5+v64 @ X21_v6*8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v61 @ X22_v5+v64 @ X21_v6*8]
					GameObject gameObject = ((Component)0).gameObject;
					if ((object)gameObject != null)
					{
						gameObject.SetActive(value: false);
						obj = array.Length;
						obj3++;
						if ((nint)obj3 < array.Length)
						{
							continue;
						}
						goto IL_00ec;
					}
				}
				goto IL_017f;
			}
			goto IL_018d;
		}
		goto IL_00ec;
		IL_017f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_018d;
		IL_018d:
		throw new IndexOutOfRangeException();
		IL_00ec:
		if (!sign)
		{
			goto IL_0178;
		}
		if ((object)sign != null)
		{
			GameObject gameObject2 = sign.gameObject;
			if ((object)gameObject2 != null)
			{
				gameObject2.SetActive(value: false);
				goto IL_0178;
			}
		}
		goto IL_017f;
		IL_0178:
		_0024FaNDBv();
	}

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0x1B23B8C", Offset = "0x1B1FB8C", Length = "0xD4")]
	private void _0024SwHrQB()
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		Vehicle[] array = all;
		_0024WaPOCk = true;
		if (all == null)
		{
			goto IL_00fe;
		}
		object obj5 = array.Length;
		if (array.Length < 1)
		{
			return;
		}
		object obj6 = all + 32;
		object obj7 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
			object obj8 = !flag;
			if (obj8 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v66 @ X22_v5+v68 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v66 @ X22_v5+v68 @ X21_v6*8]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: true);
					// not recovered: Unmanaged memory load: [v66 @ X22_v5+v68 @ X21_v6*8]
					((Vehicle)0)._0024nYntJP();
					obj5 = array.Length;
					obj7++;
					if ((nint)obj7 >= array.Length)
					{
						return;
					}
					continue;
				}
			}
			goto IL_00fe;
		}
		goto IL_010c;
		IL_010c:
		throw new IndexOutOfRangeException();
		IL_00fe:
		NullReferenceException ex = new NullReferenceException();
		goto IL_010c;
	}

	[Token(Token = "0x6000A07")]
	[Address(RVA = "0x1B23D74", Offset = "0x1B1FD74", Length = "0x440")]
	private unsafe RemotePlayer _0024HMkRiY(Vehicle _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v85 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		RemotePlayer result = null;
		bool flag7 = default;
		int num2;
		string text;
		int num3 = default;
		if (!flag2)
		{
			bool flag3 = (object)_1 == null;
			text = null;
			if (!flag3)
			{
				bool flag4 = obj3 == null;
				text = null;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v90 @ X19_v3 (UnityEngine.Object)+50]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v90 @ X19_v3 (UnityEngine.Object)+50]
					bool flag5 = (nint)0 == 0;
					text = null;
					if (!flag5)
					{
						object obj6 = obj5;
						// not recovered: Unmanaged memory load: [3CD5130]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v325 @ X8_v23+126]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v325 @ X8_v23+126]
						if ((nint)0 == 0)
						{
							goto IL_01aa;
						}
						// not recovered: Unmanaged memory load: [v325 @ X8_v23+90]
						object obj9 = (nint)0 + (nint)8;
						bool flag6 = flag7;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v394 @ X10_v38-8]
							float num = 0f - (float)obj7;
							// not recovered: Unmanaged memory load: [v394 @ X10_v38-8]
							if (0 == (nint)obj7)
							{
								break;
							}
							obj8--;
							num = (float)obj8 - 1f;
							bool flag8 = num == 0f;
							obj7 = obj9 + 16;
							flag7 = (nint)obj8 != 1;
							flag6 = flag7;
							obj9 = obj7;
							if (flag7)
							{
								continue;
							}
							goto IL_01aa;
						}
						object obj10 = obj6 + obj9;
						object obj11 = obj10 + 304;
						num2 = num3;
						flag7 = flag6;
						obj7 = obj9;
						goto IL_08fd;
					}
				}
			}
			goto IL_06c0;
		}
		goto IL_0874;
		IL_0686:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0694;
		IL_0b38:
		// not recovered: Unmanaged memory load: [v805 @ X0_v24+8]
		text = (string)0;
		// not recovered: Indirect call: [v805 @ X0_v24] (should have been resolved before IL gen)
		goto IL_0b74;
		IL_080c:
		// not recovered: Method not found @186D9C8
		num3 = 0;
		goto IL_0b38;
		IL_0874:
		return result;
		IL_0694:
		NullReferenceException ex2 = new NullReferenceException();
		object obj13 = default;
		object obj12 = (object)(&obj13);
		OutOfMemoryException ex3 = null;
		object obj14 = 0;
		num3 = num2;
		goto IL_06c0;
		IL_06c0:
		NullReferenceException ex4 = new NullReferenceException();
		NullReferenceException ex5;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			bool flag9 = (nint)text != 1;
			ex5 = ex4;
			if (flag9)
			{
				goto IL_0af1;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj15 = default;
			ex3 = (OutOfMemoryException)obj15;
		}
		goto IL_075e;
		IL_075e:
		result = null;
		goto IL_0acc;
		IL_0583:
		num2 = num3;
		goto IL_0678;
		IL_01aa:
		// not recovered: Method not found @186D9C8
		num2 = 0;
		goto IL_08fd;
		IL_08fd:
		// not recovered: Unmanaged memory load: [v433 @ X0_v39+8]
		text = (string)0;
		// not recovered: Indirect call: [v433 @ X0_v39] (should have been resolved before IL gen)
		object obj16 = default;
		if (obj16 == null)
		{
			goto IL_0678;
		}
		int num4 = _1._0024ybOVDY << 4;
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj18 = 0;
		object obj19 = num4 + 16;
		int num5 = obj19 | num3;
		int num6 = num5 & 0xFF;
		object obj20 = 0;
		object obj21 = obj16;
		object obj28 = default;
		UnityEngine.Object obj34 = default;
		while (true)
		{
			object obj22 = obj21;
			// not recovered: Unmanaged memory load: [v577 @ X8_v34+126]
			object obj23 = 0;
			// not recovered: Unmanaged memory load: [v577 @ X8_v34+126]
			if ((nint)0 == 0)
			{
				goto IL_0302;
			}
			// not recovered: Unmanaged memory load: [v577 @ X8_v34+90]
			object obj24 = (nint)0 + (nint)8;
			bool flag10 = flag7;
			object obj7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v730 @ X10_v33-8]
				float num = 0f - (float)obj17;
				// not recovered: Unmanaged memory load: [v730 @ X10_v33-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj23--;
				num = (float)obj23 - 1f;
				bool flag8 = num == 0f;
				obj7 = obj24 + 16;
				flag7 = (nint)obj23 != 1;
				flag10 = flag7;
				obj24 = obj7;
				if (flag7)
				{
					continue;
				}
				goto IL_0302;
			}
			object obj25 = obj22 + obj24;
			object obj26 = obj25 + 304;
			num3 = num2;
			flag7 = flag10;
			obj7 = obj24;
			goto IL_0977;
			IL_0977:
			// not recovered: Unmanaged memory load: [v775 @ X0_v49+8]
			text = (string)0;
			// not recovered: Indirect call: [v775 @ X0_v49] (should have been resolved before IL gen)
			object obj27 = obj28 & 1;
			bool flag11 = obj27 == null;
			obj12 = (object)(&obj13);
			ex3 = null;
			obj14 = 0;
			if (flag11)
			{
				break;
			}
			bool flag12 = obj16 == null;
			num2 = num3;
			if (flag12)
			{
				goto IL_0686;
			}
			object obj29 = obj16;
			// not recovered: Unmanaged memory load: [v808 @ X8_v37+126]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v808 @ X8_v37+126]
			if ((nint)0 == 0)
			{
				goto IL_044a;
			}
			// not recovered: Unmanaged memory load: [v808 @ X8_v37+90]
			object obj31 = (nint)0 + (nint)8;
			bool flag13 = flag7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v852 @ X10_v28-8]
				float num = 0f - (float)obj18;
				// not recovered: Unmanaged memory load: [v852 @ X10_v28-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj30--;
				num = (float)obj30 - 1f;
				bool flag8 = num == 0f;
				obj7 = obj31 + 16;
				flag7 = (nint)obj30 != 1;
				flag13 = flag7;
				obj31 = obj7;
				if (flag7)
				{
					continue;
				}
				goto IL_044a;
			}
			object obj32 = obj29 + obj31;
			object obj33 = obj32 + 304;
			flag7 = flag13;
			obj7 = obj31;
			goto IL_0a14;
			IL_0a14:
			// not recovered: Indirect call: [v866 @ X0_v52] (should have been resolved before IL gen)
			bool flag14 = obj34;
			bool flag15 = !flag14;
			text = null;
			if (!flag15)
			{
				bool flag16 = (object)obj34 == null;
				num2 = num3;
				text = null;
				if (flag16)
				{
					goto IL_0694;
				}
				// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+F8]
				float num = 0f - (float)num6;
				bool flag8 = num == 0f;
				// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+F8]
				flag7 = (nint)0 != num6;
				text = null;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+B8]
					bool flag17 = (nint)0 == 0;
					object obj35 = !flag17;
					text = null;
					if (obj35 != null)
					{
						bool flag18 = obj20 == null;
						object obj36 = !flag18;
						if (obj36 == null)
						{
							obj20 = 1;
						}
						// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+20]
						bool flag19 = WarNet._0024GBSkKC((string)0);
						bool flag20 = !flag19;
						object obj37 = !flag20;
						text = null;
						if (obj37 == null)
						{
							// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+20]
							text = (string)0;
							// not recovered: Unmanaged memory load: [v870 @ X0_v54 (UnityEngine.Object)+20]
							float num7 = ((PlayerNetwork)obj3)._0024sSclBt((string)0);
							num = num7 - 4f;
							flag8 = num == 0f;
							flag7 = !((double)num7 < 4.0);
							num3 = 0;
							if (!flag7)
							{
								goto IL_064c;
							}
						}
					}
				}
			}
			bool flag21 = obj16 == null;
			object obj38 = !flag21;
			num2 = num3;
			obj21 = obj16;
			if (obj38 != null)
			{
				continue;
			}
			goto IL_0583;
			IL_044a:
			// not recovered: Method not found @186D9C8
			num3 = 0;
			goto IL_0a14;
			IL_0302:
			// not recovered: Method not found @186D9C8
			num3 = 0;
			goto IL_0977;
		}
		goto IL_075e;
		IL_0acc:
		object obj39 = obj12;
		if (obj12 != null)
		{
			object obj40 = obj39;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj41 = 0;
			// not recovered: Unmanaged memory load: [v693 @ X8_v15+126]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v693 @ X8_v15+126]
			if ((nint)0 == 0)
			{
				goto IL_080c;
			}
			// not recovered: Unmanaged memory load: [v693 @ X8_v15+90]
			object obj43 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v790 @ X10_v12-8]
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
				goto IL_080c;
			}
			object obj44 = obj40 + obj43;
			object obj45 = obj44 + 304;
			goto IL_0b38;
		}
		goto IL_0b74;
		IL_0af1:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		RemotePlayer result2 = default;
		return result2;
		IL_0678:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0686;
		IL_064c:
		obj12 = (object)(&obj13);
		ex3 = null;
		obj14 = 0;
		num3 = 0;
		result = (RemotePlayer)obj34;
		goto IL_0acc;
		IL_0b74:
		bool flag22 = ex3 == null;
		object obj46 = !flag22;
		if (obj46 == null)
		{
			bool flag23 = obj14 == null;
			object obj47 = !flag23;
			OutOfMemoryException ex7 = ex3;
			if (obj47 == null)
			{
				goto IL_0874;
			}
		}
		else
		{
			OutOfMemoryException ex7 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		ex5 = ex8;
		goto IL_0af1;
	}

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x1B168D0", Offset = "0x1B128D0", Length = "0xA8")]
	public bool _0024PBLtFb(Vehicle _1, int _2)
	{
		bool flag = _0024zCAgYy == _1;
		if (flag && _0024vdeTze == _2)
		{
			return true;
		}
		RemotePlayer remotePlayer = ((Vehicles)flag)._0024HMkRiY(_1, _2);
		return remotePlayer;
	}

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x1B241B4", Offset = "0x1B201B4", Length = "0xC0")]
	public bool _0024SWruRt(Vector3 _1)
	{
		if ((bool)_0024zCAgYy)
		{
			Vehicle vehicle = _0024zCAgYy;
			if ((object)_0024zCAgYy == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			nint num = (nint)vehicle;
			// not recovered: Indirect jump: [v69 @ X8_v4 (Il2CppClass<Vehicle>)+2E0] (should have been resolved before IL gen)
		}
		return false;
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x1B15AD0", Offset = "0x1B11AD0", Length = "0xCC")]
	public bool _0024fsJbry(Vehicle _1, int _2)
	{
		RemotePlayer remotePlayer = _0024HMkRiY(_1, _2);
		if ((bool)remotePlayer)
		{
			if ((object)remotePlayer != null)
			{
				return Teams._0024pbHbyH(remotePlayer.Id);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x1B24274", Offset = "0x1B20274", Length = "0x160")]
	private bool _0024dQSjCt(Vehicle _1, out bool _2)
	{
		bool flag = _0024zCAgYy == _1;
		if (flag)
		{
			bool value = _0024vdeTze == 0;
			_2.m_value = value;
			bool flag2 = _0024vdeTze == 0;
			object obj = !flag2;
			if (obj == null)
			{
				goto IL_010f;
			}
		}
		else
		{
			_2.m_value = false;
		}
		RemotePlayer remotePlayer = ((Vehicles)flag)._0024HMkRiY(_1, 0);
		bool value2 = remotePlayer;
		_2.m_value = value2;
		bool flag3 = remotePlayer;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		bool result = false;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v205 @ X0_v16+98]
			object obj5 = 0;
			if ((bool)(UnityEngine.Object)obj5)
			{
				if (obj5 != null)
				{
					return ((PlayerNetwork)obj5)._0024yOjqiO;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_010f;
		}
		goto IL_0172;
		IL_010f:
		result = true;
		goto IL_0172;
		IL_0172:
		return result;
	}

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x1B243D4", Offset = "0x1B203D4", Length = "0x3DC")]
	private unsafe string _0024DbtWLS(Vehicle _1)
	{
		bool flag = _0024dQSjCt(_1, out var _);
		if (flag)
		{
			return ((Vehicles)flag)._0024eBNpgR;
		}
		RemotePlayer remotePlayer = ((Vehicles)flag)._0024HMkRiY(_1, 0);
		bool flag2 = remotePlayer;
		RemotePlayer remotePlayer2;
		string result;
		string text2;
		bool flag7 = default;
		string text;
		int num;
		if (flag2)
		{
			bool flag3 = (object)remotePlayer == null;
			num = 0;
			text = null;
			remotePlayer2 = remotePlayer;
			if (!flag3)
			{
				result = remotePlayer.Id;
				goto IL_06fe;
			}
		}
		else
		{
			text2 = ((Vehicles)flag2)._0024eBNpgR;
			// not recovered: Unmanaged memory load: [3CD4C58]
			remotePlayer2 = (RemotePlayer)0;
			nint num2 = (nint)remotePlayer2;
			// not recovered: Unmanaged memory load: [v317 @ X0_v40 (Il2CppClass<RemotePlayer>)+98]
			object obj = 0;
			bool flag4 = obj == null;
			num = 0;
			text = null;
			if (!flag4)
			{
				IEnumerable<string> enumerable = ((PlayerNetwork)obj)._0024RDPaOs;
				bool flag5 = enumerable == null;
				num = 0;
				text = null;
				if (!flag5)
				{
					nint num3 = (nint)enumerable;
					// not recovered: Unmanaged memory load: [3CD82A0]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [v375 @ X8_v25 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v375 @ X8_v25 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_01e0;
					}
					// not recovered: Unmanaged memory load: [v375 @ X8_v25 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
					object obj4 = (nint)0 + (nint)8;
					bool flag6 = flag7;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v478 @ X10_v35-8]
						object obj5 = 0 - obj2;
						// not recovered: Unmanaged memory load: [v478 @ X10_v35-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						obj3--;
						obj5 = obj3 - 1;
						bool flag8 = obj5 == null;
						obj2 = obj4 + 16;
						flag7 = (nint)obj3 != 1;
						flag6 = flag7;
						obj4 = obj2;
						if (flag7)
						{
							continue;
						}
						goto IL_01e0;
					}
					object obj6 = num3 + obj4;
					object obj7 = obj6 + 304;
					flag7 = flag6;
					obj2 = obj4;
					num = 0;
					goto IL_07af;
				}
			}
		}
		goto IL_0527;
		IL_068e:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_09a5;
		IL_0936:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_0527:
		NullReferenceException ex = new NullReferenceException();
		object obj8 = default;
		OutOfMemoryException ex3 = default;
		NullReferenceException ex2;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
		}
		else
		{
			bool flag9 = (nint)text != 1;
			ex2 = ex;
			if (flag9)
			{
				goto IL_0936;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj9 = default;
			ex3 = (OutOfMemoryException)obj9;
		}
		goto IL_05c5;
		IL_06fe:
		return result;
		IL_05c5:
		object obj11 = default;
		object obj10 = obj11;
		if (obj11 == null)
		{
			goto IL_0959;
		}
		object obj12 = obj10;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v382 @ X8_v13+126]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v382 @ X8_v13+126]
		if ((nint)0 == 0)
		{
			goto IL_068e;
		}
		// not recovered: Unmanaged memory load: [v382 @ X8_v13+90]
		object obj15 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v499 @ X10_v11-8]
			if (0 == (nint)obj13)
			{
				break;
			}
			obj14--;
			obj15 += 16;
			if ((nint)obj14 != 1)
			{
				continue;
			}
			goto IL_068e;
		}
		object obj16 = obj12 + obj15;
		object obj17 = obj16 + 304;
		goto IL_09a5;
		IL_0959:
		bool flag10 = ex3 == null;
		object obj18 = !flag10;
		if (obj18 == null)
		{
			bool flag11 = obj8 == null;
			object obj19 = !flag11;
			result = (string)(object)remotePlayer2;
			OutOfMemoryException ex4 = ex3;
			if (obj19 == null)
			{
				goto IL_06fe;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex2 = ex5;
		goto IL_0936;
		IL_09a5:
		// not recovered: Unmanaged memory load: [v541 @ X0_v22+8]
		text = (string)0;
		// not recovered: Indirect call: [v541 @ X0_v22] (should have been resolved before IL gen)
		goto IL_0959;
		IL_07af:
		// not recovered: Unmanaged memory load: [v528 @ X0_v43+8]
		text = (string)0;
		// not recovered: Indirect call: [v528 @ X0_v43] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CD82A8]
		object obj21 = 0;
		string text3 = text2;
		object obj22 = default;
		object obj29 = default;
		object obj30 = default;
		string text4 = default;
		while (true)
		{
			object obj2;
			if (obj22 != null)
			{
				object obj23 = obj22;
				// not recovered: Unmanaged memory load: [v604 @ X8_v32+126]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v604 @ X8_v32+126]
				if ((nint)0 == 0)
				{
					goto IL_0301;
				}
				// not recovered: Unmanaged memory load: [v604 @ X8_v32+90]
				object obj25 = (nint)0 + (nint)8;
				bool flag12 = flag7;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v651 @ X10_v30-8]
					object obj5 = 0 - obj20;
					// not recovered: Unmanaged memory load: [v651 @ X10_v30-8]
					if (0 == (nint)obj20)
					{
						break;
					}
					obj24--;
					obj5 = obj24 - 1;
					bool flag8 = obj5 == null;
					obj2 = obj25 + 16;
					flag7 = (nint)obj24 != 1;
					flag12 = flag7;
					obj25 = obj2;
					if (flag7)
					{
						continue;
					}
					goto IL_0301;
				}
				object obj26 = obj23 + obj25;
				object obj27 = obj26 + 304;
				flag7 = flag12;
				obj2 = obj25;
				goto IL_0837;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_04fb;
			IL_0837:
			// not recovered: Unmanaged memory load: [v666 @ X0_v51+8]
			text = (string)0;
			// not recovered: Indirect call: [v666 @ X0_v51] (should have been resolved before IL gen)
			object obj28 = obj29 & 1;
			bool flag13 = obj28 == null;
			obj11 = (object)(&obj30);
			ex3 = null;
			obj8 = 0;
			remotePlayer2 = (RemotePlayer)(object)text3;
			if (flag13)
			{
				break;
			}
			if (obj22 == null)
			{
				goto IL_04fb;
			}
			object obj31 = obj22;
			// not recovered: Unmanaged memory load: [v670 @ X8_v35+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v670 @ X8_v35+126]
			if ((nint)0 == 0)
			{
				goto IL_0436;
			}
			// not recovered: Unmanaged memory load: [v670 @ X8_v35+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag14 = flag7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v713 @ X10_v25-8]
				object obj5 = 0 - obj21;
				// not recovered: Unmanaged memory load: [v713 @ X10_v25-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj32--;
				obj5 = obj32 - 1;
				bool flag8 = obj5 == null;
				obj2 = obj33 + 16;
				flag7 = (nint)obj32 != 1;
				flag14 = flag7;
				obj33 = obj2;
				if (flag7)
				{
					continue;
				}
				goto IL_0436;
			}
			object obj34 = obj31 + obj33;
			object obj35 = obj34 + 304;
			flag7 = flag14;
			obj2 = obj33;
			goto IL_08da;
			IL_0436:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_08da;
			IL_08da:
			// not recovered: Unmanaged memory load: [v728 @ X0_v54+8]
			text = (string)0;
			// not recovered: Indirect call: [v728 @ X0_v54] (should have been resolved before IL gen)
			bool flag15 = text3 == null;
			text3 = text4;
			if (!flag15)
			{
				int num4 = string.CompareOrdinal(text4, text4);
				int num5 = (int)(num4 & 0x80000000L);
				bool flag16 = num5 == 0;
				num = 0;
				text = text4;
				if (!flag16)
				{
					num = 0;
					text = text4;
					text3 = text4;
				}
			}
			continue;
			IL_04fb:
			NullReferenceException ex7 = new NullReferenceException();
			obj11 = (object)(&obj30);
			ex3 = null;
			obj8 = 0;
			remotePlayer2 = (RemotePlayer)(object)text3;
			goto IL_0527;
			IL_0301:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_0837;
		}
		goto IL_05c5;
		IL_01e0:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_07af;
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x1B247B0", Offset = "0x1B207B0", Length = "0x160")]
	public static float _0024ZkpfdI(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		float result = 0f;
		if (!flag2)
		{
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v151 @ X8_v11+18]
					bool flag3 = (nint)0 < (nint)_1;
					object obj6 = !flag3;
					// not recovered: Unmanaged memory load: [v151 @ X8_v11+18]
					object obj7 = -_1;
					bool flag4 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag4;
					if (obj9 != null)
					{
						goto IL_0305;
					}
					// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
					object obj10 = (nint)0 + (nint)_1;
					// not recovered: Unmanaged memory load: [v219 @ X8_v12+20]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v219 @ X8_v12+20]
					bool flag5 = (nint)0 == 0;
					result = 0f;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [v141 @ X8_v13+38]
						bool flag6 = (UnityEngine.Object)0;
						bool flag7 = !flag6;
						object obj12 = !flag7;
						result = 0f;
						if (obj12 == null)
						{
							// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
							object obj13 = 0;
							// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v177 @ X8_v14+18]
								bool flag8 = (nint)0 < (nint)_1;
								object obj14 = !flag8;
								// not recovered: Unmanaged memory load: [v177 @ X8_v14+18]
								object obj15 = -_1;
								bool flag9 = obj15 == null;
								object obj16 = ~obj14;
								object obj17 = obj16 | flag9;
								if (obj17 != null)
								{
									goto IL_0305;
								}
								// not recovered: Unmanaged memory load: [v71 @ X20_v3 (UnityEngine.Object)+118]
								object obj18 = (nint)0 + (nint)_1;
								// not recovered: Unmanaged memory load: [v225 @ X8_v15+20]
								object obj19 = 0;
								// not recovered: Unmanaged memory load: [v225 @ X8_v15+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v142 @ X8_v16+30]
									nint num = 0;
									// not recovered: Unmanaged memory load: [A1DCDC]
									bool flag10 = num < 0;
									result = 0f;
									if (!flag10)
									{
										// not recovered: Unmanaged memory load: [v142 @ X8_v16+30]
										nint num2 = 0;
										// not recovered: Unmanaged memory load: [A1DBC0]
										object obj20 = num2 + 0;
										float num3 = (float)obj20;
										// not recovered: Unmanaged memory load: [A1DE60]
										result = num3 / 0f;
									}
									goto IL_0322;
								}
							}
							goto IL_02f7;
						}
					}
					goto IL_0322;
				}
			}
			goto IL_02f7;
		}
		goto IL_0322;
		IL_0305:
		throw new IndexOutOfRangeException();
		IL_0322:
		return result;
		IL_02f7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0305;
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x1B24910", Offset = "0x1B20910", Length = "0x5A4")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag2;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_0880;
			}
			// not recovered: Unmanaged memory load: [v83 @ X20_v4 (UnityEngine.Object)+110]
			if ((nint)0 == 1)
			{
				// not recovered: Unmanaged memory load: [v83 @ X20_v4 (UnityEngine.Object)+114]
				object obj5 = -mapIndex;
				bool flag = obj5 == null;
				flag2 = flag;
				goto IL_089a;
			}
		}
		flag2 = false;
		goto IL_089a;
		IL_0880:
		NullReferenceException ex = new NullReferenceException();
		goto IL_088e;
		IL_01e1:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj6 = 0;
		if ((bool)_0024zCAgYy)
		{
			_0024GSzxeE();
		}
		float deltaTime = Time.deltaTime;
		object obj7 = obj6;
		Vehicle[] array = all;
		if (all == null)
		{
			goto IL_0880;
		}
		// not recovered: Unmanaged memory load: [v256 @ X0_v25+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj9 = 0;
		object obj10 = 0;
		object obj18 = default;
		UnityEngine.Object obj22 = default;
		object obj32 = default;
		while (true)
		{
			float[] array2;
			float time2;
			double num3;
			bool _3;
			UnityEngine.Object obj23;
			if ((nint)obj10 < array.Length)
			{
				bool flag3 = (nint)obj10 < array.Length;
				object obj11 = !flag3;
				if (obj11 != null)
				{
					break;
				}
				object obj12 = (object)array + obj10;
				// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
				Vehicle vehicle = (Vehicle)0;
				// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
				bool flag4 = _0024dQSjCt((Vehicle)0, out var _);
				Vehicle vehicle2 = _0024zCAgYy;
				// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
				bool _2;
				if (vehicle2 == (UnityEngine.Object)0)
				{
					bool flag5 = _0024vdeTze == 0;
					_2 = flag5;
				}
				else
				{
					_2 = false;
				}
				// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
				if ((nint)0 != 0)
				{
					bool flag6 = !_;
					bool flag7 = !flag6;
					// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
					((Vehicle)0)._0024WnHxMn(deltaTime, flag4, _2, flag7);
					bool flag8 = !flag4;
					bool flag9 = flag7;
					if (!flag8)
					{
						bool flag10 = (byte)(~(vehicle._0024tZgcUi ? 1u : 0u)) != 0;
						object obj13 = !flag10;
						flag9 = flag7;
						if (obj13 == null)
						{
							bool flag11 = vehicle._0024IfvPZG < 0f;
							object obj14 = !flag11;
							bool flag12 = vehicle._0024IfvPZG == 0f;
							object obj15 = !flag12;
							object obj16 = obj14 & obj15;
							flag9 = flag7;
							if (obj16 == null)
							{
								nint num = (nint)vehicle;
								// not recovered: Indirect call: [v676 @ X8_v42 (Il2CppClass<Vehicle>)+290] (should have been resolved before IL gen)
								object obj17 = obj18 & 1;
								bool flag13 = obj17 == null;
								object obj19 = !flag13;
								flag9 = flag7;
								if (obj19 == null)
								{
									// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
									_0024BzbLRL((Vehicle)0, vehicle._0024ibBCrg, _3: true);
									flag9 = true;
								}
							}
						}
					}
					Vehicle vehicle3 = _0024zCAgYy;
					// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
					if (vehicle3 == (UnityEngine.Object)0)
					{
						_0024CQxJBo();
						object obj20 = obj9;
						// not recovered: Unmanaged memory load: [v701 @ X8_v39+98]
						object obj21 = 0;
						if (obj21 == null)
						{
							goto IL_0880;
						}
						((Player)obj21)._0024kfgjds();
					}
					// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
					_0024zIdTaq((Vehicle)0, deltaTime);
					Vehicle vehicle4 = _0024zCAgYy;
					// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
					if (vehicle4 == (UnityEngine.Object)0)
					{
						Vehicle vehicle5 = _0024zCAgYy;
						if ((object)_0024zCAgYy == null)
						{
							goto IL_0880;
						}
						nint num2 = (nint)vehicle5;
						// not recovered: Indirect call: [v710 @ X8_v34 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
						// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
						Transform transform = ((Component)0).transform;
						bool flag14 = obj22 != transform;
						bool flag15 = !flag14;
						obj23 = obj22;
						if (!flag15)
						{
							_0024CQxJBo();
							object obj24 = obj9;
							// not recovered: Unmanaged memory load: [v748 @ X8_v36+98]
							object obj25 = 0;
							if (obj25 == null)
							{
								goto IL_0880;
							}
							((Player)obj25)._0024kfgjds();
							obj23 = obj22;
						}
					}
					if (flag4 && (bool)(UnityEngine.Object)obj8)
					{
						float time = Time.time;
						array2 = _0024BkcXhz;
						if (_0024BkcXhz == null)
						{
							goto IL_0880;
						}
						bool flag16 = (nint)obj10 < array2.Length;
						object obj26 = !flag16;
						if (obj26 != null)
						{
							break;
						}
						object obj27 = (object)_0024BkcXhz + obj10;
						obj23 = (UnityEngine.Object)(obj27 + 32);
						num3 = (double)obj23;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)time) >= System.Runtime.CompilerServices.Unsafe.As<UnityEngine.Object, UIntPtr>(ref obj23))
						{
							if (_)
							{
								time2 = Time.time;
							}
							else
							{
								object obj28 = vehicle._0024ihHDYM * vehicle._0024ihHDYM;
								// not recovered: Unmanaged memory load: [v189 @ X22_v5 (Vehicle)+E0]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [v189 @ X22_v5 (Vehicle)+E0]
								object obj29 = num4 * 0;
								object obj30 = obj28 + obj29;
								object obj31 = obj30 + obj32;
								time2 = Time.time;
								// not recovered: Unmanaged memory load: [A1DBBC]
								if ((nint)obj31 <= 0)
								{
									num3 = 1.0;
									_3 = false;
									goto IL_09b8;
								}
							}
							num3 = 1.0 / (double)sendRate;
							_3 = true;
							goto IL_09b8;
						}
					}
					goto IL_07d0;
				}
				goto IL_0880;
			}
			bool flag17 = _0024zCAgYy;
			bool flag18 = !flag17;
			object obj33 = !flag18;
			if (obj33 == null)
			{
				_0024ddYlKm(deltaTime);
			}
			_0024IlDMCZ();
			return;
			IL_09b8:
			bool flag19 = (nint)obj10 < array2.Length;
			object obj34 = !flag19;
			if (obj34 != null)
			{
				break;
			}
			float num5 = time2 + (float)num3;
			obj23 = (UnityEngine.Object)num5;
			// not recovered: Unmanaged memory load: [v609 @ X8_v24+20]
			_0024DdVxdx((Vehicle)0, _3);
			goto IL_07d0;
			IL_07d0:
			array = all;
			obj10++;
			bool flag20 = all == null;
			object obj35 = !flag20;
			if (obj35 != null)
			{
				continue;
			}
			goto IL_0880;
		}
		goto IL_088e;
		IL_01d1:
		_0024YoYunR(_1: false);
		goto IL_01e1;
		IL_088e:
		throw new IndexOutOfRangeException();
		IL_089a:
		_0024qOOWXQ();
		bool flag21 = _0024WaPOCk;
		if (_0024WaPOCk != flag2)
		{
			if ((bool)_0024zCAgYy)
			{
				_0024YoYunR(_1: false);
			}
			if (flag2)
			{
				_0024SwHrQB();
			}
			else
			{
				_0024cVTbvV();
			}
			flag21 = _0024WaPOCk;
		}
		if (!flag21)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj36 = 0;
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [v510 @ X0_v13+98]
		object obj38 = 0;
		UnityEngine.Object obj39 = (UnityEngine.Object)obj38;
		if ((bool)_0024zCAgYy)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj40 = 0;
			object obj41 = obj40;
			// not recovered: Unmanaged memory load: [v559 @ X0_v84+98]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v561 @ X8_v49+10]
			object obj43 = 0 & 0x80000000L;
			bool flag22 = obj43 == null;
			object obj44 = !flag22;
			if (obj44 != null)
			{
				goto IL_01d1;
			}
			if ((bool)(UnityEngine.Object)obj38)
			{
				if (obj38 == null)
				{
					goto IL_0880;
				}
				// not recovered: Unmanaged memory load: [v282 @ X20_v9 (UnityEngine.Object)+E0]
				if ((nint)0 != 0)
				{
					goto IL_01d1;
				}
			}
		}
		goto IL_01e1;
	}

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x1B25998", Offset = "0x1B21998", Length = "0x228")]
	private void _0024GSzxeE()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		if (!flag)
		{
			return;
		}
		float num10;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v79 @ X20_v3 (UnityEngine.Object)+118]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X20_v3 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v153 @ X8_v11+20]
				if ((nint)0 == 0)
				{
					return;
				}
				RemotePlayer remotePlayer = ((Vehicles)flag)._0024HMkRiY(_0024zCAgYy, _0024vdeTze);
				bool flag2 = remotePlayer;
				if (flag2)
				{
					if ((object)remotePlayer == null)
					{
						goto IL_0326;
					}
					string strB = ((Vehicles)flag2)._0024eBNpgR;
					int num = string.CompareOrdinal(remotePlayer.Id, strB);
					int num2 = (int)(num & 0x80000000L);
					bool flag3 = num2 == 0;
					flag2 = (byte)num != 0;
					if (!flag3)
					{
						float time = Time.time;
						float num3 = time - _0024bwJvru;
						bool flag4 = (double)num3 < 4.0;
						flag2 = false;
						if (flag4)
						{
							goto IL_0319;
						}
					}
				}
				if (_0024buwxHn())
				{
					float time2 = Time.time;
					float num4 = time2 - _0024bwJvru;
					// not recovered: Unmanaged memory load: [A1DF3C]
					if (num4 > 0f)
					{
						float deltaTime = Time.deltaTime;
						float num5 = _0024zMDPUD + deltaTime;
						float num6 = num5;
						// not recovered: Unmanaged memory load: [A1DF3C]
						float num7 = num6 * 0f;
						_0024zMDPUD = num5;
						float num8 = num7 / exitHold;
						float num9 = num8;
						// not recovered: Unmanaged memory load: [A1DDC8]
						float _ = num9 + 0f;
						// not recovered: Unmanaged memory load: [A1DE4C]
						GunHands._0024HuNPDX(1, _, 0f);
						num10 = _0024zMDPUD;
						goto IL_034d;
					}
				}
				_0024zMDPUD = 0f;
				num10 = 0f;
				goto IL_034d;
			}
		}
		goto IL_0326;
		IL_034d:
		if (!(num10 < exitHold))
		{
			// not recovered: Unmanaged memory load: [3CDB970]
			object _2 = 0;
			_0024zMDPUD = 0f;
			_0024YRJEHg((string)_2);
			// not recovered: Unmanaged memory load: [3CDB968]
			object _3 = 0;
			ScreenNote._0024BFwJsB((string)_3);
			goto IL_0319;
		}
		return;
		IL_0319:
		_0024YoYunR(_1: true);
		return;
		IL_0326:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x1B282D8", Offset = "0x1B242D8", Length = "0xA4")]
	private static bool _0024buwxHn()
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		bool result = false;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v96 @ X8_v6+40]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value);
			bool flag3 = !value;
			object obj4 = !flag3;
			result = (byte)((flag2 & obj4) ? 1 : 0) != 0;
		}
		return result;
	}

	[Token(Token = "0x6000A12")]
	[Address(RVA = "0x1B24EB4", Offset = "0x1B20EB4", Length = "0x3D4")]
	private void _0024qOOWXQ()
	{
		object obj;
		UnityEngine.Object obj2;
		bool flag2;
		if (_0024vnTxuA)
		{
			bool flag = ringMaterial;
			obj = this + 304;
			obj2 = _0024QnbVNa;
			flag2 = flag;
		}
		else
		{
			obj = this + 304;
			obj2 = _0024QnbVNa;
			flag2 = false;
		}
		if (!obj2)
		{
			Camera main = Camera.main;
			if (!flag2 || !main)
			{
				return;
			}
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj3 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj4 = default;
			UnityEngine.Object.Destroy(obj4);
			// not recovered: Unmanaged memory load: [3CDB958]
			object obj5 = 0;
			gameObject.name = (string)obj5;
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			Transform parent = main.transform;
			transform.SetParent(parent, worldPositionStays: false);
			Transform transform2 = gameObject.transform;
			transform2.localPosition = ringSpot;
			Transform transform3 = gameObject.transform;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v423 @ X8_v10+98]
			object obj8 = 0;
			Vector3 forward = default;
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
			// not recovered: Unmanaged memory load: [v258 @ X8_v11+18]
			transform3.localRotation = (Quaternion)0;
			Transform transform4 = gameObject.transform;
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v427 @ X8_v12+98]
			object obj10 = 0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [v431 @ X8_v13+C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v258 @ X8_v11+18]
			Vector3 localScale = (Vector3)(num * 0);
			// not recovered: Unmanaged memory load: [v431 @ X8_v13+14]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DBD8]
			object obj11 = num2 * 0;
			transform4.localScale = localScale;
			// not recovered: Unmanaged memory load: [3CD48E8]
			object obj12 = 0;
			// not recovered: Method not found @1E8AD04
			object obj13 = default;
			obj = obj13;
			// not recovered: Method not found @1833880
			((Renderer)obj).sharedMaterial = ringMaterial;
			_0024QnbVNa.shadowCastingMode = ShadowCastingMode.Off;
			// not recovered: Unmanaged memory load: [3CD4988]
			object obj14 = 0;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			object obj15 = this + 312;
			_0024lYbnUx = materialPropertyBlock;
			// not recovered: Method not found @1833880
		}
		bool flag3 = ((Renderer)obj).enabled;
		if (flag2 != flag3)
		{
			((Renderer)obj).enabled = flag2;
		}
		if (!flag2)
		{
			return;
		}
		float num3 = _0024zMDPUD / exitHold;
		bool flag4 = num3 < 0f;
		float value = 0f;
		if (!flag4)
		{
			bool flag5 = !((double)num3 > 1.0);
			value = num3;
			if (!flag5)
			{
				value = 1f;
			}
		}
		// not recovered: Unmanaged memory load: [3CDB960]
		object obj16 = 0;
		_0024lYbnUx.SetFloat((string)obj16, value);
		double num4 = (double)_0024zMDPUD * 8.0;
		bool flag6 = num4 < 0.0;
		float value2 = 0f;
		if (!flag6)
		{
			bool flag7 = !(num4 > 1.0);
			value2 = (float)num4;
			if (!flag7)
			{
				value2 = 1f;
			}
		}
		// not recovered: Unmanaged memory load: [3CD5C00]
		object obj17 = 0;
		_0024lYbnUx.SetFloat((string)obj17, value2);
		((Renderer)obj).SetPropertyBlock(_0024lYbnUx);
	}

	[Token(Token = "0x6000A13")]
	[Address(RVA = "0x1B26128", Offset = "0x1B22128", Length = "0x5E4")]
	private void _0024zIdTaq(Vehicle _1, float _2)
	{
		Vehicle.Seat[] seats = _1.seats;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		int _3 = 0;
		float num = _2;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		Vehicles vehicles = this;
		int num2 = 0;
		object obj12 = default;
		Transform transform = default;
		Vector3 vector2 = default;
		while (true)
		{
			bool flag = num2 < seats.Length;
			object obj6 = !flag;
			if (num2 >= seats.Length)
			{
				return;
			}
			if (obj6 != null)
			{
				break;
			}
			object obj7 = seats + num2;
			// not recovered: Unmanaged memory load: [v571 @ X8_v8+20]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v386 @ X8_v9+48]
			UnityEngine.Object obj9 = (UnityEngine.Object)0;
			bool flag2 = obj3 == null;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v386 @ X8_v9+48]
			if (!(UnityEngine.Object)0)
			{
				goto IL_08e2;
			}
			bool flag3 = vehicles._0024zCAgYy == _1;
			if (flag3 && vehicles._0024vdeTze == num2)
			{
				nint num3 = (nint)_1;
				// not recovered: Indirect call: [v649 @ X8_v36 (Il2CppClass<Vehicle>)+3E0] (should have been resolved before IL gen)
				object obj11 = obj12 & 1;
				if (obj11 != null)
				{
					bool flag4 = obj5 == null;
					object obj13 = !flag4;
					if (obj13 == null)
					{
						obj5 = 1;
					}
				}
				else
				{
					bool flag5 = obj5 == null;
					object obj14 = !flag5;
					if (obj14 == null)
					{
						obj5 = 1;
					}
					object obj15 = obj;
					// not recovered: Unmanaged memory load: [v351 @ X0_v70+98]
					object obj16 = 0;
					object obj17 = obj16;
					// not recovered: Unmanaged memory load: [v388 @ X8_v73+118]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v335 @ X22_v14+18]
					if ((nint)0 >= (nint)1)
					{
						// not recovered: Unmanaged memory load: [v335 @ X22_v14+18]
						object obj19 = 0 & 0xFFFFFFFFL;
						object obj20 = obj18 + 32;
						object obj21 = 0;
						while (true)
						{
							bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19);
							object obj22 = !flag6;
							if (obj22 != null)
							{
								break;
							}
							Vehicles vehicles2 = vehicles;
							// not recovered: Unmanaged memory load: [v574 @ X25_v18+v588 @ X23_v18*8]
							vehicles2._0024bEPrUw((GunHands._0024ZSYPRu)0);
							// not recovered: Unmanaged memory load: [v335 @ X22_v14+18]
							obj19 = 0;
							obj21++;
							object obj23 = obj21;
							// not recovered: Unmanaged memory load: [v335 @ X22_v14+18]
							if ((nint)obj23 < 0)
							{
								continue;
							}
							goto IL_0986;
						}
						break;
					}
				}
				goto IL_0986;
			}
			RemotePlayer remotePlayer = ((Vehicles)flag3)._0024HMkRiY(_1, num2);
			if ((bool)remotePlayer)
			{
				// not recovered: Unmanaged memory load: [v386 @ X8_v9+48]
				bool flag7 = (nint)0 == 0;
				object obj24 = !flag7;
				if (obj24 == null)
				{
					goto IL_089d;
				}
			}
			else
			{
				nint num4 = (nint)obj9;
				// not recovered: Indirect call: [v746 @ X8_v34 (Il2CppClass<UnityEngine.Object>)+1E0] (should have been resolved before IL gen)
			}
			object obj25 = 0;
			UnityEngine.Object obj26 = null;
			goto IL_0ab4;
			IL_089d:
			throw new NullReferenceException();
			IL_09c9:
			float num5;
			float num7;
			object obj27;
			object obj28;
			if (num5 > 0f)
			{
				float num6 = num7 / num5;
				float num8 = (float)obj27 / num5;
				float num9 = (float)obj28 / num5;
				num = num5;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj29 = 0;
				object obj30 = obj29;
				// not recovered: Unmanaged memory load: [v881 @ X8_v55+98]
				object obj31 = 0;
				float num6 = (float)obj31;
				// not recovered: Unmanaged memory load: [v882 @ X8_v56+4]
				float num8 = 0f;
				// not recovered: Unmanaged memory load: [v882 @ X8_v56+8]
				float num9 = 0f;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			obj = 0;
			// not recovered: Unmanaged memory load: [3CD4C58]
			obj2 = 0;
			nint num10 = (nint)_1;
			// not recovered: Indirect call: [v398 @ X8_v50 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
			Vector3 vector = transform.TransformVector(_0024znzSio);
			nint num11 = (nint)obj9;
			// not recovered: Indirect call: [v777 @ X8_v52 (Il2CppClass<UnityEngine.Object>)+1F0] (should have been resolved before IL gen)
			obj26 = (UnityEngine.Object)1;
			goto IL_0ab4;
			IL_0ab4:
			nint num12 = (nint)obj9;
			vector2 = _1._0024ihHDYM;
			nint num13 = (nint)(obj25 & 1);
			// not recovered: Unmanaged memory load: [v640 @ X8_v14 (Il2CppClass<UnityEngine.Object>)+208]
			int num14 = 0;
			// not recovered: Indirect call: [v640 @ X8_v14 (Il2CppClass<UnityEngine.Object>)+200] (should have been resolved before IL gen)
			if ((object)obj26 != null)
			{
				num = Time.time;
				bool flag8 = num < _0024euVQWv;
				vector2 = (Vector3)_0024euVQWv;
				vehicles = this;
				if (!flag8)
				{
					float time = Time.time;
					float num15 = time;
					// not recovered: Unmanaged memory load: [A1DBD8]
					num = (_0024euVQWv = num15 + 0f);
					bool flag9 = obj4 == null;
					object obj32 = !flag9;
					if (obj32 == null)
					{
						obj4 = 1;
					}
					object obj33 = obj2;
					// not recovered: Unmanaged memory load: [v940 @ X0_v22+98]
					object obj34 = 0;
					obj26 = (UnityEngine.Object)obj34;
					bool flag10 = (UnityEngine.Object)obj34;
					bool flag11 = !flag10;
					vector2 = (Vector3)_0024euVQWv;
					vehicles = this;
					if (!flag11)
					{
						byte[] array = _0024WpGVoB;
						array[0] = 36;
						byte[] array2 = _0024WpGVoB;
						array2[1] = (byte)_1._0024ybOVDY;
						byte[] array3 = _0024WpGVoB;
						bool flag12 = array3.Length < 2;
						object obj35 = !flag12;
						object obj36 = array3.Length - 2;
						bool flag13 = obj36 == null;
						object obj37 = ~obj35;
						object obj38 = obj37 | flag13;
						if (obj38 != null)
						{
							break;
						}
						array3[2] = (byte)num2;
						// not recovered: Unmanaged memory load: [v292 @ X24_v6 (UnityEngine.Object)+BC]
						float _4 = 0f / 1.1274813E+09f;
						_0024TmZZhn(ref _3, _4);
						// not recovered: Unmanaged memory load: [v292 @ X24_v6 (UnityEngine.Object)+C0]
						num = 0f / 1.1274813E+09f;
						_0024TmZZhn(ref _3, num);
						byte[] array4 = _0024WpGVoB;
						int num16 = _3 + 1;
						bool flag14 = _3 < array4.Length;
						object obj39 = !flag14;
						if (obj39 != null)
						{
							break;
						}
						object obj40 = array4 + _3;
						// not recovered: Unmanaged memory load: [v292 @ X24_v6 (UnityEngine.Object)+C4]
						_ = 0;
						((PlayerNetwork)obj34)._0024lwBgJM(_3: ++_0024SOsSXV, _1: _0024WpGVoB, _2: num16);
						_3 = num16;
						vector2 = (Vector3)_0024euVQWv;
						float num6 = 1.1274813E+09f;
						num13 = num16;
						vehicles = this;
					}
				}
			}
			else
			{
				num = _2;
				vehicles = this;
			}
			goto IL_08e2;
			IL_08e2:
			seats = _1.seats;
			num2++;
			bool flag15 = _1.seats == null;
			object obj41 = !flag15;
			if (obj41 != null)
			{
				continue;
			}
			goto IL_089d;
			IL_0986:
			Vector3 vector3 = (Vector3)obj;
			// not recovered: Unmanaged memory load: [v836 @ X0_v54 (UnityEngine.Vector3)+98]
			object obj42 = 0;
			GunHands gunHands = (GunHands)obj42;
			GunHands._0024ZSYPRu[] hands = gunHands.hands;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj43 = 0;
			object obj44 = obj43;
			// not recovered: Unmanaged memory load: [v781 @ X8_v46+98]
			object obj45 = 0;
			object obj46 = hands.Length;
			num7 = (float)obj45;
			// not recovered: Unmanaged memory load: [v834 @ X9_v29+4]
			obj27 = 0;
			// not recovered: Unmanaged memory load: [v834 @ X9_v29+8]
			obj28 = 0;
			if (hands.Length >= 1)
			{
				obj25 = 0;
				num5 = 0f;
				object obj47 = 0;
				while (true)
				{
					bool flag16 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj46);
					object obj48 = !flag16;
					if (obj48 != null)
					{
						break;
					}
					object obj49 = (object)hands + obj47;
					// not recovered: Unmanaged memory load: [v390 @ X8_v58+20]
					GunHands._0024ZSYPRu obj50 = (GunHands._0024ZSYPRu)0;
					if (~(obj50._0024xEToiG ? 1u : 0u) == 0)
					{
						vehicles = (Vehicles)obj50._0024hlTGix;
						Vector3 vector4 = gunHands._0024edQxcJ(obj50);
						nint num17 = (nint)obj9;
						// not recovered: Unmanaged memory load: [v944 @ X8_v62 (Il2CppClass<UnityEngine.Object>)+190]
						obj45 = 0;
						// not recovered: Indirect call: [v944 @ X8_v62 (Il2CppClass<UnityEngine.Object>)+190] (should have been resolved before IL gen)
						vector3 = gunHands._0024edQxcJ(obj50);
						num7 += num;
						obj27 += vector2;
						object obj51 = obj28;
						// not recovered: Unmanaged memory load: [_1 @ X1 (Vehicle)+E0]
						obj28 = obj51 + 0;
						num5++;
						if (~(obj50._0024Sksjvb ? 1u : 0u) == 0)
						{
							nint num18 = (nint)obj9;
							// not recovered: Unmanaged memory load: [v935 @ X8_v64 (Il2CppClass<UnityEngine.Object>)+1B0]
							obj45 = 0;
							// not recovered: Indirect call: [v935 @ X8_v64 (Il2CppClass<UnityEngine.Object>)+1B0] (should have been resolved before IL gen)
							obj25 = vector3 | obj25;
						}
					}
					obj46 = hands.Length;
					obj47++;
					if ((nint)obj47 < hands.Length)
					{
						continue;
					}
					goto IL_09c9;
				}
				break;
			}
			obj25 = 0;
			num5 = 0f;
			goto IL_09c9;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A14")]
	[Address(RVA = "0x1B28748", Offset = "0x1B24748", Length = "0x5C4")]
	public bool _0024YdsBBn(GunHands._0024ZSYPRu _1, Quaternion _2)
	{
		int _4;
		float _5;
		float _6;
		object obj6;
		object obj7;
		Vector3 vector;
		object obj9 = default;
		UnityEngine.Object obj15;
		if (~(_0024WaPOCk ? 1u : 0u) == 0)
		{
			if ((bool)_0024zCAgYy)
			{
				Vehicle vehicle = _0024zCAgYy;
				if ((object)_0024zCAgYy != null)
				{
					Vehicle.Seat[] seats = vehicle.seats;
					if (vehicle.seats != null)
					{
						bool flag = _0024vdeTze < seats.Length;
						object obj = !flag;
						if (obj != null)
						{
							goto IL_0919;
						}
						if (_1 != null)
						{
							object obj2 = vehicle.seats + _0024vdeTze;
							nint num = (nint)vehicle;
							// not recovered: Unmanaged memory load: [v516 @ X8_v42+20]
							object obj3 = 0;
							// not recovered: Indirect call: [v432 @ X9_v11 (Il2CppClass<Vehicle>)+3B0] (should have been resolved before IL gen)
							object obj5 = default;
							object obj4 = obj5 & 1;
							if (obj4 != null)
							{
								// not recovered: Unmanaged memory load: [3CDB9B8]
								object _3 = 0;
								_0024YRJEHg((string)_3);
								_4 = _1._0024hlTGix;
								// not recovered: Unmanaged memory load: [A1D90C]
								_5 = 0f;
								// not recovered: Unmanaged memory load: [A1DDC8]
								_6 = 0f;
								goto IL_0940;
							}
							if (_0024vdeTze != 0)
							{
								// not recovered: Unmanaged memory load: [v516 @ X8_v42+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
									bool flag2 = (UnityEngine.Object)0;
									Vehicle vehicle2 = _0024zCAgYy;
									if (flag2)
									{
										if ((object)_0024zCAgYy != null)
										{
											nint num2 = (nint)vehicle2;
											// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
											obj6 = 0;
											// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
											obj7 = 0;
											vector = _1._0024qEJIHU;
											// not recovered: Indirect call: [v480 @ X8_v53 (Il2CppClass<Vehicle>)+2F0] (should have been resolved before IL gen)
											object obj8 = obj9 & 1;
											bool flag3 = obj8 == null;
											object obj10 = !flag3;
											if (obj10 != null)
											{
												goto IL_0603;
											}
											Vehicle vehicle3 = _0024zCAgYy;
											if ((object)_0024zCAgYy != null)
											{
												nint num3 = (nint)vehicle3;
												// not recovered: Indirect call: [v481 @ X8_v59 (Il2CppClass<Vehicle>)+3E0] (should have been resolved before IL gen)
												object obj12 = default;
												object obj11 = obj12 & 1;
												if (obj11 == null)
												{
													goto IL_0603;
												}
												// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
												object obj13 = 0;
												// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
												if ((nint)0 != 0)
												{
													object obj14 = obj13;
													// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
													obj6 = 0;
													// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
													obj7 = 0;
													vector = _1._0024qEJIHU;
													// not recovered: Indirect call: [v698 @ X8_v60+180] (should have been resolved before IL gen)
													UnityEngine.Object obj16 = default;
													obj15 = obj16;
													goto IL_0982;
												}
											}
										}
									}
									else if ((object)_0024zCAgYy != null)
									{
										nint num4 = (nint)vehicle2;
										// not recovered: Indirect call: [v184 @ X8_v52 (Il2CppClass<Vehicle>)+2F0] (should have been resolved before IL gen)
										object obj18 = default;
										object obj17 = obj18 & 1;
										bool flag4 = obj17 == null;
										object obj19 = !flag4;
										if (obj19 != null)
										{
											goto IL_07f4;
										}
										goto IL_08fd;
									}
								}
							}
							else
							{
								Vehicle vehicle4 = _0024zCAgYy;
								if ((object)_0024zCAgYy != null)
								{
									nint num5 = (nint)vehicle4;
									// not recovered: Indirect call: [v183 @ X8_v50 (Il2CppClass<Vehicle>)+1E0] (should have been resolved before IL gen)
									object obj21 = default;
									object obj20 = obj21 & 1;
									bool flag5 = obj20 == null;
									object obj22 = !flag5;
									if (obj22 != null)
									{
										goto IL_07f4;
									}
									goto IL_08fd;
								}
							}
						}
					}
				}
				goto IL_090b;
			}
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v160 @ X0_v21+98]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v513 @ X8_v17+10]
			object obj26 = 0 & 0x80000000L;
			bool flag6 = obj26 == null;
			object obj27 = !flag6;
			if (obj27 == null)
			{
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj28 = 0;
				object obj29 = obj28;
				// not recovered: Unmanaged memory load: [v563 @ X0_v26+98]
				object obj30 = 0;
				if ((bool)(UnityEngine.Object)obj30)
				{
					object obj31 = obj28;
					// not recovered: Unmanaged memory load: [v162 @ X0_v31+98]
					object obj32 = 0;
					object obj33 = obj32;
					if (obj32 == null)
					{
						goto IL_090b;
					}
					// not recovered: Unmanaged memory load: [v477 @ X8_v28+E0]
					bool flag7 = (nint)0 == 0;
					object obj34 = !flag7;
					if (obj34 == null)
					{
						bool flag8 = TeleportFade._0024ZMneaX;
						bool flag9 = !flag8;
						object obj35 = !flag9;
						if (obj35 == null)
						{
							if (_1 != null)
							{
								Vehicle vehicle5 = _0024dimbue(_1._0024qEJIHU, 0f, out var _7);
								if ((bool)vehicle5)
								{
									_0024ZAvdOq(vehicle5, _7, _1._0024hlTGix);
									bool flag10 = _7 == 0;
									object obj36 = !flag10;
									if (obj36 != null)
									{
										goto IL_0839;
									}
									if ((object)vehicle5 != null)
									{
										nint num6 = (nint)vehicle5;
										// not recovered: Indirect call: [v736 @ X8_v35 (Il2CppClass<Vehicle>)+1E0] (should have been resolved before IL gen)
										object obj37 = default;
										bool flag11 = (byte)(obj37 & 1) != 0;
										_1._0024xEToiG = flag11;
										return true;
									}
								}
								else
								{
									Vehicle vehicle6 = _0024dimbue(_1._0024qEJIHU, 0f, out _7, _4: true);
									if (!vehicle6)
									{
										goto IL_08fd;
									}
									if ((object)vehicle6 != null)
									{
										nint num7 = (nint)vehicle6;
										// not recovered: Indirect call: [v741 @ X8_v30 (Il2CppClass<Vehicle>)+3A0] (should have been resolved before IL gen)
										_4 = _1._0024hlTGix;
										// not recovered: Unmanaged memory load: [A1DF48]
										_5 = 0f;
										// not recovered: Unmanaged memory load: [A1D9F8]
										_6 = 0f;
										goto IL_0940;
									}
								}
							}
							goto IL_090b;
						}
					}
				}
			}
		}
		goto IL_08fd;
		IL_0940:
		GunHands._0024HuNPDX(_4, _5, _6);
		goto IL_0839;
		IL_09c6:
		object obj39;
		object obj38 = obj39 & 1;
		if (obj38 != null)
		{
			goto IL_07f4;
		}
		goto IL_08fd;
		IL_0603:
		obj15 = null;
		goto IL_0982;
		IL_0839:
		return true;
		IL_0982:
		bool flag12 = obj15;
		obj39 = obj9 | flag12;
		if ((bool)obj15)
		{
			Transform transform = _0024OrCBuW;
			// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
			object obj40 = 0;
			// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v482 @ X8_v56+48]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v482 @ X8_v56+48]
					Vector3 position = ((Transform)0).position;
					// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
					object obj41 = 0;
					// not recovered: Unmanaged memory load: [v107 @ X23_v8+48]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v483 @ X8_v57+50]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v483 @ X8_v57+50]
							Vector3 position2 = ((Transform)0).position;
							if ((object)obj15 != null)
							{
								Vector3 position3 = ((Transform)obj15).position;
								if ((object)transform != null)
								{
									object obj42 = obj6 + obj6;
									object obj43 = obj7 + obj7;
									object obj44 = vector + vector;
									double num8 = (double)obj42 * 0.5;
									double num9 = (double)obj43 * 0.5;
									double num10 = (double)obj44 * 0.5;
									double num11 = num8 - (double)obj6;
									double num12 = num9 - (double)obj7;
									Vector3 vector2 = num10 - vector;
									Vector3 vector3 = transform.InverseTransformVector(vector2);
									_0024znzSio = vector2;
									goto IL_09c6;
								}
							}
						}
					}
				}
			}
			goto IL_090b;
		}
		goto IL_09c6;
		IL_090b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0919;
		IL_0919:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_07f4:
		_1._0024xEToiG = true;
		_4 = _1._0024hlTGix;
		// not recovered: Unmanaged memory load: [A1DC98]
		_5 = 0f;
		// not recovered: Unmanaged memory load: [A1DBBC]
		_6 = 0f;
		goto IL_0940;
		IL_08fd:
		return false;
	}

	[Token(Token = "0x6000A15")]
	[Address(RVA = "0x1B284D0", Offset = "0x1B244D0", Length = "0x11C")]
	public void _0024bEPrUw(GunHands._0024ZSYPRu _1)
	{
		if (_1 != null)
		{
			if (~(_1._0024xEToiG ? 1u : 0u) != 0)
			{
				return;
			}
			_1._0024xEToiG = false;
			if (!_0024zCAgYy)
			{
				return;
			}
			Vehicle vehicle = _0024zCAgYy;
			if ((object)_0024zCAgYy != null)
			{
				Vehicle.Seat[] seats = vehicle.seats;
				if (vehicle.seats != null)
				{
					bool flag = _0024vdeTze < seats.Length;
					object obj = !flag;
					if (obj != null)
					{
						goto IL_026b;
					}
					object obj2 = vehicle.seats + _0024vdeTze;
					// not recovered: Unmanaged memory load: [v164 @ X8_v12+20]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v164 @ X8_v12+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v91 @ X8_v13+48]
						UnityEngine.Object obj4 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v91 @ X8_v13+48]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v91 @ X8_v13+48]
							if ((nint)0 == 0)
							{
								goto IL_025d;
							}
							nint num = (nint)obj4;
							// not recovered: Indirect call: [v175 @ X8_v19 (Il2CppClass<UnityEngine.Object>)+1A0] (should have been resolved before IL gen)
						}
						Vehicle vehicle2 = _0024zCAgYy;
						if (_0024vdeTze != 0)
						{
							if ((object)_0024zCAgYy == null)
							{
								goto IL_025d;
							}
							nint num2 = (nint)vehicle2;
							int num3 = _1._0024hlTGix;
							// not recovered: Unmanaged memory load: [v178 @ X8_v18 (Il2CppClass<Vehicle>)+318]
							object obj5 = 0;
							// not recovered: Unmanaged memory load: [v178 @ X8_v18 (Il2CppClass<Vehicle>)+310]
							object obj6 = 0;
						}
						else
						{
							if ((object)_0024zCAgYy == null)
							{
								goto IL_025d;
							}
							nint num4 = (nint)vehicle2;
							int num3 = _1._0024hlTGix;
							// not recovered: Unmanaged memory load: [v182 @ X8_v17 (Il2CppClass<Vehicle>)+208]
							object obj5 = 0;
							// not recovered: Unmanaged memory load: [v182 @ X8_v17 (Il2CppClass<Vehicle>)+200]
							object obj6 = 0;
						}
						// not recovered: Indirect jump: v136 @ X3_v1 (should have been resolved before IL gen)
						/*Error: End of method reached without returning.*/;
					}
				}
			}
		}
		goto IL_025d;
		IL_025d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_026b;
		IL_026b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A16")]
	[Address(RVA = "0x1B29600", Offset = "0x1B25600", Length = "0x1D4")]
	public bool _0024MGsXAQ(GunHands._0024ZSYPRu _1, out Vector3 _2, out Quaternion _3)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj4 = 0;
		_2.x = (float)obj3;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
		_2.z = 0f;
		// not recovered: Unmanaged memory load: [v55 @ X8_v7+98]
		object obj6 = 0;
		_3.x = (float)obj6;
		if ((bool)_0024zCAgYy)
		{
			Vehicle vehicle = _0024zCAgYy;
			if (_0024vdeTze != 0)
			{
				if ((object)_0024zCAgYy != null)
				{
					Vehicle.Seat[] seats = vehicle.seats;
					if (vehicle.seats != null)
					{
						bool flag = _0024vdeTze < seats.Length;
						object obj7 = !flag;
						if (obj7 != null)
						{
							goto IL_0374;
						}
						object obj8 = vehicle.seats + _0024vdeTze;
						// not recovered: Unmanaged memory load: [v227 @ X8_v15+20]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [v227 @ X8_v15+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v166 @ X8_v16+48]
							UnityEngine.Object obj10 = (UnityEngine.Object)0;
							// not recovered: Unmanaged memory load: [v166 @ X8_v16+48]
							if ((bool)(UnityEngine.Object)0)
							{
								if (_1 != null)
								{
									// not recovered: Unmanaged memory load: [v166 @ X8_v16+48]
									if ((nint)0 != 0)
									{
										nint num = (nint)obj10;
										// not recovered: Indirect call: [v238 @ X8_v19 (Il2CppClass<UnityEngine.Object>)+1B0] (should have been resolved before IL gen)
										object obj12 = default;
										object obj11 = obj12 & 1;
										if (obj11 == null)
										{
											goto IL_032b;
										}
										nint num2 = (nint)obj10;
										// not recovered: Indirect call: [v126 @ X8_v20 (Il2CppClass<UnityEngine.Object>)+1C0] (should have been resolved before IL gen)
										Transform transform = default;
										if ((object)transform != null)
										{
											Vector3 position = transform.position;
											_2.x = (float)obj6;
											// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
											_2.y = 0f;
											float z = default;
											_2.z = z;
											Quaternion rotation = transform.rotation;
											_3.x = (float)obj6;
											// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
											_3.y = 0f;
											_3.z = z;
											float w = default;
											_3.w = w;
											return true;
										}
									}
								}
							}
							else if (_1 != null)
							{
								goto IL_032b;
							}
						}
					}
				}
			}
			else if (_1 != null && (object)_0024zCAgYy != null)
			{
				nint num3 = (nint)vehicle;
				// not recovered: Indirect call: [v125 @ X8_v14 (Il2CppClass<Vehicle>)+210] (should have been resolved before IL gen)
				return true;
			}
			goto IL_0366;
		}
		return false;
		IL_0366:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0374;
		IL_0374:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_032b:
		Vehicle vehicle2 = _0024zCAgYy;
		if ((object)_0024zCAgYy != null)
		{
			nint num4 = (nint)vehicle2;
			// not recovered: Indirect jump: [v215 @ X8_v18 (Il2CppClass<Vehicle>)+330] (should have been resolved before IL gen)
		}
		goto IL_0366;
	}

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0x1B297D4", Offset = "0x1B257D4", Length = "0x128")]
	public void _0024Ereyso(GunHands._0024ZSYPRu _1, Quaternion _2)
	{
		while ((bool)_0024zCAgYy && ~(_1._0024xEToiG ? 1u : 0u) == 0)
		{
			Vehicle vehicle = _0024zCAgYy;
			if (_0024vdeTze != 0)
			{
				nint num = (nint)vehicle;
				// not recovered: Indirect jump: [v127 @ X8_v8 (Il2CppClass<Vehicle>)+300] (should have been resolved before IL gen)
				break;
			}
			nint num2 = (nint)vehicle;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
			object obj = 0;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
			object obj2 = 0;
			Vector3 vector = _1._0024qEJIHU;
			int num3 = _1._0024hlTGix;
			// not recovered: Unmanaged memory load: [v128 @ X8_v7 (Il2CppClass<Vehicle>)+1F0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v128 @ X8_v7 (Il2CppClass<Vehicle>)+1F8]
			object obj4 = 0;
			// not recovered: Indirect jump: v98 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0x1B28D0C", Offset = "0x1B24D0C", Length = "0x2B8")]
	private Vehicle _0024dimbue(Vector3 _1, float _2, out int _3, bool _4 = false)
	{
		_3.m_value = -1;
		Vehicle[] array = all;
		if (all == null)
		{
			goto IL_05a9;
		}
		object obj = array.Length;
		Vehicle result;
		if (array.Length >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj2 = 0;
			bool flag = _4;
			object obj4 = default;
			object obj3 = obj4;
			double num2 = default;
			double num = num2;
			Vector3 vector = _1;
			double num3 = 1130430464.0;
			object obj5 = 0;
			object obj6 = 2139095039;
			object obj7 = 0;
			result = null;
			object obj17 = default;
			Vehicles vehicles = default;
			while (true)
			{
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj8 = !flag2;
				if (obj8 != null)
				{
					break;
				}
				object obj9 = (object)all + obj5;
				// not recovered: Unmanaged memory load: [v237 @ X8_v9+20]
				Component component = (Component)0;
				// not recovered: Unmanaged memory load: [v237 @ X8_v9+20]
				if ((nint)0 == 0)
				{
					goto IL_05a9;
				}
				// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+D4]
				bool flag3 = (nint)0 == 0;
				object obj10 = !flag3;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [v237 @ X8_v9+20]
					Transform transform = ((Component)0).transform;
					if ((object)transform == null)
					{
						goto IL_05a9;
					}
					Vector3 position = transform.position;
					object obj11 = vector - _1;
					double num4 = num - num2;
					obj3 -= obj4;
					object obj12 = obj11 * obj11;
					double num5 = num4 * num4;
					double num6 = (double)obj12 + num5;
					object obj13 = obj3 * obj3;
					vector = (Vector3)(obj13 + num6);
					if (vector <= (object)num3)
					{
						// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+DC]
						nint num7 = 0;
						// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+DC]
						object obj14 = num7 * 0;
						// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+E0]
						nint num8 = 0;
						// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+E0]
						object obj15 = num8 * 0;
						object obj16 = obj14 + obj15;
						vector = (Vector3)(obj16 + obj17);
						bool flag4 = vector > (object)16.0;
						num = 16.0;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+28]
							object obj18 = 0;
							// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+28]
							if ((nint)0 == 0)
							{
								goto IL_05a9;
							}
							num = 16.0;
							int num9 = 0;
							while (true)
							{
								int num10 = num9;
								// not recovered: Unmanaged memory load: [v290 @ X8_v14+18]
								bool flag5 = (nint)num10 < (nint)0;
								object obj19 = !flag5;
								int num11 = num9;
								// not recovered: Unmanaged memory load: [v290 @ X8_v14+18]
								if ((nint)num11 >= (nint)0)
								{
									break;
								}
								if (obj19 != null)
								{
									goto end_IL_075e;
								}
								object obj20 = obj18 + num9;
								// not recovered: Unmanaged memory load: [v240 @ X8_v15+20]
								RemotePlayer remotePlayer = (RemotePlayer)0;
								// not recovered: Unmanaged memory load: [v240 @ X8_v15+20]
								if ((nint)0 == 0 || remotePlayer.DisplayName == null)
								{
									goto IL_05a9;
								}
								Vector3 position2 = ((Transform)(object)remotePlayer.DisplayName).position;
								bool flag6 = (byte)(int)obj2 != 0;
								object obj21 = obj4 - obj3;
								double num12 = (double)obj21 * (double)obj21;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								Vector3 vector2 = (Vector3)(remotePlayer.leftHand + _2);
								object obj22 = obj3 - vector2;
								bool flag7 = (nint)obj22 < 0;
								bool flag8 = obj22 == null;
								object obj23 = obj3 ^ vector2;
								object obj24 = obj3 ^ obj22;
								object obj25 = obj23 & obj24;
								bool flag9 = (nint)obj25 < 0;
								bool flag10 = flag7 == flag9;
								object obj26 = !flag10;
								object obj27 = obj26 | flag8;
								object obj28 = ~obj27;
								bool flag11;
								bool flag12;
								if (obj28 == null)
								{
									object obj29 = obj3 - obj6;
									flag11 = (nint)obj29 < 0;
									object obj30 = obj3 ^ obj6;
									object obj31 = obj3 ^ obj29;
									object obj32 = obj30 & obj31;
									flag12 = (nint)obj32 < 0;
								}
								else
								{
									flag12 = false;
									flag11 = false;
								}
								bool flag13 = flag11 == flag12;
								int num13 = (flag ? 1 : 0);
								object obj37;
								if (!flag13)
								{
									nint num14 = (nint)component;
									// not recovered: Unmanaged memory load: [v529 @ X8_v21 (Il2CppClass<UnityEngine.Component>)+358]
									num13 = 0;
									// not recovered: Indirect call: [v529 @ X8_v21 (Il2CppClass<UnityEngine.Component>)+350] (should have been resolved before IL gen)
									object obj33 = vehicles ^ _4;
									object obj34 = obj33 & 1;
									bool flag14 = obj34 == null;
									object obj35 = !flag14;
									flag6 = (byte)(int)vehicles != 0;
									if (obj35 == null)
									{
										// not recovered: Unmanaged memory load: [v237 @ X8_v9+20]
										RemotePlayer remotePlayer2 = vehicles._0024HMkRiY((Vehicle)0, num9);
										bool flag15 = obj7 == null;
										object obj36 = !flag15;
										if (obj36 == null)
										{
											obj7 = 1;
										}
										flag6 = remotePlayer2;
										bool flag16 = !flag6;
										num13 = num9;
										remotePlayer = remotePlayer2;
										if (flag16)
										{
											_3.m_value = num9;
											flag = (byte)num9 != 0;
											obj37 = obj3;
											remotePlayer = remotePlayer2;
											// not recovered: Unmanaged memory load: [v237 @ X8_v9+20]
											result = (Vehicle)0;
											goto IL_06eb;
										}
									}
								}
								flag = (byte)num13 != 0;
								obj37 = obj6;
								goto IL_06eb;
								IL_06eb:
								// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+28]
								obj18 = 0;
								num9++;
								// not recovered: Unmanaged memory load: [v141 @ X23_v6 (UnityEngine.Component)+28]
								bool flag17 = (nint)0 == 0;
								object obj38 = !flag17;
								obj3 = obj21;
								num = num12;
								vector = vector2;
								obj6 = obj37;
								if (obj38 != null)
								{
									continue;
								}
								goto IL_05a9;
							}
							num3 = 1130430464.0;
						}
					}
				}
				obj = array.Length;
				obj5++;
				if ((nint)obj5 < array.Length)
				{
					continue;
				}
				goto IL_0759;
				continue;
				end_IL_075e:
				break;
			}
			goto IL_05b7;
		}
		result = null;
		goto IL_0759;
		IL_0759:
		return result;
		IL_05b7:
		return (Vehicle)(object)new IndexOutOfRangeException();
		IL_05a9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05b7;
	}

	[Token(Token = "0x6000A19")]
	[Address(RVA = "0x1B298FC", Offset = "0x1B258FC", Length = "0x230")]
	private Vehicle _0024aVTkrm(Vector3 _1, out int _2)
	{
		_2.m_value = -1;
		Vehicle[] array = all;
		object obj = array.Length;
		Vehicle result;
		if (array.Length >= 1)
		{
			float num = nameReach;
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4;
			object obj6 = default;
			object obj5 = obj6;
			Vector3 vector = _1;
			result = null;
			object obj7 = 0;
			object obj20 = default;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj8 = !flag;
				if (obj8 == null)
				{
					object obj9 = (object)array + obj7;
					// not recovered: Unmanaged memory load: [v222 @ X8_v8+20]
					Component component = (Component)0;
					// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+D4]
					bool flag2 = (nint)0 == 0;
					object obj10 = !flag2;
					if (obj10 == null)
					{
						Transform transform = component.transform;
						Vector3 position = transform.position;
						object obj11 = vector - _1;
						object obj12 = obj5 - obj6;
						obj3 -= obj4;
						object obj13 = obj11 * obj11;
						object obj14 = obj12 * obj12;
						object obj15 = obj13 + obj14;
						object obj16 = obj3 * obj3;
						vector = (Vector3)(obj16 + obj15);
						bool flag3 = vector > (object)1130430464;
						obj5 = 1130430464;
						if (!flag3)
						{
							// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+DC]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+DC]
							object obj17 = num2 * 0;
							// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+E0]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+E0]
							object obj18 = num3 * 0;
							object obj19 = obj17 + obj18;
							vector = (Vector3)(obj19 + obj20);
							bool flag4 = vector <= (object)16.0;
							obj5 = obj20;
							if (flag4)
							{
								// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+28]
								object obj21 = 0;
								int num4 = 0;
								obj5 = obj20;
								while (true)
								{
									int num5 = num4;
									// not recovered: Unmanaged memory load: [v404 @ X8_v13+18]
									if ((nint)num5 >= (nint)0)
									{
										break;
									}
									int num6 = num4;
									// not recovered: Unmanaged memory load: [v404 @ X8_v13+18]
									bool flag5 = (nint)num6 < (nint)0;
									object obj22 = !flag5;
									if (obj22 == null)
									{
										object obj23 = obj21 + num4;
										// not recovered: Unmanaged memory load: [v508 @ X8_v14+20]
										object obj24 = 0;
										// not recovered: Unmanaged memory load: [v225 @ X8_v15+18]
										bool flag6 = string.IsNullOrEmpty((string)0);
										bool flag7 = !flag6;
										object obj25 = !flag7;
										object obj26 = obj3;
										object obj27 = obj5;
										Vector3 vector2 = vector;
										Vehicles vehicles = (Vehicles)flag6;
										if (obj25 == null)
										{
											// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+28]
											object obj28 = 0;
											int num7 = num4;
											// not recovered: Unmanaged memory load: [v226 @ X8_v18+18]
											bool flag8 = (nint)num7 < (nint)0;
											object obj29 = !flag8;
											if (obj29 != null)
											{
												goto IL_0473;
											}
											object obj30 = obj28 + num4;
											// not recovered: Unmanaged memory load: [v538 @ X8_v19+20]
											object obj31 = 0;
											// not recovered: Unmanaged memory load: [v227 @ X8_v20+28]
											Vector3 position2 = ((Transform)0).position;
											vehicles = (Vehicles)obj2;
											object obj32 = _1 - vector;
											object obj33 = obj6 - obj5;
											obj26 = obj4 - obj3;
											object obj34 = obj32 * obj32;
											object obj35 = obj33 * obj33;
											object obj36 = obj34 + obj35;
											obj27 = obj26 * obj26;
											vector2 = (Vector3)(obj27 + obj36);
											// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
											if (vector2 < (object)num)
											{
												_2.m_value = num4;
												result = (Vehicle)component;
												num = (float)vector2;
											}
										}
										// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+28]
										obj21 = 0;
										int num8 = num4 + 1;
										// not recovered: Unmanaged memory load: [v120 @ X22_v7 (UnityEngine.Component)+28]
										bool flag9 = (nint)0 == 0;
										object obj37 = !flag9;
										num4 = num8;
										obj3 = obj26;
										obj5 = obj27;
										vector = vector2;
										if (obj37 == null)
										{
											throw new NullReferenceException();
										}
										continue;
									}
									goto IL_0473;
								}
							}
						}
					}
					obj = array.Length;
					obj7++;
					if ((nint)obj7 >= array.Length)
					{
						break;
					}
					continue;
				}
				goto IL_0473;
				IL_0473:
				return (Vehicle)(object)new IndexOutOfRangeException();
			}
		}
		else
		{
			result = null;
		}
		return result;
	}

	[Token(Token = "0x6000A1A")]
	[Address(RVA = "0x1B29B2C", Offset = "0x1B25B2C", Length = "0xBC")]
	private static string _0024XGzfsu(Vehicle _1, int _2, string _3)
	{
		if ((object)_1 != null)
		{
			Vehicle.Seat[] seats = _1.seats;
			if (_1.seats != null)
			{
				bool flag = seats.Length < _2;
				object obj = !flag;
				object obj2 = seats.Length - _2;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_018f;
				}
				object obj5 = _1.seats + _2;
				// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v76 @ X8_v7+18]
					bool flag3 = string.IsNullOrEmpty((string)0);
					bool flag4 = !flag3;
					object obj7 = !flag4;
					string result = _3;
					if (obj7 == null)
					{
						if (_3 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4B90]
							object obj8 = 0;
							// not recovered: Unmanaged memory load: [v76 @ X8_v7+18]
							return (string)0 + (string)obj8 + _3;
						}
						// not recovered: Unmanaged memory load: [v76 @ X8_v7+18]
						result = (string)0;
					}
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_018f;
		IL_018f:
		return (string)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A1B")]
	[Address(RVA = "0x1B29BE8", Offset = "0x1B25BE8", Length = "0x258")]
	private static void _0024fZswoz(Vector3 _1, Vector3 _2, out Vector3 _3, out Quaternion _4, out float _5)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X8_v1+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v2+18]
		object obj5 = default;
		object obj4 = 0 * obj5;
		// not recovered: Unmanaged memory load: [v48 @ X8_v2+20]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1D9F4]
		object obj6 = num * 0;
		float num2 = (float)_1 + (float)obj4;
		object obj7 = default;
		float num3 = (float)obj7 + (float)obj6;
		_3.x = num2;
		_3.z = num3;
		Vector3 vector = default;
		float num4 = num2 - (float)vector;
		float num6 = default;
		float num5 = num3 - num6;
		object obj9 = default;
		object obj10 = default;
		object obj8 = obj9 - obj10;
		float num7 = num4 * num4;
		object obj11 = obj8 * obj8;
		float num8 = num7 + (float)obj11;
		float num9 = num5 * num5;
		float num10 = num9 + num8;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num11 = num10;
		// not recovered: Unmanaged memory load: [A1DCF0]
		float num12 = num11 * 0f;
		// not recovered: Unmanaged memory load: [A1DF3C]
		float value = 0f;
		// not recovered: Unmanaged memory load: [A1DF3C]
		if (!(num12 < 0f))
		{
			// not recovered: Unmanaged memory load: [A1D998]
			num5 = 0f;
			// not recovered: Unmanaged memory load: [A1D998]
			bool flag = !(num12 > 0f);
			value = num12;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [A1D998]
				value = 0f;
			}
		}
		_5.m_value = value;
		float num13 = num6 - _3.z;
		float num14 = (float)vector - _3.x;
		float num15 = num13 * num13;
		float num16 = num14 * num14;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		float num17 = num15 + num16;
		float z;
		Vector3 vector2;
		if (num17 != 0f)
		{
			// not recovered: Unmanaged memory load: [A1E050]
			bool flag2 = num17 < 0f;
			object obj12 = !flag2;
			float num18 = num17;
			// not recovered: Unmanaged memory load: [A1E050]
			float num19 = num18 - 0f;
			bool flag3 = num19 == 0f;
			object obj13 = ~obj12;
			object obj14 = obj13 | flag3;
			z = num6;
			vector2 = vector;
			if (obj14 == null)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num20 = num14 / (float)vector;
				float num21 = num13 / num6;
				float num22 = num20 * num5;
				vector2 = (Vector3)(_3.x + num22);
				float num23 = num21;
				// not recovered: Unmanaged memory load: [A1DCDC]
				float num24 = num23 * 0f;
				z = _3.z + num24;
			}
		}
		else
		{
			z = num6;
			vector2 = vector;
		}
		_3.x = (float)vector2;
		object obj15 = obj;
		_3.z = z;
		// not recovered: Unmanaged memory load: [v230 @ X8_v12+98]
		object obj16 = 0;
		Vector3 forward = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
		// not recovered: Unmanaged memory load: [v235 @ X8_v13+20]
		_4.x = 0f;
		// not recovered: Unmanaged memory load: [v235 @ X8_v13+18]
		_4.y = 0f;
		_4.z = num5;
		_4.w = (float)vector;
	}

	[Token(Token = "0x6000A1C")]
	[Address(RVA = "0x1B28FC4", Offset = "0x1B24FC4", Length = "0x63C")]
	private void _0024ZAvdOq(Vehicle _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+98]
		object obj3 = 0;
		Camera main = Camera.main;
		if (!(UnityEngine.Object)obj3 || !main)
		{
			return;
		}
		object obj4 = this + 144;
		obj4 = _1;
		// not recovered: Method not found @1833880
		_0024vdeTze = _2;
		float time = Time.time;
		// not recovered: Unmanaged memory load: [3CDB990]
		object _4 = 0;
		_0024bwJvru = time;
		_0024wEhRcH = 0f;
		_0024zMDPUD = 0f;
		_0024YRJEHg((string)_4);
		Transform transform;
		object obj18;
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj5 = 0;
			// not recovered: Method not found @1E45870
			object obj6 = this + 240;
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @1833880
			if (obj6 != null)
			{
				bool isKinematic = ((Rigidbody)obj6).isKinematic;
				_0024rYxwwf = isKinematic;
				if ((object)_0024eFLSjk != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj8 = 0;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v639 @ X8_v21+98]
					object obj10 = 0;
					_0024eFLSjk.linearVelocity = (Vector3)obj10;
					if (obj6 != null)
					{
						((Rigidbody)obj6).isKinematic = true;
						if (obj6 != null)
						{
							RigidbodyInterpolation interpolation = ((Rigidbody)obj6).interpolation;
							_0024gTIvYz = interpolation;
							if ((object)_0024eFLSjk != null)
							{
								_0024eFLSjk.interpolation = RigidbodyInterpolation.None;
								_ = 1;
								if ((object)_1 != null)
								{
									_1._0024xsCeyd(_1: true);
									Vehicle.Seat[] seats = _1.seats;
									if (_1.seats != null)
									{
										bool flag = seats.Length < _2;
										object obj11 = !flag;
										object obj12 = seats.Length - _2;
										bool flag2 = obj12 == null;
										object obj13 = ~obj11;
										object obj14 = obj13 | flag2;
										if (obj14 != null)
										{
											goto IL_08ff;
										}
										object obj15 = _1.seats + _2;
										// not recovered: Unmanaged memory load: [v642 @ X8_v26+20]
										object obj16 = 0;
										// not recovered: Unmanaged memory load: [v642 @ X8_v26+20]
										if ((nint)0 != 0)
										{
											transform = ((Component)obj3).transform;
											if ((object)transform != null)
											{
												Vector3 eulerAngles = transform.eulerAngles;
												if ((object)main != null)
												{
													Transform transform2 = main.transform;
													if ((object)transform2 != null)
													{
														Vector3 eulerAngles2 = transform2.eulerAngles;
														// not recovered: Unmanaged memory load: [v617 @ X8_v22+4]
														nint num = 0;
														// not recovered: Unmanaged memory load: [v617 @ X8_v22+4]
														object obj17 = num - 0;
														obj18 = obj17 / 1135869952;
														// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
														vector = (Vector3)(obj18 * 1135869952);
														vector2 = obj17 - vector;
														bool flag3 = vector2 < (object)0;
														vector3 = (Vector3)0;
														if (!flag3)
														{
															bool flag4 = vector2 > (object)1135869952;
															Vector3 vector4 = (Vector3)1135869952;
															if (!flag4)
															{
																bool flag5 = vector2 <= (object)1127481344;
																vector4 = vector2;
																vector3 = vector2;
																vector = vector2;
																if (flag5)
																{
																	goto IL_090b;
																}
															}
															vector3 = vector4 + 3283353600L;
															vector = vector4;
															vector2 = (Vector3)3283353600L;
														}
														goto IL_090b;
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
		goto IL_08f1;
		IL_090b:
		Transform transform3 = main.transform;
		if ((object)transform3 != null)
		{
			Vector3 position = transform3.position;
			Vector3 vector5 = transform.InverseTransformPoint(vector2);
			nint num2 = (nint)_1;
			// not recovered: Indirect call: [v623 @ X8_v30 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
			Transform transform4 = default;
			if ((object)transform4 != null)
			{
				Quaternion rotation = transform4.rotation;
				Quaternion rotation2 = default;
				Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
				// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
					Quaternion rotation3 = ((Transform)0).rotation;
					Vector3 vector6 = vector3;
					// not recovered: Unmanaged memory load: [A1DCA0]
					object obj19 = vector6 * 0;
					Vector3 euler = default;
					Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
					// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
					object obj21 = default;
					object obj22 = default;
					object obj20 = obj21 * obj22;
					object obj23 = obj18 * obj21;
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
					object obj25 = default;
					object obj24 = obj21 * obj25;
					object obj26 = obj18 * vector2;
					object obj28 = default;
					object obj27 = vector * obj28;
					object obj29 = obj24 + obj27;
					object obj31 = default;
					object obj30 = vector * obj31;
					object obj32 = vector * obj25;
					object obj33 = obj29 + obj20;
					object obj34 = obj32 + obj30;
					object obj36 = default;
					object obj35 = vector * obj36;
					object obj37 = obj23 + obj34;
					object obj38 = obj33 - obj35;
					object obj39 = obj37 - obj26;
					object obj41 = default;
					object obj40 = obj18 * obj41;
					object obj43 = default;
					object obj42 = obj38 * obj43;
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
					// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
					object obj44 = obj43 * obj19;
					object obj46 = default;
					object obj45 = obj18 * obj46;
					object obj47 = obj37 * obj30;
					object obj48 = obj42 + obj44;
					object obj49 = obj39 * obj18;
					object obj50 = obj40 + obj47;
					// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
					object obj51 = obj49 + obj48;
					object obj52 = obj50 + obj45;
					object obj53 = obj37 * obj47;
					object obj54 = obj39 * obj18;
					Vector3 vector7 = (Vector3)(obj51 - obj53);
					object obj55 = obj52 - obj54;
					_0024Bgbbqo = (Quaternion)vector7;
					// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
					Vector3 position2 = ((Transform)0).position;
					Vector3 vector8 = transform4.InverseTransformPoint(vector7);
					Vector3 lossyScale = transform.lossyScale;
					Vector3 vector9 = vector2 * vector7;
					Vector3 vector10 = _0024Bgbbqo * vector9;
					Vector3 vector11 = vector7 - _0024Bgbbqo;
					float num3 = (float)obj55;
					// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+E0]
					float _5 = num3 - 0f;
					// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+E4]
					object obj56 = obj53 - 0;
					_0024ryFMQV = vector11;
					_0024CQxJBo();
					((Player)obj3)._0024kfgjds();
					// not recovered: Unmanaged memory load: [3CD54E0]
					object obj57 = 0;
					object obj58 = obj57;
					// not recovered: Unmanaged memory load: [v818 @ X0_v66+98]
					object obj59 = 0;
					if ((bool)(UnityEngine.Object)obj59)
					{
						object obj60 = obj57;
						// not recovered: Unmanaged memory load: [v850 @ X0_v77+98]
						object obj61 = 0;
						// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
						Vector3 eulerAngles3 = ((Transform)0).eulerAngles;
						if (obj61 == null)
						{
							goto IL_08f1;
						}
						((GunHands)obj61)._0024RdEWjC(_5);
					}
					if ((bool)doorClip)
					{
						if ((object)_0024sZunbj == null)
						{
							goto IL_08f1;
						}
						AudioSource audioSource = _0024sZunbj;
						AudioClip clip = doorClip;
						// not recovered: Unmanaged memory load: [A1D90C]
						audioSource.PlayOneShot(clip, 0f);
					}
					// not recovered: Unmanaged memory load: [A1DCDC]
					GunHands._0024HuNPDX(_3, 0.5f, 0f);
					return;
				}
			}
		}
		goto IL_08f1;
		IL_08ff:
		throw new IndexOutOfRangeException();
		IL_08f1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08ff;
	}

	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0x1B25EB8", Offset = "0x1B21EB8", Length = "0x270")]
	private void _0024CQxJBo()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_0024zCAgYy)
		{
			Transform transform = ((Component)obj3).transform;
			Vehicle vehicle = _0024zCAgYy;
			nint num = (nint)vehicle;
			// not recovered: Indirect call: [v199 @ X9_v3 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
			Vehicle vehicle2 = _0024zCAgYy;
			nint num2 = (nint)vehicle2;
			// not recovered: Indirect call: [v200 @ X9_v4 (Il2CppClass<Vehicle>)+3F0] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+D8]
			object obj5 = default;
			object obj4 = 0 + obj5;
			// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+D4]
			object obj7 = default;
			object obj6 = 0 + obj7;
			object obj8 = default;
			Vector3 vector = _0024ryFMQV + obj8;
			Transform transform2 = default;
			Vector3 vector2 = transform2.TransformPoint(vector);
			Vehicle vehicle3 = _0024zCAgYy;
			nint num3 = (nint)vehicle3;
			// not recovered: Indirect call: [v173 @ X8_v12 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
			Transform transform3 = default;
			Quaternion rotation = transform3.rotation;
			object obj10 = default;
			object obj9 = obj10 * _0024Bgbbqo;
			// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+E8]
			object obj11 = vector * 0;
			object obj12 = obj11 + obj9;
			// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+E4]
			object obj13 = obj6 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Vehicles)+E0]
			object obj14 = obj4 * 0;
			object obj15 = obj12 + obj13;
			Quaternion rotation2 = (Quaternion)(obj15 - obj14);
			transform.SetPositionAndRotation(vector, rotation2);
			Transform transform4 = ((Component)obj3).transform;
			Vector3 position = transform4.position;
			_0024eFLSjk.position = vector;
			Transform transform5 = ((Component)obj3).transform;
			Quaternion rotation3 = transform5.rotation;
			_0024eFLSjk.rotation = (Quaternion)vector;
		}
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0x1B25288", Offset = "0x1B21288", Length = "0x710")]
	public void _0024YoYunR(bool _1)
	{
		object obj = this + 144;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		Vehicle vehicle = _0024zCAgYy;
		byte b = _0024IVYkWz;
		_0024iLVZeN = b;
		int num = (int)((!_1) ? Time.frameCount : 4294967295L);
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj2 = 0;
		_0024uaMXXr = num;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v392 @ X8_v9+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v414 @ X0_v14+98]
		object obj8 = 0;
		UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
		if (!(UnityEngine.Object)obj8)
		{
			goto IL_01d6;
		}
		if (obj8 != null)
		{
			// not recovered: Unmanaged memory load: [v418 @ X24_v5 (UnityEngine.Object)+118]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v418 @ X24_v5 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v445 @ X24_v11+18]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v445 @ X24_v11+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v445 @ X24_v11+18]
					if ((nint)0 >= (nint)1)
					{
						// not recovered: Unmanaged memory load: [v418 @ X24_v5 (UnityEngine.Object)+118]
						object obj12 = (nint)0 + (nint)32;
						object obj13 = 0;
						while (true)
						{
							bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
							object obj14 = !flag;
							if (obj14 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v424 @ X27_v6+v651 @ X26_v8*8]
							_0024bEPrUw((GunHands._0024ZSYPRu)0);
							// not recovered: Unmanaged memory load: [v445 @ X24_v11+18]
							obj11 = 0;
							obj13++;
							object obj15 = obj13;
							// not recovered: Unmanaged memory load: [v445 @ X24_v11+18]
							if ((nint)obj15 < 0)
							{
								continue;
							}
							goto IL_01d6;
						}
						goto IL_0bb4;
					}
				}
				goto IL_01d6;
			}
		}
		goto IL_0ba6;
		IL_0ca4:
		// not recovered: Unmanaged memory load: [v250 @ X22_v5 (UnityEngine.Object)+20]
		Quaternion quaternion;
		Quaternion quaternion2;
		object obj21;
		object obj23;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v250 @ X22_v5 (UnityEngine.Object)+20]
			Transform transform = ((Component)0).transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Vector3 _2 = (Vector3)(quaternion - quaternion2);
				((Player)obj5)._0024YsWynl(_2);
				if ((object)_0024eFLSjk != null)
				{
					bool isKinematic = _0024eFLSjk.isKinematic;
					bool flag2 = !isKinematic;
					object obj16 = !flag2;
					if (obj16 != null)
					{
						return;
					}
					Vector3 linearVelocity;
					if (_1)
					{
						Vector3 vector = vehicle._0024ihHDYM;
						object obj17 = vehicle._0024ihHDYM * vehicle._0024ihHDYM;
						// not recovered: Unmanaged memory load: [v91 @ X21_v6 (Vehicle)+E4]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v91 @ X21_v6 (Vehicle)+E4]
						object obj18 = num2 * 0;
						// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
						object obj19 = obj18 + obj17;
						if ((nint)obj19 > 1128529920)
						{
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							object obj20 = vehicle._0024ihHDYM / obj18;
							vector = (Vector3)(obj20 * 0);
						}
						linearVelocity = obj21 + vector;
					}
					else
					{
						object obj22 = obj23;
						// not recovered: Unmanaged memory load: [v837 @ X8_v31+98]
						object obj24 = 0;
						linearVelocity = (Vector3)obj24;
					}
					if ((object)_0024eFLSjk != null)
					{
						_0024eFLSjk.linearVelocity = linearVelocity;
						return;
					}
				}
			}
		}
		goto IL_0ba6;
		IL_01d6:
		_0024zCAgYy = null;
		// not recovered: Method not found @1833880
		_0024zMDPUD = 0f;
		if ((object)_0024zCAgYy != null)
		{
			_0024zCAgYy._0024xsCeyd(_1: false);
			if (!(UnityEngine.Object)obj5)
			{
				return;
			}
			if (obj5 != null)
			{
				_ = 0;
				Transform transform2 = ((Component)obj5).transform;
				if ((object)transform2 != null)
				{
					Vector3 eulerAngles = transform2.eulerAngles;
					Transform transform3 = ((Component)obj5).transform;
					if ((object)transform3 != null)
					{
						Vector3 forward = transform3.forward;
						// not recovered: Unmanaged memory load: [3CD4870]
						obj23 = 0;
						object obj25 = obj23;
						// not recovered: Unmanaged memory load: [v680 @ X8_v18+98]
						object obj26 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+18]
						object obj27 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+20]
						object obj28 = 0;
						// not recovered: Unmanaged memory load: [3CD4860]
						object obj29 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+18]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+18]
						object obj30 = num3 * 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+1C]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+1C]
						object obj31 = num4 * 0;
						object obj32 = obj29;
						// not recovered: Unmanaged memory load: [v689 @ X8_v22+98]
						object obj33 = 0;
						object obj34 = obj30 + obj31;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+20]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v681 @ X8_v19+20]
						object obj35 = num5 * 0;
						object obj36 = obj35 + obj34;
						object obj37 = obj33;
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj36) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33);
						object obj39 = default;
						object obj38 = obj39;
						Quaternion quaternion3 = (Quaternion)0;
						object obj43 = default;
						if (!flag3)
						{
							// not recovered: Unmanaged memory load: [v681 @ X8_v19+18]
							object obj40 = (nint)0 * (nint)0;
							// not recovered: Unmanaged memory load: [v681 @ X8_v19+1C]
							object obj41 = obj39 * 0;
							object obj42 = obj43;
							// not recovered: Unmanaged memory load: [v681 @ X8_v19+20]
							object obj44 = obj42 * 0;
							object obj45 = obj40 + obj41;
							obj37 = obj44 + obj45;
							obj36 = obj37 / obj36;
							obj27 *= obj36;
							// not recovered: Unmanaged memory load: [v681 @ X8_v19+1C]
							object obj46 = 0 * obj36;
							obj28 *= obj36;
							quaternion3 = (Quaternion)(0 - obj27);
							obj38 = obj39 - obj46;
							obj43 -= obj28;
						}
						object obj47 = quaternion3 * quaternion3;
						object obj48 = obj38 * obj38;
						object obj49 = obj47 + obj48;
						object obj50 = obj43 * obj43;
						object obj51 = obj49 + obj50;
						// not recovered: Unmanaged memory load: [A1DFD4]
						bool flag4 = (nint)obj51 <= 0;
						object obj52 = obj39;
						if (!flag4)
						{
							// not recovered: Method not found @3AE3E50
							Quaternion quaternion4 = quaternion3;
							// not recovered: Unmanaged memory load: [A1DB54]
							obj52 = quaternion4 * 0;
						}
						// not recovered: Unmanaged memory load: [v250 @ X22_v5 (UnityEngine.Object)+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v250 @ X22_v5 (UnityEngine.Object)+20]
							Transform transform4 = ((Component)0).transform;
							if ((object)transform4 != null)
							{
								Vector3 position2 = transform4.position;
								Transform transform5 = ((Component)obj5).transform;
								object obj53 = obj52;
								// not recovered: Unmanaged memory load: [A1DFD0]
								quaternion2 = (Quaternion)(obj53 * 0);
								Vector3 euler = default;
								Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in euler);
								if ((object)transform5 != null)
								{
									transform5.rotation = quaternion2;
									Transform transform6 = ((Component)obj5).transform;
									if ((object)transform6 != null)
									{
										Quaternion rotation = transform6.rotation;
										if ((object)_0024eFLSjk != null)
										{
											_0024eFLSjk.rotation = quaternion2;
											if ((object)_0024eFLSjk != null)
											{
												_0024eFLSjk.isKinematic = _0024rYxwwf;
												if ((object)_0024eFLSjk != null)
												{
													_0024eFLSjk.interpolation = _0024gTIvYz;
													object obj54 = obj23;
													// not recovered: Unmanaged memory load: [v744 @ X8_v27+98]
													object obj55 = 0;
													obj21 = obj55;
													bool flag5 = !_1;
													quaternion = quaternion3;
													if (flag5)
													{
														goto IL_0ca4;
													}
													Vehicle.Seat[] seats = vehicle.seats;
													if (vehicle.seats != null)
													{
														bool flag6 = _0024vdeTze < seats.Length;
														object obj56 = !flag6;
														if (obj56 != null)
														{
															goto IL_0bb4;
														}
														object obj57 = vehicle.seats + _0024vdeTze;
														// not recovered: Unmanaged memory load: [v794 @ X8_v42+20]
														object obj58 = 0;
														// not recovered: Unmanaged memory load: [v794 @ X8_v42+20]
														if ((nint)0 != 0)
														{
															// not recovered: Unmanaged memory load: [v635 @ X8_v43+30]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [v635 @ X8_v43+30]
																Vector3 position3 = ((Transform)0).position;
																object obj59 = obj23;
																// not recovered: Unmanaged memory load: [v800 @ X8_v44+98]
																object obj60 = 0;
																// not recovered: Unmanaged memory load: [v802 @ X8_v45+18]
																nint num6 = 0;
																// not recovered: Unmanaged memory load: [A1D90C]
																object obj61 = num6 * 0;
																// not recovered: Unmanaged memory load: [v802 @ X8_v45+20]
																nint num7 = 0;
																// not recovered: Unmanaged memory load: [A1D90C]
																object obj62 = num7 * 0;
																Vector3 vector2 = (Vector3)(quaternion2 + obj61);
																object obj63 = obj43 + obj62;
																// not recovered: Unmanaged memory load: [v802 @ X8_v45+24]
																nint num8 = 0;
																// not recovered: Unmanaged memory load: [A1D9A4]
																if (Physics.Raycast(vector2, (Vector3)num8, out var hitInfo, 0f, 1, QueryTriggerInteraction.Ignore))
																{
																	object obj64 = obj23;
																	// not recovered: Unmanaged memory load: [v821 @ X8_v62+98]
																	object obj65 = 0;
																	// not recovered: Unmanaged memory load: [v792 @ X8_v63+18]
																	double num9 = 0.0 * 0.75;
																	// not recovered: Unmanaged memory load: [v792 @ X8_v63+20]
																	quaternion2 = (Quaternion)(0 * 0.75);
																	double num10 = (double)hitInfo + num9;
																	quaternion = (Quaternion)num10;
																	goto IL_0ca4;
																}
																Transform transform7 = _0024zCAgYy.transform;
																if ((object)transform7 != null)
																{
																	Vector3 right = transform7.right;
																	Vehicle.Seat[] seats2 = vehicle.seats;
																	if (vehicle.seats != null)
																	{
																		bool flag7 = _0024vdeTze < seats2.Length;
																		object obj66 = !flag7;
																		if (obj66 != null)
																		{
																			goto IL_0bb4;
																		}
																		object obj67 = vehicle.seats + _0024vdeTze;
																		// not recovered: Unmanaged memory load: [v892 @ X8_v48+20]
																		object obj68 = 0;
																		// not recovered: Unmanaged memory load: [v892 @ X8_v48+20]
																		if ((nint)0 != 0)
																		{
																			// not recovered: Unmanaged memory load: [v638 @ X8_v49+30]
																			if ((nint)0 != 0)
																			{
																				// not recovered: Unmanaged memory load: [v638 @ X8_v49+30]
																				Vector3 localPosition = ((Transform)0).localPosition;
																				double num11 = ((vector2 >= (object)0) ? 1.0 : (-1.0));
																				double num12 = (double)obj63 * num11;
																				double num13 = num12 * num12;
																				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																				// not recovered: Unmanaged memory load: [A1DF8C]
																				object obj71;
																				if (num13 > 0.0)
																				{
																					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																					object obj69 = obj23;
																					// not recovered: Unmanaged memory load: [v940 @ X8_v59+98]
																					object obj70 = 0;
																					obj71 = 0 / obj63;
																				}
																				else
																				{
																					object obj72 = obj23;
																					// not recovered: Unmanaged memory load: [v945 @ X8_v57+98]
																					object obj70 = 0;
																					obj71 = obj70;
																				}
																				Quaternion quaternion6 = (Quaternion)(obj71 * 0);
																				// not recovered: Unmanaged memory load: [v791 @ X8_v56+18]
																				object obj73 = (nint)0 * (nint)0;
																				obj21 = quaternion6 + obj73;
																				quaternion = quaternion2;
																				quaternion2 = quaternion6;
																				goto IL_0ca4;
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
			}
		}
		goto IL_0ba6;
		IL_0bb4:
		throw new IndexOutOfRangeException();
		IL_0ba6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0bb4;
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0x1B26A2C", Offset = "0x1B22A2C", Length = "0x454")]
	private void _0024ddYlKm(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v207 @ X0_v12+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v342 @ X8_v14+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v366 @ X0_v17+98]
		object obj12 = 0;
		if ((bool)(UnityEngine.Object)obj12)
		{
			object obj13 = obj10;
			// not recovered: Unmanaged memory load: [v208 @ X0_v50+98]
			object obj14 = 0;
			object obj15 = obj14;
			if (obj14 == null)
			{
				goto IL_069e;
			}
			// not recovered: Unmanaged memory load: [v394 @ X8_v39+E0]
			bool flag2 = (nint)0 == 0;
			object obj16 = !flag2;
			if (obj16 != null)
			{
				return;
			}
		}
		bool flag3 = TeleportFade._0024ZMneaX;
		bool flag4 = !flag3;
		object obj17 = !flag4;
		if (obj17 != null)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v87 @ X19_v4 (UnityEngine.Object)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v87 @ X19_v4 (UnityEngine.Object)+20]
				Transform transform = ((Component)0).transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					Vehicle[] array = all;
					if (all != null)
					{
						object obj18 = array.Length;
						if (array.Length < 1)
						{
							return;
						}
						float num = _1 * 4f;
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj19 = 0;
						float num3 = default;
						float num2 = num3;
						object obj20 = 0;
						double num4 = 1.0;
						// not recovered: Unmanaged memory load: [A1DF8C]
						Vector3 vector = (Vector3)0;
						float num7 = default;
						float num10 = default;
						float num28 = default;
						object obj30 = default;
						object obj31 = default;
						while (true)
						{
							bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
							object obj21 = !flag5;
							if (obj21 != null)
							{
								break;
							}
							object obj22 = (object)all + obj20;
							// not recovered: Unmanaged memory load: [v516 @ X8_v26+20]
							Component component = (Component)0;
							// not recovered: Unmanaged memory load: [v516 @ X8_v26+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+D4]
								bool flag6 = (nint)0 == 0;
								object obj23 = !flag6;
								if (obj23 == null)
								{
									// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+DC]
									nint num5 = 0;
									// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+DC]
									object obj24 = num5 * 0;
									// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+E0]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+E0]
									object obj25 = num6 * 0;
									object obj26 = obj24 + obj25;
									vector = (Vector3)(obj26 + num7);
									if (vector >= (object)num4)
									{
										// not recovered: Unmanaged memory load: [v516 @ X8_v26+20]
										Transform transform2 = ((Component)0).transform;
										if ((object)transform2 == null)
										{
											goto IL_069e;
										}
										position = transform2.position;
										float num8 = (float)vector - _1;
										float num9 = num7 - num10;
										num2 -= num3;
										float num11 = num8 * num8;
										float num12 = num9 * num9;
										float num13 = num11 + num12;
										float num14 = num2 * num2;
										vector = (Vector3)(num14 + num13);
										if (vector <= (object)1115684864)
										{
											// not recovered: Unmanaged memory load: [v516 @ X8_v26+20]
											Transform transform3 = ((Component)0).transform;
											if ((object)transform3 == null)
											{
												goto IL_069e;
											}
											position = transform3.InverseTransformPoint((Vector3)_1);
											// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+6C]
											float num15 = 0f;
											// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
											// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+6C]
											bool flag7 = _1 > 0f;
											num2 = num3;
											vector = (Vector3)_1;
											if (!flag7)
											{
												// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+64]
												vector = (Vector3)0;
												// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
												// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+64]
												nint num16 = 0;
												// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+70]
												bool flag8 = num16 > 0;
												num2 = num3;
												if (!flag8)
												{
													// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+68]
													vector = (Vector3)0;
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+68]
													nint num17 = 0;
													// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+74]
													bool flag9 = num17 > 0;
													num2 = num3;
													if (!flag9)
													{
														// not recovered: Unmanaged memory load: [v516 @ X8_v26+20]
														Transform transform4 = ((Component)0).transform;
														if ((object)transform4 == null)
														{
															goto IL_069e;
														}
														float num18 = _1;
														// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+60]
														float num19 = num18 - 0f;
														Vector3 right = transform4.right;
														double num20 = ((!(num19 < 0f)) ? 1.0 : (-1.0));
														double num21 = num20 * (double)vector;
														double num22 = num20 * (double)num3;
														double num23 = num21 * num21;
														double num24 = num22 * num22;
														double num25 = num23 + num24;
														// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
														// not recovered: Unmanaged memory load: [A1DF8C]
														double num26;
														float num27;
														if (num25 > 0.0)
														{
															// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
															num26 = num22 / num25;
															num27 = 0f / num28;
														}
														else
														{
															object obj27 = obj19;
															// not recovered: Unmanaged memory load: [v676 @ X8_v33+98]
															object obj28 = 0;
															num27 = (float)obj28;
															// not recovered: Unmanaged memory load: [v677 @ X8_v34+8]
															num26 = 0.0;
														}
														// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+DC]
														object obj29 = 0 * obj30;
														float num29 = num27 * (float)obj31;
														// not recovered: Unmanaged memory load: [v199 @ X21_v11 (UnityEngine.Component)+E4]
														num15 = 0f * _1;
														num28 = num * (float)num26;
														Vector3 vector2 = (Vector3)(obj29 + num29);
														num2 = num15 + num28;
														((Player)obj3)._0024YsWynl(vector2);
														num4 = 1.0;
														vector = vector2;
													}
												}
											}
										}
									}
								}
								obj18 = array.Length;
								obj20++;
								if ((nint)obj20 >= array.Length)
								{
									return;
								}
								continue;
							}
							goto IL_069e;
						}
						goto IL_06ac;
					}
				}
			}
		}
		goto IL_069e;
		IL_069e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06ac;
		IL_06ac:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A20")]
	[Address(RVA = "0x1B1A920", Offset = "0x1B16920", Length = "0x558")]
	public unsafe static void _0024ghoBJk(Vehicle _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v114 @ X0_v7+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v116 @ X8_v12+DC]
		object obj10 = 0;
		UnityEngine.Object obj11 = (UnityEngine.Object)obj9;
		if (!(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj9)
		{
			return;
		}
		bool flag = obj4 == null;
		UnityEngine.Object obj12 = null;
		object obj33 = default;
		object obj32;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+90]
			bool flag2 = (UnityEngine.Object)0 != _1;
			bool flag3 = !flag2;
			object obj13 = !flag3;
			if (obj13 != null)
			{
				return;
			}
			float time = Time.time;
			// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+C0]
			Vector3 vector = (Vector3)0;
			float num = time;
			// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+C0]
			if (num < 0f)
			{
				return;
			}
			bool flag4 = (object)_1 == null;
			bool flag5 = false;
			obj12 = _1;
			if (!flag4)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+5C]
				time = 0f;
				float num2 = (float)_1._0024ihHDYM;
				// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+5C]
				float num3 = num2 - 0f;
				Vector3 vector2 = _1._0024ihHDYM;
				// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+5C]
				bool flag6 = vector2 < (object)0;
				bool flag7 = num3 == 0f;
				if (flag6)
				{
					return;
				}
				bool flag8 = obj9 == null;
				Vector3 vector3 = default;
				vector = vector3;
				flag5 = false;
				obj12 = _1;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [v119 @ X21_v3 (UnityEngine.Object)+50]
					flag5 = false;
					// not recovered: Unmanaged memory load: [v119 @ X21_v3 (UnityEngine.Object)+50]
					bool flag9 = (byte)(~(nuint)0u) != 0;
					vector = vector3;
					obj12 = _1;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [3CD5130]
						object obj14 = 0;
						obj12 = (UnityEngine.Object)obj14;
						// not recovered: Method not found @15D4F50
						object obj15 = default;
						bool flag10 = obj15 == null;
						vector = vector3;
						if (flag10)
						{
							goto IL_0b2c;
						}
						double num4 = (double)_1._0024ihHDYM * 11.0;
						// not recovered: Unmanaged memory load: [3CD4D10]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [3CD5138]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj18 = 0;
						object obj20 = default;
						object obj19 = obj20;
						Vector3 vector5 = default;
						Vector3 vector4 = vector5;
						object obj22 = default;
						object obj21 = obj22;
						double num6 = default;
						double num5 = num6;
						object obj23 = 0;
						object obj24 = obj15;
						Vector3 vector6 = vector3;
						Vector3 vector7 = (Vector3)11.0;
						// not recovered: Unmanaged memory load: [v119 @ X21_v3 (UnityEngine.Object)+50]
						bool flag11 = false;
						bool flag13 = default;
						object obj31 = default;
						UnityEngine.Object obj39 = default;
						while (true)
						{
							object obj25 = obj24;
							// not recovered: Unmanaged memory load: [v718 @ X8_v34+126]
							object obj26 = 0;
							// not recovered: Unmanaged memory load: [v718 @ X8_v34+126]
							if ((nint)0 == 0)
							{
								goto IL_03ac;
							}
							// not recovered: Unmanaged memory load: [v718 @ X8_v34+90]
							object obj27 = (nint)0 + (nint)8;
							bool flag12 = flag13;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v800 @ X10_v21-8]
								num3 = 0f - (float)obj16;
								flag6 = num3 < 0f;
								// not recovered: Unmanaged memory load: [v800 @ X10_v21-8]
								if (0 == (nint)obj16)
								{
									break;
								}
								obj26--;
								num3 = (float)obj26 - 1f;
								flag6 = num3 < 0f;
								flag7 = num3 == 0f;
								obj10 = obj27 + 16;
								flag13 = (nint)obj26 != 1;
								flag12 = flag13;
								obj27 = obj10;
								if (flag13)
								{
									continue;
								}
								goto IL_03ac;
							}
							object obj28 = obj25 + obj27;
							object obj29 = obj28 + 304;
							flag13 = flag12;
							obj10 = obj27;
							flag5 = flag11;
							goto IL_0c99;
							IL_0c99:
							// not recovered: Unmanaged memory load: [v822 @ X0_v49+8]
							obj12 = (UnityEngine.Object)0;
							// not recovered: Indirect call: [v822 @ X0_v49] (should have been resolved before IL gen)
							object obj30 = obj31 & 1;
							bool flag14 = obj30 == null;
							obj20 = obj19;
							vector5 = vector4;
							obj22 = obj21;
							num6 = num5;
							obj32 = (object)(&obj33);
							vector = vector6;
							time = (float)vector7;
							if (flag14)
							{
								break;
							}
							bool flag15 = obj15 == null;
							obj20 = obj19;
							vector5 = vector4;
							obj22 = obj21;
							num6 = num5;
							vector = vector6;
							time = (float)vector7;
							if (flag15)
							{
								goto IL_0b3a;
							}
							object obj34 = obj15;
							// not recovered: Unmanaged memory load: [v826 @ X8_v37+126]
							object obj35 = 0;
							// not recovered: Unmanaged memory load: [v826 @ X8_v37+126]
							if ((nint)0 == 0)
							{
								goto IL_052b;
							}
							// not recovered: Unmanaged memory load: [v826 @ X8_v37+90]
							object obj36 = (nint)0 + (nint)8;
							bool flag16 = flag13;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v862 @ X10_v16-8]
								num3 = 0f - (float)obj17;
								flag6 = num3 < 0f;
								// not recovered: Unmanaged memory load: [v862 @ X10_v16-8]
								if (0 == (nint)obj17)
								{
									break;
								}
								obj35--;
								num3 = (float)obj35 - 1f;
								flag6 = num3 < 0f;
								flag7 = num3 == 0f;
								obj10 = obj36 + 16;
								flag13 = (nint)obj35 != 1;
								flag16 = flag13;
								obj36 = obj10;
								if (flag13)
								{
									continue;
								}
								goto IL_052b;
							}
							object obj37 = obj34 + obj36;
							object obj38 = obj37 + 304;
							flag13 = flag16;
							obj10 = obj36;
							goto IL_0d67;
							IL_0d67:
							// not recovered: Indirect call: [v884 @ X0_v52] (should have been resolved before IL gen)
							bool flag17 = obj39;
							bool flag18 = !flag17;
							time = (float)vector7;
							bool flag19 = false;
							if (!flag18)
							{
								bool flag20 = (object)obj39 == null;
								obj20 = obj19;
								vector5 = vector4;
								obj22 = obj21;
								num6 = num5;
								vector = vector6;
								time = (float)vector7;
								obj12 = null;
								if (flag20)
								{
									goto IL_0b48;
								}
								// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+38]
								bool flag21 = (UnityEngine.Object)0;
								bool flag22 = !flag21;
								time = (float)vector7;
								flag19 = false;
								if (!flag22)
								{
									// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+B8]
									bool flag23 = (nint)0 == 0;
									time = (float)vector7;
									flag19 = false;
									if (!flag23)
									{
										// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+F8]
										bool flag24 = (nint)0 == 0;
										object obj40 = !flag24;
										time = (float)vector7;
										flag19 = false;
										if (obj40 == null)
										{
											bool flag25 = obj23 == null;
											object obj41 = !flag25;
											if (obj41 == null)
											{
												obj23 = 1;
											}
											// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+20]
											bool flag26 = WarNet._0024Xscigk((string)0);
											bool flag27 = !flag26;
											time = (float)vector7;
											flag5 = false;
											flag19 = false;
											if (!flag27)
											{
												Transform transform = _1.transform;
												// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+38]
												bool flag28 = (nint)0 == 0;
												obj20 = obj19;
												vector5 = vector4;
												obj22 = obj21;
												num6 = num5;
												obj32 = (object)(&obj33);
												vector = vector6;
												time = (float)vector7;
												flag5 = false;
												obj12 = null;
												if (flag28)
												{
													goto IL_0b7a;
												}
												// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+38]
												Vector3 position = ((Transform)0).position;
												bool flag29 = (object)transform == null;
												obj20 = obj19;
												vector5 = vector4;
												obj22 = obj21;
												num6 = num5;
												obj32 = (object)(&obj33);
												vector = vector6;
												time = (float)vector7;
												flag5 = false;
												obj12 = null;
												if (flag29)
												{
													goto IL_0b6c;
												}
												Vector3 vector8 = transform.InverseTransformPoint(vector7);
												// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+6C]
												obj21 = 0;
												// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
												// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+6C]
												double num7 = 0.0;
												// not recovered: Unmanaged memory load: [A1DDC8]
												num5 = num7 + 0.0;
												num3 = (float)vector7 - (float)num5;
												flag6 = num3 < 0f;
												flag7 = num3 == 0f;
												flag13 = vector7 > (object)num5;
												time = (float)vector7;
												flag5 = false;
												flag19 = false;
												if (!flag13)
												{
													// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+64]
													num5 = 0.0;
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+70]
													time = 0f + 0.5f;
													num3 = (float)vector6 - time;
													flag6 = num3 < 0f;
													flag7 = num3 == 0f;
													flag13 = vector6 > (object)time;
													flag5 = false;
													flag19 = false;
													if (!flag13)
													{
														float num8 = (float)vector4;
														// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+68]
														time = num8 - 0f;
														// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+74]
														nint num9 = 0;
														// not recovered: Unmanaged memory load: [A1DC98]
														vector6 = (Vector3)(num9 + 0);
														// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
														num3 = time - (float)vector6;
														flag6 = num3 < 0f;
														flag7 = num3 == 0f;
														flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)time) > System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector6);
														flag5 = false;
														flag19 = false;
														if (!flag13)
														{
															float time2 = Time.time;
															float num10 = time2 + 0.25f;
															object obj42 = obj18;
															// not recovered: Unmanaged memory load: [v983 @ X8_v44+98]
															object obj43 = 0;
															object obj44 = _1._0024ihHDYM * 63;
															// not recovered: Unmanaged memory load: [_1 @ X0 (Vehicle)+E4]
															double num11 = 0.0 * 0.5;
															// not recovered: Unmanaged memory load: [v947 @ X8_v45+18]
															nint num12 = 0;
															// not recovered: Unmanaged memory load: [v947 @ X8_v45+18]
															object obj45 = num12 + 0;
															// not recovered: Unmanaged memory load: [v947 @ X8_v45+20]
															nint num13 = 0;
															// not recovered: Unmanaged memory load: [v947 @ X8_v45+20]
															object obj46 = num13 + 0;
															vector6 = (Vector3)(obj44 + obj45);
															num5 = num11 + (double)obj46;
															// not recovered: Unmanaged memory load: [v888 @ X0_v54 (UnityEngine.Object)+20]
															WarNet._0024QUmAQT((string)0, (float)num4, vector6, _4: false, _5: true);
															_0024SUzLjj(_1);
															obj19 = 0;
															vector4 = vector3;
															time = (float)num4;
															flag5 = true;
															flag19 = false;
														}
													}
												}
											}
										}
									}
								}
							}
							bool flag30 = obj15 == null;
							object obj47 = !flag30;
							obj20 = obj19;
							vector5 = vector4;
							obj22 = obj21;
							num6 = num5;
							vector = vector6;
							obj12 = (UnityEngine.Object)flag19;
							obj24 = obj15;
							vector7 = (Vector3)time;
							flag11 = flag5;
							if (obj47 != null)
							{
								continue;
							}
							goto IL_0b2c;
							IL_052b:
							// not recovered: Method not found @186D9C8
							flag5 = false;
							goto IL_0d67;
							IL_03ac:
							// not recovered: Method not found @186D9C8
							flag5 = false;
							goto IL_0c99;
						}
						goto IL_0bff;
					}
				}
			}
		}
		goto IL_0b5e;
		IL_0b48:
		NullReferenceException ex = new NullReferenceException();
		obj32 = (object)(&obj33);
		goto IL_0b5e;
		IL_0b7a:
		NullReferenceException ex2 = new NullReferenceException();
		if ((nint)obj12 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		else
		{
			if ((nint)obj12 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		goto IL_0bff;
		IL_0b6c:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0b7a;
		IL_0b5e:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0b6c;
		IL_0b2c:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0b3a;
		IL_0bff:
		// not recovered: Method not found @15D4AE8
		return;
		IL_0b3a:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0b48;
	}

	[Token(Token = "0x6000A21")]
	[Address(RVA = "0x1B1AE78", Offset = "0x1B16E78", Length = "0x1C0")]
	public static void _0024SUzLjj(Vehicle _1)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+120]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+80]
		if ((bool)(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+120]
			Transform transform = ((Component)0).transform;
			Transform transform2 = _1.transform;
			Vector3 position = transform2.position;
			Vector3 position2 = default;
			transform.position = position2;
			// not recovered: Unmanaged memory load: [A1DF48]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D990]
			float pitch = UnityEngine.Random.Range(num, 0f);
			// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+120]
			((AudioSource)0).pitch = pitch;
			// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+120]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+80]
			((AudioSource)num2).PlayOneShot((AudioClip)0, 1f);
			// not recovered: Unmanaged memory load: [v61 @ X20_v4 (UnityEngine.Object)+90]
			if (!((UnityEngine.Object)0 != _1))
			{
				// not recovered: Unmanaged memory load: [A1DF48]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [A1D9F8]
				GunHands._0024HuNPDX(0, num3, 0f);
				// not recovered: Unmanaged memory load: [A1DF48]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [A1D9F8]
				GunHands._0024HuNPDX(1, num4, 0f);
			}
		}
	}

	[Token(Token = "0x6000A22")]
	[Address(RVA = "0x1B1B038", Offset = "0x1B17038", Length = "0x174")]
	public static void _0024GovaiG(Vehicle _1)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v99 @ X8_v10+98]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v87 @ X8_v12+90]
		if (!((UnityEngine.Object)0 == _1))
		{
			return;
		}
		object _2;
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CDB7C0]
			object obj7 = 0;
			nint num = (nint)_1;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [3CDB890]
			_2 = 0;
			// not recovered: Unmanaged memory load: [v169 @ X10_v2 (Il2CppClass<Vehicle>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v170 @ X9_v3+128]
			bool flag = num2 < 0;
			object obj9 = !flag;
			object obj10 = ~obj9;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [v169 @ X10_v2 (Il2CppClass<Vehicle>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v170 @ X9_v3+128]
				object obj11 = num3 + 0;
				// not recovered: Unmanaged memory load: [v188 @ X10_v4-8]
				if (0 == (nint)obj8)
				{
					// not recovered: Unmanaged memory load: [3CDB888]
					_2 = 0;
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDB890]
			_2 = 0;
		}
		ScreenNote._0024EBsKtf((string)_2, 1.5f);
	}

	[Token(Token = "0x6000A23")]
	[Address(RVA = "0x1B1A4D0", Offset = "0x1B164D0", Length = "0x15C")]
	public static Vector3 _0024akbuzd(Vector3 _1, ref float _2)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		Vector3 result;
		if (flag)
		{
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+30]
				flag = (UnityEngine.Object)0;
				if (!flag)
				{
					goto IL_01c5;
				}
				// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+30]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+30]
					result = ((Transform)0).position;
					// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+38]
					Vector3 vector = _1 - 0;
					if (_1 >= vector)
					{
						// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+38]
						Vector3 vector2 = _1 + 0;
						bool flag2 = _1 <= vector2;
						vector = _1;
						if (!flag2)
						{
							vector = vector2;
						}
					}
					// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+3C]
					object obj6 = default;
					object obj5 = obj6 - 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
					{
						// not recovered: Unmanaged memory load: [v63 @ X20_v4 (UnityEngine.Object)+3C]
						object obj7 = obj6 + 0;
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
						obj5 = obj6;
						if (!flag3)
						{
							obj5 = obj7;
						}
					}
					if (vector != _1 || obj5 != obj6)
					{
						float num = _2.m_value;
						// not recovered: Unmanaged memory load: [A1D790]
						float value = num * 0f;
						_2.m_value = value;
					}
					goto IL_0235;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		goto IL_01c5;
		IL_01c5:
		result = (Vector3)flag;
		goto IL_0235;
		IL_0235:
		return result;
	}

	[Token(Token = "0x6000A24")]
	[Address(RVA = "0x1B29E40", Offset = "0x1B25E40", Length = "0x94")]
	private Vehicle _0024jtegQP(Collider _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CDB9C0]
				object obj = 0;
				// not recovered: Method not found @1E45D68
				Vehicle result = default;
				return result;
			}
			return (Vehicle)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x1B29ED4", Offset = "0x1B25ED4", Length = "0x54")]
	private Vehicle _0024gRVmQY(byte _1)
	{
		int num = _1 & 0xFF;
		bool flag = num < 16;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			Vehicle[] array = all;
			if (all != null)
			{
				int num2 = _1 >> 4;
				int num3 = num2 & 0xF;
				if (num3 > array.Length)
				{
					goto IL_00a5;
				}
				object obj3 = num3 - 1;
				bool flag2 = (nint)obj3 < array.Length;
				object obj4 = !flag2;
				if (obj4 == null)
				{
					object obj5 = (object)all + obj3;
					// not recovered: Unmanaged memory load: [v88 @ X8_v5+20]
					return (Vehicle)0;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			return (Vehicle)(object)new IndexOutOfRangeException();
		}
		goto IL_00a5;
		IL_00a5:
		return null;
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x1B29F28", Offset = "0x1B25F28", Length = "0x1A8")]
	public static int _0024BcaPPG(Collider _1, string _2 = null)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		if (flag)
		{
			if (obj3 == null)
			{
				goto IL_01b7;
			}
			// not recovered: Unmanaged memory load: [v62 @ X20_v4 (UnityEngine.Object)+C4]
			if ((nint)0 != 0)
			{
				Vehicle vehicle = ((Vehicles)flag)._0024jtegQP(_1);
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v166 @ X0_v16+98]
				object obj7 = 0;
				bool flag2 = vehicle;
				bool flag3 = _2 == null;
				UnityEngine.Object obj8 = null;
				if (!flag3)
				{
					bool flag4 = !flag2;
					object obj9 = !flag4;
					obj8 = null;
					if (obj9 == null)
					{
						bool flag5 = (UnityEngine.Object)obj7;
						bool flag6 = !flag5;
						obj8 = null;
						if (!flag6)
						{
							if (obj7 == null)
							{
								goto IL_01b7;
							}
							RemotePlayer remotePlayer = ((PlayerNetwork)obj7)._0024AynqvE(_2);
							obj8 = remotePlayer;
						}
					}
				}
				bool flag7 = obj8;
				bool flag8 = !flag7;
				Vehicle vehicle2 = vehicle;
				if (!flag8)
				{
					if ((object)obj8 == null)
					{
						goto IL_01b7;
					}
					// not recovered: Unmanaged memory load: [v76 @ X23_v7 (UnityEngine.Object)+F8]
					Vehicle vehicle3 = ((Vehicles)obj3)._0024gRVmQY((byte)0);
					vehicle2 = vehicle3;
				}
				if ((bool)vehicle2)
				{
					if ((object)vehicle2 != null)
					{
						return vehicle2._0024ybOVDY;
					}
					goto IL_01b7;
				}
			}
		}
		return -1;
		IL_01b7:
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6000A27")]
	[Address(RVA = "0x1B2A0D0", Offset = "0x1B260D0", Length = "0x1F8")]
	public static bool _0024cqhJzJ(byte _1, Vector3 _2, Vector3 _3, float _4, float _5, Collider _6)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj5 = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				goto IL_0275;
			}
			Vehicle vehicle = ((Vehicles)obj3)._0024gRVmQY(_1);
			obj5 = vehicle;
		}
		float num = _4 - _5;
		bool flag3 = num < 0f;
		object obj6 = _4 ^ _5;
		object obj7 = _4 ^ num;
		object obj8 = obj6 & obj7;
		bool flag4 = (nint)obj8 < 0;
		bool flag5 = flag3 == flag4;
		bool flag6 = !flag5;
		bool flag7 = obj5;
		bool flag8 = !flag7;
		bool result = flag6;
		if (!flag8)
		{
			if (!(_4 < _5))
			{
				if (obj3 == null)
				{
					goto IL_0275;
				}
				Vehicle vehicle2 = ((Vehicles)flag7)._0024jtegQP(_6);
				bool flag9 = vehicle2 != obj5;
				bool flag10 = !flag9;
				object obj9 = !flag10;
				if (obj9 != null)
				{
					goto IL_015f;
				}
			}
			if ((object)obj5 != null)
			{
				nint num2 = (nint)obj5;
				int num3 = _1 & 0xF;
				// not recovered: Indirect call: [v171 @ X8_v11 (Il2CppClass<UnityEngine.Object>)+370] (should have been resolved before IL gen)
				object obj11 = default;
				object obj10 = obj11 & 1;
				if (obj10 != null)
				{
					goto IL_015f;
				}
				if (!(_4 < _5))
				{
					goto IL_0227;
				}
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v83 @ X22_v2 (UnityEngine.Object)+90]
					bool flag11 = (UnityEngine.Object)0 == obj5;
					bool flag12 = !flag11;
					object obj12 = !flag12;
					if (obj12 == null)
					{
						nint num4 = (nint)obj5;
						// not recovered: Indirect call: [v319 @ X8_v15 (Il2CppClass<UnityEngine.Object>)+360] (should have been resolved before IL gen)
						object obj14 = default;
						object obj13 = obj14 & 1;
						if (obj13 != null)
						{
							goto IL_0227;
						}
					}
					goto IL_0267;
				}
			}
			goto IL_0275;
		}
		goto IL_0328;
		IL_0267:
		result = true;
		goto IL_0328;
		IL_0328:
		return result;
		IL_015f:
		result = false;
		goto IL_0328;
		IL_0227:
		nint num5 = (nint)obj5;
		int num6 = _1 & 0xF;
		// not recovered: Unmanaged memory load: [v281 @ X8_v13 (Il2CppClass<UnityEngine.Object>)+380]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v281 @ X8_v13 (Il2CppClass<UnityEngine.Object>)+388]
		object obj16 = 0;
		// not recovered: Indirect jump: v234 @ X3_v1 (should have been resolved before IL gen)
		goto IL_0267;
		IL_0275:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x1B2A2C8", Offset = "0x1B262C8", Length = "0x1D8")]
	public static bool _0024EMaUkU(byte _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_01f4;
			}
			Vehicle vehicle = ((Vehicles)obj3)._0024gRVmQY(_1);
			if ((bool)vehicle)
			{
				// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+90]
				bool flag = vehicle == (UnityEngine.Object)0;
				bool flag2 = !flag;
				object obj5 = !flag2;
				if (obj5 != null)
				{
					goto IL_01d8;
				}
			}
			if ((bool)vehicle)
			{
				if ((object)vehicle == null)
				{
					goto IL_01f4;
				}
				nint num = (nint)vehicle;
				int num2 = _1 & 0xF;
				// not recovered: Indirect call: [v189 @ X8_v14 (Il2CppClass<Vehicle>)+390] (should have been resolved before IL gen)
				object obj7 = default;
				object obj6 = obj7 & 1;
				if (obj6 == null)
				{
					return false;
				}
			}
			// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+90]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+90]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+90]
				if ((nint)0 == 0)
				{
					goto IL_01f4;
				}
				object obj9 = obj8;
				// not recovered: Indirect jump: [v249 @ X8_v13+390] (should have been resolved before IL gen)
			}
		}
		goto IL_01d8;
		IL_01d8:
		return true;
		IL_01f4:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0x1B2A4A0", Offset = "0x1B264A0", Length = "0x114")]
	public static bool _0024akxNvh(byte _1, Collider _2)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj5 = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				goto IL_010a;
			}
			Vehicle vehicle = ((Vehicles)flag)._0024jtegQP(_2);
			obj5 = vehicle;
		}
		if ((bool)obj5)
		{
			if (obj3 != null)
			{
				Vehicle vehicle2 = ((Vehicles)obj3)._0024gRVmQY(_1);
				if (obj5 == vehicle2)
				{
					return true;
				}
				UnityEngine.Object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v57 @ X21_v4 (UnityEngine.Object)+90]
				return obj6 == (UnityEngine.Object)0;
			}
			goto IL_010a;
		}
		return false;
		IL_010a:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0x1B2A5B4", Offset = "0x1B265B4", Length = "0xEC")]
	public static bool _0024fTvbod(byte _1)
	{
		if (!_0024yOjqiO)
		{
			return false;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			byte _2 = default;
			Vehicle vehicle = ((Vehicles)obj3)._0024gRVmQY(_2);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v10+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v79 @ X8_v12+90]
				return vehicle != (UnityEngine.Object)0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A2B")]
	[Address(RVA = "0x1B2A6A0", Offset = "0x1B266A0", Length = "0x10C")]
	private bool _0024FzUErO(Vehicle _1)
	{
		bool flag = _0024zCAgYy == _1;
		if (flag)
		{
			return true;
		}
		Vehicle.Seat[] seats = _1.seats;
		Vehicles vehicles = (Vehicles)flag;
		int num = 0;
		RemotePlayer remotePlayer;
		while (true)
		{
			if (num < seats.Length)
			{
				remotePlayer = vehicles._0024HMkRiY(_1, num);
				bool flag2 = remotePlayer;
				bool flag3 = !flag2;
				object obj = !flag3;
				if (obj == null)
				{
					seats = _1.seats;
					num++;
					bool flag4 = _1.seats == null;
					object obj2 = !flag4;
					vehicles = (Vehicles)flag2;
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				break;
			}
			return false;
		}
		return Teams._0024pbHbyH(remotePlayer.Id);
	}

	[Token(Token = "0x6000A2C")]
	[Address(RVA = "0x1B133C4", Offset = "0x1B0F3C4", Length = "0x158")]
	public static bool _0024NgUpLa(Collider _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		if (flag)
		{
			if (obj3 == null)
			{
				goto IL_01de;
			}
			// not recovered: Unmanaged memory load: [v60 @ X20_v4 (UnityEngine.Object)+C4]
			if ((nint)0 != 0)
			{
				Vehicle vehicle = ((Vehicles)flag)._0024jtegQP(_1);
				if ((bool)vehicle)
				{
					if ((object)vehicle == null)
					{
						goto IL_01de;
					}
					if (~(vehicle._0024tZgcUi ? 1u : 0u) != 0)
					{
						bool flag2 = ((Vehicles)obj3)._0024FzUErO(vehicle);
						bool flag3 = !flag2;
						object obj5 = !flag3;
						if (obj5 == null)
						{
							bool flag4 = Teams._0024UkJxAf();
							bool flag5 = !flag4;
							object obj6 = !flag5;
							if (obj6 == null)
							{
								nint num = (nint)vehicle;
								// not recovered: Indirect call: [v150 @ X8_v18 (Il2CppClass<Vehicle>)+340] (should have been resolved before IL gen)
								object obj8 = default;
								object obj7 = obj8 & 1;
								bool flag6 = obj7 == null;
								object obj9 = !flag6;
								float _3 = _2;
								if (obj9 == null)
								{
									_3 = vehicle.plating * _2;
								}
								bool _4 = (byte)(obj8 & 1) != 0;
								((Vehicles)obj3)._0024SwuwRQ(vehicle, _3, _4);
							}
						}
						return true;
					}
				}
			}
		}
		return false;
		IL_01de:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A2D")]
	[Address(RVA = "0x1B2A7AC", Offset = "0x1B267AC", Length = "0x308")]
	private void _0024SwuwRQ(Vehicle _1, float _2, bool _3)
	{
		bool flag = _0024dQSjCt(_1, out var _);
		if (!flag)
		{
			goto IL_007e;
		}
		string _5 = ((Vehicles)flag)._0024eBNpgR;
		if (_3)
		{
			if ((object)_1 != null)
			{
				nint num = (nint)_1;
				// not recovered: Unmanaged memory load: [v89 @ X8_v27 (Il2CppClass<Vehicle>)+408]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v89 @ X8_v27 (Il2CppClass<Vehicle>)+400]
				object obj2 = 0;
				// not recovered: Indirect jump: v100 @ X3_v2 (should have been resolved before IL gen)
				goto IL_007e;
			}
		}
		else if ((object)_1 != null)
		{
			_1._0024zmtAXF(_2, _5);
			return;
		}
		goto IL_046c;
		IL_007e:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v219 @ X0_v12+98]
		object obj5 = 0;
		string text = _0024DbtWLS(_1);
		if (!(UnityEngine.Object)obj5 || text == null)
		{
			return;
		}
		float num2 = _2 * 10f;
		// not recovered: Method not found @3AE3D50
		double num3;
		float num4;
		float num5 = default;
		if (num2 < 0f)
		{
			if ((double)num2 == -0.5)
			{
				num3 = -1.0;
				num4 = num5;
				goto IL_04c2;
			}
			num4 = num2 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num2 == 0.5)
			{
				num3 = 1.0;
				num4 = num5;
				goto IL_04c2;
			}
			num4 = num2 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_050c;
		IL_046c:
		NullReferenceException ex = new NullReferenceException();
		goto IL_047a;
		IL_047a:
		throw new IndexOutOfRangeException();
		IL_050c:
		float num6 = num4 - 65535f;
		bool flag2 = num6 < 0f;
		object obj6 = num4 ^ 0xFFFF;
		object obj7 = num4 ^ num6;
		object obj8 = obj6 & obj7;
		bool flag3 = (nint)obj8 < 0;
		bool flag4 = flag2 == flag3;
		object obj9 = !flag4;
		object obj10 = ~obj9;
		float num7 = ((obj10 != null) ? 65535f : num4);
		if (_0024WpGVoB != null)
		{
			byte[] array = default;
			array[0] = 37;
			if ((object)_1 != null && _0024WpGVoB != null)
			{
				byte[] array2 = default;
				array2[1] = (byte)_1._0024ybOVDY;
				byte[] array3 = _0024WpGVoB;
				if (_0024WpGVoB != null)
				{
					bool flag5 = array3.Length < 2;
					object obj11 = !flag5;
					object obj12 = array3.Length - 2;
					bool flag6 = obj12 == null;
					object obj13 = ~obj11;
					object obj14 = obj13 | flag6;
					if (obj14 != null)
					{
						goto IL_047a;
					}
					object obj15 = ~num7;
					object obj16 = num7 & obj15;
					array3[2] = (byte)(int)obj16;
					if (_0024WpGVoB != null)
					{
						object obj17 = obj16 >> 8;
						byte[] array4 = default;
						array4[3] = (byte)(int)obj17;
						byte[] array5 = _0024WpGVoB;
						if (_0024WpGVoB != null)
						{
							bool flag7 = array5.Length < 4;
							object obj18 = !flag7;
							object obj19 = array5.Length - 4;
							bool flag8 = obj19 == null;
							object obj20 = ~obj18;
							object obj21 = obj20 | flag8;
							if (obj21 != null)
							{
								goto IL_047a;
							}
							array5[4] = (_3 ? ((byte)1) : ((byte)0));
							if (obj5 != null)
							{
								((PlayerNetwork)obj5)._0024QVlDOa(text, _0024WpGVoB, 5, true);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_046c;
		IL_04c2:
		double num8 = (double)num4 + num3;
		object obj22 = num4 & 1;
		bool flag9 = obj22 == null;
		object obj23 = !flag9;
		if (obj23 != null)
		{
			num4 = (float)num8;
		}
		goto IL_050c;
	}

	[Token(Token = "0x6000A2E")]
	[Address(RVA = "0x1B2AAB4", Offset = "0x1B26AB4", Length = "0xC4")]
	private bool _0024HmRoiT(Vehicle _1)
	{
		bool flag = _0024zCAgYy == _1;
		bool result;
		if (flag)
		{
			result = false;
			goto IL_015f;
		}
		if ((object)_1 != null)
		{
			Vehicle.Seat[] seats = _1.seats;
			if (_1.seats != null)
			{
				Vehicles vehicles = (Vehicles)flag;
				int num = 0;
				while (true)
				{
					object obj = num - seats.Length;
					bool flag2 = (nint)obj < 0;
					int num2 = num ^ seats.Length;
					int num3 = num ^ obj;
					int num4 = num2 & num3;
					bool flag3 = num4 < 0;
					bool flag4 = flag2 == flag3;
					bool flag5 = num >= seats.Length;
					result = flag4;
					if (flag5)
					{
						break;
					}
					RemotePlayer remotePlayer = vehicles._0024HMkRiY(_1, num);
					bool flag6 = remotePlayer;
					bool flag7 = !flag6;
					object obj2 = !flag7;
					result = flag4;
					if (obj2 != null)
					{
						break;
					}
					seats = _1.seats;
					num++;
					bool flag8 = _1.seats == null;
					object obj3 = !flag8;
					vehicles = (Vehicles)flag6;
					if (obj3 != null)
					{
						continue;
					}
					goto IL_014c;
				}
				goto IL_015f;
			}
		}
		goto IL_014c;
		IL_014c:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_015f:
		return result;
	}

	[Token(Token = "0x6000A30")]
	[Address(RVA = "0x1B142F0", Offset = "0x1B102F0", Length = "0x88")]
	public bool _0024pdBxAm(Vehicle _1)
	{
		object obj;
		if ((bool)_1)
		{
			bool flag = _0024HmRoiT(_1);
			obj = (flag ? 1 : 0) ^ 1;
		}
		else
		{
			obj = 0;
		}
		return (byte)(obj & 1) != 0;
	}

	[Token(Token = "0x6000A31")]
	[Address(RVA = "0x1B14378", Offset = "0x1B10378", Length = "0xB0")]
	public float _0024CpTZoP(Vehicle _1)
	{
		bool flag = (byte)(~(_0024WaPOCk ? 1u : 0u)) != 0;
		float result = 0f;
		if (!flag)
		{
			bool flag2 = _1;
			bool flag3 = !flag2;
			result = 0f;
			if (!flag3)
			{
				bool flag4 = (byte)(~(_1._0024tZgcUi ? 1u : 0u)) != 0;
				result = 0f;
				if (!flag4)
				{
					float time = Time.time;
					float num = _1._0024wBnZet + _1.recallDelay;
					float num2 = num - time;
					result = ((!(num2 < 0f)) ? num2 : 0f);
				}
			}
		}
		return result;
	}

	[Token(Token = "0x6000A32")]
	[Address(RVA = "0x1B14190", Offset = "0x1B10190", Length = "0x160")]
	public bool _0024gBrNlB(Vehicle _1)
	{
		if (~(_0024WaPOCk ? 1u : 0u) == 0 && (bool)_1 && _0024HmRoiT(_1))
		{
			if ((object)_1 != null)
			{
				if (~(_1._0024tZgcUi ? 1u : 0u) == 0)
				{
					float num = _0024CpTZoP(_1);
					bool flag = num < 0f;
					object obj = !flag;
					bool flag2 = num == 0f;
					object obj2 = ~obj;
					return (byte)((obj2 | flag2) ? 1 : 0) != 0;
				}
				Transform transform = _1.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					if ((object)_1.home != null)
					{
						Vector3 position2 = _1.home.position;
						object obj4 = default;
						object obj3 = obj4 - obj4;
						object obj6 = default;
						object obj5 = obj6 - obj6;
						object obj8 = default;
						object obj7 = obj8 - obj8;
						object obj9 = obj3 * obj3;
						object obj10 = obj5 * obj5;
						object obj11 = obj9 + obj10;
						object obj12 = obj7 * obj7;
						object obj13 = obj12 + obj11;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)25.0))
						{
							float num2 = _1.maxHealth;
							// not recovered: Unmanaged memory load: [A1DA18]
							float num3 = num2 * 0f;
							if (!(_1._0024IfvPZG < num3))
							{
								nint num4 = (nint)_1;
								// not recovered: Indirect jump: [v179 @ X8_v13 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
							}
						}
						return true;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000A33")]
	[Address(RVA = "0x1B13F40", Offset = "0x1B0FF40", Length = "0x250")]
	public void _0024XgYQXT(Vehicle _1)
	{
		if (!_0024gBrNlB(_1))
		{
			return;
		}
		if (_0024dQSjCt(_1, out var _))
		{
			if ((object)_1 != null)
			{
				_1._0024nYntJP();
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v266 @ X0_v35+98]
				object obj3 = 0;
				if ((bool)(UnityEngine.Object)obj3)
				{
					_0024DdVxdx(_1);
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v245 @ X0_v15+98]
			object obj6 = 0;
			string text = _0024DbtWLS(_1);
			if (!(UnityEngine.Object)obj6 || text == null)
			{
				return;
			}
			if (_0024WpGVoB != null)
			{
				byte[] array = default;
				array[0] = 37;
				if ((object)_1 != null && _0024WpGVoB != null)
				{
					byte[] array2 = default;
					array2[1] = (byte)_1._0024ybOVDY;
					if (_0024WpGVoB != null)
					{
						byte[] array3 = default;
						array3[2] = 0;
						byte[] array4 = _0024WpGVoB;
						if (_0024WpGVoB != null)
						{
							bool flag = array4.Length < 4;
							object obj7 = !flag;
							object obj8 = array4.Length - 4;
							bool flag2 = obj8 == null;
							object obj9 = ~obj7;
							object obj10 = obj9 | flag2;
							if (obj10 != null)
							{
								goto IL_02ab;
							}
							array4[4] = 2;
							if (obj6 != null)
							{
								((PlayerNetwork)obj6)._0024QVlDOa(text, _0024WpGVoB, 5, true);
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02ab;
		IL_02ab:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A34")]
	[Address(RVA = "0x1B2AB80", Offset = "0x1B26B80", Length = "0x2EC")]
	public unsafe static void _0024lugBig(string _1, Vector3 _2, float _3, float _4, int _5 = -1)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v89 @ X21_v4 (UnityEngine.Object)+C4]
		if ((nint)0 == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v89 @ X21_v4 (UnityEngine.Object)+20]
		object obj5 = 0;
		float num = _4;
		// not recovered: Unmanaged memory load: [A1DE3C]
		float num2 = num * 0f;
		float num4 = default;
		float num3 = num4;
		double num6 = default;
		double num5 = num6;
		object obj6 = 0;
		float num7 = num2;
		object obj7 = 0;
		Vector3 point = default;
		double num8 = default;
		while (true)
		{
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v212 @ X8_v13+18]
			bool flag = (nint)obj8 < 0;
			object obj9 = !flag;
			object obj10 = obj7;
			// not recovered: Unmanaged memory load: [v212 @ X8_v13+18]
			if ((nint)obj10 >= 0)
			{
				return;
			}
			if (obj9 != null)
			{
				break;
			}
			object obj11 = obj5 + obj7;
			// not recovered: Unmanaged memory load: [v267 @ X8_v14+20]
			Vehicle vehicle = (Vehicle)0;
			bool flag2 = (byte)(~(vehicle._0024tZgcUi ? 1u : 0u)) != 0;
			object obj12 = !flag2;
			object obj17;
			bool flag8;
			if (obj12 == null && ((Vehicles)obj3)._0024dQSjCt(vehicle, out bool _))
			{
				Transform transform = vehicle.transform;
				Vector3 vector = transform.InverseTransformPoint(_2);
				Bounds bounds = (Bounds)(vehicle + 96);
				num7 = ((Bounds*)bounds)->Internal_SqrDistance(in point);
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj15;
				if (_5 == (nint)obj7)
				{
					bool flag3;
					bool flag4;
					bool flag5;
					if (num8 < 6.0)
					{
						flag3 = vehicle.warheads < 0;
						flag4 = vehicle.warheads == 0;
						int num9 = vehicle.warheads ^ vehicle.warheads;
						int num10 = vehicle.warheads & num9;
						flag5 = num10 < 0;
					}
					else
					{
						flag5 = false;
						flag4 = true;
						flag3 = false;
					}
					bool flag6 = flag3 == flag5;
					object obj13 = !flag4;
					object obj14 = flag6 & obj13;
					obj15 = obj14;
					num7 = 6f;
				}
				else
				{
					obj15 = 0;
				}
				bool flag7 = !(num8 < (double)_3) && obj15 == null;
				point = _2;
				num3 = num4;
				num5 = num6;
				flag8 = (byte)(int)bounds != 0;
				if (!flag7)
				{
					bool flag9 = string.IsNullOrEmpty(_1);
					bool flag10 = !flag9;
					object obj16 = !flag10;
					obj17 = obj6;
					if (obj16 == null)
					{
						string text = ((Vehicles)flag9)._0024eBNpgR;
						bool flag11 = _1 == text;
						bool flag12 = !flag11;
						object obj18 = !flag12;
						obj17 = obj6;
						if (obj18 == null)
						{
							// not recovered: Unmanaged memory load: [v89 @ X21_v4 (UnityEngine.Object)+90]
							bool flag13 = (UnityEngine.Object)0 == vehicle;
							bool flag14 = !flag13;
							obj17 = obj6;
							if (!flag14)
							{
								bool flag15 = obj6 == null;
								object obj19 = !flag15;
								if (obj19 == null)
								{
									obj6 = 1;
								}
								flag8 = Teams._0024pbHbyH(_1);
								bool flag16 = !flag8;
								object obj20 = !flag16;
								obj17 = obj6;
								point = _2;
								num3 = num4;
								num5 = num6;
								if (obj20 != null)
								{
									goto IL_0580;
								}
							}
						}
					}
					float num13;
					if (vehicle.warheads >= 1)
					{
						float num11 = vehicle.maxHealth / (float)vehicle.warheads;
						double num12 = (double)num11 + 1.0;
						bool flag17 = obj15 == null;
						num5 = vehicle.maxHealth;
						num7 = (float)num12;
						num13 = (float)num12;
						if (!flag17)
						{
							goto IL_0418;
						}
					}
					else
					{
						bool flag18 = obj15 == null;
						object obj21 = !flag18;
						num5 = num6;
						num7 = 2.139095E+09f;
						num13 = 2.139095E+09f;
						if (obj21 != null)
						{
							goto IL_0418;
						}
					}
					float num14 = (float)num8 / _3;
					num3 = vehicle.blastTaken;
					num8 = 1.0 - (double)num14;
					float num15 = vehicle.blastTaken * _4;
					double num16 = num8 * (double)num15;
					num5 = num8 * num16;
					if (!((double)num13 < num5))
					{
						num13 = (float)num5;
					}
					vehicle._0024zmtAXF(num13, _1);
					bool flag19 = !((double)num4 < -5.5);
					point = _2;
					obj6 = obj17;
					num7 = -5.5f;
					flag8 = (byte)(int)vehicle != 0;
					if (!flag19)
					{
						nint num17 = (nint)vehicle;
						float num18 = num2 * (float)num8;
						num7 = (float)num8 * num18;
						// not recovered: Indirect call: [v402 @ X8_v22 (Il2CppClass<Vehicle>)+400] (should have been resolved before IL gen)
						point = _2;
						obj6 = obj17;
					}
				}
			}
			goto IL_0580;
			IL_0580:
			// not recovered: Unmanaged memory load: [v89 @ X21_v4 (UnityEngine.Object)+20]
			obj5 = 0;
			obj7++;
			// not recovered: Unmanaged memory load: [v89 @ X21_v4 (UnityEngine.Object)+20]
			bool flag20 = (nint)0 == 0;
			object obj22 = !flag20;
			if (obj22 == null)
			{
				throw new NullReferenceException();
			}
			continue;
			IL_0418:
			vehicle._0024zmtAXF(num7, _1);
			point = _2;
			num3 = num4;
			obj6 = obj17;
			flag8 = (byte)(int)vehicle != 0;
			goto IL_0580;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A35")]
	[Address(RVA = "0x1B25BC0", Offset = "0x1B21BC0", Length = "0x2F8")]
	private void _0024BzbLRL(Vehicle _1, string _2, bool _3)
	{
		bool flag;
		if ((object)_1 != null)
		{
			if (~(_1._0024tZgcUi ? 1u : 0u) == 0)
			{
				return;
			}
			flag = _0024zCAgYy == _1;
			bool flag2 = !_3;
			int num = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v346 @ X0_v24+98]
				object obj3 = 0;
				bool flag3 = (UnityEngine.Object)obj3;
				bool flag4 = !flag3;
				num = 0;
				if (!flag4)
				{
					Encoding uTF = Encoding.UTF8;
					if (uTF != null)
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj4 = 0;
						nint num2 = (nint)uTF;
						if (_2 == null)
						{
							string text = (string)obj4;
						}
						else
						{
							string text = _2;
						}
						// not recovered: Indirect call: [v81 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
						Array array = default;
						if (array != null)
						{
							// not recovered: Unmanaged memory load: [v141 @ X0_v29 (System.Array)+18]
							object obj5 = -80;
							bool flag5 = (nint)obj5 < 0;
							// not recovered: Unmanaged memory load: [v141 @ X0_v29 (System.Array)+18]
							int num3 = (int)((nint)0 ^ (nint)0x50);
							// not recovered: Unmanaged memory load: [v141 @ X0_v29 (System.Array)+18]
							int num4 = 0 ^ obj5;
							int num5 = num3 & num4;
							bool flag6 = num5 < 0;
							bool flag7 = flag5 == flag6;
							object obj6 = !flag7;
							object obj7 = ~obj6;
							int num6;
							if (obj7 == null)
							{
								// not recovered: Unmanaged memory load: [v141 @ X0_v29 (System.Array)+18]
								num6 = 0;
							}
							else
							{
								num6 = 80;
							}
							if (_0024WpGVoB != null)
							{
								byte[] array2 = default;
								array2[0] = 38;
								if (_0024WpGVoB != null)
								{
									byte[] array3 = default;
									array3[1] = (byte)_1._0024ybOVDY;
									byte[] array4 = _0024WpGVoB;
									if (_0024WpGVoB != null)
									{
										bool flag8 = array4.Length < 2;
										object obj8 = !flag8;
										object obj9 = array4.Length - 2;
										bool flag9 = obj9 == null;
										object obj10 = ~obj8;
										object obj11 = obj10 | flag9;
										if (obj11 != null)
										{
											goto IL_0383;
										}
										array4[2] = (byte)num6;
										Buffer.BlockCopy(array, 0, _0024WpGVoB, 3, num6);
										object obj12 = obj;
										// not recovered: Unmanaged memory load: [v400 @ X0_v32+98]
										object obj13 = 0;
										if (obj13 != null)
										{
											num = num6 + 3;
											((PlayerNetwork)obj13)._0024JyIUcS(_0024WpGVoB, num, true);
											goto IL_02e1;
										}
									}
								}
							}
						}
					}
					goto IL_0375;
				}
			}
			goto IL_02e1;
		}
		goto IL_0375;
		IL_0383:
		throw new IndexOutOfRangeException();
		IL_02e1:
		if (flag)
		{
			_0024YoYunR(_1: false);
			_1._0024VajFhv(_2);
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v354 @ X8_v12+98]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v355 @ X8_v13+18]
			object obj17 = (nint)0 * (nint)0;
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			WarNet._0024NnModg(_2, (Vector3)obj17);
		}
		else
		{
			_1._0024VajFhv(_2);
		}
		return;
		IL_0375:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0383;
	}

	[Token(Token = "0x6000A36")]
	[Address(RVA = "0x1B2670C", Offset = "0x1B2270C", Length = "0x320")]
	private void _0024DdVxdx(Vehicle _1, bool _2 = false)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		object obj3;
		byte[] array3;
		object obj5 = default;
		if (_0024WpGVoB != null)
		{
			// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
			obj3 = 0;
			byte[] array = default;
			array[0] = 35;
			if ((object)_1 != null && _0024WpGVoB != null)
			{
				byte[] array2 = default;
				array2[1] = (byte)_1._0024ybOVDY;
				array3 = _0024WpGVoB;
				if (~(_1._0024tZgcUi ? 1u : 0u) == 0)
				{
					bool flag = _0024WpGVoB == null;
					object obj4 = !flag;
					obj5 = 1;
					if (obj4 != null)
					{
						goto IL_011f;
					}
				}
				else
				{
					nint num = (nint)_1;
					// not recovered: Indirect call: [v200 @ X8_v20 (Il2CppClass<Vehicle>)+270] (should have been resolved before IL gen)
					if (_0024WpGVoB != null)
					{
						goto IL_011f;
					}
				}
			}
		}
		goto IL_0485;
		IL_0493:
		throw new IndexOutOfRangeException();
		IL_0485:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0493;
		IL_011f:
		bool flag2 = array3.Length < 2;
		object obj6 = !flag2;
		object obj7 = array3.Length - 2;
		bool flag3 = obj7 == null;
		object obj8 = ~obj6;
		object obj9 = obj8 | flag3;
		if (obj9 == null)
		{
			array3[2] = (byte)(int)obj5;
			float time = Time.time;
			int _3 = default;
			_0024JUebkH(ref _3, time);
			Transform transform = _1.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				_0024JUebkH(ref _3, time);
				float _4 = default;
				_0024JUebkH(ref _3, _4);
				float _5 = default;
				_0024JUebkH(ref _3, _5);
				Transform transform2 = _1.transform;
				if ((object)transform2 != null)
				{
					Quaternion rotation = transform2.rotation;
					_0024TmZZhn(ref _3, _5);
					_0024TmZZhn(ref _3, _4);
					_0024TmZZhn(ref _3, _5);
					float _6 = default;
					_0024TmZZhn(ref _3, _6);
					float _7 = (float)_1._0024ihHDYM / 1.1146363E+09f;
					_0024TmZZhn(ref _3, _7);
					// not recovered: Unmanaged memory load: [_1 @ X1 (Vehicle)+E0]
					float _8 = 0f / 1.1146363E+09f;
					_0024TmZZhn(ref _3, _8);
					// not recovered: Unmanaged memory load: [_1 @ X1 (Vehicle)+E4]
					float _9 = 0f / 1.1146363E+09f;
					_0024TmZZhn(ref _3, _9);
					nint num2 = (nint)_1;
					// not recovered: Indirect call: [v365 @ X8_v15 (Il2CppClass<Vehicle>)+1C0] (should have been resolved before IL gen)
					float _10 = default;
					_0024TmZZhn(ref _3, _10);
					float _11 = default;
					_0024TmZZhn(ref _3, _11);
					float _12 = default;
					_0024TmZZhn(ref _3, _12);
					float num3 = _1._0024IfvPZG;
					if (_1._0024IfvPZG < 0f)
					{
						num3 = 0f;
					}
					float _13 = num3 / 1.1572347E+09f;
					_0024TmZZhn(ref _3, _13);
					if (_2)
					{
						int[] array4 = _0024Quhqnc;
						if (_0024Quhqnc != null)
						{
							bool flag4 = _1._0024ybOVDY < array4.Length;
							object obj10 = !flag4;
							if (obj10 != null)
							{
								goto IL_0493;
							}
							object obj11 = _0024Quhqnc + _1._0024ybOVDY;
							// not recovered: Unmanaged memory load: [v203 @ X8_v19+20]
							int _14 = (int)((nint)0 + (nint)1);
							if (obj3 != null)
							{
								((PlayerNetwork)obj3)._0024lwBgJM(_0024WpGVoB, _3, _14);
								return;
							}
						}
					}
					else if (obj3 != null)
					{
						((PlayerNetwork)obj3)._0024JyIUcS(_0024WpGVoB, _3, false);
						return;
					}
				}
			}
			goto IL_0485;
		}
		goto IL_0493;
	}

	[Token(Token = "0x6000A37")]
	[Address(RVA = "0x1B15E18", Offset = "0x1B11E18", Length = "0x310")]
	public static void _0024lgsGxK(Vehicle _1, int _2, byte _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v97 @ X8_v9+98]
		object obj6 = 0;
		bool flag = (UnityEngine.Object)obj6;
		int num = _3 & 0xFF;
		if (num == 1 && flag)
		{
			// not recovered: Unmanaged memory load: [3CDB7C0]
			object obj7 = 0;
			object obj8 = obj7;
			nint num2 = (nint)_1;
			// not recovered: Unmanaged memory load: [v187 @ X8_v45 (Il2CppClass<Vehicle>)+128]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v186 @ X1_v13+128]
			bool flag2 = num3 < 0;
			object obj9 = !flag2;
			object obj10 = ~obj9;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [v187 @ X8_v45 (Il2CppClass<Vehicle>)+A8]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v186 @ X1_v13+128]
				object obj11 = num4 + 0;
				// not recovered: Unmanaged memory load: [v252 @ X8_v47-8]
				if (0 == (nint)obj8)
				{
					object obj12 = obj4;
					// not recovered: Unmanaged memory load: [v287 @ X8_v49+98]
					object obj13 = 0;
					string _4 = ((Tank)_1)._0024ApJcJl(_2);
					((Vehicles)obj13)._0024YRJEHg(_4);
					goto IL_0313;
				}
			}
			InvalidCastException ex = new InvalidCastException();
			goto IL_02cd;
		}
		goto IL_0313;
		IL_0313:
		object obj14 = obj4;
		// not recovered: Unmanaged memory load: [v166 @ X8_v18+98]
		object obj15 = 0;
		bool flag3 = (UnityEngine.Object)obj15;
		int num5 = _3 & 0xFF;
		bool flag4 = num5 == 0;
		object obj16 = !flag4;
		if (obj16 == null && flag3)
		{
			object obj17 = obj4;
			// not recovered: Unmanaged memory load: [v329 @ X8_v35+98]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [3CDB7C8]
			object _5 = 0;
			((Vehicles)obj18)._0024YRJEHg((string)_5);
		}
		object obj19 = obj4;
		// not recovered: Unmanaged memory load: [v282 @ X8_v23+98]
		object obj20 = 0;
		if (!(UnityEngine.Object)obj20 || !(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj21 = obj4;
		// not recovered: Unmanaged memory load: [v394 @ X8_v27+98]
		object obj22 = 0;
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v235 @ X8_v29+A0]
		byte[] array = (byte[])0;
		array[0] = 0;
		bool flag5 = array.Length < 2;
		object obj24 = !flag5;
		object obj25 = array.Length - 2;
		bool flag6 = obj25 == null;
		array[1] = (byte)_1._0024ybOVDY;
		object obj26 = ~obj24;
		object obj27 = obj26 | flag6;
		if (obj27 == null)
		{
			array[2] = (byte)_2;
			array[3] = _3;
			((PlayerNetwork)obj3)._0024JyIUcS(array, 4, true);
			return;
		}
		goto IL_02cd;
		IL_02cd:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A38")]
	[Address(RVA = "0x1B2AF30", Offset = "0x1B26F30", Length = "0x988")]
	public void _0024XNztQK(string _1, byte[] _2, int _3)
	{
		int num = default;
		byte b = (byte)(num - 3);
		if (num < 3 || ~(_0024WaPOCk ? 1u : 0u) != 0)
		{
			return;
		}
		UnityEngine.Object obj2;
		bool _5;
		float _6 = default;
		float num6 = default;
		float num13 = default;
		float num15 = default;
		float _8 = default;
		float _9 = default;
		float _10 = default;
		float num16 = default;
		UnityEngine.Object obj48;
		if (_2 != null)
		{
			Vehicle[] array = all;
			if (all != null)
			{
				if (array.Length > _2[1])
				{
					object obj = all + _2[1];
					// not recovered: Unmanaged memory load: [v1060 @ X8_v69+20]
					obj2 = (UnityEngine.Object)0;
				}
				else
				{
					obj2 = null;
				}
				if (!obj2)
				{
					return;
				}
				if (_2[0] <= 36)
				{
					if (_2[0] != 35)
					{
						if (_2[0] != 36)
						{
							return;
						}
						bool flag = num < 8;
						object obj3 = !flag;
						object obj4 = ~obj3;
						if (obj4 != null)
						{
							return;
						}
						bool flag2 = _2.Length < 2;
						object obj5 = !flag2;
						object obj6 = _2.Length - 2;
						bool flag3 = obj6 == null;
						object obj7 = ~obj5;
						object obj8 = obj7 | flag3;
						if (obj8 == null)
						{
							if ((object)obj2 != null)
							{
								// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v428 @ X8_v23+18]
									if ((nint)0 <= (nint)(int)_2[2])
									{
										return;
									}
									// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
									object obj10 = (nint)0 + (nint)(int)_2[2];
									// not recovered: Unmanaged memory load: [v1222 @ X8_v24+20]
									object obj11 = 0;
									// not recovered: Unmanaged memory load: [v1222 @ X8_v24+20]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v429 @ X8_v25+48]
										bool flag4 = (UnityEngine.Object)0;
										if (!flag4)
										{
											return;
										}
										bool flag5 = _2.Length < 2;
										object obj12 = !flag5;
										object obj13 = _2.Length - 2;
										bool flag6 = obj13 == null;
										object obj14 = ~obj12;
										object obj15 = obj14 | flag6;
										if (obj15 != null)
										{
											goto IL_16ab;
										}
										RemotePlayer remotePlayer = ((Vehicles)flag4)._0024HMkRiY((Vehicle)obj2, _2[2]);
										if (!remotePlayer)
										{
											return;
										}
										if ((object)remotePlayer != null)
										{
											bool flag7 = remotePlayer.Id != _1;
											bool flag8 = !flag7;
											object obj16 = !flag8;
											if (obj16 != null)
											{
												return;
											}
											int _4 = default;
											float num2 = _0024kBaPHD(_2, ref _4);
											float num3 = _0024kBaPHD(_2, ref _4);
											bool flag9 = _2.Length < 2;
											object obj17 = !flag9;
											object obj18 = _2.Length - 2;
											bool flag10 = obj18 == null;
											object obj19 = ~obj17;
											object obj20 = obj19 | flag10;
											if (obj20 != null)
											{
												goto IL_16ab;
											}
											// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
											object obj21 = 0;
											// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
											if ((nint)0 != 0)
											{
												byte b2 = _2[2];
												// not recovered: Unmanaged memory load: [v909 @ X9_v11+18]
												bool flag11 = (nint)(int)b2 < (nint)0;
												object obj22 = !flag11;
												if (obj22 != null)
												{
													goto IL_16ab;
												}
												// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
												object obj23 = (nint)0 + (nint)(int)_2[2];
												// not recovered: Unmanaged memory load: [v910 @ X9_v12+20]
												object obj24 = 0;
												// not recovered: Unmanaged memory load: [v910 @ X9_v12+20]
												if ((nint)0 != 0)
												{
													bool flag12 = _4 < _2.Length;
													object obj25 = !flag12;
													if (obj25 != null)
													{
														goto IL_16ab;
													}
													// not recovered: Unmanaged memory load: [v704 @ X10_v7+48]
													object obj26 = 0;
													// not recovered: Unmanaged memory load: [v704 @ X10_v7+48]
													if ((nint)0 != 0)
													{
														object obj27 = _2 + _4;
														object obj28 = obj26;
														float num4 = num2 * 1.1274813E+09f;
														// not recovered: Unmanaged memory load: [v1362 @ X8_v30+20]
														object obj29 = -1;
														bool flag13 = obj29 == null;
														float num5 = num3 * 1.1274813E+09f;
														// not recovered: Indirect jump: [v708 @ X9_v14+1D0] (should have been resolved before IL gen)
														goto IL_070d;
													}
												}
											}
										}
									}
								}
							}
							goto IL_169d;
						}
					}
					else
					{
						bool flag14 = num < 41;
						object obj30 = !flag14;
						object obj31 = ~obj30;
						if (obj31 != null)
						{
							return;
						}
						bool flag15 = _0024dQSjCt((Vehicle)obj2, out _5);
						bool flag16 = !flag15;
						object obj32 = !flag16;
						if (obj32 != null)
						{
							return;
						}
						string text = _0024DbtWLS((Vehicle)obj2);
						bool flag17 = text != _1;
						bool flag18 = !flag17;
						object obj33 = !flag18;
						if (obj33 != null)
						{
							return;
						}
						bool flag19 = _2.Length < 2;
						object obj34 = !flag19;
						object obj35 = _2.Length - 2;
						bool flag20 = obj35 == null;
						object obj36 = ~obj34;
						object obj37 = obj36 | flag20;
						if (obj37 == null)
						{
							int _7 = default;
							_6 = _0024vgjxzG(_2, ref _7);
							num6 = _0024vgjxzG(_2, ref _7);
							float num7 = _0024vgjxzG(_2, ref _7);
							float num8 = _0024vgjxzG(_2, ref _7);
							float num9 = _0024kBaPHD(_2, ref _7);
							float num10 = _0024kBaPHD(_2, ref _7);
							float num11 = _0024kBaPHD(_2, ref _7);
							float num12 = _0024kBaPHD(_2, ref _7);
							num13 = _0024kBaPHD(_2, ref _7);
							float num14 = _0024kBaPHD(_2, ref _7);
							num15 = _0024kBaPHD(_2, ref _7);
							_8 = _0024kBaPHD(_2, ref _7);
							_9 = _0024kBaPHD(_2, ref _7);
							_10 = _0024kBaPHD(_2, ref _7);
							num16 = _0024kBaPHD(_2, ref _7);
							float num17 = num6 + num7;
							float num18 = num17 + num8;
							object obj38 = num18 & 0x7FFFFFFF;
							bool flag21 = (nint)obj38 < 2139095040;
							object obj39 = !flag21;
							object obj40 = obj38 - 2139095040;
							bool flag22 = obj40 == null;
							object obj41 = !flag22;
							object obj42 = obj39 & obj41;
							if (obj42 != null)
							{
								return;
							}
							float num19 = num6 * num6;
							float num20 = num7 * num7;
							float num21 = num19 + num20;
							float num22 = num8 * num8;
							float num23 = num21 + num22;
							// not recovered: Unmanaged memory load: [A1DCC0]
							if (num23 > 0f)
							{
								return;
							}
							if (_2[2] != 1)
							{
								goto IL_13b9;
							}
							if ((object)obj2 != null)
							{
								// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+D4]
								bool flag23 = (nint)0 == 0;
								object obj43 = !flag23;
								string text2 = null;
								if (obj43 == null)
								{
									_0024BzbLRL((Vehicle)obj2, null, _3: false);
									text2 = null;
								}
								// not recovered: Method not found @1B2BDD8
								goto IL_13e0;
							}
							goto IL_169d;
						}
					}
					goto IL_16ab;
				}
				if (_2[0] == 37)
				{
					goto IL_070d;
				}
				if (_2[0] != 38)
				{
					if (_2[0] != 55)
					{
						return;
					}
					if ((object)obj2 != null)
					{
						// not recovered: Unmanaged memory load: [3CDB7C0]
						object obj44 = 0;
						nint num24 = (nint)obj2;
						object obj45 = obj44;
						// not recovered: Unmanaged memory load: [v1123 @ X9_v24 (Il2CppClass<UnityEngine.Object>)+128]
						nint num25 = 0;
						// not recovered: Unmanaged memory load: [v1124 @ X8_v68+128]
						bool flag24 = num25 < 0;
						object obj46 = !flag24;
						if (obj46 != null)
						{
							// not recovered: Unmanaged memory load: [v1123 @ X9_v24 (Il2CppClass<UnityEngine.Object>)+A8]
							nint num26 = 0;
							// not recovered: Unmanaged memory load: [v1124 @ X8_v68+128]
							object obj47 = num26 + 0;
							// not recovered: Unmanaged memory load: [v1165 @ X9_v26-8]
							obj48 = ((0 != (nint)obj45) ? null : obj2);
							goto IL_16e2;
						}
					}
					obj48 = null;
					goto IL_16e2;
				}
				string text3 = _0024DbtWLS((Vehicle)obj2);
				bool flag25 = text3 != _1;
				if (!flag25)
				{
					goto IL_09b6;
				}
				RemotePlayer remotePlayer2 = ((Vehicles)flag25)._0024HMkRiY((Vehicle)obj2, 0);
				if (!remotePlayer2 || !_0024uJNaVh._0024XivJNt(_1))
				{
					return;
				}
				if ((object)obj2 != null)
				{
					Transform transform = ((Component)obj2).transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						Vector3 _11 = default;
						if (_0024uJNaVh._0024GeBMpQ(_1, _11, 40f))
						{
							goto IL_09b6;
						}
						return;
					}
				}
			}
		}
		goto IL_169d;
		IL_070d:
		if (num == 3 || !_0024dQSjCt((Vehicle)obj2, out _5))
		{
			return;
		}
		bool flag26 = num < 5;
		object obj49 = !flag26;
		object obj50 = ~obj49;
		float _12;
		if (obj50 == null)
		{
			bool flag27 = _2.Length < 4;
			object obj51 = !flag27;
			object obj52 = _2.Length - 4;
			bool flag28 = obj52 == null;
			object obj53 = ~obj51;
			object obj54 = obj53 | flag28;
			if (obj54 != null)
			{
				goto IL_16ab;
			}
			double num27 = (double)(int)_2[2] / 10.0;
			bool flag29 = _2[4] == 1;
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			if (flag29)
			{
				if ((object)obj2 != null)
				{
					nint num28 = (nint)obj2;
					// not recovered: Unmanaged memory load: [v801 @ X8_v39 (Il2CppClass<UnityEngine.Object>)+408]
					object obj55 = 0;
					// not recovered: Unmanaged memory load: [v801 @ X8_v39 (Il2CppClass<UnityEngine.Object>)+400]
					object obj56 = 0;
					// not recovered: Indirect jump: v607 @ X3_v6 (should have been resolved before IL gen)
					goto IL_13b9;
				}
				goto IL_169d;
			}
			bool flag30 = _2[4] != 2;
			_12 = (float)num27;
			if (!flag30)
			{
				_0024XgYQXT((Vehicle)obj2);
				return;
			}
		}
		else
		{
			bool flag31 = _2.Length < 2;
			object obj57 = !flag31;
			object obj58 = _2.Length - 2;
			bool flag32 = obj58 == null;
			object obj59 = ~obj57;
			object obj60 = obj59 | flag32;
			if (obj60 != null)
			{
				goto IL_16ab;
			}
			double num29 = (double)(int)_2[2] / 10.0;
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			_12 = (float)num29;
		}
		if ((object)obj2 != null)
		{
			((Vehicle)obj2)._0024zmtAXF(_12, _1);
			return;
		}
		goto IL_169d;
		IL_169d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_16ab;
		IL_14cc:
		if (_2[3] == 1 && ((Tank)obj48)._0024nKjbPr((int)_2[2]))
		{
			// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
				((TankGun)0)._0024RtdQhz();
				return;
			}
		}
		else
		{
			if (_2[3] != 100 || !((Tank)obj48)._0024nKjbPr((int)_2[2]))
			{
				int _13 = _2[3] - 2;
				bool flag33 = _2[3] < 2;
				object obj61 = !flag33;
				object obj62 = ~obj61;
				if (obj62 == null && _2[3] != 100)
				{
					((Tank)obj48)._0024cWiQrS((int)_2[2], _13);
				}
				return;
			}
			// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
				((TankGun)0)._0024yyjnpy(0f);
				return;
			}
		}
		goto IL_169d;
		IL_13e0:
		object obj63 = _2[2] - 1;
		bool _14 = obj63 == null;
		float num30 = num13 * 1.1146363E+09f;
		float _15 = num15 * 1.1146363E+09f;
		((Vehicle)obj2)._0024ozfznm(_1, _6, (Vector3)num6, (Quaternion)num16, (Vector3)num30, _15, _8, _9, _10, _14);
		if (_2[2] != 1)
		{
			// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+D4]
			bool flag34 = (nint)0 == 0;
			object obj64 = !flag34;
			if (obj64 == null)
			{
				nint num31 = (nint)obj2;
				// not recovered: Indirect call: [v440 @ X8_v21 (Il2CppClass<UnityEngine.Object>)+280] (should have been resolved before IL gen)
			}
		}
		return;
		IL_09b6:
		bool flag35 = _2.Length < 2;
		object obj65 = !flag35;
		object obj66 = _2.Length - 2;
		bool flag36 = obj66 == null;
		object obj67 = ~obj65;
		object obj68 = obj67 | flag36;
		if (obj68 == null)
		{
			object obj69 = _2[2] - b;
			bool flag37 = (nint)obj69 < 0;
			int num32 = _2[2] ^ b;
			int num33 = _2[2] ^ obj69;
			int num34 = num32 & num33;
			bool flag38 = num34 < 0;
			bool flag39 = flag37 == flag38;
			object obj70 = !flag39;
			object obj71 = ~obj70;
			byte b3 = ((obj71 != null) ? b : _2[2]);
			string _16;
			if (b3 != 0)
			{
				Encoding uTF = Encoding.UTF8;
				if (uTF == null)
				{
					goto IL_169d;
				}
				nint num35 = (nint)uTF;
				// not recovered: Indirect call: [v1257 @ X8_v44 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
				string text4 = default;
				_16 = text4;
			}
			else
			{
				_16 = null;
			}
			_0024BzbLRL((Vehicle)obj2, _16, _3: false);
			return;
		}
		goto IL_16ab;
		IL_16ab:
		throw new IndexOutOfRangeException();
		IL_13b9:
		// not recovered: Method not found @1B2BDD8
		if ((object)obj2 != null)
		{
			goto IL_13e0;
		}
		goto IL_169d;
		IL_16e2:
		if (num == 3)
		{
			return;
		}
		bool flag40 = obj48;
		if (!flag40)
		{
			return;
		}
		if ((object)obj48 != null)
		{
			// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+D4]
			bool flag41 = (nint)0 == 0;
			object obj72 = !flag41;
			if (obj72 != null)
			{
				return;
			}
			bool flag42 = _2.Length < 2;
			object obj73 = !flag42;
			object obj74 = _2.Length - 2;
			bool flag43 = obj74 == null;
			object obj75 = ~obj73;
			object obj76 = obj75 | flag43;
			if (obj76 != null)
			{
				goto IL_16ab;
			}
			if ((object)obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
				object obj77 = 0;
				// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v975 @ X8_v52+18]
					if ((nint)0 <= (nint)(int)_2[2])
					{
						return;
					}
					RemotePlayer remotePlayer3 = ((Vehicles)flag40)._0024HMkRiY((Vehicle)obj2, _2[2]);
					if (!remotePlayer3)
					{
						return;
					}
					if ((object)remotePlayer3 != null)
					{
						bool flag44 = remotePlayer3.Id != _1;
						bool flag45 = !flag44;
						object obj78 = !flag45;
						if (obj78 != null)
						{
							return;
						}
						bool flag46 = _2[3] == 0;
						object obj79 = !flag46;
						if (obj79 != null)
						{
							goto IL_14cc;
						}
						// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
						object obj80 = 0;
						// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
						if ((nint)0 != 0)
						{
							byte b4 = _2[2];
							// not recovered: Unmanaged memory load: [v976 @ X8_v61+18]
							bool flag47 = (nint)(int)b4 < (nint)0;
							object obj81 = !flag47;
							if (obj81 != null)
							{
								goto IL_16ab;
							}
							// not recovered: Unmanaged memory load: [v445 @ X19_v6 (UnityEngine.Object)+28]
							object obj82 = (nint)0 + (nint)(int)_2[2];
							// not recovered: Unmanaged memory load: [v1345 @ X8_v62+20]
							object obj83 = 0;
							// not recovered: Unmanaged memory load: [v1345 @ X8_v62+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v798 @ X8_v63+48]
								nint num36 = 0;
								// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
								if (!((UnityEngine.Object)num36 == (UnityEngine.Object)0))
								{
									goto IL_14cc;
								}
								// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v422 @ X22_v12 (UnityEngine.Object)+148]
									((TankGun)0)._0024biKqZR();
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_169d;
	}

	[Token(Token = "0x6000A39")]
	[Address(RVA = "0x1B175C4", Offset = "0x1B135C4", Length = "0xE0")]
	public bool _0024vcjdTS(string _1)
	{
		if (_0024epmGSS != null)
		{
			bool flag = ((Dictionary<System.__Canon, bool>)(object)_0024epmGSS).TryGetValue((System.__Canon)(object)_1, out bool _);
			bool flag2 = !flag;
			object obj = !flag2;
			bool flag3 = default;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CDB828]
				object obj2 = 0;
				string key = (string)obj2 + _1;
				int num = PlayerPrefs.GetInt(key, 0);
				object obj3 = num - 1;
				flag3 = obj3 == null;
				if (_0024epmGSS == null)
				{
					goto IL_00d7;
				}
				((Dictionary<System.__Canon, bool>)(object)_0024epmGSS)[(System.__Canon)(object)_1] = flag3;
			}
			return flag3;
		}
		goto IL_00d7;
		IL_00d7:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0x1B2837C", Offset = "0x1B2437C", Length = "0xD4")]
	private void _0024YRJEHg(string _1)
	{
		if (!_0024vcjdTS(_1))
		{
			((Dictionary<System.__Canon, bool>)(object)_0024epmGSS)[(System.__Canon)(object)_1] = true;
			// not recovered: Unmanaged memory load: [3CDB828]
			object obj = 0;
			string key = (string)obj + _1;
			PlayerPrefs.SetInt(key, 1);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0x1B26E80", Offset = "0x1B22E80", Length = "0x1458")]
	private unsafe void _0024IlDMCZ()
	{
		if (!sign)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj4 = 0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v102 @ X9_v2+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v104 @ X8_v7+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X9_v3+8]
		Vector3 vector = (Vector3)0;
		Vector3 vector2 = (Vector3)obj7;
		object obj8 = obj4;
		// not recovered: Unmanaged memory load: [v547 @ X0_v11+98]
		object obj9 = 0;
		UnityEngine.Object obj10 = (UnityEngine.Object)obj9;
		Camera main = Camera.main;
		if (!main || !(UnityEngine.Object)obj9)
		{
			goto IL_03d2;
		}
		Vector3 vector3;
		Vector3 vector4 = default;
		Vector3 vector5;
		float _2;
		string text;
		Vector3 vector6;
		object obj21;
		float num;
		Quaternion quaternion;
		Vector3 vector13 = default;
		object obj57;
		object obj65;
		Vector3 _;
		float num10 = default;
		float num12 = default;
		if (obj9 != null)
		{
			// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v586 @ X8_v17+20]
				if ((nint)0 == 0)
				{
					goto IL_03d2;
				}
				if ((object)main != null)
				{
					Transform transform = main.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						if (!_0024zCAgYy)
						{
							// not recovered: Unmanaged memory load: [3CD48B0]
							object obj12 = 0;
							object obj13 = obj12;
							// not recovered: Unmanaged memory load: [v1639 @ X0_v57+98]
							object obj14 = 0;
							bool flag = (UnityEngine.Object)obj14;
							bool flag2 = !flag;
							vector3 = vector4;
							vector5 = (Vector3)obj7;
							_ = (Vector3)obj6;
							_2 = 1.0653532E+09f;
							text = null;
							if (!flag2)
							{
								// not recovered: Method not found @1939EC8
								object obj15 = default;
								if (obj15 == null)
								{
									goto IL_30d8;
								}
								// not recovered: Unmanaged memory load: [v1332 @ X0_v61+E0]
								if ((nint)0 == 0)
								{
									// not recovered: Method not found @19B713C
									object obj17 = default;
									object obj16 = obj17 & 0x80000000L;
									bool flag3 = obj16 == null;
									object obj18 = !flag3;
									if (obj18 == null)
									{
										// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
										object obj19 = 0;
										// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
										if ((nint)0 == 0)
										{
											goto IL_30d8;
										}
										// not recovered: Unmanaged memory load: [v799 @ X27_v8+18]
										object obj20 = 0;
										// not recovered: Unmanaged memory load: [v799 @ X27_v8+18]
										if ((nint)0 >= (nint)1)
										{
											int _3 = 0;
											int _4 = 0;
											vector6 = (Vector3)2139095039;
											obj21 = 0;
											num = (float)vector4;
											object obj22 = 0;
											float num2 = (float)vector4;
											quaternion = (Quaternion)obj7;
											_ = (Vector3)obj6;
											_2 = 1.0653532E+09f;
											int num3 = 2139095039;
											float num4 = 1.0653532E+09f;
											text = null;
											Vector3 vector10 = default;
											object obj27 = default;
											Vector3 vector12 = default;
											Vector3 vector15 = default;
											Vector3 vector17 = default;
											Vector3 vector19 = default;
											Vector3 vector21 = default;
											object obj29 = default;
											while (true)
											{
												bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
												object obj23 = !flag4;
												if (obj23 != null)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
												object obj24 = 0 + obj22;
												// not recovered: Unmanaged memory load: [v1512 @ X8_v58+20]
												GunHands._0024ZSYPRu obj25 = (GunHands._0024ZSYPRu)0;
												// not recovered: Unmanaged memory load: [v1512 @ X8_v58+20]
												Vehicle vehicle;
												Vector3 vector7;
												float num5;
												float num6;
												Vehicle vehicle2;
												float num7;
												float num8;
												Vector3 vector8;
												Vector3 vector9;
												object obj26;
												Vector3 vector11;
												float num9;
												float num11;
												float num13;
												Vector3 vector14;
												Vector3 vector16;
												Vector3 vector18;
												Vector3 vector20;
												object obj28;
												int num14;
												float num15;
												int num16;
												float num17;
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v1512 @ X8_v58+20]
													if (!((GunHands._0024ZSYPRu)0)._0024ZMneaX)
													{
														goto IL_3346;
													}
													vehicle = _0024dimbue(obj25._0024qEJIHU, guideReach, out _4);
													vector7 = obj25._0024qEJIHU;
													// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
													num5 = 0f;
													num6 = guideReach;
													vehicle2 = _0024dimbue(obj25._0024qEJIHU, guideReach, out _3, _4: true);
													bool flag5 = vehicle2;
													bool flag6 = !flag5;
													// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
													num7 = 0f;
													// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
													num8 = 0f;
													vector8 = obj25._0024qEJIHU;
													if (flag6)
													{
														goto IL_152f;
													}
													if (!vehicle)
													{
														vector9 = vector10;
														obj26 = obj27;
														vector11 = vector12;
														num9 = num10;
														num11 = num12;
														vector13 = (Vector3)guideReach;
														// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
														num13 = 0f;
														vector14 = vector15;
														vector16 = vector17;
														vector18 = vector19;
														vector20 = vector21;
														obj28 = obj29;
														num14 = _3;
														num15 = num2;
														num16 = num3;
														num17 = num4;
														goto IL_33a2;
													}
													if ((object)vehicle2 != null)
													{
														Vehicle.Seat[] seats = vehicle2.seats;
														if (vehicle2.seats != null)
														{
															bool flag7 = _3 < seats.Length;
															object obj30 = !flag7;
															if (obj30 != null)
															{
																break;
															}
															object obj31 = vehicle2.seats + _3;
															// not recovered: Unmanaged memory load: [v2835 @ X8_v84+20]
															object obj32 = 0;
															// not recovered: Unmanaged memory load: [v2835 @ X8_v84+20]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [v1514 @ X8_v85+28]
																if ((nint)0 != 0)
																{
																	vector17 = obj25._0024qEJIHU;
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																	obj29 = 0;
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																	vector21 = (Vector3)0;
																	// not recovered: Unmanaged memory load: [v1514 @ X8_v85+28]
																	Vector3 position2 = ((Transform)0).position;
																	if ((object)vehicle != null)
																	{
																		Vehicle.Seat[] seats2 = vehicle.seats;
																		if (vehicle.seats != null)
																		{
																			num4 = seats2.Length;
																			bool flag8 = _4 < seats2.Length;
																			object obj33 = !flag8;
																			if (obj33 != null)
																			{
																				break;
																			}
																			object obj34 = vehicle.seats + _4;
																			// not recovered: Unmanaged memory load: [v3040 @ X8_v90+20]
																			object obj35 = 0;
																			// not recovered: Unmanaged memory load: [v3040 @ X8_v90+20]
																			if ((nint)0 != 0)
																			{
																				// not recovered: Unmanaged memory load: [v1517 @ X8_v91+28]
																				if ((nint)0 != 0)
																				{
																					// not recovered: Unmanaged memory load: [v1517 @ X8_v91+28]
																					Vector3 position3 = ((Transform)0).position;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					num12 = 0f;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					vector8 = (Vector3)0;
																					object obj36 = obj25._0024qEJIHU - obj25._0024qEJIHU;
																					num10 = (float)obj36 * (float)obj36;
																					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																					Vector3 vector22 = obj25._0024qEJIHU;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					object obj37 = vector22 - 0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					object obj38 = 0 - obj25._0024qEJIHU;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					float num18 = 0f;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					num6 = num18 - 0f;
																					object obj39 = obj37 * obj37;
																					object obj40 = obj38 * obj38;
																					object obj41 = obj39 + obj40;
																					num7 = num6 * num6;
																					num8 = num7 + (float)obj41;
																					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																					bool flag9 = num10 < num8;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					vector10 = (Vector3)0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					obj27 = 0;
																					vector12 = obj25._0024qEJIHU;
																					vector15 = obj25._0024qEJIHU;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					vector19 = (Vector3)0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					num2 = 0f;
																					num3 = _4;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					vector9 = (Vector3)0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					obj26 = 0;
																					vector11 = obj25._0024qEJIHU;
																					num9 = num10;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					num11 = 0f;
																					vector13 = (Vector3)num6;
																					num13 = num7;
																					vector14 = obj25._0024qEJIHU;
																					vector16 = obj25._0024qEJIHU;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					vector18 = (Vector3)0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					vector20 = (Vector3)0;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																					obj28 = 0;
																					num14 = _3;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					num15 = 0f;
																					num5 = num8;
																					// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																					vector7 = (Vector3)0;
																					num16 = _4;
																					num17 = seats2.Length;
																					if (!flag9)
																					{
																						goto IL_152f;
																					}
																					goto IL_33a2;
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
												goto IL_30d8;
												IL_3346:
												// not recovered: Unmanaged memory load: [v799 @ X27_v8+18]
												obj20 = 0;
												obj22++;
												object obj42 = obj22;
												// not recovered: Unmanaged memory load: [v799 @ X27_v8+18]
												if ((nint)obj42 < 0)
												{
													continue;
												}
												goto IL_1980;
												IL_3480:
												Vehicle vehicle3;
												string _5;
												string text2 = _0024XGzfsu(vehicle3, _4, _5);
												_0024TYOrEK(obj25._0024qEJIHU, vector8);
												text = text2;
												goto IL_18fc;
												IL_3440:
												bool flag10 = vehicle3;
												bool flag11 = !flag10;
												num = num7;
												bool flag12 = true;
												object obj47;
												if (!flag11)
												{
													if ((object)vehicle3 != null)
													{
														Vehicle.Seat[] seats3 = vehicle3.seats;
														if (vehicle3.seats != null)
														{
															num3 = seats3.Length;
															bool flag13 = _4 < seats3.Length;
															object obj43 = !flag13;
															if (obj43 != null)
															{
																break;
															}
															object obj44 = vehicle3.seats + _4;
															// not recovered: Unmanaged memory load: [v2841 @ X8_v63+20]
															object obj45 = 0;
															// not recovered: Unmanaged memory load: [v2841 @ X8_v63+20]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [v1520 @ X8_v64+28]
																if ((nint)0 != 0)
																{
																	// not recovered: Unmanaged memory load: [v1520 @ X8_v64+28]
																	Vector3 position4 = ((Transform)0).position;
																	vector17 = obj25._0024qEJIHU;
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+108]
																	obj29 = 0;
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																	vector21 = (Vector3)0;
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																	num = 0f - num7;
																	// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																	// not recovered: Unmanaged memory load: [v842 @ X22_v13 (GunHands+$ZSYPRu)+10C]
																	bool flag14 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector6);
																	flag12 = true;
																	vector15 = (Vector3)num7;
																	vector19 = vector8;
																	num2 = num8;
																	if (flag14)
																	{
																		goto IL_3346;
																	}
																	object obj46 = obj47 & 1;
																	if (obj46 != null)
																	{
																		// not recovered: Unmanaged memory load: [3CDB9A0]
																		object _6 = 0;
																		string text3 = _0024XGzfsu(vehicle3, _4, (string)_6);
																		text = text3;
																		goto IL_18fc;
																	}
																	// not recovered: Unmanaged memory load: [3CDB990]
																	object _7 = 0;
																	if (_0024vcjdTS((string)_7))
																	{
																		_5 = null;
																		goto IL_3480;
																	}
																	Vehicle.Seat[] seats4 = vehicle3.seats;
																	if (vehicle3.seats != null)
																	{
																		num3 = seats4.Length;
																		bool flag15 = _4 < seats4.Length;
																		object obj48 = !flag15;
																		if (obj48 != null)
																		{
																			break;
																		}
																		object obj49 = vehicle3.seats + _4;
																		// not recovered: Unmanaged memory load: [v3185 @ X8_v74+20]
																		object obj50 = 0;
																		// not recovered: Unmanaged memory load: [v3185 @ X8_v74+20]
																		if ((nint)0 != 0)
																		{
																			// not recovered: Unmanaged memory load: [3CDB980]
																			object obj51 = 0;
																			// not recovered: Unmanaged memory load: [v1522 @ X8_v75+10]
																			string text4 = (string)obj51 + (string)0;
																			_5 = text4;
																			goto IL_3480;
																		}
																	}
																}
															}
														}
													}
													goto IL_30d8;
												}
												goto IL_3346;
												IL_33a2:
												vector10 = vector9;
												obj27 = obj26;
												vector12 = vector11;
												_4 = num14;
												num10 = num9;
												num12 = num11;
												num7 = num13;
												vector15 = vector14;
												vector17 = vector16;
												vector19 = vector18;
												vector21 = vector20;
												obj29 = obj28;
												vehicle3 = vehicle2;
												obj47 = 1;
												num2 = num15;
												num8 = num5;
												vector8 = vector7;
												num3 = num16;
												num4 = num17;
												goto IL_3440;
												IL_152f:
												vector13 = (Vector3)num6;
												vehicle3 = vehicle;
												obj47 = 0;
												goto IL_3440;
												IL_18fc:
												object obj52 = obj47 ^ 1;
												_0024fZswoz(vector8, vector2, out _, out var _8, out _2);
												vector6 = vector21;
												obj21 = obj52;
												num10 = (float)vector4;
												num12 = (float)vector;
												vector13 = vector2;
												num = num7;
												flag12 = (byte)(&_2) != 0;
												vector15 = (Vector3)num7;
												vector19 = vector8;
												num2 = num8;
												quaternion = _8;
												goto IL_3346;
											}
											goto IL_30e6;
										}
										vector6 = (Vector3)2139095039;
										obj21 = 0;
										vector3 = vector4;
										quaternion = (Quaternion)obj7;
										_ = (Vector3)obj6;
										_2 = 1.0653532E+09f;
										text = null;
										goto IL_34b5;
									}
								}
								vector3 = vector4;
								vector5 = vector2;
								_ = (Vector3)obj6;
								_2 = 1.0653532E+09f;
								text = null;
							}
							goto IL_20c4;
						}
						Vehicle vehicle4 = _0024zCAgYy;
						if ((object)_0024zCAgYy != null)
						{
							Vehicle.Seat[] seats5 = vehicle4.seats;
							if (vehicle4.seats != null)
							{
								bool flag16 = _0024vdeTze < seats5.Length;
								object obj53 = !flag16;
								if (obj53 != null)
								{
									goto IL_30e6;
								}
								// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
								object obj54 = 0;
								// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
								if ((nint)0 != 0)
								{
									object obj55 = vehicle4.seats + _0024vdeTze;
									// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
									object obj56 = 0;
									// not recovered: Unmanaged memory load: [v1492 @ X8_v101+18]
									if ((nint)0 < (nint)1)
									{
										obj57 = 0;
										goto IL_30ff;
									}
									// not recovered: Unmanaged memory load: [v1492 @ X8_v101+18]
									object obj58 = ~(nint)0;
									// not recovered: Unmanaged memory load: [v1492 @ X8_v101+18]
									object obj59 = 0 & obj58;
									object obj60 = 0;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
										object obj61 = 0 + obj60;
										// not recovered: Unmanaged memory load: [v1821 @ X12_v13+20]
										object obj62 = 0;
										// not recovered: Unmanaged memory load: [v1821 @ X12_v13+20]
										if ((nint)0 == 0)
										{
											break;
										}
										object obj63 = 0 & 1;
										obj60++;
										// not recovered: Unmanaged memory load: [v830 @ X12_v14+89]
										object obj64 = 0 | obj63;
										bool flag17 = obj64 == null;
										obj65 = !flag17;
										if (obj59 != obj60)
										{
											continue;
										}
										goto IL_03c5;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_30d8;
		IL_30ff:
		float time = Time.time;
		Vehicle vehicle5 = _0024zCAgYy;
		float num20;
		bool flag18;
		if ((object)_0024zCAgYy != null)
		{
			double num19 = _0024bwJvru;
			num20 = time - _0024bwJvru;
			string _9 = _0024FWzkhM;
			flag18 = _0024vcjdTS(_9);
			object obj70;
			if (_0024vdeTze != 0)
			{
				// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
				if ((nint)0 == 0)
				{
					goto IL_30d8;
				}
				float num21 = num20 - vehicle5.signPeriod;
				bool flag19 = num21 < 0f;
				object obj66 = !flag19;
				// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
				bool flag20 = (UnityEngine.Object)0;
				object obj67 = flag20 & obj57;
				if ((nint)obj67 == 1)
				{
					// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
					object obj68 = 0;
					// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
					if ((nint)0 == 0)
					{
						goto IL_30d8;
					}
					// not recovered: Unmanaged memory load: [v1496 @ X8_v207+C4]
					bool flag21 = (nint)0 == 0;
					object obj69 = !flag21;
					obj70 = obj69;
				}
				else
				{
					object obj71 = !flag20;
					obj70 = obj66 & obj71;
				}
			}
			else
			{
				if (obj57 == null)
				{
					goto IL_088a;
				}
				Vehicle vehicle6 = _0024zCAgYy;
				if ((object)_0024zCAgYy == null)
				{
					goto IL_30d8;
				}
				object obj72 = vehicle6._0024ihHDYM * vehicle6._0024ihHDYM;
				// not recovered: Unmanaged memory load: [v1497 @ X8_v203 (Vehicle)+E0]
				nint num22 = 0;
				// not recovered: Unmanaged memory load: [v1497 @ X8_v203 (Vehicle)+E0]
				object obj73 = num22 * 0;
				object obj74 = obj72 + obj73;
				object obj75 = default;
				time = (float)obj74 + (float)obj75;
				double num23 = (double)time - 4.0;
				bool flag22 = num23 < 0.0;
				bool flag23 = num23 == 0.0;
				object obj76 = (double)time ^ 4.0;
				object obj77 = (double)time ^ num23;
				object obj78 = obj76 & obj77;
				bool flag24 = (nint)obj78 < 0;
				bool flag25 = flag22 == flag24;
				object obj79 = !flag23;
				object obj80 = flag25 & obj79;
				num19 = 4.0;
				obj70 = obj80;
			}
			if (obj70 != null)
			{
				object obj81 = (flag18 ? 1 : 0) ^ 1;
				object obj82 = obj81 & 1;
				if (obj82 != null)
				{
					Vehicle vehicle7 = _0024zCAgYy;
					if ((object)_0024zCAgYy == null)
					{
						goto IL_30d8;
					}
					nint num24 = (nint)vehicle7;
					// not recovered: Indirect call: [v1499 @ X8_v106 (Il2CppClass<Vehicle>)+2D0] (should have been resolved before IL gen)
					object obj83 = default;
					bool flag26 = obj83 == null;
					object obj84 = !flag26;
					if (obj84 == null)
					{
						float deltaTime = Time.deltaTime;
						float num25 = (_0024wEhRcH += deltaTime);
						// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
						if ((nint)0 == 0)
						{
							goto IL_30d8;
						}
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						bool flag27 = (UnityEngine.Object)0;
						bool flag28 = !flag27;
						object obj85 = !flag28;
						double num26 = (((int)(~obj85) != 0) ? 2.0 : 0.5);
						if ((double)num25 > num26)
						{
							_0024YRJEHg(_9);
						}
					}
				}
			}
			goto IL_088a;
		}
		goto IL_30d8;
		IL_20c4:
		_0024FaNDBv();
		object obj87 = default;
		object obj86 = obj87;
		float num27 = num10;
		float num28 = num12;
		Vector3 vector23 = vector13;
		Vector3 vector24 = vector3;
		// not recovered: Unmanaged memory load: [v1976 @ X8_v108 (Il2CppClass<Vehicle>)+2C8]
		object obj88 = 0;
		object obj90 = default;
		object obj89 = obj90;
		quaternion = (Quaternion)vector5;
		Vector3 vector25 = vector;
		Vector3 vector26 = vector2;
		string text5 = text;
		goto IL_212f;
		IL_2234:
		if (text5 == null)
		{
			return;
		}
		if (!(text5 != _0024fMqudZ))
		{
			goto IL_2381;
		}
		object obj91 = this + 264;
		_0024fMqudZ = text5;
		// not recovered: Method not found @1833880
		TextMeshPro textMeshPro = sign;
		if ((object)sign != null)
		{
			nint num29 = (nint)textMeshPro;
			// not recovered: Indirect call: [v1530 @ X8_v24 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			if (!signPlate)
			{
				goto IL_2381;
			}
			if ((object)sign != null)
			{
				Vector2 preferredValues = sign.GetPreferredValues(text5);
				if ((object)signPlate != null)
				{
					Vector3 vector27 = vector26;
					// not recovered: Unmanaged memory load: [A1DD50]
					Vector3 localScale = vector27 + 0;
					signPlate.localScale = localScale;
					goto IL_2381;
				}
			}
		}
		goto IL_30d8;
		IL_37b5:
		// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
		float num30;
		float num31;
		Vector3 vector28;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
			if (!(UnityEngine.Object)0)
			{
				num30 = (float)vector4;
				num31 = (float)vector;
				vector28 = vector2;
				vector3 = vector4;
				goto IL_3831;
			}
			// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
			object obj92 = 0;
			// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v1547 @ X8_v168+50]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v1547 @ X8_v168+50]
					Vector3 position5 = ((Transform)0).position;
					vector3 = vector4;
					goto IL_3814;
				}
			}
		}
		goto IL_30d8;
		IL_0dbd:
		Vector3 vector29 = (Vector3)_0024zMDPUD;
		object obj94;
		object obj93 = obj94 ^ 1;
		float num32 = _0024zMDPUD;
		// not recovered: Unmanaged memory load: [A1DE4C]
		bool flag29 = num32 < 0f;
		object obj95 = !flag29;
		float num33 = _0024zMDPUD;
		// not recovered: Unmanaged memory load: [A1DE4C]
		object obj96 = num33 - 0;
		bool flag30 = obj96 == null;
		object obj97 = ~obj95;
		object obj98 = obj97 | flag30;
		object obj99 = ~obj98;
		if (obj99 != null)
		{
			obj93 = 1;
		}
		object obj100 = obj93 & 1;
		bool flag31 = obj100 == null;
		object obj101 = !flag31;
		obj90 = flag18;
		float num35;
		double num34 = num35;
		Vector3 vector30 = default;
		object obj112;
		object obj104;
		if (obj101 == null)
		{
			Vehicle vehicle8 = _0024zCAgYy;
			if ((object)_0024zCAgYy != null)
			{
				nint num36 = (nint)vehicle8;
				// not recovered: Unmanaged memory load: [v2493 @ X8_v131 (Il2CppClass<Vehicle>)+328]
				obj90 = 0;
				// not recovered: Indirect call: [v2493 @ X8_v131 (Il2CppClass<Vehicle>)+320] (should have been resolved before IL gen)
				object obj103 = default;
				object obj102 = obj103 & 1;
				bool flag32 = obj102 == null;
				obj104 = (object)(&vector30);
				num34 = num35;
				if (flag32)
				{
					goto IL_32db;
				}
				// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
				object obj105 = 0;
				// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v1506 @ X8_v132+20]
					object obj106 = 0;
					// not recovered: Unmanaged memory load: [v1506 @ X8_v132+20]
					if ((nint)0 != 0)
					{
						// not recovered: Method not found @1963D4C
						// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
						object obj107 = 0;
						// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v1508 @ X8_v134+28]
							object obj108 = 0;
							// not recovered: Unmanaged memory load: [v1508 @ X8_v134+28]
							if ((nint)0 != 0)
							{
								// not recovered: Method not found @1963D4C
								// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
								object obj109 = 0;
								// not recovered: Unmanaged memory load: [v1507 @ X8_v133+104]
								nint num37 = 0;
								// not recovered: Unmanaged memory load: [v1509 @ X8_v135+104]
								object obj110;
								object obj111;
								if (num37 < 0)
								{
									// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
									if ((nint)0 == 0)
									{
										goto IL_30d8;
									}
									// not recovered: Unmanaged memory load: [v1510 @ X8_v136+18]
									obj110 = 0;
									// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
									obj111 = (nint)0 + (nint)32;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
									if ((nint)0 == 0)
									{
										goto IL_30d8;
									}
									// not recovered: Unmanaged memory load: [v1510 @ X8_v136+18]
									obj110 = 0;
									// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
									obj111 = (nint)0 + (nint)40;
								}
								obj112 = obj111;
								if ((nint)obj110 < 1)
								{
									goto IL_1c54;
								}
								object obj113 = ~obj110;
								object obj114 = obj110 & obj113;
								object obj115 = 0;
								object obj116 = obj111;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
									object obj117 = 0 + obj115;
									// not recovered: Unmanaged memory load: [v3067 @ X13_v10+20]
									object obj118 = 0;
									// not recovered: Unmanaged memory load: [v3067 @ X13_v10+20]
									if ((nint)0 == 0)
									{
										break;
									}
									obj115++;
									// not recovered: Unmanaged memory load: [v826 @ X13_v11+89]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v3067 @ X13_v10+20]
										obj116 = 0;
									}
									bool flag33 = obj114 != obj115;
									obj112 = obj116;
									if (flag33)
									{
										continue;
									}
									goto IL_1c54;
								}
							}
						}
					}
				}
			}
			goto IL_30d8;
		}
		goto IL_32db;
		IL_03d2:
		_0024kEaIKW();
		return;
		IL_366d:
		object obj119 = obj57 & 1;
		bool flag34 = obj119 == null;
		object obj120 = !flag34;
		vector3 = vector4;
		if (obj120 != null)
		{
			goto IL_30ca;
		}
		// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
		object obj121 = 0;
		// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
		object obj123;
		object obj124;
		Vehicle vehicle9;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v1542 @ X8_v160+28]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v1542 @ X8_v160+28]
				bool flag35 = ((GunHands._0024ZSYPRu)0)._0024ZMneaX;
				// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
				object obj122 = 0;
				if (flag35)
				{
					// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
						obj123 = (nint)0 + (nint)40;
						goto IL_378e;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v1543 @ X8_v161+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v1543 @ X8_v161+20]
							if (!((GunHands._0024ZSYPRu)0)._0024ZMneaX)
							{
								if (_0024vdeTze != 0)
								{
									obj124 = 0;
									goto IL_37b5;
								}
								vehicle9 = _0024zCAgYy;
								obj124 = 0;
								goto IL_37da;
							}
							// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
								obj123 = (nint)0 + (nint)32;
								goto IL_378e;
							}
						}
					}
				}
			}
		}
		goto IL_30d8;
		IL_37f7:
		if ((object)vehicle9 == null)
		{
			goto IL_30d8;
		}
		nint num38 = (nint)vehicle9;
		// not recovered: Indirect call: [v3162 @ X8_v165 (Il2CppClass<Vehicle>)+230] (should have been resolved before IL gen)
		float num39;
		vector3 = (Vector3)num39;
		goto IL_3814;
		IL_212f:
		if ((object)sign != null)
		{
			GameObject gameObject = sign.gameObject;
			if ((object)gameObject != null)
			{
				bool flag36 = text5 == null;
				object obj125 = !flag36;
				bool activeSelf = gameObject.activeSelf;
				if ((nint)obj125 == (activeSelf ? 1 : 0))
				{
					goto IL_2234;
				}
				if ((object)sign != null)
				{
					GameObject gameObject2 = sign.gameObject;
					if ((object)gameObject2 != null)
					{
						bool flag37 = text5 == null;
						bool active = !flag37;
						gameObject2.SetActive(active);
						goto IL_2234;
					}
				}
			}
		}
		goto IL_30d8;
		IL_378e:
		obj124 = obj123;
		Vector3 vector31;
		if (_0024vdeTze != 0)
		{
			if (obj123 != null)
			{
				// not recovered: Unmanaged memory load: [v2417 @ X22_v30+10]
				bool flag38 = (nint)0 == 0;
				object obj126 = !flag38;
				if (obj126 == null)
				{
					// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						object obj127 = 0;
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v1546 @ X8_v171+48]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v1546 @ X8_v171+48]
								Vector3 position6 = ((Transform)0).position;
								num30 = (float)vector4;
								num31 = num35;
								vector28 = vector31;
								goto IL_3065;
							}
						}
					}
					goto IL_30d8;
				}
			}
			goto IL_37b5;
		}
		vehicle9 = _0024zCAgYy;
		if (obj123 == null)
		{
			goto IL_37da;
		}
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+104]
		vector31 = (Vector3)0;
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+108]
		num35 = 0f;
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+10C]
		num39 = 0f;
		goto IL_37f7;
		IL_3516:
		vector31 = (Vector3)_0024zMDPUD;
		goto IL_317a;
		IL_28c9:
		Vehicle vehicle10;
		Vehicle.Seat[] seats6 = vehicle10.seats;
		float num40;
		string text6;
		if (vehicle10.seats != null)
		{
			bool flag39 = 4294967295L < seats6.Length;
			object obj128 = !flag39;
			if (obj128 != null)
			{
				goto IL_30e6;
			}
			object obj129 = vehicle10.seats + 4294967295L;
			// not recovered: Unmanaged memory load: [v2794 @ X8_v44+20]
			object obj130 = 0;
			// not recovered: Unmanaged memory load: [v2794 @ X8_v44+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v1539 @ X8_v45+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v1539 @ X8_v45+28]
					Vector3 position7 = ((Transform)0).position;
					_0024fZswoz(vector26, vector2, out _, out var _10, out _2);
					// not recovered: Method not found @1963D4C
					Vector3 vector32 = _;
					// not recovered: Unmanaged memory load: [A1DEC0]
					vector26 = vector32 * 0;
					// not recovered: Unmanaged memory load: [A1D90C]
					vector25 = (Vector3)0;
					Vector3 vector33 = vector26;
					// not recovered: Unmanaged memory load: [A1D90C]
					bool flag40 = vector33 < (object)0;
					vector3 = vector;
					if (!flag40)
					{
						// not recovered: Unmanaged memory load: [A1D9A4]
						vector3 = (Vector3)0;
						Vector3 vector34 = vector26;
						// not recovered: Unmanaged memory load: [A1D9A4]
						bool flag41 = vector34 <= (object)0;
						vector25 = vector26;
						if (!flag41)
						{
							// not recovered: Unmanaged memory load: [A1D9A4]
							vector25 = (Vector3)0;
						}
					}
					num10 = num40;
					num12 = (float)vector;
					vector13 = vector2;
					quaternion = _10;
					_2 = (float)vector25;
					text = text6;
					goto IL_36db;
				}
			}
		}
		goto IL_30d8;
		IL_088a:
		Vehicle vehicle11 = _0024zCAgYy;
		float time2 = Time.time;
		object obj131;
		if ((object)_0024zCAgYy != null)
		{
			num35 = _0024bwJvru;
			nint num41 = (nint)vehicle11;
			float num42 = time2 - _0024bwJvru;
			// not recovered: Indirect call: [v1976 @ X8_v108 (Il2CppClass<Vehicle>)+2C0] (should have been resolved before IL gen)
			vector31 = (Vector3)_0024zMDPUD;
			float num43 = _0024zMDPUD;
			// not recovered: Unmanaged memory load: [A1DE4C]
			if (num43 > 0f)
			{
				vector3 = vector4;
				obj131 = 0;
				obj94 = 1;
				text = null;
				goto IL_317a;
			}
			string text7 = default;
			if (text7 != null)
			{
				bool flag42 = text7._stringLength < 0;
				bool flag43 = text7._stringLength == 0;
				int num44 = text7._stringLength ^ text7._stringLength;
				int num45 = text7._stringLength & num44;
				bool flag44 = num45 < 0;
				bool flag45 = flag42 == flag44;
				object obj132 = !flag43;
				object obj133 = flag45 & obj132;
				if ((int)(~obj133) == 0)
				{
					vector3 = vector4;
					obj131 = 0;
					text = text7;
				}
				else
				{
					vector3 = vector4;
					obj131 = 0;
					text = null;
				}
				goto IL_3780;
			}
			Vehicle vehicle12 = _0024zCAgYy;
			if ((object)_0024zCAgYy != null)
			{
				nint num46 = (nint)vehicle12;
				// not recovered: Indirect call: [v1524 @ X8_v154 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
				object obj135 = default;
				object obj134 = obj135 & 1;
				if (obj134 != null)
				{
					Vehicle vehicle13 = _0024zCAgYy;
					if ((object)_0024zCAgYy != null)
					{
						nint num47 = (nint)vehicle13;
						// not recovered: Indirect call: [v2447 @ X8_v194 (Il2CppClass<Vehicle>)+260] (should have been resolved before IL gen)
						object obj137 = default;
						object obj136 = obj137 & 1;
						bool flag46 = obj136 == null;
						// not recovered: Unmanaged memory load: [3CDB9B0]
						object obj138 = 0;
						object obj139 = !flag46;
						if ((int)(~obj139) != 0)
						{
							// not recovered: Unmanaged memory load: [3CDB9A8]
							obj138 = 0;
						}
						text = (string)obj138;
						float time3 = Time.time;
						num35 = _0024Irktnf;
						bool flag47 = time3 < _0024Irktnf;
						vector3 = vector4;
						if (flag47)
						{
							goto IL_30ca;
						}
						float time4 = Time.time;
						float num48 = time4;
						// not recovered: Unmanaged memory load: [A1DF18]
						float num49 = num48 + 0f;
						_0024Irktnf = num49;
						// not recovered: Unmanaged memory load: [A1DF18]
						nint num50 = 0;
						// not recovered: Unmanaged memory load: [A1D9F8]
						GunHands._0024HuNPDX(0, num50, 0f);
						// not recovered: Unmanaged memory load: [A1DF18]
						nint num51 = 0;
						// not recovered: Unmanaged memory load: [A1D9F8]
						GunHands._0024HuNPDX(1, num51, 0f);
						vector3 = vector4;
						obj131 = 0;
						obj94 = 1;
						// not recovered: Unmanaged memory load: [A1D9F8]
						num35 = 0f;
						goto IL_3516;
					}
				}
				else if (flag18)
				{
					// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						if (!(UnityEngine.Object)0)
						{
							goto IL_2b92;
						}
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						object obj140 = 0;
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CDB998]
							object obj141 = 0;
							// not recovered: Unmanaged memory load: [v1532 @ X8_v192+CC]
							text = (string)(((nint)0 != 0) ? obj141 : null);
							vector3 = vector4;
							obj131 = 0;
							goto IL_3780;
						}
					}
				}
				else
				{
					if (_0024vdeTze != 0)
					{
						// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
						if ((nint)0 == 0)
						{
							goto IL_30d8;
						}
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
						if (!(UnityEngine.Object)0)
						{
							if (!(num20 < vehicle5.signPeriod))
							{
								goto IL_2b92;
							}
							// not recovered: Unmanaged memory load: [3CDB988]
							object obj142 = 0;
							text = (string)obj142;
							vector3 = vector4;
							obj131 = 0;
							goto IL_3780;
						}
					}
					object obj143 = ((!(num20 < vehicle5.signPeriod)) ? obj57 : ((object)0));
					object obj144 = obj143 & 1;
					if (obj144 != null)
					{
						// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
							bool flag48 = (UnityEngine.Object)0;
							bool flag49 = !flag48;
							text = null;
							if (!flag49)
							{
								// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
								object obj145 = 0;
								// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
								if ((nint)0 == 0)
								{
									goto IL_30d8;
								}
								// not recovered: Unmanaged memory load: [3CDB998]
								object obj146 = 0;
								// not recovered: Unmanaged memory load: [v1535 @ X8_v186+CC]
								text = (string)(((nint)0 != 0) ? obj146 : null);
							}
							goto IL_366d;
						}
					}
					else if (_0024vdeTze != 0)
					{
						// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
							object obj147 = 0;
							// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v1541 @ X8_v179+CC]
								object obj148;
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [3CDB998]
									obj148 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CDB978]
									obj148 = 0;
								}
								text = (string)obj148;
								goto IL_366d;
							}
						}
					}
					else
					{
						Vehicle vehicle14 = _0024zCAgYy;
						if ((object)_0024zCAgYy != null)
						{
							nint num52 = (nint)vehicle14;
							// not recovered: Indirect call: [v2788 @ X8_v178 (Il2CppClass<Vehicle>)+220] (should have been resolved before IL gen)
							string text8 = default;
							text = text8;
							goto IL_366d;
						}
					}
				}
			}
		}
		goto IL_30d8;
		IL_1980:
		vector3 = (Vector3)num;
		goto IL_34b5;
		IL_36db:
		object obj149 = obj21 & 1;
		bool flag50 = obj149 == null;
		vector5 = (Vector3)quaternion;
		vector = vector25;
		vector2 = vector26;
		if (flag50)
		{
			goto IL_20c4;
		}
		obj86 = obj87;
		num27 = num10;
		num28 = num12;
		vector23 = vector13;
		vector24 = vector3;
		object obj150 = default;
		obj88 = obj150;
		obj89 = obj90;
		text5 = text;
		goto IL_212f;
		IL_1c54:
		if (obj112 == null)
		{
			goto IL_30d8;
		}
		// not recovered: Unmanaged memory load: [v1269 @ X10_v23+104]
		vector29 = (Vector3)0;
		// not recovered: Unmanaged memory load: [v1269 @ X10_v23+108]
		num34 = 0.0;
		// not recovered: Unmanaged memory load: [v1269 @ X10_v23+10C]
		vector3 = (Vector3)0;
		// not recovered: Unmanaged memory load: [v1269 @ X10_v23+104]
		_0024TYOrEK((Vector3)0, vector30);
		num10 = 0f;
		float num53 = default;
		num12 = num53;
		vector13 = vector30;
		obj104 = (object)(&vector30);
		obj131 = 1;
		goto IL_32db;
		IL_37da:
		num39 = (float)vector4;
		num35 = (float)vector;
		vector31 = vector2;
		goto IL_37f7;
		IL_30ca:
		obj131 = 0;
		goto IL_3780;
		IL_32db:
		// not recovered: Unmanaged memory load: [3CDB970]
		object _11 = 0;
		bool flag51 = _0024vcjdTS((string)_11);
		bool flag52 = !flag51;
		object obj151 = !flag52;
		if (obj151 == null)
		{
			vector29 = (Vector3)_0024zMDPUD;
			float num54 = _0024zMDPUD;
			// not recovered: Unmanaged memory load: [A1DE4C]
			if (num54 > 0f)
			{
				// not recovered: Unmanaged memory load: [3CDB968]
				object _12 = 0;
				ScreenNote._0024BFwJsB((string)_12);
			}
			else
			{
				float time5 = Time.time;
				vector29 = (Vector3)(time5 - _0024bwJvru);
				bool flag53 = vector29 >= (object)12.0;
				num34 = 12.0;
				if (!flag53)
				{
					// not recovered: Unmanaged memory load: [3CDB968]
					object _13 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					ScreenNote._0024EBsKtf((string)_13, 0f);
					num34 = 12.0;
					// not recovered: Unmanaged memory load: [A1DE08]
					vector29 = (Vector3)0;
				}
			}
		}
		// not recovered: Unmanaged memory load: [v1643 @ X10_v15+20]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v879 @ X26_v18+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v879 @ X26_v18+20]
				Quaternion rotation = ((Transform)0).rotation;
				Vehicle vehicle15 = _0024zCAgYy;
				if ((object)_0024zCAgYy != null)
				{
					nint num55 = (nint)vehicle15;
					// not recovered: Indirect call: [v2796 @ X8_v118 (Il2CppClass<Vehicle>)+2B0] (should have been resolved before IL gen)
					// not recovered: Unmanaged memory load: [v879 @ X26_v18+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v879 @ X26_v18+20]
						Vector3 position8 = ((Transform)0).position;
						Vehicle vehicle16 = _0024zCAgYy;
						if ((object)_0024zCAgYy != null)
						{
							nint num56 = (nint)vehicle16;
							// not recovered: Indirect call: [v2849 @ X8_v120 (Il2CppClass<Vehicle>)+2A0] (should have been resolved before IL gen)
							Vehicle vehicle17 = _0024zCAgYy;
							if ((object)_0024zCAgYy != null)
							{
								nint num57 = (nint)vehicle17;
								// not recovered: Indirect call: [v1249 @ X9_v41 (Il2CppClass<Vehicle>)+3F0] (should have been resolved before IL gen)
								Transform transform2 = default;
								if ((object)transform2 != null)
								{
									Vector3 vector35 = transform2.TransformVector(vector29);
									object obj152 = vector29 + vector29;
									object obj154 = default;
									object obj153 = obj154 & 1;
									if (obj153 != null)
									{
										// not recovered: Unmanaged memory load: [v879 @ X26_v18+48]
										bool flag54 = (UnityEngine.Object)0;
										bool flag55 = !flag54;
										object obj155 = !flag55;
										object obj156 = ~obj155;
										if (obj156 == null)
										{
											// not recovered: Unmanaged memory load: [A1D7E8]
											obj87 = 0;
										}
										else
										{
											// not recovered: Unmanaged memory load: [A1DF3C]
											obj87 = 0;
										}
										object obj157 = !flag55;
										object obj158 = ~obj157;
										if (obj158 != null)
										{
										}
									}
									else
									{
										// not recovered: Unmanaged memory load: [A1D710]
										obj87 = 0;
									}
									Vector3 vector36 = (Quaternion)vector29 * (Vector3)0;
									Vector3 vector37 = obj152 + vector29;
									if ((object)_0024zCAgYy != null)
									{
										Transform transform3 = _0024zCAgYy.transform;
										if ((object)transform3 != null)
										{
											Vector3 up = transform3.up;
											Vector3 forward = default;
											Vector3 upwards = default;
											Quaternion quaternion2 = Quaternion.Internal_LookRotation(in forward, in upwards);
											// not recovered: Unmanaged memory load: [A1DF3C]
											num10 = 0f;
											object obj159 = obj154 & 1;
											bool flag56 = obj159 == null;
											// not recovered: Unmanaged memory load: [A1DB18]
											num12 = 0f;
											object obj160 = !flag56;
											object obj161 = ~obj160;
											if (obj161 == null)
											{
												// not recovered: Unmanaged memory load: [A1DF3C]
												num12 = 0f;
											}
											bool flag57 = obj131 == null;
											object obj162 = !flag57;
											vector5 = vector2;
											_ = vector37;
											vector = vector4;
											_2 = num12;
											obj86 = obj87;
											num27 = num10;
											num28 = num12;
											vector23 = vector13;
											vector24 = vector3;
											// not recovered: Unmanaged memory load: [v1976 @ X8_v108 (Il2CppClass<Vehicle>)+2C8]
											obj88 = 0;
											obj89 = obj90;
											quaternion = (Quaternion)vector2;
											_ = vector37;
											vector25 = vector4;
											vector26 = vector2;
											_2 = num12;
											text5 = text;
											if (obj162 == null)
											{
												goto IL_20c4;
											}
											goto IL_212f;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_30d8;
		IL_30e6:
		throw new IndexOutOfRangeException();
		IL_30d8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_30e6;
		IL_317a:
		Vector3 vector38 = vector31;
		// not recovered: Unmanaged memory load: [A1DE4C]
		bool flag58 = vector38 < (object)0;
		object obj163 = !flag58;
		Vector3 vector39 = vector31;
		// not recovered: Unmanaged memory load: [A1DE4C]
		object obj164 = vector39 - 0;
		bool flag59 = obj164 == null;
		object obj165 = !flag59;
		object obj166 = obj163 & obj165;
		obj104 = obj57;
		if (obj166 == null)
		{
			Vehicle vehicle18 = _0024zCAgYy;
			if ((object)_0024zCAgYy == null)
			{
				goto IL_30d8;
			}
			nint num58 = (nint)vehicle18;
			// not recovered: Indirect call: [v2210 @ X8_v139 (Il2CppClass<Vehicle>)+240] (should have been resolved before IL gen)
			object obj168 = default;
			object obj167 = obj168 & 1;
			bool flag60 = obj167 == null;
			object obj169 = !flag60;
			obj104 = obj57;
			if (obj169 == null)
			{
				float time6 = Time.time;
				num35 = _0024bwJvru;
				float num59 = time6 - _0024bwJvru;
				bool flag61 = string.IsNullOrEmpty(text);
				bool flag62 = !((double)num59 < 20.0);
				obj104 = obj57;
				if (!flag62)
				{
					bool flag63 = !flag61;
					obj104 = obj57;
					if (!flag63)
					{
						bool flag64 = !((double)num59 > 10.0);
						obj104 = obj57;
						if (!flag64)
						{
							// not recovered: Unmanaged memory load: [3CDB9B8]
							object _14 = 0;
							bool flag65 = _0024vcjdTS((string)_14);
							bool flag66 = !flag65;
							object obj170 = !flag66;
							obj104 = obj57;
							if (obj170 == null)
							{
								Vehicle vehicle19 = _0024zCAgYy;
								if ((object)_0024zCAgYy == null)
								{
									goto IL_30d8;
								}
								nint num60 = (nint)vehicle19;
								// not recovered: Unmanaged memory load: [v2558 @ X8_v151 (Il2CppClass<Vehicle>)+3D8]
								obj104 = 0;
								// not recovered: Indirect call: [v2558 @ X8_v151 (Il2CppClass<Vehicle>)+3D0] (should have been resolved before IL gen)
								string text9 = default;
								text = text9;
							}
						}
					}
				}
				// not recovered: Unmanaged memory load: [3CDB9B8]
				object _15 = 0;
				bool flag67 = _0024vcjdTS((string)_15);
				bool flag68 = !flag67;
				object obj171 = !flag68;
				if (obj171 == null)
				{
					// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
					object obj172 = 0;
					// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
					if ((nint)0 == 0)
					{
						goto IL_30d8;
					}
					// not recovered: Unmanaged memory load: [v797 @ X27_v10+18]
					object obj173 = 0;
					// not recovered: Unmanaged memory load: [v797 @ X27_v10+18]
					if ((nint)0 >= (nint)1)
					{
						Vector3 vector40 = vector3;
						object obj174 = obj104;
						object obj175 = 0;
						float num61 = num35;
						string text10 = text;
						string text11 = default;
						while (true)
						{
							bool flag69 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj175) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj173);
							object obj176 = !flag69;
							if (obj176 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v551 @ X21_v5 (UnityEngine.Object)+118]
							object obj177 = 0 + obj175;
							// not recovered: Unmanaged memory load: [v1504 @ X8_v145+20]
							GunHands._0024ZSYPRu obj178 = (GunHands._0024ZSYPRu)0;
							// not recovered: Unmanaged memory load: [v1504 @ X8_v145+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v1504 @ X8_v145+20]
								if (((GunHands._0024ZSYPRu)0)._0024ZMneaX)
								{
									Vehicle vehicle20 = _0024zCAgYy;
									if ((object)_0024zCAgYy == null)
									{
										goto IL_30d8;
									}
									nint num62 = (nint)vehicle20;
									// not recovered: Unmanaged memory load: [v840 @ X22_v20 (GunHands+$ZSYPRu)+10C]
									vector40 = (Vector3)0;
									// not recovered: Unmanaged memory load: [v840 @ X22_v20 (GunHands+$ZSYPRu)+108]
									num61 = 0f;
									// not recovered: Unmanaged memory load: [v2901 @ X8_v148 (Il2CppClass<Vehicle>)+3C8]
									obj174 = 0;
									// not recovered: Indirect call: [v2901 @ X8_v148 (Il2CppClass<Vehicle>)+3C0] (should have been resolved before IL gen)
									if (text11 != null)
									{
										text10 = text11;
									}
								}
								// not recovered: Unmanaged memory load: [v797 @ X27_v10+18]
								obj173 = 0;
								obj175++;
								object obj179 = obj175;
								// not recovered: Unmanaged memory load: [v797 @ X27_v10+18]
								bool flag70 = (nint)obj179 < 0;
								vector3 = vector40;
								obj104 = obj174;
								num35 = num61;
								text = text10;
								if (flag70)
								{
									continue;
								}
								goto IL_0dbd;
							}
							goto IL_30d8;
						}
						goto IL_30e6;
					}
				}
			}
		}
		goto IL_0dbd;
		IL_3065:
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+108]
		num35 = 0f;
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+10C]
		vector3 = (Vector3)0;
		// not recovered: Unmanaged memory load: [v2417 @ X22_v30+104]
		_0024TYOrEK((Vector3)0, vector28);
		num10 = num30;
		num12 = num31;
		vector13 = vector28;
		obj131 = 1;
		obj94 = 0;
		goto IL_3516;
		IL_2b92:
		vector3 = vector4;
		obj131 = 0;
		text = null;
		goto IL_3780;
		IL_3831:
		bool flag71 = obj124 == null;
		num10 = num30;
		num12 = num31;
		vector13 = vector28;
		if (!flag71)
		{
			goto IL_3065;
		}
		goto IL_30ca;
		IL_2381:
		if ((object)sign != null)
		{
			Transform transform4 = sign.transform;
			if ((object)transform4 != null)
			{
				transform4.SetPositionAndRotation(_, quaternion);
				if ((object)sign != null)
				{
					Transform transform5 = sign.transform;
					if ((object)transform5 != null)
					{
						object obj180 = obj;
						// not recovered: Unmanaged memory load: [v2541 @ X8_v22+98]
						object obj181 = 0;
						float num63 = _2;
						// not recovered: Unmanaged memory load: [v317 @ X8_v23+C]
						Vector3 localScale2 = (Vector3)(num63 * 0);
						transform5.localScale = localScale2;
						return;
					}
				}
			}
		}
		goto IL_30d8;
		IL_3814:
		num30 = (float)vector3;
		num31 = num35;
		vector28 = vector31;
		goto IL_3831;
		IL_03c5:
		obj57 = obj65;
		goto IL_30ff;
		IL_34b5:
		if (vector6 == (Vector3)(object)2139095039)
		{
			Vehicle vehicle21 = _0024aVTkrm(vector2, out var _);
			vector3 = vector4;
			num40 = (float)vector4;
			vector25 = vector;
			vector26 = vector2;
			vehicle10 = vehicle21;
		}
		else
		{
			num40 = (float)vector4;
			vector25 = vector6;
			vector26 = (Vector3)2139095039;
			vehicle10 = null;
		}
		bool flag72 = vehicle10;
		if (flag72)
		{
			RemotePlayer remotePlayer = ((Vehicles)flag72)._0024HMkRiY(vehicle10, -1);
			if ((bool)remotePlayer)
			{
				// not recovered: Unmanaged memory load: [3CD5DB0]
				object _17 = 0;
				text6 = _0024XGzfsu(vehicle10, -1, (string)_17);
				bool flag73 = (object)vehicle10 == null;
				object obj182 = !flag73;
				if (obj182 != null)
				{
					goto IL_28c9;
				}
			}
			else if ((object)vehicle10 != null)
			{
				nint num64 = (nint)vehicle10;
				// not recovered: Indirect call: [v2661 @ X8_v50 (Il2CppClass<Vehicle>)+350] (should have been resolved before IL gen)
				object obj184 = default;
				object obj183 = obj184 & 1;
				bool flag74 = obj183 == null;
				// not recovered: Unmanaged memory load: [3CDB9A0]
				object obj185 = 0;
				object obj186 = !flag74;
				object obj187 = ~obj186;
				string _18 = (string)((obj187 != null) ? null : obj185);
				text6 = _0024XGzfsu(vehicle10, -1, _18);
				goto IL_28c9;
			}
			goto IL_30d8;
		}
		goto IL_36db;
		IL_3780:
		obj94 = 1;
		goto IL_3516;
	}

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x1B2BB68", Offset = "0x1B27B68", Length = "0x5C")]
	private void _0024kEaIKW()
	{
		_0024FaNDBv();
		GameObject gameObject = sign.gameObject;
		if (gameObject.activeSelf)
		{
			GameObject gameObject2 = sign.gameObject;
			gameObject2.SetActive(value: false);
		}
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x1B285EC", Offset = "0x1B245EC", Length = "0x15C")]
	private void _0024TmZZhn(ref int _1, float _2)
	{
		bool flag = (double)_2 < -1.0;
		double num = -1.0;
		if (!flag)
		{
			bool flag2 = !((double)_2 > 1.0);
			num = _2;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		double num2 = num;
		// not recovered: Unmanaged memory load: [A1D8E4]
		double num3 = num2 * 0.0;
		// not recovered: Method not found @3AE3D50
		double num4;
		double num5 = default;
		double num6;
		if (num3 < 0.0)
		{
			if (num3 == -0.5)
			{
				num4 = num5;
				num6 = -1.0;
				goto IL_0282;
			}
			num4 = num3 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if (num3 == 0.5)
			{
				num4 = num5;
				num6 = 1.0;
				goto IL_0282;
			}
			num4 = num3 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_02cc;
		IL_02cc:
		byte[] array = _0024WpGVoB;
		int value = _1.m_value + 1;
		_1.m_value = value;
		if (_0024WpGVoB == null)
		{
			goto IL_0251;
		}
		bool flag3 = _1.m_value < array.Length;
		object obj = !flag3;
		if (obj == null)
		{
			object obj2 = _0024WpGVoB + _1.m_value;
			byte[] array2 = _0024WpGVoB;
			int value2 = _1.m_value + 1;
			_1.m_value = value2;
			if (_0024WpGVoB == null)
			{
				goto IL_0251;
			}
			bool flag4 = _1.m_value < array2.Length;
			object obj3 = !flag4;
			if (obj3 == null)
			{
				object obj4 = num4 >> 8;
				object obj5 = _0024WpGVoB + _1.m_value;
				return;
			}
		}
		goto IL_025f;
		IL_025f:
		throw new IndexOutOfRangeException();
		IL_0251:
		NullReferenceException ex = new NullReferenceException();
		goto IL_025f;
		IL_0282:
		double num7 = num4 + num6;
		object obj6 = num4 & 1;
		bool flag5 = obj6 == null;
		object obj7 = !flag5;
		if (obj7 != null)
		{
			num4 = num7;
		}
		goto IL_02cc;
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0x1B2B938", Offset = "0x1B27938", Length = "0x60")]
	private static float _0024kBaPHD(byte[] _1, ref int _2)
	{
		int value = _2.m_value;
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _1 + 32;
				int value2 = _2.m_value + 2;
				_2.m_value = value2;
				// not recovered: Unmanaged memory load: [v74 @ X10_v3+v4 @ X8_v2 (System.Int32)]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v74 @ X10_v3+v64 @ X9_v3]
				object obj5 = num | 0;
				float num2 = (float)obj5;
				// not recovered: Unmanaged memory load: [A1D8E4]
				return num2 / 0f;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x1B2AE6C", Offset = "0x1B26E6C", Length = "0xC4")]
	private void _0024JUebkH(ref int _1, float _2)
	{
		byte[] array = _0024WpGVoB;
		int value = _1.m_value + 1;
		_1.m_value = value;
		if (_0024WpGVoB == null)
		{
			goto IL_026b;
		}
		bool flag = _1.m_value < array.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _0024WpGVoB + _1.m_value;
			byte[] array2 = _0024WpGVoB;
			int value2 = _1.m_value + 1;
			_1.m_value = value2;
			if (_0024WpGVoB == null)
			{
				goto IL_026b;
			}
			bool flag2 = _1.m_value < array2.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2 >> 8;
				object obj5 = _0024WpGVoB + _1.m_value;
				byte[] array3 = _0024WpGVoB;
				int value3 = _1.m_value + 1;
				_1.m_value = value3;
				if (_0024WpGVoB == null)
				{
					goto IL_026b;
				}
				bool flag3 = _1.m_value < array3.Length;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					object obj7 = _2 >> 16;
					object obj8 = _0024WpGVoB + _1.m_value;
					byte[] array4 = _0024WpGVoB;
					int value4 = _1.m_value + 1;
					_1.m_value = value4;
					if (_0024WpGVoB == null)
					{
						goto IL_026b;
					}
					bool flag4 = _1.m_value < array4.Length;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						object obj10 = _2 >> 24;
						object obj11 = _0024WpGVoB + _1.m_value;
						return;
					}
				}
			}
		}
		goto IL_0279;
		IL_026b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0279;
		IL_0279:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0x1B2B8B8", Offset = "0x1B278B8", Length = "0x80")]
	private static float _0024vgjxzG(byte[] _1, ref int _2)
	{
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2.m_value + 2;
				bool flag3 = (nint)obj4 < _1.Length;
				object obj5 = !flag3;
				if (obj5 == null)
				{
					object obj6 = _2.m_value + 3;
					bool flag4 = (nint)obj6 < _1.Length;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						object obj8 = (object)_1 + obj2;
						object obj9 = _1 + _2.m_value;
						object obj10 = _1 + 32;
						int value = _2.m_value + 4;
						_2.m_value = value;
						// not recovered: Unmanaged memory load: [v127 @ X12_v4+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v126 @ X11_v3+20]
						object obj11 = num | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v81 @ X9_v3]
						object obj12 = obj11 | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v80 @ X10_v3]
						return obj12 | 0;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A42")]
	[Address(RVA = "0x1B2BBC4", Offset = "0x1B27BC4", Length = "0xDC")]
	private void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v5+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v79 @ X8_v9+98]
			object obj5 = 0;
			obj5 = 0;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000A43")]
	[Address(RVA = "0x1B2BCA0", Offset = "0x1B27CA0", Length = "0x1AC")]
	public Vehicles()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDB9F0]
		object obj3 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		mapIndex = 4;
		// not recovered: Unmanaged memory load: [A20AC0]
		ringSpot = (Vector3)0;
		Vector2 vector = default;
		halfSize = vector;
		// not recovered: Unmanaged memory load: [A1C830]
		sendRate = 0f;
		// not recovered: Unmanaged memory load: [A1D628]
		guideReach = 0f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = this + 160;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		handleReach = 0.42f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Transform[] array = default;
		_0024Ddqhbp = array;
		object obj6 = this + 272;
		// not recovered: Method not found @1833880
		_0024uaMXXr = -1;
		Dictionary<System.__Canon, bool> dictionary = new Dictionary<System.__Canon, bool>();
		object obj7 = this + 336;
		_0024epmGSS = (Dictionary<string, bool>)(object)dictionary;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
