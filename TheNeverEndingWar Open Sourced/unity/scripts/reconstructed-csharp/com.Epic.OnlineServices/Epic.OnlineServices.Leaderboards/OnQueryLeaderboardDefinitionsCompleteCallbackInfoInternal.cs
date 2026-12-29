using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000503")]
internal struct OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardDefinitionsCompleteCallbackInfo>
{
	[Token(Token = "0x4000DCD")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000DCE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x170004FA")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001599")]
		[Address(RVA = "0x1B97148", Offset = "0x1B93148", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600159A")]
	[Address(RVA = "0x1B97150", Offset = "0x1B93150", Length = "0x90")]
	public unsafe void Get(out OnQueryLeaderboardDefinitionsCompleteCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.ClientData__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
	}
}
