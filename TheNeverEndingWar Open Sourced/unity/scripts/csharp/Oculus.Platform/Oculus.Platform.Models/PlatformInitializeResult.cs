using System.ComponentModel;
using Cpp2ILInjected;

namespace Oculus.Platform.Models;

[Token(Token = "0x20000FC")]
public enum PlatformInitializeResult
{
	[Description("SUCCESS")]
	[Token(Token = "0x40002EA")]
	Success = 0,
	[Description("UNINITIALIZED")]
	[Token(Token = "0x40002EB")]
	Uninitialized = -1,
	[Description("PRE_LOADED")]
	[Token(Token = "0x40002EC")]
	PreLoaded = -2,
	[Description("FILE_INVALID")]
	[Token(Token = "0x40002ED")]
	FileInvalid = -3,
	[Description("SIGNATURE_INVALID")]
	[Token(Token = "0x40002EE")]
	SignatureInvalid = -4,
	[Description("UNABLE_TO_VERIFY")]
	[Token(Token = "0x40002EF")]
	UnableToVerify = -5,
	[Description("VERSION_MISMATCH")]
	[Token(Token = "0x40002F0")]
	VersionMismatch = -6,
	[Description("UNKNOWN")]
	[Token(Token = "0x40002F1")]
	Unknown = -7,
	[Description("INVALID_CREDENTIALS")]
	[Token(Token = "0x40002F2")]
	InvalidCredentials = -8,
	[Description("NOT_ENTITLED")]
	[Token(Token = "0x40002F3")]
	NotEntitled = -9
}
