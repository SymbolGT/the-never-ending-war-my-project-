using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006D")]
public interface IConnectInterfaceEventListener : IEOSOnConnectLogin, IEOSOnConnectLogout
{
}
