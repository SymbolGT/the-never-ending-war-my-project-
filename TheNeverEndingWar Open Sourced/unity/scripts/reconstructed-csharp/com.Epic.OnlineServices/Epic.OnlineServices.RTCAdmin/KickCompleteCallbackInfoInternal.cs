using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AB")]
internal struct KickCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickCompleteCallbackInfo>
{
	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007F1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000294")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000CBC")]
		[Address(RVA = "0x1B6F8A8", Offset = "0x1B6B8A8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000CBD")]
	[Address(RVA = "0x1B6F8B0", Offset = "0x1B6B8B0", Length = "0x90")]
	public unsafe void Get(out KickCompleteCallbackInfo other)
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
