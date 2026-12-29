using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000621")]
internal struct AcceptRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<AcceptRequestToJoinCallbackInfo>
{
	[Token(Token = "0x40010ED")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40010EE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010EF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010F0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000645")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60019FF")]
		[Address(RVA = "0x1BA88C4", Offset = "0x1BA48C4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001A00")]
	[Address(RVA = "0x1BA88CC", Offset = "0x1BA48CC", Length = "0xF4")]
	public unsafe void Get(out AcceptRequestToJoinCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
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
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
	}
}
