using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000417")]
internal struct JoinLobbyOptionsInternal : ISettable<JoinLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyDetailsHandle;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x18")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000BC0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x4000BC1")]
	[FieldOffset(Offset = "0x28")]
	private int m_CrossplayOptOut;

	[Token(Token = "0x4000BC2")]
	[FieldOffset(Offset = "0x2C")]
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

	[Token(Token = "0x6001239")]
	[Address(RVA = "0x1B85F78", Offset = "0x1B81F78", Length = "0xF4")]
	public unsafe void Set(ref JoinLobbyOptions other)
	{
		Dispose();
		m_ApiVersion = 5;
		Helper.Set((Handle)other.LobbyDetailsHandle__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.PresenceEnabled__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		object obj = default;
		Helper.Set<LocalRTCOptions, LocalRTCOptionsInternal>((LocalRTCOptions?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.CrossplayOptOut__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		m_RTCRoomJoinActionType = other.RTCRoomJoinActionType__BackingField;
	}

	[Token(Token = "0x600123A")]
	[Address(RVA = "0x1B8606C", Offset = "0x1B8206C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<JoinLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
