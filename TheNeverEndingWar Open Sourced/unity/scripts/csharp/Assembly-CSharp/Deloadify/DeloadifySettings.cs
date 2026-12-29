using Cpp2ILInjected;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200023D")]
public class DeloadifySettings : ScriptableObject
{
	[Token(Token = "0x40017C0")]
	public const string FileName = "DeloadifySettings";

	[Token(Token = "0x40017C1")]
	[FieldOffset(Offset = "0x18")]
	public string serverUrl;

	[Token(Token = "0x40017C2")]
	[FieldOffset(Offset = "0x20")]
	public string metaAppId;

	[Token(Token = "0x40017C3")]
	[FieldOffset(Offset = "0x28")]
	public string answerKey;

	[Token(Token = "0x40017C4")]
	[FieldOffset(Offset = "0x30")]
	public bool lockByCode;

	[Token(Token = "0x40017C5")]
	private static DeloadifySettings loaded;

	[Token(Token = "0x60012BA")]
	[Address(RVA = "0x1A6E200", Offset = "0x1A6A200", Length = "0xDC")]
	public static DeloadifySettings Load()
	{
		return null;
	}

	[Token(Token = "0x60012BB")]
	[Address(RVA = "0x1A6E2DC", Offset = "0x1A6A2DC", Length = "0x78")]
	public DeloadifySettings()
	{
	}
}
