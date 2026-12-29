using System.Reflection;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200001E")]
public struct FieldValidatorFailure(FieldInfo failingField, FieldValidatorAttribute failingAttribute, string failingMessage)
{
	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x0")]
	public FieldInfo FieldInfo = null;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x8")]
	public FieldValidatorAttribute FailingAttribute = null;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x10")]
	public string FailingMessage = null;
}
