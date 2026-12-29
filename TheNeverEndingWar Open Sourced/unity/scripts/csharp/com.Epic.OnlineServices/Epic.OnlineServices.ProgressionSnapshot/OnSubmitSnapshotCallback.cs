using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030B")]
public delegate void OnSubmitSnapshotCallback(ref SubmitSnapshotCallbackInfo data);
