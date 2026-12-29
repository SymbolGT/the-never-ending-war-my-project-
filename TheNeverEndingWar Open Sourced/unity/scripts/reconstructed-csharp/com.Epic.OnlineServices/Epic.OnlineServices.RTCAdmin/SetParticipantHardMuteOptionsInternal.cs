using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BF")]
internal struct SetParticipantHardMuteOptionsInternal : ISettable<SetParticipantHardMuteOptions>, IDisposable
{
	[Token(Token = "0x400081E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400081F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000820")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000821")]
	[FieldOffset(Offset = "0x18")]
	private int m_Mute;

	[Token(Token = "0x6000D11")]
	[Address(RVA = "0x1B7114C", Offset = "0x1B6D14C", Length = "0x9C")]
	public void Set(ref SetParticipantHardMuteOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.RoomName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetParticipantHardMuteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetParticipantHardMuteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.Mute__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetParticipantHardMuteOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6000D12")]
	[Address(RVA = "0x1B712F8", Offset = "0x1B6D2F8", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetParticipantHardMuteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetParticipantHardMuteOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
