using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000500")]
internal delegate void OnQueryLeaderboardDefinitionsCompleteCallbackInternal(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data);
