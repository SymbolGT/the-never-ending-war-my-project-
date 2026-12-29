using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003C")]
public struct SessionsManagerCreateSessionCallbackInfo
{
	[Token(Token = "0x4000111")]
	[FieldOffset(Offset = "0x0")]
	public string SessionToCreateName;

	[Token(Token = "0x4000112")]
	[FieldOffset(Offset = "0x8")]
	public Result ResultCode;

	[Token(Token = "0x6000198")]
	[Address(RVA = "0x1C10B74", Offset = "0x1C0CB74", Length = "0x28")]
	public SessionsManagerCreateSessionCallbackInfo(string sessionToCreateName, Result resultCode)
	{
		SessionToCreateName = sessionToCreateName;
		// not recovered: Method not found @1833880
		ResultCode = resultCode;
	}
}
