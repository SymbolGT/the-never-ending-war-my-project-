using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000787")]
internal struct ProtectMessageOptionsInternal : ISettable<ProtectMessageOptions>, IDisposable
{
	[Token(Token = "0x4001496")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001497")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x4001498")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x4001499")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001F29")]
	[Address(RVA = "0x1BBCC90", Offset = "0x1BB8C90", Length = "0x90")]
	public unsafe void Set(ref ProtectMessageOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<ProtectMessageOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		ArraySegment<byte> arraySegment = other.Data__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatClient.ProtectMessageOptions&)+8]
		Helper.Set(arraySegment, ref *(IntPtr*)null, out arrayLength);
		m_OutBufferSizeBytes = other.OutBufferSizeBytes__BackingField;
	}

	[Token(Token = "0x6001F2A")]
	[Address(RVA = "0x1BBF250", Offset = "0x1BBB250", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ProtectMessageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
