using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F8")]
public sealed class StatsInterface : Handle
{
	[Token(Token = "0x40003FA")]
	public const int COPYSTATBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40003FB")]
	public const int COPYSTATBYNAME_API_LATEST = 1;

	[Token(Token = "0x40003FC")]
	public const int GETSTATCOUNT_API_LATEST = 1;

	[Token(Token = "0x40003FD")]
	public const int GETSTATSCOUNT_API_LATEST = 1;

	[Token(Token = "0x40003FE")]
	public const int INGESTDATA_API_LATEST = 1;

	[Token(Token = "0x40003FF")]
	public const int INGESTSTAT_API_LATEST = 3;

	[Token(Token = "0x4000400")]
	public const int MAX_INGEST_STATS = 3000;

	[Token(Token = "0x4000401")]
	public const int MAX_QUERY_STATS = 1000;

	[Token(Token = "0x4000402")]
	public const int QUERYSTATS_API_LATEST = 3;

	[Token(Token = "0x4000403")]
	public const int STAT_API_LATEST = 1;

	[Token(Token = "0x4000404")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x600067D")]
	[Address(RVA = "0x1B540C4", Offset = "0x1B500C4", Length = "0x8")]
	public StatsInterface()
	{
	}

	[Token(Token = "0x600067E")]
	[Address(RVA = "0x1B540CC", Offset = "0x1B500CC", Length = "0x28")]
	public StatsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600067F")]
	[Address(RVA = "0x1B540F4", Offset = "0x1B500F4", Length = "0xE0")]
	public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Stat? outStat)
	{
		outStat = null;
		return Result.Success;
	}

	[Token(Token = "0x6000680")]
	[Address(RVA = "0x1B541D4", Offset = "0x1B501D4", Length = "0xE0")]
	public Result CopyStatByName(ref CopyStatByNameOptions options, out Stat? outStat)
	{
		outStat = null;
		return Result.Success;
	}

	[Token(Token = "0x6000681")]
	[Address(RVA = "0x1B542B4", Offset = "0x1B502B4", Length = "0x98")]
	public uint GetStatsCount(ref GetStatCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000682")]
	[Address(RVA = "0x1B5434C", Offset = "0x1B5034C", Length = "0x17C")]
	public void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000683")]
	[Address(RVA = "0x1B544C8", Offset = "0x1B504C8", Length = "0x180")]
	public void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate)
	{
	}
}
