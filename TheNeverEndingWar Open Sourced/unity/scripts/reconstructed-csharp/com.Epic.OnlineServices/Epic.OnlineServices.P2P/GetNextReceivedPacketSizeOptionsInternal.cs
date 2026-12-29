using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8, Size = 24)]
[Token(Token = "0x2000853")]
internal struct GetNextReceivedPacketSizeOptionsInternal : ISettable<GetNextReceivedPacketSizeOptions>, IDisposable
{
	[Token(Token = "0x400173C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400173D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400173E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private IntPtr m_RequestedChannel;

	[Token(Token = "0x60022A1")]
	[Address(RVA = "0x1BCCAA8", Offset = "0x1BC8AA8", Length = "0x94")]
	public void Set(ref GetNextReceivedPacketSizeOptions other)
	{
		m_ApiVersion = 2;
		ProductUserId productUserId = other.LocalUserId__BackingField;
		m_LocalUserId = ((Handle)productUserId).InnerHandle__BackingField;
		m_RequestedChannel = (IntPtr)0;
		byte? requestedChannel = other.RequestedChannel;
		object obj = (Nullable)requestedChannel & 0xFF;
		if (obj != null)
		{
			IntPtr requestedChannel2 = Helper.AddPinnedBuffer(other.m_RequestedChannel);
			m_RequestedChannel = requestedChannel2;
		}
	}

	[Token(Token = "0x60022A2")]
	[Address(RVA = "0x1BCCB3C", Offset = "0x1BC8B3C", Length = "0xCC")]
	public void Set(ref GetNextReceivedPacketSizeOptions? other)
	{
		if ((GetNextReceivedPacketSizeOptions)other != (GetNextReceivedPacketSizeOptions)(object)0)
		{
			object obj = 0;
			m_ApiVersion = 2;
			GetNextReceivedPacketSizeOptions value = other.Value;
			// not recovered: Unmanaged memory load: [v41 @ X1_v2+10]
			m_LocalUserId = (IntPtr)0;
			m_RequestedChannel = (IntPtr)0;
			GetNextReceivedPacketSizeOptions value2 = other.Value;
			GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions = default;
			byte? requestedChannel = getNextReceivedPacketSizeOptions.RequestedChannel;
			object obj2 = (Nullable)requestedChannel & 0xFF;
			if (obj2 != null)
			{
				GetNextReceivedPacketSizeOptions value3 = other.Value;
				IntPtr requestedChannel2 = Helper.AddPinnedBuffer((byte[])value3);
				m_RequestedChannel = requestedChannel2;
			}
		}
	}

	[Token(Token = "0x60022A3")]
	[Address(RVA = "0x1BCCC08", Offset = "0x1BC8C08", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetNextReceivedPacketSizeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetNextReceivedPacketSizeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
