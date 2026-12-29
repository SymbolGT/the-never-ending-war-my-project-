using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CE")]
internal struct CreatePlayerSanctionAppealCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreatePlayerSanctionAppealCallbackInfo>
{
	[Token(Token = "0x40005CC")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005CD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005CE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReferenceId;

	[Token(Token = "0x170001A2")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x1B612FC", Offset = "0x1B5D2FC", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600095F")]
	[Address(RVA = "0x1B61304", Offset = "0x1B5D304", Length = "0xC0")]
	public unsafe void Get(out CreatePlayerSanctionAppealCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.ReferenceId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_ReferenceId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
