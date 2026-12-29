using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053B")]
internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>
{
	[Token(Token = "0x4000E43")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E44")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E45")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_CountryCode;

	[Token(Token = "0x4000E46")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AgeOfConsent;

	[Token(Token = "0x17000531")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001670")]
		[Address(RVA = "0x1B9AE68", Offset = "0x1B96E68", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001671")]
	[Address(RVA = "0x1B9AE70", Offset = "0x1B96E70", Length = "0xC8")]
	public unsafe void Get(out QueryAgeGateCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.CountryCode__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_CountryCode, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		_ = m_AgeOfConsent;
	}
}
