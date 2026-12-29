using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x200070F")]
internal struct UnprotectMessageOptionsInternal : ISettable<UnprotectMessageOptions>, IDisposable
{
	[Token(Token = "0x40012DF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012E0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40012E1")]
	[FieldOffset(Offset = "0x10")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x40012E2")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Data;

	[Token(Token = "0x40012E3")]
	[FieldOffset(Offset = "0x20")]
	private uint m_OutBufferSizeBytes;

	[Token(Token = "0x6001D8C")]
	[Address(RVA = "0x1BB904C", Offset = "0x1BB504C", Length = "0x98")]
	public unsafe void Set(ref UnprotectMessageOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle__BackingField;
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<UnprotectMessageOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		ArraySegment<byte> arraySegment = other.Data__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatServer.UnprotectMessageOptions&)+10]
		Helper.Set(arraySegment, ref *(IntPtr*)null, out arrayLength);
		m_OutBufferSizeBytes = other.OutBufferSizeBytes__BackingField;
	}

	[Token(Token = "0x6001D8D")]
	[Address(RVA = "0x1BBA020", Offset = "0x1BB6020", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UnprotectMessageOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
