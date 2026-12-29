using System.Runtime.CompilerServices;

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
		int num = _0024SABtZc._0024gzpgAH(_1);
		int num2 = num >> 2;
		return (byte)(num2 & 1) != 0;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x1A3DCC4", Offset = "0x1A39CC4", Length = "0x18")]
	public static bool IsCheater(int _1)
	{
		int num = _0024SABtZc._0024gzpgAH(_1);
		int num2 = num >> 5;
		return (byte)(num2 & 1) != 0;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x1A3DCDC", Offset = "0x1A39CDC", Length = "0x70")]
	public static void KickPlayer(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7C78]
		object obj = 0;
		int num = _0024SABtZc._0024gzpgAH(_1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+98]
		object obj3 = 0;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x1A3DD4C", Offset = "0x1A39D4C", Length = "0x70")]
	public static void BanPlayer(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7C78]
		object obj = 0;
		int num = _0024SABtZc._0024gzpgAH(_1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+98]
		object obj3 = 0;
	}

	[Token(Token = "0x600014A")]
	[Address(RVA = "0x1A3DDBC", Offset = "0x1A39DBC", Length = "0x80")]
	static AntiCheat()
	{
		// not recovered: Unmanaged memory load: [3CD7C78]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 1;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
		object obj5 = 0;
		_ = 1;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X8_v7+98]
		object obj7 = 0;
		_ = 1;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v42 @ X8_v9+98]
		object obj9 = 0;
		_ = 1;
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v11+98]
		object obj11 = 0;
		_ = 1065353216;
	}
}
