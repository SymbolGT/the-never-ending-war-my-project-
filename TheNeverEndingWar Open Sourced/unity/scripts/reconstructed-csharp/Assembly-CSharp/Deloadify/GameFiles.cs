using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000253")]
internal static class GameFiles
{
	[Token(Token = "0x4001818")]
	private const int Chunk = 1048576;

	[Token(Token = "0x17000276")]
	public static string Folder
	{
		[Token(Token = "0x6001303")]
		[Address(RVA = "0x1A73680", Offset = "0x1A6F680", Length = "0xCC")]
		get
		{
			string persistentDataPath = Application.persistentDataPath;
			if (persistentDataPath != null)
			{
				// not recovered: Unmanaged memory load: [3CD8A68]
				object oldValue = 0;
				// not recovered: Unmanaged memory load: [3CD8A70]
				object newValue = 0;
				string text = persistentDataPath.Replace((string)oldValue, (string)newValue);
				if (text != null)
				{
					// not recovered: Unmanaged memory load: [3CD8A60]
					object oldValue2 = 0;
					// not recovered: Unmanaged memory load: [3CD4A78]
					object newValue2 = 0;
					return text.Replace((string)oldValue2, (string)newValue2);
				}
			}
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x6001304")]
	[Address(RVA = "0x1A7374C", Offset = "0x1A6F74C", Length = "0x1A8")]
	public static List<FileCheck> Check(string _1, int[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD8A78]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		if (_2 != null)
		{
			if (_1 == null)
			{
				goto IL_02f3;
			}
			// not recovered: Unmanaged memory load: [3CD8A70]
			object value = 0;
			if (_1.Contains((string)value) && Directory.Exists(_1))
			{
				// not recovered: Unmanaged memory load: [3CD8A90]
				object searchPattern = 0;
				string[] files = Directory.GetFiles(_1, (string)searchPattern);
				if (files == null)
				{
					goto IL_02f3;
				}
				if (files.Length >= 1)
				{
					object obj2 = files.Length & 0xFFFFFFFFL;
					// not recovered: Unmanaged memory load: [3CD8A88]
					object obj3 = 0;
					object obj4 = files + 32;
					object obj5 = 0;
					object obj6 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
						object obj7 = !flag;
						if (obj7 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v73 @ X24_v5+v193 @ X22_v7*8]
						FileCheck fileCheck = Read((string)0, _2);
						if (list != null)
						{
							System.__Canon[] items = list._items;
							object obj8 = obj3;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag2 = list._size < items.Length;
								object obj9 = !flag2;
								if (obj9 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag3 = list._size < items.Length;
									object obj10 = !flag3;
									if (obj10 != null)
									{
										break;
									}
									object obj11 = list._items + list._size;
									object obj12 = obj11 + 32;
									obj12 = fileCheck;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v155 @ X9_v5+38]
									object obj13 = 0;
									// not recovered: Unmanaged memory load: [v285 @ X8_v16+58]
									obj5 = 0;
									list.AddWithResize((System.__Canon)(object)fileCheck);
								}
								obj2 = files.Length;
								obj6++;
								if ((nint)obj6 < files.Length)
								{
									continue;
								}
								goto IL_02ee;
							}
						}
						goto IL_02f3;
					}
					goto IL_0301;
				}
			}
		}
		goto IL_02ee;
		IL_02f3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0301;
		IL_02ee:
		return (List<FileCheck>)(object)list;
		IL_0301:
		return (List<FileCheck>)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001305")]
	[Address(RVA = "0x1A738F4", Offset = "0x1A6F8F4", Length = "0x65C")]
	private unsafe static FileCheck Read(string _1, int[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD8A98]
		object obj = 0;
		FileCheck fileCheck = new FileCheck();
		string fileName = Path.GetFileName(_1);
		bool flag = fileCheck == null;
		System.__Canon _Canon = null;
		string text = _1;
		if (flag)
		{
			goto IL_0d9b;
		}
		object obj2 = fileCheck + 16;
		obj2 = fileName;
		// not recovered: Method not found @1833880
		FileStream fileStream = File.OpenRead(_1);
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj3 = 0;
		SHA256 sHA = SHA256.Create();
		bool flag2 = fileStream == null;
		_Canon = null;
		if (flag2)
		{
			goto IL_098c;
		}
		nint num = (nint)fileStream;
		// not recovered: Unmanaged memory load: [v295 @ X8_v55 (Il2CppClass<System.IO.FileStream>)+1E8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v295 @ X8_v55 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
		long num3 = default;
		nint num2 = (nint)(num3 + 1048575);
		nint num4 = (nint)(num3 + 2097150);
		fileCheck.size = num3;
		bool flag3 = num2 < 0;
		object obj4 = num2 ^ num2;
		object obj5 = num2 & obj4;
		bool flag4 = (nint)obj5 < 0;
		bool flag5 = flag3 == flag4;
		object obj6 = !flag5;
		object obj7 = ~obj6;
		nint num5 = ((obj7 != null) ? num2 : num4);
		bool flag6 = num4 < 2097151;
		object obj8 = !flag6;
		object obj9;
		OutOfMemoryException ex;
		object obj10;
		HashAlgorithm hashAlgorithm = default;
		object obj11;
		OutOfMemoryException ex2;
		object obj12;
		FileCheck result;
		nint num8 = default;
		if (obj8 == null)
		{
			int num6 = 2097151;
			obj9 = 0;
			ex = null;
			obj10 = (object)(&hashAlgorithm);
			obj11 = 0;
			ex2 = null;
			obj12 = 3;
			result = fileCheck;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj13 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag7 = _2 == null;
			int num6 = 2097151;
			obj9 = 0;
			ex = null;
			obj10 = (object)(&hashAlgorithm);
			obj11 = 0;
			ex2 = null;
			_Canon = (System.__Canon)1048576;
			if (flag7)
			{
				goto IL_09f8;
			}
			if (_2.Length >= 1)
			{
				object obj14 = num5 >> 20;
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj15 = 0;
				object obj16 = _2.Length & 0xFFFFFFFFL;
				object obj17 = _2 + 32;
				object obj18 = 0;
				object obj19 = 0;
				num6 = 2097151;
				_Canon = (System.__Canon)1048576;
				int num9;
				byte[] array = default;
				string text2;
				object obj28;
				int num10;
				while (true)
				{
					bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16);
					object obj20 = !flag8;
					if (obj20 == null)
					{
						bool flag9 = fileStream == null;
						int num7 = (int)num8;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [v770 @ X24_v7+v771 @ X25_v7*4]
							object obj21 = 0 / obj14;
							object obj22 = obj21 * obj14;
							// not recovered: Unmanaged memory load: [v770 @ X24_v7+v771 @ X25_v7*4]
							object obj23 = 0 - obj22;
							num4 = (nint)fileStream;
							// not recovered: Unmanaged memory load: [v1006 @ X9_v48 (Il2CppClass<System.IO.FileStream>)+208]
							num8 = 0;
							object obj24 = obj23 << 20;
							// not recovered: Indirect call: [v1006 @ X9_v48 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
							List<System.__Canon> hashes = (List<System.__Canon>)(object)fileCheck.hashes;
							num9 = Fill(fileStream, array);
							bool flag10 = hashAlgorithm == null;
							_Canon = (System.__Canon)(object)array;
							if (flag10)
							{
								goto IL_0962;
							}
							byte[] inArray = hashAlgorithm.ComputeHash(array, 0, num9);
							bool flag11 = obj19 == null;
							object obj25 = !flag11;
							if (obj25 == null)
							{
								obj19 = 1;
							}
							text2 = Convert.ToBase64String(inArray);
							if (fileCheck.hashes != null)
							{
								System.__Canon[] items = hashes._items;
								num4 = (nint)obj15;
								num6 = hashes._version + 1;
								hashes._version = num6;
								if (hashes._items != null)
								{
									num6 = hashes._size;
									bool flag12 = hashes._size < items.Length;
									object obj26 = !flag12;
									if (obj26 == null)
									{
										int size = hashes._size + 1;
										hashes._size = size;
										num4 = items.Length;
										bool flag13 = hashes._size < items.Length;
										object obj27 = !flag13;
										obj28 = 0;
										num10 = num9;
										num8 = unchecked((nint)null);
										_Canon = (System.__Canon)(object)text2;
										if (obj27 != null)
										{
											goto IL_097e;
										}
										object obj29 = hashes._items + hashes._size;
										object obj30 = obj29 + 32;
										obj30 = text2;
										// not recovered: Method not found @1833880
										num8 = unchecked((nint)null);
									}
									else
									{
										// not recovered: Unmanaged memory load: [v1006 @ X9_v48 (Il2CppClass<System.IO.FileStream>)+38]
										object obj31 = 0;
										// not recovered: Unmanaged memory load: [v1371 @ X8_v75+58]
										num8 = 0;
										((List<System.__Canon>)(object)fileCheck.hashes).AddWithResize((System.__Canon)(object)text2);
									}
									obj16 = _2.Length;
									obj18++;
									bool flag14 = (nint)obj18 < _2.Length;
									obj28 = 0;
									num10 = num9;
									_Canon = (System.__Canon)(object)text2;
									if (!flag14)
									{
										break;
									}
									continue;
								}
							}
							NullReferenceException ex3 = new NullReferenceException();
							obj28 = 0;
							num10 = num9;
							num7 = 0;
							_Canon = (System.__Canon)(object)text2;
						}
						NullReferenceException ex4 = new NullReferenceException();
						num8 = num7;
						goto IL_0962;
					}
					goto IL_0970;
					IL_097e:
					IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
					goto IL_098c;
					IL_0962:
					NullReferenceException ex6 = new NullReferenceException();
					goto IL_0970;
					IL_0970:
					IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
					goto IL_097e;
				}
				obj28 = 0;
				num10 = num9;
				obj9 = 0;
				ex = null;
				obj10 = (object)(&hashAlgorithm);
				obj11 = 0;
				ex2 = null;
				_Canon = (System.__Canon)(object)text2;
				obj12 = 6;
				result = null;
				goto IL_0fad;
			}
			num6 = 2097151;
			obj9 = 0;
			ex = null;
			obj10 = (object)(&hashAlgorithm);
			obj11 = 0;
			ex2 = null;
			_Canon = (System.__Canon)1048576;
			obj12 = 6;
			result = null;
		}
		goto IL_0e5e;
		IL_09db:
		OutOfMemoryException ex8 = new OutOfMemoryException();
		goto IL_09e9;
		IL_0e09:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		FileCheck result2 = default;
		return result2;
		IL_098c:
		NullReferenceException ex9 = new NullReferenceException();
		obj9 = 0;
		ex = null;
		obj10 = (object)(&hashAlgorithm);
		obj11 = 0;
		ex2 = null;
		goto IL_09be;
		IL_0864:
		// not recovered: Method not found @186D9C8
		num8 = unchecked((nint)null);
		goto IL_0f6e;
		IL_09f8:
		NullReferenceException ex10 = new NullReferenceException();
		string text3 = default;
		NullReferenceException ex11;
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
		}
		else
		{
			if ((nint)_Canon != 1)
			{
				// not recovered: Method not found @15D4AE8
				if ((nint)_Canon == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj11 = 1;
				}
				else
				{
					if ((nint)_Canon != 1)
					{
						// not recovered: Method not found @15D4AE8
						bool flag15 = (nint)_Canon != 1;
						ex11 = ex10;
						if (!flag15)
						{
							// not recovered: Method not found @3AE3D70
							nint num11 = (nint)text3;
							bool flag16 = text3 == null;
							text = text3;
							if (!flag16)
							{
								// not recovered: Unmanaged memory load: [3CD4FE8]
								object obj32 = 0;
								object obj33 = num11;
								object obj34 = obj32;
								// not recovered: Unmanaged memory load: [v544 @ X9_v24+128]
								nint num12 = 0;
								// not recovered: Unmanaged memory load: [v554 @ X8_v35+128]
								bool flag17 = num12 < 0;
								object obj35 = !flag17;
								object obj36 = ~obj35;
								text = text3;
								if (obj36 == null)
								{
									// not recovered: Unmanaged memory load: [v544 @ X9_v24+A8]
									nint num13 = 0;
									// not recovered: Unmanaged memory load: [v554 @ X8_v35+128]
									object obj37 = num13 + 0;
									// not recovered: Unmanaged memory load: [v1392 @ X9_v26-8]
									bool flag18 = 0 != (nint)obj34;
									text = text3;
									if (!flag18)
									{
										// not recovered: Method not found @18338E0
										object obj38 = num11;
										// not recovered: Unmanaged memory load: [v1397 @ X8_v36+128]
										nint num14 = 0;
										// not recovered: Unmanaged memory load: [v1433 @ X0_v65+128]
										bool flag19 = num14 < 0;
										object obj39 = !flag19;
										object obj40 = ~obj39;
										object obj42 = default;
										if (obj40 == null)
										{
											// not recovered: Unmanaged memory load: [v1397 @ X8_v36+A8]
											nint num15 = 0;
											// not recovered: Unmanaged memory load: [v1433 @ X0_v65+128]
											object obj41 = num15 + 0;
											// not recovered: Unmanaged memory load: [v1411 @ X8_v44-8]
											if (0 == (nint)obj42)
											{
												goto IL_0d50;
											}
										}
										// not recovered: Method not found @18338E0
										object obj43 = num11;
										// not recovered: Unmanaged memory load: [v555 @ X8_v39+128]
										nint num16 = 0;
										// not recovered: Unmanaged memory load: [v1433 @ X0_v65+128]
										bool flag20 = num16 < 0;
										object obj44 = !flag20;
										object obj45 = ~obj44;
										text = text3;
										if (obj45 == null)
										{
											// not recovered: Unmanaged memory load: [v555 @ X8_v39+A8]
											nint num17 = 0;
											// not recovered: Unmanaged memory load: [v1433 @ X0_v65+128]
											object obj46 = num17 + 0;
											// not recovered: Unmanaged memory load: [v1437 @ X8_v41-8]
											bool flag21 = 0 != (nint)obj42;
											text = text3;
											if (!flag21)
											{
												goto IL_0d50;
											}
										}
									}
								}
							}
							goto IL_0dc2;
						}
						goto IL_0e09;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					object obj47 = default;
					ex2 = (OutOfMemoryException)obj47;
				}
				// not recovered: Unmanaged memory load: [3CD4D08]
				obj3 = 0;
				obj12 = 0;
				result = null;
				goto IL_0f1d;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj48 = default;
			ex = (OutOfMemoryException)obj48;
		}
		obj12 = 0;
		result = null;
		goto IL_0fad;
		IL_1080:
		// not recovered: Method not found @3AE3D80
		goto IL_0e09;
		IL_09be:
		OutOfMemoryException ex12 = new OutOfMemoryException();
		goto IL_09cc;
		IL_0e5e:
		object obj49 = obj10;
		if (obj10 != null)
		{
			object obj50 = obj49;
			// not recovered: Unmanaged memory load: [v870 @ X8_v26+126]
			num4 = 0;
			// not recovered: Unmanaged memory load: [v870 @ X8_v26+126]
			if ((nint)0 == 0)
			{
				goto IL_06ef;
			}
			// not recovered: Unmanaged memory load: [v870 @ X8_v26+90]
			int num18 = (int)((nint)0 + (nint)8);
			int num6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v955 @ X10_v21 (System.Int32)-8]
				if (0 == (nint)obj3)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v870 @ X8_v26+126]
				num4 = -1;
				num6 = num18 + 16;
				bool flag22 = num4 != 1;
				num18 = num6;
				if (flag22)
				{
					continue;
				}
				goto IL_06ef;
			}
			num4 = ((int*)num18)->m_value;
			object obj51 = obj50 + ((int*)num18)->m_value;
			object obj52 = obj51 + 304;
			num6 = num18;
			goto IL_0efe;
		}
		goto IL_1030;
		IL_0f6e:
		// not recovered: Unmanaged memory load: [v1301 @ X0_v37+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v1301 @ X0_v37] (should have been resolved before IL gen)
		goto IL_1058;
		IL_1058:
		bool flag23 = ex2 == null;
		object obj53 = !flag23;
		if (obj53 != null)
		{
			goto IL_09be;
		}
		bool flag24 = obj11 == null;
		object obj54 = !flag24;
		ex12 = ex2;
		if (obj54 == null)
		{
			if ((nint)obj12 == 3)
			{
				return result;
			}
			return fileCheck;
		}
		goto IL_09cc;
		IL_09e9:
		// not recovered: Method not found @186C100
		goto IL_09f8;
		IL_0fad:
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj3 = 0;
		goto IL_0e5e;
		IL_0efe:
		// not recovered: Unmanaged memory load: [v1042 @ X0_v46+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v1042 @ X0_v46] (should have been resolved before IL gen)
		goto IL_1030;
		IL_09cc:
		// not recovered: Method not found @186C100
		goto IL_09db;
		IL_06ef:
		// not recovered: Method not found @186D9C8
		num8 = unchecked((nint)null);
		goto IL_0efe;
		IL_1030:
		bool flag25 = ex == null;
		object obj55 = !flag25;
		if (obj55 != null)
		{
			goto IL_09db;
		}
		bool flag26 = obj9 == null;
		object obj56 = !flag26;
		ex8 = ex;
		if (obj56 != null)
		{
			goto IL_09e9;
		}
		if ((nint)obj12 != 6)
		{
			bool flag27 = obj12 == null;
			object obj57 = !flag27;
			if (obj57 != null)
			{
				goto IL_0f1d;
			}
		}
		obj12 = 7;
		goto IL_0f1d;
		IL_0dc2:
		// not recovered: Method not found @3AE3E10
		object obj58 = text;
		_Canon = (System.__Canon)(61775872 + 568);
		// not recovered: Method not found @3AE3E20
		num8 = unchecked((nint)null);
		NullReferenceException ex13 = default;
		ex11 = ex13;
		goto IL_1080;
		IL_0f1d:
		object obj60 = default;
		object obj59 = (object)(&obj60);
		object obj61 = obj59;
		if (obj59 != null)
		{
			object obj62 = obj61;
			// not recovered: Unmanaged memory load: [v1172 @ X8_v18+126]
			num4 = 0;
			// not recovered: Unmanaged memory load: [v1172 @ X8_v18+126]
			if ((nint)0 == 0)
			{
				goto IL_0864;
			}
			// not recovered: Unmanaged memory load: [v1172 @ X8_v18+90]
			int num19 = (int)((nint)0 + (nint)8);
			int num6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1260 @ X10_v13 (System.Int32)-8]
				if (0 == (nint)obj3)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1172 @ X8_v18+126]
				num4 = -1;
				num6 = num19 + 16;
				bool flag28 = num4 != 1;
				num19 = num6;
				if (flag28)
				{
					continue;
				}
				goto IL_0864;
			}
			num4 = ((int*)num19)->m_value;
			object obj63 = obj62 + ((int*)num19)->m_value;
			object obj64 = obj63 + 304;
			num6 = num19;
			goto IL_0f6e;
		}
		goto IL_1058;
		IL_0d9b:
		ex13 = new NullReferenceException();
		bool flag29 = (nint)_Canon != 1;
		ex11 = ex13;
		if (!flag29)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			goto IL_0dc2;
		}
		goto IL_1080;
		IL_0d50:
		// not recovered: Method not found @3AE3D80
		bool flag30 = fileCheck.hashes == null;
		text = text3;
		if (!flag30)
		{
			// not recovered: Method not found @15D4FB4
			return fileCheck;
		}
		goto IL_0d9b;
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0x1A73F50", Offset = "0x1A6FF50", Length = "0x78")]
	private static int Fill(Stream _1, byte[] _2)
	{
		int num;
		if (_2 != null)
		{
			object obj = _2.Length;
			if (_2.Length < 1)
			{
				num = 0;
				goto IL_00e6;
			}
			num = 0;
			object obj3 = default;
			while (_1 != null)
			{
				nint num2 = (nint)_1;
				object obj2 = obj - num;
				// not recovered: Indirect call: [v100 @ X9_v4 (Il2CppClass<System.IO.Stream>)+350] (should have been resolved before IL gen)
				if (obj3 != null)
				{
					obj = _2.Length;
					num = obj3 + num;
					if (num < _2.Length)
					{
						continue;
					}
				}
				goto IL_00e6;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
		IL_00e6:
		return num;
	}
}
