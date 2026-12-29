using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200080C")]
public sealed class AchievementsInterface : Handle
{
	[Token(Token = "0x4001667")]
	public const int ACHIEVEMENT_UNLOCKTIME_UNDEFINED = -1;

	[Token(Token = "0x4001668")]
	public const int ADDNOTIFYACHIEVEMENTSUNLOCKEDV2_API_LATEST = 2;

	[Token(Token = "0x4001669")]
	public const int ADDNOTIFYACHIEVEMENTSUNLOCKED_API_LATEST = 1;

	[Token(Token = "0x400166A")]
	public const int COPYACHIEVEMENTDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

	[Token(Token = "0x400166B")]
	public const int COPYACHIEVEMENTDEFINITIONV2BYINDEX_API_LATEST = 2;

	[Token(Token = "0x400166C")]
	public const int COPYDEFINITIONBYACHIEVEMENTID_API_LATEST = 1;

	[Token(Token = "0x400166D")]
	public const int COPYDEFINITIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x400166E")]
	public const int COPYDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

	[Token(Token = "0x400166F")]
	public const int COPYDEFINITIONV2BYINDEX_API_LATEST = 2;

	[Token(Token = "0x4001670")]
	public const int COPYPLAYERACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 2;

	[Token(Token = "0x4001671")]
	public const int COPYPLAYERACHIEVEMENTBYINDEX_API_LATEST = 2;

	[Token(Token = "0x4001672")]
	public const int COPYUNLOCKEDACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 1;

	[Token(Token = "0x4001673")]
	public const int COPYUNLOCKEDACHIEVEMENTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4001674")]
	public const int DEFINITIONV2_API_LATEST = 2;

	[Token(Token = "0x4001675")]
	public const int DEFINITION_API_LATEST = 1;

	[Token(Token = "0x4001676")]
	public const int GETACHIEVEMENTDEFINITIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001677")]
	public const int GETPLAYERACHIEVEMENTCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001678")]
	public const int GETUNLOCKEDACHIEVEMENTCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001679")]
	public const int PLAYERACHIEVEMENT_API_LATEST = 2;

	[Token(Token = "0x400167A")]
	public const int PLAYERSTATINFO_API_LATEST = 1;

	[Token(Token = "0x400167B")]
	public const int QUERYDEFINITIONS_API_LATEST = 3;

	[Token(Token = "0x400167C")]
	public const int QUERYPLAYERACHIEVEMENTS_API_LATEST = 2;

	[Token(Token = "0x400167D")]
	public const int STATTHRESHOLDS_API_LATEST = 1;

	[Token(Token = "0x400167E")]
	public const int STATTHRESHOLD_API_LATEST = 1;

	[Token(Token = "0x400167F")]
	public const int UNLOCKACHIEVEMENTS_API_LATEST = 1;

	[Token(Token = "0x4001680")]
	public const int UNLOCKEDACHIEVEMENT_API_LATEST = 1;

	[Token(Token = "0x6002186")]
	[Address(RVA = "0x1BC85C8", Offset = "0x1BC45C8", Length = "0x8")]
	public AchievementsInterface()
	{
	}

	[Token(Token = "0x6002187")]
	[Address(RVA = "0x1BC85D0", Offset = "0x1BC45D0", Length = "0x8")]
	public AchievementsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6002188")]
	[Address(RVA = "0x1BC85D8", Offset = "0x1BC45D8", Length = "0x188")]
	public ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6002189")]
	[Address(RVA = "0x1BC8820", Offset = "0x1BC4820", Length = "0x188")]
	public ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x600218A")]
	[Address(RVA = "0x1BC8A68", Offset = "0x1BC4A68", Length = "0xE4")]
	public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Definition? outDefinition)
	{
		outDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600218B")]
	[Address(RVA = "0x1BC8BC8", Offset = "0x1BC4BC8", Length = "0xE4")]
	public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Definition? outDefinition)
	{
		outDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600218C")]
	[Address(RVA = "0x1BC8CC0", Offset = "0x1BC4CC0", Length = "0xE4")]
	public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out DefinitionV2? outDefinition)
	{
		outDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600218D")]
	[Address(RVA = "0x1BC8E20", Offset = "0x1BC4E20", Length = "0xE4")]
	public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out DefinitionV2? outDefinition)
	{
		outDefinition = null;
		return Result.Success;
	}

	[Token(Token = "0x600218E")]
	[Address(RVA = "0x1BC8F18", Offset = "0x1BC4F18", Length = "0xE8")]
	public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out PlayerAchievement? outAchievement)
	{
		outAchievement = null;
		return Result.Success;
	}

	[Token(Token = "0x600218F")]
	[Address(RVA = "0x1BC909C", Offset = "0x1BC509C", Length = "0xE8")]
	public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out PlayerAchievement? outAchievement)
	{
		outAchievement = null;
		return Result.Success;
	}

	[Token(Token = "0x6002190")]
	[Address(RVA = "0x1BC9218", Offset = "0x1BC5218", Length = "0xE8")]
	public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out UnlockedAchievement? outAchievement)
	{
		outAchievement = null;
		return Result.Success;
	}

	[Token(Token = "0x6002191")]
	[Address(RVA = "0x1BC938C", Offset = "0x1BC538C", Length = "0xE8")]
	public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out UnlockedAchievement? outAchievement)
	{
		outAchievement = null;
		return Result.Success;
	}

	[Token(Token = "0x6002192")]
	[Address(RVA = "0x1BC94FC", Offset = "0x1BC54FC", Length = "0x88")]
	public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6002193")]
	[Address(RVA = "0x1BC9590", Offset = "0x1BC5590", Length = "0x9C")]
	public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6002194")]
	[Address(RVA = "0x1BC96A8", Offset = "0x1BC56A8", Length = "0x9C")]
	public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6002195")]
	[Address(RVA = "0x1BC97C0", Offset = "0x1BC57C0", Length = "0x184")]
	public void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6002196")]
	[Address(RVA = "0x1BC9A9C", Offset = "0x1BC5A9C", Length = "0x184")]
	public void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6002197")]
	[Address(RVA = "0x1BC9D60", Offset = "0x1BC5D60", Length = "0x74")]
	public void RemoveNotifyAchievementsUnlocked(ulong inId)
	{
	}

	[Token(Token = "0x6002198")]
	[Address(RVA = "0x1BC9DD4", Offset = "0x1BC5DD4", Length = "0x180")]
	public void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate)
	{
	}
}
