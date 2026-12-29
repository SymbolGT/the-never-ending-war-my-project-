using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Ecom;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000046")]
public class EOSStoreManager : IEOSSubManager, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x10")]
	private List<CatalogOffer> CatalogOffers;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x18")]
	private bool CatalogOffersDirty;

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x20")]
	private List<Entitlement> _entitlements;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x28")]
	private bool _entitlementsDirty;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x30")]
	private List<string> _ownedDurableItemIds;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x38")]
	private bool _ownershipDirty;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x40")]
	private readonly List<string> _durableItemIdsFromOffers;

	[Token(Token = "0x1700000E")]
	public IReadOnlyList<string> DurableItemIdsFromOffers
	{
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x1C1CD40", Offset = "0x1C18D40", Length = "0x8")]
		get
		{
			return _durableItemIdsFromOffers;
		}
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x1C1CD48", Offset = "0x1C18D48", Length = "0x15C")]
	public EOSStoreManager()
	{
		// not recovered: Unmanaged memory load: [3CE38B8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE38C8]
		object obj3 = 0;
		List<Entitlement> list = new List<Entitlement>();
		object obj4 = this + 32;
		obj4 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj5 = this + 48;
		obj5 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj6 = this + 64;
		obj6 = list3;
		// not recovered: Method not found @1833880
		base._002Ector();
		List<CatalogOffer> list4 = new List<CatalogOffer>();
		object obj7 = this + 16;
		obj7 = list4;
		// not recovered: Method not found @1833880
		_ = 0;
	}

	[Token(Token = "0x6000208")]
	[Address(RVA = "0x1C1CEA4", Offset = "0x1C18EA4", Length = "0x4")]
	public void OnLoggedIn()
	{
		QueryOffers();
	}

	[Token(Token = "0x6000209")]
	[Address(RVA = "0x1C1CFF4", Offset = "0x1C18FF4", Length = "0x4")]
	public void OnAuthLogin(LoginCallbackInfo loginCallbackInfo)
	{
		QueryOffers();
	}

	[Token(Token = "0x600020A")]
	[Address(RVA = "0x1C1CFF8", Offset = "0x1C18FF8", Length = "0x4")]
	public void OnAuthLogout(LogoutCallbackInfo logoutCallbackInfo)
	{
		OnLoggedOut();
	}

	[Token(Token = "0x600020B")]
	[Address(RVA = "0x1C1CFFC", Offset = "0x1C18FFC", Length = "0xB0")]
	public void OnLoggedOut()
	{
		List<CatalogOffer> catalogOffers = CatalogOffers;
		// not recovered: Unmanaged memory load: [v4 @ X8_v1 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+1C]
		object obj = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v4 @ X8_v1 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v4 @ X8_v1 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v4 @ X8_v1 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
			Array.Clear((Array)num, 0, 0);
		}
		List<Entitlement> entitlements = _entitlements;
		CatalogOffersDirty = true;
		// not recovered: Unmanaged memory load: [v72 @ X8_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+1C]
		object obj2 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v72 @ X8_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+10]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v72 @ X8_v3 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
			Array.Clear((Array)num2, 0, 0);
		}
		List<string> ownedDurableItemIds = _ownedDurableItemIds;
		_entitlementsDirty = true;
		int version = ownedDurableItemIds._version + 1;
		ownedDurableItemIds._size = 0;
		ownedDurableItemIds._version = version;
		if (ownedDurableItemIds._size >= 1)
		{
			Array.Clear(ownedDurableItemIds._items, 0, ownedDurableItemIds._size);
		}
		_ownershipDirty = true;
	}

	[Token(Token = "0x600020C")]
	[Address(RVA = "0x1C1D0AC", Offset = "0x1C190AC", Length = "0x28")]
	public unsafe bool GetCatalogOffers(out List<CatalogOffer> CatalogOffers)
	{
		ref List<CatalogOffer> reference = ref *(List<CatalogOffer>*)this.CatalogOffers;
		// not recovered: Method not found @1833880
		return CatalogOffersDirty;
	}

	[Token(Token = "0x600020D")]
	[Address(RVA = "0x1C1D0D4", Offset = "0x1C190D4", Length = "0x28")]
	public unsafe bool GetEntitlements(out List<Entitlement> entitlements)
	{
		ref List<Entitlement> reference = ref *(List<Entitlement>*)_entitlements;
		// not recovered: Method not found @1833880
		return _entitlementsDirty;
	}

	[Token(Token = "0x600020E")]
	[Address(RVA = "0x1C1D0FC", Offset = "0x1C190FC", Length = "0x28")]
	public unsafe bool GetOwnedDurables(out List<string> ownedItemIds)
	{
		ref List<string> reference = ref *(List<string>*)_ownedDurableItemIds;
		// not recovered: Method not found @1833880
		return _ownershipDirty;
	}

	[Token(Token = "0x600020F")]
	[Address(RVA = "0x1C1D124", Offset = "0x1C19124", Length = "0x2EC")]
	private unsafe void BuildItemCachesFromOffers()
	{
		CatalogItem? catalogItem = default;
		object obj = (object)(&catalogItem);
		List<string> durableItemIdsFromOffers = _durableItemIdsFromOffers;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		int version = durableItemIdsFromOffers._version + 1;
		durableItemIdsFromOffers._size = 0;
		durableItemIdsFromOffers._version = version;
		object obj2 = default;
		if (durableItemIdsFromOffers._size >= 1)
		{
			Array.Clear(durableItemIdsFromOffers._items, 0, durableItemIdsFromOffers._size);
			obj2 = 0;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		EcomInterface eOSEcomInterface = instance.GetEOSEcomInterface();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v235 @ X8_v10+DC]
		object obj5 = 0;
		List<CatalogOffer> catalogOffers = CatalogOffers;
		// not recovered: Unmanaged memory load: [v235 @ X8_v10+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD4DA8]
		object obj7 = 0;
		object obj9 = default;
		object obj8 = (object)(&obj9);
		obj9 = 0;
		object obj10 = 0;
		object obj11 = 0;
		int num = 0;
		GetOfferItemCountOptions options = default;
		List<System.__Canon> list = default;
		CopyOfferItemByIndexOptions options2 = default;
		object obj19 = default;
		object obj22 = default;
		System.__Canon _Canon = default;
		while (true)
		{
			int num2 = num;
			// not recovered: Unmanaged memory load: [v291 @ X0_v16 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
			if ((nint)num2 >= (nint)0)
			{
				break;
			}
			CatalogOffer catalogOffer = catalogOffers[num];
			// not recovered: Method not found @1833880
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v27 @ X26_v1+80]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v27 @ X26_v1+80]
			_ = 0;
			uint offerItemCount = eOSEcomInterface.GetOfferItemCount(ref options);
			if (offerItemCount != 0)
			{
				list = list;
				// not recovered: Unmanaged memory load: [v27 @ X26_v1+80]
				object obj13 = 0;
				object obj14 = obj2;
				object obj15 = obj5;
				object obj16 = 0;
				bool flag6;
				do
				{
					_ = 0;
					_ = 0;
					// not recovered: Method not found @1833880
					object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
					_ = 0;
					Result result = eOSEcomInterface.CopyOfferItemByIndex(ref options2, out var outItem);
					bool flag = result == Result.Success;
					object obj18 = !flag;
					obj16 = (object)(&outItem);
					catalogItem = outItem;
					if (obj18 == null)
					{
						bool flag2 = (CatalogItem)outItem == (CatalogItem)(object)0;
						obj16 = (object)(&outItem);
						catalogItem = outItem;
						if (!flag2)
						{
							CatalogItem value = catalogItem.Value;
							bool flag3 = obj19 == null;
							object obj20 = !flag3;
							obj16 = (object)(&outItem);
							if (obj20 == null)
							{
								list = (List<System.__Canon>)(object)_durableItemIdsFromOffers;
								CatalogItem value2 = catalogItem.Value;
								object obj21 = obj22;
								// not recovered: Indirect call: [v238 @ X8_v24+160] (should have been resolved before IL gen)
								System.__Canon[] items = list._items;
								obj15 = obj7;
								int version2 = list._version + 1;
								list._version = version2;
								bool flag4 = list._size < items.Length;
								object obj23 = !flag4;
								if (obj23 == null)
								{
									int size = list._size + 1;
									list._size = size;
									obj15 = items.Length;
									bool flag5 = list._size < items.Length;
									object obj24 = !flag5;
									if (obj24 != null)
									{
										throw new IndexOutOfRangeException();
									}
									object obj25 = items + list._size;
									object obj26 = obj25 + 32;
									obj26 = _Canon;
									// not recovered: Method not found @1833880
									obj16 = (object)(&outItem);
								}
								else
								{
									// not recovered: Unmanaged memory load: [v428 @ X9_v9+38]
									object obj27 = 0;
									// not recovered: Unmanaged memory load: [v487 @ X8_v26+58]
									obj16 = 0;
									list.AddWithResize(_Canon);
								}
							}
						}
					}
					object obj28 = 0 + 1;
					flag6 = (int)offerItemCount != (nint)obj28;
					// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
					obj9 = 0;
					// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
					obj10 = 0;
					obj2 = 0;
					obj5 = obj15;
					// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
					obj9 = 0;
					// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
					obj13 = 0;
					obj14 = 0;
				}
				while (flag6);
			}
			catalogOffers = CatalogOffers;
			num++;
			bool flag7 = CatalogOffers == null;
			object obj29 = !flag7;
			// not recovered: Unmanaged memory load: [v384 @ X8_v11+8]
			obj11 = 0;
			if (obj29 == null)
			{
				throw new NullReferenceException();
			}
		}
	}

	[Token(Token = "0x6000210")]
	[Address(RVA = "0x1C1D410", Offset = "0x1C19410", Length = "0x224")]
	public unsafe void QueryEntitlements(bool includeRedeemed = true)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE2528]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE38F8]
		object format = 0;
		// not recovered: Unmanaged memory load: [v150 @ X0_v10+98]
		object obj4 = 0;
		// not recovered: Method not found @1F2BB34
		// not recovered: Unmanaged memory load: [3CDA688]
		object obj5 = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		object arg2 = default;
		string message = string.Format((string)format, arg, arg2);
		Debug.Log(message);
		// not recovered: Method not found @1833880
		QueryEntitlementsOptions queryEntitlementsOptions = default;
		object obj6 = (nint)(&queryEntitlementsOptions) | (nint)8;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE38F0]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE38E8]
		object obj8 = 0;
		EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
		OnQueryEntitlementsCallback completionDelegate = new OnQueryEntitlementsCallback(this, (IntPtr)obj8);
		QueryEntitlementsOptions options = default;
		eOSEcomInterface.QueryEntitlements(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000211")]
	[Address(RVA = "0x1C1D634", Offset = "0x1C19634", Length = "0x4F0")]
	private unsafe void OnQueryEntitlements(ref QueryEntitlementsCallbackInfo info)
	{
		if (!info.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj = 0;
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE3918]
		object format = 0;
		object arg = default;
		string message = string.Format((string)format, arg);
		Debug.Log(message);
		List<Entitlement> entitlements = _entitlements;
		if (_entitlements != null)
		{
			// not recovered: Unmanaged memory load: [v345 @ X8_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+1C]
			object obj2 = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Unmanaged memory load: [v345 @ X8_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v345 @ X8_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v345 @ X8_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
				Array.Clear((Array)num, 0, 0);
				object obj3 = 0;
			}
			if (info.ResultCode__BackingField != Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj4 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE3928]
				object format2 = 0;
				object arg2 = default;
				string message2 = string.Format((string)format2, arg2);
				Debug.LogError(message2);
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v515 @ X0_v22+98]
				object obj7 = 0;
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				if (instance2 != null)
				{
					EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
					// not recovered: Method not found @1833880
					if ((object)eOSEcomInterface != null)
					{
						GetEntitlementsCountOptions options = default;
						uint entitlementsCount = eOSEcomInterface.GetEntitlementsCount(ref options);
						// not recovered: Unmanaged memory load: [3CDC968]
						object obj8 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE3930]
						object format3 = 0;
						object arg3 = default;
						string message3 = string.Format((string)format3, arg3);
						Debug.Log(message3);
						if (entitlementsCount == 0)
						{
							goto IL_0676;
						}
						// not recovered: Unmanaged memory load: [3CE3920]
						object format4 = 0;
						// not recovered: Unmanaged memory load: [3CE3900]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [3CE3910]
						object format5 = 0;
						CopyEntitlementByIndexOptions options2 = (CopyEntitlementByIndexOptions)0;
						CopyEntitlementByIndexOptions copyEntitlementByIndexOptions = (CopyEntitlementByIndexOptions)0;
						uint num2 = 0u;
						object obj10 = null;
						uint num3 = entitlementsCount;
						Entitlement? entitlement = default;
						object arg4 = default;
						object arg5 = default;
						Entitlement? entitlement2 = default;
						Entitlement? entitlement3 = default;
						object obj13 = default;
						object obj15 = default;
						object arg6 = default;
						Entitlement? entitlement4 = default;
						uint num7 = default;
						object obj27 = default;
						object arg7 = default;
						object obj29 = default;
						while (true)
						{
							// not recovered: Method not found @1833880
							Result result = eOSEcomInterface.CopyEntitlementByIndex(ref options2, out var outEntitlement);
							bool flag = result == Result.Success;
							object obj11 = !flag;
							if (obj11 == null && (Entitlement)outEntitlement != (Entitlement)(object)0)
							{
								// not recovered: Method not found @1833988
								Entitlement value = entitlement.Value;
								// not recovered: Unmanaged memory load: [3CE3908]
								object format6 = 0;
								string text = string.Format((string)format6, arg4, arg5);
								Entitlement value2 = entitlement2.Value;
								Entitlement value3 = entitlement3.Value;
								// not recovered: Unmanaged memory load: [3CDA688]
								object obj12 = 0;
								bool flag2 = obj13 == null;
								object obj14 = !flag2;
								// not recovered: Method not found @1833988
								string text2 = string.Format((string)format4, obj15, arg6);
								string message4 = text + text2;
								Debug.Log(message4);
								List<Entitlement> entitlements2 = _entitlements;
								Entitlement value4 = entitlement4.Value;
								if (_entitlements == null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+10]
								object obj16 = 0;
								object obj17 = obj9;
								// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+1C]
								object obj18 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+10]
								if ((nint)0 == 0)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [v456 @ X8_v44+18]
								bool flag3 = num4 < 0;
								object obj19 = !flag3;
								if (obj19 == null)
								{
									// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
									object obj20 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
									nint num5 = 0;
									// not recovered: Unmanaged memory load: [v456 @ X8_v44+18]
									bool flag4 = num5 < 0;
									object obj21 = !flag4;
									if (obj21 != null)
									{
										goto IL_0694;
									}
									// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+18]
									object obj22 = (nint)0 * (nint)40;
									// not recovered: Unmanaged memory load: [v387 @ X23_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.Entitlement>)+10]
									object obj23 = 0 + obj22;
									object obj24 = obj23 + 32;
									// not recovered: Method not found @1833880
									object obj25 = obj15;
									object obj26 = obj14;
									uint num6 = num2;
									copyEntitlementByIndexOptions = (CopyEntitlementByIndexOptions)result;
									object obj3 = 0;
									obj10 = null;
									num3 = num7;
									obj2 = obj27;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v439 @ X9_v15+38]
									obj2 = 0;
									// not recovered: Unmanaged memory load: [v572 @ X9_v11+58]
									obj10 = 0;
									_entitlements.AddWithResize((Entitlement)(&num7));
									object obj25 = obj15;
									object obj26 = obj14;
									uint num6 = num2;
									copyEntitlementByIndexOptions = (CopyEntitlementByIndexOptions)result;
									object obj3 = 0;
									num3 = (uint)result;
								}
							}
							else
							{
								// not recovered: Method not found @1833988
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj28 = 0;
								// not recovered: Method not found @1833988
								string message5 = string.Format((string)format5, arg7, obj29);
								Debug.LogWarning(message5);
								Result result2 = result;
								// not recovered: Unmanaged memory load: [v453 @ X8_v21+8]
								copyEntitlementByIndexOptions = (CopyEntitlementByIndexOptions)0;
								object obj3 = 0;
								obj10 = obj29;
								num3 = num2;
							}
							num2++;
							bool flag5 = entitlementsCount != num2;
							// not recovered: Unmanaged memory load: [v453 @ X8_v21+8]
							CopyEntitlementByIndexOptions copyEntitlementByIndexOptions2 = (CopyEntitlementByIndexOptions)0;
							// not recovered: Unmanaged memory load: [v453 @ X8_v21+8]
							options2 = (CopyEntitlementByIndexOptions)0;
							if (flag5)
							{
								continue;
							}
							goto IL_0676;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0694;
		IL_0694:
		throw new IndexOutOfRangeException();
		IL_0676:
		_entitlementsDirty = true;
	}

	[Token(Token = "0x6000212")]
	[Address(RVA = "0x1C1DB24", Offset = "0x1C19B24", Length = "0x398")]
	public unsafe void QueryOwnership(string[] catalogItemIds)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2528]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7AB8]
		object separator = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [3CE3980]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE3978]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v165 @ X0_v10+98]
		object obj6 = 0;
		// not recovered: Method not found @1F2BB34
		string text = string.Join((string)separator, catalogItemIds);
		string text2 = default;
		string message = (string)obj4 + text2 + (string)obj5 + text;
		Debug.Log(message);
		if (catalogItemIds != null && catalogItemIds.Length != 0)
		{
			// not recovered: Unmanaged memory load: [3CE3968]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v299 @ X0_v24+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v301 @ X8_v20+8]
			Func<System.__Canon, System.__Canon> selector = (Func<System.__Canon, System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v301 @ X8_v20+8]
			bool flag = (nint)0 == 0;
			object obj10 = !flag;
			string text3 = text;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CE3950]
				object obj11 = 0;
				object obj12 = default;
				Func<System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon>(obj9, (IntPtr)obj12);
				// not recovered: Unmanaged memory load: [3CE3960]
				obj12 = 0;
				object obj13 = obj7;
				// not recovered: Unmanaged memory load: [v365 @ X8_v34+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v365 @ X8_v34+98]
				object obj15 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				text3 = null;
				selector = func;
			}
			// not recovered: Unmanaged memory load: [3CE3940]
			object obj16 = 0;
			IEnumerable<System.__Canon> source = ((IEnumerable<System.__Canon>)(object)catalogItemIds).Select(selector);
			System.__Canon[] array = source.ToArray();
			// not recovered: Method not found @1833880
			object obj18 = default;
			object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj18, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
			// not recovered: Unmanaged memory load: [3CE3958]
			object obj19 = 0;
			object obj20 = default;
			OnQueryOwnershipCallback completionDelegate = new OnQueryOwnershipCallback(this, (IntPtr)obj20);
			// not recovered: Unmanaged memory load: [3CE3938]
			obj20 = 0;
			QueryOwnershipOptions options = default;
			eOSEcomInterface.QueryOwnership(ref options, null, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3970]
			object message2 = 0;
			Debug.LogWarning(message2);
			List<string> ownedDurableItemIds = _ownedDurableItemIds;
			int version = ownedDurableItemIds._version + 1;
			ownedDurableItemIds._size = 0;
			ownedDurableItemIds._version = version;
			if (ownedDurableItemIds._size >= 1)
			{
				Array.Clear(ownedDurableItemIds._items, 0, ownedDurableItemIds._size);
			}
			_ownershipDirty = true;
		}
	}

	[Token(Token = "0x6000213")]
	[Address(RVA = "0x1C1DEBC", Offset = "0x1C19EBC", Length = "0x2C8")]
	private void OnQueryOwnership(ref QueryOwnershipCallbackInfo info)
	{
		if (!info.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3990]
		object format = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		string message = string.Format((string)format, arg);
		Debug.Log(message);
		List<string> ownedDurableItemIds = _ownedDurableItemIds;
		if (_ownedDurableItemIds != null)
		{
			int size = ownedDurableItemIds._size;
			int version = ownedDurableItemIds._version + 1;
			ownedDurableItemIds._size = 0;
			ownedDurableItemIds._version = version;
			if (ownedDurableItemIds._size >= 1)
			{
				Array.Clear(ownedDurableItemIds._items, 0, ownedDurableItemIds._size);
				object obj2 = 0;
			}
			if (info.ResultCode__BackingField != Result.Success)
			{
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE39A8]
				object format2 = 0;
				object arg2 = default;
				string message2 = string.Format((string)format2, arg2);
				Debug.LogError(message2);
				return;
			}
			ItemOwnership[] array = info.ItemOwnership__BackingField;
			if (info.ItemOwnership__BackingField != null)
			{
				object obj3 = array.Length;
				if (array.Length != 0)
				{
					if (array.Length < 1)
					{
						goto IL_04c5;
					}
					// not recovered: Unmanaged memory load: [3CE3988]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [3CE3998]
					object format3 = 0;
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj5 = 0;
					object obj6 = info.ItemOwnership__BackingField + 40;
					object obj7 = 0;
					object obj10 = default;
					System.__Canon _Canon = default;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
						object obj8 = !flag;
						if (obj8 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v271 @ X27_v7-8]
						object obj9 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [v271 @ X27_v7-8]
						string message3 = string.Format((string)format3, 0, obj10);
						Debug.Log(message3);
						bool flag2 = (nint)obj6 != 1;
						size = (int)obj10;
						if (flag2)
						{
							goto IL_044d;
						}
						// not recovered: Unmanaged memory load: [v271 @ X27_v7-8]
						if ((nint)0 != 0)
						{
							nint num = (nint)obj9;
							List<System.__Canon> ownedDurableItemIds2 = (List<System.__Canon>)(object)_ownedDurableItemIds;
							// not recovered: Indirect call: [v319 @ X8_v21 (Il2CppClass<System.Object>)+160] (should have been resolved before IL gen)
							if (_ownedDurableItemIds != null)
							{
								System.__Canon[] items = ownedDurableItemIds2._items;
								version = (int)obj5;
								int version2 = ownedDurableItemIds2._version + 1;
								ownedDurableItemIds2._version = version2;
								if (ownedDurableItemIds2._items != null)
								{
									bool flag3 = ownedDurableItemIds2._size < items.Length;
									object obj11 = !flag3;
									if (obj11 == null)
									{
										int size2 = ownedDurableItemIds2._size + 1;
										ownedDurableItemIds2._size = size2;
										version = items.Length;
										bool flag4 = ownedDurableItemIds2._size < items.Length;
										object obj12 = !flag4;
										if (obj12 != null)
										{
											break;
										}
										object obj13 = ownedDurableItemIds2._items + ownedDurableItemIds2._size;
										object obj14 = obj13 + 32;
										obj14 = _Canon;
										// not recovered: Method not found @1833880
										size = (int)obj10;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v403 @ X9_v9 (System.Int32)+38]
										object obj15 = 0;
										// not recovered: Unmanaged memory load: [v452 @ X8_v23+58]
										size = 0;
										((List<System.__Canon>)(object)_ownedDurableItemIds).AddWithResize(_Canon);
									}
									goto IL_044d;
								}
							}
						}
						goto IL_04d5;
						IL_044d:
						obj3 = array.Length;
						obj7++;
						obj6 += 16;
						bool flag5 = (nint)obj7 < array.Length;
						object obj16 = obj6;
						object obj2 = 0;
						if (flag5)
						{
							continue;
						}
						goto IL_04c5;
					}
					goto IL_04e3;
				}
			}
			// not recovered: Unmanaged memory load: [3CE39A0]
			object message4 = 0;
			Debug.Log(message4);
			goto IL_04c5;
		}
		goto IL_04d5;
		IL_04c5:
		_ownershipDirty = true;
		return;
		IL_04d5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04e3;
		IL_04e3:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000214")]
	[Address(RVA = "0x1C1CEA8", Offset = "0x1C18EA8", Length = "0x14C")]
	public unsafe void QueryOffers()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v98 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		QueryOffersOptions options = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE38E0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE38D8]
		object obj6 = 0;
		EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
		OnQueryOffersCallback completionDelegate = new OnQueryOffersCallback(this, (IntPtr)obj6);
		eOSEcomInterface.QueryOffers(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000215")]
	[Address(RVA = "0x1C1E184", Offset = "0x1C1A184", Length = "0x6DC")]
	private unsafe void OnQueryOffers(ref QueryOffersCallbackInfo info)
	{
		// not recovered: Method not found @3AE3E90
		if (!info.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		List<CatalogOffer> catalogOffers = CatalogOffers;
		// not recovered: Unmanaged memory load: [v77 @ X8_v4 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+1C]
		object obj = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v4 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v77 @ X8_v4 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v77 @ X8_v4 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
			Array.Clear((Array)num, 0, 0);
			object obj2 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj3 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE39C8]
		object format = 0;
		object arg = default;
		string message = string.Format((string)format, arg);
		// not recovered: Unmanaged memory load: [3CD4D60]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v404 @ X8_v12+DC]
		object obj6 = 0;
		Debug.Log(message);
		if (info.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE39D0]
			object format2 = 0;
			object arg2 = default;
			string message2 = string.Format((string)format2, arg2);
			Debug.LogError(message2);
		}
		else
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v504 @ X0_v24+98]
			object obj9 = 0;
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
			// not recovered: Method not found @1833880
			GetOfferCountOptions options = default;
			uint offerCount = eOSEcomInterface.GetOfferCount(ref options);
			// not recovered: Unmanaged memory load: [3CDC968]
			object obj10 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE39C0]
			object format3 = 0;
			object arg3 = default;
			string message3 = string.Format((string)format3, arg3);
			Debug.Log(message3);
			if (offerCount != 0)
			{
				// not recovered: Unmanaged memory load: [3CE39D8]
				object obj11 = 0;
				CopyOfferByIndexOptions options2 = (CopyOfferByIndexOptions)0;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
				uint num2 = offerCount;
				object obj12 = null;
				GetOfferCountOptions getOfferCountOptions = (GetOfferCountOptions)0;
				object obj14 = default;
				object arg4 = default;
				object arg5 = default;
				string[] array = default;
				object obj17 = default;
				object obj20 = default;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum value = default;
				object arg8 = default;
				EOSStoreManager eOSStoreManager = default;
				object obj35 = default;
				EOSStoreManager eOSStoreManager2 = default;
				object obj46 = default;
				CatalogOffer? catalogOffer = default;
				uint num6 = default;
				object arg9 = default;
				object obj61 = default;
				bool flag12;
				do
				{
					// not recovered: Method not found @1833880
					object obj13 = (object)(&obj14);
					Result result = eOSEcomInterface.CopyOfferByIndex(ref options2, out var outOffer);
					Result result2;
					object obj2;
					if (result == Result.Success || result == Result.EcomCatalogOfferPriceInvalid || result == Result.EcomCatalogOfferStale)
					{
						// not recovered: Unmanaged memory load: [3CD4B68]
						object obj15 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Method not found @1833988
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE39F0]
						object format4 = 0;
						string text = string.Format((string)format4, arg4, arg5);
						if (array.Length != 0)
						{
							object obj16 = array + 32;
							obj16 = text;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE3A00]
							object format5 = 0;
							object arg6 = (((CatalogOffer)outOffer != (CatalogOffer)(object)0) ? obj17 : null);
							string text2 = string.Format((string)format5, arg6);
							// not recovered: Unmanaged memory load: [v648 @ X24_v11-8]
							object obj18 = 0 & 0xFFFFFFFEL;
							if (obj18 != null)
							{
								object obj19 = array + 40;
								obj19 = text2;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE3A08]
								object format6 = 0;
								object arg7 = (((CatalogOffer)outOffer != (CatalogOffer)(object)0) ? obj20 : null);
								string text3 = string.Format((string)format6, arg7);
								// not recovered: Unmanaged memory load: [v653 @ X24_v13-10]
								bool flag = (nint)0 < (nint)2;
								object obj21 = !flag;
								// not recovered: Unmanaged memory load: [v653 @ X24_v13-10]
								object obj22 = -2;
								bool flag2 = obj22 == null;
								object obj23 = ~obj21;
								object obj24 = obj23 | flag2;
								if (obj24 == null)
								{
									object obj25 = array + 48;
									obj25 = text3;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE39E8]
									object format7 = 0;
									uint num3;
									if ((CatalogOffer)outOffer != (CatalogOffer)(object)0)
									{
										Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2 = value;
										Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum3 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
										object obj26 = 0;
										num3 = 0u;
									}
									else
									{
										Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum3 = _Il2CppInt32Enum;
										object obj26 = 0;
										num3 = 0u;
									}
									// not recovered: Unmanaged memory load: [3CE39B8]
									obj6 = 0;
									// not recovered: Method not found @1833988
									string text4 = string.Format((string)format7, arg8);
									object obj27 = array.Length & 0xFFFFFFFCL;
									if (obj27 != null)
									{
										object obj28 = array + 56;
										obj28 = text4;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v655 @ X24_v16-20]
										bool flag3 = (nint)0 < (nint)4;
										object obj29 = !flag3;
										// not recovered: Unmanaged memory load: [v655 @ X24_v16-20]
										object obj30 = -4;
										bool flag4 = obj30 == null;
										object obj31 = ~obj29;
										object obj32 = obj31 | flag4;
										if (obj32 == null)
										{
											// not recovered: Unmanaged memory load: [3CE39F8]
											object obj33 = 0;
											object obj34 = array + 64;
											obj34 = obj33;
											// not recovered: Method not found @1833880
											// not recovered: Method not found @3AE3D60
											string currentPriceAsString = eOSStoreManager.GetCurrentPriceAsString((CatalogOffer?)(object)(&obj35));
											// not recovered: Unmanaged memory load: [v656 @ X24_v18-28]
											bool flag5 = (nint)0 < (nint)5;
											object obj36 = !flag5;
											// not recovered: Unmanaged memory load: [v656 @ X24_v18-28]
											object obj37 = -5;
											bool flag6 = obj37 == null;
											object obj38 = ~obj36;
											object obj39 = obj38 | flag6;
											if (obj39 == null)
											{
												object obj40 = array + 72;
												obj40 = currentPriceAsString;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v657 @ X24_v20-30]
												bool flag7 = (nint)0 < (nint)6;
												object obj41 = !flag7;
												// not recovered: Unmanaged memory load: [v657 @ X24_v20-30]
												object obj42 = -6;
												bool flag8 = obj42 == null;
												object obj43 = ~obj41;
												object obj44 = obj43 | flag8;
												if (obj44 == null)
												{
													object obj45 = array + 80;
													obj45 = obj11;
													// not recovered: Method not found @1833880
													// not recovered: Method not found @3AE3D60
													string originalPriceAsString = eOSStoreManager2.GetOriginalPriceAsString((CatalogOffer?)(object)(&obj46));
													// not recovered: Unmanaged memory load: [v218 @ X24_v22-38]
													object obj47 = 0 & 0xFFFFFFF8L;
													if (obj47 != null)
													{
														object obj48 = array + 88;
														obj48 = originalPriceAsString;
														// not recovered: Method not found @1833880
														string message4 = string.Concat(array);
														Debug.Log(message4);
														bool flag9 = (CatalogOffer)outOffer == (CatalogOffer)(object)0;
														result2 = result;
														num2 = num3;
														obj2 = 0;
														obj12 = 152;
														if (!flag9)
														{
															List<CatalogOffer> catalogOffers2 = CatalogOffers;
															CatalogOffer value2 = catalogOffer.Value;
															// not recovered: Method not found @3AE3D60
															// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+10]
															object obj49 = 0;
															// not recovered: Unmanaged memory load: [3CE39B0]
															object obj50 = 0;
															// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+1C]
															object obj51 = (nint)0 + (nint)1;
															object obj52 = obj50;
															// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
															obj6 = 0;
															// not recovered: Unmanaged memory load: [v331 @ X8_v55+18]
															format5 = 0;
															// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
															nint num4 = 0;
															// not recovered: Unmanaged memory load: [v331 @ X8_v55+18]
															bool flag10 = num4 < 0;
															object obj53 = !flag10;
															if (obj53 == null)
															{
																// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
																object obj54 = (nint)0 + (nint)1;
																// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
																nint num5 = 0;
																// not recovered: Unmanaged memory load: [v331 @ X8_v55+18]
																bool flag11 = num5 < 0;
																object obj55 = !flag11;
																if (obj55 != null)
																{
																	goto IL_09fa;
																}
																// not recovered: Unmanaged memory load: [v214 @ X23_v10 (System.Collections.Generic.List`1<Epic.OnlineServices.Ecom.CatalogOffer>)+18]
																object obj56 = (nint)0 * (nint)144;
																object obj57 = obj49 + obj56;
																object obj58 = obj57 + 32;
																// not recovered: Method not found @3AE3D60
																object obj59 = obj57 + 40;
																// not recovered: Method not found @1833880
																format5 = 144;
																result2 = result;
																num2 = num3;
																obj2 = 0;
																obj12 = 144;
															}
															else
															{
																// not recovered: Method not found @3AE3D60
																// not recovered: Unmanaged memory load: [v219 @ X24_v23+38]
																object obj60 = 0;
																// not recovered: Unmanaged memory load: [v773 @ X8_v56+58]
																obj12 = 0;
																catalogOffers2.AddWithResize((CatalogOffer)(&num6));
																result2 = result;
																num2 = num3;
																obj2 = 0;
															}
														}
														goto IL_099c;
													}
												}
											}
										}
									}
								}
							}
						}
						goto IL_09fa;
					}
					// not recovered: Method not found @1833988
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE39E0]
					object format8 = 0;
					string message5 = string.Format((string)format8, arg9, obj61);
					Debug.LogWarning(message5);
					result2 = result;
					num2 = (uint)(int)_Il2CppInt32Enum;
					obj2 = 0;
					obj12 = obj61;
					goto IL_099c;
					IL_099c:
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)((Nullable)_Il2CppInt32Enum + 1);
					flag12 = (object)offerCount != (object)_Il2CppInt32Enum;
					// not recovered: Unmanaged memory load: [v585 @ X8_v29+FF]
					options2 = (CopyOfferByIndexOptions)0;
					// not recovered: Unmanaged memory load: [v327 @ X8_v21+8]
					getOfferCountOptions = (GetOfferCountOptions)0;
					continue;
					IL_09fa:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				while (flag12);
			}
			CatalogOffersDirty = true;
		}
		BuildItemCachesFromOffers();
	}

	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1C1E9C0", Offset = "0x1C1A9C0", Length = "0x1C4")]
	public unsafe void CheckOutOverlay(int index)
	{
		if (CatalogOffers != null)
		{
			CatalogOffer catalogOffer = CatalogOffers[index];
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [3CE3A18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v168 @ X0_v16+98]
				object obj4 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj5 = default;
				if (obj5 != null)
				{
					object obj6 = obj5 + 32;
					object obj7 = default;
					obj6 = obj7;
					// not recovered: Method not found @1833880
					CheckoutOptions options = default;
					object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
					// not recovered: Method not found @1833880
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					if (instance2 != null)
					{
						// not recovered: Unmanaged memory load: [3CE3A28]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [3CE3A20]
						object obj10 = 0;
						EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
						OnCheckoutCallback completionDelegate = new OnCheckoutCallback(this, (IntPtr)obj10);
						if ((object)eOSEcomInterface != null)
						{
							eOSEcomInterface.Checkout(ref options, null, completionDelegate);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1C1EB84", Offset = "0x1C1AB84", Length = "0x190")]
	public void OnCheckout(ref CheckoutCallbackInfo checkoutCallbackInfo)
	{
		if (!checkoutCallbackInfo.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3A38]
		object format = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		string message = string.Format((string)format, arg);
		Debug.Log(message);
		bool flag = checkoutCallbackInfo.ResultCode__BackingField == Result.Success;
		object obj2 = !flag;
		if (obj2 != null)
		{
			return;
		}
		QueryEntitlements();
		List<string> durableItemIdsFromOffers = _durableItemIdsFromOffers;
		nint num = (nint)durableItemIdsFromOffers;
		// not recovered: Unmanaged memory load: [3CE3A30]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v173 @ X8_v9 (Il2CppClass<System.Collections.Generic.List`1<System.String>>)+126]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v173 @ X8_v9 (Il2CppClass<System.Collections.Generic.List`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_013e;
		}
		// not recovered: Unmanaged memory load: [v173 @ X8_v9 (Il2CppClass<System.Collections.Generic.List`1<System.String>>)+90]
		object obj5 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v216 @ X10_v8-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			obj4--;
			obj5 += 16;
			if ((nint)obj4 != 1)
			{
				continue;
			}
			goto IL_013e;
		}
		object obj6 = num + obj5;
		object obj7 = obj6 + 304;
		object obj8 = 0;
		goto IL_01f2;
		IL_013e:
		// not recovered: Method not found @186D9C8
		obj8 = 0;
		goto IL_01f2;
		IL_01f2:
		// not recovered: Indirect call: [v240 @ X0_v13] (should have been resolved before IL gen)
		object obj9 = default;
		if ((nint)obj9 >= 1)
		{
			System.__Canon[] catalogItemIds = ((IEnumerable<System.__Canon>)_durableItemIdsFromOffers).ToArray();
			QueryOwnership((string[])(object)catalogItemIds);
		}
	}

	[Token(Token = "0x6000218")]
	[Address(RVA = "0x1C1ED14", Offset = "0x1C1AD14", Length = "0x78")]
	public string GetCurrentPriceAsString(CatalogOffer catalogOffer)
	{
		// not recovered: Unmanaged memory load: [3CE1608]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CD9288]
		object obj = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		return string.Format((string)format, arg);
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1C1E860", Offset = "0x1C1A860", Length = "0xB0")]
	public string GetCurrentPriceAsString(CatalogOffer? catalogOffer)
	{
		// not recovered: Unmanaged memory load: [3CE1608]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE3A10]
		object obj = 0;
		if ((CatalogOffer)catalogOffer != (CatalogOffer)(object)0)
		{
			// not recovered: Unmanaged memory load: [catalogOffer @ X1 (System.Nullable`1<Epic.OnlineServices.Ecom.CatalogOffer>)+78]
			ulong? num = 0uL;
			ulong? num2 = (ulong?)(object)0;
			num = (ulong?)(object)0;
		}
		else
		{
			ulong? num2 = (ulong?)(object)0;
		}
		// not recovered: Method not found @1833988
		object arg = default;
		return string.Format((string)format, arg);
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1C1ED8C", Offset = "0x1C1AD8C", Length = "0x78")]
	public string GetOriginalPriceAsString(CatalogOffer catalogOffer)
	{
		// not recovered: Unmanaged memory load: [3CE1608]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CD9288]
		object obj = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		return string.Format((string)format, arg);
	}

	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1C1E910", Offset = "0x1C1A910", Length = "0xB0")]
	public string GetOriginalPriceAsString(CatalogOffer? catalogOffer)
	{
		// not recovered: Unmanaged memory load: [3CE1608]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CE3A10]
		object obj = 0;
		if ((CatalogOffer)catalogOffer != (CatalogOffer)(object)0)
		{
			// not recovered: Unmanaged memory load: [catalogOffer @ X1 (System.Nullable`1<Epic.OnlineServices.Ecom.CatalogOffer>)+70]
			ulong? num = 0uL;
			ulong? num2 = (ulong?)(object)0;
			num = (ulong?)(object)0;
		}
		else
		{
			ulong? num2 = (ulong?)(object)0;
		}
		// not recovered: Method not found @1833988
		object arg = default;
		return string.Format((string)format, arg);
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1C1EE04", Offset = "0x1C1AE04", Length = "0x380")]
	public unsafe void RedeemEntitlements(IEnumerable<string> entitlementIds)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v103 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v8+8]
		if (((EpicAccountId)0).IsValid())
		{
			object obj13 = default;
			System.__Canon[] array2;
			nint num;
			object obj15;
			if (entitlementIds != null)
			{
				// not recovered: Unmanaged memory load: [3CE3968]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v253 @ X0_v45+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v255 @ X8_v39+10]
				Func<System.__Canon, System.__Canon> selector = (Func<System.__Canon, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v255 @ X8_v39+10]
				bool flag = (nint)0 == 0;
				object obj7 = !flag;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [3CE3950]
					object obj8 = 0;
					object obj9 = default;
					Func<System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon>(obj6, (IntPtr)obj9);
					// not recovered: Unmanaged memory load: [3CE3A58]
					obj9 = 0;
					object obj10 = obj4;
					// not recovered: Unmanaged memory load: [v311 @ X8_v47+98]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v311 @ X8_v47+98]
					object obj12 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
					selector = func;
				}
				// not recovered: Unmanaged memory load: [3CE3940]
				obj13 = 0;
				IEnumerable<System.__Canon> source = ((IEnumerable<System.__Canon>)entitlementIds).Select(selector);
				System.__Canon[] array = source.ToArray();
				bool flag2 = array == null;
				object obj14 = !flag2;
				num = (nint)obj13;
				obj15 = 0;
				array2 = array;
				if (obj14 != null)
				{
					goto IL_0333;
				}
			}
			// not recovered: Unmanaged memory load: [3CE3A40]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v242 @ X20_v9+38]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v242 @ X20_v9+38]
			bool flag3 = (nint)0 == 0;
			object obj19 = !flag3;
			if (obj19 == null)
			{
				throw new ArgumentNullException();
			}
			object obj20 = obj18;
			// not recovered: Unmanaged memory load: [v292 @ X0_v39+98]
			object obj21 = 0;
			array2 = (System.__Canon[])obj21;
			num = (nint)obj13;
			obj15 = 0;
			goto IL_0333;
		}
		// not recovered: Unmanaged memory load: [3CE3A60]
		object message = 0;
		Debug.LogWarning(message);
		return;
		IL_0333:
		// not recovered: Method not found @1833880
		RedeemEntitlementsOptions redeemEntitlementsOptions = default;
		object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref redeemEntitlementsOptions, 8));
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj23 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE3A68]
		object format = 0;
		object arg = default;
		string message2 = string.Format((string)format, arg);
		Debug.Log(message2);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		EcomInterface eOSEcomInterface = instance2.GetEOSEcomInterface();
		// not recovered: Unmanaged memory load: [3CE3A50]
		object obj24 = 0;
		object obj25 = default;
		OnRedeemEntitlementsCallback completionDelegate = new OnRedeemEntitlementsCallback(this, (IntPtr)obj25);
		// not recovered: Unmanaged memory load: [3CE3A48]
		obj25 = 0;
		RedeemEntitlementsOptions options = default;
		eOSEcomInterface.RedeemEntitlements(ref options, null, completionDelegate);
	}
}
