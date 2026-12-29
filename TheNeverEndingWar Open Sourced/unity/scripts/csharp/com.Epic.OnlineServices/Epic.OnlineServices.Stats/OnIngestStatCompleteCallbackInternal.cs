using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20000ED")]
internal delegate void OnIngestStatCompleteCallbackInternal(ref IngestStatCompleteCallbackInfoInternal data);
