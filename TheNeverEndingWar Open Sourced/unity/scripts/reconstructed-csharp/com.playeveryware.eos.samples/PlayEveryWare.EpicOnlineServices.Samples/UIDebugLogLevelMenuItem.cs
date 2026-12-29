using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Logging;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000081")]
public class UIDebugLogLevelMenuItem : MonoBehaviour
{
	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0x20")]
	public UIDebugLog DebugLog;

	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0x28")]
	public Text CategoryText;

	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0x30")]
	public Dropdown LogLevelDropdown;

	[Token(Token = "0x4000243")]
	[FieldOffset(Offset = "0x38")]
	private LogCategory logCategory;

	[Token(Token = "0x4000244")]
	private static LogCategory selectedCategory;

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x1C31208", Offset = "0x1C2D208", Length = "0x98")]
	public unsafe void SetCategory(LogCategory Category)
	{
		logCategory = Category;
		Text categoryText = CategoryText;
		object obj = default;
		string text = ((Enum)(&obj)).ToString();
		nint num = (nint)categoryText;
		// not recovered: Indirect call: [v52 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1C326E0", Offset = "0x1C2E6E0", Length = "0x8")]
	public LogCategory GetCategory()
	{
		return logCategory;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1C312A0", Offset = "0x1C2D2A0", Length = "0x198")]
	public unsafe void SetLevel(LogLevel Level)
	{
		// not recovered: Unmanaged memory load: [3CE43A8]
		object obj = 0;
		object obj2 = new object();
		object obj3 = Level + 1;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 == null)
		{
			Dropdown logLevelDropdown = LogLevelDropdown;
			Text captionText = logLevelDropdown.m_CaptionText;
			// not recovered: Unmanaged memory load: [3CE43C0]
			object obj5 = 0;
			nint num = (nint)captionText;
			// not recovered: Indirect call: [v132 @ X9_v8 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE43B0]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE43B8]
		object obj7 = 0;
		List<Dropdown.OptionData> options = LogLevelDropdown.options;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj7);
		int num2 = ((List<System.__Canon>)(object)options).FindIndex(match);
		int num3 = (int)(num2 & 0x80000000L);
		bool flag2 = num3 == 0;
		object obj8 = !flag2;
		if (obj8 == null)
		{
			LogLevelDropdown.value = num2;
			Dropdown logLevelDropdown2 = LogLevelDropdown;
			Text captionText2 = logLevelDropdown2.m_CaptionText;
			object obj9 = default;
			string text = ((Enum)(&obj9)).ToString();
			nint num4 = (nint)captionText2;
			// not recovered: Indirect call: [v196 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1C326F0", Offset = "0x1C2E6F0", Length = "0xFC")]
	public LogLevel GetLevel()
	{
		if ((object)LogLevelDropdown != null)
		{
			List<Dropdown.OptionData> options = LogLevelDropdown.options;
			Dropdown logLevelDropdown = LogLevelDropdown;
			if ((object)LogLevelDropdown != null && options != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)options)[logLevelDropdown.m_Value];
				// not recovered: Unmanaged memory load: [3CE1EA0]
				object obj = 0;
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
				if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v110 @ X0_v8 (System.__Canon)+10]
					object obj2 = Enum.Parse(typeFromHandle, (string)0);
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [3CE1718]
						object obj3 = 0;
						object obj4 = obj3;
						nint num = (nint)obj2;
						// not recovered: Unmanaged memory load: [v153 @ X8_v14 (Il2CppClass<System.Object>)+40]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v101 @ X1_v7+40]
						if (num2 == 0)
						{
							// not recovered: Unmanaged memory load: [v52 @ X0_v15 (System.Object)+10]
							return LogLevel.Off;
						}
						goto IL_0154;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0154;
		IL_0154:
		InvalidCastException ex2 = new InvalidCastException();
		return (LogLevel)ex2;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1C327EC", Offset = "0x1C2E7EC", Length = "0xF8")]
	private LogLevel GetLevel(int optionIndex)
	{
		if ((object)LogLevelDropdown != null)
		{
			List<Dropdown.OptionData> options = LogLevelDropdown.options;
			if (options != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)options)[optionIndex];
				// not recovered: Unmanaged memory load: [3CE1EA0]
				object obj = 0;
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
				if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v111 @ X0_v8 (System.__Canon)+10]
					object obj2 = Enum.Parse(typeFromHandle, (string)0);
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [3CE1718]
						object obj3 = 0;
						object obj4 = obj3;
						nint num = (nint)obj2;
						// not recovered: Unmanaged memory load: [v156 @ X8_v13 (Il2CppClass<System.Object>)+40]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v102 @ X1_v7+40]
						if (num2 == 0)
						{
							// not recovered: Unmanaged memory load: [v55 @ X0_v15 (System.Object)+10]
							return LogLevel.Off;
						}
						goto IL_0126;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0126;
		IL_0126:
		InvalidCastException ex2 = new InvalidCastException();
		return (LogLevel)ex2;
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x1C30ECC", Offset = "0x1C2CECC", Length = "0x1D8")]
	public void InitDropdown()
	{
		// not recovered: Unmanaged memory load: [3CE4378]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		// not recovered: Unmanaged memory load: [3CE1EA0]
		object obj2 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
		string[] names = Enum.GetNames(typeFromHandle);
		if (names == null)
		{
			goto IL_026a;
		}
		if (names.Length < 1)
		{
			goto IL_023b;
		}
		// not recovered: Unmanaged memory load: [3CE4390]
		object obj3 = 0;
		object obj4 = names.Length & 0xFFFFFFFFL;
		object obj5 = names + 32;
		object obj6 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
			object obj7 = !flag;
			if (obj7 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v122 @ X27_v5+v125 @ X24_v6*8]
			Dropdown.OptionData optionData = new Dropdown.OptionData((string)0);
			if (list != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag2 = list._size < items.Length;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag3 = list._size < items.Length;
						object obj9 = !flag3;
						if (obj9 != null)
						{
							break;
						}
						object obj10 = list._items + list._size;
						object obj11 = obj10 + 32;
						obj11 = optionData;
						// not recovered: Method not found @1833880
					}
					else
					{
						list.AddWithResize((System.__Canon)(object)optionData);
					}
					obj4 = names.Length;
					obj6++;
					if ((nint)obj6 < names.Length)
					{
						continue;
					}
					goto IL_023b;
				}
			}
			goto IL_026a;
		}
		goto IL_0278;
		IL_023b:
		if ((object)LogLevelDropdown != null)
		{
			LogLevelDropdown.options = (List<Dropdown.OptionData>)(object)list;
			return;
		}
		goto IL_026a;
		IL_0278:
		throw new IndexOutOfRangeException();
		IL_026a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0278;
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x1C328E4", Offset = "0x1C2E8E4", Length = "0x34")]
	public void OnValueChanged(int newValue)
	{
		LogLevel level = GetLevel(newValue);
		DebugLog.OnLogLevelChanged(logCategory, level);
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1C32918", Offset = "0x1C2E918", Length = "0x54")]
	public void OnPointerDown()
	{
		// not recovered: Unmanaged memory load: [3CE4438]
		object methodName = 0;
		CancelInvoke((string)methodName);
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1C3296C", Offset = "0x1C2E96C", Length = "0x9C")]
	public void OnSelect()
	{
		// not recovered: Unmanaged memory load: [3CE4440]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		if ((nint)obj3 != (nint)logCategory)
		{
			// not recovered: Unmanaged memory load: [3CE4438]
			object methodName = 0;
			obj3 = logCategory;
			Invoke((string)methodName, 0f);
		}
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1C32A08", Offset = "0x1C2EA08", Length = "0x18")]
	private void ScrollToItem()
	{
		DebugLog.ScrollToLogLevelItem(this);
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x1C32A20", Offset = "0x1C2EA20", Length = "0x8")]
	public UIDebugLogLevelMenuItem()
	{
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x1C32A28", Offset = "0x1C2EA28", Length = "0x4C")]
	static UIDebugLogLevelMenuItem()
	{
		// not recovered: Unmanaged memory load: [3CE4440]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 4294967295L;
	}
}
