using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000046")]
public class MessageWithAssetFileDownloadCancelResult : Message<AssetFileDownloadCancelResult>
{
	[Token(Token = "0x6000141")]
	[Address(RVA = "0x2F66A58", Offset = "0x2F62A58", Length = "0xAC")]
	public MessageWithAssetFileDownloadCancelResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
