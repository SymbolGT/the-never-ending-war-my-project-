using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[Token(Token = "0x20000EE")]
public static class Shield
{
	[Serializable]
	[Token(Token = "0x20000EF")]
	private class Row
	{
		[Token(Token = "0x4000837")]
		[FieldOffset(Offset = "0x10")]
		public string k;

		[Token(Token = "0x4000838")]
		[FieldOffset(Offset = "0x18")]
		public long u;

		[Token(Token = "0x4000839")]
		[FieldOffset(Offset = "0x20")]
		public int r;

		[Token(Token = "0x400083A")]
		[FieldOffset(Offset = "0x28")]
		public long at;

		[Token(Token = "0x400083B")]
		[FieldOffset(Offset = "0x30")]
		public string n;

		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x1AE0CEC", Offset = "0x1ADCCEC", Length = "0x68")]
		public Row()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 16;
			obj2 = obj;
			// not recovered: Method not found @1833880
			object obj3 = this + 48;
			obj3 = obj;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000F0")]
	private class Book
	{
		[Token(Token = "0x400083C")]
		[FieldOffset(Offset = "0x10")]
		public long ver;

		[Token(Token = "0x400083D")]
		[FieldOffset(Offset = "0x18")]
		public List<Row> bans;

		[Token(Token = "0x400083E")]
		[FieldOffset(Offset = "0x20")]
		public List<string> ids;

		[Token(Token = "0x400083F")]
		[FieldOffset(Offset = "0x28")]
		public List<string> marks;

		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x1AE046C", Offset = "0x1ADC46C", Length = "0x100")]
		public Book()
		{
			// not recovered: Unmanaged memory load: [3CDA6A8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj2 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj3 = this + 24;
			obj3 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj4 = this + 32;
			obj4 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj5 = this + 40;
			obj5 = list3;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x400082D")]
	private const string _0024SHimOZ = "sys_guard_v2";

	[Token(Token = "0x400082E")]
	private const string _0024cNJeqE = "sys_guard_mirror";

	[Token(Token = "0x400082F")]
	private const long _0024JpPbYT = 1577836800L;

	[Token(Token = "0x4000830")]
	private const int _0024YMiTls = 160;

	[Token(Token = "0x4000831")]
	private const int _0024PEsZWf = 12;

	[Token(Token = "0x4000832")]
	private const int _0024vflRDu = 8;

	[Token(Token = "0x4000833")]
	private const int _0024eBkjxz = 256;

	[Token(Token = "0x4000834")]
	private const int _0024SeNSSS = 10;

	[Token(Token = "0x4000835")]
	private const int _0024vvoxAN = 80;

	[Token(Token = "0x4000836")]
	private static Book _0024pEBioO;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600068D")]
	[Address(RVA = "0x1AE0078", Offset = "0x1ADC078", Length = "0x54")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CDA690]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600068E")]
	[Address(RVA = "0x1AE00CC", Offset = "0x1ADC0CC", Length = "0x298")]
	private static Book _0024DoUTIy()
	{
		// not recovered: Unmanaged memory load: [3CDA690]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		Book book = (Book)obj3;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CDA6B0]
			object key = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object defaultValue = 0;
			string _ = PlayerPrefs.GetString((string)key, (string)defaultValue);
			Book book2 = _0024VNzcFO(_);
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v8+98]
			object obj6 = 0;
			obj6 = book2;
			object obj7 = obj;
			// not recovered: Method not found @1833880
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v109 @ X8_v11+98]
			object obj9 = 0;
			book = (Book)obj9;
			bool flag2 = obj9 == null;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CDA6B8]
				object _2 = 0;
				string _3 = Saves._0024DQyVbm((string)_2);
				Book book3 = _0024VNzcFO(_3);
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v194 @ X8_v43+98]
				object obj12 = 0;
				obj12 = book3;
				object obj13 = obj;
				// not recovered: Method not found @1833880
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v210 @ X8_v46+98]
				object obj15 = 0;
				book = (Book)obj15;
				bool flag3 = obj15 == null;
				object obj16 = !flag3;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [3CDA698]
					object obj17 = 0;
					Book book4 = new Book();
					object obj18 = obj;
					// not recovered: Unmanaged memory load: [v227 @ X8_v50+98]
					object obj19 = 0;
					obj19 = book4;
					object obj20 = obj;
					// not recovered: Method not found @1833880
					object obj21 = obj;
					// not recovered: Unmanaged memory load: [v232 @ X8_v53+98]
					object obj22 = 0;
					book = (Book)obj22;
					if (obj22 == null)
					{
						goto IL_03e5;
					}
				}
			}
			object obj23 = book + 24;
			bool flag4 = obj23 == null;
			object obj24 = !flag4;
			if (obj24 == null)
			{
				// not recovered: Unmanaged memory load: [3CDA6A8]
				object obj25 = 0;
				List<System.__Canon> list = new List<System.__Canon>();
				obj23 = list;
				// not recovered: Method not found @1833880
				object obj26 = obj;
				// not recovered: Unmanaged memory load: [v212 @ X8_v36+98]
				object obj27 = 0;
				book = (Book)obj27;
				if (obj27 == null)
				{
					goto IL_03e5;
				}
			}
			object obj28 = book + 32;
			bool flag5 = obj28 == null;
			object obj29 = !flag5;
			if (obj29 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj30 = 0;
				List<System.__Canon> list2 = new List<System.__Canon>();
				obj28 = list2;
				// not recovered: Method not found @1833880
				object obj31 = obj;
				// not recovered: Unmanaged memory load: [v223 @ X8_v30+98]
				object obj32 = 0;
				book = (Book)obj32;
				if (obj32 == null)
				{
					goto IL_03e5;
				}
			}
			object obj33 = book + 40;
			bool flag6 = obj33 == null;
			object obj34 = !flag6;
			if (obj34 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj35 = 0;
				List<System.__Canon> list3 = new List<System.__Canon>();
				obj33 = list3;
				// not recovered: Method not found @1833880
				object obj36 = obj;
				// not recovered: Unmanaged memory load: [v226 @ X8_v24+98]
				object obj37 = 0;
				book = (Book)obj37;
			}
		}
		return book;
		IL_03e5:
		return (Book)(object)new NullReferenceException();
	}

	[Token(Token = "0x600068F")]
	[Address(RVA = "0x1AE0364", Offset = "0x1ADC364", Length = "0x108")]
	private static Book _0024VNzcFO(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		Book result = null;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD99F0]
			object obj2 = 0;
			bool flag3 = _1 == (string)obj2;
			bool flag4 = !flag3;
			object obj3 = !flag4;
			result = null;
			if (obj3 == null)
			{
				System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(_1);
				result = (Book)(object)_Canon;
			}
		}
		return result;
	}

	[Token(Token = "0x6000690")]
	[Address(RVA = "0x1AE056C", Offset = "0x1ADC56C", Length = "0x13C")]
	private static void _0024YiDhdj()
	{
		// not recovered: Unmanaged memory load: [3CDA6C8]
		object obj = 0;
		object obj2 = new object();
		Book obj3 = _0024DoUTIy();
		string text = JsonUtility.ToJson(obj3);
		// not recovered: Unmanaged memory load: [3CDA6B0]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CD7FB0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA6D0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDA6B8]
		object _ = 0;
		object obj6 = obj2 + 16;
		obj6 = text;
		// not recovered: Method not found @1833880
		PlayerPrefs.SetString((string)key, (string)obj6);
		Saves._0024BwxHZw();
		Func<System.__Canon> _2 = new Func<System.__Canon>(obj2, (IntPtr)obj5);
		Saves._0024LdrHIc((string)_, (Func<string>)(object)_2);
	}

	[Token(Token = "0x6000691")]
	[Address(RVA = "0x1AE06B0", Offset = "0x1ADC6B0", Length = "0x6C")]
	private static long _0024dbxbvS()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = default;
		return dateTimeOffset.ToUnixTimeSeconds();
	}

	[Token(Token = "0x6000692")]
	[Address(RVA = "0x1AE071C", Offset = "0x1ADC71C", Length = "0x1C")]
	private static long _0024QcSwEz(uint _1)
	{
		object obj = _1 + 1;
		bool flag = obj == null;
		object obj2 = _1 * 60;
		long result = 1577836800 + obj2;
		object obj3 = !flag;
		if (obj3 == null)
		{
			return 0L;
		}
		return result;
	}

	[Token(Token = "0x6000693")]
	[Address(RVA = "0x1AE0738", Offset = "0x1ADC738", Length = "0x4C")]
	private static uint _0024rStOrT(long _1)
	{
		if (_1 != 0)
		{
			object obj = _1 + -57600;
			object obj2 = obj + 59;
			uint num;
			if ((nint)obj2 < 0)
			{
				num = 0u;
			}
			else
			{
				// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
				object obj3 = -8608480567731124087L + obj;
				object obj4 = obj3 >> 5;
				num = (uint)(int)(obj4 + obj3);
				bool flag = (int)num < 4294967294L;
				object obj5 = !flag;
				object obj6 = (int)num - 4294967294L;
				bool flag2 = obj6 == null;
				object obj7 = ~obj5;
				object obj8 = obj7 | flag2;
				if (obj8 == null)
				{
					goto IL_010d;
				}
			}
			return num;
		}
		goto IL_010d;
		IL_010d:
		return 4294967295u;
	}

	[Token(Token = "0x6000694")]
	[Address(RVA = "0x1AE0784", Offset = "0x1ADC784", Length = "0x20")]
	private static bool _0024dalYKP(Row _1, long _2)
	{
		if (_1 != null)
		{
			bool flag = _1.u == 0;
			object obj = !flag;
			object obj2 = ~obj;
			bool flag2;
			bool flag3;
			bool flag4;
			if (obj2 == null)
			{
				object obj3 = _1.u - _2;
				flag2 = (nint)obj3 < 0;
				flag3 = obj3 == null;
				long num = _1.u ^ _2;
				long num2 = _1.u ^ obj3;
				long num3 = num & num2;
				flag4 = num3 < 0;
			}
			else
			{
				flag4 = false;
				flag3 = false;
				flag2 = false;
			}
			bool flag5 = flag2 == flag4;
			object obj4 = !flag5;
			return (byte)((obj4 | flag3) ? 1 : 0) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000695")]
	[Address(RVA = "0x1AE07A4", Offset = "0x1ADC7A4", Length = "0x50")]
	private static string _0024IveVSh(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CD49A0]
		object obj = 0;
		ulong num = default;
		return num.ToString((string)obj);
	}

	[Token(Token = "0x6000696")]
	[Address(RVA = "0x1AE07F4", Offset = "0x1ADC7F4", Length = "0x7C")]
	private static bool _0024VemeJe(string _1, out ulong _2)
	{
		_2.m_value = 0uL;
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (ulong.TryParse(_1, NumberStyles.HexNumber, invariantCulture, out _2))
			{
				bool flag3 = _2.m_value == 0;
				return !flag3;
			}
		}
		return false;
	}

	[Token(Token = "0x6000697")]
	[Address(RVA = "0x1AE0870", Offset = "0x1ADC870", Length = "0x18")]
	private static ulong _0024aeJczw(string _1)
	{
		bool flag = _0024VemeJe(_1, out var _2);
		return _2;
	}

	[Token(Token = "0x6000698")]
	[Address(RVA = "0x1AE0888", Offset = "0x1ADC888", Length = "0x98")]
	private static Row _0024vyFEdR(string _1, long _2)
	{
		Book book = _0024DoUTIy();
		int num = 0;
		List<System.__Canon> bans = (List<System.__Canon>)(object)book.bans;
		System.__Canon result;
		while (true)
		{
			if (num < bans._size)
			{
				result = bans[num];
				// not recovered: Unmanaged memory load: [v70 @ X0_v9 (System.__Canon)+10]
				if (!((string)0 != _1))
				{
					break;
				}
				bans = (List<System.__Canon>)(object)book.bans;
				num++;
				bool flag = book.bans == null;
				object obj = !flag;
				if (obj == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			return null;
		}
		// not recovered: Unmanaged memory load: [v70 @ X0_v9 (System.__Canon)+18]
		object obj2 = -_2;
		bool flag2 = (nint)obj2 < 0;
		bool flag3 = obj2 == null;
		// not recovered: Unmanaged memory load: [v70 @ X0_v9 (System.__Canon)+18]
		long num2 = 0 ^ _2;
		// not recovered: Unmanaged memory load: [v70 @ X0_v9 (System.__Canon)+18]
		object obj3 = 0 ^ obj2;
		long num3 = num2 & obj3;
		bool flag4 = num3 < 0;
		bool flag5 = flag2 == flag4;
		object obj4 = !flag5;
		object obj5 = obj4 | flag3;
		object obj6 = ~obj5;
		bool flag6;
		if (obj6 == null)
		{
			// not recovered: Unmanaged memory load: [v70 @ X0_v9 (System.__Canon)+18]
			flag6 = (nint)0 == 0;
		}
		else
		{
			flag6 = true;
		}
		object obj7 = !flag6;
		object obj8 = ~obj7;
		if (obj8 == null)
		{
			return null;
		}
		return (Row)(object)result;
	}

	[Token(Token = "0x6000699")]
	[Address(RVA = "0x1AE0920", Offset = "0x1ADC920", Length = "0x128")]
	private static void _0024iSfOyv(List<string> _1, string _2, int _3)
	{
		bool flag = string.IsNullOrEmpty(_2);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4DB0]
			object obj2 = 0;
			object obj3 = obj2;
			if (((List<System.__Canon>)(object)_1).Contains((System.__Canon)(object)_2))
			{
				return;
			}
			while (_1._size >= _3)
			{
				((List<System.__Canon>)(object)_1).RemoveAt(0);
				obj3 = 0;
			}
			string[] items = _1._items;
			int version = _1._version + 1;
			_1._version = version;
			if (_1._items != null)
			{
				bool flag3 = _1._size < items.Length;
				object obj4 = !flag3;
				if (obj4 == null)
				{
					int size = _1._size + 1;
					_1._size = size;
					bool flag4 = _1._size < items.Length;
					object obj5 = !flag4;
					if (obj5 == null)
					{
						object obj6 = _1._items + _1._size;
						object obj7 = obj6 + 32;
						obj7 = _2;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_01c8;
				}
				((List<System.__Canon>)(object)_1).AddWithResize((System.__Canon)(object)_2);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01c8;
		IL_01c8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x1AE0A48", Offset = "0x1ADCA48", Length = "0x29C")]
	public static void _0024oStaPm(ulong _1, uint _2, byte _3, string _4)
	{
		// not recovered: Unmanaged memory load: [3CDA6D8]
		object obj = 0;
		object obj2 = new object();
		if (_1 == 0)
		{
			return;
		}
		int num = _3 & 0xFF;
		bool flag = num < 200;
		object obj3 = !flag;
		object obj4 = ~obj3;
		if (obj4 == null && num != 203)
		{
			return;
		}
		Book book = _0024DoUTIy();
		string text = _0024IveVSh(_1);
		if (obj2 != null)
		{
			object obj5 = obj2 + 16;
			obj5 = text;
			// not recovered: Method not found @1833880
			if (book != null)
			{
				// not recovered: Unmanaged memory load: [3CDA628]
				object obj6 = 0;
				object obj7 = default;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CDA6F0]
				obj7 = 0;
				if (book.bans != null)
				{
					int num2 = ((List<System.__Canon>)(object)book.bans).RemoveAll(match);
					// not recovered: Unmanaged memory load: [3CDA6E8]
					object obj8 = 0;
					List<System.__Canon> bans = (List<System.__Canon>)(object)book.bans;
					Row row = new Row();
					if (row != null)
					{
						object obj9 = row + 16;
						obj9 = obj5;
						// not recovered: Method not found @1833880
						object obj10 = _2 + 1;
						bool flag2 = obj10 == null;
						object obj11 = _2 * 60;
						object obj12 = 1577836800 + obj11;
						object obj13 = !flag2;
						if (obj13 == null)
						{
							obj12 = 0;
						}
						uint num3 = _0024asCRaI._0024rBVOZE;
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj14 = 0;
						string text2 = (string)((_4 != null) ? _4 : obj14);
						object obj15 = row + 48;
						obj15 = text2;
						// not recovered: Method not found @1833880
						if (book.bans != null)
						{
							System.__Canon[] items = bans._items;
							int version = bans._version + 1;
							bans._version = version;
							if (bans._items != null)
							{
								bool flag3 = bans._size < items.Length;
								object obj16 = !flag3;
								if (obj16 == null)
								{
									int size = bans._size + 1;
									bans._size = size;
									bool flag4 = bans._size < items.Length;
									object obj17 = !flag4;
									if (obj17 != null)
									{
										goto IL_0415;
									}
									object obj18 = bans._items + bans._size;
									object obj19 = obj18 + 32;
									obj19 = row;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)book.bans).AddWithResize((System.__Canon)(object)row);
								}
								while (true)
								{
									List<System.__Canon> bans2 = (List<System.__Canon>)(object)book.bans;
									if (book.bans == null)
									{
										break;
									}
									if (bans2._size > 160)
									{
										((List<System.__Canon>)(object)book.bans).RemoveAt(0);
										continue;
									}
									_0024YiDhdj();
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0415;
		IL_0415:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x1ADECB0", Offset = "0x1ADACB0", Length = "0x100")]
	public static void _0024yFDdxU(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CDA620]
		object obj = 0;
		object obj2 = new object();
		if (_1 != 0)
		{
			Book book = _0024DoUTIy();
			string text = _0024IveVSh(_1);
			object obj3 = obj2 + 16;
			obj3 = text;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDA628]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDA630]
			object obj5 = 0;
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
			int num = ((List<System.__Canon>)(object)book.bans).RemoveAll(match);
			if (num >= 1)
			{
				_0024YiDhdj();
			}
		}
	}

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x1AE0D5C", Offset = "0x1ADCD5C", Length = "0x70")]
	private static uint _0024PVbepE(byte[] _1, int _2)
	{
		if (_1 != null)
		{
			bool flag = _1.Length < _2;
			object obj = !flag;
			object obj2 = _1.Length - _2;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _2 + 1;
				bool flag3 = (nint)obj5 < _1.Length;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					object obj7 = _2 + 2;
					bool flag4 = (nint)obj7 < _1.Length;
					object obj8 = !flag4;
					if (obj8 == null)
					{
						object obj9 = _2 + 3;
						bool flag5 = (nint)obj9 < _1.Length;
						object obj10 = !flag5;
						if (obj10 == null)
						{
							object obj11 = _1 + _2;
							object obj12 = (object)_1 + obj5;
							object obj13 = _1 + 32;
							// not recovered: Unmanaged memory load: [v124 @ X10_v3+20]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v125 @ X9_v4+20]
							object obj14 = num | 0;
							// not recovered: Unmanaged memory load: [v105 @ X12_v1+v82 @ X8_v3]
							object obj15 = obj14 | 0;
							// not recovered: Unmanaged memory load: [v105 @ X12_v1+v81 @ X11_v3]
							return (uint)(obj15 | 0);
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (uint)(int)ex2;
	}

	[Token(Token = "0x600069D")]
	[Address(RVA = "0x1AE0DCC", Offset = "0x1ADCDCC", Length = "0x368")]
	public static void _0024VLKPej(byte[] _1)
	{
		if (_1 == null || _1.Length < 261)
		{
			return;
		}
		bool flag = _1[4] < 80;
		object obj = !flag;
		object obj2 = _1[4] - 80;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		if (obj4 != null)
		{
			return;
		}
		object obj5 = _1[4] * 10;
		object obj6 = obj5 + 261;
		if ((nint)obj6 != _1.Length)
		{
			return;
		}
		uint num = _0024PVbepE(_1, 0);
		Book book = _0024DoUTIy();
		if (book.ver >= (int)num)
		{
			return;
		}
		int num2 = obj5 + 5;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj7 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		Buffer.BlockCopy(_1, 0, array, 0, num2);
		Array array2 = default;
		Buffer.BlockCopy(_1, num2, array2, 0, 256);
		if (!_0024bBlagq._0024bgDiNE((byte[])array, (byte[])array2))
		{
			return;
		}
		book.ver = (int)num;
		// not recovered: Method not found @15D4FB4
		long num3 = _0024dbxbvS();
		if (_1[4] != 0)
		{
			object obj8 = _1 + 37;
			object obj9 = 5;
			object obj10 = 4294967291L;
			object obj11 = 0;
			object obj12 = 0;
			Array array3 = array;
			object obj45;
			do
			{
				object obj13 = _1.Length;
				bool flag3 = (nint)obj9 < _1.Length;
				object obj14 = !flag3;
				object obj15 = obj9 - _1.Length;
				bool flag4 = obj15 == null;
				object obj16 = !flag4;
				object obj17 = obj14 & obj16;
				object obj18 = ~obj17;
				if (obj18 == null)
				{
					obj13 = obj9;
				}
				object obj19 = obj13 + obj10;
				ulong num4 = 0uL;
				object obj20 = 0;
				while (true)
				{
					bool flag5 = (nint)obj19 < 4;
					object obj21 = !flag5;
					object obj22 = obj19 - 4;
					bool flag6 = obj22 == null;
					object obj23 = ~obj21;
					object obj24 = obj23 | flag6;
					if (obj24 == null)
					{
						obj20++;
						// not recovered: Unmanaged memory load: [v289 @ X27_v6+v478 @ X8_v14]
						num4 = 0 | num4;
						if ((nint)obj20 != 5)
						{
							continue;
						}
						if (num4 == 0)
						{
							break;
						}
						int _2 = obj9 + 5;
						uint num5 = _0024PVbepE(_1, _2);
						object obj25 = obj9 + 9;
						bool flag7 = (nint)obj25 < _1.Length;
						object obj26 = !flag7;
						if (obj26 == null)
						{
							object obj27 = (object)_1 + obj25;
							// not recovered: Unmanaged memory load: [v559 @ X8_v19+20]
							array3 = (Array)0;
							// not recovered: Unmanaged memory load: [v559 @ X8_v19+20]
							bool flag8 = (nint)0 < (nint)200;
							object obj28 = !flag8;
							object obj29 = ~obj28;
							if (obj29 == null)
							{
								// not recovered: Unmanaged memory load: [v559 @ X8_v19+20]
								if ((nint)0 != 203)
								{
									break;
								}
							}
							// not recovered: Unmanaged memory load: [3CDA6E8]
							object obj30 = 0;
							Row row = new Row();
							string text = _0024IveVSh(num4);
							object obj31 = row + 16;
							obj31 = text;
							// not recovered: Method not found @1833880
							object obj32 = num5 + 1;
							bool flag9 = obj32 == null;
							object obj33 = num5 * 60;
							object obj34 = 1577836800 + obj33;
							object obj35 = !flag9;
							if (obj35 == null)
							{
								obj34 = 0;
							}
							bool flag10 = obj11 == null;
							object obj36 = !flag10;
							if (obj36 == null)
							{
								obj11 = 1;
							}
							uint num6 = _0024asCRaI._0024rBVOZE;
							// not recovered: Unmanaged memory load: [v575 @ X0_v29 (Shield+Row)+18]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v575 @ X0_v29 (Shield+Row)+18]
								if (0 <= num3)
								{
									break;
								}
							}
							List<System.__Canon> bans = (List<System.__Canon>)(object)book.bans;
							System.__Canon[] items = bans._items;
							// not recovered: Unmanaged memory load: [3CDA6E0]
							object obj37 = 0;
							int version = bans._version + 1;
							object obj38 = obj37;
							bans._version = version;
							bool flag11 = bans._size < items.Length;
							object obj39 = !flag11;
							if (obj39 != null)
							{
								// not recovered: Unmanaged memory load: [v306 @ X9_v19+38]
								object obj40 = 0;
								// not recovered: Unmanaged memory load: [v558 @ X8_v28+58]
								obj12 = 0;
								bans.AddWithResize((System.__Canon)(object)row);
								break;
							}
							int size = bans._size + 1;
							bans._size = size;
							bool flag12 = bans._size < items.Length;
							object obj41 = !flag12;
							if (obj41 == null)
							{
								object obj42 = items + bans._size;
								object obj43 = obj42 + 32;
								obj43 = row;
								// not recovered: Method not found @1833880
								break;
							}
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				obj9 += 10;
				obj10 -= 10;
				obj8 += 10;
				bool flag13 = (nint)obj9 < num2;
				object obj44 = !flag13;
				obj45 = ~obj44;
			}
			while (obj45 != null);
		}
		_0024YiDhdj();
	}

	[Token(Token = "0x600069E")]
	[Address(RVA = "0x1AE1134", Offset = "0x1ADD134", Length = "0x250")]
	private static void _0024UPFJUS()
	{
		// not recovered: Unmanaged memory load: [3CDA6F8]
		object obj = 0;
		object obj2 = new object();
		Book book = _0024DoUTIy();
		List<Row> bans = book.bans;
		long num = _0024dbxbvS();
		// not recovered: Unmanaged memory load: [3CDA628]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA700]
		object obj4 = 0;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
		int num2 = ((List<System.__Canon>)(object)book.bans).RemoveAll(match);
		List<Row> bans2 = book.bans;
		object obj5 = bans2._size - bans._size;
		bool flag = obj5 == null;
		object obj6 = !flag;
		string text = SessionRules._0024ticQTo();
		bool flag2 = string.IsNullOrEmpty(text);
		bool flag3 = !flag2;
		object obj7 = !flag3;
		object obj8 = obj6;
		if (obj7 == null)
		{
			ulong _ = _0024CCyOOM._0024qMpZIU(text);
			string text2 = _0024IveVSh(_);
			bool flag4 = ((List<System.__Canon>)(object)book.ids).Contains((System.__Canon)(object)text2);
			bool flag5 = !flag4;
			object obj9 = !flag5;
			obj8 = obj6;
			if (obj9 == null)
			{
				_0024iSfOyv(book.ids, text2, 12);
				obj8 = 1;
			}
		}
		ulong num3 = _0024uJNaVh._0024yOjqiO;
		if (num3 != 0)
		{
			string text3 = _0024IveVSh(num3);
			bool flag6 = ((List<System.__Canon>)(object)book.marks).Contains((System.__Canon)(object)text3);
			bool flag7 = !flag6;
			object obj10 = !flag7;
			if (obj10 == null)
			{
				_0024iSfOyv(book.marks, text3, 8);
				obj8 = 1;
			}
		}
		ulong num4 = _0024uJNaVh._0024rBVOZE;
		bool flag8 = num4 == 0;
		bool flag9 = (byte)num4 != 0;
		if (!flag8)
		{
			flag9 = _0024uJNaVh._0024TDCwLj(num4);
			bool flag10 = !flag9;
			object obj11 = !flag10;
			if (obj11 == null)
			{
				string text4 = _0024IveVSh(num4);
				if (!((List<System.__Canon>)(object)book.marks).Contains((System.__Canon)(object)text4))
				{
					_0024iSfOyv(book.marks, text4, 8);
					goto IL_0304;
				}
			}
		}
		bool flag11 = obj8 == null;
		object obj12 = !flag11;
		if (obj12 == null)
		{
			return;
		}
		goto IL_0304;
		IL_0304:
		_0024YiDhdj();
	}

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x1AE138C", Offset = "0x1ADD38C", Length = "0x2C0")]
	private static List<ulong> _0024RAZKps()
	{
		// not recovered: Unmanaged memory load: [3CDA330]
		object obj = 0;
		Book book = _0024DoUTIy();
		List<ulong> list = new List<ulong>();
		string _ = SessionRules._0024ticQTo();
		ulong num = _0024CCyOOM._0024qMpZIU(_);
		if (num != 0)
		{
			// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+10]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+1C]
			object obj3 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v136 @ X8_v21+18]
			bool flag = num2 < 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj5 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v136 @ X8_v21+18]
				bool flag2 = num3 < 0;
				object obj6 = !flag2;
				if (obj6 != null)
				{
					goto IL_04fd;
				}
				// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj7 = obj2 + 0;
			}
			else
			{
				list.AddWithResize(num);
			}
		}
		List<System.__Canon> ids = (List<System.__Canon>)(object)book.ids;
		int num4 = 0;
		while (true)
		{
			if (num4 < ids._size)
			{
				System.__Canon _2 = ids[num4];
				if (_0024VemeJe((string)(object)_2, out var _3))
				{
					bool flag3 = list.Contains(_3);
					bool flag4 = !flag3;
					object obj8 = !flag4;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+10]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+1C]
						object obj10 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v245 @ X8_v18+18]
						bool flag5 = num5 < 0;
						object obj11 = !flag5;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
							object obj12 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
							nint num6 = 0;
							// not recovered: Unmanaged memory load: [v245 @ X8_v18+18]
							bool flag6 = num6 < 0;
							object obj13 = !flag6;
							if (obj13 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
							object obj14 = obj9 + 0;
						}
						else
						{
							list.AddWithResize(_3);
						}
					}
				}
				ids = (List<System.__Canon>)(object)book.ids;
				num4++;
				bool flag7 = book.ids == null;
				object obj15 = !flag7;
				if (obj15 != null)
				{
					continue;
				}
				goto IL_04ed;
			}
			List<System.__Canon> marks = (List<System.__Canon>)(object)book.marks;
			int num7 = 0;
			while (true)
			{
				if (num7 < marks._size)
				{
					System.__Canon _4 = marks[num7];
					if (_0024VemeJe((string)(object)_4, out var _5))
					{
						bool flag8 = list.Contains(_5);
						bool flag9 = !flag8;
						object obj16 = !flag9;
						if (obj16 == null)
						{
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+10]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+1C]
							object obj18 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
							nint num8 = 0;
							// not recovered: Unmanaged memory load: [v248 @ X8_v14+18]
							bool flag10 = num8 < 0;
							object obj19 = !flag10;
							if (obj19 == null)
							{
								// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
								object obj20 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
								nint num9 = 0;
								// not recovered: Unmanaged memory load: [v248 @ X8_v14+18]
								bool flag11 = num9 < 0;
								object obj21 = !flag11;
								if (obj21 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v55 @ X0_v4 (System.Collections.Generic.List`1<System.UInt64>)+18]
								object obj22 = obj17 + 0;
							}
							else
							{
								list.AddWithResize(_5);
							}
						}
					}
					marks = (List<System.__Canon>)(object)book.marks;
					num7++;
					bool flag12 = book.marks == null;
					object obj23 = !flag12;
					if (obj23 != null)
					{
						continue;
					}
					goto IL_04ed;
				}
				return list;
			}
			break;
			IL_04ed:
			throw new NullReferenceException();
		}
		goto IL_04fd;
		IL_04fd:
		return (List<ulong>)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x1AE164C", Offset = "0x1ADD64C", Length = "0x94")]
	private static bool _0024wXBdOD(_0024asCRaI._0024ByQdil _1, Badge _2)
	{
		if (_1 != null)
		{
			bool result = _1._0024fJWuJk;
			if (~(_1._0024fJWuJk ? 1u : 0u) == 0)
			{
				if (_0024bBlagq._0024pBMqOa(_2))
				{
					bool flag = _0024bBlagq._0024KLHpAo(_1._0024gDksDU, _2);
					result = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x1AE16E0", Offset = "0x1ADD6E0", Length = "0x17C")]
	private static _0024asCRaI._0024ByQdil _0024ZgSFJz(Row _1)
	{
		if (_1 != null)
		{
			bool flag = _0024VemeJe(_1.k, out var _);
			return null;
		}
		return (_0024asCRaI._0024ByQdil)(object)new NullReferenceException();
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x1AE185C", Offset = "0x1ADD85C", Length = "0xFC")]
	private static ulong _0024phJMeV(ulong _1, ulong _2)
	{
		bool flag = _1 == 0;
		ulong result = 0uL;
		if (!flag)
		{
			bool flag2 = _2 == 0;
			result = 0uL;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD49A0]
				object obj = 0;
				ulong num = default;
				string text = num.ToString((string)obj);
				ulong num2 = default;
				string text2 = num2.ToString((string)obj);
				// not recovered: Unmanaged memory load: [3CDA710]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD5F98]
				object obj3 = 0;
				string _3 = (string)obj2 + text + (string)obj3 + text2;
				result = _0024CCyOOM._0024qMpZIU(_3);
			}
		}
		return result;
	}

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x1AE1958", Offset = "0x1ADD958", Length = "0xD8")]
	private static _0024asCRaI._0024ByQdil _0024NnCjqv(ulong _1, long _2, Badge _3)
	{
		_0024asCRaI._0024ByQdil result;
		if (_1 != 0)
		{
			string _4 = _0024IveVSh(_1);
			Row row = _0024vyFEdR(_4, _2);
			if (row != null)
			{
				_0024asCRaI._0024ByQdil obj = _0024ZgSFJz(row);
				if (obj != null)
				{
					bool flag = obj._0024VaSDRw < 199;
					object obj2 = !flag;
					object obj3 = obj._0024VaSDRw - 199;
					bool flag2 = obj3 == null;
					object obj4 = !flag2;
					object obj5 = obj2 & obj4;
					if (obj5 == null)
					{
						bool flag3 = _0024wXBdOD(obj, _3);
						bool flag4 = !flag3;
						result = obj;
						if (flag4)
						{
							goto IL_01ff;
						}
					}
				}
			}
			_0024asCRaI._0024ByQdil obj6 = _0024asCRaI._0024ZjkLSd(_1);
			if (obj6 != null)
			{
				bool flag5 = obj6._0024VaSDRw < 199;
				object obj7 = !flag5;
				object obj8 = obj6._0024VaSDRw - 199;
				bool flag6 = obj8 == null;
				object obj9 = !flag6;
				object obj10 = obj7 & obj9;
				if (obj10 == null)
				{
					bool flag7 = _0024wXBdOD(obj6, _3);
					bool flag8 = !flag7;
					result = obj6;
					if (flag8)
					{
						goto IL_01ff;
					}
				}
			}
		}
		result = null;
		goto IL_01ff;
		IL_01ff:
		return result;
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x1AE1A30", Offset = "0x1ADDA30", Length = "0xBC")]
	private static bool _0024JAtQKN(ulong _1, ulong _2, long _3)
	{
		ulong num = _0024phJMeV(_1, _2);
		bool flag = num == 0;
		bool result = (byte)num != 0;
		if (!flag)
		{
			string _4 = _0024IveVSh(num);
			Row row = _0024vyFEdR(_4, _3);
			if (row != null)
			{
				_0024asCRaI._0024ByQdil obj = _0024ZgSFJz(row);
				if (obj != null && obj._0024VaSDRw == 203)
				{
					result = true;
					goto IL_013e;
				}
			}
			_0024asCRaI._0024ByQdil obj2 = _0024asCRaI._0024ZjkLSd(num);
			bool flag2 = obj2 == null;
			result = (byte)(int)obj2 != 0;
			if (!flag2)
			{
				object obj3 = obj2._0024VaSDRw - 203;
				bool flag3 = obj3 == null;
				result = flag3;
			}
		}
		goto IL_013e;
		IL_013e:
		return result;
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x1AE1AEC", Offset = "0x1ADDAEC", Length = "0xD8")]
	private static _0024asCRaI._0024ByQdil _0024QnzHWa(ulong _1, ulong _2, long _3, Badge _4)
	{
		ulong num = _0024phJMeV(_1, _2);
		_0024asCRaI._0024ByQdil result;
		if (num != 0)
		{
			string _5 = _0024IveVSh(num);
			Row row = _0024vyFEdR(_5, _3);
			if (row != null)
			{
				_0024asCRaI._0024ByQdil obj = _0024ZgSFJz(row);
				if (obj != null)
				{
					bool flag = _0024wXBdOD(obj, _4);
					bool flag2 = !flag;
					result = obj;
					if (flag2)
					{
						goto IL_0167;
					}
				}
			}
			_0024asCRaI._0024ByQdil obj2 = _0024asCRaI._0024ZjkLSd(num);
			if (obj2 != null && obj2._0024VaSDRw == 203)
			{
				bool flag3 = _0024wXBdOD(obj2, _4);
				bool flag4 = !flag3;
				result = obj2;
				if (flag4)
				{
					goto IL_0167;
				}
			}
		}
		result = null;
		goto IL_0167;
		IL_0167:
		return result;
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x1AD30D8", Offset = "0x1ACF0D8", Length = "0x654")]
	public unsafe static bool _0024mjODaw(out _0024asCRaI._0024ByQdil _1)
	{
		ref _0024asCRaI._0024ByQdil reference = ref *(_0024asCRaI._0024ByQdil*)null;
		// not recovered: Method not found @1833880
		Badge badge = _0024bBlagq._0024ZMneaX;
		if (badge == Badge.Owner)
		{
			goto IL_002e;
		}
		_0024UPFJUS();
		Book book = _0024DoUTIy();
		long num = _0024dbxbvS();
		Badge badge2 = _0024bBlagq._0024ZMneaX;
		List<ulong> list = _0024RAZKps();
		bool flag = list == null;
		Book book2 = book;
		ulong num2 = 66646016uL;
		if (flag)
		{
			goto IL_06fe;
		}
		// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
		_0024asCRaI._0024ByQdil obj3;
		long num6 = default;
		bool flag4 = default;
		long num8;
		_0024asCRaI._0024ByQdil obj8;
		if ((nint)0 >= (nint)1)
		{
			int num3 = 0;
			int num4 = 0;
			_0024asCRaI._0024ByQdil obj;
			while (true)
			{
				ulong _2 = list[num4];
				string _3 = _0024IveVSh(_2);
				Row row = _0024vyFEdR(_3, num);
				if (row != null)
				{
					obj = _0024ZgSFJz(row);
					if (obj != null)
					{
						bool flag2 = _0024wXBdOD(obj, badge2);
						bool flag3 = !flag2;
						flag4 = (byte)(int)obj != 0;
						if (flag3)
						{
							break;
						}
					}
				}
				bool flag5 = num3 == 0;
				object obj2 = !flag5;
				if (obj2 == null)
				{
					num3 = 1;
				}
				obj3 = _0024asCRaI._0024ZjkLSd(_2);
				if (obj3 != null)
				{
					bool flag6 = obj3._0024VaSDRw < 199;
					object obj4 = !flag6;
					object obj5 = obj3._0024VaSDRw - 199;
					bool flag7 = obj5 == null;
					object obj6 = !flag7;
					object obj7 = obj4 & obj6;
					if (obj7 == null && !_0024wXBdOD(obj3, badge2))
					{
						goto IL_0c51;
					}
				}
				num4++;
				int num5 = num4;
				// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
				bool flag8 = (nint)num5 < (nint)0;
				num6 = 0L;
				int num7 = num3;
				if (flag8)
				{
					continue;
				}
				goto IL_026f;
			}
			reference = ref *(_0024asCRaI._0024ByQdil*)obj;
			num8 = 0L;
			obj8 = obj;
			goto IL_0f30;
		}
		goto IL_026f;
		IL_071c:
		// not recovered: Unmanaged memory load: [v425 @ X23_v5 (System.Collections.Generic.List`1<System.UInt64>)+18]
		List<ulong> list2 = default;
		HashSet<ulong> hashSet;
		HashSet<ulong> hashSet2 = default;
		Badge badge3;
		object obj9 = default;
		if ((nint)0 >= (nint)1)
		{
			book2 = null;
			while (true)
			{
				ulong item = list2[(int)book2];
				bool flag9 = hashSet == null;
				num6 = 0L;
				hashSet2 = hashSet;
				if (flag9)
				{
					break;
				}
				badge3 = (Badge)obj9;
				bool flag10 = hashSet.Add(item);
				book2 = (Book)(book2 + 1);
				Book book3 = book2;
				// not recovered: Unmanaged memory load: [v425 @ X23_v5 (System.Collections.Generic.List`1<System.UInt64>)+18]
				if ((nint)book3 < 0)
				{
					continue;
				}
				goto IL_07dd;
			}
		}
		else
		{
			bool flag11 = hashSet == null;
			num6 = (long)badge3;
			hashSet2 = hashSet;
			if (!flag11)
			{
				goto IL_07dd;
			}
		}
		goto IL_06fe;
		IL_07dd:
		HashSet<ulong>.Enumerator enumerator = hashSet.GetEnumerator();
		HashSet<ulong>.Enumerator enumerator2 = default;
		Book book4 = default;
		ulong _4 = default;
		object obj18;
		object obj22 = default;
		object obj24;
		object obj25 = default;
		bool result;
		bool result2 = default;
		while (true)
		{
			bool flag12 = enumerator2.MoveNext();
			bool flag16;
			if (flag12)
			{
				_0024asCRaI._0024ByQdil obj10 = _0024NnCjqv((ulong)(long)book4, num, badge2);
				bool flag13 = obj10 == null;
				badge3 = badge2;
				if (flag13)
				{
					continue;
				}
				// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+1C]
				bool flag14 = (nint)0 < (nint)199;
				object obj11 = !flag14;
				// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+1C]
				object obj12 = -199;
				bool flag15 = obj12 == null;
				object obj13 = !flag15;
				object obj14 = obj11 & obj13;
				badge3 = badge2;
				if (obj14 != null)
				{
					continue;
				}
				if (num2 != 0)
				{
					flag16 = _0024JAtQKN(num2, (ulong)(long)book4, num);
					object obj15 = flag16 | flag4;
					object obj16 = obj15 & 1;
					if (obj16 != null)
					{
						badge3 = (Badge)num;
						goto IL_0968;
					}
				}
				else
				{
					bool flag17 = !flag4;
					object obj17 = !flag17;
					badge3 = badge2;
					if (obj17 != null)
					{
						continue;
					}
				}
				flag16 = _0024JAtQKN(_4, (ulong)(long)book4, num);
				badge3 = (Badge)num;
				goto IL_0968;
			}
			obj18 = 25;
			goto IL_0fe9;
			IL_0c7e:
			NullReferenceException ex = new NullReferenceException();
			object obj20;
			object obj21;
			object obj19;
			NullReferenceException ex2;
			if ((nint)obj19 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj20 = 1;
				obj18 = obj21;
			}
			else
			{
				bool flag18 = (nint)obj19 != 1;
				ex2 = ex;
				if (flag18)
				{
					goto IL_102b;
				}
				// not recovered: Method not found @3AE3D70
				obj18 = obj22;
				// not recovered: Method not found @3AE3D80
				obj21 = obj22;
			}
			// not recovered: Method not found @2771C34
			bool flag19 = obj18 == null;
			object obj23 = !flag19;
			object obj26;
			if (obj23 == null)
			{
				obj19 = 0;
				obj24 = obj25;
				result = false;
				obj26 = (object)(&enumerator2);
				goto IL_0a76;
			}
			OutOfMemoryException ex3 = new OutOfMemoryException();
			obj19 = 0;
			ex2 = (NullReferenceException)(object)ex3;
			goto IL_102b;
			IL_0968:
			if (!flag16)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [3CD7E18]
			object obj27 = 0;
			_0024asCRaI._0024ByQdil obj28 = new _0024asCRaI._0024ByQdil();
			bool flag20 = obj28 == null;
			obj20 = 0;
			obj21 = 0;
			obj19 = 0;
			if (flag20)
			{
				goto IL_0c7e;
			}
			obj28._0024hIHmVm = (ulong)(long)book4;
			obj28._0024VaSDRw = 203;
			// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+18]
			obj28._0024WpOthn = 0u;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj29 = 0;
			// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+20]
			object obj30;
			if ((nint)0 == 0)
			{
				obj30 = obj29;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+20]
				obj30 = 0;
			}
			object obj31 = obj28 + 32;
			obj31 = obj30;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+28]
			obj28._0024fJWuJk = false;
			obj28._0024fLLWRq = (ulong)(long)book4;
			// not recovered: Unmanaged memory load: [v674 @ X0_v57 ($asCRaI+$ByQdil)+2C]
			obj28._0024gDksDU = Badge.None;
			reference = ref *(_0024asCRaI._0024ByQdil*)obj28;
			// not recovered: Method not found @1833880
			obj18 = 24;
			goto IL_0fe9;
			IL_0fe9:
			// not recovered: Method not found @2771C34
			obj20 = 0;
			obj21 = 0;
			obj19 = 0;
			obj24 = obj25;
			result = flag12;
			obj26 = (object)(&enumerator2);
			goto IL_0a76;
			IL_102b:
			// not recovered: Method not found @15D4FDC
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return result2;
			IL_0a76:
			bool flag21 = obj20 == null;
			object obj32 = !flag21;
			if (obj32 == null)
			{
				break;
			}
			// not recovered: Method not found @186C100
			goto IL_0c7e;
		}
		if ((nint)obj18 != 25)
		{
			bool flag22 = obj18 == null;
			object obj33 = !flag22;
			if (obj33 != null)
			{
				goto IL_0dc6;
			}
		}
		if (num2 != 0)
		{
			if ((nint)obj24 <= 0)
			{
			}
			_0024asCRaI._0024ByQdil obj34 = _0024asCRaI._0024ZjkLSd(num2);
			if (obj34 != null && obj34._0024VaSDRw == 203)
			{
				uint num9 = _0024asCRaI._0024rBVOZE;
				bool flag23 = (int)obj34._0024WpOthn < (int)num9;
				object obj35 = !flag23;
				object obj36 = obj34._0024WpOthn - num9;
				bool flag24 = obj36 == null;
				object obj37 = ~obj35;
				object obj38 = obj37 | flag24;
				if (obj38 == null)
				{
					bool flag25 = _0024wXBdOD(obj34, badge2);
					bool flag26 = !flag25;
					object obj39 = !flag26;
					if (obj39 == null)
					{
						reference = ref *(_0024asCRaI._0024ByQdil*)obj34;
						num8 = (long)badge3;
						obj8 = obj34;
						goto IL_0f30;
					}
				}
			}
		}
		goto IL_002e;
		IL_06fe:
		NullReferenceException ex4 = new NullReferenceException();
		badge3 = (Badge)num6;
		hashSet = hashSet2;
		goto IL_071c;
		IL_0c51:
		reference = ref *(_0024asCRaI._0024ByQdil*)obj3;
		num8 = 0L;
		obj8 = obj3;
		goto IL_0f30;
		IL_0f30:
		// not recovered: Method not found @1833880
		result = true;
		goto IL_0dc6;
		IL_002e:
		result = false;
		goto IL_0dc6;
		IL_040d:
		// not recovered: Unmanaged memory load: [3CD7F80]
		object obj40 = 0;
		HashSet<ulong> hashSet3 = new HashSet<ulong>();
		_0024fEzwKg._0024cLVDJx(hashSet3);
		bool flag27 = book == null;
		// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
		obj25 = 0;
		ulong num10;
		_4 = num10;
		hashSet2 = hashSet3;
		// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
		obj9 = 0;
		book2 = book;
		list2 = list;
		ulong num11;
		num2 = num11;
		if (!flag27)
		{
			List<System.__Canon> bans = (List<System.__Canon>)(object)book.bans;
			bool flag28 = book.bans == null;
			// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
			obj25 = 0;
			_4 = num10;
			hashSet2 = hashSet3;
			// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
			obj9 = 0;
			book2 = book;
			list2 = list;
			num2 = num11;
			if (!flag28)
			{
				// not recovered: Unmanaged memory load: [3CD7E98]
				obj9 = 0;
				long num12 = num6;
				int num13 = 0;
				while (true)
				{
					bool flag29 = num13 >= bans._size;
					// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
					obj25 = 0;
					badge3 = (Badge)num12;
					_4 = num10;
					int num7 = num13;
					hashSet = hashSet3;
					book2 = book;
					list2 = list;
					num2 = num11;
					if (flag29)
					{
						break;
					}
					System.__Canon _Canon = bans[num13];
					bool flag30 = _Canon == null;
					// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
					obj25 = 0;
					num6 = 0L;
					_4 = num10;
					num7 = num13;
					hashSet2 = hashSet3;
					book2 = book;
					list2 = list;
					num2 = num11;
					if (!flag30)
					{
						// not recovered: Unmanaged memory load: [v475 @ X0_v94 (System.__Canon)+10]
						bool flag31 = _0024VemeJe((string)0, out var _5);
						bool flag32 = hashSet3 == null;
						_5 = 0uL;
						// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
						obj25 = 0;
						num6 = 0L;
						_4 = num10;
						num7 = num13;
						hashSet2 = hashSet3;
						book2 = book;
						list2 = list;
						num2 = num11;
						if (!flag32)
						{
							num6 = (long)obj9;
							bool flag33 = hashSet3.Add(0uL);
							bans = (List<System.__Canon>)(object)book.bans;
							num7 = num13 + 1;
							bool flag34 = book.bans == null;
							object obj41 = !flag34;
							_5 = 0uL;
							// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
							obj25 = 0;
							_4 = num10;
							hashSet2 = hashSet3;
							book2 = book;
							list2 = list;
							num2 = num11;
							_5 = 0uL;
							num12 = (long)obj9;
							num13 = num7;
							if (obj41 != null)
							{
								continue;
							}
						}
					}
					goto IL_06fe;
				}
				goto IL_071c;
			}
		}
		goto IL_06fe;
		IL_0dc6:
		return result;
		IL_026f:
		num11 = _0024uJNaVh._0024yOjqiO;
		num10 = _0024uJNaVh._0024rBVOZE;
		if (num10 != 0)
		{
			bool flag35 = _0024uJNaVh._0024TDCwLj(num10);
			flag4 = flag35;
		}
		else
		{
			flag4 = true;
		}
		// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_040d;
		}
		Badge badge5 = default;
		Badge badge4 = badge5;
		int num14 = 0;
		_0024asCRaI._0024ByQdil obj42;
		while (true)
		{
			ulong num15 = list[num14];
			bool flag36 = num11 == 0;
			num6 = 0L;
			if (!flag36)
			{
				obj42 = _0024QnzHWa(num11, num15, num, badge2);
				bool flag37 = obj42 == null;
				object obj43 = !flag37;
				badge4 = badge2;
				num6 = num;
				badge5 = badge2;
				num8 = num;
				if (obj43 != null)
				{
					break;
				}
			}
			bool flag38 = !flag4;
			object obj44 = !flag38;
			if (obj44 == null)
			{
				obj42 = _0024QnzHWa(num10, num15, num, badge2);
				bool flag39 = obj42 == null;
				object obj45 = !flag39;
				badge4 = badge2;
				num6 = num;
				badge5 = badge2;
				num8 = num;
				if (obj45 != null)
				{
					break;
				}
			}
			num14++;
			int num16 = num14;
			// not recovered: Unmanaged memory load: [v368 @ X0_v14 (System.Collections.Generic.List`1<System.UInt64>)+18]
			bool flag40 = (nint)num16 < (nint)0;
			badge5 = badge4;
			int num7 = (int)num15;
			if (flag40)
			{
				continue;
			}
			goto IL_040d;
		}
		reference = ref *(_0024asCRaI._0024ByQdil*)obj42;
		obj8 = obj42;
		goto IL_0f30;
	}

	[Token(Token = "0x60006A7")]
	[Address(RVA = "0x1AE1BC4", Offset = "0x1ADDBC4", Length = "0x190")]
	public static bool _0024iIFfCF(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			goto IL_006e;
		}
		ulong num = _0024CCyOOM._0024qMpZIU(_1);
		bool flag3 = num == 0;
		bool result = (byte)num != 0;
		if (!flag3)
		{
			Badge badge = _0024bBlagq._0024YSajSS(_1);
			if (badge == Badge.Owner)
			{
				goto IL_006e;
			}
			long num2 = _0024dbxbvS();
			string _2 = _0024IveVSh(num);
			Row row = _0024vyFEdR(_2, num2);
			if (row != null)
			{
				_0024asCRaI._0024ByQdil obj2 = _0024ZgSFJz(row);
				if (obj2 != null && !_0024wXBdOD(obj2, badge))
				{
					goto IL_0258;
				}
			}
			_0024asCRaI._0024ByQdil obj3 = _0024asCRaI._0024ZjkLSd(num);
			if (obj3 != null)
			{
				bool flag4 = obj3._0024VaSDRw < 199;
				object obj4 = !flag4;
				object obj5 = obj3._0024VaSDRw - 199;
				bool flag5 = obj5 == null;
				object obj6 = !flag5;
				object obj7 = obj4 & obj6;
				if (obj7 == null && !_0024wXBdOD(obj3, badge))
				{
					goto IL_0258;
				}
			}
			ulong num3 = _0024uJNaVh._0024FBVmFq(_1);
			bool flag6 = num3 == 0;
			result = (byte)num3 != 0;
			if (!flag6)
			{
				_0024asCRaI._0024ByQdil obj8 = _0024QnzHWa(num3, num, num2, badge);
				bool flag7 = obj8 == null;
				bool flag8 = !flag7;
				result = flag8;
			}
		}
		goto IL_029b;
		IL_006e:
		result = false;
		goto IL_029b;
		IL_0258:
		result = true;
		goto IL_029b;
		IL_029b:
		return result;
	}
}
