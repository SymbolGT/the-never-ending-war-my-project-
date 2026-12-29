using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003E")]
public struct SessionsManagerDestroySessionCallbackInfo(string sessionToDestroyName, Result resultCode)
{
	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x0")]
	public string SessionToDestroyName = null;

	[Token(Token = "0x4000114")]
	[FieldOffset(Offset = "0x8")]
	public Result ResultCode = Result.Success;
}
