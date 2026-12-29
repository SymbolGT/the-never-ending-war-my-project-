using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A9")]
internal struct ShowNativeProfileCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowNativeProfileCallbackInfo>
{
	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x17000092")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x1B4DD30", Offset = "0x1B49D30", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1B4DD38", Offset = "0x1B49D38", Length = "0xF0")]
	public unsafe void Get(out ShowNativeProfileCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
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
