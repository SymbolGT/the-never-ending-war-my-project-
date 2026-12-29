using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D1")]
internal struct LinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<LinkAccountCallbackInfo>
{
	[Token(Token = "0x40015CD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015CE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40015CF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40015D0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PinGrantInfo;

	[Token(Token = "0x40015D1")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SelectedAccountId_DEPRECATED;

	[Token(Token = "0x1700080C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600208E")]
		[Address(RVA = "0x1BC48AC", Offset = "0x1BC08AC", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600208F")]
	[Address(RVA = "0x1BC48B4", Offset = "0x1BC08B4", Length = "0x14C")]
	public unsafe void Get(out LinkAccountCallbackInfo other)
	{
		other.SelectedAccountId_DEPRECATED__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CE0648]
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
		Helper.Get<PinGrantInfoInternal, PinGrantInfo>(m_PinGrantInfo, out PinGrantInfo? to2);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		other.PinGrantInfo__BackingField = to2;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
	}
}
