using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000795")]
internal struct UnprotectMessageOptionsInternal : ISettable<UnprotectMessageOptions>, IDisposable
{
	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Data;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001F66")]
	[Address(RVA = "0x1BBD66C", Offset = "0x1BB966C", Length = "0x90")]
	public unsafe void Set(ref UnprotectMessageOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<UnprotectMessageOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		ArraySegment<byte> arraySegment = other.Data__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatClient.UnprotectMessageOptions&)+8]
		Helper.Set(arraySegment, ref *(IntPtr*)null, out arrayLength);
		m_OutBufferSizeBytes = other.OutBufferSizeBytes__BackingField;
	}

	[Token(Token = "0x6001F67")]
	[Address(RVA = "0x1BBF928", Offset = "0x1BBB928", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UnprotectMessageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
