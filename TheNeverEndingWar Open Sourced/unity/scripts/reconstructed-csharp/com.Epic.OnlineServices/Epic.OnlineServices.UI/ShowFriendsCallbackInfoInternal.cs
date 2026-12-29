using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A5")]
internal struct ShowFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowFriendsCallbackInfo>
{
	[Token(Token = "0x400030C")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400030D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700008C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x1B4DB14", Offset = "0x1B49B14", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600051A")]
	[Address(RVA = "0x1B4DB1C", Offset = "0x1B49B1C", Length = "0xD0")]
	public unsafe void Get(out ShowFriendsCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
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
	}
}
