using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060D")]
internal struct QueryOwnershipCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipCallbackInfo>
{
	[Token(Token = "0x40010AD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40010AE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010AF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010B0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ItemOwnership;

	[Token(Token = "0x40010B1")]
	[FieldOffset(Offset = "0x20")]
	private uint m_ItemOwnershipCount;

	[Token(Token = "0x17000629")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60019B0")]
		[Address(RVA = "0x1BA7F34", Offset = "0x1BA3F34", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60019B1")]
	[Address(RVA = "0x1BA7F3C", Offset = "0x1BA3F3C", Length = "0x110")]
	public void Get(out QueryOwnershipCallbackInfo other)
	{
		other = default;
	}
}
