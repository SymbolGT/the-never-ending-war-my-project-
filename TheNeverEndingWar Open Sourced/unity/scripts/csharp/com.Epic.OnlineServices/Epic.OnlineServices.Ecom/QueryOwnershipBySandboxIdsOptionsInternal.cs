using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060B")]
internal struct QueryOwnershipBySandboxIdsOptionsInternal : ISettable<QueryOwnershipBySandboxIdsOptions>, IDisposable
{
	[Token(Token = "0x40010A5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010A6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010A7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SandboxIds;

	[Token(Token = "0x40010A8")]
	[FieldOffset(Offset = "0x18")]
	private uint m_SandboxIdsCount;

	[Token(Token = "0x60019A4")]
	[Address(RVA = "0x1BA4A00", Offset = "0x1BA0A00", Length = "0x94")]
	public void Set(ref QueryOwnershipBySandboxIdsOptions other)
	{
	}

	[Token(Token = "0x60019A5")]
	[Address(RVA = "0x1BA7E68", Offset = "0x1BA3E68", Length = "0x64")]
	public void Dispose()
	{
	}
}
