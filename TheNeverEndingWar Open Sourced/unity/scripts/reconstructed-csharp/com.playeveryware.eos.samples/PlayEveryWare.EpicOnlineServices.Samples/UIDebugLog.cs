using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Logging;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000080")]
public class UIDebugLog : MonoBehaviour
{
	[Header("Debug Log UI")]
	[Token(Token = "0x4000224")]
	[FieldOffset(Offset = "0x20")]
	public bool DisableOnScreenLog;

	[Token(Token = "0x4000225")]
	public const int MAX_LINES_TO_DISPLAY = 7;

	[Token(Token = "0x4000226")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform DebugLogContainer;

	[Token(Token = "0x4000227")]
	[FieldOffset(Offset = "0x30")]
	public Text UIDebugLogText;

	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x38")]
	public ScrollRect ScrollRect;

	[Token(Token = "0x4000229")]
	[FieldOffset(Offset = "0x40")]
	private Queue<string> logCacheList;

	[Token(Token = "0x400022A")]
	private const int MaximumLogStringLength = 10000;

	[Token(Token = "0x400022B")]
	private const int MaximumLogsInCache = 100;

	[Token(Token = "0x400022C")]
	[FieldOffset(Offset = "0x48")]
	private int _currentLogStringLength;

	[Token(Token = "0x400022D")]
	[FieldOffset(Offset = "0x4C")]
	private bool _dirty;

	[Token(Token = "0x400022E")]
	[FieldOffset(Offset = "0x50")]
	private string logCache;

	[Token(Token = "0x400022F")]
	[FieldOffset(Offset = "0x58")]
	private string textFilter;

	[Token(Token = "0x4000230")]
	[FieldOffset(Offset = "0x60")]
	private bool userScroll;

	[Token(Token = "0x4000231")]
	[FieldOffset(Offset = "0x64")]
	private float deltaTime_FPS;

	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x68")]
	public Text FPSValue;

	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x70")]
	public UISampleSceneUIContainer DemoSceneContainer;

	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x78")]
	public GameObject[] OptionElements;

	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x80")]
	public Button LogLevelMenuButton;

	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x88")]
	private bool optionsVisible;

	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x8C")]
	private float initialFlexHeight;

	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x90")]
	private bool visible;

	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x91")]
	private bool expanded;

	[Header("Log Level Menu")]
	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0x98")]
	public ScrollRect LogLevelScrollView;

	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0xA0")]
	public Transform LogLevelContentContainer;

	[Token(Token = "0x400023C")]
	[FieldOffset(Offset = "0xA8")]
	public UIDebugLogLevelMenuItem LogLevelTemplate;

	[Token(Token = "0x400023D")]
	[FieldOffset(Offset = "0xB0")]
	private UIDebugLogLevelMenuItem allCategoriesMenuItem;

	[Token(Token = "0x400023E")]
	[FieldOffset(Offset = "0xB8")]
	private List<UIDebugLogLevelMenuItem> logLevelMenuItems;

	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0xC0")]
	private bool ignoreLogLevelChange;

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x1C30814", Offset = "0x1C2C814", Length = "0xC8")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CE4360]
		object obj = 0;
		visible = true;
		ignoreLogLevelChange = true;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 184;
		obj2 = list;
		// not recovered: Method not found @1833880
		BuildLogLevelMenu();
		ignoreLogLevelChange = false;
		if ((object)LogLevelScrollView != null)
		{
			GameObject gameObject = LogLevelScrollView.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x1C30E64", Offset = "0x1C2CE64", Length = "0xC")]
	public void OnScollDragBegin()
	{
		userScroll = true;
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x1C30E70", Offset = "0x1C2CE70", Length = "0x44")]
	public void OnScollDragEnd()
	{
		ScrollRect scrollRect = ScrollRect;
		// not recovered: Unmanaged memory load: [v6 @ X0_v1 (UnityEngine.UI.ScrollRect)+BC]
		bool flag;
		if ((nint)0 == 0)
		{
			flag = false;
		}
		else
		{
			float verticalNormalizedPosition = scrollRect.verticalNormalizedPosition;
			bool flag2 = verticalNormalizedPosition < 0f;
			bool flag3 = verticalNormalizedPosition == 0f;
			object obj = verticalNormalizedPosition ^ verticalNormalizedPosition;
			object obj2 = verticalNormalizedPosition & obj;
			bool flag4 = (nint)obj2 < 0;
			bool flag5 = flag2 == flag4;
			object obj3 = !flag3;
			bool flag6 = (byte)((flag5 & obj3) ? 1 : 0) != 0;
			flag = flag6;
		}
		userScroll = flag;
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x1C30EB4", Offset = "0x1C2CEB4", Length = "0x18")]
	public void OnScrollValueChanged(Vector2 value)
	{
		if (~(userScroll ? 1u : 0u) == 0)
		{
			object obj = default;
			bool flag = (nint)obj < 0;
			object obj2 = !flag;
			bool flag2 = obj == null;
			object obj3 = !flag2;
			object obj4 = obj2 & obj3;
			if (obj4 == null)
			{
				userScroll = false;
			}
		}
	}

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x1C308DC", Offset = "0x1C2C8DC", Length = "0x588")]
	private unsafe void BuildLogLevelMenu()
	{
		bool flag = LogLevelTemplate == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		LogLevelTemplate.InitDropdown();
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem = CreateLogCategoryItem(LogCategory.AllCategories);
		object obj2 = this + 176;
		obj2 = uIDebugLogLevelMenuItem;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v313 @ X20_v8+8]
		List<System.__Canon> list = (List<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [3CE4370]
		object obj3 = 0;
		System.__Canon[] items = list._items;
		System.__Canon _Canon = (System.__Canon)obj2;
		object obj4 = obj3;
		int version = list._version + 1;
		list._version = version;
		int size = list._size;
		bool flag3 = list._size < items.Length;
		object obj5 = !flag3;
		IEnumerator enumerator = default;
		object obj7;
		int num;
		if (obj5 == null)
		{
			int size2 = list._size + 1;
			list._size = size2;
			num = items.Length;
			bool flag4 = list._size < items.Length;
			object obj6 = !flag4;
			enumerator = null;
			obj7 = 0;
			if (obj6 != null)
			{
				goto IL_0ac6;
			}
			object obj8 = items + list._size;
			object obj9 = obj8 + 32;
			obj9 = obj2;
			// not recovered: Method not found @1833880
			obj7 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v264 @ X9_v3+38]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v411 @ X8_v59+58]
			obj7 = 0;
			list.AddWithResize((System.__Canon)obj2);
		}
		// not recovered: Unmanaged memory load: [3CE1748]
		object obj11 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj11);
		Array values = Enum.GetValues(typeFromHandle);
		IEnumerator enumerator2 = values.GetEnumerator();
		bool flag5 = enumerator2 == null;
		object obj12 = default;
		num = (int)(&obj12);
		if (flag5)
		{
			goto IL_06d9;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CE1740]
		object obj14 = 0;
		int num2 = size;
		object obj15 = obj7;
		IEnumerator enumerator3 = enumerator2;
		object obj20 = default;
		object obj23 = default;
		object obj30 = default;
		OutOfMemoryException ex6 = default;
		int num8 = default;
		object obj31;
		while (true)
		{
			nint num3 = (nint)enumerator3;
			// not recovered: Unmanaged memory load: [v641 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
			num = 0;
			// not recovered: Unmanaged memory load: [v641 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0304;
			}
			// not recovered: Unmanaged memory load: [v641 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+90]
			int num4 = (int)((nint)0 + (nint)8);
			while (true)
			{
				// not recovered: Unmanaged memory load: [v813 @ X10_v37 (System.Int32)-8]
				if (0 == (nint)obj13)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v641 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
				num = (int)(-1);
				num2 = num4 + 16;
				bool flag6 = num != 1;
				num4 = num2;
				if (flag6)
				{
					continue;
				}
				goto IL_0304;
			}
			num = ((int*)num4)->m_value;
			object obj16 = num3 + ((int*)num4)->m_value;
			object obj17 = obj16 + 304;
			num2 = num4;
			obj7 = obj15;
			goto IL_0b95;
			IL_0698:
			bool flag7 = enumerator2 == null;
			object obj18 = !flag7;
			size = num2;
			obj15 = obj7;
			enumerator3 = enumerator2;
			if (obj18 != null)
			{
				continue;
			}
			goto IL_06d9;
			IL_0a66:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0a74;
			IL_041f:
			// not recovered: Method not found @186D9C8
			obj7 = 1;
			goto IL_0c08;
			IL_0304:
			// not recovered: Method not found @186D9C8
			obj7 = 0;
			goto IL_0b95;
			IL_0b95:
			// not recovered: Unmanaged memory load: [v850 @ X0_v72+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v850 @ X0_v72] (should have been resolved before IL gen)
			object obj19 = obj20 & 1;
			bool flag8 = obj19 == null;
			size = num2;
			if (flag8)
			{
				break;
			}
			if (enumerator2 == null)
			{
				goto IL_0a66;
			}
			nint num5 = (nint)enumerator2;
			// not recovered: Unmanaged memory load: [v866 @ X8_v47 (Il2CppClass<System.Collections.IEnumerator>)+126]
			num = 0;
			// not recovered: Unmanaged memory load: [v866 @ X8_v47 (Il2CppClass<System.Collections.IEnumerator>)+126]
			if ((nint)0 == 0)
			{
				goto IL_041f;
			}
			// not recovered: Unmanaged memory load: [v866 @ X8_v47 (Il2CppClass<System.Collections.IEnumerator>)+90]
			int num6 = (int)((nint)0 + (nint)8);
			while (true)
			{
				// not recovered: Unmanaged memory load: [v975 @ X10_v32 (System.Int32)-8]
				if (0 == (nint)obj13)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v866 @ X8_v47 (Il2CppClass<System.Collections.IEnumerator>)+126]
				num = (int)(-1);
				num2 = num6 + 16;
				bool flag9 = num != 1;
				num6 = num2;
				if (flag9)
				{
					continue;
				}
				goto IL_041f;
			}
			num = ((int*)num6)->m_value + 1;
			object obj21 = num5 + num;
			object obj22 = obj21 + 304;
			num2 = num6;
			goto IL_0c08;
			IL_0c08:
			// not recovered: Unmanaged memory load: [v1001 @ X0_v79+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v1001 @ X0_v79] (should have been resolved before IL gen)
			if (obj23 != null)
			{
				_Canon = (System.__Canon)obj14;
				object obj24 = obj23;
				// not recovered: Unmanaged memory load: [v371 @ X1_v22 (System.__Canon)+40]
				num = 0;
				// not recovered: Unmanaged memory load: [v1012 @ X8_v52+40]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v371 @ X1_v22 (System.__Canon)+40]
				if (num7 == 0)
				{
					// not recovered: Unmanaged memory load: [v1006 @ X0_v81+10]
					if ((nint)0 == 2147483647)
					{
						goto IL_0698;
					}
					List<System.__Canon> list2 = (List<System.__Canon>)(object)logLevelMenuItems;
					// not recovered: Unmanaged memory load: [v1006 @ X0_v81+10]
					UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem2 = CreateLogCategoryItem(LogCategory.Core);
					bool flag10 = logLevelMenuItems == null;
					_Canon = (System.__Canon)(object)uIDebugLogLevelMenuItem2;
					if (!flag10)
					{
						System.__Canon[] items2 = list2._items;
						num = (int)obj3;
						num2 = ++list2._version;
						bool flag11 = list2._items == null;
						_Canon = (System.__Canon)(object)uIDebugLogLevelMenuItem2;
						if (!flag11)
						{
							num2 = list2._size;
							bool flag12 = list2._size < items2.Length;
							object obj25 = !flag12;
							if (obj25 == null)
							{
								int size3 = list2._size + 1;
								list2._size = size3;
								num = items2.Length;
								bool flag13 = list2._size < items2.Length;
								object obj26 = !flag13;
								_Canon = (System.__Canon)(object)uIDebugLogLevelMenuItem2;
								if (obj26 != null)
								{
									goto IL_0a74;
								}
								object obj27 = list2._items + list2._size;
								object obj28 = obj27 + 32;
								obj28 = uIDebugLogLevelMenuItem2;
								// not recovered: Method not found @1833880
							}
							else
							{
								// not recovered: Unmanaged memory load: [v785 @ X9_v24 (System.Int32)+38]
								object obj29 = 0;
								// not recovered: Unmanaged memory load: [v1068 @ X8_v56+58]
								obj7 = 0;
								((List<System.__Canon>)(object)logLevelMenuItems).AddWithResize((System.__Canon)(object)uIDebugLogLevelMenuItem2);
							}
							goto IL_0698;
						}
					}
					goto IL_0a58;
				}
				InvalidCastException ex2 = new InvalidCastException();
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0a58;
			IL_0a58:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0a66;
			IL_0a74:
			IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
			obj30 = 0;
			ex6 = null;
			num8 = (int)(&obj12);
			obj31 = (object)(&enumerator);
			size = num2;
			goto IL_0aa9;
		}
		obj30 = 0;
		ex6 = null;
		num8 = (int)(&obj12);
		obj31 = (object)(&enumerator);
		object obj32 = 5;
		goto IL_0d68;
		IL_0ab7:
		// not recovered: Method not found @186C100
		goto IL_0ac6;
		IL_07b9:
		// not recovered: Method not found @186D9C8
		obj7 = 0;
		goto IL_0cc8;
		IL_06d9:
		throw new NullReferenceException();
		IL_0d68:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj33 = 0;
		_Canon = (System.__Canon)obj33;
		// not recovered: Method not found @1833984
		int num9 = default;
		((int*)num8)->m_value = num9;
		if (num9 == 0)
		{
			goto IL_0c7c;
		}
		int value = ((int*)num9)->m_value;
		// not recovered: Unmanaged memory load: [v662 @ X8_v20 (System.Int32)+126]
		num = 0;
		// not recovered: Unmanaged memory load: [v662 @ X8_v20 (System.Int32)+126]
		if ((nint)0 == 0)
		{
			goto IL_07b9;
		}
		// not recovered: Unmanaged memory load: [v662 @ X8_v20 (System.Int32)+90]
		int num10 = (int)((nint)0 + (nint)8);
		while (true)
		{
			// not recovered: Unmanaged memory load: [v834 @ X10_v12 (System.Int32)-8]
			if (0 == (nint)obj33)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v662 @ X8_v20 (System.Int32)+126]
			num = (int)(-1);
			size = num10 + 16;
			bool flag14 = num != 1;
			num10 = size;
			if (flag14)
			{
				continue;
			}
			goto IL_07b9;
		}
		num = ((int*)num10)->m_value;
		object obj34 = value + ((int*)num10)->m_value;
		object obj35 = obj34 + 304;
		size = num10;
		goto IL_0cc8;
		IL_0aa9:
		OutOfMemoryException ex7 = new OutOfMemoryException();
		goto IL_0ab7;
		IL_0cc8:
		// not recovered: Unmanaged memory load: [v858 @ X0_v35+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v858 @ X0_v35] (should have been resolved before IL gen)
		goto IL_0c7c;
		IL_0c7c:
		bool flag15 = ex6 == null;
		object obj36 = !flag15;
		if (obj36 != null)
		{
			goto IL_0aa9;
		}
		bool flag16 = obj30 == null;
		object obj37 = !flag16;
		ex7 = ex6;
		if (obj37 == null)
		{
			if ((nint)obj32 != 5)
			{
				bool flag17 = obj32 == null;
				object obj38 = !flag17;
				if (obj38 != null)
				{
					return;
				}
			}
			List<System.__Canon> list3 = (List<System.__Canon>)(object)logLevelMenuItems;
			int num11 = 0;
			object obj40 = default;
			object obj45 = default;
			while (num11 < list3._size)
			{
				System.__Canon _Canon2 = list3[num11];
				object obj39 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj40, 32));
				// not recovered: Method not found @1833880
				List<System.__Canon> list4 = (List<System.__Canon>)(object)logLevelMenuItems;
				int num12;
				if (num11 != 0)
				{
					bool flag18 = list4 == null;
					object obj41 = !flag18;
					num12 = num11;
					if (obj41 == null)
					{
						goto IL_0a30;
					}
				}
				else
				{
					num12 = list4._size;
				}
				int index = num12 - 1;
				System.__Canon _Canon3 = list4[index];
				object obj42 = (nint)(&obj40) | (nint)8;
				// not recovered: Method not found @1833880
				List<System.__Canon> list5 = (List<System.__Canon>)(object)logLevelMenuItems;
				object obj43 = list5._size - 1;
				int index2 = ((num11 != (nint)obj43) ? (num11 + 1) : 0);
				System.__Canon _Canon4 = list5[index2];
				object obj44 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj40, 16));
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v288 @ X0_v22 (System.__Canon)+30]
				((Selectable)0).navigation = (Navigation)(&obj45);
				list3 = (List<System.__Canon>)(object)logLevelMenuItems;
				num11++;
				bool flag19 = logLevelMenuItems == null;
				object obj46 = !flag19;
				obj45 = 4;
				if (obj46 != null)
				{
					continue;
				}
				goto IL_0a30;
				IL_0a30:
				throw new NullReferenceException();
			}
			return;
		}
		goto IL_0ab7;
		IL_0ac6:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj30 = 1;
		}
		else
		{
			if ((nint)_Canon != 1)
			{
				// not recovered: Method not found @15D4910
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj47 = default;
			ex6 = (OutOfMemoryException)obj47;
		}
		obj32 = 0;
		goto IL_0d68;
	}

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x1C310A4", Offset = "0x1C2D0A4", Length = "0x164")]
	private UIDebugLogLevelMenuItem CreateLogCategoryItem(LogCategory Category)
	{
		// not recovered: Unmanaged memory load: [3CE4398]
		object obj = 0;
		Transform logLevelContentContainer = LogLevelContentContainer;
		// not recovered: Method not found @1F3AE00
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem = default;
		if ((object)uIDebugLogLevelMenuItem != null)
		{
			// not recovered: Unmanaged memory load: [3CE1740]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE43A0]
			object format = 0;
			uIDebugLogLevelMenuItem.SetCategory(Category);
			// not recovered: Method not found @1833988
			object arg = default;
			string text = string.Format((string)format, arg);
			uIDebugLogLevelMenuItem.name = text;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				LogLevel logLevel = instance.GetLogLevel(Category);
				uIDebugLogLevelMenuItem.SetLevel(logLevel);
				GameObject gameObject = uIDebugLogLevelMenuItem.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: true);
					return uIDebugLogLevelMenuItem;
				}
			}
		}
		return (UIDebugLogLevelMenuItem)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x1C31438", Offset = "0x1C2D438", Length = "0x21C")]
	public unsafe void OnLogLevelChanged(LogCategory Category, LogLevel Level)
	{
		bool flag = (byte)(~(ignoreLogLevelChange ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag2 = instance == null;
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem2 = default;
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj2 = default;
		NullReferenceException ex3 = default;
		object obj3;
		LogCategory logCategory = default;
		NullReferenceException ex4;
		if (!flag2)
		{
			LogLevel level = default;
			instance.SetLogLevel(logCategory, level);
			ignoreLogLevelChange = true;
			bool flag3 = logCategory != LogCategory.AllCategories;
			enumerator = (List<System.__Canon>.Enumerator)0;
			nint num = unchecked((nint)null);
			if (flag3)
			{
				goto IL_020f;
			}
			bool flag4 = logLevelMenuItems == null;
			uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num = unchecked((nint)null);
			if (!flag4)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)logLevelMenuItems).GetEnumerator();
				List<System.__Canon>.Enumerator enumerator3 = default;
				List<System.__Canon>.Enumerator enumerator4;
				while (enumerator.MoveNext())
				{
					if ((object)uIDebugLogLevelMenuItem2 != null)
					{
						if (uIDebugLogLevelMenuItem2.logCategory == LogCategory.AllCategories)
						{
							continue;
						}
						EOSManager.EOSSingleton instance2 = EOSManager.Instance;
						if (instance2 != null)
						{
							LogLevel logLevel = instance2.GetLogLevel(uIDebugLogLevelMenuItem2.logCategory);
							uIDebugLogLevelMenuItem2.SetLevel(logLevel);
							level = LogLevel.Off;
							continue;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					NullReferenceException ex2 = new NullReferenceException();
					uIDebugLogLevelMenuItem = null;
					enumerator = enumerator3;
					obj2 = 0;
					enumerator4 = enumerator3;
					ex3 = (NullReferenceException)(&enumerator);
					num = unchecked((nint)null);
					logCategory = LogCategory.Core;
					goto IL_02fd;
				}
				// not recovered: Method not found @277284C
				uIDebugLogLevelMenuItem = null;
				enumerator = enumerator3;
				obj2 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator);
				num = unchecked((nint)null);
				logCategory = LogCategory.Core;
				ex4 = (NullReferenceException)(&enumerator);
				obj3 = 6;
				goto IL_04a2;
			}
		}
		goto IL_02fd;
		IL_04a2:
		bool flag5 = (object)uIDebugLogLevelMenuItem == null;
		object obj4 = !flag5;
		if (obj4 == null)
		{
			if ((nint)obj3 != 6)
			{
				bool flag6 = obj3 == null;
				object obj5 = !flag6;
				if (obj5 == null)
				{
					goto IL_020f;
				}
				return;
			}
			goto IL_029c;
		}
		goto IL_030b;
		IL_020f:
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		bool flag7 = instance3 == null;
		uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem;
		if (!flag7)
		{
			LogLevel logLevel2 = instance3.GetLogLevel(LogCategory.AllCategories);
			bool flag8 = (object)allCategoriesMenuItem == null;
			uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem;
			LogLevel level = LogLevel.Off;
			logCategory = LogCategory.AllCategories;
			if (!flag8)
			{
				allCategoriesMenuItem.SetLevel(logLevel2);
				goto IL_029c;
			}
		}
		goto IL_02fd;
		IL_029c:
		ignoreLogLevelChange = false;
		return;
		IL_047f:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_030b:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex5;
		if (logCategory == LogCategory.Friends)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			uIDebugLogLevelMenuItem = (UIDebugLogLevelMenuItem)1;
			obj6 = obj2;
		}
		else
		{
			bool flag9 = logCategory != LogCategory.Auth;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag9)
			{
				goto IL_047f;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj2 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag10 = obj6 == null;
		object obj8 = !flag10;
		if (obj8 == null)
		{
			logCategory = LogCategory.Core;
			ex4 = ex3;
			obj3 = 0;
			goto IL_04a2;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		logCategory = LogCategory.Core;
		ex5 = ex7;
		goto IL_047f;
		IL_02fd:
		ex4 = new NullReferenceException();
		goto IL_030b;
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x1C31654", Offset = "0x1C2D654", Length = "0xA0")]
	public void ScrollToLogLevelItem(UIDebugLogLevelMenuItem item)
	{
		int num = ((List<System.__Canon>)(object)logLevelMenuItems).IndexOf((System.__Canon)(object)item);
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		if (obj == null)
		{
			List<UIDebugLogLevelMenuItem> list = logLevelMenuItems;
			object obj2 = list._size - 1;
			int num3 = num / obj2;
			float verticalNormalizedPosition = 1f - (float)num3;
			LogLevelScrollView.verticalNormalizedPosition = verticalNormalizedPosition;
		}
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x1C316F4", Offset = "0x1C2D6F4", Length = "0x2BC")]
	public unsafe void ToggleLogLevelMenu()
	{
		bool flag = (object)LogLevelScrollView == null;
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem2 = default;
		UIDebugLogLevelMenuItem uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		IntPtr intPtr = default;
		bool flag2 = (byte)(nint)intPtr != 0;
		UIDebugLog uIDebugLog = this;
		object obj6 = default;
		NullReferenceException ex3 = default;
		object obj7;
		NullReferenceException ex4;
		if (!flag)
		{
			GameObject gameObject = LogLevelScrollView.gameObject;
			bool flag3 = (object)gameObject == null;
			uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = false;
			uIDebugLog = this;
			if (!flag3)
			{
				bool activeSelf = gameObject.activeSelf;
				bool flag4 = !activeSelf;
				object obj = !flag4;
				if (obj == null)
				{
					List<UIDebugLogLevelMenuItem> list = logLevelMenuItems;
					bool flag5 = logLevelMenuItems == null;
					uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag2 = false;
					uIDebugLog = this;
					if (flag5)
					{
						goto IL_05fc;
					}
					if (list._size == 0)
					{
						return;
					}
				}
				bool flag6 = (object)LogLevelScrollView == null;
				uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				flag2 = false;
				uIDebugLog = this;
				if (!flag6)
				{
					GameObject gameObject2 = LogLevelScrollView.gameObject;
					bool flag7 = (object)LogLevelScrollView == null;
					uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag2 = false;
					uIDebugLog = this;
					if (!flag7)
					{
						GameObject gameObject3 = LogLevelScrollView.gameObject;
						bool flag8 = (object)gameObject3 == null;
						uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag2 = false;
						uIDebugLog = this;
						if (!flag8)
						{
							bool activeSelf2 = gameObject3.activeSelf;
							bool flag9 = (object)gameObject2 == null;
							uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag2 = false;
							uIDebugLog = this;
							if (!flag9)
							{
								object obj2 = !activeSelf2;
								flag2 = (byte)(1 & obj2) != 0;
								gameObject2.SetActive(flag2);
								bool flag10 = (object)LogLevelScrollView == null;
								uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
								enumerator = (List<System.__Canon>.Enumerator)0;
								object obj3 = 0;
								uIDebugLog = this;
								if (!flag10)
								{
									GameObject gameObject4 = LogLevelScrollView.gameObject;
									bool flag11 = (object)gameObject4 == null;
									uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
									enumerator = (List<System.__Canon>.Enumerator)0;
									obj3 = 0;
									flag2 = false;
									uIDebugLog = this;
									if (!flag11)
									{
										if (!gameObject4.activeSelf)
										{
											return;
										}
										bool flag12 = logLevelMenuItems == null;
										uIDebugLogLevelMenuItem = uIDebugLogLevelMenuItem2;
										enumerator = (List<System.__Canon>.Enumerator)0;
										obj3 = 0;
										flag2 = false;
										uIDebugLog = this;
										if (!flag12)
										{
											List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)logLevelMenuItems).GetEnumerator();
											object obj4 = 0;
											obj3 = 0;
											List<System.__Canon>.Enumerator enumerator3 = default;
											List<System.__Canon>.Enumerator enumerator4;
											while (enumerator.MoveNext())
											{
												if ((object)uIDebugLogLevelMenuItem2 != null)
												{
													bool flag13 = obj4 == null;
													object obj5 = !flag13;
													if (obj5 == null)
													{
														obj4 = 1;
													}
													EOSManager.EOSSingleton instance = EOSManager.Instance;
													if (instance != null)
													{
														LogLevel logLevel = instance.GetLogLevel(uIDebugLogLevelMenuItem2.logCategory);
														uIDebugLogLevelMenuItem2.SetLevel(logLevel);
														obj3 = 0;
														continue;
													}
												}
												else
												{
													NullReferenceException ex = new NullReferenceException();
												}
												NullReferenceException ex2 = new NullReferenceException();
												uIDebugLogLevelMenuItem = null;
												enumerator = enumerator3;
												obj6 = 0;
												enumerator4 = enumerator3;
												ex3 = (NullReferenceException)(&enumerator);
												flag2 = false;
												uIDebugLog = this;
												goto IL_05fc;
											}
											// not recovered: Method not found @277284C
											uIDebugLogLevelMenuItem = null;
											enumerator = enumerator3;
											obj6 = 0;
											enumerator4 = enumerator3;
											ex3 = (NullReferenceException)(&enumerator);
											flag2 = false;
											ex4 = (NullReferenceException)(&enumerator);
											obj7 = 6;
											uIDebugLog = this;
											goto IL_07e0;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_05fc;
		IL_07e0:
		bool flag14 = (object)uIDebugLogLevelMenuItem == null;
		object obj8 = !flag14;
		if (obj8 == null)
		{
			if ((nint)obj7 != 6)
			{
				bool flag15 = obj7 == null;
				object obj9 = !flag15;
				if (obj9 != null)
				{
					return;
				}
			}
			EventSystem current = EventSystem.current;
			if (uIDebugLog.logLevelMenuItems != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)uIDebugLog.logLevelMenuItems)[0];
				bool flag16 = _Canon == null;
				object obj3 = 0;
				flag2 = false;
				uIDebugLog = (UIDebugLog)(object)current;
				if (!flag16)
				{
					// not recovered: Unmanaged memory load: [v139 @ X0_v9 (System.__Canon)+30]
					bool flag17 = (nint)0 == 0;
					obj3 = 0;
					flag2 = false;
					uIDebugLog = (UIDebugLog)(object)current;
					if (!flag17)
					{
						// not recovered: Unmanaged memory load: [v139 @ X0_v9 (System.__Canon)+30]
						GameObject selectedGameObject = ((Component)0).gameObject;
						bool flag18 = (object)current == null;
						obj3 = 0;
						flag2 = false;
						uIDebugLog = (UIDebugLog)(object)current;
						if (!flag18)
						{
							current.SetSelectedGameObject(selectedGameObject);
							return;
						}
					}
				}
			}
			goto IL_05fc;
		}
		goto IL_060a;
		IL_060a:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex5;
		if ((flag2 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			uIDebugLogLevelMenuItem = (UIDebugLogLevelMenuItem)1;
			obj10 = obj6;
		}
		else
		{
			bool flag19 = !flag2;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag19)
			{
				goto IL_07bd;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj6 = obj11;
		}
		// not recovered: Method not found @277284C
		bool flag20 = obj10 == null;
		object obj12 = !flag20;
		if (obj12 == null)
		{
			flag2 = false;
			ex4 = ex3;
			obj7 = 0;
			goto IL_07e0;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		flag2 = false;
		ex5 = ex7;
		goto IL_07bd;
		IL_07bd:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_05fc:
		ex4 = new NullReferenceException();
		goto IL_060a;
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x1C319B0", Offset = "0x1C2D9B0", Length = "0x138")]
	private void OnEnable()
	{
		if (~(DisableOnScreenLog ? 1u : 0u) == 0)
		{
			Text uIDebugLogText = UIDebugLogText;
			if ((object)UIDebugLogText == null)
			{
				goto IL_0189;
			}
			// not recovered: Unmanaged memory load: [3CE43E0]
			object obj = 0;
			nint num = (nint)uIDebugLogText;
			// not recovered: Indirect call: [v55 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE43D0]
			object obj2 = 0;
			object obj3 = default;
			Application.LogCallback value = new Application.LogCallback(this, (IntPtr)obj3);
			// not recovered: Unmanaged memory load: [3CE43D8]
			obj3 = 0;
			Application.logMessageReceived += value;
		}
		GameObject[] optionElements = OptionElements;
		if (OptionElements == null)
		{
			goto IL_0189;
		}
		object obj4 = optionElements.Length;
		if (optionElements.Length < 1)
		{
			goto IL_017d;
		}
		object obj5 = OptionElements + 32;
		object obj6 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
			object obj7 = !flag;
			if (obj7 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v61 @ X22_v5+v63 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v61 @ X22_v5+v63 @ X21_v6*8]
				((GameObject)0).SetActive(value: false);
				obj4 = optionElements.Length;
				obj6++;
				if ((nint)obj6 < optionElements.Length)
				{
					continue;
				}
				goto IL_017d;
			}
			goto IL_0189;
		}
		goto IL_0197;
		IL_0189:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0197;
		IL_017d:
		optionsVisible = false;
		return;
		IL_0197:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x1C31AE8", Offset = "0x1C2DAE8", Length = "0xDC")]
	private void OnDisable()
	{
		if (~(DisableOnScreenLog ? 1u : 0u) == 0)
		{
			Text uIDebugLogText = UIDebugLogText;
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			nint num = (nint)uIDebugLogText;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X9_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v50 @ X9_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v13+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Indirect jump: v55 @ X3_v2 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE43D0]
		object obj7 = 0;
		object obj8 = default;
		Application.LogCallback value = new Application.LogCallback(this, (IntPtr)obj8);
		// not recovered: Unmanaged memory load: [3CE43D8]
		obj8 = 0;
		Application.logMessageReceived -= value;
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x1C31BC4", Offset = "0x1C2DBC4", Length = "0x3F0")]
	private unsafe void UpdateLogCache(string entry, string stackTrace, LogType type)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7768]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE43F0]
		object obj3 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int num = (int)obj2;
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = default;
		string text = dateTime.ToString((string)obj3);
		string[] array = default;
		bool flag = array == null;
		string text2 = entry;
		string[] array2 = array;
		if (flag)
		{
			goto IL_08f1;
		}
		object obj4 = array + 32;
		obj4 = text;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE4400]
		object obj5 = 0;
		object obj6 = array + 40;
		obj6 = obj5;
		// not recovered: Method not found @1833880
		object obj7 = default;
		string text3 = ((Enum)(&obj7)).ToString();
		// not recovered: Unmanaged memory load: [v341 @ X23_v11-10]
		bool flag2 = (nint)0 < (nint)2;
		object obj8 = !flag2;
		// not recovered: Unmanaged memory load: [v341 @ X23_v11-10]
		object obj9 = -2;
		bool flag3 = obj9 == null;
		object obj10 = ~obj8;
		object obj11 = obj10 | flag3;
		string text4;
		object obj14;
		object obj15;
		bool flag5;
		bool flag6;
		int num2;
		int num3;
		int num4;
		bool flag7;
		bool flag8;
		if (obj11 == null)
		{
			object obj12 = array + 48;
			obj12 = text3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE43F8]
			object obj13 = 0;
			obj3 = array + 56;
			obj3 = obj13;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-20]
			bool flag4 = (nint)0 < (nint)4;
			obj14 = !flag4;
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-20]
			obj15 = -4;
			flag5 = (nint)obj15 < 0;
			flag6 = obj15 == null;
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-20]
			num2 = (int)((nint)0 ^ (nint)4);
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-20]
			num3 = 0 ^ obj15;
			num4 = num2 & num3;
			flag7 = num4 < 0;
			object obj16 = ~obj14;
			flag8 = (byte)((obj16 | flag6) ? 1 : 0) != 0;
			if (!flag8)
			{
				object obj17 = array + 64;
				obj17 = entry;
				// not recovered: Method not found @1833880
				text4 = string.Concat(array);
				if (type == LogType.Error)
				{
					goto IL_03d3;
				}
				bool flag9 = type < LogType.Warning;
				obj14 = !flag9;
				obj15 = type - 2;
				flag5 = (nint)obj15 < 0;
				flag6 = type == LogType.Warning;
				num2 = (int)(type ^ LogType.Warning);
				num3 = type ^ obj15;
				num4 = num2 & num3;
				flag7 = num4 < 0;
				if (!flag6)
				{
					bool flag10 = type < LogType.Exception;
					obj14 = !flag10;
					obj15 = type - 4;
					flag5 = (nint)obj15 < 0;
					flag6 = obj15 == null;
					num2 = (int)(type ^ LogType.Exception);
					num3 = type ^ obj15;
					num4 = num2 & num3;
					flag7 = num4 < 0;
					flag8 = type != LogType.Exception;
					if (!flag8)
					{
						goto IL_03d3;
					}
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj18 = 0;
					object obj19 = obj18;
					// not recovered: Unmanaged memory load: [v488 @ X8_v45+98]
					num = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE4408]
					num = 0;
				}
				goto IL_0a7b;
			}
		}
		goto IL_0a4c;
		IL_0a4c:
		throw new IndexOutOfRangeException();
		IL_03d3:
		// not recovered: Unmanaged memory load: [3CE4410]
		num = 0;
		goto IL_0a7b;
		IL_0a7b:
		string text5 = (string)((int*)num)->m_value;
		bool flag11 = string.IsNullOrEmpty((string)((int*)num)->m_value);
		bool flag12 = !flag11;
		object obj20 = !flag12;
		text2 = text4;
		if (obj20 == null)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			LogType logType = default;
			bool flag13 = logType == LogType.Error;
			text2 = text4;
			array2 = (string[])((int*)num)->m_value;
			if (flag13)
			{
				goto IL_08f1;
			}
			// not recovered: Unmanaged memory load: [3CD95E8]
			object obj21 = 0;
			object obj22 = logType + 32;
			obj22 = obj21;
			// not recovered: Method not found @1833880
			obj3 = logType + 40;
			obj3 = ((int*)num)->m_value;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-10]
			bool flag14 = (nint)0 < (nint)2;
			object obj23 = !flag14;
			// not recovered: Unmanaged memory load: [v226 @ X23_v4-10]
			object obj24 = -2;
			bool flag15 = obj24 == null;
			object obj25 = ~obj23;
			object obj26 = obj25 | flag15;
			if (obj26 == null)
			{
				// not recovered: Unmanaged memory load: [3CD62F0]
				object obj27 = 0;
				object obj28 = logType + 48;
				obj28 = obj27;
				// not recovered: Method not found @1833880
				text5 = (string)(logType + 56);
				text5 = text4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v218 @ X22_v9 (System.String)-20]
				bool flag16 = (nint)0 < (nint)4;
				obj14 = !flag16;
				// not recovered: Unmanaged memory load: [v218 @ X22_v9 (System.String)-20]
				obj15 = -4;
				flag5 = (nint)obj15 < 0;
				flag6 = obj15 == null;
				// not recovered: Unmanaged memory load: [v218 @ X22_v9 (System.String)-20]
				num2 = (int)((nint)0 ^ (nint)4);
				// not recovered: Unmanaged memory load: [v218 @ X22_v9 (System.String)-20]
				num3 = 0 ^ obj15;
				num4 = num2 & num3;
				flag7 = num4 < 0;
				object obj29 = ~obj14;
				flag8 = (byte)((obj29 | flag6) ? 1 : 0) != 0;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [3CD7290]
					num = 0;
					object obj30 = logType + 64;
					obj30 = ((int*)num)->m_value;
					// not recovered: Method not found @1833880
					string text6 = string.Concat((string[])logType);
					text2 = text6;
					goto IL_0acb;
				}
			}
			goto IL_0a4c;
		}
		goto IL_0acb;
		IL_08f1:
		NullReferenceException ex = new NullReferenceException();
		Queue<System.__Canon> queue = (Queue<System.__Canon>)(object)ex;
		goto IL_0907;
		IL_0907:
		queue.Enqueue((System.__Canon)(object)text2);
		Queue<System.__Canon> queue2 = (Queue<System.__Canon>)(object)logCacheList;
		if (logCacheList != null)
		{
			bool flag17 = queue2._size < 101;
			obj14 = !flag17;
			obj15 = queue2._size - 101;
			flag5 = (nint)obj15 < 0;
			flag6 = obj15 == null;
			num2 = queue2._size ^ 0x65;
			num3 = queue2._size ^ obj15;
			num4 = num2 & num3;
			flag7 = num4 < 0;
			if (queue2._size >= 101)
			{
				text2 = (string)_currentLogStringLength;
				System.__Canon _Canon = ((Queue<System.__Canon>)(object)logCacheList).Dequeue();
				if (_Canon == null)
				{
					goto IL_08f1;
				}
				int currentLogStringLength = _currentLogStringLength;
				// not recovered: Unmanaged memory load: [v185 @ X0_v12 (System.__Canon)+10]
				int currentLogStringLength2 = (int)((nint)currentLogStringLength - (nint)0);
				_currentLogStringLength = currentLogStringLength2;
			}
			_dirty = true;
			return;
		}
		goto IL_08f1;
		IL_0acb:
		bool flag18 = text2 == null;
		array2 = (string[])(object)text5;
		if (!flag18)
		{
			num = _currentLogStringLength;
			Queue<System.__Canon> queue3 = (Queue<System.__Canon>)(object)logCacheList;
			array2 = (string[])(text2._stringLength + _currentLogStringLength);
			_currentLogStringLength = (int)array2;
			if (logCacheList != null)
			{
				// not recovered: Unmanaged memory load: [3CD9CF0]
				obj3 = 0;
				bool flag19 = flag8;
				int num5 = num4;
				int num6 = num3;
				int num7 = num2;
				object obj31 = obj15;
				bool flag20 = flag7;
				object obj32 = obj14;
				bool flag21 = flag6;
				bool flag22 = flag5;
				string[] array3 = array2;
				while (true)
				{
					num = queue3._size;
					bool flag23 = queue3._size == 0;
					flag8 = flag19;
					num4 = num5;
					num3 = num6;
					num2 = num7;
					obj15 = obj31;
					flag7 = flag20;
					obj14 = obj32;
					flag6 = flag21;
					flag5 = flag22;
					queue = queue3;
					array2 = array3;
					obj = 10000;
					if (flag23)
					{
						break;
					}
					bool flag24 = (nint)array3 < 10000;
					obj14 = !flag24;
					obj15 = array3 - 10000;
					flag5 = (nint)obj15 < 0;
					flag6 = obj15 == null;
					num2 = array3 ^ 0x2710;
					num3 = (object)array3 ^ obj15;
					num4 = num2 & num3;
					flag7 = num4 < 0;
					flag8 = (nint)array3 <= 10000;
					queue = queue3;
					array2 = array3;
					obj = 10000;
					if (flag8)
					{
						break;
					}
					System.__Canon _Canon2 = queue3.Dequeue();
					bool flag25 = _Canon2 == null;
					array2 = array3;
					obj = 10000;
					if (!flag25)
					{
						queue3 = (Queue<System.__Canon>)(object)logCacheList;
						string[] array4 = array3;
						// not recovered: Unmanaged memory load: [v183 @ X0_v37 (System.__Canon)+10]
						array2 = (string[])(array4 - 0);
						_currentLogStringLength = (int)array2;
						bool flag26 = logCacheList == null;
						object obj33 = !flag26;
						obj = 10000;
						flag19 = flag8;
						num5 = num4;
						num6 = num3;
						num7 = num2;
						obj31 = obj15;
						flag20 = flag7;
						obj32 = obj14;
						flag21 = flag6;
						flag22 = flag5;
						array3 = array2;
						if (obj33 != null)
						{
							continue;
						}
					}
					goto IL_08f1;
				}
				goto IL_0907;
			}
		}
		goto IL_08f1;
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x1C31FB4", Offset = "0x1C2DFB4", Length = "0x244")]
	private unsafe string GetLastEntries()
	{
		object obj5;
		object obj10 = default;
		Queue<System.__Canon>.Enumerator enumerator5 = default;
		string text5;
		object obj11;
		string text;
		if (~(_dirty ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v56 @ X8_v6+98]
			object obj3 = 0;
			text = (string)obj3;
			object obj4 = this + 80;
			obj4 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v59 @ X20_v6-10]
			bool flag = (nint)0 == 0;
			object obj6 = default;
			obj5 = obj6;
			Queue<System.__Canon>.Enumerator enumerator = (Queue<System.__Canon>.Enumerator)0;
			if (flag)
			{
				goto IL_02bf;
			}
			// not recovered: Unmanaged memory load: [3CD4B90]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X20_v6-10]
			Queue<System.__Canon>.Enumerator enumerator2 = ((Queue<System.__Canon>)0).GetEnumerator();
			Queue<System.__Canon>.Enumerator enumerator3 = default;
			Queue<System.__Canon>.Enumerator enumerator4;
			while (enumerator.MoveNext())
			{
				System.__Canon current = enumerator.Current;
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v346 @ X8_v19+98]
				object obj9 = 0;
				text = (string)obj9;
				if (!(textFilter != (string)obj9))
				{
					goto IL_0198;
				}
				string text3;
				if (current != null)
				{
					string text2 = ((string)(object)current).ToLower();
					bool flag2 = text2 == null;
					text = null;
					if (!flag2)
					{
						bool flag3 = text2.Contains(textFilter);
						bool flag4 = !flag3;
						text3 = null;
						if (flag4)
						{
							continue;
						}
						goto IL_0198;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				text3 = null;
				obj5 = 0;
				enumerator = enumerator3;
				obj10 = 0;
				enumerator4 = enumerator3;
				enumerator5 = (Queue<System.__Canon>.Enumerator)(&enumerator);
				goto IL_02bf;
				IL_0198:
				string text4 = (string)obj4 + (string)obj7 + (string)(object)current;
				obj4 = text4;
				// not recovered: Method not found @1833880
				text3 = (string)(object)current;
			}
			enumerator.Dispose();
			obj5 = 0;
			enumerator = enumerator3;
			obj10 = 0;
			enumerator4 = enumerator3;
			enumerator5 = (Queue<System.__Canon>.Enumerator)(&enumerator);
			text = null;
			text5 = (string)(&enumerator);
			obj11 = 6;
			goto IL_0458;
		}
		goto IL_0488;
		IL_02cd:
		// not recovered: Method not found @186C100
		object obj12;
		OutOfMemoryException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
			obj12 = obj10;
		}
		else
		{
			bool flag5 = (nint)text != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag5)
			{
				goto IL_0435;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @3AE3D80
			obj10 = obj13;
		}
		((Queue<System.__Canon>.Enumerator*)enumerator5)->Dispose();
		bool flag6 = obj12 == null;
		object obj14 = !flag6;
		if (obj14 == null)
		{
			text = null;
			text5 = (string)enumerator5;
			obj11 = 0;
			goto IL_0458;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text = null;
		ex3 = ex5;
		goto IL_0435;
		IL_0430:
		return text5;
		IL_0458:
		bool flag7 = obj5 == null;
		object obj15 = !flag7;
		NullReferenceException ex6 = (NullReferenceException)(object)text5;
		if (obj15 != null)
		{
			goto IL_02cd;
		}
		if ((nint)obj11 != 6)
		{
			bool flag8 = obj11 == null;
			object obj16 = !flag8;
			if (obj16 != null)
			{
				goto IL_0430;
			}
		}
		_dirty = false;
		goto IL_0488;
		IL_02bf:
		ex6 = new NullReferenceException();
		goto IL_02cd;
		IL_0435:
		// not recovered: Method not found @160432C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_0488:
		text5 = logCache;
		goto IL_0430;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x1C321F8", Offset = "0x1C2E1F8", Length = "0x48")]
	public void OnTextFilterEdit(string newFilter)
	{
		string text = newFilter.Trim();
		string text2 = text.ToLower();
		object obj = this + 88;
		obj = text2;
		// not recovered: Method not found @1833880
		_ = 1;
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x1C32240", Offset = "0x1C2E240", Length = "0x7C")]
	public void ToggleOptions()
	{
		GameObject[] optionElements = OptionElements;
		bool flag = (byte)((optionsVisible ? 1u : 0u) ^ 1u) != 0;
		optionsVisible = flag;
		if (OptionElements == null)
		{
			goto IL_00fd;
		}
		object obj = optionElements.Length;
		if (optionElements.Length < 1)
		{
			return;
		}
		object obj2 = OptionElements + 32;
		object obj3 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag2;
			if (obj4 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v36 @ X22_v5+v38 @ X21_v6*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v36 @ X22_v5+v38 @ X21_v6*8]
				((GameObject)0).SetActive(optionsVisible);
				obj = optionElements.Length;
				obj3++;
				if ((nint)obj3 >= optionElements.Length)
				{
					return;
				}
				continue;
			}
			goto IL_00fd;
		}
		goto IL_010b;
		IL_00fd:
		NullReferenceException ex = new NullReferenceException();
		goto IL_010b;
		IL_010b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0x1C322BC", Offset = "0x1C2E2BC", Length = "0xE4")]
	public void ToggleExpand()
	{
		object obj;
		if (~(userScroll ? 1u : 0u) == 0)
		{
			obj = 0;
		}
		else
		{
			float verticalNormalizedPosition = ScrollRect.verticalNormalizedPosition;
			// not recovered: Unmanaged memory load: [A1DE9C]
			bool flag = verticalNormalizedPosition < 0f;
			object obj2 = !flag;
			float num = verticalNormalizedPosition;
			// not recovered: Unmanaged memory load: [A1DE9C]
			float num2 = num - 0f;
			bool flag2 = num2 == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag2;
			obj = obj4;
		}
		bool flag3 = (byte)((expanded ? 1u : 0u) ^ 1u) != 0;
		expanded = flag3;
		bool flag4 = (byte)(~(visible ? 1u : 0u)) != 0;
		object obj5 = !flag4;
		if (obj5 == null)
		{
			ToggleLogVisibility();
		}
		UISampleSceneUIContainer demoSceneContainer = DemoSceneContainer;
		LayoutElement containerLayout = demoSceneContainer.ContainerLayout;
		bool flag5 = (byte)(~(expanded ? 1u : 0u)) != 0;
		object obj6 = !flag5;
		float num3 = 0f;
		if (obj6 == null)
		{
			num3 = demoSceneContainer.InitialFlexHeight;
		}
		nint num4 = (nint)containerLayout;
		// not recovered: Indirect call: [v145 @ X8_v8 (Il2CppClass<UnityEngine.UI.LayoutElement>)+430] (should have been resolved before IL gen)
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CE4428]
			object methodName = 0;
			// not recovered: Unmanaged memory load: [A1DDC8]
			Invoke((string)methodName, 0f);
		}
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x1C323A0", Offset = "0x1C2E3A0", Length = "0x9C")]
	public void ToggleLogVisibility()
	{
		bool flag = (byte)((visible ? 1u : 0u) ^ 1u) != 0;
		visible = flag;
		GameObject gameObject = DebugLogContainer.gameObject;
		gameObject.SetActive(visible);
		if (~(visible ? 1u : 0u) == 0)
		{
			if (~(expanded ? 1u : 0u) != 0)
			{
				return;
			}
			UISampleSceneUIContainer demoSceneContainer = DemoSceneContainer;
			LayoutElement containerLayout = demoSceneContainer.ContainerLayout;
			nint num = (nint)containerLayout;
			// not recovered: Unmanaged memory load: [v73 @ X8_v9 (Il2CppClass<UnityEngine.UI.LayoutElement>)+438]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v73 @ X8_v9 (Il2CppClass<UnityEngine.UI.LayoutElement>)+430]
			object obj2 = 0;
			float num2 = 0f;
		}
		else
		{
			UISampleSceneUIContainer demoSceneContainer2 = DemoSceneContainer;
			LayoutElement containerLayout = demoSceneContainer2.ContainerLayout;
			nint num3 = (nint)containerLayout;
			float num2 = demoSceneContainer2.InitialFlexHeight;
			// not recovered: Unmanaged memory load: [v69 @ X9_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+438]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v69 @ X9_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+430]
			object obj2 = 0;
		}
		// not recovered: Indirect jump: v53 @ X2_v3 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0x1C3246C", Offset = "0x1C2E46C", Length = "0x198")]
	private void Update()
	{
		if (~(DisableOnScreenLog ? 1u : 0u) == 0)
		{
			goto IL_000a;
		}
		goto IL_00d5;
		IL_000a:
		if (FPSValue != null)
		{
			float deltaTime = Time.deltaTime;
			float num = deltaTime - deltaTime_FPS;
			float num2 = num;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num3 = num2 * 0f;
			float num4 = (deltaTime_FPS += num3);
			if (num4 == 0f)
			{
				Text fPSValue = FPSValue;
				// not recovered: Unmanaged memory load: [3CE4430]
				object obj = 0;
				nint num5 = (nint)fPSValue;
				// not recovered: Indirect jump: [v183 @ X9_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				goto IL_00d5;
			}
			Text fPSValue2 = FPSValue;
			double num6 = 1.0 / (double)num4;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			float num7 = default;
			string text = num7.ToString();
			nint num8 = (nint)fPSValue2;
			// not recovered: Indirect call: [v134 @ X8_v17 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			return;
		}
		return;
		IL_00d5:
		if (~(_dirty ? 1u : 0u) == 0)
		{
			Text uIDebugLogText = UIDebugLogText;
			string lastEntries = GetLastEntries();
			nint num9 = (nint)uIDebugLogText;
			// not recovered: Indirect call: [v141 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			bool flag = (byte)(~(userScroll ? 1u : 0u)) != 0;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CE4428]
				object methodName = 0;
				// not recovered: Unmanaged memory load: [A1DDC8]
				Invoke((string)methodName, 0f);
			}
		}
		goto IL_000a;
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x1C32604", Offset = "0x1C2E604", Length = "0x1C")]
	private void ScrollToBottom()
	{
		ScrollRect.verticalNormalizedPosition = 0f;
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0x1C32620", Offset = "0x1C2E620", Length = "0xC0")]
	public UIDebugLog()
	{
		// not recovered: Unmanaged memory load: [3CD9E68]
		object obj = 0;
		Queue<System.__Canon> queue = new Queue<System.__Canon>();
		object obj2 = this + 64;
		obj2 = queue;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v56 @ X8_v3+98]
		object obj5 = 0;
		object obj6 = this + 80;
		obj6 = obj5;
		// not recovered: Method not found @1833880
		object obj7 = obj3;
		// not recovered: Unmanaged memory load: [v61 @ X8_v5+98]
		object obj8 = 0;
		object obj9 = this + 88;
		obj9 = obj8;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
