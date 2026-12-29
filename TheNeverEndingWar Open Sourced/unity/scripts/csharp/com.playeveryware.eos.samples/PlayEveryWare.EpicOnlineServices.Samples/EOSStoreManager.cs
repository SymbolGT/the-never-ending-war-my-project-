using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Ecom;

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
			return null;
		}
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x1C1CD48", Offset = "0x1C18D48", Length = "0x15C")]
	public EOSStoreManager()
	{
	}

	[Token(Token = "0x6000208")]
	[Address(RVA = "0x1C1CEA4", Offset = "0x1C18EA4", Length = "0x4")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x6000209")]
	[Address(RVA = "0x1C1CFF4", Offset = "0x1C18FF4", Length = "0x4")]
	public void OnAuthLogin(LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600020A")]
	[Address(RVA = "0x1C1CFF8", Offset = "0x1C18FF8", Length = "0x4")]
	public void OnAuthLogout(LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600020B")]
	[Address(RVA = "0x1C1CFFC", Offset = "0x1C18FFC", Length = "0xB0")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x600020C")]
	[Address(RVA = "0x1C1D0AC", Offset = "0x1C190AC", Length = "0x28")]
	public bool GetCatalogOffers(out List<CatalogOffer> CatalogOffers)
	{
		CatalogOffers = null;
		return false;
	}

	[Token(Token = "0x600020D")]
	[Address(RVA = "0x1C1D0D4", Offset = "0x1C190D4", Length = "0x28")]
	public bool GetEntitlements(out List<Entitlement> entitlements)
	{
		entitlements = null;
		return false;
	}

	[Token(Token = "0x600020E")]
	[Address(RVA = "0x1C1D0FC", Offset = "0x1C190FC", Length = "0x28")]
	public bool GetOwnedDurables(out List<string> ownedItemIds)
	{
		ownedItemIds = null;
		return false;
	}

	[Token(Token = "0x600020F")]
	[Address(RVA = "0x1C1D124", Offset = "0x1C19124", Length = "0x2EC")]
	private void BuildItemCachesFromOffers()
	{
	}

	[Token(Token = "0x6000210")]
	[Address(RVA = "0x1C1D410", Offset = "0x1C19410", Length = "0x224")]
	public void QueryEntitlements(bool includeRedeemed = true)
	{
	}

	[Token(Token = "0x6000211")]
	[Address(RVA = "0x1C1D634", Offset = "0x1C19634", Length = "0x4F0")]
	private void OnQueryEntitlements(ref QueryEntitlementsCallbackInfo info)
	{
	}

	[Token(Token = "0x6000212")]
	[Address(RVA = "0x1C1DB24", Offset = "0x1C19B24", Length = "0x398")]
	public void QueryOwnership(string[] catalogItemIds)
	{
	}

	[Token(Token = "0x6000213")]
	[Address(RVA = "0x1C1DEBC", Offset = "0x1C19EBC", Length = "0x2C8")]
	private void OnQueryOwnership(ref QueryOwnershipCallbackInfo info)
	{
	}

	[Token(Token = "0x6000214")]
	[Address(RVA = "0x1C1CEA8", Offset = "0x1C18EA8", Length = "0x14C")]
	public void QueryOffers()
	{
	}

	[Token(Token = "0x6000215")]
	[Address(RVA = "0x1C1E184", Offset = "0x1C1A184", Length = "0x6DC")]
	private void OnQueryOffers(ref QueryOffersCallbackInfo info)
	{
	}

	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1C1E9C0", Offset = "0x1C1A9C0", Length = "0x1C4")]
	public void CheckOutOverlay(int index)
	{
	}

	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1C1EB84", Offset = "0x1C1AB84", Length = "0x190")]
	public void OnCheckout(ref CheckoutCallbackInfo checkoutCallbackInfo)
	{
	}

	[Token(Token = "0x6000218")]
	[Address(RVA = "0x1C1ED14", Offset = "0x1C1AD14", Length = "0x78")]
	public string GetCurrentPriceAsString(CatalogOffer catalogOffer)
	{
		return null;
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1C1E860", Offset = "0x1C1A860", Length = "0xB0")]
	public string GetCurrentPriceAsString(CatalogOffer? catalogOffer)
	{
		return null;
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1C1ED8C", Offset = "0x1C1AD8C", Length = "0x78")]
	public string GetOriginalPriceAsString(CatalogOffer catalogOffer)
	{
		return null;
	}

	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1C1E910", Offset = "0x1C1A910", Length = "0xB0")]
	public string GetOriginalPriceAsString(CatalogOffer? catalogOffer)
	{
		return null;
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1C1EE04", Offset = "0x1C1AE04", Length = "0x380")]
	public void RedeemEntitlements(IEnumerable<string> entitlementIds)
	{
	}
}
