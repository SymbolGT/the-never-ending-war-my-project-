using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000096")]
public static class Avatar
{
	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x2F70354", Offset = "0x2F6C354", Length = "0x260")]
	public static Request<AvatarEditorResult> LaunchAvatarEditor(AvatarEditorOptions options = null)
	{
		return null;
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x2F705B4", Offset = "0x2F6C5B4", Length = "0x28C")]
	public static Request<AvatarEditorResult> UpdateMetaData(string avatarMetaData, string imageFilePath)
	{
		return null;
	}
}
