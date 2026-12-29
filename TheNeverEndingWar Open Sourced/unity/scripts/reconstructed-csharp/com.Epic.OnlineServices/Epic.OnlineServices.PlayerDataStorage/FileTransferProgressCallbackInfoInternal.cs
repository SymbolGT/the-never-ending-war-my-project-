using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000366")]
internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
{
	[Token(Token = "0x40009DB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40009DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x18")]
	private uint m_BytesTransferred;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x17000367")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F99")]
		[Address(RVA = "0x1B7B560", Offset = "0x1B77560", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0x1B7B568", Offset = "0x1B77568", Length = "0xFC")]
	public unsafe void Get(out FileTransferProgressCallbackInfo other)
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
		_ = m_BytesTransferred;
		_ = m_TotalFileSizeBytes;
	}
}
