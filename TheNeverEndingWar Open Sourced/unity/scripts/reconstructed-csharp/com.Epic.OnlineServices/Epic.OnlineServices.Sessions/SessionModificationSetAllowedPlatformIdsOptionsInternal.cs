using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000196")]
internal struct SessionModificationSetAllowedPlatformIdsOptionsInternal : ISettable<SessionModificationSetAllowedPlatformIdsOptions>, IDisposable
{
	[Token(Token = "0x4000528")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000529")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x400052A")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x6000899")]
	[Address(RVA = "0x1B5C6C0", Offset = "0x1B586C0", Length = "0x98")]
	public void Set(ref SessionModificationSetAllowedPlatformIdsOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AllowedPlatformIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetAllowedPlatformIdsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), out System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetAllowedPlatformIdsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), false);
	}

	[Token(Token = "0x600089A")]
	[Address(RVA = "0x1B5CE20", Offset = "0x1B58E20", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetAllowedPlatformIdsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
