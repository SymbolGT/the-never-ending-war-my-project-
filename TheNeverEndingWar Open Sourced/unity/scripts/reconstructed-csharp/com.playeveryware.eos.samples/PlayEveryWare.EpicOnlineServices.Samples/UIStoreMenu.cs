using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Ecom;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CA")]
public class UIStoreMenu : SampleMenu
{
	[Header("Store UI")]
	[Token(Token = "0x40003FD")]
	[FieldOffset(Offset = "0x38")]
	public Button queryOffersButton;

	[Token(Token = "0x40003FE")]
	[FieldOffset(Offset = "0x40")]
	public Text catalogueItem0;

	[Token(Token = "0x40003FF")]
	[FieldOffset(Offset = "0x48")]
	public Button checkOutButton0;

	[Token(Token = "0x4000400")]
	[FieldOffset(Offset = "0x50")]
	public Text catalogueItem1;

	[Token(Token = "0x4000401")]
	[FieldOffset(Offset = "0x58")]
	public Button checkOutButton1;

	[Header("Entitlements")]
	[Token(Token = "0x4000402")]
	[FieldOffset(Offset = "0x60")]
	public Text entitlementsListText;

	[Header("Ownership")]
	[Token(Token = "0x4000403")]
	[FieldOffset(Offset = "0x68")]
	public Text ownershipListText;

	[Tooltip("CatalogItemIds in SPT")]
	[Token(Token = "0x4000404")]
	[FieldOffset(Offset = "0x70")]
	public string[] durableCatalogItemIds;

	[Token(Token = "0x4000405")]
	[FieldOffset(Offset = "0x78")]
	private EOSStoreManager StoreManager;

	[Token(Token = "0x600054F")]
	[Address(RVA = "0x1C531AC", Offset = "0x1C4F1AC", Length = "0x158")]
	protected override void OnEnable()
	{
		base.OnEnable();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE5348]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		object obj2 = this + 120;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v81 @ X20_v6-30]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD6048]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE5350]
		object obj6 = 0;
		UnityAction call = new UnityAction(this, (IntPtr)obj6);
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+100]
		((UnityEvent)0).AddListener(call);
		Button button = checkOutButton1;
		// not recovered: Unmanaged memory load: [3CE5358]
		object obj7 = 0;
		UnityAction call2 = new UnityAction(this, (IntPtr)obj7);
		button.m_OnClick.AddListener(call2);
	}

	[Token(Token = "0x6000550")]
	[Address(RVA = "0x1C53304", Offset = "0x1C4F304", Length = "0x88")]
	protected override void OnDestroy()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		base.OnDestroy();
	}

	[Token(Token = "0x6000551")]
	[Address(RVA = "0x1C5338C", Offset = "0x1C4F38C", Length = "0x4F0")]
	protected unsafe override void Update()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		bool flag = (object)this == null;
		object obj3 = 0;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		UIStoreMenu uIStoreMenu = this;
		bool flag2 = false;
		List<CatalogOffer> list;
		nint num2;
		object obj5;
		object obj7;
		object obj8 = default;
		object obj9;
		int num4;
		bool flag7;
		object obj6 = default;
		nint num3 = default;
		object obj4;
		if (!flag)
		{
			base.Update();
			bool flag3 = StoreManager == null;
			obj3 = 0;
			num = 0;
			uIStoreMenu = this;
			flag2 = false;
			if (!flag3)
			{
				bool catalogOffers = StoreManager.GetCatalogOffers(out var CatalogOffers);
				bool flag4 = !catalogOffers;
				obj4 = null;
				num = (int)(&CatalogOffers);
				flag2 = false;
				if (flag4)
				{
					goto IL_0e10;
				}
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
				list = (List<CatalogOffer>)0;
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
				bool flag5 = (nint)0 == 0;
				obj3 = 0;
				obj4 = null;
				num = (int)(&CatalogOffers);
				uIStoreMenu = this;
				flag2 = false;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v392 @ X0_v71 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
					bool flag6 = (nint)0 < (nint)1;
					num2 = num3;
					obj5 = obj6;
					obj7 = obj8;
					obj9 = null;
					num4 = (int)(&CatalogOffers);
					flag7 = false;
					if (flag6)
					{
						goto IL_036f;
					}
					flag2 = (byte)(int)catalogueItem0 != 0;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
					CatalogOffer catalogOffer = ((List<CatalogOffer>)0)[0];
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
					bool flag8 = (nint)0 == 0;
					obj3 = 0;
					obj4 = null;
					num = 0;
					uIStoreMenu = this;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
						obj8 = 0;
						// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
						CatalogOffer catalogOffer2 = ((List<CatalogOffer>)0)[0];
						bool flag9 = StoreManager == null;
						obj3 = 0;
						obj4 = null;
						num = 0;
						uIStoreMenu = this;
						if (!flag9)
						{
							// not recovered: Method not found @3AE3D60
							object obj10 = default;
							string currentPriceAsString = StoreManager.GetCurrentPriceAsString((CatalogOffer)(&obj10));
							// not recovered: Unmanaged memory load: [3CE5370]
							object format = 0;
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
							string text = string.Format((string)format, 0, currentPriceAsString);
							bool flag10 = (byte)(int)(~catalogueItem0) != 0;
							obj3 = 0;
							obj6 = null;
							obj4 = currentPriceAsString;
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
							num = 0;
							uIStoreMenu = this;
							if (!flag10)
							{
								bool value = ((bool*)(flag2 ? 1 : 0))->m_value;
								// not recovered: Unmanaged memory load: [v257 @ X8_v56 (System.Boolean)+5E0]
								num2 = 0;
								// not recovered: Unmanaged memory load: [v257 @ X8_v56 (System.Boolean)+5E8]
								obj9 = 0;
								// not recovered: Indirect call: [v257 @ X8_v56 (System.Boolean)+5E0] (should have been resolved before IL gen)
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
								list = (List<CatalogOffer>)0;
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
								bool flag11 = (nint)0 == 0;
								obj5 = null;
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
								obj7 = 0;
								num4 = (int)text;
								flag7 = (byte)(int)catalogueItem0 != 0;
								obj3 = 0;
								// not recovered: Unmanaged memory load: [v257 @ X8_v56 (System.Boolean)+5E0]
								num3 = 0;
								obj6 = null;
								// not recovered: Unmanaged memory load: [v257 @ X8_v56 (System.Boolean)+5E8]
								obj4 = 0;
								num = (int)text;
								uIStoreMenu = this;
								if (!flag11)
								{
									goto IL_036f;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0c80;
		IL_036f:
		// not recovered: Unmanaged memory load: [v392 @ X0_v71 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
		bool flag12 = (nint)0 <= (nint)1;
		num3 = num2;
		obj6 = obj5;
		obj8 = obj7;
		obj4 = obj9;
		num = num4;
		flag2 = flag7;
		if (!flag12)
		{
			flag2 = (byte)(int)catalogueItem1 != 0;
			CatalogOffer catalogOffer3 = list[1];
			// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
			bool flag13 = (nint)0 == 0;
			obj3 = 0;
			num3 = num2;
			obj6 = obj5;
			obj8 = obj7;
			obj4 = null;
			num = 1;
			uIStoreMenu = this;
			if (!flag13)
			{
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
				obj8 = 0;
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+D8]
				CatalogOffer catalogOffer4 = ((List<CatalogOffer>)0)[1];
				bool flag14 = StoreManager == null;
				obj3 = 0;
				num3 = num2;
				obj6 = obj5;
				obj4 = null;
				num = 1;
				uIStoreMenu = this;
				if (!flag14)
				{
					// not recovered: Method not found @3AE3D60
					object obj11 = default;
					string currentPriceAsString2 = StoreManager.GetCurrentPriceAsString((CatalogOffer)(&obj11));
					// not recovered: Unmanaged memory load: [3CE5370]
					object format2 = 0;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
					string text2 = string.Format((string)format2, 0, currentPriceAsString2);
					bool flag15 = (byte)(int)(~catalogueItem1) != 0;
					obj3 = 0;
					num3 = num2;
					obj6 = null;
					obj4 = currentPriceAsString2;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+18]
					num = 0;
					uIStoreMenu = this;
					if (!flag15)
					{
						bool value2 = ((bool*)(flag2 ? 1 : 0))->m_value;
						// not recovered: Unmanaged memory load: [v395 @ X8_v50 (System.Boolean)+5E0]
						num3 = 0;
						// not recovered: Unmanaged memory load: [v395 @ X8_v50 (System.Boolean)+5E8]
						obj4 = 0;
						// not recovered: Indirect call: [v395 @ X8_v50 (System.Boolean)+5E0] (should have been resolved before IL gen)
						obj6 = null;
						num = (int)text2;
						goto IL_0e10;
					}
				}
			}
			goto IL_0c80;
		}
		goto IL_0e10;
		IL_0e3d:
		if (uIStoreMenu.StoreManager != null)
		{
			if (!uIStoreMenu.StoreManager.GetOwnedDurables(out var _))
			{
				return;
			}
			bool flag16 = !flag2;
			object obj12 = !flag16;
			if (obj12 == null)
			{
			}
			if (!(uIStoreMenu.ownershipListText != null))
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
			IEnumerable<string> enumerable = (IEnumerable<string>)0;
			// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
			bool flag17 = (nint)0 == 0;
			obj8 = uIStoreMenu.ownershipListText;
			obj4 = null;
			// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
			num = 0;
			if (!flag17)
			{
				uIStoreMenu = (UIStoreMenu)(object)uIStoreMenu.ownershipListText;
				// not recovered: Unmanaged memory load: [v211 @ X1_v5 (System.Collections.Generic.IEnumerable`1<System.String>)+18]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD4B90]
					object separator = 0;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
					string text3 = string.Join((string)separator, (IEnumerable<string>)0);
					bool flag18 = (object)uIStoreMenu.ownershipListText == null;
					obj8 = uIStoreMenu.ownershipListText;
					obj4 = null;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
					num = 0;
					if (flag18)
					{
						goto IL_0c80;
					}
					string text4 = text3;
				}
				else
				{
					bool flag19 = (object)uIStoreMenu.ownershipListText == null;
					obj8 = uIStoreMenu.ownershipListText;
					obj4 = null;
					// not recovered: Unmanaged memory load: [v23 @ X24_v1+C8]
					num = 0;
					if (flag19)
					{
						goto IL_0c80;
					}
					// not recovered: Unmanaged memory load: [3CE5368]
					object obj13 = 0;
					string text4 = (string)obj13;
				}
				nint num5 = (nint)uIStoreMenu;
				// not recovered: Indirect call: [v533 @ X8_v8 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UIStoreMenu>)+5E0] (should have been resolved before IL gen)
				return;
			}
		}
		goto IL_0c80;
		IL_0c80:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0c8e;
		IL_0c8e:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0c9c;
		IL_0901:
		object obj14 = default;
		bool flag20 = obj14 == null;
		object obj15 = !flag20;
		if (obj15 == null)
		{
			if (obj8 != null)
			{
				nint num6 = (nint)obj8;
				Text text5 = uIStoreMenu.entitlementsListText;
				// not recovered: Unmanaged memory load: [v264 @ X8_v24 (Il2CppClass<System.Object>)+160]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v264 @ X8_v24 (Il2CppClass<System.Object>)+168]
				num = 0;
				// not recovered: Indirect call: [v264 @ X8_v24 (Il2CppClass<System.Object>)+160] (should have been resolved before IL gen)
				if ((object)uIStoreMenu.entitlementsListText != null)
				{
					nint num7 = (nint)text5;
					// not recovered: Unmanaged memory load: [v491 @ X8_v25 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
					obj4 = 0;
					// not recovered: Indirect call: [v491 @ X8_v25 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
					int num8 = default;
					num = num8;
					goto IL_0e3d;
				}
			}
			goto IL_0c80;
		}
		goto IL_0c9c;
		IL_0e10:
		bool flag21 = StoreManager == null;
		obj3 = 0;
		uIStoreMenu = this;
		if (flag21)
		{
			goto IL_0c80;
		}
		bool entitlements = StoreManager.GetEntitlements(out var entitlements2);
		bool flag22 = !entitlements;
		obj3 = 0;
		obj4 = null;
		num = (int)(&entitlements2);
		uIStoreMenu = this;
		flag2 = entitlements;
		if (!flag22)
		{
			bool flag23 = entitlementsListText != null;
			bool flag24 = !flag23;
			obj3 = 0;
			obj8 = entitlementsListText;
			obj4 = null;
			num = 0;
			uIStoreMenu = this;
			flag2 = entitlements;
			if (!flag24)
			{
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+D0]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v23 @ X24_v1+D0]
				bool flag25 = (nint)0 == 0;
				obj3 = 0;
				obj8 = entitlementsListText;
				obj4 = null;
				num = 0;
				uIStoreMenu = this;
				flag2 = entitlements;
				if (!flag25)
				{
					// not recovered: Unmanaged memory load: [v261 @ X8_v30+18]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD6F20]
						object obj17 = 0;
						StringBuilder stringBuilder = new StringBuilder();
						// not recovered: Unmanaged memory load: [v23 @ X24_v1+D0]
						bool flag26 = (nint)0 == 0;
						obj3 = 0;
						obj8 = stringBuilder;
						obj4 = null;
						num = 0;
						uIStoreMenu = this;
						flag2 = entitlements;
						if (!flag26)
						{
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+D0]
							List<Entitlement>.Enumerator enumerator = ((List<Entitlement>)0).GetEnumerator();
							obj3 = obj;
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+10]
							_ = 0;
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+20]
							_ = 0;
							// not recovered: Unmanaged memory load: [v23 @ X24_v1+30]
							_ = 0;
							// not recovered: Unmanaged memory load: [3CDA688]
							object obj18 = 0;
							List<Entitlement>.Enumerator enumerator2 = default;
							obj = (object)(&enumerator2);
							_ = 0;
							// not recovered: Unmanaged memory load: [3CE5380]
							object format3 = 0;
							obj4 = null;
							object obj19 = default;
							object obj21 = default;
							while (enumerator2.MoveNext())
							{
								bool flag27 = obj19 == null;
								object obj20 = !flag27;
								// not recovered: Method not found @1833988
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+A0]
								nint num9 = 0;
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+B0]
								string text6 = string.Format((string)format3, num9, 0, obj21);
								bool flag28 = stringBuilder == null;
								object obj22 = 0;
								object obj23 = obj20;
								obj14 = 0;
								num3 = (nint)(&enumerator2);
								obj6 = obj21;
								obj8 = stringBuilder;
								// not recovered: Unmanaged memory load: [v23 @ X24_v1+B0]
								obj4 = 0;
								num = (int)text6;
								uIStoreMenu = this;
								flag2 = entitlements;
								if (!flag28)
								{
									StringBuilder stringBuilder2 = stringBuilder.AppendLine(text6);
									obj22 = 0;
									obj23 = obj20;
									obj6 = obj21;
									obj4 = null;
									continue;
								}
								goto IL_0c8e;
							}
							ex2 = (NullReferenceException)obj;
							// not recovered: Method not found @277284C
							obj14 = 0;
							num3 = (nint)(&enumerator2);
							obj8 = stringBuilder;
							num = 0;
							uIStoreMenu = this;
							flag2 = entitlements;
							goto IL_0901;
						}
					}
					else
					{
						Text text7 = entitlementsListText;
						bool flag29 = (object)entitlementsListText == null;
						obj3 = 0;
						obj8 = entitlementsListText;
						obj4 = null;
						num = 0;
						uIStoreMenu = this;
						flag2 = entitlements;
						if (!flag29)
						{
							// not recovered: Unmanaged memory load: [3CE5378]
							object obj24 = 0;
							num3 = (nint)text7;
							num = (int)obj24;
							// not recovered: Unmanaged memory load: [v92 @ X9_v7 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
							obj4 = 0;
							// not recovered: Indirect call: [v92 @ X9_v7 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
							obj3 = 0;
							obj8 = entitlementsListText;
							uIStoreMenu = this;
							flag2 = entitlements;
							goto IL_0e3d;
						}
					}
				}
				goto IL_0c80;
			}
		}
		goto IL_0e3d;
		IL_0ea1:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0c9c:
		// not recovered: Method not found @186C100
		object obj25;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			// not recovered: Unmanaged memory load: [v23 @ X24_v1+8]
			obj25 = 0;
			obj14 = 1;
		}
		else
		{
			bool flag30 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag30)
			{
				goto IL_0ea1;
			}
			// not recovered: Method not found @3AE3D70
			object obj26 = default;
			obj25 = obj26;
			// not recovered: Method not found @3AE3D80
		}
		ex2 = (NullReferenceException)obj;
		// not recovered: Method not found @277284C
		bool flag31 = obj25 == null;
		num = 0;
		if (flag31)
		{
			goto IL_0901;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		ex3 = ex5;
		num = 0;
		goto IL_0ea1;
	}

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x1C5387C", Offset = "0x1C4F87C", Length = "0x188")]
	public void OnQueryOffersClick()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v107 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X8_v8+8]
		bool flag = ((EpicAccountId)0).IsValid();
		// not recovered: Unmanaged memory load: [3CDA688]
		object obj4 = 0;
		// not recovered: Method not found @1833988
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [3CE2528]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE5388]
		object format = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj7 = 0;
		// not recovered: Method not found @1F2BB34
		object arg = default;
		object arg2 = default;
		string message = string.Format((string)format, arg, arg2);
		MonoBehaviour.print(message);
		StoreManager.QueryOffers();
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1C53A04", Offset = "0x1C4FA04", Length = "0x84")]
	public void OnQueryEntitlementsClick()
	{
		// not recovered: Unmanaged memory load: [3CE5390]
		object message = 0;
		Debug.Log(message);
		StoreManager.QueryEntitlements();
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x1C53A88", Offset = "0x1C4FA88", Length = "0x198")]
	public void OnQueryOwnershipClick()
	{
		EOSStoreManager storeManager = StoreManager;
		IEnumerable<System.__Canon> durableItemIdsFromOffers = (IEnumerable<System.__Canon>)storeManager._durableItemIdsFromOffers;
		if (storeManager._durableItemIdsFromOffers == null)
		{
			goto IL_014f;
		}
		nint num = (nint)durableItemIdsFromOffers;
		// not recovered: Unmanaged memory load: [3CE3A30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v130 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+126]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v130 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00d8;
		}
		// not recovered: Unmanaged memory load: [v130 @ X8_v22 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+90]
		object obj3 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v230 @ X10_v10-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj2--;
			obj3 += 16;
			if ((nint)obj2 != 1)
			{
				continue;
			}
			goto IL_00d8;
		}
		object obj4 = num + obj3;
		object obj5 = obj4 + 304;
		goto IL_027e;
		IL_01f6:
		string[] array;
		if (array.Length != 0)
		{
			StoreManager.QueryOwnership(array);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE53A0]
		object message = 0;
		Debug.LogWarning(message);
		return;
		IL_00d8:
		// not recovered: Method not found @186D9C8
		goto IL_027e;
		IL_027e:
		// not recovered: Indirect call: [v267 @ X0_v18] (should have been resolved before IL gen)
		object obj6 = default;
		if ((nint)obj6 <= 0)
		{
			goto IL_014f;
		}
		System.__Canon[] array2 = ((IEnumerable<System.__Canon>)storeManager._durableItemIdsFromOffers).ToArray();
		bool flag = array2 == null;
		object obj7 = !flag;
		array = (string[])(object)array2;
		if (obj7 == null)
		{
			throw new NullReferenceException();
		}
		goto IL_01f6;
		IL_014f:
		array = durableCatalogItemIds;
		bool flag2 = durableCatalogItemIds == null;
		object obj8 = !flag2;
		if (obj8 == null)
		{
			// not recovered: Unmanaged memory load: [3CE5398]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v123 @ X20_v7+38]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v123 @ X20_v7+38]
			bool flag3 = (nint)0 == 0;
			object obj12 = !flag3;
			if (obj12 == null)
			{
				throw new ArgumentNullException();
			}
			object obj13 = obj11;
			// not recovered: Unmanaged memory load: [v112 @ X0_v13+98]
			object obj14 = 0;
			array = (string[])obj14;
		}
		goto IL_01f6;
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x1C53C20", Offset = "0x1C4FC20", Length = "0x18")]
	public void CheckOutButton(int index)
	{
		StoreManager.CheckOutOverlay(index);
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1C53C38", Offset = "0x1C4FC38", Length = "0x498")]
	public unsafe void QueryOwnershipFromOfferIndex(int offerIndex)
	{
		bool flag = StoreManager == null;
		object obj2 = default;
		object obj = obj2;
		List<Entitlement>.Enumerator enumerator = (List<Entitlement>.Enumerator)0;
		List<Entitlement>.Enumerator enumerator2 = (List<Entitlement>.Enumerator)0;
		List<Entitlement> list = null;
		IntPtr intPtr = default;
		object obj3 = (nint)intPtr;
		List<CatalogOffer> CatalogOffers = null;
		System.__Canon _Canon = (System.__Canon)offerIndex;
		UIStoreMenu uIStoreMenu = this;
		int num = offerIndex;
		List<System.__Canon> list2 = (List<System.__Canon>)66658304;
		object message;
		List<System.__Canon> list3;
		object obj8 = default;
		Utf8String utf8String = default;
		object obj14 = default;
		List<Entitlement>.Enumerator enumerator4 = default;
		IndexOutOfRangeException ex = default;
		string text;
		object obj21;
		Utf8String utf8String2;
		object obj15;
		IndexOutOfRangeException ex2;
		if (!flag)
		{
			bool catalogOffers = StoreManager.GetCatalogOffers(out CatalogOffers);
			int num2 = (int)(offerIndex & 0x80000000L);
			bool flag2 = num2 == 0;
			object obj4 = !flag2;
			if (obj4 != null || !catalogOffers)
			{
				goto IL_0564;
			}
			bool flag3 = CatalogOffers == null;
			obj = obj2;
			enumerator = (List<Entitlement>.Enumerator)0;
			enumerator2 = (List<Entitlement>.Enumerator)0;
			list = null;
			obj3 = null;
			_Canon = (System.__Canon)(&CatalogOffers);
			uIStoreMenu = this;
			num = offerIndex;
			list2 = (List<System.__Canon>)66658304;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v190 @ stack_-58_v8 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
				if ((nint)0 <= (nint)offerIndex)
				{
					goto IL_0564;
				}
				CatalogOffer catalogOffer = CatalogOffers[offerIndex];
				bool flag4 = StoreManager == null;
				obj = obj2;
				enumerator = (List<Entitlement>.Enumerator)0;
				enumerator2 = (List<Entitlement>.Enumerator)0;
				list = null;
				obj3 = null;
				_Canon = (System.__Canon)offerIndex;
				uIStoreMenu = this;
				num = offerIndex;
				list2 = (List<System.__Canon>)66658304;
				if (!flag4)
				{
					if (!StoreManager.GetEntitlements(out list))
					{
						// not recovered: Unmanaged memory load: [3CE53A8]
						object obj5 = 0;
						message = obj5;
						goto IL_0a62;
					}
					// not recovered: Unmanaged memory load: [3CD4DC0]
					object obj6 = 0;
					list3 = new List<System.__Canon>();
					// not recovered: Unmanaged memory load: [3CD4DB8]
					object obj7 = 0;
					_Canon = (System.__Canon)obj7;
					bool flag5 = list == null;
					obj = obj2;
					enumerator = (List<Entitlement>.Enumerator)0;
					enumerator2 = (List<Entitlement>.Enumerator)0;
					obj8 = obj2;
					obj3 = null;
					uIStoreMenu = this;
					num = offerIndex;
					list2 = list3;
					if (!flag5)
					{
						List<Entitlement>.Enumerator enumerator3 = list.GetEnumerator();
						// not recovered: Unmanaged memory load: [3CD87A0]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [3CD4DA8]
						object obj10 = 0;
						object obj11 = 0;
						obj3 = null;
						int num4 = default;
						int num3 = num4;
						while (enumerator.MoveNext())
						{
							bool flag6 = obj11 == null;
							object obj12 = !flag6;
							if (obj12 == null)
							{
								object obj13 = obj9;
								// not recovered: Unmanaged memory load: [v785 @ X0_v81+DC]
								num3 = 0;
								obj11 = 1;
							}
							bool flag7 = utf8String != null;
							bool flag8 = !flag7;
							obj3 = null;
							if (flag8)
							{
								continue;
							}
							bool flag9 = (object)utf8String == null;
							obj = null;
							obj14 = 0;
							enumerator = enumerator4;
							utf8String2 = utf8String;
							obj15 = obj2;
							enumerator2 = enumerator4;
							obj8 = obj2;
							ex = (IndexOutOfRangeException)(&enumerator);
							obj3 = null;
							_Canon = null;
							uIStoreMenu = this;
							num = offerIndex;
							list2 = list3;
							if (!flag9)
							{
								num3 = utf8String.Length__BackingField;
								bool flag10 = utf8String.Length__BackingField < 1;
								obj3 = null;
								if (flag10)
								{
									continue;
								}
								text = utf8String;
								if (list3 != null)
								{
									System.__Canon[] items = list3._items;
									object obj16 = obj10;
									int version = list3._version + 1;
									list3._version = version;
									if (list3._items != null)
									{
										version = list3._size;
										bool flag11 = list3._size < items.Length;
										object obj17 = !flag11;
										if (obj17 == null)
										{
											int size = list3._size + 1;
											list3._size = size;
											bool flag12 = list3._size < items.Length;
											object obj18 = !flag12;
											obj = null;
											obj14 = 0;
											enumerator = enumerator4;
											utf8String2 = utf8String;
											obj15 = obj2;
											enumerator2 = enumerator4;
											obj8 = obj2;
											ex = (IndexOutOfRangeException)(&enumerator);
											obj3 = null;
											_Canon = (System.__Canon)(object)text;
											uIStoreMenu = this;
											num = offerIndex;
											list2 = list3;
											if (obj18 == null)
											{
												object obj19 = list3._items + list3._size;
												object obj20 = obj19 + 32;
												obj20 = text;
												// not recovered: Method not found @1833880
												obj3 = null;
												num3 = (int)list3._items;
												continue;
											}
											goto IL_0871;
										}
										// not recovered: Unmanaged memory load: [v751 @ X9_v15+38]
										num3 = 0;
										// not recovered: Unmanaged memory load: [v286 @ X8_v47 (System.Int32)+58]
										obj3 = 0;
										list3.AddWithResize((System.__Canon)(object)text);
										continue;
									}
								}
								goto IL_07e7;
							}
							goto IL_0863;
						}
						// not recovered: Method not found @277284C
						obj = null;
						obj14 = 0;
						enumerator = enumerator4;
						utf8String2 = utf8String;
						obj15 = obj2;
						enumerator2 = enumerator4;
						obj8 = obj2;
						ex = (IndexOutOfRangeException)(&enumerator);
						_Canon = null;
						ex2 = (IndexOutOfRangeException)(&enumerator);
						obj21 = 7;
						uIStoreMenu = this;
						num = offerIndex;
						list2 = list3;
						goto IL_0aa9;
					}
				}
			}
		}
		goto IL_0855;
		IL_07e7:
		NullReferenceException ex3 = new NullReferenceException();
		obj = null;
		obj14 = 0;
		enumerator = enumerator4;
		utf8String2 = utf8String;
		obj15 = obj2;
		enumerator2 = enumerator4;
		obj8 = obj2;
		ex = (IndexOutOfRangeException)(&enumerator);
		obj3 = null;
		_Canon = (System.__Canon)(object)text;
		uIStoreMenu = this;
		num = offerIndex;
		list2 = list3;
		goto IL_0855;
		IL_0aa9:
		bool flag13 = obj == null;
		object obj22 = !flag13;
		string format;
		object arg;
		if (obj22 == null)
		{
			if ((nint)obj21 != 7)
			{
				bool flag14 = obj21 == null;
				object obj23 = !flag14;
				if (obj23 != null)
				{
					return;
				}
			}
			if (list2 != null)
			{
				if (list2._size == 0)
				{
					// not recovered: Unmanaged memory load: [3CE53B8]
					object obj24 = 0;
					format = (string)obj24;
					arg = obj8;
					goto IL_0a70;
				}
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj25 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CD7AB8]
				object separator = 0;
				string text2 = string.Join((string)separator, (IEnumerable<string>)list2);
				// not recovered: Unmanaged memory load: [3CE53B0]
				object format2 = 0;
				object arg2 = default;
				string message2 = string.Format((string)format2, arg2, text2);
				Debug.Log(message2);
				// not recovered: Unmanaged memory load: [3CDB120]
				object obj26 = 0;
				uIStoreMenu = (UIStoreMenu)(object)uIStoreMenu.StoreManager;
				_Canon = (System.__Canon)obj26;
				System.__Canon[] catalogItemIds = list2.ToArray();
				bool flag15 = uIStoreMenu.StoreManager == null;
				ex = (IndexOutOfRangeException)num;
				obj3 = text2;
				if (!flag15)
				{
					uIStoreMenu.StoreManager.QueryOwnership((string[])(object)catalogItemIds);
					return;
				}
			}
			goto IL_0855;
		}
		goto IL_087f;
		IL_087f:
		// not recovered: Method not found @186C100
		object obj27;
		OutOfMemoryException ex4;
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj27 = obj14;
			obj = 1;
		}
		else
		{
			bool flag16 = (nint)_Canon != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag16)
			{
				goto IL_0a86;
			}
			// not recovered: Method not found @3AE3D70
			object obj28 = default;
			obj27 = obj28;
			// not recovered: Method not found @3AE3D80
			obj14 = obj28;
		}
		// not recovered: Method not found @277284C
		bool flag17 = obj27 == null;
		object obj29 = !flag17;
		if (obj29 == null)
		{
			_Canon = null;
			ex2 = ex;
			obj21 = 0;
			goto IL_0aa9;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex4 = ex6;
		_Canon = null;
		goto IL_0a86;
		IL_0a86:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0564:
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj30 = 0;
		// not recovered: Unmanaged memory load: [3CE53C0]
		object obj31 = 0;
		// not recovered: Method not found @1833988
		object obj32 = default;
		arg = obj32;
		format = (string)obj31;
		goto IL_0a70;
		IL_0863:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0871;
		IL_0855:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0863;
		IL_0a62:
		Debug.LogWarning(message);
		return;
		IL_0871:
		ex2 = new IndexOutOfRangeException();
		goto IL_087f;
		IL_0a70:
		string text3 = string.Format(format, arg);
		message = text3;
		goto IL_0a62;
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x1C540D0", Offset = "0x1C500D0", Length = "0x164")]
	public void QueryEntitlementsFromOfferIndex(int offerIndex)
	{
		bool catalogOffers = StoreManager.GetCatalogOffers(out var _);
		int num = (int)(offerIndex & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null && catalogOffers)
		{
			// not recovered: Unmanaged memory load: [v46 @ stack_-28_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
			if ((nint)0 > (nint)offerIndex)
			{
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj2 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE53C8]
				object format = 0;
				object arg = default;
				string message = string.Format((string)format, arg);
				Debug.Log(message);
				StoreManager.QueryEntitlements();
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE53C0]
		object format2 = 0;
		// not recovered: Method not found @1833988
		object arg2 = default;
		string message2 = string.Format((string)format2, arg2);
		Debug.LogWarning(message2);
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1C54234", Offset = "0x1C50234", Length = "0x248")]
	public void OnRedeemAllPendingClick()
	{
		if (!StoreManager.GetEntitlements(out var entitlements))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v48 @ stack_-38_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CE5400]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v143 @ X0_v8+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v145 @ X8_v7+8]
			Func<Entitlement, bool> predicate = (Func<Entitlement, bool>)0;
			// not recovered: Unmanaged memory load: [v145 @ X8_v7+8]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE53E0]
				object obj5 = 0;
				object obj6 = default;
				Func<Entitlement, bool> func = new Func<Entitlement, bool>(obj3, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE53F0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v191 @ X8_v30+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v191 @ X8_v30+98]
				object obj9 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				predicate = func;
			}
			IEnumerable<Entitlement> source = entitlements.Where(predicate);
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v184 @ X8_v11+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v185 @ X8_v12+10]
			Func<Entitlement, System.__Canon> selector = (Func<Entitlement, System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v185 @ X8_v12+10]
			bool flag2 = (nint)0 == 0;
			object obj12 = !flag2;
			if (obj12 == null)
			{
				// not recovered: Unmanaged memory load: [3CE53E8]
				object obj13 = 0;
				object obj14 = default;
				Func<Entitlement, System.__Canon> func2 = new Func<Entitlement, System.__Canon>(obj11, (IntPtr)obj14);
				// not recovered: Unmanaged memory load: [3CE53F8]
				obj14 = 0;
				object obj15 = obj;
				// not recovered: Unmanaged memory load: [v218 @ X8_v26+98]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v218 @ X8_v26+98]
				object obj17 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				selector = func2;
			}
			IEnumerable<System.__Canon> source2 = source.Select(selector);
			System.__Canon[] array = source2.ToArray();
			if (array.Length != 0)
			{
				StoreManager.RedeemEntitlements((IEnumerable<string>)(object)array);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE5408]
			object message = 0;
			Debug.Log(message);
		}
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1C5447C", Offset = "0x1C5047C", Length = "0x10")]
	public UIStoreMenu()
	{
	}
}
