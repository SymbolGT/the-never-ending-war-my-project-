using System;
using System.Collections;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.Reports;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BF")]
public class UIPlayerReportMenu : SampleMenuWithFriends
{
	[Header("Reports")]
	[Token(Token = "0x40003CE")]
	[FieldOffset(Offset = "0x38")]
	public Text PlayerName;

	[Token(Token = "0x40003CF")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown CategoryList;

	[Token(Token = "0x40003D0")]
	[FieldOffset(Offset = "0x48")]
	public InputField Message;

	[Header("Sanctions")]
	[Token(Token = "0x40003D1")]
	[FieldOffset(Offset = "0x50")]
	public GameObject SanctionsListContentParent;

	[Token(Token = "0x40003D2")]
	[FieldOffset(Offset = "0x58")]
	public GameObject UISanctionsEntryPrefab;

	[SerializeField]
	[Token(Token = "0x40003D3")]
	[FieldOffset(Offset = "0x60")]
	private Button logoutButton;

	[Token(Token = "0x40003D4")]
	[FieldOffset(Offset = "0x68")]
	private ProductUserId currentProductUserId;

	[Token(Token = "0x40003D5")]
	[FieldOffset(Offset = "0x70")]
	private EOSReportsManager ReportsManager;

	[Token(Token = "0x40003D6")]
	[FieldOffset(Offset = "0x78")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003D7")]
	private const string DateFormat = "dd/MM/yyyy HH:mm";

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1C4F128", Offset = "0x1C4B128", Length = "0x180")]
	protected override void Awake()
	{
		base.Awake();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE5128]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		object obj2 = this + 112;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4568]
		object obj4 = 0;
		// not recovered: Method not found @207FFB0
		object obj5 = this + 120;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v134 @ X20_v6-18]
		if ((UnityEngine.Object)0 != null)
		{
			Button button = logoutButton;
			// not recovered: Unmanaged memory load: [3CD6048]
			object obj7 = 0;
			object obj8 = default;
			UnityAction call = new UnityAction(this, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CE5130]
			obj8 = 0;
			button.m_OnClick.AddListener(call);
		}
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1C4F2A8", Offset = "0x1C4B2A8", Length = "0x14C")]
	protected override void OnDestroy()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
		if (logoutButton != null)
		{
			Button button = logoutButton;
			// not recovered: Unmanaged memory load: [3CD6048]
			object obj = 0;
			object obj2 = default;
			UnityAction call = new UnityAction(this, (IntPtr)obj2);
			// not recovered: Unmanaged memory load: [3CE5130]
			obj2 = 0;
			button.m_OnClick.RemoveListener(call);
		}
		base.OnDestroy();
	}

	[Token(Token = "0x6000514")]
	[Address(RVA = "0x1C4F3F4", Offset = "0x1C4B3F4", Length = "0x1E8")]
	public void ReportButtonOnClick(ProductUserId userId, string playerName)
	{
		// not recovered: Unmanaged memory load: [3CE5140]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = userId;
		// not recovered: Method not found @1833880
		if ((Handle)obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE5158]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		Text playerName2 = PlayerName;
		nint num = (nint)playerName2;
		// not recovered: Indirect call: [v96 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		object obj5 = this + 104;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v100 @ X21_v4-40]
		((GameObject)0).SetActive(value: true);
		if (UIFirstSelected.activeInHierarchy)
		{
			EventSystem current = EventSystem.current;
			current.SetSelectedGameObject(UIFirstSelected);
		}
		// not recovered: Unmanaged memory load: [3CE5148]
		object obj6 = 0;
		object obj7 = default;
		EOSReportsManager.OnSanctionsCallback queryActivePlayerSanctionsCompleted = new EOSReportsManager.OnSanctionsCallback(obj2, (IntPtr)obj7);
		// not recovered: Unmanaged memory load: [3CE5150]
		obj7 = 0;
		EOSReportsManager reportsManager = ReportsManager;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Object)+18]
		reportsManager.QueryActivePlayerSanctions((ProductUserId)0, queryActivePlayerSanctionsCompleted);
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1C4F5E4", Offset = "0x1C4B5E4", Length = "0xE8")]
	public void PlayerSanctionsRefreshOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE5160]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CE5148]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE5168]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = this;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 24;
		obj6 = currentProductUserId;
		// not recovered: Method not found @1833880
		EOSReportsManager.OnSanctionsCallback queryActivePlayerSanctionsCompleted = new EOSReportsManager.OnSanctionsCallback(obj2, (IntPtr)obj4);
		ReportsManager.QueryActivePlayerSanctions((ProductUserId)obj6, queryActivePlayerSanctionsCompleted);
	}

	[Token(Token = "0x6000516")]
	[Address(RVA = "0x1C4F6D4", Offset = "0x1C4B6D4", Length = "0x5B4")]
	private unsafe void QueryActivePlayerSanctionsCompleted(Result result, ProductUserId userId)
	{
		Result result2 = default;
		if (result2 != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE5190]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CE5198]
			object arg = 0;
			// not recovered: Unmanaged memory load: [3CE5188]
			object arg2 = 0;
			// not recovered: Method not found @1833988
			object arg3 = default;
			string message = string.Format((string)format, arg, arg2, arg3);
			Debug.LogError(message);
			return;
		}
		bool flag = (object)SanctionsListContentParent == null;
		List<Sanction>.Enumerator enumerator = (List<Sanction>.Enumerator)0;
		List<Sanction>.Enumerator enumerator2 = (List<Sanction>.Enumerator)0;
		System.__Canon _Canon = null;
		Dictionary<ProductUserId, List<Sanction>> dictionary = null;
		IEnumerator enumerator3 = null;
		ProductUserId productUserId = userId;
		object obj2 = 66658304;
		IEnumerator enumerator4;
		object obj6 = default;
		object obj7 = default;
		object obj8 = default;
		object obj9 = default;
		object obj3;
		object obj5;
		if (!flag)
		{
			Transform transform = SanctionsListContentParent.transform;
			bool flag2 = (object)transform == null;
			enumerator = (List<Sanction>.Enumerator)0;
			enumerator2 = (List<Sanction>.Enumerator)0;
			_Canon = null;
			dictionary = null;
			enumerator3 = null;
			productUserId = userId;
			result2 = Result.Success;
			obj2 = 66658304;
			if (!flag2)
			{
				enumerator4 = transform.GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4D10]
				obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD4D20]
				obj3 = 0;
				object obj4 = 0;
				obj5 = (object)(&obj6);
				productUserId = userId;
				result2 = Result.Success;
				object obj15 = default;
				Component component = default;
				while (true)
				{
					bool flag3 = enumerator4 == null;
					enumerator = (List<Sanction>.Enumerator)0;
					enumerator2 = (List<Sanction>.Enumerator)0;
					_Canon = null;
					dictionary = null;
					obj7 = 0;
					obj8 = (object)(&obj6);
					enumerator3 = enumerator4;
					obj9 = (object)(&enumerator3);
					if (flag3)
					{
						break;
					}
					nint num = (nint)enumerator4;
					// not recovered: Unmanaged memory load: [v484 @ X8_v18 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj5 = 0;
					// not recovered: Unmanaged memory load: [v484 @ X8_v18 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0233;
					}
					// not recovered: Unmanaged memory load: [v484 @ X8_v18 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj10 = (nint)0 + (nint)8;
					object obj11;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v684 @ X10_v29-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v484 @ X8_v18 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj5 = -1;
						obj11 = obj10 + 16;
						bool flag4 = (nint)obj5 != 1;
						obj10 = obj11;
						if (flag4)
						{
							continue;
						}
						goto IL_0233;
					}
					obj5 = obj10;
					object obj12 = num + obj10;
					object obj13 = obj12 + 304;
					obj11 = obj10;
					goto IL_0a9a;
					IL_0233:
					// not recovered: Method not found @186D9C8
					productUserId = null;
					goto IL_0a9a;
					IL_0a9a:
					// not recovered: Unmanaged memory load: [v722 @ X0_v38+8]
					result2 = Result.Success;
					// not recovered: Indirect call: [v722 @ X0_v38] (should have been resolved before IL gen)
					object obj14 = obj15 & 1;
					if (obj14 != null)
					{
						bool flag5 = enumerator4 == null;
						enumerator = (List<Sanction>.Enumerator)0;
						enumerator2 = (List<Sanction>.Enumerator)0;
						_Canon = null;
						dictionary = null;
						obj7 = 0;
						obj8 = (object)(&obj6);
						enumerator3 = enumerator4;
						obj9 = (object)(&enumerator3);
						if (flag5)
						{
							goto IL_090a;
						}
						nint num2 = (nint)enumerator4;
						// not recovered: Unmanaged memory load: [v751 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj5 = 0;
						// not recovered: Unmanaged memory load: [v751 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_0377;
						}
						// not recovered: Unmanaged memory load: [v751 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj16 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v850 @ X10_v24-8]
							if (0 == (nint)obj2)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v751 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
							obj5 = -1;
							obj11 = obj16 + 16;
							bool flag6 = (nint)obj5 != 1;
							obj16 = obj11;
							if (flag6)
							{
								continue;
							}
							goto IL_0377;
						}
						obj5 = obj16 + 1;
						object obj17 = num2 + obj5;
						object obj18 = obj17 + 304;
						obj11 = obj16;
						goto IL_0b04;
					}
					goto IL_0cfc;
					IL_0b04:
					// not recovered: Unmanaged memory load: [v890 @ X0_v70+8]
					result2 = Result.Success;
					// not recovered: Indirect call: [v890 @ X0_v70] (should have been resolved before IL gen)
					bool flag7 = (object)component == null;
					enumerator = (List<Sanction>.Enumerator)0;
					enumerator2 = (List<Sanction>.Enumerator)0;
					_Canon = null;
					dictionary = null;
					obj7 = 0;
					obj8 = (object)(&obj6);
					enumerator3 = enumerator4;
					obj9 = (object)(&enumerator3);
					if (!flag7)
					{
						result2 = (Result)obj3;
						nint num3 = (nint)component;
						// not recovered: Unmanaged memory load: [v838 @ X8_v44 (Il2CppClass<UnityEngine.Component>)+128]
						obj11 = 0;
						// not recovered: Unmanaged memory load: [v539 @ X1_v9 (Epic.OnlineServices.Result)+128]
						obj5 = 0;
						// not recovered: Unmanaged memory load: [v838 @ X8_v44 (Il2CppClass<UnityEngine.Component>)+128]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v539 @ X1_v9 (Epic.OnlineServices.Result)+128]
						bool flag8 = num4 < 0;
						object obj19 = !flag8;
						object obj20 = ~obj19;
						enumerator = (List<Sanction>.Enumerator)0;
						enumerator2 = (List<Sanction>.Enumerator)0;
						_Canon = null;
						dictionary = null;
						obj7 = 0;
						obj8 = (object)(&obj6);
						enumerator3 = enumerator4;
						obj9 = (object)(&enumerator3);
						if (obj20 == null)
						{
							// not recovered: Unmanaged memory load: [v838 @ X8_v44 (Il2CppClass<UnityEngine.Component>)+A8]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v539 @ X1_v9 (Epic.OnlineServices.Result)+128]
							object obj21 = num5 + 0;
							// not recovered: Unmanaged memory load: [v947 @ X8_v46-8]
							bool flag9 = (nint)0 != (nint)result2;
							enumerator = (List<Sanction>.Enumerator)0;
							enumerator2 = (List<Sanction>.Enumerator)0;
							_Canon = null;
							dictionary = null;
							obj7 = 0;
							obj8 = (object)(&obj6);
							enumerator3 = enumerator4;
							obj9 = (object)(&enumerator3);
							if (!flag9)
							{
								GameObject obj22 = component.gameObject;
								bool flag10 = obj4 == null;
								object obj23 = !flag10;
								if (obj23 == null)
								{
									obj4 = 1;
								}
								UnityEngine.Object.Destroy(obj22);
								result2 = Result.Success;
								continue;
							}
						}
						goto IL_08ee;
					}
					goto IL_0918;
					IL_0377:
					// not recovered: Method not found @186D9C8
					productUserId = (ProductUserId)1;
					goto IL_0b04;
				}
				goto IL_08fc;
			}
		}
		goto IL_0926;
		IL_0cfc:
		object obj24 = (object)(&enumerator3);
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj3 = 0;
		result2 = (Result)obj3;
		// not recovered: Method not found @1833984
		object obj25 = (object)(&obj6);
		object obj26 = default;
		obj25 = obj26;
		if (obj26 == null)
		{
			goto IL_0bed;
		}
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v861 @ X8_v37+126]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [v861 @ X8_v37+126]
		if ((nint)0 == 0)
		{
			goto IL_05e3;
		}
		// not recovered: Unmanaged memory load: [v861 @ X8_v37+90]
		object obj28 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v934 @ X10_v17-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v861 @ X8_v37+126]
			obj5 = -1;
			object obj11 = obj28 + 16;
			bool flag11 = (nint)obj5 != 1;
			obj28 = obj11;
			if (flag11)
			{
				continue;
			}
			goto IL_05e3;
		}
		object obj29 = obj27 + obj28;
		object obj30 = obj29 + 304;
		goto IL_0c5e;
		IL_05e3:
		// not recovered: Method not found @186D9C8
		productUserId = null;
		goto IL_0c5e;
		IL_0c5e:
		// not recovered: Unmanaged memory load: [v953 @ X0_v64+8]
		result2 = Result.Success;
		// not recovered: Indirect call: [v953 @ X0_v64] (should have been resolved before IL gen)
		goto IL_0bed;
		IL_0bed:
		enumerator = (List<Sanction>.Enumerator)0;
		enumerator2 = (List<Sanction>.Enumerator)0;
		_Canon = null;
		dictionary = null;
		obj7 = 0;
		obj8 = (object)(&obj6);
		enumerator3 = enumerator4;
		obj9 = (object)(&enumerator3);
		obj2 = 5;
		goto IL_0934;
		IL_08ee:
		InvalidCastException ex = new InvalidCastException();
		goto IL_08fc;
		IL_0ced:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0926:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0934;
		IL_0918:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0926;
		IL_08fc:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_090a;
		IL_090a:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0918;
		IL_0934:
		OutOfMemoryException ex6 = new OutOfMemoryException();
		object obj31;
		OutOfMemoryException ex7;
		if (result2 == Result.InvalidCredentials)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
			obj31 = obj8;
		}
		else
		{
			bool flag12 = result2 != Result.NoConnection;
			ex7 = ex6;
			if (flag12)
			{
				goto IL_0ced;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj31 = obj32;
			// not recovered: Method not found @3AE3D80
			obj8 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag13 = obj31 == null;
		result2 = Result.Success;
		object obj33 = obj9;
		if (flag13)
		{
			if (obj7 == null)
			{
				return;
			}
			// not recovered: Method not found @186C100
			goto IL_08ee;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		result2 = Result.Success;
		ex7 = ex8;
		goto IL_0ced;
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1C4FC88", Offset = "0x1C4BC88", Length = "0x130")]
	private void CreateSanctionEntry(string timeText, string actionText)
	{
		// not recovered: Unmanaged memory load: [3CD5EF8]
		object obj = 0;
		Transform transform = SanctionsListContentParent.transform;
		// not recovered: Method not found @1F3AE00
		// not recovered: Unmanaged memory load: [3CE51A0]
		object obj2 = 0;
		// not recovered: Method not found @1E8AD04
		// not recovered: Unmanaged memory load: [v69 @ X0_v9+20]
		object obj3 = 0;
		bool flag = timeText == null;
		object obj4 = !flag;
		string text = timeText;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v127 @ X8_v17+98]
			object obj7 = 0;
			text = (string)obj7;
		}
		object obj8 = obj3;
		// not recovered: Indirect call: [v130 @ X8_v8+5E0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v69 @ X0_v9+28]
		object obj9 = 0;
		bool flag2 = actionText == null;
		object obj10 = !flag2;
		if (obj10 == null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v136 @ X8_v13+98]
			object obj13 = 0;
			string text2 = (string)obj13;
		}
		object obj14 = obj9;
		// not recovered: Unmanaged memory load: [v115 @ X8_v10+5E8]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v115 @ X8_v10+5E0]
		object obj16 = 0;
		// not recovered: Indirect jump: v102 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x1C4FDB8", Offset = "0x1C4BDB8", Length = "0x1A8")]
	public void SubmitReportButtonOnClick()
	{
		bool flag = currentProductUserId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			goto IL_01b8;
		}
		if ((object)currentProductUserId != null)
		{
			if (!currentProductUserId.IsValid())
			{
				goto IL_01b8;
			}
			if ((object)CategoryList != null)
			{
				List<Dropdown.OptionData> options = CategoryList.options;
				Dropdown categoryList = CategoryList;
				if ((object)CategoryList != null && options != null)
				{
					System.__Canon _Canon = ((List<System.__Canon>)(object)options)[categoryList.m_Value];
					if (_Canon != null)
					{
						// not recovered: Unmanaged memory load: [3CE51B8]
						object obj2 = 0;
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
						// not recovered: Unmanaged memory load: [v110 @ X0_v17 (System.__Canon)+10]
						object obj3 = Enum.Parse(typeFromHandle, (string)0);
						PlayerReportsCategory category;
						if (obj3 != null)
						{
							// not recovered: Unmanaged memory load: [3CE51A8]
							object obj4 = 0;
							object obj5 = obj4;
							nint num = (nint)obj3;
							// not recovered: Unmanaged memory load: [v230 @ X8_v19 (Il2CppClass<System.Object>)+40]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v158 @ X1_v13+40]
							if (num2 != 0)
							{
								goto IL_0247;
							}
							// not recovered: Unmanaged memory load: [v160 @ X0_v23 (System.Object)+10]
							category = PlayerReportsCategory.Invalid;
						}
						else
						{
							category = PlayerReportsCategory.Invalid;
						}
						if (ReportsManager == null)
						{
							return;
						}
						InputField message = Message;
						if ((object)Message != null)
						{
							ReportsManager.SendPlayerBehaviorReport(currentProductUserId, category, message.m_Text);
							ResetPopUp();
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0247;
		IL_01b8:
		// not recovered: Unmanaged memory load: [3CE51B0]
		object message2 = 0;
		Debug.LogError(message2);
		return;
		IL_0247:
		throw new InvalidCastException();
	}

	[Token(Token = "0x6000519")]
	[Address(RVA = "0x1C4FFF8", Offset = "0x1C4BFF8", Length = "0x4")]
	public void CancelButtonOnClick()
	{
		ResetPopUp();
	}

	[Token(Token = "0x600051A")]
	[Address(RVA = "0x1C4FFFC", Offset = "0x1C4BFFC", Length = "0x34")]
	private void HandleLogoutClicked()
	{
		if (UIParent.activeInHierarchy)
		{
			ResetPopUp();
		}
	}

	[Token(Token = "0x600051B")]
	[Address(RVA = "0x1C4FF60", Offset = "0x1C4BF60", Length = "0x98")]
	private void ResetPopUp()
	{
		Text playerName = PlayerName;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		nint num = (nint)playerName;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v13 @ X8_v2+98]
		object obj3 = 0;
		// not recovered: Indirect call: [v12 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		CategoryList.value = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X8_v5+98]
		object text = 0;
		Message.text = (string)text;
		object obj5 = this + 104;
		obj5 = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v55 @ X19_v3-40]
		((GameObject)0).SetActive(value: false);
	}

	[Token(Token = "0x600051C")]
	[Address(RVA = "0x1C50030", Offset = "0x1C4C030", Length = "0x8")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Enabled;
	}

	[Token(Token = "0x600051D")]
	[Address(RVA = "0x1C50038", Offset = "0x1C4C038", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE51C0]
		return (string)0;
	}

	[Token(Token = "0x600051E")]
	[Address(RVA = "0x1C50078", Offset = "0x1C4C078", Length = "0x18")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		ReportButtonOnClick(friendData.UserProductUserId, friendData.Name);
	}

	[Token(Token = "0x600051F")]
	[Address(RVA = "0x1C50090", Offset = "0x1C4C090", Length = "0x28")]
	protected override void ShowInternal()
	{
		ResetPopUp();
		UIParent.SetActive(value: true);
	}

	[Token(Token = "0x6000520")]
	[Address(RVA = "0x1C500B8", Offset = "0x1C4C0B8", Length = "0x4")]
	protected override void HideInternal()
	{
		ResetPopUp();
	}

	[Token(Token = "0x6000521")]
	[Address(RVA = "0x1C500BC", Offset = "0x1C4C0BC", Length = "0xC")]
	public UIPlayerReportMenu()
	{
	}
}
