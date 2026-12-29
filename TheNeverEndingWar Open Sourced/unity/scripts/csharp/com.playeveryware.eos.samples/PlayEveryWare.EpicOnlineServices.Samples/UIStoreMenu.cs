using Cpp2ILInjected;
using UnityEngine;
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
	}

	[Token(Token = "0x6000550")]
	[Address(RVA = "0x1C53304", Offset = "0x1C4F304", Length = "0x88")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000551")]
	[Address(RVA = "0x1C5338C", Offset = "0x1C4F38C", Length = "0x4F0")]
	protected override void Update()
	{
	}

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x1C5387C", Offset = "0x1C4F87C", Length = "0x188")]
	public void OnQueryOffersClick()
	{
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1C53A04", Offset = "0x1C4FA04", Length = "0x84")]
	public void OnQueryEntitlementsClick()
	{
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x1C53A88", Offset = "0x1C4FA88", Length = "0x198")]
	public void OnQueryOwnershipClick()
	{
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x1C53C20", Offset = "0x1C4FC20", Length = "0x18")]
	public void CheckOutButton(int index)
	{
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1C53C38", Offset = "0x1C4FC38", Length = "0x498")]
	public void QueryOwnershipFromOfferIndex(int offerIndex)
	{
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x1C540D0", Offset = "0x1C500D0", Length = "0x164")]
	public void QueryEntitlementsFromOfferIndex(int offerIndex)
	{
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1C54234", Offset = "0x1C50234", Length = "0x248")]
	public void OnRedeemAllPendingClick()
	{
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1C5447C", Offset = "0x1C5047C", Length = "0x10")]
	public UIStoreMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
