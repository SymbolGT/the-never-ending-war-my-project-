using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Serializable]
[Token(Token = "0x200007B")]
public class SampleSceneInfo
{
	[Token(Token = "0x4000215")]
	[FieldOffset(Offset = "0x10")]
	public string sceneName;

	[Token(Token = "0x4000216")]
	[FieldOffset(Offset = "0x18")]
	public string friendlyName;

	[Token(Token = "0x6000315")]
	[Address(RVA = "0x1C2FF38", Offset = "0x1C2BF38", Length = "0x8")]
	public SampleSceneInfo()
	{
	}
}
