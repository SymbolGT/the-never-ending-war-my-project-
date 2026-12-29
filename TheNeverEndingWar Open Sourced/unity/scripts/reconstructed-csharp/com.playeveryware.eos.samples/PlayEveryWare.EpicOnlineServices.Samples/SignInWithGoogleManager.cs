using System;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200006B")]
public class SignInWithGoogleManager : MonoBehaviour
{
	[Token(Token = "0x200006C")]
	private class EOSCredentialManagerCallback : AndroidJavaProxy
	{
		[Token(Token = "0x40001D7")]
		[FieldOffset(Offset = "0x20")]
		public AndroidJavaObject loginObject;

		[Token(Token = "0x40001D8")]
		[FieldOffset(Offset = "0x28")]
		public Action<string, string> callback;

		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x1C2BFD8", Offset = "0x1C27FD8", Length = "0x70")]
		public EOSCredentialManagerCallback()
		{
			// not recovered: Unmanaged memory load: [3CE41D0]
			object obj = 0;
			// not recovered: Method not found @3AE3A80
		}

		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x1C2C050", Offset = "0x1C28050", Length = "0x1E8")]
		public void onResult(AndroidJavaObject credentialResponseResult)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			bool flag = array == null;
			string text = (string)1;
			IndexOutOfRangeException ex = default;
			string text2;
			if (!flag)
			{
				bool flag2 = credentialResponseResult == null;
				text = (string)1;
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v109 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v109 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag3)
					{
						goto IL_0315;
					}
				}
				if (array.Length == 0)
				{
					goto IL_02ff;
				}
				object obj2 = array + 32;
				obj2 = credentialResponseResult;
				// not recovered: Method not found @1833880
				bool flag4 = loginObject == null;
				text = (string)(object)credentialResponseResult;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE41F0]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD4F50]
					object obj4 = 0;
					text = (string)obj3;
					loginObject.Call((string)obj3, array);
					object obj5 = obj4;
					Action<string, string> action = callback;
					// not recovered: Unmanaged memory load: [v103 @ X21_v6+38]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v103 @ X21_v6+38]
					bool flag5 = (nint)0 == 0;
					object obj7 = !flag5;
					if (obj7 == null)
					{
						throw new ArgumentNullException();
					}
					object obj8 = obj6;
					bool flag6 = loginObject == null;
					object obj9 = 0;
					nint num2 = (nint)array;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CE41E8]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [3CD4F38]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v82 @ X0_v18+98]
						object obj12 = 0;
						text = (string)obj10;
						obj9 = obj11;
						System.__Canon _Canon = loginObject.Call<System.__Canon>((string)obj10, (object[])obj12);
						object obj13 = obj4;
						// not recovered: Unmanaged memory load: [v104 @ X21_v7+38]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v104 @ X21_v7+38]
						bool flag7 = (nint)0 == 0;
						object obj15 = !flag7;
						if (obj15 == null)
						{
							throw new ArgumentNullException();
						}
						object obj16 = obj14;
						bool flag8 = loginObject == null;
						num2 = (nint)obj12;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [3CE41E0]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v83 @ X0_v23+98]
							object obj18 = 0;
							obj9 = obj11;
							text = (string)obj17;
							System.__Canon _Canon2 = loginObject.Call<System.__Canon>((string)obj17, (object[])obj18);
							bool flag9 = callback == null;
							num2 = (nint)obj18;
							if (!flag9)
							{
								IntPtr method_code = ((Delegate)action).method_code;
								IntPtr method = ((Delegate)action).method;
								IntPtr invoke_impl = ((Delegate)action).invoke_impl;
								// not recovered: Indirect jump: v166 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
							}
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_02ff;
			IL_0315:
			// not recovered: Method not found @1833D8C
			throw new ArgumentNullException();
			IL_02ff:
			ex = new IndexOutOfRangeException();
			text2 = text;
			goto IL_0315;
		}

		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x1C2C238", Offset = "0x1C28238", Length = "0xF0")]
		public void onError(AndroidJavaObject credentialException)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			bool flag = array == null;
			string text = (string)1;
			IndexOutOfRangeException ex = default;
			string text2;
			if (!flag)
			{
				bool flag2 = credentialException == null;
				text = (string)1;
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v69 @ X8_v11 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v69 @ X8_v11 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag3)
					{
						goto IL_0199;
					}
				}
				if (array.Length == 0)
				{
					goto IL_0183;
				}
				object obj2 = array + 32;
				obj2 = credentialException;
				// not recovered: Method not found @1833880
				bool flag4 = loginObject == null;
				text = (string)(object)credentialException;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE41F8]
					object obj3 = 0;
					text = (string)obj3;
					loginObject.Call((string)obj3, array);
					Action<string, string> action = callback;
					if (callback != null)
					{
						IntPtr method_code = ((Delegate)action).method_code;
						IntPtr method = ((Delegate)action).method;
						IntPtr invoke_impl = ((Delegate)action).invoke_impl;
						// not recovered: Indirect jump: v104 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0183;
			IL_0183:
			ex = new IndexOutOfRangeException();
			text2 = text;
			goto IL_0199;
			IL_0199:
			// not recovered: Method not found @1833D8C
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x40001D6")]
	[FieldOffset(Offset = "0x20")]
	private AndroidJavaObject loginObject;

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1C2B854", Offset = "0x1C27854", Length = "0x784")]
	public unsafe void GetGoogleIdToken(Action<string, string> callback)
	{
		// not recovered: Unmanaged memory load: [3CD4F18]
		System.__Canon _Canon = (System.__Canon)0;
		// not recovered: Unmanaged memory load: [3CD4F88]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj2 = 0;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass((string)obj);
		string text = (string)obj;
		object obj3 = default;
		object[] array2;
		AndroidJavaClass androidJavaClass3 = default;
		System.__Canon _Canon5 = default;
		object obj33 = default;
		object obj34 = default;
		object obj35 = default;
		OutOfMemoryException ex8 = default;
		object obj14;
		object obj36 = default;
		OutOfMemoryException ex9 = default;
		object obj16;
		object obj37;
		OutOfMemoryException ex10;
		AndroidJavaClass androidJavaClass5;
		string text7;
		ArgumentNullException ex6 = default;
		object[] array;
		string text6;
		string text4;
		IndexOutOfRangeException ex7 = default;
		NullReferenceException ex4 = default;
		object obj9;
		object obj10;
		object obj13;
		OutOfMemoryException ex;
		object obj15;
		OutOfMemoryException ex2;
		object obj8;
		object obj17;
		OutOfMemoryException ex3;
		string text2;
		AndroidJavaClass androidJavaClass4;
		System.__Canon _Canon3;
		string text3;
		ArgumentNullException ex5 = default;
		string text5;
		if (androidJavaClass != null)
		{
			// not recovered: Unmanaged memory load: [3CD4FD8]
			object fieldName = 0;
			// not recovered: Unmanaged memory load: [3CD4F40]
			obj3 = 0;
			array = (object[])obj3;
			System.__Canon _Canon2 = androidJavaClass.GetStatic<System.__Canon>((string)fieldName);
			if (_Canon2 != null)
			{
				object className = default;
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass((string)className);
				// not recovered: Unmanaged memory load: [3CE41B0]
				className = 0;
				object message;
				if (androidJavaClass2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4F50]
					object obj4 = 0;
					_Canon3 = (System.__Canon)obj4;
					// not recovered: Unmanaged memory load: [v172 @ X22_v21 (System.__Canon)+38]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v172 @ X22_v21 (System.__Canon)+38]
					bool flag = (nint)0 == 0;
					object obj6 = !flag;
					if (obj6 == null)
					{
						throw new ArgumentNullException();
					}
					object obj7 = obj5;
					// not recovered: Unmanaged memory load: [3CE41C8]
					object methodName = 0;
					// not recovered: Unmanaged memory load: [v576 @ X0_v114+98]
					obj8 = 0;
					// not recovered: Unmanaged memory load: [3CD7340]
					obj9 = 0;
					array2 = (object[])obj8;
					obj10 = obj9;
					System.__Canon _Canon4 = androidJavaClass2.CallStatic<System.__Canon>((string)methodName, (object[])obj8);
					object obj11 = this + 32;
					obj11 = _Canon4;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE41A0]
					object obj12 = 0;
					EOSCredentialManagerCallback eOSCredentialManagerCallback = new EOSCredentialManagerCallback();
					eOSCredentialManagerCallback._002Ector();
					bool flag2 = eOSCredentialManagerCallback == null;
					obj13 = 0;
					ex = null;
					obj14 = (object)(&androidJavaClass3);
					androidJavaClass3 = androidJavaClass2;
					obj15 = 0;
					ex2 = null;
					obj16 = (object)(&_Canon5);
					_Canon5 = _Canon2;
					obj17 = 0;
					ex3 = null;
					text2 = (string)(object)_Canon4;
					androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
					text3 = (string)66658304;
					if (flag2)
					{
						goto IL_11a7;
					}
					object obj18 = eOSCredentialManagerCallback + 32;
					obj18 = obj11;
					// not recovered: Method not found @1833880
					object obj19 = eOSCredentialManagerCallback + 40;
					obj19 = callback;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE4198]
					object obj20 = 0;
					// not recovered: Method not found @1E47F74
					System.__Canon _Canon6 = default;
					bool flag3 = _Canon6 == null;
					obj13 = 0;
					ex = null;
					obj14 = (object)(&androidJavaClass3);
					androidJavaClass3 = androidJavaClass2;
					obj15 = 0;
					ex2 = null;
					obj16 = (object)(&_Canon5);
					_Canon5 = _Canon2;
					obj17 = 0;
					ex3 = null;
					text2 = (string)(object)callback;
					androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
					_Canon3 = _Canon6;
					text3 = (string)66658304;
					if (flag3)
					{
						goto IL_11b5;
					}
					// not recovered: Unmanaged memory load: [v776 @ X0_v130 (System.__Canon)+A0]
					if (!string.IsNullOrEmpty((string)0))
					{
						// not recovered: Unmanaged memory load: [3CD4F58]
						object obj21 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object[] array3 = default;
						bool flag4 = array3 == null;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						text2 = (string)4;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon6;
						text3 = (string)66658304;
						if (flag4)
						{
							goto IL_11c3;
						}
						// not recovered: Unmanaged memory load: [v776 @ X0_v130 (System.__Canon)+A0]
						text3 = (string)0;
						// not recovered: Unmanaged memory load: [v776 @ X0_v130 (System.__Canon)+A0]
						bool flag5 = (nint)0 == 0;
						text2 = (string)4;
						if (!flag5)
						{
							nint num = (nint)array3;
							// not recovered: Unmanaged memory load: [v1408 @ X8_v98 (Il2CppClass<System.Object[]>)+40]
							text2 = (string)0;
							// not recovered: Method not found @1833984
							bool flag6 = ex4 == null;
							obj13 = 0;
							ex = null;
							obj14 = (object)(&androidJavaClass3);
							androidJavaClass3 = androidJavaClass2;
							obj15 = 0;
							ex2 = null;
							obj16 = (object)(&_Canon5);
							_Canon5 = _Canon2;
							obj17 = 0;
							ex3 = null;
							// not recovered: Unmanaged memory load: [v1408 @ X8_v98 (Il2CppClass<System.Object[]>)+40]
							text4 = (string)0;
							androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
							_Canon3 = _Canon6;
							if (flag6)
							{
								goto IL_1234;
							}
						}
						bool flag7 = array3.Length == 0;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon6;
						if (flag7)
						{
							goto IL_11d1;
						}
						object obj22 = array3 + 32;
						obj22 = text3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v776 @ X0_v130 (System.__Canon)+A8]
						_Canon3 = (System.__Canon)0;
						// not recovered: Unmanaged memory load: [v776 @ X0_v130 (System.__Canon)+A8]
						bool flag8 = (nint)0 == 0;
						text2 = text3;
						if (!flag8)
						{
							nint num2 = (nint)array3;
							// not recovered: Unmanaged memory load: [v1457 @ X8_v97 (Il2CppClass<System.Object[]>)+40]
							text2 = (string)0;
							// not recovered: Method not found @1833984
							bool flag9 = ex5 == null;
							obj13 = 0;
							ex = null;
							obj14 = (object)(&androidJavaClass3);
							androidJavaClass3 = androidJavaClass2;
							obj15 = 0;
							ex2 = null;
							obj16 = (object)(&_Canon5);
							_Canon5 = _Canon2;
							obj17 = 0;
							ex3 = null;
							// not recovered: Unmanaged memory load: [v1457 @ X8_v97 (Il2CppClass<System.Object[]>)+40]
							text5 = (string)0;
							androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
							if (flag9)
							{
								goto IL_1251;
							}
						}
						object obj23 = array3.Length & 0xFFFFFFFEL;
						bool flag10 = obj23 == null;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						if (flag10)
						{
							goto IL_11df;
						}
						object obj24 = array3 + 40;
						obj24 = _Canon3;
						// not recovered: Method not found @1833880
						bool flag11 = _Canon2 == null;
						text2 = (string)(object)_Canon3;
						if (!flag11)
						{
							nint num3 = (nint)array3;
							// not recovered: Unmanaged memory load: [v1483 @ X8_v96 (Il2CppClass<System.Object[]>)+40]
							text2 = (string)0;
							// not recovered: Method not found @1833984
							bool flag12 = ex6 == null;
							obj13 = 0;
							ex = null;
							obj14 = (object)(&androidJavaClass3);
							androidJavaClass3 = androidJavaClass2;
							obj15 = 0;
							ex2 = null;
							obj16 = (object)(&_Canon5);
							_Canon5 = _Canon2;
							obj17 = 0;
							ex3 = null;
							array = array2;
							// not recovered: Unmanaged memory load: [v1483 @ X8_v96 (Il2CppClass<System.Object[]>)+40]
							text6 = (string)0;
							androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
							_Canon3 = _Canon2;
							if (flag12)
							{
								goto IL_1276;
							}
						}
						bool flag13 = array3.Length < 2;
						object obj25 = !flag13;
						object obj26 = array3.Length - 2;
						bool flag14 = obj26 == null;
						object obj27 = ~obj25;
						object obj28 = obj27 | flag14;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon2;
						if (obj28 != null)
						{
							goto IL_11ed;
						}
						object obj29 = array3 + 48;
						obj29 = _Canon2;
						// not recovered: Method not found @1833880
						nint num4 = (nint)array3;
						// not recovered: Unmanaged memory load: [v1282 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
						text2 = (string)0;
						// not recovered: Method not found @1833984
						bool flag15 = ex7 == null;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon2;
						if (flag15)
						{
							goto IL_11fb;
						}
						object obj30 = array3.Length & 0xFFFFFFFCL;
						bool flag16 = obj30 == null;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						// not recovered: Unmanaged memory load: [v1282 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
						text4 = (string)0;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon2;
						if (flag16)
						{
							goto IL_1218;
						}
						object obj31 = array3 + 56;
						obj31 = eOSCredentialManagerCallback;
						// not recovered: Method not found @1833880
						bool flag17 = obj11 == null;
						obj13 = 0;
						ex = null;
						obj14 = (object)(&androidJavaClass3);
						androidJavaClass3 = androidJavaClass2;
						obj15 = 0;
						ex2 = null;
						obj16 = (object)(&_Canon5);
						_Canon5 = _Canon2;
						obj17 = 0;
						ex3 = null;
						text4 = (string)(object)eOSCredentialManagerCallback;
						androidJavaClass4 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
						_Canon3 = _Canon2;
						if (!flag17)
						{
							// not recovered: Unmanaged memory load: [3CE41A8]
							object obj32 = 0;
							text = (string)obj32;
							((AndroidJavaObject)obj11).Call((string)obj32, array3);
							obj33 = obj9;
							obj34 = 0;
							obj35 = 0;
							ex8 = null;
							obj14 = (object)(&androidJavaClass3);
							obj36 = 0;
							ex9 = null;
							obj16 = (object)(&_Canon5);
							obj3 = obj8;
							obj37 = 0;
							ex10 = null;
							array = array3;
							androidJavaClass5 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
							_Canon = _Canon2;
							text7 = text3;
							goto IL_0b6c;
						}
						goto IL_1226;
					}
					// not recovered: Unmanaged memory load: [3CE41B8]
					message = 0;
					obj33 = obj9;
					obj34 = obj9;
					obj3 = obj8;
					androidJavaClass5 = (AndroidJavaClass)(object)eOSCredentialManagerCallback;
					_Canon = _Canon6;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE41C0]
					message = 0;
					array2 = null;
					androidJavaClass5 = androidJavaClass2;
				}
				Debug.LogError(message);
				obj35 = 0;
				ex8 = null;
				obj14 = (object)(&androidJavaClass3);
				obj36 = 0;
				ex9 = null;
				obj16 = (object)(&_Canon5);
				obj37 = 0;
				ex10 = null;
				array = array2;
				text = null;
				text7 = (string)66658304;
				goto IL_0b6c;
			}
			// not recovered: Unmanaged memory load: [3CE0F30]
			object message2 = 0;
			Debug.LogError(message2);
			androidJavaClass3 = null;
			obj36 = 0;
			ex9 = null;
			obj16 = (object)(&_Canon5);
			obj37 = 0;
			ex10 = null;
			text = null;
			androidJavaClass5 = androidJavaClass;
			text7 = (string)66658304;
			goto IL_0d21;
		}
		NullReferenceException ex11 = new NullReferenceException();
		androidJavaClass3 = null;
		_Canon5 = null;
		obj37 = 0;
		ex10 = null;
		array = null;
		androidJavaClass5 = androidJavaClass;
		text7 = (string)66658304;
		goto IL_10d0;
		IL_1251:
		// not recovered: Method not found @1833D8C
		ex6 = new ArgumentNullException();
		array = array2;
		text6 = null;
		goto IL_1276;
		IL_10fb:
		// not recovered: Method not found @186C100
		goto IL_110a;
		IL_1637:
		// not recovered: Unmanaged memory load: [v1246 @ X0_v93+8]
		text = (string)0;
		// not recovered: Indirect call: [v1246 @ X0_v93] (should have been resolved before IL gen)
		goto IL_15db;
		IL_0c35:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_1637;
		IL_0d21:
		object obj38 = obj16;
		if (obj16 == null)
		{
			goto IL_1656;
		}
		object obj39 = obj38;
		// not recovered: Unmanaged memory load: [v515 @ X8_v40+126]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v515 @ X8_v40+126]
		if ((nint)0 == 0)
		{
			goto IL_0dea;
		}
		// not recovered: Unmanaged memory load: [v515 @ X8_v40+90]
		object obj40 = (nint)0 + (nint)8;
		object obj41 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v684 @ X10_v33-8]
			obj41 = 0;
			// not recovered: Unmanaged memory load: [v684 @ X10_v33-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v515 @ X8_v40+126]
			obj3 = -1;
			obj33 = obj40 + 16;
			bool flag18 = (nint)obj3 != 1;
			obj40 = obj33;
			if (flag18)
			{
				continue;
			}
			goto IL_0dea;
		}
		obj3 = obj40;
		object obj42 = obj39 + obj40;
		object obj43 = obj42 + 304;
		obj33 = obj40;
		goto IL_16b2;
		IL_110a:
		OutOfMemoryException ex12 = new OutOfMemoryException();
		object obj44 = obj41;
		obj9 = obj33;
		obj10 = obj34;
		obj13 = obj35;
		ex = ex8;
		obj15 = obj36;
		ex2 = ex9;
		obj8 = obj3;
		obj17 = obj37;
		ex3 = ex10;
		array2 = array;
		text2 = text;
		androidJavaClass4 = androidJavaClass5;
		_Canon3 = _Canon;
		text3 = text7;
		goto IL_1190;
		IL_11a7:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_11b5;
		IL_11b5:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_11c3;
		IL_11c3:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_11d1;
		IL_0dea:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_16b2;
		IL_16b2:
		// not recovered: Unmanaged memory load: [v860 @ X0_v84+8]
		text = (string)0;
		// not recovered: Indirect call: [v860 @ X0_v84] (should have been resolved before IL gen)
		goto IL_1656;
		IL_11d1:
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		goto IL_11df;
		IL_1656:
		bool flag19 = ex9 == null;
		object obj45 = !flag19;
		if (obj45 != null)
		{
			goto IL_10ed;
		}
		bool flag20 = obj36 == null;
		object obj46 = !flag20;
		object obj47 = obj41;
		obj9 = obj33;
		obj10 = obj34;
		obj13 = obj35;
		ex = ex8;
		obj15 = obj36;
		ex2 = ex9;
		obj8 = obj3;
		obj17 = obj37;
		ex3 = ex10;
		object[] array4 = array;
		string text8 = text;
		androidJavaClass4 = androidJavaClass5;
		_Canon3 = _Canon;
		text3 = text7;
		OutOfMemoryException ex17 = ex9;
		if (obj46 != null)
		{
			goto IL_10fb;
		}
		object obj49 = default;
		object obj48 = (object)(&obj49);
		object obj50 = obj48;
		if (obj48 == null)
		{
			goto IL_16d1;
		}
		object obj51 = obj50;
		// not recovered: Unmanaged memory load: [v863 @ X8_v32+126]
		obj8 = 0;
		// not recovered: Unmanaged memory load: [v863 @ X8_v32+126]
		if ((nint)0 == 0)
		{
			goto IL_0fa7;
		}
		// not recovered: Unmanaged memory load: [v863 @ X8_v32+90]
		object obj52 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1052 @ X10_v25-8]
			obj47 = 0;
			// not recovered: Unmanaged memory load: [v1052 @ X10_v25-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v863 @ X8_v32+126]
			obj8 = -1;
			obj9 = obj52 + 16;
			bool flag21 = (nint)obj8 != 1;
			obj52 = obj9;
			if (flag21)
			{
				continue;
			}
			goto IL_0fa7;
		}
		obj8 = obj52;
		object obj53 = obj51 + obj52;
		object obj54 = obj53 + 304;
		obj9 = obj52;
		goto IL_17a5;
		IL_11df:
		IndexOutOfRangeException ex18 = new IndexOutOfRangeException();
		goto IL_11ed;
		IL_11fb:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex19 = new ArgumentNullException();
		text4 = null;
		goto IL_1218;
		IL_11ed:
		ex7 = new IndexOutOfRangeException();
		goto IL_11fb;
		IL_1218:
		IndexOutOfRangeException ex20 = new IndexOutOfRangeException();
		goto IL_1226;
		IL_1190:
		// not recovered: Method not found @186C100
		obj41 = obj44;
		goto IL_11a7;
		IL_1226:
		ex4 = new NullReferenceException();
		goto IL_1234;
		IL_0fa7:
		// not recovered: Method not found @186D9C8
		array4 = null;
		goto IL_17a5;
		IL_17a5:
		// not recovered: Unmanaged memory load: [v1154 @ X0_v75+8]
		text8 = (string)0;
		// not recovered: Indirect call: [v1154 @ X0_v75] (should have been resolved before IL gen)
		goto IL_16d1;
		IL_16d1:
		bool flag22 = ex3 == null;
		object obj55 = !flag22;
		obj41 = obj47;
		obj33 = obj9;
		obj34 = obj10;
		obj35 = obj13;
		ex8 = ex;
		obj36 = obj15;
		ex9 = ex2;
		obj3 = obj8;
		obj37 = obj17;
		ex10 = ex3;
		array = array4;
		text = text8;
		androidJavaClass5 = androidJavaClass4;
		_Canon = _Canon3;
		text7 = text3;
		if (obj55 != null)
		{
			goto IL_10d0;
		}
		bool flag23 = obj17 == null;
		object obj56 = !flag23;
		obj41 = obj47;
		obj33 = obj9;
		obj34 = obj10;
		obj35 = obj13;
		ex8 = ex;
		obj36 = obj15;
		ex9 = ex2;
		obj3 = obj8;
		obj37 = obj17;
		ex10 = ex3;
		array = array4;
		text = text8;
		OutOfMemoryException ex21 = ex3;
		androidJavaClass5 = androidJavaClass4;
		_Canon = _Canon3;
		text7 = text3;
		if (obj56 == null)
		{
			return;
		}
		goto IL_10de;
		IL_10d0:
		ex21 = new OutOfMemoryException();
		goto IL_10de;
		IL_1276:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex22 = new ArgumentNullException();
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_15db:
		bool flag24 = ex8 == null;
		object obj57 = !flag24;
		if (obj57 != null)
		{
			goto IL_110a;
		}
		bool flag25 = obj35 == null;
		object obj58 = !flag25;
		obj44 = obj41;
		obj9 = obj33;
		obj10 = obj34;
		obj13 = obj35;
		ex = ex8;
		obj15 = obj36;
		ex2 = ex9;
		obj8 = obj3;
		obj17 = obj37;
		ex3 = ex10;
		array2 = array;
		text2 = text;
		ex12 = ex8;
		androidJavaClass4 = androidJavaClass5;
		_Canon3 = _Canon;
		text3 = text7;
		if (obj58 == null)
		{
			goto IL_0d21;
		}
		goto IL_1190;
		IL_0b6c:
		object obj59 = obj14;
		if (obj14 == null)
		{
			goto IL_15db;
		}
		object obj60 = obj59;
		// not recovered: Unmanaged memory load: [v927 @ X8_v48+126]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v927 @ X8_v48+126]
		if ((nint)0 == 0)
		{
			goto IL_0c35;
		}
		// not recovered: Unmanaged memory load: [v927 @ X8_v48+90]
		object obj61 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1130 @ X10_v41-8]
			obj41 = 0;
			// not recovered: Unmanaged memory load: [v1130 @ X10_v41-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v927 @ X8_v48+126]
			obj3 = -1;
			obj33 = obj61 + 16;
			bool flag26 = (nint)obj3 != 1;
			obj61 = obj33;
			if (flag26)
			{
				continue;
			}
			goto IL_0c35;
		}
		obj3 = obj61;
		object obj62 = obj60 + obj61;
		object obj63 = obj62 + 304;
		obj33 = obj61;
		goto IL_1637;
		IL_1234:
		// not recovered: Method not found @1833D8C
		ex5 = new ArgumentNullException();
		text5 = null;
		goto IL_1251;
		IL_10de:
		// not recovered: Method not found @186C100
		goto IL_10ed;
		IL_10ed:
		ex17 = new OutOfMemoryException();
		goto IL_10fb;
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1C2C048", Offset = "0x1C28048", Length = "0x8")]
	public SignInWithGoogleManager()
	{
	}
}
