using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x600189F")]
	[Address(RVA = "0x1BA2300", Offset = "0x1B9E300", Length = "0x184")]
	public void Checkout(ref CheckoutOptions options, object clientData, OnCheckoutCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018A0")]
	[Address(RVA = "0x1BA2538", Offset = "0x1B9E538", Length = "0xE8")]
	public Result CopyEntitlementById(ref CopyEntitlementByIdOptions options, out Entitlement? outEntitlement)
	{
		outEntitlement = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A1")]
	[Address(RVA = "0x1BA2620", Offset = "0x1B9E620", Length = "0xE8")]
	public Result CopyEntitlementByIndex(ref CopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		outEntitlement = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A2")]
	[Address(RVA = "0x1BA2708", Offset = "0x1B9E708", Length = "0xE8")]
	public Result CopyEntitlementByNameAndIndex(ref CopyEntitlementByNameAndIndexOptions options, out Entitlement? outEntitlement)
	{
		outEntitlement = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A3")]
	[Address(RVA = "0x1BA27F0", Offset = "0x1B9E7F0", Length = "0xE8")]
	public Result CopyItemById(ref CopyItemByIdOptions options, out CatalogItem? outItem)
	{
		outItem = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A4")]
	[Address(RVA = "0x1BA28D8", Offset = "0x1B9E8D8", Length = "0xE8")]
	public Result CopyItemImageInfoByIndex(ref CopyItemImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		outImageInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A5")]
	[Address(RVA = "0x1BA29C0", Offset = "0x1B9E9C0", Length = "0xE8")]
	public Result CopyItemReleaseByIndex(ref CopyItemReleaseByIndexOptions options, out CatalogRelease? outRelease)
	{
		outRelease = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A6")]
	[Address(RVA = "0x1BA2AA8", Offset = "0x1B9EAA8", Length = "0xE8")]
	public Result CopyLastRedeemEntitlementsResultByIndex(ref CopyLastRedeemEntitlementsResultByIndexOptions options, out Utf8String outEntitlementId)
	{
		outEntitlementId = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A7")]
	[Address(RVA = "0x1BA2B90", Offset = "0x1B9EB90", Length = "0xE8")]
	public Result CopyLastRedeemedEntitlementByIndex(ref CopyLastRedeemedEntitlementByIndexOptions options, out Utf8String outRedeemedEntitlementId)
	{
		outRedeemedEntitlementId = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A8")]
	[Address(RVA = "0x1BA2C78", Offset = "0x1B9EC78", Length = "0xE8")]
	public Result CopyOfferById(ref CopyOfferByIdOptions options, out CatalogOffer? outOffer)
	{
		outOffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60018A9")]
	[Address(RVA = "0x1BA2D60", Offset = "0x1B9ED60", Length = "0xE8")]
	public Result CopyOfferByIndex(ref CopyOfferByIndexOptions options, out CatalogOffer? outOffer)
	{
		outOffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60018AA")]
	[Address(RVA = "0x1BA2E48", Offset = "0x1B9EE48", Length = "0xE8")]
	public Result CopyOfferImageInfoByIndex(ref CopyOfferImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
	{
		outImageInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x60018AB")]
	[Address(RVA = "0x1BA2F30", Offset = "0x1B9EF30", Length = "0xE8")]
	public Result CopyOfferItemByIndex(ref CopyOfferItemByIndexOptions options, out CatalogItem? outItem)
	{
		outItem = null;
		return Result.Success;
	}

	[Token(Token = "0x60018AC")]
	[Address(RVA = "0x1BA3018", Offset = "0x1B9F018", Length = "0xD8")]
	public Result CopyTransactionById(ref CopyTransactionByIdOptions options, out Transaction outTransaction)
	{
		outTransaction = null;
		return Result.Success;
	}

	[Token(Token = "0x60018AD")]
	[Address(RVA = "0x1BA30F0", Offset = "0x1B9F0F0", Length = "0xD8")]
	public Result CopyTransactionByIndex(ref CopyTransactionByIndexOptions options, out Transaction outTransaction)
	{
		outTransaction = null;
		return Result.Success;
	}

	[Token(Token = "0x60018AE")]
	[Address(RVA = "0x1BA31C8", Offset = "0x1B9F1C8", Length = "0xA0")]
	public uint GetEntitlementsByNameCount(ref GetEntitlementsByNameCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018AF")]
	[Address(RVA = "0x1BA32F4", Offset = "0x1B9F2F4", Length = "0x9C")]
	public uint GetEntitlementsCount(ref GetEntitlementsCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B0")]
	[Address(RVA = "0x1BA340C", Offset = "0x1B9F40C", Length = "0xA0")]
	public uint GetItemImageInfoCount(ref GetItemImageInfoCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B1")]
	[Address(RVA = "0x1BA3538", Offset = "0x1B9F538", Length = "0xA0")]
	public uint GetItemReleaseCount(ref GetItemReleaseCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B2")]
	[Address(RVA = "0x1BA3664", Offset = "0x1B9F664", Length = "0xA0")]
	public uint GetLastRedeemEntitlementsResultCount(ref GetLastRedeemEntitlementsResultCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B3")]
	[Address(RVA = "0x1BA378C", Offset = "0x1B9F78C", Length = "0x9C")]
	public uint GetLastRedeemedEntitlementsCount(ref GetLastRedeemedEntitlementsCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B4")]
	[Address(RVA = "0x1BA38A4", Offset = "0x1B9F8A4", Length = "0x9C")]
	public uint GetOfferCount(ref GetOfferCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B5")]
	[Address(RVA = "0x1BA39BC", Offset = "0x1B9F9BC", Length = "0xA0")]
	public uint GetOfferImageInfoCount(ref GetOfferImageInfoCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B6")]
	[Address(RVA = "0x1BA3AE8", Offset = "0x1B9FAE8", Length = "0xA0")]
	public uint GetOfferItemCount(ref GetOfferItemCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B7")]
	[Address(RVA = "0x1BA3C14", Offset = "0x1B9FC14", Length = "0x9C")]
	public uint GetTransactionCount(ref GetTransactionCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60018B8")]
	[Address(RVA = "0x1BA3D2C", Offset = "0x1B9FD2C", Length = "0x180")]
	public void QueryEntitlementToken(ref QueryEntitlementTokenOptions options, object clientData, OnQueryEntitlementTokenCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018B9")]
	[Address(RVA = "0x1BA3FF4", Offset = "0x1B9FFF4", Length = "0x184")]
	public void QueryEntitlements(ref QueryEntitlementsOptions options, object clientData, OnQueryEntitlementsCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018BA")]
	[Address(RVA = "0x1BA42E0", Offset = "0x1BA02E0", Length = "0x184")]
	public void QueryOffers(ref QueryOffersOptions options, object clientData, OnQueryOffersCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018BB")]
	[Address(RVA = "0x1BA45A4", Offset = "0x1BA05A4", Length = "0x184")]
	public void QueryOwnership(ref QueryOwnershipOptions options, object clientData, OnQueryOwnershipCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018BC")]
	[Address(RVA = "0x1BA4880", Offset = "0x1BA0880", Length = "0x180")]
	public void QueryOwnershipBySandboxIds(ref QueryOwnershipBySandboxIdsOptions options, object clientData, OnQueryOwnershipBySandboxIdsCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018BD")]
	[Address(RVA = "0x1BA4B48", Offset = "0x1BA0B48", Length = "0x184")]
	public void QueryOwnershipToken(ref QueryOwnershipTokenOptions options, object clientData, OnQueryOwnershipTokenCallback completionDelegate)
	{
	}

	[Token(Token = "0x60018BE")]
	[Address(RVA = "0x1BA4E24", Offset = "0x1BA0E24", Length = "0x180")]
	public void RedeemEntitlements(ref RedeemEntitlementsOptions options, object clientData, OnRedeemEntitlementsCallback completionDelegate)
	{
	}
}
