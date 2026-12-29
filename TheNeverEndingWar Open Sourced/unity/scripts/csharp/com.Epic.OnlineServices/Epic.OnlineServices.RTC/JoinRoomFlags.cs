using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Flags]
[Token(Token = "0x20002D2")]
public enum JoinRoomFlags : uint
{
	[Token(Token = "0x4000862")]
	None = 0u,
	[Token(Token = "0x4000863")]
	EnableEcho = 1u,
	[Token(Token = "0x4000864")]
	EnableDatachannel = 4u,
	[Token(Token = "0x4000865")]
	ReservedVoiceFeature = 8u,
	[Token(Token = "0x4000866")]
	ReservedVoiceFeature2 = 0x10u
}
