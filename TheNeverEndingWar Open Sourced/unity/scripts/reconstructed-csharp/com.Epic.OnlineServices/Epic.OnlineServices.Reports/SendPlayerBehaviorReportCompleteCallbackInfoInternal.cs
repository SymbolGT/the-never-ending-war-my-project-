using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E4")]
internal struct SendPlayerBehaviorReportCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendPlayerBehaviorReportCompleteCallbackInfo>
{
	[Token(Token = "0x400060A")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400060B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170001B6")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60009AA")]
		[Address(RVA = "0x1B62978", Offset = "0x1B5E978", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60009AB")]
	[Address(RVA = "0x1B62980", Offset = "0x1B5E980", Length = "0x90")]
	public unsafe void Get(out SendPlayerBehaviorReportCompleteCallbackInfo other)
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
