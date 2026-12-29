using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x2000008")]
public static class FileInfoExtensions
{
	[Token(Token = "0x4000010")]
	private const int ReadBytesBufferSize = 8;

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x1BD2760", Offset = "0x1BCE760", Length = "0x3B0")]
	public unsafe static string ComputeSHA(this FileInfo fileInfo)
	{
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj = 0;
		SHA1 sHA = SHA1.Create();
		bool flag = fileInfo == null;
		FileStream fileStream = null;
		if (flag)
		{
			goto IL_07e9;
		}
		FileStream fileStream2 = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
		bool flag2 = fileStream2 == null;
		object obj2 = 0;
		OutOfMemoryException ex = null;
		object obj3 = (object)(&fileStream);
		fileStream = fileStream2;
		object obj4 = 0;
		FileShare fileShare = FileShare.Read;
		FileAccess fileAccess = FileAccess.Read;
		FileMode fileMode = FileMode.Open;
		object obj5 = 0;
		OutOfMemoryException ex2 = null;
		if (flag2)
		{
			goto IL_0832;
		}
		nint num = (nint)fileStream2;
		// not recovered: Unmanaged memory load: [v207 @ X8_v37 (Il2CppClass<System.IO.FileStream>)+200]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v207 @ X8_v37 (Il2CppClass<System.IO.FileStream>)+208]
		fileAccess = (FileAccess)0;
		// not recovered: Indirect call: [v207 @ X8_v37 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
		bool flag3 = sHA == null;
		obj2 = 0;
		ex = null;
		obj3 = (object)(&fileStream);
		fileStream = fileStream2;
		obj4 = 0;
		fileShare = FileShare.Read;
		fileMode = (FileMode)0;
		obj5 = 0;
		ex2 = null;
		if (flag3)
		{
			goto IL_0840;
		}
		byte[] array = sHA.ComputeHash(fileStream2);
		bool flag4 = array == null;
		obj2 = 0;
		ex = null;
		obj3 = (object)(&fileStream);
		fileStream = fileStream2;
		obj4 = 0;
		fileShare = FileShare.Read;
		fileAccess = (FileAccess)0;
		fileMode = (FileMode)fileStream2;
		obj5 = 0;
		ex2 = null;
		if (flag4)
		{
			goto IL_084e;
		}
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj7 = 0;
		object obj8 = array.Length;
		int capacity = default;
		StringBuilder stringBuilder = new StringBuilder(capacity);
		capacity = array.Length << 1;
		object obj9 = default;
		object obj10 = default;
		object obj12 = default;
		object obj13 = default;
		object obj14 = default;
		nint num2 = default;
		FileShare fileShare2;
		object obj18;
		object obj19;
		object obj20;
		object obj21;
		if (array.Length >= 1)
		{
			// not recovered: Unmanaged memory load: [3CE0DF8]
			obj9 = 0;
			// not recovered: Unmanaged memory load: [3CE0C68]
			obj10 = 0;
			object obj11 = array.Length & 0xFFFFFFFFL;
			obj12 = array + 32;
			obj13 = 0;
			fileShare = FileShare.Read;
			obj14 = null;
			object obj16 = default;
			while (true)
			{
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
				object obj15 = !flag5;
				num2 = capacity;
				if (obj15 == null)
				{
					// not recovered: Method not found @1833988
					object obj17;
					if (stringBuilder != null)
					{
						StringBuilder stringBuilder2 = stringBuilder.AppendFormat((string)obj9, obj16);
						obj11 = array.Length;
						obj13++;
						bool flag6 = (nint)obj13 < array.Length;
						// not recovered: Unmanaged memory load: [v369 @ X25_v1+v493 @ X22_v2]
						obj17 = 0;
						fileShare = FileShare.None;
						obj14 = obj16;
						capacity = (int)obj9;
						if (!flag6)
						{
							break;
						}
						continue;
					}
					NullReferenceException ex3 = new NullReferenceException();
					// not recovered: Unmanaged memory load: [v369 @ X25_v1+v493 @ X22_v2]
					obj17 = 0;
					num2 = (nint)(&obj17);
				}
				IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
				obj2 = 0;
				ex = null;
				obj3 = (object)(&fileStream);
				obj4 = 0;
				goto IL_07e9;
			}
			obj8 = obj13;
			fileShare2 = FileShare.None;
			obj18 = obj16;
		}
		else
		{
			bool flag7 = stringBuilder == null;
			fileShare2 = FileShare.Read;
			obj18 = null;
			obj19 = obj12;
			obj20 = obj10;
			obj21 = obj9;
			obj13 = array.Length;
			obj2 = 0;
			ex = null;
			obj3 = (object)(&fileStream);
			fileStream = fileStream2;
			obj4 = 0;
			fileShare = FileShare.Read;
			fileAccess = (FileAccess)0;
			fileMode = (FileMode)capacity;
			obj5 = 0;
			ex2 = null;
			if (flag7)
			{
				goto IL_0891;
			}
		}
		nint num3 = (nint)stringBuilder;
		// not recovered: Unmanaged memory load: [v567 @ X8_v42 (Il2CppClass<System.Text.StringBuilder>)+160]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v567 @ X8_v42 (Il2CppClass<System.Text.StringBuilder>)+168]
		fileMode = (FileMode)0;
		// not recovered: Indirect call: [v567 @ X8_v42 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
		obj2 = 0;
		ex = null;
		obj3 = (object)(&fileStream);
		obj4 = 0;
		obj5 = 0;
		ex2 = null;
		string text = default;
		string result = text;
		goto IL_0cbc;
		IL_0840:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_084e;
		IL_084e:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_085c;
		IL_0891:
		NullReferenceException ex7 = new NullReferenceException();
		object obj22;
		object obj23 = default;
		FileMode fileMode2;
		object obj24;
		object obj25 = default;
		object obj26;
		object obj27;
		OutOfMemoryException ex8;
		object obj28;
		FileAccess fileAccess2;
		FileMode fileMode3;
		object obj29;
		OutOfMemoryException ex9;
		FileMode fileMode4 = default;
		if (fileMode == FileMode.Create)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if (fileMode != FileMode.CreateNew)
			{
				// not recovered: Method not found @15D4AE8
				if (fileMode == FileMode.Create)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj22 = obj23;
					fileMode2 = fileMode;
					obj24 = obj25;
					obj8 = obj13;
					obj26 = obj6;
					obj27 = obj2;
					ex8 = ex;
					obj28 = obj4;
					fileShare2 = fileShare;
					fileAccess2 = fileAccess;
					fileMode3 = fileMode;
					obj29 = 1;
					ex9 = ex2;
					result = null;
				}
				else
				{
					if (fileMode != FileMode.CreateNew)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						string result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj22 = obj23;
					fileMode2 = fileMode;
					obj24 = obj25;
					obj8 = obj13;
					obj26 = obj6;
					obj27 = obj2;
					ex8 = ex;
					obj28 = obj4;
					fileShare2 = fileShare;
					fileAccess2 = fileAccess;
					fileMode3 = fileMode;
					obj29 = obj5;
					object obj30 = default;
					ex9 = (OutOfMemoryException)obj30;
					result = null;
				}
				goto IL_05c0;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			fileMode4 = fileMode;
			object obj31 = default;
			ex = (OutOfMemoryException)obj31;
		}
		obj12 = obj19;
		obj10 = obj20;
		obj9 = obj21;
		obj8 = obj13;
		fileShare2 = fileShare;
		obj18 = fileAccess;
		result = null;
		goto IL_0cbc;
		IL_04c0:
		// not recovered: Method not found @186D9C8
		fileAccess = (FileAccess)0;
		goto IL_0b7b;
		IL_085c:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		goto IL_086a;
		IL_0b0f:
		bool flag8 = ex == null;
		object obj32 = !flag8;
		obj13 = obj8;
		fileShare = fileShare2;
		if (obj32 != null)
		{
			goto IL_085c;
		}
		bool flag9 = obj2 == null;
		object obj33 = !flag9;
		obj22 = obj23;
		fileMode2 = fileMode4;
		obj24 = obj25;
		obj19 = obj12;
		obj20 = obj10;
		obj21 = obj9;
		obj26 = obj6;
		obj27 = obj2;
		ex8 = ex;
		obj28 = obj4;
		fileAccess2 = fileAccess;
		fileMode3 = fileMode;
		obj29 = obj5;
		ex9 = ex2;
		obj13 = obj8;
		fileShare = fileShare2;
		ex10 = ex;
		if (obj33 == null)
		{
			goto IL_05c0;
		}
		goto IL_086a;
		IL_05c0:
		object obj35 = default;
		object obj34 = (object)(&obj35);
		object obj36 = obj34;
		bool flag10 = obj34 == null;
		num2 = (nint)fileMode3;
		if (flag10)
		{
			goto IL_0b9a;
		}
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [v780 @ X8_v32+126]
		obj26 = 0;
		// not recovered: Unmanaged memory load: [v780 @ X8_v32+126]
		if ((nint)0 == 0)
		{
			goto IL_0699;
		}
		// not recovered: Unmanaged memory load: [v780 @ X8_v32+90]
		object obj38 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v842 @ X10_v23-8]
			obj22 = 0;
			// not recovered: Unmanaged memory load: [v842 @ X10_v23-8]
			if (0 == (nint)obj)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v780 @ X8_v32+126]
			obj26 = -1;
			obj24 = obj38 + 16;
			bool flag11 = (nint)obj26 != 1;
			obj38 = obj24;
			if (flag11)
			{
				continue;
			}
			goto IL_0699;
		}
		obj26 = obj38;
		object obj39 = obj37 + obj38;
		object obj40 = obj39 + 304;
		obj24 = obj38;
		goto IL_0c6e;
		IL_0699:
		// not recovered: Method not found @186D9C8
		fileAccess2 = (FileAccess)0;
		goto IL_0c6e;
		IL_0c6e:
		// not recovered: Unmanaged memory load: [v877 @ X0_v55+8]
		num2 = 0;
		// not recovered: Indirect call: [v877 @ X0_v55] (should have been resolved before IL gen)
		goto IL_0b9a;
		IL_080d:
		OutOfMemoryException ex11 = new OutOfMemoryException();
		fileMode = (FileMode)num2;
		goto IL_0823;
		IL_07e9:
		NullReferenceException ex12 = new NullReferenceException();
		fileAccess = (FileAccess)obj14;
		obj5 = 0;
		ex2 = null;
		goto IL_080d;
		IL_0b9a:
		bool flag12 = ex9 == null;
		object obj41 = !flag12;
		obj23 = obj22;
		fileMode4 = fileMode2;
		obj25 = obj24;
		obj12 = obj19;
		obj10 = obj20;
		obj9 = obj21;
		obj13 = obj8;
		obj6 = obj26;
		obj2 = obj27;
		ex = ex8;
		obj4 = obj28;
		fileShare = fileShare2;
		fileAccess = fileAccess2;
		obj5 = obj29;
		ex2 = ex9;
		if (obj41 != null)
		{
			goto IL_080d;
		}
		bool flag13 = obj29 == null;
		object obj42 = !flag13;
		obj23 = obj22;
		fileMode4 = fileMode2;
		obj25 = obj24;
		obj12 = obj19;
		obj10 = obj20;
		obj9 = obj21;
		obj13 = obj8;
		obj6 = obj26;
		obj2 = obj27;
		ex = ex8;
		obj4 = obj28;
		fileShare = fileShare2;
		fileAccess = fileAccess2;
		fileMode = (FileMode)num2;
		obj5 = obj29;
		ex2 = ex9;
		ex11 = ex9;
		if (obj42 == null)
		{
			return result;
		}
		goto IL_0823;
		IL_086a:
		// not recovered: Method not found @186C100
		obj19 = obj12;
		obj20 = obj10;
		obj21 = obj9;
		goto IL_0891;
		IL_0b7b:
		// not recovered: Unmanaged memory load: [v777 @ X0_v7+8]
		fileMode = (FileMode)0;
		// not recovered: Indirect call: [v777 @ X0_v7] (should have been resolved before IL gen)
		goto IL_0b0f;
		IL_0cbc:
		object obj43 = obj3;
		bool flag14 = obj3 == null;
		fileAccess = (FileAccess)obj18;
		if (flag14)
		{
			goto IL_0b0f;
		}
		object obj44 = obj43;
		// not recovered: Unmanaged memory load: [v638 @ X8_v8+126]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v638 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_04c0;
		}
		// not recovered: Unmanaged memory load: [v638 @ X8_v8+90]
		object obj45 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v707 @ X10_v7-8]
			obj23 = 0;
			// not recovered: Unmanaged memory load: [v707 @ X10_v7-8]
			if (0 == (nint)obj)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v638 @ X8_v8+126]
			obj6 = -1;
			obj25 = obj45 + 16;
			bool flag15 = (nint)obj6 != 1;
			obj45 = obj25;
			if (flag15)
			{
				continue;
			}
			goto IL_04c0;
		}
		obj6 = obj45;
		object obj46 = obj44 + obj45;
		object obj47 = obj46 + 304;
		obj25 = obj45;
		fileAccess = (FileAccess)obj18;
		goto IL_0b7b;
		IL_0823:
		// not recovered: Method not found @186C100
		goto IL_0832;
		IL_0832:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_0840;
	}

	[Conditional("ENABLE_FILEINFO_EXTENSIONS_DEBUG")]
	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1BD2B10", Offset = "0x1BCEB10", Length = "0x18C")]
	private static void LogInequalityReason(FileInfo one, FileInfo two, string reason)
	{
		// not recovered: Unmanaged memory load: [3CE0E00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj2 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		string value = (string)obj + reason;
		StringBuilder stringBuilder2 = stringBuilder.AppendLine(value);
		// not recovered: Unmanaged memory load: [3CE0E10]
		object obj3 = 0;
		nint num = (nint)one;
		// not recovered: Unmanaged memory load: [3CE0E18]
		object obj4 = 0;
		// not recovered: Indirect call: [v95 @ X8_v6 (Il2CppClass<System.IO.FileInfo>)+1B0] (should have been resolved before IL gen)
		string text = default;
		string value2 = (string)obj3 + text + (string)obj4;
		StringBuilder stringBuilder3 = stringBuilder.AppendLine(value2);
		// not recovered: Unmanaged memory load: [3CE0E08]
		object obj5 = 0;
		nint num2 = (nint)two;
		// not recovered: Indirect call: [v133 @ X8_v8 (Il2CppClass<System.IO.FileInfo>)+1B0] (should have been resolved before IL gen)
		string text2 = default;
		string value3 = (string)obj5 + text2 + (string)obj4;
		StringBuilder stringBuilder4 = stringBuilder.AppendLine(value3);
		nint num3 = (nint)stringBuilder;
		// not recovered: Indirect call: [v146 @ X8_v10 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
		object message = default;
		Debug.Log(message);
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x1BD2C9C", Offset = "0x1BCEC9C", Length = "0x470")]
	public unsafe static bool AreContentsSemanticallyEqual(this FileInfo fileInfo, FileInfo other)
	{
		bool flag = fileInfo == null;
		FileInfo fileInfo2 = other;
		object obj = default;
		double num7 = default;
		double num8 = default;
		object obj15 = default;
		nint num9 = default;
		object obj17 = default;
		double num12 = default;
		object obj20 = default;
		OutOfMemoryException ex = default;
		object obj21 = default;
		object obj22 = default;
		object obj23 = default;
		object obj24 = default;
		object obj25 = default;
		FileStream fileStream3 = default;
		bool result;
		if (!flag)
		{
			nint num = (nint)fileInfo;
			// not recovered: Unmanaged memory load: [v46 @ X8_v32 (Il2CppClass<System.IO.FileInfo>)+1D0]
			obj = 0;
			// not recovered: Unmanaged memory load: [v46 @ X8_v32 (Il2CppClass<System.IO.FileInfo>)+1D8]
			fileInfo2 = (FileInfo)0;
			// not recovered: Indirect call: [v46 @ X8_v32 (Il2CppClass<System.IO.FileInfo>)+1D0] (should have been resolved before IL gen)
			if (other != null)
			{
				nint num2 = (nint)other;
				// not recovered: Indirect call: [v61 @ X8_v33 (Il2CppClass<System.IO.FileInfo>)+1D0] (should have been resolved before IL gen)
				object obj3 = default;
				object obj4 = default;
				object obj2 = obj3 ^ obj4;
				object obj5 = obj2 & 1;
				bool flag2 = obj5 == null;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					nint num3 = (nint)fileInfo;
					// not recovered: Indirect call: [v149 @ X8_v36 (Il2CppClass<System.IO.FileInfo>)+1D0] (should have been resolved before IL gen)
					object obj8 = default;
					object obj7 = obj8 & 1;
					bool flag3 = obj7 == null;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						nint num4 = (nint)other;
						// not recovered: Indirect call: [v229 @ X8_v50 (Il2CppClass<System.IO.FileInfo>)+1D0] (should have been resolved before IL gen)
						object obj11 = default;
						object obj10 = obj11 & 1;
						if (obj10 == null)
						{
							goto IL_01c3;
						}
					}
					long length = fileInfo.Length;
					long length2 = other.Length;
					if (length == length2)
					{
						nint num5 = (nint)fileInfo;
						// not recovered: Indirect call: [v434 @ X8_v39 (Il2CppClass<System.IO.FileInfo>)+1B0] (should have been resolved before IL gen)
						nint num6 = (nint)other;
						// not recovered: Indirect call: [v339 @ X8_v40 (Il2CppClass<System.IO.FileInfo>)+1B0] (should have been resolved before IL gen)
						string a = default;
						string b = default;
						if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
						{
							goto IL_01c3;
						}
						long length3 = fileInfo.Length;
						// not recovered: Unmanaged memory load: [3CD47E8]
						object obj12 = 0;
						object obj13 = obj12;
						// not recovered: Unmanaged memory load: [v575 @ X8_v43+DC]
						obj = 0;
						FileStream fileStream = fileInfo.OpenRead();
						FileStream fileStream2 = other.OpenRead();
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj14 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unknown call target operand: "SzArrayNew"
						num7 = (double)length3 * 0.125;
						bool flag4 = num7 < 1.0;
						num8 = num7;
						obj15 = 0;
						num9 = 5;
						fileInfo2 = (FileInfo)8;
						if (flag4)
						{
							goto IL_0583;
						}
						object obj16 = obj17;
						double num10 = num7;
						object obj18 = 0;
						nint num11 = 5;
						FileInfo fileInfo3 = (FileInfo)8;
						// not recovered: Unmanaged memory load: [v575 @ X8_v43+DC]
						object obj19 = 0;
						FileInfo fileInfo4 = default;
						object obj27 = default;
						object obj28 = default;
						FileInfo fileInfo5 = default;
						while (true)
						{
							bool flag5 = fileStream == null;
							obj17 = obj16;
							num8 = num10;
							num12 = 0.125;
							obj20 = 0;
							ex = null;
							obj21 = (object)(&obj22);
							obj23 = 0;
							obj24 = 0;
							obj25 = (object)(&fileStream3);
							fileStream3 = fileStream;
							obj15 = obj18;
							num9 = num11;
							fileInfo2 = fileInfo3;
							obj = obj19;
							if (flag5)
							{
								break;
							}
							nint num13 = (nint)fileStream;
							// not recovered: Unmanaged memory load: [v223 @ X8_v48 (Il2CppClass<System.IO.FileStream>)+350]
							obj = 0;
							// not recovered: Unmanaged memory load: [v223 @ X8_v48 (Il2CppClass<System.IO.FileStream>)+358]
							obj17 = 0;
							// not recovered: Indirect call: [v223 @ X8_v48 (Il2CppClass<System.IO.FileStream>)+350] (should have been resolved before IL gen)
							bool flag6 = obj22 == null;
							num8 = num10;
							num12 = 0.125;
							obj20 = 0;
							ex = null;
							obj21 = (object)(&obj22);
							obj23 = 0;
							obj24 = 0;
							obj25 = (object)(&fileStream3);
							fileStream3 = fileStream;
							obj15 = 8;
							num9 = unchecked((nint)null);
							fileInfo2 = fileInfo4;
							if (flag6)
							{
								goto IL_05f8;
							}
							object obj26 = obj22;
							// not recovered: Unmanaged memory load: [v556 @ X8_v49+350]
							obj = 0;
							// not recovered: Unmanaged memory load: [v556 @ X8_v49+358]
							obj17 = 0;
							// not recovered: Indirect call: [v556 @ X8_v49+350] (should have been resolved before IL gen)
							bool flag7 = obj27 != obj28;
							num8 = num10;
							num12 = 0.125;
							obj20 = 0;
							ex = null;
							obj21 = (object)(&obj22);
							obj23 = 0;
							obj24 = 0;
							obj25 = (object)(&fileStream3);
							fileStream3 = fileStream;
							obj15 = 8;
							num9 = unchecked((nint)null);
							fileInfo2 = fileInfo5;
							if (!flag7)
							{
								long num14 = BitConverter.ToInt64((byte[])(object)fileInfo4, 0);
								long num15 = BitConverter.ToInt64((byte[])(object)fileInfo5, 0);
								bool flag8 = num14 != num15;
								num8 = num10;
								num12 = 0.125;
								obj20 = 0;
								ex = null;
								obj21 = (object)(&obj22);
								obj23 = 0;
								obj24 = 0;
								obj25 = (object)(&fileStream3);
								fileStream3 = fileStream;
								obj15 = 8;
								num9 = unchecked((nint)null);
								fileInfo2 = null;
								if (!flag8)
								{
									num8 = num10 - 1.0;
									bool flag9 = num8 != 1.0;
									obj15 = 8;
									num9 = unchecked((nint)null);
									fileInfo2 = null;
									// not recovered: Unmanaged memory load: [v556 @ X8_v49+358]
									obj16 = 0;
									num10 = num8;
									obj18 = 8;
									num11 = unchecked((nint)null);
									fileInfo3 = null;
									// not recovered: Unmanaged memory load: [v556 @ X8_v49+350]
									obj19 = 0;
									if (flag9)
									{
										continue;
									}
									goto IL_0583;
								}
							}
							goto IL_069e;
						}
						goto IL_05ea;
					}
				}
				result = false;
				goto IL_0b56;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		obj22 = 0;
		fileStream3 = null;
		goto IL_05ea;
		IL_0cd0:
		// not recovered: Unmanaged memory load: [v939 @ X0_v37+8]
		fileInfo2 = (FileInfo)0;
		// not recovered: Indirect call: [v939 @ X0_v37] (should have been resolved before IL gen)
		goto IL_0c74;
		IL_091d:
		// not recovered: Method not found @186D9C8
		num9 = unchecked((nint)null);
		goto IL_0cd0;
		IL_069e:
		result = false;
		goto IL_0bed;
		IL_0583:
		num12 = 0.125;
		obj20 = 0;
		ex = null;
		obj21 = (object)(&obj22);
		obj23 = 0;
		obj24 = 0;
		obj25 = (object)(&fileStream3);
		result = true;
		goto IL_0bed;
		IL_0c12:
		// not recovered: Method not found @15D4AE8
		FileInfo fileInfo6;
		if ((nint)fileInfo6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj23 = 1;
			result = false;
		}
		else
		{
			if ((nint)fileInfo6 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj29 = default;
			obj24 = obj29;
			result = false;
		}
		goto IL_0844;
		IL_0bed:
		object obj30 = obj21;
		object obj32 = default;
		object obj34 = default;
		if (obj21 != null)
		{
			object obj31 = obj30;
			// not recovered: Unmanaged memory load: [3CD4D08]
			obj32 = 0;
			// not recovered: Unmanaged memory load: [v644 @ X8_v10+126]
			obj = 0;
			// not recovered: Unmanaged memory load: [v644 @ X8_v10+126]
			if ((nint)0 == 0)
			{
				goto IL_0760;
			}
			// not recovered: Unmanaged memory load: [v644 @ X8_v10+90]
			object obj33 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v778 @ X10_v9-8]
				obj34 = 0;
				// not recovered: Unmanaged memory load: [v778 @ X10_v9-8]
				if (0 == (nint)obj32)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v644 @ X8_v10+126]
				obj = -1;
				obj32 = obj33 + 16;
				bool flag10 = (nint)obj != 1;
				obj33 = obj32;
				if (flag10)
				{
					continue;
				}
				goto IL_0760;
			}
			obj = obj33;
			object obj35 = obj31 + obj33;
			object obj36 = obj35 + 304;
			obj32 = obj33;
			goto IL_0c55;
		}
		goto IL_0d32;
		IL_0b56:
		return result;
		IL_0844:
		object obj37 = obj25;
		if (obj25 == null)
		{
			goto IL_0c74;
		}
		object obj38 = obj37;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj32 = 0;
		// not recovered: Unmanaged memory load: [v832 @ X8_v22+126]
		obj = 0;
		// not recovered: Unmanaged memory load: [v832 @ X8_v22+126]
		if ((nint)0 == 0)
		{
			goto IL_091d;
		}
		// not recovered: Unmanaged memory load: [v832 @ X8_v22+90]
		object obj39 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v913 @ X10_v22-8]
			obj34 = 0;
			// not recovered: Unmanaged memory load: [v913 @ X10_v22-8]
			if (0 == (nint)obj32)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v832 @ X8_v22+126]
			obj = -1;
			obj32 = obj39 + 16;
			bool flag11 = (nint)obj != 1;
			obj39 = obj32;
			if (flag11)
			{
				continue;
			}
			goto IL_091d;
		}
		obj = obj39;
		object obj40 = obj38 + obj39;
		object obj41 = obj40 + 304;
		obj32 = obj39;
		goto IL_0cd0;
		IL_0c74:
		bool flag12 = obj24 == null;
		object obj42 = !flag12;
		if (obj42 == null)
		{
			if (obj23 == null)
			{
				goto IL_0b56;
			}
			// not recovered: Method not found @186C100
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_099b;
		IL_0a19:
		// not recovered: Method not found @186C100
		object obj43;
		obj34 = obj43;
		object obj44;
		obj32 = obj44;
		object obj45;
		obj17 = obj45;
		double num16;
		num8 = num16;
		double num17;
		num12 = num17;
		double num18;
		num7 = num18;
		object obj46;
		obj20 = obj46;
		OutOfMemoryException ex4;
		ex = ex4;
		object obj47;
		obj23 = obj47;
		object obj48;
		obj24 = obj48;
		object obj49;
		obj15 = obj49;
		IntPtr intPtr;
		num9 = intPtr;
		FileInfo fileInfo7;
		fileInfo2 = fileInfo7;
		object obj50;
		obj = obj50;
		NullReferenceException ex6 = default;
		NullReferenceException ex5 = ex6;
		fileInfo6 = fileInfo7;
		goto IL_0c12;
		IL_01c3:
		result = true;
		goto IL_0b56;
		IL_05ea:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_05f8;
		IL_099b:
		OutOfMemoryException ex8 = new OutOfMemoryException();
		obj43 = obj34;
		obj44 = obj32;
		obj45 = obj17;
		num16 = num8;
		num17 = num12;
		num18 = num7;
		obj46 = obj20;
		ex4 = ex;
		obj47 = obj23;
		obj48 = obj24;
		obj49 = obj15;
		intPtr = num9;
		fileInfo7 = fileInfo2;
		obj50 = obj;
		goto IL_0a19;
		IL_05f8:
		NullReferenceException ex9 = new NullReferenceException();
		if ((nint)fileInfo2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj20 = 1;
		}
		else
		{
			bool flag13 = (nint)fileInfo2 != 1;
			ex5 = ex9;
			fileInfo6 = fileInfo2;
			if (flag13)
			{
				goto IL_0c12;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj51 = default;
			ex = (OutOfMemoryException)obj51;
		}
		goto IL_069e;
		IL_0c55:
		// not recovered: Unmanaged memory load: [v828 @ X0_v19+8]
		fileInfo2 = (FileInfo)0;
		// not recovered: Indirect call: [v828 @ X0_v19] (should have been resolved before IL gen)
		goto IL_0d32;
		IL_0d32:
		bool flag14 = ex == null;
		object obj52 = !flag14;
		if (obj52 != null)
		{
			goto IL_099b;
		}
		bool flag15 = obj20 == null;
		object obj53 = !flag15;
		obj43 = obj34;
		obj44 = obj32;
		obj45 = obj17;
		num16 = num8;
		num17 = num12;
		num18 = num7;
		obj46 = obj20;
		ex4 = ex;
		obj47 = obj23;
		obj48 = obj24;
		obj49 = obj15;
		intPtr = num9;
		fileInfo7 = fileInfo2;
		obj50 = obj;
		ex8 = ex;
		if (obj53 == null)
		{
			goto IL_0844;
		}
		goto IL_0a19;
		IL_0760:
		// not recovered: Method not found @186D9C8
		num9 = unchecked((nint)null);
		goto IL_0c55;
	}
}
