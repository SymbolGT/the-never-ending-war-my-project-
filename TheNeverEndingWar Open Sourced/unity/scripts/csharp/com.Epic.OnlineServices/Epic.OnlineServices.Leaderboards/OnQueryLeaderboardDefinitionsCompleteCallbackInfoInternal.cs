using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600159A")]
	[Address(RVA = "0x1B97150", Offset = "0x1B93150", Length = "0x90")]
	public void Get(out OnQueryLeaderboardDefinitionsCompleteCallbackInfo other)
	{
		other = default;
	}
}
