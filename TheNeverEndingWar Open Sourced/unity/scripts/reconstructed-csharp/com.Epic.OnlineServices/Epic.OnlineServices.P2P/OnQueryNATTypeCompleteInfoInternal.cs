using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088F")]
internal struct OnQueryNATTypeCompleteInfoInternal : ICallbackInfoInternal, IGettable<OnQueryNATTypeCompleteInfo>
{
	[Token(Token = "0x40017EE")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40017EF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017F0")]
	[FieldOffset(Offset = "0x10")]
	private NATType m_NATType;

	[Token(Token = "0x170008EC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600238B")]
		[Address(RVA = "0x1BD1A5C", Offset = "0x1BCDA5C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600238C")]
	[Address(RVA = "0x1BD1A64", Offset = "0x1BCDA64", Length = "0x9C")]
	public unsafe void Get(out OnQueryNATTypeCompleteInfo other)
	{
		other.ClientData__BackingField = null;
		other.NATType__BackingField = NATType.Unknown;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		_ = m_NATType;
	}
}
