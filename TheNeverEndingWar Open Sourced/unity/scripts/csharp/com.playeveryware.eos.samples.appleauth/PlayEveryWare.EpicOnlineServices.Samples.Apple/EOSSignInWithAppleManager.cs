using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples.Apple;

[Token(Token = "0x2000002")]
public class EOSSignInWithAppleManager
{
	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1BED2C8", Offset = "0x1BE92C8", Length = "0x4")]
	public void Initialize()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1BED2CC", Offset = "0x1BE92CC", Length = "0x4")]
	public void Update()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1BED2D0", Offset = "0x1BE92D0", Length = "0xA8")]
	public void RequestTokenAndUsername(Action<string, string> callback)
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1BED378", Offset = "0x1BE9378", Length = "0x8")]
	public EOSSignInWithAppleManager()
	{
	}
}
