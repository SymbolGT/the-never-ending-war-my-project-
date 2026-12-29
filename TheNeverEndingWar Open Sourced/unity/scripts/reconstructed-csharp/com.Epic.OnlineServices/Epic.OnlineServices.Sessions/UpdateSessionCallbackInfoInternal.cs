using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C3")]
internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>
{
	[Token(Token = "0x40005B9")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SessionId;

	[Token(Token = "0x17000199")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x1B60B64", Offset = "0x1B5CB64", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x1B60B6C", Offset = "0x1B5CB6C", Length = "0xE0")]
	public unsafe void Get(out UpdateSessionCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.SessionName__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_SessionName, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_SessionId, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to3;
		// not recovered: Method not found @1833880
	}
}
