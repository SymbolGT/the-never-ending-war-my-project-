using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000198")]
internal struct SessionModificationSetBucketIdOptionsInternal : ISettable<SessionModificationSetBucketIdOptions>, IDisposable
{
	[Token(Token = "0x400052C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400052D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_BucketId;

	[Token(Token = "0x600089D")]
	[Address(RVA = "0x1B5C7F4", Offset = "0x1B587F4", Length = "0x7C")]
	public void Set(ref SessionModificationSetBucketIdOptions other)
	{
	}

	[Token(Token = "0x600089E")]
	[Address(RVA = "0x1B5CE88", Offset = "0x1B58E88", Length = "0x58")]
	public void Dispose()
	{
	}
}
