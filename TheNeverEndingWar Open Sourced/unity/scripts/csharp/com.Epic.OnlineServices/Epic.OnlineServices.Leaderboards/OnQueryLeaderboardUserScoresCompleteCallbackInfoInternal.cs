using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050D")]
internal struct OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardUserScoresCompleteCallbackInfo>
{
	[Token(Token = "0x4000DD9")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000DDA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000503")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60015BF")]
		[Address(RVA = "0x1B97AE8", Offset = "0x1B93AE8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60015C0")]
	[Address(RVA = "0x1B97AF0", Offset = "0x1B93AF0", Length = "0x90")]
	public void Get(out OnQueryLeaderboardUserScoresCompleteCallbackInfo other)
	{
		other = default;
	}
}
