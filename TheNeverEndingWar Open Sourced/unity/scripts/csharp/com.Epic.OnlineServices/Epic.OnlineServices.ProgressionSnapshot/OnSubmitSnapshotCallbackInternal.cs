using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200030C")]
internal delegate void OnSubmitSnapshotCallbackInternal(ref SubmitSnapshotCallbackInfoInternal data);
