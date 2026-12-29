using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000017")]
public class ButtonFieldAttribute : ConfigFieldAttribute
{
	[Token(Token = "0x600004A")]
	[Address(RVA = "0x1BD55B8", Offset = "0x1BD15B8", Length = "0x14")]
	public ButtonFieldAttribute(string label, string tooltip = null, int group = -1)
		: base(PlatformManager.Platform.Unknown, null, ConfigFieldType.Text, null, 0)
	{
	}
}
