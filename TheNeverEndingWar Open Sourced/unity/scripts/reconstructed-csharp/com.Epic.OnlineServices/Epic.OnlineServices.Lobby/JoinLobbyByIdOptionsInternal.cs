using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000413")]
internal struct JoinLobbyByIdOptionsInternal : ISettable<JoinLobbyByIdOptions>, IDisposable
{
	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BAA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000BAB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BAC")]
	[FieldOffset(Offset = "0x18")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000BAD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x4000BAE")]
	[FieldOffset(Offset = "0x28")]
	private int m_CrossplayOptOut;

	[Token(Token = "0x4000BAF")]
	[FieldOffset(Offset = "0x2C")]
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

	[Token(Token = "0x6001221")]
	[Address(RVA = "0x1B85C7C", Offset = "0x1B81C7C", Length = "0xF4")]
	public unsafe void Set(ref JoinLobbyByIdOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		Helper.Set(other.LobbyId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.PresenceEnabled__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		object obj = default;
		Helper.Set<LocalRTCOptions, LocalRTCOptionsInternal>((LocalRTCOptions?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.CrossplayOptOut__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		m_RTCRoomJoinActionType = other.RTCRoomJoinActionType__BackingField;
	}

	[Token(Token = "0x6001222")]
	[Address(RVA = "0x1B85D70", Offset = "0x1B81D70", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyByIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
