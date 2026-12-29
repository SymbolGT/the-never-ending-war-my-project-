using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009E")]
public class UILeaderboardMenu : SampleMenu
{
	[Token(Token = "0x200009F")]
	private enum LeaderboardGroup
	{
		[Token(Token = "0x40002CD")]
		Global,
		[Token(Token = "0x40002CE")]
		Friends
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000A0")]
	private struct _003CIngestStatOnClick_003Ed__27 : IAsyncStateMachine
	{
		[Token(Token = "0x40002CF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002D0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40002D1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UILeaderboardMenu _003C_003E4__this;

		[Token(Token = "0x40002D2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x1C3B5B0", Offset = "0x1C375B0", Length = "0x388")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x1C3B938", Offset = "0x1C37938", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000A1")]
	private sealed class _003CRefreshCurrentLeaderboardAfterWait_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002D3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002D4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40002D5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public float secondsToWait;

		[Token(Token = "0x40002D6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UILeaderboardMenu _003C_003E4__this;

		[Token(Token = "0x17000026")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60003F9")]
			[Address(RVA = "0x1C3BAC4", Offset = "0x1C37AC4", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000027")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x1C3BB04", Offset = "0x1C37B04", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x1C3B51C", Offset = "0x1C3751C", Length = "0x28")]
		public _003CRefreshCurrentLeaderboardAfterWait_003Ed__32(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1C3B944", Offset = "0x1C37944", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x1C3B948", Offset = "0x1C37948", Length = "0x17C")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x1C3BACC", Offset = "0x1C37ACC", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("Leaderboard UI")]
	[Token(Token = "0x40002BE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public GameObject LeaderboardDefinitionsContentParent;

	[Token(Token = "0x40002BF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40002C0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Text CurrentSelectedLeaderboardTxt;

	[Token(Token = "0x40002C1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public GameObject LeaderboardEntriesContentParent;

	[Token(Token = "0x40002C2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public GameObject UILeaderboardEntryPrefab;

	[Token(Token = "0x40002C3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	public UIConsoleInputField ingestStatValueInput;

	[Token(Token = "0x40002C4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	private string currentSelectedDefinitionLeaderboardId;

	[Token(Token = "0x40002C5")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	private string currentSelectedDefinitionStatName;

	[Token(Token = "0x40002C6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	private LeaderboardGroup currentGroup;

	[Token(Token = "0x40002C7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	private EOSLeaderboardManager LeaderboardManager;

	[Token(Token = "0x40002C8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	private EOSFriendsManager PlayerManager;

	[Token(Token = "0x40002C9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	public float SecondsBetweenLeaderboardRefreshes;

	[Token(Token = "0x40002CA")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x94")]
	public float SecondsAfterStatIngestedToRefresh;

	[Token(Token = "0x17000025")]
	[field: Token(Token = "0x40002CB")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x98")]
	private Coroutine refreshLeaderboardCoroutine
	{
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x1C38B78", Offset = "0x1C34B78", Length = "0x8")]
		get;
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x1C38B80", Offset = "0x1C34B80", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x1C38B88", Offset = "0x1C34B88", Length = "0xF0")]
	private void Start()
	{
	}

	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x1C38C78", Offset = "0x1C34C78", Length = "0xAC")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x1C38D24", Offset = "0x1C34D24", Length = "0x178")]
	private void DefinitionListOnClick(string leaderboardId)
	{
	}

	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x1C3916C", Offset = "0x1C3516C", Length = "0x9B8")]
	private void QueryRanksCompleted(Result result)
	{
	}

	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x1C39BA0", Offset = "0x1C35BA0", Length = "0x90")]
	public void RefreshDefinitionsOnClick()
	{
	}

	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x1C39C30", Offset = "0x1C35C30", Length = "0x574")]
	private void RefreshCachedDefinitions(Result result)
	{
	}

	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x1C3A248", Offset = "0x1C36248", Length = "0x6E8")]
	public void ShowFriendsOnClick()
	{
	}

	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x1C3A930", Offset = "0x1C36930", Length = "0xAE8")]
	private void QueryUserScoresCompleted(Result result)
	{
	}

	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x1C39068", Offset = "0x1C35068", Length = "0x104")]
	public void ShowGlobalOnClick()
	{
	}

	[AsyncStateMachine(typeof(_003CIngestStatOnClick_003Ed__27))]
	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x1C3B418", Offset = "0x1C37418", Length = "0x80")]
	public void IngestStatOnClick()
	{
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1C3B498", Offset = "0x1C37498", Length = "0x58")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60003EF")]
	[Address(RVA = "0x1C3B4F0", Offset = "0x1C374F0", Length = "0x2C")]
	private void InitFriends()
	{
	}

	[Token(Token = "0x60003F0")]
	[Address(RVA = "0x1C38E9C", Offset = "0x1C34E9C", Length = "0x1CC")]
	private void SetCurrentLeaderboardDescription()
	{
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x1C3A1A4", Offset = "0x1C361A4", Length = "0xA4")]
	public void RefreshCurrentSelectedLeaderboard()
	{
	}

	[IteratorStateMachine(typeof(_003CRefreshCurrentLeaderboardAfterWait_003Ed__32))]
	[Token(Token = "0x60003F2")]
	[Address(RVA = "0x1C39B24", Offset = "0x1C35B24", Length = "0x7C")]
	private IEnumerator RefreshCurrentLeaderboardAfterWait(float secondsToWait)
	{
		return null;
	}

	[Token(Token = "0x60003F3")]
	[Address(RVA = "0x1C3B544", Offset = "0x1C37544", Length = "0x6C")]
	public UILeaderboardMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
