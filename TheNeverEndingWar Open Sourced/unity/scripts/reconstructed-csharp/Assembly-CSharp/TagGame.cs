using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

[Token(Token = "0x20000FD")]
public class TagGame : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000873")]
	private static TagGame _0024NTliDE;

	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x20")]
	public PlayerNetwork network;

	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x28")]
	public RoomManager rooms;

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x30")]
	public Material lavaMaterial;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip taggedClip;

	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip gameOverClip;

	[Range(0f, 2f)]
	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0x48")]
	public float taggedVolume;

	[Range(0f, 2f)]
	[Token(Token = "0x400087A")]
	[FieldOffset(Offset = "0x4C")]
	public float gameOverVolume;

	[Token(Token = "0x400087B")]
	[FieldOffset(Offset = "0x50")]
	public int minPlayers;

	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0x54")]
	public float tagReach;

	[Token(Token = "0x400087D")]
	[FieldOffset(Offset = "0x58")]
	public float restartDelay;

	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0x5C")]
	public float stateInterval;

	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0x60")]
	public int furSlot;

	[Token(Token = "0x4000880")]
	[FieldOffset(Offset = "0x64")]
	public float lavaSpeedBoost;

	[Token(Token = "0x4000881")]
	private const byte _0024LUBddn = 4;

	[Token(Token = "0x4000882")]
	private const byte _0024iTjzIV = 5;

	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0x68")]
	private readonly HashSet<string> _0024RlHEAn;

	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0x70")]
	private readonly HashSet<string> _0024UGLySj;

	[Token(Token = "0x4000885")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<string> _0024nuwynd;

	[Token(Token = "0x4000886")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<Renderer, Material[]> _0024vAKMLI;

	[Token(Token = "0x4000887")]
	[FieldOffset(Offset = "0x88")]
	private readonly byte[] _0024YSeaJC;

	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0x90")]
	private ushort _0024nCjiJC;

	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024MZudVf;

	[Token(Token = "0x400088A")]
	[FieldOffset(Offset = "0x94")]
	private float _0024kDMGGA;

	[Token(Token = "0x400088B")]
	[FieldOffset(Offset = "0x98")]
	private float _0024TslJIh;

	[Token(Token = "0x400088C")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024DUzifI;

	[Token(Token = "0x400088D")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024lIUqHg;

	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0xA8")]
	private AudioSource _0024pGVUht;

	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0xB0")]
	private AudioSource _0024QQePkO;

	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0xB8")]
	private GorillaBodyRig _0024wTzIsp;

	[Token(Token = "0x4000891")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024BaiIGt;

	[Token(Token = "0x4000892")]
	[FieldOffset(Offset = "0xC4")]
	private float _0024PmKiOe;

	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0xC8")]
	private bool _0024CnNWGc;

	[Token(Token = "0x170000F2")]
	public static TagGame _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x1AE5BC0", Offset = "0x1AE1BC0", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9DA0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (TagGame)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x1AE5C08", Offset = "0x1AE1C08", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD9DA0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000F3")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x1AE5C60", Offset = "0x1AE1C60", Length = "0x10")]
		get
		{
			bool flag = _0024nCjiJC == 0;
			return !flag;
		}
	}

	[Token(Token = "0x170000F4")]
	public bool _0024RNniif
	{
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0x1AE5C70", Offset = "0x1AE1C70", Length = "0x8")]
		get
		{
			return _0024MZudVf;
		}
	}

	[Token(Token = "0x170000F5")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0x1AE5C78", Offset = "0x1AE1C78", Length = "0xB0")]
		get
		{
			if ((bool)network)
			{
				if ((object)network != null)
				{
					string text = network._0024RNniif;
					if (text == null)
					{
						goto IL_00b4;
					}
					if (_0024RlHEAn != null)
					{
						return ((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains((System.__Canon)(object)text);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_00b4;
			IL_00b4:
			return false;
		}
	}

	[Token(Token = "0x170000F6")]
	public unsafe int _0024RDPaOs
	{
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x1AE5D28", Offset = "0x1AE1D28", Length = "0x168")]
		get
		{
			bool flag = _0024UGLySj == null;
			int num = 66646016;
			HashSet<System.__Canon>.Enumerator enumerator2 = default;
			object obj5 = default;
			object obj6 = default;
			NullReferenceException ex = default;
			NullReferenceException ex2;
			nint num2 = default;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CDA7C0]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD7D98]
				object obj2 = 0;
				HashSet<System.__Canon>.Enumerator enumerator = ((HashSet<System.__Canon>)(object)_0024UGLySj).GetEnumerator();
				num = 0;
				while (true)
				{
					num2 = (nint)obj;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					if (_0024RlHEAn != null)
					{
						bool flag2 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains((System.__Canon)null);
						object obj3 = !flag2;
						object obj4 = 1 & obj3;
						num += obj4;
						continue;
					}
					goto IL_0100;
				}
				// not recovered: Method not found @2771C34
				obj5 = 0;
				obj6 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num2 = unchecked((nint)null);
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00d3;
			}
			goto IL_0129;
			IL_0129:
			ex2 = new NullReferenceException();
			goto IL_0137;
			IL_0137:
			// not recovered: Method not found @186C100
			object obj7;
			OutOfMemoryException ex3;
			if (num2 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj5 = 1;
				obj7 = obj6;
			}
			else
			{
				bool flag3 = num2 != 1;
				OutOfMemoryException ex4 = default;
				ex3 = ex4;
				if (flag3)
				{
					goto IL_0299;
				}
				// not recovered: Method not found @3AE3D70
				object obj8 = default;
				obj7 = obj8;
				// not recovered: Method not found @3AE3D80
				obj6 = obj8;
			}
			// not recovered: Method not found @2771C34
			bool flag4 = obj7 == null;
			num2 = unchecked((nint)null);
			ex2 = ex;
			if (flag4)
			{
				goto IL_00d3;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			num2 = unchecked((nint)null);
			ex3 = ex5;
			goto IL_0299;
			IL_00d3:
			bool flag5 = obj5 == null;
			object obj9 = !flag5;
			if (obj9 == null)
			{
				return num;
			}
			goto IL_0137;
			IL_0299:
			// not recovered: Method not found @15D4FDC
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			int result = default;
			return result;
			IL_0100:
			NullReferenceException ex6 = new NullReferenceException();
			obj5 = 0;
			obj6 = 0;
			ex = (NullReferenceException)(&enumerator2);
			goto IL_0129;
		}
	}

	[Token(Token = "0x60006F2")]
	[Address(RVA = "0x1AE5E90", Offset = "0x1AE1E90", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD9DA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x1AE5EE8", Offset = "0x1AE1EE8", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA7C8]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x1AE5F68", Offset = "0x1AE1F68", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA7C8]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x60006F5")]
	[Address(RVA = "0x1AE5FE8", Offset = "0x1AE1FE8", Length = "0x34")]
	private void _0024bBgLHe()
	{
		_0024nCjiJC = 0;
		_0024MZudVf = false;
		_0024TslJIh = 0f;
		// not recovered: Method not found @29106C8
		_0024NwBwqz();
	}

	[Token(Token = "0x60006F6")]
	[Address(RVA = "0x1AE6504", Offset = "0x1AE2504", Length = "0x2BC")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v122 @ X0_v51+98]
			object obj5 = 0;
			obj = obj5;
			// not recovered: Method not found @1833880
		}
		object obj6 = this + 40;
		bool flag3 = (UnityEngine.Object)obj6;
		bool flag4 = !flag3;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v134 @ X8_v14+98]
			object obj10 = 0;
			obj6 = obj10;
			// not recovered: Method not found @1833880
		}
		bool flag5 = (UnityEngine.Object)obj;
		bool flag6 = !flag5;
		object obj11 = 0;
		if (!flag6)
		{
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v138 @ X8_v8+28]
			obj11 = 0;
		}
		object obj13 = this + 184;
		obj13 = obj11;
		// not recovered: Method not found @1833880
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj14 = 0;
		// not recovered: Method not found @1E8AC94
		object obj15 = this + 168;
		object obj16 = default;
		obj15 = obj16;
		// not recovered: Method not found @1833880
		((AudioSource)obj15).spatialBlend = 0f;
		((AudioSource)obj15).playOnAwake = false;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CDA7D0]
		object obj18 = 0;
		((AudioSource)obj15).ignoreListenerVolume = true;
		GameObject gameObject2 = new GameObject((string)obj18);
		Transform transform = gameObject2.transform;
		Transform parent = base.transform;
		transform.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj19 = this + 176;
		object obj20 = default;
		obj19 = obj20;
		// not recovered: Method not found @1833880
		((AudioSource)obj19).spatialBlend = 1f;
		((AudioSource)obj19).minDistance = 2f;
		((AudioSource)obj19).maxDistance = 30f;
		((AudioSource)obj19).playOnAwake = false;
	}

	[Token(Token = "0x60006F7")]
	[Address(RVA = "0x1AE67C0", Offset = "0x1AE27C0", Length = "0x49C")]
	private unsafe void Update()
	{
		if (!network || !rooms)
		{
			return;
		}
		bool flag = (object)network == null;
		System.__Canon _Canon = null;
		string text;
		System.__Canon _Canon2;
		object obj;
		object obj2 = default;
		bool flag12 = default;
		if (!flag)
		{
			text = network._0024RNniif;
			bool flag2 = _0024UGLySj == null;
			_Canon = null;
			if (!flag2)
			{
				// not recovered: Method not found @29106C8
				bool flag3 = text == null;
				_Canon2 = null;
				if (flag3)
				{
					goto IL_07aa;
				}
				bool flag4 = (object)rooms == null;
				_Canon = null;
				if (!flag4)
				{
					bool flag5 = rooms._0024WGppCI;
					bool flag6 = !flag5;
					_Canon2 = null;
					if (flag6)
					{
						goto IL_07aa;
					}
					bool flag7 = _0024UGLySj == null;
					_Canon = null;
					if (!flag7)
					{
						// not recovered: Unmanaged memory load: [3CD7D38]
						obj = 0;
						obj2 = obj;
						bool flag8 = ((HashSet<System.__Canon>)(object)_0024UGLySj).Add((System.__Canon)(object)text);
						bool flag9 = (object)network == null;
						_Canon = (System.__Canon)(object)text;
						if (!flag9)
						{
							IEnumerable<string> enumerable = network._0024RDPaOs;
							bool flag10 = enumerable == null;
							_Canon = null;
							if (!flag10)
							{
								nint num = (nint)enumerable;
								// not recovered: Unmanaged memory load: [3CD82A0]
								object obj3 = 0;
								// not recovered: Unmanaged memory load: [v502 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
								object obj4 = 0;
								// not recovered: Unmanaged memory load: [v502 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
								if ((nint)0 == 0)
								{
									goto IL_02bc;
								}
								// not recovered: Unmanaged memory load: [v502 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
								object obj5 = (nint)0 + (nint)8;
								bool flag11 = flag12;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v549 @ X10_v38-8]
									object obj6 = 0 - obj3;
									// not recovered: Unmanaged memory load: [v549 @ X10_v38-8]
									if (0 == (nint)obj3)
									{
										break;
									}
									obj4--;
									obj6 = obj4 - 1;
									bool flag13 = obj6 == null;
									obj3 = obj5 + 16;
									flag12 = (nint)obj4 != 1;
									flag11 = flag12;
									obj5 = obj3;
									if (flag12)
									{
										continue;
									}
									goto IL_02bc;
								}
								object obj7 = num + obj5;
								object obj8 = obj7 + 304;
								flag12 = flag11;
								obj3 = obj5;
								goto IL_0acd;
							}
						}
					}
				}
			}
		}
		goto IL_0a46;
		IL_0a6a:
		// not recovered: Method not found @186C100
		NullReferenceException ex2 = default;
		NullReferenceException ex = ex2;
		goto IL_0c2e;
		IL_0c2e:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0a54:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		object obj9 = obj2;
		goto IL_0a6a;
		IL_0a46:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0a54;
		IL_0c51:
		OutOfMemoryException ex5;
		bool flag14 = ex5 == null;
		object obj10 = !flag14;
		object obj12 = default;
		object obj11 = (object)(&obj12);
		if (obj10 != null)
		{
			goto IL_0a54;
		}
		object obj13;
		bool flag15 = obj13 == null;
		object obj14 = !flag15;
		obj11 = (object)(&obj12);
		_Canon2 = _Canon;
		obj11 = (object)(&obj12);
		obj9 = obj2;
		ex3 = ex5;
		if (obj14 == null)
		{
			goto IL_07aa;
		}
		goto IL_0a6a;
		IL_07aa:
		HashSet<string> hashSet = _0024UGLySj;
		bool flag16 = _0024UGLySj == null;
		_Canon = _Canon2;
		if (!flag16)
		{
			if (hashSet._count < minPlayers)
			{
				HashSet<string> hashSet2 = _0024RlHEAn;
				if (_0024nCjiJC != 0)
				{
					_0024nCjiJC = 0;
					_0024MZudVf = false;
					bool flag17 = _0024RlHEAn == null;
					object obj15 = !flag17;
					if (obj15 == null)
					{
						_Canon = _Canon2;
						goto IL_0a46;
					}
				}
				else
				{
					bool flag18 = _0024RlHEAn == null;
					_Canon = _Canon2;
					if (flag18)
					{
						goto IL_0a46;
					}
					if (hashSet2._count < 1)
					{
						return;
					}
					_0024nCjiJC = 0;
					_0024MZudVf = false;
				}
				// not recovered: Method not found @29106C8
			}
			else
			{
				if (_0024PsOZsG(text))
				{
					_0024eMLoWk();
				}
				if (_0024nCjiJC != 0)
				{
					bool flag19 = (byte)(~(_0024MZudVf ? 1u : 0u)) != 0;
					object obj16 = !flag19;
					if (obj16 == null)
					{
						bool flag20 = _0024RlHEAn == null;
						_Canon = (System.__Canon)(object)text;
						if (flag20)
						{
							goto IL_0a46;
						}
						if (((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains((System.__Canon)(object)text))
						{
							float time = Time.time;
							if (!(time < _0024DUzifI))
							{
								_0024Hwflxy(text);
							}
						}
					}
				}
				float time2 = Time.time;
				if (time2 < _0024lIUqHg)
				{
					return;
				}
				float time3 = Time.time;
				float num2 = time3 + 1f;
				_0024lIUqHg = num2;
			}
			_0024NwBwqz();
			return;
		}
		goto IL_0a46;
		IL_02bc:
		// not recovered: Method not found @186D9C8
		obj2 = 0;
		goto IL_0acd;
		IL_0acd:
		// not recovered: Unmanaged memory load: [v578 @ X0_v45+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v578 @ X0_v45] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD82A8]
		object obj18 = 0;
		object obj19 = default;
		System.__Canon _Canon3 = default;
		object obj34 = default;
		object obj40 = default;
		while (true)
		{
			object obj3;
			if (obj19 != null)
			{
				object obj20 = obj19;
				// not recovered: Unmanaged memory load: [v625 @ X8_v39+126]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v625 @ X8_v39+126]
				if ((nint)0 == 0)
				{
					goto IL_03d4;
				}
				// not recovered: Unmanaged memory load: [v625 @ X8_v39+90]
				object obj22 = (nint)0 + (nint)8;
				bool flag21 = flag12;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v706 @ X10_v33-8]
					object obj6 = 0 - obj17;
					// not recovered: Unmanaged memory load: [v706 @ X10_v33-8]
					if (0 == (nint)obj17)
					{
						break;
					}
					obj21--;
					obj6 = obj21 - 1;
					bool flag13 = obj6 == null;
					obj3 = obj22 + 16;
					flag12 = (nint)obj21 != 1;
					flag21 = flag12;
					obj22 = obj3;
					if (flag12)
					{
						continue;
					}
					goto IL_03d4;
				}
				object obj23 = obj20 + obj22;
				object obj24 = obj23 + 304;
				flag12 = flag21;
				obj3 = obj22;
				goto IL_0b4d;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0587;
			IL_0651:
			object obj25 = (object)(&obj12);
			object obj26 = obj25;
			if (obj25 == null)
			{
				goto IL_0c51;
			}
			object obj27 = obj26;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj28 = 0;
			// not recovered: Unmanaged memory load: [v779 @ X8_v31+126]
			object obj29 = 0;
			// not recovered: Unmanaged memory load: [v779 @ X8_v31+126]
			if ((nint)0 == 0)
			{
				goto IL_0722;
			}
			// not recovered: Unmanaged memory load: [v779 @ X8_v31+90]
			object obj30 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v899 @ X10_v19-8]
				if (0 == (nint)obj28)
				{
					break;
				}
				obj29--;
				obj30 += 16;
				if ((nint)obj29 != 1)
				{
					continue;
				}
				goto IL_0722;
			}
			object obj31 = obj27 + obj30;
			object obj32 = obj31 + 304;
			goto IL_0ca5;
			IL_0509:
			// not recovered: Method not found @186D9C8
			obj2 = 0;
			goto IL_0be0;
			IL_0be0:
			// not recovered: Indirect call: [v913 @ X0_v72] (should have been resolved before IL gen)
			bool flag22 = _0024UGLySj == null;
			_Canon = _Canon3;
			if (!flag22)
			{
				obj2 = obj;
				bool flag23 = ((HashSet<System.__Canon>)(object)_0024UGLySj).Add(_Canon3);
				_Canon = _Canon3;
				continue;
			}
			goto IL_0595;
			IL_0ca5:
			// not recovered: Unmanaged memory load: [v922 @ X0_v52+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v922 @ X0_v52] (should have been resolved before IL gen)
			goto IL_0c51;
			IL_03d4:
			// not recovered: Method not found @186D9C8
			obj2 = 0;
			goto IL_0b4d;
			IL_0b4d:
			// not recovered: Unmanaged memory load: [v733 @ X0_v69+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v733 @ X0_v69] (should have been resolved before IL gen)
			object obj33 = obj34 & 1;
			bool flag24 = obj33 == null;
			ex5 = null;
			obj13 = 0;
			if (flag24)
			{
				goto IL_0651;
			}
			if (obj19 == null)
			{
				goto IL_0587;
			}
			object obj35 = obj19;
			// not recovered: Unmanaged memory load: [v774 @ X8_v42+126]
			object obj36 = 0;
			// not recovered: Unmanaged memory load: [v774 @ X8_v42+126]
			if ((nint)0 == 0)
			{
				goto IL_0509;
			}
			// not recovered: Unmanaged memory load: [v774 @ X8_v42+90]
			object obj37 = (nint)0 + (nint)8;
			bool flag25 = flag12;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v878 @ X10_v28-8]
				object obj6 = 0 - obj18;
				// not recovered: Unmanaged memory load: [v878 @ X10_v28-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj36--;
				obj6 = obj36 - 1;
				bool flag13 = obj6 == null;
				obj3 = obj37 + 16;
				flag12 = (nint)obj36 != 1;
				flag25 = flag12;
				obj37 = obj3;
				if (flag12)
				{
					continue;
				}
				goto IL_0509;
			}
			object obj38 = obj35 + obj37;
			object obj39 = obj38 + 304;
			flag12 = flag25;
			obj3 = obj37;
			goto IL_0be0;
			IL_0722:
			// not recovered: Method not found @186D9C8
			obj2 = 0;
			goto IL_0ca5;
			IL_0587:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0595;
			IL_0595:
			NullReferenceException ex8 = new NullReferenceException();
			if ((nint)_Canon == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex5 = null;
				obj13 = 1;
			}
			else
			{
				bool flag26 = (nint)_Canon != 1;
				obj11 = (object)(&obj12);
				obj9 = obj2;
				ex = ex8;
				if (flag26)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex5 = (OutOfMemoryException)obj40;
				obj13 = 0;
			}
			goto IL_0651;
		}
		goto IL_0c2e;
	}

	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x1AE7700", Offset = "0x1AE3700", Length = "0x114")]
	private void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024BaiIGt < 0f)
		{
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+94]
			_0024BaiIGt = 0f;
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+90]
			_0024PmKiOe = 0f;
		}
		bool flag = _0024nCjiJC != 0 && ~(_0024MZudVf ? 1u : 0u) != 0 && _0024rBVOZE;
		if (_0024CnNWGc != flag)
		{
			_0024CnNWGc = flag;
			bool flag2 = !flag;
			double num = 1.0;
			if (!flag2)
			{
				num = lavaSpeedBoost;
			}
			double num2 = num * (double)_0024BaiIGt;
			double num3 = num * (double)_0024PmKiOe;
		}
	}

	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x1AE6C5C", Offset = "0x1AE2C5C", Length = "0x148")]
	private unsafe bool _0024PsOZsG(string _1)
	{
		string text = default;
		bool flag = text == null;
		string text2 = text;
		if (flag)
		{
			goto IL_00f4;
		}
		nint num;
		nint num2 = default;
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (_0024UGLySj != null)
		{
			HashSet<System.__Canon>.Enumerator enumerator = ((HashSet<System.__Canon>)(object)_0024UGLySj).GetEnumerator();
			bool flag2;
			HashSet<System.__Canon>.Enumerator enumerator2 = default;
			bool flag4;
			do
			{
				flag2 = enumerator2.MoveNext();
				bool flag3 = !flag2;
				num = num2;
				if (flag3)
				{
					break;
				}
				int num3 = string.CompareOrdinal(null, text);
				int num4 = (int)(num3 & 0x80000000L);
				flag4 = num4 == 0;
				num = unchecked((nint)null);
				num2 = unchecked((nint)null);
			}
			while (flag4);
			text2 = (string)((flag2 ? 1 : 0) ^ 1);
			// not recovered: Method not found @2771C34
			obj = 0;
			obj2 = 0;
			ex = (NullReferenceException)(&enumerator2);
			text = null;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00c4;
		}
		ex2 = new NullReferenceException();
		goto IL_0116;
		IL_00f4:
		return (byte)(text2 & 1) != 0;
		IL_00c4:
		bool flag5 = obj == null;
		object obj3 = !flag5;
		num2 = num;
		if (obj3 == null)
		{
			goto IL_00f4;
		}
		goto IL_0116;
		IL_0296:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0116:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj2;
		}
		else
		{
			bool flag6 = (nint)text != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag6)
			{
				goto IL_0296;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj2 = obj5;
		}
		// not recovered: Method not found @2771C34
		bool flag7 = obj4 == null;
		object obj6 = !flag7;
		if (obj6 == null)
		{
			num = num2;
			text = null;
			ex2 = ex;
			text2 = (string)1;
			goto IL_00c4;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text = null;
		ex3 = ex5;
		goto IL_0296;
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x1AE6DA4", Offset = "0x1AE2DA4", Length = "0x410")]
	private unsafe void _0024eMLoWk()
	{
		List<string> list = _0024nuwynd;
		bool flag = _0024nuwynd == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		HashSet<System.__Canon>.Enumerator enumerator2 = (HashSet<System.__Canon>.Enumerator)0;
		object obj4 = default;
		System.__Canon _Canon;
		int num2;
		object obj5 = default;
		NullReferenceException ex2 = default;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon3;
		System.__Canon _Canon4;
		NullReferenceException ex;
		HashSet<System.__Canon>.Enumerator enumerator5;
		NullReferenceException ex3;
		nint num = default;
		if (!flag)
		{
			int size = list._size;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				num = unchecked((nint)null);
			}
			bool flag2 = _0024RlHEAn == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (HashSet<System.__Canon>.Enumerator)0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CDA7C0]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD7D98]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CD7D40]
				obj4 = 0;
				HashSet<System.__Canon>.Enumerator enumerator3 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).GetEnumerator();
				ex = (NullReferenceException)(&enumerator2);
				HashSet<System.__Canon>.Enumerator enumerator4 = default;
				while (true)
				{
					_Canon = (System.__Canon)obj;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					bool flag3 = _0024UGLySj == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num2 = 0;
					enumerator2 = enumerator4;
					obj5 = 0;
					enumerator5 = enumerator4;
					ex2 = (NullReferenceException)(&enumerator2);
					if (flag3)
					{
						goto IL_0785;
					}
					size = (int)obj2;
					bool flag4 = ((HashSet<System.__Canon>)(object)_0024UGLySj).Contains(_Canon2);
					bool flag5 = !flag4;
					object obj6 = !flag5;
					if (obj6 != null)
					{
						continue;
					}
					List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024nuwynd;
					bool flag6 = _0024nuwynd == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num2 = 0;
					enumerator2 = enumerator4;
					obj5 = 0;
					enumerator5 = enumerator4;
					ex2 = (NullReferenceException)(&enumerator2);
					_Canon = _Canon2;
					if (!flag6)
					{
						System.__Canon[] items = list2._items;
						ex = (NullReferenceException)obj3;
						int version2 = list2._version + 1;
						list2._version = version2;
						bool flag7 = list2._items == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						num2 = 0;
						enumerator2 = enumerator4;
						obj5 = 0;
						enumerator5 = enumerator4;
						ex2 = (NullReferenceException)(&enumerator2);
						_Canon = _Canon2;
						if (!flag7)
						{
							version2 = list2._size;
							bool flag8 = list2._size < items.Length;
							object obj7 = !flag8;
							if (obj7 == null)
							{
								int size2 = list2._size + 1;
								list2._size = size2;
								ex = (NullReferenceException)items.Length;
								bool flag9 = list2._size < items.Length;
								object obj8 = !flag9;
								enumerator = (List<System.__Canon>.Enumerator)0;
								_Canon3 = null;
								enumerator2 = enumerator4;
								obj5 = 0;
								enumerator5 = enumerator4;
								ex2 = (NullReferenceException)(&enumerator2);
								num = (nint)_Canon2;
								if (obj8 == null)
								{
									object obj9 = list2._items + list2._size;
									object obj10 = obj9 + 32;
									obj10 = _Canon2;
									// not recovered: Method not found @1833880
									continue;
								}
								goto IL_07b1;
							}
							object stackTrace = ((Exception)ex)._stackTrace;
							// not recovered: Unmanaged memory load: [v342 @ X8_v35 (System.Object)+58]
							size = 0;
							((List<System.__Canon>)(object)_0024nuwynd).AddWithResize(_Canon2);
							continue;
						}
					}
					goto IL_0793;
				}
				// not recovered: Method not found @2771C34
				enumerator = (List<System.__Canon>.Enumerator)0;
				_Canon4 = null;
				enumerator2 = enumerator4;
				obj5 = 0;
				enumerator5 = enumerator4;
				ex2 = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
				ex3 = (NullReferenceException)(&enumerator2);
				goto IL_0429;
			}
		}
		goto IL_07c7;
		IL_0793:
		NullReferenceException ex4 = new NullReferenceException();
		_Canon3 = (System.__Canon)num2;
		num = (nint)_Canon;
		goto IL_07b1;
		IL_0740:
		NullReferenceException ex5 = new NullReferenceException();
		HashSet<System.__Canon>.Enumerator enumerator6 = default;
		enumerator = (List<System.__Canon>.Enumerator)enumerator6;
		num2 = 0;
		obj5 = 0;
		enumerator5 = enumerator6;
		ex2 = (NullReferenceException)(&enumerator);
		_Canon = null;
		ex = (NullReferenceException)(&enumerator);
		goto IL_0785;
		IL_0785:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0793;
		IL_07c7:
		ex3 = new NullReferenceException();
		goto IL_07d5;
		IL_0429:
		bool flag10 = _Canon4 == null;
		object obj11 = !flag10;
		_Canon2 = _Canon4;
		if (obj11 == null)
		{
			bool flag11 = _0024nuwynd == null;
			_Canon2 = _Canon4;
			if (flag11)
			{
				goto IL_07c7;
			}
			List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)_0024nuwynd).GetEnumerator();
			object obj12 = 0;
			while (enumerator.MoveNext())
			{
				if (_0024RlHEAn != null)
				{
					int size = (int)obj4;
					bool flag12 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Remove(_Canon4);
					obj12 = 1;
					continue;
				}
				goto IL_0740;
			}
			// not recovered: Method not found @277284C
			enumerator = (List<System.__Canon>.Enumerator)enumerator6;
			_Canon2 = null;
			obj5 = 0;
			enumerator5 = enumerator6;
			ex2 = (NullReferenceException)(&enumerator);
			num = unchecked((nint)null);
			int version = 0;
			ex3 = (NullReferenceException)(&enumerator);
		}
		goto IL_07d5;
		IL_07b1:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		_Canon2 = _Canon3;
		goto IL_07c7;
		IL_07d5:
		// not recovered: Method not found @186C100
		object obj13;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon2 = (System.__Canon)1;
			obj13 = obj5;
		}
		else
		{
			if (num != 1)
			{
				goto IL_08cb;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj5 = obj14;
		}
		// not recovered: Method not found @2771C34
		bool flag13 = obj13 == null;
		_Canon4 = _Canon2;
		num = unchecked((nint)null);
		ex3 = ex2;
		if (flag13)
		{
			goto IL_0429;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		num = unchecked((nint)null);
		goto IL_08cb;
		IL_08cb:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x1AE7814", Offset = "0x1AE3814", Length = "0xF0")]
	private void _0024uEUcTe()
	{
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj = 0;
		_0024MZudVf = false;
		object obj2 = _0024nCjiJC + 1;
		ushort num = (ushort)(obj2 & 0xFFFF);
		object obj3 = obj2 & 0xFFFE;
		bool flag = obj3 == null;
		object obj4 = !flag;
		object obj5 = ~obj4;
		ushort num2 = (ushort)((obj5 != null) ? 1 : num);
		_0024nCjiJC = num2;
		HashSet<System.__Canon> _ = new HashSet<System.__Canon>((IEnumerable<System.__Canon>)_0024RlHEAn);
		// not recovered: Method not found @29106C8
		string item = _0024pkLkKA();
		bool flag2 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Add((System.__Canon)(object)item);
		_0024iPkHFH((HashSet<string>)(object)_, _2: false);
		_0024urfHKz();
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x1AE7904", Offset = "0x1AE3904", Length = "0xA8")]
	private string _0024pkLkKA()
	{
		List<string> list = _0024nuwynd;
		if (_0024nuwynd != null)
		{
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
			}
			if (_0024nuwynd != null)
			{
				((List<System.__Canon>)(object)_0024nuwynd).AddRange((IEnumerable<System.__Canon>)_0024UGLySj);
				List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024nuwynd;
				if (_0024nuwynd != null)
				{
					int index = UnityEngine.Random.Range(0, list2._size);
					return (string)(object)((List<System.__Canon>)(object)_0024nuwynd)[index];
				}
			}
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x60006FD")]
	[Address(RVA = "0x1AE71B4", Offset = "0x1AE31B4", Length = "0x54C")]
	private unsafe void _0024Hwflxy(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v82 @ X0_v3+DC]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		if (!(UnityEngine.Object)obj6)
		{
			return;
		}
		PlayerNetwork playerNetwork = network;
		bool flag = (object)network == null;
		UnityEngine.Object obj8 = null;
		UnityEngine.Object obj9 = (UnityEngine.Object)66646016;
		string text = null;
		bool flag4 = default;
		object obj10;
		if (!flag)
		{
			obj9 = (UnityEngine.Object)(object)playerNetwork._0024SPMkvf;
			bool flag2 = playerNetwork._0024SPMkvf == null;
			obj8 = null;
			text = null;
			if (!flag2)
			{
				nint num = (nint)obj9;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj10 = 0;
				// not recovered: Unmanaged memory load: [v391 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+126]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v391 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+126]
				if ((nint)0 == 0)
				{
					goto IL_019e;
				}
				// not recovered: Unmanaged memory load: [v391 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+90]
				object obj11 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v493 @ X10_v42-8]
					float num2 = 0f - (float)obj10;
					bool flag5 = num2 < 0f;
					// not recovered: Unmanaged memory load: [v493 @ X10_v42-8]
					if (0 == (nint)obj10)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v391 @ X8_v24 (Il2CppClass<UnityEngine.Object>)+126]
					obj5 = -1;
					num2 = (float)obj5 - 1f;
					flag5 = num2 < 0f;
					bool flag6 = num2 == 0f;
					obj10 = obj11 + 16;
					flag4 = (nint)obj5 != 1;
					flag3 = flag4;
					obj11 = obj10;
					if (flag4)
					{
						continue;
					}
					goto IL_019e;
				}
				obj5 = obj11;
				object obj12 = num + obj11;
				object obj13 = obj12 + 304;
				flag4 = flag3;
				obj10 = obj11;
				goto IL_0f58;
			}
		}
		goto IL_0e28;
		IL_0e36:
		OutOfMemoryException ex = new OutOfMemoryException();
		goto IL_0e44;
		IL_11ab:
		// not recovered: Unmanaged memory load: [v1015 @ X0_v28+8]
		text = (string)0;
		// not recovered: Indirect call: [v1015 @ X0_v28] (should have been resolved before IL gen)
		goto IL_115f;
		IL_0ce3:
		// not recovered: Method not found @186D9C8
		nint num3 = unchecked((nint)null);
		goto IL_11ab;
		IL_115f:
		OutOfMemoryException ex2 = default;
		bool flag7 = ex2 == null;
		object obj14 = !flag7;
		if (obj14 != null)
		{
			goto IL_0e36;
		}
		object obj15 = default;
		bool flag8 = obj15 == null;
		object obj16 = !flag8;
		ex = ex2;
		if (obj16 == null)
		{
			return;
		}
		goto IL_0e44;
		IL_0e28:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0e36;
		IL_0e44:
		// not recovered: Method not found @186C100
		string text2;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj15 = 1;
			text2 = (string)num3;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj17 = default;
			ex2 = (OutOfMemoryException)obj17;
			text2 = (string)num3;
		}
		goto IL_0c02;
		IL_0b74:
		throw new NullReferenceException();
		IL_019e:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_0f58;
		IL_0f58:
		// not recovered: Indirect call: [v520 @ X0_v34] (should have been resolved before IL gen)
		UnityEngine.Object obj18 = default;
		if ((object)obj18 == null)
		{
			goto IL_0b74;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj20 = 0;
		float num4 = tagReach;
		// not recovered: Unmanaged memory load: [A1D9F8]
		float num5 = num4 + 0f;
		// not recovered: Unmanaged memory load: [3CD7D98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj22 = 0;
		float num6 = num5 * num5;
		object obj24 = default;
		object obj23 = obj24;
		object obj26 = default;
		object obj25 = obj26;
		object obj28 = default;
		object obj27 = obj28;
		float num8 = default;
		float num7 = num8;
		object obj30 = default;
		object obj29 = obj30;
		object obj32 = default;
		object obj31 = obj32;
		float num10 = default;
		float num9 = num10;
		object obj33 = obj10;
		UnityEngine.Object obj34 = obj18;
		UnityEngine.Object obj38 = default;
		object obj54 = default;
		object obj56 = default;
		object obj41 = default;
		while (true)
		{
			nint num11 = (nint)obj34;
			// not recovered: Unmanaged memory load: [v647 @ X8_v34 (Il2CppClass<UnityEngine.Object>)+126]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v647 @ X8_v34 (Il2CppClass<UnityEngine.Object>)+126]
			if ((nint)0 == 0)
			{
				goto IL_034e;
			}
			// not recovered: Unmanaged memory load: [v647 @ X8_v34 (Il2CppClass<UnityEngine.Object>)+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag9 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v812 @ X10_v37-8]
				float num2 = 0f - (float)obj19;
				bool flag5 = num2 < 0f;
				// not recovered: Unmanaged memory load: [v812 @ X10_v37-8]
				if (0 == (nint)obj19)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v647 @ X8_v34 (Il2CppClass<UnityEngine.Object>)+126]
				obj5 = -1;
				num2 = (float)obj5 - 1f;
				flag5 = num2 < 0f;
				bool flag6 = num2 == 0f;
				obj33 = obj35 + 16;
				flag4 = (nint)obj5 != 1;
				flag9 = flag4;
				obj35 = obj33;
				if (flag4)
				{
					continue;
				}
				goto IL_034e;
			}
			obj5 = obj35;
			object obj36 = num11 + obj35;
			object obj37 = obj36 + 304;
			text2 = (string)num3;
			flag4 = flag9;
			obj33 = obj35;
			goto IL_0fd1;
			IL_10ce:
			// not recovered: Indirect call: [v1065 @ X0_v59] (should have been resolved before IL gen)
			bool flag10 = obj38;
			bool flag11 = !flag10;
			object obj39 = obj23;
			object obj40 = obj41;
			float num12 = num5;
			num3 = (nint)text2;
			object obj49;
			float num22;
			if (!flag11)
			{
				bool flag12 = (object)obj38 == null;
				obj9 = obj38;
				text = null;
				if (flag12)
				{
					goto IL_0d6e;
				}
				// not recovered: Unmanaged memory load: [v1069 @ X0_v61 (UnityEngine.Object)+B8]
				bool flag13 = (nint)0 == 0;
				obj39 = obj23;
				obj40 = obj41;
				num12 = num5;
				num3 = (nint)text2;
				if (!flag13)
				{
					bool flag14 = _0024RlHEAn == null;
					obj9 = obj38;
					text = null;
					if (flag14)
					{
						goto IL_0d7c;
					}
					num3 = (nint)obj21;
					HashSet<string> hashSet = _0024RlHEAn;
					// not recovered: Unmanaged memory load: [v1069 @ X0_v61 (UnityEngine.Object)+20]
					bool flag15 = ((HashSet<System.__Canon>)(object)hashSet).Contains((System.__Canon)0);
					bool flag16 = !flag15;
					object obj42 = !flag16;
					obj39 = obj23;
					obj40 = obj41;
					num12 = num5;
					if (obj42 == null)
					{
						// not recovered: Unmanaged memory load: [v1069 @ X0_v61 (UnityEngine.Object)+38]
						bool flag17 = (nint)0 == 0;
						text2 = (string)obj21;
						obj9 = obj38;
						// not recovered: Unmanaged memory load: [v1069 @ X0_v61 (UnityEngine.Object)+20]
						text = (string)0;
						if (!flag17)
						{
							// not recovered: Unmanaged memory load: [v1069 @ X0_v61 (UnityEngine.Object)+38]
							Vector3 position = ((Transform)0).position;
							bool flag18 = obj6 == null;
							text2 = (string)obj21;
							obj9 = obj38;
							text = null;
							if (!flag18)
							{
								// not recovered: Unmanaged memory load: [v86 @ X21_v4 (UnityEngine.Object)+30]
								bool flag19 = (nint)0 == 0;
								text2 = (string)obj21;
								obj9 = obj38;
								text = null;
								if (!flag19)
								{
									object obj43 = obj22;
									// not recovered: Unmanaged memory load: [v1145 @ X8_v48+98]
									object obj44 = 0;
									// not recovered: Unmanaged memory load: [v751 @ X8_v49+18]
									num10 = 0f;
									// not recovered: Unmanaged memory load: [v751 @ X8_v49+1C]
									obj32 = 0;
									// not recovered: Unmanaged memory load: [v751 @ X8_v49+20]
									obj30 = 0;
									// not recovered: Unmanaged memory load: [v86 @ X21_v4 (UnityEngine.Object)+30]
									Vector3 position2 = ((Transform)0).position;
									float num13 = num5 - num5;
									object obj45 = obj41 - obj41;
									obj26 = obj23 - obj23;
									float num14 = num13 * num13;
									object obj46 = obj45 * obj45;
									float num15 = num14 + (float)obj46;
									obj28 = obj26 * obj26;
									num8 = (float)obj28 + num15;
									bool flag20 = num8 < num6;
									obj24 = obj23;
									obj10 = obj33;
									obj9 = obj38;
									if (!flag20)
									{
										// not recovered: Unmanaged memory load: [v751 @ X8_v49+18]
										float num16 = 0f;
										// not recovered: Unmanaged memory load: [A1DC98]
										num8 = num16 * 0f;
										// not recovered: Unmanaged memory load: [v751 @ X8_v49+1C]
										nint num17 = 0;
										// not recovered: Unmanaged memory load: [A1DC98]
										obj28 = num17 * 0;
										// not recovered: Unmanaged memory load: [v751 @ X8_v49+20]
										nint num18 = 0;
										// not recovered: Unmanaged memory load: [A1DC98]
										obj26 = num18 * 0;
										num10 = num5 - num8;
										obj32 = obj41 - obj28;
										obj30 = obj23 - obj26;
										float num19 = num5 - num10;
										object obj47 = obj41 - obj32;
										obj24 = obj23 - obj30;
										float num20 = num19 * num19;
										object obj48 = obj47 * obj47;
										float num21 = num20 + (float)obj48;
										obj49 = obj24 * obj24;
										num22 = (float)obj49 + num21;
										bool flag21 = num22 < num6;
										obj10 = obj33;
										obj9 = obj38;
										if (!flag21)
										{
											// not recovered: Unmanaged memory load: [v86 @ X21_v4 (UnityEngine.Object)+38]
											bool flag22 = (nint)0 == 0;
											obj25 = obj26;
											obj27 = obj28;
											num7 = num8;
											obj29 = obj30;
											obj31 = obj32;
											num9 = num10;
											obj9 = obj38;
											text = null;
											if (flag22)
											{
												goto IL_0dd4;
											}
											// not recovered: Unmanaged memory load: [v86 @ X21_v4 (UnityEngine.Object)+38]
											Vector3 position3 = ((Transform)0).position;
											float num23 = num22 - num5;
											object obj50 = obj49 - obj41;
											obj26 = obj24 - obj23;
											float num24 = num23 * num23;
											object obj51 = obj50 * obj50;
											float num25 = num24 + (float)obj51;
											obj28 = obj26 * obj26;
											num8 = (float)obj28 + num25;
											bool flag23 = num8 < num6;
											obj10 = obj33;
											obj9 = obj38;
											if (!flag23)
											{
												float num26 = num22 - num10;
												object obj52 = obj49 - obj32;
												obj39 = obj24 - obj30;
												float num27 = num26 * num26;
												object obj53 = obj52 * obj52;
												float num28 = num27 + (float)obj53;
												obj40 = obj39 * obj39;
												num12 = (float)obj40 + num28;
												float num2 = num12 - num6;
												bool flag5 = num12 < num6;
												bool flag6 = num2 == 0f;
												obj25 = obj26;
												obj27 = obj28;
												num7 = num8;
												obj29 = obj30;
												obj31 = obj32;
												num9 = num10;
												obj24 = obj39;
												obj10 = obj33;
												obj9 = obj38;
												if (!flag5)
												{
													goto IL_0ae4;
												}
											}
										}
									}
									float time = Time.time;
									// not recovered: Unmanaged memory load: [A1DF3C]
									obj41 = 0;
									float num29 = time;
									// not recovered: Unmanaged memory load: [A1DF3C]
									num5 = num29 + 0f;
									_0024DUzifI = num5;
									// not recovered: Unmanaged memory load: [v192 @ X22_v7 (UnityEngine.Object)+20]
									text2 = (string)0;
									// not recovered: Unmanaged memory load: [v192 @ X22_v7 (UnityEngine.Object)+20]
									_0024EfkErx(_1, (string)0);
									obj54 = (object)(&obj8);
									ex2 = null;
									obj15 = 0;
									text = _1;
									break;
								}
								goto IL_0d8a;
							}
							goto IL_0d98;
						}
						goto IL_0da6;
					}
				}
			}
			goto IL_0ae4;
			IL_0d8a:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0d98;
			IL_0d98:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0da6;
			IL_034e:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_0fd1;
			IL_0fd1:
			// not recovered: Unmanaged memory load: [v863 @ X0_v43+8]
			text = (string)0;
			// not recovered: Indirect call: [v863 @ X0_v43] (should have been resolved before IL gen)
			object obj55 = obj56 & 1;
			bool flag24 = obj55 == null;
			obj54 = (object)(&obj8);
			obj8 = obj18;
			ex2 = null;
			obj15 = 0;
			obj24 = obj23;
			obj26 = obj25;
			obj28 = obj27;
			num8 = num7;
			obj30 = obj29;
			obj32 = obj31;
			num10 = num9;
			obj10 = obj33;
			obj9 = obj34;
			if (flag24)
			{
				break;
			}
			if ((object)obj18 != null)
			{
				nint num30 = (nint)obj18;
				// not recovered: Unmanaged memory load: [v924 @ X8_v43 (Il2CppClass<UnityEngine.Object>)+126]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v924 @ X8_v43 (Il2CppClass<UnityEngine.Object>)+126]
				if ((nint)0 == 0)
				{
					goto IL_04a9;
				}
				// not recovered: Unmanaged memory load: [v924 @ X8_v43 (Il2CppClass<UnityEngine.Object>)+90]
				object obj57 = (nint)0 + (nint)8;
				bool flag25 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1029 @ X10_v32-8]
					float num2 = 0f - (float)obj20;
					bool flag5 = num2 < 0f;
					// not recovered: Unmanaged memory load: [v1029 @ X10_v32-8]
					if (0 == (nint)obj20)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v924 @ X8_v43 (Il2CppClass<UnityEngine.Object>)+126]
					obj5 = -1;
					num2 = (float)obj5 - 1f;
					flag5 = num2 < 0f;
					bool flag6 = num2 == 0f;
					obj33 = obj57 + 16;
					flag4 = (nint)obj5 != 1;
					flag25 = flag4;
					obj57 = obj33;
					if (flag4)
					{
						continue;
					}
					goto IL_04a9;
				}
				obj5 = obj57;
				object obj58 = num30 + obj57;
				object obj59 = obj58 + 304;
				flag4 = flag25;
				obj33 = obj57;
				goto IL_10ce;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0d6e;
			IL_0da6:
			NullReferenceException ex7 = new NullReferenceException();
			obj24 = obj23;
			obj49 = obj41;
			num22 = num5;
			num3 = (nint)text2;
			goto IL_0dd4;
			IL_0dd4:
			NullReferenceException ex8 = new NullReferenceException();
			obj54 = (object)(&obj8);
			ex2 = null;
			obj15 = 0;
			obj41 = obj49;
			obj26 = obj25;
			obj28 = obj27;
			num8 = num7;
			num5 = num22;
			obj10 = obj33;
			goto IL_0e28;
			IL_0ae4:
			bool flag26 = (object)obj18 == null;
			object obj60 = !flag26;
			obj24 = obj39;
			obj26 = obj25;
			obj28 = obj27;
			num8 = num7;
			obj30 = obj29;
			obj32 = obj31;
			num10 = num9;
			obj10 = obj33;
			obj9 = obj18;
			obj23 = obj39;
			obj41 = obj40;
			num5 = num12;
			obj34 = obj18;
			if (obj60 != null)
			{
				continue;
			}
			goto IL_0b74;
			IL_0d7c:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0d8a;
			IL_0d6e:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0d7c;
			IL_04a9:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_10ce;
		}
		goto IL_0c02;
		IL_0c02:
		object obj61 = obj54;
		bool flag27 = obj54 == null;
		num3 = (nint)text2;
		if (flag27)
		{
			goto IL_115f;
		}
		object obj62 = obj61;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v868 @ X8_v20+126]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [v868 @ X8_v20+126]
		if ((nint)0 == 0)
		{
			goto IL_0ce3;
		}
		// not recovered: Unmanaged memory load: [v868 @ X8_v20+90]
		object obj63 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v940 @ X10_v13-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v868 @ X8_v20+126]
			obj5 = -1;
			obj10 = obj63 + 16;
			bool flag28 = (nint)obj5 != 1;
			obj63 = obj10;
			if (flag28)
			{
				continue;
			}
			goto IL_0ce3;
		}
		obj5 = obj63;
		object obj64 = obj62 + obj63;
		object obj65 = obj64 + 304;
		num3 = (nint)text2;
		obj10 = obj63;
		goto IL_11ab;
	}

	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x1AE8028", Offset = "0x1AE4028", Length = "0x68")]
	private static bool _0024mWSGed(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		object obj = _1 - _2;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		object obj8 = obj * obj;
		object obj9 = obj2 * obj2;
		object obj10 = obj8 + obj9;
		object obj11 = obj5 * obj5;
		object obj12 = obj11 + obj10;
		object obj13 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
		{
			object obj14 = _1 - _3;
			object obj16 = default;
			object obj15 = obj3 - obj16;
			float num = (float)obj6 - _4;
			object obj17 = obj14 * obj14;
			object obj18 = obj15 * obj15;
			object obj19 = obj17 + obj18;
			float num2 = num * num;
			float num3 = num2 + (float)obj19;
			float num4 = num3 - (float)obj13;
			return num4 < 0f;
		}
		return true;
	}

	[Token(Token = "0x60006FF")]
	[Address(RVA = "0x1AE8090", Offset = "0x1AE4090", Length = "0x244")]
	private unsafe void _0024EfkErx(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3F8FE7E]
		nint num = 0;
		string text2 = default;
		string text = default;
		if (_0024PsOZsG(text))
		{
			_0024pRxaBg(text, text2);
			return;
		}
		bool flag = _0024UGLySj == null;
		HashSet<System.__Canon>.Enumerator enumerator = (HashSet<System.__Canon>.Enumerator)0;
		string text3 = text;
		string text4 = text2;
		if (!flag)
		{
			HashSet<System.__Canon>.Enumerator enumerator2 = ((HashSet<System.__Canon>)(object)_0024UGLySj).GetEnumerator();
			string text5 = text2;
			string text6 = null;
			IntPtr intPtr = default;
			while (enumerator.MoveNext())
			{
				bool flag2 = text6 == null;
				text6 = (string)(nint)intPtr;
				if (!flag2)
				{
					int num2 = string.CompareOrdinal((string)(nint)intPtr, (string)(nint)intPtr);
					int num3 = (int)(num2 & 0x80000000L);
					bool flag3 = num3 == 0;
					text5 = null;
					if (!flag3)
					{
						text5 = null;
						text6 = (string)(nint)intPtr;
					}
				}
			}
			nint num4 = unchecked((nint)null);
			HashSet<System.__Canon>.Enumerator enumerator3 = default;
			enumerator = enumerator3;
			object obj = 0;
			OutOfMemoryException ex = (OutOfMemoryException)(&enumerator);
			OutOfMemoryException ex2 = (OutOfMemoryException)(&enumerator);
			object obj2 = 6;
			num = intPtr;
			text3 = text6;
			string text7 = text2;
			Array array = default;
			object obj14 = default;
			while (true)
			{
				string text8 = (string)(object)ex;
				object obj3 = obj;
				while (true)
				{
					// not recovered: Method not found @2771C34
					bool flag4 = obj3 == null;
					object obj4 = !flag4;
					intPtr = num4;
					text2 = text5;
					text = null;
					text4 = text7;
					if (obj4 == null)
					{
						bool flag5 = num4 == 0;
						object obj5 = !flag5;
						intPtr = num4;
						text2 = text5;
						text = null;
						OutOfMemoryException ex3 = (OutOfMemoryException)(&enumerator);
						num = num4;
						text4 = text7;
						if (obj5 == null)
						{
							if ((nint)obj2 != 6)
							{
								bool flag6 = obj2 == null;
								object obj6 = !flag6;
								if (obj6 != null)
								{
									return;
								}
							}
							if (text3 == null)
							{
								return;
							}
							Encoding uTF = Encoding.UTF8;
							bool flag7 = uTF == null;
							intPtr = num4;
							text2 = text5;
							text = null;
							num = num4;
							text4 = text7;
							if (flag7)
							{
								break;
							}
							num = (nint)uTF;
							// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+240]
							text8 = (string)0;
							// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+248]
							text2 = (string)0;
							// not recovered: Indirect call: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
							bool flag8 = array == null;
							intPtr = num4;
							text = text7;
							text4 = text7;
							if (flag8)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v156 @ X0_v10 (System.Array)+18]
							text8 = (string)0;
							num = (nint)_0024YSeaJC;
							// not recovered: Unmanaged memory load: [v156 @ X0_v10 (System.Array)+18]
							object obj7 = -64;
							bool flag9 = (nint)obj7 < 0;
							// not recovered: Unmanaged memory load: [v156 @ X0_v10 (System.Array)+18]
							object obj8 = (nint)0 ^ (nint)0x40;
							// not recovered: Unmanaged memory load: [v156 @ X0_v10 (System.Array)+18]
							object obj9 = 0 ^ obj7;
							object obj10 = obj8 & obj9;
							bool flag10 = (nint)obj10 < 0;
							bool flag11 = flag9 == flag10;
							object obj11 = !flag11;
							object obj12 = ~obj11;
							if (obj12 == null)
							{
								// not recovered: Unmanaged memory load: [v156 @ X0_v10 (System.Array)+18]
								text4 = (string)0;
							}
							else
							{
								text4 = (string)64;
							}
							bool flag12 = num == 0;
							intPtr = num4;
							text = text7;
							if (flag12)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+18]
							text8 = (string)0;
							// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+18]
							bool flag13 = (nint)0 == 0;
							intPtr = num4;
							text = text7;
							if (!flag13)
							{
								_ = 4;
								num = (nint)_0024YSeaJC;
								bool flag14 = _0024YSeaJC == null;
								intPtr = num4;
								text8 = (string)4;
								text = text7;
								if (flag14)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+18]
								text8 = (string)0;
								// not recovered: Unmanaged memory load: [v255 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+18]
								object obj13 = 0 & 0xFFFFFFFEL;
								bool flag15 = obj13 == null;
								intPtr = num4;
								text = text7;
								if (!flag15)
								{
									Buffer.BlockCopy(array, 0, _0024YSeaJC, 2, (int)text4);
									bool flag16 = (object)network == null;
									intPtr = num4;
									text2 = (string)(object)_0024YSeaJC;
									text = null;
									if (flag16)
									{
										break;
									}
									int _3 = (int)(text4 + 2);
									network._0024QVlDOa(text3, _0024YSeaJC, _3, _4: true);
									return;
								}
							}
							goto IL_0523;
						}
					}
					else
					{
						OutOfMemoryException ex3 = new OutOfMemoryException();
					}
					// not recovered: Method not found @186C100
					goto IL_0523;
					IL_0523:
					IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
					if ((nint)text == 2)
					{
						goto IL_0551;
					}
					if ((nint)text == 1)
					{
						// not recovered: Method not found @3AE3D70
						obj3 = obj14;
						// not recovered: Method not found @3AE3D80
						num4 = intPtr;
						obj = obj14;
						obj2 = 0;
						text5 = text2;
						text7 = text4;
						continue;
					}
					// not recovered: Method not found @15D4FDC
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				break;
				IL_0551:
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				num4 = 1;
				ex = (OutOfMemoryException)(object)text8;
				obj2 = 0;
				text5 = text2;
				num = 1;
				text7 = text4;
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000700")]
	[Address(RVA = "0x1AE82D4", Offset = "0x1AE42D4", Length = "0x164")]
	private void _0024pRxaBg(string _1, string _2)
	{
		bool flag = (byte)(~(_0024MZudVf ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null || !((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains((System.__Canon)(object)_1))
		{
			return;
		}
		bool flag2 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains((System.__Canon)(object)_2);
		bool flag3 = !flag2;
		object obj2 = !flag3;
		if (obj2 == null && ((HashSet<System.__Canon>)(object)_0024UGLySj).Contains((System.__Canon)(object)_2))
		{
			// not recovered: Unmanaged memory load: [3CD7DD0]
			object obj3 = 0;
			HashSet<System.__Canon> _3 = new HashSet<System.__Canon>((IEnumerable<System.__Canon>)_0024RlHEAn);
			bool flag4 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Add((System.__Canon)(object)_2);
			_0024iPkHFH((HashSet<string>)(object)_3, _2: false);
			int num = _0024RDPaOs;
			bool flag5 = num == 0;
			object obj4 = !flag5;
			if (obj4 == null)
			{
				_0024MZudVf = true;
				float time = Time.time;
				_0024kDMGGA = time;
				_0024iPkHFH(_0024RlHEAn, _2: true);
			}
			_0024urfHKz();
		}
	}

	[Token(Token = "0x6000701")]
	[Address(RVA = "0x1AE79AC", Offset = "0x1AE39AC", Length = "0x2D4")]
	private unsafe void _0024urfHKz()
	{
		float time = Time.time;
		byte[] array = _0024YSeaJC;
		float num = time + stateInterval;
		_0024TslJIh = num;
		bool flag = _0024YSeaJC == null;
		int num3 = default;
		nint num2 = num3;
		nint num5 = default;
		nint num4 = num5;
		HashSet<System.__Canon>.Enumerator enumerator = (HashSet<System.__Canon>.Enumerator)0;
		int num7;
		nint num16 = default;
		IndexOutOfRangeException ex5 = default;
		nint num17;
		object obj17;
		IndexOutOfRangeException ex6;
		nint num8 = default;
		if (!flag)
		{
			bool flag2 = array.Length == 0;
			num2 = num3;
			enumerator = (HashSet<System.__Canon>.Enumerator)0;
			if (flag2)
			{
				goto IL_071c;
			}
			array[0] = 5;
			byte[] array2 = _0024YSeaJC;
			bool flag3 = _0024YSeaJC == null;
			num2 = num3;
			num4 = num5;
			enumerator = (HashSet<System.__Canon>.Enumerator)0;
			if (!flag3)
			{
				object obj = array2.Length & 0xFFFFFFFEL;
				bool flag4 = obj == null;
				num2 = num3;
				enumerator = (HashSet<System.__Canon>.Enumerator)0;
				if (flag4)
				{
					goto IL_071c;
				}
				array2[1] = (byte)_0024nCjiJC;
				byte[] array3 = _0024YSeaJC;
				bool flag5 = _0024YSeaJC == null;
				num2 = num3;
				num4 = num5;
				enumerator = (HashSet<System.__Canon>.Enumerator)0;
				if (!flag5)
				{
					bool flag6 = array3.Length < 2;
					object obj2 = !flag6;
					object obj3 = array3.Length - 2;
					bool flag7 = obj3 == null;
					object obj4 = ~obj2;
					object obj5 = obj4 | flag7;
					num2 = num3;
					enumerator = (HashSet<System.__Canon>.Enumerator)0;
					if (obj5 != null)
					{
						goto IL_071c;
					}
					int num6 = _0024nCjiJC >> 8;
					array3[2] = (byte)num6;
					byte[] array4 = _0024YSeaJC;
					bool flag8 = _0024YSeaJC == null;
					num2 = num3;
					num4 = num5;
					enumerator = (HashSet<System.__Canon>.Enumerator)0;
					if (!flag8)
					{
						object obj6 = array4.Length & 0xFFFFFFFCL;
						bool flag9 = obj6 == null;
						num2 = num3;
						enumerator = (HashSet<System.__Canon>.Enumerator)0;
						if (flag9)
						{
							goto IL_071c;
						}
						array4[3] = (_0024MZudVf ? ((byte)1) : ((byte)0));
						HashSet<string> hashSet = _0024RlHEAn;
						bool flag10 = _0024RlHEAn == null;
						num2 = num3;
						num4 = num5;
						enumerator = (HashSet<System.__Canon>.Enumerator)0;
						if (!flag10)
						{
							byte[] array5 = _0024YSeaJC;
							bool flag11 = _0024YSeaJC == null;
							num2 = num3;
							num4 = num5;
							enumerator = (HashSet<System.__Canon>.Enumerator)0;
							if (!flag11)
							{
								bool flag12 = array5.Length < 4;
								object obj7 = !flag12;
								object obj8 = array5.Length - 4;
								bool flag13 = obj8 == null;
								object obj9 = ~obj7;
								object obj10 = obj9 | flag13;
								num2 = num3;
								enumerator = (HashSet<System.__Canon>.Enumerator)0;
								if (obj10 != null)
								{
									goto IL_071c;
								}
								array5[4] = (byte)hashSet._count;
								bool flag14 = _0024RlHEAn == null;
								num2 = num3;
								num4 = num5;
								enumerator = (HashSet<System.__Canon>.Enumerator)0;
								if (!flag14)
								{
									// not recovered: Unmanaged memory load: [3CDA7C0]
									object obj11 = 0;
									HashSet<System.__Canon>.Enumerator enumerator2 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).GetEnumerator();
									num7 = 5;
									Array array7 = default;
									float num15 = default;
									while (true)
									{
										num8 = (nint)obj11;
										if (!enumerator.MoveNext())
										{
											break;
										}
										Encoding uTF = Encoding.UTF8;
										if (uTF != null)
										{
											nint num9 = (nint)uTF;
											// not recovered: Unmanaged memory load: [v525 @ X8_v25 (Il2CppClass<System.Text.Encoding>)+248]
											Array array6 = (Array)0;
											// not recovered: Indirect call: [v525 @ X8_v25 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
											bool flag15 = array7 == null;
											num8 = num5;
											if (flag15)
											{
												goto IL_06bf;
											}
											byte[] array8 = _0024YSeaJC;
											// not recovered: Unmanaged memory load: [v488 @ X0_v44 (System.Array)+18]
											object obj12 = -64;
											bool flag16 = (nint)obj12 < 0;
											// not recovered: Unmanaged memory load: [v488 @ X0_v44 (System.Array)+18]
											int num10 = (int)((nint)0 ^ (nint)0x40);
											// not recovered: Unmanaged memory load: [v488 @ X0_v44 (System.Array)+18]
											int num11 = 0 ^ obj12;
											int num12 = num10 & num11;
											bool flag17 = num12 < 0;
											bool flag18 = flag16 == flag17;
											object obj13 = !flag18;
											object obj14 = ~obj13;
											int num13;
											if (obj14 == null)
											{
												// not recovered: Unmanaged memory load: [v488 @ X0_v44 (System.Array)+18]
												num13 = 0;
											}
											else
											{
												num13 = 64;
											}
											if (_0024YSeaJC != null)
											{
												num3 = num7 + 1;
												int num14 = num3 + num13;
												if (num14 > array8.Length)
												{
													break;
												}
												bool flag19 = num7 < array8.Length;
												object obj15 = !flag19;
												num2 = num3;
												num8 = num5;
												if (obj15 == null)
												{
													object obj16 = _0024YSeaJC + num7;
													array6 = _0024YSeaJC;
													Buffer.BlockCopy(array7, 0, _0024YSeaJC, num3, num13);
													num7 = num14;
													continue;
												}
												goto IL_06d5;
											}
											NullReferenceException ex = new NullReferenceException();
											num8 = num5;
										}
										NullReferenceException ex2 = new NullReferenceException();
										goto IL_06bf;
										IL_06bf:
										NullReferenceException ex3 = new NullReferenceException();
										num2 = num5;
										goto IL_06d5;
										IL_06d5:
										IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
										num4 = unchecked((nint)null);
										enumerator = (HashSet<System.__Canon>.Enumerator)num15;
										num16 = unchecked((nint)null);
										ex5 = (IndexOutOfRangeException)(&enumerator);
										num = num15;
										goto IL_0706;
									}
									// not recovered: Method not found @2771C34
									num17 = num3;
									num4 = unchecked((nint)null);
									enumerator = (HashSet<System.__Canon>.Enumerator)num15;
									num16 = unchecked((nint)null);
									num8 = unchecked((nint)null);
									ex5 = (IndexOutOfRangeException)(&enumerator);
									num = num15;
									ex6 = (IndexOutOfRangeException)(&enumerator);
									obj17 = 5;
									goto IL_0932;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0706;
		IL_0706:
		NullReferenceException ex7 = new NullReferenceException();
		num5 = num4;
		goto IL_071c;
		IL_0932:
		bool flag20 = num4 == 0;
		object obj18 = !flag20;
		num2 = num17;
		num5 = num4;
		if (obj18 == null)
		{
			if ((nint)obj17 != 5)
			{
				bool flag21 = obj17 == null;
				object obj19 = !flag21;
				if (obj19 != null)
				{
					return;
				}
			}
			bool flag22 = (object)network == null;
			num2 = num17;
			if (!flag22)
			{
				network._0024JyIUcS(_0024YSeaJC, num7, _3: true);
				_0024NwBwqz();
				return;
			}
			goto IL_0706;
		}
		goto IL_072a;
		IL_071c:
		ex6 = new IndexOutOfRangeException();
		goto IL_072a;
		IL_090f:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_072a:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex8;
		if (num8 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num17 = num16;
			num5 = 1;
		}
		else
		{
			bool flag23 = num8 != 1;
			OutOfMemoryException ex9 = default;
			ex8 = ex9;
			if (flag23)
			{
				goto IL_090f;
			}
			// not recovered: Method not found @3AE3D70
			object obj20 = default;
			num17 = (nint)obj20;
			// not recovered: Method not found @3AE3D80
			num16 = (nint)obj20;
		}
		// not recovered: Method not found @2771C34
		bool flag24 = num17 == 0;
		object obj21 = !flag24;
		if (obj21 == null)
		{
			num4 = num5;
			num8 = unchecked((nint)null);
			ex6 = ex5;
			obj17 = 0;
			num7 = (int)num2;
			goto IL_0932;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		ex8 = ex10;
		num8 = unchecked((nint)null);
		goto IL_090f;
	}

	[Token(Token = "0x6000702")]
	[Address(RVA = "0x1AE8438", Offset = "0x1AE4438", Length = "0x414")]
	public unsafe void _0024xeISdj(string _1, byte[] _2, int _3)
	{
		bool flag = (byte)(_3 - 2) != 0;
		if (_3 < 2)
		{
			return;
		}
		bool flag2 = _2 == null;
		byte[] array = _2;
		int num = _3;
		string text = _1;
		string text2 = _1;
		byte[] _4 = _2;
		if (flag2)
		{
			goto IL_0ae8;
		}
		bool flag3 = _2.Length == 0;
		array = _2;
		num = _3;
		text = _1;
		text2 = _1;
		_4 = _2;
		byte b3;
		HashSet<System.__Canon> hashSet;
		int num6;
		if (!flag3)
		{
			byte b = _2[0];
			if (_2[0] != 5)
			{
				if (b != 4)
				{
					return;
				}
				bool flag4 = (object)network == null;
				array = _2;
				num = _3;
				text = _1;
				_4 = _2;
				if (!flag4)
				{
					string text3 = network._0024RNniif;
					if (!_0024PsOZsG(text3))
					{
						return;
					}
					object obj = _2.Length & 0xFFFFFFFEL;
					bool flag5 = obj == null;
					array = _2;
					num = _3;
					text = text3;
					_4 = _2;
					if (flag5)
					{
						goto IL_0af6;
					}
					Encoding uTF = Encoding.UTF8;
					bool flag6 = uTF == null;
					array = _2;
					num = _3;
					text = text3;
					_4 = _2;
					if (!flag6)
					{
						nint num2 = (nint)uTF;
						object obj2 = (int)_2[1] - (flag ? 1 : 0);
						bool flag7 = (nint)obj2 < 0;
						int num3 = (int)_2[1] ^ (flag ? 1 : 0);
						int num4 = _2[1] ^ obj2;
						int num5 = num3 & num4;
						bool flag8 = num5 < 0;
						bool flag9 = flag7 == flag8;
						object obj3 = !flag9;
						object obj4 = ~obj3;
						if (obj4 == null)
						{
							byte b2 = _2[1];
						}
						else
						{
							byte b2 = (flag ? ((byte)1) : ((byte)0));
						}
						// not recovered: Indirect call: [v387 @ X8_v38 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
						string _5 = default;
						_0024pRxaBg(_1, _5);
						return;
					}
				}
				goto IL_0ae8;
			}
			bool flag10 = _3 < 5;
			object obj5 = !flag10;
			object obj6 = ~obj5;
			if (obj6 != null)
			{
				return;
			}
			bool flag11 = _2.Length == 1;
			array = _2;
			num = _3;
			text = _1;
			text2 = _1;
			_4 = _2;
			if (!flag11)
			{
				bool flag12 = _2.Length < 2;
				object obj7 = !flag12;
				object obj8 = _2.Length - 2;
				bool flag13 = obj8 == null;
				object obj9 = ~obj7;
				object obj10 = obj9 | flag13;
				array = _2;
				num = _3;
				text = _1;
				text2 = _1;
				_4 = _2;
				if (obj10 == null)
				{
					bool flag14 = _2.Length == 3;
					array = _2;
					num = _3;
					text = _1;
					text2 = _1;
					_4 = _2;
					if (!flag14)
					{
						bool flag15 = _2[3] == 0;
						b3 = ((!flag15) ? ((byte)1) : ((byte)0));
						bool flag16 = _2.Length < 4;
						object obj11 = !flag16;
						object obj12 = _2.Length - 4;
						bool flag17 = obj12 == null;
						object obj13 = ~obj11;
						object obj14 = obj13 | flag17;
						array = _2;
						num = _3;
						text = _1;
						b = b3;
						text2 = _1;
						_4 = _2;
						if (obj14 == null)
						{
							// not recovered: Unmanaged memory load: [3CD7DD0]
							object obj15 = 0;
							hashSet = new HashSet<System.__Canon>();
							// not recovered: Unmanaged memory load: [3CD7DD8]
							object obj16 = 0;
							text = (string)obj16;
							bool flag18 = _2[4] == 0;
							num6 = _3;
							if (!flag18)
							{
								bool flag19 = _3 == 5;
								num6 = _3;
								if (!flag19)
								{
									// not recovered: Unmanaged memory load: [3CD7D38]
									object obj17 = 0;
									nint num8 = default;
									nint num7 = num8;
									array = _2;
									object obj19 = default;
									object obj18 = obj19;
									byte[] array3 = default;
									byte[] array2 = array3;
									object obj20 = 1;
									object obj21 = 5;
									num = _3;
									b = b3;
									System.__Canon _Canon = default;
									while (true)
									{
										bool flag20 = (nint)obj21 < _2.Length;
										object obj22 = !flag20;
										num8 = num7;
										obj19 = obj18;
										array3 = array2;
										object obj23 = obj20;
										object obj24 = obj21;
										text2 = (string)(object)hashSet;
										_4 = _2;
										if (obj22 != null)
										{
											break;
										}
										object obj25 = (object)_2 + obj21;
										array3 = (byte[])(obj21 + 1);
										byte[] array4 = array3;
										// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
										obj24 = array4 + 0;
										object obj26 = obj24 - _3;
										bool flag21 = obj26 == null;
										obj19 = !flag21;
										bool flag22 = (nint)obj24 > _3;
										num8 = num7;
										obj23 = obj20;
										num6 = num;
										if (flag22)
										{
											goto IL_0817;
										}
										Encoding uTF2 = Encoding.UTF8;
										bool flag23 = uTF2 == null;
										num8 = num7;
										obj23 = obj20;
										text2 = (string)(object)hashSet;
										_4 = _2;
										// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
										flag = false;
										if (!flag23)
										{
											nint num9 = (nint)uTF2;
											// not recovered: Unmanaged memory load: [v290 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+360]
											b = 0;
											// not recovered: Unmanaged memory load: [v290 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+368]
											num8 = 0;
											// not recovered: Indirect call: [v290 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
											bool flag24 = hashSet == null;
											array = array3;
											obj23 = obj20;
											// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
											num = 0;
											text = (string)(object)_2;
											text2 = (string)(object)hashSet;
											_4 = _2;
											// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
											flag = false;
											if (!flag24)
											{
												array = (byte[])obj17;
												bool flag25 = hashSet.Add(_Canon);
												bool flag26 = (nint)obj20 < (int)_2[4];
												object obj27 = !flag26;
												obj23 = obj20;
												// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
												num6 = 0;
												if (obj27 == null)
												{
													obj23 = obj20 + 1;
													bool flag27 = (nint)obj24 < _3;
													// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
													num6 = 0;
													// not recovered: Unmanaged memory load: [v290 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+368]
													num7 = 0;
													obj18 = obj19;
													array2 = array3;
													obj20 = obj23;
													obj21 = obj24;
													// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
													num = 0;
													text = (string)(object)_Canon;
													// not recovered: Unmanaged memory load: [v289 @ X8_v35+20]
													flag = false;
													if (flag27)
													{
														continue;
													}
												}
												goto IL_0817;
											}
										}
										goto IL_0ae8;
									}
									goto IL_0af6;
								}
							}
							goto IL_0817;
						}
					}
				}
			}
		}
		goto IL_0af6;
		IL_0ae8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0af6;
		IL_0d65:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0b04:
		// not recovered: Method not found @186C100
		object obj28 = default;
		object obj29;
		object obj30 = default;
		OutOfMemoryException ex2;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj28 = 1;
			obj29 = obj30;
		}
		else
		{
			bool flag28 = (nint)text != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag28)
			{
				goto IL_0d65;
			}
			// not recovered: Method not found @3AE3D70
			object obj31 = default;
			obj29 = obj31;
			// not recovered: Method not found @3AE3D80
			obj30 = obj31;
		}
		// not recovered: Method not found @2771C34
		bool flag29 = obj29 == null;
		text = null;
		IndexOutOfRangeException ex5 = default;
		IndexOutOfRangeException ex4 = ex5;
		if (flag29)
		{
			goto IL_0a08;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		text = null;
		ex2 = ex6;
		goto IL_0d65;
		IL_0af6:
		ex4 = new IndexOutOfRangeException();
		goto IL_0b04;
		IL_0817:
		HashSet<System.__Canon> hashSet2;
		if (_2[1] == _0024nCjiJC)
		{
			hashSet2 = (HashSet<System.__Canon>)(object)_0024RlHEAn;
			// not recovered: Unmanaged memory load: [3CD7DD0]
			object obj32 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD7DD0]
			object obj32 = 0;
			HashSet<System.__Canon> hashSet3 = new HashSet<System.__Canon>();
			hashSet2 = hashSet3;
		}
		HashSet<System.__Canon> hashSet4 = new HashSet<System.__Canon>(hashSet2);
		// not recovered: Unmanaged memory load: [3CDA7D8]
		object obj33 = 0;
		array = (byte[])obj33;
		if (~(_0024MZudVf ? 1u : 0u) == 0)
		{
			object obj34 = _2[1] - _0024nCjiJC;
			bool flag30 = obj34 == null;
			flag = flag30;
		}
		else
		{
			flag = false;
		}
		_0024nCjiJC = _2[1];
		_0024MZudVf = b3 != 0;
		bool flag31 = _0024RlHEAn == null;
		num = num6;
		text = (string)(object)hashSet2;
		text2 = (string)(object)hashSet;
		_4 = (byte[])(object)hashSet4;
		HashSet<System.__Canon>.Enumerator enumerator2 = default;
		if (!flag31)
		{
			// not recovered: Method not found @29106C8
			bool flag32 = hashSet == null;
			num = num6;
			text = null;
			text2 = (string)(object)hashSet;
			_4 = (byte[])(object)hashSet4;
			if (!flag32)
			{
				HashSet<System.__Canon>.Enumerator enumerator = hashSet.GetEnumerator();
				// not recovered: Unmanaged memory load: [3CDA7C0]
				object obj35 = 0;
				// not recovered: Unmanaged memory load: [3CD7D38]
				text2 = (string)0;
				while (true)
				{
					text = (string)obj35;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					if (_0024RlHEAn != null)
					{
						array = (byte[])(object)text2;
						bool flag33 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Add((System.__Canon)null);
						continue;
					}
					goto IL_0ab0;
				}
				// not recovered: Method not found @2771C34
				obj28 = 0;
				obj30 = 0;
				ex5 = (IndexOutOfRangeException)(&enumerator2);
				num = num6;
				text = null;
				ex4 = (IndexOutOfRangeException)(&enumerator2);
				_4 = (byte[])(object)hashSet4;
				goto IL_0a08;
			}
		}
		goto IL_0ae8;
		IL_0a08:
		bool flag34 = obj28 == null;
		object obj36 = !flag34;
		if (obj36 == null)
		{
			_0024iPkHFH((HashSet<string>)(object)_4, _2: false);
			bool flag35 = !_0024MZudVf;
			object obj37 = !flag35;
			object obj38 = ~obj37;
			bool flag36 = obj38 != null || flag;
			bool flag37 = !flag36;
			object obj39 = !flag37;
			if (obj39 == null)
			{
				_0024iPkHFH(_0024RlHEAn, _2: true);
			}
			_0024NwBwqz();
			return;
		}
		goto IL_0b04;
		IL_0ab0:
		NullReferenceException ex7 = new NullReferenceException();
		obj28 = 0;
		obj30 = 0;
		ex5 = (IndexOutOfRangeException)(&enumerator2);
		num = num6;
		_4 = (byte[])(object)hashSet4;
		goto IL_0ae8;
	}

	[Token(Token = "0x6000703")]
	[Address(RVA = "0x1AE7C80", Offset = "0x1AE3C80", Length = "0x3A8")]
	private unsafe void _0024iPkHFH(HashSet<string> _1, bool _2)
	{
		System.__Canon _Canon;
		System.__Canon _Canon2 = default;
		HashSet<System.__Canon>.Enumerator enumerator;
		System.__Canon _Canon3;
		HashSet<System.__Canon>.Enumerator enumerator3 = default;
		object obj6 = default;
		HashSet<System.__Canon> hashSet2 = default;
		RemotePlayer remotePlayer2;
		NullReferenceException ex;
		bool flag = default;
		NullReferenceException ex2;
		HashSet<string> hashSet;
		if (flag)
		{
			if (!gameOverClip)
			{
				return;
			}
			bool flag2 = (object)_0024pGVUht == null;
			_Canon = _Canon2;
			enumerator = (HashSet<System.__Canon>.Enumerator)0;
			hashSet = null;
			_Canon3 = (System.__Canon)66646016;
			if (!flag2)
			{
				_0024pGVUht.PlayOneShot(gameOverClip, gameOverVolume);
				return;
			}
		}
		else
		{
			bool flag3 = (object)network == null;
			_Canon = _Canon2;
			enumerator = (HashSet<System.__Canon>.Enumerator)0;
			hashSet = _1;
			_Canon3 = (System.__Canon)66646016;
			if (!flag3)
			{
				string text = network._0024RNniif;
				bool flag4 = _0024RlHEAn == null;
				_Canon = _Canon2;
				enumerator = (HashSet<System.__Canon>.Enumerator)0;
				hashSet = null;
				_Canon3 = (System.__Canon)66646016;
				if (!flag4)
				{
					HashSet<System.__Canon>.Enumerator enumerator2 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CDA7C0]
					object obj = 0;
					// not recovered: Unmanaged memory load: [3CD7D98]
					object obj2 = 0;
					object obj3 = 0;
					Vector3 position = (Vector3)enumerator3;
					_Canon3 = (System.__Canon)66646016;
					while (true)
					{
						hashSet = (HashSet<string>)obj;
						if (!enumerator.MoveNext())
						{
							break;
						}
						if (_1 == null)
						{
							goto IL_0672;
						}
						flag = (byte)(int)obj2 != 0;
						bool flag5 = ((HashSet<System.__Canon>)(object)_1).Contains(_Canon2);
						bool flag6 = !flag5;
						object obj4 = !flag6;
						_Canon3 = _Canon2;
						if (obj4 != null)
						{
							continue;
						}
						if ((string)(object)_Canon2 == text)
						{
							bool flag7 = obj3 == null;
							object obj5 = !flag7;
							if (obj5 == null)
							{
								obj3 = 1;
							}
							bool flag8 = taggedClip;
							bool flag9 = !flag8;
							flag = false;
							_Canon3 = (System.__Canon)(object)taggedClip;
							if (flag9)
							{
								continue;
							}
							bool flag10 = (object)_0024pGVUht == null;
							_Canon = null;
							obj6 = 0;
							enumerator = enumerator3;
							hashSet2 = (HashSet<System.__Canon>)(&enumerator);
							flag = false;
							hashSet = null;
							_Canon3 = (System.__Canon)(object)taggedClip;
							if (!flag10)
							{
								_0024pGVUht.PlayOneShot(taggedClip, taggedVolume);
								flag = false;
								position = (Vector3)taggedVolume;
								_Canon3 = (System.__Canon)(object)taggedClip;
								continue;
							}
							goto IL_06d8;
						}
						bool flag11 = (object)network == null;
						_Canon = null;
						obj6 = 0;
						enumerator = enumerator3;
						hashSet2 = (HashSet<System.__Canon>)(&enumerator);
						flag = false;
						hashSet = (HashSet<string>)(object)text;
						_Canon3 = _Canon2;
						if (flag11)
						{
							goto IL_06bc;
						}
						RemotePlayer remotePlayer = network._0024AynqvE((string)(object)_Canon2);
						bool flag12 = obj3 == null;
						object obj7 = !flag12;
						if (obj7 == null)
						{
							obj3 = 1;
						}
						bool flag13 = remotePlayer;
						bool flag14 = !flag13;
						flag = false;
						_Canon3 = (System.__Canon)(object)remotePlayer;
						if (flag14)
						{
							continue;
						}
						bool flag15 = (object)remotePlayer == null;
						_Canon = null;
						obj6 = 0;
						enumerator = enumerator3;
						hashSet2 = (HashSet<System.__Canon>)(&enumerator);
						flag = false;
						hashSet = null;
						_Canon3 = (System.__Canon)(object)remotePlayer;
						if (flag15)
						{
							goto IL_06ca;
						}
						bool flag16 = remotePlayer.head;
						bool flag17 = !flag16;
						flag = false;
						_Canon3 = (System.__Canon)(object)remotePlayer;
						if (flag17)
						{
							continue;
						}
						bool flag18 = taggedClip;
						bool flag19 = !flag18;
						flag = false;
						_Canon3 = (System.__Canon)(object)remotePlayer;
						if (flag19)
						{
							continue;
						}
						bool flag20 = (object)_0024QQePkO == null;
						_Canon = null;
						obj6 = 0;
						enumerator = enumerator3;
						hashSet2 = (HashSet<System.__Canon>)(&enumerator);
						flag = false;
						hashSet = null;
						_Canon3 = (System.__Canon)(object)remotePlayer;
						if (flag20)
						{
							goto IL_06e6;
						}
						Transform transform = _0024QQePkO.transform;
						bool flag21 = (object)remotePlayer.head == null;
						_Canon = null;
						obj6 = 0;
						enumerator = enumerator3;
						hashSet2 = (HashSet<System.__Canon>)(&enumerator);
						flag = false;
						hashSet = null;
						remotePlayer2 = remotePlayer;
						if (flag21)
						{
							goto IL_070a;
						}
						Vector3 position2 = remotePlayer.head.position;
						bool flag22 = (object)transform == null;
						_Canon = null;
						obj6 = 0;
						enumerator = enumerator3;
						ex = (NullReferenceException)(&enumerator);
						flag = false;
						hashSet = null;
						remotePlayer2 = remotePlayer;
						if (!flag22)
						{
							transform.position = position;
							bool flag23 = (object)_0024QQePkO == null;
							_Canon = null;
							obj6 = 0;
							enumerator = enumerator3;
							hashSet2 = (HashSet<System.__Canon>)(&enumerator);
							flag = false;
							hashSet = null;
							remotePlayer2 = remotePlayer;
							if (!flag23)
							{
								float num = taggedVolume;
								// not recovered: Unmanaged memory load: [A1D960]
								float num2 = num * 0f;
								_0024QQePkO.PlayOneShot(taggedClip, num2);
								flag = false;
								position = (Vector3)num2;
								_Canon3 = (System.__Canon)(object)remotePlayer;
								continue;
							}
							goto IL_06fc;
						}
						goto IL_0720;
					}
					// not recovered: Method not found @2771C34
					_Canon = null;
					obj6 = 0;
					enumerator = enumerator3;
					hashSet2 = (HashSet<System.__Canon>)(&enumerator);
					hashSet = null;
					ex2 = (NullReferenceException)(&enumerator);
					goto IL_0649;
				}
			}
		}
		goto IL_069f;
		IL_06d8:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_06e6;
		IL_06ad:
		// not recovered: Method not found @186C100
		goto IL_06bc;
		IL_069f:
		ex2 = new NullReferenceException();
		goto IL_06ad;
		IL_06ca:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_06d8;
		IL_06e6:
		NullReferenceException ex5 = new NullReferenceException();
		remotePlayer2 = (RemotePlayer)(object)_Canon3;
		goto IL_06fc;
		IL_06bc:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_06ca;
		IL_0672:
		NullReferenceException ex7 = new NullReferenceException();
		_Canon = null;
		obj6 = 0;
		enumerator = enumerator3;
		hashSet2 = (HashSet<System.__Canon>)(&enumerator);
		goto IL_069f;
		IL_08fc:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0649:
		bool flag24 = _Canon == null;
		object obj8 = !flag24;
		if (obj8 == null)
		{
			return;
		}
		goto IL_06ad;
		IL_0720:
		NullReferenceException ex8 = new NullReferenceException();
		object obj9;
		NullReferenceException ex9;
		if ((nint)hashSet == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj9 = obj6;
		}
		else
		{
			bool flag25 = (nint)hashSet != 1;
			ex9 = ex8;
			if (flag25)
			{
				goto IL_08fc;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj6 = obj10;
		}
		// not recovered: Method not found @2771C34
		bool flag26 = obj9 == null;
		hashSet2 = (HashSet<System.__Canon>)(object)ex;
		hashSet = null;
		ex2 = ex;
		_Canon3 = (System.__Canon)(object)remotePlayer2;
		if (flag26)
		{
			goto IL_0649;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		hashSet = null;
		ex9 = (NullReferenceException)(object)ex10;
		goto IL_08fc;
		IL_070a:
		NullReferenceException ex11 = new NullReferenceException();
		ex = (NullReferenceException)(object)hashSet2;
		goto IL_0720;
		IL_06fc:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_070a;
	}

	[Token(Token = "0x6000704")]
	[Address(RVA = "0x1AE601C", Offset = "0x1AE201C", Length = "0x4E8")]
	private unsafe void _0024NwBwqz()
	{
		bool flag = network;
		bool flag2 = !flag;
		System.__Canon _Canon = null;
		GameObject gameObject;
		if (!flag2)
		{
			bool flag3 = (object)network == null;
			gameObject = null;
			if (flag3)
			{
				goto IL_07fe;
			}
			string text = network._0024RNniif;
			_Canon = (System.__Canon)(object)text;
		}
		bool flag8;
		if ((bool)_0024wTzIsp)
		{
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v386 @ X0_v54+98]
			object obj3 = 0;
			int num;
			if (!(UnityEngine.Object)obj3)
			{
				num = 8;
			}
			else
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v159 @ X0_v67+98]
				object obj5 = 0;
				object obj6 = obj5;
				bool flag4 = obj5 == null;
				gameObject = null;
				if (flag4)
				{
					goto IL_07fe;
				}
				// not recovered: Unmanaged memory load: [v172 @ X8_v37+40]
				num = 0;
			}
			bool flag5 = (object)_0024wTzIsp == null;
			gameObject = null;
			if (flag5)
			{
				goto IL_07fe;
			}
			GameObject _ = _0024wTzIsp.gameObject;
			bool flag7;
			if (_Canon != null)
			{
				bool flag6 = _0024RlHEAn == null;
				gameObject = null;
				if (flag6)
				{
					goto IL_07fe;
				}
				flag7 = ((HashSet<System.__Canon>)(object)_0024RlHEAn).Contains(_Canon);
			}
			else
			{
				flag7 = false;
			}
			_0024ujKKCv(_, flag7, num);
			int num2 = num;
			flag8 = flag7;
		}
		if (!network)
		{
			return;
		}
		PlayerNetwork playerNetwork = network;
		bool flag9 = (object)network == null;
		gameObject = null;
		bool flag12 = default;
		if (!flag9)
		{
			List<RemotePlayer> list = playerNetwork._0024SPMkvf;
			bool flag10 = playerNetwork._0024SPMkvf == null;
			gameObject = null;
			if (!flag10)
			{
				nint num3 = (nint)list;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v467 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v467 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_02de;
				}
				// not recovered: Unmanaged memory load: [v467 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+90]
				object obj9 = (nint)0 + (nint)8;
				bool flag11 = flag12;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v546 @ X10_v23-8]
					object obj10 = 0 - obj7;
					bool flag13 = (nint)obj10 < 0;
					// not recovered: Unmanaged memory load: [v546 @ X10_v23-8]
					bool flag14 = 0 == (nint)obj7;
					// not recovered: Unmanaged memory load: [v546 @ X10_v23-8]
					int num4 = 0 ^ obj7;
					// not recovered: Unmanaged memory load: [v546 @ X10_v23-8]
					int num5 = 0 ^ obj10;
					int num6 = num4 & num5;
					bool flag15 = num6 < 0;
					if (flag14)
					{
						break;
					}
					obj8--;
					obj10 = obj8 - 1;
					flag13 = (nint)obj10 < 0;
					flag14 = obj10 == null;
					num4 = obj8 ^ 1;
					num5 = obj8 ^ obj10;
					num6 = num4 & num5;
					flag15 = num6 < 0;
					obj7 = obj9 + 16;
					flag12 = (nint)obj8 != 1;
					flag11 = flag12;
					obj9 = obj7;
					if (flag12)
					{
						continue;
					}
					goto IL_02de;
				}
				object obj11 = num3 + obj9;
				object obj12 = obj11 + 304;
				flag12 = flag11;
				obj7 = obj9;
				goto IL_0b3c;
			}
		}
		goto IL_07fe;
		IL_0981:
		// not recovered: Method not found @186D9C8
		flag8 = false;
		goto IL_0e04;
		IL_08b8:
		object obj14 = default;
		object obj13 = obj14;
		if (obj14 == null)
		{
			goto IL_0db8;
		}
		object obj15 = obj13;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v626 @ X8_v46+126]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v626 @ X8_v46+126]
		if ((nint)0 == 0)
		{
			goto IL_0981;
		}
		// not recovered: Unmanaged memory load: [v626 @ X8_v46+90]
		object obj18 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v740 @ X10_v34-8]
			if (0 == (nint)obj16)
			{
				break;
			}
			obj17--;
			obj18 += 16;
			if ((nint)obj17 != 1)
			{
				continue;
			}
			goto IL_0981;
		}
		object obj19 = obj15 + obj18;
		object obj20 = obj19 + 304;
		goto IL_0e04;
		IL_02de:
		// not recovered: Method not found @186D9C8
		flag8 = false;
		goto IL_0b3c;
		IL_0db8:
		OutOfMemoryException ex = default;
		bool flag16 = ex == null;
		object obj21 = !flag16;
		object obj22 = default;
		if (obj21 == null)
		{
			bool flag17 = obj22 == null;
			object obj23 = !flag17;
			OutOfMemoryException ex2 = ex;
			if (obj23 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex2 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		goto IL_0d95;
		IL_080c:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_081a;
		IL_0d95:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07fe:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_080c;
		IL_081a:
		NullReferenceException ex7 = new NullReferenceException();
		if ((nint)gameObject == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj22 = 1;
		}
		else
		{
			bool flag18 = (nint)gameObject != 1;
			ex3 = ex7;
			if (flag18)
			{
				goto IL_0d95;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj24 = default;
			ex = (OutOfMemoryException)obj24;
		}
		goto IL_08b8;
		IL_0e04:
		// not recovered: Unmanaged memory load: [v813 @ X0_v86+8]
		gameObject = (GameObject)0;
		// not recovered: Indirect call: [v813 @ X0_v86] (should have been resolved before IL gen)
		goto IL_0db8;
		IL_0b3c:
		// not recovered: Unmanaged memory load: [v615 @ X0_v18+8]
		gameObject = (GameObject)0;
		// not recovered: Indirect call: [v615 @ X0_v18] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj26 = 0;
		object obj27 = default;
		object obj33 = default;
		UnityEngine.Object obj34 = default;
		object obj37 = default;
		while (true)
		{
			object obj7;
			if (obj27 != null)
			{
				object obj28 = obj27;
				// not recovered: Unmanaged memory load: [v724 @ X8_v14+126]
				object obj29 = 0;
				// not recovered: Unmanaged memory load: [v724 @ X8_v14+126]
				if ((nint)0 == 0)
				{
					goto IL_0437;
				}
				// not recovered: Unmanaged memory load: [v724 @ X8_v14+90]
				object obj30 = (nint)0 + (nint)8;
				bool flag19 = flag12;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v827 @ X10_v18-8]
					object obj10 = 0 - obj25;
					bool flag13 = (nint)obj10 < 0;
					// not recovered: Unmanaged memory load: [v827 @ X10_v18-8]
					bool flag14 = 0 == (nint)obj25;
					// not recovered: Unmanaged memory load: [v827 @ X10_v18-8]
					int num4 = 0 ^ obj25;
					// not recovered: Unmanaged memory load: [v827 @ X10_v18-8]
					int num5 = 0 ^ obj10;
					int num6 = num4 & num5;
					bool flag15 = num6 < 0;
					if (flag14)
					{
						break;
					}
					obj29--;
					obj10 = obj29 - 1;
					flag13 = (nint)obj10 < 0;
					flag14 = obj10 == null;
					num4 = obj29 ^ 1;
					num5 = obj29 ^ obj10;
					num6 = num4 & num5;
					flag15 = num6 < 0;
					obj7 = obj30 + 16;
					flag12 = (nint)obj29 != 1;
					flag19 = flag12;
					obj30 = obj7;
					if (flag12)
					{
						continue;
					}
					goto IL_0437;
				}
				object obj31 = obj28 + obj30;
				object obj32 = obj31 + 304;
				flag12 = flag19;
				obj7 = obj30;
				goto IL_0c0d;
			}
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_07cc;
			IL_05ad:
			// not recovered: Method not found @186D9C8
			flag8 = false;
			goto IL_0cf8;
			IL_07da:
			NullReferenceException ex9 = new NullReferenceException();
			obj14 = (object)(&obj33);
			ex = null;
			obj22 = 0;
			goto IL_07fe;
			IL_0cf8:
			// not recovered: Indirect call: [v905 @ X0_v30] (should have been resolved before IL gen)
			bool flag20 = obj34;
			bool flag21 = !flag20;
			gameObject = null;
			if (flag21)
			{
				continue;
			}
			bool flag22 = (object)obj34 == null;
			gameObject = null;
			if (flag22)
			{
				goto IL_07da;
			}
			// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+60]
			bool flag23 = (UnityEngine.Object)0;
			bool flag24 = !flag23;
			gameObject = null;
			if (flag24)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+60]
			bool flag25 = (nint)0 == 0;
			obj14 = (object)(&obj33);
			ex = null;
			obj22 = 0;
			gameObject = null;
			if (!flag25)
			{
				// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+60]
				GameObject gameObject2 = ((Component)0).gameObject;
				bool flag26 = _0024RlHEAn == null;
				obj14 = (object)(&obj33);
				ex = null;
				obj22 = 0;
				gameObject = null;
				if (!flag26)
				{
					HashSet<string> hashSet = _0024RlHEAn;
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+20]
					bool flag27 = ((HashSet<System.__Canon>)(object)hashSet).Contains((System.__Canon)0);
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					bool flag13 = (nint)0 < (nint)0;
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					bool flag14 = (nint)0 == 0;
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					int num5 = (int)(num7 ^ 0);
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					int num6 = (int)((nint)0 & (nint)num5);
					bool flag15 = num6 < 0;
					bool flag28 = flag13 == flag15;
					flag12 = !flag28;
					object obj35 = !flag12;
					int num2;
					if (obj35 == null)
					{
						num2 = 8;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
						num2 = 0;
					}
					_0024ujKKCv(gameObject2, flag27, num2);
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					int num4 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X0_v32 (UnityEngine.Object)+FC]
					object obj10 = 0;
					flag8 = flag27;
					gameObject = gameObject2;
					continue;
				}
				goto IL_080c;
			}
			goto IL_081a;
			IL_07cc:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_07da;
			IL_0437:
			// not recovered: Method not found @186D9C8
			flag8 = false;
			goto IL_0c0d;
			IL_0c0d:
			// not recovered: Unmanaged memory load: [v843 @ X0_v27+8]
			gameObject = (GameObject)0;
			// not recovered: Indirect call: [v843 @ X0_v27] (should have been resolved before IL gen)
			object obj36 = obj37 & 1;
			bool flag29 = obj36 == null;
			obj14 = (object)(&obj33);
			ex = null;
			obj22 = 0;
			if (flag29)
			{
				break;
			}
			if (obj27 == null)
			{
				goto IL_07cc;
			}
			object obj38 = obj27;
			// not recovered: Unmanaged memory load: [v847 @ X8_v17+126]
			object obj39 = 0;
			// not recovered: Unmanaged memory load: [v847 @ X8_v17+126]
			if ((nint)0 == 0)
			{
				goto IL_05ad;
			}
			// not recovered: Unmanaged memory load: [v847 @ X8_v17+90]
			object obj40 = (nint)0 + (nint)8;
			bool flag30 = flag12;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v891 @ X10_v13-8]
				object obj10 = 0 - obj26;
				bool flag13 = (nint)obj10 < 0;
				// not recovered: Unmanaged memory load: [v891 @ X10_v13-8]
				bool flag14 = 0 == (nint)obj26;
				// not recovered: Unmanaged memory load: [v891 @ X10_v13-8]
				int num4 = 0 ^ obj26;
				// not recovered: Unmanaged memory load: [v891 @ X10_v13-8]
				int num5 = 0 ^ obj10;
				int num6 = num4 & num5;
				bool flag15 = num6 < 0;
				if (flag14)
				{
					break;
				}
				obj39--;
				obj10 = obj39 - 1;
				flag13 = (nint)obj10 < 0;
				flag14 = obj10 == null;
				num4 = obj39 ^ 1;
				num5 = obj39 ^ obj10;
				num6 = num4 & num5;
				flag15 = num6 < 0;
				obj7 = obj40 + 16;
				flag12 = (nint)obj39 != 1;
				flag30 = flag12;
				obj40 = obj7;
				if (flag12)
				{
					continue;
				}
				goto IL_05ad;
			}
			object obj41 = obj38 + obj40;
			object obj42 = obj41 + 304;
			flag12 = flag30;
			obj7 = obj40;
			goto IL_0cf8;
		}
		goto IL_08b8;
	}

	[Token(Token = "0x6000705")]
	[Address(RVA = "0x1AE884C", Offset = "0x1AE484C", Length = "0x2F4")]
	private unsafe void _0024ujKKCv(GameObject _1, bool _2, int _3)
	{
		bool flag = (object)_1 == null;
		int num = _3;
		bool flag2 = _2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8460]
			object obj = 0;
			flag2 = (byte)(int)obj != 0;
			// not recovered: Method not found @1E8B618
			object obj2 = default;
			bool flag3 = obj2 == null;
			num = _3;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v68 @ X0_v13+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_055d;
				}
				// not recovered: Unmanaged memory load: [3CDA7E0]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CDA7E8]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X0_v13+18]
				object obj5 = 0 & 0xFFFFFFFFL;
				object obj6 = obj2 + 32;
				num = _3;
				object obj7 = 0;
				object obj8 = 0;
				Material[] sharedMaterials = default;
				Material[] array2 = default;
				InvalidCastException ex = default;
				while (true)
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
					object obj9 = !flag4;
					if (obj9 != null)
					{
						break;
					}
					if (_0024vAKMLI != null)
					{
						num = (int)obj3;
						Dictionary<Renderer, Material[]> dictionary = _0024vAKMLI;
						// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
						bool flag5 = ((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)0, out System.__Canon value);
						bool flag6 = !flag5;
						object obj10 = !flag6;
						flag2 = (byte)(&value) != 0;
						if (obj10 != null)
						{
							goto IL_01ef;
						}
						// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
						bool flag7 = (nint)0 == 0;
						flag2 = (byte)(&value) != 0;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
							sharedMaterials = ((Renderer)0).sharedMaterials;
							bool flag8 = _0024vAKMLI == null;
							flag2 = (byte)(&value) != 0;
							if (!flag8)
							{
								num = (int)obj4;
								Dictionary<Renderer, Material[]> dictionary2 = _0024vAKMLI;
								// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
								((Dictionary<System.__Canon, System.__Canon>)(object)dictionary2)[(System.__Canon)0] = (System.__Canon)(object)sharedMaterials;
								value = (System.__Canon)(object)sharedMaterials;
								flag2 = (byte)(int)sharedMaterials != 0;
								goto IL_01ef;
							}
						}
					}
					goto IL_05a3;
					IL_051b:
					// not recovered: Unmanaged memory load: [v68 @ X0_v13+18]
					obj5 = 0;
					obj7++;
					object obj11 = obj7;
					// not recovered: Unmanaged memory load: [v68 @ X0_v13+18]
					if ((nint)obj11 < 0)
					{
						continue;
					}
					goto IL_055d;
					IL_05d2:
					// not recovered: Method not found @1833D8C
					throw new ArgumentNullException();
					IL_01ef:
					if (sharedMaterials != null)
					{
						if (furSlot >= sharedMaterials.Length)
						{
							goto IL_051b;
						}
						// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
							Material[] sharedMaterials2 = ((Renderer)0).sharedMaterials;
							if (sharedMaterials2 != null)
							{
								bool flag9 = furSlot < sharedMaterials2.Length;
								object obj12 = !flag9;
								if (obj12 != null)
								{
									break;
								}
								object obj13 = sharedMaterials2 + furSlot;
								UnityEngine.Object obj14 = lavaMaterial;
								bool flag10 = obj8 == null;
								object obj15 = !flag10;
								if (obj15 == null)
								{
									obj8 = 1;
								}
								// not recovered: Unmanaged memory load: [v519 @ X8_v24+20]
								bool flag11 = (UnityEngine.Object)0 == obj14;
								bool flag12 = flag11 == _2;
								// not recovered: Unmanaged memory load: [v519 @ X8_v24+20]
								Material[] array = (Material[])0;
								flag2 = false;
								if (!flag12)
								{
									bool flag13 = sharedMaterials == null;
									flag2 = false;
									if (flag13)
									{
										goto IL_05a3;
									}
									object obj16 = sharedMaterials.Clone();
									if (obj16 != null)
									{
										// not recovered: Unmanaged memory load: [3CD68A8]
										object obj17 = 0;
										int num2 = (int)obj17;
										// not recovered: Method not found @1833984
										bool flag14 = array2 == null;
										object obj18 = !flag14;
										array = array2;
										obj14 = (UnityEngine.Object)obj16;
										if (obj18 == null)
										{
											flag2 = false;
											ex = new InvalidCastException();
											int num3 = num2;
											goto IL_05d2;
										}
									}
									else
									{
										array = null;
									}
									if (_2 && (bool)lavaMaterial)
									{
										bool flag15 = array == null;
										flag2 = false;
										if (flag15)
										{
											goto IL_05a3;
										}
										obj14 = lavaMaterial;
										int num2 = furSlot;
										if ((object)lavaMaterial != null)
										{
											nint num4 = (nint)array;
											// not recovered: Unmanaged memory load: [v397 @ X8_v33 (Il2CppClass<UnityEngine.Material[]>)+40]
											int num3 = 0;
											// not recovered: Method not found @1833984
											bool flag16 = ex == null;
											flag2 = false;
											if (flag16)
											{
												goto IL_05d2;
											}
										}
										bool flag17 = num2 < array.Length;
										object obj19 = !flag17;
										flag2 = false;
										if (obj19 != null)
										{
											break;
										}
										object obj20 = array + num2;
										object obj21 = obj20 + 32;
										obj21 = obj14;
										// not recovered: Method not found @1833880
									}
									// not recovered: Unmanaged memory load: [v192 @ X20_v8+v98 @ X28_v8*8]
									((Renderer)0).sharedMaterials = array;
									flag2 = false;
								}
								goto IL_051b;
							}
						}
					}
					goto IL_05a3;
				}
				goto IL_05b1;
			}
		}
		goto IL_05a3;
		IL_055d:
		bool flag18 = !_2;
		object obj22 = !flag18;
		if (obj22 == null)
		{
			PlayerColor._0024mNhEMZ(_1, _3, furSlot);
		}
		return;
		IL_05b1:
		throw new IndexOutOfRangeException();
		IL_05a3:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_05b1;
	}

	[Token(Token = "0x6000706")]
	[Address(RVA = "0x1AE8B40", Offset = "0x1AE4B40", Length = "0x1BC")]
	public TagGame()
	{
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA7F0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj4 = 0;
		minPlayers = 2;
		stateInterval = 1.5f;
		// not recovered: Unmanaged memory load: [A1D618]
		tagReach = 0f;
		taggedVolume = 0f;
		lavaSpeedBoost = 1.15f;
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj5 = this + 104;
		obj5 = hashSet;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet2 = new HashSet<System.__Canon>();
		object obj6 = this + 112;
		obj6 = hashSet2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj7 = this + 120;
		obj7 = list;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj8 = this + 128;
		obj8 = dictionary;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 136;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		_0024BaiIGt = -1f;
		base._002Ector();
	}
}
