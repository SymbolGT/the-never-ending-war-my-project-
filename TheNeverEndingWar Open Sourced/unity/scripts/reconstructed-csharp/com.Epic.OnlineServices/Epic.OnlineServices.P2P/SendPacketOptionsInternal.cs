using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8, Size = 64)]
[Token(Token = "0x2000857")]
internal struct SendPacketOptionsInternal : ISettable<SendPacketOptions>, IDisposable
{
	[Token(Token = "0x400175F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001760")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001761")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x4001762")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	internal IntPtr m_SocketId;

	[Token(Token = "0x4001763")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private byte m_Channel;

	[Token(Token = "0x4001764")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x24")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x4001765")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private IntPtr m_Data;

	[Token(Token = "0x4001766")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private int m_AllowDelayedDelivery;

	[Token(Token = "0x4001767")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x34")]
	private PacketReliability m_Reliability;

	[Token(Token = "0x4001768")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	private int m_DisableAutoAcceptConnection;

	[Token(Token = "0x170008B1")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022C7")]
		[Address(RVA = "0x1BCF254", Offset = "0x1BCB254", Length = "0x68")]
		set
		{
			Helper.Set((Handle)value, ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		}
	}

	[Token(Token = "0x170008B2")]
	public ProductUserId RemoteUserId
	{
		[Token(Token = "0x60022C8")]
		[Address(RVA = "0x1BCF2BC", Offset = "0x1BCB2BC", Length = "0x68")]
		set
		{
			Helper.Set((Handle)value, ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		}
	}

	[Token(Token = "0x170008B3")]
	public byte Channel
	{
		[Token(Token = "0x60022C9")]
		[Address(RVA = "0x1BCF324", Offset = "0x1BCB324", Length = "0x8")]
		set
		{
			m_Channel = value;
		}
	}

	[Token(Token = "0x170008B4")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x60022CA")]
		[Address(RVA = "0x1BCF32C", Offset = "0x1BCB32C", Length = "0x74")]
		set
		{
			IntPtr intPtr = default;
			Helper.Set(value, ref *(IntPtr*)intPtr, out System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		}
	}

	[Token(Token = "0x170008B5")]
	public bool AllowDelayedDelivery
	{
		[Token(Token = "0x60022CB")]
		[Address(RVA = "0x1BCF3A0", Offset = "0x1BCB3A0", Length = "0x68")]
		set
		{
			Helper.Set(value, ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		}
	}

	[Token(Token = "0x170008B6")]
	public PacketReliability Reliability
	{
		[Token(Token = "0x60022CC")]
		[Address(RVA = "0x1BCF408", Offset = "0x1BCB408", Length = "0x8")]
		set
		{
			m_Reliability = value;
		}
	}

	[Token(Token = "0x170008B7")]
	public bool DisableAutoAcceptConnection
	{
		[Token(Token = "0x60022CD")]
		[Address(RVA = "0x1BCF410", Offset = "0x1BCB410", Length = "0x68")]
		set
		{
			Helper.Set(value, ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		}
	}

	[Token(Token = "0x60022CE")]
	[Address(RVA = "0x1BCED98", Offset = "0x1BCAD98", Length = "0x104")]
	public void Set(ref SendPacketOptions other)
	{
		m_ApiVersion = 3;
		LocalUserId = other.LocalUserId__BackingField;
		RemoteUserId = other.RemoteUserId__BackingField;
		m_SocketId = (IntPtr)0;
		if ((SocketId)other.SocketId__BackingField != (SocketId)(object)0)
		{
			SocketId? socketId = default;
			SocketId value = socketId.Value;
			byte[] array = default;
			IntPtr socketId2 = Helper.AddPinnedBuffer(array);
			m_SocketId = socketId2;
		}
		m_Channel = other.Channel__BackingField;
		Data = other.Data__BackingField;
		AllowDelayedDelivery = other.AllowDelayedDelivery__BackingField;
		m_Reliability = other.Reliability__BackingField;
		DisableAutoAcceptConnection = other.DisableAutoAcceptConnection__BackingField;
	}

	[Token(Token = "0x60022CF")]
	[Address(RVA = "0x1BCF478", Offset = "0x1BCB478", Length = "0x1B8")]
	public void Set(ref SendPacketOptions? other)
	{
		if ((SendPacketOptions)other != (SendPacketOptions)(object)0)
		{
			m_ApiVersion = 3;
			SendPacketOptions value = other.Value;
			ProductUserId localUserId = default;
			LocalUserId = localUserId;
			SendPacketOptions value2 = other.Value;
			ProductUserId remoteUserId = default;
			RemoteUserId = remoteUserId;
			m_SocketId = (IntPtr)0;
			SendPacketOptions value3 = other.Value;
			SocketId? socketId = default;
			if ((SocketId)socketId != (SocketId)(object)0)
			{
				SendPacketOptions value4 = other.Value;
				SocketId? socketId2 = default;
				SocketId value5 = socketId2.Value;
				IntPtr socketId3 = Helper.AddPinnedBuffer((byte[])socketId);
				m_SocketId = socketId3;
			}
			SendPacketOptions value6 = other.Value;
			byte channel = default;
			m_Channel = channel;
			SendPacketOptions value7 = other.Value;
			ArraySegment<byte> data = default;
			Data = data;
			SendPacketOptions value8 = other.Value;
			object obj = default;
			bool flag = obj == null;
			bool allowDelayedDelivery = !flag;
			AllowDelayedDelivery = allowDelayedDelivery;
			SendPacketOptions value9 = other.Value;
			PacketReliability reliability = default;
			m_Reliability = reliability;
			SendPacketOptions value10 = other.Value;
			object obj2 = default;
			bool flag2 = obj2 == null;
			bool disableAutoAcceptConnection = !flag2;
			DisableAutoAcceptConnection = disableAutoAcceptConnection;
		}
	}

	[Token(Token = "0x60022D0")]
	[Address(RVA = "0x1BCF630", Offset = "0x1BCB630", Length = "0x7C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendPacketOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}
}
