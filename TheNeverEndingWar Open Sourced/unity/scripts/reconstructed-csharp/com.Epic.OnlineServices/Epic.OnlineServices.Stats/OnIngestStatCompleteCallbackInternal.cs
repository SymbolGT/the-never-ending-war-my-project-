using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Stats;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20000ED")]
internal delegate void OnIngestStatCompleteCallbackInternal(ref IngestStatCompleteCallbackInfoInternal data);
