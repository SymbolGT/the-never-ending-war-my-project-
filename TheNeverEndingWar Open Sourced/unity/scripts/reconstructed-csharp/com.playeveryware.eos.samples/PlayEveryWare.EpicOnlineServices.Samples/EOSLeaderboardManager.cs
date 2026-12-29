using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Stats;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001E")]
public class EOSLeaderboardManager : IEOSSubManager
{
	[Token(Token = "0x200001F")]
	public delegate void OnLeaderboardCallback(Result result);

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x10")]
	private LeaderboardsInterface LeaderboardsHandle;

	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0x18")]
	private StatsInterface StatsHandle;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, Definition> CachedLeaderboardDefinitions;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0x28")]
	private bool CachedLeaderboardDefinitionsDirty;

	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x30")]
	private List<LeaderboardRecord> CachedLeaderboardRecords;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x38")]
	private bool CachedLeaderboardRecordsDirty;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x40")]
	private Dictionary<string, List<LeaderboardUserScore>> CachedLeaderboardUserScores;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x48")]
	private bool CachedLeaderboardUserScoresDirty;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x50")]
	private DateTimeOffset? EOS_LEADERBOARDS_TIME_UNDEFINED;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x68")]
	private OnLeaderboardCallback QueryDefinitionsCallback;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x70")]
	private OnLeaderboardCallback QueryRanksCallback;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x78")]
	private OnLeaderboardCallback QueryUserScoresCallback;

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x1BFD71C", Offset = "0x1BF971C", Length = "0x268")]
	public EOSLeaderboardManager()
	{
		// not recovered: Unmanaged memory load: [3CE28D8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE28E8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE28F8]
		object obj3 = 0;
		base._002Ector();
		Dictionary<System.__Canon, Definition> dictionary = new Dictionary<System.__Canon, Definition>();
		object obj4 = this + 32;
		obj4 = dictionary;
		// not recovered: Method not found @1833880
		CachedLeaderboardDefinitionsDirty = true;
		List<LeaderboardRecord> list = new List<LeaderboardRecord>();
		object obj5 = this + 48;
		obj5 = list;
		// not recovered: Method not found @1833880
		CachedLeaderboardRecordsDirty = true;
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 64;
		obj6 = dictionary2;
		// not recovered: Method not found @1833880
		_ = 1;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v150 @ X0_v25+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v132 @ X8_v8+38]
		LeaderboardsInterface leaderboardsInterface = ((PlatformInterface)0).GetLeaderboardsInterface();
		object obj10 = this + 16;
		obj10 = leaderboardsInterface;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj11 = obj7;
		// not recovered: Unmanaged memory load: [v198 @ X0_v35+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v133 @ X8_v12+38]
		StatsInterface statsInterface = ((PlatformInterface)0).GetStatsInterface();
		object obj13 = this + 24;
		obj13 = statsInterface;
		// not recovered: Method not found @1833880
		object obj14 = this + 104;
		obj14 = 0;
		// not recovered: Method not found @1833880
		object obj15 = this + 112;
		obj15 = 0;
		// not recovered: Method not found @1833880
		object obj16 = this + 120;
		obj16 = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x1BFD984", Offset = "0x1BF9984", Length = "0x8")]
	public void OnLoggedIn()
	{
		QueryDefinitions(null);
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x1BFDB78", Offset = "0x1BF9B78", Length = "0x7C")]
	public void OnLoggedOut()
	{
		// not recovered: Method not found @26BF84C
		List<LeaderboardRecord> cachedLeaderboardRecords = CachedLeaderboardRecords;
		CachedLeaderboardDefinitionsDirty = true;
		// not recovered: Unmanaged memory load: [v52 @ X8_v2 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+1C]
		object obj = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v2 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v52 @ X8_v2 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v2 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
			Array.Clear((Array)num, 0, 0);
		}
		CachedLeaderboardRecordsDirty = true;
		// not recovered: Method not found @26BF84C
		CachedLeaderboardUserScoresDirty = true;
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1BFDBF4", Offset = "0x1BF9BF4", Length = "0x2C")]
	public unsafe bool GetCachedLeaderboardDefinitions(out Dictionary<string, Definition> LeaderboardDefinitions)
	{
		ref Dictionary<string, Definition> reference = ref *(Dictionary<string, Definition>*)CachedLeaderboardDefinitions;
		// not recovered: Method not found @1833880
		CachedLeaderboardDefinitionsDirty = false;
		return CachedLeaderboardDefinitionsDirty;
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1BFDC20", Offset = "0x1BF9C20", Length = "0x2C")]
	public unsafe bool GetCachedLeaderboardRecords(out List<LeaderboardRecord> LeaderboardsRecords)
	{
		ref List<LeaderboardRecord> reference = ref *(List<LeaderboardRecord>*)CachedLeaderboardRecords;
		// not recovered: Method not found @1833880
		CachedLeaderboardRecordsDirty = false;
		return CachedLeaderboardRecordsDirty;
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1BFDC4C", Offset = "0x1BF9C4C", Length = "0x2C")]
	public unsafe bool GetCachedLeaderboardUserScores(out Dictionary<string, List<LeaderboardUserScore>> LeaderboardUserScores)
	{
		ref Dictionary<string, List<LeaderboardUserScore>> reference = ref *(Dictionary<string, List<LeaderboardUserScore>>*)CachedLeaderboardUserScores;
		// not recovered: Method not found @1833880
		CachedLeaderboardUserScoresDirty = false;
		return CachedLeaderboardUserScoresDirty;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1BFD98C", Offset = "0x1BF998C", Length = "0x1EC")]
	public unsafe void QueryDefinitions(OnLeaderboardCallback QueryDefinitionsCompleted)
	{
		// not recovered: Unmanaged memory load: [3CD71A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X0_v3+98]
		object obj3 = 0;
		DateTimeOffset? dateTimeOffset = (DateTimeOffset)obj3;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X9_v1+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v6+10]
		DateTimeOffset? dateTimeOffset2 = (DateTimeOffset)0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [3CE2910]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CE2908]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v161 @ X0_v14+98]
		object obj10 = 0;
		QueryLeaderboardDefinitionsOptions queryLeaderboardDefinitionsOptions = default;
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryLeaderboardDefinitionsOptions, 48));
		// not recovered: Method not found @1833880
		object obj12 = this + 104;
		obj12 = QueryDefinitionsCompleted;
		// not recovered: Method not found @1833880
		OnQueryLeaderboardDefinitionsCompleteCallback onQueryLeaderboardDefinitionsCompleteCallback = new OnQueryLeaderboardDefinitionsCompleteCallback(this, (IntPtr)obj9);
		onQueryLeaderboardDefinitionsCompleteCallback._002Ector(this, (IntPtr)obj9);
		QueryLeaderboardDefinitionsOptions options = default;
		LeaderboardsHandle.QueryLeaderboardDefinitions(ref options, null, onQueryLeaderboardDefinitionsCompleteCallback);
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1BFDC78", Offset = "0x1BF9C78", Length = "0x24C")]
	private unsafe void CacheLeaderboardDefinitions()
	{
		Definition? outLeaderboardDefinition;
		object obj6 = default;
		object obj5;
		Definition definition;
		nint num;
		if ((object)LeaderboardsHandle != null)
		{
			GetLeaderboardDefinitionCountOptions options = default;
			uint leaderboardDefinitionCount = LeaderboardsHandle.GetLeaderboardDefinitionCount(ref options);
			bool flag = CachedLeaderboardDefinitions == null;
			definition = (Definition)0;
			num = (nint)(&options);
			if (!flag)
			{
				// not recovered: Method not found @26BF84C
				if (leaderboardDefinitionCount == 0)
				{
					goto IL_030c;
				}
				// not recovered: Unmanaged memory load: [3CE2918]
				object obj = 0;
				object obj2 = 0;
				CopyLeaderboardDefinitionByIndexOptions copyLeaderboardDefinitionByIndexOptions = (CopyLeaderboardDefinitionByIndexOptions)0;
				definition = (Definition)0;
				num = unchecked((nint)null);
				CopyLeaderboardDefinitionByIndexOptions options2 = default;
				Utf8String utf8String2 = default;
				Definition? definition2 = default;
				while ((object)LeaderboardsHandle != null)
				{
					Result result = LeaderboardsHandle.CopyLeaderboardDefinitionByIndex(ref options2, out outLeaderboardDefinition);
					bool flag2 = result == Result.Success;
					object obj3 = !flag2;
					if (obj3 != null)
					{
						goto IL_0199;
					}
					Utf8String utf8String = (((Definition)outLeaderboardDefinition != (Definition)(object)0) ? utf8String2 : null);
					bool flag3 = obj2 == null;
					object obj4 = !flag3;
					if (obj4 == null)
					{
						obj2 = 1;
					}
					string text = utf8String;
					Definition value = definition2.Value;
					bool flag4 = CachedLeaderboardDefinitions == null;
					obj5 = 0;
					definition = (Definition)(&outLeaderboardDefinition);
					num = unchecked((nint)null);
					if (flag4)
					{
						break;
					}
					// not recovered: Method not found @3AE3D60
					obj5 = obj;
					((Dictionary<System.__Canon, Definition>)(object)CachedLeaderboardDefinitions).Add((System.__Canon)(object)text, (Definition)(&obj6));
					copyLeaderboardDefinitionByIndexOptions = (CopyLeaderboardDefinitionByIndexOptions)(copyLeaderboardDefinitionByIndexOptions + 1);
					bool flag5 = (object)leaderboardDefinitionCount != (object)copyLeaderboardDefinitionByIndexOptions;
					definition = (Definition)(&obj6);
					num = (nint)text;
					if (flag5)
					{
						continue;
					}
					goto IL_030c;
				}
			}
		}
		goto IL_0318;
		IL_0199:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj7 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj8 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag6 = array == null;
		obj5 = 0;
		definition = (Definition)(&outLeaderboardDefinition);
		num = (nint)(&obj6);
		if (flag6)
		{
			goto IL_0318;
		}
		object obj9 = default;
		bool flag7 = obj9 == null;
		nint num2 = (nint)(&obj6);
		IndexOutOfRangeException ex = default;
		if (!flag7)
		{
			nint num3 = (nint)array;
			// not recovered: Unmanaged memory load: [v231 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
			num2 = 0;
			// not recovered: Method not found @1833984
			bool flag8 = ex == null;
			obj5 = 0;
			definition = (Definition)(&outLeaderboardDefinition);
			// not recovered: Unmanaged memory load: [v231 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
			num = 0;
			if (flag8)
			{
				goto IL_0334;
			}
		}
		bool flag9 = array.Length == 0;
		obj5 = 0;
		definition = (Definition)(&outLeaderboardDefinition);
		num = num2;
		if (!flag9)
		{
			object obj10 = array + 32;
			obj10 = obj9;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2920]
			object format = 0;
			Debug.LogErrorFormat((string)format, array);
			goto IL_030c;
		}
		goto IL_0326;
		IL_0334:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0326:
		ex = new IndexOutOfRangeException();
		goto IL_0334;
		IL_0318:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0326;
		IL_030c:
		CachedLeaderboardDefinitionsDirty = true;
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1BFDEC4", Offset = "0x1BF9EC4", Length = "0xF4")]
	public List<string> GetCachedDefinitionIds()
	{
		if (CachedLeaderboardDefinitions != null)
		{
			Dictionary<System.__Canon, Definition>.KeyCollection keys = ((Dictionary<System.__Canon, Definition>)(object)CachedLeaderboardDefinitions).Keys;
			if (keys != null)
			{
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj = 0;
				int count = keys.Count;
				// not recovered: Unknown call target operand: "SzArrayNew"
				if (CachedLeaderboardDefinitions != null)
				{
					Dictionary<System.__Canon, Definition>.KeyCollection keys2 = ((Dictionary<System.__Canon, Definition>)(object)CachedLeaderboardDefinitions).Keys;
					if (keys2 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4DC0]
						object obj2 = 0;
						System.__Canon[] array = default;
						keys2.CopyTo(array, 0);
						return (List<string>)(object)new List<System.__Canon>(array);
					}
				}
			}
		}
		return (List<string>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1BFDFB8", Offset = "0x1BF9FB8", Length = "0xCC")]
	public unsafe Definition? GetCachedDefinitionFromId(string leaderboardId)
	{
		if (CachedLeaderboardDefinitions != null)
		{
			// not recovered: Unmanaged memory load: [3CE2930]
			object obj = 0;
			bool flag = ((Dictionary<System.__Canon, Definition>)(object)CachedLeaderboardDefinitions).TryGetValue((System.__Canon)(object)leaderboardId, out Definition _);
			Definition? definition;
			if (flag)
			{
				// not recovered: Method not found @3AE3D60
				definition = (Definition?)(object)0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				object obj2 = default;
				System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)definition, new Definition?((Definition)(&obj2)));
				return definition;
			}
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			definition = (Definition?)(object)0;
			return (Definition?)(object)flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Definition?)(object)ex;
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1BFE084", Offset = "0x1BFA084", Length = "0x1B8")]
	private unsafe void LeaderboardDefinitionsReceivedCallbackFn(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_023a;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2940]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					OnLeaderboardCallback queryDefinitionsCallback = QueryDefinitionsCallback;
					if (QueryDefinitionsCallback != null)
					{
						// not recovered: Indirect call: v77.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_023a;
		}
		// not recovered: Unmanaged memory load: [3CE2938]
		object message = 0;
		Debug.Log(message);
		CacheLeaderboardDefinitions();
		OnLeaderboardCallback queryDefinitionsCallback2 = QueryDefinitionsCallback;
		if (QueryDefinitionsCallback != null)
		{
			IntPtr method_code = ((Delegate)queryDefinitionsCallback2).method_code;
			IntPtr method = ((Delegate)queryDefinitionsCallback2).method;
			IntPtr invoke_impl = ((Delegate)queryDefinitionsCallback2).invoke_impl;
			// not recovered: Indirect jump: v103 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		return;
		IL_023a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x1BFE23C", Offset = "0x1BFA23C", Length = "0x190")]
	public unsafe void QueryRanks(string leaderboardId, OnLeaderboardCallback QueryRanksCompleted)
	{
		Utf8String utf8String = leaderboardId;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD9598]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE2948]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v129 @ X0_v16+98]
		object obj5 = 0;
		QueryLeaderboardRanksOptions queryLeaderboardRanksOptions = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryLeaderboardRanksOptions, 8));
		// not recovered: Method not found @1833880
		object obj7 = this + 112;
		obj7 = QueryRanksCompleted;
		// not recovered: Method not found @1833880
		OnQueryLeaderboardRanksCompleteCallback onQueryLeaderboardRanksCompleteCallback = new OnQueryLeaderboardRanksCompleteCallback(this, (IntPtr)obj4);
		onQueryLeaderboardRanksCompleteCallback._002Ector(this, (IntPtr)obj4);
		QueryLeaderboardRanksOptions options = default;
		LeaderboardsHandle.QueryLeaderboardRanks(ref options, null, onQueryLeaderboardRanksCompleteCallback);
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x1BFE3CC", Offset = "0x1BFA3CC", Length = "0x268")]
	private unsafe void CacheLeaderboardRecords()
	{
		bool flag = (object)LeaderboardsHandle == null;
		LeaderboardRecord? leaderboardRecord = (LeaderboardRecord?)(object)0;
		LeaderboardRecord? outLeaderboardRecord;
		LeaderboardRecord? leaderboardRecord3 = default;
		object obj2;
		int num;
		nint num2;
		if (!flag)
		{
			GetLeaderboardRecordCountOptions options = default;
			uint leaderboardRecordCount = LeaderboardsHandle.GetLeaderboardRecordCount(ref options);
			List<LeaderboardRecord> cachedLeaderboardRecords = CachedLeaderboardRecords;
			bool flag2 = CachedLeaderboardRecords == null;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			num = 0;
			num2 = (nint)(&options);
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v140 @ X8_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
				num = 0;
				// not recovered: Unmanaged memory load: [v140 @ X8_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+1C]
				object obj = (nint)0 + (nint)1;
				_ = 0;
				// not recovered: Unmanaged memory load: [v140 @ X8_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
				bool flag3 = (nint)0 < (nint)1;
				int num3 = (int)(&options);
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v140 @ X8_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+10]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v140 @ X8_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
					Array.Clear((Array)num4, 0, 0);
					obj2 = 0;
					num3 = 0;
				}
				if (leaderboardRecordCount == 0)
				{
					goto IL_0537;
				}
				// not recovered: Unmanaged memory load: [3CE2950]
				object obj3 = 0;
				leaderboardRecord = (LeaderboardRecord?)(object)0;
				CopyLeaderboardRecordByIndexOptions copyLeaderboardRecordByIndexOptions = (CopyLeaderboardRecordByIndexOptions)0;
				num2 = num3;
				CopyLeaderboardRecordByIndexOptions options2 = default;
				LeaderboardRecord? leaderboardRecord2 = default;
				while ((object)LeaderboardsHandle != null)
				{
					Result result = LeaderboardsHandle.CopyLeaderboardRecordByIndex(ref options2, out outLeaderboardRecord);
					bool flag4 = result == Result.Success;
					object obj4 = !flag4;
					if (obj4 != null)
					{
						goto IL_03c4;
					}
					List<LeaderboardRecord> cachedLeaderboardRecords2 = CachedLeaderboardRecords;
					LeaderboardRecord value = outLeaderboardRecord.Value;
					bool flag5 = CachedLeaderboardRecords == null;
					obj2 = 0;
					num = (int)(&outLeaderboardRecord);
					num2 = unchecked((nint)null);
					if (flag5)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+10]
					object obj5 = 0;
					object obj6 = obj3;
					// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+1C]
					object obj7 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+10]
					bool flag6 = (nint)0 == 0;
					obj2 = 0;
					num = (int)(&outLeaderboardRecord);
					num2 = unchecked((nint)null);
					if (flag6)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v143 @ X8_v23+18]
					bool flag7 = num5 < 0;
					object obj8 = !flag7;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
						object obj9 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
						nint num6 = 0;
						// not recovered: Unmanaged memory load: [v143 @ X8_v23+18]
						bool flag8 = num6 < 0;
						object obj10 = !flag8;
						obj2 = 0;
						num = (int)(&outLeaderboardRecord);
						num2 = unchecked((nint)null);
						if (obj10 != null)
						{
							goto IL_0551;
						}
						// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
						object obj11 = (nint)0 * (nint)24;
						// not recovered: Unmanaged memory load: [v80 @ X21_v9 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+10]
						object obj12 = 0 + obj11;
						object obj13 = obj12 + 32;
						// not recovered: Method not found @1833880
						leaderboardRecord = leaderboardRecord2;
						num = (int)(&outLeaderboardRecord);
						num2 = unchecked((nint)null);
					}
					else
					{
						// not recovered: Unmanaged memory load: [v121 @ X9_v8+38]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v382 @ X9_v10+58]
						num = 0;
						CachedLeaderboardRecords.AddWithResize((LeaderboardRecord)(&leaderboardRecord3));
						leaderboardRecord3 = leaderboardRecord2;
						leaderboardRecord = leaderboardRecord2;
						num2 = (nint)(&leaderboardRecord3);
					}
					copyLeaderboardRecordByIndexOptions = (CopyLeaderboardRecordByIndexOptions)(copyLeaderboardRecordByIndexOptions + 1);
					bool flag9 = (object)leaderboardRecordCount != (object)copyLeaderboardRecordByIndexOptions;
					obj2 = 0;
					if (flag9)
					{
						continue;
					}
					goto IL_0537;
				}
			}
		}
		goto IL_0543;
		IL_055f:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0537:
		CachedLeaderboardRecordsDirty = true;
		return;
		IL_0543:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0551;
		IL_03c4:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj15 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj16 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag10 = array == null;
		obj2 = 0;
		num = (int)(&outLeaderboardRecord);
		num2 = (nint)(&leaderboardRecord3);
		if (flag10)
		{
			goto IL_0543;
		}
		object obj17 = default;
		bool flag11 = obj17 == null;
		nint num7 = (nint)(&leaderboardRecord3);
		IndexOutOfRangeException ex2 = default;
		if (!flag11)
		{
			nint num8 = (nint)array;
			// not recovered: Unmanaged memory load: [v244 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
			num7 = 0;
			// not recovered: Method not found @1833984
			bool flag12 = ex2 == null;
			obj2 = 0;
			num = (int)(&outLeaderboardRecord);
			// not recovered: Unmanaged memory load: [v244 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
			num2 = 0;
			if (flag12)
			{
				goto IL_055f;
			}
		}
		bool flag13 = array.Length == 0;
		obj2 = 0;
		num = (int)(&outLeaderboardRecord);
		num2 = num7;
		if (!flag13)
		{
			object obj18 = array + 32;
			obj18 = obj17;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE2958]
			object format = 0;
			Debug.LogErrorFormat((string)format, array);
			goto IL_0537;
		}
		goto IL_0551;
		IL_0551:
		ex2 = new IndexOutOfRangeException();
		goto IL_055f;
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x1BFE634", Offset = "0x1BFA634", Length = "0x1B8")]
	private unsafe void LeaderboardRanksReceivedCallbackFn(ref OnQueryLeaderboardRanksCompleteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_023a;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2960]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					OnLeaderboardCallback queryRanksCallback = QueryRanksCallback;
					if (QueryRanksCallback != null)
					{
						// not recovered: Indirect call: v77.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_023a;
		}
		// not recovered: Unmanaged memory load: [3CE2968]
		object message = 0;
		Debug.Log(message);
		CacheLeaderboardRecords();
		OnLeaderboardCallback queryRanksCallback2 = QueryRanksCallback;
		if (QueryRanksCallback != null)
		{
			IntPtr method_code = ((Delegate)queryRanksCallback2).method_code;
			IntPtr method = ((Delegate)queryRanksCallback2).method;
			IntPtr invoke_impl = ((Delegate)queryRanksCallback2).invoke_impl;
			// not recovered: Indirect jump: v103 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		return;
		IL_023a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x1BFE7EC", Offset = "0x1BFA7EC", Length = "0x4B0")]
	public unsafe void QueryUserScores(List<string> leaderboardIds, List<ProductUserId> userIds, OnLeaderboardCallback QueryUserScoresCompleted)
	{
		System.__Canon[] array = default;
		object obj = (object)(&array);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		List<string> list = default;
		bool flag = list == null;
		array = null;
		OnLeaderboardCallback onLeaderboardCallback = QueryUserScoresCompleted;
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
		List<ProductUserId> list2 = userIds;
		UserScoresQueryStatInfo userScoresQueryStatInfo = (UserScoresQueryStatInfo)0;
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
		List<ProductUserId> list3 = userIds;
		OnLeaderboardCallback onLeaderboardCallback2 = QueryUserScoresCompleted;
		List<UserScoresQueryStatInfo> list4 = (List<UserScoresQueryStatInfo>)66658304;
		object obj13 = default;
		object obj14 = default;
		NullReferenceException ex3 = default;
		object obj15;
		NullReferenceException ex4;
		if (!flag)
		{
			if (list._size != 0)
			{
				bool flag2 = userIds == null;
				array = null;
				onLeaderboardCallback = QueryUserScoresCompleted;
				_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
				list2 = userIds;
				userScoresQueryStatInfo = (UserScoresQueryStatInfo)0;
				_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
				list3 = userIds;
				onLeaderboardCallback2 = QueryUserScoresCompleted;
				list4 = (List<UserScoresQueryStatInfo>)66658304;
				if (flag2)
				{
					goto IL_0613;
				}
				if (userIds._size != 0)
				{
					// not recovered: Unmanaged memory load: [3CE2990]
					object obj2 = 0;
					List<UserScoresQueryStatInfo> list5 = new List<UserScoresQueryStatInfo>();
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)list).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CE2978]
					object obj3 = 0;
					onLeaderboardCallback = QueryUserScoresCompleted;
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
					list2 = userIds;
					userScoresQueryStatInfo = (UserScoresQueryStatInfo)0;
					List<System.__Canon>.Enumerator enumerator2 = default;
					string leaderboardId = default;
					Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum3 = default;
					Unity.IL2CPP.Metadata.__Il2CppInt32Enum value = default;
					while (enumerator2.MoveNext())
					{
						Definition? cachedDefinitionFromId = GetCachedDefinitionFromId(leaderboardId);
						if (_Il2CppInt32Enum3 == (object)0)
						{
							continue;
						}
						// not recovered: Method not found @1833880
						_Il2CppInt32Enum3 = value;
						Unity.IL2CPP.Metadata.__Il2CppInt32Enum value2 = _Il2CppInt32Enum.Value;
						bool flag3 = list5 == null;
						list2 = null;
						UserScoresQueryStatInfo userScoresQueryStatInfo2 = (UserScoresQueryStatInfo)0;
						if (!flag3)
						{
							// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+10]
							object obj4 = 0;
							object obj5 = obj3;
							// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+1C]
							object obj6 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+10]
							bool flag4 = (nint)0 == 0;
							list2 = (List<ProductUserId>)value2;
							userScoresQueryStatInfo2 = userScoresQueryStatInfo;
							if (!flag4)
							{
								// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+18]
								obj6 = 0;
								// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+18]
								nint num = 0;
								// not recovered: Unmanaged memory load: [v520 @ X8_v47+18]
								bool flag5 = num < 0;
								object obj7 = !flag5;
								if (obj7 == null)
								{
									// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+18]
									object obj8 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+18]
									nint num2 = 0;
									// not recovered: Unmanaged memory load: [v520 @ X8_v47+18]
									bool flag6 = num2 < 0;
									object obj9 = !flag6;
									list2 = (List<ProductUserId>)value2;
									list = (List<string>)userScoresQueryStatInfo;
									if (obj9 == null)
									{
										// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+10]
										nint num3 = 0;
										// not recovered: Unmanaged memory load: [v306 @ X0_v60 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.UserScoresQueryStatInfo>)+18]
										object obj10 = num3 + 0;
										object obj11 = obj10 + 32;
										obj11 = userScoresQueryStatInfo;
										// not recovered: Method not found @1833880
										_Il2CppInt32Enum = _Il2CppInt32Enum3;
										list2 = (List<ProductUserId>)value2;
										continue;
									}
									goto IL_05c4;
								}
								// not recovered: Unmanaged memory load: [v503 @ X9_v11+38]
								object obj12 = 0;
								// not recovered: Unmanaged memory load: [v521 @ X8_v48+58]
								onLeaderboardCallback = (OnLeaderboardCallback)0;
								list5.AddWithResize(userScoresQueryStatInfo);
								_Il2CppInt32Enum = _Il2CppInt32Enum3;
								list2 = (List<ProductUserId>)value2;
								continue;
							}
						}
						NullReferenceException ex = new NullReferenceException();
						list = (List<string>)userScoresQueryStatInfo2;
						goto IL_05c4;
						IL_05c4:
						IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
						array = null;
						obj13 = 0;
						obj14 = 0;
						ex3 = (NullReferenceException)(&enumerator2);
						_Il2CppInt32Enum2 = _Il2CppInt32Enum3;
						list3 = userIds;
						onLeaderboardCallback2 = QueryUserScoresCompleted;
						list4 = list5;
						goto IL_0613;
					}
					// not recovered: Method not found @277284C
					array = null;
					obj13 = 0;
					obj14 = 0;
					ex3 = (NullReferenceException)(&enumerator2);
					_Il2CppInt32Enum2 = _Il2CppInt32Enum3;
					list = null;
					ex4 = (NullReferenceException)(&enumerator2);
					obj15 = 10;
					list3 = userIds;
					onLeaderboardCallback2 = QueryUserScoresCompleted;
					list4 = list5;
					goto IL_0836;
				}
			}
			// not recovered: Unmanaged memory load: [3CE29A0]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		goto IL_0613;
		IL_0813:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0836:
		bool flag7 = obj13 == null;
		object obj16 = !flag7;
		if (obj16 == null)
		{
			if ((nint)obj15 != 10)
			{
				bool flag8 = obj15 == null;
				object obj17 = !flag8;
				if (obj17 != null)
				{
					return;
				}
			}
			_ = 0;
			_ = 0;
			_ = 0;
			System.__Canon[] array2 = ((List<System.__Canon>)(object)list3).ToArray();
			// not recovered: Method not found @1833880
			bool flag9 = list4 == null;
			array = array2;
			_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
			list = (List<string>)(object)array2;
			list3 = (List<ProductUserId>)(&array);
			if (!flag9)
			{
				UserScoresQueryStatInfo[] array3 = list4.ToArray();
				object obj18 = (nint)(&array) | (nint)8;
				// not recovered: Method not found @1833880
				_ = EOS_LEADERBOARDS_TIME_UNDEFINED;
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag10 = instance == null;
				array = array2;
				_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)EOS_LEADERBOARDS_TIME_UNDEFINED;
				list = (List<string>)(object)array3;
				list3 = (List<ProductUserId>)(&array);
				if (!flag10)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj19 = 0;
					object obj20 = obj19;
					// not recovered: Unmanaged memory load: [v621 @ X0_v18+98]
					object obj21 = 0;
					object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref array, 64));
					// not recovered: Method not found @1833880
					// not recovered: Method not found @3AE3D60
					object obj23 = this + 120;
					obj23 = onLeaderboardCallback2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2998]
					object obj24 = 0;
					onLeaderboardCallback2 = (OnLeaderboardCallback)(object)LeaderboardsHandle;
					object obj25 = default;
					OnQueryLeaderboardUserScoresCompleteCallback onQueryLeaderboardUserScoresCompleteCallback = new OnQueryLeaderboardUserScoresCompleteCallback(this, (IntPtr)obj25);
					// not recovered: Unmanaged memory load: [3CE2970]
					obj25 = 0;
					bool flag11 = (object)LeaderboardsHandle == null;
					array = array2;
					onLeaderboardCallback = null;
					list2 = (List<ProductUserId>)obj25;
					_Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)EOS_LEADERBOARDS_TIME_UNDEFINED;
					list = (List<string>)(object)this;
					list3 = (List<ProductUserId>)(object)onQueryLeaderboardUserScoresCompleteCallback;
					if (!flag11)
					{
						QueryLeaderboardUserScoresOptions options = default;
						LeaderboardsHandle.QueryLeaderboardUserScores(ref options, null, onQueryLeaderboardUserScoresCompleteCallback);
						return;
					}
				}
			}
			goto IL_0613;
		}
		goto IL_0621;
		IL_0613:
		ex4 = new NullReferenceException();
		goto IL_0621;
		IL_0621:
		// not recovered: Method not found @186C100
		object obj26;
		OutOfMemoryException ex5;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
			obj26 = obj14;
		}
		else
		{
			bool flag12 = (nint)list != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag12)
			{
				goto IL_0813;
			}
			// not recovered: Method not found @3AE3D70
			object obj27 = default;
			obj26 = obj27;
			// not recovered: Method not found @3AE3D80
			obj14 = obj27;
		}
		// not recovered: Method not found @277284C
		bool flag13 = obj26 == null;
		object obj28 = !flag13;
		if (obj28 == null)
		{
			list = null;
			ex4 = ex3;
			obj15 = 0;
			goto IL_0836;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		list = null;
		ex5 = ex7;
		goto IL_0813;
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x1BFEC9C", Offset = "0x1BFAC9C", Length = "0x58")]
	public unsafe Result CopyUserScore(ProductUserId userId, out LeaderboardRecord? record)
	{
		ref LeaderboardRecord? reference = ref *(LeaderboardRecord?*)null;
		_ = 0;
		// not recovered: Method not found @1833880
		CopyLeaderboardRecordByUserIdOptions options = default;
		if ((object)LeaderboardsHandle != null)
		{
			return LeaderboardsHandle.CopyLeaderboardRecordByUserId(ref options, out record);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x1BFECF4", Offset = "0x1BFACF4", Length = "0x480")]
	private unsafe void CacheLeaderboardUserScores()
	{
		CopyLeaderboardUserScoreByIndexOptions options = default;
		object obj = (object)(&options);
		_ = 0;
		_ = 0;
		IndexOutOfRangeException ex = default;
		if (CachedLeaderboardUserScores != null)
		{
			// not recovered: Unmanaged memory load: [3CE29E0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE29C8]
			object obj3 = 0;
			// not recovered: Method not found @26BF84C
			List<Definition> list = new List<Definition>();
			nint num = (nint)obj3;
			if (CachedLeaderboardDefinitions != null)
			{
				// not recovered: Unmanaged memory load: [3CE29B0]
				object obj4 = 0;
				num = (nint)obj4;
				Dictionary<System.__Canon, Definition>.ValueCollection values = ((Dictionary<System.__Canon, Definition>)(object)CachedLeaderboardDefinitions).Values;
				if (list != null)
				{
					list.AddRange(values);
					// not recovered: Unmanaged memory load: [v245 @ X0_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.Definition>)+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0878;
					}
					// not recovered: Unmanaged memory load: [3CE29A8]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CE29C0]
					object obj6 = 0;
					options = (CopyLeaderboardUserScoreByIndexOptions)0;
					CopyLeaderboardUserScoreByIndexOptions copyLeaderboardUserScoreByIndexOptions = (CopyLeaderboardUserScoreByIndexOptions)0;
					Utf8String utf8String = null;
					object obj7 = 0;
					object obj8 = 0;
					int num2 = 0;
					object obj9 = (object)(&options);
					Utf8String utf8String2 = default;
					Utf8String utf8String3 = default;
					GetLeaderboardUserScoreCountOptions options2 = default;
					object[] array = default;
					object obj28 = default;
					object obj31 = default;
					Result result2 = default;
					while (true)
					{
						// not recovered: Unmanaged memory load: [3CE29D8]
						object obj10 = 0;
						List<LeaderboardUserScore> list2 = new List<LeaderboardUserScore>();
						Definition definition = list[num2];
						bool flag = obj7 == null;
						object obj11 = !flag;
						if (obj11 == null)
						{
							obj7 = 1;
						}
						string value = utf8String2;
						bool flag2 = string.IsNullOrEmpty(value);
						bool flag3 = !flag2;
						object obj12 = !flag3;
						nint num3 = unchecked((nint)null);
						CopyLeaderboardUserScoreByIndexOptions copyLeaderboardUserScoreByIndexOptions3;
						Result result;
						LeaderboardUserScore? outLeaderboardUserScore;
						object obj16;
						CopyLeaderboardUserScoreByIndexOptions copyLeaderboardUserScoreByIndexOptions2;
						if (obj12 == null)
						{
							string value2 = utf8String3;
							bool flag4 = string.IsNullOrEmpty(value2);
							bool flag5 = !flag4;
							object obj13 = !flag5;
							num3 = unchecked((nint)null);
							if (obj13 == null)
							{
								// not recovered: Method not found @1833880
								bool flag6 = (object)LeaderboardsHandle == null;
								num3 = unchecked((nint)null);
								num = (nint)utf8String2;
								if (flag6)
								{
									break;
								}
								uint leaderboardUserScoreCount = LeaderboardsHandle.GetLeaderboardUserScoreCount(ref options2);
								object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLeaderboardUserScoreByIndexOptions, 8));
								// not recovered: Method not found @1833880
								bool flag7 = leaderboardUserScoreCount == 0;
								options = (CopyLeaderboardUserScoreByIndexOptions)0;
								copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
								copyLeaderboardUserScoreByIndexOptions = (CopyLeaderboardUserScoreByIndexOptions)0;
								utf8String = utf8String2;
								num3 = unchecked((nint)null);
								if (!flag7)
								{
									num3 = unchecked((nint)null);
									num = (nint)utf8String2;
									copyLeaderboardUserScoreByIndexOptions3 = (CopyLeaderboardUserScoreByIndexOptions)0;
									while (true)
									{
										bool flag8 = (object)LeaderboardsHandle == null;
										copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
										if (flag8)
										{
											break;
										}
										result = LeaderboardsHandle.CopyLeaderboardUserScoreByIndex(ref options, out outLeaderboardUserScore);
										bool flag9 = result == Result.Success;
										object obj15 = !flag9;
										if (obj15 == null)
										{
											LeaderboardUserScore value3 = outLeaderboardUserScore.Value;
											bool flag10 = list2 == null;
											obj16 = 0;
											copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
											num3 = (nint)(&outLeaderboardUserScore);
											num = unchecked((nint)null);
											if (flag10)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+10]
											object obj17 = 0;
											object obj18 = obj6;
											// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+1C]
											object obj19 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+10]
											bool flag11 = (nint)0 == 0;
											obj16 = 0;
											copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
											num3 = (nint)(&outLeaderboardUserScore);
											num = unchecked((nint)null);
											if (flag11)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+18]
											nint num4 = 0;
											// not recovered: Unmanaged memory load: [v90 @ X9_v7+18]
											bool flag12 = num4 < 0;
											object obj20 = !flag12;
											if (obj20 == null)
											{
												// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+18]
												object obj21 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v90 @ X9_v7+18]
												obj18 = 0;
												// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+18]
												nint num5 = 0;
												// not recovered: Unmanaged memory load: [v90 @ X9_v7+18]
												bool flag13 = num5 < 0;
												object obj22 = !flag13;
												obj16 = 0;
												copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
												num3 = unchecked((nint)null);
												num = unchecked((nint)null);
												if (obj22 != null)
												{
													goto IL_0892;
												}
												object obj23 = obj17;
												// not recovered: Unmanaged memory load: [v525 @ X0_v18 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardUserScore>)+18]
												object obj24 = obj23 + 0;
												object obj25 = obj24 + 32;
												obj25 = value3;
												_ = 0;
												// not recovered: Method not found @1833880
												obj16 = 0;
												num = unchecked((nint)null);
											}
											else
											{
												// not recovered: Unmanaged memory load: [v84 @ X10_v7+38]
												obj17 = 0;
												// not recovered: Unmanaged memory load: [v90 @ X9_v7+58]
												obj16 = 0;
												list2.AddWithResize(value3);
												num = (nint)value3;
											}
											copyLeaderboardUserScoreByIndexOptions3 = (CopyLeaderboardUserScoreByIndexOptions)(copyLeaderboardUserScoreByIndexOptions3 + 1);
											bool flag14 = (object)leaderboardUserScoreCount != (object)copyLeaderboardUserScoreByIndexOptions3;
											num3 = unchecked((nint)null);
											if (flag14)
											{
												continue;
											}
											goto IL_0504;
										}
										goto IL_0538;
									}
									break;
								}
							}
						}
						goto IL_07fa;
						IL_0504:
						options = copyLeaderboardUserScoreByIndexOptions3;
						copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
						copyLeaderboardUserScoreByIndexOptions = (CopyLeaderboardUserScoreByIndexOptions)0;
						utf8String = utf8String2;
						num3 = unchecked((nint)null);
						obj9 = (object)(&options);
						goto IL_07fa;
						IL_07fa:
						string key = utf8String3;
						bool flag15 = CachedLeaderboardUserScores == null;
						num = unchecked((nint)null);
						if (flag15)
						{
							break;
						}
						obj16 = obj5;
						((Dictionary<System.__Canon, System.__Canon>)(object)CachedLeaderboardUserScores).Add((System.__Canon)(object)key, (System.__Canon)(object)list2);
						num2++;
						int num6 = num2;
						// not recovered: Unmanaged memory load: [v245 @ X0_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.Definition>)+18]
						if ((nint)num6 < (nint)0)
						{
							continue;
						}
						goto IL_0878;
						IL_0538:
						// not recovered: Unmanaged memory load: [3CD4F58]
						object obj26 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [3CDC968]
						object obj27 = 0;
						// not recovered: Method not found @1833988
						bool flag16 = array == null;
						obj16 = 0;
						copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
						num3 = (nint)(&outLeaderboardUserScore);
						num = (nint)(&utf8String3);
						if (flag16)
						{
							break;
						}
						bool flag17 = obj28 == null;
						nint num7 = (nint)(&utf8String3);
						if (!flag17)
						{
							nint num8 = (nint)array;
							// not recovered: Unmanaged memory load: [v357 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
							num7 = 0;
							// not recovered: Method not found @1833984
							bool flag18 = ex == null;
							obj16 = 0;
							copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
							num3 = (nint)(&outLeaderboardUserScore);
							// not recovered: Unmanaged memory load: [v357 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
							num = 0;
							if (flag18)
							{
								goto IL_08a0;
							}
						}
						bool flag19 = array.Length == 0;
						obj16 = 0;
						copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
						num3 = (nint)(&outLeaderboardUserScore);
						num = num7;
						if (!flag19)
						{
							object obj29 = array + 32;
							obj29 = obj28;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj30 = 0;
							// not recovered: Method not found @1833988
							bool flag20 = obj31 == null;
							nint num9 = (nint)(&result2);
							if (!flag20)
							{
								nint num10 = (nint)array;
								// not recovered: Unmanaged memory load: [v358 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
								num9 = 0;
								// not recovered: Method not found @1833984
								bool flag21 = ex == null;
								obj16 = 0;
								copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
								num3 = (nint)(&outLeaderboardUserScore);
								// not recovered: Unmanaged memory load: [v358 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
								num = 0;
								if (flag21)
								{
									goto IL_08a0;
								}
							}
							object obj32 = array.Length & 0xFFFFFFFEL;
							bool flag22 = obj32 == null;
							obj16 = 0;
							copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
							num3 = (nint)(&outLeaderboardUserScore);
							num = num9;
							if (!flag22)
							{
								object obj33 = array + 40;
								obj33 = obj31;
								// not recovered: Method not found @1833880
								bool flag23 = obj8 == null;
								object obj34 = !flag23;
								if (obj34 == null)
								{
									obj8 = 1;
								}
								// not recovered: Unmanaged memory load: [3CE29E8]
								object format = 0;
								Debug.LogErrorFormat((string)format, array);
								result2 = result;
								obj16 = 0;
								options = copyLeaderboardUserScoreByIndexOptions3;
								copyLeaderboardUserScoreByIndexOptions2 = (CopyLeaderboardUserScoreByIndexOptions)0;
								copyLeaderboardUserScoreByIndexOptions = (CopyLeaderboardUserScoreByIndexOptions)0;
								utf8String = utf8String2;
								num3 = unchecked((nint)null);
								obj9 = (object)(&options);
								goto IL_07fa;
							}
						}
						goto IL_0892;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0892;
		IL_0892:
		ex = new IndexOutOfRangeException();
		goto IL_08a0;
		IL_08a0:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0878:
		CachedLeaderboardUserScoresDirty = true;
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x1BFF174", Offset = "0x1BFB174", Length = "0x70")]
	public List<LeaderboardUserScore> GetCachedUserScoresFromLeaderboardId(string leaderboardId)
	{
		if (CachedLeaderboardUserScores != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)CachedLeaderboardUserScores).TryGetValue((System.__Canon)(object)leaderboardId, out System.__Canon value);
			return (List<LeaderboardUserScore>)(object)value;
		}
		return (List<LeaderboardUserScore>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x1BFF1E4", Offset = "0x1BFB1E4", Length = "0x1B8")]
	private unsafe void LeaderboardUserScoresReceivedCallbackFn(ref OnQueryLeaderboardUserScoresCompleteCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v142 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_023a;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE29F8]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					OnLeaderboardCallback queryUserScoresCallback = QueryUserScoresCallback;
					if (QueryUserScoresCallback != null)
					{
						// not recovered: Indirect call: v77.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_023a;
		}
		// not recovered: Unmanaged memory load: [3CE2A00]
		object message = 0;
		Debug.Log(message);
		CacheLeaderboardUserScores();
		OnLeaderboardCallback queryUserScoresCallback2 = QueryUserScoresCallback;
		if (QueryUserScoresCallback != null)
		{
			IntPtr method_code = ((Delegate)queryUserScoresCallback2).method_code;
			IntPtr method = ((Delegate)queryUserScoresCallback2).method;
			IntPtr invoke_impl = ((Delegate)queryUserScoresCallback2).invoke_impl;
			// not recovered: Indirect jump: v103 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		return;
		IL_023a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}
}
