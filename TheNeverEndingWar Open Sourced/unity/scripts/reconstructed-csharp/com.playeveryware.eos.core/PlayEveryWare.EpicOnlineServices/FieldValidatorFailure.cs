using System.Reflection;
using System.Runtime.CompilerServices;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200001E")]
public struct FieldValidatorFailure
{
	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x0")]
	public FieldInfo FieldInfo;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x8")]
	public FieldValidatorAttribute FailingAttribute;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x10")]
	public string FailingMessage;

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1BD59C8", Offset = "0x1BD19C8", Length = "0x44")]
	public unsafe FieldValidatorFailure(FieldInfo failingField, FieldValidatorAttribute failingAttribute, string failingMessage)
	{
		FieldInfo = failingField;
		// not recovered: Method not found @1833880
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		obj = failingAttribute;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		obj2 = failingMessage;
		// not recovered: Method not found @1833880
	}
}
