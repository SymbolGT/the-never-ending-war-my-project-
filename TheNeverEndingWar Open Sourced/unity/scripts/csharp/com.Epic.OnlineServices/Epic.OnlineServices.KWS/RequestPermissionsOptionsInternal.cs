using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000545")]
internal struct RequestPermissionsOptionsInternal : ISettable<RequestPermissionsOptions>, IDisposable
{
	[Token(Token = "0x4000E61")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E62")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E63")]
	[FieldOffset(Offset = "0x10")]
	private uint m_PermissionKeyCount;

	[Token(Token = "0x4000E64")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PermissionKeys;

	[Token(Token = "0x6001698")]
	[Address(RVA = "0x1B9B380", Offset = "0x1B97380", Length = "0x94")]
	public void Set(ref RequestPermissionsOptions other)
	{
	}

	[Token(Token = "0x6001699")]
	[Address(RVA = "0x1B9B414", Offset = "0x1B97414", Length = "0x64")]
	public void Dispose()
	{
	}
}
