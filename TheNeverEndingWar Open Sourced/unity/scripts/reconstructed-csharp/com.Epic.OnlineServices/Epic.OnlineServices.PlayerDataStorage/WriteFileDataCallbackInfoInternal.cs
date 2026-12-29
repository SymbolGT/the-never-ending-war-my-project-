using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039B")]
internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>
{
	[Token(Token = "0x4000A4A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A4B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A4C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A4D")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataBufferLengthBytes;

	[Token(Token = "0x17000399")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001073")]
		[Address(RVA = "0x1B80254", Offset = "0x1B7C254", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001074")]
	[Address(RVA = "0x1B8025C", Offset = "0x1B7C25C", Length = "0xF4")]
	public unsafe void Get(out WriteFileDataCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.Filename__BackingField = null;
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
		_ = m_DataBufferLengthBytes;
	}
}
