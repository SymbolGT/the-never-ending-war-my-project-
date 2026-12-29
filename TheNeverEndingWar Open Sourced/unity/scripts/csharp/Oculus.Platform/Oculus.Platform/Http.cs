using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000AB")]
public static class Http
{
	[Token(Token = "0x6000254")]
	[Address(RVA = "0x2F77DAC", Offset = "0x2F73DAC", Length = "0x260")]
	public static Request<string> Get(string url)
	{
		return null;
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x2F7800C", Offset = "0x2F7400C", Length = "0x28C")]
	public static Request<string> GetToFile(string url, string diskFile)
	{
		return null;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x2F78298", Offset = "0x2F74298", Length = "0x320")]
	public static Request<string> MultiPartPost(string url, string filepathParamName, string filepath, string accessToken, Dictionary<string, string> postParams)
	{
		return null;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x2F785B8", Offset = "0x2F745B8", Length = "0x260")]
	public static Request<string> Post(string url)
	{
		return null;
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x2F78818", Offset = "0x2F74818", Length = "0x1D0")]
	public static void SetTransferNotificationCallback(Message<Oculus.Platform.Models.HttpTransferUpdate>.Callback callback)
	{
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x2F789E8", Offset = "0x2F749E8", Length = "0x28C")]
	public static Request<long> StartTransfer(string url, Dictionary<string, string> headers)
	{
		return null;
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x2F78C74", Offset = "0x2F74C74", Length = "0x2F0")]
	public static Request<bool> Write(long transferId, byte[] bytes, UIntPtr length)
	{
		return null;
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x2F78F64", Offset = "0x2F74F64", Length = "0x264")]
	public static Request WriteEom(long transferId)
	{
		return null;
	}
}
