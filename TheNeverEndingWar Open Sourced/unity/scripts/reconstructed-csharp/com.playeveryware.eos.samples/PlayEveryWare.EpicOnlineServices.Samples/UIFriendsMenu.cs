using System;
using System.Collections;
using System.Collections.Generic;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009C")]
public class UIFriendsMenu : SampleMenu
{
	[Header("Friends UI")]
	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x38")]
	public GameObject FriendsPanel;

	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x40")]
	private bool collapsed;

	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x48")]
	public GameObject FriendOverlayContent;

	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x50")]
	public UIConsoleInputField SearchFriendsInput;

	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x58")]
	public GameObject FriendsListContentParent;

	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x60")]
	public UIFriendEntry UIFriendEntryPrefab;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x68")]
	public bool CollapseOnStart;

	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x70")]
	public GameObject[] ControllerUIObjects;

	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x78")]
	public GameObject SelectedButtonOnClose;

	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x80")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002B8")]
	[FieldOffset(Offset = "0x88")]
	private bool isSearching;

	[Header("Friend Interaction Source (Optional)")]
	[Tooltip("UI for Lobbies, P2P Chat, Reports, etc.")]
	[Token(Token = "0x40002B9")]
	[FieldOffset(Offset = "0x90")]
	public SampleMenuWithFriends UIFriendInteractionSource;

	[Token(Token = "0x40002BA")]
	[FieldOffset(Offset = "0x98")]
	private float initialPanelAnchoredPosX;

	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x1C37A2C", Offset = "0x1C33A2C", Length = "0xE8")]
	public void Start()
	{
		Transform transform = FriendsPanel.transform;
		// not recovered: Unmanaged memory load: [3CE4348]
		object obj = 0;
		if (transform == obj)
		{
			Vector2 anchoredPosition = ((RectTransform)transform).anchoredPosition;
			float num = default;
			initialPanelAnchoredPosX = num;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CE4568]
			object obj2 = 0;
			// not recovered: Method not found @207FFB0
			object obj3 = this + 128;
			object obj4 = default;
			obj3 = obj4;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v127 @ X20_v6-18]
			if ((nint)0 != 0)
			{
				CollapseFriendsTab();
			}
			isSearching = false;
			return;
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x1C37C28", Offset = "0x1C33C28", Length = "0x84")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x1C37CAC", Offset = "0x1C33CAC", Length = "0x70")]
	public void SearchFriendsEndEdit(string searchString)
	{
		if (string.IsNullOrEmpty(searchString))
		{
			isSearching = false;
			FriendsManager.ClearCachedSearchResults();
			RenderFriendsList(forceUpdate: true);
		}
		else
		{
			isSearching = true;
			FriendsManager.SearchFriendList(searchString);
		}
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x1C37DA8", Offset = "0x1C33DA8", Length = "0x8")]
	public void RefreshFriendUI()
	{
		RenderFriendsList(forceUpdate: true);
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x1C37DB0", Offset = "0x1C33DB0", Length = "0x130")]
	protected override void Update()
	{
		// not recovered: Unmanaged memory load: [3CE4480]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v8+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v56 @ X8_v10+1D8]
			if (((ButtonControl)0).wasPressedThisFrame)
			{
				ToggleFriendsTab();
			}
		}
		if (~(isSearching ? 1u : 0u) == 0)
		{
			RenderSearchResults();
			return;
		}
		if (UIFriendInteractionSource != null)
		{
			SampleMenuWithFriends uIFriendInteractionSource = UIFriendInteractionSource;
			nint num = (nint)uIFriendInteractionSource;
			// not recovered: Indirect call: [v58 @ X8_v16 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+200] (should have been resolved before IL gen)
			object obj6 = default;
			object obj5 = obj6 & 1;
			if (obj5 != null)
			{
				RenderFriendsList(forceUpdate: true);
				SampleMenuWithFriends uIFriendInteractionSource2 = UIFriendInteractionSource;
				nint num2 = (nint)uIFriendInteractionSource2;
				// not recovered: Unmanaged memory load: [v101 @ X8_v17 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+218]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v101 @ X8_v17 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+210]
				object obj8 = 0;
				// not recovered: Indirect jump: v83 @ X3_v1 (should have been resolved before IL gen)
			}
		}
		RenderFriendsList(forceUpdate: false);
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x1C37D1C", Offset = "0x1C33D1C", Length = "0x8C")]
	private void RenderFriendsList(bool forceUpdate)
	{
		bool cachedFriends = FriendsManager.GetCachedFriends(out var Friends);
		bool flag = !cachedFriends;
		object obj = !flag;
		if (obj != null || forceUpdate)
		{
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)Friends).Values;
			RefreshUIList((Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)values);
		}
	}

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x1C37EF0", Offset = "0x1C33EF0", Length = "0x7C")]
	private void RenderSearchResults()
	{
		if (FriendsManager.GetCachedSearchResults(out var SearchResults))
		{
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)SearchResults).Values;
			RefreshUIList((Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)values);
		}
	}

	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x1C37F6C", Offset = "0x1C33F6C", Length = "0x858")]
	private unsafe void RefreshUIList(Dictionary<EpicAccountId, FriendData>.ValueCollection friendDataList)
	{
		bool flag = (object)FriendsListContentParent == null;
		Dictionary<EpicAccountId, FriendData>.ValueCollection valueCollection = friendDataList;
		object obj3;
		object obj4;
		object obj16;
		NullReferenceException ex4;
		object obj22 = default;
		NullReferenceException ex6;
		NullReferenceException ex5;
		if (!flag)
		{
			Transform transform = FriendsListContentParent.transform;
			bool flag2 = (object)transform == null;
			valueCollection = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4D10]
				Action<System.__Canon> action = (Action<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CD4D20]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD4D08]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CE4660]
				obj3 = 0;
				IEnumerator enumerator = transform.GetEnumerator();
				obj4 = 0;
				valueCollection = null;
				Component component = default;
				object obj15 = default;
				object obj23 = default;
				object obj25 = default;
				object obj26 = default;
				while (true)
				{
					if (enumerator == null)
					{
						goto IL_0341;
					}
					nint num = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v539 @ X8_v70 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v539 @ X8_v70 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_012c;
					}
					// not recovered: Unmanaged memory load: [v539 @ X8_v70 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj6 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v766 @ X10_v34-8]
						if (0 == (nint)action)
						{
							break;
						}
						obj5--;
						obj6 += 16;
						if ((nint)obj5 != 1)
						{
							continue;
						}
						goto IL_012c;
					}
					object obj7 = num + obj6;
					object obj8 = obj7 + 304;
					goto IL_105d;
					IL_034f:
					NullReferenceException ex = new NullReferenceException();
					goto IL_035d;
					IL_0211:
					// not recovered: Method not found @186D9C8
					nint num2 = 1;
					goto IL_10d4;
					IL_10d4:
					// not recovered: Unmanaged memory load: [v1083 @ X0_v133+8]
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)0;
					// not recovered: Indirect call: [v1083 @ X0_v133] (should have been resolved before IL gen)
					if ((object)component != null)
					{
						valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)obj;
						nint num3 = (nint)component;
						// not recovered: Unmanaged memory load: [v1109 @ X8_v76 (Il2CppClass<UnityEngine.Component>)+128]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v192 @ X1_v16 (System.Collections.Generic.Dictionary`2<Epic.OnlineServices.EpicAccountId, PlayEveryWare.EpicOnlineServices.Samples.FriendData>+ValueCollection<Epic.OnlineServices.EpicAccountId, PlayEveryWare.EpicOnlineServices…
						bool flag3 = num4 < 0;
						object obj9 = !flag3;
						object obj10 = ~obj9;
						if (obj10 == null)
						{
							// not recovered: Unmanaged memory load: [v1109 @ X8_v76 (Il2CppClass<UnityEngine.Component>)+A8]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v192 @ X1_v16 (System.Collections.Generic.Dictionary`2<Epic.OnlineServices.EpicAccountId, PlayEveryWare.EpicOnlineServices.Samples.FriendData>+ValueCollection<Epic.OnlineServices.EpicAccountId, PlayEveryWare.EpicOnlineServices…
							object obj11 = num5 + 0;
							// not recovered: Unmanaged memory load: [v1194 @ X8_v79-8]
							if (0 == (nint)valueCollection)
							{
								GameObject obj12 = component.gameObject;
								bool flag4 = obj4 == null;
								object obj13 = !flag4;
								if (obj13 == null)
								{
									obj4 = 1;
								}
								UnityEngine.Object.Destroy(obj12);
								valueCollection = null;
								continue;
							}
						}
						InvalidCastException ex2 = new InvalidCastException();
						goto IL_0341;
					}
					goto IL_035d;
					IL_0341:
					NullReferenceException ex3 = new NullReferenceException();
					goto IL_034f;
					IL_012c:
					// not recovered: Method not found @186D9C8
					num2 = unchecked((nint)null);
					goto IL_105d;
					IL_105d:
					// not recovered: Unmanaged memory load: [v862 @ X0_v130+8]
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)0;
					// not recovered: Indirect call: [v862 @ X0_v130] (should have been resolved before IL gen)
					object obj14 = obj15 & 1;
					bool flag5 = obj14 == null;
					obj16 = 0;
					ex4 = null;
					if (flag5)
					{
						goto IL_0409;
					}
					if (enumerator == null)
					{
						goto IL_034f;
					}
					nint num6 = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v962 @ X8_v73 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v962 @ X8_v73 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0211;
					}
					// not recovered: Unmanaged memory load: [v962 @ X8_v73 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj18 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1036 @ X10_v29-8]
						if (0 == (nint)action)
						{
							break;
						}
						obj17--;
						obj18 += 16;
						if ((nint)obj17 != 1)
						{
							continue;
						}
						goto IL_0211;
					}
					object obj19 = obj18 + 1;
					object obj20 = num6 + obj19;
					object obj21 = obj20 + 304;
					goto IL_10d4;
					IL_035d:
					ex5 = new NullReferenceException();
					if ((nint)valueCollection == 2)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						obj16 = 1;
						ex4 = null;
					}
					else
					{
						bool flag6 = (nint)valueCollection != 1;
						ex6 = (NullReferenceException)(&obj22);
						if (flag6)
						{
							break;
						}
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						obj16 = 0;
						ex4 = (NullReferenceException)obj23;
					}
					goto IL_0409;
					IL_0409:
					NullReferenceException ex7 = (NullReferenceException)(&obj22);
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)obj2;
					// not recovered: Method not found @1833984
					object obj24 = (object)(&obj25);
					obj24 = obj26;
					if (obj26 == null)
					{
						goto IL_113b;
					}
					object obj27 = obj26;
					// not recovered: Unmanaged memory load: [v999 @ X8_v61+126]
					object obj28 = 0;
					// not recovered: Unmanaged memory load: [v999 @ X8_v61+126]
					if ((nint)0 == 0)
					{
						goto IL_04e4;
					}
					// not recovered: Unmanaged memory load: [v999 @ X8_v61+90]
					object obj29 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1096 @ X10_v18-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						obj28--;
						obj29 += 16;
						if ((nint)obj28 != 1)
						{
							continue;
						}
						goto IL_04e4;
					}
					object obj30 = obj27 + obj29;
					object obj31 = obj30 + 304;
					goto IL_118f;
					IL_118f:
					// not recovered: Unmanaged memory load: [v1124 @ X0_v114+8]
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)0;
					// not recovered: Indirect call: [v1124 @ X0_v114] (should have been resolved before IL gen)
					goto IL_113b;
					IL_04e4:
					// not recovered: Method not found @186D9C8
					num2 = unchecked((nint)null);
					goto IL_118f;
				}
				goto IL_0fe8;
			}
		}
		goto IL_0f6f;
		IL_0f8c:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0f9a;
		IL_113b:
		bool flag7 = ex4 == null;
		object obj32 = !flag7;
		ex6 = (NullReferenceException)(&obj22);
		NullReferenceException ex9;
		if (obj32 == null)
		{
			bool flag8 = obj16 == null;
			object obj33 = !flag8;
			ex6 = (NullReferenceException)(&obj22);
			ex9 = ex4;
			if (obj33 == null)
			{
				SampleMenuWithFriends uIFriendInteractionSource = UIFriendInteractionSource;
				if ((object)UIFriendInteractionSource != null)
				{
					nint num7 = (nint)uIFriendInteractionSource;
					// not recovered: Unmanaged memory load: [v1127 @ X8_v60 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+228]
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)0;
					// not recovered: Indirect call: [v1127 @ X8_v60 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+220] (should have been resolved before IL gen)
				}
				bool flag9 = friendDataList == null;
				ex6 = (NullReferenceException)(&obj22);
				if (flag9)
				{
					goto IL_0f6f;
				}
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>.ValueCollection)(object)friendDataList).GetEnumerator();
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4 = default;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = enumerator4;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator5 = default;
				UIFriendEntry uIFriendEntry = default;
				Transform transform4 = default;
				object obj37 = default;
				object obj39 = default;
				while (enumerator5.MoveNext())
				{
					bool flag10 = (object)FriendsListContentParent == null;
					Transform transform2 = null;
					if (!flag10)
					{
						Transform transform3 = FriendsListContentParent.transform;
						bool flag11 = obj4 == null;
						object obj34 = !flag11;
						if (obj34 == null)
						{
							obj4 = 1;
						}
						nint num2 = (nint)obj3;
						// not recovered: Method not found @1F3AE00
						bool flag12 = (object)uIFriendEntry == null;
						transform2 = transform3;
						if (flag12)
						{
							goto IL_0ed3;
						}
						uIFriendEntry.EnableFriendButton(enable: false);
						uIFriendEntry.SetFriendData((FriendData)(object)ex4);
						bool flag13 = UIFriendInteractionSource != null;
						bool flag14 = !flag13;
						num2 = unchecked((nint)null);
						bool flag15 = false;
						if (!flag14)
						{
							SampleMenuWithFriends uIFriendInteractionSource2 = UIFriendInteractionSource;
							bool flag16 = (object)UIFriendInteractionSource == null;
							num2 = unchecked((nint)null);
							transform2 = null;
							if (flag16)
							{
								goto IL_0eef;
							}
							nint num8 = (nint)uIFriendInteractionSource2;
							// not recovered: Unmanaged memory load: [v1506 @ X8_v51 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+1D8]
							num2 = 0;
							// not recovered: Indirect call: [v1506 @ X8_v51 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+1D0] (should have been resolved before IL gen)
							SampleMenuWithFriends uIFriendInteractionSource3 = UIFriendInteractionSource;
							bool flag17 = (object)UIFriendInteractionSource == null;
							transform2 = (Transform)(object)ex4;
							if (flag17)
							{
								goto IL_0f0b;
							}
							nint num9 = (nint)uIFriendInteractionSource3;
							// not recovered: Indirect call: [v1539 @ X8_v52 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenuWithFriends>)+1E0] (should have been resolved before IL gen)
							Text friendInteractButtonText = uIFriendEntry.FriendInteractButtonText;
							bool flag18 = (object)uIFriendEntry.FriendInteractButtonText == null;
							transform2 = transform4;
							if (flag18)
							{
								goto IL_0f19;
							}
							nint num10 = (nint)friendInteractButtonText;
							// not recovered: Unmanaged memory load: [v1471 @ X8_v53 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
							num2 = 0;
							// not recovered: Indirect call: [v1471 @ X8_v53 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
							object obj = UIFriendInteractionSource;
							bool flag19 = (object)UIFriendInteractionSource == null;
							transform2 = transform4;
							if (flag19)
							{
								goto IL_0efd;
							}
							nint num11 = (nint)obj;
							// not recovered: Unmanaged memory load: [3CE4658]
							object obj35 = 0;
							SampleMenuWithFriends uIFriendInteractionSource4 = UIFriendInteractionSource;
							// not recovered: Unmanaged memory load: [v1685 @ X8_v54 (Il2CppClass<System.Object>)+1F8]
							Action<System.__Canon> action2 = new Action<System.__Canon>(uIFriendInteractionSource4, (IntPtr)0);
							object obj36 = uIFriendEntry + 72;
							obj36 = action2;
							// not recovered: Method not found @1833880
							if (obj37 != null)
							{
								if ((nint)obj37 != 1)
								{
									bool flag20 = (nint)obj37 != 2;
									object obj38 = 0;
									// not recovered: Unmanaged memory load: [v1685 @ X8_v54 (Il2CppClass<System.Object>)+1F8]
									num2 = 0;
									flag15 = (byte)(int)action2 != 0;
									if (!flag20)
									{
										bool flag21 = (object)uIFriendEntry.FriendInteractButton == null;
										obj38 = 0;
										// not recovered: Unmanaged memory load: [v1685 @ X8_v54 (Il2CppClass<System.Object>)+1F8]
										num2 = 0;
										valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)action2;
										if (flag21)
										{
											goto IL_0f59;
										}
										uIFriendEntry.FriendInteractButton.interactable = true;
										uIFriendEntry.EnableFriendButton();
										obj38 = 0;
										num2 = unchecked((nint)null);
										flag15 = true;
									}
								}
								else
								{
									bool flag22 = (object)uIFriendEntry.FriendInteractButton == null;
									object obj38 = 0;
									// not recovered: Unmanaged memory load: [v1685 @ X8_v54 (Il2CppClass<System.Object>)+1F8]
									num2 = 0;
									transform2 = (Transform)(object)action2;
									if (flag22)
									{
										goto IL_0f43;
									}
									uIFriendEntry.FriendInteractButton.interactable = false;
									uIFriendEntry.EnableFriendButton();
									obj38 = 0;
									num2 = unchecked((nint)null);
									flag15 = true;
								}
							}
							else
							{
								uIFriendEntry.EnableFriendButton(enable: false);
								object obj38 = 0;
								// not recovered: Unmanaged memory load: [v1685 @ X8_v54 (Il2CppClass<System.Object>)+1F8]
								num2 = 0;
								flag15 = false;
							}
						}
						if (ex4 != null)
						{
							if ((nint)((Exception)ex4)._helpURL == 3 && ((Exception)ex4)._stackTrace != null)
							{
								Text status = uIFriendEntry.Status;
								string text = ((Enum)(&obj39)).ToString();
								bool flag23 = (object)uIFriendEntry.Status == null;
								transform2 = (Transform)(object)text;
								if (flag23)
								{
									goto IL_0f27;
								}
								nint num12 = (nint)status;
								// not recovered: Unmanaged memory load: [v1691 @ X8_v43 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
								num2 = 0;
								// not recovered: Indirect call: [v1691 @ X8_v43 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
								object stackTrace = ((Exception)ex4)._stackTrace;
								bool flag24 = ((Exception)ex4)._stackTrace == null;
								transform2 = (Transform)(object)text;
								if (flag24)
								{
									goto IL_0f35;
								}
								// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
								if ((nint)0 > (nint)1)
								{
									// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
									if ((nint)0 != 2)
									{
										// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
										if ((nint)0 != 3)
										{
											// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
											if ((nint)0 != 4)
											{
												continue;
											}
											Text status2 = uIFriendEntry.Status;
											bool flag25 = (object)uIFriendEntry.Status == null;
											ex6 = (NullReferenceException)(&enumerator5);
											valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)text;
											if (!flag25)
											{
												nint num13 = (nint)status2;
												// not recovered: Indirect call: [v1266 @ X8_v50 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
												double num14 = 1.0;
												object obj40 = 0;
												double num15 = 0.0;
												enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)1.0;
												continue;
											}
											goto IL_0f9a;
										}
										Text status3 = uIFriendEntry.Status;
										bool flag26 = (object)uIFriendEntry.Status == null;
										ex6 = (NullReferenceException)(&enumerator5);
										valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)text;
										if (!flag26)
										{
											nint num16 = (nint)status3;
											// not recovered: Indirect call: [v1270 @ X8_v49 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
											double num14 = 1.0;
											object obj40 = 0;
											// not recovered: Unmanaged memory load: [A1DBBC]
											double num15 = 0.0;
											enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)1.0;
											continue;
										}
										goto IL_0fb6;
									}
									Text status4 = uIFriendEntry.Status;
									bool flag27 = (object)uIFriendEntry.Status == null;
									ex6 = (NullReferenceException)(&enumerator5);
									valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)text;
									if (!flag27)
									{
										nint num17 = (nint)status4;
										// not recovered: Indirect call: [v1269 @ X8_v48 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
										double num14 = 1.0;
										// not recovered: Unmanaged memory load: [A1DEF8]
										object obj40 = 0;
										// not recovered: Unmanaged memory load: [A1DB38]
										double num15 = 0.0;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)1.0;
										continue;
									}
									goto IL_0fa8;
								}
								// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v1637 @ X8_v44 (System.Object)+10]
									if ((nint)0 != 1)
									{
										continue;
									}
									Text status5 = uIFriendEntry.Status;
									bool flag28 = (object)uIFriendEntry.Status == null;
									ex6 = (NullReferenceException)(&enumerator5);
									valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)text;
									if (!flag28)
									{
										nint num18 = (nint)status5;
										// not recovered: Indirect call: [v1268 @ X8_v47 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
										double num14 = 1.0;
										object obj40 = 0;
										double num15 = 1.0;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
										continue;
									}
									goto IL_0fc4;
								}
								Text status6 = uIFriendEntry.Status;
								Color gray = Color.gray;
								bool flag29 = (object)uIFriendEntry.Status == null;
								ex6 = (NullReferenceException)(&enumerator5);
								valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)text;
								if (!flag29)
								{
									nint num19 = (nint)status6;
									// not recovered: Indirect call: [v1271 @ X8_v46 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
									continue;
								}
								goto IL_0f8c;
							}
							Text status7 = uIFriendEntry.Status;
							string text2 = ((Enum)(&obj39)).ToString();
							bool flag30 = (object)uIFriendEntry.Status == null;
							transform2 = (Transform)(object)text2;
							if (!flag30)
							{
								nint num20 = (nint)status7;
								// not recovered: Unmanaged memory load: [v1267 @ X8_v39 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
								num2 = 0;
								// not recovered: Indirect call: [v1267 @ X8_v39 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
								continue;
							}
							goto IL_0ee1;
						}
						NullReferenceException ex10 = new NullReferenceException();
						transform2 = (Transform)flag15;
					}
					NullReferenceException ex11 = new NullReferenceException();
					goto IL_0ed3;
					IL_0f35:
					NullReferenceException ex12 = new NullReferenceException();
					goto IL_0f43;
					IL_0ed3:
					NullReferenceException ex13 = new NullReferenceException();
					goto IL_0ee1;
					IL_0f59:
					NullReferenceException ex14 = new NullReferenceException();
					ex6 = (NullReferenceException)(&enumerator5);
					goto IL_0f6f;
					IL_0ee1:
					NullReferenceException ex15 = new NullReferenceException();
					goto IL_0eef;
					IL_0efd:
					NullReferenceException ex16 = new NullReferenceException();
					goto IL_0f0b;
					IL_0f19:
					NullReferenceException ex17 = new NullReferenceException();
					goto IL_0f27;
					IL_0eef:
					NullReferenceException ex18 = new NullReferenceException();
					goto IL_0efd;
					IL_0f43:
					NullReferenceException ex19 = new NullReferenceException();
					valueCollection = (Dictionary<EpicAccountId, FriendData>.ValueCollection)(object)transform2;
					goto IL_0f59;
					IL_0f0b:
					NullReferenceException ex20 = new NullReferenceException();
					goto IL_0f19;
					IL_0f27:
					NullReferenceException ex21 = new NullReferenceException();
					goto IL_0f35;
				}
				// not recovered: Method not found @27B0764
				ex6 = (NullReferenceException)(&enumerator5);
				valueCollection = null;
				ex9 = (NullReferenceException)(&enumerator5);
			}
			goto IL_0f7d;
		}
		goto IL_0fd2;
		IL_0f7d:
		// not recovered: Method not found @186C100
		goto IL_0f8c;
		IL_0fa8:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_0fb6;
		IL_0fb6:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_0fc4;
		IL_0fc4:
		NullReferenceException ex24 = new NullReferenceException();
		goto IL_0fd2;
		IL_0fd2:
		OutOfMemoryException ex25 = new OutOfMemoryException();
		ex5 = (NullReferenceException)(object)ex25;
		goto IL_0fe8;
		IL_0f9a:
		NullReferenceException ex26 = new NullReferenceException();
		goto IL_0fa8;
		IL_0fe8:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0f6f:
		ex9 = new NullReferenceException();
		goto IL_0f7d;
	}

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x1C387C4", Offset = "0x1C347C4", Length = "0x18")]
	private void AddFriendButtonOnClick(EpicAccountId searchResultEntry)
	{
		FriendsManager.AddFriend(searchResultEntry);
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x1C37EE0", Offset = "0x1C33EE0", Length = "0x10")]
	public void ToggleFriendsTab()
	{
		if (~(collapsed ? 1u : 0u) == 0)
		{
			ExpandFriendsTab();
		}
		else
		{
			CollapseFriendsTab();
		}
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x1C37B14", Offset = "0x1C33B14", Length = "0x114")]
	public void CollapseFriendsTab()
	{
		Transform transform = FriendsPanel.transform;
		// not recovered: Unmanaged memory load: [3CE4348]
		object obj = 0;
		if (transform == obj)
		{
			Vector2 anchoredPosition = ((RectTransform)transform).anchoredPosition;
			((RectTransform)transform).anchoredPosition = (Vector2)0;
			// not recovered: Unmanaged memory load: [3CE4650]
			object obj2 = 0;
			FriendOverlayContent.SetActive(value: false);
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v137 @ X8_v7+98]
			object obj4 = 0;
			object obj5 = obj4;
			if (obj4 != null)
			{
				// not recovered: Indirect call: [v139 @ X8_v9+18] (should have been resolved before IL gen)
			}
			EventSystem current = EventSystem.current;
			current.SetSelectedGameObject(SelectedButtonOnClose);
			collapsed = true;
			return;
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x1C387DC", Offset = "0x1C347DC", Length = "0xD4")]
	public void ExpandFriendsTab()
	{
		// not recovered: Unmanaged memory load: [3CE4650]
		object obj = 0;
		FriendOverlayContent.SetActive(value: true);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v90 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v5+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v5+8]
		if ((nint)0 != 0)
		{
			// not recovered: Indirect call: [v85 @ X8_v6+18] (should have been resolved before IL gen)
		}
		Transform transform = FriendsPanel.transform;
		// not recovered: Unmanaged memory load: [3CE4348]
		object obj5 = 0;
		if (transform == obj5)
		{
			Vector2 anchoredPosition = ((RectTransform)transform).anchoredPosition;
			((RectTransform)transform).anchoredPosition = (Vector2)initialPanelAnchoredPosX;
			collapsed = false;
			return;
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x1C388B0", Offset = "0x1C348B0", Length = "0x1F0")]
	public void FriendsOverlayOnClick()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v125 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v102 @ X8_v8+8]
		bool flag = ((EpicAccountId)0).IsValid();
		bool flag2 = default;
		string text = flag2.ToString();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4670]
		object obj4 = 0;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [3CE4678]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE4680]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v185 @ X0_v21+98]
		object obj8 = 0;
		// not recovered: Method not found @1F2BC64
		string text2 = default;
		string message = (string)obj6 + text + (string)obj7 + text2;
		Debug.Log(message);
		FriendsManager.ShowFriendsOverlay(null);
	}

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x1C38AA0", Offset = "0x1C34AA0", Length = "0x1C")]
	public void RefreshFriendsOnClick()
	{
		FriendsManager.QueryFriends(null);
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x1C38ABC", Offset = "0x1C34ABC", Length = "0x80")]
	protected override void ShowInternal()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4568]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		EOSFriendsManager eOSFriendsManager = default;
		eOSFriendsManager.OnLoggedIn();
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x1C38B3C", Offset = "0x1C34B3C", Length = "0x14")]
	protected override void HideInternal()
	{
		if (FriendsManager != null)
		{
			FriendsManager.OnLoggedOut();
		}
	}

	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x1C38B50", Offset = "0x1C34B50", Length = "0x20")]
	public UIFriendsMenu()
	{
		base.RequiresAuthentication__BackingField = true;
	}
}
