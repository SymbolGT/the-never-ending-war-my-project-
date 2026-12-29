using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DA")]
internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
{
	[Token(Token = "0x4000393")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000394")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000395")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000396")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x4000397")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IsLastChunk;

	[Token(Token = "0x4000398")]
	[FieldOffset(Offset = "0x20")]
	private uint m_DataChunkLengthBytes;

	[Token(Token = "0x4000399")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_DataChunk;

	[Token(Token = "0x170000C9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x1B51F40", Offset = "0x1B4DF40", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000602")]
	[Address(RVA = "0x1B51F48", Offset = "0x1B4DF48", Length = "0x134")]
	public unsafe void Get(out ReadFileDataCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.Filename__BackingField = null;
		other.DataChunk__BackingField = (ArraySegment<byte>)0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_Filename, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
		other.TotalFileSizeBytes__BackingField = m_TotalFileSizeBytes;
		Helper.Get(m_IsLastChunk, out bool to3);
		other.IsLastChunk__BackingField = to3;
		Helper.Get(m_DataChunk, out ArraySegment<byte> to4, m_DataChunkLengthBytes);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to4;
		// not recovered: Method not found @1833880
	}
}
