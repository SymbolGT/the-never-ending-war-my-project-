using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000399")]
internal struct WriteFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileCallbackInfo>
{
	[Token(Token = "0x4000A42")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A43")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A44")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A45")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Filename;

	[Token(Token = "0x17000394")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001067")]
		[Address(RVA = "0x1B80108", Offset = "0x1B7C108", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001068")]
	[Address(RVA = "0x1B80110", Offset = "0x1B7C110", Length = "0xF4")]
	public unsafe void Get(out WriteFileCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_Filename, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to2;
		// not recovered: Method not found @1833880
	}
}
