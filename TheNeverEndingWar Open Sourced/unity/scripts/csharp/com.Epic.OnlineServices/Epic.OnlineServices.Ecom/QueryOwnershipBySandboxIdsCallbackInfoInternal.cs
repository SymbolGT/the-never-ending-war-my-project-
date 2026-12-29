using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000609")]
internal struct QueryOwnershipBySandboxIdsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipBySandboxIdsCallbackInfo>
{
	[Token(Token = "0x400109E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400109F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010A0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010A1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SandboxIdItemOwnerships;

	[Token(Token = "0x40010A2")]
	[FieldOffset(Offset = "0x20")]
	private uint m_SandboxIdItemOwnershipsCount;

	[Token(Token = "0x17000622")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600199E")]
		[Address(RVA = "0x1BA7D30", Offset = "0x1BA3D30", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600199F")]
	[Address(RVA = "0x1BA7D38", Offset = "0x1BA3D38", Length = "0x110")]
	public void Get(out QueryOwnershipBySandboxIdsCallbackInfo other)
	{
		other = default;
	}
}
