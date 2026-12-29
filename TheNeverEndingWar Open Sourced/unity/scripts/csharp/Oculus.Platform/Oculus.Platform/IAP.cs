using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000AF")]
public static class IAP
{
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x2F791C8", Offset = "0x2F751C8", Length = "0x24C")]
	public static Request ConsumePurchase(string sku)
	{
		return null;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x2F79414", Offset = "0x2F75414", Length = "0x260")]
	public static Request<ProductList> GetProductsBySKU(string[] skus)
	{
		return null;
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x2F79674", Offset = "0x2F75674", Length = "0x21C")]
	public static Request<PurchaseList> GetViewerPurchases()
	{
		return null;
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x2F79890", Offset = "0x2F75890", Length = "0x21C")]
	public static Request<PurchaseList> GetViewerPurchasesDurableCache()
	{
		return null;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x2F79AAC", Offset = "0x2F75AAC", Length = "0x260")]
	public static Request<Purchase> LaunchCheckoutFlow(string sku)
	{
		return null;
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x2F79D0C", Offset = "0x2F75D0C", Length = "0x224")]
	public static Request<BillingPlanList> GetNextBillingPlanListPage(BillingPlanList list)
	{
		return null;
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x2F79F30", Offset = "0x2F75F30", Length = "0x224")]
	public static Request<ProductList> GetNextProductListPage(ProductList list)
	{
		return null;
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x2F7A154", Offset = "0x2F76154", Length = "0x224")]
	public static Request<PurchaseList> GetNextPurchaseListPage(PurchaseList list)
	{
		return null;
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x2F7A378", Offset = "0x2F76378", Length = "0x224")]
	public static Request<TrialOfferList> GetNextTrialOfferListPage(TrialOfferList list)
	{
		return null;
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x2F7A59C", Offset = "0x2F7659C", Length = "0x224")]
	public static Request<BillingPlanList> GetPreviousBillingPlanListPage(BillingPlanList list)
	{
		return null;
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x2F7A7C0", Offset = "0x2F767C0", Length = "0x224")]
	public static Request<ProductList> GetPreviousProductListPage(ProductList list)
	{
		return null;
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x2F7A9E4", Offset = "0x2F769E4", Length = "0x224")]
	public static Request<PurchaseList> GetPreviousPurchaseListPage(PurchaseList list)
	{
		return null;
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x2F7AC08", Offset = "0x2F76C08", Length = "0x224")]
	public static Request<TrialOfferList> GetPreviousTrialOfferListPage(TrialOfferList list)
	{
		return null;
	}
}
