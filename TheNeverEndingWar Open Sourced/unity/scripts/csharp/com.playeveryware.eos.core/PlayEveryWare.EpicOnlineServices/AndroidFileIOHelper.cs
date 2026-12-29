using Cpp2ILInjected;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200000F")]
public class AndroidFileIOHelper
{
	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1BD35F8", Offset = "0x1BCF5F8", Length = "0x238")]
	public static bool FileExists(string filePath)
	{
		return false;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1BD3830", Offset = "0x1BCF830", Length = "0x1AC")]
	public static string ReadAllText(string filePath)
	{
		return null;
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x1BD39DC", Offset = "0x1BCF9DC", Length = "0x384")]
	private static string ProcessRequest(string filePath, UnityWebRequest request)
	{
		return null;
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x1BD3D60", Offset = "0x1BCFD60", Length = "0x8")]
	public AndroidFileIOHelper()
	{
	}
}
