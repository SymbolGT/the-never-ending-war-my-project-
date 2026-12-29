using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000858")]
public struct SocketId
{
	[Token(Token = "0x4001769")]
	public static readonly SocketId Empty;

	[Token(Token = "0x400176A")]
	private const int MaxSocketNameLength = 32;

	[Token(Token = "0x400176B")]
	private const int ApiVersionLength = 4;

	[Token(Token = "0x400176C")]
	private const int NullTerminatorSpace = 1;

	[Token(Token = "0x400176D")]
	private const int TotalSizeInBytes = 37;

	[Token(Token = "0x400176E")]
	[FieldOffset(Offset = "0x0")]
	private bool m_CacheValid;

	[Token(Token = "0x400176F")]
	[FieldOffset(Offset = "0x8")]
	private string m_CachedSocketName;

	[Token(Token = "0x4001770")]
	[FieldOffset(Offset = "0x10")]
	internal byte[] m_AllBytes;

	[Token(Token = "0x4001771")]
	[FieldOffset(Offset = "0x18")]
	internal byte[] m_SwapBuffer;

	[Token(Token = "0x170008B8")]
	public string SocketName
	{
		[Token(Token = "0x60022D1")]
		[Address(RVA = "0x1BCF6AC", Offset = "0x1BCB6AC", Length = "0x74")]
		get
		{
			return null;
		}
		[Token(Token = "0x60022D2")]
		[Address(RVA = "0x1BCF810", Offset = "0x1BCB810", Length = "0x10C")]
		set
		{
		}
	}

	[Token(Token = "0x60022D3")]
	[Address(RVA = "0x1BCCF4C", Offset = "0x1BC8F4C", Length = "0x74")]
	internal bool PrepareForUpdate()
	{
		return false;
	}

	[Token(Token = "0x60022D4")]
	[Address(RVA = "0x1BCD060", Offset = "0x1BC9060", Length = "0x80")]
	internal void CheckIfChanged(bool wasCacheValid)
	{
	}

	[Token(Token = "0x60022D5")]
	[Address(RVA = "0x1BCF720", Offset = "0x1BCB720", Length = "0xF0")]
	private void RebuildStringFromBuffer()
	{
	}

	[Token(Token = "0x60022D6")]
	[Address(RVA = "0x1BCF91C", Offset = "0x1BCB91C", Length = "0xBC")]
	private void EnsureStorage()
	{
	}

	[Token(Token = "0x60022D7")]
	[Address(RVA = "0x1BCF9D8", Offset = "0x1BCB9D8", Length = "0x28")]
	private void CopyIdToSwapBuffer()
	{
	}
}
