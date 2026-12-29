using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A5")]
internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>
{
	[Token(Token = "0x4000F79")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000F7A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000F7B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F7C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TransactionId;

	[Token(Token = "0x4000F7D")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_CTCToken;

	[Token(Token = "0x4000F7E")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_CTCTokenType;

	[Token(Token = "0x4000F7F")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_CatalogRegion;

	[Token(Token = "0x170005BD")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600182D")]
		[Address(RVA = "0x1BA0FF8", Offset = "0x1B9CFF8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600182E")]
	[Address(RVA = "0x1BA1000", Offset = "0x1B9D000", Length = "0x164")]
	public unsafe void Get(out CheckoutCallbackInfo other)
	{
		other.CatalogRegion__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.CTCToken__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_TransactionId, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_CTCToken, out Utf8String to3);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj6 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_CTCTokenType, out Utf8String to4);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj7 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_CatalogRegion, out Utf8String to5);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj8 = to5;
		// not recovered: Method not found @1833880
	}
}
