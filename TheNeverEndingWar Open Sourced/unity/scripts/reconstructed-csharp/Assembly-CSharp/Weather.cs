using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000221")]
public class Weather : MonoBehaviour
{
	[Token(Token = "0x2000222")]
	public enum Kind
	{
		[Token(Token = "0x4001702")]
		Clear,
		[Token(Token = "0x4001703")]
		Rain,
		[Token(Token = "0x4001704")]
		Storm
	}

	[CompilerGenerated]
	[Token(Token = "0x40016DE")]
	private static Weather _0024mfPWrw;

	[Token(Token = "0x40016DF")]
	public const byte _0024yMATpl = 49;

	[Token(Token = "0x40016E0")]
	[FieldOffset(Offset = "0x20")]
	public int treelineMap;

	[Token(Token = "0x40016E1")]
	[FieldOffset(Offset = "0x24")]
	public int plainsMap;

	[Token(Token = "0x40016E2")]
	[FieldOffset(Offset = "0x28")]
	public int suburbsMap;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E3")]
	[FieldOffset(Offset = "0x2C")]
	public float treelineRain;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E4")]
	[FieldOffset(Offset = "0x30")]
	public float plainsStorm;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E5")]
	[FieldOffset(Offset = "0x34")]
	public float suburbsStorm;

	[Token(Token = "0x40016E6")]
	[FieldOffset(Offset = "0x38")]
	public Vector2 strikeWait;

	[Token(Token = "0x40016E7")]
	[FieldOffset(Offset = "0x40")]
	public Vector2 strikeRange;

	[Token(Token = "0x40016E8")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] thunder;

	[Token(Token = "0x40016E9")]
	[FieldOffset(Offset = "0x50")]
	public Vector2 thunderPitch;

	[Range(0f, 1f)]
	[Token(Token = "0x40016EA")]
	[FieldOffset(Offset = "0x58")]
	public float thunderVolume;

	[Token(Token = "0x40016EB")]
	[FieldOffset(Offset = "0x60")]
	public Material boltMaterial;

	[Token(Token = "0x40016EC")]
	[FieldOffset(Offset = "0x68")]
	public float boltDistance;

	[CompilerGenerated]
	[Token(Token = "0x40016ED")]
	[FieldOffset(Offset = "0x6C")]
	private Kind _0024upDWSU;

	[Token(Token = "0x40016EE")]
	[FieldOffset(Offset = "0x70")]
	private readonly byte[] _0024wIWRcb;

	[Token(Token = "0x40016EF")]
	[FieldOffset(Offset = "0x78")]
	private int _0024LBQNJc;

	[Token(Token = "0x40016F0")]
	[FieldOffset(Offset = "0x7C")]
	private float _0024kAmTuj;

	[Token(Token = "0x40016F1")]
	[FieldOffset(Offset = "0x80")]
	private float _0024QuGNme;

	[Token(Token = "0x40016F2")]
	[FieldOffset(Offset = "0x84")]
	private float _0024YfiOsU;

	[Token(Token = "0x40016F3")]
	[FieldOffset(Offset = "0x88")]
	private float _0024LSIrkz;

	[Token(Token = "0x40016F4")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024sDIfqC;

	[Token(Token = "0x40016F5")]
	[FieldOffset(Offset = "0x90")]
	private float _0024jwIBkF;

	[Token(Token = "0x40016F6")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 _0024Eezaix;

	[Token(Token = "0x40016F7")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024bjMRHI;

	[Token(Token = "0x40016F8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024qNDMlH;

	[Token(Token = "0x40016F9")]
	[FieldOffset(Offset = "0xA8")]
	private readonly AudioSource[] _0024QBFxxl;

	[Token(Token = "0x40016FA")]
	[FieldOffset(Offset = "0xB0")]
	private readonly AudioLowPassFilter[] _0024oHmIev;

	[Token(Token = "0x40016FB")]
	[FieldOffset(Offset = "0xB8")]
	private readonly Vector3[] _0024BJsFyT;

	[Token(Token = "0x40016FC")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024uiSQPF;

	[Token(Token = "0x40016FD")]
	[FieldOffset(Offset = "0xC4")]
	private int _0024QEvtyq;

	[Token(Token = "0x40016FE")]
	[FieldOffset(Offset = "0xC8")]
	private LineRenderer _0024JEicVT;

	[Token(Token = "0x40016FF")]
	[FieldOffset(Offset = "0xD0")]
	private LineRenderer _0024yuSxIb;

	[Token(Token = "0x4001700")]
	[FieldOffset(Offset = "0xD8")]
	private LineRenderer _0024MVBIxG;

	[Token(Token = "0x17000268")]
	public static Weather _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x1A595DC", Offset = "0x1A555DC", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Weather)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x1A59624", Offset = "0x1A55624", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000269")]
	public Kind _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600123F")]
		[Address(RVA = "0x1A5967C", Offset = "0x1A5567C", Length = "0x8")]
		get
		{
			return _0024upDWSU;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001240")]
		[Address(RVA = "0x1A59684", Offset = "0x1A55684", Length = "0x8")]
		private set
		{
			_0024upDWSU = value;
		}
	}

	[Token(Token = "0x1700026A")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x6001241")]
		[Address(RVA = "0x1A5968C", Offset = "0x1A5568C", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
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
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+6C]
					bool flag = (nint)0 == 0;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x1700026B")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6001242")]
		[Address(RVA = "0x1A59760", Offset = "0x1A55760", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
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
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+6C]
					object obj7 = -2;
					return obj7 == null;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x1700026C")]
	public static float _0024RDPaOs
	{
		[Token(Token = "0x6001243")]
		[Address(RVA = "0x1A59834", Offset = "0x1A55834", Length = "0xC8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			float result = 0f;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v10+98]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v74 @ X8_v12+88]
				result = 0f;
			}
			return result;
		}
	}

	[Token(Token = "0x1700026D")]
	public static Vector3 _0024yOjqiO
	{
		[Token(Token = "0x6001244")]
		[Address(RVA = "0x1A598FC", Offset = "0x1A558FC", Length = "0xF8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD72B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			if (!flag)
			{
				return (Vector3)flag;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v79 @ X8_v14+98]
			object obj5 = 0;
			if (obj5 != null)
			{
				return (Vector3)flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x6001245")]
	[Address(RVA = "0x1A599F4", Offset = "0x1A559F4", Length = "0x2E0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD72B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		AudioSource[] array = _0024QBFxxl;
		if (_0024QBFxxl != null)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD8438]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CD5200]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD8430]
			object _ = 0;
			float num2 = default;
			float num = num2;
			object obj10 = default;
			object obj9 = obj10;
			object obj11 = 0;
			AudioSource audioSource = default;
			object obj18 = default;
			while (true)
			{
				bool flag = (nint)obj11 >= array.Length;
				num2 = num;
				obj10 = obj9;
				if (!flag)
				{
					GameObject gameObject = new GameObject((string)obj6);
					bool flag2 = (object)gameObject == null;
					num2 = num;
					obj10 = obj9;
					if (flag2)
					{
						break;
					}
					Transform transform = gameObject.transform;
					Transform parent = base.transform;
					bool flag3 = (object)transform == null;
					num2 = num;
					obj10 = obj9;
					if (flag3)
					{
						break;
					}
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					bool flag4 = (object)audioSource == null;
					num2 = num;
					obj10 = 0;
					if (flag4)
					{
						break;
					}
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 1f;
					audioSource.rolloffMode = AudioRolloffMode.Linear;
					audioSource.minDistance = 60f;
					audioSource.maxDistance = 400f;
					audioSource.dopplerLevel = 0f;
					audioSource.priority = 20;
					audioSource.bypassReverbZones = true;
					AudioSource[] array2 = _0024QBFxxl;
					bool flag5 = _0024QBFxxl == null;
					num2 = 0f;
					obj10 = 0;
					if (flag5)
					{
						break;
					}
					bool flag6 = (nint)obj11 < array2.Length;
					object obj12 = !flag6;
					if (obj12 == null)
					{
						object obj13 = (object)_0024QBFxxl + obj11;
						object obj14 = obj13 + 32;
						obj14 = audioSource;
						// not recovered: Method not found @1833880
						AudioLowPassFilter[] array3 = _0024oHmIev;
						// not recovered: Method not found @1E8AC94
						bool flag7 = _0024oHmIev == null;
						num2 = 0f;
						obj10 = 0;
						if (flag7)
						{
							break;
						}
						bool flag8 = (nint)obj11 < array3.Length;
						object obj15 = !flag8;
						if (obj15 == null)
						{
							object obj16 = (object)_0024oHmIev + obj11;
							object obj17 = obj16 + 32;
							obj17 = obj18;
							// not recovered: Method not found @1833880
							array = _0024QBFxxl;
							obj11++;
							bool flag9 = _0024QBFxxl == null;
							object obj19 = !flag9;
							num2 = 0f;
							obj10 = 0;
							num = 0f;
							obj9 = 0;
							if (obj19 == null)
							{
								break;
							}
							continue;
						}
					}
					throw new IndexOutOfRangeException();
				}
				LineRenderer lineRenderer = _0024DOWDCx((string)_, 26);
				object obj20 = this + 200;
				obj20 = lineRenderer;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8428]
				object _2 = 0;
				LineRenderer lineRenderer2 = _0024DOWDCx((string)_2, 12);
				object obj21 = this + 208;
				obj21 = lineRenderer2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD76C8]
				object _3 = 0;
				LineRenderer lineRenderer3 = _0024DOWDCx((string)_3, 26);
				object obj22 = this + 216;
				obj22 = lineRenderer3;
				// not recovered: Method not found @1833880
				return;
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001246")]
	[Address(RVA = "0x1A59CD4", Offset = "0x1A55CD4", Length = "0x140")]
	private LineRenderer _0024DOWDCx(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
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
					object obj2 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					LineRenderer lineRenderer = default;
					if ((object)lineRenderer != null)
					{
						lineRenderer.positionCount = _2;
						lineRenderer.sharedMaterial = boltMaterial;
						lineRenderer.textureMode = LineTextureMode.Stretch;
						lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
						lineRenderer.receiveShadows = false;
						lineRenderer.enabled = false;
						return lineRenderer;
					}
				}
			}
		}
		return (LineRenderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001247")]
	[Address(RVA = "0x1A59E14", Offset = "0x1A55E14", Length = "0x200")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+110]
		int num = 0;
		// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+110]
		if ((nint)0 != _0024LBQNJc)
		{
			// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+110]
			_0024LBQNJc = 0;
			// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+110]
			if ((nint)0 != 1)
			{
				_0024upDWSU = Kind.Clear;
				goto IL_02d0;
			}
			// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+130]
			if ((nint)0 == 0)
			{
				goto IL_0152;
			}
			// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+114]
			Kind kind = _0024BFtLtT(0);
			_0024upDWSU = kind;
			float time = Time.time;
			float num2 = UnityEngine.Random.Range(6f, 12f);
			float num3 = time + num2;
			_0024QuGNme = num3;
			_0024NRrXYv(255, 0, _3: true);
			num = _0024LBQNJc;
		}
		if (num == 1)
		{
			goto IL_0152;
		}
		goto IL_02d0;
		IL_0152:
		// not recovered: Unmanaged memory load: [v56 @ X20_v4 (UnityEngine.Object)+130]
		if ((nint)0 != 0)
		{
			if (_0024upDWSU == Kind.Storm)
			{
				float time2 = Time.time;
				if (!(time2 < _0024QuGNme))
				{
					float time3 = Time.time;
					Vector2 vector = strikeWait;
					// not recovered: Unmanaged memory load: [this @ X0 (Weather)+3C]
					float num4 = UnityEngine.Random.Range((float)vector, 0f);
					float num5 = time3 + num4;
					_0024QuGNme = num5;
					int _ = UnityEngine.Random.Range(0, 255);
					int _2 = UnityEngine.Random.Range(0, 256);
					_0024NRrXYv((byte)_, (byte)_2, _3: true);
					_0024bEpeKx((byte)_, (byte)_2);
				}
			}
			float time4 = Time.time;
			if (!(time4 < _0024kAmTuj))
			{
				_0024NRrXYv(255, 0, _3: false);
			}
		}
		goto IL_02d0;
		IL_02d0:
		_0024LIIKuO();
		_0024AvJPvy();
	}

	[Token(Token = "0x6001248")]
	[Address(RVA = "0x1A5A014", Offset = "0x1A56014", Length = "0x80")]
	private Kind _0024BFtLtT(int _1)
	{
		float value;
		float num;
		if (plainsMap == _1)
		{
			value = UnityEngine.Random.value;
			num = plainsStorm;
		}
		else
		{
			if (suburbsMap != _1)
			{
				if (treelineMap == _1)
				{
					float value2 = UnityEngine.Random.value;
					if (value2 < treelineRain)
					{
						return Kind.Rain;
					}
				}
				goto IL_00d9;
			}
			value = UnityEngine.Random.value;
			num = suburbsStorm;
		}
		if (value < num)
		{
			return Kind.Storm;
		}
		goto IL_00d9;
		IL_00d9:
		return Kind.Clear;
	}

	[Token(Token = "0x6001249")]
	[Address(RVA = "0x1A5A094", Offset = "0x1A56094", Length = "0x18C")]
	private void _0024NRrXYv(byte _1, byte _2, bool _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = time + 3f;
		_0024kAmTuj = num;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024wIWRcb != null)
		{
			byte[] array = default;
			array[0] = 0;
			if (_0024wIWRcb != null)
			{
				byte[] array2 = default;
				array2[1] = (byte)_0024upDWSU;
				byte[] array3 = _0024wIWRcb;
				if (_0024wIWRcb != null)
				{
					bool flag = array3.Length < 2;
					object obj4 = !flag;
					object obj5 = array3.Length - 2;
					bool flag2 = obj5 == null;
					object obj6 = ~obj4;
					object obj7 = obj6 | flag2;
					if (obj7 != null)
					{
						goto IL_01b6;
					}
					array3[2] = _1;
					if (_0024wIWRcb != null)
					{
						byte[] array4 = default;
						array4[3] = _2;
						if (obj3 != null)
						{
							((PlayerNetwork)obj3)._0024JyIUcS(_0024wIWRcb, 4, _3);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b6;
		IL_01b6:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600124A")]
	[Address(RVA = "0x1A5AC08", Offset = "0x1A56C08", Length = "0x3C")]
	private bool _0024PqxNer(Kind _1, int _2)
	{
		if (_1 != Kind.Clear)
		{
			object obj;
			if (_1 == Kind.Rain)
			{
				obj = this + 32;
			}
			else
			{
				if (plainsMap == _2)
				{
					goto IL_006e;
				}
				obj = this + 40;
			}
			object obj2 = obj - _2;
			return obj2 == null;
		}
		goto IL_006e;
		IL_006e:
		return true;
	}

	[Token(Token = "0x600124B")]
	[Address(RVA = "0x1A5AC44", Offset = "0x1A56C44", Length = "0x1CC")]
	public void _0024nQQeuE(string _1, byte[] _2, int _3)
	{
		if (_3 < 4)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v135 @ X8_v8+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		byte b;
		int num;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v118 @ X22_v6 (UnityEngine.Object)+130]
			if ((nint)0 != 0)
			{
				return;
			}
			if (_2 != null)
			{
				b = _2[1];
				// not recovered: Unmanaged memory load: [v118 @ X22_v6 (UnityEngine.Object)+110]
				num = 0;
				object obj5 = _2[1] - 2;
				bool flag = (nint)obj5 < 0;
				int num2 = _2[1] ^ 2;
				int num3 = _2[1] ^ obj5;
				int num4 = num2 & num3;
				bool flag2 = num4 < 0;
				bool flag3 = flag == flag2;
				object obj6 = !flag3;
				object obj7 = ~obj6;
				if (obj7 != null)
				{
					b = 2;
				}
				if (num != 1)
				{
					goto IL_0421;
				}
				if (b != 0)
				{
					object obj8;
					if (b == 1)
					{
						obj8 = this + 32;
					}
					else
					{
						int num5 = plainsMap;
						// not recovered: Unmanaged memory load: [v118 @ X22_v6 (UnityEngine.Object)+114]
						if ((nint)num5 == 0)
						{
							b = 2;
							goto IL_0212;
						}
						obj8 = this + 40;
					}
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v118 @ X22_v6 (UnityEngine.Object)+114]
					object obj10 = obj9 - 0;
					bool flag4 = obj10 == null;
					bool flag5 = !flag4;
					object obj11 = !flag5;
					object obj12 = ~obj11;
					if (obj12 != null)
					{
						b = 0;
					}
				}
				if ((object)this != null)
				{
					goto IL_0212;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0339;
		IL_0212:
		_0024upDWSU = (Kind)b;
		// not recovered: Unmanaged memory load: [v118 @ X22_v6 (UnityEngine.Object)+110]
		num = 0;
		goto IL_0421;
		IL_0339:
		throw new IndexOutOfRangeException();
		IL_0421:
		_0024LBQNJc = num;
		bool flag6 = _2.Length < 2;
		object obj13 = !flag6;
		object obj14 = _2.Length - 2;
		bool flag7 = obj14 == null;
		object obj15 = ~obj13;
		object obj16 = obj15 | flag7;
		if (obj16 == null)
		{
			if (_2[2] == 255 || _0024upDWSU != Kind.Storm || !_0024HyMXIl._0024TksbRL(_1))
			{
				return;
			}
			bool flag8 = _2.Length < 2;
			object obj17 = !flag8;
			object obj18 = _2.Length - 2;
			bool flag9 = obj18 == null;
			object obj19 = ~obj17;
			object obj20 = obj19 | flag9;
			if (obj20 == null)
			{
				_0024bEpeKx(_2[2], _2[3]);
				return;
			}
		}
		goto IL_0339;
	}

	[Token(Token = "0x600124C")]
	[Address(RVA = "0x1A5A220", Offset = "0x1A56220", Length = "0x23C")]
	public void _0024bEpeKx(byte _1, byte _2)
	{
		Camera main = Camera.main;
		if ((bool)main)
		{
			Transform transform = main.transform;
			Vector3 position = transform.position;
			Vector3 _3 = default;
			WarZone warZone = WarZone._0024dIlSQi(_3);
			if ((bool)warZone && ~(warZone.plains ? 1u : 0u) == 0)
			{
				int num = _2 & 0xFF;
				// not recovered: Unmanaged memory load: [this @ X0 (Weather)+44]
				object obj = 0 - strikeRange;
				int num2 = num / 1132396544;
				double num5;
				if ((double)num2 > 1.0)
				{
					float num3 = (float)strikeRange + (float)obj;
					// not recovered: Unmanaged memory load: [A1DFAC]
					double num4 = 0.0;
					_0024qNDMlH = num3;
					num5 = 0.5;
				}
				else
				{
					object obj2 = num2 * obj;
					double num6 = (double)num2 * -20.0;
					double num7 = (double)num2 * -0.5;
					float num8 = (float)strikeRange + (float)obj2;
					double num9 = num6 + 1107820544.0;
					num5 = num7 + 1.0;
					_0024qNDMlH = num8;
					double num10 = num9;
					// not recovered: Unmanaged memory load: [A1DCA0]
					double num4 = num10 * 0.0;
				}
				int num11 = _1 & 0xFF;
				int num12 = num11 / 1132396544;
				object obj3 = num12 * 1135869952;
				// not recovered: Unmanaged memory load: [A1DFD0]
				Quaternion quaternion = (Quaternion)(obj3 * 0);
				Vector3 euler = default;
				Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v283 @ X8_v16+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v284 @ X8_v17+48]
				Vector3 vector = quaternion * (Vector3)0;
				_0024Eezaix = (Vector3)quaternion;
				// not recovered: Unmanaged memory load: [A1DFD0]
				_ = 0;
				float time = Time.time;
				_0024YfiOsU = time;
				// not recovered: Unmanaged memory load: [A1D978]
				object obj7 = (nint)num11 * (nint)0;
				// not recovered: Unmanaged memory load: [A1DFB0]
				object obj8 = (nint)num * (nint)0;
				float num13 = (float)obj7 + (float)obj8;
				_0024sDIfqC = (float)num5;
				_0024jwIBkF = num13;
				float time2 = Time.time;
				float num14 = _0024qNDMlH;
				// not recovered: Unmanaged memory load: [A1DF30]
				float num15 = num14 / 0f;
				Vector3 vector2 = (Vector3)(time2 + num15);
				_0024bjMRHI = (float)vector2;
				Transform transform2 = main.transform;
				Vector3 position2 = transform2.position;
				_0024cvGoXg(vector2, num2);
			}
		}
		else if ((bool)(UnityEngine.Object)null)
		{
			throw new NullReferenceException();
		}
	}

	[Token(Token = "0x600124D")]
	[Address(RVA = "0x1A5AF9C", Offset = "0x1A56F9C", Length = "0x88C")]
	private void _0024cvGoXg(Vector3 _1, float _2)
	{
		if (!boltMaterial)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj = 0;
		float num = _0024jwIBkF * 1.1488461E+09f;
		System.Random random = new System.Random((int)num);
		object obj2 = _0024Eezaix * _0024Eezaix;
		// not recovered: Unmanaged memory load: [this @ X0 (Weather)+9C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Weather)+9C]
		object obj3 = num2 * 0;
		object obj4 = obj2 + obj3;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		object obj8;
		object obj9;
		if ((nint)obj4 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v388 @ X8_v50+98]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Weather)+9C]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [A1DF8C]
			object obj7 = num4 / 0;
			obj8 = 0 / obj4;
			obj9 = obj7;
			object obj10 = 0;
		}
		else
		{
			object obj11 = obj5;
			// not recovered: Unmanaged memory load: [v394 @ X8_v48+98]
			nint num3 = 0;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			obj8 = num3;
			// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+8]
			obj9 = 0;
			nint num5 = num3;
			// not recovered: Unmanaged memory load: [A1DF8C]
			object obj10 = 0;
		}
		bool flag = _2 < 0f;
		double num6 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_2 > 1.0);
			num6 = _2;
			if (!flag2)
			{
				num6 = 1.0;
			}
		}
		bool flag3 = random == null;
		object obj12 = 0;
		int num7 = (int)num;
		Vector3 vector = _1;
		float num8 = _2;
		if (!flag3)
		{
			nint num9 = (nint)random;
			// not recovered: Indirect call: [v444 @ X9_v5 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
			object obj13 = obj5;
			nint num5 = (nint)random;
			// not recovered: Unmanaged memory load: [v454 @ X8_v23+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v460 @ X8_v24+2C]
			double num10 = 0.0;
			// not recovered: Unmanaged memory load: [v460 @ X8_v24+24]
			double num11 = 0.0;
			// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1A8]
			obj12 = 0;
			// not recovered: Indirect call: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1A0] (should have been resolved before IL gen)
			LineRenderer lineRenderer = _0024JEicVT;
			bool flag4 = (object)_0024JEicVT == null;
			num7 = 6;
			vector = _1;
			num8 = boltDistance;
			if (!flag4)
			{
				double num12 = (double)obj9;
				// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+1C]
				double num13 = num12 * 0.0;
				double num14 = num6 * 3257663488.0;
				object obj15 = obj8;
				// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+18]
				object obj16 = obj15 * 0;
				double num15 = num14 + 1121058816.0;
				// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+1C]
				object obj17 = default;
				double num16 = 0.0 * (double)obj17;
				object obj19 = default;
				object obj18 = obj19 + 7;
				double num17 = (double)obj9;
				// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+1C]
				double num18 = num17 * 0.0;
				// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
				object obj20 = default;
				double num19 = num15 * (double)obj20;
				double num20 = (double)obj16 - num16;
				float num21 = boltDistance + -0.5f;
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				object obj22 = default;
				object obj21 = obj9 * obj22;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num22 = boltDistance * (float)obj9;
				float num23 = (float)num20 * num21;
				double num24 = num13 - num18;
				// not recovered: Unmanaged memory load: [v404 @ X8_v14 (Il2CppClass<System.Random>)+1C]
				object obj23 = default;
				double num25 = 0.0 * (double)obj23;
				// not recovered: Unmanaged memory load: [v460 @ X8_v24+24]
				double num26 = 0.0 * 0.0;
				object obj25 = default;
				object obj24 = obj9 * obj25;
				object obj26 = _1 + obj21;
				float num27 = (float)obj9 * boltDistance;
				object obj27 = default;
				float num28 = (float)obj27 + num22;
				object obj28 = default;
				double num29 = num24 * (double)obj28;
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Unmanaged memory load: [v460 @ X8_v24+2C]
				double num30 = 0.0 * 4.0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj29 = _1 + obj24;
				float num31 = (float)obj27 + num27;
				float num32 = num23 * 1.1093934E+09f;
				double num33 = (double)num28 + num19;
				double num34 = num29 * -0.5;
				double num35 = (double)obj26 + num25;
				double num36 = (double)obj29 + num26;
				double num37 = (double)num31 + num30;
				double num38 = num33 + (double)num32;
				double num39 = num35 + num34;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				double num40 = num37 - num38;
				double num41 = (double)obj9 * 0.5;
				double num42 = num36 - num39;
				double num43 = num24 * 63.0;
				object obj31 = default;
				object obj30 = obj31;
				bool flag6 = default;
				bool flag5 = flag6;
				object obj32 = 10604544;
				double num44 = 0.5;
				// not recovered: Unmanaged memory load: [v460 @ X8_v24+8]
				double num45 = 0.0;
				// not recovered: Unmanaged memory load: [v460 @ X8_v24+2C]
				double num46 = 0.0;
				double num48 = default;
				double num47 = num48;
				// not recovered: Unmanaged memory load: [v460 @ X8_v24+24]
				double num49 = 0.0;
				int num51 = default;
				int num50 = num51;
				int num52 = 0;
				nint num53 = 1053609165;
				double num54 = (double)obj14;
				double num55 = num40;
				double num56 = num43;
				// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1A8]
				object obj33 = 0;
				Vector3 vector2 = _1;
				float num57 = boltDistance;
				object obj40 = default;
				object obj41 = default;
				object obj42 = default;
				object obj45 = default;
				object obj53;
				do
				{
					int positionCount = lineRenderer.positionCount;
					bool flag2 = num52 >= positionCount;
					obj31 = obj30;
					flag6 = flag5;
					object obj34 = obj32;
					double num58 = num44;
					num10 = num46;
					num48 = num47;
					num11 = num49;
					int num59 = num52;
					num5 = num53;
					obj12 = obj33;
					num7 = 0;
					vector = vector2;
					num8 = num57;
					if (!flag2)
					{
						bool flag7 = (object)_0024JEicVT == null;
						obj31 = obj30;
						flag6 = flag5;
						obj34 = obj32;
						num58 = num44;
						num10 = num46;
						num48 = num47;
						num11 = num49;
						num59 = num52;
						num5 = num53;
						obj12 = obj33;
						num7 = 0;
						vector = vector2;
						num8 = num57;
						if (flag7)
						{
							break;
						}
						int positionCount2 = _0024JEicVT.positionCount;
						nint num60 = (nint)random;
						double num61 = (double)positionCount2 + -1.0;
						num10 = (double)num52 / num61;
						// not recovered: Indirect call: [v941 @ X8_v28 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
						object obj35 = obj5;
						num5 = (nint)random;
						// not recovered: Unmanaged memory load: [v947 @ X8_v29+98]
						object obj36 = 0;
						// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B0]
						obj34 = 0;
						// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B8]
						num7 = 0;
						// not recovered: Unmanaged memory load: [v773 @ X8_v30+20]
						num48 = 0.0;
						// not recovered: Unmanaged memory load: [v773 @ X8_v30+18]
						num11 = 0.0;
						// not recovered: Indirect call: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
						bool flag8 = num10 < 0.0;
						double num62 = 0.0;
						if (!flag8)
						{
							bool flag9 = !(num10 > 1.0);
							num62 = num10;
							if (!flag9)
							{
								num62 = 1.0;
							}
						}
						double num63 = num10;
						// not recovered: Unmanaged memory load: [A1D998]
						double num64 = num63 * 0.0;
						double num65 = num64;
						// not recovered: Unmanaged memory load: [A1DDC8]
						double num66 = num65 + 0.0;
						double num67 = num66 - 1.0;
						bool flag10 = num67 < 0.0;
						bool flag11 = num67 == 0.0;
						object obj37 = num66 ^ 1.0;
						object obj38 = num66 ^ num67;
						object obj39 = obj37 & obj38;
						bool flag12 = (nint)obj39 < 0;
						bool flag13 = flag10 == flag12;
						obj31 = !flag11;
						flag2 = (byte)((flag13 & obj31) ? 1 : 0) != 0;
						flag6 = !flag2;
						if (!flag6)
						{
							num66 = 1.0;
						}
						double num68 = num66;
						// not recovered: Unmanaged memory load: [A1DE50]
						double num69 = num68 * 0.0;
						// not recovered: Method not found @3AE3DE0
						bool flag14 = (object)_0024JEicVT == null;
						num58 = num44;
						num59 = num52;
						obj12 = obj33;
						vector = (Vector3)num62;
						num8 = (float)num61;
						if (flag14)
						{
							break;
						}
						float num70 = (float)num61 + -0.5f;
						double num71 = num61 + -0.5;
						double num72 = num11 * (double)obj40;
						float num73 = (float)num48 * num70;
						float num74 = (float)num24 * (float)obj23;
						double num75 = num72 * num34;
						double num76 = num20 * num71;
						float num77 = num73;
						// not recovered: Unmanaged memory load: [A1DF3C]
						float num78 = num77 * 0f;
						double num79 = (double)num74 + num75;
						double num80 = num76 + (double)num78;
						double num81 = num79 * 0.0;
						double num82 = num80 * 7.5;
						double num83 = num54 + num81;
						double num84 = num42 * (double)obj41;
						double num85 = num45 + num82;
						double num86 = num40 * num62;
						num56 = num83 * (double)obj42;
						double num87 = num39 + num84;
						num58 = num69 * num85;
						double num88 = num38 + num86;
						Vector3 vector3 = (Vector3)(num56 + num87);
						double num89 = num58 + num88;
						_0024JEicVT.SetPosition(num52, vector3);
						bool flag15 = (object)_0024MVBIxG == null;
						num59 = num52;
						obj12 = 0;
						num7 = num52;
						vector = vector3;
						num8 = (float)num61;
						if (flag15)
						{
							break;
						}
						Vector3 vector4 = num43 + vector3;
						num55 = num41 + num89;
						_0024MVBIxG.SetPosition(num52, vector4);
						flag2 = num52 != (nint)obj18;
						obj12 = 0;
						num7 = num52;
						vector = vector3;
						num8 = (float)num61;
						if (!flag2)
						{
							nint num90 = (nint)random;
							// not recovered: Unmanaged memory load: [v1059 @ X8_v33 (Il2CppClass<System.Random>)+1B8]
							num7 = 0;
							// not recovered: Indirect call: [v1059 @ X8_v33 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
							object obj43 = obj5;
							// not recovered: Unmanaged memory load: [3F8F2A2]
							num5 = 0;
							// not recovered: Unmanaged memory load: [v1064 @ X8_v34+98]
							object obj44 = 0;
							// not recovered: Unmanaged memory load: [v1067 @ X8_v35+2C]
							num8 = 0f;
							// not recovered: Unmanaged memory load: [v1067 @ X8_v35+24]
							num11 = 0.0;
							flag6 = vector4 >= (object)0.5;
							double num91 = (flag6 ? 1.0 : (-1.0));
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							float num92 = (float)num24 * (float)obj45;
							float num93 = num8;
							// not recovered: Unmanaged memory load: [A1D790]
							float num94 = num93 * 0f;
							double num95 = num20 * num91;
							double num96 = num11 * -1.0;
							double num97 = (double)num92 + num96;
							double num98 = num95 + (double)num94;
							double num99 = num97 * num97;
							double num100 = num98 * num98;
							// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
							num55 = num99 + num100;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							double num101 = num55;
							// not recovered: Unmanaged memory load: [A1DF8C]
							double num102;
							double num104;
							if (num101 > 0.0)
							{
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								num102 = num98 / num55;
								double num103 = num97;
								// not recovered: Unmanaged memory load: [A1DF8C]
								num104 = num103 / 0.0;
							}
							else
							{
								object obj46 = obj5;
								// not recovered: Unmanaged memory load: [v1128 @ X8_v45+98]
								object obj47 = 0;
								num104 = (double)obj47;
								// not recovered: Unmanaged memory load: [v1129 @ X8_v46+8]
								num102 = 0.0;
							}
							LineRenderer lineRenderer2 = _0024yuSxIb;
							bool flag16 = (object)_0024yuSxIb == null;
							num58 = (double)vector3;
							num59 = num52;
							obj12 = 0;
							vector = vector3;
							if (flag16)
							{
								break;
							}
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							// not recovered: Unmanaged memory load: [A1DFE4]
							num56 = 0.0;
							double num105 = num102;
							// not recovered: Unmanaged memory load: [A1DFE4]
							num48 = num105 * 0.0;
							num8 = (float)num104 * (float)num55;
							double num106 = (double)vector3;
							num50 = 0;
							obj12 = 0;
							while (true)
							{
								int positionCount3 = lineRenderer2.positionCount;
								flag2 = num50 >= positionCount3;
								num58 = num106;
								num7 = 0;
								vector = (Vector3)num106;
								if (flag2)
								{
									break;
								}
								bool flag17 = (object)_0024yuSxIb == null;
								num58 = num106;
								num59 = num52;
								num7 = 0;
								vector = (Vector3)num106;
								if (flag17)
								{
									goto end_IL_132a;
								}
								_0024yuSxIb.SetPosition(num50, (Vector3)num106);
								nint num107 = (nint)random;
								// not recovered: Indirect call: [v1151 @ X8_v42 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
								object obj48 = obj5;
								num5 = (nint)random;
								// not recovered: Unmanaged memory load: [v1160 @ X8_v43+98]
								object obj49 = 0;
								// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B0]
								obj34 = 0;
								// not recovered: Unmanaged memory load: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B8]
								num7 = 0;
								double num108 = num106 + -0.5;
								double num109 = num20 * num108;
								float num110 = (float)num24 * (float)obj42;
								double num111 = num109 * 5.0;
								float num112 = num110 * 0f;
								num11 = num48 + num111;
								num10 = (double)num8 + (double)num112;
								// not recovered: Indirect call: [v680 @ X9_v20 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
								lineRenderer2 = _0024yuSxIb;
								num50++;
								double num113 = (double)num112 + -0.5;
								// not recovered: Unmanaged memory load: [v775 @ X8_v44+18]
								object obj50 = 0 * obj42;
								// not recovered: Unmanaged memory load: [v775 @ X8_v44+20]
								double num114 = 0.0 * num113;
								object obj51 = obj50 * 0;
								double num115 = num114 * 3.0;
								double num116 = num10 + (double)obj51;
								double num117 = num11 + num115;
								num106 += num116;
								num89 += num117;
								bool flag18 = (object)_0024yuSxIb == null;
								object obj52 = !flag18;
								num55 = 3.0;
								num56 = 5.0;
								obj12 = 0;
								if (obj52 == null)
								{
									obj12 = 0;
									goto end_IL_132a;
								}
							}
						}
						lineRenderer = _0024JEicVT;
						num59 = num52 + 1;
						bool flag19 = (object)_0024JEicVT == null;
						obj53 = !flag19;
						obj30 = obj31;
						flag5 = flag6;
						obj32 = obj34;
						num44 = num58;
						num45 = num85;
						num46 = num10;
						num47 = num48;
						num49 = num11;
						num52 = num59;
						num53 = num5;
						num54 = num83;
						obj33 = obj12;
						vector2 = vector;
						num57 = num8;
						continue;
					}
					bool flag20 = _2 < 0f;
					double num118 = 0.0;
					if (!flag20)
					{
						flag2 = !((double)_2 > 1.0);
						num118 = _2;
						if (!flag2)
						{
							num118 = 1.0;
						}
					}
					// not recovered: Unmanaged memory load: [A1D90C]
					AnimationCurve widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
					if ((object)_0024JEicVT == null)
					{
						break;
					}
					_0024JEicVT.widthCurve = widthCurve;
					bool flag21 = (object)_0024JEicVT == null;
					obj12 = 0;
					if (flag21)
					{
						break;
					}
					double num119 = num118;
					// not recovered: Unmanaged memory load: [A1DBE0]
					double num120 = num119 * 0.0;
					double num121 = num120 + 1.0;
					float num122 = (float)num121;
					// not recovered: Unmanaged memory load: [A1D7A4]
					float widthMultiplier = num122 * 0f;
					_0024JEicVT.widthMultiplier = widthMultiplier;
					// not recovered: Unmanaged memory load: [A1DAC0]
					AnimationCurve widthCurve2 = AnimationCurve.Linear(0f, 1f, 1f, 0f);
					bool flag22 = (object)_0024yuSxIb == null;
					obj12 = 0;
					num7 = 0;
					if (flag22)
					{
						break;
					}
					_0024yuSxIb.widthCurve = widthCurve2;
					bool flag23 = (object)_0024yuSxIb == null;
					obj12 = 0;
					if (flag23)
					{
						break;
					}
					float num123 = (float)num121;
					// not recovered: Unmanaged memory load: [A1DE3C]
					float widthMultiplier2 = num123 * 0f;
					_0024yuSxIb.widthMultiplier = widthMultiplier2;
					bool flag24 = (object)_0024MVBIxG == null;
					obj12 = 0;
					num7 = 0;
					if (flag24)
					{
						break;
					}
					float widthMultiplier3 = (float)num121 * 30f;
					_0024MVBIxG.widthMultiplier = widthMultiplier3;
					return;
					continue;
					end_IL_132a:
					break;
				}
				while (obj53 != null);
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600124E")]
	[Address(RVA = "0x1A5A45C", Offset = "0x1A5645C", Length = "0x370")]
	private void _0024LIIKuO()
	{
		float time = Time.time;
		float num = time - _0024YfiOsU;
		// not recovered: Unmanaged memory load: [A1D790]
		bool flag;
		if (num > 0f)
		{
			_0024LSIrkz = 0f;
			flag = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DFE0]
			float num3;
			if (num < 0f)
			{
				float num2 = num;
				// not recovered: Unmanaged memory load: [A1DFE0]
				num3 = num2 / 0f;
			}
			else
			{
				// not recovered: Unmanaged memory load: [A1DCD0]
				if (num < 0f)
				{
					// not recovered: Unmanaged memory load: [A1DC98]
					num3 = 0f;
				}
				else
				{
					// not recovered: Unmanaged memory load: [A1DB10]
					if (num < 0f)
					{
						// not recovered: Unmanaged memory load: [A1DB18]
						num3 = 0f;
					}
					else
					{
						// not recovered: Unmanaged memory load: [A1D83C]
						if (num < 0f)
						{
							// not recovered: Unmanaged memory load: [A1DF18]
							num3 = 0f;
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DAD8]
							if (num < 0f)
							{
								// not recovered: Unmanaged memory load: [A1D960]
								num3 = 0f;
							}
							else
							{
								float num4 = num;
								// not recovered: Unmanaged memory load: [A1DE6C]
								float num5 = num4 + 0f;
								float num6 = num5;
								// not recovered: Unmanaged memory load: [A1DCB4]
								float num7 = num6 / 0f;
								bool flag2 = num7 < 0f;
								double num8 = 0.0;
								if (!flag2)
								{
									bool flag3 = !((double)num7 > 1.0);
									num8 = num7;
									if (!flag3)
									{
										num8 = 1.0;
									}
								}
								// not recovered: Method not found @3AE3E40
								float num9 = (float)num8;
								// not recovered: Unmanaged memory load: [A1DF48]
								num3 = num9 * 0f;
							}
						}
					}
				}
			}
			float num10 = (_0024LSIrkz = num3 * _0024sDIfqC);
			// not recovered: Unmanaged memory load: [A1DF18]
			bool flag4 = !(num < 0f);
			flag = false;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [A1DE4C]
				bool flag5 = !(num10 > 0f);
				flag = false;
				if (!flag5)
				{
					bool flag6 = boltMaterial;
					flag = flag6;
				}
			}
		}
		bool flag7 = _0024JEicVT.enabled;
		if (flag != flag7)
		{
			_0024MVBIxG.enabled = flag;
			_0024yuSxIb.enabled = flag;
			_0024JEicVT.enabled = flag;
		}
		bool flag8 = _0024LSIrkz < 0f;
		object obj = !flag8;
		bool flag9 = _0024LSIrkz == 0f;
		object obj2 = !flag9;
		object obj3 = obj & obj2;
		object obj4 = flag | obj3;
		object obj5 = obj4 & 1;
		if (obj5 != null)
		{
			float num11 = _0024LSIrkz;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num12 = num11 * 0f;
			if (num12 < 0f || (double)num12 > 1.0)
			{
			}
			LineRenderer lineRenderer = _0024JEicVT;
			// not recovered: Unmanaged memory load: [A1DE60]
			lineRenderer.endColor = (Color)0;
			LineRenderer lineRenderer2 = _0024JEicVT;
			// not recovered: Unmanaged memory load: [A1DE60]
			lineRenderer2.startColor = (Color)0;
			LineRenderer lineRenderer3 = _0024yuSxIb;
			// not recovered: Unmanaged memory load: [A1D990]
			lineRenderer3.endColor = (Color)0;
			LineRenderer lineRenderer4 = _0024yuSxIb;
			// not recovered: Unmanaged memory load: [A1D990]
			lineRenderer4.startColor = (Color)0;
			LineRenderer lineRenderer5 = _0024MVBIxG;
			// not recovered: Unmanaged memory load: [A1DF18]
			lineRenderer5.endColor = (Color)0;
			LineRenderer lineRenderer6 = _0024MVBIxG;
			// not recovered: Unmanaged memory load: [A1DF18]
			lineRenderer6.startColor = (Color)0;
		}
	}

	[Token(Token = "0x600124F")]
	[Address(RVA = "0x1A5A7CC", Offset = "0x1A567CC", Length = "0x43C")]
	private void _0024AvJPvy()
	{
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		AudioSource[] array = _0024QBFxxl;
		bool flag = _0024QBFxxl == null;
		int num = 0;
		if (!flag)
		{
			float num3 = default;
			float num2 = num3;
			object obj2 = default;
			object obj = obj2;
			object obj4 = default;
			object obj3 = obj4;
			object obj6 = default;
			object obj5 = obj6;
			int num4 = 0;
			int num5 = 0;
			Vector3 vector = default;
			object obj41;
			do
			{
				bool flag2 = num4 >= array.Length;
				num3 = num2;
				obj2 = obj;
				obj4 = obj3;
				int num6 = num4;
				num = num5;
				if (!flag2)
				{
					bool flag3 = num4 < array.Length;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						object obj8 = array + num4;
						// not recovered: Unmanaged memory load: [v412 @ X8_v31+20]
						bool flag4 = (nint)0 == 0;
						num3 = num2;
						obj2 = obj;
						obj4 = obj3;
						num6 = num4;
						num = num5;
						if (flag4)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v412 @ X8_v31+20]
						bool isPlaying = ((AudioSource)0).isPlaying;
						bool flag5 = !isPlaying;
						num = 0;
						if (flag5)
						{
							goto IL_0451;
						}
						AudioSource[] array2 = _0024QBFxxl;
						bool flag6 = _0024QBFxxl == null;
						num3 = num2;
						obj2 = obj;
						obj4 = obj3;
						num6 = num4;
						num = 0;
						if (flag6)
						{
							break;
						}
						bool flag7 = num4 < array2.Length;
						object obj9 = !flag7;
						if (obj9 == null)
						{
							object obj10 = _0024QBFxxl + num4;
							// not recovered: Unmanaged memory load: [v414 @ X8_v35+20]
							bool flag8 = (nint)0 == 0;
							num3 = num2;
							obj2 = obj;
							obj4 = obj3;
							num6 = num4;
							num = 0;
							if (flag8)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v414 @ X8_v35+20]
							Transform transform = ((Component)0).transform;
							bool flag9 = (object)main == null;
							num3 = num2;
							obj2 = obj;
							obj4 = obj3;
							num6 = num4;
							num = 0;
							if (flag9)
							{
								break;
							}
							Transform transform2 = main.transform;
							bool flag10 = (object)transform2 == null;
							num3 = num2;
							obj2 = obj;
							obj4 = obj3;
							num6 = num4;
							num = 0;
							if (flag10)
							{
								break;
							}
							Vector3 position = transform2.position;
							Vector3[] array3 = _0024BJsFyT;
							bool flag11 = _0024BJsFyT == null;
							num3 = num2;
							obj2 = obj;
							obj4 = obj3;
							num6 = num4;
							num = 0;
							if (flag11)
							{
								break;
							}
							bool flag12 = num4 < array3.Length;
							object obj11 = !flag12;
							if (obj11 == null)
							{
								bool flag13 = (object)transform == null;
								num3 = num2;
								obj2 = obj;
								obj4 = obj3;
								num6 = num4;
								num = 0;
								if (flag13)
								{
									break;
								}
								object obj12 = num4 * 12;
								object obj13 = (object)_0024BJsFyT + obj12;
								// not recovered: Unmanaged memory load: [v582 @ X8_v37+28]
								obj = (nint)0 * (nint)1113325568;
								// not recovered: Unmanaged memory load: [v582 @ X8_v37+24]
								obj3 = (nint)0 * (nint)1113325568;
								// not recovered: Unmanaged memory load: [v582 @ X8_v37+20]
								obj5 = (nint)0 * (nint)1113325568;
								num2 += (float)obj;
								vector = (transform.position = vector + obj5);
								num = 0;
								goto IL_0451;
							}
						}
					}
				}
				else
				{
					if (_0024bjMRHI < 0f)
					{
						return;
					}
					float time = Time.time;
					if (time < _0024bjMRHI)
					{
						return;
					}
					AudioClip[] array4 = thunder;
					_0024bjMRHI = -1f;
					if (thunder == null || array4.Length == 0 || _0024upDWSU != Kind.Storm)
					{
						return;
					}
					Vector2 vector3 = strikeRange;
					// not recovered: Unmanaged memory load: [this @ X0 (Weather)+44]
					bool flag14 = vector3 == (Vector2)(object)0;
					double num7 = 0.0;
					if (!flag14)
					{
						num3 = _0024qNDMlH - (float)strikeRange;
						// not recovered: Unmanaged memory load: [this @ X0 (Weather)+44]
						object obj14 = 0 - strikeRange;
						double num8 = (double)num3 / (double)obj14;
						bool flag15 = num8 < 0.0;
						num7 = 0.0;
						if (!flag15)
						{
							bool flag16 = !(num8 > 1.0);
							num7 = num8;
							if (!flag16)
							{
								num7 = 1.0;
							}
						}
					}
					Vector3[] array5 = _0024BJsFyT;
					int num9 = (_0024uiSQPF = 1 - _0024uiSQPF);
					if (_0024BJsFyT == null)
					{
						break;
					}
					bool flag17 = num9 < array5.Length;
					object obj15 = !flag17;
					if (obj15 == null)
					{
						float num10 = (float)_0024Eezaix;
						object obj16 = num9 * 12;
						object obj17 = (object)_0024BJsFyT + obj16;
						_ = _0024Eezaix;
						// not recovered: Unmanaged memory load: [this @ X0 (Weather)+9C]
						_ = 0;
						AudioClip[] array6 = thunder;
						if (thunder == null)
						{
							break;
						}
						int num11 = UnityEngine.Random.Range(0, array6.Length);
						bool flag18 = num11 != _0024QEvtyq;
						num6 = num11;
						if (!flag18)
						{
							num10 = UnityEngine.Random.value;
							float num12 = num10;
							// not recovered: Unmanaged memory load: [A1D90C]
							bool flag19 = !(num12 < 0f);
							num6 = num11;
							if (!flag19)
							{
								AudioClip[] array7 = thunder;
								bool flag20 = thunder == null;
								num6 = num11;
								if (flag20)
								{
									break;
								}
								object obj18 = num11 + 1;
								object obj19 = obj18 / array7.Length;
								object obj20 = obj19 * array7.Length;
								num6 = obj18 - obj20;
							}
						}
						AudioSource[] array8 = _0024QBFxxl;
						_0024QEvtyq = num6;
						if (_0024QBFxxl == null)
						{
							break;
						}
						bool flag21 = _0024uiSQPF < array8.Length;
						object obj21 = !flag21;
						if (obj21 == null)
						{
							object obj22 = _0024QBFxxl + _0024uiSQPF;
							// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
							Transform transform3 = ((Component)0).transform;
							bool flag22 = (object)main == null;
							num = 0;
							if (flag22)
							{
								break;
							}
							Transform transform4 = main.transform;
							bool flag23 = (object)transform4 == null;
							num = 0;
							if (flag23)
							{
								break;
							}
							Vector3 position2 = transform4.position;
							bool flag24 = (object)transform3 == null;
							num = 0;
							if (flag24)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [this @ X0 (Weather)+9C]
							obj2 = (nint)0 * (nint)1113325568;
							// not recovered: Unmanaged memory load: [this @ X0 (Weather)+98]
							obj6 = (nint)0 * (nint)1113325568;
							obj4 = _0024Eezaix * 1113325568;
							num3 += (float)obj2;
							Vector3 position3 = (Vector3)(num10 + obj4);
							transform3.position = position3;
							AudioClip[] array9 = thunder;
							bool flag25 = thunder == null;
							num = 0;
							if (flag25)
							{
								break;
							}
							bool flag26 = num6 < array9.Length;
							object obj23 = !flag26;
							if (obj23 == null)
							{
								object obj24 = thunder + num6;
								// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
								nint num13 = 0;
								// not recovered: Unmanaged memory load: [v665 @ X8_v20+20]
								((AudioSource)num13).clip = (AudioClip)0;
								double num15;
								double num16;
								if (num7 < 0.0)
								{
									Vector2 vector4 = thunderPitch;
									// not recovered: Unmanaged memory load: [this @ X0 (Weather)+54]
									object obj25 = vector4 - 0;
									double num14 = (double)obj25 * 0.0;
									// not recovered: Unmanaged memory load: [this @ X0 (Weather)+54]
									float pitch = 0f + (float)num14;
									// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
									((AudioSource)0).pitch = pitch;
									num15 = 0.0;
									num16 = num3;
								}
								else
								{
									Vector2 vector5 = thunderPitch;
									// not recovered: Unmanaged memory load: [this @ X0 (Weather)+54]
									object obj26 = vector5 - 0;
									double num17 = num7 - 1.0;
									bool flag27 = num17 < 0.0;
									bool flag28 = num17 == 0.0;
									object obj27 = num7 ^ 1.0;
									object obj28 = num7 ^ num17;
									object obj29 = obj27 & obj28;
									bool flag29 = (nint)obj29 < 0;
									bool flag30 = flag27 == flag29;
									object obj30 = !flag28;
									object obj31 = flag30 & obj30;
									object obj32 = ~obj31;
									num16 = ((obj32 != null) ? num7 : 1.0);
									double num18 = num16 * (double)obj26;
									// not recovered: Unmanaged memory load: [this @ X0 (Weather)+54]
									float pitch2 = 0f + (float)num18;
									// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
									((AudioSource)0).pitch = pitch2;
									bool flag31 = !(num7 > 1.0);
									num15 = num7;
									if (!flag31)
									{
										num15 = 1.0;
									}
								}
								double num19 = num15;
								// not recovered: Unmanaged memory load: [A1DED8]
								double num20 = num19 * 0.0;
								double num21 = num20 + 1.0;
								float num22 = thunderVolume * (float)num21;
								// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
								((AudioSource)0).volume = num22;
								AudioLowPassFilter[] array10 = _0024oHmIev;
								bool flag32 = _0024oHmIev == null;
								num3 = (float)num16;
								num = 0;
								if (flag32)
								{
									break;
								}
								bool flag33 = _0024uiSQPF < array10.Length;
								object obj33 = !flag33;
								if (obj33 == null)
								{
									object obj34 = _0024oHmIev + _0024uiSQPF;
									// not recovered: Unmanaged memory load: [v421 @ X8_v23+20]
									bool flag34 = (nint)0 == 0;
									num3 = (float)num16;
									num = 0;
									if (flag34)
									{
										break;
									}
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									float num23 = num22 - 1f;
									bool flag35 = num23 < 0f;
									bool flag36 = num23 == 0f;
									object obj35 = (double)num22 ^ 1.0;
									object obj36 = num22 ^ num23;
									object obj37 = obj35 & obj36;
									bool flag37 = (nint)obj37 < 0;
									bool flag38 = flag35 == flag37;
									object obj38 = !flag36;
									object obj39 = flag38 & obj38;
									object obj40 = ~obj39;
									if (obj40 == null)
									{
										num22 = 1f;
									}
									float num24 = num22;
									// not recovered: Unmanaged memory load: [A1DB2C]
									float num25 = num24 * 0f;
									float num26 = num25;
									// not recovered: Unmanaged memory load: [A1DE78]
									float cutoffFrequency = num26 + 0f;
									// not recovered: Unmanaged memory load: [v421 @ X8_v23+20]
									((AudioLowPassFilter)0).cutoffFrequency = cutoffFrequency;
									// not recovered: Unmanaged memory load: [v418 @ X8_v17+20]
									((AudioSource)0).Play();
									return;
								}
							}
						}
					}
				}
				throw new IndexOutOfRangeException();
				IL_0451:
				array = _0024QBFxxl;
				num6 = num4 + 1;
				bool flag39 = _0024QBFxxl == null;
				obj41 = !flag39;
				num3 = num2;
				obj2 = obj;
				obj4 = obj3;
				num4 = num6;
				num5 = num;
			}
			while (obj41 != null);
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001250")]
	[Address(RVA = "0x1A5B828", Offset = "0x1A57828", Length = "0x194")]
	public Weather()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4EF8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD8450]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [A1D370]
		treelineMap = 0;
		suburbsMap = 5;
		// not recovered: Unmanaged memory load: [A1E120]
		strikeWait = (Vector2)0;
		// not recovered: Unmanaged memory load: [A1C9F8]
		treelineRain = 0f;
		suburbsStorm = 0.3f;
		thunderVolume = 1f;
		// not recovered: Unmanaged memory load: [A1D4C8]
		thunderPitch = (Vector2)0;
		boltDistance = 150f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj5 = this + 112;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj7 = 0;
		_0024LBQNJc = -1;
		_0024YfiOsU = -9f;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v83 @ X8_v14+98]
		object obj9 = 0;
		_0024bjMRHI = -1f;
		// not recovered: Unmanaged memory load: [v84 @ X8_v15+18]
		_0024Eezaix = (Vector3)0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v15+20]
		_ = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 168;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj12 = this + 176;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj14 = this + 184;
		object obj15 = default;
		obj14 = obj15;
		// not recovered: Method not found @1833880
		_0024QEvtyq = -1;
		base._002Ector();
	}
}
