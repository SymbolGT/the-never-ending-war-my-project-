using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000508")]
internal struct OnQueryLeaderboardRanksCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardRanksCompleteCallbackInfo>
{
	[Token(Token = "0x4000DD3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000DD4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000DD5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LeaderboardId;

	[Token(Token = "0x170004FF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60015AD")]
		[Address(RVA = "0x1B9760C", Offset = "0x1B9360C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60015AE")]
	[Address(RVA = "0x1B97614", Offset = "0x1B93614", Length = "0xC0")]
	public unsafe void Get(out OnQueryLeaderboardRanksCompleteCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LeaderboardId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_LeaderboardId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
