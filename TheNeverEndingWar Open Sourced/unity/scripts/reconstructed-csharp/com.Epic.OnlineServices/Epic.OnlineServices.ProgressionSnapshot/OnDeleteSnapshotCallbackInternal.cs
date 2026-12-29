using System.Runtime.InteropServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000309")]
internal delegate void OnDeleteSnapshotCallbackInternal(ref DeleteSnapshotCallbackInfoInternal data);
