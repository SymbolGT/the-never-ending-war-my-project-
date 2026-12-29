using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003C")]
public struct SessionsManagerCreateSessionCallbackInfo(string sessionToCreateName, Result resultCode)
{
	[Token(Token = "0x4000111")]
	[FieldOffset(Offset = "0x0")]
	public string SessionToCreateName = null;

	[Token(Token = "0x4000112")]
	[FieldOffset(Offset = "0x8")]
	public Result ResultCode = Result.Success;
}
