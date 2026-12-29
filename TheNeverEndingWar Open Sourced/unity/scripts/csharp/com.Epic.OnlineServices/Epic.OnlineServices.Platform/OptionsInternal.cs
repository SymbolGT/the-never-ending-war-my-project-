using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007AC")]
internal struct OptionsInternal : ISettable<Options>, IDisposable
{
	[Token(Token = "0x400154D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400154E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Reserved;

	[Token(Token = "0x400154F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4001550")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x4001551")]
	[FieldOffset(Offset = "0x20")]
	private ClientCredentialsInternal m_ClientCredentials;

	[Token(Token = "0x4001552")]
	[FieldOffset(Offset = "0x30")]
	private int m_IsServer;

	[Token(Token = "0x4001553")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_EncryptionKey;

	[Token(Token = "0x4001554")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_OverrideCountryCode;

	[Token(Token = "0x4001555")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_OverrideLocaleCode;

	[Token(Token = "0x4001556")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_DeploymentId;

	[Token(Token = "0x4001557")]
	[FieldOffset(Offset = "0x58")]
	private PlatformFlags m_Flags;

	[Token(Token = "0x4001558")]
	[FieldOffset(Offset = "0x60")]
	private IntPtr m_CacheDirectory;

	[Token(Token = "0x4001559")]
	[FieldOffset(Offset = "0x68")]
	private uint m_TickBudgetInMilliseconds;

	[Token(Token = "0x400155A")]
	[FieldOffset(Offset = "0x70")]
	private IntPtr m_RTCOptions;

	[Token(Token = "0x400155B")]
	[FieldOffset(Offset = "0x78")]
	private IntPtr m_IntegratedPlatformOptionsContainerHandle;

	[Token(Token = "0x400155C")]
	[FieldOffset(Offset = "0x80")]
	private IntPtr m_SystemSpecificOptions;

	[Token(Token = "0x400155D")]
	[FieldOffset(Offset = "0x88")]
	private IntPtr m_TaskNetworkTimeoutSeconds;

	[Token(Token = "0x600200F")]
	[Address(RVA = "0x1BC0208", Offset = "0x1BBC208", Length = "0x1B4")]
	public void Set(ref Options other)
	{
	}

	[Token(Token = "0x6002010")]
	[Address(RVA = "0x1BC20A8", Offset = "0x1BBE0A8", Length = "0xE8")]
	public void Dispose()
	{
	}
}
