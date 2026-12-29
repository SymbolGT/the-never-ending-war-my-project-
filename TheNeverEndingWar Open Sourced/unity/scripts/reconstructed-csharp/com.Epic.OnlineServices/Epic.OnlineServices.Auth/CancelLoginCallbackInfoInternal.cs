using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C1")]
internal struct CancelLoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<CancelLoginCallbackInfo>
{
	[Token(Token = "0x40015AA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015AB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170007FA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002059")]
		[Address(RVA = "0x1BC4274", Offset = "0x1BC0274", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600205A")]
	[Address(RVA = "0x1BC427C", Offset = "0x1BC027C", Length = "0x90")]
	public unsafe void Get(out CancelLoginCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.ClientData__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
	}
}
