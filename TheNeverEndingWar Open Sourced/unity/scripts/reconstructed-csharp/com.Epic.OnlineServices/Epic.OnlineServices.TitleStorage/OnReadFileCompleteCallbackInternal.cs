using System.Runtime.InteropServices;

namespace Epic.OnlineServices.TitleStorage;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20000CA")]
internal delegate void OnReadFileCompleteCallbackInternal(ref ReadFileCallbackInfoInternal data);
