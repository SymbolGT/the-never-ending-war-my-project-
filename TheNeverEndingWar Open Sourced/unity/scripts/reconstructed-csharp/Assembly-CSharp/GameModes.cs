using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000190")]
public class GameModes : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000FA0")]
	private static GameModes _0024JGEADs;

	[Token(Token = "0x4000FA1")]
	public const byte _0024slUokr = 22;

	[Token(Token = "0x4000FA2")]
	public const int _0024CUzvlJ = 0;

	[Token(Token = "0x4000FA3")]
	public const int _0024AaKlrz = 1;

	[Token(Token = "0x4000FA4")]
	public const int _0024ZPtZjJ = 2;

	[Token(Token = "0x4000FA5")]
	[FieldOffset(Offset = "0x20")]
	public string[] titles;

	[Token(Token = "0x4000FA6")]
	[FieldOffset(Offset = "0x28")]
	public string[] shortTitles;

	[Token(Token = "0x4000FA7")]
	[FieldOffset(Offset = "0x30")]
	public string[] abouts;

	[Token(Token = "0x4000FA8")]
	[FieldOffset(Offset = "0x38")]
	public int[] onlyOnMap;

	[Token(Token = "0x4000FA9")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] modePads;

	[Token(Token = "0x4000FAA")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshPro[] modeLabels;

	[Token(Token = "0x4000FAB")]
	[FieldOffset(Offset = "0x50")]
	public Renderer[] modeLights;

	[Token(Token = "0x4000FAC")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 padSize;

	[Token(Token = "0x4000FAD")]
	[FieldOffset(Offset = "0x68")]
	public HillZone[] hills;

	[Token(Token = "0x4000FAE")]
	[FieldOffset(Offset = "0x70")]
	public int killLimit;

	[Token(Token = "0x4000FAF")]
	[FieldOffset(Offset = "0x74")]
	public int hillLimit;

	[Token(Token = "0x4000FB0")]
	[FieldOffset(Offset = "0x78")]
	public float captureTime;

	[Token(Token = "0x4000FB1")]
	[FieldOffset(Offset = "0x7C")]
	public float bannerTime;

	[Token(Token = "0x4000FB2")]
	[FieldOffset(Offset = "0x80")]
	public float townTime;

	[CompilerGenerated]
	[Token(Token = "0x4000FB3")]
	[FieldOffset(Offset = "0x84")]
	private int _0024TxPTxp;

	[CompilerGenerated]
	[Token(Token = "0x4000FB4")]
	[FieldOffset(Offset = "0x88")]
	private int _0024qaekZp;

	[CompilerGenerated]
	[Token(Token = "0x4000FB5")]
	[FieldOffset(Offset = "0x8C")]
	private int _0024mmkovw;

	[CompilerGenerated]
	[Token(Token = "0x4000FB6")]
	[FieldOffset(Offset = "0x90")]
	private float _0024HaNRLd;

	[CompilerGenerated]
	[Token(Token = "0x4000FB7")]
	[FieldOffset(Offset = "0x94")]
	private bool _0024GJIVcr;

	[Token(Token = "0x4000FB8")]
	[FieldOffset(Offset = "0x98")]
	public readonly int[] scores;

	[Token(Token = "0x4000FB9")]
	[FieldOffset(Offset = "0xA0")]
	public readonly int[] votes;

	[Token(Token = "0x4000FBA")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Dictionary<string, int> _0024TUgupD;

	[Token(Token = "0x4000FBB")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024rGsUdC;

	[Token(Token = "0x4000FBC")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024irqLsO;

	[Token(Token = "0x4000FBD")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024DDINac;

	[Token(Token = "0x4000FBE")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024ZRYxtq;

	[Token(Token = "0x4000FBF")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024gtIWNV;

	[Token(Token = "0x4000FC0")]
	[FieldOffset(Offset = "0xC8")]
	private MaterialPropertyBlock _0024pDWGUj;

	[Token(Token = "0x4000FC1")]
	[FieldOffset(Offset = "0xD0")]
	private readonly Transform[] _0024JnRunL;

	[Token(Token = "0x4000FC2")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024UaZOsn;

	[Token(Token = "0x4000FC3")]
	[FieldOffset(Offset = "0xDC")]
	private bool _0024yLBYgI;

	[Token(Token = "0x17000184")]
	public static GameModes _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0x19A4240", Offset = "0x19A0240", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (GameModes)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x19A4288", Offset = "0x19A0288", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000185")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x19A42E0", Offset = "0x19A02E0", Length = "0x8")]
		get
		{
			return _0024TxPTxp;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x19A42E8", Offset = "0x19A02E8", Length = "0x8")]
		private set
		{
			_0024TxPTxp = value;
		}
	}

	[Token(Token = "0x17000186")]
	public int _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0x19A42F0", Offset = "0x19A02F0", Length = "0x8")]
		get
		{
			return _0024qaekZp;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0x19A42F8", Offset = "0x19A02F8", Length = "0x8")]
		private set
		{
			_0024qaekZp = value;
		}
	}

	[Token(Token = "0x17000187")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0x19A4300", Offset = "0x19A0300", Length = "0x24")]
		get
		{
			float time = Time.time;
			float num = time - _0024irqLsO;
			return num < 0f;
		}
	}

	[Token(Token = "0x17000188")]
	public int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0x19A4324", Offset = "0x19A0324", Length = "0x8")]
		get
		{
			return _0024mmkovw;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0x19A432C", Offset = "0x19A032C", Length = "0x8")]
		private set
		{
			_0024mmkovw = value;
		}
	}

	[Token(Token = "0x17000189")]
	public float _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x19A4334", Offset = "0x19A0334", Length = "0x8")]
		get
		{
			return _0024HaNRLd;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x19A433C", Offset = "0x19A033C", Length = "0x8")]
		private set
		{
			_0024HaNRLd = value;
		}
	}

	[Token(Token = "0x1700018A")]
	public bool _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x19A4344", Offset = "0x19A0344", Length = "0x8")]
		get
		{
			return _0024GJIVcr;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x19A434C", Offset = "0x19A034C", Length = "0x8")]
		private set
		{
			_0024GJIVcr = value;
		}
	}

	[Token(Token = "0x1700018B")]
	public int _0024OrCBuW
	{
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x19A4354", Offset = "0x19A0354", Length = "0x8")]
		get
		{
			return _0024rGsUdC;
		}
	}

	[Token(Token = "0x1700018C")]
	public int _0024IVYkWz
	{
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x19A435C", Offset = "0x19A035C", Length = "0x58")]
		get
		{
			int[] array = votes;
			int num;
			if (votes != null)
			{
				if (array.Length < 1)
				{
					num = 0;
					goto IL_012a;
				}
				object obj = ~array.Length;
				object obj2 = array.Length & obj;
				object obj3 = array.Length & 0xFFFFFFFFL;
				object obj4 = votes + 32;
				num = 0;
				while (obj3 != null)
				{
					obj4 += 4;
					obj3--;
					num = obj4 + num;
					if ((nint)obj2 != 1)
					{
						continue;
					}
					goto IL_012a;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			return (int)ex2;
			IL_012a:
			return num;
		}
	}

	[Token(Token = "0x6000C6E")]
	[Address(RVA = "0x19A43B4", Offset = "0x19A03B4", Length = "0xA4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 200;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000C6F")]
	[Address(RVA = "0x19A4458", Offset = "0x19A0458", Length = "0xFC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD6208]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6210]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6218]
		object obj4 = 0;
		Action<int, int> _ = new Action<int, int>(this, (IntPtr)obj2);
		WarNet._0024lcpame += _;
		Action _2 = new Action(this, (IntPtr)obj4);
		RoomManager._0024OzKTqy += _2;
	}

	[Token(Token = "0x6000C70")]
	[Address(RVA = "0x19A4554", Offset = "0x19A0554", Length = "0xFC")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD6208]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6210]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6218]
		object obj4 = 0;
		Action<int, int> _ = new Action<int, int>(this, (IntPtr)obj2);
		WarNet._0024lcpame -= _;
		Action _2 = new Action(this, (IntPtr)obj4);
		RoomManager._0024OzKTqy -= _2;
	}

	[Token(Token = "0x6000C71")]
	[Address(RVA = "0x19A4650", Offset = "0x19A0650", Length = "0x2C")]
	private void _0024TyWGSE()
	{
		// not recovered: Method not found @26BF84C
		_0024rGsUdC = -1;
	}

	[Token(Token = "0x6000C72")]
	[Address(RVA = "0x19A467C", Offset = "0x19A067C", Length = "0x108")]
	private static string _0024bIcsRO()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		string text = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				return (string)(object)new NullReferenceException();
			}
			string text2 = ((PlayerNetwork)obj3)._0024RNniif;
			text = text2;
		}
		// not recovered: Unmanaged memory load: [3CD5148]
		object result = 0;
		bool flag3 = string.IsNullOrEmpty(text);
		bool flag4 = !flag3;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			return (string)result;
		}
		return text;
	}

	[Token(Token = "0x6000C73")]
	[Address(RVA = "0x19A4784", Offset = "0x19A0784", Length = "0x78")]
	public string _0024rmuYvm(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		object result;
		if (obj == null)
		{
			string[] array = titles;
			if (titles == null)
			{
				return (string)(object)new NullReferenceException();
			}
			object obj2 = titles + _1;
			object obj3 = array.Length - _1;
			bool flag2 = (nint)obj3 < 0;
			bool flag3 = obj3 == null;
			int num2 = array.Length ^ _1;
			object obj4 = array.Length ^ obj3;
			int num3 = num2 & obj4;
			bool flag4 = num3 < 0;
			result = obj2 + 32;
			bool flag5 = flag2 == flag4;
			object obj5 = !flag5;
			object obj6 = obj5 | flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				result = 0;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			result = 0;
		}
		return (string)result;
	}

	[Token(Token = "0x6000C74")]
	[Address(RVA = "0x19A47FC", Offset = "0x19A07FC", Length = "0x70")]
	public string _0024hPjZeE(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object result = 0;
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			string[] array = abouts;
			if (abouts != null)
			{
				object obj2 = abouts + _1;
				object obj3 = array.Length - _1;
				bool flag2 = (nint)obj3 < 0;
				bool flag3 = obj3 == null;
				int num2 = array.Length ^ _1;
				object obj4 = array.Length ^ obj3;
				int num3 = num2 & obj4;
				bool flag4 = num3 < 0;
				result = obj2 + 32;
				bool flag5 = flag2 == flag4;
				object obj5 = !flag5;
				object obj6 = obj5 | flag3;
				object obj7 = ~obj6;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					result = 0;
				}
			}
		}
		return (string)result;
	}

	[Token(Token = "0x6000C75")]
	[Address(RVA = "0x19A486C", Offset = "0x19A086C", Length = "0x168")]
	public unsafe string _0024YeKBhk()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X0_v20+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+10]
		object obj4 = 0 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		object obj6;
		if (obj5 != null)
		{
			obj6 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v86 @ X0_v20+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v89 @ X8_v21+10]
			obj6 = 0;
		}
		int[] array = scores;
		if (scores == null)
		{
			goto IL_014d;
		}
		bool flag2 = (nint)obj6 < array.Length;
		object obj8 = !flag2;
		if (obj8 == null)
		{
			object obj9 = (object)scores + obj6;
			int num = obj9 + 32;
			string text = ((int*)num)->ToString();
			int[] array2 = scores;
			if (scores == null)
			{
				goto IL_014d;
			}
			object obj10 = 1 - obj6;
			bool flag3 = (nint)obj10 < array2.Length;
			object obj11 = !flag3;
			if (obj11 == null)
			{
				object obj12 = (object)scores + obj10;
				// not recovered: Unmanaged memory load: [3CD6228]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CD6220]
				object obj14 = 0;
				int num2 = obj12 + 32;
				string text2 = ((int*)num2)->ToString();
				return (string)obj13 + text + (string)obj14 + text2;
			}
		}
		goto IL_015b;
		IL_015b:
		return (string)(object)new IndexOutOfRangeException();
		IL_014d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_015b;
	}

	[Token(Token = "0x6000C76")]
	[Address(RVA = "0x19A49D4", Offset = "0x19A09D4", Length = "0x78")]
	public string _0024ByBBgR(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		object result;
		if (obj == null)
		{
			string[] array = shortTitles;
			if (shortTitles == null)
			{
				return (string)(object)new NullReferenceException();
			}
			object obj2 = shortTitles + _1;
			object obj3 = array.Length - _1;
			bool flag2 = (nint)obj3 < 0;
			bool flag3 = obj3 == null;
			int num2 = array.Length ^ _1;
			object obj4 = array.Length ^ obj3;
			int num3 = num2 & obj4;
			bool flag4 = num3 < 0;
			result = obj2 + 32;
			bool flag5 = flag2 == flag4;
			object obj5 = !flag5;
			object obj6 = obj5 | flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				result = 0;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			result = 0;
		}
		return (string)result;
	}

	[Token(Token = "0x6000C77")]
	[Address(RVA = "0x19A4A4C", Offset = "0x19A0A4C", Length = "0x9C")]
	public void _0024fVCjSD(string _1, byte[] _2, int _3)
	{
		if (_3 >= 2)
		{
			if (_2 == null || _0024TUgupD == null)
			{
				NullReferenceException ex = new NullReferenceException();
				throw new IndexOutOfRangeException();
			}
			int value = _2[1] - 1;
			((Dictionary<System.__Canon, int>)(object)_0024TUgupD)[(System.__Canon)(object)_1] = value;
		}
	}

	[Token(Token = "0x6000C78")]
	[Address(RVA = "0x19A4AE8", Offset = "0x19A0AE8", Length = "0x1C8")]
	public unsafe void _0024iesTdb(Func<string, bool> _1)
	{
		if (votes != null)
		{
			NullReferenceException ex = null;
			int[] array = votes;
			Func<string, bool> func4 = default;
			Dictionary<System.__Canon, int>.Enumerator enumerator = default;
			object obj5 = default;
			object obj7 = default;
			NullReferenceException ex4 = default;
			Dictionary<System.__Canon, int>.Enumerator enumerator4 = default;
			object obj9 = default;
			OutOfMemoryException ex9 = default;
			object obj15 = default;
			Func<string, bool> func2 = default;
			while (true)
			{
				bool flag = (nint)ex < array.Length;
				object obj = !flag;
				bool flag2 = (nint)ex >= array.Length;
				NullReferenceException ex2 = ex;
				GameModes gameModes = this;
				Func<string, bool> func = func2;
				Func<string, bool> func3;
				Dictionary<System.__Canon, int>.Enumerator enumerator2;
				if (!flag2)
				{
					bool flag3 = (nint)ex < array.Length;
					obj = !flag3;
					if (obj == null)
					{
						object obj2 = (object)array + (object)ex;
						ex2 = (NullReferenceException)(ex + 1);
						_ = 0;
						bool flag4 = votes == null;
						object obj3 = !flag4;
						gameModes = this;
						func = func2;
						ex = ex2;
						array = votes;
						if (obj3 == null)
						{
							break;
						}
						continue;
					}
					IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
					func3 = func4;
					enumerator = (Dictionary<System.__Canon, int>.Enumerator)0;
					enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
					goto IL_0403;
				}
				if (gameModes._0024TUgupD == null)
				{
					break;
				}
				Dictionary<System.__Canon, int>.Enumerator enumerator3 = ((Dictionary<System.__Canon, int>)(object)gameModes._0024TUgupD).GetEnumerator();
				ex = (NullReferenceException)(&enumerator);
				Func<string, bool> func5;
				while (enumerator.MoveNext())
				{
					object obj4 = obj5 & 0x80000000L;
					bool flag5 = obj4 == null;
					object obj6 = !flag5;
					if (obj6 != null)
					{
						continue;
					}
					int[] array2 = gameModes.votes;
					bool flag6 = gameModes.votes == null;
					func3 = null;
					obj7 = 0;
					func5 = func4;
					func2 = null;
					ex4 = (NullReferenceException)(&enumerator);
					enumerator = enumerator4;
					enumerator2 = enumerator4;
					if (flag6)
					{
						goto IL_0403;
					}
					if ((nint)obj5 >= array2.Length)
					{
						continue;
					}
					bool flag7 = func == null;
					func3 = null;
					obj7 = 0;
					func5 = func4;
					func2 = null;
					ex4 = (NullReferenceException)(&enumerator);
					enumerator = enumerator4;
					enumerator2 = enumerator4;
					if (flag7)
					{
						goto IL_0411;
					}
					// not recovered: Indirect call: [v68 @ X19_v14 (System.Func`2<System.String, System.Boolean>)+18] (should have been resolved before IL gen)
					object obj8 = obj9 & 1;
					if (obj8 == null)
					{
						continue;
					}
					int[] array3 = gameModes.votes;
					bool flag8 = gameModes.votes == null;
					func3 = null;
					obj7 = 0;
					func5 = func4;
					func2 = func4;
					ex4 = (NullReferenceException)(&enumerator);
					enumerator = enumerator4;
					enumerator2 = enumerator4;
					if (!flag8)
					{
						ex = (NullReferenceException)array3.Length;
						bool flag9 = (nint)obj5 < array3.Length;
						object obj10 = !flag9;
						func3 = null;
						obj7 = 0;
						func5 = func4;
						func2 = func4;
						ex4 = (NullReferenceException)(&enumerator);
						enumerator = enumerator4;
						enumerator2 = enumerator4;
						if (obj10 == null)
						{
							object obj11 = obj5 & 0xFFFFFFFFL;
							object obj12 = (object)gameModes.votes + obj11;
							// not recovered: Unmanaged memory load: [v210 @ X8_v20+20]
							ex = (NullReferenceException)((nint)0 + (nint)1);
							continue;
						}
						goto IL_041f;
					}
					goto IL_042d;
				}
				// not recovered: Method not found @27AFA94
				func3 = null;
				obj7 = 0;
				func5 = func4;
				func2 = null;
				ex4 = (NullReferenceException)(&enumerator);
				NullReferenceException ex5 = (NullReferenceException)(&enumerator);
				enumerator2 = enumerator4;
				goto IL_03b0;
				IL_0411:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_041f;
				IL_042d:
				ex5 = new NullReferenceException();
				goto IL_043b;
				IL_05c1:
				// not recovered: Method not found @15D4A28
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
				IL_041f:
				IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
				goto IL_042d;
				IL_03b0:
				bool flag10 = func3 == null;
				object obj13 = !flag10;
				if (obj13 == null)
				{
					return;
				}
				goto IL_043b;
				IL_043b:
				// not recovered: Method not found @186C100
				object obj14;
				OutOfMemoryException ex8;
				if ((nint)func2 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					func3 = (Func<string, bool>)1;
					obj14 = obj7;
				}
				else
				{
					bool flag11 = (nint)func2 != 1;
					ex8 = ex9;
					if (flag11)
					{
						goto IL_05c1;
					}
					// not recovered: Method not found @3AE3D70
					obj14 = obj15;
					// not recovered: Method not found @3AE3D80
					obj7 = obj15;
				}
				// not recovered: Method not found @27AFA94
				bool flag12 = obj14 == null;
				func2 = null;
				ex5 = ex4;
				if (flag12)
				{
					goto IL_03b0;
				}
				OutOfMemoryException ex10 = new OutOfMemoryException();
				func2 = null;
				ex8 = ex10;
				goto IL_05c1;
				IL_0403:
				NullReferenceException ex11 = new NullReferenceException();
				goto IL_0411;
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000C79")]
	[Address(RVA = "0x19A4CB0", Offset = "0x19A0CB0", Length = "0x40")]
	public bool _0024zRzbjN(int _1, int _2)
	{
		int[] array = onlyOnMap;
		if (onlyOnMap != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			if (array.Length > _1)
			{
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 == null)
				{
					object obj5 = onlyOnMap + _1;
					// not recovered: Unmanaged memory load: [v70 @ X8_v2+20]
					if ((nint)0 >= (nint)0)
					{
						// not recovered: Unmanaged memory load: [v70 @ X8_v2+20]
						object obj6 = -_2;
						return obj6 == null;
					}
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
		}
		return true;
	}

	[Token(Token = "0x6000C7A")]
	[Address(RVA = "0x19A4CF0", Offset = "0x19A0CF0", Length = "0x1E4")]
	public int _0024ybevpS(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5AF8]
		object obj2 = 0;
		List<int> list = new List<int>();
		int[] array = votes;
		bool flag = votes == null;
		object obj3 = 66646016;
		if (flag)
		{
			goto IL_060b;
		}
		// not recovered: Unmanaged memory load: [3CD57B0]
		obj3 = 0;
		object obj5 = default;
		object obj4 = obj5;
		int[] array3 = default;
		int[] array2 = array3;
		int num = -1;
		int num2 = (int)obj2;
		int[] array4 = votes;
		object obj6 = 8;
		while (true)
		{
			int num3 = array4.Length;
			object obj7 = obj6 - 8;
			bool flag2 = (nint)obj7 < array4.Length;
			object obj8 = !flag2;
			bool flag3 = (nint)obj7 >= array4.Length;
			obj5 = obj4;
			array3 = array2;
			array = array4;
			obj = obj6;
			if (flag3)
			{
				break;
			}
			int[] array5 = onlyOnMap;
			if (onlyOnMap != null)
			{
				obj4 = array5.Length;
				if ((nint)obj7 < array5.Length)
				{
					bool flag4 = (nint)obj7 < array5.Length;
					object obj9 = !flag4;
					if (obj9 != null)
					{
						goto IL_0696;
					}
					// not recovered: Unmanaged memory load: [v150 @ X11_v7 (System.Int32[])+v180 @ X23_v8*4]
					array5 = (int[])0;
					// not recovered: Unmanaged memory load: [v150 @ X11_v7 (System.Int32[])+v180 @ X23_v8*4]
					object obj10 = 0 & 0x80000000L;
					bool flag5 = obj10 == null;
					object obj11 = !flag5;
					if (obj11 == null)
					{
						// not recovered: Unmanaged memory load: [v150 @ X11_v7 (System.Int32[])+v180 @ X23_v8*4]
						bool flag6 = (nint)0 < (nint)_1;
						obj8 = !flag6;
						// not recovered: Unmanaged memory load: [v150 @ X11_v7 (System.Int32[])+v180 @ X23_v8*4]
						flag3 = (nint)0 != _1;
						obj5 = array5.Length;
						// not recovered: Unmanaged memory load: [v150 @ X11_v7 (System.Int32[])+v180 @ X23_v8*4]
						array3 = (int[])0;
						if (flag3)
						{
							goto IL_05a7;
						}
					}
				}
			}
			bool flag7 = (nint)obj7 < num3;
			object obj12 = !flag7;
			object obj14;
			bool flag12;
			if (obj12 == null)
			{
				// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
				bool flag8 = (nint)0 < (nint)num;
				obj8 = !flag8;
				// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
				flag3 = (nint)0 < (nint)num;
				obj5 = obj4;
				array3 = array5;
				if (flag3)
				{
					goto IL_05a7;
				}
				// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
				flag3 = (nint)0 <= (nint)num;
				if (!flag3)
				{
					bool flag9 = list == null;
					obj5 = obj4;
					array3 = array5;
					array = array4;
					obj = obj6;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj13 = (nint)0 + (nint)1;
						_ = 0;
						array = votes;
						bool flag10 = votes == null;
						obj5 = obj4;
						array3 = array5;
						obj = obj6;
						if (!flag10)
						{
							bool flag11 = (nint)obj7 < array.Length;
							obj14 = !flag11;
							flag12 = (byte)(int)(~obj14) != 0;
							array4 = votes;
							if (flag12)
							{
								goto IL_03d6;
							}
							goto IL_0696;
						}
					}
				}
				else
				{
					num3 = array4.Length;
					bool flag13 = (nint)obj7 < array4.Length;
					obj14 = !flag13;
					if (obj14 != null)
					{
						goto IL_0696;
					}
					bool flag14 = list == null;
					flag12 = flag3;
					obj8 = obj14;
					obj5 = obj4;
					array3 = array5;
					array = array4;
					obj = obj6;
					if (!flag14)
					{
						goto IL_03d6;
					}
				}
				goto IL_060b;
			}
			goto IL_0696;
			IL_0696:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (int)ex;
			IL_05a7:
			array = votes;
			obj = obj6 + 1;
			bool flag15 = votes == null;
			object obj15 = !flag15;
			obj4 = obj5;
			array2 = array3;
			array4 = votes;
			obj6 = obj;
			if (obj15 != null)
			{
				continue;
			}
			goto IL_060b;
			IL_03d6:
			// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
			obj7 = 0;
			array = (int[])obj3;
			// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]
			num3 = (int)((nint)0 + (nint)1);
			// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
			bool flag16 = (nint)0 == 0;
			flag3 = flag12;
			obj8 = obj14;
			obj5 = obj4;
			array3 = array5;
			obj = obj6;
			if (!flag16)
			{
				// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X9_v6+18]
				array3 = (int[])0;
				// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X9_v6+18]
				bool flag17 = num4 < 0;
				obj8 = !flag17;
				if (obj8 == null)
				{
					// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
					object obj16 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v68 @ X9_v6+18]
					bool flag18 = num5 < 0;
					obj8 = !flag18;
					if (obj8 != null)
					{
						goto IL_0696;
					}
					// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+10]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
					object obj17 = num6 + 0;
					obj7 = obj6 - 8;
					flag3 = flag12;
					obj5 = obj4;
					// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
					num = 0;
				}
				else
				{
					num2 = obj6 - 8;
					list.AddWithResize(num2);
					flag3 = flag12;
					obj5 = obj4;
					// not recovered: Unmanaged memory load: [v391 @ X8_v10 (System.Int32[])+v180 @ X23_v8*4]
					num = 0;
				}
				goto IL_05a7;
			}
			goto IL_060b;
		}
		goto IL_0619;
		IL_060b:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0619;
		IL_0619:
		if (list != null)
		{
			// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v49 @ X0_v3 (System.Collections.Generic.List`1<System.Int32>)+18]
				int index = UnityEngine.Random.Range(0, 0);
				return list[index];
			}
			return 0;
		}
		goto IL_060b;
	}

	[Token(Token = "0x6000C7B")]
	[Address(RVA = "0x19A4ED4", Offset = "0x19A0ED4", Length = "0x150")]
	public void _0024hxiOuc(int _1)
	{
		string[] array = titles;
		if (titles != null)
		{
			int num = array.Length - 1;
			object obj = _1 - num;
			bool flag = (nint)obj < 0;
			int num2 = _1 ^ num;
			int num3 = _1 ^ obj;
			int num4 = num2 & num3;
			bool flag2 = num4 < 0;
			bool flag3 = flag == flag2;
			object obj2 = !flag3;
			object obj3 = ~obj2;
			int num5 = ((obj3 != null) ? num : _1);
			bool flag4 = _1 < 0;
			int num6 = _1 ^ _1;
			int num7 = _1 & num6;
			bool flag5 = num7 < 0;
			bool flag6 = flag4 == flag5;
			object obj4 = !flag6;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				num5 = 0;
			}
			_0024TxPTxp = num5;
			if (scores != null)
			{
				int[] array2 = default;
				array2[0] = 0;
				if (scores != null)
				{
					int[] array3 = default;
					array3[1] = 0;
					_0024HaNRLd = 0f;
					_0024GJIVcr = false;
					_0024gtIWNV = 0f;
					_0024qaekZp = -2;
					_0024irqLsO = 0f;
					if (_0024TxPTxp != 2)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD6238]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v203 @ X9_v9+98]
					object obj8 = 0;
					if (!(UnityEngine.Object)obj8)
					{
						return;
					}
					object obj9 = obj6;
					// not recovered: Unmanaged memory load: [v220 @ X8_v19+98]
					object obj10 = 0;
					if (obj10 != null)
					{
						((Traitors)obj10)._0024MSXrjR();
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C7C")]
	[Address(RVA = "0x19A5024", Offset = "0x19A1024", Length = "0x14")]
	public float _0024ihPMkp(float _1)
	{
		if (_0024TxPTxp == 2)
		{
		}
		return townTime;
	}

	[Token(Token = "0x6000C7D")]
	[Address(RVA = "0x19A5038", Offset = "0x19A1038", Length = "0x34")]
	public void _0024TdJmZy()
	{
		// not recovered: Method not found @26BF84C
		_0024yLBYgI = false;
		_0024rGsUdC = -1;
		_0024UaZOsn = 0f;
	}

	[Token(Token = "0x6000C7E")]
	[Address(RVA = "0x19A506C", Offset = "0x19A106C", Length = "0x28")]
	public void _0024AhDRrh(int _1)
	{
		_0024qaekZp = _1;
		float time = Time.time;
		float num = time + bannerTime;
		_0024irqLsO = num;
	}

	[Token(Token = "0x6000C7F")]
	[Address(RVA = "0x19A5094", Offset = "0x19A1094", Length = "0x58")]
	public int _0024lnRWvQ()
	{
		if (_0024TxPTxp == 2)
		{
			return 0;
		}
		int[] array = scores;
		if (scores != null)
		{
			if (array.Length != 0 && array.Length != 1)
			{
				object obj = array[0] - array[1];
				bool flag = (nint)obj < 0;
				bool flag2 = obj == null;
				int num = array[0] ^ array[1];
				int num2 = array[0] ^ obj;
				int num3 = num & num2;
				bool flag3 = num3 < 0;
				if (array[0] == array[1])
				{
					return -1;
				}
				bool flag4 = flag == flag3;
				object obj2 = !flag4;
				return (obj2 | flag2) ? 1 : 0;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (int)ex2;
	}

	[Token(Token = "0x6000C80")]
	[Address(RVA = "0x19A50EC", Offset = "0x19A10EC", Length = "0x154")]
	private void _0024VeyRBt(int _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v60 @ X21_v4 (UnityEngine.Object)+130]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v60 @ X21_v4 (UnityEngine.Object)+110]
			if ((nint)0 != 1 || _1 == _2)
			{
				return;
			}
			bool flag = _1 < 1;
			object obj5 = !flag;
			object obj6 = _1 - 1;
			bool flag2 = obj6 == null;
			object obj7 = !flag2;
			object obj8 = obj5 & obj7;
			if (obj8 != null)
			{
				return;
			}
			bool flag3 = _0024TxPTxp == 0;
			object obj9 = !flag3;
			if (obj9 != null)
			{
				return;
			}
			int[] array = scores;
			if (scores != null)
			{
				bool flag4 = array.Length < _1;
				object obj10 = !flag4;
				object obj11 = array.Length - _1;
				bool flag5 = obj11 == null;
				object obj12 = ~obj10;
				object obj13 = obj12 | flag5;
				if (obj13 == null)
				{
					object obj14 = scores + _1;
					// not recovered: Unmanaged memory load: [v240 @ X8_v16+20]
					object obj15 = (nint)0 + (nint)1;
					((MapVote)obj3)._0024zbKrHR();
					int[] array2 = scores;
					if (scores == null)
					{
						goto IL_02c2;
					}
					bool flag6 = array2.Length < _1;
					object obj16 = !flag6;
					object obj17 = array2.Length - _1;
					bool flag7 = obj17 == null;
					object obj18 = ~obj16;
					object obj19 = obj18 | flag7;
					if (obj19 == null)
					{
						object obj20 = scores + _1;
						// not recovered: Unmanaged memory load: [v244 @ X8_v18+20]
						if ((nint)0 >= (nint)killLimit)
						{
							((MapVote)obj3)._0024BPZROg(_1);
						}
						return;
					}
				}
				goto IL_02d0;
			}
		}
		goto IL_02c2;
		IL_02d0:
		throw new IndexOutOfRangeException();
		IL_02c2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02d0;
	}

	[Token(Token = "0x6000C81")]
	[Address(RVA = "0x19A5240", Offset = "0x19A1240", Length = "0xAA0")]
	public unsafe void _0024jSfytL(bool _1, int _2, int _3)
	{
		int num = default;
		_0024XKlEqu(num);
		float time = Time.time;
		bool flag = time < _0024UaZOsn;
		int num2 = num;
		double num3 = _0024UaZOsn;
		int num5 = default;
		if (!flag)
		{
			float time2 = Time.time;
			// not recovered: Unmanaged memory load: [A1DDC8]
			num3 = 0.0;
			float num4 = time2;
			// not recovered: Unmanaged memory load: [A1DDC8]
			time = num4 + 0f;
			_0024UaZOsn = time;
			_0024GjEKxJ(num5);
			num2 = num5;
		}
		HillZone[] array = hills;
		int num6 = (int)(num & 0x80000000L);
		bool flag2 = num6 == 0;
		object obj = !flag2;
		UnityEngine.Object obj2 = null;
		if (obj == null)
		{
			bool flag3 = hills == null;
			obj2 = null;
			if (!flag3)
			{
				if (array.Length > num)
				{
					object obj3 = hills + num;
					// not recovered: Unmanaged memory load: [v122 @ X8_v133+20]
					obj2 = (UnityEngine.Object)0;
				}
				else
				{
					obj2 = null;
				}
			}
		}
		bool flag4 = num5 != 1;
		bool flag9;
		HillZone[] array2;
		bool flag10;
		bool flag8;
		bool flag7;
		if (!flag4)
		{
			flag4 = _0024TxPTxp != 1;
			if (!flag4)
			{
				bool flag5 = obj2;
				array = hills;
				bool flag6 = hills == null;
				object obj4 = !flag6;
				flag7 = true;
				num2 = 0;
				flag8 = flag5;
				if (obj4 != null)
				{
					goto IL_01fd;
				}
				flag9 = true;
				array2 = hills;
				flag10 = flag5;
				goto IL_1e12;
			}
		}
		bool flag11 = array == null;
		flag7 = false;
		flag8 = false;
		flag9 = false;
		array2 = array;
		flag10 = false;
		if (!flag11)
		{
			goto IL_01fd;
		}
		goto IL_1e12;
		IL_1ba4:
		int[] array3 = scores;
		bool flag12 = scores == null;
		int num7 = (int)scores;
		int num8;
		object obj8;
		bool flag13;
		if (!flag12)
		{
			flag13 = (byte)array3.Length != 0;
			bool flag14 = num8 < array3.Length;
			object obj5 = !flag14;
			num7 = (int)scores;
			if (obj5 != null)
			{
				goto IL_1c8b;
			}
			object obj6 = scores + num8;
			num7 = hillLimit;
			// not recovered: Unmanaged memory load: [v2127 @ X8_v96+20]
			if ((nint)0 < (nint)hillLimit)
			{
				return;
			}
			object obj7 = obj8;
			// not recovered: Unmanaged memory load: [v2181 @ X8_v100+98]
			object obj9 = 0;
			if (obj9 != null)
			{
				((MapVote)obj9)._0024BPZROg(_0024mmkovw);
				return;
			}
		}
		goto IL_1c99;
		IL_1cfc:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1d0a;
		IL_1ced:
		// not recovered: Method not found @186C100
		goto IL_1cfc;
		IL_1cdf:
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_1ced;
		IL_1cd1:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_1cdf;
		IL_26b2:
		bool flag15;
		_0024GJIVcr = flag15;
		bool flag16 = num8 < 0;
		bool flag17 = flag16 || flag15;
		_0024mmkovw = num8;
		bool flag18 = !flag17;
		object obj10 = !flag18;
		double num10 = default;
		double num9 = num10;
		double num12 = default;
		double num11 = num12;
		double num14 = default;
		double num13 = num14;
		bool flag20;
		bool flag19 = flag20;
		bool flag22 = default;
		bool flag21 = flag22;
		double num16 = default;
		double num15 = num16;
		bool flag23 = flag16;
		object obj12;
		object obj11 = obj12;
		bool flag24 = flag17;
		int num17;
		flag13 = (byte)num17 != 0;
		if (obj10 == null)
		{
			goto IL_18c4;
		}
		goto IL_1977;
		IL_18c4:
		num3 = _0024gtIWNV;
		double num18 = (double)_0024gtIWNV + 0.25;
		_0024gtIWNV = (float)num18;
		bool flag25 = !(num18 < 1.0);
		num9 = num10;
		num11 = num12;
		num13 = num14;
		flag19 = flag20;
		flag21 = flag22;
		num15 = num16;
		flag23 = flag16;
		obj11 = obj12;
		flag24 = flag17;
		flag13 = (byte)num17 != 0;
		time = 1f;
		num8 = num17;
		if (!flag25)
		{
			goto IL_1977;
		}
		double num19 = num18;
		while (true)
		{
			num18 = num19 + -1.0;
			int[] array4 = scores;
			_0024gtIWNV = (float)num18;
			bool flag26 = scores == null;
			flag19 = flag20;
			num7 = (flag17 ? 1 : 0);
			flag13 = (byte)num17 != 0;
			num3 = -1.0;
			time = 1f;
			if (flag26)
			{
				break;
			}
			num7 = _0024mmkovw;
			flag13 = (byte)array4.Length != 0;
			bool flag27 = _0024mmkovw < array4.Length;
			object obj13 = !flag27;
			flag19 = flag20;
			num3 = -1.0;
			time = 1f;
			if (obj13 != null)
			{
				goto IL_1c8b;
			}
			object obj14 = scores + _0024mmkovw;
			// not recovered: Unmanaged memory load: [v1832 @ X8_v115+20]
			flag24 = (byte)((nuint)0u + (nuint)1u) != 0;
			num18 = _0024gtIWNV;
			bool flag28 = !((double)_0024gtIWNV < 1.0);
			flag19 = flag20;
			num3 = -1.0;
			time = 1f;
			num19 = _0024gtIWNV;
			flag17 = flag24;
			num17 = array4.Length;
			if (flag28)
			{
				continue;
			}
			goto IL_2640;
		}
		goto IL_1c99;
		IL_1f2d:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj15 = 0;
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v1365 @ X0_v31+98]
		object obj17 = 0;
		UnityEngine.Object obj18 = (UnityEngine.Object)obj17;
		bool flag29 = (UnityEngine.Object)obj17;
		bool flag30 = !flag29;
		object obj19 = 0;
		num2 = 0;
		flag8 = false;
		if (flag30)
		{
			goto IL_1369;
		}
		bool flag31 = obj17 == null;
		obj19 = 0;
		num2 = 0;
		num3 = 0.25;
		Vector3 vector;
		time = (float)vector;
		flag8 = false;
		float num20;
		bool flag35;
		bool flag36;
		if (!flag31)
		{
			// not recovered: Unmanaged memory load: [v788 @ X21_v8 (UnityEngine.Object)+50]
			object obj20 = 0;
			// not recovered: Unmanaged memory load: [v788 @ X21_v8 (UnityEngine.Object)+50]
			bool flag32 = (nint)0 == 0;
			obj19 = 0;
			num2 = 0;
			num3 = 0.25;
			time = (float)vector;
			flag8 = false;
			if (!flag32)
			{
				object obj21 = obj20;
				// not recovered: Unmanaged memory load: [3CD5130]
				flag13 = false;
				// not recovered: Unmanaged memory load: [v1520 @ X8_v32+126]
				num7 = 0;
				// not recovered: Unmanaged memory load: [v1520 @ X8_v32+126]
				if ((nint)0 == 0)
				{
					goto IL_0697;
				}
				// not recovered: Unmanaged memory load: [v1520 @ X8_v32+90]
				bool flag33 = (byte)((nuint)0u + (nuint)8u) != 0;
				bool flag34 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1646 @ X10_v32 (System.Boolean)-8]
					flag19 = false;
					// not recovered: Unmanaged memory load: [v1646 @ X10_v32 (System.Boolean)-8]
					num20 = 0f - (float)(((bool*)(flag13 ? 1 : 0))->m_value ? 1 : 0);
					flag35 = num20 < 0f;
					// not recovered: Unmanaged memory load: [v1646 @ X10_v32 (System.Boolean)-8]
					if ((nint)0 == (((bool*)(flag13 ? 1 : 0))->m_value ? 1 : 0))
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1520 @ X8_v32+126]
					num7 = (int)(-1);
					num20 = (float)num7 - 1f;
					flag35 = num20 < 0f;
					flag36 = num20 == 0f;
					flag13 = (byte)((flag33 ? 1u : 0u) + 16u) != 0;
					flag4 = num7 != 1;
					flag33 = flag13;
					flag34 = flag4;
					if (flag4)
					{
						continue;
					}
					goto IL_0697;
				}
				num7 = (((bool*)(flag33 ? 1 : 0))->m_value ? 1 : 0);
				object obj22 = obj21 + ((bool*)(flag33 ? 1 : 0))->m_value;
				object obj23 = obj22 + 304;
				flag13 = flag33;
				flag4 = flag34;
				goto IL_1fba;
			}
		}
		goto IL_1c99;
		IL_04aa:
		flag7 = false;
		array = (HillZone[])1;
		int num21 = 0;
		goto IL_1f2d;
		IL_1cc3:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1cd1;
		IL_01fd:
		flag4 = array.Length < 1;
		flag9 = flag7;
		array2 = array;
		flag10 = flag8;
		object obj27;
		object obj25;
		object obj26;
		if (!flag4)
		{
			object obj24 = array.Length & 0xFFFFFFFFL;
			// not recovered: Unmanaged memory load: [3CD47C0]
			obj25 = 0;
			obj26 = array + 32;
			obj27 = 0;
			num21 = num;
			while (true)
			{
				bool flag37 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24);
				object obj28 = !flag37;
				obj19 = 0;
				if (obj28 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1478 @ X28_v3+v1479 @ X26_v3*8]
				num21 = 0;
				bool flag38 = !flag7;
				object obj29 = !flag38;
				if (obj29 == null)
				{
					flag7 = true;
				}
				bool flag39 = (UnityEngine.Object)num21;
				bool flag40 = !flag39;
				num2 = 0;
				if (!flag40)
				{
					bool flag41 = (UnityEngine.Object)num21 == obj2;
					bool flag42 = num21 == 0;
					obj19 = 0;
					num5 = 0;
					num2 = (int)obj2;
					if (flag42)
					{
						goto IL_1c99;
					}
					time = _0024HaNRLd;
					object obj30 = flag8 & flag41;
					num5 = _0024mmkovw;
					bool flag43 = (byte)(obj30 & 1) != 0;
					((HillZone)num21)._0024UaZOsn(flag43, _0024mmkovw, _0024HaNRLd, _0024GJIVcr);
					num2 = (flag43 ? 1 : 0);
				}
				obj24 = array.Length;
				obj27++;
				flag4 = (nint)obj27 < array.Length;
				if (flag4)
				{
					continue;
				}
				goto IL_039c;
			}
			goto IL_1c8b;
		}
		goto IL_1e12;
		IL_1ca7:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1cb5;
		IL_1c99:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_1ca7;
		IL_21fc:
		OutOfMemoryException ex7 = default;
		bool flag44 = ex7 == null;
		object obj31 = !flag44;
		if (obj31 != null)
		{
			goto IL_1cdf;
		}
		object obj32 = default;
		bool flag45 = obj32 == null;
		object obj33 = !flag45;
		ex2 = ex7;
		object obj34;
		if (obj33 == null)
		{
			if ((nint)obj34 != 17)
			{
				bool flag46 = obj34 == null;
				object obj35 = !flag46;
				if (obj35 != null)
				{
					return;
				}
			}
			goto IL_1369;
		}
		goto IL_1ced;
		IL_2640:
		object obj36 = obj8;
		// not recovered: Unmanaged memory load: [v1949 @ X8_v106+98]
		object obj37 = 0;
		bool flag47 = obj37 == null;
		num7 = (flag24 ? 1 : 0);
		if (!flag47)
		{
			((MapVote)obj37)._0024zbKrHR();
			num8 = _0024mmkovw;
			int num22 = (int)(_0024mmkovw & 0x80000000L);
			bool flag48 = num22 == 0;
			object obj38 = !flag48;
			num2 = 0;
			if (obj38 == null)
			{
				goto IL_1ba4;
			}
			return;
		}
		goto IL_1c99;
		IL_225d:
		// not recovered: Unmanaged memory load: [v1900 @ X0_v8+8]
		num2 = 0;
		// not recovered: Indirect call: [v1900 @ X0_v8] (should have been resolved before IL gen)
		goto IL_21fc;
		IL_22f0:
		flag19 = _0024GJIVcr;
		if (~(_0024GJIVcr ? 1u : 0u) == 0)
		{
			_0024GJIVcr = false;
			_0024mmkovw = (flag13 ? 1 : 0);
			object obj39 = (flag13 ? 1 : 0) & 0x80000000L;
			bool flag49 = obj39 == null;
			object obj40 = !flag49;
			flag24 = flag15;
			if (obj40 == null)
			{
				flag20 = true;
				flag17 = flag15;
				num17 = (flag13 ? 1 : 0);
				goto IL_18c4;
			}
			goto IL_2640;
		}
		if ((flag13 ? 1 : 0) == num8)
		{
			goto IL_17df;
		}
		flag20 = true;
		num17 = (flag13 ? 1 : 0);
		num8 = (flag13 ? 1 : 0);
		goto IL_26b2;
		IL_0ef0:
		throw new NullReferenceException();
		IL_0fe8:
		// not recovered: Method not found @186D9C8
		num5 = 0;
		goto IL_225d;
		IL_039c:
		flag9 = true;
		array2 = array;
		flag10 = flag8;
		goto IL_1e12;
		IL_1cb5:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_1cc3;
		IL_1e12:
		object obj41 = _1 & flag10;
		object obj42 = obj41 & 1;
		if (obj42 == null)
		{
			return;
		}
		float time3 = Time.time;
		num20 = time3 - _0024ZRYxtq;
		flag35 = time3 < _0024ZRYxtq;
		flag36 = num20 == 0f;
		if (flag35)
		{
			return;
		}
		float time4 = Time.time;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj43 = 0;
		vector = (Vector3)((double)time4 + 0.25);
		_0024ZRYxtq = (float)vector;
		object obj44 = obj43;
		// not recovered: Unmanaged memory load: [v1021 @ X0_v21+98]
		object obj45 = 0;
		// not recovered: Unmanaged memory load: [3F8F28E]
		num7 = 0;
		UnityEngine.Object obj46 = (UnityEngine.Object)obj45;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj47 = 0;
		object obj48 = obj47;
		// not recovered: Unmanaged memory load: [v1081 @ X8_v23+98]
		object obj49 = 0;
		UnityEngine.Object obj50 = (UnityEngine.Object)obj49;
		bool flag50 = !flag9;
		object obj51 = !flag50;
		if (obj51 == null)
		{
		}
		if ((bool)(UnityEngine.Object)obj49)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj52 = 0;
			object obj53 = obj52;
			// not recovered: Unmanaged memory load: [v1255 @ X0_v88+98]
			object obj54 = 0;
			// not recovered: Unmanaged memory load: [v1343 @ X8_v60+10]
			object obj55 = 0 & 0x80000000L;
			bool flag51 = obj55 == null;
			object obj56 = !flag51;
			if (obj56 == null)
			{
				// not recovered: Unmanaged memory load: [3CD5540]
				num21 = 0;
				int value = ((int*)num21)->m_value;
				// not recovered: Unmanaged memory load: [v1453 @ X0_v93 (System.Int32)+98]
				object obj57 = 0;
				// not recovered: Unmanaged memory load: [v1455 @ X8_v66+14]
				if ((nint)0 == 0)
				{
					if ((bool)(UnityEngine.Object)obj45)
					{
						bool flag52 = obj45 == null;
						obj19 = 0;
						flag7 = false;
						array = array2;
						num2 = 0;
						num3 = 0.25;
						time = (float)vector;
						if (flag52)
						{
							goto IL_1c99;
						}
						// not recovered: Unmanaged memory load: [v790 @ X21_v5 (UnityEngine.Object)+E0]
						bool flag53 = (nint)0 == 0;
						object obj58 = !flag53;
						if (obj58 != null)
						{
							goto IL_04aa;
						}
					}
					bool flag54 = obj49 == null;
					obj19 = 0;
					flag7 = false;
					array = array2;
					num2 = 0;
					num3 = 0.25;
					time = (float)vector;
					if (!flag54)
					{
						// not recovered: Unmanaged memory load: [v798 @ X22_v6 (UnityEngine.Object)+20]
						bool flag55 = (nint)0 == 0;
						obj19 = 0;
						flag7 = false;
						array = array2;
						num2 = 0;
						num3 = 0.25;
						time = (float)vector;
						if (!flag55)
						{
							// not recovered: Unmanaged memory load: [v798 @ X22_v6 (UnityEngine.Object)+20]
							Transform transform = ((Component)0).transform;
							bool flag56 = (object)transform == null;
							obj19 = 0;
							flag7 = false;
							array = array2;
							num2 = 0;
							num3 = 0.25;
							time = (float)vector;
							if (!flag56)
							{
								Vector3 position = transform.position;
								bool flag57 = (object)obj2 == null;
								obj19 = 0;
								flag7 = false;
								array = array2;
								num2 = 0;
								num3 = 0.25;
								time = (float)vector;
								if (!flag57)
								{
									if (!((HillZone)obj2)._0024pDWGUj(vector))
									{
										goto IL_04aa;
									}
									// not recovered: Method not found @19B713C
									object obj59 = default;
									flag35 = (nint)obj59 < 0;
									flag36 = obj59 == null;
									flag4 = !flag36;
									flag7 = flag36;
									array = (HillZone[])1;
									num20 = (float)obj59;
									num21 = (flag4 ? 1 : 0);
									goto IL_1f2d;
								}
							}
						}
					}
					goto IL_1c99;
				}
				goto IL_04aa;
			}
		}
		flag7 = false;
		array = null;
		num21 = 0;
		goto IL_1f2d;
		IL_17df:
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Unmanaged memory load: [A1DFD4]
		num3 = 0.0;
		float num23 = time;
		// not recovered: Unmanaged memory load: [A1DFD4]
		float num24 = num23 - 0f;
		bool flag58 = num24 < 0f;
		bool flag59 = num24 == 0f;
		float num25 = time;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj60 = num25 ^ 0;
		object obj61 = time ^ num24;
		object obj62 = obj60 & obj61;
		bool flag60 = (nint)obj62 < 0;
		bool flag61 = flag58 == flag60;
		obj12 = !flag59;
		bool flag62 = (byte)((flag61 & obj12) ? 1 : 0) != 0;
		flag20 = flag62;
		num17 = num8;
		goto IL_26b2;
		IL_1d0a:
		NullReferenceException ex9 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj32 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj63 = default;
			ex7 = (OutOfMemoryException)obj63;
		}
		obj34 = 0;
		goto IL_26fc;
		IL_1369:
		bool flag63 = (flag7 ? 1 : 0) < (false ? 1 : 0);
		bool flag64 = !flag7;
		object obj64 = flag7 ^ flag7;
		object obj65 = flag7 & obj64;
		bool flag65 = (nint)obj65 < 0;
		time = _0024HaNRLd;
		bool flag66 = flag63 == flag65;
		object obj66 = !flag64;
		object obj67 = flag66 & obj66;
		flag16 = (byte)(int)(~obj67) != 0;
		bool flag67;
		bool flag68;
		bool flag69;
		if (!flag16)
		{
			flag67 = num21 < 0;
			flag68 = num21 == 0;
			int num26 = num21 ^ num21;
			int num27 = num21 & num26;
			flag69 = num27 < 0;
		}
		else
		{
			flag69 = false;
			flag68 = true;
			flag67 = false;
		}
		num8 = _0024mmkovw;
		// not recovered: Unmanaged memory load: [3CD4900]
		obj8 = 0;
		bool flag70 = flag67 == flag69;
		obj12 = !flag68;
		flag15 = (byte)((flag70 & obj12) ? 1 : 0) != 0;
		bool flag71 = flag67 == flag69;
		object obj68 = !flag71;
		object obj69 = obj68 | flag68;
		if (obj69 == null)
		{
			flag13 = _0024GJIVcr;
			bool flag72 = (byte)(~(_0024GJIVcr ? 1u : 0u)) != 0;
			object obj70 = !flag72;
			if (obj70 != null)
			{
				goto IL_17df;
			}
			_0024GJIVcr = flag15;
			_0024mmkovw = _0024mmkovw;
			flag24 = flag15;
			num3 = time;
			goto IL_2640;
		}
		bool flag73 = !flag7;
		obj12 = !flag73;
		if ((flag7 ? 1 : 0) <= (false ? 1 : 0))
		{
			bool flag74 = num21 < 1;
			flag13 = (byte)_0024mmkovw != 0;
			num3 = time;
			if (flag74)
			{
				goto IL_22f0;
			}
		}
		object obj71 = (flag7 ? 1 : 0) - 1;
		bool flag75 = (nint)obj71 < 0;
		object obj72 = (flag7 ? 1 : 0) ^ 1;
		object obj73 = flag7 ^ obj71;
		object obj74 = obj72 & obj73;
		bool flag76 = (nint)obj74 < 0;
		bool flag77 = flag75 == flag76;
		object obj75 = !flag77;
		object obj76 = ~obj75;
		int num28 = ((obj76 != null) ? (flag7 ? 1 : 0) : num21);
		bool flag78 = flag75 == flag76;
		bool flag79 = !flag78;
		object obj77 = num28 - 1;
		double num29 = 0.25 / (double)captureTime;
		bool flag80 = flag75 == flag76;
		object obj78 = !flag80;
		object obj79 = ~obj78;
		num16 = ((obj79 != null) ? 1.0 : (-1.0));
		num14 = (double)obj77 + 1.0;
		num12 = num16 - (double)time;
		bool flag81 = num12 < 0.0;
		object obj80 = num12 ^ num12;
		object obj81 = num12 & obj80;
		bool flag82 = (nint)obj81 < 0;
		num10 = num14 * num29;
		double num30 = num14 * num29;
		double num31 = 0.0 - num30;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag83 = flag81 == flag82;
		object obj82 = !flag83;
		object obj83 = ~obj82;
		if (obj83 != null)
		{
			num31 = num10;
		}
		bool flag84 = num14 < num10;
		object obj84 = !flag84;
		double num32 = num14 - num10;
		bool flag85 = num32 == 0.0;
		float num33 = time + (float)num31;
		object obj85 = !flag85;
		object obj86 = obj84 & obj85;
		flag16 = (byte)(int)(~obj86) != 0;
		num3 = (flag16 ? num16 : ((double)num33));
		_0024HaNRLd = (float)num3;
		int num34 = (int)(num8 & 0x80000000L);
		bool flag86 = num34 == 0;
		object obj87 = !flag86;
		flag13 = (byte)num8 != 0;
		if (obj87 == null)
		{
			bool flag87 = num8 == (flag79 ? 1 : 0);
			flag13 = (byte)num8 != 0;
			if (!flag87)
			{
				bool flag88 = num3 < 0.0;
				object obj88 = !flag88;
				bool flag89 = num3 < 0.0;
				bool flag90 = num3 == 0.0;
				object obj89 = num3 ^ num3;
				object obj90 = num3 & obj89;
				bool flag91 = (nint)obj90 < 0;
				object obj91 = ~obj88;
				bool flag92 = (byte)((obj91 | flag90) ? 1 : 0) != 0;
				bool flag93 = flag89 == flag91;
				bool flag94 = ((num8 != 0) ? flag93 : flag92);
				if (!flag94)
				{
					flag22 = flag93;
					flag16 = flag94;
					flag13 = (byte)num8 != 0;
				}
				else
				{
					flag22 = flag93;
					flag16 = flag94;
					flag13 = true;
				}
			}
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		bool flag95 = num16 < 1.0;
		num18 = 1.0;
		if (!flag95)
		{
			num18 = 1.0;
			flag13 = flag79;
		}
		goto IL_22f0;
		IL_1fba:
		// not recovered: Unmanaged memory load: [v1800 @ X0_v34+8]
		num2 = 0;
		// not recovered: Indirect call: [v1800 @ X0_v34] (should have been resolved before IL gen)
		object obj92 = default;
		bool flag96 = obj92 == null;
		flag8 = false;
		if (flag96)
		{
			goto IL_0ef0;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD5540]
		obj26 = 0;
		bool flag97 = flag19;
		bool flag98 = flag13;
		int num35 = num5;
		bool flag99 = flag7;
		HillZone[] array5 = array;
		object obj93 = obj92;
		int num36 = num21;
		object obj98 = default;
		object obj99 = default;
		UnityEngine.Object obj103 = default;
		while (true)
		{
			object obj94 = obj93;
			// not recovered: Unmanaged memory load: [v1984 @ X8_v39+126]
			num7 = 0;
			// not recovered: Unmanaged memory load: [v1984 @ X8_v39+126]
			if ((nint)0 == 0)
			{
				goto IL_080c;
			}
			// not recovered: Unmanaged memory load: [v1984 @ X8_v39+90]
			bool flag100 = (byte)((nuint)0u + (nuint)8u) != 0;
			bool flag101 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2075 @ X10_v27 (System.Boolean)-8]
				flag97 = false;
				// not recovered: Unmanaged memory load: [v2075 @ X10_v27 (System.Boolean)-8]
				num20 = 0f - (float)obj27;
				flag35 = num20 < 0f;
				// not recovered: Unmanaged memory load: [v2075 @ X10_v27 (System.Boolean)-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1984 @ X8_v39+126]
				num7 = (int)(-1);
				num20 = (float)num7 - 1f;
				flag35 = num20 < 0f;
				flag36 = num20 == 0f;
				flag98 = (byte)((flag100 ? 1u : 0u) + 16u) != 0;
				flag4 = num7 != 1;
				flag100 = flag98;
				flag101 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_080c;
			}
			num7 = (((bool*)(flag100 ? 1 : 0))->m_value ? 1 : 0);
			object obj95 = obj94 + ((bool*)(flag100 ? 1 : 0))->m_value;
			object obj96 = obj95 + 304;
			flag98 = flag100;
			num5 = num35;
			flag4 = flag101;
			goto IL_205b;
			IL_205b:
			// not recovered: Unmanaged memory load: [v2104 @ X0_v41+8]
			num2 = 0;
			// not recovered: Indirect call: [v2104 @ X0_v41] (should have been resolved before IL gen)
			object obj97 = obj98 & 1;
			bool flag102 = obj97 == null;
			flag19 = flag97;
			flag13 = flag98;
			flag7 = flag99;
			num21 = num36;
			if (flag102)
			{
				break;
			}
			bool flag103 = obj92 == null;
			obj99 = (object)(&obj19);
			obj19 = obj92;
			ex7 = null;
			obj32 = 0;
			flag19 = flag97;
			flag13 = flag98;
			flag7 = flag99;
			num3 = 0.25;
			time = (float)vector;
			num21 = num36;
			if (flag103)
			{
				goto IL_1ca7;
			}
			object obj100 = obj92;
			// not recovered: Unmanaged memory load: [v2134 @ X8_v42+126]
			num7 = 0;
			// not recovered: Unmanaged memory load: [v2134 @ X8_v42+126]
			if ((nint)0 == 0)
			{
				goto IL_09c8;
			}
			// not recovered: Unmanaged memory load: [v2134 @ X8_v42+90]
			bool flag104 = (byte)((nuint)0u + (nuint)8u) != 0;
			bool flag105 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2218 @ X10_v22 (System.Boolean)-8]
				flag97 = false;
				// not recovered: Unmanaged memory load: [v2218 @ X10_v22 (System.Boolean)-8]
				num20 = 0f - (float)obj25;
				flag35 = num20 < 0f;
				// not recovered: Unmanaged memory load: [v2218 @ X10_v22 (System.Boolean)-8]
				if (0 == (nint)obj25)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v2134 @ X8_v42+126]
				num7 = (int)(-1);
				num20 = (float)num7 - 1f;
				flag35 = num20 < 0f;
				flag36 = num20 == 0f;
				flag98 = (byte)((flag104 ? 1u : 0u) + 16u) != 0;
				flag4 = num7 != 1;
				flag104 = flag98;
				flag105 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_09c8;
			}
			num7 = (((bool*)(flag104 ? 1 : 0))->m_value ? 1 : 0);
			object obj101 = obj100 + ((bool*)(flag104 ? 1 : 0))->m_value;
			object obj102 = obj101 + 304;
			flag98 = flag104;
			flag4 = flag105;
			goto IL_2121;
			IL_2121:
			// not recovered: Indirect call: [v2263 @ X0_v44] (should have been resolved before IL gen)
			bool flag106 = obj103;
			bool flag107 = !flag106;
			num2 = 0;
			if (!flag107)
			{
				bool flag108 = (object)obj103 == null;
				obj99 = (object)(&obj19);
				obj19 = obj92;
				ex7 = null;
				obj32 = 0;
				flag19 = flag97;
				flag13 = flag98;
				flag7 = flag99;
				num2 = 0;
				num3 = 0.25;
				time = (float)vector;
				num21 = num36;
				if (flag108)
				{
					goto IL_1cb5;
				}
				// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+B8]
				bool flag109 = (nint)0 == 0;
				num2 = 0;
				if (!flag109)
				{
					// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+38]
					bool flag110 = (UnityEngine.Object)0;
					bool flag111 = !flag110;
					num2 = 0;
					if (!flag111)
					{
						// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+60]
						bool flag112 = (UnityEngine.Object)0;
						bool flag113 = !flag112;
						num2 = 0;
						if (!flag113)
						{
							// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+60]
							bool flag114 = (nint)0 == 0;
							obj99 = (object)(&obj19);
							obj19 = obj92;
							ex7 = null;
							obj32 = 0;
							flag19 = flag97;
							flag13 = flag98;
							flag7 = flag99;
							num2 = 0;
							num3 = 0.25;
							time = (float)vector;
							num21 = num36;
							if (flag114)
							{
								goto IL_1cd1;
							}
							// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+60]
							GameObject gameObject = ((Component)0).gameObject;
							bool flag115 = (object)gameObject == null;
							obj99 = (object)(&obj19);
							obj19 = obj92;
							ex7 = null;
							obj32 = 0;
							flag19 = flag97;
							flag13 = flag98;
							flag7 = flag99;
							num2 = 0;
							num3 = 0.25;
							time = (float)vector;
							num21 = num36;
							if (flag115)
							{
								goto IL_1cc3;
							}
							bool activeSelf = gameObject.activeSelf;
							bool flag116 = !activeSelf;
							num2 = 0;
							if (!flag116)
							{
								// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+100]
								object obj104 = 0 & 0x80000000L;
								bool flag117 = obj104 == null;
								object obj105 = !flag117;
								num2 = 0;
								if (obj105 == null)
								{
									// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+20]
									bool flag118 = WarNet._0024GBSkKC((string)0);
									bool flag119 = !flag118;
									object obj106 = !flag119;
									num2 = 0;
									if (obj106 == null)
									{
										bool flag120 = array5 == null;
										object obj107 = !flag120;
										if (obj107 == null)
										{
											array5 = (HillZone[])1;
										}
										// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+20]
										bool flag121 = _0024RcjOSv._0024csWoWS((string)0);
										bool flag122 = !flag121;
										object obj108 = !flag122;
										num2 = 0;
										if (obj108 == null)
										{
											// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+38]
											bool flag123 = (nint)0 == 0;
											obj99 = (object)(&obj19);
											obj19 = obj92;
											ex7 = null;
											obj32 = 0;
											flag19 = flag97;
											flag13 = flag98;
											flag7 = flag99;
											num2 = 0;
											num3 = 0.25;
											time = (float)vector;
											num21 = num36;
											if (flag123)
											{
												goto IL_1cfc;
											}
											// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+38]
											Vector3 position2 = ((Transform)0).position;
											bool flag124 = (object)obj2 == null;
											obj99 = (object)(&obj19);
											obj19 = obj92;
											ex7 = null;
											obj32 = 0;
											flag19 = flag97;
											flag13 = flag98;
											flag7 = flag99;
											num2 = 0;
											num3 = 0.25;
											time = (float)vector;
											num21 = num36;
											if (flag124)
											{
												goto IL_1d0a;
											}
											bool flag125 = ((HillZone)obj2)._0024pDWGUj(vector);
											bool flag126 = !flag125;
											num2 = 0;
											if (!flag126)
											{
												// not recovered: Unmanaged memory load: [v2267 @ X0_v46 (UnityEngine.Object)+100]
												if ((nint)0 != 0)
												{
													num36++;
													num2 = 0;
												}
												else
												{
													flag99 = (byte)((flag99 ? 1u : 0u) + 1u) != 0;
													num2 = 0;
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
			bool flag127 = obj92 == null;
			object obj109 = !flag127;
			flag19 = flag97;
			flag13 = flag98;
			flag7 = flag99;
			num21 = num36;
			num35 = num5;
			obj93 = obj92;
			if (obj109 != null)
			{
				continue;
			}
			goto IL_0ef0;
			IL_09c8:
			// not recovered: Method not found @186D9C8
			num5 = 0;
			goto IL_2121;
			IL_080c:
			// not recovered: Method not found @186D9C8
			num5 = 0;
			goto IL_205b;
		}
		obj99 = (object)(&obj19);
		ex7 = null;
		obj32 = 0;
		num3 = 0.25;
		time = (float)vector;
		obj34 = 17;
		goto IL_26fc;
		IL_0697:
		// not recovered: Method not found @186D9C8
		num5 = 0;
		goto IL_1fba;
		IL_26fc:
		object obj110 = obj99;
		if (obj99 == null)
		{
			goto IL_21fc;
		}
		object obj111 = obj110;
		// not recovered: Unmanaged memory load: [3CD4D08]
		flag13 = false;
		// not recovered: Unmanaged memory load: [v1542 @ X8_v9+126]
		num7 = 0;
		// not recovered: Unmanaged memory load: [v1542 @ X8_v9+126]
		if ((nint)0 == 0)
		{
			goto IL_0fe8;
		}
		// not recovered: Unmanaged memory load: [v1542 @ X8_v9+90]
		bool flag128 = (byte)((nuint)0u + (nuint)8u) != 0;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1762 @ X10_v9 (System.Boolean)-8]
			flag19 = false;
			// not recovered: Unmanaged memory load: [v1762 @ X10_v9 (System.Boolean)-8]
			if ((nint)0 == (((bool*)(flag13 ? 1 : 0))->m_value ? 1 : 0))
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1542 @ X8_v9+126]
			num7 = (int)(-1);
			flag13 = (byte)((flag128 ? 1u : 0u) + 16u) != 0;
			bool flag129 = num7 != 1;
			flag128 = flag13;
			if (flag129)
			{
				continue;
			}
			goto IL_0fe8;
		}
		num7 = (((bool*)(flag128 ? 1 : 0))->m_value ? 1 : 0);
		object obj112 = obj111 + ((bool*)(flag128 ? 1 : 0))->m_value;
		object obj113 = obj112 + 304;
		flag13 = flag128;
		goto IL_225d;
		IL_1c8b:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		goto IL_1c99;
		IL_1977:
		bool flag130 = !flag19;
		object obj114 = !flag130;
		num10 = num9;
		num12 = num11;
		num14 = num13;
		flag22 = flag21;
		num16 = num15;
		flag16 = flag23;
		obj12 = obj11;
		if (obj114 == null)
		{
			int num37 = (int)(num8 & 0x80000000L);
			bool flag131 = num37 == 0;
			num10 = num9;
			num12 = num11;
			num14 = num13;
			flag22 = flag21;
			num16 = num15;
			flag16 = flag23;
			obj12 = obj11;
			if (!flag131)
			{
				return;
			}
			goto IL_1ba4;
		}
		goto IL_2640;
	}

	[Token(Token = "0x6000C82")]
	[Address(RVA = "0x19A6594", Offset = "0x19A2594", Length = "0x2F8")]
	public int _0024FhUNUQ(byte[] _1, int _2)
	{
		int[] array = votes;
		if (votes == null || _1 == null)
		{
			goto IL_07d5;
		}
		object obj = _2 + array.Length;
		object obj2 = obj + 8;
		bool flag = (nint)obj2 > _1.Length;
		int result = _2;
		object obj24;
		double num17;
		double num15;
		if (!flag)
		{
			bool flag2 = _1.Length < _2;
			object obj3 = !flag2;
			object obj4 = _1.Length - _2;
			bool flag3 = obj4 == null;
			object obj5 = ~obj3;
			object obj6 = obj5 | flag3;
			if (obj6 == null)
			{
				object obj7 = _1 + _2;
				_ = _0024TxPTxp;
				int[] array2 = scores;
				bool flag4 = scores == null;
				int num = _2;
				if (flag4)
				{
					goto IL_07d5;
				}
				if (array2.Length != 0)
				{
					object obj8 = _2 + 1;
					bool flag5 = (nint)obj8 < _1.Length;
					object obj9 = !flag5;
					if (obj9 == null)
					{
						int num2 = array2[0];
						obj7 = (object)_1 + obj8;
						object obj10 = array2[0] - 255;
						bool flag6 = (nint)obj10 < 0;
						int num3 = array2[0] ^ 0xFF;
						int num4 = array2[0] ^ obj10;
						int num5 = num3 & num4;
						bool flag7 = num5 < 0;
						bool flag8 = flag6 == flag7;
						object obj11 = !flag8;
						object obj12 = ~obj11;
						if (obj12 != null)
						{
							num2 = 255;
						}
						int num6 = ~num2;
						int num7 = num2 & num6;
						int[] array3 = scores;
						bool flag9 = scores == null;
						num = _2;
						if (flag9)
						{
							goto IL_07d5;
						}
						object obj13 = array3.Length & 0xFFFFFFFEL;
						if (obj13 != null)
						{
							object obj14 = _2 + 2;
							bool flag10 = (nint)obj14 < _1.Length;
							object obj15 = !flag10;
							if (obj15 == null)
							{
								int num8 = array3[1];
								object obj16 = (object)_1 + obj14;
								object obj17 = array3[1] - 255;
								bool flag11 = (nint)obj17 < 0;
								int num9 = array3[1] ^ 0xFF;
								int num10 = array3[1] ^ obj17;
								int num11 = num9 & num10;
								bool flag12 = num11 < 0;
								bool flag13 = flag11 == flag12;
								object obj18 = !flag13;
								object obj19 = ~obj18;
								if (obj19 != null)
								{
									num8 = 255;
								}
								int num12 = ~num8;
								int num13 = num8 & num12;
								object obj20 = _2 + 3;
								bool flag14 = (nint)obj20 < _1.Length;
								object obj21 = !flag14;
								if (obj21 == null)
								{
									object obj22 = (object)_1 + obj20;
									object obj23 = _0024mmkovw + 1;
									float num14 = _0024HaNRLd * 1.1204035E+09f;
									obj24 = _2 + 4;
									// not recovered: Method not found @3AE3D50
									double num16 = default;
									if (num14 < 0f)
									{
										if ((double)num14 == -0.5)
										{
											num15 = num16;
											num17 = -1.0;
											goto IL_08a8;
										}
										num15 = (double)num14 + -0.5;
										// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
									}
									else
									{
										if ((double)num14 == 0.5)
										{
											num15 = num16;
											num17 = 1.0;
											goto IL_08a8;
										}
										num15 = (double)num14 + 0.5;
										// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
									}
									goto IL_08f2;
								}
							}
						}
					}
				}
			}
			goto IL_07f2;
		}
		goto IL_0800;
		IL_08a8:
		double num18 = num15 + num17;
		object obj25 = num15 & 1;
		bool flag15 = obj25 == null;
		object obj26 = !flag15;
		if (obj26 != null)
		{
			num15 = num18;
		}
		goto IL_08f2;
		IL_07f2:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
		IL_0800:
		return result;
		IL_07d5:
		throw new NullReferenceException();
		IL_08f2:
		bool flag16 = (nint)obj24 < _1.Length;
		object obj27 = !flag16;
		if (obj27 == null)
		{
			object obj28 = (object)_1 + obj24;
			object obj29 = _2 + 5;
			bool flag17 = (nint)obj29 < _1.Length;
			object obj30 = !flag17;
			if (obj30 == null)
			{
				object obj31 = (object)_1 + obj29;
				_ = _0024GJIVcr;
				object obj32 = _2 + 6;
				bool flag18 = (nint)obj32 < _1.Length;
				object obj33 = !flag18;
				if (obj33 == null)
				{
					object obj34 = (object)_1 + obj32;
					object obj35 = _0024qaekZp + 2;
					float time = Time.time;
					object obj36 = _2 + 7;
					bool flag19 = (nint)obj36 < _1.Length;
					object obj37 = !flag19;
					if (obj37 == null)
					{
						float num19 = _0024irqLsO - time;
						object obj38 = (object)_1 + obj36;
						// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
						float num20 = num19 - 255f;
						bool flag20 = num20 < 0f;
						object obj39 = num19 ^ 0xFF;
						object obj40 = num19 ^ num20;
						object obj41 = obj39 & obj40;
						bool flag21 = (nint)obj41 < 0;
						bool flag22 = flag20 == flag21;
						object obj42 = !flag22;
						object obj43 = ~obj42;
						float num21 = ((obj43 != null) ? 255f : num19);
						object obj44 = ~num21;
						object obj7 = num21 & obj44;
						int[] array4 = votes;
						bool flag23 = votes == null;
						int num = _2;
						if (flag23)
						{
							goto IL_07d5;
						}
						object obj45 = 8;
						while (true)
						{
							object obj46 = obj45 - 8;
							bool flag24 = (nint)obj46 >= array4.Length;
							num = _2;
							obj7 = obj45;
							if (flag24)
							{
								break;
							}
							bool flag25 = (nint)obj46 < array4.Length;
							object obj47 = !flag25;
							if (obj47 == null)
							{
								object obj48 = _2 + obj45;
								bool flag26 = (nint)obj48 < _1.Length;
								object obj49 = !flag26;
								if (obj49 == null)
								{
									object obj50 = (object)_1 + obj48;
									obj7 = obj45 + 1;
									// not recovered: Unmanaged memory load: [v167 @ X11_v6 (System.Int32[])+v205 @ X9_v28*4]
									object obj51 = -255;
									bool flag27 = (nint)obj51 < 0;
									// not recovered: Unmanaged memory load: [v167 @ X11_v6 (System.Int32[])+v205 @ X9_v28*4]
									int num22 = (int)((nint)0 ^ (nint)0xFF);
									// not recovered: Unmanaged memory load: [v167 @ X11_v6 (System.Int32[])+v205 @ X9_v28*4]
									int num23 = 0 ^ obj51;
									int num24 = num22 & num23;
									bool flag28 = num24 < 0;
									bool flag29 = flag27 == flag28;
									object obj52 = !flag29;
									object obj53 = ~obj52;
									if (obj53 == null)
									{
										// not recovered: Unmanaged memory load: [v167 @ X11_v6 (System.Int32[])+v205 @ X9_v28*4]
										float num25 = 0f;
									}
									else
									{
										float num25 = 255f;
									}
									array4 = votes;
									bool flag30 = votes == null;
									object obj54 = !flag30;
									num = _2;
									obj45 = obj7;
									if (obj54 != null)
									{
										continue;
									}
									goto IL_07d5;
								}
							}
							goto IL_07f2;
						}
						result = num + obj7;
						goto IL_0800;
					}
				}
			}
		}
		goto IL_07f2;
	}

	[Token(Token = "0x6000C83")]
	[Address(RVA = "0x19A688C", Offset = "0x19A288C", Length = "0x20C")]
	public void _0024RgafhA(byte[] _1, int _2, int _3)
	{
		int[] array = votes;
		if (votes != null)
		{
			object obj = _2 + array.Length;
			object obj2 = obj + 8;
			if ((nint)obj2 > _3)
			{
				return;
			}
			if (_1 != null)
			{
				bool flag = _1.Length < _2;
				object obj3 = !flag;
				object obj4 = _1.Length - _2;
				bool flag2 = obj4 == null;
				object obj5 = ~obj3;
				object obj6 = obj5 | flag2;
				if (obj6 == null)
				{
					string[] array2 = titles;
					if (titles == null)
					{
						goto IL_066e;
					}
					object obj7 = _1 + _2;
					int num = array2.Length - 1;
					// not recovered: Unmanaged memory load: [v319 @ X9_v3+20]
					object obj8 = -num;
					bool flag3 = (nint)obj8 < 0;
					// not recovered: Unmanaged memory load: [v319 @ X9_v3+20]
					int num2 = (int)((nint)0 ^ (nint)num);
					// not recovered: Unmanaged memory load: [v319 @ X9_v3+20]
					int num3 = 0 ^ obj8;
					int num4 = num2 & num3;
					bool flag4 = num4 < 0;
					bool flag5 = flag3 == flag4;
					object obj9 = !flag5;
					object obj10 = ~obj9;
					if (obj10 == null)
					{
						// not recovered: Unmanaged memory load: [v319 @ X9_v3+20]
						num = 0;
					}
					_0024TxPTxp = num;
					object obj11 = _2 + 1;
					bool flag6 = (nint)obj11 < _1.Length;
					object obj12 = !flag6;
					if (obj12 == null)
					{
						if (scores == null)
						{
							goto IL_066e;
						}
						object obj13 = (object)_1 + obj11;
						// not recovered: Unmanaged memory load: [v337 @ X8_v13+20]
						int[] array3 = default;
						array3[0] = 0;
						object obj14 = _2 + 2;
						bool flag7 = (nint)obj14 < _1.Length;
						object obj15 = !flag7;
						if (obj15 == null)
						{
							if (scores == null)
							{
								goto IL_066e;
							}
							object obj16 = (object)_1 + obj14;
							// not recovered: Unmanaged memory load: [v340 @ X8_v16+20]
							int[] array4 = default;
							array4[1] = 0;
							object obj17 = _2 + 3;
							bool flag8 = (nint)obj17 < _1.Length;
							object obj18 = !flag8;
							if (obj18 == null)
							{
								object obj19 = (object)_1 + obj17;
								// not recovered: Unmanaged memory load: [v343 @ X8_v19+20]
								object obj20 = 0;
								// not recovered: Unmanaged memory load: [v343 @ X8_v19+20]
								object obj21 = -2;
								bool flag9 = (nint)obj21 < 0;
								// not recovered: Unmanaged memory load: [v343 @ X8_v19+20]
								object obj22 = (nint)0 ^ (nint)2;
								// not recovered: Unmanaged memory load: [v343 @ X8_v19+20]
								object obj23 = 0 ^ obj21;
								object obj24 = obj22 & obj23;
								bool flag10 = (nint)obj24 < 0;
								bool flag11 = flag9 == flag10;
								object obj25 = !flag11;
								object obj26 = ~obj25;
								if (obj26 != null)
								{
									obj20 = 2;
								}
								int num5 = obj20 - 1;
								_0024mmkovw = num5;
								object obj27 = _2 + 4;
								bool flag12 = (nint)obj27 < _1.Length;
								object obj28 = !flag12;
								if (obj28 == null)
								{
									object obj29 = (object)_1 + obj27;
									object obj30 = _2 + 5;
									// not recovered: Unmanaged memory load: [v361 @ X8_v24+20]
									float num6 = 0f / 1.1204035E+09f;
									_0024HaNRLd = num6;
									bool flag13 = (nint)obj30 < _1.Length;
									object obj31 = !flag13;
									if (obj31 == null)
									{
										object obj32 = (object)_1 + obj30;
										// not recovered: Unmanaged memory load: [v366 @ X8_v28+20]
										object obj33 = -1;
										bool flag14 = obj33 == null;
										_0024GJIVcr = flag14;
										object obj34 = _2 + 6;
										bool flag15 = (nint)obj34 < _1.Length;
										object obj35 = !flag15;
										if (obj35 == null)
										{
											object obj36 = (object)_1 + obj34;
											// not recovered: Unmanaged memory load: [v379 @ X8_v32+20]
											object obj37 = 0;
											// not recovered: Unmanaged memory load: [v379 @ X8_v32+20]
											object obj38 = -3;
											bool flag16 = (nint)obj38 < 0;
											// not recovered: Unmanaged memory load: [v379 @ X8_v32+20]
											object obj39 = (nint)0 ^ (nint)3;
											// not recovered: Unmanaged memory load: [v379 @ X8_v32+20]
											object obj40 = 0 ^ obj38;
											object obj41 = obj39 & obj40;
											bool flag17 = (nint)obj41 < 0;
											bool flag18 = flag16 == flag17;
											object obj42 = !flag18;
											object obj43 = ~obj42;
											if (obj43 != null)
											{
												obj37 = 3;
											}
											int num7 = obj37 - 2;
											_0024qaekZp = num7;
											object obj44 = _2 + 7;
											bool flag19 = (nint)obj44 < _1.Length;
											object obj45 = !flag19;
											if (obj45 == null)
											{
												object obj46 = (object)_1 + obj44;
												// not recovered: Unmanaged memory load: [v397 @ X8_v37+20]
												float num9;
												if ((nint)0 != 0)
												{
													float time = Time.time;
													float num8 = time;
													// not recovered: Unmanaged memory load: [v397 @ X8_v37+20]
													num9 = num8 + 0f;
												}
												else
												{
													num9 = 0f;
												}
												int[] array5 = votes;
												_0024irqLsO = num9;
												if (votes == null)
												{
													goto IL_066e;
												}
												object obj47 = 8;
												while (true)
												{
													object obj48 = obj47 - 8;
													if ((nint)obj48 >= array5.Length)
													{
														return;
													}
													object obj49 = _2 + obj47;
													bool flag20 = (nint)obj49 < _1.Length;
													object obj50 = !flag20;
													if (obj50 != null)
													{
														break;
													}
													bool flag21 = (nint)obj48 < array5.Length;
													object obj51 = !flag21;
													if (obj51 != null)
													{
														break;
													}
													object obj52 = (object)_1 + obj49;
													// not recovered: Unmanaged memory load: [v419 @ X11_v5+20]
													_ = 0;
													obj47++;
													array5 = votes;
													bool flag22 = votes == null;
													object obj53 = !flag22;
													if (obj53 != null)
													{
														continue;
													}
													goto IL_066e;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_067c;
			}
		}
		goto IL_066e;
		IL_067c:
		throw new IndexOutOfRangeException();
		IL_066e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_067c;
	}

	[Token(Token = "0x6000C84")]
	[Address(RVA = "0x19A5CE0", Offset = "0x19A1CE0", Length = "0x424")]
	private void _0024XKlEqu(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj3 = 0;
		object obj14;
		if (obj3 != null)
		{
			if (!((MapVote)obj3)._0024yOjqiO || modePads == null)
			{
				return;
			}
			float num = Time.time;
			if (num < _0024DDINac)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v425 @ X0_v15+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v516 @ X8_v17+10]
			object obj7 = 0 & 0x80000000L;
			bool flag = obj7 == null;
			object obj8 = !flag;
			if (obj8 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v533 @ X8_v23+98]
			object obj11 = 0;
			UnityEngine.Object obj12 = (UnityEngine.Object)obj11;
			if (!(UnityEngine.Object)obj11)
			{
				return;
			}
			if (obj11 != null)
			{
				Transform[] array = _0024JnRunL;
				if (_0024JnRunL != null)
				{
					// not recovered: Unmanaged memory load: [v261 @ X21_v10 (UnityEngine.Object)+30]
					int num2 = 0;
					// not recovered: Method not found @15D4A90
					// not recovered: Method not found @15D4AC4
					// not recovered: Method not found @15D4A90
					// not recovered: Method not found @15D4AC4
					if (array.Length < 1)
					{
						goto IL_06e6;
					}
					object obj13 = array.Length & 0xFFFFFFFFL;
					obj14 = 0;
					int num3 = 0;
					InputDevice inputDevice = default;
					while (true)
					{
						bool flag2 = num3 < (nint)obj13;
						object obj15 = !flag2;
						if (obj15 != null)
						{
							break;
						}
						object obj16 = _0024JnRunL + num3;
						object obj17 = obj16 + 32;
						if ((bool)(UnityEngine.Object)obj17)
						{
							Transform[] array2 = modePads;
							if (modePads == null)
							{
								goto IL_07d1;
							}
							num2 = 0;
							Vector3 vector = (Vector3)num;
							while (true)
							{
								bool flag3 = num2 >= array2.Length;
								num = (float)vector;
								if (flag3)
								{
									break;
								}
								string[] array3 = titles;
								if (titles != null)
								{
									bool flag4 = num2 >= array3.Length;
									num = (float)vector;
									if (flag4)
									{
										break;
									}
									bool flag5 = num2 < array2.Length;
									object obj18 = !flag5;
									if (obj18 != null)
									{
										goto end_IL_0873;
									}
									object obj19 = array2 + num2;
									// not recovered: Unmanaged memory load: [v624 @ X8_v33+20]
									if (!(UnityEngine.Object)0)
									{
										goto IL_0831;
									}
									Transform[] array4 = modePads;
									if (modePads != null)
									{
										bool flag6 = num2 < array4.Length;
										object obj20 = !flag6;
										if (obj20 != null)
										{
											goto end_IL_0873;
										}
										object obj21 = modePads + num2;
										// not recovered: Unmanaged memory load: [v256 @ X8_v37+20]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v256 @ X8_v37+20]
											GameObject gameObject = ((Component)0).gameObject;
											if ((object)gameObject != null)
											{
												if (!gameObject.activeInHierarchy)
												{
													goto IL_0831;
												}
												int[] array5 = onlyOnMap;
												if (onlyOnMap != null && num2 < array5.Length)
												{
													bool flag7 = num2 < array5.Length;
													object obj22 = !flag7;
													if (obj22 != null)
													{
														goto end_IL_0873;
													}
													object obj23 = onlyOnMap + num2;
													// not recovered: Unmanaged memory load: [v691 @ X8_v50+20]
													object obj24 = 0 & 0x80000000L;
													bool flag8 = obj24 == null;
													object obj25 = !flag8;
													if (obj25 == null)
													{
														// not recovered: Unmanaged memory load: [v691 @ X8_v50+20]
														if ((nint)0 != _1)
														{
															goto IL_0831;
														}
													}
												}
												Transform[] array6 = modePads;
												if (modePads != null)
												{
													bool flag9 = num2 < array6.Length;
													object obj26 = !flag9;
													if (obj26 != null)
													{
														goto end_IL_0873;
													}
													bool flag10 = num3 < array.Length;
													object obj27 = !flag10;
													if (obj27 != null)
													{
														goto end_IL_0873;
													}
													object obj28 = modePads + num2;
													Vector3 vector2 = GorillaBodyRig._0024MDzDwd(num3, (Transform)obj17);
													// not recovered: Unmanaged memory load: [v258 @ X8_v41+20]
													if ((nint)0 != 0)
													{
														// not recovered: Unmanaged memory load: [v258 @ X8_v41+20]
														Vector3 vector3 = ((Transform)0).InverseTransformPoint(vector);
														// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
														double num4 = (double)padSize * 0.5;
														if (vector <= (object)num4)
														{
															// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
															// not recovered: Unmanaged memory load: [this @ X0 (GameModes)+5C]
															vector = (Vector3)(0 * 0.5);
															if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024DDINac) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector))
															{
																// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
																// not recovered: Unmanaged memory load: [this @ X0 (GameModes)+60]
																vector = (Vector3)(0 * 0.5);
																if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024DDINac) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector))
																{
																	bool flag11 = (byte)(~(_0024yLBYgI ? 1u : 0u)) != 0;
																	object obj29 = !flag11;
																	if (obj29 != null)
																	{
																		float time = Time.time;
																		float num5 = time;
																		// not recovered: Unmanaged memory load: [A1D90C]
																		float num6 = num5 + 0f;
																		bool flag12 = _0024rGsUdC == num2;
																		_0024DDINac = num6;
																		if (!flag12)
																		{
																			_0024bqKxRD(num2);
																			GameMenu._0024DpbNTp();
																			bool flag13 = num3 == 0;
																			object obj30 = !flag13;
																			object obj31 = ~obj30;
																			XRNode node = ((obj31 != null) ? XRNode.LeftHand : XRNode.RightHand);
																			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
																			if (inputDevice.isValid)
																			{
																				// not recovered: Unmanaged memory load: [A1DCDC]
																				bool flag14 = inputDevice.SendHapticImpulse(0u, 0.5f, 0f);
																			}
																		}
																		return;
																	}
																	obj14 = 1;
																}
															}
														}
														goto IL_0831;
													}
												}
											}
										}
									}
								}
								goto IL_07d1;
								IL_0831:
								array2 = modePads;
								num2++;
								bool flag15 = modePads == null;
								object obj32 = !flag15;
								if (obj32 != null)
								{
									continue;
								}
								goto IL_07d1;
							}
						}
						obj13 = array.Length;
						num3++;
						if (num3 < array.Length)
						{
							continue;
						}
						goto IL_06b0;
						continue;
						end_IL_0873:
						break;
					}
					goto IL_07df;
				}
			}
		}
		goto IL_07d1;
		IL_07df:
		throw new IndexOutOfRangeException();
		IL_07d1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07df;
		IL_06e6:
		_0024yLBYgI = true;
		return;
		IL_06b0:
		object obj33 = obj14 & 1;
		bool flag16 = obj33 == null;
		object obj34 = !flag16;
		if (obj34 == null)
		{
			goto IL_06e6;
		}
	}

	[Token(Token = "0x6000C85")]
	[Address(RVA = "0x19A6A98", Offset = "0x19A2A98", Length = "0x1D4")]
	private void _0024bqKxRD(int _1)
	{
		_0024rGsUdC = _1;
		_0024UaZOsn = 0f;
		string key = _0024bIcsRO();
		if (_0024TUgupD != null)
		{
			// not recovered: Unmanaged memory load: [3CD6230]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj2 = 0;
			((Dictionary<System.__Canon, int>)(object)_0024TUgupD)[(System.__Canon)(object)key] = _1;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v191 @ X0_v12+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v208 @ X8_v15+98]
			object obj7 = 0;
			if (!(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj7)
			{
				return;
			}
			if (obj7 != null)
			{
				if (!((RoomManager)obj7)._0024WGppCI)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD48C8]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				byte[] array = default;
				if (array != null)
				{
					array[0] = 22;
					object obj9 = _1 + 1;
					array[1] = (byte)(int)obj9;
					if (obj4 != null)
					{
						((PlayerNetwork)obj4)._0024JyIUcS(array, 2, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C86")]
	[Address(RVA = "0x19A6104", Offset = "0x19A2104", Length = "0x490")]
	private unsafe void _0024GjEKxJ(int _1)
	{
		TextMeshPro[] array = modeLabels;
		bool flag = modeLabels == null;
		object obj = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD6268]
			object obj2 = 0;
			nint num2 = default;
			nint num = num2;
			object obj3 = 0;
			object obj4 = 32;
			object obj5 = 4;
			string[] array3 = default;
			string text3 = default;
			object obj42;
			do
			{
				object obj6 = obj5 - 4;
				bool flag2 = (nint)obj6 >= array.Length;
				obj = obj3;
				if (flag2)
				{
					break;
				}
				string[] array2 = titles;
				bool flag3 = (nint)obj6 >= array2.Length;
				obj = obj3;
				if (flag3)
				{
					break;
				}
				bool flag4 = (nint)obj6 < array.Length;
				object obj7 = !flag4;
				if (obj7 == null)
				{
					bool flag5 = obj3 == null;
					object obj8 = !flag5;
					if (obj8 == null)
					{
						obj3 = 1;
					}
					// not recovered: Unmanaged memory load: [v166 @ X8_v18 (TMPro.TextMeshPro[])+v154 @ X28_v7*8]
					if (!(UnityEngine.Object)0)
					{
						goto IL_07b2;
					}
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj9 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD6240]
					object obj10 = 0;
					object obj11 = array3 + 32;
					obj11 = obj10;
					// not recovered: Method not found @1833880
					string[] array4 = titles;
					bool flag6 = (nint)obj6 < array4.Length;
					object obj12 = !flag6;
					if (obj12 == null)
					{
						object obj13 = array3 + 40;
						// not recovered: Unmanaged memory load: [v564 @ X8_v27 (System.String[])+v154 @ X28_v7*8]
						obj13 = 0;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v435 @ X22_v11-10]
						bool flag7 = (nint)0 < (nint)2;
						object obj14 = !flag7;
						// not recovered: Unmanaged memory load: [v435 @ X22_v11-10]
						object obj15 = -2;
						bool flag8 = obj15 == null;
						object obj16 = ~obj14;
						object obj17 = obj16 | flag8;
						if (obj17 == null)
						{
							// not recovered: Unmanaged memory load: [3CD6258]
							object obj18 = 0;
							object obj19 = array3 + 48;
							obj19 = obj18;
							// not recovered: Method not found @1833880
							int[] array5 = votes;
							bool flag9 = (nint)obj6 < array5.Length;
							object obj20 = !flag9;
							if (obj20 == null)
							{
								int num3 = (int)((object)array5 + obj4);
								string text = ((int*)num3)->ToString();
								object obj21 = array3 + 56;
								obj21 = text;
								// not recovered: Method not found @1833880
								int[] array6 = votes;
								bool flag10 = (nint)obj6 < array6.Length;
								object obj22 = !flag10;
								if (obj22 == null)
								{
									bool flag11 = array3.Length < 4;
									object obj23 = !flag11;
									object obj24 = array3.Length - 4;
									bool flag12 = obj24 == null;
									object obj25 = ~obj23;
									object obj26 = obj25 | flag12;
									if (obj26 == null)
									{
										// not recovered: Unmanaged memory load: [3CD6248]
										object obj27 = 0;
										// not recovered: Unmanaged memory load: [v566 @ X8_v33 (System.Int32[])+v151 @ X29_v7]
										if ((nint)0 != 1)
										{
											// not recovered: Unmanaged memory load: [3CD6260]
											obj27 = 0;
										}
										object obj28 = array3 + 64;
										obj28 = obj27;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v583 @ X22_v13-28]
										bool flag13 = (nint)0 < (nint)5;
										object obj29 = !flag13;
										// not recovered: Unmanaged memory load: [v583 @ X22_v13-28]
										object obj30 = -5;
										bool flag14 = obj30 == null;
										object obj31 = ~obj29;
										object obj32 = obj31 | flag14;
										if (obj32 == null)
										{
											// not recovered: Unmanaged memory load: [3CD6250]
											object obj33 = 0;
											if ((nint)obj6 != _0024rGsUdC)
											{
												// not recovered: Unmanaged memory load: [3CD4A78]
												obj33 = 0;
											}
											object obj34 = array3 + 72;
											obj34 = obj33;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v88 @ X22_v9-30]
											bool flag15 = (nint)0 < (nint)6;
											object obj35 = !flag15;
											// not recovered: Unmanaged memory load: [v88 @ X22_v9-30]
											object obj36 = -6;
											bool flag16 = obj36 == null;
											object obj37 = ~obj35;
											object obj38 = obj37 | flag16;
											if (obj38 == null)
											{
												object obj39 = array3 + 80;
												obj39 = obj2;
												// not recovered: Method not found @1833880
												string text2 = string.Concat(array3);
												TextMeshPro[] array7 = modeLabels;
												bool flag17 = (nint)obj6 < array7.Length;
												object obj40 = !flag17;
												if (obj40 == null)
												{
													// not recovered: Unmanaged memory load: [v567 @ X8_v44 (TMPro.TextMeshPro[])+v154 @ X28_v7*8]
													TextMeshPro textMeshPro = (TextMeshPro)0;
													nint num4 = (nint)textMeshPro;
													// not recovered: Indirect call: [v702 @ X8_v45 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
													bool flag18 = text3 != text2;
													bool flag19 = !flag18;
													num = unchecked((nint)null);
													if (!flag19)
													{
														TextMeshPro[] array8 = modeLabels;
														bool flag20 = (nint)obj6 < array8.Length;
														object obj41 = !flag20;
														if (obj41 != null)
														{
															goto IL_0747;
														}
														// not recovered: Unmanaged memory load: [v568 @ X8_v46 (TMPro.TextMeshPro[])+v154 @ X28_v7*8]
														TextMeshPro textMeshPro2 = (TextMeshPro)0;
														nint num5 = (nint)textMeshPro2;
														// not recovered: Unmanaged memory load: [v701 @ X8_v47 (Il2CppClass<TMPro.TextMeshPro>)+538]
														num = 0;
														// not recovered: Indirect call: [v701 @ X8_v47 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
													}
													goto IL_07b2;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_0747;
				IL_07b2:
				array = modeLabels;
				obj5++;
				obj4 += 4;
				bool flag21 = modeLabels == null;
				obj42 = !flag21;
				obj = obj3;
			}
			while (obj42 != null);
		}
		Renderer[] array9 = modeLights;
		if (modeLights == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj43 = 0;
		object obj44 = 4;
		while (true)
		{
			object obj45 = obj44 - 4;
			if ((nint)obj45 >= array9.Length)
			{
				return;
			}
			bool flag22 = (nint)obj45 < array9.Length;
			object obj46 = !flag22;
			if (obj46 != null)
			{
				break;
			}
			bool flag23 = obj == null;
			object obj47 = !flag23;
			if (obj47 == null)
			{
				obj = 1;
			}
			// not recovered: Unmanaged memory load: [v290 @ X8_v9 (UnityEngine.Renderer[])+v214 @ X25_v7*8]
			if ((bool)(UnityEngine.Object)0)
			{
				Renderer[] array10 = modeLights;
				bool flag24 = (nint)obj45 < array10.Length;
				object obj48 = !flag24;
				if (obj48 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v569 @ X8_v13 (UnityEngine.Renderer[])+v214 @ X25_v7*8]
				((Renderer)0).GetPropertyBlock(_0024pDWGUj);
				bool flag25 = _1 == 0;
				object obj49 = !flag25;
				// not recovered: Unmanaged memory load: [A1DE08]
				Color value = (Color)0;
				if (obj49 == null)
				{
					bool flag26 = (nint)obj45 != _0024rGsUdC;
					// not recovered: Unmanaged memory load: [A1D990]
					value = (Color)0;
					if (!flag26)
					{
						// not recovered: Unmanaged memory load: [A1DC98]
						value = (Color)0;
					}
				}
				_0024pDWGUj.SetColor((string)obj43, value);
				Renderer[] array11 = modeLights;
				bool flag27 = (nint)obj45 < array11.Length;
				object obj50 = !flag27;
				if (obj50 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v570 @ X8_v15 (UnityEngine.Renderer[])+v214 @ X25_v7*8]
				((Renderer)0).SetPropertyBlock(_0024pDWGUj);
				double num6 = 1.0;
				nint num2 = unchecked((nint)null);
			}
			array9 = modeLights;
			obj44++;
			bool flag28 = modeLights == null;
			object obj51 = !flag28;
			if (obj51 == null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_0747;
		IL_0747:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C87")]
	[Address(RVA = "0x19A6C6C", Offset = "0x19A2C6C", Length = "0x4C8")]
	public unsafe string _0024KwZDrl(float _1)
	{
		if (_0024TxPTxp == 2)
		{
			return _0024YYSJTw(_1);
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v224 @ X0_v60+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v197 @ X8_v8+10]
		object obj5 = 0 & 0x80000000L;
		bool flag = obj5 == null;
		object obj6 = !flag;
		int num;
		if (obj6 != null)
		{
			num = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v224 @ X0_v60+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v227 @ X8_v64+10]
			num = 0;
		}
		if (_0024TxPTxp == 0)
		{
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		if (array != null)
		{
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3CD62A8]
				object obj8 = 0;
				object obj9 = array + 32;
				obj9 = obj8;
				// not recovered: Method not found @1833880
				Color color = Teams._0024puazkm(num);
				Color color2 = default;
				string text = ColorUtility.ToHtmlStringRGB(in color2);
				// not recovered: Unmanaged memory load: [v329 @ X22_v5-8]
				object obj10 = 0 & 0xFFFFFFFEL;
				if (obj10 != null)
				{
					object obj11 = array + 40;
					obj11 = text;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v309 @ X22_v7-10]
					bool flag2 = (nint)0 < (nint)2;
					object obj12 = !flag2;
					// not recovered: Unmanaged memory load: [v309 @ X22_v7-10]
					object obj13 = -2;
					bool flag3 = obj13 == null;
					object obj14 = ~obj12;
					object obj15 = obj14 | flag3;
					if (obj15 == null)
					{
						// not recovered: Unmanaged memory load: [3CD62A0]
						object obj16 = 0;
						object obj17 = array + 48;
						obj17 = obj16;
						// not recovered: Method not found @1833880
						int[] array2 = scores;
						if (scores == null)
						{
							goto IL_08ae;
						}
						bool flag4 = num < array2.Length;
						object obj18 = !flag4;
						if (obj18 == null)
						{
							object obj19 = scores + num;
							int num2 = obj19 + 32;
							string text2 = ((int*)num2)->ToString();
							object obj20 = array.Length & 0xFFFFFFFCL;
							if (obj20 != null)
							{
								object obj21 = array + 56;
								obj21 = text2;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v431 @ X22_v9-20]
								bool flag5 = (nint)0 < (nint)4;
								object obj22 = !flag5;
								// not recovered: Unmanaged memory load: [v431 @ X22_v9-20]
								object obj23 = -4;
								bool flag6 = obj23 == null;
								object obj24 = ~obj22;
								object obj25 = obj24 | flag6;
								if (obj25 == null)
								{
									// not recovered: Unmanaged memory load: [3CD62C0]
									object obj26 = 0;
									int num3 = 1 - num;
									object obj27 = array + 64;
									obj27 = obj26;
									// not recovered: Method not found @1833880
									Color color3 = Teams._0024puazkm(num3);
									string text3 = ColorUtility.ToHtmlStringRGB(in color2);
									// not recovered: Unmanaged memory load: [v426 @ X23_v4-28]
									bool flag7 = (nint)0 < (nint)5;
									object obj28 = !flag7;
									// not recovered: Unmanaged memory load: [v426 @ X23_v4-28]
									object obj29 = -5;
									bool flag8 = obj29 == null;
									object obj30 = ~obj28;
									object obj31 = obj30 | flag8;
									if (obj31 == null)
									{
										object obj32 = array + 72;
										obj32 = text3;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v307 @ X23_v6-30]
										bool flag9 = (nint)0 < (nint)6;
										object obj33 = !flag9;
										// not recovered: Unmanaged memory load: [v307 @ X23_v6-30]
										object obj34 = -6;
										bool flag10 = obj34 == null;
										object obj35 = ~obj33;
										object obj36 = obj35 | flag10;
										if (obj36 == null)
										{
											// not recovered: Unmanaged memory load: [3CD6298]
											object obj37 = 0;
											object obj38 = array + 80;
											obj38 = obj37;
											// not recovered: Method not found @1833880
											int[] array3 = scores;
											if (scores == null)
											{
												goto IL_08ae;
											}
											bool flag11 = num3 < array3.Length;
											object obj39 = !flag11;
											if (obj39 == null)
											{
												object obj40 = scores + num3;
												int num4 = obj40 + 32;
												string text4 = ((int*)num4)->ToString();
												object obj41 = array.Length & 0xFFFFFFF8L;
												if (obj41 != null)
												{
													object obj42 = array + 88;
													obj42 = text4;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v427 @ X23_v8-40]
													bool flag12 = (nint)0 < (nint)8;
													object obj43 = !flag12;
													// not recovered: Unmanaged memory load: [v427 @ X23_v8-40]
													object obj44 = -8;
													bool flag13 = obj44 == null;
													object obj45 = ~obj43;
													object obj46 = obj45 | flag13;
													if (obj46 == null)
													{
														// not recovered: Unmanaged memory load: [3CD6280]
														object obj47 = 0;
														object obj48 = array + 96;
														obj48 = obj47;
														// not recovered: Method not found @1833880
														int num5 = default;
														string text5 = num5.ToString();
														// not recovered: Unmanaged memory load: [v428 @ X23_v10-48]
														bool flag14 = (nint)0 < (nint)9;
														object obj49 = !flag14;
														// not recovered: Unmanaged memory load: [v428 @ X23_v10-48]
														object obj50 = -9;
														bool flag15 = obj50 == null;
														object obj51 = ~obj49;
														object obj52 = obj51 | flag15;
														if (obj52 == null)
														{
															object obj53 = array + 104;
															obj53 = text5;
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [v429 @ X23_v12-50]
															bool flag16 = (nint)0 < (nint)10;
															object obj54 = !flag16;
															// not recovered: Unmanaged memory load: [v429 @ X23_v12-50]
															object obj55 = -10;
															bool flag17 = obj55 == null;
															object obj56 = ~obj54;
															object obj57 = obj56 | flag17;
															if (obj57 == null)
															{
																// not recovered: Unmanaged memory load: [3CD4BD8]
																object obj58 = 0;
																object obj59 = array + 112;
																obj59 = obj58;
																// not recovered: Method not found @1833880
																string text6 = _0024OOKYvw(_1);
																// not recovered: Unmanaged memory load: [v430 @ X23_v14-58]
																bool flag18 = (nint)0 < (nint)11;
																object obj60 = !flag18;
																// not recovered: Unmanaged memory load: [v430 @ X23_v14-58]
																object obj61 = -11;
																bool flag19 = obj61 == null;
																object obj62 = ~obj60;
																object obj63 = obj62 | flag19;
																if (obj63 == null)
																{
																	object obj64 = array + 120;
																	obj64 = text6;
																	// not recovered: Method not found @1833880
																	string text7 = string.Concat(array);
																	object obj65;
																	if (_0024TxPTxp == 1)
																	{
																		if (~(_0024GJIVcr ? 1u : 0u) == 0)
																		{
																			// not recovered: Unmanaged memory load: [3CD62B0]
																			obj65 = 0;
																		}
																		else if (_0024mmkovw == num)
																		{
																			// not recovered: Unmanaged memory load: [3CD6270]
																			obj65 = 0;
																		}
																		else if (_0024mmkovw == num3)
																		{
																			// not recovered: Unmanaged memory load: [3CD6278]
																			obj65 = 0;
																		}
																		else
																		{
																			// not recovered: Unmanaged memory load: [3CD62B8]
																			obj65 = 0;
																		}
																	}
																	else
																	{
																		// not recovered: Unmanaged memory load: [3CD6288]
																		obj65 = 0;
																	}
																	// not recovered: Unmanaged memory load: [3CD6290]
																	object obj66 = 0;
																	// not recovered: Unmanaged memory load: [3CD6268]
																	object obj67 = 0;
																	return text7 + (string)obj66 + (string)obj65 + (string)obj67;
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
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		goto IL_08ae;
		IL_08ae:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000C88")]
	[Address(RVA = "0x19A7134", Offset = "0x19A3134", Length = "0x3A4")]
	private unsafe static string _0024YYSJTw(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v7+98]
		object obj3 = 0;
		Traitors.Role role;
		string text4;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_063c;
			}
			role = ((Traitors)obj3)._0024RDPaOs;
			object obj4 = role & (Traitors.Role)0xFF;
			object obj7;
			if ((nint)obj4 != 1)
			{
				if ((nint)obj4 != 2)
				{
					if ((nint)obj4 == 3)
					{
						int num = default;
						string text = num.ToString();
						int num2 = obj3 + 48;
						string text2 = ((int*)num2)->ToString();
						// not recovered: Unmanaged memory load: [3CD62E0]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [3CD4BC8]
						object obj6 = 0;
						string text3 = (string)obj5 + text + (string)obj6 + text2;
						text4 = text3;
						goto IL_064f;
					}
					// not recovered: Unmanaged memory load: [3CD62D8]
					obj7 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD62C8]
					obj7 = 0;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD62D0]
				obj7 = 0;
			}
			text4 = (string)obj7;
			goto IL_064f;
		}
		return _0024OOKYvw(_1);
		IL_063c:
		return (string)(object)new NullReferenceException();
		IL_064f:
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj8 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		if (array != null)
		{
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3CD62A8]
				object obj9 = 0;
				object obj10 = array + 32;
				obj10 = obj9;
				// not recovered: Method not found @1833880
				Color color = ((Traitors)obj3)._0024lLWtUp(role);
				Color color2 = default;
				string text5 = ColorUtility.ToHtmlStringRGB(in color2);
				// not recovered: Unmanaged memory load: [v336 @ X23_v5-8]
				object obj11 = 0 & 0xFFFFFFFEL;
				if (obj11 != null)
				{
					object obj12 = array + 40;
					obj12 = text5;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v339 @ X22_v6-10]
					bool flag = (nint)0 < (nint)2;
					object obj13 = !flag;
					// not recovered: Unmanaged memory load: [v339 @ X22_v6-10]
					object obj14 = -2;
					bool flag2 = obj14 == null;
					object obj15 = ~obj13;
					object obj16 = obj15 | flag2;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [3CD62F0]
						object obj17 = 0;
						object obj18 = array + 48;
						obj18 = obj17;
						// not recovered: Method not found @1833880
						string text6 = Traitors._0024uwqcCi(role);
						// not recovered: Unmanaged memory load: [v340 @ X22_v8-18]
						object obj19 = 0 & 0xFFFFFFFCL;
						if (obj19 != null)
						{
							object obj20 = array + 56;
							obj20 = text6;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v389 @ X21_v6-20]
							bool flag3 = (nint)0 < (nint)4;
							object obj21 = !flag3;
							// not recovered: Unmanaged memory load: [v389 @ X21_v6-20]
							object obj22 = -4;
							bool flag4 = obj22 == null;
							object obj23 = ~obj21;
							object obj24 = obj23 | flag4;
							if (obj24 == null)
							{
								// not recovered: Unmanaged memory load: [3CD62E8]
								object obj25 = 0;
								object obj26 = array + 64;
								obj26 = obj25;
								// not recovered: Method not found @1833880
								string text7 = _0024OOKYvw(_1);
								// not recovered: Unmanaged memory load: [v390 @ X21_v8-28]
								bool flag5 = (nint)0 < (nint)5;
								object obj27 = !flag5;
								// not recovered: Unmanaged memory load: [v390 @ X21_v8-28]
								object obj28 = -5;
								bool flag6 = obj28 == null;
								object obj29 = ~obj27;
								object obj30 = obj29 | flag6;
								if (obj30 == null)
								{
									object obj31 = array + 72;
									obj31 = text7;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v391 @ X21_v10-30]
									bool flag7 = (nint)0 < (nint)6;
									object obj32 = !flag7;
									// not recovered: Unmanaged memory load: [v391 @ X21_v10-30]
									object obj33 = -6;
									bool flag8 = obj33 == null;
									object obj34 = ~obj32;
									object obj35 = obj34 | flag8;
									if (obj35 == null)
									{
										// not recovered: Unmanaged memory load: [3CD6290]
										object obj36 = 0;
										object obj37 = array + 80;
										obj37 = obj36;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v392 @ X21_v12-38]
										object obj38 = 0 & 0xFFFFFFF8L;
										if (obj38 != null)
										{
											object obj39 = array + 88;
											obj39 = text4;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v393 @ X21_v14-40]
											bool flag9 = (nint)0 < (nint)8;
											object obj40 = !flag9;
											// not recovered: Unmanaged memory load: [v393 @ X21_v14-40]
											object obj41 = -8;
											bool flag10 = obj41 == null;
											object obj42 = ~obj40;
											object obj43 = obj42 | flag10;
											if (obj43 == null)
											{
												// not recovered: Unmanaged memory load: [3CD6268]
												object obj44 = 0;
												object obj45 = array + 96;
												obj45 = obj44;
												// not recovered: Method not found @1833880
												return string.Concat(array);
											}
										}
									}
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		goto IL_063c;
	}

	[Token(Token = "0x6000C89")]
	[Address(RVA = "0x19A7604", Offset = "0x19A3604", Length = "0x104")]
	public string _0024lQxBLT()
	{
		if (_0024TxPTxp == 2)
		{
			int num = (int)(_0024qaekZp & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				if (_0024qaekZp != 0)
				{
					// not recovered: Unmanaged memory load: [3CD6318]
					return (string)0;
				}
				// not recovered: Unmanaged memory load: [3CD6310]
				return (string)0;
			}
		}
		object obj2 = _0024qaekZp + 1;
		if (obj2 != null)
		{
			int num2 = (int)(_0024qaekZp & 0x80000000L);
			bool flag2 = num2 == 0;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				string text = Teams._0024MVTLNc(_0024qaekZp);
				// not recovered: Unmanaged memory load: [3CD6300]
				object obj4 = 0;
				return text + (string)obj4;
			}
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD6308]
		return (string)0;
	}

	[Token(Token = "0x6000C8A")]
	[Address(RVA = "0x19A74D8", Offset = "0x19A34D8", Length = "0x12C")]
	private static string _0024OOKYvw(float _1)
	{
		if (_1 < 0f)
		{
			// not recovered: Unmanaged memory load: [3CD62F8]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD5FC8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5F98]
		object obj2 = 0;
		// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		int num = default;
		string text = num.ToString();
		string text2 = num.ToString((string)obj);
		return text + (string)obj2 + text2;
	}

	[Token(Token = "0x6000C8B")]
	[Address(RVA = "0x19A7708", Offset = "0x19A3708", Length = "0x408")]
	public GameModes()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = 3;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v47 @ X0_v3+18]
			bool flag2 = (nint)0 == 0;
			obj3 = 3;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD6368]
				object obj4 = 0;
				obj3 = obj4;
				object obj5 = obj2 + 32;
				obj5 = obj4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v137 @ X21_v6-8]
				if ((object)(0 & 0xFFFFFFFEL) != null)
				{
					// not recovered: Unmanaged memory load: [3CD6338]
					object obj6 = 0;
					obj3 = obj6;
					object obj7 = obj2 + 40;
					obj7 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v112 @ X21_v8-10]
					object obj8 = (nint)0 >= (nint)2;
					// not recovered: Unmanaged memory load: [v112 @ X21_v8-10]
					if ((object)(~obj8 | ((object)(-2) == null)) == null)
					{
						// not recovered: Unmanaged memory load: [3CD6340]
						object obj9 = 0;
						object obj10 = obj2 + 48;
						obj10 = obj9;
						// not recovered: Method not found @1833880
						object obj11 = this + 32;
						obj11 = obj2;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj12 = default;
						bool flag3 = obj12 == null;
						obj3 = 3;
						if (flag3)
						{
							goto IL_0745;
						}
						// not recovered: Unmanaged memory load: [v116 @ X0_v25+18]
						bool flag4 = (nint)0 == 0;
						obj3 = 3;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [3CD6370]
							object obj13 = 0;
							obj3 = obj13;
							object obj14 = obj12 + 32;
							obj14 = obj13;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v166 @ X21_v10-8]
							if ((object)(0 & 0xFFFFFFFEL) != null)
							{
								// not recovered: Unmanaged memory load: [3CD6350]
								object obj15 = 0;
								obj3 = obj15;
								object obj16 = obj12 + 40;
								obj16 = obj15;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v113 @ X21_v12-10]
								object obj17 = (nint)0 >= (nint)2;
								// not recovered: Unmanaged memory load: [v113 @ X21_v12-10]
								if ((object)(~obj17 | ((object)(-2) == null)) == null)
								{
									object obj18 = obj12 + 48;
									obj18 = obj9;
									// not recovered: Method not found @1833880
									object obj19 = this + 40;
									obj19 = obj12;
									// not recovered: Method not found @1833880
									// not recovered: Unknown call target operand: "SzArrayNew"
									object obj20 = default;
									bool flag5 = obj20 == null;
									obj3 = 3;
									if (flag5)
									{
										goto IL_0745;
									}
									// not recovered: Unmanaged memory load: [v117 @ X0_v37+18]
									bool flag6 = (nint)0 == 0;
									obj3 = 3;
									if (!flag6)
									{
										// not recovered: Unmanaged memory load: [3CD6358]
										object obj21 = 0;
										obj3 = obj21;
										object obj22 = obj20 + 32;
										obj22 = obj21;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v167 @ X21_v14-8]
										if ((object)(0 & 0xFFFFFFFEL) != null)
										{
											// not recovered: Unmanaged memory load: [3CD6348]
											object obj23 = 0;
											obj3 = obj23;
											object obj24 = obj20 + 40;
											obj24 = obj23;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v168 @ X21_v16-10]
											object obj25 = (nint)0 >= (nint)2;
											// not recovered: Unmanaged memory load: [v168 @ X21_v16-10]
											if ((object)(~obj25 | ((object)(-2) == null)) == null)
											{
												// not recovered: Unmanaged memory load: [3CD6360]
												object obj26 = 0;
												// not recovered: Unmanaged memory load: [3CD4B30]
												object obj27 = 0;
												object obj28 = obj20 + 48;
												obj28 = obj26;
												// not recovered: Method not found @1833880
												object obj29 = this + 48;
												obj29 = obj20;
												// not recovered: Method not found @1833880
												// not recovered: Unknown call target operand: "SzArrayNew"
												object obj30 = default;
												bool flag7 = obj30 == null;
												obj3 = 3;
												if (!flag7)
												{
													object obj31 = obj30;
													// not recovered: Unmanaged memory load: [v202 @ X0_v49+18]
													nint num = 0;
													// not recovered: Unmanaged memory load: [v368 @ X8_v30+FC]
													if ((object)((nint)(object)(num * 0) >= 13) == null)
													{
														// not recovered: Unmanaged memory load: [3CD6330]
														object obj32 = 0;
														// not recovered: Unmanaged memory load: [3CD6328]
														object obj33 = 0;
														// not recovered: Unmanaged memory load: [3CD4D18]
														object obj34 = 0;
														object obj35 = obj30 + 32;
														// not recovered: Method not found @3AE3D60
														object obj36 = this + 56;
														obj36 = obj30;
														// not recovered: Method not found @1833880
														_ = 1056964608;
														// not recovered: Unmanaged memory load: [A1CEA8]
														padSize = (Vector3)0;
														// not recovered: Unmanaged memory load: [A1D2D0]
														killLimit = 0;
														// not recovered: Unmanaged memory load: [A1CCE8]
														captureTime = 0f;
														townTime = 300f;
														// not recovered: Unmanaged memory load: [A1C540]
														_0024qaekZp = 0;
														// not recovered: Unknown call target operand: "SzArrayNew"
														object obj37 = this + 152;
														object obj38 = default;
														obj37 = obj38;
														// not recovered: Method not found @1833880
														// not recovered: Unknown call target operand: "SzArrayNew"
														object obj39 = this + 160;
														object obj40 = default;
														obj39 = obj40;
														// not recovered: Method not found @1833880
														Dictionary<System.__Canon, int> dictionary = new Dictionary<System.__Canon, int>();
														object obj41 = this + 168;
														obj41 = dictionary;
														// not recovered: Method not found @1833880
														_0024rGsUdC = -1;
														// not recovered: Unknown call target operand: "SzArrayNew"
														object obj42 = this + 208;
														object obj43 = default;
														obj42 = obj43;
														// not recovered: Method not found @1833880
														base._002Ector();
														return;
													}
													object obj44 = 10653696 + 1401;
													object obj45 = 10645504 + 675;
													// not recovered: Method not found @1833D84
												}
												else
												{
													object obj46 = 10809344 + 1;
													// not recovered: Method not found @1833D88
												}
												throw new ArgumentNullException();
											}
										}
									}
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		goto IL_0745;
		IL_0745:
		throw new NullReferenceException();
	}
}
