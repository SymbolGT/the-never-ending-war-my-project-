using System;
using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x200000C")]
public interface IEncryptor
{
	[Token(Token = "0x17000003")]
	int OpCodeCount
	{
		[Token(Token = "0x600006E")]
		get;
	}

	[Token(Token = "0x600006F")]
	void EncryptBlock(byte[] data, int ops, int salt);

	[Token(Token = "0x6000070")]
	void DecryptBlock(byte[] data, int ops, int salt);

	[Token(Token = "0x6000071")]
	int Encrypt(int value, int opts, int salt);

	[Token(Token = "0x6000072")]
	int Decrypt(int value, int opts, int salt);

	[Token(Token = "0x6000073")]
	long Encrypt(long value, int opts, int salt);

	[Token(Token = "0x6000074")]
	long Decrypt(long value, int opts, int salt);

	[Token(Token = "0x6000075")]
	float Encrypt(float value, int opts, int salt);

	[Token(Token = "0x6000076")]
	float Decrypt(float value, int opts, int salt);

	[Token(Token = "0x6000077")]
	double Encrypt(double value, int opts, int salt);

	[Token(Token = "0x6000078")]
	double Decrypt(double value, int opts, int salt);

	[Token(Token = "0x6000079")]
	byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt);

	[Token(Token = "0x600007A")]
	byte[] Decrypt(byte[] value, int offset, int byteLength, int ops, int salt);

	[Token(Token = "0x600007B")]
	byte[] Encrypt(string value, int ops, int salt);

	[Token(Token = "0x600007C")]
	string DecryptString(byte[] value, int offset, int stringBytesLength, int ops, int salt);

	[Token(Token = "0x600007D")]
	void DecryptInitializeArray(Array arr, byte[] data, int offset, int length, int ops, int salt);
}
