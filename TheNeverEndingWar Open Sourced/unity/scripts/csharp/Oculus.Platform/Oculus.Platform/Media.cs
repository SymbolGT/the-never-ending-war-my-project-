using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000C3")]
public static class Media
{
	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x2F80040", Offset = "0x2F7C040", Length = "0x2F0")]
	public static Request<ShareMediaResult> ShareToFacebook(string postTextSuggestion, string filePath, MediaContentType contentType)
	{
		return null;
	}
}
