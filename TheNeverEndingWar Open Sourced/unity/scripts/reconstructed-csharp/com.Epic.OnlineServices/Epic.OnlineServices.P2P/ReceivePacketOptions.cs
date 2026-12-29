using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8)]
[Token(Token = "0x2000855")]
public struct ReceivePacketOptions
{
	[Token(Token = "0x4001758")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	internal byte[] m_RequestedChannel;

	[Token(Token = "0x170008AE")]
	[field: Token(Token = "0x4001759")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60022BF")]
		[Address(RVA = "0x1BCF0C0", Offset = "0x1BCB0C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022C0")]
		[Address(RVA = "0x1BCF0C8", Offset = "0x1BCB0C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008AF")]
	[field: Token(Token = "0x400175A")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	public uint MaxDataSizeBytes
	{
		[Token(Token = "0x60022C1")]
		[Address(RVA = "0x1BCF0D0", Offset = "0x1BCB0D0", Length = "0x8")]
		get;
		[Token(Token = "0x60022C2")]
		[Address(RVA = "0x1BCF0D8", Offset = "0x1BCB0D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008B0")]
	public byte? RequestedChannel
	{
		[Token(Token = "0x60022C3")]
		[Address(RVA = "0x1BCF0E0", Offset = "0x1BCB0E0", Length = "0x40")]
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
		[Token(Token = "0x60022C4")]
		[Address(RVA = "0x1BCF120", Offset = "0x1BCB120", Length = "0xD0")]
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
