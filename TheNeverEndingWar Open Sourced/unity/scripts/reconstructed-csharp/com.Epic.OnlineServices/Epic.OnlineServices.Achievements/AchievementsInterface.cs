using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6002188")]
	[Address(RVA = "0x1BC85D8", Offset = "0x1BC45D8", Length = "0x188")]
	public unsafe ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn)
	{
		OnAchievementsUnlockedCallback onAchievementsUnlockedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAchievementsUnlockedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyAchievementsUnlockedOptions reference = ref *(AddNotifyAchievementsUnlockedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onAchievementsUnlockedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyAchievementsUnlockedOptions*)obj3;
				if (!flag2)
				{
					OnAchievementsUnlockedCallbackInternal notificationFn2 = OnAchievementsUnlockedCallbackInternalImplementation.Delegate;
					AddNotifyAchievementsUnlockedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Achievements_AddNotifyAchievementsUnlocked(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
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
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6002189")]
	[Address(RVA = "0x1BC8820", Offset = "0x1BC4820", Length = "0x188")]
	public unsafe ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn)
	{
		OnAchievementsUnlockedCallbackV2 onAchievementsUnlockedCallbackV = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAchievementsUnlockedCallbackV != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyAchievementsUnlockedV2Options reference = ref *(AddNotifyAchievementsUnlockedV2Options*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onAchievementsUnlockedCallbackV;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyAchievementsUnlockedV2Options*)obj3;
				if (!flag2)
				{
					OnAchievementsUnlockedCallbackV2Internal notificationFn2 = OnAchievementsUnlockedCallbackV2InternalImplementation.Delegate;
					AddNotifyAchievementsUnlockedV2OptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Achievements_AddNotifyAchievementsUnlockedV2(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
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
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x600218A")]
	[Address(RVA = "0x1BC8A68", Offset = "0x1BC4A68", Length = "0xE4")]
	public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Definition? outDefinition)
	{
		CopyAchievementDefinitionByAchievementIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByAchievementId(base.InnerHandle__BackingField, ref options2, out var outDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionInternal, Definition>(outDefinition2, out outDefinition);
			if (outDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_Definition_Release(outDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600218B")]
	[Address(RVA = "0x1BC8BC8", Offset = "0x1BC4BC8", Length = "0xE4")]
	public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Definition? outDefinition)
	{
		if ((object)this != null)
		{
			CopyAchievementDefinitionByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByIndex(base.InnerHandle__BackingField, ref options2, out var outDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionInternal, Definition>(outDefinition2, out outDefinition);
			if (outDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_Definition_Release(outDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600218C")]
	[Address(RVA = "0x1BC8CC0", Offset = "0x1BC4CC0", Length = "0xE4")]
	public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out DefinitionV2? outDefinition)
	{
		CopyAchievementDefinitionV2ByAchievementIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByAchievementId(base.InnerHandle__BackingField, ref options2, out var outDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionV2Internal, DefinitionV2>(outDefinition2, out outDefinition);
			if (outDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_DefinitionV2_Release(outDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600218D")]
	[Address(RVA = "0x1BC8E20", Offset = "0x1BC4E20", Length = "0xE4")]
	public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out DefinitionV2? outDefinition)
	{
		if ((object)this != null)
		{
			CopyAchievementDefinitionV2ByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByIndex(base.InnerHandle__BackingField, ref options2, out var outDefinition2);
			Helper.Dispose(ref options2);
			Helper.Get<DefinitionV2Internal, DefinitionV2>(outDefinition2, out outDefinition);
			if (outDefinition2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_DefinitionV2_Release(outDefinition2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600218E")]
	[Address(RVA = "0x1BC8F18", Offset = "0x1BC4F18", Length = "0xE8")]
	public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out PlayerAchievement? outAchievement)
	{
		CopyPlayerAchievementByAchievementIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByAchievementId(base.InnerHandle__BackingField, ref options2, out var outAchievement2);
			Helper.Dispose(ref options2);
			Helper.Get<PlayerAchievementInternal, PlayerAchievement>(outAchievement2, out outAchievement);
			if (outAchievement2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_PlayerAchievement_Release(outAchievement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600218F")]
	[Address(RVA = "0x1BC909C", Offset = "0x1BC509C", Length = "0xE8")]
	public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out PlayerAchievement? outAchievement)
	{
		CopyPlayerAchievementByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByIndex(base.InnerHandle__BackingField, ref options2, out var outAchievement2);
			Helper.Dispose(ref options2);
			Helper.Get<PlayerAchievementInternal, PlayerAchievement>(outAchievement2, out outAchievement);
			if (outAchievement2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_PlayerAchievement_Release(outAchievement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6002190")]
	[Address(RVA = "0x1BC9218", Offset = "0x1BC5218", Length = "0xE8")]
	public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out UnlockedAchievement? outAchievement)
	{
		CopyUnlockedAchievementByAchievementIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByAchievementId(base.InnerHandle__BackingField, ref options2, out var outAchievement2);
			Helper.Dispose(ref options2);
			Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(outAchievement2, out outAchievement);
			if (outAchievement2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_UnlockedAchievement_Release(outAchievement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6002191")]
	[Address(RVA = "0x1BC938C", Offset = "0x1BC538C", Length = "0xE8")]
	public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out UnlockedAchievement? outAchievement)
	{
		CopyUnlockedAchievementByIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByIndex(base.InnerHandle__BackingField, ref options2, out var outAchievement2);
			Helper.Dispose(ref options2);
			Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(outAchievement2, out outAchievement);
			if (outAchievement2 != (IntPtr)0)
			{
				Bindings.EOS_Achievements_UnlockedAchievement_Release(outAchievement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6002192")]
	[Address(RVA = "0x1BC94FC", Offset = "0x1BC54FC", Length = "0x88")]
	public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options)
	{
		if ((object)this != null)
		{
			GetAchievementDefinitionCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_Achievements_GetAchievementDefinitionCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6002193")]
	[Address(RVA = "0x1BC9590", Offset = "0x1BC5590", Length = "0x9C")]
	public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options)
	{
		GetPlayerAchievementCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Achievements_GetPlayerAchievementCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6002194")]
	[Address(RVA = "0x1BC96A8", Offset = "0x1BC56A8", Length = "0x9C")]
	public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options)
	{
		GetUnlockedAchievementCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_Achievements_GetUnlockedAchievementCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6002195")]
	[Address(RVA = "0x1BC97C0", Offset = "0x1BC57C0", Length = "0x184")]
	public unsafe void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate)
	{
		OnQueryDefinitionsCompleteCallback onQueryDefinitionsCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryDefinitionsCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryDefinitionsOptionsInternal options2 = default;
			ref QueryDefinitionsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryDefinitionsOptions*)1;
			QueryDefinitionsOptionsInternal queryDefinitionsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryDefinitionsOptionsInternal = (QueryDefinitionsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryDefinitionsCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryDefinitionsOptions*)obj3;
				if (!flag3)
				{
					OnQueryDefinitionsCompleteCallbackInternal completionDelegate2 = OnQueryDefinitionsCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Achievements_QueryDefinitions(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryDefinitionsOptionsInternal = (QueryDefinitionsOptionsInternal)0;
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

	[Token(Token = "0x6002196")]
	[Address(RVA = "0x1BC9A9C", Offset = "0x1BC5A9C", Length = "0x184")]
	public unsafe void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate)
	{
		OnQueryPlayerAchievementsCompleteCallback onQueryPlayerAchievementsCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryPlayerAchievementsCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryPlayerAchievementsOptionsInternal options2 = default;
			ref QueryPlayerAchievementsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryPlayerAchievementsOptions*)1;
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
				obj5 = onQueryPlayerAchievementsCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryPlayerAchievementsOptions*)obj3;
				if (!flag2)
				{
					OnQueryPlayerAchievementsCompleteCallbackInternal completionDelegate2 = OnQueryPlayerAchievementsCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Achievements_QueryPlayerAchievements(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6002197")]
	[Address(RVA = "0x1BC9D60", Offset = "0x1BC5D60", Length = "0x74")]
	public void RemoveNotifyAchievementsUnlocked(ulong inId)
	{
		Bindings.EOS_Achievements_RemoveNotifyAchievementsUnlocked(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6002198")]
	[Address(RVA = "0x1BC9DD4", Offset = "0x1BC5DD4", Length = "0x180")]
	public unsafe void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate)
	{
		OnUnlockAchievementsCompleteCallback onUnlockAchievementsCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUnlockAchievementsCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UnlockAchievementsOptionsInternal options2 = default;
			ref UnlockAchievementsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UnlockAchievementsOptions*)1;
			UnlockAchievementsOptionsInternal unlockAchievementsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				unlockAchievementsOptionsInternal = (UnlockAchievementsOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onUnlockAchievementsCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UnlockAchievementsOptions*)obj3;
				if (!flag3)
				{
					OnUnlockAchievementsCompleteCallbackInternal completionDelegate2 = OnUnlockAchievementsCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Achievements_UnlockAchievements(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			unlockAchievementsOptionsInternal = (UnlockAchievementsOptionsInternal)0;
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
