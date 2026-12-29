using System;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FE")]
public sealed class LeaderboardsInterface : Handle
{
	[Token(Token = "0x4000DB9")]
	public const int COPYLEADERBOARDDEFINITIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000DBA")]
	public const int COPYLEADERBOARDDEFINITIONBYLEADERBOARDID_API_LATEST = 1;

	[Token(Token = "0x4000DBB")]
	public const int COPYLEADERBOARDRECORDBYINDEX_API_LATEST = 2;

	[Token(Token = "0x4000DBC")]
	public const int COPYLEADERBOARDRECORDBYUSERID_API_LATEST = 2;

	[Token(Token = "0x4000DBD")]
	public const int COPYLEADERBOARDUSERSCOREBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000DBE")]
	public const int COPYLEADERBOARDUSERSCOREBYUSERID_API_LATEST = 1;

	[Token(Token = "0x4000DBF")]
	public const int DEFINITION_API_LATEST = 1;

	[Token(Token = "0x4000DC0")]
	public const int GETLEADERBOARDDEFINITIONCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC1")]
	public const int GETLEADERBOARDRECORDCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC2")]
	public const int GETLEADERBOARDUSERSCORECOUNT_API_LATEST = 1;

	[Token(Token = "0x4000DC3")]
	public const int LEADERBOARDRECORD_API_LATEST = 2;

	[Token(Token = "0x4000DC4")]
	public const int LEADERBOARDUSERSCORE_API_LATEST = 1;

	[Token(Token = "0x4000DC5")]
	public const int QUERYLEADERBOARDDEFINITIONS_API_LATEST = 2;

	[Token(Token = "0x4000DC6")]
	public const int QUERYLEADERBOARDRANKS_API_LATEST = 2;

	[Token(Token = "0x4000DC7")]
	public const int QUERYLEADERBOARDUSERSCORES_API_LATEST = 2;

	[Token(Token = "0x4000DC8")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x4000DC9")]
	public const int USERSCORESQUERYSTATINFO_API_LATEST = 1;

	[Token(Token = "0x600157B")]
	[Address(RVA = "0x1B95CF8", Offset = "0x1B91CF8", Length = "0x8")]
	public LeaderboardsInterface()
	{
	}

	[Token(Token = "0x600157C")]
	[Address(RVA = "0x1B95D00", Offset = "0x1B91D00", Length = "0x8")]
	public LeaderboardsInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600157D")]
	[Address(RVA = "0x1B95D08", Offset = "0x1B91D08", Length = "0xE4")]
	public Result CopyLeaderboardDefinitionByIndex(ref CopyLeaderboardDefinitionByIndexOptions options, out Definition? outLeaderboardDefinition)
	{
		if ((object)this != null)
		{
			CopyLeaderboardDefinitionByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByIndex(base.InnerHandle__BackingField, ref options2, out var outLeaderboardDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionInternal, Definition>(outLeaderboardDefinition2, out outLeaderboardDefinition);
			if (outLeaderboardDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_Definition_Release(outLeaderboardDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600157E")]
	[Address(RVA = "0x1B95DEC", Offset = "0x1B91DEC", Length = "0xE4")]
	public Result CopyLeaderboardDefinitionByLeaderboardId(ref CopyLeaderboardDefinitionByLeaderboardIdOptions options, out Definition? outLeaderboardDefinition)
	{
		CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByLeaderboardId(base.InnerHandle__BackingField, ref options2, out var outLeaderboardDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionInternal, Definition>(outLeaderboardDefinition2, out outLeaderboardDefinition);
			if (outLeaderboardDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_Definition_Release(outLeaderboardDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600157F")]
	[Address(RVA = "0x1B95ED0", Offset = "0x1B91ED0", Length = "0xE4")]
	public Result CopyLeaderboardRecordByIndex(ref CopyLeaderboardRecordByIndexOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		if ((object)this != null)
		{
			CopyLeaderboardRecordByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByIndex(base.InnerHandle__BackingField, ref options2, out var outLeaderboardRecord2);
			Helper.Dispose(ref options2);
			Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(outLeaderboardRecord2, out outLeaderboardRecord);
			if (outLeaderboardRecord2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_LeaderboardRecord_Release(outLeaderboardRecord2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001580")]
	[Address(RVA = "0x1B95FB4", Offset = "0x1B91FB4", Length = "0xE4")]
	public Result CopyLeaderboardRecordByUserId(ref CopyLeaderboardRecordByUserIdOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		CopyLeaderboardRecordByUserIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByUserId(base.InnerHandle__BackingField, ref options2, out var outLeaderboardRecord2);
			Helper.Dispose(ref options2);
			Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(outLeaderboardRecord2, out outLeaderboardRecord);
			if (outLeaderboardRecord2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_LeaderboardRecord_Release(outLeaderboardRecord2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001581")]
	[Address(RVA = "0x1B96098", Offset = "0x1B92098", Length = "0xE4")]
	public Result CopyLeaderboardUserScoreByIndex(ref CopyLeaderboardUserScoreByIndexOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		CopyLeaderboardUserScoreByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByIndex(base.InnerHandle__BackingField, ref options2, out var outLeaderboardUserScore2);
			Helper.Dispose(ref options2);
			Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(outLeaderboardUserScore2, out outLeaderboardUserScore);
			if (outLeaderboardUserScore2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(outLeaderboardUserScore2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001582")]
	[Address(RVA = "0x1B9617C", Offset = "0x1B9217C", Length = "0xE8")]
	public Result CopyLeaderboardUserScoreByUserId(ref CopyLeaderboardUserScoreByUserIdOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		CopyLeaderboardUserScoreByUserIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByUserId(base.InnerHandle__BackingField, ref options2, out var outLeaderboardUserScore2);
			Helper.Dispose(ref options2);
			Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(outLeaderboardUserScore2, out outLeaderboardUserScore);
			if (outLeaderboardUserScore2 != (IntPtr)0)
			{
				Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(outLeaderboardUserScore2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001583")]
	[Address(RVA = "0x1B96264", Offset = "0x1B92264", Length = "0x88")]
	public uint GetLeaderboardDefinitionCount(ref GetLeaderboardDefinitionCountOptions options)
	{
		if ((object)this != null)
		{
			GetLeaderboardDefinitionCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_Leaderboards_GetLeaderboardDefinitionCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001584")]
	[Address(RVA = "0x1B962EC", Offset = "0x1B922EC", Length = "0x88")]
	public uint GetLeaderboardRecordCount(ref GetLeaderboardRecordCountOptions options)
	{
		if ((object)this != null)
		{
			GetLeaderboardRecordCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_Leaderboards_GetLeaderboardRecordCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001585")]
	[Address(RVA = "0x1B96374", Offset = "0x1B92374", Length = "0x9C")]
	public uint GetLeaderboardUserScoreCount(ref GetLeaderboardUserScoreCountOptions options)
	{
		GetLeaderboardUserScoreCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Leaderboards_GetLeaderboardUserScoreCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6001586")]
	[Address(RVA = "0x1B96410", Offset = "0x1B92410", Length = "0x180")]
	public unsafe void QueryLeaderboardDefinitions(ref QueryLeaderboardDefinitionsOptions options, object clientData, OnQueryLeaderboardDefinitionsCompleteCallback completionDelegate)
	{
		OnQueryLeaderboardDefinitionsCompleteCallback onQueryLeaderboardDefinitionsCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryLeaderboardDefinitionsCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryLeaderboardDefinitionsOptionsInternal options2 = default;
			ref QueryLeaderboardDefinitionsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryLeaderboardDefinitionsOptions*)1;
			QueryLeaderboardDefinitionsOptionsInternal queryLeaderboardDefinitionsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryLeaderboardDefinitionsOptionsInternal = (QueryLeaderboardDefinitionsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryLeaderboardDefinitionsCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryLeaderboardDefinitionsOptions*)obj3;
				if (!flag3)
				{
					OnQueryLeaderboardDefinitionsCompleteCallbackInternal completionDelegate2 = OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Leaderboards_QueryLeaderboardDefinitions(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryLeaderboardDefinitionsOptionsInternal = (QueryLeaderboardDefinitionsOptionsInternal)0;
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

	[Token(Token = "0x6001587")]
	[Address(RVA = "0x1B96718", Offset = "0x1B92718", Length = "0x184")]
	public unsafe void QueryLeaderboardRanks(ref QueryLeaderboardRanksOptions options, object clientData, OnQueryLeaderboardRanksCompleteCallback completionDelegate)
	{
		OnQueryLeaderboardRanksCompleteCallback onQueryLeaderboardRanksCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryLeaderboardRanksCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryLeaderboardRanksOptionsInternal options2 = default;
			ref QueryLeaderboardRanksOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryLeaderboardRanksOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryLeaderboardRanksCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryLeaderboardRanksOptions*)obj3;
				if (!flag2)
				{
					OnQueryLeaderboardRanksCompleteCallbackInternal completionDelegate2 = OnQueryLeaderboardRanksCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Leaderboards_QueryLeaderboardRanks(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001588")]
	[Address(RVA = "0x1B969DC", Offset = "0x1B929DC", Length = "0x184")]
	public unsafe void QueryLeaderboardUserScores(ref QueryLeaderboardUserScoresOptions options, object clientData, OnQueryLeaderboardUserScoresCompleteCallback completionDelegate)
	{
		OnQueryLeaderboardUserScoresCompleteCallback onQueryLeaderboardUserScoresCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryLeaderboardUserScoresCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryLeaderboardUserScoresOptionsInternal options2 = default;
			ref QueryLeaderboardUserScoresOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryLeaderboardUserScoresOptions*)1;
			QueryLeaderboardUserScoresOptionsInternal queryLeaderboardUserScoresOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v97 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryLeaderboardUserScoresOptionsInternal = (QueryLeaderboardUserScoresOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryLeaderboardUserScoresCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryLeaderboardUserScoresOptions*)obj3;
				if (!flag3)
				{
					OnQueryLeaderboardUserScoresCompleteCallbackInternal completionDelegate2 = OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Leaderboards_QueryLeaderboardUserScores(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryLeaderboardUserScoresOptionsInternal = (QueryLeaderboardUserScoresOptionsInternal)0;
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
