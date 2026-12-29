using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C7")]
internal struct UpdateSessionOptionsInternal : ISettable<UpdateSessionOptions>, IDisposable
{
	[Token(Token = "0x40005C1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005C2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionModificationHandle;

	[Token(Token = "0x6000944")]
	[Address(RVA = "0x1B604D8", Offset = "0x1B5C4D8", Length = "0x7C")]
	public void Set(ref UpdateSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.SessionModificationHandle__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000945")]
	[Address(RVA = "0x1B60CC4", Offset = "0x1B5CCC4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
