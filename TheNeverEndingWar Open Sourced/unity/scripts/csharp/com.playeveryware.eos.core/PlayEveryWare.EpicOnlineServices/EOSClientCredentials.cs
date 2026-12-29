using System;
using System.Text.RegularExpressions;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000063")]
public class EOSClientCredentials : IEquatable<EOSClientCredentials>
{
	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x10")]
	public string ClientId;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x18")]
	public string ClientSecret;

	[Token(Token = "0x4000124")]
	private static readonly Regex s_invalidEncryptionKeyRegex;

	[Token(Token = "0x17000025")]
	[field: Token(Token = "0x4000123")]
	[field: FieldOffset(Offset = "0x20")]
	public string EncryptionKey
	{
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x1BE7038", Offset = "0x1BE3038", Length = "0x8")]
		get;
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x1BE7040", Offset = "0x1BE3040", Length = "0x8")]
		set;
	}

	[JsonIgnore]
	[Token(Token = "0x17000026")]
	public bool IsComplete
	{
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x1BD5848", Offset = "0x1BD1848", Length = "0x3C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1BE7048", Offset = "0x1BE3048", Length = "0x9C")]
	static EOSClientCredentials()
	{
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1BE70E4", Offset = "0x1BE30E4", Length = "0x6C")]
	public EOSClientCredentials()
	{
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1BE7150", Offset = "0x1BE3150", Length = "0x1D4")]
	public static string GenerateEncryptionKey()
	{
		return null;
	}

	[JsonConstructor]
	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1BDB4B8", Offset = "0x1BD74B8", Length = "0x60")]
	public EOSClientCredentials(string clientId, string clientSecret, string encryptionKey)
	{
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1BE7324", Offset = "0x1BE3324", Length = "0x9C")]
	public static bool IsEncryptionKeyValid(string encryptionKey)
	{
		return false;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1BE0140", Offset = "0x1BDC140", Length = "0x58")]
	public bool IsEncryptionKeyValid()
	{
		return false;
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1BE73C0", Offset = "0x1BE33C0", Length = "0x50")]
	public bool Equals(EOSClientCredentials other)
	{
		return false;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1BE7410", Offset = "0x1BE3410", Length = "0x8C")]
	public override bool Equals(object other)
	{
		return false;
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1BE749C", Offset = "0x1BE349C", Length = "0xD8")]
	public override int GetHashCode()
	{
		return 0;
	}
}
