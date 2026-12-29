using System.Runtime.CompilerServices;
using Cpp2ILInjected;

[Token(Token = "0x200002E")]
public static class AntiCheat
{
	[Token(Token = "0x400028A")]
	public static bool Enabled;

	[Token(Token = "0x400028B")]
	public static bool AutoKick;

	[Token(Token = "0x400028C")]
	public static bool AutoBan;

	[Token(Token = "0x400028D")]
	public static bool ReportCheaters;

	[Token(Token = "0x400028E")]
	public static bool IsAdmin;

	[Token(Token = "0x400028F")]
	public static bool GodMode;

	[Token(Token = "0x4000290")]
	public static bool InfiniteAmmo;

	[Token(Token = "0x4000291")]
	public static bool NoRecoil;

	[Token(Token = "0x4000292")]
	public static bool FlyMode;

	[Token(Token = "0x4000293")]
	public static float SpeedMultiplier;

	[Token(Token = "0x4000294")]
	public static int LastKicked;

	[Token(Token = "0x4000295")]
	public static int LastBanned;

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000146")]
	[Address(RVA = "0x1A3DCAC", Offset = "0x1A39CAC", Length = "0x18")]
	public static bool DetectMods(int _1)
	{
		return false;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x1A3DCC4", Offset = "0x1A39CC4", Length = "0x18")]
	public static bool IsCheater(int _1)
	{
		return false;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x1A3DCDC", Offset = "0x1A39CDC", Length = "0x70")]
	public static void KickPlayer(int _1)
	{
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x1A3DD4C", Offset = "0x1A39D4C", Length = "0x70")]
	public static void BanPlayer(int _1)
	{
	}
}
