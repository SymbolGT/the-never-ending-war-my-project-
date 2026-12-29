using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x200001C")]
public class DirectoryPathFieldAttribute : ConfigFieldAttribute
{
	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1BD59AC", Offset = "0x1BD19AC", Length = "0x14")]
	public DirectoryPathFieldAttribute(string label, string tooltip = null, int group = -1)
		: base(label, ConfigFieldType.DirectoryPath, tooltip, group)
	{
	}
}
