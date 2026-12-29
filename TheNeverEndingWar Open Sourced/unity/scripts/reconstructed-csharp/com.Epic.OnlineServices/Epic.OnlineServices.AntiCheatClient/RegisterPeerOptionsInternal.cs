using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078D")]
internal struct RegisterPeerOptionsInternal : ISettable<RegisterPeerOptions>, IDisposable
{
	[Token(Token = "0x40014AB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014AC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PeerHandle;

	[Token(Token = "0x40014AD")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientType m_ClientType;

	[Token(Token = "0x40014AE")]
	[FieldOffset(Offset = "0x14")]
	private AntiCheatCommonClientPlatform m_ClientPlatform;

	[Token(Token = "0x40014AF")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AuthenticationTimeout;

	[Token(Token = "0x40014B0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AccountId_DEPRECATED;

	[Token(Token = "0x40014B1")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_IpAddress;

	[Token(Token = "0x40014B2")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_PeerProductUserId;

	[Token(Token = "0x6001F43")]
	[Address(RVA = "0x1BBD014", Offset = "0x1BB9014", Length = "0xBC")]
	public void Set(ref RegisterPeerOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		m_PeerHandle = other.PeerHandle__BackingField;
		m_ClientType = other.ClientType__BackingField;
		m_ClientPlatform = other.ClientPlatform__BackingField;
		m_AuthenticationTimeout = other.AuthenticationTimeout__BackingField;
		Helper.Set(other.AccountId_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.IpAddress__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Set((Handle)other.PeerProductUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
	}

	[Token(Token = "0x6001F44")]
	[Address(RVA = "0x1BBF40C", Offset = "0x1BBB40C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterPeerOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
	}
}
