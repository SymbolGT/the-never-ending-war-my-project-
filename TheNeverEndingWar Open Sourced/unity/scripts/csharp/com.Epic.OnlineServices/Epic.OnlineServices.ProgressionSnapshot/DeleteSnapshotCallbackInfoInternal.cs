using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000E34")]
	[Address(RVA = "0x1B75D20", Offset = "0x1B71D20", Length = "0xD4")]
	public void Get(out DeleteSnapshotCallbackInfo other)
	{
		other = default;
	}
}
