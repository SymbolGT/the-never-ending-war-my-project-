using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000047")]
public class MessageWithAssetFileDownloadResult : Message<AssetFileDownloadResult>
{
	[Token(Token = "0x6000142")]
	[Address(RVA = "0x2F66B04", Offset = "0x2F62B04", Length = "0xAC")]
	public MessageWithAssetFileDownloadResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
