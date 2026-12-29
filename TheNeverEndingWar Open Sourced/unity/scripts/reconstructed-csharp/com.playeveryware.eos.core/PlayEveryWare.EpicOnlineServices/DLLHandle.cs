using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000046")]
public class DLLHandle : SafeHandle
{
	[Token(Token = "0x1700001D")]
	public override bool IsInvalid
	{
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x1BDC030", Offset = "0x1BD8030", Length = "0x10")]
		get
		{
			return handle == (IntPtr)0;
		}
	}

	[Conditional("ENABLE_DLLHANDLE_PRINT")]
	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1BDC040", Offset = "0x1BD8040", Length = "0x58")]
	private static void Log(string toPrint)
	{
		Debug.Log(toPrint);
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x1BDC098", Offset = "0x1BD8098", Length = "0x404")]
	public static List<string> GetPathsToPlugins()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string dataPath = Application.dataPath;
		string[] array = default;
		if (array == null)
		{
			goto IL_07b9;
		}
		List<System.__Canon> list;
		List<System.__Canon> list3;
		if (array.Length != 0)
		{
			object obj2 = array + 32;
			obj2 = dataPath;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v237 @ X20_v5-8]
			object obj3 = 0 & 0xFFFFFFFEL;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE1518]
				object obj4 = 0;
				object obj5 = array + 40;
				obj5 = obj4;
				// not recovered: Method not found @1833880
				string text = FileSystemUtility.CombinePaths(array);
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array2 = default;
				if (array2 == null)
				{
					goto IL_07b9;
				}
				if (array2.Length != 0)
				{
					// not recovered: Unmanaged memory load: [3CE1510]
					object obj6 = 0;
					object obj7 = array2 + 32;
					obj7 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v299 @ X21_v6-8]
					object obj8 = 0 & 0xFFFFFFFEL;
					if (obj8 != null)
					{
						// not recovered: Unmanaged memory load: [3CE1508]
						object obj9 = 0;
						object obj10 = array2 + 40;
						obj10 = obj9;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v300 @ X21_v8-10]
						bool flag = (nint)0 < (nint)2;
						object obj11 = !flag;
						// not recovered: Unmanaged memory load: [v300 @ X21_v8-10]
						object obj12 = -2;
						bool flag2 = obj12 == null;
						object obj13 = ~obj11;
						object obj14 = obj13 | flag2;
						if (obj14 == null)
						{
							// not recovered: Unmanaged memory load: [3CE1500]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [3CD4DC0]
							object obj16 = 0;
							object obj17 = array2 + 48;
							obj17 = obj15;
							// not recovered: Method not found @1833880
							string path = FileSystemUtility.CombinePaths(array2);
							string fullPath = FileSystemUtility.GetFullPath(path);
							list = new List<System.__Canon>();
							if (list != null)
							{
								// not recovered: Unmanaged memory load: [3CD4DA8]
								object obj18 = 0;
								System.__Canon[] items = list._items;
								object obj19 = obj18;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag3 = list._size < items.Length;
									object obj20 = !flag3;
									if (obj20 == null)
									{
										int size = list._size + 1;
										list._size = size;
										bool flag4 = list._size < items.Length;
										object obj21 = !flag4;
										if (obj21 != null)
										{
											goto IL_07c7;
										}
										object obj22 = list._items + list._size;
										object obj23 = obj22 + 32;
										obj23 = text;
										// not recovered: Method not found @1833880
									}
									else
									{
										// not recovered: Unmanaged memory load: [v186 @ X9_v4+38]
										object obj24 = 0;
										list.AddWithResize((System.__Canon)(object)text);
									}
									System.__Canon[] items2 = list._items;
									int version2 = list._version + 1;
									list._version = version2;
									if (list._items != null)
									{
										bool flag5 = list._size < items2.Length;
										object obj25 = !flag5;
										if (obj25 == null)
										{
											int size2 = list._size + 1;
											list._size = size2;
											bool flag6 = list._size < items2.Length;
											object obj26 = !flag6;
											if (obj26 != null)
											{
												goto IL_07c7;
											}
											object obj27 = list._items + list._size;
											object obj28 = obj27 + 32;
											obj28 = fullPath;
											// not recovered: Method not found @1833880
										}
										else
										{
											list.AddWithResize((System.__Canon)(object)fullPath);
										}
										// not recovered: Unmanaged memory load: [3CE0EF0]
										object obj29 = 0;
										object obj30 = obj29;
										// not recovered: Unmanaged memory load: [v457 @ X8_v29+98]
										object obj31 = 0;
										object obj32 = obj31;
										bool flag7 = obj31 == null;
										List<System.__Canon> list2 = list;
										list3 = list;
										if (flag7)
										{
											goto IL_0609;
										}
										object obj33 = obj32;
										// not recovered: Unmanaged memory load: [3CE14F8]
										object obj34 = 0;
										// not recovered: Unmanaged memory load: [v461 @ X8_v32+126]
										object obj35 = 0;
										// not recovered: Unmanaged memory load: [v461 @ X8_v32+126]
										if ((nint)0 == 0)
										{
											goto IL_05cc;
										}
										// not recovered: Unmanaged memory load: [v461 @ X8_v32+90]
										object obj36 = (nint)0 + (nint)8;
										while (true)
										{
											// not recovered: Unmanaged memory load: [v546 @ X10_v16-8]
											if (0 == (nint)obj34)
											{
												break;
											}
											obj35--;
											obj36 += 16;
											if ((nint)obj35 != 1)
											{
												continue;
											}
											goto IL_05cc;
										}
										object obj37 = obj36 + 1;
										object obj38 = obj33 + obj37;
										object obj39 = obj38 + 304;
										goto IL_0865;
									}
								}
							}
							goto IL_07b9;
						}
					}
				}
			}
		}
		goto IL_07c7;
		IL_06b6:
		int num = list3._size;
		if (list3._size >= 1)
		{
			while (list != null)
			{
				num--;
				System.__Canon path2 = list[num];
				bool flag8 = FileSystemUtility.ExistsInternal((string)(object)path2, true);
				bool flag9 = !flag8;
				object obj40 = !flag9;
				if (obj40 == null)
				{
					if (list == null)
					{
						break;
					}
					list.RemoveAt(num);
				}
				if (num > 0)
				{
					continue;
				}
				goto IL_07ac;
			}
			goto IL_07b9;
		}
		goto IL_0894;
		IL_0691:
		bool flag10 = list == null;
		list3 = list;
		if (!flag10)
		{
			goto IL_06b6;
		}
		goto IL_07b9;
		IL_07ac:
		list3 = list;
		goto IL_0894;
		IL_07c7:
		return (List<string>)(object)new IndexOutOfRangeException();
		IL_07b9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07c7;
		IL_0609:
		int num2 = list3._size;
		if (list3._size < 1)
		{
			goto IL_06b6;
		}
		while (list != null)
		{
			num2--;
			System.__Canon _Canon = list[num2];
			if (num2 > 0)
			{
				continue;
			}
			goto IL_0691;
		}
		goto IL_07b9;
		IL_0865:
		// not recovered: Indirect call: [v592 @ X0_v48] (should have been resolved before IL gen)
		bool flag11 = list == null;
		list3 = list;
		if (!flag11)
		{
			goto IL_0609;
		}
		goto IL_07b9;
		IL_0894:
		return (List<string>)(object)list3;
		IL_05cc:
		// not recovered: Method not found @186D9C8
		goto IL_0865;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x1BDC4FC", Offset = "0x1BD84FC", Length = "0xC8")]
	public static string GetVersionForLibrary(string libraryName)
	{
		FileVersionInfo libraryVersionInfo = GetLibraryVersionInfo(libraryName);
		bool flag = libraryVersionInfo == null;
		string result = (string)(object)libraryVersionInfo;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4FE0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE1520]
			object format = 0;
			// not recovered: Method not found @1833988
			// not recovered: Method not found @1833988
			// not recovered: Method not found @1833988
			object arg = default;
			object arg2 = default;
			object arg3 = default;
			result = string.Format((string)format, arg, arg2, arg3);
		}
		return result;
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x1BDC5E4", Offset = "0x1BD85E4", Length = "0x18")]
	public static string GetProductVersionForLibrary(string libraryName)
	{
		FileVersionInfo libraryVersionInfo = GetLibraryVersionInfo(libraryName);
		bool flag = libraryVersionInfo == null;
		string result = (string)(object)libraryVersionInfo;
		if (!flag)
		{
			result = libraryVersionInfo.productversion;
		}
		return result;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x1BDC5C4", Offset = "0x1BD85C4", Length = "0x20")]
	private static FileVersionInfo GetLibraryVersionInfo(string libraryName)
	{
		FileVersionInfo pathForLibrary = (FileVersionInfo)(object)GetPathForLibrary(libraryName);
		if (pathForLibrary != null)
		{
			return FileVersionInfo.GetVersionInfo((string)(object)pathForLibrary);
		}
		return pathForLibrary;
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x1BDC5FC", Offset = "0x1BD85FC", Length = "0x50C")]
	public unsafe static string GetPathForLibrary(string libraryName)
	{
		List<string> pathsToPlugins = GetPathsToPlugins();
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+98]
		object obj3 = 0;
		object obj4 = obj3;
		List<string> list = ((obj3 != null) ? pathsToPlugins : null);
		bool flag2 = default;
		if (obj3 != null)
		{
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE14F8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v103 @ X8_v48+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v103 @ X8_v48+126]
			if ((nint)0 == 0)
			{
				goto IL_00d8;
			}
			// not recovered: Unmanaged memory load: [v103 @ X8_v48+90]
			object obj8 = (nint)0 + (nint)8;
			bool flag = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v193 @ X10_v44-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				obj7--;
				obj6 = obj8 + 16;
				flag2 = (nint)obj7 != 1;
				flag = flag2;
				obj8 = obj6;
				if (flag2)
				{
					continue;
				}
				goto IL_00d8;
			}
			object obj9 = obj8 + 2;
			object obj10 = obj5 + obj9;
			object obj11 = obj10 + 304;
			flag2 = flag;
			obj6 = obj8;
			goto IL_08f9;
		}
		// not recovered: Unmanaged memory load: [3CE1528]
		object obj12 = 0;
		string text = (string)obj12;
		list = pathsToPlugins;
		goto IL_0920;
		IL_0962:
		// not recovered: Unmanaged memory load: [v761 @ X0_v45+8]
		nint num = 0;
		// not recovered: Indirect call: [v761 @ X0_v45] (should have been resolved before IL gen)
		object obj13 = default;
		object obj17;
		if (obj13 != null)
		{
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v807 @ X8_v27+126]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v807 @ X8_v27+126]
			if ((nint)0 == 0)
			{
				goto IL_0397;
			}
			// not recovered: Unmanaged memory load: [v807 @ X8_v27+90]
			object obj16 = (nint)0 + (nint)8;
			bool flag3 = flag2;
			object obj6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v851 @ X10_v30-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj15--;
				obj6 = obj16 + 16;
				flag2 = (nint)obj15 != 1;
				flag3 = flag2;
				obj16 = obj6;
				if (flag2)
				{
					continue;
				}
				goto IL_0397;
			}
			object obj18 = obj14 + obj16;
			object obj19 = obj18 + 304;
			flag2 = flag3;
			obj6 = obj16;
			goto IL_09be;
		}
		NullReferenceException ex = new NullReferenceException();
		object obj21 = default;
		object obj20 = (object)(&obj21);
		object obj22 = 0;
		string text2 = null;
		object obj23 = 0;
		List<System.__Canon>.Enumerator enumerator2 = default;
		List<System.__Canon>.Enumerator enumerator = enumerator2;
		List<System.__Canon>.Enumerator enumerator3 = default;
		OutOfMemoryException ex2 = (OutOfMemoryException)(&enumerator3);
		goto IL_0b25;
		IL_029a:
		// not recovered: Method not found @186D9C8
		SearchOption searchOption = SearchOption.TopDirectoryOnly;
		goto IL_0962;
		IL_0756:
		ex = new NullReferenceException();
		goto IL_0b25;
		IL_0ba9:
		obj20 = (object)(&obj21);
		string text3;
		num = (nint)text3;
		goto IL_0721;
		IL_0721:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		obj22 = 0;
		text2 = null;
		obj23 = 0;
		enumerator = enumerator2;
		ex2 = (OutOfMemoryException)(&enumerator3);
		goto IL_0756;
		IL_0b77:
		// not recovered: Method not found @277284C
		object obj24;
		bool flag4 = obj24 == null;
		object obj25 = !flag4;
		string text4;
		string result;
		if (obj25 == null)
		{
			bool flag5 = text4 == null;
			object obj26 = !flag5;
			OutOfMemoryException ex4 = ex2;
			if (obj26 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		num = unchecked((nint)null);
		NullReferenceException ex6 = default;
		NullReferenceException ex5 = ex6;
		goto IL_0b54;
		IL_0b54:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_04a8:
		// not recovered: Method not found @186D9C8
		searchOption = SearchOption.TopDirectoryOnly;
		goto IL_0a28;
		IL_078b:
		result = null;
		obj24 = obj23;
		goto IL_0b77;
		IL_00d8:
		// not recovered: Method not found @186D9C8
		searchOption = (SearchOption)2;
		goto IL_08f9;
		IL_08f9:
		// not recovered: Unmanaged memory load: [v298 @ X0_v75+8]
		num = 0;
		// not recovered: Indirect call: [v298 @ X0_v75] (should have been resolved before IL gen)
		string text5 = default;
		text = text5;
		goto IL_0920;
		IL_0920:
		if (list == null)
		{
			goto IL_0756;
		}
		// not recovered: Unmanaged memory load: [3CD82A0]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD82A8]
		object obj29 = 0;
		List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)list).GetEnumerator();
		bool flag6 = enumerator3.MoveNext();
		bool flag7 = !flag6;
		text4 = null;
		obj23 = 0;
		enumerator = enumerator2;
		ex2 = (OutOfMemoryException)(&enumerator3);
		if (flag7)
		{
			goto IL_078b;
		}
		string text7 = default;
		string text6 = text7 + text;
		IEnumerable<string> enumerable = Directory.EnumerateFileSystemEntries(text2, text6, SearchOption.AllDirectories);
		if (enumerable != null)
		{
			nint num2 = (nint)enumerable;
			// not recovered: Unmanaged memory load: [v592 @ X8_v24 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v592 @ X8_v24 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_029a;
			}
			// not recovered: Unmanaged memory load: [v592 @ X8_v24 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
			object obj31 = (nint)0 + (nint)8;
			bool flag8 = flag2;
			object obj6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v728 @ X10_v35-8]
				if (0 == (nint)obj27)
				{
					break;
				}
				obj30--;
				obj6 = obj31 + 16;
				flag2 = (nint)obj30 != 1;
				flag8 = flag2;
				obj31 = obj6;
				if (flag2)
				{
					continue;
				}
				goto IL_029a;
			}
			object obj32 = num2 + obj31;
			object obj33 = obj32 + 304;
			searchOption = SearchOption.AllDirectories;
			flag2 = flag8;
			obj6 = obj31;
			goto IL_0962;
		}
		NullReferenceException ex7 = new NullReferenceException();
		searchOption = SearchOption.AllDirectories;
		text3 = text6;
		// not recovered: Method not found @186C100
		num = (nint)text3;
		goto IL_0721;
		IL_0b25:
		// not recovered: Method not found @15D4AE8
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text4 = (string)1;
			goto IL_078b;
		}
		bool flag9 = num != 1;
		ex5 = ex;
		if (flag9)
		{
			goto IL_0b54;
		}
		// not recovered: Method not found @3AE3D70
		object obj34 = default;
		obj24 = obj34;
		// not recovered: Method not found @3AE3D80
		text4 = text2;
		result = null;
		goto IL_0b77;
		IL_0397:
		// not recovered: Method not found @186D9C8
		searchOption = SearchOption.TopDirectoryOnly;
		goto IL_09be;
		IL_0a58:
		object obj35 = (object)(&obj21);
		object obj36 = obj35;
		bool flag10 = obj35 == null;
		text3 = (string)num;
		if (!flag10)
		{
			object obj37 = obj36;
			// not recovered: Unmanaged memory load: [v943 @ X8_v35+126]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v943 @ X8_v35+126]
			if ((nint)0 == 0)
			{
				goto IL_05af;
			}
			// not recovered: Unmanaged memory load: [v943 @ X8_v35+90]
			object obj39 = (nint)0 + (nint)8;
			bool flag11 = flag2;
			object obj6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1035 @ X10_v19-8]
				if (0 == (nint)obj28)
				{
					break;
				}
				obj38--;
				obj6 = obj39 + 16;
				flag2 = (nint)obj38 != 1;
				flag11 = flag2;
				obj39 = obj6;
				if (flag2)
				{
					continue;
				}
				goto IL_05af;
			}
			object obj40 = obj37 + obj39;
			object obj41 = obj40 + 304;
			flag2 = flag11;
			obj6 = obj39;
			goto IL_0ab1;
		}
		goto IL_0ba9;
		IL_09be:
		// not recovered: Unmanaged memory load: [v865 @ X0_v49+8]
		num = 0;
		// not recovered: Indirect call: [v865 @ X0_v49] (should have been resolved before IL gen)
		object obj43 = default;
		object obj42 = obj43 & 1;
		if (obj42 != null)
		{
			if (obj13 != null)
			{
				object obj44 = obj13;
				// not recovered: Unmanaged memory load: [v873 @ X8_v39+126]
				object obj45 = 0;
				// not recovered: Unmanaged memory load: [v873 @ X8_v39+126]
				if ((nint)0 == 0)
				{
					goto IL_04a8;
				}
				// not recovered: Unmanaged memory load: [v873 @ X8_v39+90]
				object obj46 = (nint)0 + (nint)8;
				bool flag12 = flag2;
				object obj6;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v977 @ X10_v25-8]
					if (0 == (nint)obj29)
					{
						break;
					}
					obj45--;
					obj6 = obj46 + 16;
					flag2 = (nint)obj45 != 1;
					flag12 = flag2;
					obj46 = obj6;
					if (flag2)
					{
						continue;
					}
					goto IL_04a8;
				}
				object obj47 = obj44 + obj46;
				object obj48 = obj47 + 304;
				flag2 = flag12;
				obj6 = obj46;
				goto IL_0a28;
			}
			ex = new NullReferenceException();
			obj20 = (object)(&obj21);
			obj22 = 0;
			text2 = null;
			obj23 = 0;
			enumerator = enumerator2;
			ex2 = (OutOfMemoryException)(&enumerator3);
			goto IL_0b25;
		}
		object obj49 = 4;
		result = null;
		goto IL_0a58;
		IL_0a28:
		// not recovered: Unmanaged memory load: [v1021 @ X0_v62+8]
		num = 0;
		// not recovered: Indirect call: [v1021 @ X0_v62] (should have been resolved before IL gen)
		obj49 = 8;
		string text8 = default;
		result = text8;
		goto IL_0a58;
		IL_0ab1:
		// not recovered: Unmanaged memory load: [v1050 @ X0_v55+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v1050 @ X0_v55] (should have been resolved before IL gen)
		goto IL_0ba9;
		IL_05af:
		// not recovered: Method not found @186D9C8
		searchOption = SearchOption.TopDirectoryOnly;
		goto IL_0ab1;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x1BDCB14", Offset = "0x1BD8B14", Length = "0xF4")]
	public static DLLHandle LoadDynamicLibrary(string libraryName)
	{
		string pathForLibrary = GetPathForLibrary(libraryName);
		bool flag = pathForLibrary == null;
		string result = pathForLibrary;
		if (!flag)
		{
			SystemDynamicLibrary instance = SystemDynamicLibrary.Instance;
			IntPtr intPtr = SystemDynamicLibrary.DLLH_load_library_at_path(instance.DLLHContex, pathForLibrary);
			if (intPtr == (IntPtr)0)
			{
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				string text = default;
				string text2 = default;
				string message = text + pathForLibrary + text2;
				// not recovered: Method not found @18338E0
				Win32Exception ex = new Win32Exception(message);
				// not recovered: Method not found @18338E0
				return (DLLHandle)(object)new ArgumentNullException();
			}
			// not recovered: Unmanaged memory load: [3CE1530]
			object obj = 0;
			DLLHandle dLLHandle = new DLLHandle(intPtr);
			result = (string)(object)dLLHandle;
		}
		return (DLLHandle)(object)result;
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1BDCCA0", Offset = "0x1BD8CA0", Length = "0x34")]
	public DLLHandle(IntPtr intPtr)
		: base(intPtr, ownsHandle: true)
	{
		handle = intPtr;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1BDCCD4", Offset = "0x1BD8CD4", Length = "0x40")]
	protected override bool ReleaseHandle()
	{
		bool result;
		if (handle != (IntPtr)0)
		{
			SystemDynamicLibrary instance = SystemDynamicLibrary.Instance;
			if (instance == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			result = SystemDynamicLibrary.DLLH_unload_library_at_path(instance.DLLHContex, handle);
			handle = (IntPtr)0;
		}
		else
		{
			result = true;
		}
		return result;
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1BDCD1C", Offset = "0x1BD8D1C", Length = "0x8")]
	public Delegate LoadFunctionAsDelegate(Type functionType, string functionName)
	{
		return LoadFunctionAsDelegate(handle, functionType, functionName);
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x1BDCE7C", Offset = "0x1BD8E7C", Length = "0x34")]
	public IntPtr LoadFunctionAsIntPtr(string functionName)
	{
		SystemDynamicLibrary instance = SystemDynamicLibrary.Instance;
		if (instance != null)
		{
			return SystemDynamicLibrary.DLLH_load_function_with_name(instance.DLLHContex, handle, functionName);
		}
		NullReferenceException ex = new NullReferenceException();
		return (IntPtr)ex;
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x1BDCEB8", Offset = "0x1BD8EB8", Length = "0x8")]
	public void ConfigureFromLibraryDelegateFieldOnClassWithFunctionName(Type clazz, Type delegateType, string functionName)
	{
		ConfigureFromLibraryDelegateFieldOnClassWithFunctionName(handle, clazz, delegateType, functionName);
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x1BDCEC0", Offset = "0x1BD8EC0", Length = "0x54")]
	private static void ConfigureFromLibraryDelegateFieldOnClassWithFunctionName(IntPtr libraryHandle, Type clazz, Type delegateType, string functionName)
	{
		Delegate value = LoadFunctionAsDelegate(libraryHandle, delegateType, functionName);
		FieldInfo field = clazz.GetField(functionName);
		field.SetValue(null, value);
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x1BDCD24", Offset = "0x1BD8D24", Length = "0x158")]
	public static Delegate LoadFunctionAsDelegate(IntPtr libraryHandle, Type functionType, string functionName)
	{
		string text3 = default;
		Exception ex3;
		string text;
		Type type2;
		if (libraryHandle != (IntPtr)0)
		{
			Type type = default;
			bool flag = type == null;
			bool flag2 = !flag;
			object obj = !flag2;
			string text2;
			if (obj == null)
			{
				SystemDynamicLibrary instance = SystemDynamicLibrary.Instance;
				bool flag3 = instance == null;
				text = null;
				type2 = null;
				text2 = text3;
				if (!flag3)
				{
					IntPtr intPtr = SystemDynamicLibrary.DLLH_load_function_with_name(instance.DLLHContex, libraryHandle, text3);
					bool flag4 = intPtr == (IntPtr)0;
					type2 = (Type)(nint)libraryHandle;
					text2 = text3;
					if (!flag4)
					{
						return Marshal.GetDelegateForFunctionPointer(intPtr, type);
					}
					// not recovered: Method not found @18338E0
					string text4 = default;
					string message = text4 + text2;
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj2 = 0;
					Exception ex = new Exception(message);
					// not recovered: Method not found @18338E0
					return (Delegate)(object)new ArgumentNullException();
				}
				goto IL_0186;
			}
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj3 = 0;
			Exception ex2 = null;
			// not recovered: Unmanaged memory load: [3CE1560]
			object obj4 = 0;
			string text5 = null;
			ex3 = ex2;
			text2 = text3;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj5 = 0;
			Exception ex4 = null;
			// not recovered: Unmanaged memory load: [3CE1558]
			object obj4 = 0;
			string text5 = text3;
			ex3 = ex4;
		}
		// not recovered: Method not found @18338E0
		string message2 = default;
		ex3._002Ector(message2);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex5 = new ArgumentNullException();
		text = null;
		Type type3 = default;
		type2 = type3;
		goto IL_0186;
		IL_0186:
		throw new NullReferenceException();
	}
}
