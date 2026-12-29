using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using PlayEveryWare.EpicOnlineServices.Events;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C8")]
public class UITitleStorageMenu : SampleMenu
{
	[Header("Title Storage UI")]
	[Token(Token = "0x40003F3")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField AddTagTextBox;

	[Token(Token = "0x40003F4")]
	[FieldOffset(Offset = "0x40")]
	public UIConsoleInputField FileNameTextBox;

	[Token(Token = "0x40003F5")]
	[FieldOffset(Offset = "0x48")]
	public GameObject TagContentParent;

	[Token(Token = "0x40003F6")]
	[FieldOffset(Offset = "0x50")]
	public GameObject UITagEntryPrefab;

	[Token(Token = "0x40003F7")]
	[FieldOffset(Offset = "0x58")]
	public GameObject FileNameContentParent;

	[Token(Token = "0x40003F8")]
	[FieldOffset(Offset = "0x60")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40003F9")]
	[FieldOffset(Offset = "0x68")]
	public Text FileContent;

	[Token(Token = "0x40003FA")]
	[FieldOffset(Offset = "0x70")]
	private List<string> CurrentTags;

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x1C51C74", Offset = "0x1C4DC74", Length = "0x60")]
	public void AddTagOnClick()
	{
		UIConsoleInputField addTagTextBox = AddTagTextBox;
		InputField inputField = addTagTextBox.InputField;
		if (AddTag(inputField.m_Text))
		{
			UIConsoleInputField addTagTextBox2 = AddTagTextBox;
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v55 @ X8_v7+98]
			object text = 0;
			addTagTextBox2.InputField.text = (string)text;
		}
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x1C51F70", Offset = "0x1C4DF70", Length = "0x344")]
	public unsafe void ClearTagsOnClick()
	{
		List<string> currentTags = CurrentTags;
		bool flag = CurrentTags == null;
		object obj = 66658304;
		object obj14 = default;
		OutOfMemoryException ex3 = default;
		int size;
		nint num = default;
		object obj15;
		if (!flag)
		{
			size = currentTags._size;
			int version = currentTags._version + 1;
			currentTags._size = 0;
			currentTags._version = version;
			if (currentTags._size >= 1)
			{
				Array.Clear(currentTags._items, 0, currentTags._size);
				num = unchecked((nint)null);
			}
			bool flag2 = (object)TagContentParent == null;
			obj = 66658304;
			if (!flag2)
			{
				Transform transform = TagContentParent.transform;
				bool flag3 = (object)transform == null;
				num = unchecked((nint)null);
				obj = 66658304;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD4D10]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD4D08]
					obj = 0;
					IEnumerator enumerator = transform.GetEnumerator();
					object obj4 = 0;
					num = unchecked((nint)null);
					Component component = default;
					object obj16 = default;
					object obj18 = default;
					object obj20 = default;
					while (true)
					{
						if (enumerator == null)
						{
							goto IL_03e7;
						}
						nint num2 = (nint)enumerator;
						// not recovered: Unmanaged memory load: [v335 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v335 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_01ce;
						}
						// not recovered: Unmanaged memory load: [v335 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj6 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v492 @ X10_v26-8]
							if (0 == (nint)obj2)
							{
								break;
							}
							obj5--;
							obj6 += 16;
							if ((nint)obj5 != 1)
							{
								continue;
							}
							goto IL_01ce;
						}
						object obj7 = num2 + obj6;
						object obj8 = obj7 + 304;
						goto IL_0688;
						IL_070f:
						// not recovered: Unmanaged memory load: [v654 @ X0_v45+8]
						num = 0;
						// not recovered: Indirect call: [v654 @ X0_v45] (should have been resolved before IL gen)
						if ((object)component != null)
						{
							num = (nint)obj3;
							nint num3 = (nint)component;
							// not recovered: Unmanaged memory load: [v657 @ X8_v29 (Il2CppClass<UnityEngine.Component>)+128]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [v212 @ X1_v1 (Il2CppMethodInfo)+128]
							bool flag4 = num4 < 0;
							object obj9 = !flag4;
							object obj10 = ~obj9;
							if (obj10 == null)
							{
								// not recovered: Unmanaged memory load: [v657 @ X8_v29 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v212 @ X1_v1 (Il2CppMethodInfo)+128]
								object obj11 = num5 + 0;
								// not recovered: Unmanaged memory load: [v669 @ X8_v32-8]
								if (0 == num)
								{
									GameObject obj12 = component.gameObject;
									bool flag5 = obj4 == null;
									object obj13 = !flag5;
									if (obj13 == null)
									{
										obj4 = 1;
									}
									UnityEngine.Object.Destroy(obj12);
									num = unchecked((nint)null);
									continue;
								}
							}
							InvalidCastException ex = new InvalidCastException();
							goto IL_03e7;
						}
						goto IL_0403;
						IL_0403:
						NullReferenceException ex2 = new NullReferenceException();
						obj14 = 0;
						ex3 = null;
						obj15 = (object)(&obj16);
						object obj17 = (object)(&obj18);
						goto IL_042f;
						IL_03f5:
						NullReferenceException ex4 = new NullReferenceException();
						goto IL_0403;
						IL_03e7:
						NullReferenceException ex5 = new NullReferenceException();
						goto IL_03f5;
						IL_01ce:
						// not recovered: Method not found @186D9C8
						size = 0;
						goto IL_0688;
						IL_0688:
						// not recovered: Unmanaged memory load: [v562 @ X0_v42+8]
						num = 0;
						// not recovered: Indirect call: [v562 @ X0_v42] (should have been resolved before IL gen)
						object obj19 = obj20 & 1;
						bool flag6 = obj19 == null;
						obj14 = 0;
						ex3 = null;
						obj15 = (object)(&obj16);
						obj17 = (object)(&obj18);
						if (flag6)
						{
							break;
						}
						if (enumerator == null)
						{
							goto IL_03f5;
						}
						nint num6 = (nint)enumerator;
						// not recovered: Unmanaged memory load: [v595 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj21 = 0;
						// not recovered: Unmanaged memory load: [v595 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_02b7;
						}
						// not recovered: Unmanaged memory load: [v595 @ X8_v26 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj22 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v629 @ X10_v21-8]
							if (0 == (nint)obj2)
							{
								break;
							}
							obj21--;
							obj22 += 16;
							if ((nint)obj21 != 1)
							{
								continue;
							}
							goto IL_02b7;
						}
						object obj23 = obj22 + 1;
						object obj24 = num6 + obj23;
						object obj25 = obj24 + 304;
						goto IL_070f;
						IL_02b7:
						// not recovered: Method not found @186D9C8
						size = 1;
						goto IL_070f;
					}
					goto IL_04cd;
				}
			}
		}
		goto IL_042f;
		IL_0799:
		bool flag7 = ex3 == null;
		object obj26 = !flag7;
		if (obj26 == null)
		{
			bool flag8 = obj14 == null;
			object obj27 = !flag8;
			OutOfMemoryException ex6 = ex3;
			if (obj27 == null)
			{
				SelectableStateHandler.NotifySelectableUpdate();
				return;
			}
		}
		else
		{
			OutOfMemoryException ex6 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		NullReferenceException ex7 = ex8;
		goto IL_0776;
		IL_07e5:
		// not recovered: Unmanaged memory load: [v592 @ X0_v17+8]
		num = 0;
		// not recovered: Indirect call: [v592 @ X0_v17] (should have been resolved before IL gen)
		goto IL_0799;
		IL_0776:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_042f:
		NullReferenceException ex9 = new NullReferenceException();
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			bool flag9 = num != 1;
			ex7 = ex9;
			if (flag9)
			{
				goto IL_0776;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj28 = default;
			ex3 = (OutOfMemoryException)obj28;
		}
		goto IL_04cd;
		IL_0598:
		// not recovered: Method not found @186D9C8
		size = 0;
		goto IL_07e5;
		IL_04cd:
		num = (nint)obj;
		// not recovered: Method not found @1833984
		object obj29 = default;
		obj15 = obj29;
		if (obj29 == null)
		{
			goto IL_0799;
		}
		object obj30 = obj29;
		// not recovered: Unmanaged memory load: [v423 @ X8_v11+126]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [v423 @ X8_v11+126]
		if ((nint)0 == 0)
		{
			goto IL_0598;
		}
		// not recovered: Unmanaged memory load: [v423 @ X8_v11+90]
		object obj32 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v567 @ X10_v8-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj31--;
			obj32 += 16;
			if ((nint)obj31 != 1)
			{
				continue;
			}
			goto IL_0598;
		}
		object obj33 = obj30 + obj32;
		object obj34 = obj33 + 304;
		goto IL_07e5;
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x1C522B4", Offset = "0x1C4E2B4", Length = "0x48")]
	public void AddPlatformTagOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE52E0]
		object tag = 0;
		bool flag = AddTag((string)tag);
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1C51CD4", Offset = "0x1C4DCD4", Length = "0x29C")]
	private bool AddTag(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			// not recovered: Unmanaged memory load: [3CE52D8]
			object message = 0;
			Debug.LogError(message);
			goto IL_01b7;
		}
		bool flag = CurrentTags == null;
		System.__Canon _Canon = null;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4DB0]
			object obj = 0;
			nint num = (nint)obj;
			if (((List<System.__Canon>)(object)CurrentTags).Contains((System.__Canon)(object)tag))
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag2 = array == null;
				_Canon = (System.__Canon)1;
				if (!flag2)
				{
					bool flag3 = tag == null;
					System.__Canon _Canon2 = (System.__Canon)1;
					if (!flag3)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v218 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
						_Canon2 = (System.__Canon)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						// not recovered: Unmanaged memory load: [v218 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
						_Canon = (System.__Canon)0;
						if (flag4)
						{
							goto IL_04c6;
						}
					}
					bool flag5 = array.Length == 0;
					_Canon = _Canon2;
					if (!flag5)
					{
						object obj3 = array + 32;
						obj3 = tag;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE52D0]
						object format = 0;
						Debug.LogErrorFormat((string)format, array);
						goto IL_01b7;
					}
					goto IL_04b8;
				}
			}
			else
			{
				List<System.__Canon> currentTags = (List<System.__Canon>)(object)CurrentTags;
				bool flag6 = CurrentTags == null;
				_Canon = (System.__Canon)(object)tag;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj4 = 0;
					System.__Canon[] items = currentTags._items;
					object obj5 = obj4;
					int version = currentTags._version + 1;
					currentTags._version = version;
					bool flag7 = currentTags._items == null;
					_Canon = (System.__Canon)(object)tag;
					if (!flag7)
					{
						bool flag8 = currentTags._size < items.Length;
						object obj6 = !flag8;
						if (obj6 == null)
						{
							int size = currentTags._size + 1;
							currentTags._size = size;
							bool flag9 = currentTags._size < items.Length;
							object obj7 = !flag9;
							_Canon = (System.__Canon)(object)tag;
							if (obj7 != null)
							{
								goto IL_04b8;
							}
							object obj8 = currentTags._items + currentTags._size;
							object obj9 = obj8 + 32;
							obj9 = tag;
							// not recovered: Method not found @1833880
							_Canon = (System.__Canon)(object)tag;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v104 @ X9_v7+38]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v299 @ X8_v21+58]
							num = 0;
							((List<System.__Canon>)(object)CurrentTags).AddWithResize((System.__Canon)(object)tag);
							_Canon = (System.__Canon)(object)tag;
						}
						if ((object)TagContentParent != null)
						{
							Transform transform = TagContentParent.transform;
							// not recovered: Unmanaged memory load: [3CD5EF8]
							object obj11 = 0;
							num = (nint)obj11;
							// not recovered: Method not found @1F3AE00
							object obj12 = default;
							bool flag10 = obj12 == null;
							_Canon = (System.__Canon)(object)transform;
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [3CE52C8]
								object obj13 = 0;
								// not recovered: Method not found @1E8AD04
								UnityEngine.Object obj14 = default;
								if (!(obj14 != null))
								{
									goto IL_0512;
								}
								bool flag11 = (object)obj14 == null;
								num = unchecked((nint)null);
								_Canon = null;
								if (!flag11)
								{
									// not recovered: Unmanaged memory load: [v331 @ X0_v23 (UnityEngine.Object)+20]
									object obj15 = 0;
									// not recovered: Unmanaged memory load: [v331 @ X0_v23 (UnityEngine.Object)+20]
									bool flag12 = (nint)0 == 0;
									num = unchecked((nint)null);
									_Canon = null;
									if (!flag12)
									{
										object obj16 = obj15;
										// not recovered: Indirect call: [v339 @ X8_v20+5E0] (should have been resolved before IL gen)
										goto IL_0512;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_04b8;
		IL_04c6:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (byte)(int)ex3 != 0;
		IL_01b7:
		return false;
		IL_04b8:
		ex = new IndexOutOfRangeException();
		goto IL_04c6;
		IL_0512:
		SelectableStateHandler.NotifySelectableUpdate();
		return true;
	}

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x1C522FC", Offset = "0x1C4E2FC", Length = "0x1A4")]
	public void QueryListOnClick()
	{
		List<string> currentTags = CurrentTags;
		if (currentTags._size != 0)
		{
			TitleStorageService instance = TitleStorageService.Instance;
			// not recovered: Unmanaged memory load: [3CE52E8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE52F0]
			object obj2 = 0;
			System.__Canon[] tags = ((List<System.__Canon>)(object)CurrentTags).ToArray();
			EOSResultEventHandler queryFileListCompleted = new EOSResultEventHandler(this, (IntPtr)obj2);
			instance.QueryFileList((string[])(object)tags, queryFileListCompleted);
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F50]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v82 @ X19_v2+38]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v82 @ X19_v2+38]
		bool flag = (nint)0 == 0;
		object obj6 = !flag;
		if (obj6 == null)
		{
			throw new ArgumentNullException();
		}
		object obj7 = obj5;
		// not recovered: Unmanaged memory load: [v140 @ X0_v6+98]
		object args = 0;
		// not recovered: Unmanaged memory load: [3CE52F8]
		object format = 0;
		Debug.LogErrorFormat((string)format, (object[])args);
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x1C524A0", Offset = "0x1C4E4A0", Length = "0x658")]
	private unsafe void SetFileListUI(Result result)
	{
		IEnumerator enumerator2;
		Result result2 = default;
		IEnumerator enumerator3;
		object obj8 = default;
		IndexOutOfRangeException ex3 = default;
		Result result6 = default;
		Result result3;
		Result result4;
		nint num7;
		List<System.__Canon>.Enumerator enumerator;
		UnityEngine.Object obj2;
		if (result != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD87B0]
			obj2 = (UnityEngine.Object)0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = null;
			result2 = result;
			result3 = (Result)(int)(&result2);
			if (!flag)
			{
				object obj3 = default;
				bool flag2 = obj3 == null;
				result3 = (Result)(int)(&result2);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v334 @ X8_v60 (Il2CppClass<System.Object[]>)+40]
					result3 = Result.Success;
					// not recovered: Method not found @1833984
					object obj4 = default;
					bool flag3 = obj4 == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = null;
					result2 = result;
					// not recovered: Unmanaged memory load: [v334 @ X8_v60 (Il2CppClass<System.Object[]>)+40]
					result4 = Result.Success;
					if (flag3)
					{
						goto IL_0af2;
					}
				}
				bool flag4 = array.Length == 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = null;
				result2 = result;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE5308]
					object format = 0;
					object obj5 = array + 32;
					obj5 = obj3;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_0acd;
			}
		}
		else
		{
			bool flag5 = (object)FileNameContentParent == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = null;
			result3 = result;
			obj2 = (UnityEngine.Object)66658304;
			if (!flag5)
			{
				Transform transform = FileNameContentParent.transform;
				bool flag6 = (object)transform == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = null;
				result3 = Result.Success;
				obj2 = (UnityEngine.Object)66658304;
				if (!flag6)
				{
					enumerator3 = transform.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4D10]
					obj2 = (UnityEngine.Object)0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					Transform transform2 = (Transform)0;
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj6 = 0;
					object obj7 = 0;
					Result result5 = (Result)(int)(&obj8);
					nint num2 = unchecked((nint)null);
					Component component = default;
					object obj20 = default;
					while (true)
					{
						if (enumerator3 == null)
						{
							goto IL_0a2d;
						}
						nint num3 = (nint)enumerator3;
						// not recovered: Unmanaged memory load: [v445 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
						result5 = Result.Success;
						// not recovered: Unmanaged memory load: [v445 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_030a;
						}
						// not recovered: Unmanaged memory load: [v445 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj9 = (nint)0 + (nint)8;
						object obj10;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v607 @ X10_v34-8]
							if (0 == (nint)obj2)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v445 @ X8_v23 (Il2CppClass<System.Collections.IEnumerator>)+126]
							result5 = (Result)(-1);
							obj10 = obj9 + 16;
							bool flag7 = result5 != Result.NoConnection;
							obj9 = obj10;
							if (flag7)
							{
								continue;
							}
							goto IL_030a;
						}
						result5 = (Result)obj9;
						object obj11 = num3 + obj9;
						object obj12 = obj11 + 304;
						obj10 = obj9;
						goto IL_0c79;
						IL_0ce3:
						// not recovered: Unmanaged memory load: [v1053 @ X0_v89+8]
						UnityEngine.Object obj13 = (UnityEngine.Object)0;
						// not recovered: Indirect call: [v1053 @ X0_v89] (should have been resolved before IL gen)
						if ((object)component != null)
						{
							num2 = (nint)transform2;
							nint num4 = (nint)component;
							// not recovered: Unmanaged memory load: [v1093 @ X8_v46 (Il2CppClass<UnityEngine.Component>)+128]
							obj10 = 0;
							// not recovered: Unmanaged memory load: [v584 @ X1_v19 (Il2CppClass<UnityEngine.Transform>)+128]
							result5 = Result.Success;
							// not recovered: Unmanaged memory load: [v1093 @ X8_v46 (Il2CppClass<UnityEngine.Component>)+128]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v584 @ X1_v19 (Il2CppClass<UnityEngine.Transform>)+128]
							bool flag8 = num5 < 0;
							object obj14 = !flag8;
							object obj15 = ~obj14;
							if (obj15 == null)
							{
								// not recovered: Unmanaged memory load: [v1093 @ X8_v46 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num6 = 0;
								// not recovered: Unmanaged memory load: [v584 @ X1_v19 (Il2CppClass<UnityEngine.Transform>)+128]
								object obj16 = num6 + 0;
								// not recovered: Unmanaged memory load: [v1127 @ X8_v49-8]
								if (0 == num2)
								{
									GameObject obj17 = component.gameObject;
									bool flag9 = obj7 == null;
									object obj18 = !flag9;
									if (obj18 == null)
									{
										obj7 = 1;
									}
									UnityEngine.Object.Destroy(obj17);
									num2 = unchecked((nint)null);
									continue;
								}
							}
							InvalidCastException ex = new InvalidCastException();
							goto IL_0a2d;
						}
						goto IL_0a51;
						IL_0a51:
						NullReferenceException ex2 = new NullReferenceException();
						enumerator = (List<System.__Canon>.Enumerator)0;
						ex3 = null;
						result6 = (Result)(int)(&obj8);
						result2 = (Result)(int)(&enumerator2);
						NullReferenceException ex4 = new NullReferenceException();
						NullReferenceException ex5 = new NullReferenceException();
						NullReferenceException ex6 = new NullReferenceException();
						result3 = (Result)obj13;
						NullReferenceException ex7 = new NullReferenceException();
						goto IL_0abf;
						IL_0a3b:
						NullReferenceException ex8 = new NullReferenceException();
						obj13 = (UnityEngine.Object)num2;
						goto IL_0a51;
						IL_0a2d:
						NullReferenceException ex9 = new NullReferenceException();
						goto IL_0a3b;
						IL_030a:
						// not recovered: Method not found @186D9C8
						num7 = unchecked((nint)null);
						goto IL_0c79;
						IL_0c79:
						// not recovered: Unmanaged memory load: [v717 @ X0_v49+8]
						num2 = 0;
						// not recovered: Indirect call: [v717 @ X0_v49] (should have been resolved before IL gen)
						object obj19 = obj20 & 1;
						if (obj19 == null)
						{
							break;
						}
						if (enumerator3 == null)
						{
							goto IL_0a3b;
						}
						nint num8 = (nint)enumerator3;
						// not recovered: Unmanaged memory load: [v914 @ X8_v43 (Il2CppClass<System.Collections.IEnumerator>)+126]
						result5 = Result.Success;
						// not recovered: Unmanaged memory load: [v914 @ X8_v43 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_040f;
						}
						// not recovered: Unmanaged memory load: [v914 @ X8_v43 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj21 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1013 @ X10_v29-8]
							if (0 == (nint)obj2)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v914 @ X8_v43 (Il2CppClass<System.Collections.IEnumerator>)+126]
							result5 = (Result)(-1);
							obj10 = obj21 + 16;
							bool flag10 = result5 != Result.NoConnection;
							obj21 = obj10;
							if (flag10)
							{
								continue;
							}
							goto IL_040f;
						}
						result5 = (Result)(obj21 + 1);
						object obj22 = num8 + (nint)result5;
						object obj23 = obj22 + 304;
						obj10 = obj21;
						goto IL_0ce3;
						IL_040f:
						// not recovered: Method not found @186D9C8
						num7 = 1;
						goto IL_0ce3;
					}
					Result result7 = (Result)(int)(&enumerator2);
					// not recovered: Unmanaged memory load: [3CD4D08]
					transform2 = (Transform)0;
					result3 = (Result)transform2;
					// not recovered: Method not found @1833984
					Result result8 = (Result)(int)(&obj8);
					int num9 = default;
					((Result*)(int)result8)->value__ = num9;
					if (num9 == 0)
					{
						goto IL_0d4a;
					}
					int value = ((int*)num9)->m_value;
					// not recovered: Unmanaged memory load: [v1024 @ X8_v39 (System.Int32)+126]
					result5 = Result.Success;
					// not recovered: Unmanaged memory load: [v1024 @ X8_v39 (System.Int32)+126]
					if ((nint)0 == 0)
					{
						goto IL_0602;
					}
					// not recovered: Unmanaged memory load: [v1024 @ X8_v39 (System.Int32)+90]
					object obj24 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1114 @ X10_v22-8]
						if (0 == (nint)transform2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v1024 @ X8_v39 (System.Int32)+126]
						result5 = (Result)(-1);
						object obj10 = obj24 + 16;
						bool flag11 = result5 != Result.NoConnection;
						obj24 = obj10;
						if (flag11)
						{
							continue;
						}
						goto IL_0602;
					}
					result5 = (Result)obj24;
					object obj25 = value + obj24;
					object obj26 = obj25 + 304;
					goto IL_0da4;
				}
			}
		}
		goto IL_0abf;
		IL_0b13:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		Result result9;
		OutOfMemoryException ex11;
		if (result3 == Result.InvalidCredentials)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex3 = (IndexOutOfRangeException)1;
			result9 = result6;
		}
		else
		{
			bool flag12 = result3 != Result.NoConnection;
			ex11 = ex10;
			if (flag12)
			{
				goto IL_0e55;
			}
			// not recovered: Method not found @3AE3D70
			object obj27 = default;
			result9 = (Result)obj27;
			// not recovered: Method not found @3AE3D80
			result6 = (Result)obj27;
		}
		// not recovered: Method not found @277284C
		bool flag13 = result9 == Result.Success;
		result3 = Result.Success;
		IndexOutOfRangeException ex12 = (IndexOutOfRangeException)result2;
		if (flag13)
		{
			bool flag14 = ex3 == null;
			object obj28 = !flag14;
			if (obj28 == null)
			{
				return;
			}
			goto IL_0adb;
		}
		OutOfMemoryException ex13 = new OutOfMemoryException();
		result3 = Result.Success;
		ex11 = ex13;
		goto IL_0e55;
		IL_0acd:
		ex12 = new IndexOutOfRangeException();
		goto IL_0adb;
		IL_0adb:
		// not recovered: Method not found @186C100
		result4 = result3;
		goto IL_0af2;
		IL_0602:
		// not recovered: Method not found @186D9C8
		num7 = unchecked((nint)null);
		goto IL_0da4;
		IL_0e55:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0d4a:
		enumerator = (List<System.__Canon>.Enumerator)0;
		ex3 = null;
		result6 = (Result)(int)(&obj8);
		enumerator2 = enumerator3;
		result2 = (Result)(int)(&enumerator2);
		obj2 = (UnityEngine.Object)5;
		goto IL_0b13;
		IL_0af2:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex14 = new ArgumentNullException();
		result3 = Result.Success;
		goto IL_0b13;
		IL_0da4:
		// not recovered: Unmanaged memory load: [v1134 @ X0_v83+8]
		result3 = Result.Success;
		// not recovered: Indirect call: [v1134 @ X0_v83] (should have been resolved before IL gen)
		goto IL_0d4a;
		IL_0abf:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_0acd;
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x1C52AF8", Offset = "0x1C4EAF8", Length = "0x24")]
	public void FileNameEntryOnClick(string fileName)
	{
		UIConsoleInputField fileNameTextBox = FileNameTextBox;
		fileNameTextBox.InputField.text = fileName;
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x1C52B1C", Offset = "0x1C4EB1C", Length = "0x268")]
	public void DownloadOnClick()
	{
		UIConsoleInputField fileNameTextBox = FileNameTextBox;
		InputField inputField = fileNameTextBox.InputField;
		object message;
		if (string.IsNullOrEmpty(inputField.m_Text))
		{
			// not recovered: Unmanaged memory load: [3CE5318]
			message = 0;
		}
		else
		{
			TitleStorageService instance = TitleStorageService.Instance;
			UIConsoleInputField fileNameTextBox2 = FileNameTextBox;
			InputField inputField2 = fileNameTextBox2.InputField;
			if (((List<System.__Canon>)(object)instance.CurrentFileNames).Contains((System.__Canon)(object)inputField2.m_Text))
			{
				TitleStorageService instance2 = TitleStorageService.Instance;
				UIConsoleInputField fileNameTextBox3 = FileNameTextBox;
				InputField inputField3 = fileNameTextBox3.InputField;
				// not recovered: Unmanaged memory load: [3CE3FB0]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v74 @ X0_v18 (PlayEveryWare.EpicOnlineServices.Samples.TitleStorageService)+40]
				if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)inputField3.m_Text, out var _))
				{
					// not recovered: Unmanaged memory load: [3CE5328]
					object message2 = 0;
					Debug.Log(message2);
					Text fileContent = FileContent;
					nint num = (nint)fileContent;
					// not recovered: Indirect call: [v215 @ X8_v29 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				}
				else
				{
					TitleStorageService instance3 = TitleStorageService.Instance;
					UIConsoleInputField fileNameTextBox4 = FileNameTextBox;
					InputField inputField4 = fileNameTextBox4.InputField;
					// not recovered: Unmanaged memory load: [3CE52E8]
					object obj2 = 0;
					object obj3 = default;
					EOSResultEventHandler readFileCompleted = new EOSResultEventHandler(this, (IntPtr)obj3);
					// not recovered: Unmanaged memory load: [3CE5310]
					obj3 = 0;
					instance3.DownloadFile(inputField4.m_Text, readFileCompleted);
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CE5320]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x1C52D84", Offset = "0x1C4ED84", Length = "0x238")]
	public unsafe void UpdateFileContent(Result result)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		Result result2 = default;
		string format;
		object[] args;
		IndexOutOfRangeException ex = default;
		Result result3;
		if (result2 != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj3 = default;
			result2 = (Result)(int)(&obj3);
			if (!flag)
			{
				object obj4 = default;
				bool flag2 = obj4 == null;
				result2 = (Result)(int)(&obj3);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v122 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					result2 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v122 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					result3 = Result.Success;
					if (flag3)
					{
						goto IL_044b;
					}
				}
				if (array.Length == 0)
				{
					goto IL_0435;
				}
				// not recovered: Unmanaged memory load: [3CE5330]
				object obj5 = 0;
				object obj6 = array + 32;
				obj6 = obj4;
				// not recovered: Method not found @1833880
				format = (string)obj5;
				args = array;
				goto IL_048e;
			}
		}
		else
		{
			TitleStorageService instance = TitleStorageService.Instance;
			if (instance != null)
			{
				UIConsoleInputField fileNameTextBox = FileNameTextBox;
				if ((object)FileNameTextBox != null)
				{
					InputField inputField = fileNameTextBox.InputField;
					if ((object)fileNameTextBox.InputField != null)
					{
						// not recovered: Unmanaged memory load: [v74 @ X0_v14 (PlayEveryWare.EpicOnlineServices.Samples.TitleStorageService)+40]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CE3FB0]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v74 @ X0_v14 (PlayEveryWare.EpicOnlineServices.Samples.TitleStorageService)+40]
							if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)inputField.m_Text, out var value))
							{
								Text fileContent = FileContent;
								bool flag4 = (object)FileContent == null;
								nint num2 = (nint)(&value);
								result2 = (Result)inputField.m_Text;
								if (!flag4)
								{
									nint num3 = (nint)fileContent;
									// not recovered: Indirect call: [v245 @ X8_v21 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
									return;
								}
							}
							else
							{
								// not recovered: Unknown call target operand: "SzArrayNew"
								UIConsoleInputField fileNameTextBox2 = FileNameTextBox;
								bool flag5 = (object)FileNameTextBox == null;
								nint num2 = (nint)(&value);
								result2 = Result.NoConnection;
								if (!flag5)
								{
									InputField inputField2 = fileNameTextBox2.InputField;
									bool flag6 = (object)fileNameTextBox2.InputField == null;
									num2 = (nint)(&value);
									result2 = Result.NoConnection;
									if (!flag6)
									{
										object[] array2 = default;
										bool flag7 = array2 == null;
										num2 = (nint)(&value);
										result2 = Result.NoConnection;
										if (!flag7)
										{
											bool flag8 = inputField2.m_Text == null;
											result2 = Result.NoConnection;
											if (!flag8)
											{
												nint num4 = (nint)array2;
												// not recovered: Unmanaged memory load: [v172 @ X8_v20 (Il2CppClass<System.Object[]>)+40]
												result2 = Result.Success;
												// not recovered: Method not found @1833984
												bool flag9 = ex == null;
												num2 = (nint)(&value);
												// not recovered: Unmanaged memory load: [v172 @ X8_v20 (Il2CppClass<System.Object[]>)+40]
												result3 = Result.Success;
												if (flag9)
												{
													goto IL_044b;
												}
											}
											bool flag10 = array2.Length == 0;
											num2 = (nint)(&value);
											if (flag10)
											{
												goto IL_0435;
											}
											object obj8 = array2 + 32;
											obj8 = inputField2.m_Text;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE5338]
											object obj9 = 0;
											format = (string)obj9;
											args = array2;
											goto IL_048e;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0435;
		IL_0435:
		ex = new IndexOutOfRangeException();
		result3 = result2;
		goto IL_044b;
		IL_044b:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_048e:
		Debug.LogErrorFormat(format, args);
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x1C52FBC", Offset = "0x1C4EFBC", Length = "0xAC")]
	public unsafe void MustHaveAtLeastOneTagValidator(SelectableStateHandler toUpdate)
	{
		List<string> currentTags = CurrentTags;
		object newTooltipText;
		bool shouldBeInteractable;
		SelectableStateHandler.InteractableState interactableState;
		object obj = default;
		if (currentTags._size != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			newTooltipText = 0;
			shouldBeInteractable = true;
			interactableState = (SelectableStateHandler.InteractableState)(&obj);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE52F8]
			newTooltipText = 0;
			shouldBeInteractable = false;
			interactableState = (SelectableStateHandler.InteractableState)(&obj);
		}
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)interactableState, new SelectableStateHandler.InteractableState(shouldBeInteractable, (string)newTooltipText));
		toUpdate.State = (SelectableStateHandler.InteractableState)0;
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x1C53068", Offset = "0x1C4F068", Length = "0x90")]
	public UITitleStorageMenu()
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 112;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
