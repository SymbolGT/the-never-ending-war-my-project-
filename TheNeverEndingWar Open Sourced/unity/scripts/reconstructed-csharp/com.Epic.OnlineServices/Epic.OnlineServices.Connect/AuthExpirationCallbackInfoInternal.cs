using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000681")]
internal struct AuthExpirationCallbackInfoInternal : ICallbackInfoInternal, IGettable<AuthExpirationCallbackInfo>
{
	[Token(Token = "0x400119D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400119E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700069B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B5E")]
		[Address(RVA = "0x1BAEF20", Offset = "0x1BAAF20", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001B5F")]
	[Address(RVA = "0x1BAEF28", Offset = "0x1BAAF28", Length = "0xC8")]
	public unsafe void Get(out AuthExpirationCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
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
	}
}
