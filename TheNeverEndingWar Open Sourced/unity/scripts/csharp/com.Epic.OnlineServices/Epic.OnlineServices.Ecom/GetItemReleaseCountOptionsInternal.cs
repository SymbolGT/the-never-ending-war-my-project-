using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D2")]
internal struct GetItemReleaseCountOptionsInternal : ISettable<GetItemReleaseCountOptions>, IDisposable
{
	[Token(Token = "0x400103D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400103E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400103F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x60018E0")]
	[Address(RVA = "0x1BA35D8", Offset = "0x1B9F5D8", Length = "0x8C")]
	public void Set(ref GetItemReleaseCountOptions other)
	{
	}

	[Token(Token = "0x60018E1")]
	[Address(RVA = "0x1BA53E4", Offset = "0x1BA13E4", Length = "0x64")]
	public void Dispose()
	{
	}
}
