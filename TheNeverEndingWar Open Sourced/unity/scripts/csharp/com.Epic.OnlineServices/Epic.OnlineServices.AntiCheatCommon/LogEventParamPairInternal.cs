using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000726")]
internal struct LogEventParamPairInternal : ISettable<LogEventParamPair>, IDisposable
{
	[Token(Token = "0x4001367")]
	[FieldOffset(Offset = "0x0")]
	private AntiCheatCommonEventParamType m_ParamValueType;

	[Token(Token = "0x4001368")]
	[FieldOffset(Offset = "0x8")]
	private LogEventParamPairParamValueInternal m_ParamValue;

	[Token(Token = "0x6001D9D")]
	[Address(RVA = "0x1BBA14C", Offset = "0x1BB614C", Length = "0xD4")]
	public void Set(ref LogEventParamPair other)
	{
	}

	[Token(Token = "0x6001D9E")]
	[Address(RVA = "0x1BBA220", Offset = "0x1BB6220", Length = "0x58")]
	public void Dispose()
	{
	}
}
