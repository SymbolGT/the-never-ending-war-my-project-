using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000264")]
internal struct OnUnregisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnregisterPlatformUserCallbackInfo>
{
	[Token(Token = "0x4000708")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000709")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400070A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlatformUserId;

	[Token(Token = "0x1700023A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B87")]
		[Address(RVA = "0x1B69F44", Offset = "0x1B65F44", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000B88")]
	[Address(RVA = "0x1B69F4C", Offset = "0x1B65F4C", Length = "0xC0")]
	public unsafe void Get(out OnUnregisterPlatformUserCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.PlatformUserId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_PlatformUserId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
