using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000698")]
internal struct DeleteDeviceIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteDeviceIdCallbackInfo>
{
	[Token(Token = "0x40011EA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40011EB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170006B1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001BBC")]
		[Address(RVA = "0x1BB169C", Offset = "0x1BAD69C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001BBD")]
	[Address(RVA = "0x1BB16A4", Offset = "0x1BAD6A4", Length = "0x90")]
	public unsafe void Get(out DeleteDeviceIdCallbackInfo other)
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
