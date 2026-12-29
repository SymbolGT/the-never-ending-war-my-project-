using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000295")]
internal struct UpdateParticipantVolumeOptionsInternal : ISettable<UpdateParticipantVolumeOptions>, IDisposable
{
	[Token(Token = "0x4000797")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000798")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000799")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400079A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x400079B")]
	[FieldOffset(Offset = "0x20")]
	private float m_Volume;

	[Token(Token = "0x6000C4C")]
	[Address(RVA = "0x1B6EAE0", Offset = "0x1B6AAE0", Length = "0xA8")]
	public void Set(ref UpdateParticipantVolumeOptions other)
	{
	}

	[Token(Token = "0x6000C4D")]
	[Address(RVA = "0x1B6EB88", Offset = "0x1B6AB88", Length = "0x70")]
	public void Dispose()
	{
	}
}
