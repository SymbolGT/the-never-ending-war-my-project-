using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(620)]
[Token(Token = "0x200020D")]
public class Traitors : MonoBehaviour
{
	[Token(Token = "0x200020E")]
	public enum Role : byte
	{
		[Token(Token = "0x40015EF")]
		None,
		[Token(Token = "0x40015F0")]
		Innocent,
		[Token(Token = "0x40015F1")]
		Traitor,
		[Token(Token = "0x40015F2")]
		Hero
	}

	[Token(Token = "0x200020F")]
	private class _0024vUpSgj
	{
		[Token(Token = "0x40015F3")]
		[FieldOffset(Offset = "0x10")]
		public Role _0024ERgGZO;

		[Token(Token = "0x40015F4")]
		[FieldOffset(Offset = "0x11")]
		public bool _0024AYlJEB;

		[Token(Token = "0x600116E")]
		[Address(RVA = "0x1A2202C", Offset = "0x1A1E02C", Length = "0x8")]
		public _0024vUpSgj()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40015C7")]
	private static Traitors _0024uGUuRz;

	[Token(Token = "0x40015C8")]
	public const byte _0024gCZgVl = 23;

	[Token(Token = "0x40015C9")]
	public const byte _0024iYzKZh = 26;

	[Token(Token = "0x40015CA")]
	[FieldOffset(Offset = "0x20")]
	public string traitorGun;

	[Token(Token = "0x40015CB")]
	[FieldOffset(Offset = "0x28")]
	public string heroGun;

	[Token(Token = "0x40015CC")]
	[FieldOffset(Offset = "0x30")]
	public int heroMistakes;

	[Token(Token = "0x40015CD")]
	[FieldOffset(Offset = "0x34")]
	public int playersPerTraitor;

	[Token(Token = "0x40015CE")]
	[FieldOffset(Offset = "0x38")]
	public float graceTime;

	[Token(Token = "0x40015CF")]
	[FieldOffset(Offset = "0x3C")]
	public float takeReach;

	[Token(Token = "0x40015D0")]
	[FieldOffset(Offset = "0x40")]
	public Color innocentColor;

	[Token(Token = "0x40015D1")]
	[FieldOffset(Offset = "0x50")]
	public Color traitorColor;

	[Token(Token = "0x40015D2")]
	[FieldOffset(Offset = "0x60")]
	public Color heroColor;

	[Token(Token = "0x40015D3")]
	[FieldOffset(Offset = "0x70")]
	private readonly Dictionary<uint, _0024vUpSgj> _0024vKxyeH;

	[Token(Token = "0x40015D4")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<uint> _0024dnPpag;

	[Token(Token = "0x40015D5")]
	private const int _0024KdLJEM = 64;

	[Token(Token = "0x40015D6")]
	[FieldOffset(Offset = "0x80")]
	private readonly byte[] _0024GBFcNL;

	[Token(Token = "0x40015D7")]
	[FieldOffset(Offset = "0x88")]
	private readonly byte[] _0024pyGTWG;

	[Token(Token = "0x40015D8")]
	[FieldOffset(Offset = "0x90")]
	private byte _0024lBCkWn;

	[Token(Token = "0x40015D9")]
	[FieldOffset(Offset = "0x91")]
	private bool _0024QDppVp;

	[Token(Token = "0x40015DA")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024lgEEke;

	[Token(Token = "0x40015DB")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<uint, float> _0024nMpBRS;

	[Token(Token = "0x40015DC")]
	[FieldOffset(Offset = "0xA0")]
	private readonly Dictionary<uint, float> _0024tFZZhR;

	[Token(Token = "0x40015DD")]
	[FieldOffset(Offset = "0xA8")]
	private int _0024HLpqAO;

	[Token(Token = "0x40015DE")]
	[FieldOffset(Offset = "0xAC")]
	private bool _0024qxpnVV;

	[Token(Token = "0x40015DF")]
	[FieldOffset(Offset = "0xAD")]
	private bool _0024mWBpZi;

	[Token(Token = "0x40015E0")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024tOBbEG;

	[Token(Token = "0x40015E1")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024zlcHIm;

	[Token(Token = "0x40015E2")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024MQkxAE;

	[Token(Token = "0x40015E3")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024psPvzT;

	[Token(Token = "0x40015E4")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024vngHOx;

	[Token(Token = "0x40015E5")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024pqQroy;

	[Token(Token = "0x40015E6")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 _0024zsrtnU;

	[Token(Token = "0x40015E7")]
	[FieldOffset(Offset = "0xD4")]
	private Vector3 _0024NFAimS;

	[Token(Token = "0x40015E8")]
	[FieldOffset(Offset = "0xE0")]
	private bool _0024ezZEhy;

	[Token(Token = "0x40015E9")]
	[FieldOffset(Offset = "0xE8")]
	private GameObject _0024CHuQhx;

	[Token(Token = "0x40015EA")]
	[FieldOffset(Offset = "0xF0")]
	private float _0024DQwrxg;

	[Token(Token = "0x40015EB")]
	[FieldOffset(Offset = "0xF4")]
	private int _0024NFskef;

	[Token(Token = "0x40015EC")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024ZRRDef;

	[CompilerGenerated]
	[Token(Token = "0x40015ED")]
	[FieldOffset(Offset = "0x100")]
	private string _0024Jjwszv;

	[Token(Token = "0x17000249")]
	public static Traitors _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001137")]
		[Address(RVA = "0x1A20E00", Offset = "0x1A1CE00", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Traitors)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001138")]
		[Address(RVA = "0x1A20E48", Offset = "0x1A1CE48", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700024A")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6001139")]
		[Address(RVA = "0x1A20EA0", Offset = "0x1A1CEA0", Length = "0x8")]
		get
		{
			return _0024Jjwszv;
		}
		[CompilerGenerated]
		[Token(Token = "0x600113A")]
		[Address(RVA = "0x1A20EA8", Offset = "0x1A1CEA8", Length = "0x10")]
		private set
		{
			object obj = this + 256;
			_0024Jjwszv = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700024B")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600113B")]
		[Address(RVA = "0x1A1941C", Offset = "0x1A1541C", Length = "0x14C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			// not recovered: Unmanaged memory load: [3CD6200]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v67 @ X8_v12+98]
			object obj7 = 0;
			UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v82 @ X8_v17+98]
			object obj11 = 0;
			if ((bool)(UnityEngine.Object)obj11 && (bool)(UnityEngine.Object)obj3 && (bool)(UnityEngine.Object)obj7)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v53 @ X19_v3 (UnityEngine.Object)+110]
					if ((nint)0 != 1)
					{
						goto IL_0117;
					}
					if (obj7 != null)
					{
						// not recovered: Unmanaged memory load: [v70 @ X20_v2 (UnityEngine.Object)+84]
						object obj12 = -2;
						return obj12 == null;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_0117;
			IL_0117:
			return false;
		}
	}

	[Token(Token = "0x1700024C")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x600113C")]
		[Address(RVA = "0x1A1A7BC", Offset = "0x1A167BC", Length = "0x80")]
		get
		{
			if (!_0024RNniif)
			{
				return false;
			}
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v6+98]
			object obj3 = 0;
			string _ = _0024nsvnMH();
			if (obj3 != null)
			{
				_0024vUpSgj obj4 = ((Traitors)obj3)._0024BDThnj(_);
				if (obj4 != null)
				{
					bool flag = !obj4._0024AYlJEB;
					return !flag;
				}
				return true;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x1700024D")]
	public Role _0024RDPaOs
	{
		[Token(Token = "0x600113D")]
		[Address(RVA = "0x1A1F190", Offset = "0x1A1B190", Length = "0x38")]
		get
		{
			string _ = _0024nsvnMH();
			_0024vUpSgj obj = _0024BDThnj(_);
			bool flag = obj == null;
			Role result = (Role)(int)obj;
			if (!flag)
			{
				result = ((~(obj._0024AYlJEB ? 1u : 0u) != 0) ? obj._0024ERgGZO : Role.None);
			}
			return result;
		}
	}

	[Token(Token = "0x1700024E")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600113E")]
		[Address(RVA = "0x1A2105C", Offset = "0x1A1D05C", Length = "0x50")]
		get
		{
			if (_0024RNniif)
			{
				Role role = _0024RDPaOs;
				object obj = role & (Role)0xFF;
				if ((nint)obj == 2)
				{
					return true;
				}
				Role role2 = _0024RDPaOs;
				object obj2 = role2 & (Role)0xFF;
				object obj3 = obj2 - 3;
				return obj3 == null;
			}
			return false;
		}
	}

	[Token(Token = "0x1700024F")]
	public int _0024WGppCI
	{
		[Token(Token = "0x600113F")]
		[Address(RVA = "0x1A210AC", Offset = "0x1A1D0AC", Length = "0x8")]
		get
		{
			return _0024HLpqAO;
		}
	}

	[Token(Token = "0x17000250")]
	public byte _0024OrCBuW
	{
		[Token(Token = "0x6001140")]
		[Address(RVA = "0x1A210B4", Offset = "0x1A1D0B4", Length = "0x8")]
		get
		{
			return _0024lBCkWn;
		}
	}

	[Token(Token = "0x6001141")]
	[Address(RVA = "0x1A210BC", Offset = "0x1A1D0BC", Length = "0x90")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
		object obj6 = this + 256;
		_0024Jjwszv = (string)obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001142")]
	[Address(RVA = "0x1A2114C", Offset = "0x1A1D14C", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD79E8]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6001143")]
	[Address(RVA = "0x1A211CC", Offset = "0x1A1D1CC", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD79E8]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x6001144")]
	[Address(RVA = "0x1A2124C", Offset = "0x1A1D24C", Length = "0x2C")]
	private void _0024yhnZuX()
	{
		// not recovered: Method not found @26BF84C
		_0024HLpqAO = 0;
		_0024MSDdNr();
	}

	[Token(Token = "0x6001145")]
	[Address(RVA = "0x1A20EB8", Offset = "0x1A1CEB8", Length = "0x108")]
	private static string _0024nsvnMH()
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

	[Token(Token = "0x6001146")]
	[Address(RVA = "0x1A21304", Offset = "0x1A1D304", Length = "0x78")]
	public static uint _0024uQCQau(string _1)
	{
		if (_1 != null)
		{
			bool flag = _1._stringLength < 1;
			uint result = 2166136261u;
			if (!flag)
			{
				int num = 0;
				do
				{
					char c = _1[num];
					int num2 = c & 0xFFFF;
					num++;
					int num3 = (int)(0x811C9DC5L ^ num2);
					result = (uint)(num3 * 16777619);
				}
				while (num < _1._stringLength);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001147")]
	[Address(RVA = "0x1A20FC0", Offset = "0x1A1CFC0", Length = "0x9C")]
	private _0024vUpSgj _0024BDThnj(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		_0024vUpSgj result = null;
		if (obj == null)
		{
			uint key = _0024uQCQau(_1);
			if (_0024vKxyeH == null)
			{
				return (_0024vUpSgj)(object)new NullReferenceException();
			}
			bool flag3 = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).TryGetValue(key, out System.__Canon value);
			bool flag4 = !flag3;
			object obj2 = !flag4;
			object obj3 = ~obj2;
			result = (_0024vUpSgj)(object)((obj3 != null) ? null : value);
		}
		return result;
	}

	[Token(Token = "0x6001148")]
	[Address(RVA = "0x1A1AA24", Offset = "0x1A16A24", Length = "0x84")]
	public static bool _0024JcZzpy(string _1)
	{
		if (!_0024RNniif)
		{
			return false;
		}
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v39 @ X8_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			_0024vUpSgj obj4 = ((Traitors)obj3)._0024BDThnj(_1);
			if (obj4 != null)
			{
				bool flag = !obj4._0024AYlJEB;
				return !flag;
			}
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6001149")]
	[Address(RVA = "0x1A2137C", Offset = "0x1A1D37C", Length = "0xB8")]
	public static bool _0024UybcHR(string _1)
	{
		bool result;
		if (_0024RNniif)
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v77 @ X8_v5+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				Role role = ((Traitors)obj3)._0024RDPaOs;
				object obj4 = role & (Role)0xFF;
				if ((nint)obj4 != 2)
				{
					goto IL_00d0;
				}
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v155 @ X8_v11+98]
				object obj6 = 0;
				if (obj6 != null)
				{
					_0024vUpSgj obj7 = ((Traitors)obj6)._0024BDThnj(_1);
					bool flag = obj7 == null;
					result = (byte)(int)obj7 != 0;
					if (!flag)
					{
						object obj8 = obj7._0024ERgGZO - 2;
						bool flag2 = obj8 == null;
						result = flag2;
					}
					goto IL_0166;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00d0;
		IL_00d0:
		result = false;
		goto IL_0166;
		IL_0166:
		return result;
	}

	[Token(Token = "0x600114A")]
	[Address(RVA = "0x1A21434", Offset = "0x1A1D434", Length = "0x78")]
	public Color _0024lLWtUp(Role _1)
	{
		object obj = _1 & (Role)0xFF;
		if ((nint)obj == 3 || (nint)obj == 2 || (nint)obj == 1)
		{
		}
		return (Color)this;
	}

	[Token(Token = "0x600114B")]
	[Address(RVA = "0x1A214AC", Offset = "0x1A1D4AC", Length = "0x8C")]
	public static string _0024uwqcCi(Role _1)
	{
		object obj = _1 - 1;
		object obj2 = obj & 0xFF;
		bool flag = (nint)obj2 < 2;
		object obj3 = !flag;
		object obj4 = obj2 - 2;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		if (obj6 == null)
		{
			object obj7 = obj & 0xFF;
			object obj8 = 61775872 + 640;
			// not recovered: Unmanaged memory load: [v53 @ X9_v4+v51 @ X8_v7*8]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD7A00]
		return (string)0;
	}

	[Token(Token = "0x600114C")]
	[Address(RVA = "0x1A21538", Offset = "0x1A1D538", Length = "0x30")]
	private static int _0024syNLyw(int _1, int _2)
	{
		object obj = _2 - 1;
		bool flag = (nint)obj < 0;
		bool flag2 = obj == null;
		int num = _2 ^ 1;
		int num2 = _2 ^ obj;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		int num4 = _1 - 1;
		bool flag4 = flag == flag3;
		object obj2 = !flag2;
		object obj3 = flag4 & obj2;
		object obj4 = ~obj3;
		int num5 = ((obj4 != null) ? 1 : _2);
		object obj5 = num4 + _2;
		object obj6 = num4 - 1;
		bool flag5 = (nint)obj6 < 0;
		bool flag6 = obj6 == null;
		int num6 = num4 ^ 1;
		int num7 = num4 ^ obj6;
		int num8 = num6 & num7;
		bool flag7 = num8 < 0;
		int num9 = obj5 / num5;
		bool flag8 = flag5 == flag7;
		object obj7 = !flag6;
		object obj8 = flag8 & obj7;
		object obj9 = ~obj8;
		if (obj9 != null)
		{
			num4 = 1;
		}
		object obj10 = num9 - num4;
		bool flag9 = (nint)obj10 < 0;
		int num10 = num9 ^ num4;
		int num11 = num9 ^ obj10;
		int num12 = num10 & num11;
		bool flag10 = num12 < 0;
		bool flag11 = flag9 == flag10;
		object obj11 = !flag11;
		object obj12 = ~obj11;
		if (obj12 == null)
		{
			num4 = num9;
		}
		if (num9 >= 1)
		{
			return num4;
		}
		return 1;
	}

	[Token(Token = "0x600114D")]
	[Address(RVA = "0x1A21568", Offset = "0x1A1D568", Length = "0x5C0")]
	public unsafe void _0024MSXrjR()
	{
		List<uint> list = _0024dnPpag;
		bool flag = _0024dnPpag == null;
		object obj = 0;
		object obj6;
		nint num6 = default;
		object obj10;
		object obj16 = default;
		object obj3;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X8_v3 (System.Collections.Generic.List`1<System.UInt32>)+1C]
			obj3 = (nint)0 + (nint)1;
			int num15 = 0;
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v299 @ X0_v54+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD7A10]
			obj6 = 0;
			// not recovered: Unmanaged memory load: [v301 @ X8_v34+10]
			object obj7 = 0 & 0x80000000L;
			bool flag2 = obj7 == null;
			object obj8 = !flag2;
			if (obj8 != null)
			{
				goto IL_0266;
			}
			List<uint> list2 = _0024dnPpag;
			string _ = _0024nsvnMH();
			uint num = _0024uQCQau(_);
			bool flag3 = _0024dnPpag == null;
			obj = 0;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+10]
				object obj9 = 0;
				obj3 = obj6;
				// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+1C]
				obj10 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+10]
				bool flag4 = (nint)0 == 0;
				obj = 0;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
					obj10 = 0;
					// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v177 @ X8_v67+18]
					bool flag5 = num2 < 0;
					object obj11 = !flag5;
					// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v177 @ X8_v67+18]
					object obj12 = num3 - 0;
					bool flag6 = obj12 == null;
					if (obj11 == null)
					{
						// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
						object obj13 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v177 @ X8_v67+18]
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v177 @ X8_v67+18]
						bool flag7 = num4 < 0;
						obj11 = !flag7;
						// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v177 @ X8_v67+18]
						obj12 = num5 - 0;
						flag6 = obj12 == null;
						obj = 0;
						num6 = (int)num;
						if (obj11 != null)
						{
							goto IL_0d70;
						}
						// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+10]
						nint num7 = 0;
						// not recovered: Unmanaged memory load: [v182 @ X20_v31 (System.Collections.Generic.List`1<System.UInt32>)+18]
						object obj14 = num7 + 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v154 @ X9_v30+38]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [v393 @ X8_v68+58]
						obj16 = 0;
						_0024dnPpag.AddWithResize(num);
					}
					goto IL_0266;
				}
			}
		}
		goto IL_0d29;
		IL_0421:
		// not recovered: Method not found @186D9C8
		obj16 = 0;
		goto IL_0ed1;
		IL_0ed1:
		// not recovered: Unmanaged memory load: [v809 @ X0_v64+8]
		num6 = 0;
		// not recovered: Indirect call: [v809 @ X0_v64] (should have been resolved before IL gen)
		object obj17 = default;
		if (obj17 == null)
		{
			goto IL_0ac6;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj19 = 0;
		object obj20 = obj16;
		object obj21 = obj10;
		object obj22 = obj17;
		bool flag9 = default;
		object obj27 = default;
		OutOfMemoryException ex3 = default;
		object obj28 = default;
		object obj30 = default;
		UnityEngine.Object obj35 = default;
		while (true)
		{
			object obj23 = obj22;
			// not recovered: Unmanaged memory load: [v925 @ X8_v49+126]
			obj3 = 0;
			// not recovered: Unmanaged memory load: [v925 @ X8_v49+126]
			if ((nint)0 == 0)
			{
				goto IL_0562;
			}
			// not recovered: Unmanaged memory load: [v925 @ X8_v49+90]
			object obj24 = (nint)0 + (nint)8;
			bool flag8 = flag9;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v987 @ X10_v43-8]
				bool flag10 = 0 < (nint)obj18;
				object obj11 = !flag10;
				// not recovered: Unmanaged memory load: [v987 @ X10_v43-8]
				object obj12 = 0 - obj18;
				// not recovered: Unmanaged memory load: [v987 @ X10_v43-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v925 @ X8_v49+126]
				obj3 = -1;
				bool flag11 = (nint)obj3 < 1;
				obj11 = !flag11;
				obj12 = obj3 - 1;
				bool flag6 = obj12 == null;
				obj21 = obj24 + 16;
				flag9 = (nint)obj3 != 1;
				flag8 = flag9;
				obj24 = obj21;
				if (flag9)
				{
					continue;
				}
				goto IL_0562;
			}
			obj3 = obj24;
			object obj25 = obj23 + obj24;
			object obj26 = obj25 + 304;
			flag9 = flag8;
			obj16 = obj20;
			obj21 = obj24;
			goto IL_0f68;
			IL_06c7:
			// not recovered: Method not found @186D9C8
			obj16 = 0;
			goto IL_1015;
			IL_0cef:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0cfd;
			IL_0cfd:
			NullReferenceException ex2 = new NullReferenceException();
			obj27 = (object)(&obj);
			ex3 = null;
			obj28 = 0;
			obj10 = obj21;
			goto IL_0d29;
			IL_0562:
			// not recovered: Method not found @186D9C8
			obj16 = 0;
			goto IL_0f68;
			IL_0f68:
			// not recovered: Unmanaged memory load: [v1002 @ X0_v71+8]
			num6 = 0;
			// not recovered: Indirect call: [v1002 @ X0_v71] (should have been resolved before IL gen)
			object obj29 = obj30 & 1;
			bool flag12 = obj29 == null;
			obj10 = obj21;
			if (flag12)
			{
				break;
			}
			if (obj17 != null)
			{
				object obj31 = obj17;
				// not recovered: Unmanaged memory load: [v1008 @ X8_v54+126]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v1008 @ X8_v54+126]
				if ((nint)0 == 0)
				{
					goto IL_06c7;
				}
				// not recovered: Unmanaged memory load: [v1008 @ X8_v54+90]
				object obj32 = (nint)0 + (nint)8;
				bool flag13 = flag9;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1086 @ X10_v38-8]
					bool flag14 = 0 < (nint)obj19;
					object obj11 = !flag14;
					// not recovered: Unmanaged memory load: [v1086 @ X10_v38-8]
					object obj12 = 0 - obj19;
					// not recovered: Unmanaged memory load: [v1086 @ X10_v38-8]
					if (0 == (nint)obj19)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1008 @ X8_v54+126]
					obj3 = -1;
					bool flag15 = (nint)obj3 < 1;
					obj11 = !flag15;
					obj12 = obj3 - 1;
					bool flag6 = obj12 == null;
					obj21 = obj32 + 16;
					flag9 = (nint)obj3 != 1;
					flag13 = flag9;
					obj32 = obj21;
					if (flag9)
					{
						continue;
					}
					goto IL_06c7;
				}
				obj3 = obj32;
				object obj33 = obj31 + obj32;
				object obj34 = obj33 + 304;
				flag9 = flag13;
				obj21 = obj32;
				goto IL_1015;
			}
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0cef;
			IL_1015:
			// not recovered: Indirect call: [v1104 @ X0_v79] (should have been resolved before IL gen)
			bool flag16 = obj35;
			bool flag17 = !flag16;
			uint num8 = 0u;
			if (!flag17)
			{
				bool flag18 = (object)obj35 == null;
				num6 = unchecked((nint)null);
				if (flag18)
				{
					goto IL_0cef;
				}
				// not recovered: Unmanaged memory load: [v1108 @ X0_v81 (UnityEngine.Object)+100]
				object obj36 = 0 & 0x80000000L;
				bool flag19 = obj36 == null;
				object obj37 = !flag19;
				num8 = 0u;
				if (obj37 == null)
				{
					List<uint> list3 = _0024dnPpag;
					bool flag20 = _0024dnPpag == null;
					num6 = unchecked((nint)null);
					if (flag20)
					{
						goto IL_0cfd;
					}
					// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
					bool flag21 = (nint)0 < (nint)63;
					object obj11 = !flag21;
					// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
					object obj12 = -63;
					bool flag6 = obj12 == null;
					// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
					flag9 = (nint)0 > (nint)63;
					num8 = 0u;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [v1108 @ X0_v81 (UnityEngine.Object)+20]
						uint num9 = _0024uQCQau((string)0);
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+10]
						object obj38 = 0;
						obj3 = obj6;
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+1C]
						obj10 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+10]
						bool flag22 = (nint)0 == 0;
						obj27 = (object)(&obj);
						obj = obj17;
						ex3 = null;
						obj28 = 0;
						num6 = (int)num9;
						if (flag22)
						{
							goto IL_0d37;
						}
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
						obj10 = 0;
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
						nint num10 = 0;
						// not recovered: Unmanaged memory load: [v239 @ X8_v60+18]
						bool flag23 = num10 < 0;
						obj11 = !flag23;
						// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
						nint num11 = 0;
						// not recovered: Unmanaged memory load: [v239 @ X8_v60+18]
						obj12 = num11 - 0;
						flag6 = obj12 == null;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							object obj39 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v239 @ X8_v60+18]
							obj3 = 0;
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							nint num12 = 0;
							// not recovered: Unmanaged memory load: [v239 @ X8_v60+18]
							bool flag24 = num12 < 0;
							obj11 = !flag24;
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							nint num13 = 0;
							// not recovered: Unmanaged memory load: [v239 @ X8_v60+18]
							obj12 = num13 - 0;
							flag6 = obj12 == null;
							obj27 = (object)(&obj);
							obj = obj17;
							ex3 = null;
							obj28 = 0;
							num6 = (int)num9;
							if (obj11 != null)
							{
								goto IL_0d45;
							}
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+10]
							nint num14 = 0;
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							object obj40 = num14 + 0;
							num8 = num9;
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							obj21 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v154 @ X9_v30+38]
							object obj41 = 0;
							// not recovered: Unmanaged memory load: [v1123 @ X8_v61+58]
							obj16 = 0;
							_0024dnPpag.AddWithResize(num9);
							num8 = num9;
							// not recovered: Unmanaged memory load: [v241 @ X20_v30 (System.Collections.Generic.List`1<System.UInt32>)+18]
							obj21 = 0;
						}
					}
				}
			}
			bool flag25 = obj17 == null;
			object obj42 = !flag25;
			num6 = (int)num8;
			obj10 = obj21;
			obj20 = obj16;
			obj22 = obj17;
			if (obj42 != null)
			{
				continue;
			}
			goto IL_0ac6;
		}
		obj27 = (object)(&obj);
		ex3 = null;
		obj28 = 0;
		object obj43 = 3;
		goto IL_119d;
		IL_119d:
		object obj44 = obj27;
		if (obj27 == null)
		{
			goto IL_108f;
		}
		object obj45 = obj44;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v657 @ X8_v8+126]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v657 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_0ba9;
		}
		// not recovered: Unmanaged memory load: [v657 @ X8_v8+90]
		object obj46 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v836 @ X10_v9-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v657 @ X8_v8+126]
			obj3 = -1;
			obj10 = obj46 + 16;
			bool flag26 = (nint)obj3 != 1;
			obj46 = obj10;
			if (flag26)
			{
				continue;
			}
			goto IL_0ba9;
		}
		obj3 = obj46;
		object obj47 = obj45 + obj46;
		object obj48 = obj47 + 304;
		obj10 = obj46;
		goto IL_10db;
		IL_0d70:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj28 = 1;
		}
		else
		{
			if (num6 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj49 = default;
			ex3 = (OutOfMemoryException)obj49;
		}
		obj43 = 0;
		goto IL_119d;
		IL_0d37:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0d45;
		IL_0d45:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		goto IL_0d53;
		IL_0d29:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0d37;
		IL_0266:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj50 = 0;
		object obj51 = obj50;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj52 = 0;
		object obj53 = obj52;
		// not recovered: Unmanaged memory load: [v484 @ X0_v60+98]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v178 @ X8_v41+DC]
		obj10 = 0;
		UnityEngine.Object obj54 = (UnityEngine.Object)obj3;
		bool flag27 = (UnityEngine.Object)obj3;
		bool flag28 = !flag27;
		obj = 0;
		if (flag28)
		{
			goto IL_0c66;
		}
		bool flag29 = obj3 == null;
		obj = 0;
		num6 = unchecked((nint)null);
		if (!flag29)
		{
			// not recovered: Unmanaged memory load: [v183 @ X20_v20 (UnityEngine.Object)+50]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v183 @ X20_v20 (UnityEngine.Object)+50]
			bool flag30 = (nint)0 == 0;
			obj = 0;
			num6 = unchecked((nint)null);
			if (!flag30)
			{
				object obj56 = obj55;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj10 = 0;
				// not recovered: Unmanaged memory load: [v568 @ X8_v42+126]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v568 @ X8_v42+126]
				if ((nint)0 == 0)
				{
					goto IL_0421;
				}
				// not recovered: Unmanaged memory load: [v568 @ X8_v42+90]
				object obj57 = (nint)0 + (nint)8;
				bool flag31 = flag9;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v749 @ X10_v48-8]
					bool flag32 = 0 < (nint)obj10;
					object obj11 = !flag32;
					// not recovered: Unmanaged memory load: [v749 @ X10_v48-8]
					object obj12 = 0 - obj10;
					// not recovered: Unmanaged memory load: [v749 @ X10_v48-8]
					if (0 == (nint)obj10)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v568 @ X8_v42+126]
					obj3 = -1;
					bool flag33 = (nint)obj3 < 1;
					obj11 = !flag33;
					obj12 = obj3 - 1;
					bool flag6 = obj12 == null;
					obj10 = obj57 + 16;
					flag9 = (nint)obj3 != 1;
					flag31 = flag9;
					obj57 = obj10;
					if (flag9)
					{
						continue;
					}
					goto IL_0421;
				}
				obj3 = obj57;
				object obj58 = obj56 + obj57;
				object obj59 = obj58 + 304;
				flag9 = flag31;
				obj10 = obj57;
				goto IL_0ed1;
			}
		}
		goto IL_0d29;
		IL_0ac6:
		throw new NullReferenceException();
		IL_108f:
		bool flag34 = ex3 == null;
		object obj60 = !flag34;
		if (obj60 != null)
		{
			goto IL_0d53;
		}
		bool flag35 = obj28 == null;
		object obj61 = !flag35;
		OutOfMemoryException ex9 = ex3;
		if (obj61 == null)
		{
			if ((nint)obj43 != 3)
			{
				bool flag36 = obj43 == null;
				object obj62 = !flag36;
				if (obj62 != null)
				{
					return;
				}
			}
			goto IL_0c66;
		}
		goto IL_0d61;
		IL_0ba9:
		// not recovered: Method not found @186D9C8
		obj16 = 0;
		goto IL_10db;
		IL_0d61:
		// not recovered: Method not found @186C100
		goto IL_0d70;
		IL_0c66:
		_0024tdFoRS(_0024dnPpag);
		_0024XQabfF(_1: true);
		// not recovered: Unmanaged memory load: [3CD6C68]
		object obj63 = 0;
		object obj64 = obj63;
		// not recovered: Unmanaged memory load: [v652 @ X8_v24+98]
		object obj65 = 0;
		if (!(UnityEngine.Object)obj65)
		{
			return;
		}
		List<uint> list4 = _0024dnPpag;
		bool flag37 = _0024dnPpag == null;
		num6 = unchecked((nint)null);
		if (!flag37)
		{
			object obj66 = obj63;
			// not recovered: Unmanaged memory load: [v947 @ X9_v17+98]
			obj3 = 0;
			bool flag38 = obj3 == null;
			num6 = unchecked((nint)null);
			if (!flag38)
			{
				object obj67 = obj3;
				// not recovered: Unmanaged memory load: [v179 @ X8_v28 (System.Collections.Generic.List`1<System.UInt32>)+18]
				((TownGuns)obj67)._0024JeXmag(0);
				return;
			}
		}
		goto IL_0d29;
		IL_10db:
		// not recovered: Unmanaged memory load: [v902 @ X0_v5+8]
		num6 = 0;
		// not recovered: Indirect call: [v902 @ X0_v5] (should have been resolved before IL gen)
		goto IL_108f;
		IL_0d53:
		ex9 = new OutOfMemoryException();
		goto IL_0d61;
	}

	[Token(Token = "0x600114E")]
	[Address(RVA = "0x1A21B28", Offset = "0x1A1DB28", Length = "0x27C")]
	private void _0024tdFoRS(List<uint> _1)
	{
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		int num = 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		object obj = -1;
		if ((nint)obj >= 1)
		{
			object obj5;
			do
			{
				int num2 = num - 1;
				int index = UnityEngine.Random.Range(0, num);
				uint value = _1[num2];
				uint value2 = _1[index];
				_1[num2] = value2;
				_1[index] = value;
				bool flag = num2 < 1;
				object obj2 = !flag;
				object obj3 = num2 - 1;
				bool flag2 = obj3 == null;
				object obj4 = !flag2;
				obj5 = obj2 & obj4;
				num = num2;
			}
			while (obj5 != null);
		}
		int num3 = UnityEngine.Random.Range(1, 200);
		byte b = (byte)(_0024lBCkWn + num3);
		_0024HLpqAO = 0;
		_0024lBCkWn = b;
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		object obj6 = -2;
		bool flag3 = (nint)obj6 < 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		object obj7 = (nint)0 ^ (nint)2;
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		object obj8 = 0 ^ obj6;
		object obj9 = obj7 & obj8;
		bool flag4 = (nint)obj9 < 0;
		bool flag5 = flag3 == flag4;
		bool flag6 = !flag5;
		_0024QDppVp = flag6;
		// not recovered: Method not found @26BF84C
		_0024MSDdNr();
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		object obj10 = 0;
		object obj11 = playersPerTraitor - 1;
		bool flag7 = (nint)obj11 < 0;
		bool flag8 = obj11 == null;
		int num4 = playersPerTraitor ^ 1;
		int num5 = playersPerTraitor ^ obj11;
		int num6 = num4 & num5;
		bool flag9 = num6 < 0;
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		int num7 = (int)(-1);
		bool flag10 = flag7 == flag9;
		object obj12 = !flag8;
		object obj13 = flag10 & obj12;
		object obj14 = ~obj13;
		int num8 = ((obj14 != null) ? 1 : playersPerTraitor);
		object obj15 = num7 + playersPerTraitor;
		object obj16 = num7 - 1;
		bool flag11 = (nint)obj16 < 0;
		bool flag12 = obj16 == null;
		int num9 = num7 ^ 1;
		int num10 = num7 ^ obj16;
		int num11 = num9 & num10;
		bool flag13 = num11 < 0;
		int num12 = obj15 / num8;
		bool flag14 = flag11 == flag13;
		object obj17 = !flag12;
		object obj18 = flag14 & obj17;
		object obj19 = ~obj18;
		if (obj19 != null)
		{
			num7 = 1;
		}
		object obj20 = num12 - num7;
		bool flag15 = (nint)obj20 < 0;
		int num13 = num12 ^ num7;
		int num14 = num12 ^ obj20;
		int num15 = num13 & num14;
		bool flag16 = num15 < 0;
		bool flag17 = flag15 == flag16;
		object obj21 = !flag17;
		object obj22 = ~obj21;
		if (obj22 == null)
		{
			num7 = num12;
		}
		int num16 = ((num12 < 1) ? 1 : num7);
		if (num16 >= 1)
		{
			int num17 = 0;
			while (true)
			{
				// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
				obj10 = 0;
				int num18 = num17;
				// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
				if ((nint)num18 >= (nint)0)
				{
					break;
				}
				_0024odXkkS(_1, num17, _0024nMpBRS);
				num17++;
				if (num16 == num17)
				{
					// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
					obj10 = 0;
					break;
				}
			}
		}
		if (num16 < (nint)obj10)
		{
			_0024odXkkS(_1, num16, _0024tFZZhR);
		}
		if (~(_0024QDppVp ? 1u : 0u) == 0)
		{
			bool flag18 = (byte)((_0024lgEEke ? 1u : 0u) ^ 1u) != 0;
			_0024lgEEke = flag18;
		}
		// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
		if ((nint)0 >= (nint)1)
		{
			int num19 = 0;
			int num23;
			do
			{
				object obj23 = ((num16 != num19) ? ((object)1) : ((object)3));
				object obj24 = num19 - num16;
				bool flag19 = (nint)obj24 < 0;
				int num20 = num19 ^ num16;
				int num21 = num19 ^ obj24;
				int num22 = num20 & num21;
				bool flag20 = num22 < 0;
				bool flag21 = flag19 == flag20;
				object obj25 = !flag21;
				object obj26 = ~obj25;
				if (obj26 == null)
				{
					object obj27 = 2;
				}
				else
				{
					object obj27 = obj23;
				}
				if (~(_0024QDppVp ? 1u : 0u) == 0 && !_0024lgEEke)
				{
					object obj27 = 3;
				}
				uint key = _1[num19];
				// not recovered: Unmanaged memory load: [3CD7A20]
				object obj28 = 0;
				object value3 = new object();
				((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH)[key] = (System.__Canon)value3;
				num19++;
				num23 = num19;
				// not recovered: Unmanaged memory load: [_1 @ X1 (System.Collections.Generic.List`1<System.UInt32>)+18]
			}
			while ((nint)num23 < (nint)0);
		}
		_0024dECRsB();
	}

	[Token(Token = "0x600114F")]
	[Address(RVA = "0x1A21F14", Offset = "0x1A1DF14", Length = "0x118")]
	private static void _0024odXkkS(List<uint> _1, int _2, Dictionary<uint, float> _3)
	{
		// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<System.UInt32>)+18]
		bool flag = (nint)0 <= (nint)_2;
		float num = 0f;
		if (!flag)
		{
			int num2 = _2;
			int num4;
			do
			{
				uint _4 = _1[num2];
				float num3 = _0024HCUGyN(_4, _3);
				num = 0f + num3;
				num2++;
				num4 = num2;
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<System.UInt32>)+18]
			}
			while ((nint)num4 < (nint)0);
		}
		float value = UnityEngine.Random.value;
		// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<System.UInt32>)+18]
		bool flag2 = (nint)0 <= (nint)_2;
		int index = _2;
		if (!flag2)
		{
			float num5 = num * value;
			int num6 = _2;
			bool flag5;
			do
			{
				uint _5 = _1[num6];
				float num7 = _0024HCUGyN(_5, _3);
				num5 -= num7;
				bool flag3 = num5 < 0f;
				object obj = !flag3;
				bool flag4 = num5 == 0f;
				object obj2 = ~obj;
				object obj3 = obj2 | flag4;
				index = num6;
				if (obj3 != null)
				{
					break;
				}
				int num8 = num6 + 1;
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<System.UInt32>)+18]
				flag5 = (nint)num8 < (nint)0;
				index = num6;
				num6 = num8;
			}
			while (flag5);
		}
		uint value2 = _1[_2];
		uint value3 = _1[index];
		_1[_2] = value3;
		_1[index] = value2;
	}

	[Token(Token = "0x6001150")]
	[Address(RVA = "0x1A22068", Offset = "0x1A1E068", Length = "0x84")]
	private static float _0024HCUGyN(uint _1, Dictionary<uint, float> _2)
	{
		bool flag = _2.TryGetValue(_1, out var value);
		float num = value * 6f;
		float num2 = num + 1f;
		return 1f / num2;
	}

	[Token(Token = "0x6001151")]
	[Address(RVA = "0x1A22034", Offset = "0x1A1E034", Length = "0x34")]
	private void _0024dECRsB()
	{
		if (~(_0024QDppVp ? 1u : 0u) != 0)
		{
			_0024fLuOSx(_0024nMpBRS, Role.Traitor);
			_0024fLuOSx(_0024tFZZhR, Role.Hero);
		}
	}

	[Token(Token = "0x6001152")]
	[Address(RVA = "0x1A220EC", Offset = "0x1A1E0EC", Length = "0x1D0")]
	private unsafe void _0024fLuOSx(Dictionary<uint, float> _1, Role _2)
	{
		bool flag = _0024vKxyeH == null;
		Dictionary<uint, System.__Canon>.Enumerator enumerator = (Dictionary<uint, System.__Canon>.Enumerator)0;
		float value = 0f;
		Traitors traitors = this;
		object obj = 66646016;
		object obj4 = default;
		object obj5 = default;
		NullReferenceException ex3 = default;
		NullReferenceException ex4;
		Dictionary<uint, float> dictionary = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD7A28]
			traitors = (Traitors)0;
			// not recovered: Unmanaged memory load: [3CD7A30]
			obj = 0;
			Role role = default;
			object obj2 = role & (Role)0xFF;
			Dictionary<uint, System.__Canon>.Enumerator enumerator2 = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).GetEnumerator();
			enumerator = (Dictionary<uint, System.__Canon>.Enumerator)0;
			value = 0f;
			Dictionary<uint, System.__Canon>.Enumerator enumerator3 = default;
			object obj3 = default;
			while (enumerator3.MoveNext())
			{
				Dictionary<uint, float> dictionary2;
				if (dictionary != null)
				{
					bool flag2 = dictionary.TryGetValue(0u, out value);
					bool flag3 = obj3 == null;
					role = (Role)(byte)(&value);
					dictionary2 = null;
					if (!flag3)
					{
						role = (Role)(int)obj;
						float num = value * 0.5f;
						// not recovered: Unmanaged memory load: [v260 @ stack_-68+10]
						double num2 = ((0 != (nint)obj2) ? 0.0 : 1.0);
						float num3 = (dictionary[0u] = num + (float)num2);
						enumerator = (Dictionary<uint, System.__Canon>.Enumerator)num3;
						continue;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					dictionary2 = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = 0;
				obj5 = 0;
				ex3 = (NullReferenceException)(&enumerator3);
				dictionary = dictionary2;
				goto IL_01c3;
			}
			// not recovered: Method not found @27AFA94
			obj4 = 0;
			obj5 = 0;
			ex3 = (NullReferenceException)(&enumerator3);
			dictionary = null;
			ex4 = (NullReferenceException)(&enumerator3);
			goto IL_0154;
		}
		goto IL_01c3;
		IL_0154:
		bool flag4 = obj4 == null;
		object obj6 = !flag4;
		if (obj6 == null)
		{
			return;
		}
		goto IL_01d1;
		IL_036d:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_01c3:
		ex4 = new NullReferenceException();
		goto IL_01d1;
		IL_01d1:
		// not recovered: Method not found @186C100
		object obj7;
		OutOfMemoryException ex5;
		if ((nint)dictionary == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			obj7 = obj5;
		}
		else
		{
			bool flag5 = (nint)dictionary != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag5)
			{
				goto IL_036d;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @3AE3D80
			obj5 = obj8;
		}
		// not recovered: Method not found @27AFA94
		bool flag6 = obj7 == null;
		dictionary = null;
		ex4 = ex3;
		if (flag6)
		{
			goto IL_0154;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		dictionary = null;
		ex5 = ex7;
		goto IL_036d;
	}

	[Token(Token = "0x6001153")]
	[Address(RVA = "0x1A21DA4", Offset = "0x1A1DDA4", Length = "0x170")]
	private void _0024XQabfF(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = time + 2f;
		_0024MQkxAE = num;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X0_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v90 @ X8_v11+98]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)(UnityEngine.Object)obj6 && ((RoomManager)obj6)._0024WGppCI)
		{
			int _2 = _0024QufWsN();
			((PlayerNetwork)obj3)._0024JyIUcS(_0024GBFcNL, _2, _1);
		}
	}

	[Token(Token = "0x6001154")]
	[Address(RVA = "0x1A222BC", Offset = "0x1A1E2BC", Length = "0x3D8")]
	private unsafe int _0024QufWsN()
	{
		byte[] array = _0024GBFcNL;
		bool flag = _0024GBFcNL == null;
		Dictionary<uint, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<uint, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<uint, System.__Canon>.Enumerator enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
		Dictionary<uint, System.__Canon>.Enumerator enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
		Traitors traitors = default;
		int num = default;
		int num2;
		int num3 = default;
		object obj23 = default;
		IndexOutOfRangeException ex6 = default;
		object obj24;
		nint num6 = default;
		IndexOutOfRangeException ex13;
		if (!flag)
		{
			bool flag2 = array.Length == 0;
			enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
			enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
			if (flag2)
			{
				goto IL_0a4c;
			}
			array[0] = 23;
			byte[] array2 = _0024GBFcNL;
			bool flag3 = _0024GBFcNL == null;
			enumerator = enumerator2;
			enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
			enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
			if (!flag3)
			{
				object obj = array2.Length & 0xFFFFFFFEL;
				bool flag4 = obj == null;
				traitors = this;
				enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
				enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
				if (flag4)
				{
					goto IL_0a4c;
				}
				array2[1] = _0024lBCkWn;
				byte[] array3 = _0024GBFcNL;
				bool flag5 = _0024GBFcNL == null;
				enumerator = enumerator2;
				enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
				enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
				if (!flag5)
				{
					bool flag6 = array3.Length < 2;
					object obj2 = !flag6;
					object obj3 = array3.Length - 2;
					bool flag7 = obj3 == null;
					object obj4 = ~obj2;
					object obj5 = obj4 | flag7;
					traitors = this;
					enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
					enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
					if (obj5 != null)
					{
						goto IL_0a4c;
					}
					bool flag8 = _0024pqQroy;
					object obj6 = _0024QDppVp | _0024pqQroy;
					array3[2] = (byte)(int)obj6;
					bool flag9 = _0024vKxyeH == null;
					enumerator = enumerator2;
					enumerator3 = (Dictionary<uint, System.__Canon>.Enumerator)0;
					enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)0;
					if (!flag9)
					{
						Dictionary<uint, System.__Canon>.Enumerator enumerator5 = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).GetEnumerator();
						object obj7 = 21;
						num = 0;
						object obj19 = default;
						Dictionary<uint, System.__Canon>.Enumerator enumerator7 = default;
						Dictionary<uint, System.__Canon>.Enumerator enumerator6;
						while (true)
						{
							num2 = obj7 - 17;
							if (!enumerator3.MoveNext())
							{
								break;
							}
							byte[] array4 = _0024GBFcNL;
							if (_0024GBFcNL != null)
							{
								if ((nint)obj7 > array4.Length)
								{
									break;
								}
								bool flag10 = num2 < array4.Length;
								object obj8 = !flag10;
								num3 = obj7 - 16;
								if (obj8 != null)
								{
									goto IL_0975;
								}
								object obj9 = _0024GBFcNL + num2;
								object obj10 = obj7 - 15;
								byte[] array5 = _0024GBFcNL;
								bool flag11 = _0024GBFcNL == null;
								flag8 = (byte)(int)_0024GBFcNL != 0;
								if (flag11)
								{
									goto IL_0983;
								}
								object obj11 = array5.Length;
								bool flag12 = num3 < array5.Length;
								object obj12 = !flag12;
								flag8 = (byte)(int)_0024GBFcNL != 0;
								if (obj12 != null)
								{
									goto IL_092f;
								}
								obj11 = enumerator2 >> 8;
								object obj13 = _0024GBFcNL + num3;
								num3 = obj7 - 14;
								flag8 = (byte)(int)_0024GBFcNL != 0;
								if ((int)(~_0024GBFcNL) != 0)
								{
									goto IL_093d;
								}
								// not recovered: Unmanaged memory load: [v622 @ X10_v12 (System.Boolean)+18]
								obj11 = 0;
								// not recovered: Unmanaged memory load: [v622 @ X10_v12 (System.Boolean)+18]
								bool flag13 = (nint)obj10 < 0;
								object obj14 = !flag13;
								if (obj14 != null)
								{
									goto IL_0967;
								}
								obj11 = enumerator2 >> 16;
								object obj15 = (object)_0024GBFcNL + obj10;
								object obj16 = obj7 - 13;
								flag8 = (byte)(int)_0024GBFcNL != 0;
								if ((int)(~_0024GBFcNL) != 0)
								{
									goto IL_0991;
								}
								// not recovered: Unmanaged memory load: [v622 @ X10_v12 (System.Boolean)+18]
								obj11 = 0;
								int num4 = num3;
								// not recovered: Unmanaged memory load: [v622 @ X10_v12 (System.Boolean)+18]
								bool flag14 = (nint)num4 < (nint)0;
								object obj17 = !flag14;
								if (obj17 == null)
								{
									object obj18 = enumerator2 >> 24;
									flag8 = (byte)((flag8 ? 1u : 0u) + (uint)num3) != 0;
									if (obj19 == null)
									{
										goto IL_094b;
									}
									byte[] array6 = _0024GBFcNL;
									if (_0024GBFcNL != null)
									{
										flag8 = (byte)array6.Length != 0;
										bool flag15 = (nint)obj16 < array6.Length;
										object obj20 = !flag15;
										if (obj20 == null)
										{
											// not recovered: Unmanaged memory load: [v607 @ stack_-68+10]
											flag8 = false;
											object obj21 = (object)_0024GBFcNL + obj16;
											num++;
											obj7 += 5;
											// not recovered: Unmanaged memory load: [v607 @ stack_-68+10]
											nint num5 = 0;
											// not recovered: Unmanaged memory load: [v607 @ stack_-68+11]
											object obj22 = num5 | 0;
											continue;
										}
										goto IL_0959;
									}
									goto IL_099f;
								}
							}
							else
							{
								NullReferenceException ex = new NullReferenceException();
							}
							IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
							goto IL_092f;
							IL_0975:
							IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
							goto IL_0983;
							IL_0991:
							NullReferenceException ex4 = new NullReferenceException();
							goto IL_099f;
							IL_099f:
							NullReferenceException ex5 = new NullReferenceException();
							enumerator = (Dictionary<uint, System.__Canon>.Enumerator)0;
							obj23 = 0;
							enumerator6 = enumerator2;
							num6 = unchecked((nint)null);
							ex6 = (IndexOutOfRangeException)(&enumerator3);
							enumerator4 = enumerator7;
							goto IL_09dc;
							IL_0983:
							NullReferenceException ex7 = new NullReferenceException();
							goto IL_0991;
							IL_092f:
							IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
							goto IL_093d;
							IL_093d:
							NullReferenceException ex9 = new NullReferenceException();
							goto IL_094b;
							IL_094b:
							NullReferenceException ex10 = new NullReferenceException();
							goto IL_0959;
							IL_0959:
							IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
							goto IL_0967;
							IL_0967:
							IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
							goto IL_0975;
						}
						// not recovered: Method not found @27AFA94
						enumerator = (Dictionary<uint, System.__Canon>.Enumerator)0;
						obj23 = 0;
						enumerator6 = enumerator2;
						num6 = unchecked((nint)null);
						ex6 = (IndexOutOfRangeException)(&enumerator3);
						ex13 = (IndexOutOfRangeException)(&enumerator3);
						traitors = this;
						obj24 = 7;
						enumerator4 = enumerator7;
						goto IL_0c3f;
					}
				}
			}
		}
		goto IL_09dc;
		IL_0c3f:
		bool flag16 = enumerator == (Dictionary<uint, System.__Canon>.Enumerator)(object)0;
		object obj25 = !flag16;
		enumerator2 = enumerator;
		if (obj25 == null)
		{
			if ((nint)obj24 != 7)
			{
				bool flag17 = obj24 == null;
				object obj26 = !flag17;
				if (obj26 != null)
				{
					goto IL_090e;
				}
			}
			byte[] array7 = traitors._0024GBFcNL;
			if (traitors._0024GBFcNL == null)
			{
				goto IL_09dc;
			}
			object obj27 = array7.Length & 0xFFFFFFFCL;
			bool flag18 = obj27 == null;
			enumerator2 = enumerator;
			if (!flag18)
			{
				array7[3] = (byte)num;
				if (~(traitors._0024pqQroy ? 1u : 0u) != 0)
				{
					goto IL_090e;
				}
				num = traitors + 200;
				num3 = traitors + 208;
				int num7 = traitors + 204;
				object obj28 = -num2;
				int num8 = num2;
				object obj29 = 0;
				object obj40;
				while (true)
				{
					byte[] array8 = traitors._0024GBFcNL;
					if (traitors._0024GBFcNL != null)
					{
						bool flag19 = num8 < array8.Length;
						object obj30 = !flag19;
						object obj31 = num8 - array8.Length;
						bool flag20 = obj31 == null;
						object obj32 = !flag20;
						object obj33 = obj30 & obj32;
						if (obj33 == null)
						{
							object obj34 = obj28 + array8.Length;
							bool flag21 = (nint)obj34 < 3;
							object obj35 = !flag21;
							object obj36 = obj34 - 3;
							bool flag22 = obj36 == null;
							object obj37 = !flag22;
							object obj38 = obj35 & obj37;
							if (obj38 != null)
							{
								goto IL_07fd;
							}
						}
						System.ThrowHelper.ThrowArgumentOutOfRangeException();
						goto IL_07fd;
					}
					System.ThrowHelper.ThrowArgumentOutOfRangeException();
					num6 = unchecked((nint)null);
					Span<byte> destination = (Span<byte>)0;
					goto IL_0ba8;
					IL_07fd:
					object obj39 = traitors._0024GBFcNL + num8;
					destination = (Span<byte>)(obj39 + 32);
					num6 = 4;
					goto IL_0ba8;
					IL_0ba8:
					bool flag23 = obj29 == null;
					int num9 = num;
					if (!flag23)
					{
						bool flag24 = (nint)obj29 == 2;
						num9 = num3;
						if (!flag24)
						{
							bool flag25 = (nint)obj29 != 1;
							num9 = num7;
							if (flag25)
							{
								break;
							}
						}
					}
					bool flag26 = BitConverter.TryWriteBytes(destination, ((int*)num9)->m_value);
					obj29++;
					num2 = num8 + 4;
					obj28 -= 4;
					bool flag27 = (nint)obj29 != 3;
					obj40 = 0;
					num8 = num2;
					enumerator4 = (Dictionary<uint, System.__Canon>.Enumerator)((int*)num9)->m_value;
					if (flag27)
					{
						continue;
					}
					goto IL_090e;
				}
				// not recovered: Method not found @18338E0
				string message = default;
				Traitors traitors2 = (Traitors)(object)new IndexOutOfRangeException(message);
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				ArgumentNullException ex14 = new ArgumentNullException();
				obj40 = 0;
				enumerator2 = enumerator;
				IntPtr intPtr = default;
				num6 = intPtr;
				traitors = traitors2;
			}
			goto IL_0a4c;
		}
		goto IL_0a5a;
		IL_0c1c:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
		IL_09dc:
		throw new NullReferenceException();
		IL_090e:
		return num2;
		IL_0a5a:
		// not recovered: Method not found @186C100
		object obj41;
		OutOfMemoryException ex15;
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator2 = (Dictionary<uint, System.__Canon>.Enumerator)1;
			obj41 = obj23;
		}
		else
		{
			bool flag28 = num6 != 1;
			OutOfMemoryException ex16 = default;
			ex15 = ex16;
			if (flag28)
			{
				goto IL_0c1c;
			}
			// not recovered: Method not found @3AE3D70
			object obj42 = default;
			obj41 = obj42;
			// not recovered: Method not found @3AE3D80
			obj23 = obj42;
		}
		// not recovered: Method not found @27AFA94
		bool flag29 = obj41 == null;
		object obj43 = !flag29;
		if (obj43 == null)
		{
			num2 = num3;
			enumerator = enumerator2;
			num6 = unchecked((nint)null);
			ex13 = ex6;
			obj24 = 0;
			goto IL_0c3f;
		}
		OutOfMemoryException ex17 = new OutOfMemoryException();
		ex15 = ex17;
		num6 = unchecked((nint)null);
		goto IL_0c1c;
		IL_0a4c:
		ex13 = new IndexOutOfRangeException();
		goto IL_0a5a;
	}

	[Token(Token = "0x6001155")]
	[Address(RVA = "0x1A22694", Offset = "0x1A1E694", Length = "0x2D4")]
	public void _0024zefFVP(byte[] _1, int _2)
	{
		if (_2 < 4)
		{
			return;
		}
		object obj = _1.Length;
		object obj2 = _1.Length & 0xFFFFFFFCL;
		int num2;
		object obj15;
		if (obj2 != null)
		{
			object obj3 = _1[3] + _1[3];
			object obj4 = obj3 + 4;
			bool flag = (nint)obj4 < _2;
			object obj5 = !flag;
			object obj6 = obj4 - _2;
			bool flag2 = obj6 == null;
			object obj7 = !flag2;
			object obj8 = obj5 & obj7;
			if (obj8 != null)
			{
				return;
			}
			if (_1[1] != _0024lBCkWn)
			{
				_0024lBCkWn = _1[1];
				// not recovered: Method not found @26BF84C
				_0024HLpqAO = 0;
				_0024MSDdNr();
				obj = _1.Length;
			}
			bool flag3 = (nint)obj < 2;
			object obj9 = !flag3;
			object obj10 = obj - 2;
			bool flag4 = obj10 == null;
			object obj11 = ~obj9;
			object obj12 = obj11 | flag4;
			if (obj12 == null)
			{
				int num = _1[2] & 1;
				_0024QDppVp = (byte)num != 0;
				if (_1[3] == 0)
				{
					num2 = 4;
					goto IL_071d;
				}
				object obj13 = _1[3] + _1[3];
				object obj14 = _1 + 40;
				obj15 = 0;
				while (true)
				{
					object obj16 = obj15 + 4;
					bool flag5 = (nint)obj16 < _1.Length;
					object obj17 = !flag5;
					if (obj17 != null)
					{
						break;
					}
					object obj18 = obj16 + 1;
					bool flag6 = (nint)obj18 < _1.Length;
					object obj19 = !flag6;
					if (obj19 != null)
					{
						break;
					}
					object obj20 = obj18 + 1;
					bool flag7 = (nint)obj20 < _1.Length;
					object obj21 = !flag7;
					if (obj21 != null)
					{
						break;
					}
					object obj22 = obj20 + 1;
					bool flag8 = (nint)obj22 < _1.Length;
					object obj23 = !flag8;
					if (obj23 != null)
					{
						break;
					}
					object obj24 = obj22 + 1;
					bool flag9 = (nint)obj24 < _1.Length;
					object obj25 = !flag9;
					if (obj25 != null)
					{
						break;
					}
					object obj26 = obj14 + obj15;
					object obj27 = obj14 + obj15;
					// not recovered: Unmanaged memory load: [v520 @ X8_v18-4]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v520 @ X8_v18-3]
					object obj28 = num3 | 0;
					// not recovered: Unmanaged memory load: [v213 @ X10_v6-2]
					object obj29 = obj28 | 0;
					// not recovered: Unmanaged memory load: [v213 @ X10_v6-1]
					uint key = (uint)(obj29 | 0);
					bool flag10 = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).TryGetValue(key, out System.__Canon value);
					bool flag11 = !flag10;
					object obj30 = !flag11;
					if (obj30 == null)
					{
						// not recovered: Unmanaged memory load: [3CD7A20]
						object obj31 = 0;
						object obj32 = new object();
						((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH)[key] = (System.__Canon)obj32;
						value = (System.__Canon)obj32;
					}
					// not recovered: Unmanaged memory load: [v240 @ X24_v7+v219 @ X26_v7]
					object obj33 = (nint)0 & (nint)0xF;
					object obj34 = obj33 - 3;
					bool flag12 = (nint)obj34 < 0;
					object obj35 = obj33 ^ 3;
					object obj36 = obj33 ^ obj34;
					object obj37 = obj35 & obj36;
					bool flag13 = (nint)obj37 < 0;
					bool flag14 = flag12 == flag13;
					object obj38 = !flag14;
					object obj39 = ~obj38;
					if (obj39 != null)
					{
						obj33 = 3;
					}
					if ((nint)obj33 == 1)
					{
						// not recovered: Unmanaged memory load: [v541 @ X0_v22 (System.Object)+10]
						if ((nint)0 == 3)
						{
						}
					}
					// not recovered: Unmanaged memory load: [v240 @ X24_v7+v219 @ X26_v7]
					object obj40 = (nint)0 >> 4;
					object obj41 = obj40 & 1;
					obj15 += 5;
					// not recovered: Unmanaged memory load: [v541 @ X0_v22 (System.Object)+11]
					object obj42 = 0 | obj41;
					if (obj13 != obj15)
					{
						continue;
					}
					goto IL_047d;
				}
			}
		}
		goto IL_0624;
		IL_0624:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_071d:
		if (_1[1] != _0024lBCkWn)
		{
			_0024dECRsB();
		}
		bool flag15 = _1.Length < 2;
		object obj43 = !flag15;
		object obj44 = _1.Length - 2;
		bool flag16 = obj44 == null;
		object obj45 = ~obj43;
		object obj46 = obj45 | flag16;
		if (obj46 == null)
		{
			int num4 = _1[2] & 2;
			bool flag17 = num4 == 0;
			bool flag18 = false;
			if (!flag17)
			{
				object obj47 = num2 + 12;
				bool flag19 = (nint)obj47 > _2;
				flag18 = false;
				if (!flag19)
				{
					if (_0024pTJGdU())
					{
						flag18 = false;
					}
					else
					{
						float num5 = BitConverter.ToSingle(_1, num2);
						int startIndex = num2 + 4;
						float num6 = BitConverter.ToSingle(_1, startIndex);
						int startIndex2 = num2 + 8;
						float num7 = BitConverter.ToSingle(_1, startIndex2);
						_0024zsrtnU = (Vector3)num5;
						flag18 = true;
					}
				}
			}
			_0024pqQroy = flag18;
			return;
		}
		goto IL_0624;
		IL_047d:
		num2 = obj15 + 4;
		goto IL_071d;
	}

	[Token(Token = "0x6001156")]
	[Address(RVA = "0x1A22968", Offset = "0x1A1E968", Length = "0x14C")]
	private unsafe bool _0024pTJGdU()
	{
		object obj2;
		object obj3 = default;
		object obj4 = default;
		bool flag3 = default;
		NullReferenceException ex = default;
		bool flag4;
		NullReferenceException ex2;
		nint num = default;
		if (_0024vKxyeH != null)
		{
			// not recovered: Unmanaged memory load: [3CD7A38]
			object obj = 0;
			num = (nint)obj;
			Dictionary<uint, System.__Canon>.ValueCollection values = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).Values;
			if (values != null)
			{
				Dictionary<uint, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				Dictionary<uint, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
				bool flag = enumerator2.MoveNext();
				bool flag2 = !flag;
				obj2 = obj3;
				if (flag2)
				{
					// not recovered: Method not found @27B0764
					obj4 = 0;
					flag3 = false;
					ex = (NullReferenceException)(&enumerator2);
					num = unchecked((nint)null);
					ex2 = (NullReferenceException)(&enumerator2);
					flag4 = flag;
					goto IL_011f;
				}
				object obj5 = 0;
				NullReferenceException ex3 = new NullReferenceException();
				obj4 = 0;
				flag3 = false;
				ex = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
			}
		}
		ex2 = new NullReferenceException();
		goto IL_018f;
		IL_011f:
		bool flag5 = obj4 == null;
		object obj6 = !flag5;
		obj3 = obj2;
		if (obj6 == null)
		{
			return flag4;
		}
		goto IL_018f;
		IL_018f:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			flag4 = flag3;
		}
		else
		{
			bool flag6 = num != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag6)
			{
				goto IL_02ec;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			flag4 = (byte)(int)obj7 != 0;
			// not recovered: Method not found @3AE3D80
			flag3 = (byte)(int)obj7 != 0;
		}
		// not recovered: Method not found @27B0764
		bool flag7 = !flag4;
		obj2 = obj3;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag7)
		{
			goto IL_011f;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex4 = ex6;
		goto IL_02ec;
		IL_02ec:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
	}

	[Token(Token = "0x6001157")]
	[Address(RVA = "0x1A21278", Offset = "0x1A1D278", Length = "0x8C")]
	private void _0024MSDdNr()
	{
		object obj = this + 232;
		_ = 0;
		_ = 0;
		_ = 4294967295L;
		if ((bool)(UnityEngine.Object)obj)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)obj);
		}
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001158")]
	[Address(RVA = "0x1A22AB4", Offset = "0x1A1EAB4", Length = "0x4E0")]
	private unsafe void _0024UXXjkF()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj3;
		Role role = _0024RDPaOs;
		object obj6 = role & (Role)0xFF;
		bool flag = (nint)obj6 != 3;
		Role role2;
		Vector3 vector = default;
		string text;
		Role role3;
		if (!flag && (bool)obj5)
		{
			bool flag2 = (object)obj5 == null;
			role2 = Role.None;
			text = null;
			role3 = role;
			if (flag2)
			{
				goto IL_099f;
			}
			// not recovered: Unmanaged memory load: [v403 @ X21_v13 (UnityEngine.Object)+E0]
			bool flag3 = (nint)0 == 0;
			object obj7 = !flag3;
			if (obj7 == null)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					Camera main2 = Camera.main;
					bool flag4 = (object)main2 == null;
					role2 = Role.None;
					text = null;
					if (!flag4)
					{
						Transform transform = main2.transform;
						bool flag5 = (object)transform == null;
						role2 = Role.None;
						text = null;
						if (!flag5)
						{
							Vector3 position = transform.position;
							_0024NFAimS = vector;
							_0024ezZEhy = true;
							return;
						}
					}
					goto IL_099f;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		obj5 = (UnityEngine.Object)0;
		nint num = (nint)obj5;
		// not recovered: Unmanaged memory load: [v146 @ X0_v43 (Il2CppClass<UnityEngine.Object>)+98]
		object obj8 = 0;
		object obj9 = role & (Role)0xFF;
		object obj10 = obj9 - 3;
		bool flag6 = (nint)obj9 == 3;
		role3 = (Role)(int)obj8;
		if (!flag6)
		{
		}
		if (!(UnityEngine.Object)role3)
		{
			return;
		}
		bool flag7 = role3 == Role.None;
		role2 = Role.None;
		text = null;
		object obj11;
		if (!flag7)
		{
			// not recovered: Unmanaged memory load: [v401 @ X20_v13 (Traitors+Role)+50]
			role3 = Role.None;
			// not recovered: Unmanaged memory load: [v401 @ X20_v13 (Traitors+Role)+50]
			bool flag8 = (nint)0 == 0;
			role2 = Role.None;
			text = null;
			if (!flag8)
			{
				byte value__ = ((Role*)(int)role3)->value__;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v445 @ X8_v31 (System.Byte)+126]
				obj9 = 0;
				// not recovered: Unmanaged memory load: [v445 @ X8_v31 (System.Byte)+126]
				if ((nint)0 == 0)
				{
					goto IL_0327;
				}
				// not recovered: Unmanaged memory load: [v445 @ X8_v31 (System.Byte)+90]
				object obj12 = (nint)0 + (nint)8;
				bool flag9 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v494 @ X10_v38-8]
					obj10 = 0 - obj11;
					// not recovered: Unmanaged memory load: [v494 @ X10_v38-8]
					if (0 == (nint)obj11)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v445 @ X8_v31 (System.Byte)+126]
					obj9 = -1;
					obj10 = obj9 - 1;
					flag6 = obj10 == null;
					obj11 = obj12 + 16;
					flag = (nint)obj9 != 1;
					obj12 = obj11;
					flag9 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_0327;
				}
				obj9 = obj12;
				object obj13 = value__ + obj12;
				object obj14 = obj13 + 304;
				obj11 = obj12;
				flag = flag9;
				goto IL_0ac6;
			}
		}
		goto IL_099f;
		IL_0327:
		// not recovered: Method not found @186D9C8
		object obj15 = 0;
		goto IL_0ac6;
		IL_0ac6:
		// not recovered: Unmanaged memory load: [v537 @ X0_v47+8]
		text = (string)0;
		// not recovered: Indirect call: [v537 @ X0_v47] (should have been resolved before IL gen)
		Role role4 = default;
		if (role4 == Role.None)
		{
			goto IL_0793;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj5 = (UnityEngine.Object)0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj4 = 0;
		object obj16 = obj15;
		object obj17 = obj11;
		Role role5 = role4;
		object obj21 = default;
		OutOfMemoryException ex2 = default;
		object obj22 = default;
		UnityEngine.Object obj23 = default;
		object obj28 = default;
		while (true)
		{
			byte value__2 = ((Role*)(int)role5)->value__;
			// not recovered: Unmanaged memory load: [v650 @ X8_v39 (System.Byte)+126]
			obj9 = 0;
			// not recovered: Unmanaged memory load: [v650 @ X8_v39 (System.Byte)+126]
			if ((nint)0 == 0)
			{
				goto IL_0450;
			}
			// not recovered: Unmanaged memory load: [v650 @ X8_v39 (System.Byte)+90]
			object obj18 = (nint)0 + (nint)8;
			bool flag10 = flag;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v755 @ X10_v33-8]
				obj10 = 0 - obj5;
				// not recovered: Unmanaged memory load: [v755 @ X10_v33-8]
				if (0 == (nint)obj5)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v650 @ X8_v39 (System.Byte)+126]
				obj9 = -1;
				obj10 = obj9 - 1;
				flag6 = obj10 == null;
				obj17 = obj18 + 16;
				flag = (nint)obj9 != 1;
				obj18 = obj17;
				flag10 = flag;
				if (flag)
				{
					continue;
				}
				goto IL_0450;
			}
			obj9 = obj18;
			object obj19 = value__2 + obj18;
			object obj20 = obj19 + 304;
			obj15 = obj16;
			obj17 = obj18;
			flag = flag10;
			goto IL_0b3e;
			IL_0972:
			NullReferenceException ex = new NullReferenceException();
			obj21 = (object)(&role2);
			ex2 = null;
			obj22 = 0;
			obj11 = obj17;
			goto IL_099f;
			IL_05a2:
			// not recovered: Method not found @186D9C8
			obj15 = 0;
			goto IL_0bf3;
			IL_0bf3:
			// not recovered: Indirect call: [v884 @ X0_v62] (should have been resolved before IL gen)
			bool flag11 = obj23;
			bool flag12 = !flag11;
			string text2 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj23 == null;
				text = null;
				role3 = (Role)(int)obj23;
				if (flag13)
				{
					goto IL_0972;
				}
				// not recovered: Unmanaged memory load: [v888 @ X0_v64 (UnityEngine.Object)+B8]
				bool flag14 = (nint)0 == 0;
				text2 = null;
				if (!flag14)
				{
					// not recovered: Unmanaged memory load: [v888 @ X0_v64 (UnityEngine.Object)+38]
					bool flag15 = (UnityEngine.Object)0;
					bool flag16 = !flag15;
					text2 = null;
					if (!flag16)
					{
						// not recovered: Unmanaged memory load: [v888 @ X0_v64 (UnityEngine.Object)+20]
						text2 = (string)0;
						// not recovered: Unmanaged memory load: [v888 @ X0_v64 (UnityEngine.Object)+20]
						_0024vUpSgj obj24 = _0024BDThnj((string)0);
						if (obj24 != null)
						{
							bool flag17 = (byte)(~(obj24._0024AYlJEB ? 1u : 0u)) != 0;
							object obj25 = !flag17;
							if (obj25 == null)
							{
								obj10 = obj24._0024ERgGZO - 3;
								flag6 = obj24._0024ERgGZO == Role.Hero;
								obj11 = obj17;
								// not recovered: Unmanaged memory load: [v888 @ X0_v64 (UnityEngine.Object)+20]
								text = (string)0;
								role3 = (Role)(int)obj23;
								if (flag6)
								{
									goto IL_079e;
								}
							}
						}
					}
				}
			}
			bool flag18 = role4 == Role.None;
			object obj26 = !flag18;
			obj11 = obj17;
			text = text2;
			role3 = role4;
			obj16 = obj15;
			role5 = role4;
			if (obj26 != null)
			{
				continue;
			}
			goto IL_0793;
			IL_0450:
			// not recovered: Method not found @186D9C8
			obj15 = 0;
			goto IL_0b3e;
			IL_0b3e:
			// not recovered: Unmanaged memory load: [v799 @ X0_v56+8]
			text = (string)0;
			// not recovered: Indirect call: [v799 @ X0_v56] (should have been resolved before IL gen)
			object obj27 = obj28 & 1;
			bool flag19 = obj27 == null;
			obj21 = (object)(&role2);
			role2 = role4;
			ex2 = null;
			obj22 = 0;
			obj11 = obj17;
			role3 = role5;
			if (flag19)
			{
				break;
			}
			if (role4 != Role.None)
			{
				byte value__3 = ((Role*)(int)role4)->value__;
				// not recovered: Unmanaged memory load: [v812 @ X8_v43 (System.Byte)+126]
				obj9 = 0;
				// not recovered: Unmanaged memory load: [v812 @ X8_v43 (System.Byte)+126]
				if ((nint)0 == 0)
				{
					goto IL_05a2;
				}
				// not recovered: Unmanaged memory load: [v812 @ X8_v43 (System.Byte)+90]
				object obj29 = (nint)0 + (nint)8;
				bool flag20 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v861 @ X10_v28-8]
					obj10 = 0 - obj4;
					// not recovered: Unmanaged memory load: [v861 @ X10_v28-8]
					if (0 == (nint)obj4)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v812 @ X8_v43 (System.Byte)+126]
					obj9 = -1;
					obj10 = obj9 - 1;
					flag6 = obj10 == null;
					obj17 = obj29 + 16;
					flag = (nint)obj9 != 1;
					obj29 = obj17;
					flag20 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_05a2;
				}
				obj9 = obj29;
				object obj30 = value__3 + obj29;
				object obj31 = obj30 + 304;
				obj17 = obj29;
				flag = flag20;
				goto IL_0bf3;
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0972;
		}
		goto IL_0cd9;
		IL_0cba:
		// not recovered: Unmanaged memory load: [v807 @ X0_v12+8]
		text = (string)0;
		// not recovered: Indirect call: [v807 @ X0_v12] (should have been resolved before IL gen)
		goto IL_0c6e;
		IL_09ca:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj22 = 1;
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
			object obj32 = default;
			ex2 = (OutOfMemoryException)obj32;
		}
		goto IL_0cd9;
		IL_079e:
		// not recovered: Unmanaged memory load: [v401 @ X20_v13 (Traitors+Role)+38]
		bool flag21 = (nint)0 == 0;
		obj21 = (object)(&role2);
		role2 = role4;
		ex2 = null;
		obj22 = 0;
		if (flag21)
		{
			goto IL_09ca;
		}
		// not recovered: Unmanaged memory load: [v401 @ X20_v13 (Traitors+Role)+38]
		Vector3 position2 = ((Transform)0).position;
		_0024NFAimS = vector;
		_0024ezZEhy = true;
		obj21 = (object)(&role2);
		ex2 = null;
		obj22 = 0;
		text = null;
		goto IL_0cd9;
		IL_0c6e:
		bool flag22 = ex2 == null;
		object obj33 = !flag22;
		if (obj33 != null)
		{
			goto IL_09ad;
		}
		bool flag23 = obj22 == null;
		object obj34 = !flag23;
		OutOfMemoryException ex5 = ex2;
		if (obj34 == null)
		{
			return;
		}
		goto IL_09bb;
		IL_08eb:
		// not recovered: Method not found @186D9C8
		obj15 = 0;
		goto IL_0cba;
		IL_099f:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_09ad;
		IL_09ad:
		ex5 = new OutOfMemoryException();
		goto IL_09bb;
		IL_0793:
		throw new NullReferenceException();
		IL_09bb:
		// not recovered: Method not found @186C100
		goto IL_09ca;
		IL_0cd9:
		object obj35 = obj21;
		if (obj21 == null)
		{
			goto IL_0c6e;
		}
		object obj36 = obj35;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj11 = 0;
		// not recovered: Unmanaged memory load: [v670 @ X8_v13+126]
		obj9 = 0;
		// not recovered: Unmanaged memory load: [v670 @ X8_v13+126]
		if ((nint)0 == 0)
		{
			goto IL_08eb;
		}
		// not recovered: Unmanaged memory load: [v670 @ X8_v13+90]
		object obj37 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v776 @ X10_v9-8]
			if (0 == (nint)obj11)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v670 @ X8_v13+126]
			obj9 = -1;
			obj11 = obj37 + 16;
			bool flag24 = (nint)obj9 != 1;
			obj37 = obj11;
			if (flag24)
			{
				continue;
			}
			goto IL_08eb;
		}
		obj9 = obj37;
		object obj38 = obj36 + obj37;
		object obj39 = obj38 + 304;
		obj11 = obj37;
		goto IL_0cba;
	}

	[Token(Token = "0x6001159")]
	[Address(RVA = "0x1A22F94", Offset = "0x1A1EF94", Length = "0x22C")]
	private unsafe void _0024PyNaME()
	{
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (_0024vKxyeH != null)
		{
			// not recovered: Unmanaged memory load: [3CD7A38]
			object obj = 0;
			num = (nint)obj;
			Dictionary<uint, System.__Canon>.ValueCollection values = ((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH).Values;
			if (values != null)
			{
				Dictionary<uint, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				Dictionary<uint, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
				if (!enumerator2.MoveNext())
				{
					// not recovered: Method not found @27B0764
					obj2 = 0;
					obj3 = 0;
					ex = (NullReferenceException)(&enumerator2);
					num = unchecked((nint)null);
					ex2 = (NullReferenceException)(&enumerator2);
					goto IL_00d3;
				}
				object obj4 = 0;
				NullReferenceException ex3 = new NullReferenceException();
				obj2 = 0;
				obj3 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
			}
		}
		ex2 = new NullReferenceException();
		goto IL_0218;
		IL_00d3:
		bool flag = obj2 == null;
		object obj5 = !flag;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v263 @ X8_v10+98]
			object obj8 = 0;
			Vector3 origin = _0024NFAimS;
			// not recovered: Unmanaged memory load: [v265 @ X8_v11+24]
			RaycastHit raycastHit;
			if (Physics.Raycast(origin, (Vector3)0, out var hitInfo, 6f, 1, QueryTriggerInteraction.Ignore))
			{
				object obj10 = default;
				object obj9 = obj10;
				raycastHit = hitInfo;
			}
			else
			{
				object obj11 = obj6;
				// not recovered: Unmanaged memory load: [v346 @ X8_v14+98]
				object obj12 = 0;
				Vector3 vector = _0024NFAimS;
				// not recovered: Unmanaged memory load: [v349 @ X8_v15+24]
				raycastHit = (RaycastHit)(vector + 0);
				// not recovered: Unmanaged memory load: [this @ X0 (Traitors)+DC]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v349 @ X8_v15+2C]
				object obj9 = num2 + 0;
			}
			_0024zsrtnU = (Vector3)raycastHit;
			_0024pqQroy = true;
			_0024XQabfF(_1: true);
			return;
		}
		goto IL_0218;
		IL_0218:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj13 = obj3;
		}
		else
		{
			bool flag2 = num != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag2)
			{
				goto IL_038b;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj3 = obj14;
		}
		// not recovered: Method not found @27B0764
		bool flag3 = obj13 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag3)
		{
			goto IL_00d3;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex4 = ex6;
		goto IL_038b;
		IL_038b:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x600115A")]
	[Address(RVA = "0x1A231C0", Offset = "0x1A1F1C0", Length = "0x378")]
	private void _0024fMRRYb()
	{
		object obj = this + 232;
		bool flag = (UnityEngine.Object)obj != null;
		// not recovered: Unmanaged memory load: [v53 @ X22_v2-24]
		if ((nint)0 == (flag ? 1 : 0))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6578]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v222 @ X8_v10+98]
		object obj4 = 0;
		Role role = _0024RDPaOs;
		if (~(_0024pqQroy ? 1u : 0u) != 0)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)obj);
			obj = 0;
			// not recovered: Method not found @1833880
			if ((bool)(UnityEngine.Object)obj4)
			{
				object obj5 = role & (Role)0xFF;
				if (obj5 != null && (nint)obj5 != 3)
				{
					// not recovered: Unmanaged memory load: [3CD7A40]
					object _ = 0;
					// not recovered: Unmanaged memory load: [3CD7A58]
					object _2 = 0;
					((RoleCard)obj4)._0024KfTBlU((string)_, (string)_2, heroColor, 4f);
				}
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v334 @ X8_v21+98]
		object obj8 = 0;
		bool flag2 = (UnityEngine.Object)obj8;
		bool flag3 = !flag2;
		object obj9 = 0;
		GameObject gameObject = null;
		if (!flag3)
		{
			int _3 = ((Armory)obj8)._0024FSEhaq(heroGun);
			GameObject gameObject2 = ((Armory)obj8)._0024sjBZFZ(_3);
			obj9 = 0;
			gameObject = gameObject2;
		}
		obj = gameObject;
		// not recovered: Method not found @1833880
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		Transform transform = ((GameObject)obj).transform;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj10 = 0;
		object obj11 = obj10;
		object obj12 = _0024lBCkWn * 1108606976;
		// not recovered: Unmanaged memory load: [v386 @ X8_v26+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(obj12 * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [v388 @ X8_v27+18]
		object obj14 = 0 * quaternion;
		Vector3 position = _0024zsrtnU + obj14;
		transform.SetPositionAndRotation(position, quaternion);
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		object obj15 = role & (Role)0xFF;
		if (obj15 != null)
		{
			object obj16 = role & (Role)0xFF;
			object _4;
			object _5;
			Color _6;
			if ((nint)obj16 == 2)
			{
				// not recovered: Unmanaged memory load: [3CD7A60]
				_4 = 0;
				// not recovered: Unmanaged memory load: [3CD7A48]
				_5 = 0;
				_6 = traitorColor;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD7A60]
				_4 = 0;
				// not recovered: Unmanaged memory load: [3CD7A50]
				_5 = 0;
				_6 = heroColor;
			}
			((RoleCard)obj4)._0024KfTBlU((string)_4, (string)_5, _6, 5f);
		}
	}

	[Token(Token = "0x600115B")]
	[Address(RVA = "0x1A23538", Offset = "0x1A1F538", Length = "0xA0")]
	public bool _0024ofUhRw(Vector3 _1, float _2, out Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [this @ X0 (Traitors)+D0]
		_3.z = 0f;
		_3.x = (float)_0024zsrtnU;
		if (_0024RNniif && ~(_0024pqQroy ? 1u : 0u) == 0)
		{
			Role role = _0024RDPaOs;
			object obj = role & (Role)0xFF;
			if ((nint)obj == 1)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Traitors)+D0]
				object obj3 = default;
				object obj2 = 0 - obj3;
				object obj4 = _0024zsrtnU - _1;
				// not recovered: Unmanaged memory load: [this @ X0 (Traitors)+CC]
				object obj6 = default;
				object obj5 = 0 - obj6;
				object obj7 = obj4 * obj4;
				object obj8 = obj5 * obj5;
				object obj9 = obj7 + obj8;
				object obj10 = obj2 * obj2;
				object obj11 = obj9 + obj10;
				float num = _2 * _2;
				float num2 = (float)obj11 - num;
				return num2 < 0f;
			}
		}
		return false;
	}

	[Token(Token = "0x600115C")]
	[Address(RVA = "0x1A235D8", Offset = "0x1A1F5D8", Length = "0x318")]
	public bool _0024EITAWi(Vector3 _1, int _2)
	{
		float time = Time.time;
		if (!(time < _0024DQwrxg))
		{
			Role role = _0024RDPaOs;
			object obj = role & (Role)0xFF;
			if (obj != null)
			{
				bool flag = _0024ofUhRw(_1, takeReach, out var _3);
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD6C68]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v275 @ X8_v41+98]
					object obj4 = 0;
					UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
					if (!(UnityEngine.Object)obj4)
					{
						goto IL_0195;
					}
					if (obj4 == null)
					{
						goto IL_035a;
					}
					// not recovered: Unmanaged memory load: [v111 @ X21_v11 (UnityEngine.Object)+40]
					int num2 = ((TownGuns)obj4)._0024ahlndd(_1, 0f, out _3);
					num = num2 + 1;
				}
				float time2 = Time.time;
				_0024NFskef = _2;
				float num3 = time2;
				// not recovered: Unmanaged memory load: [A1DE08]
				float num4 = num3 + 0f;
				_0024DQwrxg = num4;
				float time3 = Time.time;
				float num5 = time3 + 2f;
				_0024ZRRDef = num5;
				// not recovered: Unmanaged memory load: [3CD4900]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v300 @ X8_v11+98]
				object obj8 = 0;
				UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
				if (flag)
				{
				}
				if ((bool)(UnityEngine.Object)obj8)
				{
					if (obj8 == null)
					{
						goto IL_035a;
					}
					// not recovered: Unmanaged memory load: [v302 @ X20_v5 (UnityEngine.Object)+130]
					if ((nint)0 != 0)
					{
						string _4 = _0024nsvnMH();
						_0024zfhqWf(_4, _0024lBCkWn, num);
						goto IL_034c;
					}
				}
				byte[] array = _0024pyGTWG;
				if (_0024pyGTWG != null)
				{
					if (array.Length == 0)
					{
						goto IL_0368;
					}
					array[0] = 26;
					byte[] array2 = _0024pyGTWG;
					if (_0024pyGTWG != null)
					{
						object obj10 = array2.Length & 0xFFFFFFFEL;
						if (obj10 == null)
						{
							goto IL_0368;
						}
						array2[1] = _0024lBCkWn;
						byte[] array3 = _0024pyGTWG;
						if (_0024pyGTWG != null)
						{
							bool flag2 = array3.Length < 2;
							object obj11 = !flag2;
							object obj12 = array3.Length - 2;
							bool flag3 = obj12 == null;
							object obj13 = ~obj11;
							object obj14 = obj13 | flag3;
							if (obj14 != null)
							{
								goto IL_0368;
							}
							// not recovered: Unmanaged memory load: [3CD4C58]
							object obj15 = 0;
							array3[2] = (byte)num;
							object obj16 = obj15;
							// not recovered: Unmanaged memory load: [v396 @ X0_v22+98]
							object obj17 = 0;
							if (!(UnityEngine.Object)obj17)
							{
								goto IL_034c;
							}
							object obj18 = obj15;
							// not recovered: Unmanaged memory load: [v414 @ X0_v27+98]
							object obj19 = 0;
							if (obj19 != null)
							{
								((PlayerNetwork)obj19)._0024JyIUcS(_0024pyGTWG, 3, true);
								return true;
							}
						}
					}
				}
				goto IL_035a;
			}
		}
		goto IL_0195;
		IL_034c:
		return true;
		IL_035a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0368;
		IL_0368:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_0195:
		return false;
	}

	[Token(Token = "0x600115D")]
	[Address(RVA = "0x1A1DD4C", Offset = "0x1A19D4C", Length = "0x20")]
	public static bool _0024JtdXCW(uint _1)
	{
		string _2 = _0024nsvnMH();
		uint num = _0024uQCQau(_2);
		object obj = num - _1;
		return obj == null;
	}

	[Token(Token = "0x600115E")]
	[Address(RVA = "0x1A1FA4C", Offset = "0x1A1BA4C", Length = "0x34")]
	public bool _0024OHCQlu(string _1)
	{
		_0024vUpSgj obj = _0024BDThnj(_1);
		bool flag = obj == null;
		bool result = (byte)(int)obj != 0;
		if (!flag)
		{
			if (~(obj._0024AYlJEB ? 1u : 0u) == 0)
			{
				result = false;
			}
			else
			{
				object obj2 = (int)obj._0024ERgGZO & 0xFFFFFFFDL;
				object obj3 = obj2 - 1;
				bool flag2 = obj3 == null;
				result = flag2;
			}
		}
		return result;
	}

	[Token(Token = "0x600115F")]
	[Address(RVA = "0x1A23A5C", Offset = "0x1A1FA5C", Length = "0xE8")]
	public bool _0024vdFSZv(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v7+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				int num = ((Armory)obj3)._0024FSEhaq(traitorGun);
				if (num == _1)
				{
					return true;
				}
				int num2 = ((Armory)obj3)._0024FSEhaq(heroGun);
				object obj4 = num2 - _1;
				return obj4 == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6001160")]
	[Address(RVA = "0x1A1DD6C", Offset = "0x1A19D6C", Length = "0x180")]
	public void _0024hTfbEL(int _1)
	{
		Role role = _0024RDPaOs;
		object obj = role & (Role)0xFF;
		if (obj == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v165 @ X0_v9+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4)
		{
			object obj5;
			if (_1 == 250)
			{
				obj5 = this + 244;
				object obj6 = ~obj5;
				int _2 = obj5 & obj6;
				Blades._0024eRvvQr(_2);
			}
			else
			{
				object obj7 = obj2;
				// not recovered: Unmanaged memory load: [v203 @ X0_v16+98]
				object obj8 = 0;
				obj5 = this + 244;
				object obj9 = ~obj5;
				int _3 = obj5 & obj9;
				((GunHands)obj8)._0024CqOZAc(_1, _3);
			}
			obj5 = 4294967295L;
		}
	}

	[Token(Token = "0x6001161")]
	[Address(RVA = "0x1A238F0", Offset = "0x1A1F8F0", Length = "0x16C")]
	public void _0024zfhqWf(string _1, byte _2, int _3)
	{
		_0024vUpSgj obj = _0024BDThnj(_1);
		if (!_0024RNniif || _0024lBCkWn != _2 || obj == null || ~(obj._0024AYlJEB ? 1u : 0u) == 0)
		{
			return;
		}
		int num = _3 - 1;
		if (num >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD6C68]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v185 @ X9_v2+98]
			object obj4 = 0;
			if ((bool)(UnityEngine.Object)obj4)
			{
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v203 @ X8_v16+98]
				object obj6 = 0;
				uint _4 = _0024uQCQau(_1);
				((TownGuns)obj6)._0024yXPsUc(_4, num);
			}
		}
		else if (~(_0024pqQroy ? 1u : 0u) == 0 && obj._0024ERgGZO == Role.Innocent)
		{
			obj._0024ERgGZO = Role.Hero;
			_0024pqQroy = false;
			_0024XQabfF(_1: true);
		}
	}

	[Token(Token = "0x6001162")]
	[Address(RVA = "0x1A23B44", Offset = "0x1A1FB44", Length = "0x1B8")]
	public static void _0024VLIPvU(string _1)
	{
		if (!_0024RNniif)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v123 @ X8_v6+98]
		object obj3 = 0;
		string text = default;
		bool flag = string.IsNullOrEmpty(text);
		bool flag2 = !flag;
		string _2 = text;
		if (!flag2)
		{
			string text2 = _0024nsvnMH();
			_2 = text2;
		}
		_0024vUpSgj obj4 = ((Traitors)obj3)._0024BDThnj(_2);
		if (obj4 == null)
		{
			return;
		}
		bool flag3 = (byte)(~(obj4._0024AYlJEB ? 1u : 0u)) != 0;
		object obj5 = !flag3;
		if (obj5 != null)
		{
			return;
		}
		obj4._0024AYlJEB = true;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v197 @ X8_v11+98]
		object obj7 = 0;
		object obj8 = obj7;
		float time = Time.time;
		float num = time + 0.5f;
		// not recovered: Unmanaged memory load: [v188 @ X19_v7+B4]
		if (0f < num)
		{
			// not recovered: Unmanaged memory load: [v188 @ X19_v7+B4]
			num = 0f;
		}
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v217 @ X8_v17+98]
		object obj11 = 0;
		UnityEngine.Object obj12 = (UnityEngine.Object)obj11;
		if ((bool)(UnityEngine.Object)obj11)
		{
			// not recovered: Unmanaged memory load: [v104 @ X19_v8 (UnityEngine.Object)+130]
			if ((nint)0 != 0)
			{
				object obj13 = obj;
				// not recovered: Unmanaged memory load: [v234 @ X8_v22+98]
				object obj14 = 0;
				((Traitors)obj14)._0024XQabfF(true);
			}
		}
	}

	[Token(Token = "0x6001163")]
	[Address(RVA = "0x1A23CFC", Offset = "0x1A1FCFC", Length = "0x3EC")]
	public unsafe static void _0024sHNNHQ(string _1)
	{
		if (!_0024RNniif)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v197 @ X8_v8+98]
		object obj3 = 0;
		Traitors traitors = (Traitors)obj3;
		string _2 = default;
		_0024vUpSgj obj4 = ((Traitors)obj3)._0024BDThnj(_2);
		// not recovered: Unmanaged memory load: [3CD6578]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v329 @ X8_v15+98]
		object obj7 = 0;
		Role role = ((Traitors)obj3)._0024RDPaOs;
		if (obj4 == null)
		{
			return;
		}
		object obj8 = role & (Role)0xFF;
		string _3;
		if ((nint)obj8 != 3)
		{
			if ((nint)obj8 != 1)
			{
				return;
			}
			if (obj4._0024ERgGZO == Role.Traitor)
			{
				goto IL_0153;
			}
			// not recovered: Method not found @1939EC8
			UnityEngine.Object obj9 = default;
			if (!obj9)
			{
				return;
			}
			// not recovered: Method not found @1939EC8
			object obj10;
			if (obj4._0024ERgGZO == Role.Hero)
			{
				// not recovered: Unmanaged memory load: [3CD7A90]
				obj10 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD7AA8]
				obj10 = 0;
			}
			_3 = (string)obj10;
		}
		else
		{
			if (obj4._0024ERgGZO == Role.Traitor)
			{
				goto IL_0153;
			}
			int num = obj3 + 48;
			// not recovered: Unmanaged memory load: [v144 @ X21_v9 (System.Int32)+78]
			object obj11 = (nint)0 + (nint)1;
			int num2 = ((int*)num)->m_value - obj11;
			if (((int*)num)->m_value > (nint)obj11)
			{
				if ((bool)(UnityEngine.Object)obj7)
				{
					// not recovered: Unmanaged memory load: [3CD7A68]
					object _4 = 0;
					string _5;
					if (num2 == 1)
					{
						// not recovered: Unmanaged memory load: [3CD7A98]
						object obj12 = 0;
						_5 = (string)obj12;
					}
					else
					{
						int num3 = default;
						string text = num3.ToString();
						// not recovered: Unmanaged memory load: [3CD7A88]
						object obj13 = 0;
						string text2 = text + (string)obj13;
						_5 = text2;
					}
					((RoleCard)obj7)._0024KfTBlU((string)_4, _5, traitors.traitorColor, 5f);
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v434 @ X0_v23+98]
			object obj16 = 0;
			if (!(UnityEngine.Object)obj16)
			{
				return;
			}
			// not recovered: Method not found @1939EC8
			string text3 = ((int*)num)->ToString();
			// not recovered: Unmanaged memory load: [3CD7AA0]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [3CD7A80]
			object obj18 = 0;
			string text4 = (string)obj17 + text3 + (string)obj18;
			_3 = text4;
		}
		WarNet warNet = default;
		warNet._0024OfZlHv(_3);
		return;
		IL_0153:
		if ((bool)(UnityEngine.Object)obj7)
		{
			// not recovered: Unmanaged memory load: [3CD7A78]
			object _6 = 0;
			// not recovered: Unmanaged memory load: [3CD7A70]
			object _7 = 0;
			((RoleCard)obj7)._0024KfTBlU((string)_6, (string)_7, traitors.heroColor, 4f);
		}
	}

	[Token(Token = "0x6001164")]
	[Address(RVA = "0x1A241D8", Offset = "0x1A201D8", Length = "0x1F0")]
	private void Update()
	{
		bool flag = _0024RNniif;
		if (_0024qxpnVV == flag)
		{
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				return;
			}
		}
		else
		{
			_0024qxpnVV = flag;
			if (!flag)
			{
				_0024qGNnyx();
				return;
			}
			_0024NCIZpM();
		}
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v124 @ X8_v9+98]
		object obj4 = 0;
		MapVote mapVote = (MapVote)obj4;
		bool flag3 = _0024rBVOZE;
		if (_0024mWBpZi != flag3)
		{
			_0024mWBpZi = flag3;
			if (flag3)
			{
				// not recovered: Unmanaged memory load: [3CD54E0]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v221 @ X0_v20+98]
				object obj7 = 0;
				if ((bool)(UnityEngine.Object)obj7)
				{
					object obj8 = obj5;
					// not recovered: Unmanaged memory load: [v246 @ X0_v26+98]
					object obj9 = 0;
					((GunHands)obj9)._0024xhpKpn();
				}
			}
			mapVote._0024CyNfqD();
		}
		_0024UXXjkF();
		_0024fMRRYb();
		_0024lGrbQr();
		if (~(mapVote._0024tLFzXc ? 1u : 0u) == 0)
		{
			_0024ITGsZS(mapVote);
		}
	}

	[Token(Token = "0x6001165")]
	[Address(RVA = "0x1A243C8", Offset = "0x1A203C8", Length = "0x2F4")]
	private void _0024NCIZpM()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj2 = 0;
		float time = Time.time;
		_0024tOBbEG = time;
		_0024vngHOx = -1f;
		float time2 = Time.time;
		float num = time2 + graceTime;
		_0024zlcHIm = num;
		float time3 = Time.time;
		float num2 = time3;
		// not recovered: Unmanaged memory load: [A1D90C]
		float num3 = num2 + 0f;
		_0024psPvzT = num3;
		bool flag = _0024rBVOZE;
		object obj3 = this + 256;
		_0024mWBpZi = flag;
		_0024Jjwszv = (string)obj;
		// not recovered: Method not found @1833880
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v88 @ X0_v12+98]
		object obj5 = 0;
		if ((bool)(UnityEngine.Object)obj5)
		{
			object obj6 = obj2;
			// not recovered: Unmanaged memory load: [v143 @ X0_v56+98]
			object obj7 = 0;
			((GunHands)obj7)._0024xhpKpn();
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v138 @ X8_v15+98]
		object obj10 = 0;
		if ((bool)(UnityEngine.Object)obj10)
		{
			object obj11 = obj8;
			// not recovered: Unmanaged memory load: [v188 @ X8_v41+98]
			object obj12 = 0;
			((VestArmor)obj12)._0024ZYdlvF(false);
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj13 = 0;
		object obj14 = obj13;
		// not recovered: Unmanaged memory load: [v196 @ X8_v20+98]
		object obj15 = 0;
		if ((bool)(UnityEngine.Object)obj15)
		{
			object obj16 = obj13;
			// not recovered: Unmanaged memory load: [v245 @ X8_v35+98]
			object obj17 = 0;
			((Helmets)obj17)._0024rGsUdC(false);
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj18 = 0;
		object obj19 = obj18;
		// not recovered: Unmanaged memory load: [v253 @ X8_v25+98]
		object obj20 = 0;
		if ((bool)(UnityEngine.Object)obj20)
		{
			object obj21 = obj18;
			// not recovered: Unmanaged memory load: [v265 @ X8_v29+98]
			object obj22 = 0;
			((Armory)obj22)._0024DGxZtE(false);
		}
	}

	[Token(Token = "0x6001166")]
	[Address(RVA = "0x1A246BC", Offset = "0x1A206BC", Length = "0x3C8")]
	private void _0024qGNnyx()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		string text = _0024DmAAUQ();
		_0024Jjwszv = text;
		object obj2 = this + 256;
		// not recovered: Method not found @1833880
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v10+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v124 @ X0_v92+98]
			object obj6 = 0;
			((GunHands)obj6)._0024xhpKpn();
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v178 @ X0_v21+98]
		object obj9 = 0;
		if ((bool)(UnityEngine.Object)obj9)
		{
			object obj10 = obj7;
			// not recovered: Unmanaged memory load: [v233 @ X0_v77+98]
			object obj11 = 0;
			((WarNet)obj11)._0024fnaqhd();
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v228 @ X8_v18+98]
		object obj14 = 0;
		if ((bool)(UnityEngine.Object)obj14)
		{
			object obj15 = obj12;
			// not recovered: Unmanaged memory load: [v254 @ X8_v56+98]
			object obj16 = 0;
			((VestArmor)obj16)._0024ZYdlvF(true);
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v262 @ X8_v23+98]
		object obj19 = 0;
		if ((bool)(UnityEngine.Object)obj19)
		{
			object obj20 = obj17;
			// not recovered: Unmanaged memory load: [v286 @ X8_v50+98]
			object obj21 = 0;
			((Helmets)obj21)._0024rGsUdC(true);
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj22 = 0;
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v294 @ X8_v28+98]
		object obj24 = 0;
		if ((bool)(UnityEngine.Object)obj24)
		{
			object obj25 = obj22;
			// not recovered: Unmanaged memory load: [v318 @ X8_v44+98]
			object obj26 = 0;
			((Armory)obj26)._0024DGxZtE(true);
		}
		// not recovered: Unmanaged memory load: [3CD6C68]
		object obj27 = 0;
		object obj28 = obj27;
		// not recovered: Unmanaged memory load: [v326 @ X8_v33+98]
		object obj29 = 0;
		if ((bool)(UnityEngine.Object)obj29)
		{
			object obj30 = obj27;
			// not recovered: Unmanaged memory load: [v343 @ X8_v38+98]
			object obj31 = 0;
			((TownGuns)obj31)._0024MFaQcv();
		}
		// not recovered: Method not found @26BF84C
		_0024HLpqAO = 0;
		_0024mWBpZi = false;
		_0024MSDdNr();
	}

	[Token(Token = "0x6001167")]
	[Address(RVA = "0x1A25384", Offset = "0x1A21384", Length = "0x530")]
	private unsafe string _0024DmAAUQ()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47C0]
		UnityEngine.Object obj2 = (UnityEngine.Object)0;
		UnityEngine.Object obj3 = (UnityEngine.Object)obj;
		string _ = _0024nsvnMH();
		_0024vUpSgj obj4 = _0024BDThnj(_);
		bool flag4 = default;
		object obj13;
		string text;
		object obj16 = default;
		object obj15;
		object obj11;
		if (obj4 != null)
		{
			object obj5 = obj4._0024ERgGZO - 2;
			bool flag = (nint)obj5 < 0;
			bool flag2 = obj5 == null;
			object obj6 = obj4._0024ERgGZO ^ Role.Traitor;
			object obj7 = obj4._0024ERgGZO ^ obj5;
			object obj8 = obj6 & obj7;
			bool flag3 = (nint)obj8 < 0;
			flag4 = obj4._0024ERgGZO != Role.Traitor;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD4C08]
				object obj9 = 0;
				nint num = (nint)obj2;
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v151 @ X0_v87 (Il2CppClass<UnityEngine.Object>)+DC]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v152 @ X8_v62+98]
				object obj12 = 0;
				obj3 = (UnityEngine.Object)obj12;
				object obj14;
				if ((bool)(UnityEngine.Object)obj12)
				{
					bool flag5 = obj12 == null;
					obj13 = 0;
					text = null;
					if (flag5)
					{
						goto IL_0a7c;
					}
					obj14 = obj12 + 96;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD7AB0]
					obj14 = 0;
				}
				obj3 = (UnityEngine.Object)obj14;
				obj15 = 0;
				obj16 = 1;
				goto IL_0bda;
			}
		}
		obj15 = 1;
		obj16 = 0;
		goto IL_0bda;
		IL_0324:
		// not recovered: Method not found @186D9C8
		string text2 = null;
		goto IL_0c8d;
		IL_0a98:
		// not recovered: Method not found @186C100
		object obj17 = default;
		OutOfMemoryException ex = default;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj17 = 1;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj18 = default;
			ex = (OutOfMemoryException)obj18;
		}
		object obj19 = 0;
		goto IL_0ff7;
		IL_0c8d:
		// not recovered: Unmanaged memory load: [v623 @ X0_v23+8]
		text = (string)0;
		// not recovered: Indirect call: [v623 @ X0_v23] (should have been resolved before IL gen)
		object obj20 = default;
		bool flag6 = obj20 == null;
		object obj21 = 66646016;
		if (flag6)
		{
			goto IL_0f25;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj21 = 0;
		object obj22 = obj20;
		object obj29 = default;
		UnityEngine.Object obj34 = default;
		object obj25;
		while (true)
		{
			object obj23 = obj22;
			// not recovered: Unmanaged memory load: [v741 @ X8_v27+126]
			obj11 = 0;
			// not recovered: Unmanaged memory load: [v741 @ X8_v27+126]
			if ((nint)0 == 0)
			{
				goto IL_0479;
			}
			// not recovered: Unmanaged memory load: [v741 @ X8_v27+90]
			object obj24 = (nint)0 + (nint)8;
			bool flag7 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v886 @ X10_v29-8]
				object obj5 = 0 - obj15;
				bool flag = (nint)obj5 < 0;
				// not recovered: Unmanaged memory load: [v886 @ X10_v29-8]
				bool flag2 = 0 == (nint)obj15;
				// not recovered: Unmanaged memory load: [v886 @ X10_v29-8]
				object obj6 = 0 ^ obj15;
				// not recovered: Unmanaged memory load: [v886 @ X10_v29-8]
				object obj7 = 0 ^ obj5;
				object obj8 = obj6 & obj7;
				bool flag3 = (nint)obj8 < 0;
				if (flag2)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v741 @ X8_v27+126]
				obj11 = -1;
				obj5 = obj11 - 1;
				flag = (nint)obj5 < 0;
				flag2 = obj5 == null;
				obj6 = obj11 ^ 1;
				obj7 = obj11 ^ obj5;
				obj8 = obj6 & obj7;
				flag3 = (nint)obj8 < 0;
				obj25 = obj24 + 16;
				flag4 = (nint)obj11 != 1;
				obj24 = obj25;
				flag7 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_0479;
			}
			obj11 = obj24;
			object obj26 = obj23 + obj24;
			object obj27 = obj26 + 304;
			obj25 = obj24;
			flag4 = flag7;
			goto IL_0d5e;
			IL_0d5e:
			// not recovered: Unmanaged memory load: [v948 @ X0_v34+8]
			text = (string)0;
			// not recovered: Indirect call: [v948 @ X0_v34] (should have been resolved before IL gen)
			object obj28 = obj29 & 1;
			if (obj28 == null)
			{
				break;
			}
			if (obj20 == null)
			{
				goto IL_0a4a;
			}
			object obj30 = obj20;
			// not recovered: Unmanaged memory load: [v1004 @ X8_v30+126]
			obj11 = 0;
			// not recovered: Unmanaged memory load: [v1004 @ X8_v30+126]
			if ((nint)0 == 0)
			{
				goto IL_05fb;
			}
			// not recovered: Unmanaged memory load: [v1004 @ X8_v30+90]
			object obj31 = (nint)0 + (nint)8;
			bool flag8 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1047 @ X10_v24-8]
				object obj5 = 0 - obj21;
				bool flag = (nint)obj5 < 0;
				// not recovered: Unmanaged memory load: [v1047 @ X10_v24-8]
				bool flag2 = 0 == (nint)obj21;
				// not recovered: Unmanaged memory load: [v1047 @ X10_v24-8]
				object obj6 = 0 ^ obj21;
				// not recovered: Unmanaged memory load: [v1047 @ X10_v24-8]
				object obj7 = 0 ^ obj5;
				object obj8 = obj6 & obj7;
				bool flag3 = (nint)obj8 < 0;
				if (flag2)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1004 @ X8_v30+126]
				obj11 = -1;
				obj5 = obj11 - 1;
				flag = (nint)obj5 < 0;
				flag2 = obj5 == null;
				obj6 = obj11 ^ 1;
				obj7 = obj11 ^ obj5;
				obj8 = obj6 & obj7;
				flag3 = (nint)obj8 < 0;
				obj25 = obj31 + 16;
				flag4 = (nint)obj11 != 1;
				obj31 = obj25;
				flag8 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_05fb;
			}
			obj11 = obj31;
			object obj32 = obj30 + obj31;
			object obj33 = obj32 + 304;
			obj25 = obj31;
			flag4 = flag8;
			goto IL_0e33;
			IL_0e33:
			// not recovered: Indirect call: [v1070 @ X0_v37] (should have been resolved before IL gen)
			bool flag9 = obj34;
			bool flag10 = !flag9;
			text = null;
			if (!flag10)
			{
				bool flag11 = (object)obj34 == null;
				text = null;
				if (flag11)
				{
					goto IL_0a58;
				}
				// not recovered: Unmanaged memory load: [v1074 @ X0_v39 (UnityEngine.Object)+20]
				text = (string)0;
				// not recovered: Unmanaged memory load: [v1074 @ X0_v39 (UnityEngine.Object)+20]
				_0024vUpSgj obj35 = _0024BDThnj((string)0);
				if (obj35 != null)
				{
					object obj5 = obj35._0024ERgGZO - 2;
					bool flag = (nint)obj5 < 0;
					bool flag2 = obj35._0024ERgGZO == Role.Traitor;
					object obj6 = obj35._0024ERgGZO ^ Role.Traitor;
					object obj7 = obj35._0024ERgGZO ^ obj5;
					object obj8 = obj6 & obj7;
					bool flag3 = (nint)obj8 < 0;
					if (flag2)
					{
						flag = (nint)obj16 < 0;
						flag2 = obj16 == null;
						obj7 = obj16 ^ obj16;
						obj8 = obj16 & obj7;
						flag3 = (nint)obj8 < 0;
						// not recovered: Unmanaged memory load: [v1074 @ X0_v39 (UnityEngine.Object)+28]
						text2 = (string)0;
						bool flag12 = flag == flag3;
						object obj36 = !flag2;
						flag4 = (byte)((flag12 & obj36) ? 1 : 0) != 0;
						object obj37 = !flag4;
						object obj38;
						if (obj37 == null)
						{
							// not recovered: Unmanaged memory load: [3CD7AB8]
							obj38 = 0;
						}
						else
						{
							obj38 = obj;
						}
						text = (string)obj38;
						string text3 = (string)(object)obj3 + (string)obj38 + text2;
						obj16++;
						bool flag13 = obj20 == null;
						object obj39 = !flag13;
						object obj40 = 0;
						obj22 = obj20;
						obj6 = obj16;
						obj5 = obj16;
						obj3 = (UnityEngine.Object)(object)text3;
						if (obj39 != null)
						{
							continue;
						}
						obj40 = 0;
						obj3 = (UnityEngine.Object)(object)text3;
						goto IL_0f25;
					}
				}
			}
			bool flag14 = obj20 == null;
			object obj41 = !flag14;
			obj22 = obj20;
			if (obj41 != null)
			{
				continue;
			}
			goto IL_0f25;
			IL_05fb:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_0e33;
			IL_0479:
			// not recovered: Method not found @186D9C8
			text2 = null;
			goto IL_0d5e;
		}
		object obj42 = (object)(&obj13);
		ex = null;
		obj17 = 0;
		obj19 = 5;
		goto IL_0ff7;
		IL_0a8a:
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_0a98;
		IL_0f7f:
		// not recovered: Unmanaged memory load: [v1012 @ X0_v8+8]
		text = (string)0;
		// not recovered: Indirect call: [v1012 @ X0_v8] (should have been resolved before IL gen)
		goto IL_0f33;
		IL_0f25:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0a4a;
		IL_0f33:
		bool flag15 = ex == null;
		object obj43 = !flag15;
		if (obj43 != null)
		{
			goto IL_0a8a;
		}
		bool flag16 = obj17 == null;
		object obj44 = !flag16;
		ex2 = ex;
		string result2;
		if (obj44 == null)
		{
			if ((nint)obj19 != 5)
			{
				bool flag17 = obj19 == null;
				object obj45 = !flag17;
				result2 = (string)(object)ex;
				if (obj45 != null)
				{
					goto IL_0a45;
				}
			}
			goto IL_09d1;
		}
		goto IL_0a98;
		IL_0bda:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj46 = 0;
		object obj47 = obj46;
		// not recovered: Unmanaged memory load: [v185 @ X0_v19+98]
		object obj48 = 0;
		UnityEngine.Object obj49 = (UnityEngine.Object)obj48;
		if (obj15 != null)
		{
		}
		if (!(UnityEngine.Object)obj48)
		{
			goto IL_09d1;
		}
		bool flag18 = obj48 == null;
		obj13 = 0;
		obj21 = 66646016;
		text = null;
		if (!flag18)
		{
			// not recovered: Unmanaged memory load: [v188 @ X21_v4 (UnityEngine.Object)+50]
			object obj50 = 0;
			// not recovered: Unmanaged memory load: [v188 @ X21_v4 (UnityEngine.Object)+50]
			bool flag19 = (nint)0 == 0;
			obj13 = 0;
			obj21 = 66646016;
			text = null;
			if (!flag19)
			{
				object obj51 = obj50;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj25 = 0;
				// not recovered: Unmanaged memory load: [v442 @ X8_v18+126]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v442 @ X8_v18+126]
				if ((nint)0 == 0)
				{
					goto IL_0324;
				}
				// not recovered: Unmanaged memory load: [v442 @ X8_v18+90]
				object obj52 = (nint)0 + (nint)8;
				bool flag20 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v584 @ X10_v34-8]
					object obj5 = 0 - obj25;
					bool flag = (nint)obj5 < 0;
					// not recovered: Unmanaged memory load: [v584 @ X10_v34-8]
					bool flag2 = 0 == (nint)obj25;
					// not recovered: Unmanaged memory load: [v584 @ X10_v34-8]
					object obj6 = 0 ^ obj25;
					// not recovered: Unmanaged memory load: [v584 @ X10_v34-8]
					object obj7 = 0 ^ obj5;
					object obj8 = obj6 & obj7;
					bool flag3 = (nint)obj8 < 0;
					if (flag2)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v442 @ X8_v18+126]
					obj11 = -1;
					obj5 = obj11 - 1;
					flag = (nint)obj5 < 0;
					flag2 = obj5 == null;
					obj6 = obj11 ^ 1;
					obj7 = obj11 ^ obj5;
					obj8 = obj6 & obj7;
					flag3 = (nint)obj8 < 0;
					obj25 = obj52 + 16;
					flag4 = (nint)obj11 != 1;
					obj52 = obj25;
					flag20 = flag4;
					if (flag4)
					{
						continue;
					}
					goto IL_0324;
				}
				obj11 = obj52;
				object obj53 = obj51 + obj52;
				object obj54 = obj53 + 304;
				obj25 = obj52;
				flag4 = flag20;
				goto IL_0c8d;
			}
		}
		goto IL_0a7c;
		IL_0a4a:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0a58;
		IL_0a7c:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0a8a;
		IL_09d1:
		if (obj16 != null)
		{
			object obj55;
			if ((nint)obj16 == 1)
			{
				// not recovered: Unmanaged memory load: [3CD7AC8]
				obj55 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD7AC0]
				obj55 = 0;
			}
			result2 = (string)obj55 + (string)(object)obj3;
		}
		else
		{
			result2 = (string)obj;
		}
		goto IL_0a45;
		IL_0a58:
		NullReferenceException ex6 = new NullReferenceException();
		obj42 = (object)(&obj13);
		ex = null;
		obj17 = 0;
		goto IL_0a7c;
		IL_0910:
		// not recovered: Method not found @186D9C8
		text2 = null;
		goto IL_0f7f;
		IL_0ff7:
		object obj56 = obj42;
		if (obj42 == null)
		{
			goto IL_0f33;
		}
		object obj57 = obj56;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj25 = 0;
		// not recovered: Unmanaged memory load: [v920 @ X8_v7+126]
		obj11 = 0;
		// not recovered: Unmanaged memory load: [v920 @ X8_v7+126]
		if ((nint)0 == 0)
		{
			goto IL_0910;
		}
		// not recovered: Unmanaged memory load: [v920 @ X8_v7+90]
		object obj58 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v984 @ X10_v9-8]
			if (0 == (nint)obj25)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v920 @ X8_v7+126]
			obj11 = -1;
			obj25 = obj58 + 16;
			bool flag21 = (nint)obj11 != 1;
			obj58 = obj25;
			if (flag21)
			{
				continue;
			}
			goto IL_0910;
		}
		obj11 = obj58;
		object obj59 = obj57 + obj58;
		object obj60 = obj59 + 304;
		obj25 = obj58;
		goto IL_0f7f;
		IL_0a45:
		return result2;
	}

	[Token(Token = "0x6001168")]
	[Address(RVA = "0x1A25CE8", Offset = "0x1A21CE8", Length = "0x40C")]
	public unsafe string _0024WkMttg()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		string text = (string)obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		bool flag4 = default;
		string text2;
		if ((bool)(UnityEngine.Object)obj4)
		{
			bool flag = obj4 == null;
			text2 = null;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v87 @ X19_v3 (UnityEngine.Object)+50]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v87 @ X19_v3 (UnityEngine.Object)+50]
				bool flag2 = (nint)0 == 0;
				text2 = null;
				if (!flag2)
				{
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v259 @ X8_v23+126]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v259 @ X8_v23+126]
					if ((nint)0 == 0)
					{
						goto IL_01d1;
					}
					// not recovered: Unmanaged memory load: [v259 @ X8_v23+90]
					object obj10 = (nint)0 + (nint)8;
					bool flag3 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v418 @ X10_v39-8]
						object obj11 = 0 - obj8;
						bool flag5 = (nint)obj11 < 0;
						// not recovered: Unmanaged memory load: [v418 @ X10_v39-8]
						bool flag6 = 0 == (nint)obj8;
						// not recovered: Unmanaged memory load: [v418 @ X10_v39-8]
						int num = 0 ^ obj8;
						// not recovered: Unmanaged memory load: [v418 @ X10_v39-8]
						int num2 = 0 ^ obj11;
						int num3 = num & num2;
						bool flag7 = num3 < 0;
						if (flag6)
						{
							break;
						}
						obj9--;
						obj11 = obj9 - 1;
						flag5 = (nint)obj11 < 0;
						flag6 = obj11 == null;
						num = obj9 ^ 1;
						num2 = obj9 ^ obj11;
						num3 = num & num2;
						flag7 = num3 < 0;
						obj8 = obj10 + 16;
						flag4 = (nint)obj9 != 1;
						flag3 = flag4;
						obj10 = obj8;
						if (flag4)
						{
							continue;
						}
						goto IL_01d1;
					}
					object obj12 = obj7 + obj10;
					object obj13 = obj12 + 304;
					flag4 = flag3;
					obj8 = obj10;
					goto IL_098f;
				}
			}
			goto IL_06ed;
		}
		string result = (string)obj;
		goto IL_08b0;
		IL_06ed:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06fb;
		IL_084c:
		// not recovered: Method not found @186D9C8
		string text3 = null;
		goto IL_0c86;
		IL_0c17:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_0783:
		object obj15 = default;
		object obj14 = obj15;
		if (obj15 == null)
		{
			goto IL_0c3a;
		}
		object obj16 = obj14;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v691 @ X8_v15+126]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v691 @ X8_v15+126]
		if ((nint)0 == 0)
		{
			goto IL_084c;
		}
		// not recovered: Unmanaged memory load: [v691 @ X8_v15+90]
		object obj19 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v767 @ X10_v12-8]
			if (0 == (nint)obj17)
			{
				break;
			}
			obj18--;
			obj19 += 16;
			if ((nint)obj18 != 1)
			{
				continue;
			}
			goto IL_084c;
		}
		object obj20 = obj16 + obj19;
		object obj21 = obj20 + 304;
		goto IL_0c86;
		IL_0c3a:
		OutOfMemoryException ex2 = default;
		bool flag8 = ex2 == null;
		object obj22 = !flag8;
		object obj23 = default;
		if (obj22 == null)
		{
			bool flag9 = obj23 == null;
			object obj24 = !flag9;
			OutOfMemoryException ex3 = ex2;
			if (obj24 == null)
			{
				goto IL_08b0;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		NullReferenceException ex4 = ex5;
		goto IL_0c17;
		IL_08b0:
		return result;
		IL_0c86:
		// not recovered: Unmanaged memory load: [v786 @ X0_v24+8]
		text2 = (string)0;
		// not recovered: Indirect call: [v786 @ X0_v24] (should have been resolved before IL gen)
		goto IL_0c3a;
		IL_06fb:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj23 = 1;
			result = null;
		}
		else
		{
			bool flag10 = (nint)text2 != 1;
			ex4 = ex6;
			if (flag10)
			{
				goto IL_0c17;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj25 = default;
			ex2 = (OutOfMemoryException)obj25;
			result = null;
		}
		goto IL_0783;
		IL_01d1:
		// not recovered: Method not found @186D9C8
		text3 = null;
		goto IL_098f;
		IL_098f:
		// not recovered: Unmanaged memory load: [v455 @ X0_v40+8]
		text2 = (string)0;
		// not recovered: Indirect call: [v455 @ X0_v40] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj27 = 0;
		object obj28 = default;
		object obj36 = default;
		object obj37 = default;
		UnityEngine.Object obj43 = default;
		while (true)
		{
			bool flag11 = obj28 == null;
			object obj29 = obj28;
			string text4 = text3;
			if (!flag11)
			{
				while (true)
				{
					object obj30 = obj29;
					// not recovered: Unmanaged memory load: [v549 @ X8_v32+126]
					object obj31 = 0;
					// not recovered: Unmanaged memory load: [v549 @ X8_v32+126]
					if ((nint)0 == 0)
					{
						goto IL_0333;
					}
					// not recovered: Unmanaged memory load: [v549 @ X8_v32+90]
					object obj32 = (nint)0 + (nint)8;
					bool flag12 = flag4;
					object obj8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v677 @ X10_v34-8]
						object obj11 = 0 - obj26;
						bool flag5 = (nint)obj11 < 0;
						// not recovered: Unmanaged memory load: [v677 @ X10_v34-8]
						bool flag6 = 0 == (nint)obj26;
						// not recovered: Unmanaged memory load: [v677 @ X10_v34-8]
						int num = 0 ^ obj26;
						// not recovered: Unmanaged memory load: [v677 @ X10_v34-8]
						int num2 = 0 ^ obj11;
						int num3 = num & num2;
						bool flag7 = num3 < 0;
						if (flag6)
						{
							break;
						}
						obj31--;
						obj11 = obj31 - 1;
						flag5 = (nint)obj11 < 0;
						flag6 = obj11 == null;
						num = obj31 ^ 1;
						num2 = obj31 ^ obj11;
						num3 = num & num2;
						flag7 = num3 < 0;
						obj8 = obj32 + 16;
						flag4 = (nint)obj31 != 1;
						flag12 = flag4;
						obj32 = obj8;
						if (flag4)
						{
							continue;
						}
						goto IL_0333;
					}
					object obj33 = obj30 + obj32;
					object obj34 = obj33 + 304;
					flag4 = flag12;
					obj8 = obj32;
					goto IL_0a5f;
					IL_0a5f:
					// not recovered: Unmanaged memory load: [v721 @ X0_v51+8]
					text2 = (string)0;
					// not recovered: Indirect call: [v721 @ X0_v51] (should have been resolved before IL gen)
					object obj35 = obj36 & 1;
					bool flag13 = obj35 == null;
					obj15 = (object)(&obj37);
					ex2 = null;
					obj23 = 0;
					result = text;
					if (flag13)
					{
						break;
					}
					bool flag14 = obj28 == null;
					text4 = text3;
					if (flag14)
					{
						goto IL_06b3;
					}
					object obj38 = obj28;
					// not recovered: Unmanaged memory load: [v778 @ X8_v35+126]
					object obj39 = 0;
					// not recovered: Unmanaged memory load: [v778 @ X8_v35+126]
					if ((nint)0 == 0)
					{
						goto IL_04ad;
					}
					// not recovered: Unmanaged memory load: [v778 @ X8_v35+90]
					object obj40 = (nint)0 + (nint)8;
					bool flag15 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v829 @ X10_v29-8]
						object obj11 = 0 - obj27;
						bool flag5 = (nint)obj11 < 0;
						// not recovered: Unmanaged memory load: [v829 @ X10_v29-8]
						bool flag6 = 0 == (nint)obj27;
						// not recovered: Unmanaged memory load: [v829 @ X10_v29-8]
						int num = 0 ^ obj27;
						// not recovered: Unmanaged memory load: [v829 @ X10_v29-8]
						int num2 = 0 ^ obj11;
						int num3 = num & num2;
						bool flag7 = num3 < 0;
						if (flag6)
						{
							break;
						}
						obj39--;
						obj11 = obj39 - 1;
						flag5 = (nint)obj11 < 0;
						flag6 = obj11 == null;
						num = obj39 ^ 1;
						num2 = obj39 ^ obj11;
						num3 = num & num2;
						flag7 = num3 < 0;
						obj8 = obj40 + 16;
						flag4 = (nint)obj39 != 1;
						flag15 = flag4;
						obj40 = obj8;
						if (flag4)
						{
							continue;
						}
						goto IL_04ad;
					}
					object obj41 = obj38 + obj40;
					object obj42 = obj41 + 304;
					flag4 = flag15;
					obj8 = obj40;
					goto IL_0b52;
					IL_0b52:
					// not recovered: Indirect call: [v843 @ X0_v54] (should have been resolved before IL gen)
					if ((bool)obj43)
					{
						bool flag16 = (object)obj43 == null;
						text4 = text3;
						text2 = null;
						if (flag16)
						{
							goto IL_06c1;
						}
						// not recovered: Unmanaged memory load: [v847 @ X0_v56 (UnityEngine.Object)+20]
						bool flag17 = _0024UybcHR((string)0);
						bool flag18 = !flag17;
						object obj44 = !flag18;
						if (obj44 != null)
						{
							goto IL_059a;
						}
					}
					bool flag19 = obj28 == null;
					object obj45 = !flag19;
					obj29 = obj28;
					if (obj45 != null)
					{
						continue;
					}
					goto IL_0588;
					IL_04ad:
					// not recovered: Method not found @186D9C8
					text3 = null;
					goto IL_0b52;
					IL_0333:
					// not recovered: Method not found @186D9C8
					text3 = null;
					goto IL_0a5f;
				}
				break;
			}
			goto IL_06a5;
			IL_06a5:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_06b3;
			IL_059a:
			bool flag20 = text == null;
			obj15 = (object)(&obj37);
			ex2 = null;
			obj23 = 0;
			text2 = null;
			if (!flag20)
			{
				// not recovered: Unmanaged memory load: [v847 @ X0_v56 (UnityEngine.Object)+28]
				text3 = (string)0;
				bool flag5 = text._stringLength < 0;
				bool flag6 = text._stringLength == 0;
				int num2 = text._stringLength ^ text._stringLength;
				int num3 = text._stringLength & num2;
				bool flag7 = num3 < 0;
				bool flag21 = flag5 == flag7;
				object obj46 = !flag6;
				flag4 = (byte)((flag21 & obj46) ? 1 : 0) != 0;
				object obj47 = !flag4;
				object obj48;
				if (obj47 == null)
				{
					// not recovered: Unmanaged memory load: [3CD7AB8]
					obj48 = 0;
				}
				else
				{
					obj48 = obj;
				}
				text2 = (string)obj48;
				string text5 = text + (string)obj48 + text3;
				int num = text._stringLength;
				object obj11 = text._stringLength;
				text = text5;
				continue;
			}
			goto IL_06fb;
			IL_0588:
			text4 = text3;
			text2 = null;
			goto IL_06a5;
			IL_06b3:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_06c1;
			IL_06c1:
			NullReferenceException ex9 = new NullReferenceException();
			obj15 = (object)(&obj37);
			ex2 = null;
			obj23 = 0;
			text3 = text4;
			goto IL_06ed;
		}
		goto IL_0783;
	}

	[Token(Token = "0x6001169")]
	[Address(RVA = "0x1A24A84", Offset = "0x1A20A84", Length = "0x26C")]
	private void _0024lGrbQr()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj4 = 0;
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v95 @ X0_v10+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		if (!_0024yOjqiO || !(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj6)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v99 @ X21_v5 (UnityEngine.Object)+E0]
		bool flag = (nint)0 == 0;
		object obj8 = !flag;
		if (obj8 != null)
		{
			return;
		}
		bool flag2 = TeleportFade._0024ZMneaX;
		bool flag3 = !flag2;
		object obj9 = !flag3;
		if (obj9 != null)
		{
			return;
		}
		float time = Time.time;
		if (time < _0024psPvzT)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + 0.5f;
		_0024psPvzT = num;
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v279 @ X8_v22+98]
		object obj12 = 0;
		UnityEngine.Object obj13 = (UnityEngine.Object)obj12;
		if (!(UnityEngine.Object)obj12)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v203 @ X21_v10 (UnityEngine.Object)+98]
		if ((nint)0 == 0)
		{
			return;
		}
		Role role = _0024RDPaOs;
		object obj14 = role & (Role)0xFF;
		if ((nint)obj14 == 2)
		{
			object obj15 = 32;
		}
		else
		{
			object obj15 = 40;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (Traitors)+v200 @ X8_v26]
		int num2 = ((Armory)obj12)._0024FSEhaq((string)0);
		int num3 = (int)(num2 & 0x80000000L);
		bool flag4 = num3 == 0;
		object obj16 = !flag4;
		if (obj16 != null)
		{
			return;
		}
		bool flag5 = ((GunHands)obj4)._0024iqETLW(num2);
		bool flag6 = !flag5;
		object obj17 = !flag6;
		if (obj17 != null)
		{
			return;
		}
		((GunHands)obj4)._0024ppypiO(num2);
		int num4 = (int)(_0024NFskef & 0x80000000L);
		bool flag7 = num4 == 0;
		object obj18 = !flag7;
		if (obj18 == null)
		{
			float time3 = Time.time;
			if (time3 < _0024ZRRDef)
			{
				((GunHands)obj4)._0024JDQCSH(_0024NFskef);
			}
		}
		_0024NFskef = -1;
	}

	[Token(Token = "0x600116A")]
	[Address(RVA = "0x1A24CF0", Offset = "0x1A20CF0", Length = "0x55C")]
	private unsafe void _0024ITGsZS(MapVote _1)
	{
		float time = Time.time;
		bool flag = time < _0024MQkxAE;
		if (!flag)
		{
			_0024XQabfF(_1: false);
		}
		float time2 = Time.time;
		float num = time2 - _0024zlcHIm;
		bool flag2 = time2 < _0024zlcHIm;
		bool flag3 = num == 0f;
		if (flag2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		float time3 = Time.time;
		float num2 = time3 + 0.5f;
		_0024zlcHIm = num2;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v356 @ X0_v11+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v358 @ X8_v8+10]
		object obj5 = 0 & 0x80000000L;
		bool flag4 = obj5 == null;
		object obj6 = !flag4;
		bool _2 = false;
		int _3 = 0;
		int _5 = default;
		object obj7 = default;
		object obj8 = default;
		nint num3 = default;
		if (obj6 == null)
		{
			string _4 = _0024nsvnMH();
			_0024FJQHHb(_4, ref _5, ref _3, ref _2);
			obj7 = (object)(&_2);
			obj8 = (object)(&_3);
			num3 = (nint)(&_5);
		}
		object obj9 = obj4;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v405 @ X0_v17+98]
		bool flag5 = false;
		// not recovered: Unmanaged memory load: [v407 @ X8_v14+DC]
		object obj12 = 0;
		UnityEngine.Object obj13 = (UnityEngine.Object)((bool*)(flag5 ? 1 : 0))->m_value;
		bool flag6 = (UnityEngine.Object)((bool*)(flag5 ? 1 : 0))->m_value;
		bool flag7 = !flag6;
		object obj14 = 0;
		bool flag8 = false;
		if (flag7)
		{
			goto IL_0847;
		}
		bool flag9 = !((bool*)(flag5 ? 1 : 0))->m_value;
		obj14 = 0;
		flag8 = false;
		double num4 = 0.5;
		if (!flag9)
		{
			// not recovered: Unmanaged memory load: [v410 @ X21_v8 (UnityEngine.Object)+50]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v410 @ X21_v8 (UnityEngine.Object)+50]
			bool flag10 = (nint)0 == 0;
			obj14 = 0;
			flag8 = false;
			num4 = 0.5;
			if (!flag10)
			{
				object obj16 = obj15;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v506 @ X8_v34+126]
				flag5 = false;
				// not recovered: Unmanaged memory load: [v506 @ X8_v34+126]
				if ((uint)(~(nuint)0u) != 0)
				{
					goto IL_02b4;
				}
				// not recovered: Unmanaged memory load: [v506 @ X8_v34+90]
				object obj17 = (nint)0 + (nint)8;
				bool flag11 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v600 @ X10_v39-8]
					num = 0f - (float)obj12;
					flag2 = num < 0f;
					// not recovered: Unmanaged memory load: [v600 @ X10_v39-8]
					if (0 == (nint)obj12)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v506 @ X8_v34+126]
					flag5 = (byte)(-1) != 0;
					num = (float)(flag5 ? 1 : 0) - 1f;
					flag2 = num < 0f;
					flag3 = num == 0f;
					obj12 = obj17 + 16;
					flag = !flag5;
					obj17 = obj12;
					flag11 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_02b4;
				}
				flag5 = (byte)(int)obj17 != 0;
				object obj18 = obj16 + obj17;
				object obj19 = obj18 + 304;
				obj12 = obj17;
				flag = flag11;
				goto IL_0c2d;
			}
		}
		goto IL_0ac0;
		IL_02b4:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_0c2d;
		IL_0dd5:
		OutOfMemoryException ex = default;
		bool flag12 = ex == null;
		object obj20 = !flag12;
		if (obj20 != null)
		{
			goto IL_0ace;
		}
		object obj21 = default;
		bool flag13 = obj21 == null;
		object obj22 = !flag13;
		OutOfMemoryException ex2 = ex;
		object obj23;
		if (obj22 == null)
		{
			if ((nint)obj23 != 5)
			{
				bool flag14 = obj23 == null;
				object obj24 = !flag14;
				if (obj24 != null)
				{
					return;
				}
			}
			goto IL_0847;
		}
		goto IL_0adc;
		IL_0c2d:
		// not recovered: Unmanaged memory load: [v658 @ X0_v59+8]
		string text = (string)0;
		// not recovered: Indirect call: [v658 @ X0_v59] (should have been resolved before IL gen)
		object obj25 = default;
		if (obj25 == null)
		{
			goto IL_06a4;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj27 = 0;
		object obj28 = obj12;
		object obj29 = obj7;
		object obj30 = obj8;
		nint num5 = num3;
		object obj31 = obj25;
		object obj36 = default;
		UnityEngine.Object obj37 = default;
		object obj42 = default;
		while (true)
		{
			object obj32 = obj31;
			// not recovered: Unmanaged memory load: [v779 @ X8_v41+126]
			flag5 = false;
			// not recovered: Unmanaged memory load: [v779 @ X8_v41+126]
			if ((uint)(~(nuint)0u) != 0)
			{
				goto IL_03fb;
			}
			// not recovered: Unmanaged memory load: [v779 @ X8_v41+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag15 = flag;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v906 @ X10_v34-8]
				num = 0f - (float)obj26;
				flag2 = num < 0f;
				// not recovered: Unmanaged memory load: [v906 @ X10_v34-8]
				if (0 == (nint)obj26)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v779 @ X8_v41+126]
				flag5 = (byte)(-1) != 0;
				num = (float)(flag5 ? 1 : 0) - 1f;
				flag2 = num < 0f;
				flag3 = num == 0f;
				obj28 = obj33 + 16;
				flag = !flag5;
				obj33 = obj28;
				flag15 = flag;
				if (flag)
				{
					continue;
				}
				goto IL_03fb;
			}
			flag5 = (byte)(int)obj33 != 0;
			object obj34 = obj32 + obj33;
			object obj35 = obj34 + 304;
			obj28 = obj33;
			num3 = num5;
			flag = flag15;
			goto IL_0cb6;
			IL_0a77:
			NullReferenceException ex3 = new NullReferenceException();
			obj36 = (object)(&obj14);
			ex = null;
			obj21 = 0;
			obj12 = obj28;
			obj7 = obj29;
			obj8 = obj30;
			num4 = 0.5;
			goto IL_0ac0;
			IL_0550:
			// not recovered: Method not found @186D9C8
			num3 = unchecked((nint)null);
			goto IL_0d65;
			IL_0d65:
			// not recovered: Indirect call: [v1089 @ X0_v72] (should have been resolved before IL gen)
			bool flag16 = obj37;
			bool flag17 = !flag16;
			text = null;
			if (!flag17)
			{
				bool flag18 = (object)obj37 == null;
				flag8 = false;
				if (flag18)
				{
					goto IL_0a77;
				}
				// not recovered: Unmanaged memory load: [v1093 @ X0_v74 (UnityEngine.Object)+100]
				object obj38 = 0 & 0x80000000L;
				bool flag19 = obj38 == null;
				object obj39 = !flag19;
				text = null;
				if (obj39 == null)
				{
					// not recovered: Unmanaged memory load: [v1093 @ X0_v74 (UnityEngine.Object)+20]
					text = (string)0;
					// not recovered: Unmanaged memory load: [v1093 @ X0_v74 (UnityEngine.Object)+20]
					_0024FJQHHb((string)0, ref _5, ref _3, ref _2);
					obj29 = (object)(&_2);
					obj30 = (object)(&_3);
					num3 = (nint)(&_5);
				}
			}
			bool flag20 = obj25 == null;
			object obj40 = !flag20;
			obj12 = obj28;
			obj7 = obj29;
			obj8 = obj30;
			num5 = num3;
			obj31 = obj25;
			if (obj40 != null)
			{
				continue;
			}
			goto IL_06a4;
			IL_03fb:
			// not recovered: Method not found @186D9C8
			num3 = unchecked((nint)null);
			goto IL_0cb6;
			IL_0cb6:
			// not recovered: Unmanaged memory load: [v957 @ X0_v66+8]
			text = (string)0;
			// not recovered: Indirect call: [v957 @ X0_v66] (should have been resolved before IL gen)
			object obj41 = obj42 & 1;
			bool flag21 = obj41 == null;
			obj12 = obj28;
			obj7 = obj29;
			obj8 = obj30;
			if (flag21)
			{
				break;
			}
			if (obj25 != null)
			{
				object obj43 = obj25;
				// not recovered: Unmanaged memory load: [v1015 @ X8_v45+126]
				flag5 = false;
				// not recovered: Unmanaged memory load: [v1015 @ X8_v45+126]
				if ((uint)(~(nuint)0u) != 0)
				{
					goto IL_0550;
				}
				// not recovered: Unmanaged memory load: [v1015 @ X8_v45+90]
				object obj44 = (nint)0 + (nint)8;
				bool flag22 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1066 @ X10_v29-8]
					num = 0f - (float)obj27;
					flag2 = num < 0f;
					// not recovered: Unmanaged memory load: [v1066 @ X10_v29-8]
					if (0 == (nint)obj27)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1015 @ X8_v45+126]
					flag5 = (byte)(-1) != 0;
					num = (float)(flag5 ? 1 : 0) - 1f;
					flag2 = num < 0f;
					flag3 = num == 0f;
					obj28 = obj44 + 16;
					flag = !flag5;
					obj44 = obj28;
					flag22 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_0550;
				}
				flag5 = (byte)(int)obj44 != 0;
				object obj45 = obj43 + obj44;
				object obj46 = obj45 + 304;
				obj28 = obj44;
				flag = flag22;
				goto IL_0d65;
			}
			NullReferenceException ex4 = new NullReferenceException();
			// not recovered: Unmanaged memory load: [v957 @ X0_v66+8]
			flag8 = false;
			goto IL_0a77;
		}
		obj36 = (object)(&obj14);
		ex = null;
		obj21 = 0;
		obj23 = 5;
		num4 = 0.5;
		goto IL_0e94;
		IL_06a4:
		throw new NullReferenceException();
		IL_0847:
		if (~0 == 0)
		{
			_0024XQabfF(_1: true);
			flag8 = true;
		}
		float time4 = Time.time;
		float num6 = time4 - _0024tOBbEG;
		if (num6 < graceTime)
		{
			return;
		}
		flag5 = _0024QDppVp;
		if (~(_0024QDppVp ? 1u : 0u) == 0)
		{
			flag5 = (byte)(0 + _5) != 0;
			if ((flag5 ? 1 : 0) > (false ? 1 : 0))
			{
				return;
			}
		}
		if (_5 >= 1 && 0 >= 1)
		{
			_0024vngHOx = -1f;
			bool flag23 = (byte)(~(_0024pqQroy ? 1u : 0u)) != 0;
			object obj47 = !flag23;
			if (obj47 == null && ~(_0024ezZEhy ? 1u : 0u) == 0)
			{
				bool flag24 = _0024rWzBJY();
				bool flag25 = !flag24;
				object obj48 = !flag25;
				if (obj48 == null)
				{
					_0024PyNaME();
				}
			}
			return;
		}
		if (_0024vngHOx < 0f)
		{
			float time5 = Time.time;
			float num7 = time5 + 2f;
			_0024vngHOx = num7;
		}
		num2 = Time.time;
		num4 = _0024vngHOx;
		if (!(num2 < _0024vngHOx))
		{
			if ((object)_1 != null)
			{
				bool flag26 = _5 == 0;
				int _6 = ((!flag26) ? 1 : 0);
				_1._0024BPZROg(_6);
				return;
			}
			goto IL_0ac0;
		}
		return;
		IL_0e94:
		object obj49 = obj36;
		bool flag27 = obj36 == null;
		flag8 = (byte)(int)text != 0;
		if (flag27)
		{
			goto IL_0dd5;
		}
		object obj50 = obj49;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj12 = 0;
		// not recovered: Unmanaged memory load: [v926 @ X8_v19+126]
		flag5 = false;
		// not recovered: Unmanaged memory load: [v926 @ X8_v19+126]
		if ((uint)(~(nuint)0u) != 0)
		{
			goto IL_078e;
		}
		// not recovered: Unmanaged memory load: [v926 @ X8_v19+90]
		object obj51 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v995 @ X10_v11-8]
			if (0 == (nint)obj12)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v926 @ X8_v19+126]
			flag5 = (byte)(-1) != 0;
			obj12 = obj51 + 16;
			bool flag28 = !flag5;
			obj51 = obj12;
			if (flag28)
			{
				continue;
			}
			goto IL_078e;
		}
		flag5 = (byte)(int)obj51 != 0;
		object obj52 = obj50 + obj51;
		object obj53 = obj52 + 304;
		obj12 = obj51;
		goto IL_0e21;
		IL_0ace:
		ex2 = new OutOfMemoryException();
		goto IL_0adc;
		IL_0ac0:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0ace;
		IL_078e:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_0e21;
		IL_0e21:
		// not recovered: Unmanaged memory load: [v1024 @ X0_v24+8]
		flag8 = false;
		// not recovered: Indirect call: [v1024 @ X0_v24] (should have been resolved before IL gen)
		goto IL_0dd5;
		IL_0adc:
		// not recovered: Method not found @186C100
		if ((flag8 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = 1;
		}
		else
		{
			if (!flag8)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj54 = default;
			ex = (OutOfMemoryException)obj54;
		}
		obj23 = 0;
		text = (string)flag8;
		goto IL_0e94;
	}

	[Token(Token = "0x600116B")]
	[Address(RVA = "0x1A2621C", Offset = "0x1A2221C", Length = "0x3D0")]
	private unsafe bool _0024rWzBJY()
	{
		Role role = _0024RDPaOs;
		object obj = role & (Role)0xFF;
		object obj2 = obj - 3;
		bool flag = obj2 == null;
		bool flag2 = (nint)obj != 3;
		object obj3;
		string text;
		if (!flag2)
		{
			obj3 = 1;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v220 @ X0_v10+98]
			object obj6 = 0;
			UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
			if ((bool)(UnityEngine.Object)obj6)
			{
				bool flag3 = obj6 == null;
				text = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v222 @ X20_v6 (UnityEngine.Object)+50]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v222 @ X20_v6 (UnityEngine.Object)+50]
					bool flag4 = (nint)0 == 0;
					text = null;
					if (!flag4)
					{
						object obj9 = obj8;
						// not recovered: Unmanaged memory load: [3CD5130]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [v285 @ X8_v24+126]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v285 @ X8_v24+126]
						if ((nint)0 == 0)
						{
							goto IL_0193;
						}
						// not recovered: Unmanaged memory load: [v285 @ X8_v24+90]
						object obj12 = (nint)0 + (nint)8;
						bool flag5 = flag2;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v332 @ X10_v38-8]
							obj2 = 0 - obj10;
							// not recovered: Unmanaged memory load: [v332 @ X10_v38-8]
							if (0 == (nint)obj10)
							{
								break;
							}
							obj11--;
							obj2 = obj11 - 1;
							flag = obj2 == null;
							obj10 = obj12 + 16;
							flag2 = (nint)obj11 != 1;
							obj12 = obj10;
							flag5 = flag2;
							if (flag2)
							{
								continue;
							}
							goto IL_0193;
						}
						object obj13 = obj9 + obj12;
						object obj14 = obj13 + 304;
						obj10 = obj12;
						flag2 = flag5;
						goto IL_0850;
					}
				}
				goto IL_05ac;
			}
			obj3 = 0;
		}
		goto IL_0764;
		IL_056c:
		NullReferenceException ex = new NullReferenceException();
		goto IL_057a;
		IL_09fe:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_057a:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0588;
		IL_0a81:
		OutOfMemoryException ex3 = default;
		bool flag6 = ex3 == null;
		object obj15 = !flag6;
		object obj16 = default;
		if (obj15 == null)
		{
			bool flag7 = obj16 == null;
			object obj17 = !flag7;
			OutOfMemoryException ex4 = ex3;
			if (obj17 == null)
			{
				goto IL_0764;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex6 = default;
		NullReferenceException ex5 = ex6;
		goto IL_09fe;
		IL_0a45:
		// not recovered: Unmanaged memory load: [v734 @ X0_v26+8]
		text = (string)0;
		// not recovered: Indirect call: [v734 @ X0_v26] (should have been resolved before IL gen)
		goto IL_0a81;
		IL_06fc:
		// not recovered: Method not found @186D9C8
		object obj18 = 0;
		goto IL_0a45;
		IL_0764:
		return (byte)(obj3 & 1) != 0;
		IL_064a:
		obj3 = 0;
		goto IL_099c;
		IL_0588:
		NullReferenceException ex7 = new NullReferenceException();
		object obj20 = default;
		object obj19 = (object)(&obj20);
		ex3 = null;
		obj16 = 0;
		goto IL_05ac;
		IL_0193:
		// not recovered: Method not found @186D9C8
		obj18 = 0;
		goto IL_0850;
		IL_0850:
		// not recovered: Unmanaged memory load: [v380 @ X0_v41+8]
		text = (string)0;
		// not recovered: Indirect call: [v380 @ X0_v41] (should have been resolved before IL gen)
		object obj21 = default;
		if (obj21 == null)
		{
			goto IL_056c;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj23 = 0;
		object obj24 = obj18;
		object obj25 = obj21;
		object obj32 = default;
		UnityEngine.Object obj38 = default;
		while (true)
		{
			object obj26 = obj25;
			// not recovered: Unmanaged memory load: [v470 @ X8_v32+126]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v470 @ X8_v32+126]
			if ((nint)0 == 0)
			{
				goto IL_02b1;
			}
			// not recovered: Unmanaged memory load: [v470 @ X8_v32+90]
			object obj28 = (nint)0 + (nint)8;
			bool flag8 = flag2;
			object obj10;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v619 @ X10_v33-8]
				obj2 = 0 - obj22;
				// not recovered: Unmanaged memory load: [v619 @ X10_v33-8]
				if (0 == (nint)obj22)
				{
					break;
				}
				obj27--;
				obj2 = obj27 - 1;
				flag = obj2 == null;
				obj10 = obj28 + 16;
				flag2 = (nint)obj27 != 1;
				obj28 = obj10;
				flag8 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_02b1;
			}
			object obj29 = obj26 + obj28;
			object obj30 = obj29 + 304;
			obj18 = obj24;
			obj10 = obj28;
			flag2 = flag8;
			goto IL_08c8;
			IL_08c8:
			// not recovered: Unmanaged memory load: [v669 @ X0_v51+8]
			text = (string)0;
			// not recovered: Indirect call: [v669 @ X0_v51] (should have been resolved before IL gen)
			object obj31 = obj32 & 1;
			bool flag9 = obj31 == null;
			obj19 = (object)(&obj20);
			ex3 = null;
			obj16 = 0;
			if (flag9)
			{
				break;
			}
			if (obj21 == null)
			{
				goto IL_057a;
			}
			object obj33 = obj21;
			// not recovered: Unmanaged memory load: [v726 @ X8_v35+126]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [v726 @ X8_v35+126]
			if ((nint)0 == 0)
			{
				goto IL_03ee;
			}
			// not recovered: Unmanaged memory load: [v726 @ X8_v35+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag10 = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v768 @ X10_v28-8]
				obj2 = 0 - obj23;
				// not recovered: Unmanaged memory load: [v768 @ X10_v28-8]
				if (0 == (nint)obj23)
				{
					break;
				}
				obj34--;
				obj2 = obj34 - 1;
				flag = obj2 == null;
				obj10 = obj35 + 16;
				flag2 = (nint)obj34 != 1;
				obj35 = obj10;
				flag10 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_03ee;
			}
			object obj36 = obj33 + obj35;
			object obj37 = obj36 + 304;
			obj10 = obj35;
			flag2 = flag10;
			goto IL_0963;
			IL_0963:
			// not recovered: Indirect call: [v791 @ X0_v54] (should have been resolved before IL gen)
			bool flag11 = obj38;
			bool flag12 = !flag11;
			string text2 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj38 == null;
				text = null;
				if (flag13)
				{
					goto IL_0588;
				}
				// not recovered: Unmanaged memory load: [v795 @ X0_v56 (UnityEngine.Object)+20]
				text2 = (string)0;
				// not recovered: Unmanaged memory load: [v795 @ X0_v56 (UnityEngine.Object)+20]
				_0024vUpSgj obj39 = _0024BDThnj((string)0);
				if (obj39 != null)
				{
					bool flag14 = (byte)(~(obj39._0024AYlJEB ? 1u : 0u)) != 0;
					object obj40 = !flag14;
					if (obj40 == null)
					{
						obj2 = obj39._0024ERgGZO - 3;
						flag = obj39._0024ERgGZO == Role.Hero;
						obj19 = (object)(&obj20);
						ex3 = null;
						obj16 = 0;
						// not recovered: Unmanaged memory load: [v795 @ X0_v56 (UnityEngine.Object)+20]
						text = (string)0;
						obj3 = obj32;
						if (flag)
						{
							goto IL_099c;
						}
					}
				}
			}
			bool flag15 = obj21 == null;
			object obj41 = !flag15;
			text = text2;
			obj24 = obj18;
			obj25 = obj21;
			if (obj41 != null)
			{
				continue;
			}
			goto IL_056c;
			IL_03ee:
			// not recovered: Method not found @186D9C8
			obj18 = 0;
			goto IL_0963;
			IL_02b1:
			// not recovered: Method not found @186D9C8
			obj18 = 0;
			goto IL_08c8;
		}
		goto IL_064a;
		IL_099c:
		object obj42 = obj19;
		if (obj19 != null)
		{
			object obj43 = obj42;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj44 = 0;
			// not recovered: Unmanaged memory load: [v639 @ X8_v16+126]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v639 @ X8_v16+126]
			if ((nint)0 == 0)
			{
				goto IL_06fc;
			}
			// not recovered: Unmanaged memory load: [v639 @ X8_v16+90]
			object obj46 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v706 @ X10_v12-8]
				if (0 == (nint)obj44)
				{
					break;
				}
				obj45--;
				obj46 += 16;
				if ((nint)obj45 != 1)
				{
					continue;
				}
				goto IL_06fc;
			}
			object obj47 = obj43 + obj46;
			object obj48 = obj47 + 304;
			goto IL_0a45;
		}
		goto IL_0a81;
		IL_05ac:
		NullReferenceException ex8 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj16 = 1;
		}
		else
		{
			bool flag16 = (nint)text != 1;
			ex5 = ex8;
			if (flag16)
			{
				goto IL_09fe;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj49 = default;
			ex3 = (OutOfMemoryException)obj49;
		}
		goto IL_064a;
	}

	[Token(Token = "0x600116C")]
	[Address(RVA = "0x1A260F4", Offset = "0x1A220F4", Length = "0x128")]
	private void _0024FJQHHb(string _1, ref int _2, ref int _3, ref bool _4)
	{
		_0024vUpSgj obj = _0024BDThnj(_1);
		if (obj != null)
		{
			bool flag = (byte)(~(obj._0024AYlJEB ? 1u : 0u)) != 0;
			object obj2 = !flag;
			if (obj2 == null)
			{
				if (obj._0024ERgGZO == Role.Traitor)
				{
					int value = _2.m_value + 1;
					_2.m_value = value;
				}
				else
				{
					int value2 = _3.m_value + 1;
					_3.m_value = value2;
				}
			}
			return;
		}
		// not recovered: Method not found @26BEC84
		object obj3 = default;
		if ((nint)obj3 <= 63)
		{
			uint key = _0024uQCQau(_1);
			// not recovered: Unmanaged memory load: [3CD7A20]
			object obj4 = 0;
			object value3 = new object();
			_ = 257;
			((Dictionary<uint, System.__Canon>)(object)_0024vKxyeH)[key] = (System.__Canon)value3;
			_4.m_value = true;
		}
	}

	[Token(Token = "0x600116D")]
	[Address(RVA = "0x1A265EC", Offset = "0x1A225EC", Length = "0x224")]
	public Traitors()
	{
		// not recovered: Unmanaged memory load: [3CD6FC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7AD8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7AE8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD7AF8]
		object obj5 = 0;
		object obj6 = this + 32;
		obj6 = obj;
		// not recovered: Method not found @1833880
		object obj7 = this + 40;
		obj7 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1D1E0]
		heroMistakes = 0;
		// not recovered: Unmanaged memory load: [A20E10]
		graceTime = 0f;
		// not recovered: Unmanaged memory load: [A1EE90]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FBA0]
		_ = 0;
		_ = 0;
		Dictionary<uint, System.__Canon> dictionary = new Dictionary<uint, System.__Canon>();
		dictionary._002Ector();
		object obj8 = this + 112;
		obj8 = dictionary;
		// not recovered: Method not found @1833880
		List<uint> list = new List<uint>();
		object obj9 = this + 120;
		obj9 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 128;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj12 = this + 136;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		Dictionary<uint, float> dictionary2 = new Dictionary<uint, float>();
		object obj14 = this + 152;
		obj14 = dictionary2;
		// not recovered: Method not found @1833880
		Dictionary<uint, float> dictionary3 = new Dictionary<uint, float>();
		object obj15 = this + 160;
		obj15 = dictionary3;
		// not recovered: Method not found @1833880
		_0024vngHOx = -1f;
		_0024NFskef = -1;
		base._002Ector();
	}
}
