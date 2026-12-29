using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E7")]
internal struct UnlinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnlinkAccountCallbackInfo>
{
	[Token(Token = "0x4001270")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001271")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001272")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170006FC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001CE2")]
		[Address(RVA = "0x1BB6918", Offset = "0x1BB2918", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001CE3")]
	[Address(RVA = "0x1BB6920", Offset = "0x1BB2920", Length = "0xD4")]
	public unsafe void Get(out UnlinkAccountCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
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
	}
}
