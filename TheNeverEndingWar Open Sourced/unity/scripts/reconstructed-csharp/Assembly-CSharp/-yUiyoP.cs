using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20000A8")]
public static class _0024yUiyoP
{
	[Serializable]
	[Token(Token = "0x20000A9")]
	private class Pages
	{
		[Token(Token = "0x40005D1")]
		[FieldOffset(Offset = "0x10")]
		public List<string> ids;

		[Token(Token = "0x40005D2")]
		[FieldOffset(Offset = "0x18")]
		public List<string> names;

		[Token(Token = "0x40005D3")]
		[FieldOffset(Offset = "0x20")]
		public List<string> tails;

		[Token(Token = "0x40005D4")]
		[FieldOffset(Offset = "0x28")]
		public List<string> heard;

		[Token(Token = "0x600046E")]
		[Address(RVA = "0x1AA8BD4", Offset = "0x1AA4BD4", Length = "0xF4")]
		public Pages()
		{
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 16;
			obj2 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj3 = this + 24;
			obj3 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj4 = this + 32;
			obj4 = list3;
			// not recovered: Method not found @1833880
			List<System.__Canon> list4 = new List<System.__Canon>();
			object obj5 = this + 40;
			obj5 = list4;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x40005CA")]
	private const string _0024eeFdjB = "name_book";

	[Token(Token = "0x40005CB")]
	private const int _0024EMekpd = 250;

	[Token(Token = "0x40005CC")]
	private const int _0024MKeyfP = 12;

	[Token(Token = "0x40005CD")]
	private static readonly List<string> _0024fvlGze;

	[Token(Token = "0x40005CE")]
	private static readonly Dictionary<string, Dictionary<string, int>> _0024fIuFyG;

	[Token(Token = "0x40005CF")]
	private static Pages _0024jQurLz;

	[Token(Token = "0x40005D0")]
	private static float _0024PnFblu;

	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1AA89BC", Offset = "0x1AA49BC", Length = "0x218")]
	private static Pages _0024fxzHjg()
	{
		// not recovered: Unmanaged memory load: [3CD9568]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+10]
		Pages pages = (Pages)0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+10]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD99E8]
			object key = 0;
			// not recovered: Unmanaged memory load: [3CD99F0]
			object defaultValue = 0;
			string json = PlayerPrefs.GetString((string)key, (string)defaultValue);
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v164 @ X8_v10+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v164 @ X8_v10+98]
			object obj7 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			System.__Canon _Canon2 = _Canon;
			object obj13 = default;
			object obj15 = default;
			NullReferenceException ex3 = default;
			Pages result = default;
			while (true)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v188 @ X8_v13+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v189 @ X8_v14+10]
				pages = (Pages)0;
				// not recovered: Unmanaged memory load: [v189 @ X8_v14+10]
				if ((nint)0 != 0)
				{
					List<string> ids = pages.ids;
					if (pages.ids != null)
					{
						List<string> names = pages.names;
						if (pages.names != null)
						{
							if (ids._size != names._size)
							{
								goto IL_01fb;
							}
							List<string> tails = pages.tails;
							if (pages.tails != null)
							{
								List<string> heard = pages.heard;
								if (pages.heard != null)
								{
									if (tails._size == heard._size)
									{
										break;
									}
									goto IL_01fb;
								}
							}
						}
					}
					NullReferenceException ex = new NullReferenceException();
					bool flag2 = (nint)_Canon2 != 1;
					object obj10 = 0;
					NullReferenceException ex2 = ex;
					if (!flag2)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj11 = 0;
						object obj12 = obj13;
						// not recovered: Method not found @1834088
						object obj14 = obj15 & 1;
						if (obj14 != null)
						{
							// not recovered: Method not found @3AE3D80
							// not recovered: Method not found @18338E0
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v262 @ X0_v35+98]
							object obj16 = 0;
							_ = 0;
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v265 @ X0_v37+98]
							object obj17 = (nint)0 + (nint)16;
							// not recovered: Method not found @1833880
							_Canon2 = null;
							continue;
						}
						// not recovered: Method not found @3AE3E10
						object obj18 = obj13;
						_Canon2 = (System.__Canon)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						obj10 = 0;
						ex2 = ex3;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return result;
				}
				goto IL_01fb;
				IL_01fb:
				// not recovered: Unmanaged memory load: [3CD99E0]
				object obj19 = 0;
				Pages pages2 = new Pages();
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v228 @ X8_v18+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v228 @ X8_v18+98]
				object obj22 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				object obj23 = obj;
				// not recovered: Unmanaged memory load: [v234 @ X8_v20+98]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v112 @ X8_v21+10]
				pages = (Pages)0;
				break;
			}
		}
		return pages;
	}

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x1AA8CC8", Offset = "0x1AA4CC8", Length = "0xAC")]
	public static bool _0024syKsMe(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return true;
		}
		if (_1 != null)
		{
			if (_1._stringLength == 9)
			{
				// not recovered: Unmanaged memory load: [3CD99D0]
				object value = 0;
				if (_1.StartsWith((string)value))
				{
					string s = _1.Substring(5);
					int result;
					return int.TryParse(s, out result);
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000464")]
	[Address(RVA = "0x1AA8D74", Offset = "0x1AA4D74", Length = "0x298")]
	public static void _0024aNkGNy(string _1, string _2)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD9568]
		object obj2 = 0;
		bool flag3 = _0024syKsMe(_2);
		bool flag4 = !flag3;
		object obj3 = !flag4;
		if (obj3 != null)
		{
			return;
		}
		Pages pages = _0024fxzHjg();
		if (pages != null && pages.ids != null)
		{
			// not recovered: Unmanaged memory load: [3CD7F08]
			object obj4 = 0;
			object obj5 = obj4;
			int num = ((List<System.__Canon>)(object)pages.ids).IndexOf((System.__Canon)(object)_1);
			int num2 = (int)(num & 0x80000000L);
			bool flag5 = num2 == 0;
			object obj6 = !flag5;
			if (obj6 != null)
			{
				goto IL_01eb;
			}
			if (pages.names != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)pages.names)[num];
				bool flag6 = (string)(object)_Canon == _2;
				bool flag7 = !flag6;
				object obj7 = !flag7;
				if (obj7 != null)
				{
					return;
				}
				if (pages.ids != null)
				{
					((List<System.__Canon>)(object)pages.ids).RemoveAt(num);
					if (pages.names != null)
					{
						((List<System.__Canon>)(object)pages.names).RemoveAt(num);
						obj5 = 0;
						goto IL_01eb;
					}
				}
			}
		}
		goto IL_060d;
		IL_01eb:
		List<System.__Canon> ids = (List<System.__Canon>)(object)pages.ids;
		if (pages.ids != null)
		{
			// not recovered: Unmanaged memory load: [3CD4DA8]
			object obj8 = 0;
			System.__Canon[] items = ids._items;
			object obj9 = obj8;
			int version = ids._version + 1;
			ids._version = version;
			if (ids._items != null)
			{
				bool flag8 = ids._size < items.Length;
				object obj10 = !flag8;
				if (obj10 == null)
				{
					int size = ids._size + 1;
					ids._size = size;
					bool flag9 = ids._size < items.Length;
					object obj11 = !flag9;
					if (obj11 != null)
					{
						goto IL_061b;
					}
					object obj12 = ids._items + ids._size;
					object obj13 = obj12 + 32;
					obj13 = _1;
					// not recovered: Method not found @1833880
				}
				else
				{
					// not recovered: Unmanaged memory load: [v231 @ X9_v4+38]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v326 @ X8_v22+58]
					object obj5 = 0;
					((List<System.__Canon>)(object)pages.ids).AddWithResize((System.__Canon)(object)_1);
				}
				List<System.__Canon> names = (List<System.__Canon>)(object)pages.names;
				if (pages.names != null)
				{
					System.__Canon[] items2 = names._items;
					int version2 = names._version + 1;
					names._version = version2;
					if (names._items != null)
					{
						bool flag10 = names._size < items2.Length;
						object obj15 = !flag10;
						if (obj15 == null)
						{
							int size2 = names._size + 1;
							names._size = size2;
							bool flag11 = names._size < items2.Length;
							object obj16 = !flag11;
							if (obj16 != null)
							{
								goto IL_061b;
							}
							object obj17 = names._items + names._size;
							object obj18 = obj17 + 32;
							obj18 = _2;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)pages.names).AddWithResize((System.__Canon)(object)_2);
						}
						List<System.__Canon> ids2 = (List<System.__Canon>)(object)pages.ids;
						if (pages.ids != null)
						{
							if (ids2._size >= 251)
							{
								((List<System.__Canon>)(object)pages.ids).RemoveAt(0);
								if (pages.names == null)
								{
									goto IL_060d;
								}
								((List<System.__Canon>)(object)pages.names).RemoveAt(0);
							}
							float unscaledTime = Time.unscaledTime;
							object obj19 = obj2;
							// not recovered: Unmanaged memory load: [v360 @ X8_v14+98]
							object obj20 = 0;
							float num3 = unscaledTime;
							// not recovered: Unmanaged memory load: [v120 @ X8_v15+18]
							float num4 = num3 - 0f;
							if (!((double)num4 < 5.0))
							{
								float unscaledTime2 = Time.unscaledTime;
								object obj21 = obj2;
								// not recovered: Unmanaged memory load: [v364 @ X8_v16+98]
								object obj22 = 0;
								string value = JsonUtility.ToJson(pages);
								// not recovered: Unmanaged memory load: [3CD99E8]
								object key = 0;
								PlayerPrefs.SetString((string)key, value);
							}
							return;
						}
					}
				}
			}
		}
		goto IL_060d;
		IL_060d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_061b;
		IL_061b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x1AA900C", Offset = "0x1AA500C", Length = "0xD0")]
	public static void _0024soyYMY(Action<string, string> _1)
	{
		Pages pages = _0024fxzHjg();
		List<System.__Canon> ids = (List<System.__Canon>)(object)pages.ids;
		int num = 0;
		while (num < ids._size)
		{
			System.__Canon _Canon = ids[num];
			System.__Canon _Canon2 = ((List<System.__Canon>)(object)pages.names)[num];
			// not recovered: Indirect call: _1.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			ids = (List<System.__Canon>)(object)pages.ids;
			num++;
			bool flag = pages.ids == null;
			object obj = !flag;
			if (obj == null)
			{
				throw new NullReferenceException();
			}
		}
	}

	[Token(Token = "0x6000466")]
	[Address(RVA = "0x1AA90DC", Offset = "0x1AA50DC", Length = "0x28")]
	private static string _0024DWqCwa(string _1)
	{
		if (_1 != null)
		{
			if (_1._stringLength >= 13)
			{
				int startIndex = _1._stringLength - 12;
				return _1.Substring(startIndex);
			}
			return _1;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000467")]
	[Address(RVA = "0x1AA9104", Offset = "0x1AA5104", Length = "0xB4")]
	public static void _0024EfDuBD(List<string> _1)
	{
		// not recovered: Unmanaged memory load: [3CD9568]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v100 @ X0_v6+98]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+1C]
		object obj5 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v49 @ X8_v5+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v5+18]
			Array.Clear((Array)num, 0, 0);
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v100 @ X0_v6+98]
		object obj6 = 0;
		((List<System.__Canon>)obj6).AddRange((IEnumerable<System.__Canon>)_1);
	}

	[Token(Token = "0x6000468")]
	[Address(RVA = "0x1AA91B8", Offset = "0x1AA51B8", Length = "0xEC")]
	public static string _0024YGPGkk(string _1)
	{
		Pages pages = _0024fxzHjg();
		List<System.__Canon> list;
		int index;
		if (pages != null && pages.ids != null)
		{
			int num = ((List<System.__Canon>)(object)pages.ids).IndexOf((System.__Canon)(object)_1);
			int num2 = (int)(num & 0x80000000L);
			bool flag = num2 == 0;
			object obj = !flag;
			if (obj == null)
			{
				list = (List<System.__Canon>)(object)pages.names;
				bool flag2 = pages.names == null;
				object obj2 = !flag2;
				index = num;
				if (obj2 != null)
				{
					goto IL_019c;
				}
			}
			else
			{
				string item = _0024DWqCwa(_1);
				if (pages.tails != null)
				{
					int num3 = ((List<System.__Canon>)(object)pages.tails).IndexOf((System.__Canon)(object)item);
					int num4 = (int)(num3 & 0x80000000L);
					bool flag3 = num4 == 0;
					object obj3 = !flag3;
					if (obj3 != null)
					{
						return null;
					}
					list = (List<System.__Canon>)(object)pages.heard;
					bool flag4 = pages.heard == null;
					index = num3;
					if (!flag4)
					{
						goto IL_019c;
					}
				}
			}
		}
		return (string)(object)new NullReferenceException();
		IL_019c:
		return (string)(object)list[index];
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x1AA92A4", Offset = "0x1AA52A4", Length = "0x35C")]
	public unsafe static string _0024KCzIhQ()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9568]
		string text = (string)0;
		nint num = (nint)text;
		string text2 = (string)obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v3 (Il2CppClass<System.String>)+98]
		object obj2 = 0;
		bool flag = obj2 == null;
		string text4 = default;
		string text3 = text4;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj10 = default;
		NullReferenceException ex = default;
		List<System.__Canon>.Enumerator enumerator4;
		NullReferenceException ex2;
		string text7 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD5F98]
			object obj4 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)obj2).GetEnumerator();
			object obj5 = 0;
			string[] array = default;
			while (enumerator.MoveNext())
			{
				string text5 = _0024YGPGkk(text4);
				string _ = (string)((text5 != null) ? text5 : obj);
				bool flag2 = obj5 == null;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					obj5 = 1;
				}
				string text6 = _0024JiuSZU._0024bENowp(_);
				bool flag3 = _0024syKsMe(text6);
				bool flag4 = !flag3;
				object obj7 = !flag4;
				if (obj7 != null || !_0024JiuSZU._0024szMEvd(text6))
				{
					continue;
				}
				if (text2 == null)
				{
					goto IL_0543;
				}
				object obj8 = text2._stringLength - 600;
				bool flag5 = obj8 == null;
				object obj9 = !flag5;
				if (text2._stringLength > 600)
				{
					continue;
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool flag6 = array == null;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				text7 = (string)5;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (flag6)
				{
					goto IL_05a2;
				}
				bool flag7 = array.Length == 0;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				text7 = (string)5;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (flag7)
				{
					goto IL_05b0;
				}
				object obj11 = array + 32;
				obj11 = text2;
				// not recovered: Method not found @1833880
				object obj12 = array.Length & 0xFFFFFFFEL;
				bool flag8 = obj12 == null;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				text7 = text2;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (flag8)
				{
					goto IL_05be;
				}
				bool flag9 = text2._stringLength < 0;
				bool flag10 = text2._stringLength == 0;
				int num2 = text2._stringLength ^ text2._stringLength;
				int num3 = text2._stringLength & num2;
				bool flag11 = num3 < 0;
				bool flag12 = flag9 == flag11;
				obj9 = !flag10;
				object obj13 = flag12 & obj9;
				object obj14;
				if ((int)(~obj13) == 0)
				{
					// not recovered: Unmanaged memory load: [3CD71C0]
					obj14 = 0;
				}
				else
				{
					obj14 = obj;
				}
				object obj15 = array + 40;
				obj15 = obj14;
				// not recovered: Method not found @1833880
				string text8 = _0024DWqCwa(text4);
				bool flag13 = array.Length < 2;
				object obj16 = !flag13;
				object obj17 = array.Length - 2;
				bool flag14 = obj17 == null;
				object obj18 = ~obj16;
				object obj19 = obj18 | flag14;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				text7 = text8;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (obj19 != null)
				{
					goto IL_05da;
				}
				object obj20 = array + 48;
				obj20 = text8;
				// not recovered: Method not found @1833880
				object obj21 = array.Length & 0xFFFFFFFCL;
				bool flag15 = obj21 == null;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				text7 = text8;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (flag15)
				{
					goto IL_05cc;
				}
				text7 = (string)obj4;
				object obj22 = array + 56;
				obj22 = obj4;
				// not recovered: Method not found @1833880
				bool flag16 = array.Length < 4;
				object obj23 = !flag16;
				object obj24 = array.Length - 4;
				bool flag17 = obj24 == null;
				object obj25 = ~obj23;
				object obj26 = obj25 | flag17;
				text3 = null;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				ex = (NullReferenceException)(&enumerator);
				text = text2;
				if (obj26 == null)
				{
					object obj27 = array + 64;
					obj27 = text6;
					// not recovered: Method not found @1833880
					string text9 = string.Concat(array);
					text2 = text9;
					continue;
				}
				goto IL_05e8;
			}
			// not recovered: Method not found @277284C
			text3 = null;
			enumerator = enumerator3;
			obj10 = 0;
			enumerator4 = enumerator3;
			text7 = null;
			ex = (NullReferenceException)(&enumerator);
			ex2 = (NullReferenceException)(&enumerator);
			text = text2;
			goto IL_0516;
		}
		goto IL_0585;
		IL_0543:
		NullReferenceException ex3 = new NullReferenceException();
		text3 = null;
		enumerator = enumerator3;
		obj10 = 0;
		enumerator4 = enumerator3;
		text7 = null;
		ex = (NullReferenceException)(&enumerator);
		text = text2;
		goto IL_0585;
		IL_0585:
		ex2 = new NullReferenceException();
		goto IL_0593;
		IL_05a2:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_05b0;
		IL_05e8:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		object obj28;
		IndexOutOfRangeException ex6;
		if ((nint)text7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text3 = (string)1;
			obj28 = obj10;
		}
		else
		{
			bool flag18 = (nint)text7 != 1;
			ex6 = ex5;
			if (flag18)
			{
				goto IL_0819;
			}
			// not recovered: Method not found @3AE3D70
			object obj29 = default;
			obj28 = obj29;
			// not recovered: Method not found @3AE3D80
			obj10 = obj29;
		}
		// not recovered: Method not found @277284C
		bool flag19 = obj28 == null;
		text7 = null;
		ex2 = ex;
		if (flag19)
		{
			goto IL_0516;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		text7 = null;
		ex6 = (IndexOutOfRangeException)(object)ex7;
		goto IL_0819;
		IL_0593:
		// not recovered: Method not found @186C100
		goto IL_05a2;
		IL_0819:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_0516:
		bool flag20 = text3 == null;
		object obj30 = !flag20;
		if (obj30 == null)
		{
			return text;
		}
		goto IL_0593;
		IL_05da:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_05e8;
		IL_05cc:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		goto IL_05da;
		IL_05be:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		goto IL_05cc;
		IL_05b0:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_05be;
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x1AA9A0C", Offset = "0x1AA5A0C", Length = "0x64")]
	public static void _0024jwOZWO()
	{
		// not recovered: Unmanaged memory load: [3CD9568]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x600046B")]
	[Address(RVA = "0x1AA9A70", Offset = "0x1AA5A70", Length = "0x5B8")]
	public static void _0024ysIizl(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		bool flag3 = _1 == null;
		Dictionary<System.__Canon, int>.Enumerator enumerator = (Dictionary<System.__Canon, int>.Enumerator)0;
		char c = '\0';
		if (!flag3)
		{
			if (_1._stringLength > 900)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD9568]
			object obj2 = 0;
			Pages obj3 = _0024fxzHjg();
			string[] array = _1.Split('|');
			bool flag4 = array == null;
			enumerator = (Dictionary<System.__Canon, int>.Enumerator)0;
			object obj4 = 0;
			StringSplitOptions stringSplitOptions = StringSplitOptions.None;
			c = '|';
			if (!flag4)
			{
				object obj5 = array.Length;
				if (array.Length < 1)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD9A10]
				object obj6 = 0;
				Dictionary<System.__Canon, int>.Enumerator enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
				enumerator = (Dictionary<System.__Canon, int>.Enumerator)0;
				int num = 0;
				System.__Canon _Canon = null;
				object obj7 = 0;
				object obj8 = 0;
				object obj9 = 0;
				obj4 = 0;
				stringSplitOptions = StringSplitOptions.None;
				c = '|';
				int num3 = default;
				while (true)
				{
					bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
					object obj10 = !flag5;
					if (obj10 != null)
					{
						break;
					}
					object obj11 = (object)array + obj8;
					// not recovered: Unmanaged memory load: [v427 @ X8_v12+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v427 @ X8_v12+20]
						int num2 = ((string)0).IndexOf(':');
						num3 = num3;
						stringSplitOptions = StringSplitOptions.None;
						c = ':';
						obj5 = array.Length;
						obj8++;
						if ((nint)obj8 >= array.Length)
						{
							object obj12 = obj7 & 1;
							if (obj12 != null)
							{
								string value = JsonUtility.ToJson(obj3);
								// not recovered: Unmanaged memory load: [3CD99E8]
								object key = 0;
								PlayerPrefs.SetString((string)key, value);
							}
							return;
						}
						continue;
					}
					goto IL_0e0a;
				}
				goto IL_0e18;
			}
		}
		goto IL_0e0a;
		IL_0e18:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		// not recovered: Method not found @186C100
		OutOfMemoryException ex2 = new OutOfMemoryException();
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0e0a:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0e18;
	}

	[Token(Token = "0x600046C")]
	[Address(RVA = "0x1AAA028", Offset = "0x1AA6028", Length = "0xB4")]
	public static string _0024DSkUwf(string _1, string _2)
	{
		string _3 = _0024JiuSZU._0024bENowp(_2);
		bool flag = _0024syKsMe(_3);
		bool flag2 = !flag;
		string _4 = _2;
		if (!flag2)
		{
			string text = _0024YGPGkk(_1);
			_4 = ((text != null) ? text : _2);
		}
		return _0024JiuSZU._0024uYBCaN(_4, _1);
	}

	[Token(Token = "0x600046D")]
	[Address(RVA = "0x1AAA164", Offset = "0x1AA6164", Length = "0x10C")]
	static _0024yUiyoP()
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9568]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9A20]
		object obj3 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj5 = 0;
		obj5 = list;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj10 = obj2;
		// not recovered: Unmanaged memory load: [v83 @ X8_v8+98]
		object obj11 = 0;
		_ = 3267756032L;
	}
}
