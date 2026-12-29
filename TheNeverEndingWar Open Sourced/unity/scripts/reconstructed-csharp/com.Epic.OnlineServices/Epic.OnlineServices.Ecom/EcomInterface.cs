using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C7")]
public sealed class EcomInterface : Handle
{
	[Token(Token = "0x4000FE3")]
	public const int CATALOGITEMID_MAX_LENGTH = 32;

	[Token(Token = "0x4000FE4")]
	public const int CATALOGITEM_API_LATEST = 1;

	[Token(Token = "0x4000FE5")]
	public const int CATALOGITEM_ENTITLEMENTENDTIMESTAMP_UNDEFINED = -1;

	[Token(Token = "0x4000FE6")]
	public const int CATALOGOFFERID_MAX_LENGTH = 32;

	[Token(Token = "0x4000FE7")]
	public const int CATALOGOFFER_API_LATEST = 5;

	[Token(Token = "0x4000FE8")]
	public const int CATALOGOFFER_EFFECTIVEDATETIMESTAMP_UNDEFINED = -1;

	[Token(Token = "0x4000FE9")]
	public const int CATALOGOFFER_EXPIRATIONTIMESTAMP_UNDEFINED = -1;

	[Token(Token = "0x4000FEA")]
	public const int CATALOGOFFER_RELEASEDATETIMESTAMP_UNDEFINED = -1;

	[Token(Token = "0x4000FEB")]
	public const int CATALOGRELEASE_API_LATEST = 1;

	[Token(Token = "0x4000FEC")]
	public const int CHECKOUTENTRY_API_LATEST = 1;

	[Token(Token = "0x4000FED")]
	public const int CHECKOUT_API_LATEST = 2;

	[Token(Token = "0x4000FEE")]
	public const int CHECKOUT_MAX_ENTRIES = 10;

	[Token(Token = "0x4000FEF")]
	public const int COPYENTITLEMENTBYID_API_LATEST = 2;

	[Token(Token = "0x4000FF0")]
	public const int COPYENTITLEMENTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF1")]
	public const int COPYENTITLEMENTBYNAMEANDINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF2")]
	public const int COPYITEMBYID_API_LATEST = 1;

	[Token(Token = "0x4000FF3")]
	public const int COPYITEMIMAGEINFOBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF4")]
	public const int COPYITEMRELEASEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF5")]
	public const int COPYLASTREDEEMEDENTITLEMENTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF6")]
	public const int COPYLASTREDEEMENTITLEMENTSRESULTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FF7")]
	public const int COPYOFFERBYID_API_LATEST = 3;

	[Token(Token = "0x4000FF8")]
	public const int COPYOFFERBYINDEX_API_LATEST = 3;

	[Token(Token = "0x4000FF9")]
	public const int COPYOFFERIMAGEINFOBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FFA")]
	public const int COPYOFFERITEMBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FFB")]
	public const int COPYTRANSACTIONBYID_API_LATEST = 1;

	[Token(Token = "0x4000FFC")]
	public const int COPYTRANSACTIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000FFD")]
	public const int ENTITLEMENTID_MAX_LENGTH = 32;

	[Token(Token = "0x4000FFE")]
	public const int ENTITLEMENT_API_LATEST = 2;

	[Token(Token = "0x4000FFF")]
	public const int ENTITLEMENT_ENDTIMESTAMP_UNDEFINED = -1;

	[Token(Token = "0x4001000")]
	public const int GETENTITLEMENTSBYNAMECOUNT_API_LATEST = 1;

	[Token(Token = "0x4001001")]
	public const int GETENTITLEMENTSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001002")]
	public const int GETITEMIMAGEINFOCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001003")]
	public const int GETITEMRELEASECOUNT_API_LATEST = 1;

	[Token(Token = "0x4001004")]
	public const int GETLASTREDEEMEDENTITLEMENTSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001005")]
	public const int GETLASTREDEEMENTITLEMENTSRESULTCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001006")]
	public const int GETOFFERCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001007")]
	public const int GETOFFERIMAGEINFOCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001008")]
	public const int GETOFFERITEMCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001009")]
	public const int GETTRANSACTIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x400100A")]
	public const int ITEMOWNERSHIP_API_LATEST = 1;

	[Token(Token = "0x400100B")]
	public const int KEYIMAGEINFO_API_LATEST = 1;

	[Token(Token = "0x400100C")]
	public const int QUERYENTITLEMENTS_API_LATEST = 3;

	[Token(Token = "0x400100D")]
	public const int QUERYENTITLEMENTS_MAX_ENTITLEMENT_IDS = 256;

	[Token(Token = "0x400100E")]
	public const int QUERYENTITLEMENTTOKEN_API_LATEST = 1;

	[Token(Token = "0x400100F")]
	public const int QUERYENTITLEMENTTOKEN_MAX_ENTITLEMENT_IDS = 32;

	[Token(Token = "0x4001010")]
	public const int QUERYOFFERS_API_LATEST = 1;

	[Token(Token = "0x4001011")]
	public const int QUERYOWNERSHIPBYSANDBOXIDSOPTIONS_API_LATEST = 1;

	[Token(Token = "0x4001012")]
	public const int QUERYOWNERSHIPTOKEN_API_LATEST = 2;

	[Token(Token = "0x4001013")]
	public const int QUERYOWNERSHIPTOKEN_MAX_CATALOGITEM_IDS = 32;

	[Token(Token = "0x4001014")]
	public const int QUERYOWNERSHIP_API_LATEST = 2;

	[Token(Token = "0x4001015")]
	public const int QUERYOWNERSHIP_MAX_CATALOG_IDS = 400;

	[Token(Token = "0x4001016")]
	public const int QUERYOWNERSHIP_MAX_SANDBOX_IDS = 10;

	[Token(Token = "0x4001017")]
	public const int REDEEMENTITLEMENTS_API_LATEST = 2;

	[Token(Token = "0x4001018")]
	public const int REDEEMENTITLEMENTS_MAX_IDS = 32;

	[Token(Token = "0x4001019")]
	public const int TRANSACTIONID_MAXIMUM_LENGTH = 64;

	[Token(Token = "0x400101A")]
	public const int TRANSACTIONID_MAX_LENGTH = 64;

	[Token(Token = "0x400101B")]
	public const int TRANSACTION_COPYENTITLEMENTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x400101C")]
	public const int TRANSACTION_GETENTITLEMENTSCOUNT_API_LATEST = 1;

	[Token(Token = "0x600189D")]
	[Address(RVA = "0x1BA22F0", Offset = "0x1B9E2F0", Length = "0x8")]
	public EcomInterface()
	{
	}

	[Token(Token = "0x600189E")]
	[Address(RVA = "0x1BA22F8", Offset = "0x1B9E2F8", Length = "0x8")]
	public EcomInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600189F")]
	[Address(RVA = "0x1BA2300", Offset = "0x1B9E300", Length = "0x184")]
	public unsafe void Checkout(ref CheckoutOptions options, object clientData, OnCheckoutCallback completionDelegate)
	{
		OnCheckoutCallback onCheckoutCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onCheckoutCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			CheckoutOptionsInternal options2 = default;
			ref CheckoutOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(CheckoutOptions*)1;
			CheckoutOptionsInternal checkoutOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				checkoutOptionsInternal = (CheckoutOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onCheckoutCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(CheckoutOptions*)obj3;
				if (!flag3)
				{
					OnCheckoutCallbackInternal completionDelegate2 = OnCheckoutCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_Checkout(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			checkoutOptionsInternal = (CheckoutOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018A0")]
	[Address(RVA = "0x1BA2538", Offset = "0x1B9E538", Length = "0xE8")]
	public Result CopyEntitlementById(ref CopyEntitlementByIdOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyEntitlementById(base.InnerHandle__BackingField, ref options2, out var outEntitlement2);
			Helper.Dispose(ref options2);
			Helper.Get<EntitlementInternal, Entitlement>(outEntitlement2, out outEntitlement);
			if (outEntitlement2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_Entitlement_Release(outEntitlement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A1")]
	[Address(RVA = "0x1BA2620", Offset = "0x1B9E620", Length = "0xE8")]
	public Result CopyEntitlementByIndex(ref CopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyEntitlementByIndex(base.InnerHandle__BackingField, ref options2, out var outEntitlement2);
			Helper.Dispose(ref options2);
			Helper.Get<EntitlementInternal, Entitlement>(outEntitlement2, out outEntitlement);
			if (outEntitlement2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_Entitlement_Release(outEntitlement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A2")]
	[Address(RVA = "0x1BA2708", Offset = "0x1B9E708", Length = "0xE8")]
	public Result CopyEntitlementByNameAndIndex(ref CopyEntitlementByNameAndIndexOptions options, out Entitlement? outEntitlement)
	{
		CopyEntitlementByNameAndIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyEntitlementByNameAndIndex(base.InnerHandle__BackingField, ref options2, out var outEntitlement2);
			Helper.Dispose(ref options2);
			Helper.Get<EntitlementInternal, Entitlement>(outEntitlement2, out outEntitlement);
			if (outEntitlement2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_Entitlement_Release(outEntitlement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A3")]
	[Address(RVA = "0x1BA27F0", Offset = "0x1B9E7F0", Length = "0xE8")]
	public Result CopyItemById(ref CopyItemByIdOptions options, out CatalogItem? outItem)
	{
		CopyItemByIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyItemById(base.InnerHandle__BackingField, ref options2, out var outItem2);
			Helper.Dispose(ref options2);
			Helper.Get<CatalogItemInternal, CatalogItem>(outItem2, out outItem);
			if (outItem2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_CatalogItem_Release(outItem2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A4")]
	[Address(RVA = "0x1BA28D8", Offset = "0x1B9E8D8", Length = "0xE8")]
	public Result CopyItemImageInfoByIndex(ref CopyItemImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		CopyItemImageInfoByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyItemImageInfoByIndex(base.InnerHandle__BackingField, ref options2, out var outImageInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<KeyImageInfoInternal, KeyImageInfo>(outImageInfo2, out outImageInfo);
			if (outImageInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_KeyImageInfo_Release(outImageInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A5")]
	[Address(RVA = "0x1BA29C0", Offset = "0x1B9E9C0", Length = "0xE8")]
	public Result CopyItemReleaseByIndex(ref CopyItemReleaseByIndexOptions options, out CatalogRelease? outRelease)
	{
		CopyItemReleaseByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyItemReleaseByIndex(base.InnerHandle__BackingField, ref options2, out var outRelease2);
			Helper.Dispose(ref options2);
			Helper.Get<CatalogReleaseInternal, CatalogRelease>(outRelease2, out outRelease);
			if (outRelease2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_CatalogRelease_Release(outRelease2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A6")]
	[Address(RVA = "0x1BA2AA8", Offset = "0x1B9EAA8", Length = "0xE8")]
	public Result CopyLastRedeemEntitlementsResultByIndex(ref CopyLastRedeemEntitlementsResultByIndexOptions options, out Utf8String outEntitlementId)
	{
		CopyLastRedeemEntitlementsResultByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(33);
		if ((object)this != null)
		{
			int inOutEntitlementIdLength = default;
			Result result = Bindings.EOS_Ecom_CopyLastRedeemEntitlementsResultByIndex(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutEntitlementIdLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outEntitlementId);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A7")]
	[Address(RVA = "0x1BA2B90", Offset = "0x1B9EB90", Length = "0xE8")]
	public Result CopyLastRedeemedEntitlementByIndex(ref CopyLastRedeemedEntitlementByIndexOptions options, out Utf8String outRedeemedEntitlementId)
	{
		CopyLastRedeemedEntitlementByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(33);
		if ((object)this != null)
		{
			int inOutRedeemedEntitlementIdLength = default;
			Result result = Bindings.EOS_Ecom_CopyLastRedeemedEntitlementByIndex(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutRedeemedEntitlementIdLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outRedeemedEntitlementId);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A8")]
	[Address(RVA = "0x1BA2C78", Offset = "0x1B9EC78", Length = "0xE8")]
	public Result CopyOfferById(ref CopyOfferByIdOptions options, out CatalogOffer? outOffer)
	{
		CopyOfferByIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyOfferById(base.InnerHandle__BackingField, ref options2, out var outOffer2);
			Helper.Dispose(ref options2);
			Helper.Get<CatalogOfferInternal, CatalogOffer>(outOffer2, out outOffer);
			if (outOffer2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_CatalogOffer_Release(outOffer2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018A9")]
	[Address(RVA = "0x1BA2D60", Offset = "0x1B9ED60", Length = "0xE8")]
	public Result CopyOfferByIndex(ref CopyOfferByIndexOptions options, out CatalogOffer? outOffer)
	{
		CopyOfferByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyOfferByIndex(base.InnerHandle__BackingField, ref options2, out var outOffer2);
			Helper.Dispose(ref options2);
			Helper.Get<CatalogOfferInternal, CatalogOffer>(outOffer2, out outOffer);
			if (outOffer2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_CatalogOffer_Release(outOffer2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018AA")]
	[Address(RVA = "0x1BA2E48", Offset = "0x1B9EE48", Length = "0xE8")]
	public Result CopyOfferImageInfoByIndex(ref CopyOfferImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		CopyOfferImageInfoByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyOfferImageInfoByIndex(base.InnerHandle__BackingField, ref options2, out var outImageInfo2);
			Helper.Dispose(ref options2);
			Helper.Get<KeyImageInfoInternal, KeyImageInfo>(outImageInfo2, out outImageInfo);
			if (outImageInfo2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_KeyImageInfo_Release(outImageInfo2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018AB")]
	[Address(RVA = "0x1BA2F30", Offset = "0x1B9EF30", Length = "0xE8")]
	public Result CopyOfferItemByIndex(ref CopyOfferItemByIndexOptions options, out CatalogItem? outItem)
	{
		CopyOfferItemByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Ecom_CopyOfferItemByIndex(base.InnerHandle__BackingField, ref options2, out var outItem2);
			Helper.Dispose(ref options2);
			Helper.Get<CatalogItemInternal, CatalogItem>(outItem2, out outItem);
			if (outItem2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_CatalogItem_Release(outItem2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018AC")]
	[Address(RVA = "0x1BA3018", Offset = "0x1B9F018", Length = "0xD8")]
	public Result CopyTransactionById(ref CopyTransactionByIdOptions options, out Transaction outTransaction)
	{
		CopyTransactionByIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDF390]
			object obj = 0;
			Result result = Bindings.EOS_Ecom_CopyTransactionById(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018AD")]
	[Address(RVA = "0x1BA30F0", Offset = "0x1B9F0F0", Length = "0xD8")]
	public Result CopyTransactionByIndex(ref CopyTransactionByIndexOptions options, out Transaction outTransaction)
	{
		CopyTransactionByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDF390]
			object obj = 0;
			Result result = Bindings.EOS_Ecom_CopyTransactionByIndex(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60018AE")]
	[Address(RVA = "0x1BA31C8", Offset = "0x1B9F1C8", Length = "0xA0")]
	public uint GetEntitlementsByNameCount(ref GetEntitlementsByNameCountOptions options)
	{
		GetEntitlementsByNameCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetEntitlementsByNameCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018AF")]
	[Address(RVA = "0x1BA32F4", Offset = "0x1B9F2F4", Length = "0x9C")]
	public uint GetEntitlementsCount(ref GetEntitlementsCountOptions options)
	{
		GetEntitlementsCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetEntitlementsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B0")]
	[Address(RVA = "0x1BA340C", Offset = "0x1B9F40C", Length = "0xA0")]
	public uint GetItemImageInfoCount(ref GetItemImageInfoCountOptions options)
	{
		GetItemImageInfoCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetItemImageInfoCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B1")]
	[Address(RVA = "0x1BA3538", Offset = "0x1B9F538", Length = "0xA0")]
	public uint GetItemReleaseCount(ref GetItemReleaseCountOptions options)
	{
		GetItemReleaseCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetItemReleaseCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B2")]
	[Address(RVA = "0x1BA3664", Offset = "0x1B9F664", Length = "0xA0")]
	public uint GetLastRedeemEntitlementsResultCount(ref GetLastRedeemEntitlementsResultCountOptions options)
	{
		GetLastRedeemEntitlementsResultCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetLastRedeemEntitlementsResultCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B3")]
	[Address(RVA = "0x1BA378C", Offset = "0x1B9F78C", Length = "0x9C")]
	public uint GetLastRedeemedEntitlementsCount(ref GetLastRedeemedEntitlementsCountOptions options)
	{
		GetLastRedeemedEntitlementsCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetLastRedeemedEntitlementsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B4")]
	[Address(RVA = "0x1BA38A4", Offset = "0x1B9F8A4", Length = "0x9C")]
	public uint GetOfferCount(ref GetOfferCountOptions options)
	{
		GetOfferCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetOfferCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B5")]
	[Address(RVA = "0x1BA39BC", Offset = "0x1B9F9BC", Length = "0xA0")]
	public uint GetOfferImageInfoCount(ref GetOfferImageInfoCountOptions options)
	{
		GetOfferImageInfoCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetOfferImageInfoCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B6")]
	[Address(RVA = "0x1BA3AE8", Offset = "0x1B9FAE8", Length = "0xA0")]
	public uint GetOfferItemCount(ref GetOfferItemCountOptions options)
	{
		GetOfferItemCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetOfferItemCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B7")]
	[Address(RVA = "0x1BA3C14", Offset = "0x1B9FC14", Length = "0x9C")]
	public uint GetTransactionCount(ref GetTransactionCountOptions options)
	{
		GetTransactionCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Ecom_GetTransactionCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60018B8")]
	[Address(RVA = "0x1BA3D2C", Offset = "0x1B9FD2C", Length = "0x180")]
	public unsafe void QueryEntitlementToken(ref QueryEntitlementTokenOptions options, object clientData, OnQueryEntitlementTokenCallback completionDelegate)
	{
		OnQueryEntitlementTokenCallback onQueryEntitlementTokenCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryEntitlementTokenCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryEntitlementTokenOptionsInternal options2 = default;
			ref QueryEntitlementTokenOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryEntitlementTokenOptions*)1;
			QueryEntitlementTokenOptionsInternal queryEntitlementTokenOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryEntitlementTokenOptionsInternal = (QueryEntitlementTokenOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryEntitlementTokenCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryEntitlementTokenOptions*)obj3;
				if (!flag3)
				{
					OnQueryEntitlementTokenCallbackInternal completionDelegate2 = OnQueryEntitlementTokenCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryEntitlementToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryEntitlementTokenOptionsInternal = (QueryEntitlementTokenOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018B9")]
	[Address(RVA = "0x1BA3FF4", Offset = "0x1B9FFF4", Length = "0x184")]
	public unsafe void QueryEntitlements(ref QueryEntitlementsOptions options, object clientData, OnQueryEntitlementsCallback completionDelegate)
	{
		OnQueryEntitlementsCallback onQueryEntitlementsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryEntitlementsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryEntitlementsOptionsInternal options2 = default;
			ref QueryEntitlementsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryEntitlementsOptions*)1;
			QueryEntitlementsOptionsInternal queryEntitlementsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryEntitlementsOptionsInternal = (QueryEntitlementsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryEntitlementsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryEntitlementsOptions*)obj3;
				if (!flag3)
				{
					OnQueryEntitlementsCallbackInternal completionDelegate2 = OnQueryEntitlementsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryEntitlements(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryEntitlementsOptionsInternal = (QueryEntitlementsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018BA")]
	[Address(RVA = "0x1BA42E0", Offset = "0x1BA02E0", Length = "0x184")]
	public unsafe void QueryOffers(ref QueryOffersOptions options, object clientData, OnQueryOffersCallback completionDelegate)
	{
		OnQueryOffersCallback onQueryOffersCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryOffersCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryOffersOptionsInternal options2 = default;
			ref QueryOffersOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryOffersOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryOffersCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryOffersOptions*)obj3;
				if (!flag2)
				{
					OnQueryOffersCallbackInternal completionDelegate2 = OnQueryOffersCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryOffers(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018BB")]
	[Address(RVA = "0x1BA45A4", Offset = "0x1BA05A4", Length = "0x184")]
	public unsafe void QueryOwnership(ref QueryOwnershipOptions options, object clientData, OnQueryOwnershipCallback completionDelegate)
	{
		OnQueryOwnershipCallback onQueryOwnershipCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryOwnershipCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryOwnershipOptionsInternal options2 = default;
			ref QueryOwnershipOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryOwnershipOptions*)1;
			QueryOwnershipOptionsInternal queryOwnershipOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryOwnershipOptionsInternal = (QueryOwnershipOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryOwnershipCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryOwnershipOptions*)obj3;
				if (!flag3)
				{
					OnQueryOwnershipCallbackInternal completionDelegate2 = OnQueryOwnershipCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryOwnership(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryOwnershipOptionsInternal = (QueryOwnershipOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018BC")]
	[Address(RVA = "0x1BA4880", Offset = "0x1BA0880", Length = "0x180")]
	public unsafe void QueryOwnershipBySandboxIds(ref QueryOwnershipBySandboxIdsOptions options, object clientData, OnQueryOwnershipBySandboxIdsCallback completionDelegate)
	{
		OnQueryOwnershipBySandboxIdsCallback onQueryOwnershipBySandboxIdsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryOwnershipBySandboxIdsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryOwnershipBySandboxIdsOptionsInternal options2 = default;
			ref QueryOwnershipBySandboxIdsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryOwnershipBySandboxIdsOptions*)1;
			QueryOwnershipBySandboxIdsOptionsInternal queryOwnershipBySandboxIdsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryOwnershipBySandboxIdsOptionsInternal = (QueryOwnershipBySandboxIdsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryOwnershipBySandboxIdsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryOwnershipBySandboxIdsOptions*)obj3;
				if (!flag3)
				{
					OnQueryOwnershipBySandboxIdsCallbackInternal completionDelegate2 = OnQueryOwnershipBySandboxIdsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryOwnershipBySandboxIds(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryOwnershipBySandboxIdsOptionsInternal = (QueryOwnershipBySandboxIdsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018BD")]
	[Address(RVA = "0x1BA4B48", Offset = "0x1BA0B48", Length = "0x184")]
	public unsafe void QueryOwnershipToken(ref QueryOwnershipTokenOptions options, object clientData, OnQueryOwnershipTokenCallback completionDelegate)
	{
		OnQueryOwnershipTokenCallback onQueryOwnershipTokenCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryOwnershipTokenCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryOwnershipTokenOptionsInternal options2 = default;
			ref QueryOwnershipTokenOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryOwnershipTokenOptions*)1;
			QueryOwnershipTokenOptionsInternal queryOwnershipTokenOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryOwnershipTokenOptionsInternal = (QueryOwnershipTokenOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryOwnershipTokenCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryOwnershipTokenOptions*)obj3;
				if (!flag3)
				{
					OnQueryOwnershipTokenCallbackInternal completionDelegate2 = OnQueryOwnershipTokenCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_QueryOwnershipToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryOwnershipTokenOptionsInternal = (QueryOwnershipTokenOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60018BE")]
	[Address(RVA = "0x1BA4E24", Offset = "0x1BA0E24", Length = "0x180")]
	public unsafe void RedeemEntitlements(ref RedeemEntitlementsOptions options, object clientData, OnRedeemEntitlementsCallback completionDelegate)
	{
		OnRedeemEntitlementsCallback onRedeemEntitlementsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRedeemEntitlementsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RedeemEntitlementsOptionsInternal options2 = default;
			ref RedeemEntitlementsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RedeemEntitlementsOptions*)1;
			RedeemEntitlementsOptionsInternal redeemEntitlementsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				redeemEntitlementsOptionsInternal = (RedeemEntitlementsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onRedeemEntitlementsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(RedeemEntitlementsOptions*)obj3;
				if (!flag3)
				{
					OnRedeemEntitlementsCallbackInternal completionDelegate2 = OnRedeemEntitlementsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Ecom_RedeemEntitlements(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			redeemEntitlementsOptionsInternal = (RedeemEntitlementsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
