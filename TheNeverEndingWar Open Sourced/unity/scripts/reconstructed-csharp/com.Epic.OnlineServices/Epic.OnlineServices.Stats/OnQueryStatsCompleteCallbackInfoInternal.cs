using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F3")]
internal struct OnQueryStatsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryStatsCompleteCallbackInfo>
{
	[Token(Token = "0x40003E1")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40003E2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40003E3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003E4")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x170000E4")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x1B53CC0", Offset = "0x1B4FCC0", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x1B53CC8", Offset = "0x1B4FCC8", Length = "0xF0")]
	public unsafe void Get(out OnQueryStatsCompleteCallbackInfo other)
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
