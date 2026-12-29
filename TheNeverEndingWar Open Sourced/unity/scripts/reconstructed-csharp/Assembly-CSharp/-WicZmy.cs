using System;
using System.Collections.Generic;
using UnityEngine;

[Token(Token = "0x2000047")]
public static class _0024WicZmy
{
	[Serializable]
	[Token(Token = "0x2000048")]
	public class Entry
	{
		[Token(Token = "0x4000336")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4000337")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000338")]
		[FieldOffset(Offset = "0x20")]
		public string about;

		[Token(Token = "0x4000339")]
		[FieldOffset(Offset = "0x28")]
		public int bad;

		[Token(Token = "0x400033A")]
		[FieldOffset(Offset = "0x30")]
		public long time;

		[Token(Token = "0x6000206")]
		[Address(RVA = "0x1A4C064", Offset = "0x1A48064", Length = "0x8")]
		public Entry()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000049")]
	private class Book
	{
		[Token(Token = "0x400033B")]
		[FieldOffset(Offset = "0x10")]
		public string version;

		[Token(Token = "0x400033C")]
		[FieldOffset(Offset = "0x18")]
		public int fine;

		[Token(Token = "0x400033D")]
		[FieldOffset(Offset = "0x1C")]
		public int unsure;

		[Token(Token = "0x400033E")]
		[FieldOffset(Offset = "0x20")]
		public List<string> met;

		[Token(Token = "0x400033F")]
		[FieldOffset(Offset = "0x28")]
		public List<Entry> list;

		[Token(Token = "0x6000207")]
		[Address(RVA = "0x1A4B990", Offset = "0x1A47990", Length = "0x100")]
		public Book()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD7FA0]
			object obj3 = 0;
			object obj4 = this + 16;
			obj4 = obj;
			// not recovered: Method not found @1833880
			List<System.__Canon> list = new List<System.__Canon>();
			object obj5 = this + 32;
			obj5 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj6 = this + 40;
			obj6 = list2;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x4000332")]
	private const string _0024slPHHD = "";

	[Token(Token = "0x4000333")]
	private const int _0024kALyIs = 3000;

	[Token(Token = "0x4000334")]
	private const int _0024PoalOU = 100;

	[Token(Token = "0x4000335")]
	private static Book _0024NBtvlz;

	[Token(Token = "0x1700003C")]
	public static List<Entry> _0024ZMneaX
	{
		[Token(Token = "0x6000201")]
		[Address(RVA = "0x1A4BBC0", Offset = "0x1A47BC0", Length = "0x1C")]
		get
		{
			Book book = _0024yARUty();
			if (book != null)
			{
				return book.list;
			}
			return (List<Entry>)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x1700003D")]
	public unsafe static string _0024TuhcKq
	{
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x1A4C158", Offset = "0x1A48158", Length = "0x234")]
		get
		{
			Book book = _0024yARUty();
			if (book != null)
			{
				List<string> met = book.met;
				if (book.met != null)
				{
					bool flag = met._size == 0;
					object obj = !flag;
					if (obj == null)
					{
						List<Entry> list = book.list;
						if (book.list == null)
						{
							goto IL_0475;
						}
						if (list._size == 0)
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							return (string)0;
						}
					}
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					string text = _0024heeIMv._0024GSIWlx(63);
					string[] array = default;
					if (array != null)
					{
						if (array.Length != 0)
						{
							object obj3 = array + 32;
							obj3 = text;
							// not recovered: Method not found @1833880
							int num = book + 24;
							string text2 = ((int*)num)->ToString();
							// not recovered: Unmanaged memory load: [v208 @ X21_v6-8]
							object obj4 = 0 & 0xFFFFFFFEL;
							if (obj4 != null)
							{
								object obj5 = array + 40;
								obj5 = text2;
								// not recovered: Method not found @1833880
								string text3 = _0024heeIMv._0024GSIWlx(64);
								// not recovered: Unmanaged memory load: [v91 @ X21_v8-10]
								bool flag2 = (nint)0 < (nint)2;
								object obj6 = !flag2;
								// not recovered: Unmanaged memory load: [v91 @ X21_v8-10]
								object obj7 = -2;
								bool flag3 = obj7 == null;
								object obj8 = ~obj6;
								object obj9 = obj8 | flag3;
								if (obj9 == null)
								{
									object obj10 = array + 48;
									obj10 = text3;
									// not recovered: Method not found @1833880
									if (book.list == null)
									{
										goto IL_0475;
									}
									int num2 = default;
									string text4 = num2.ToString();
									object obj11 = array.Length & 0xFFFFFFFCL;
									if (obj11 != null)
									{
										object obj12 = array + 56;
										obj12 = text4;
										// not recovered: Method not found @1833880
										string text5 = _0024heeIMv._0024GSIWlx(65);
										// not recovered: Unmanaged memory load: [v228 @ X21_v10-20]
										bool flag4 = (nint)0 < (nint)4;
										object obj13 = !flag4;
										// not recovered: Unmanaged memory load: [v228 @ X21_v10-20]
										object obj14 = -4;
										bool flag5 = obj14 == null;
										object obj15 = ~obj13;
										object obj16 = obj15 | flag5;
										if (obj16 == null)
										{
											object obj17 = array + 64;
											obj17 = text5;
											// not recovered: Method not found @1833880
											int num3 = book + 28;
											string text10;
											if (((int*)num3)->m_value > 0)
											{
												string text6 = _0024heeIMv._0024GSIWlx(66);
												string text7 = ((int*)num3)->ToString();
												string text8 = _0024heeIMv._0024GSIWlx(67);
												string text9 = text6 + text7 + text8;
												text10 = text9;
											}
											else
											{
												// not recovered: Unmanaged memory load: [3CD4A78]
												object obj18 = 0;
												text10 = (string)obj18;
											}
											bool flag6 = array.Length < 5;
											object obj19 = !flag6;
											object obj20 = array.Length - 5;
											bool flag7 = obj20 == null;
											object obj21 = ~obj19;
											object obj22 = obj21 | flag7;
											if (obj22 == null)
											{
												object obj23 = array + 72;
												obj23 = text10;
												// not recovered: Method not found @1833880
												return string.Concat(array);
											}
										}
									}
								}
							}
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
					}
				}
			}
			goto IL_0475;
			IL_0475:
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1A4B710", Offset = "0x1A47710", Length = "0x54")]
	public static void _0024soXjIV()
	{
		// not recovered: Unmanaged memory load: [3CD7F88]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x1A4B764", Offset = "0x1A47764", Length = "0x22C")]
	private static Book _0024yARUty()
	{
		// not recovered: Unmanaged memory load: [3CD7F88]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
		object obj3 = 0;
		bool flag = obj3 == null;
		object obj4 = !flag;
		string text = default;
		if (obj4 == null)
		{
			string _ = _0024heeIMv._0024GSIWlx(62);
			string json = Saves._0024DQyVbm(_);
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v164 @ X8_v32+98]
			object obj6 = 0;
			obj6 = _Canon;
			object obj7 = obj;
			// not recovered: Method not found @1833880
			text = (string)(object)_Canon;
		}
		object obj19 = default;
		object obj21 = default;
		NullReferenceException ex3 = default;
		while (true)
		{
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v97 @ X8_v7+98]
			object obj9 = 0;
			object obj10 = obj9;
			object obj11;
			if (obj9 != null)
			{
				string text2 = RoomManager._0024nlBMfZ;
				// not recovered: Unmanaged memory load: [v99 @ X8_v9+10]
				bool flag2 = (string)0 != text2;
				bool flag3 = !flag2;
				obj11 = 0;
				text = text2;
				if (flag3)
				{
					goto IL_01ba;
				}
			}
			// not recovered: Unmanaged memory load: [3CD7F90]
			object obj12 = 0;
			Book book = new Book();
			string text3 = RoomManager._0024nlBMfZ;
			if (book != null)
			{
				object obj13 = book + 16;
				obj13 = text3;
				// not recovered: Method not found @1833880
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v197 @ X8_v20+98]
				object obj15 = 0;
				obj15 = book;
				object obj16 = obj;
				// not recovered: Method not found @1833880
				goto IL_01ba;
			}
			NullReferenceException ex = new NullReferenceException();
			bool flag4 = (nint)text != 1;
			NullReferenceException ex2 = ex;
			if (flag4)
			{
				break;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj17 = 0;
			object obj18 = obj19;
			// not recovered: Method not found @1834088
			object obj20 = obj21 & 1;
			if (obj20 != null)
			{
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @18338E0
				// not recovered: Unmanaged memory load: [v224 @ X0_v25+98]
				object obj22 = 0;
				obj22 = 0;
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @1833880
				text = null;
				continue;
			}
			// not recovered: Method not found @3AE3E10
			object obj23 = obj19;
			text = (string)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			obj11 = 0;
			ex2 = ex3;
			break;
			IL_01ba:
			object obj24 = obj;
			// not recovered: Unmanaged memory load: [v158 @ X8_v11+98]
			return (Book)0;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		Book result = default;
		return result;
	}

	[Token(Token = "0x6000200")]
	[Address(RVA = "0x1A4BA90", Offset = "0x1A47A90", Length = "0x130")]
	private static void _0024uqBnHO()
	{
		// not recovered: Unmanaged memory load: [3CD7FC0]
		object obj = 0;
		string _ = _0024heeIMv._0024GSIWlx(62);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v6+8]
		Func<System.__Canon> _2 = (Func<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v6+8]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD7FB0]
			object obj5 = 0;
			object obj6 = default;
			Func<System.__Canon> func = new Func<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CD7FB8]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X8_v11+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v118 @ X8_v11+98]
			object obj9 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			_2 = func;
		}
		Saves._0024LdrHIc(_, (Func<string>)(object)_2);
	}

	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1A4BBDC", Offset = "0x1A47BDC", Length = "0xE8")]
	public static Entry _0024HPnMWg(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD7FC8]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			if (obj3 == null)
			{
				return null;
			}
			Book book = _0024yARUty();
			if (book != null)
			{
				// not recovered: Unmanaged memory load: [3CD7FD0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD7FD8]
				object obj5 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
				if (book.list != null)
				{
					return (Entry)(object)((List<System.__Canon>)(object)book.list).Find(match);
				}
			}
		}
		return (Entry)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1A4BCCC", Offset = "0x1A47CCC", Length = "0x390")]
	public static void _0024mxDNAt(string _1, string _2, int _3, int _4, string _5)
	{
		// not recovered: Unmanaged memory load: [3CD7FE0]
		object obj = 0;
		object obj2 = new object();
		object obj3;
		Book book;
		if (obj2 != null)
		{
			obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			book = _0024yARUty();
			string text = _0024CCyOOM._0024qoUIpY((string)obj3);
			if (book != null)
			{
				List<System.__Canon> met = (List<System.__Canon>)(object)book.met;
				if (book.met != null)
				{
					if (met._size <= 2999)
					{
						// not recovered: Unmanaged memory load: [3CD4DB0]
						object obj4 = 0;
						if (!((List<System.__Canon>)(object)book.met).Contains((System.__Canon)(object)text))
						{
							List<System.__Canon> met2 = (List<System.__Canon>)(object)book.met;
							if (book.met != null)
							{
								System.__Canon[] items = met2._items;
								int version = met2._version + 1;
								met2._version = version;
								if (met2._items != null)
								{
									bool flag = met2._size < items.Length;
									object obj5 = !flag;
									if (obj5 == null)
									{
										int size = met2._size + 1;
										met2._size = size;
										bool flag2 = met2._size < items.Length;
										object obj6 = !flag2;
										if (obj6 != null)
										{
											goto IL_0554;
										}
										object obj7 = met2._items + met2._size;
										object obj8 = obj7 + 32;
										obj8 = text;
										// not recovered: Method not found @1833880
									}
									else
									{
										((List<System.__Canon>)(object)book.met).AddWithResize((System.__Canon)(object)text);
									}
									if ((_4 | _3) != 0)
									{
										bool flag3 = _3 == 0;
										object obj9 = !flag3;
										if (obj9 != null)
										{
											goto IL_0123;
										}
										int unsure = book.unsure + 1;
										book.unsure = unsure;
									}
									else
									{
										int fine = book.fine + 1;
										book.fine = fine;
									}
									goto IL_0582;
								}
							}
							goto IL_0546;
						}
					}
					if (_3 != 0)
					{
						goto IL_0123;
					}
					return;
				}
			}
		}
		goto IL_0546;
		IL_0123:
		// not recovered: Unmanaged memory load: [3CD7FD0]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD8000]
		object obj11 = 0;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj11);
		if (book.list != null)
		{
			// not recovered: Unmanaged memory load: [3CD7FE8]
			object obj12 = 0;
			int num = ((List<System.__Canon>)(object)book.list).RemoveAll(match);
			object obj13 = new object();
			if (obj13 != null)
			{
				object obj14 = obj13 + 16;
				obj14 = obj3;
				// not recovered: Method not found @1833880
				string text2 = _0024JiuSZU._0024uYBCaN(_2, (string)obj3);
				object obj15 = obj13 + 24;
				obj15 = text2;
				// not recovered: Method not found @1833880
				string text3 = _0024rLwSEC._0024kALyIs(_5);
				object obj16 = obj13 + 32;
				obj16 = text3;
				// not recovered: Method not found @1833880
				DateTimeOffset utcNow = DateTimeOffset.UtcNow;
				DateTimeOffset dateTimeOffset = default;
				long num2 = dateTimeOffset.ToUnixTimeSeconds();
				if (book.list != null)
				{
					((List<System.__Canon>)(object)book.list).Insert(0, (System.__Canon)obj13);
					List<System.__Canon> list = (List<System.__Canon>)(object)book.list;
					if (book.list != null)
					{
						bool flag4 = list._size < 101;
						List<System.__Canon> met2 = (List<System.__Canon>)(object)book.list;
						if (!flag4)
						{
							int index = list._size - 1;
							((List<System.__Canon>)(object)book.list).RemoveAt(index);
							met2 = (List<System.__Canon>)(object)book.list;
						}
						goto IL_0582;
					}
				}
			}
		}
		goto IL_0546;
		IL_0546:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0554;
		IL_0554:
		throw new IndexOutOfRangeException();
		IL_0582:
		_0024uqBnHO();
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1A4C06C", Offset = "0x1A4806C", Length = "0xE4")]
	public static bool _0024YAcUCf(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8008]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			Book book = _0024yARUty();
			if (book != null)
			{
				// not recovered: Unmanaged memory load: [3CD7FD0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD8010]
				object obj5 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
				if (book.list != null)
				{
					int num = ((List<System.__Canon>)(object)book.list).RemoveAll(match);
					if (num != 0)
					{
						_0024uqBnHO();
					}
					bool flag = num == 0;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
