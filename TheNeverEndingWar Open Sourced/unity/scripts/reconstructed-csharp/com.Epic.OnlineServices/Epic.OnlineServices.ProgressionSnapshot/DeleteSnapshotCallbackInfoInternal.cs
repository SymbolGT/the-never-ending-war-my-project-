using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000303")]
internal struct DeleteSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteSnapshotCallbackInfo>
{
	[Token(Token = "0x40008E0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40008E1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000302")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000E33")]
		[Address(RVA = "0x1B75D18", Offset = "0x1B71D18", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000E34")]
	[Address(RVA = "0x1B75D20", Offset = "0x1B71D20", Length = "0xD4")]
	public unsafe void Get(out DeleteSnapshotCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.ClientData__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientData, out object to);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to;
		// not recovered: Method not found @1833880
	}
}
