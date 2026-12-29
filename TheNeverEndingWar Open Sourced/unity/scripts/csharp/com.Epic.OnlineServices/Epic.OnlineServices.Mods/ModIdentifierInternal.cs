using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AB")]
internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
{
	[Token(Token = "0x4000A87")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A88")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_NamespaceId;

	[Token(Token = "0x4000A89")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x4000A8A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ArtifactId;

	[Token(Token = "0x4000A8B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Title;

	[Token(Token = "0x4000A8C")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Version;

	[Token(Token = "0x60010B7")]
	[Address(RVA = "0x1B80AFC", Offset = "0x1B7CAFC", Length = "0x120")]
	public void Get(out ModIdentifier other)
	{
		other = default;
	}

	[Token(Token = "0x60010B8")]
	[Address(RVA = "0x1B80C1C", Offset = "0x1B7CC1C", Length = "0xBC")]
	public void Set(ref ModIdentifier other)
	{
	}

	[Token(Token = "0x60010B9")]
	[Address(RVA = "0x1B80CD8", Offset = "0x1B7CCD8", Length = "0x88")]
	public void Dispose()
	{
	}
}
