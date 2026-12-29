using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000E61")]
	[Address(RVA = "0x1B76D68", Offset = "0x1B72D68", Length = "0x98")]
	public void Get(out SubmitSnapshotCallbackInfo other)
	{
		other = default;
	}
}
