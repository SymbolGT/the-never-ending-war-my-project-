using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000505")]
internal delegate void OnQueryLeaderboardRanksCompleteCallbackInternal(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data);
