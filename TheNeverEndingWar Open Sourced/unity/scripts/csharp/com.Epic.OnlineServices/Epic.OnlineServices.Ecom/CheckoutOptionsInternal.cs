using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A9")]
internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
{
	[Token(Token = "0x4000F87")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F88")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F89")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OverrideCatalogNamespace;

	[Token(Token = "0x4000F8A")]
	[FieldOffset(Offset = "0x18")]
	private uint m_EntryCount;

	[Token(Token = "0x4000F8B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Entries;

	[Token(Token = "0x4000F8C")]
	[FieldOffset(Offset = "0x28")]
	private CheckoutOrientation m_PreferredOrientation;

	[Token(Token = "0x600183B")]
	[Address(RVA = "0x1BA1288", Offset = "0x1B9D288", Length = "0xC4")]
	public void Set(ref CheckoutOptions other)
	{
	}

	[Token(Token = "0x600183C")]
	[Address(RVA = "0x1BA134C", Offset = "0x1B9D34C", Length = "0x70")]
	public void Dispose()
	{
	}
}
