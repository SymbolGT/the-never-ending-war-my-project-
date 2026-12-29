using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070B")]
internal struct RegisterClientOptionsInternal : ISettable<RegisterClientOptions>, IDisposable
{
	[Token(Token = "0x40012CE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012CF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40012D0")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientType m_ClientType;

	[Token(Token = "0x40012D1")]
	[FieldOffset(Offset = "0x14")]
	private AntiCheatCommonClientPlatform m_ClientPlatform;

	[Token(Token = "0x40012D2")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId_DEPRECATED;

	[Token(Token = "0x40012D3")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_IpAddress;

	[Token(Token = "0x40012D4")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_UserId;

	[Token(Token = "0x40012D5")]
	[FieldOffset(Offset = "0x30")]
	private AntiCheatCommonClientSystemConfig m_RequiredSystemConfig;

	[Token(Token = "0x40012D6")]
	[FieldOffset(Offset = "0x34")]
	private int m_Reserved02;

	[Token(Token = "0x6001D7E")]
	[Address(RVA = "0x1BB88EC", Offset = "0x1BB48EC", Length = "0xC8")]
	public void Set(ref RegisterClientOptions other)
	{
		Dispose();
		m_ApiVersion = 4;
		m_ClientHandle = other.ClientHandle__BackingField;
		m_ClientType = other.ClientType__BackingField;
		m_ClientPlatform = other.ClientPlatform__BackingField;
		Helper.Set(other.AccountId_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.IpAddress__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set((Handle)other.UserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		m_RequiredSystemConfig = other.RequiredSystemConfig__BackingField;
		m_Reserved02 = other.Reserved02__BackingField;
	}

	[Token(Token = "0x6001D7F")]
	[Address(RVA = "0x1BB9F54", Offset = "0x1BB5F54", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterClientOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}
}
