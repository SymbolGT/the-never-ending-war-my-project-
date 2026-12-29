using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200087D")]
internal delegate void OnIncomingPacketQueueFullCallbackInternal(ref OnIncomingPacketQueueFullInfoInternal data);
