using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Epic.OnlineServices.Platform;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000012")]
public class AndroidPlatformSpecifics : PlatformSpecifics<AndroidConfig>
{
	[PreserveSig]
	[Token(Token = "0x6000031")]
	[Address(RVA = "0x1BD3D78", Offset = "0x1BCFD78", Length = "0x60")]
	private static extern IntPtr UnityHelpers_GetJavaVM();

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x1BD3DD8", Offset = "0x1BCFDD8", Length = "0xC")]
	public AndroidPlatformSpecifics()
	{
		// not recovered: Method not found @224F130
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[Token(Token = "0x6000033")]
	[Address(RVA = "0x1BD3DE4", Offset = "0x1BCFDE4", Length = "0x58")]
	public static void Register()
	{
		// not recovered: Unmanaged memory load: [3CE0EE8]
		object obj = 0;
		IPlatformSpecifics eOSManagerPlatformSpecificsInterface = null;
		// not recovered: Method not found @224F130
		EOSManagerPlatformSpecificsSingleton.SetEOSManagerPlatformSpecificsInterface(eOSManagerPlatformSpecificsInterface);
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x1BD3F60", Offset = "0x1BCFF60", Length = "0x530")]
	private unsafe static void ConfigureAndroidActivity()
	{
		// not recovered: Unmanaged memory load: [3CE0F18]
		System.__Canon _Canon = (System.__Canon)0;
		// not recovered: Unmanaged memory load: [3CD4F18]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4F88]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj3 = 0;
		Debug.Log(_Canon);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass((string)obj2);
		string text = (string)obj2;
		bool flag = androidJavaClass == null;
		AndroidJavaClass androidJavaClass2 = null;
		System.__Canon _Canon2 = null;
		object[] array = null;
		object obj4;
		object[] array2;
		object obj5;
		OutOfMemoryException ex;
		object obj7;
		OutOfMemoryException ex2;
		object obj17;
		object obj6;
		IndexOutOfRangeException ex3 = default;
		string text2;
		object obj21 = default;
		object obj22 = default;
		object obj16 = default;
		object obj9 = default;
		OutOfMemoryException ex4 = default;
		object obj11;
		OutOfMemoryException ex5;
		object obj12;
		object obj13;
		OutOfMemoryException ex6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4FD8]
			object fieldName = 0;
			// not recovered: Unmanaged memory load: [3CD4F40]
			obj4 = 0;
			array2 = (object[])obj4;
			System.__Canon _Canon3 = androidJavaClass.GetStatic<System.__Canon>((string)fieldName);
			bool flag2 = _Canon3 == null;
			androidJavaClass2 = null;
			obj5 = 0;
			ex = null;
			obj6 = (object)(&_Canon2);
			_Canon2 = _Canon3;
			obj7 = 0;
			ex2 = null;
			if (flag2)
			{
				goto IL_0554;
			}
			// not recovered: Unmanaged memory load: [3CE0F38]
			object message = 0;
			Debug.Log(message);
			object className = default;
			AndroidJavaClass androidJavaClass3 = new AndroidJavaClass((string)className);
			// not recovered: Unmanaged memory load: [3CE0F28]
			className = 0;
			// not recovered: Unmanaged memory load: [3CE0F20]
			object message2 = 0;
			Debug.Log(message2);
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj8 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array3 = default;
			bool flag3 = array3 == null;
			text = (string)1;
			object obj10;
			if (!flag3)
			{
				bool flag4 = _Canon3 == null;
				text = (string)1;
				if (!flag4)
				{
					nint num = (nint)array3;
					// not recovered: Unmanaged memory load: [v816 @ X8_v62 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag5 = ex3 == null;
					_Canon = _Canon3;
					obj9 = 0;
					ex4 = null;
					obj10 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj11 = 0;
					ex5 = null;
					obj6 = (object)(&_Canon2);
					_Canon2 = _Canon3;
					obj12 = (object)(&androidJavaClass2);
					obj13 = 0;
					ex6 = null;
					array = null;
					// not recovered: Unmanaged memory load: [v816 @ X8_v62 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag5)
					{
						goto IL_0a02;
					}
				}
				bool flag6 = array3.Length == 0;
				_Canon = _Canon3;
				obj9 = 0;
				ex4 = null;
				obj10 = (object)(&androidJavaClass2);
				androidJavaClass2 = androidJavaClass3;
				obj11 = 0;
				ex5 = null;
				obj6 = (object)(&_Canon2);
				_Canon2 = _Canon3;
				obj12 = (object)(&androidJavaClass2);
				obj13 = 0;
				ex6 = null;
				array = null;
				if (flag6)
				{
					goto IL_09ec;
				}
				object obj14 = array3 + 32;
				obj14 = _Canon3;
				// not recovered: Method not found @1833880
				bool flag7 = androidJavaClass3 == null;
				_Canon = _Canon3;
				text = (string)(object)_Canon3;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [3CE0F10]
					object obj15 = 0;
					text = (string)obj15;
					androidJavaClass3.CallStatic((string)obj15, array3);
					obj16 = 0;
					_Canon = _Canon3;
					obj9 = 0;
					ex4 = null;
					obj10 = (object)(&androidJavaClass2);
					androidJavaClass2 = androidJavaClass3;
					obj11 = 0;
					ex5 = null;
					obj6 = (object)(&_Canon2);
					obj12 = (object)(&androidJavaClass2);
					obj13 = 0;
					ex6 = null;
					array = array3;
					obj17 = 0;
					object obj18 = obj10;
					if (obj10 == null)
					{
						goto IL_0c90;
					}
					object obj19 = obj18;
					// not recovered: Unmanaged memory load: [v954 @ X8_v9+126]
					obj12 = 0;
					// not recovered: Unmanaged memory load: [v954 @ X8_v9+126]
					if ((nint)0 == 0)
					{
						goto IL_0463;
					}
					// not recovered: Unmanaged memory load: [v954 @ X8_v9+90]
					object obj20 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1024 @ X10_v7-8]
						obj21 = 0;
						// not recovered: Unmanaged memory load: [v1024 @ X10_v7-8]
						if (0 == (nint)obj3)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v954 @ X8_v9+126]
						obj12 = -1;
						obj22 = obj20 + 16;
						bool flag8 = (nint)obj12 != 1;
						obj20 = obj22;
						if (flag8)
						{
							continue;
						}
						goto IL_0463;
					}
					obj12 = obj20;
					object obj23 = obj19 + obj20;
					object obj24 = obj23 + 304;
					obj22 = obj20;
					goto IL_0cec;
				}
			}
			NullReferenceException ex7 = new NullReferenceException();
			obj9 = 0;
			ex4 = null;
			obj10 = (object)(&androidJavaClass2);
			androidJavaClass2 = androidJavaClass3;
			obj11 = 0;
			ex5 = null;
			obj6 = (object)(&_Canon2);
			obj12 = (object)(&androidJavaClass2);
			array = null;
		}
		NullReferenceException ex8 = new NullReferenceException();
		obj13 = 0;
		ex6 = null;
		goto IL_0995;
		IL_05d7:
		object obj25 = obj6;
		if (obj6 == null)
		{
			goto IL_0d0b;
		}
		object obj26 = obj25;
		// not recovered: Unmanaged memory load: [v460 @ X8_v39+126]
		obj12 = 0;
		// not recovered: Unmanaged memory load: [v460 @ X8_v39+126]
		if ((nint)0 == 0)
		{
			goto IL_06a0;
		}
		// not recovered: Unmanaged memory load: [v460 @ X8_v39+90]
		object obj27 = (nint)0 + (nint)8;
		object obj28;
		object obj29;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v606 @ X10_v31-8]
			obj28 = 0;
			// not recovered: Unmanaged memory load: [v606 @ X10_v31-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v460 @ X8_v39+126]
			obj12 = -1;
			obj29 = obj27 + 16;
			bool flag9 = (nint)obj12 != 1;
			obj27 = obj29;
			if (flag9)
			{
				continue;
			}
			goto IL_06a0;
		}
		obj12 = obj27;
		object obj30 = obj26 + obj27;
		object obj31 = obj30 + 304;
		obj29 = obj27;
		goto IL_0d97;
		IL_09c0:
		// not recovered: Method not found @186C100
		goto IL_09cf;
		IL_084d:
		// not recovered: Method not found @186D9C8
		object[] array4 = null;
		goto IL_0e7a;
		IL_09ec:
		ex3 = new IndexOutOfRangeException();
		text2 = text;
		goto IL_0a02;
		IL_0e7a:
		// not recovered: Unmanaged memory load: [v856 @ X0_v65+8]
		string text3 = (string)0;
		// not recovered: Indirect call: [v856 @ X0_v65] (should have been resolved before IL gen)
		goto IL_0db6;
		IL_06a0:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_0d97;
		IL_0a02:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex9 = new ArgumentNullException();
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0554:
		// not recovered: Unmanaged memory load: [3CE0F30]
		object message3 = 0;
		Debug.LogError(message3);
		obj28 = obj21;
		obj29 = obj22;
		object obj32 = obj16;
		System.__Canon _Canon4 = _Canon;
		object obj33 = obj9;
		OutOfMemoryException ex10 = ex4;
		obj11 = obj5;
		ex5 = ex;
		obj12 = obj4;
		obj13 = obj7;
		ex6 = ex2;
		array = array2;
		text = null;
		goto IL_05d7;
		IL_0d97:
		// not recovered: Unmanaged memory load: [v702 @ X0_v74+8]
		text = (string)0;
		// not recovered: Indirect call: [v702 @ X0_v74] (should have been resolved before IL gen)
		goto IL_0d0b;
		IL_0d0b:
		bool flag10 = ex5 == null;
		object obj34 = !flag10;
		obj21 = obj28;
		obj22 = obj29;
		obj16 = obj32;
		_Canon = _Canon4;
		obj9 = obj33;
		ex4 = ex10;
		if (obj34 != null)
		{
			goto IL_09b2;
		}
		bool flag11 = obj11 == null;
		object obj35 = !flag11;
		object obj36 = obj11;
		OutOfMemoryException ex11 = ex5;
		object obj37 = obj12;
		object obj38 = obj13;
		OutOfMemoryException ex12 = ex6;
		array4 = array;
		text3 = text;
		obj21 = obj28;
		obj22 = obj29;
		obj16 = obj32;
		_Canon = _Canon4;
		obj9 = obj33;
		ex4 = ex10;
		OutOfMemoryException ex13 = ex5;
		if (obj35 != null)
		{
			goto IL_09c0;
		}
		object obj40 = default;
		object obj39 = (object)(&obj40);
		object obj41 = obj39;
		if (obj39 == null)
		{
			goto IL_0db6;
		}
		object obj42 = obj41;
		// not recovered: Unmanaged memory load: [v705 @ X8_v31+126]
		obj37 = 0;
		// not recovered: Unmanaged memory load: [v705 @ X8_v31+126]
		if ((nint)0 == 0)
		{
			goto IL_084d;
		}
		// not recovered: Unmanaged memory load: [v705 @ X8_v31+90]
		object obj43 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v833 @ X10_v23-8]
			obj28 = 0;
			// not recovered: Unmanaged memory load: [v833 @ X10_v23-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v705 @ X8_v31+126]
			obj37 = -1;
			obj29 = obj43 + 16;
			bool flag12 = (nint)obj37 != 1;
			obj43 = obj29;
			if (flag12)
			{
				continue;
			}
			goto IL_084d;
		}
		obj37 = obj43;
		object obj44 = obj42 + obj43;
		object obj45 = obj44 + 304;
		obj29 = obj43;
		goto IL_0e7a;
		IL_0db6:
		bool flag13 = ex12 == null;
		object obj46 = !flag13;
		obj21 = obj28;
		obj22 = obj29;
		obj16 = obj32;
		_Canon = _Canon4;
		obj9 = obj33;
		ex4 = ex10;
		obj11 = obj36;
		ex5 = ex11;
		obj12 = obj37;
		obj13 = obj38;
		ex6 = ex12;
		array = array4;
		text = text3;
		if (obj46 != null)
		{
			goto IL_0995;
		}
		bool flag14 = obj38 == null;
		object obj47 = !flag14;
		obj21 = obj28;
		obj22 = obj29;
		obj16 = obj32;
		_Canon = _Canon4;
		obj9 = obj33;
		ex4 = ex10;
		obj11 = obj36;
		ex5 = ex11;
		obj12 = obj37;
		obj13 = obj38;
		ex6 = ex12;
		array = array4;
		text = text3;
		OutOfMemoryException ex14 = ex12;
		if (obj47 == null)
		{
			return;
		}
		goto IL_09a3;
		IL_0995:
		ex14 = new OutOfMemoryException();
		goto IL_09a3;
		IL_09cf:
		OutOfMemoryException ex15 = new OutOfMemoryException();
		goto IL_09dd;
		IL_09dd:
		// not recovered: Method not found @186C100
		goto IL_09ec;
		IL_0463:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_0cec;
		IL_0cec:
		// not recovered: Unmanaged memory load: [v1040 @ X0_v10+8]
		text = (string)0;
		// not recovered: Indirect call: [v1040 @ X0_v10] (should have been resolved before IL gen)
		goto IL_0c90;
		IL_0c90:
		bool flag15 = ex4 == null;
		object obj48 = !flag15;
		if (obj48 != null)
		{
			goto IL_09cf;
		}
		bool flag16 = obj9 == null;
		object obj49 = !flag16;
		ex15 = ex4;
		if (obj49 == null)
		{
			bool flag17 = obj17 == null;
			obj5 = obj11;
			ex = ex5;
			obj4 = obj12;
			obj7 = obj13;
			ex2 = ex6;
			array2 = array;
			obj28 = obj21;
			obj29 = obj22;
			obj32 = obj16;
			_Canon4 = _Canon;
			obj33 = obj9;
			ex10 = ex4;
			if (!flag17)
			{
				goto IL_0554;
			}
			goto IL_05d7;
		}
		goto IL_09dd;
		IL_09a3:
		// not recovered: Method not found @186C100
		goto IL_09b2;
		IL_09b2:
		ex13 = new OutOfMemoryException();
		goto IL_09c0;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x1BD4490", Offset = "0x1BD0490", Length = "0xB4")]
	public unsafe override void ConfigureSystemInitOptions(ref EOSInitializeOptions initializeOptionsRef)
	{
		// not recovered: Method not found @224F270
		if (initializeOptionsRef != null)
		{
			_ = 0;
			object obj = default;
			AndroidInitializeOptionsSystemInitializeOptions? androidInitializeOptionsSystemInitializeOptions = (AndroidInitializeOptionsSystemInitializeOptions)(&obj);
			object obj2 = initializeOptionsRef + 80;
			_ = 0;
			_ = 0;
			// not recovered: Method not found @1833880
			ConfigureAndroidActivity();
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj3 = 0;
		string message = default;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Conditional("ENABLE_DEBUG_EOSMANAGERANDROID")]
	[Token(Token = "0x6000036")]
	[Address(RVA = "0x1BD4544", Offset = "0x1BD0544", Length = "0x58")]
	private static void Log(string toPrint)
	{
		Debug.Log(toPrint);
	}
}
