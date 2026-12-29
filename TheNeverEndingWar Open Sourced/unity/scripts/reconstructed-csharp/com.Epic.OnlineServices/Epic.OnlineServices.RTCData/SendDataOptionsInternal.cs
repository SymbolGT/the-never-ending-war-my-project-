using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FE")]
internal struct SendDataOptionsInternal : ISettable<SendDataOptions>, IDisposable
{
	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000648")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000649")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400064A")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Data;

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0x1B6471C", Offset = "0x1B6071C", Length = "0xA0")]
	public unsafe void Set(ref SendDataOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.RoomName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
		ArraySegment<byte> arraySegment = other.Data__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.RTCData.SendDataOptions&)+18]
		Helper.Set(arraySegment, ref *(IntPtr*)null, out arrayLength);
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0x1B64C40", Offset = "0x1B60C40", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SendDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
