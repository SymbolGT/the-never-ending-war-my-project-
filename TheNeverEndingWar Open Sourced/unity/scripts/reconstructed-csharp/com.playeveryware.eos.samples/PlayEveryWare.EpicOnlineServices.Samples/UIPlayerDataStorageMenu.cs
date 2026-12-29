using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C5")]
public class UIPlayerDataStorageMenu : SampleMenu
{
	[Header("Player Data Storage UI")]
	[Token(Token = "0x40003E5")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField NewFileNameTextBox;

	[Token(Token = "0x40003E6")]
	[FieldOffset(Offset = "0x40")]
	public GameObject FilesContentParent;

	[Token(Token = "0x40003E7")]
	[FieldOffset(Offset = "0x48")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40003E8")]
	[FieldOffset(Offset = "0x50")]
	public Text RemoteViewText;

	[Token(Token = "0x40003E9")]
	[FieldOffset(Offset = "0x58")]
	public Text LocalViewText;

	[Token(Token = "0x40003EA")]
	[FieldOffset(Offset = "0x60")]
	public Text CurrentFileNameText;

	[Token(Token = "0x40003EB")]
	[FieldOffset(Offset = "0x68")]
	public Dropdown AddItemDropdown;

	[Token(Token = "0x40003EC")]
	[FieldOffset(Offset = "0x70")]
	private string currentSelectedFile;

	[Token(Token = "0x40003ED")]
	[FieldOffset(Offset = "0x78")]
	private PlayerDataInventory currentInventory;

	[Token(Token = "0x40003EE")]
	[FieldOffset(Offset = "0x80")]
	private HashSet<string> fileNames;

	[Token(Token = "0x40003EF")]
	[FieldOffset(Offset = "0x88")]
	private List<UIFileNameEntry> fileNameUIEntries;

	[Token(Token = "0x600052C")]
	[Address(RVA = "0x1C50300", Offset = "0x1C4C300", Length = "0x90")]
	protected override void Awake()
	{
		base.Awake();
		// not recovered: Unmanaged memory load: [3CE51D0]
		object obj = 0;
		// not recovered: Method not found @1E8B618
		IEnumerable<System.__Canon> collection = default;
		((List<System.__Canon>)(object)fileNameUIEntries).AddRange(collection);
	}

	[Token(Token = "0x600052D")]
	[Address(RVA = "0x1C50390", Offset = "0x1C4C390", Length = "0xAC")]
	private void Start()
	{
		while (true)
		{
			Text remoteViewText = RemoteViewText;
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			nint num = (nint)remoteViewText;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+98]
			object obj3 = 0;
			// not recovered: Indirect call: [v38 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			Text localViewText = LocalViewText;
			object obj4 = obj;
			nint num2 = (nint)localViewText;
			// not recovered: Unmanaged memory load: [v62 @ X8_v7+98]
			object obj5 = 0;
			// not recovered: Indirect call: [v52 @ X9_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			Text currentFileNameText = CurrentFileNameText;
			// not recovered: Unmanaged memory load: [3CE51E0]
			object obj6 = 0;
			nint num3 = (nint)currentFileNameText;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v67 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj9 = 0;
			// not recovered: Indirect jump: v72 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600052E")]
	[Address(RVA = "0x1C5043C", Offset = "0x1C4C43C", Length = "0x5CC")]
	private unsafe void UpdateFileListUI()
	{
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		bool flag = instance == null;
		List<System.__Canon> list = null;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		List<System.__Canon> list3 = default;
		List<System.__Canon> list2 = list3;
		Component component = null;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		Action<System.__Canon> action = (Action<System.__Canon>)66658304;
		List<System.__Canon> list4 = default;
		object obj2;
		object obj3 = default;
		int num2;
		int num3 = default;
		Transform transform;
		Transform transform2 = default;
		object obj4;
		object obj5 = default;
		object obj6;
		object obj7 = default;
		List<System.__Canon> list5;
		object obj8;
		object obj9 = default;
		object obj10;
		object obj11 = default;
		object obj12;
		object obj13 = default;
		object obj14;
		object obj15 = default;
		object obj16;
		object obj17 = default;
		int num4;
		int num5 = default;
		Component component2;
		object obj18;
		object obj19 = default;
		object obj20;
		object obj21 = default;
		List<System.__Canon>.Enumerator enumerator3;
		List<System.__Canon>.Enumerator enumerator4 = default;
		List<System.__Canon> list6;
		nint num6;
		Action<System.__Canon> action2;
		nint num7;
		IndexOutOfRangeException ex = default;
		IndexOutOfRangeException ex2;
		nint num = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v71 @ X0_v5 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
			bool flag2 = (nint)0 == 0;
			list = null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			list2 = list3;
			component = null;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			action = (Action<System.__Canon>)66658304;
			if (!flag2)
			{
				// not recovered: Method not found @26BEC84
				list4 = (List<System.__Canon>)(object)fileNameUIEntries;
				bool flag3 = fileNameUIEntries == null;
				list = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				list2 = list3;
				component = null;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				num = unchecked((nint)null);
				action = (Action<System.__Canon>)66658304;
				if (!flag3)
				{
					object obj = default;
					bool flag4 = (nint)obj == list4._size;
					obj2 = obj3;
					num2 = num3;
					transform = transform2;
					obj4 = obj5;
					obj6 = obj7;
					list5 = null;
					obj8 = obj9;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					obj16 = obj17;
					num4 = num5;
					component2 = null;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					obj18 = obj19;
					obj20 = obj21;
					enumerator3 = enumerator4;
					list6 = (List<System.__Canon>)(object)fileNameUIEntries;
					num6 = unchecked((nint)null);
					action2 = (Action<System.__Canon>)66658304;
					if (flag4)
					{
						goto IL_0b62;
					}
					List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)fileNameUIEntries).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD47C0]
					action = (Action<System.__Canon>)0;
					obj19 = 0;
					List<System.__Canon>.Enumerator enumerator6 = default;
					while (enumerator2.MoveNext())
					{
						bool flag5 = list3 == null;
						list = null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
						num7 = num5;
						list2 = null;
						obj21 = 0;
						enumerator4 = enumerator6;
						ex = (IndexOutOfRangeException)(&enumerator2);
						list4 = (List<System.__Canon>)(&enumerator2);
						num = unchecked((nint)null);
						if (!flag5)
						{
							GameObject obj22 = ((Component)(object)list3).gameObject;
							bool flag6 = obj19 == null;
							object obj23 = !flag6;
							if (obj23 == null)
							{
								obj19 = 1;
							}
							UnityEngine.Object.Destroy(obj22);
							continue;
						}
						goto IL_0fcf;
					}
					// not recovered: Method not found @277284C
					list = null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					list2 = null;
					component = (Component)(object)list3;
					enumerator2 = enumerator6;
					obj21 = 0;
					enumerator4 = enumerator6;
					ex = (IndexOutOfRangeException)(&enumerator2);
					list4 = null;
					num = unchecked((nint)null);
					ex2 = (IndexOutOfRangeException)(&enumerator2);
					goto IL_104f;
				}
			}
		}
		goto IL_1033;
		IL_1033:
		NullReferenceException ex3 = new NullReferenceException();
		ex2 = new IndexOutOfRangeException();
		goto IL_104f;
		IL_104f:
		OutOfMemoryException ex5 = default;
		object obj25 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			object obj24;
			OutOfMemoryException ex4;
			if (num == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				list2 = (List<System.__Canon>)1;
				obj24 = obj21;
			}
			else
			{
				if (num != 1)
				{
					// not recovered: Method not found @15D59B4
					ex4 = ex5;
					goto IL_1154;
				}
				// not recovered: Method not found @3AE3D70
				obj24 = obj25;
				// not recovered: Method not found @3AE3D80
				obj21 = obj25;
			}
			// not recovered: Method not found @27B03C4
			bool flag7 = obj24 == null;
			num6 = unchecked((nint)null);
			ex2 = ex;
			if (flag7)
			{
				bool flag8 = list2 == null;
				object obj26 = !flag8;
				obj2 = obj3;
				num2 = num3;
				transform = transform2;
				obj4 = obj5;
				obj6 = obj7;
				list5 = list;
				obj8 = obj9;
				obj10 = obj11;
				obj12 = obj13;
				obj14 = obj15;
				obj16 = obj17;
				num4 = num5;
				component2 = component;
				obj18 = obj19;
				obj20 = obj21;
				enumerator3 = enumerator4;
				list6 = list4;
				action2 = action;
				num = num6;
				if (obj26 == null)
				{
					break;
				}
				continue;
			}
			OutOfMemoryException ex6 = new OutOfMemoryException();
			// not recovered: Method not found @15D4A5C
			num = unchecked((nint)null);
			ex4 = ex6;
			goto IL_1154;
			IL_1154:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		goto IL_0b62;
		IL_0b62:
		bool flag9 = fileNames == null;
		obj3 = obj2;
		num3 = num2;
		transform2 = transform;
		obj5 = obj4;
		obj7 = obj6;
		list = list5;
		obj9 = obj8;
		obj11 = obj10;
		obj13 = obj12;
		obj15 = obj14;
		obj17 = obj16;
		num5 = num4;
		list2 = list2;
		component = component2;
		obj19 = obj18;
		obj21 = obj20;
		enumerator4 = enumerator3;
		list4 = list6;
		num = num6;
		action = action2;
		if (!flag9)
		{
			// not recovered: Unmanaged memory load: [3CD7D98]
			object obj27 = 0;
			num5 = (int)obj27;
			bool flag10 = ((HashSet<System.__Canon>)(object)fileNames).Contains((System.__Canon)(object)currentSelectedFile);
			bool flag11 = !flag10;
			object obj28 = !flag11;
			if (obj28 != null)
			{
				return;
			}
			Text remoteViewText = RemoteViewText;
			bool flag12 = (object)RemoteViewText == null;
			obj3 = obj2;
			num3 = num2;
			transform2 = transform;
			obj5 = obj4;
			obj7 = obj6;
			list = list5;
			obj9 = obj8;
			obj11 = obj10;
			obj13 = obj12;
			obj15 = obj14;
			obj17 = obj16;
			list2 = list2;
			component = component2;
			obj19 = obj18;
			obj21 = obj20;
			enumerator4 = enumerator3;
			list4 = list6;
			num = (nint)currentSelectedFile;
			action = action2;
			if (!flag12)
			{
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj29 = 0;
				list4 = (List<System.__Canon>)(object)remoteViewText;
				object obj30 = obj29;
				// not recovered: Unmanaged memory load: [v734 @ X9_v21 (System.Collections.Generic.List`1<System.__Canon>)+5E8]
				num5 = 0;
				// not recovered: Unmanaged memory load: [v568 @ X8_v14+98]
				object obj31 = 0;
				num = (nint)obj31;
				// not recovered: Indirect call: [v734 @ X9_v21 (System.Collections.Generic.List`1<System.__Canon>)+5E0] (should have been resolved before IL gen)
				Text localViewText = LocalViewText;
				bool flag13 = (object)LocalViewText == null;
				obj3 = obj2;
				num3 = num2;
				transform2 = transform;
				obj5 = obj4;
				obj7 = obj6;
				list = list5;
				obj9 = obj8;
				obj11 = obj10;
				obj13 = obj12;
				obj15 = obj14;
				obj17 = obj16;
				list2 = list2;
				component = component2;
				obj19 = obj18;
				obj21 = obj20;
				enumerator4 = enumerator3;
				action = action2;
				if (!flag13)
				{
					object obj32 = obj29;
					list4 = (List<System.__Canon>)(object)localViewText;
					// not recovered: Unmanaged memory load: [v698 @ X8_v17+98]
					object obj33 = 0;
					// not recovered: Unmanaged memory load: [v734 @ X9_v21 (System.Collections.Generic.List`1<System.__Canon>)+5E8]
					num5 = 0;
					num = (nint)obj33;
					// not recovered: Indirect call: [v734 @ X9_v21 (System.Collections.Generic.List`1<System.__Canon>)+5E0] (should have been resolved before IL gen)
					Text currentFileNameText = CurrentFileNameText;
					bool flag14 = (object)CurrentFileNameText == null;
					obj3 = obj2;
					num3 = num2;
					transform2 = transform;
					obj5 = obj4;
					obj7 = obj6;
					list = list5;
					obj9 = obj8;
					obj11 = obj10;
					obj13 = obj12;
					obj15 = obj14;
					obj17 = obj16;
					list2 = list2;
					component = component2;
					obj19 = obj18;
					obj21 = obj20;
					enumerator4 = enumerator3;
					action = action2;
					if (!flag14)
					{
						// not recovered: Unmanaged memory load: [3CE51E0]
						object obj34 = 0;
						nint num8 = (nint)currentFileNameText;
						// not recovered: Indirect call: [v536 @ X9_v8 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
						object obj35 = this + 120;
						obj35 = 0;
						// not recovered: Method not found @1833880
						return;
					}
				}
			}
		}
		goto IL_1033;
		IL_0fcf:
		NullReferenceException ex7 = new NullReferenceException();
		NullReferenceException ex8 = new NullReferenceException();
		NullReferenceException ex9 = new NullReferenceException();
		NullReferenceException ex10 = new NullReferenceException();
		NullReferenceException ex11 = new NullReferenceException();
		num5 = (int)num7;
		NullReferenceException ex12 = new NullReferenceException();
		component = (Component)(object)list3;
		goto IL_1033;
	}

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x1C50A08", Offset = "0x1C4CA08", Length = "0x12C")]
	public void RefreshButtonOnClick()
	{
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		// not recovered: Method not found @26BF84C
		PlayerDataStorageService instance2 = PlayerDataStorageService.Instance;
		instance2.QueryFileList();
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v114 @ X8_v7+98]
		object obj3 = 0;
		if (currentSelectedFile != (string)obj3)
		{
			PlayerDataStorageService instance3 = PlayerDataStorageService.Instance;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			object obj5 = default;
			Action downloadCompletedCallback = new Action(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CE51F8]
			obj5 = 0;
			instance3.DownloadFile(currentSelectedFile, downloadCompletedCallback);
		}
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x1C50B34", Offset = "0x1C4CB34", Length = "0x1D4")]
	public void NewFileButtonOnClick()
	{
		UIConsoleInputField newFileNameTextBox = NewFileNameTextBox;
		InputField inputField = newFileNameTextBox.InputField;
		if (string.IsNullOrEmpty(inputField.m_Text))
		{
			// not recovered: Unmanaged memory load: [3CE5210]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE5200]
		object obj = 0;
		PlayerDataInventory obj2 = new PlayerDataInventory();
		string fileContent = JsonUtility.ToJson(obj2, pretty: true);
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		UIConsoleInputField newFileNameTextBox2 = NewFileNameTextBox;
		InputField inputField2 = newFileNameTextBox2.InputField;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		object obj4 = default;
		Action fileCreatedCallback = new Action(this, (IntPtr)obj4);
		// not recovered: Unmanaged memory load: [3CE5208]
		obj4 = 0;
		instance.AddFile(inputField2.m_Text, fileContent, fileCreatedCallback);
		UIConsoleInputField newFileNameTextBox3 = NewFileNameTextBox;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v179 @ X8_v21+98]
		object text = 0;
		newFileNameTextBox3.InputField.text = (string)text;
	}

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x1C50D08", Offset = "0x1C4CD08", Length = "0x180")]
	public void SaveButtonOnClick()
	{
		object message;
		if (string.IsNullOrEmpty(currentSelectedFile))
		{
			// not recovered: Unmanaged memory load: [3CE5228]
			object obj = 0;
			message = obj;
		}
		else
		{
			if (currentInventory != null)
			{
				PlayerDataStorageService instance = PlayerDataStorageService.Instance;
				Text localViewText = LocalViewText;
				nint num = (nint)localViewText;
				// not recovered: Indirect call: [v132 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj2 = 0;
				object obj3 = default;
				Action fileCreatedCallback = new Action(this, (IntPtr)obj3);
				// not recovered: Unmanaged memory load: [3CE5218]
				obj3 = 0;
				string fileContent = default;
				instance.AddFile(currentSelectedFile, fileContent, fileCreatedCallback);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE5220]
			object obj4 = 0;
			message = obj4;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x6000532")]
	[Address(RVA = "0x1C50E88", Offset = "0x1C4CE88", Length = "0x1F4")]
	public void DownloadButtonOnClick()
	{
		if (string.IsNullOrEmpty(currentSelectedFile))
		{
			// not recovered: Unmanaged memory load: [3CE5238]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		Text remoteViewText = RemoteViewText;
		if ((object)RemoteViewText != null)
		{
			nint num = (nint)remoteViewText;
			// not recovered: Indirect call: [v66 @ X8_v13 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [3CE5230]
			object obj = 0;
			// not recovered: Method not found @1F16EB4
			PlayerDataInventory playerDataInventory = default;
			bool flag = playerDataInventory == null;
			PlayerDataInventory playerDataInventory2 = playerDataInventory;
			bool flag5;
			object obj4;
			object obj5;
			if (!flag)
			{
				bool flag2 = playerDataInventory.IsValid();
				bool flag3 = !flag2;
				playerDataInventory2 = playerDataInventory;
				if (!flag3)
				{
					object obj2 = this + 120;
					obj2 = playerDataInventory;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v221 @ X19_v8-20]
					playerDataInventory2 = (PlayerDataInventory)0;
					string text = JsonUtility.ToJson(obj2, pretty: true);
					// not recovered: Unmanaged memory load: [v221 @ X19_v8-20]
					bool flag4 = (nint)0 == 0;
					object obj3 = 0;
					flag5 = true;
					if (flag4)
					{
						goto IL_02bd;
					}
					nint num2 = (nint)playerDataInventory2;
					// not recovered: Unmanaged memory load: [v260 @ X8_v19 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.PlayerDataInventory>)+5E8]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v260 @ X8_v19 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.PlayerDataInventory>)+5E0]
					obj5 = 0;
					goto IL_035e;
				}
			}
			object obj6 = this + 120;
			obj6 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v189 @ X19_v7-20]
			PlayerDataInventory playerDataInventory3 = (PlayerDataInventory)0;
			// not recovered: Unmanaged memory load: [v189 @ X19_v7-20]
			bool flag6 = (nint)0 == 0;
			flag5 = false;
			if (flag6)
			{
				goto IL_02bd;
			}
			// not recovered: Unmanaged memory load: [3CE5240]
			object obj7 = 0;
			nint num3 = (nint)playerDataInventory3;
			// not recovered: Unmanaged memory load: [v227 @ X9_v6 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.PlayerDataInventory>)+5E8]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [v227 @ X9_v6 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.PlayerDataInventory>)+5E0]
			obj5 = 0;
			goto IL_035e;
		}
		NullReferenceException ex = new NullReferenceException();
		object obj8 = 0;
		NullReferenceException ex2 = ex;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02bd:
		throw new NullReferenceException();
		IL_035e:
		// not recovered: Indirect jump: v124 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x1C5107C", Offset = "0x1C4D07C", Length = "0x1C8")]
	public void DuplicateButtonOnClick()
	{
		if (string.IsNullOrEmpty(currentSelectedFile))
		{
			// not recovered: Unmanaged memory load: [3CE5248]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE5250]
		object obj = 0;
		string text = currentSelectedFile + (string)obj;
		bool flag = fileNames == null;
		int num = 0;
		string text2 = (string)66658304;
		if (!flag)
		{
			bool flag2 = ((HashSet<System.__Canon>)(object)fileNames).Contains((System.__Canon)(object)text);
			bool flag3 = !flag2;
			num = 0;
			text2 = text;
			if (!flag3)
			{
				string text3 = num.ToString();
				string text4 = text + text3;
				bool flag4 = fileNames == null;
				num = 2;
				text2 = text;
				if (flag4)
				{
					goto IL_01b3;
				}
				num = 2;
				System.__Canon item = (System.__Canon)(object)text4;
				HashSet<System.__Canon> hashSet = (HashSet<System.__Canon>)(object)fileNames;
				while (true)
				{
					bool flag5 = hashSet.Contains(item);
					bool flag6 = !flag5;
					text2 = text;
					if (flag6)
					{
						break;
					}
					int num2 = num + 1;
					string text5 = num.ToString();
					string text6 = text + text5;
					bool flag7 = fileNames == null;
					object obj2 = !flag7;
					num = num2;
					text2 = text;
					num = num2;
					item = (System.__Canon)(object)text6;
					hashSet = (HashSet<System.__Canon>)(object)fileNames;
					if (obj2 != null)
					{
						continue;
					}
					goto IL_01b3;
				}
				string text7 = num.ToString();
				string text8 = text2 + text7;
				text2 = text8;
			}
			PlayerDataStorageService instance = PlayerDataStorageService.Instance;
			if (instance != null)
			{
				instance.CopyFile(currentSelectedFile, text2);
				return;
			}
		}
		goto IL_01b3;
		IL_01b3:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x1C51244", Offset = "0x1C4D244", Length = "0x120")]
	public void DeleteButtonOnClick()
	{
		object value = this + 112;
		if (string.IsNullOrEmpty((string)value))
		{
			// not recovered: Unmanaged memory load: [3CE5258]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		instance.DeleteFile(currentSelectedFile);
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v109 @ X8_v9+98]
		object obj3 = 0;
		currentSelectedFile = (string)obj3;
		// not recovered: Method not found @1833880
		Text currentFileNameText = CurrentFileNameText;
		// not recovered: Unmanaged memory load: [3CE51E0]
		object obj4 = 0;
		nint num = (nint)currentFileNameText;
		// not recovered: Indirect call: [v78 @ X9_v1 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		SelectableStateHandler.NotifySelectableUpdate();
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x1C51364", Offset = "0x1C4D364", Length = "0xD4")]
	private void FileListOnClick(string fileName)
	{
		object obj = this + 112;
		if (!((string)obj == fileName))
		{
			currentSelectedFile = fileName;
			// not recovered: Method not found @1833880
			Text currentFileNameText = CurrentFileNameText;
			nint num = (nint)currentFileNameText;
			// not recovered: Indirect call: [v82 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			UpdateRemoteView(fileName);
			object obj2 = this + 120;
			obj2 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v92 @ X19_v3-20]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE5260]
			object obj4 = 0;
			object obj5 = obj3;
			// not recovered: Indirect call: [v57 @ X9_v3+5E0] (should have been resolved before IL gen)
			SelectableStateHandler.NotifySelectableUpdate();
		}
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x1C51438", Offset = "0x1C4D438", Length = "0x1C4")]
	private void UpdateRemoteView(string fileName)
	{
		// not recovered: Unmanaged memory load: [3CE5268]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = fileName;
		// not recovered: Method not found @1833880
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		string cachedFileContent = instance.GetCachedFileContent((string)obj4);
		if (cachedFileContent != null)
		{
			Text remoteViewText = RemoteViewText;
			if (cachedFileContent._stringLength != 0)
			{
				nint num = (nint)remoteViewText;
				// not recovered: Unmanaged memory load: [v161 @ X8_v17 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v161 @ X8_v17 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
				object obj6 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE5278]
				object obj7 = 0;
				nint num2 = (nint)remoteViewText;
				string text = (string)obj7;
				// not recovered: Unmanaged memory load: [v166 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v166 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
				object obj6 = 0;
			}
			// not recovered: Indirect jump: v119 @ X3_v4 (should have been resolved before IL gen)
			/*Error: End of method reached without returning.*/;
		}
		Text remoteViewText2 = RemoteViewText;
		// not recovered: Unmanaged memory load: [3CE5280]
		object obj8 = 0;
		nint num3 = (nint)remoteViewText2;
		// not recovered: Indirect call: [v66 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		PlayerDataStorageService instance2 = PlayerDataStorageService.Instance;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj9 = 0;
		object obj10 = default;
		Action downloadCompletedCallback = new Action(obj2, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CE5270]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+18]
		instance2.DownloadFile((string)0, downloadCompletedCallback);
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1C51604", Offset = "0x1C4D604", Length = "0x204")]
	public void AddItemOnClick()
	{
		while (currentInventory != null)
		{
			List<Dropdown.OptionData> options = AddItemDropdown.options;
			Dropdown addItemDropdown = AddItemDropdown;
			System.__Canon _Canon = ((List<System.__Canon>)(object)options)[addItemDropdown.m_Value];
			// not recovered: Unmanaged memory load: [3CE52A0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v71 @ X0_v10 (System.__Canon)+10]
			if ((string)0 == (string)obj)
			{
				PlayerDataInventory playerDataInventory = currentInventory;
				int sword = playerDataInventory.Sword + 1;
				playerDataInventory.Sword = sword;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE5290]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [v71 @ X0_v10 (System.__Canon)+10]
				if ((string)0 == (string)obj2)
				{
					PlayerDataInventory playerDataInventory2 = currentInventory;
					int potion = playerDataInventory2.Potion + 1;
					playerDataInventory2.Potion = potion;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE5288]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v71 @ X0_v10 (System.__Canon)+10]
					if ((string)0 == (string)obj3)
					{
						PlayerDataInventory playerDataInventory3 = currentInventory;
						int gold = playerDataInventory3.Gold + 1;
						playerDataInventory3.Gold = gold;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CE5298]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [v71 @ X0_v10 (System.__Canon)+10]
						if ((string)0 == (string)obj4)
						{
							PlayerDataInventory playerDataInventory4 = currentInventory;
							int ration = playerDataInventory4.Ration + 1;
							playerDataInventory4.Ration = ration;
						}
					}
				}
			}
			Text localViewText = LocalViewText;
			string text = JsonUtility.ToJson(currentInventory, pretty: true);
			nint num = (nint)localViewText;
			// not recovered: Unmanaged memory load: [v127 @ X8_v17 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v127 @ X8_v17 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj6 = 0;
			// not recovered: Indirect jump: v115 @ X3_v1 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE52A8]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1C51808", Offset = "0x1C4D808", Length = "0xC8")]
	protected override void ShowInternal()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE5208]
		object obj2 = 0;
		UpdateFileListUI();
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		Action value = new Action(this, (IntPtr)obj2);
		instance.OnFileListUpdated += value;
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1C518D0", Offset = "0x1C4D8D0", Length = "0xF0")]
	protected override void HideInternal()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE5208]
		object obj5 = 0;
		object obj6 = this + 112;
		obj6 = obj3;
		// not recovered: Method not found @1833880
		object obj7 = this + 120;
		obj7 = 0;
		// not recovered: Method not found @1833880
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		Action value = new Action(this, (IntPtr)obj5);
		instance.OnFileListUpdated -= value;
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1C519C0", Offset = "0x1C4D9C0", Length = "0xD0")]
	protected override void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE5208]
		object obj2 = 0;
		base.OnDestroy();
		PlayerDataStorageService instance = PlayerDataStorageService.Instance;
		Action value = new Action(this, (IntPtr)obj2);
		instance.OnFileListUpdated -= value;
	}

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1C51A90", Offset = "0x1C4DA90", Length = "0xAC")]
	public unsafe void NeedSelectedFileHandler(SelectableStateHandler toUpdate)
	{
		object newTooltipText;
		bool shouldBeInteractable;
		SelectableStateHandler.InteractableState interactableState;
		object obj = default;
		if (string.IsNullOrEmpty(currentSelectedFile))
		{
			// not recovered: Unmanaged memory load: [3CE52B0]
			newTooltipText = 0;
			shouldBeInteractable = false;
			interactableState = (SelectableStateHandler.InteractableState)(&obj);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			newTooltipText = 0;
			shouldBeInteractable = true;
			interactableState = (SelectableStateHandler.InteractableState)(&obj);
		}
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)interactableState, new SelectableStateHandler.InteractableState(shouldBeInteractable, (string)newTooltipText));
		toUpdate.State = (SelectableStateHandler.InteractableState)0;
	}

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x1C51B3C", Offset = "0x1C4DB3C", Length = "0x104")]
	public UIPlayerDataStorageMenu()
	{
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE52B8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+98]
		object obj5 = 0;
		object obj6 = this + 112;
		obj6 = obj5;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj7 = this + 128;
		obj7 = hashSet;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = this + 136;
		obj8 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
