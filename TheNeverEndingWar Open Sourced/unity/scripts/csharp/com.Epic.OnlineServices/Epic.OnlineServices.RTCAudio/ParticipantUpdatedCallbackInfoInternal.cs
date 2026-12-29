using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000277")]
internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
{
	[Token(Token = "0x400071D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400071E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400071F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000720")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000721")]
	[FieldOffset(Offset = "0x20")]
	private int m_Speaking;

	[Token(Token = "0x4000722")]
	[FieldOffset(Offset = "0x24")]
	private RTCAudioStatus m_AudioStatus;

	[Token(Token = "0x17000249")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x1B6B818", Offset = "0x1B67818", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000BD1")]
	[Address(RVA = "0x1B6B820", Offset = "0x1B67820", Length = "0x138")]
	public void Get(out ParticipantUpdatedCallbackInfo other)
	{
		other = default;
	}
}
