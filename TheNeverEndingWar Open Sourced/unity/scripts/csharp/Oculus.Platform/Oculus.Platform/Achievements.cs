using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000083")]
public static class Achievements
{
	[Token(Token = "0x6000198")]
	[Address(RVA = "0x2F69AD4", Offset = "0x2F65AD4", Length = "0x2AC")]
	public static Request<AchievementUpdate> AddCount(string name, ulong count)
	{
		return null;
	}

	[Token(Token = "0x6000199")]
	[Address(RVA = "0x2F69D80", Offset = "0x2F65D80", Length = "0x28C")]
	public static Request<AchievementUpdate> AddFields(string name, string fields)
	{
		return null;
	}

	[Token(Token = "0x600019A")]
	[Address(RVA = "0x2F6A00C", Offset = "0x2F6600C", Length = "0x21C")]
	public static Request<AchievementDefinitionList> GetAllDefinitions()
	{
		return null;
	}

	[Token(Token = "0x600019B")]
	[Address(RVA = "0x2F6A228", Offset = "0x2F66228", Length = "0x21C")]
	public static Request<AchievementProgressList> GetAllProgress()
	{
		return null;
	}

	[Token(Token = "0x600019C")]
	[Address(RVA = "0x2F6A444", Offset = "0x2F66444", Length = "0x260")]
	public static Request<AchievementDefinitionList> GetDefinitionsByName(string[] names)
	{
		return null;
	}

	[Token(Token = "0x600019D")]
	[Address(RVA = "0x2F6A6A4", Offset = "0x2F666A4", Length = "0x260")]
	public static Request<AchievementProgressList> GetProgressByName(string[] names)
	{
		return null;
	}

	[Token(Token = "0x600019E")]
	[Address(RVA = "0x2F6A904", Offset = "0x2F66904", Length = "0x260")]
	public static Request<AchievementUpdate> Unlock(string name)
	{
		return null;
	}

	[Token(Token = "0x600019F")]
	[Address(RVA = "0x2F6AB64", Offset = "0x2F66B64", Length = "0x224")]
	public static Request<AchievementDefinitionList> GetNextAchievementDefinitionListPage(AchievementDefinitionList list)
	{
		return null;
	}

	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x2F6AD88", Offset = "0x2F66D88", Length = "0x224")]
	public static Request<AchievementProgressList> GetNextAchievementProgressListPage(AchievementProgressList list)
	{
		return null;
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x2F6AFAC", Offset = "0x2F66FAC", Length = "0x224")]
	public static Request<AchievementDefinitionList> GetPreviousAchievementDefinitionListPage(AchievementDefinitionList list)
	{
		return null;
	}

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x2F6B1D0", Offset = "0x2F671D0", Length = "0x224")]
	public static Request<AchievementProgressList> GetPreviousAchievementProgressListPage(AchievementProgressList list)
	{
		return null;
	}
}
