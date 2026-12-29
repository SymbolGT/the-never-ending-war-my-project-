using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001BF")]
public class Loadout : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001C0")]
	public class Kit
	{
		[Token(Token = "0x400131F")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x4001320")]
		[FieldOffset(Offset = "0x18")]
		public string primary;

		[Token(Token = "0x4001321")]
		[FieldOffset(Offset = "0x20")]
		public string about;

		[Token(Token = "0x4001322")]
		[FieldOffset(Offset = "0x28")]
		public int extraGrenades;

		[Token(Token = "0x6000EFC")]
		[Address(RVA = "0x19EA658", Offset = "0x19E6658", Length = "0x8")]
		public Kit()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4001314")]
	private static Loadout _0024TdDkxH;

	[Token(Token = "0x4001315")]
	[FieldOffset(Offset = "0x20")]
	public Kit[] kits;

	[Token(Token = "0x4001316")]
	private const string _0024UdBgjv = "loadout_class";

	[Token(Token = "0x4001317")]
	private const string _0024oFMGRj = "MEDIC";

	[Token(Token = "0x4001318")]
	private const string _0024JyajST = "OFFICER";

	[Token(Token = "0x4001319")]
	[FieldOffset(Offset = "0x28")]
	private int _0024szBRKX;

	[Token(Token = "0x400131A")]
	[FieldOffset(Offset = "0x2C")]
	private int _0024ELExUG;

	[Token(Token = "0x400131B")]
	[FieldOffset(Offset = "0x30")]
	private bool _0024jGVyTQ;

	[Token(Token = "0x400131C")]
	[FieldOffset(Offset = "0x31")]
	private bool _0024GQNllK;

	[Token(Token = "0x400131D")]
	[FieldOffset(Offset = "0x34")]
	private float _0024kLueap;

	[Token(Token = "0x400131E")]
	[FieldOffset(Offset = "0x38")]
	public readonly _0024CvTYQq slots;

	[Token(Token = "0x170001F0")]
	public static Loadout _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x19E9F30", Offset = "0x19E5F30", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Loadout)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000EE5")]
		[Address(RVA = "0x19E9F78", Offset = "0x19E5F78", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001F1")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0x19E9FD0", Offset = "0x19E5FD0", Length = "0x30")]
		get
		{
			bool result = _0024GQNllK;
			if (~(_0024GQNllK ? 1u : 0u) == 0)
			{
				if (slots == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				bool flag = slots._0024ZMneaX;
				result = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
			}
			return result;
		}
	}

	[Token(Token = "0x170001F2")]
	private bool _0024RNniif
	{
		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x19EA09C", Offset = "0x19E609C", Length = "0x8C")]
		get
		{
			int num = (int)(_0024ELExUG & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				Kit[] array = kits;
				if (kits != null)
				{
					bool flag2 = _0024ELExUG < array.Length;
					object obj2 = !flag2;
					if (obj2 != null)
					{
						goto IL_00e1;
					}
					object obj3 = kits + _0024ELExUG;
					// not recovered: Unmanaged memory load: [v115 @ X8_v6+20]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v115 @ X8_v6+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD6FA0]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v75 @ X8_v7+10]
						return (string)0 == (string)obj5;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_00e1;
			}
			return false;
			IL_00e1:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (byte)(int)ex2 != 0;
		}
	}

	[Token(Token = "0x170001F3")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x19EA128", Offset = "0x19E6128", Length = "0x50")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6FA8]
			object obj = 0;
			string text = _0024qpRVuG;
			return text == (string)obj;
		}
	}

	[Token(Token = "0x170001F4")]
	public bool _0024RDPaOs
	{
		[Token(Token = "0x6000EEA")]
		[Address(RVA = "0x19EA1B4", Offset = "0x19E61B4", Length = "0x8C")]
		get
		{
			int num = (int)(_0024ELExUG & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				Kit[] array = kits;
				if (kits != null)
				{
					bool flag2 = _0024ELExUG < array.Length;
					object obj2 = !flag2;
					if (obj2 != null)
					{
						goto IL_00e1;
					}
					object obj3 = kits + _0024ELExUG;
					// not recovered: Unmanaged memory load: [v115 @ X8_v6+20]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v115 @ X8_v6+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD6FA8]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v75 @ X8_v7+10]
						return (string)0 == (string)obj5;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_00e1;
			}
			return false;
			IL_00e1:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (byte)(int)ex2 != 0;
		}
	}

	[Token(Token = "0x170001F5")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000EEB")]
		[Address(RVA = "0x19EA240", Offset = "0x19E6240", Length = "0x50")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6FA0]
			object obj = 0;
			string text = _0024qpRVuG;
			return text == (string)obj;
		}
	}

	[Token(Token = "0x170001F6")]
	public static bool _0024WGppCI
	{
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0x19E2A18", Offset = "0x19DEA18", Length = "0x120")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			object obj9;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v12+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					if (!((Loadout)obj5)._0024RNniif)
					{
						goto IL_00d6;
					}
					object obj6 = obj;
					// not recovered: Unmanaged memory load: [v123 @ X8_v17+98]
					object obj7 = 0;
					object obj8 = obj7;
					if (obj7 != null)
					{
						// not recovered: Unmanaged memory load: [v76 @ X8_v19+38]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v76 @ X8_v19+38]
							if (!((_0024CvTYQq)0)._0024ZMneaX)
							{
								goto IL_00d6;
							}
							bool flag = Traitors._0024RNniif;
							obj9 = (flag ? 1 : 0) ^ 1;
							goto IL_0169;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_00d6;
			IL_0169:
			return (byte)(obj9 & 1) != 0;
			IL_00d6:
			obj9 = 0;
			goto IL_0169;
		}
	}

	[Token(Token = "0x170001F7")]
	public int _0024OrCBuW
	{
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0x19EA290", Offset = "0x19E6290", Length = "0x8")]
		get
		{
			return _0024szBRKX;
		}
	}

	[Token(Token = "0x170001F8")]
	public Kit _0024IVYkWz
	{
		[Token(Token = "0x6000EEE")]
		[Address(RVA = "0x19EA298", Offset = "0x19E6298", Length = "0x34")]
		get
		{
			Kit[] array = kits;
			if (kits != null)
			{
				bool flag = _0024szBRKX < array.Length;
				object obj = !flag;
				if (obj == null)
				{
					object obj2 = kits + _0024szBRKX;
					// not recovered: Unmanaged memory load: [v32 @ X8_v2+20]
					return (Kit)0;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			return (Kit)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x170001F9")]
	public string _0024qpRVuG
	{
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0x19EA178", Offset = "0x19E6178", Length = "0x3C")]
		get
		{
			Kit[] array = kits;
			if (kits != null)
			{
				bool flag = _0024szBRKX < array.Length;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_00b5;
				}
				object obj2 = kits + _0024szBRKX;
				// not recovered: Unmanaged memory load: [v56 @ X8_v4+20]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v56 @ X8_v4+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v39 @ X8_v5+10]
					return (string)0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			goto IL_00b5;
			IL_00b5:
			return (string)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x6000EE7")]
	[Address(RVA = "0x19EA000", Offset = "0x19E6000", Length = "0x9C")]
	public bool _0024elugrl(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			Kit[] array = kits;
			if (kits != null)
			{
				if (array.Length <= _1)
				{
					goto IL_010c;
				}
				object obj2 = kits + _1;
				// not recovered: Unmanaged memory load: [v135 @ X8_v6+20]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v135 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD6FA0]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v82 @ X8_v7+10]
					if (!((string)0 == (string)obj4))
					{
						goto IL_010c;
					}
					if (slots != null)
					{
						return slots._0024TuhcKq;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_010c;
		IL_010c:
		return false;
	}

	[Token(Token = "0x6000EF0")]
	[Address(RVA = "0x19EA2CC", Offset = "0x19E62CC", Length = "0x60")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		_0024TJShAY();
	}

	[Token(Token = "0x6000EF1")]
	[Address(RVA = "0x19EA45C", Offset = "0x19E645C", Length = "0x1F4")]
	private unsafe void _0024kVuhMs(string _1, string _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CD6FD8]
		object obj = 0;
		object obj2 = new object();
		bool flag = obj2 == null;
		string text = _3;
		string text2 = _2;
		int num = 0;
		NullReferenceException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD6FF8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7000]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD6FE0]
			object obj5 = 0;
			object obj6 = obj2 + 16;
			obj6 = _1;
			// not recovered: Method not found @1833880
			ref System.__Canon[] reference = ref *(System.__Canon[]*)(this + 32);
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
			text2 = (string)obj5;
			// not recovered: Method not found @201F37C
			object obj8 = default;
			object obj7 = obj8 & 1;
			if (obj7 != null)
			{
				return;
			}
			System.__Canon[] array = reference;
			bool flag2 = reference == null;
			text = null;
			num = (int)predicate;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD6FE8]
				object obj9 = 0;
				text2 = (string)obj9;
				num = array.Length + 1;
				Array.Resize(ref reference, num);
				System.__Canon[] array2 = reference;
				bool flag3 = reference == null;
				text = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD6FF0]
					object obj10 = 0;
					object obj11 = new object();
					bool flag4 = obj11 == null;
					text = null;
					num = 0;
					if (!flag4)
					{
						object obj12 = obj11 + 16;
						obj12 = obj6;
						// not recovered: Method not found @1833880
						object obj13 = obj11 + 24;
						obj13 = _2;
						// not recovered: Method not found @1833880
						object obj14 = obj11 + 32;
						obj14 = _3;
						// not recovered: Method not found @1833880
						nint num2 = (nint)array2;
						// not recovered: Unmanaged memory load: [v137 @ X8_v10 (Il2CppClass<System.__Canon[]>)+40]
						num = 0;
						// not recovered: Method not found @1833984
						bool flag5 = ex == null;
						text = null;
						if (flag5)
						{
							goto IL_02cd;
						}
						object obj15 = array2.Length - 1;
						bool flag6 = (nint)obj15 < array2.Length;
						object obj16 = !flag6;
						if (obj16 == null)
						{
							object obj17 = (object)reference + obj15;
							object obj18 = obj17 + 32;
							obj18 = obj11;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_02e5;
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_02cd;
		IL_02cd:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		goto IL_02e5;
		IL_02e5:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0x19EA32C", Offset = "0x19E632C", Length = "0x130")]
	private void _0024TJShAY()
	{
		// not recovered: Unmanaged memory load: [3CD6FA8]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CD6FB0]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD6FB8]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD6FA0]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD6FC0]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD6FC8]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CD6FD0]
		object key = 0;
		_0024kVuhMs((string)_, (string)_2, (string)_3);
		_0024kVuhMs((string)_4, (string)_5, (string)_6);
		int num = PlayerPrefs.GetInt((string)key, 0);
		Kit[] array = kits;
		int num2 = array.Length - 1;
		object obj = num - num2;
		bool flag = (nint)obj < 0;
		int num3 = num ^ num2;
		int num4 = num ^ obj;
		int num5 = num3 & num4;
		bool flag2 = num5 < 0;
		bool flag3 = flag == flag2;
		object obj2 = !flag3;
		object obj3 = ~obj2;
		if (obj3 == null)
		{
			num2 = num;
		}
		bool flag4 = num < 0;
		int num6 = num ^ num;
		int num7 = num & num6;
		bool flag5 = num7 < 0;
		bool flag6 = flag4 == flag5;
		object obj4 = !flag6;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			num2 = 0;
		}
		_0024szBRKX = num2;
	}

	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0x19EA660", Offset = "0x19E6660", Length = "0x22C")]
	public static bool _0024hsXKQI()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v95 @ X0_v10+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v11+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 == null)
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v115 @ X0_v18+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v216 @ X8_v19+8]
			bool flag2 = (nint)0 == 0;
			object obj13 = !flag2;
			if (obj13 == null && (bool)(UnityEngine.Object)obj4)
			{
				if (obj4 == null)
				{
					goto IL_0135;
				}
				// not recovered: Unmanaged memory load: [v74 @ X19_v3 (UnityEngine.Object)+E0]
				bool flag3 = (nint)0 == 0;
				object obj14 = !flag3;
				if (obj14 == null)
				{
					// not recovered: Method not found @1963E98
					UnityEngine.Object obj15 = default;
					if ((bool)obj15)
					{
						// not recovered: Unmanaged memory load: [3CD52E0]
						object obj16 = 0;
						object obj17 = obj16;
						// not recovered: Unmanaged memory load: [v245 @ X8_v28+98]
						object obj18 = 0;
						if ((bool)(UnityEngine.Object)obj18)
						{
							object obj19 = obj16;
							// not recovered: Unmanaged memory load: [v256 @ X8_v32+98]
							object obj20 = 0;
							object obj21 = obj20;
							if (obj20 != null)
							{
								// not recovered: Unmanaged memory load: [v231 @ X8_v34+98]
								bool flag4 = (nint)0 == 0;
								return !flag4;
							}
							goto IL_0135;
						}
					}
				}
			}
		}
		return false;
		IL_0135:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EF4")]
	[Address(RVA = "0x19EA88C", Offset = "0x19E688C", Length = "0x84")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7008]
		object obj2 = 0;
		Action _ = new Action(slots, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6000EF5")]
	[Address(RVA = "0x19EA910", Offset = "0x19E6910", Length = "0x98")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7008]
		object obj2 = 0;
		Action _ = new Action(slots, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
		slots._0024ooNcUs();
	}

	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0x19EA9A8", Offset = "0x19E69A8", Length = "0x4BC")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			goto IL_00a6;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v116 @ X0_v94+98]
		object obj5 = 0;
		if (obj5 != null)
		{
			if (!((WarNet)obj5)._0024qpRVuG)
			{
				goto IL_00a6;
			}
			if (slots != null)
			{
				slots._0024PuyfZU(_0024GQNllK);
				return;
			}
		}
		goto IL_069f;
		IL_0509:
		bool flag;
		if (!flag)
		{
			return;
		}
		bool flag2 = _0024TuhcKq;
		bool flag3 = !flag2;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			return;
		}
		object obj7;
		if (obj7 != null)
		{
			if (~(_0024GQNllK ? 1u : 0u) == 0)
			{
				bool flag4 = _0024RNniif;
				bool flag5 = !flag4;
				object obj8 = !flag5;
				if (obj8 == null)
				{
					bool flag6 = _0024yOjqiO;
					bool flag7 = !flag6;
					object obj9 = !flag7;
					if (obj9 != null)
					{
						goto IL_0650;
					}
				}
			}
			if ((int)(_0024ELExUG & 0x80000000L) == 0)
			{
				return;
			}
			bool flag8 = Traitors._0024RNniif;
			bool flag9 = !flag8;
			object obj10 = !flag9;
			if (obj10 != null)
			{
				return;
			}
		}
		goto IL_0650;
		IL_069f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06ad;
		IL_00a6:
		flag = _0024hsXKQI();
		if (flag)
		{
			_0024jGVyTQ = flag;
			bool flag10 = (byte)(~(_0024jGVyTQ ? 1u : 0u)) != 0;
			object obj11 = !flag10;
			if (obj11 == null)
			{
				object obj12;
				if (_0024yOjqiO)
				{
					bool flag11 = Traitors._0024RNniif;
					obj12 = (flag11 ? 1 : 0) ^ 1;
				}
				else
				{
					obj12 = 0;
				}
				object obj13 = obj12 & 1;
				obj7 = 0;
				goto IL_0914;
			}
		}
		else
		{
			_0024jGVyTQ = flag;
		}
		obj7 = 1;
		goto IL_0914;
		IL_06ad:
		throw new IndexOutOfRangeException();
		IL_0792:
		if (!_0024TuhcKq)
		{
			goto IL_0509;
		}
		if (slots != null)
		{
			bool flag12 = slots._0024TuhcKq;
			bool flag13 = !flag12;
			object obj14 = !flag13;
			if (obj14 == null)
			{
				float time = Time.time;
				float num = time - _0024kLueap;
				if (!((double)num > 8.0))
				{
					goto IL_0509;
				}
			}
			_0024GQNllK = false;
			_0024kLueap = -1f;
			if (slots != null)
			{
				slots._0024PuyfZU(_1: false);
				if (_0024yOjqiO)
				{
					int num2 = ~_0024ELExUG;
					int num3 = _0024ELExUG & num2;
					_0024szBRKX = num3;
					// not recovered: Unmanaged memory load: [3CD6578]
					object obj15 = 0;
					object obj16 = obj15;
					// not recovered: Unmanaged memory load: [v561 @ X8_v32+98]
					object obj17 = 0;
					if ((bool)(UnityEngine.Object)obj17)
					{
						if (slots != null)
						{
							object obj18 = obj15;
							// not recovered: Unmanaged memory load: [v586 @ X8_v36+98]
							object obj19 = 0;
							bool flag14 = slots._0024TuhcKq;
							bool flag15 = !flag14;
							// not recovered: Unmanaged memory load: [3CD7010]
							object obj20 = 0;
							Kit[] array = kits;
							object obj21 = !flag15;
							object obj22 = ~obj21;
							if (obj22 != null)
							{
								// not recovered: Unmanaged memory load: [3CD5DF8]
								obj20 = 0;
							}
							if (kits != null)
							{
								bool flag16 = _0024szBRKX < array.Length;
								object obj23 = !flag16;
								if (obj23 != null)
								{
									goto IL_06ad;
								}
								object obj24 = kits + _0024szBRKX;
								// not recovered: Unmanaged memory load: [v595 @ X9_v8+20]
								object obj25 = 0;
								// not recovered: Unmanaged memory load: [v595 @ X9_v8+20]
								if ((nint)0 != 0 && obj19 != null)
								{
									object _ = obj20;
									// not recovered: Unmanaged memory load: [v211 @ X9_v9+10]
									((RoleCard)obj19)._0024KfTBlU((string)_, (string)0, (Color)1.0, 3f);
									goto IL_0509;
								}
							}
						}
						goto IL_069f;
					}
				}
				goto IL_0509;
			}
		}
		goto IL_069f;
		IL_0650:
		_0024mglqKL();
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v543 @ X8_v18+98]
		object obj28 = 0;
		if (!(UnityEngine.Object)obj28 || Traitors._0024RNniif)
		{
			return;
		}
		object obj29 = obj26;
		// not recovered: Unmanaged memory load: [v585 @ X8_v22+98]
		object obj30 = 0;
		if (obj30 != null)
		{
			((GearLocker)obj30)._0024sRzGFs();
			return;
		}
		goto IL_069f;
		IL_0914:
		if (slots == null)
		{
			goto IL_069f;
		}
		slots._0024PuyfZU(_0024GQNllK);
		if (_0024RNniif)
		{
			bool flag17 = _0024WGppCI;
			bool flag18 = !flag17;
			object obj31 = !flag18;
			if (obj31 == null)
			{
				_0024ELExUG = -1;
				// not recovered: Unmanaged memory load: [3CD4C18]
				object obj32 = 0;
				object obj33 = obj32;
				// not recovered: Unmanaged memory load: [v436 @ X8_v47+98]
				object obj34 = 0;
				if ((bool)(UnityEngine.Object)obj34)
				{
					object obj35 = obj32;
					// not recovered: Unmanaged memory load: [v486 @ X8_v51+98]
					object obj36 = 0;
					Helmets helmets = (Helmets)obj36;
					if (obj36 == null)
					{
						goto IL_069f;
					}
					helmets._0024DmAAUQ = -1;
					bool _2 = _0024WGppCI;
					((Helmets)obj36)._0024ZRYxtq(helmets.anchor, -1, _2);
				}
			}
		}
		bool flag19 = _0024TuhcKq;
		bool flag20 = !flag19;
		float num4 = -1f;
		if (!flag20)
		{
			if (!(_0024kLueap < 0f))
			{
				goto IL_0792;
			}
			num4 = Time.time;
		}
		_0024kLueap = num4;
		goto IL_0792;
	}

	[Token(Token = "0x6000EF7")]
	[Address(RVA = "0x19EB054", Offset = "0x19E7054", Length = "0x8")]
	public void _0024XqtKHJ()
	{
		_0024jGVyTQ = false;
	}

	[Token(Token = "0x6000EF8")]
	[Address(RVA = "0x19EB05C", Offset = "0x19E705C", Length = "0x204")]
	public bool _0024rEnTFh(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			Kit[] array = kits;
			if (kits == null)
			{
				goto IL_028c;
			}
			if (array.Length > _1)
			{
				bool flag2 = _0024elugrl(_1);
				bool flag3 = !flag2;
				object obj2 = !flag3;
				if (obj2 == null)
				{
					// not recovered: Unmanaged memory load: [3CD6FD0]
					object key = 0;
					_0024szBRKX = _1;
					PlayerPrefs.SetInt((string)key, _1);
					Saves._0024BwxHZw();
					if (_0024hsXKQI() && Teams._0024UkJxAf())
					{
						bool flag4 = Traitors._0024RNniif;
						bool flag5 = !flag4;
						object obj3 = !flag5;
						if (obj3 == null)
						{
							bool _2 = (_0024GQNllK = _0024yOjqiO);
							if (slots == null)
							{
								goto IL_028c;
							}
							slots._0024PuyfZU(_2);
							if (!_0024TuhcKq)
							{
								if (_0024ELExUG != _0024szBRKX)
								{
									if (_0024WGppCI)
									{
										_0024mglqKL();
									}
									else
									{
										bool flag6 = _0024yOjqiO;
										_0024mglqKL();
										if (!flag6)
										{
											goto IL_027e;
										}
									}
									// not recovered: Unmanaged memory load: [3CD5DC0]
									object obj4 = 0;
									object obj5 = obj4;
									// not recovered: Unmanaged memory load: [v257 @ X9_v5+98]
									object obj6 = 0;
									if ((bool)(UnityEngine.Object)obj6)
									{
										object obj7 = obj4;
										// not recovered: Unmanaged memory load: [v274 @ X8_v26+98]
										object obj8 = 0;
										if (obj8 == null)
										{
											goto IL_028c;
										}
										((GearLocker)obj8)._0024sRzGFs();
									}
								}
								goto IL_027e;
							}
						}
					}
				}
			}
		}
		return false;
		IL_027e:
		return true;
		IL_028c:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EF9")]
	[Address(RVA = "0x19EAE64", Offset = "0x19E6E64", Length = "0x1F0")]
	private void _0024mglqKL()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj3 = 0;
		bool flag = _0024RDPaOs;
		int num = (int)((!Traitors._0024RNniif) ? _0024szBRKX : 4294967295L);
		_0024ELExUG = num;
		bool flag2 = _0024RDPaOs;
		if (flag != flag2)
		{
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v185 @ X8_v26+98]
			object obj6 = 0;
			UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
			if ((bool)(UnityEngine.Object)obj6)
			{
				// not recovered: Unmanaged memory load: [v121 @ X21_v10 (UnityEngine.Object)+58]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v121 @ X21_v10 (UnityEngine.Object)+94]
				((VestArmor)obj6)._0024CbLaza((Transform)num2, 0);
			}
		}
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v225 @ X8_v16+98]
			object obj10 = 0;
			if ((bool)(UnityEngine.Object)obj10 && !Traitors._0024RNniif)
			{
				Kit kit = _0024IVYkWz;
				_0024bAuTMd((GunHands)obj3, 0, kit.primary);
			}
		}
	}

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0x19EB260", Offset = "0x19E7260", Length = "0xB8")]
	private static void _0024bAuTMd(GunHands _1, int _2, string _3)
	{
		bool flag = string.IsNullOrEmpty(_3);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v60 @ X8_v7+98]
			object obj4 = 0;
			int num = ((Armory)obj4)._0024FSEhaq(_3);
			int num2 = (int)(num & 0x80000000L);
			bool flag3 = num2 == 0;
			object obj5 = !flag3;
			if (obj5 == null)
			{
				_1._0024qrMAwO(_2, num);
				return;
			}
		}
		_1._0024HehspS(_2);
	}

	[Token(Token = "0x6000EFB")]
	[Address(RVA = "0x19EB318", Offset = "0x19E7318", Length = "0x468")]
	public Loadout()
	{
		// not recovered: Unmanaged memory load: [3CD7018]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6FF0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = new object();
		bool flag = obj3 == null;
		object obj4 = 0;
		NullReferenceException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD7050]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD7080]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD7040]
			object obj7 = 0;
			object obj8 = obj3 + 16;
			obj8 = obj5;
			// not recovered: Method not found @1833880
			object obj9 = obj3 + 24;
			obj9 = obj6;
			// not recovered: Method not found @1833880
			obj4 = obj7;
			object obj10 = obj3 + 32;
			obj10 = obj7;
			// not recovered: Method not found @1833880
			_ = 1;
			object obj11 = default;
			if (obj11 != null)
			{
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v191 @ X8_v10+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex != null)
				{
					object obj13 = obj11 + 32;
					obj13 = obj3;
					// not recovered: Method not found @1833880
					object obj14 = new object();
					bool flag2 = obj14 == null;
					obj4 = 0;
					if (flag2)
					{
						goto IL_0753;
					}
					// not recovered: Unmanaged memory load: [3CD7060]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [3CD6FB0]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [3CD7078]
					object obj17 = 0;
					object obj18 = obj14 + 16;
					obj18 = obj15;
					// not recovered: Method not found @1833880
					object obj19 = obj14 + 24;
					obj19 = obj16;
					// not recovered: Method not found @1833880
					object obj20 = obj14 + 32;
					obj20 = obj17;
					// not recovered: Method not found @1833880
					_ = 1;
					object obj21 = obj11;
					// not recovered: Unmanaged memory load: [v192 @ X8_v15+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					if (ex != null)
					{
						object obj22 = obj11 + 40;
						obj22 = obj14;
						// not recovered: Method not found @1833880
						object obj23 = new object();
						bool flag3 = obj23 == null;
						obj4 = 0;
						if (flag3)
						{
							goto IL_0753;
						}
						// not recovered: Unmanaged memory load: [3CD7070]
						object obj24 = 0;
						// not recovered: Unmanaged memory load: [3CD6FC0]
						object obj25 = 0;
						// not recovered: Unmanaged memory load: [3CD7048]
						object obj26 = 0;
						object obj27 = obj23 + 16;
						obj27 = obj24;
						// not recovered: Method not found @1833880
						object obj28 = obj23 + 24;
						obj28 = obj25;
						// not recovered: Method not found @1833880
						object obj29 = obj23 + 32;
						obj29 = obj26;
						// not recovered: Method not found @1833880
						_ = 2;
						object obj30 = obj11;
						// not recovered: Unmanaged memory load: [v193 @ X8_v20+40]
						obj4 = 0;
						// not recovered: Method not found @1833984
						if (ex != null)
						{
							// not recovered: Unmanaged memory load: [v49 @ X0_v3+18]
							object obj31 = (nint)0 >= (nint)2;
							// not recovered: Unmanaged memory load: [v49 @ X0_v3+18]
							if ((object)(~obj31 | ((object)(-2) == null)) != null)
							{
								goto IL_0779;
							}
							object obj32 = obj11 + 48;
							obj32 = obj23;
							// not recovered: Method not found @1833880
							object obj33 = new object();
							bool flag4 = obj33 == null;
							obj4 = 0;
							if (flag4)
							{
								goto IL_0753;
							}
							// not recovered: Unmanaged memory load: [3CD7038]
							object obj34 = 0;
							// not recovered: Unmanaged memory load: [3CD7028]
							object obj35 = 0;
							// not recovered: Unmanaged memory load: [3CD7068]
							object obj36 = 0;
							object obj37 = obj33 + 16;
							obj37 = obj34;
							// not recovered: Method not found @1833880
							object obj38 = obj33 + 24;
							obj38 = obj35;
							// not recovered: Method not found @1833880
							object obj39 = obj33 + 32;
							obj39 = obj36;
							// not recovered: Method not found @1833880
							object obj40 = obj11;
							// not recovered: Unmanaged memory load: [v194 @ X8_v24+40]
							obj4 = 0;
							// not recovered: Method not found @1833984
							if (ex != null)
							{
								object obj41 = obj11 + 56;
								obj41 = obj33;
								// not recovered: Method not found @1833880
								object obj42 = new object();
								bool flag5 = obj42 == null;
								obj4 = 0;
								if (flag5)
								{
									goto IL_0753;
								}
								// not recovered: Unmanaged memory load: [3CD7058]
								object obj43 = 0;
								// not recovered: Unmanaged memory load: [3CD7030]
								object obj44 = 0;
								object obj45 = obj42 + 16;
								obj45 = obj43;
								// not recovered: Method not found @1833880
								object obj46 = obj42 + 32;
								obj46 = obj44;
								// not recovered: Method not found @1833880
								object obj47 = obj11;
								// not recovered: Unmanaged memory load: [v195 @ X8_v28+40]
								obj4 = 0;
								// not recovered: Method not found @1833984
								if (ex != null)
								{
									// not recovered: Unmanaged memory load: [v49 @ X0_v3+18]
									object obj48 = (nint)0 >= (nint)4;
									// not recovered: Unmanaged memory load: [v49 @ X0_v3+18]
									if ((object)(~obj48 | ((object)(-4) == null)) == null)
									{
										// not recovered: Unmanaged memory load: [3CD7020]
										object obj49 = 0;
										object obj50 = obj11 + 64;
										obj50 = obj42;
										// not recovered: Method not found @1833880
										object obj51 = this + 32;
										obj51 = obj11;
										// not recovered: Method not found @1833880
										_0024ELExUG = -1;
										_0024kLueap = -1f;
										_0024CvTYQq obj52 = new _0024CvTYQq();
										object obj53 = this + 56;
										obj53 = obj52;
										// not recovered: Method not found @1833880
										base._002Ector();
										return;
									}
									goto IL_0779;
								}
							}
						}
					}
				}
				goto IL_0761;
			}
		}
		goto IL_0753;
		IL_0761:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		goto IL_0779;
		IL_0753:
		ex = new NullReferenceException();
		goto IL_0761;
		IL_0779:
		throw new IndexOutOfRangeException();
	}
}
