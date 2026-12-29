using System;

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
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x600067F")]
	[Address(RVA = "0x1B540F4", Offset = "0x1B500F4", Length = "0xE0")]
	public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Stat? outStat)
	{
		CopyStatByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Stats_CopyStatByIndex(base.InnerHandle__BackingField, ref options2, out var outStat2);
			Helper.Dispose(ref options2);
			Helper.Get<StatInternal, Stat>(outStat2, out outStat);
			if (outStat2 != (IntPtr)0)
			{
				Bindings.EOS_Stats_Stat_Release(outStat2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000680")]
	[Address(RVA = "0x1B541D4", Offset = "0x1B501D4", Length = "0xE0")]
	public Result CopyStatByName(ref CopyStatByNameOptions options, out Stat? outStat)
	{
		CopyStatByNameOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Stats_CopyStatByName(base.InnerHandle__BackingField, ref options2, out var outStat2);
			Helper.Dispose(ref options2);
			Helper.Get<StatInternal, Stat>(outStat2, out outStat);
			if (outStat2 != (IntPtr)0)
			{
				Bindings.EOS_Stats_Stat_Release(outStat2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000681")]
	[Address(RVA = "0x1B542B4", Offset = "0x1B502B4", Length = "0x98")]
	public uint GetStatsCount(ref GetStatCountOptions options)
	{
		GetStatCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Stats_GetStatsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000682")]
	[Address(RVA = "0x1B5434C", Offset = "0x1B5034C", Length = "0x17C")]
	public unsafe void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			IngestStatOptionsInternal options2 = default;
			ref IngestStatOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(IngestStatOptions*)1;
			IngestStatOptionsInternal ingestStatOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				ingestStatOptionsInternal = (IngestStatOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(IngestStatOptions*)obj3;
				if (!flag3)
				{
					OnIngestStatCompleteCallbackInternal completionDelegate2 = OnIngestStatCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Stats_IngestStat(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			ingestStatOptionsInternal = (IngestStatOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000683")]
	[Address(RVA = "0x1B544C8", Offset = "0x1B504C8", Length = "0x180")]
	public unsafe void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryStatsOptionsInternal options2 = default;
			ref QueryStatsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryStatsOptions*)1;
			QueryStatsOptionsInternal queryStatsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryStatsOptionsInternal = (QueryStatsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryStatsOptions*)obj3;
				if (!flag3)
				{
					OnQueryStatsCompleteCallbackInternal completionDelegate2 = OnQueryStatsCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Stats_QueryStats(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryStatsOptionsInternal = (QueryStatsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
