using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Set(ref Options other)
	{
		Dispose();
		m_ApiVersion = 15;
		m_Reserved = other.Reserved__BackingField;
		Helper.Set(other.ProductId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.SandboxId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		ClientCredentials? clientCredentials = other.ClientCredentials__BackingField;
		object obj = default;
		Helper.Set((ClientCredentials?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, ClientCredentialsInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.IsServer__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Set(other.EncryptionKey__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Set(other.OverrideCountryCode__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
		Helper.Set(other.OverrideLocaleCode__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72)));
		Helper.Set(other.DeploymentId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96));
		m_Flags = other.Flags__BackingField;
		Helper.Set(other.CacheDirectory__BackingField, ref to);
		ref IntPtr to2 = ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 112));
		m_TickBudgetInMilliseconds = other.TickBudgetInMilliseconds__BackingField;
		object obj2 = default;
		Helper.Set<RTCOptions, RTCOptionsInternal>((RTCOptions?)(object)(&obj2), ref to2);
		Helper.Set((Handle)other.IntegratedPlatformOptionsContainerHandle__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 120)));
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 136));
		m_SystemSpecificOptions = other.SystemSpecificOptions__BackingField;
		// not recovered: Method not found @1EB196C
	}

	[Token(Token = "0x6002010")]
	[Address(RVA = "0x1BC20A8", Offset = "0x1BBE0A8", Length = "0xE8")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, ClientCredentialsInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 112)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 120)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 128)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<OptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 136)));
	}
}
