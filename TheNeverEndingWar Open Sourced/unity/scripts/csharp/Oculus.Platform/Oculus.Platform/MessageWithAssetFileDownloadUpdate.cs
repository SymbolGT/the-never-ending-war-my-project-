using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000048")]
public class MessageWithAssetFileDownloadUpdate : Message<AssetFileDownloadUpdate>
{
	[Token(Token = "0x6000143")]
	[Address(RVA = "0x2F66BB0", Offset = "0x2F62BB0", Length = "0xAC")]
	public MessageWithAssetFileDownloadUpdate(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
