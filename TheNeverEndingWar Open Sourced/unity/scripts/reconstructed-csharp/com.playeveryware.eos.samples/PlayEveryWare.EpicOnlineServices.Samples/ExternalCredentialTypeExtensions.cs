using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CE")]
public static class ExternalCredentialTypeExtensions
{
	[Token(Token = "0x6000564")]
	[Address(RVA = "0x1C47390", Offset = "0x1C43390", Length = "0x1C")]
	public static bool IsDemoed(this ExternalCredentialType externalCredentialType)
	{
		bool flag = externalCredentialType < (ExternalCredentialType)19;
		object obj = !flag;
		object obj2 = ~obj;
		object obj3 = 278034 >> (int)externalCredentialType;
		return (byte)(obj2 & obj3) != 0;
	}
}
