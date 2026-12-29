using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024B")]
internal struct OnQueryInputDevicesInformationCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryInputDevicesInformationCallbackInfo>
{
	[Token(Token = "0x40006E8")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40006E9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000222")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B25")]
		[Address(RVA = "0x1B68374", Offset = "0x1B64374", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000B26")]
	[Address(RVA = "0x1B6837C", Offset = "0x1B6437C", Length = "0x90")]
	public unsafe void Get(out OnQueryInputDevicesInformationCallbackInfo other)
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
