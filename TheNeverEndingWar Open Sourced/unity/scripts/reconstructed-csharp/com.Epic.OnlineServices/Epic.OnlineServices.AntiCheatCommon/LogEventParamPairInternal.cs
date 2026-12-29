using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Set(ref LogEventParamPair other)
	{
		LogEventParamPairParamValue? logEventParamPairParamValue = default;
		object obj = (object)(&logEventParamPairParamValue);
		Dispose();
		// not recovered: Method not found @3AE3D60
		obj = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		object obj2 = default;
		logEventParamPairParamValue = (LogEventParamPairParamValue)(&obj2);
		// not recovered: Method not found @3AE3D60
		object obj3 = default;
		Helper.Set((LogEventParamPairParamValue?)(object)(&obj3), ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairInternal, LogEventParamPairParamValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPair&)+74]
		m_ParamValueType = AntiCheatCommonEventParamType.Invalid;
	}

	[Token(Token = "0x6001D9E")]
	[Address(RVA = "0x1BBA220", Offset = "0x1BB6220", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairInternal, LogEventParamPairParamValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
