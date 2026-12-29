using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025F")]
internal struct OnSetOutputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetOutputDeviceSettingsCallbackInfo>
{
	[Token(Token = "0x4000701")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000702")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000703")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RealDeviceId;

	[Token(Token = "0x17000235")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000B73")]
		[Address(RVA = "0x1B6999C", Offset = "0x1B6599C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000B74")]
	[Address(RVA = "0x1B699A4", Offset = "0x1B659A4", Length = "0xC0")]
	public unsafe void Get(out OnSetOutputDeviceSettingsCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.RealDeviceId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_RealDeviceId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
