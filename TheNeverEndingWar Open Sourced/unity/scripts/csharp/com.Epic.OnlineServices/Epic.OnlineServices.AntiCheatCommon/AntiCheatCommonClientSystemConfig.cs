using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Flags]
[Token(Token = "0x2000719")]
public enum AntiCheatCommonClientSystemConfig
{
	[Token(Token = "0x4001311")]
	None = 0,
	[Token(Token = "0x4001312")]
	CryptoProcessor = 1,
	[Token(Token = "0x4001313")]
	SecureBoot = 2,
	[Token(Token = "0x4001314")]
	KernelCodeIntegrity = 4,
	[Token(Token = "0x4001315")]
	Iommu = 8,
	[Token(Token = "0x4001316")]
	StableOSVersion = 0x10,
	[Token(Token = "0x4001317")]
	StrictInjectionPolicy = 0x20,
	[Token(Token = "0x4001318")]
	SecureFirmware = 0x40,
	[Token(Token = "0x4001319")]
	DmaRemapping = 0x80,
	[Token(Token = "0x400131A")]
	NoOutdatedOS = 0x100
}
