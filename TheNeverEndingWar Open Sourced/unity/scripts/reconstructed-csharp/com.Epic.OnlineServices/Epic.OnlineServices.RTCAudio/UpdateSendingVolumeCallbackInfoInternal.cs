using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A3")]
internal struct UpdateSendingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingVolumeCallbackInfo>
{
	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40007DA")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007DB")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007DC")]
	[FieldOffset(Offset = "0x20")]
	private float m_Volume;

	[Token(Token = "0x1700028A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000CA0")]
		[Address(RVA = "0x1B6F4EC", Offset = "0x1B6B4EC", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000CA1")]
	[Address(RVA = "0x1B6F4F4", Offset = "0x1B6B4F4", Length = "0x100")]
	public unsafe void Get(out UpdateSendingVolumeCallbackInfo other)
	{
		other.Volume__BackingField = 0f;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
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
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to2;
		// not recovered: Method not found @1833880
		_ = m_Volume;
	}
}
