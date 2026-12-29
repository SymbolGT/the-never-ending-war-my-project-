using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Metrics;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000030")]
public class EOSMetricsManager : IEOSSubManager, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x40000E4")]
	[FieldOffset(Offset = "0x10")]
	private bool sessionActive;

	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x18")]
	private MetricsInterface metricsHandle;

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x1C0C908", Offset = "0x1C08908", Length = "0x84")]
	public EOSMetricsManager()
	{
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x1C0C98C", Offset = "0x1C0898C", Length = "0x8")]
	public bool IsSessionActive()
	{
		return false;
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0x1C0C994", Offset = "0x1C08994", Length = "0x2B4")]
	public void BeginSession(string DisplayName, UserControllerType ControllerType = UserControllerType.Unknown, string ServerIp = null, string SessionId = null)
	{
	}

	[Token(Token = "0x600016A")]
	[Address(RVA = "0x1C0CC48", Offset = "0x1C08C48", Length = "0x210")]
	public void EndSession()
	{
	}

	[Token(Token = "0x600016B")]
	[Address(RVA = "0x1C0CE58", Offset = "0x1C08E58", Length = "0x4")]
	public void OnAuthLogin(LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x1C0CE5C", Offset = "0x1C08E5C", Length = "0x10")]
	public void OnAuthLogout(LogoutCallbackInfo logoutCallbackInfo)
	{
	}
}
