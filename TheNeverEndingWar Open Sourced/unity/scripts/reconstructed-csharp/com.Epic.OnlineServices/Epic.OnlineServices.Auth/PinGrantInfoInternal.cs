using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FD")]
internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>
{
	[Token(Token = "0x400161C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400161D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserCode;

	[Token(Token = "0x400161E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_VerificationURI;

	[Token(Token = "0x400161F")]
	[FieldOffset(Offset = "0x18")]
	private int m_ExpiresIn;

	[Token(Token = "0x4001620")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_VerificationURIComplete;

	[Token(Token = "0x600212E")]
	[Address(RVA = "0x1BC7848", Offset = "0x1BC3848", Length = "0xE0")]
	public unsafe void Get(out PinGrantInfo other)
	{
		other.UserCode__BackingField = null;
		other.ExpiresIn__BackingField = 0;
		Helper.Get(m_UserCode, out Utf8String to);
		other.UserCode__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_VerificationURI, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		other.ExpiresIn__BackingField = m_ExpiresIn;
		Helper.Get(m_VerificationURIComplete, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj2 = to3;
		// not recovered: Method not found @1833880
	}
}
