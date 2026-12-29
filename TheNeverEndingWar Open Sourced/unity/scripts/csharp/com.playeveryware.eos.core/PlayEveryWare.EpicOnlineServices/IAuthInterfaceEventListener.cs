using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006C")]
public interface IAuthInterfaceEventListener : IEOSOnAuthLogin, IEOSOnAuthLogout
{
}
