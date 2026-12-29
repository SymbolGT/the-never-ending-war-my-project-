using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A6")]
internal struct InstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<InstallModCallbackInfo>
{
	[Token(Token = "0x4000A74")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A75")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A76")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A77")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Mod;

	[Token(Token = "0x170003AC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60010A3")]
		[Address(RVA = "0x1B807E8", Offset = "0x1B7C7E8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60010A4")]
	[Address(RVA = "0x1B807F0", Offset = "0x1B7C7F0", Length = "0x128")]
	public unsafe void Get(out InstallModCallbackInfo other)
	{
		_ = 0;
		other.ResultCode__BackingField = Result.Success;
		other.ClientData__BackingField = null;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDDEF8]
		object obj2 = 0;
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientData, out object to);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj5 = to;
		// not recovered: Method not found @1833880
		Helper.Get<ModIdentifierInternal, ModIdentifier>(m_Mod, out ModIdentifier? _);
		object obj6 = obj5 + 16;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
	}
}
