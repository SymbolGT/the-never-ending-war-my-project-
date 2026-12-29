using System;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200000F")]
public class AndroidFileIOHelper
{
	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1BD35F8", Offset = "0x1BCF5F8", Length = "0x238")]
	public unsafe static bool FileExists(string filePath)
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(filePath);
		bool flag = unityWebRequest == null;
		int num = 0;
		object obj;
		OutOfMemoryException ex;
		string text;
		if (!flag)
		{
			unityWebRequest.timeout = 2;
			bool flag2 = unityWebRequest == null;
			text = null;
			num = 2;
			obj = 0;
			ex = null;
			if (flag2)
			{
				goto IL_0335;
			}
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
			num = 0;
			while (unityWebRequest != null)
			{
				bool isDone = unityWebRequest.isDone;
				bool flag3 = !isDone;
				num = 0;
				if (flag3)
				{
					continue;
				}
				goto IL_00b7;
			}
			NullReferenceException ex2 = new NullReferenceException();
			text = null;
		}
		NullReferenceException ex3 = new NullReferenceException();
		obj = 0;
		ex = null;
		goto IL_0318;
		IL_0335:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0343;
		IL_0343:
		NullReferenceException ex5 = new NullReferenceException();
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj2 = default;
			ex = (OutOfMemoryException)obj2;
		}
		goto IL_01ae;
		IL_0318:
		OutOfMemoryException ex6 = new OutOfMemoryException();
		goto IL_0326;
		IL_0326:
		// not recovered: Method not found @186C100
		goto IL_0335;
		IL_0416:
		object obj4 = default;
		object obj3 = (object)(&obj4);
		object obj5 = obj3;
		object obj8;
		if (obj3 != null)
		{
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v315 @ X8_v8+126]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [v315 @ X8_v8+126]
			if ((nint)0 == 0)
			{
				goto IL_0270;
			}
			// not recovered: Unmanaged memory load: [v315 @ X8_v8+90]
			object obj9 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v399 @ X10_v9-8]
				if (0 == (nint)obj7)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v315 @ X8_v8+126]
				obj8 = -1;
				obj7 = obj9 + 16;
				bool flag4 = (nint)obj8 != 1;
				obj9 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_0270;
			}
			obj8 = obj9;
			object obj10 = obj6 + obj9;
			object obj11 = obj10 + 304;
			obj7 = obj9;
			goto IL_0467;
		}
		goto IL_04a9;
		IL_01ae:
		bool result2 = false;
		goto IL_0416;
		IL_00b7:
		bool flag5 = unityWebRequest == null;
		text = null;
		num = 0;
		obj = 0;
		ex = null;
		if (flag5)
		{
			goto IL_0343;
		}
		UnityWebRequest.Result result3 = unityWebRequest.result;
		if (result3 == UnityWebRequest.Result.Success)
		{
			text = null;
			num = 0;
			obj = 0;
			ex = null;
			result2 = true;
			goto IL_0416;
		}
		// not recovered: Unmanaged memory load: [3CE0E98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [3CE0E90]
		obj8 = 0;
		text = (string)obj8;
		string message = (string)obj12 + filePath + (string)obj8;
		Debug.LogError(message);
		num = 0;
		obj = 0;
		ex = null;
		goto IL_01ae;
		IL_04a9:
		bool flag6 = ex == null;
		object obj13 = !flag6;
		if (obj13 != null)
		{
			goto IL_0318;
		}
		bool flag7 = obj == null;
		object obj14 = !flag7;
		ex6 = ex;
		if (obj14 == null)
		{
			return result2;
		}
		goto IL_0326;
		IL_0467:
		// not recovered: Unmanaged memory load: [v423 @ X0_v8+8]
		num = 0;
		// not recovered: Indirect call: [v423 @ X0_v8] (should have been resolved before IL gen)
		goto IL_04a9;
		IL_0270:
		// not recovered: Method not found @186D9C8
		text = null;
		goto IL_0467;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1BD3830", Offset = "0x1BCF830", Length = "0x1AC")]
	public unsafe static string ReadAllText(string filePath)
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(filePath);
		bool flag = unityWebRequest == null;
		int num = 0;
		object obj2;
		OutOfMemoryException ex;
		object obj;
		if (!flag)
		{
			unityWebRequest.timeout = 2;
			bool flag2 = unityWebRequest == null;
			obj = 0;
			num = 2;
			obj2 = 0;
			ex = null;
			if (flag2)
			{
				goto IL_0279;
			}
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
			num = 0;
			while (unityWebRequest != null)
			{
				bool isDone = unityWebRequest.isDone;
				bool flag3 = !isDone;
				num = 0;
				if (flag3)
				{
					continue;
				}
				goto IL_00bb;
			}
			NullReferenceException ex2 = new NullReferenceException();
			obj = 0;
		}
		NullReferenceException ex3 = new NullReferenceException();
		obj2 = 0;
		ex = null;
		goto IL_025c;
		IL_0279:
		NullReferenceException ex4 = new NullReferenceException();
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj3 = default;
			ex = (OutOfMemoryException)obj3;
		}
		UnityWebRequest unityWebRequest2 = (UnityWebRequest)num;
		string result2 = null;
		goto IL_03e7;
		IL_0359:
		bool flag4 = ex == null;
		object obj4 = !flag4;
		if (obj4 != null)
		{
			goto IL_025c;
		}
		bool flag5 = obj2 == null;
		object obj5 = !flag5;
		OutOfMemoryException ex5 = ex;
		if (obj5 == null)
		{
			return result2;
		}
		goto IL_026a;
		IL_025c:
		ex5 = new OutOfMemoryException();
		goto IL_026a;
		IL_03a5:
		// not recovered: Unmanaged memory load: [v346 @ X0_v8+8]
		num = 0;
		// not recovered: Indirect call: [v346 @ X0_v8] (should have been resolved before IL gen)
		goto IL_0359;
		IL_026a:
		// not recovered: Method not found @186C100
		goto IL_0279;
		IL_01ac:
		// not recovered: Method not found @186D9C8
		obj = 0;
		goto IL_03a5;
		IL_00bb:
		string text = ProcessRequest(filePath, unityWebRequest);
		obj = 0;
		unityWebRequest2 = unityWebRequest;
		obj2 = 0;
		ex = null;
		result2 = text;
		goto IL_03e7;
		IL_03e7:
		object obj7 = default;
		object obj6 = (object)(&obj7);
		object obj8 = obj6;
		bool flag6 = obj6 == null;
		num = (int)unityWebRequest2;
		if (flag6)
		{
			goto IL_0359;
		}
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v241 @ X8_v8+126]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v241 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_01ac;
		}
		// not recovered: Unmanaged memory load: [v241 @ X8_v8+90]
		object obj12 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v332 @ X10_v9-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v241 @ X8_v8+126]
			obj11 = -1;
			obj10 = obj12 + 16;
			bool flag7 = (nint)obj11 != 1;
			obj12 = obj10;
			if (flag7)
			{
				continue;
			}
			goto IL_01ac;
		}
		obj11 = obj12;
		object obj13 = obj9 + obj12;
		object obj14 = obj13 + 304;
		obj10 = obj12;
		goto IL_03a5;
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1BD39DC", Offset = "0x1BCF9DC", Length = "0x384")]
	private static string ProcessRequest(string filePath, UnityWebRequest request)
	{
		bool flag = request == null;
		UnityWebRequest unityWebRequest = request;
		UnityWebRequest unityWebRequest2 = request;
		if (!flag)
		{
			UnityWebRequest.Result result = request.result;
			object obj = result - 2;
			bool flag2 = (nint)obj < 3;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj3 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array = default;
				bool flag3 = array == null;
				unityWebRequest = (UnityWebRequest)7;
				unityWebRequest2 = request;
				if (!flag3)
				{
					bool flag4 = array.Length == 0;
					unityWebRequest = (UnityWebRequest)7;
					unityWebRequest2 = request;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CE0EA8]
						object obj4 = 0;
						unityWebRequest = (UnityWebRequest)obj4;
						object obj5 = array + 32;
						obj5 = obj4;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v200 @ X22_v8-8]
						object obj6 = 0 & 0xFFFFFFFEL;
						bool flag5 = obj6 == null;
						unityWebRequest2 = request;
						if (!flag5)
						{
							object obj7 = array + 40;
							obj7 = filePath;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v210 @ X22_v10-10]
							bool flag6 = (nint)0 < (nint)2;
							object obj8 = !flag6;
							// not recovered: Unmanaged memory load: [v210 @ X22_v10-10]
							object obj9 = -2;
							bool flag7 = obj9 == null;
							object obj10 = ~obj8;
							object obj11 = obj10 | flag7;
							unityWebRequest = (UnityWebRequest)(object)filePath;
							unityWebRequest2 = request;
							if (obj11 == null)
							{
								// not recovered: Unmanaged memory load: [3CE0EB8]
								object obj12 = 0;
								// not recovered: Unmanaged memory load: [3CE0EA0]
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [3CE0EB0]
								object format = 0;
								object obj14 = array + 48;
								obj14 = obj12;
								// not recovered: Method not found @1833880
								UnityWebRequest.Result result2 = request.result;
								// not recovered: Method not found @1833988
								object obj15 = default;
								string text = string.Format((string)format, obj15);
								// not recovered: Unmanaged memory load: [v271 @ X21_v9-18]
								object obj16 = 0 & 0xFFFFFFFCL;
								bool flag8 = obj16 == null;
								nint num = unchecked((nint)null);
								unityWebRequest = (UnityWebRequest)obj15;
								unityWebRequest2 = request;
								if (!flag8)
								{
									object obj17 = array + 56;
									obj17 = text;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v272 @ X21_v11-20]
									bool flag9 = (nint)0 < (nint)4;
									object obj18 = !flag9;
									// not recovered: Unmanaged memory load: [v272 @ X21_v11-20]
									object obj19 = -4;
									bool flag10 = obj19 == null;
									object obj20 = ~obj18;
									object obj21 = obj20 | flag10;
									num = unchecked((nint)null);
									unityWebRequest = (UnityWebRequest)(object)text;
									unityWebRequest2 = request;
									if (obj21 == null)
									{
										// not recovered: Unmanaged memory load: [3CE0E18]
										object obj22 = 0;
										object obj23 = array + 64;
										obj23 = obj22;
										// not recovered: Method not found @1833880
										string error = request.error;
										// not recovered: Unmanaged memory load: [v273 @ X21_v13-28]
										bool flag11 = (nint)0 < (nint)5;
										object obj24 = !flag11;
										// not recovered: Unmanaged memory load: [v273 @ X21_v13-28]
										object obj25 = -5;
										bool flag12 = obj25 == null;
										object obj26 = ~obj24;
										object obj27 = obj26 | flag12;
										num = unchecked((nint)null);
										unityWebRequest = null;
										unityWebRequest2 = request;
										if (obj27 == null)
										{
											unityWebRequest2 = (UnityWebRequest)(array + 72);
											unityWebRequest2 = (UnityWebRequest)(object)error;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v152 @ X19_v2 (UnityEngine.Networking.UnityWebRequest)-30]
											bool flag13 = (nint)0 < (nint)6;
											object obj28 = !flag13;
											// not recovered: Unmanaged memory load: [v152 @ X19_v2 (UnityEngine.Networking.UnityWebRequest)-30]
											object obj29 = -6;
											bool flag14 = obj29 == null;
											object obj30 = ~obj28;
											object obj31 = obj30 | flag14;
											num = unchecked((nint)null);
											unityWebRequest = (UnityWebRequest)(object)error;
											if (obj31 == null)
											{
												// not recovered: Unmanaged memory load: [3CE0EC8]
												object obj32 = 0;
												object obj33 = array + 80;
												obj33 = obj32;
												// not recovered: Method not found @1833880
												string message = string.Concat(array);
												Debug.LogError(message);
												goto IL_0561;
											}
										}
									}
								}
							}
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
				}
			}
			else
			{
				if (result != UnityWebRequest.Result.Success)
				{
					bool flag15 = result == UnityWebRequest.Result.InProgress;
					object obj34 = !flag15;
					unityWebRequest = null;
					unityWebRequest2 = request;
					if (obj34 == null)
					{
						// not recovered: Unmanaged memory load: [3CE0EC0]
						object message2 = 0;
						Debug.LogWarning(message2);
						goto IL_0561;
					}
					// not recovered: Method not found @16023F8
					UnityWebRequest.Result result3 = unityWebRequest2.result;
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @1833988
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					string format2 = default;
					object arg = default;
					object arg2 = default;
					string message3 = string.Format(format2, arg, arg2);
					// not recovered: Method not found @18338E0
					ArgumentException exception = new ArgumentException(message3);
					// not recovered: Method not found @18338E0
					Debug.LogException(exception);
					// not recovered: Method not found @18338E0
					return (string)(object)new ArgumentNullException();
				}
				bool flag16 = request.m_DownloadHandler == null;
				unityWebRequest = null;
				unityWebRequest2 = request;
				if (!flag16)
				{
					return request.m_DownloadHandler.text;
				}
			}
		}
		throw new NullReferenceException();
		IL_0561:
		return null;
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1BD3D60", Offset = "0x1BCFD60", Length = "0x8")]
	public AndroidFileIOHelper()
	{
	}
}
