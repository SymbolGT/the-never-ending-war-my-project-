using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000125")]
internal struct EndSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<EndSessionCallbackInfo>
{
	[Token(Token = "0x4000455")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000456")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x1700010E")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60006FB")]
		[Address(RVA = "0x1B55A60", Offset = "0x1B51A60", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x1B55A68", Offset = "0x1B51A68", Length = "0x8C")]
	public unsafe void Get(out EndSessionCallbackInfo other)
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
