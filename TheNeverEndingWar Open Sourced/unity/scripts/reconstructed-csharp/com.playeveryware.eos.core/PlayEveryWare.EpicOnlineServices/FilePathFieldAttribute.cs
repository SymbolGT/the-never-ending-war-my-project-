using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000021")]
public class FilePathFieldAttribute : ConfigFieldAttribute
{
	[Token(Token = "0x1700000E")]
	[field: Token(Token = "0x400003F")]
	[field: FieldOffset(Offset = "0x38")]
	public string Extension
	{
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x1BD63DC", Offset = "0x1BD23DC", Length = "0x8")]
		get;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x1BD63E4", Offset = "0x1BD23E4", Length = "0x34")]
	public FilePathFieldAttribute(string label, string extension, string tooltip = null, int group = -1)
		: base(label, ConfigFieldType.FilePath, tooltip, group)
	{
		object obj = this + 56;
		obj = extension;
		// not recovered: Method not found @1833880
	}
}
