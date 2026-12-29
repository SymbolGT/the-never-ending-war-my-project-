using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000310")]
internal struct SubmitSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<SubmitSnapshotCallbackInfo>
{
	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x4")]
	private uint m_SnapshotId;

	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x1700030A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000E60")]
		[Address(RVA = "0x1B76D60", Offset = "0x1B72D60", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000E61")]
	[Address(RVA = "0x1B76D68", Offset = "0x1B72D68", Length = "0x98")]
	public unsafe void Get(out SubmitSnapshotCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.ClientData__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		other.SnapshotId__BackingField = m_SnapshotId;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
	}
}
