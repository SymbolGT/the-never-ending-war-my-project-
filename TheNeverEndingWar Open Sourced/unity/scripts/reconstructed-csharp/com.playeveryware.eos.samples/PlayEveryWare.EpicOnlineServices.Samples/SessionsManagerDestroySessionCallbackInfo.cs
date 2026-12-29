using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003E")]
public struct SessionsManagerDestroySessionCallbackInfo
{
	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x0")]
	public string SessionToDestroyName;

	[Token(Token = "0x4000114")]
	[FieldOffset(Offset = "0x8")]
	public Result ResultCode;

	[Token(Token = "0x600019D")]
	[Address(RVA = "0x1C10D08", Offset = "0x1C0CD08", Length = "0x28")]
	public SessionsManagerDestroySessionCallbackInfo(string sessionToDestroyName, Result resultCode)
	{
		SessionToDestroyName = sessionToDestroyName;
		// not recovered: Method not found @1833880
		ResultCode = resultCode;
	}
}
