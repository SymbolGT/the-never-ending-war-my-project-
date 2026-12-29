using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AA")]
internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	[Token(Token = "0x400121D")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400121E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400121F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001220")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x170006CA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001C00")]
		[Address(RVA = "0x1BB2088", Offset = "0x1BAE088", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001C01")]
	[Address(RVA = "0x1BB2090", Offset = "0x1BAE090", Length = "0x108")]
	public unsafe void Get(out LoginCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDFC68]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}
}
