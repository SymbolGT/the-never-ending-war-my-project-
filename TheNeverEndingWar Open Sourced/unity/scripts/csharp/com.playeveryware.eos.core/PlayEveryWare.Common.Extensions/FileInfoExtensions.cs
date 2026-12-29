using System.Diagnostics;
using System.IO;
using Cpp2ILInjected;

namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x2000008")]
public static class FileInfoExtensions
{
	[Token(Token = "0x4000010")]
	private const int ReadBytesBufferSize = 8;

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x1BD2760", Offset = "0x1BCE760", Length = "0x3B0")]
	public static string ComputeSHA(this FileInfo fileInfo)
	{
		return null;
	}

	[Conditional("ENABLE_FILEINFO_EXTENSIONS_DEBUG")]
	[Token(Token = "0x600001D")]
	[Address(RVA = "0x1BD2B10", Offset = "0x1BCEB10", Length = "0x18C")]
	private static void LogInequalityReason(FileInfo one, FileInfo two, string reason)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x1BD2C9C", Offset = "0x1BCEC9C", Length = "0x470")]
	public static bool AreContentsSemanticallyEqual(this FileInfo fileInfo, FileInfo other)
	{
		return false;
	}
}
