using System;
using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000065")]
public interface IFileTransferRequest : IDisposable
{
	[Token(Token = "0x60001FC")]
	Result CancelRequest();

	[Token(Token = "0x60001FD")]
	void Release();
}
