using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000748")]
internal struct RegisterEventParamDefInternal : ISettable<RegisterEventParamDef>, IDisposable
{
	[Token(Token = "0x4001412")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ParamName;

	[Token(Token = "0x4001413")]
	[FieldOffset(Offset = "0x8")]
	private AntiCheatCommonEventParamType m_ParamType;

	[Token(Token = "0x6001E6E")]
	[Address(RVA = "0x1BBB60C", Offset = "0x1BB760C", Length = "0x80")]
	public void Set(ref RegisterEventParamDef other)
	{
		Dispose();
		Helper.Set(other.ParamName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventParamDefInternal, IntPtr>(ref this));
		m_ParamType = other.ParamType__BackingField;
	}

	[Token(Token = "0x6001E6F")]
	[Address(RVA = "0x1BBB68C", Offset = "0x1BB768C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventParamDefInternal, IntPtr>(ref this));
	}
}
