using System;
using System.Runtime.CompilerServices;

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
			return m_ClientData;
		}
	}

	[Token(Token = "0x60019B1")]
	[Address(RVA = "0x1BA7F3C", Offset = "0x1BA3F3C", Length = "0x110")]
	public unsafe void Get(out QueryOwnershipCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDF6A0]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA78A4
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}
}
