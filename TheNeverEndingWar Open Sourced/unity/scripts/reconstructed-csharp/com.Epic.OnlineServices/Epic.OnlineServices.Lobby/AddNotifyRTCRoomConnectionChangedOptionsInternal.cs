using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E7")]
internal struct AddNotifyRTCRoomConnectionChangedOptionsInternal : ISettable<AddNotifyRTCRoomConnectionChangedOptions>, IDisposable
{
	[Token(Token = "0x4000B18")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B19")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId_DEPRECATED;

	[Token(Token = "0x4000B1A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId_DEPRECATED;

	[Token(Token = "0x6001162")]
	[Address(RVA = "0x1B83F1C", Offset = "0x1B7FF1C", Length = "0x8C")]
	public void Set(ref AddNotifyRTCRoomConnectionChangedOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.LobbyId_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRTCRoomConnectionChangedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalUserId_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRTCRoomConnectionChangedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001163")]
	[Address(RVA = "0x1B83FA8", Offset = "0x1B7FFA8", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRTCRoomConnectionChangedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyRTCRoomConnectionChangedOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
