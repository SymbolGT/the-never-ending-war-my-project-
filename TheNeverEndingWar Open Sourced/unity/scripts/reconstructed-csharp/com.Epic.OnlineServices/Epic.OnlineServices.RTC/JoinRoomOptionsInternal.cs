using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D4")]
internal struct JoinRoomOptionsInternal : ISettable<JoinRoomOptions>, IDisposable
{
	[Token(Token = "0x400086F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000870")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000871")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000872")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ClientBaseUrl;

	[Token(Token = "0x4000873")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantToken;

	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x30")]
	private JoinRoomFlags m_Flags;

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x34")]
	private int m_ManualAudioInputEnabled;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x38")]
	private int m_ManualAudioOutputEnabled;

	[Token(Token = "0x6000D72")]
	[Address(RVA = "0x1B71F14", Offset = "0x1B6DF14", Length = "0xE4")]
	public void Set(ref JoinRoomOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.RoomName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.ClientBaseUrl__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.ParticipantToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set((Handle)other.ParticipantId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 52));
		m_Flags = other.Flags__BackingField;
		Helper.Set(other.ManualAudioInputEnabled__BackingField, ref to);
		Helper.Set(other.ManualAudioOutputEnabled__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
	}

	[Token(Token = "0x6000D73")]
	[Address(RVA = "0x1B71FF8", Offset = "0x1B6DFF8", Length = "0x88")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinRoomOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}
}
