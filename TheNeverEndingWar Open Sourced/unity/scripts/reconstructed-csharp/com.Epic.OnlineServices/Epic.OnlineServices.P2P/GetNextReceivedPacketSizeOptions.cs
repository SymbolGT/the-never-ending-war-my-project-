using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000852")]
public struct GetNextReceivedPacketSizeOptions
{
	[Token(Token = "0x400173A")]
	[FieldOffset(Offset = "0x0")]
	internal byte[] m_RequestedChannel;

	[Token(Token = "0x170008AC")]
	[field: Token(Token = "0x400173B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600229D")]
		[Address(RVA = "0x1BCC988", Offset = "0x1BC8988", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600229E")]
		[Address(RVA = "0x1BCC990", Offset = "0x1BC8990", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008AD")]
	public byte? RequestedChannel
	{
		[Token(Token = "0x600229F")]
		[Address(RVA = "0x1BCC998", Offset = "0x1BC8998", Length = "0x40")]
		get
		{
			byte[] requestedChannel = m_RequestedChannel;
			if (m_RequestedChannel != null)
			{
				if (requestedChannel.Length != 0)
				{
					byte? b = requestedChannel[0];
					return (byte?)(object)0;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte?)(object)ex;
			}
			return (byte?)(object)0;
		}
		[Token(Token = "0x60022A0")]
		[Address(RVA = "0x1BCC9D8", Offset = "0x1BC89D8", Length = "0xD0")]
		set
		{
			object obj = (Nullable)value & 0xFF;
			if (obj != null)
			{
				byte[] requestedChannel = m_RequestedChannel;
				byte value2;
				byte? b = default;
				if (m_RequestedChannel != null)
				{
					value2 = b.Value;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD48C8]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					byte[] requestedChannel2 = default;
					m_RequestedChannel = requestedChannel2;
					// not recovered: Method not found @1833880
					requestedChannel = m_RequestedChannel;
					value2 = b.Value;
				}
				if (requestedChannel.Length == 0)
				{
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				requestedChannel[0] = value2;
			}
			else
			{
				m_RequestedChannel = null;
				// not recovered: Method not found @1833880
			}
		}
	}
}
